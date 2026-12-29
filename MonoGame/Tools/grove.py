"""Draws the map of the sacred grove for the game: wheels, roads, medallions and glow, after ChatGPT's drawings in art/concepts/T-005/.
Shapes and colours follow the drawing code inside Grove-and-smithy.html there. Places come from Core/Oak/tree.json, emblems from Symbols/large.png.
Run from the MonoGame folder with Pillow and numpy installed, after tree.py and symbols.py: python Tools/grove.py
Everything it writes to Game/Assets/Oak/Grove can be made again."""
import json, math
from pathlib import Path
import numpy as np
from PIL import Image

tree = json.loads(Path('Core/Oak/tree.json').read_text()); N = {n['id']: n for n in tree['nodes']}
art = Path('Game/Assets/Oak'); out = art / 'Grove'; out.mkdir(parents=True, exist_ok=True)
X, Y, SIZE = 424, 364, .6    # As in tree.py.
WIDE, HIGH = 850, 720        # The map ends where the panel begins.
RING = ['River', 'Forge', 'Song', 'Graves', 'Hive', 'Storm']
TINT = {r['name']: r['tint'] for r in tree['regions']}
rgb = lambda h: [int(h[i:i + 2], 16) for i in (1, 3, 5)]
GOLD, PATINA, BONE, EMBER, IRON = map(rgb, ('#ecc17c', '#8cdbc3', '#f5e5bf', '#f09b6e', '#0b1314'))
LIGHT = ['#a76b36', '#ffe5ab', '#c58b4c', '#81502c', '#f9d697']; DULL = ['#66462e', '#ceab70', '#89562f', '#4d3e2d', '#967a50']

class Sheet:
    """A transparent picture. Shapes are given by their distance to every pixel, so that all edges are smooth."""
    def __init__(s, w, h): s.w, s.h, s.a = w, h, np.zeros((h, w, 4))
    def box(s, x0, y0, x1, y1):
        x0, y0, x1, y1 = max(0, int(x0)), max(0, int(y0)), min(s.w, int(x1) + 1), min(s.h, int(y1) + 1)
        gy, gx = np.mgrid[y0:y1, x0:x1]; return (slice(y0, y1), slice(x0, x1)), gx + .5, gy + .5
    def lay(s, part, cover, colour, alpha=1):
        k = np.clip(cover, 0, 1)[..., None] * alpha; c = np.asarray(colour, float) / 255
        s.a[part] = np.concatenate([c * k, k], 2) + s.a[part] * (1 - k)
    def disc(s, x, y, r, colour, alpha=1, metal=None):
        part, gx, gy = s.box(x - r - 1, y - r - 1, x + r + 1, y + r + 1)
        s.lay(part, r + .5 - np.hypot(gx - x, gy - y), s.metal(gx, gy, x, y, r, metal) if metal else colour, alpha)
    def ring(s, x, y, r, w, colour, alpha=1, metal=None):
        part, gx, gy = s.box(x - r - w, y - r - w, x + r + w, y + r + w)
        s.lay(part, (w + 1) / 2 - abs(np.hypot(gx - x, gy - y) - r), s.metal(gx, gy, x, y, r, metal) if metal else colour, alpha * min(1, w))
    def rhomb(s, x, y, r, colour, alpha=1, w=0, metal=None):
        part, gx, gy = s.box(x - r - 2, y - r - 2, x + r + 2, y + r + 2); d = (abs(gx - x) + abs(gy - y) - r) / math.sqrt(2)
        s.lay(part, (w + 1) / 2 - abs(d) if w else .5 - d, s.metal(gx, gy, x, y, r, metal) if metal else colour, alpha)
    def path(s, points, w, colour, alpha=1):
        p = np.asarray(points, float); part, gx, gy = s.box(p[:, 0].min() - w - 1, p[:, 1].min() - w - 1, p[:, 0].max() + w + 1, p[:, 1].max() + w + 1)
        d = np.full(gx.shape, 1e9)
        for (ax, ay), (bx, by) in zip(p, p[1:]):
            ux, uy = bx - ax, by - ay; k = np.clip(((gx - ax) * ux + (gy - ay) * uy) / max(1e-9, ux * ux + uy * uy), 0, 1)
            d = np.minimum(d, np.hypot(gx - ax - k * ux, gy - ay - k * uy))
        s.lay(part, (w + 1) / 2 - d, colour, alpha * min(1, w))
    def glow(s, x, y, r, colour, alpha):
        part, gx, gy = s.box(x - r, y - r, x + r, y + r); s.lay(part, np.clip(1 - np.hypot(gx - x, gy - y) / r, 0, 1) ** 1.6, colour, alpha)
    @staticmethod
    def metal(gx, gy, x, y, r, stops):
        k = np.clip(((gx - x) + (gy - y)) / (4 * r) + .5, 0, 1) * (len(stops) - 1); c = np.array([rgb(h) for h in stops], float)
        i = np.minimum(k.astype(int), len(stops) - 2); f = (k - i)[..., None]; return c[i] * (1 - f) + c[i + 1] * f
    def save(s, name):
        a = s.a[..., 3:]; c = np.where(a > 0, s.a[..., :3] / np.maximum(a, 1e-6), 0)
        Image.fromarray((np.concatenate([c, a], 2) * 255 + .5).astype('uint8'), 'RGBA').save(out / name, optimize=True)

