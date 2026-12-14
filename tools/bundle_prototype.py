#!/usr/bin/env python3
"""Packs design/prototype into one self-contained, hash-routed HTML file. Run after gen_prototype.py."""
import base64, os, re
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..'); R = os.path.join(ROOT, 'design/prototype/')
pages = ['index','communities','community','events','event','calendar','culture','article','login','register','dashboard','profile','profile-edit','event-form','post-form','participants','post','status']
def data(path):
    return f'data:{"image/svg+xml" if path.endswith(".svg") else "image/png"};base64,{base64.b64encode(open(R + path, "rb").read()).decode()}'
css = ''.join(open(R + 'css/' + f).read() for f in ('tokens.css', 'components.css', 'pages.css'))
css = re.sub(r'\.\./(images/[\w/.-]+)', lambda m: data(m.group(1)), css)
views, demo = '', ''
for n in pages:
    h = open(R + n + '.html').read()
    views += f'<div class="view page" data-view="{n}" hidden>{re.search(r"<main id=.main. class=.page.>(.*?)</main>", h, re.S).group(1)}</div>'
    if n == 'calendar': demo = re.search(r'<script>const DEMO=.*?</script>', h, re.S).group(0)
h = open(R + 'index.html').read()
out = re.sub(r'<main id="main" class="page">.*?</main>', lambda m: '<main id="main" style="flex:1 0 auto;display:grid">' + views + '</main>', h, flags=re.S)
out = re.sub(r'<link rel="stylesheet" href="css/[^>]+>', '', out)
out = re.sub(r'<script src="js/[^>]+></script>', '', out)
out = out.replace('</head>', '<style>' + css + '.view[hidden]{display:none}</style></head>').replace('initial-scale=1"', 'initial-scale=1, viewport-fit=cover"')
js = lambda f: '<script>' + open(R + 'js/' + f).read().replace('</script', '<\\/script') + '</script>'
route = """<script>(function(){const V=[...document.querySelectorAll('[data-view]')],N=[...document.querySelectorAll('.capsule')];
function go(){const h=location.hash.slice(1)||'index';const t=V.find(v=>v.dataset.view===h)||V.find(v=>v.dataset.view==='status');V.forEach(v=>v.hidden=v!==t);
N.forEach(a=>a.classList.toggle('is-active',a.getAttribute('href')==='#'+t.dataset.view));
document.querySelector('.taskbar__task').textContent='Сейчас открыто: '+(t.querySelector('h1')?.textContent||'AKARI');scrollTo(0,0);dispatchEvent(new Event('resize'));
document.querySelectorAll('.capsules.is-open').forEach(n=>n.classList.remove('is-open'));t.querySelectorAll('.reveal').forEach(e=>e.classList.add('is-in'));}
addEventListener('hashchange',go);go();})();</script>"""
out = out.replace('</body>', route + js('vendor/jquery.min.js') + js('site.js') + demo + js('validate.js') + js('calendar.js') + js('lantern.js') + '</body>')
out = re.sub(r'href="(%s)\.html"' % '|'.join(pages), r'href="#\1"', out)
out = re.sub(r'(src|data-shot)="(images/[\w/.-]+)"', lambda m: f'{m.group(1)}="{data(m.group(2))}"', out)
out = re.sub(r'href="#"', 'href="#communities"', out)
open(os.path.join(ROOT, 'design/akari-prototype.html'), 'w').write(out)
print(round(len(out) / 1e6, 2), 'MB')
