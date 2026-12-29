"""Builds the lasting tree of the game, Core/Oak/tree.json, from the approved list of 150 steps.
Run from any folder: python3 -I MonoGame/Tools/tree.py
The list is design/ideas/T-006/steps.json, written by make.py beside it. Change a step or a number there, run both, and the map, the list and the game agree.
"""
import json, math, pathlib
root = pathlib.Path(__file__).resolve().parents[2]
D = json.loads((root / 'design/ideas/T-006/steps.json').read_text())
# The middle of the map on the screen of 1280 x 720, and the size of one unit of ChatGPT's drawing.
X, Y, SIZE = 430, 393, .55
RING = ['River', 'Forge', 'Song', 'Graves', 'Hive', 'Storm']
TINT = {'Song': [201, 168, 224], 'Forge': [232, 154, 104], 'River': [124, 195, 230], 'Storm': [227, 210, 122], 'Hive': [238, 176, 82], 'Graves': [152, 192, 140]}
KIND = {'gate': 'Gate', 'road': 'Road', 'dash': 'Dash', 'small': 'Small', 'named': 'Named', 'keystone': 'Keystone', 'crossing': 'Crossing'}
# What a step needs, in the words of Grove.cs: every group, by any one of its entries.
NEED = {'wave': [['#wave']], 'melee': [['#melee']], 'impact': [['#impact']], 'projectile': [['#projectile']], 'minion': [['#minion']], 'zone': [['#zone']], 'curse': [['curse']], 'mark': [['mark']],
        'push': [['push']], 'burn': [['burn']], 'poison': [['poison']], 'puddle': [['puddle', '@river.dash']], 'stun': [['stun', '#impact', '#wave']], 'shock': [['shock']], 'wound': [['burn', 'poison', 'bleed']],
        'wave+curse': [['#wave'], ['curse']], 'push+zone': [['push'], ['#zone']], 'burn+wet': [['burn'], ['wet', '@river.open']], 'projectile+wet': [['#projectile'], ['wet', '@river.open']], 'wave+impact': [['#wave'], ['#impact']],
        'slow': [['>2.5']], 'fast': [['<1.5']], 'ticks': [['#minion', 'hearth']], 'hearth': [['hearth']]}
NEEDS = {'graves.candle3': [['curse'], ['=wake', '@graves.open']]}
WORDS = {'#wave': 'a singing or drumming weapon', '#melee': 'a close weapon', '#impact': 'a heavy weapon', '#minion': 'a weapon with helpers', '#projectile': 'a weapon that shoots or throws', '#zone': 'something that stays on the ground',
         'mark': 'something that marks', 'puddle': 'something that leaves puddles', 'push': 'something that shoves', 'shock': 'something that shocks', 'burn': 'something that burns', 'wet': 'something that wets', 'poison': 'something that poisons',
         'stun': 'something that staggers', 'hearth': 'a fire on the ground', 'curse': 'something that curses', '>2.5': 'a slow weapon', '<1.5': 'a fast weapon'}
# Steps that only change a number. The rest is done by a rule in the code, under the number the step had in the old tree.
STATS = {'river.current1': {'push': .5}}
DEED = {'song': 'night.vele', 'forge': 'teutonic.master', 'river': 'night.zaltys', 'storm': 'livonian.marshal', 'hive': 'night.kaukas', 'graves': 'night.wraith'}

def turn(x, y, k):
    a = -k * math.pi / 3
    return x * math.cos(a) - y * math.sin(a), x * math.sin(a) + y * math.cos(a)
at = {}
for k, r in enumerate(RING):
    p = r.lower() + '.'
    for i, x, y in [('gate', 540, 0), ('road1', 474, 0), ('road2', 408, 0), ('road3', 349, 0), ('road4', 266, 97), ('dash', 266, -97), ('fork', 154, 0), ('inner', 83, 0), ('open', 166, -58), ('shut', 166, 58)]: at[p + i] = turn(x, y, k)
    for w, (cx, cy, size, face) in zip(D['regions'][r]['wheels'], [(468, 114, 66, -90), (468, -114, 66, 90), (271, 0, 53, 0)]):
        for j, d in [('1', 36), ('2', 108), ('', 180), ('3', -108), ('4', -36)]:
            a = math.radians(face + d); at[p + w.lower() + j] = turn(cx + size * math.cos(a), cy + size * math.sin(a), k)
    i = f'{r}-{RING[(k + 1) % 6]}'.lower(); at[i] = turn(370, 0, k + .5)
