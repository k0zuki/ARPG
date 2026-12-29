"""Builds the lasting tree of the game, Core/Oak/tree.json, from the approved list of 150 steps.
Run from any folder: python3 -I MonoGame/Tools/tree.py
The list is design/ideas/T-006/steps.json, written by make.py beside it. Change a step or a number there, run both, and the map, the list and the game agree.
"""
import json, math, pathlib
root = pathlib.Path(__file__).resolve().parents[2]
D = json.loads((root / 'design/ideas/T-006/steps.json').read_text())
# The middle of the map on the screen of 1280 x 720, and the size of one unit of ChatGPT's drawing.
X, Y, SIZE = 424, 364, .6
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
STATS = {'river.current1': {'push': .5}, 'graves.shut': {'dash': 1, 'frail': 50}}
# Steps that change a number under a condition. What each word means stands in Core/Oak/Steps.cs. Limits are seconds, tiles or percent, whatever the condition counts.
def boon(gives, amount, when='', limit=0, range=0, count=0): return {k: v for k, v in dict(gives=gives, amount=amount, when=when, limit=limit, range=range, count=count).items() if v or k in ('gives', 'amount')}
BOONS = {
    'river.ford2': [boon('power', 6, 'wet')], 'river.current3': [boon('power', 15, 'strode', limit=6)], 'river.rain1': [boon('tiles', 1, 'water')],
    'forge.horn1': [boon('power', 6, 'crowded', range=3, count=3)], 'forge.horn2': [boon('power', 8, 'unhurt')], 'forge.horn3': [boon('speed', 6, 'still', limit=1)], 'forge.horn4': [boon('area', 6, 'healthy', limit=80)],
    'forge.breaker1': [boon('stagger', 25, 'shield')], 'forge.breaker2': [boon('seam', 10)], 'forge.breaker4': [boon('reach', 4, 'melee')],
    'song.voice1': [boon('reach', 4, 'wave')], 'song.voice2': [boon('audience', 15, count=3)], 'song.voice4': [boon('reach', 15, 'unwatched', range=2)],
    'song.rhythm1': [boon('stagger', 15, 'rested', limit=3)], 'song.rhythm2': [boon('power', 20, 'nth', count=4)], 'song.rhythm3': [boon('power', 6, 'slow', limit=2.5)], 'song.rhythm4': [boon('area', 20, 'starved', limit=2)],
    'song.choir3': [boon('sooner', .2, count=5)],
    'graves.eye3': [boon('power', 8, 'hurt', limit=50)], 'graves.eye': [boon('grudge', 2, range=3)], 'graves.shut': [boon('power', 25)],
    'hive.hearth2': [boon('power', 6, 'zone')], 'hive.hearth3': [boon('power', 8, 'dying', limit=33.333)], 'hive-storm': [boon('power', 10, 'wounded')],
    'storm.arrow1': [boon('stagger', 25, 'flown', limit=6)], 'storm.arrow2': [boon('power', 8, 'alone', range=2)], 'storm.arrow3': [boon('power', 10, 'poised')], 'storm.arrow': [boon('power', 30, 'close', range=2)],
    'storm.feather2': [boon('speed', 10, 'dashed', limit=2)], 'storm.feather3': [boon('flight', 15)], 'storm.lightning3': [boon('power', 6, 'fast', limit=1.5)],
    'storm.open': [boon('speed', 15, 'walking'), boon('reach', -20, 'walking')],
    'forge.dash': [boon('brisk', 20, limit=1)], 'song.dash': [boon('heels', 20, range=1.5)], 'graves.dash': [boon('lure', .6, range=4)], 'hive.dash': [boon('smoke', .5, range=4)], 'storm.dash': [boon('spark', .25)]}
# Steps that do what a step of the old tree did, under a new name.
RULES = {'river.dash': '27'}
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
    if i in BOONS: n['boons'] = BOONS[i]
    if i in RULES or s.get('old') and i not in STATS: n['rule'] = RULES.get(i) or s['old']
    if not n.keys() & {'stats', 'boons', 'rule'} and kind not in ('Gate', 'Road'): n['soon'] = True
    if kind == 'Keystone': n['rival'] = i.replace('.open', '.shut') if i.endswith('.open') else i.replace('.shut', '.open')
    if s.get('deed'): n['deed'] = {'enemy': DEED[i.split('.')[0]], 'text': s['deed']}
    n['links'] = [b for a, b in D['links'] if a == i]; n['x'], n['y'] = x, y
    nodes.append(n)
head = {'points': 40, 'keystones': 2, 'thirdFrom': 25, 'price': 65, 'pricePower': 1.68, 'priceStep': 50, 'road': 2, 'old': {'price': 50, 'growth': 12, 'power': 1.5}}
line = lambda v: json.dumps(v, ensure_ascii=False)
# Where the name of each region stands: its middle (0), its left (-1) or its right end (1), and what it is about, in short lines.
PLACE = {'River': (799, 290, 0, 'Water|and shoving'), 'Forge': (616, 72, -1, 'Close and heavy'), 'Song': (232, 72, 1, 'Waves'), 'Graves': (49, 290, 0, 'Curses|and marks'), 'Hive': (232, 672, 1, 'Fire and helpers'), 'Storm': (616, 672, -1, 'Shots and speed')}
regions = [{'name': r, 'x': PLACE[r][0], 'y': PLACE[r][1], 'side': PLACE[r][2], 'about': PLACE[r][3].split('|'), 'tint': TINT[r]} for r in RING]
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