def turn(x, y, k):
    a = -k * math.pi / 3; return X + SIZE * (x * math.cos(a) - y * math.sin(a)), Y + SIZE * (x * math.sin(a) + y * math.cos(a))
def bend(a, b, c, d, n=28): return [tuple((1 - t) ** 3 * p + 3 * (1 - t) ** 2 * t * q + 3 * (1 - t) * t * t * r + t ** 3 * s for p, q, r, s in zip(a, b, c, d)) for t in (i / n for i in range(n + 1))]
def arc(x, y, r, a, b, n=24): return [(x + r * math.cos(a + (b - a) * i / n), y + r * math.sin(a + (b - a) * i / n)) for i in range(n + 1)]
at = lambda i: (N[i]['x'], N[i]['y'])

# The eighteen wheels: middle, radius, and the side on which the road comes in. The same numbers as in tree.py, in units of the drawing.
PLACES = [(468, 114, 66, -90), (468, -114, 66, 90), (271, 0, 53, 0)]
wheels = {}
for n in tree['nodes']:
    if n['kind'] != 'Named': continue
    k = RING.index(n['branch']); cx, cy, r, face = min(PLACES, key=lambda p: math.dist(at(n['id']), turn(p[0] + p[2] * math.cos(math.radians(p[3] + 180)), p[1] + p[2] * math.sin(math.radians(p[3] + 180)), k)))
    wheels[n['id']] = (*turn(cx, cy, k), r * SIZE, math.radians(face) - k * math.pi / 3, n['branch'])

def road(a, b):
    """The way from one step to the next, as the drawing has it."""
    ids = {a, b}; k = RING.index(N[a]['branch'].split(' and ')[0]); U = lambda x, y, r=None: turn(x, y, k if r is None else r)
    for w, (cx, cy, r, face, _) in wheels.items():
        own = [i for i in (a, b) if i[:len(w)] == w and i[len(w):] in ('', '1', '2', '3', '4')]
        if len(own) == 2:
            u, v = (math.atan2(at(i)[1] - cy, at(i)[0] - cx) for i in (a, b)); d = (v - u + math.pi) % (2 * math.pi) - math.pi
            return arc(cx, cy, r, u, u + d)
        if own:
            u = math.atan2(at(own[0])[1] - cy, at(own[0])[0] - cx); d = (u - face + math.pi) % (2 * math.pi) - math.pi
            return [at((ids - {own[0]}).pop())] + arc(cx, cy, r, face, face + d)
    name = lambda i: i.split('.')[-1]; kinds = {N[a]['kind'], N[b]['kind']}
    if 'Crossing' in kinds:
        c, s = (a, b) if N[a]['kind'] == 'Crossing' else (b, a); k = RING.index(N[s]['branch']); side = 1 if math.dist(turn(370, 0, k + .5), at(c)) < 3 else -1
        # It leaves the road squarely and meets the crossing squarely, so that six of them make one great ring.
        q = turn(370, 0, k + side * .5); m = math.pi / 6; bx, by = 370 * math.cos(m), -side * 370 * math.sin(m); tx, ty = math.sin(m), side * math.cos(m)
        return bend(at(s), turn(408, -side * 95, k), turn(bx + 78 * tx, by + 78 * ty, k), at(c))
    one = {name(a), name(b)}
    for petal, side in (('road4', 1), ('dash', -1)):
        if one == {petal, 'road3'}: return bend(U(349, 0), U(345, side * 52), U(318, side * 97), U(266, side * 97))
        if one == {petal, 'fork'}: return bend(U(266, side * 97), U(212, side * 97), U(212, 0), U(154, 0))
    for key in ('open', 'shut'):
        if one == {key, 'fork'}: s = -1 if key == 'open' else 1; return bend(U(154, 0), U(158, s * 20), U(172, s * 36), U(166, s * 58))
    if name(a) == name(b) == 'inner':
        u, v = (math.atan2(at(i)[1] - Y, at(i)[0] - X) for i in (a, b)); d = (v - u + math.pi) % (2 * math.pi) - math.pi; return arc(X, Y, 83 * SIZE, u, u + d)
    return [at(a), at(b)]
