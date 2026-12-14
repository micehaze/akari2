#!/usr/bin/env python3
"""Static cross-checks for environments without the .NET SDK. Does NOT replace `dotnet build`; it catches
the mistakes a compiler would catch between files: dead routes, missing views, wrong property names, SQL drift."""
import glob, os, re, sqlite3, sys, hashlib, base64
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); APP = os.path.join(ROOT, 'src/Meetings')
fails = []; checks = 0
def ok(cond, msg):
    global checks; checks += 1
    if not cond: fails.append(msg)
read = lambda p: open(p, encoding='utf-8-sig').read()
cs = {p: read(p) for p in glob.glob(APP + '/**/*.cs', recursive=True)}
views = {p: read(p) for p in glob.glob(APP + '/Views/**/*.cshtml', recursive=True)}
allcs = '\n'.join(cs.values())

def strip(src):  # remove strings and comments so delimiter counting is meaningful
    src = re.sub(r'\$?@"(?:[^"]|"")*"', '""', src)
    src = re.sub(r'\$"(?:[^"\\\n]|\\.)*"', '""', src)
    src = re.sub(r'"(?:[^"\\\n]|\\.)*"', '""', src)
    src = re.sub(r"'(?:[^'\\\n]|\\.)'", "''", src)
    src = re.sub(r'//[^\n]*', '', src)
    return re.sub(r'/\*.*?\*/', '', src, flags=re.S)
for p, s in cs.items():
    t = strip(s)
    for a, b in ('{}', '()', '[]'):
        ok(t.count(a) == t.count(b), f'unbalanced {a}{b} in {os.path.relpath(p, APP)}')

# 1. forbidden tech, unsafe output
for p, s in {**cs, **views}.items():
    ok(not re.search(r'EntityFramework|DbContext|Dapper|using System\.Data\.Entity', s), f'ORM in {p}')
    ok('Html.Raw' not in s, f'Html.Raw in {p}')
ok(not re.search(r'Include="(?!Microsoft\.Data\.SqlClient)', read(APP + '/Meetings.csproj').split('ItemGroup')[1]), 'unexpected package')

# 2. controllers/actions
actions = {}
for p, s in cs.items():
    if '/Controllers/' not in p: continue
    c = re.search(r'class (\w+)Controller', s).group(1)
    names = set(re.findall(r'public (?:async )?(?:Task<IActionResult>|IActionResult) (\w+)\(', s))
    actions[c] = names
ok(set(actions) >= {'Home','Community','Meeting','Calendar','Culture','Account','Profile','Organizer'}, 'PRD controller missing')
for p, s in views.items():
    folder = os.path.basename(os.path.dirname(p))
    for tag in re.findall(r'<(?:a|form)\b[^>]*?>', s, flags=re.S):
        act = re.search(r'asp-action="([^"@]+)"', tag); ctl = re.search(r'asp-controller="([^"@]+)"', tag)
        if act and 'Model.' not in tag.split('asp-controller')[-1][:30]:
            c = ctl.group(1) if ctl else folder
            if c in actions: ok(act.group(1) in actions[c], f'dead link {c}/{act.group(1)} in {os.path.relpath(p, APP)}')
    for m in re.findall(r'asp-action="@\(isNew \? "(\w+)" : "(\w+)"', s):
        for a in m: ok(a in actions.get(folder, ()), f'dead form action {folder}/{a}')
for ctl, act in re.findall(r'RedirectToAction\("(\w+)", "(\w+)"', allcs):
    ok(ctl in actions.get(act, ()), f'bad redirect {act}/{ctl}')
for n in re.findall(r'RedirectToAction\(nameof\((\w+)\)', allcs):
    ok(any(n in v for v in actions.values()), f'bad redirect {n}')

# 3. every action with a default/explicit view has one
for c, names in actions.items():
    src = next(s for p, s in cs.items() if p.endswith(f'/{c}Controller.cs'))
    for a in names:
        body = re.search(rf'(?:Task<IActionResult>|IActionResult) {a}\(.*?(?=\n    (?:\[|public|private|///|// -)|\Z)', src, re.S)
        if body and re.search(r'\bView\((?!"|nameof)', body.group(0)):
            ok(os.path.exists(f'{APP}/Views/{c}/{a}.cshtml'), f'missing view {c}/{a}')
        for v in re.findall(r'View\("([^"~]+)"', body.group(0) if body else ''):
            ok(os.path.exists(f'{APP}/Views/{c}/{v}.cshtml'), f'missing view {c}/{v}')

