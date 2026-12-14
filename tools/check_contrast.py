#!/usr/bin/env python3
"""WCAG contrast for the token pairs the interface really uses. Glossy fills are sampled across the band
behind the text (30-70% of the height), and the worst value counts. Run: python3 tools/check_contrast.py"""
import os, re, sys
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../src/Meetings/wwwroot/css/tokens.css'); css = open(R).read()
var = dict(re.findall(r'--([\w-]+):\s*(#[0-9a-fA-F]{3,8})', css))
rgb = lambda h: tuple(int(h[i:i+2], 16) for i in (1, 3, 5))
def lum(c):
    f = lambda v: v/12.92 if (v := v/255) <= .03928 else ((v+.055)/1.055)**2.4
    return .2126*f(c[0]) + .7152*f(c[1]) + .0722*f(c[2])
def ratio(a, b):
    x, y = sorted((lum(a), lum(b)), reverse=True); return (x+.05)/(y+.05)
def stops(name):
    g = re.search(rf'--{name}: linear-gradient\(180deg, (.*?)\);', css).group(1)
    return [(int(p)/100, rgb(h)) for h, p in re.findall(r'(#[0-9a-fA-F]{6}) (\d+)%', g)]
def at(st, t):
    for (a, ca), (b, cb) in zip(st, st[1:]):
        if a <= t <= b:
            k = (t-a)/(b-a or 1); return tuple(ca[i]+(cb[i]-ca[i])*k for i in range(3))
    return st[-1][1]
fail = 0
def report(label, val, need):
    global fail
    bad = val < need; fail += bad
    print(f'{"FAIL" if bad else "ok  "} {val:5.2f} (need {need}) {label}')
for name, text, label in [('gloss-peri','#ffffff','white on periwinkle button/capsule/bar'),('gloss-pink','#ffffff','white on pink button/bar'),('gloss-ice','#16162a','ink on ice button'),('chrome','#16162a','ink on chrome bar/taskbar')]:
    st = stops(name); report(label, min(ratio(rgb(text), at(st, t/100)) for t in range(30, 71, 2)), 4.5)
v = lambda n: rgb(var[n])
for fg, bg, need in [('text','graphite-950',4.5),('text','graphite-800',4.5),('text-dim','graphite-800',4.5),('text-faint','graphite-800',4.5),('text-faint','graphite-950',4.5),('ice','graphite-800',4.5),('mint','graphite-950',4.5),('acid','graphite-950',4.5)]:
    report(f'{fg} on {bg}', ratio(v(fg), v(bg)), need)
for hexc, bg, label in [('#5b5470','#fff4e0','faint on ticket paper'),('#6c6480','#fff4e0','faint on note paper'),('#7a1a52','#fff4e0','link on paper')]:
    report(label, ratio(rgb(hexc), rgb(bg)), 4.5)
for name, c in re.findall(r'new\("([^"]+)", "[^"]+", "\w+", "(#[0-9a-f]{6})"', open(os.path.join(os.path.dirname(R), '../../Models/Categories.cs')).read()):
    report(f'ink on category tag {name}', ratio(rgb('#0d0d1a'), rgb(c)), 4.5)
report('focus ring acid on graphite', ratio(v('acid'), v('graphite-950')), 3)
print(fail, 'failed'); sys.exit(1 if fail else 0)