links = [(n['id'], b, road(n['id'], b)) for n in tree['nodes'] for b in n['links']]

# ---- The map, with nothing learned.
m = Sheet(WIDE, HIGH)
for k, r in enumerate(RING):
    m.glow(*turn(330, 0, k), 205, TINT[r], .15)
    for side in (-1, 1):
        # The scale behind the wheels, and the two lines between the regions.
        a, b = (-k * math.pi / 3 + side * math.radians(d) for d in (7.5, 26)); m.path(arc(X, Y, 557 * SIZE, a, b), .8, TINT[r], .42)
        for i in range(25):
            u = a + (b - a) * i / 24; h = 9 if i % 6 == 0 else 4; m.path([(X + q * math.cos(u), Y + q * math.sin(u)) for q in (557 * SIZE, 557 * SIZE + h)], .8, TINT[r], .42)
        m.path(bend(turn(425, side * 5, k + .5), turn(470, side * 6, k + .5), turn(520, side * 9, k + .5), turn(566, side * 17, k + .5)), .8, rgb('#a47243'), .5)
    m.rhomb(*turn(512, 0, k + .5), 3.5, rgb('#a47243'), .7)
r = 83 * SIZE; m.disc(X, Y, r, IRON, .8); m.ring(X, Y, r * .84, .8, GOLD, .35)
for i in range(60):
    u = i * math.pi / 30; m.path([(X + q * math.cos(u), Y + q * math.sin(u)) for q in (r * (.62 if i % 10 == 0 else .72 if i % 5 == 0 else .77), r * .82)], .7, GOLD, .28)
for cx, cy, r, face, name in wheels.values():
    t = np.array(TINT[name]); m.glow(cx, cy, r * 1.55, t, .22); m.disc(cx, cy, r + 3.5, IRON, .9)
    part, gx, gy = m.box(cx - r, cy - r, cx + r, cy + r); d = np.hypot(gx - cx, gy - cy); u = np.arctan2(gy - cy, gx - cx)
    m.lay(part, r + .5 - d, t, .13 + .34 * np.sin(u + math.pi / 4)[..., None] ** 2)
    m.disc(cx, cy, r * .6, IRON, .72); m.ring(cx, cy, r * .6, .8, t, .5); m.ring(cx, cy, r * .83, .7, t, .4)
    for i in range(48):
        u = i * math.pi / 24; m.path([(cx + q * math.cos(u), cy + q * math.sin(u)) for q in (r * (.7 if i % 12 == 0 else .75 if i % 4 == 0 else .8), r * .87)], .7, t, .45)
    m.ring(cx, cy, r, 6, rgb('#0e1111')); m.ring(cx, cy, r, 3.4, rgb('#82603c')); m.ring(cx, cy, r, 1.1, rgb('#dfb577'))