# 3b. Razor constructs that only the Razor compiler would reject
for p, s in views.items():
    rel = os.path.relpath(p, APP)
    ok(not re.search(r'^\s*\{\s*\n(?:\s*@\*.*?\*@\s*\n)?\s*@(for|foreach|if|while|switch)\b', s, re.M), f'RZ1010: @keyword inside code block in {rel}')
    ok('&quot;' not in s, f'&quot; in tag helper expression in {rel}')
    ok(not re.search(r'(?<![(\w])@[A-Za-z_.]+!\.', s), f'null-forgiving operator in implicit expression in {rel}')
    ok(s.count('@section') <= 1, f'duplicate section in {rel}')

# 4. partials resolve
for p, s in views.items():
    for name in re.findall(r'<partial name="(\w+)"', s):
        ok(os.path.exists(f'{os.path.dirname(p)}/{name}.cshtml') or os.path.exists(f'{APP}/Views/Shared/{name}.cshtml'), f'missing partial {name} in {p}')

# 5. model properties used by views
classes = {}
for m in re.finditer(r'public (?:sealed )?class (\w+)[^{]*\{(.*?)\n\}', allcs, re.S):
    classes[m.group(1)] = (set(re.findall(r'public [\w<>?,\[\] ]+? (\w+) (?:\{ get|=>)', m.group(2))) , m.group(2))
for p, s in views.items():
    mm = re.search(r'^@model ([\w<>]+)', s, re.M)
    if not mm: continue
    t = mm.group(1)
    if t not in classes: continue
    props = classes[t][0]
    for prop in re.findall(r'asp-for="(\w+)"', s) + re.findall(r'\bModel\.(\w+)', s):
        ok(prop in props, f'{t}.{prop} not found ({os.path.relpath(p, APP)})')
aliases = {'c':'Community','m':'Meeting','p':'Post','a':'CultureArticle','u':'User','r':'Registration'}
for p, s in views.items():
    mm = re.search(r'^@model (\w+)$', s, re.M)
    if mm and mm.group(1) in ('Community','Meeting','Post','CultureArticle'):
        continue
for name, cls, path in [('c','Community','Community/Details'),('m','Meeting','Meeting/Details'),('m','Meeting','Shared/_x')]:
    f = f'{APP}/Views/{path}.cshtml'
    if os.path.exists(f):
        for prop in re.findall(rf'(?<![\w.]){name}\.(\w+)', views[f]):
            ok(prop in classes[cls][0], f'{cls}.{prop} in {path}')

# 6. repository interfaces: implemented and used
for iface in re.findall(r'public interface (I\w+Repository)', allcs):
    body = re.search(rf'interface {iface}\s*\{{(.*?)\}}', allcs, re.S).group(1)
    impl = next(s for p, s in cs.items() if f'interface {iface}' in s)
    for meth in re.findall(r'(\w+Async)\(', body):
        ok(re.search(rf'public (?:async )?[\w<>?, ]+ {meth}\(', impl), f'{iface}.{meth} not implemented')
        ok(len(re.findall(rf'\.{meth}\(', allcs)) > 0, f'{iface}.{meth} unused')
for meth in set(re.findall(r'_(?:users|communities|meetings|registrations|posts|culture|facts)\.(\w+Async)\(', allcs)):
    ok(re.search(rf'\b{meth}\(', '\n'.join(s for p, s in cs.items() if '/Repositories/' in p)), f'call to missing {meth}')
for p, s in cs.items():
    if '/Controllers/' in p: ok('SqlCommand' not in s and 'SELECT ' not in s, f'SQL in controller {p}')

# 7. every registered DI type exists
for a, b in re.findall(r'Add(?:Scoped|Singleton)<(\w+), (\w+)>', read(APP + '/Program.cs')):
    ok(f'interface {a}' in allcs and f'class {b}' in allcs, f'DI {a}->{b}')

# 8. SQL against the schema
ddl = read(ROOT + '/Database/02_create_tables.sql')
tables = {t: set(re.findall(r'^\s+(\w+)\s+(?:INT|NVARCHAR|DATETIME|DATE)\b', b, re.M)) for t, b in re.findall(r'CREATE TABLE dbo\.(\w+) \((.*?)\n\);', ddl, re.S)}
mig = read(ROOT + '/Database/05_countries.sql')
for t, col in re.findall(r"ALTER TABLE dbo\.(\w+) ADD (\w+) NVARCHAR", mig):
    tables[t].add(col)
ok('Country' in tables['Communities'] and 'Country' in tables['CultureArticles'], 'country columns missing from 05')
seed_text = read(ROOT + '/Database/04_seed_data.sql')
for name in re.findall(r"WHEN N'([^']+)' THEN N'(?:Japan|Korea|China|India)'", mig):
    ok("N'" + name.replace("'", "''") + "'" in seed_text, f'05 maps a name missing from the seed: {name}')
