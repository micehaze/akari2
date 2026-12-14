#!/usr/bin/env python3
"""Art for the content added by Database/05_countries.sql (China and India).
Reuses the poster engine from gen_assets.py without re-running its seed. Run: python3 tools/gen_country_assets.py"""
import os
HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, 'gen_assets.py'), encoding='utf-8').read()
ns = {'__file__': os.path.join(HERE, 'gen_assets.py')}
exec(src[:src.index('COMM = [')], ns)
PAL, art, save = ns['PAL'], ns['art'], ns['save']
PAL['China'] = ['#ff4a2e', '#ffd9c7', '#1f3cff', '#ffc53d', '#170a24']
PAL['India'] = ['#ff8a3d', '#7a5cff', '#ff3d7f', '#ffe9c7', '#160d2b']
for n, (country, motif) in {10: ('China', 'checker'), 11: ('India', 'burst')}.items():
    save(f'covers/c{n}.svg', art(100 + n, country, 1200, 560, motif))
    for g in range(1, 7):
        save(f'gallery/c{n}_{g}.svg', art(1000 + n * 10 + g, country, 800, 600))
for n, (country, motif) in {17: ('China', 'checker'), 18: ('China', 'lantern'), 19: ('India', 'waves'), 20: ('India', 'eye'), 21: ('India', 'orbs')}.items():
    save(f'events/e{n}.svg', art(500 + n, country, 600, 800, motif))
for n, (country, motif) in {11: ('India', 'eye'), 12: ('India', 'lantern'), 13: ('India', 'waves'), 14: ('China', 'checker')}.items():
    save(f'culture/a{n}.svg', art(700 + n, country, 900, 1100, motif))
print('country art ok')