place = lambda q: (round(X + q[0] * SIZE), round(Y + q[1] * SIZE))

nodes = []
for s in D['steps']:
    i, kind = s['id'], KIND[s['kind']]; effect, _, cost = s['effect'].partition(' **Price:** ')
    x, y = place(at[i])
    n = {'id': i, 'name': s['name'], 'kind': kind, 'branch': s['region'], 'effect': effect}
    if s.get('wheel'): n['wheel'] = s['wheel']
    if kind == 'Crossing': n['branch'] = f"{s['region']} and {s['other']}"
    if kind == 'Road': n['effect'] = 'A little more of one thing. Choose which.'
    if cost: n['cost'] = cost[0].upper() + cost[1:]
    if i in NEEDS or s['need'] in NEED: n['needs'] = NEEDS.get(i) or NEED[s['need']]
    if i in STATS: n['stats'] = STATS[i]
    elif s.get('old'): n['rule'] = s['old']
    elif kind not in ('Gate', 'Road'): n['soon'] = True
    if kind == 'Keystone': n['rival'] = i.replace('.open', '.shut') if i.endswith('.open') else i.replace('.shut', '.open')
    if s.get('deed'): n['deed'] = {'enemy': DEED[i.split('.')[0]], 'text': s['deed']}
    n['links'] = [b for a, b in D['links'] if a == i]; n['x'], n['y'] = x, y
    nodes.append(n)
head = {'points': 40, 'keystones': 2, 'thirdFrom': 25, 'price': 65, 'pricePower': 1.68, 'priceStep': 50, 'road': 2, 'old': {'price': 50, 'growth': 12, 'power': 1.5}}
line = lambda v: json.dumps(v, ensure_ascii=False)
regions = []
for k, r in enumerate(RING):
    x, y = place(turn(540, 0, k)); regions.append({'name': r, 'x': x + (47 if k == 0 else -49 if k == 3 else 0), 'y': y + (-24 if k in (1, 2) else 26 if k in (4, 5) else 0), 'tint': TINT[r]})
text = '{\n' + ''.join(f'  {line(k)}: {line(v)},\n' for k, v in head.items())
text += '  "regions": [\n' + ',\n'.join('    ' + line(r) for r in regions) + '\n  ],\n'
text += '  "kinds": {\n' + ',\n'.join(f'    {line(k)}: {line(v)}' for k, v in WORDS.items()) + '\n  },\n'
text += '  "nodes": [\n' + ',\n'.join('    ' + line(n) for n in nodes) + '\n  ]\n}\n'
out = root / 'MonoGame/Core/Oak/tree.json'; out.write_text(text)

# ---- A look at the result, without the game.
ids = {n['id'] for n in nodes}
assert len(nodes) == 156 and all(b in ids for n in nodes for b in n['links'])
B = json.loads((root / 'MonoGame/Core/Oak/balance.json').read_text()); F = json.loads((root / 'MonoGame/Core/Oak/rules.json').read_text())['skills']
def sources(e):
    if e[0] == '#': return [f for f in F if e[1:] in f['tags']]
    if e[0] == '=': return [s for s in B['supports'] if s['id'] == e[1:]]
    if e[0] == '@': return [i for i in ids if i == e[1:]]
    if e[0] in '<>': return [s for s in B['skills'] if (s['period'] >= float(e[1:]) if e[0] == '>' else s['period'] <= float(e[1:]))]
    return [f for f in F if e in f['facts']] + [s for s in B['supports'] if e in s['gives']]
for n in nodes:
    for g in n.get('needs', []):
        assert g[0] in WORDS or g[0][0] in '=@', (n['id'], g)
        for e in g: assert sources(e), (n['id'], e)
assert all(any(e['id'] == d for e in B['enemies']) for d in DEED.values())
gaps = sorted((math.dist((a['x'], a['y']), (b['x'], b['y'])), a['id'], b['id']) for k, a in enumerate(nodes) for b in nodes[:k])
works = [n for n in nodes if n['kind'] != 'Gate' and not n.get('soon')]
print(len(nodes), 'steps and gates,', len(works), 'work now. Nearest two:', gaps[0], ' x', min(n['x'] for n in nodes), max(n['x'] for n in nodes), ' y', min(n['y'] for n in nodes), max(n['y'] for n in nodes))