for u in re.findall(r"N'(/images/[^']+)'", mig):
    ok(os.path.exists(APP + '/wwwroot' + u), f'05 image missing {u}')

v2 = read(ROOT + '/Database/06_fandom_admin.sql')
for t, b in re.findall(r'CREATE TABLE dbo\.(\w+)\s*\((.*?)\n\);', v2, re.S):
    tables[t] = set(re.findall(r'^\s+(\w+)\s+(?:INT|NVARCHAR|DATETIME|DATE|BIT)\b', b, re.M))
for t, col in re.findall(r"ALTER TABLE dbo\.(\w+) ADD (\w+) (?:BIT|DATETIME|NVARCHAR)", v2):
    tables[t].add(col)
ok({'IsDeleted', 'DeletedAt', 'RecoveryHash'} <= tables['Users'], 'v2 user columns missing from 06')
ok("N'Admin'" in v2 and 'admin_akari' in v2, '06: admin role and account')
for setup in ('/Database/setup.ps1',):
    ok('06_fandom_admin.sql' in read(ROOT + setup), 'setup.ps1 does not run 06')
v3 = read(ROOT + '/Database/07_tickets_reviews_moderation.sql')
for t, b in re.findall(r'CREATE TABLE dbo\.(\w+)\s*\((.*?)\n\);', v3, re.S):
    tables[t] = set(re.findall(r'^\s+(\w+)\s+(?:INT|NVARCHAR|DATETIME|DATE|BIT|TINYINT)\b', b, re.M))
for t, col in re.findall(r"ALTER TABLE dbo\.(\w+) ADD (\w+) (?:BIT|DATETIME|NVARCHAR)", v3):
    tables[t].add(col)
ok({'IsHidden'} <= tables['Meetings'] and {'IsHidden'} <= tables['Posts'], 'v3 IsHidden missing from 07')
ok({'TicketCode', 'CheckedInAt'} <= tables['Registrations'], 'v3 ticket columns missing from 07')
ok('07_tickets_reviews_moderation.sql' in read(ROOT + '/Database/setup.ps1'), 'setup.ps1 does not run 07')
ok('-- ===== 07_tickets_reviews_moderation.sql' in read(ROOT + '/Database/hosting_all_in_one.sql'), 'hosting bundle lacks 07')
ok(not re.search(r'^USE ', read(ROOT + '/Database/hosting_all_in_one.sql'), re.M), 'USE in hosting bundle')
ok(set(tables) == {'Users','Communities','CommunityImages','Meetings','Registrations','Posts','CultureArticles','DailyFacts','Tags','MeetingTags','Favorites',
                   'PasswordResets','MeetingReviews','MeetingPhotos','Reports'}, f'tables {set(tables)}')
for p, s in cs.items():
    if '/Repositories/' not in p: continue
    for t, cols in re.findall(r'INSERT INTO dbo\.(\w+) \(([^)]+)\)', s):
        for c in cols.split(','): ok(c.strip() in tables[t], f'{t}.{c.strip()}')
    for t, sets in re.findall(r'UPDATE dbo\.(\w+) SET (.*?)(?:WHERE|$)', s, re.S):
        for c in re.findall(r'(\w+) = @', sets): ok(c in tables[t], f'{t}.{c}')
    alias = {'c':'Communities','m':'Meetings','u':'Users','p':'Posts','r':'Registrations','t':'Tags','f':'Favorites','v':'MeetingReviews','ph':'MeetingPhotos','rp':'Reports','pr':'PasswordResets'}
    for a, c in re.findall(r'\b([cmuprtfv]|mt|ph|rp|pr)\.([A-Z]\w+)\b(?!\()', s):
        known = set().union(*tables.values())
        ok(c in known, f'column {a}.{c} in {os.path.basename(p)}')
    produced = set(re.findall(r'\bAS (\w+)', s)) | set().union(*tables.values())
    for c in re.findall(r'r\.(?:Str|StrN|Int|IntN|Date|DateN|Bool)\("(\w+)"\)', s):
        ok(c in produced, f'reader column {c} in {os.path.basename(p)}')
    params = set(re.findall(r'\("(@\w+)",', s))
    for block in re.findall(r'"\s*(?:\+)?\s*', ''): pass
    # interpolation may only inject constants, never a parameter value
    for hole in re.findall(r'\{([^{}]+)\}', ''.join(re.findall(r'\$@?"(?:[^"]|"")*"', s))):
        ok(hole in ('Columns', 'comparison', 'direction', 'MeetingRepository.TagListSql'), f'interpolated SQL {hole} in {os.path.basename(p)}')