def lay_road(s, p, state, dx=0, dy=0):
    p = [(x - dx, y - dy) for x, y in p]
    if state == 'lit': s.path(p, 11, PATINA, .12); s.path(p, 7, PATINA, .13)
    if state == 'ahead': s.path(p, 10, GOLD, .16)
    under, over, w = {'plain': ('#78593b', '#cfa66b', 1.1), 'lit': ('#3e897d', '#a1f2cf', 1.9), 'ahead': ('#b07a3c', '#ffe0a0', 1.8)}[state]
    s.path(p, 6.4, rgb('#0b0f10')); s.path(p, 3.8, rgb(under)); s.path(p, w, rgb(over))
for a, b, p in links:
    if 'Gate' not in (N[a]['kind'], N[b]['kind']) and not any(a[:len(w)] == w and b[:len(w)] == w for w in wheels): lay_road(m, p, 'plain')
m.save('map.png')

# ---- Every road once more: learned, about to be learned, and as it is. The last is needed only for the gates, whose roads are closed unless one begins there.
M = 7; boxes = []; x = y = tall = 0; ATLAS = 640
for a, b, p in links:
    x0, y0 = (int(min(q[i] for q in p)) - M for i in (0, 1)); w, h = (int(max(q[i] for q in p)) + M + 1 - o for i, o in ((0, x0), (1, y0))); boxes.append([a, b, x0, y0, w, h, p])
order = sorted(boxes, key=lambda b: -b[5]); place = {}
for b in order:
    if x + b[4] > ATLAS: x, y, tall = 0, y + tall, 0
    place[b[0], b[1]] = (x, y); x += b[4]; tall = max(tall, b[5])
deep = y + tall; lanes = Sheet(ATLAS, deep * 3)
for i, state in enumerate(('lit', 'ahead', 'plain')):
    for a, b, x0, y0, w, h, p in boxes:
        if state == 'plain' and N[a]['kind'] != 'Gate': continue
        u, v = place[a, b]; one = Sheet(w, h); lay_road(one, p, state, x0, y0); lanes.a[v + i * deep:v + i * deep + h, u:u + w] = one.a
lanes.save('roads.png')