# 9. CSS classes used in views exist
css = ''.join(read(f) for f in glob.glob(APP + '/wwwroot/css/*.css'))
defined = set(re.findall(r'\.([a-zA-Z][\w-]*)', css))
hooks = {'js-signup','field','js-act','cab-head','cabinet__cal','editor__fields','evcard--preview','plate--time'}
for p, s in views.items():
    for attr in re.findall(r'class="([^"@]+)"', s):
        for c in attr.split():
            if re.fullmatch(r'[a-z][\w-]*', c) and c not in hooks and c not in ('full',):
                ok(c in defined, f'class .{c} undefined ({os.path.basename(p)})')

# 10. seed data loads with FK/unique enforcement in a real SQL engine (translated to SQLite)
db = sqlite3.connect(':memory:'); db.execute('PRAGMA foreign_keys = ON')
fk = {'CommunityImages':'FOREIGN KEY(CommunityId) REFERENCES Communities(Id)','Meetings':'FOREIGN KEY(CommunityId) REFERENCES Communities(Id), FOREIGN KEY(OrganizerId) REFERENCES Users(Id)',
      'Registrations':'FOREIGN KEY(UserId) REFERENCES Users(Id), FOREIGN KEY(MeetingId) REFERENCES Meetings(Id), UNIQUE(UserId, MeetingId)',
      'Posts':'FOREIGN KEY(CommunityId) REFERENCES Communities(Id), FOREIGN KEY(AuthorId) REFERENCES Users(Id)'}
for t in ['Users','Communities','CommunityImages','Meetings','Registrations','Posts','CultureArticles','DailyFacts']:
    cols = [re.match(r'\s+(\w+)\s+', l).group(1) for l in re.search(rf'CREATE TABLE dbo\.{t} \((.*?)\n\);', ddl, re.S).group(1).split('\n') if re.match(r'\s+\w+\s+(INT|NVARCHAR|DATETIME|DATE)\b', l)]
    defs = ', '.join(('Id INTEGER PRIMARY KEY' if c == 'Id' else c) for c in cols)
    db.execute(f'CREATE TABLE {t} ({defs}{", " + fk[t] if t in fk else ""})')
db.execute('CREATE UNIQUE INDEX u1 ON Users(Username)'); db.execute('CREATE UNIQUE INDEX u2 ON Users(Email)')
seed = read(ROOT + '/Database/04_seed_data.sql'); n = 0
for line in re.findall(r"^INSERT INTO .*?\);$", seed, re.S | re.M):
    line = line.replace('dbo.', '').replace("N'", "'")
    line = re.sub(r"DATEADD\(hour, (\d+), CAST\(CAST\(DATEADD\(day, (-?\d+), GETDATE\(\)\) AS DATE\) AS DATETIME\)\)", r"datetime('now', '\2 days', '+\1 hours')", line)
    line = re.sub(r'DATEADD\(day, (-?\d+), GETDATE\(\)\)', r"datetime('now', '\1 days')", line)
    db.execute(line); n += 1
ok(n > 100, f'seed rows {n}')
ok(db.execute('PRAGMA foreign_key_check').fetchall() == [], 'FK violations')
for t, c, mn in [('Communities',9,9),('Meetings',16,16),('CultureArticles',10,10),('DailyFacts',14,14)]:
    ok(db.execute(f'SELECT COUNT(*) FROM {t}').fetchone()[0] == c, f'{t} count')
ok(db.execute("SELECT COUNT(*) FROM Communities c WHERE NOT EXISTS (SELECT 1 FROM CommunityImages i WHERE i.CommunityId=c.Id)").fetchone()[0] == 0, 'community without gallery')
for col, tb in [('CoverImageUrl','Communities'),('CoverImageUrl','Meetings'),('ImageUrl','CommunityImages'),('CoverImageUrl','CultureArticles'),('AvatarUrl','Users')]:
    for (u,) in db.execute(f'SELECT {col} FROM {tb}'):
        ok(os.path.exists(APP + '/wwwroot' + u), f'missing image {u}')

# 11. seeded password verifies with the algorithm PasswordService uses
h = re.search(r"N'(pbkdf2-sha256\$[^']+)'", seed).group(1).split('$')
key = hashlib.pbkdf2_hmac('sha256', b'Akari!2026', base64.b64decode(h[2]), int(h[1]), 32)
ok(base64.b64encode(key).decode() == h[3], 'seed password hash')

print(f'{checks} checks, {len(fails)} failed')
for f in sorted(set(fails)): print('  FAIL', f)
sys.exit(1 if fails else 0)