# ---- Medallions. A column for each kind, a row for each state. The two last rows are white and get the colour of the region in the game.
KINDS = {'Gate': 17, 'Road': 8, 'Small': 7, 'Dash': 15, 'Named': 15, 'Keystone': 17, 'Crossing': 19}; C = 64
ROWS = ['plain', 'near', 'own', 'locked', 'tint', 'focus']; s = Sheet(C * len(KINDS), C * len(ROWS))
for i, (kind, r) in enumerate(KINDS.items()):
    for j, state in enumerate(ROWS):
        x, y = C * i + C / 2, C * j + C / 2; one = Sheet(C, C); c = C / 2
        if state == 'tint':
            if kind in ('Gate', 'Named', 'Keystone'):
                for q in range(4):
                    dx, dy = [(1, 0), (0, 1), (-1, 0), (0, -1)][q]; e = r + 4.5; one.path([(c + dx * (e - 2.5) - dy * 4, c + dy * (e - 2.5) + dx * 4), (c + dx * (e + 1.5), c + dy * (e + 1.5)), (c + dx * (e - 2.5) + dy * 4, c + dy * (e - 2.5) - dx * 4)], 1.2, [255] * 3)
            if kind in ('Gate', 'Dash', 'Named', 'Keystone'): one.ring(c, c, r - 3.6, .9, [255] * 3, .75)
            if kind == 'Small': one.disc(c, c, 2.3, [255] * 3)
            if kind == 'Road': one.rhomb(c, c, 3.8, [255] * 3, w=1.1); one.disc(c, c, .7, [255] * 3)
            if kind == 'Crossing': one.rhomb(c, c, r - 4.5, [255] * 3, .6, w=.9)
            if kind == 'Gate':
                g = lambda *p: one.path([(c + u * .62, c + .6 + v * .62) for u, v in p], 1.5, [255] * 3)
                g((-13, 11), (13, 11)); g((-10, 11), (-10, -4), (0, -13), (10, -4), (10, 11)); g((-5, 11), (-5, -2), (0, -6), (5, -2), (5, 11)); g((-14, -4), (0, -16), (14, -4))
        elif state == 'focus':
            e = r + (6 if r < 12 else 8 if kind != 'Crossing' else 7)
            if kind == 'Crossing': one.rhomb(c, c, e, BONE, w=1.4)
            else: one.ring(c, c, e, 1.4, BONE)
            for dx, dy in ((1, 0), (0, 1), (-1, 0), (0, -1)): one.rhomb(c + dx * e, c + dy * e, 4, IRON); one.rhomb(c + dx * e, c + dy * e, 3.6, BONE, w=1.1)
        else:
            stops = DULL if state == 'plain' else LIGHT; fill = rgb({'plain': '#111b1c', 'near': '#141f1f', 'own': '#16352f', 'locked': '#311d1e'}[state])
            shine = {'plain': None, 'near': (rgb('#d99842'), .32), 'own': (rgb('#46c9a9'), .42), 'locked': (rgb('#8c3c28'), .3)}[state]
            if shine: one.glow(c, c, min(C / 2, r * 2), *shine)
            if kind == 'Crossing':
                one.rhomb(c, c + 1.5, r + 3, rgb('#060908'), .9); one.rhomb(c, c, r + 1, None, metal=LIGHT); one.rhomb(c, c, r - 2.2, fill if state != 'plain' else rgb('#2a1c12')); one.rhomb(c, c, r - 2.2, rgb('#0c1012'), w=1.2)
                for dx, dy in ((1, 0), (0, 1), (-1, 0), (0, -1)): one.rhomb(c + dx * (r + 1), c + dy * (r + 1), 2.4, rgb('#ffe5ab') if state != 'own' else PATINA)
            else:
                rim = 2.8 if r > 12 else 1.9
                one.disc(c, c + 1.5, r + 1.6, rgb('#060908'), .92); one.disc(c, c, r, None, metal=stops); one.disc(c, c, r - rim, rgb('#0c1012')); one.disc(c, c, r - rim - .7, fill)
            if state == 'own' and kind not in ('Gate', 'Road', 'Small'): one.ring(c, c, r - 3.6, 1.3, PATINA, .9) if kind != 'Crossing' else one.rhomb(c, c, r - 4.5, PATINA, .9, w=1.2)
            if state == 'locked' and kind == 'Keystone': one.ring(c, c, r - 3.6, 1, EMBER, .8)
        s.a[C * j:C * j + C, C * i:C * i + C] = one.a
s.save('medals.png')

# ---- The emblem in the middle of every wheel, white.
ids = json.loads((art / 'Symbols/symbols.json').read_text())['ids']; large = Image.open(art / 'Symbols/large.png').getchannel('A'); E = 48
sheet = Image.new('RGBA', (E * len(wheels), E))
for i, (w, (cx, cy, r, *_)) in enumerate(wheels.items()):
    size = round(r * 1.0); k = ids.index(w); a = large.crop((k * 64, 0, k * 64 + 64, 64)).resize((size, size), Image.LANCZOS)
    sheet.paste(Image.merge('RGBA', [Image.new('L', a.size, 255)] * 3 + [a]), (E * i + (E - size) // 2, (E - size) // 2))
sheet.save(out / 'emblems.png', optimize=True)

line = lambda v: json.dumps(v, ensure_ascii=False)
(out / 'grove.json').write_text('{\n "kinds": ' + line(list(KINDS)) + f',\n "deep": {deep},\n "wheels": [\n' + ',\n'.join('  ' + line({'id': w, 'x': round(v[0]), 'y': round(v[1])}) for w, v in wheels.items())
    + '\n ],\n "roads": [\n' + ',\n'.join('  ' + line({'a': a, 'b': b, 'at': [x0, y0], 'from': [*place[a, b], w, h]}) for a, b, x0, y0, w, h, _ in boxes) + '\n ]\n}\n')
print(len(wheels), 'wheels,', len(links), 'roads, atlas', ATLAS, 'x', deep * 3, [f'{f.name} {f.stat().st_size // 1024} KB' for f in sorted(out.iterdir())])
