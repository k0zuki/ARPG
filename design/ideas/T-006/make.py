"""Builds the paper list of the lasting tree. Run: python3 -I design/ideas/T-006/make.py
Writes steps.json (the data), ../T-006-all-150-steps.md (to read) and checks roads, builds and evolutions. Nothing here is part of the game."""
import collections, json, pathlib, sys
here = pathlib.Path(__file__).resolve().parent
rules = json.loads((here.parents[2] / 'MonoGame/Core/Oak/rules.json').read_text())

# need: None works with every weapon. Otherwise one of these kinds.
NEEDS = {'wave': 'a wave', 'melee': 'a close weapon', 'impact': 'a heavy weapon', 'projectile': 'a weapon that shoots or throws', 'minion': 'helpers, such as bees',
         'zone': 'a zone, such as fire or a puddle', 'curse': 'a curse', 'mark': 'a mark', 'push': 'something that shoves', 'burn': 'something that burns',
         'poison': 'poison', 'puddle': 'puddles', 'stun': 'something that staggers', 'shock': 'something that shocks', 'wound': 'something that bleeds, burns or poisons',
         'wave+curse': 'a wave and a curse', 'push+zone': 'something that shoves and a zone', 'burn+wet': 'fire and water', 'projectile+wet': 'a shot and water', 'wave+impact': 'a wave and a heavy weapon', 'pair': 'the pair it names', 'ticks': 'helpers or fire on the ground', 'hearth': 'fire on the ground', 'slow': 'a slow weapon: song, swarm, drum, fire, jar or Omens', 'fast': 'a fast weapon: spear or pitchfork'}
CALL = 'Once in a run, before you open a marshal’s choice, call for {}. One of the new weapons is then one that you do not have. Not used up if there is none, or no free place. One call in a run, whichever calls you know.'
MIX = 'Gain two levels while you carry {}. Then, once, a weapon level from a marshal counts for both. Shares its one use in a run with the other steps of this name.'

# Each wheel: name, four small steps (name, effect, need, number of today's step with nearly the same effect), the named step. One side is steps 1-2, the other 4-3.
R = {}
R['Song'] = dict(kinds='Waves', weapons='Sutartinė and Wake Drum', dash=('Loud Heels', 'Whoever you dash past, within 1.5 tiles, takes 20 stagger.', None),
  open=('Wrong Choir', 'Every second blow of a heavy weapon sends an answering pair of waves at half power, and heavy weapons take supports for waves. **Price:** they do 30% less damage.', 'wave+impact', '04'),
  shut=('On One Beat', 'All your weapons strike together, on one beat. Its length is the average of their intervals. Each does 20% more damage. **Price:** between two beats nothing strikes.', None, None), deed='Fell a Vėlė, the shade of the night',
  wheels=[('Voice', [('Full Lungs', 'Waves reach 4% farther.', 'wave', None), ('Small Audience', 'A wave that hits three enemies or fewer does 15% more damage.', 'wave', None), ('Hold Still', 'Stuns from crossing waves last 0.2 s longer.', 'wave', '03'), ('Open Air', 'If nobody is within 2 tiles of you when you attack, that attack reaches 15% farther.', None, None)],
             ('A Choir of One', 'A wave that hits exactly one enemy leaves its answer with him. The answer starts from where he stands.', 'wave', None)),
          ('Rhythm', [('Quick Step', 'If you have walked three tiles since a weapon last struck, its first hit adds 15 stagger.', None, None), ('Every Fourth', 'Every fourth strike of each weapon does 20% more damage.', None, None), ('Heavy Feet', 'Weapons that strike every 2.5 s or slower do 6% more damage.', 'slow', None), ('Held Breath', 'A weapon that found nobody to hit for 2 s has 20% more area on its next attack.', None, None)],
             ('The Call of the Song', CALL.format('a weapon that sings or drums'), None, None)),
          ('Choir', [('Second Row', 'If a soldier stands within 1 tile behind the first one you hit, he takes 15 stagger. Once for each attack.', None, None), ('Elbow Room', 'When you kill within 2 tiles while three or more enemies surround you, the nearest one left steps back 1 tile. Once every 4 s.', None, None), ('Refrain', 'When one strike hits five or more enemies, that weapon strikes again 0.2 s sooner.', None, None), ('Twice the Same', 'If a strike hits just one enemy, the next hit on him within 2 s adds 20 stagger. Once every 4 s for each enemy.', None, None)],
             ('One for Each: wave and weight', MIX.format('a wave and a different heavy weapon'), 'pair', None))])
R['Forge'] = dict(kinds='Close and heavy', weapons='Hammer, Boat Pole, Spear and Pitchfork', dash=('Clean Escape', 'Start inside a warning and end outside it, and you walk 20% faster for 1 s.', None),
  open=('All Nails', 'Every heavy blow has an aftershock of 60%. **Price:** the first blow does 25% less.', 'impact', '14'),
  shut=('Penny Mint', 'The first hit of every close attack throws two shards of 30%. **Price:** close weapons wind up 0.35 s longer.', 'melee', '18'), deed='Fell the Teutonic Grand Master',
  wheels=[('Breaker', [('Knock First', 'A close blow against the front of a raised shield adds 25 stagger.', 'melee', None), ('Weak Seam', 'Your hits on a stunned enemy ignore 10 of his armour.', 'stun', None), ('Deep Dent', 'Stuns last 0.2 s longer on ordinary soldiers.', 'stun', '11'), ('Long Handle', 'Close weapons reach 4% farther.', 'melee', None)],
             ('Iron Fan', 'A heavy blow on someone without armour throws three shards of 30% at those behind him.', 'impact', None)),
          ('Horn', [('Crowded', '6% more damage while three or more enemies stand within 3 tiles.', None, None), ('First Blood', '8% more damage against someone unhurt.', None, None), ('Set Feet', '6% more attack speed after you have stood still for 1 s.', None, None), ('Long Reach', '6% more area above 80% health.', None, None)],
             ('The Call of the Forge', CALL.format('a close weapon'), None, None)),
          ('Anvil', [('Driving Blow', 'A heavy blow shoves the first armoured enemy it hits 1 tile. If the weapon already shoves, it shoves him 1 tile farther.', 'impact', None), ('Loose Plates', 'Three hits by helpers or by your fire on the ground loosen 10 armour of the same enemy, once for each enemy. Both count together.', 'ticks', None), ('Hard Landing', 'Whoever is shoved out of a zone takes 40 damage, once for each use of the weapon.', 'push+zone', None), ('Scald', 'When water and fire cancel out on someone, the steam shoves him 1 tile.', 'burn+wet', None)],
             ('One for Each: weight and ground', MIX.format('a heavy weapon and a different one that makes a zone'), 'pair', None))])
R['River'] = dict(kinds='Water and shoving', weapons='Rain Jar, Boat Pole and Pitchfork', dash=('Wet Footprints', 'Your dash leaves a puddle for 2 s where it began.', None),
  open=('Inland Sea', 'Every blow of your weapons wets its target first. **Price:** you walk 12% slower on dry ground.', None, '28'),
  shut=('Everyone Aboard', 'Whoever is shoved takes a second man along, and both strike as if they weighed three. **Price:** you shove half as far.', 'push', '24'), deed='Fell a Žaltys, the snake of the night',
  wheels=[('Current', [('Keel', 'You shove 0.5 tiles farther.', 'push', '22'), ('Low Bridge', 'Whoever is shoved into something takes 25 more stagger.', 'push', '23'), ('Long Walk', 'After six tiles without a stop, your next strike does 15% more damage.', None, None), ('Undertow', 'If you hit a knight who is charging, his charge ends after half the way.', None, None)],
             ('Against the Wall', 'Whoever you shove against a wall or another man is marked for 2 s. A marked enemy takes 50% more from a bow, and bees look for him.', 'push', None)),
          ('Rain', [('Wide Bank', 'While you stand in shallow water or in a puddle, your weapons reach 1 tile farther.', None, None), ('Ford', 'Wet enemies walk 15% slower.', None, '26'), ('Silt', 'Enemies stay wet 1 s longer.', None, '25'), ('Weight of Water', 'Your first hit on someone who has just become wet adds 20 stagger. He has to dry before it works again.', None, None)],
             ('The Call of the River', CALL.format('a weapon that wets or shoves'), None, None)),
          ('Ford', [('Shake It Off', 'When you step out of water, everyone within 1.5 tiles becomes wet. Once every 4 s.', None, None), ('Soaked', '6% more damage against someone wet.', None, None), ('Reed Shoes', 'Shallow water does not slow you.', None, '20'), ('Canal', 'Puddles last 1 s longer.', 'puddle', '21')],
             ('One for Each: shove and sign', MIX.format('a weapon that shoves and one that curses'), 'pair', None))])
R['Storm'] = dict(kinds='Shots, sharp and fast', weapons='Hunting Bow and Rain Jar', dash=('Spark', 'When you land, every weapon strikes 0.25 s sooner.', None),
  open=('Restless', 'While you walk, you attack 15% faster. **Price:** while you walk, your weapons reach 20% less far.', None, None),
  shut=('Firm Footing', 'After you have stood still for 1 s, the first hit of each attack jumps to one more enemy within 3 tiles for 50%. **Price:** the first hit always does 15% less. Moving ends the jumping.', None, None), deed='Fell the Marshal of the Livonian Order',
  wheels=[('Arrow', [('Fletching', 'A shot or throw that has flown at least 6 tiles adds 25 stagger to its first target.', 'projectile', None), ('Straggler', '8% more damage against someone with nobody within 2 tiles.', None, None), ('Flinch', '10% more damage against someone who is preparing a blow.', None, None), ('Light Hands', 'The first enemy you hit within 2 tiles is shoved 1 tile after the hit. Once every 3 s.', None, None)],
             ('Point Blank', 'Shots and throws do 30% more damage within 2 tiles of you.', 'projectile', None)),
          ('Feather', [('Tailwind', 'Walk out of a warning before the blow lands, without a dash, and your next weapon strikes at once. Once every 4 s.', None, None), ('Fresh Start', '10% more attack speed for 2 s after a dash.', None, None), ('Straight Flight', 'Shots and throws fly 15% faster.', 'projectile', None), ('Sharp Beak', 'Hit a shield bearer from his open side and he loses 10 armour for 3 s.', None, None)],
             ('The Call of the Storm', CALL.format('a weapon that shoots or throws'), None, None)),
          ('Lightning', [('Static', 'After eight tiles on foot, your next direct hit shocks one enemy for 1 s. Dashes do not count.', None, None), ('Tin Ring', 'Shocks last 1 s longer.', 'shock', '30'), ('Many Small Cuts', 'Weapons that strike every 1.5 s or faster do 6% more damage.', 'fast', None), ('Wide Sky', 'While it rains, the first kill of each attack shocks the nearest enemy within 2 tiles for 2 s.', None, None)],
             ('One for Each: close and sharp', MIX.format('a close weapon and a different sharp one, such as a spear, a bow or bees'), 'pair', None))])
R['Hive'] = dict(kinds='Fire, poison and helpers', weapons='Aukuras and Angry Swarm', dash=('Smoke', 'Crossbowmen within 4 tiles of where you left wait 0.5 s longer before the next shot.', None),
  open=('Every Man a Hive', 'Every third enemy who dies poisoned sends out two bees for 3 s. **Price:** each use of the swarm sends one bee fewer.', 'minion', '44'),
  shut=('The Wrong Rod', 'The stings of your helpers count as shots too, and take supports for shots. **Price:** only two helpers can live for each weapon.', 'minion', '38'), deed='Fell a Kaukas, the spirit of the house',
  wheels=[('Embers', [('Broad Hearth', 'The fourth enemy hit by one attack burns for 1 s.', None, None), ('Full Belly', 'At full health, the first enemy you hit after picking up an acorn burns for 2 s. Once every 5 s.', None, None), ('Smoker', 'Burning lasts 1 s longer.', 'burn', '45'), ('Good Wood', 'Break a box and the nearest enemy within 2 tiles of it burns for 2 s.', None, None)],
             ('What the Fire Leaves', 'Whoever dies burning leaves embers for 1.5 s that reach 1 tile. They set fire to one enemy who steps on them.', 'burn', None)),
          ('Bees', [('Royal Jelly', 'A helper that kills flies straight to the nearest enemy within 3 tiles for one more sting. Once in its life.', 'minion', None), ('A Little Smoke', 'Helpers fly 15% faster.', 'minion', '40'), ('Pollen', 'Poison lasts 1 s longer.', 'poison', '41'), ('Hum', 'Two kills within 1 s draw their acorns to you from 2 tiles farther away. Once every 3 s.', None, None)],
             ('The Call of the Hive', CALL.format('a weapon with fire or helpers'), None, None)),
          ('Hearth', [('Banked Fire', 'When a fire on the ground goes out, everyone still in it takes one last hit of half strength.', 'hearth', None), ('Warm Spot', '6% more damage while you stand in a zone or a puddle of your own.', 'zone', None), ('Last Drop', '8% more damage against someone below a third of his health.', None, None), ('Dry Straw', 'Kill with a direct hit while you stand on dry ground, and the nearest dry enemy within 1 tile of the dead man burns for 1 s. Once every 4 s.', None, None)],
             ('One for Each: helpers and ground', MIX.format('helpers and a weapon that makes a zone'), 'pair', None))])
R['Graves'] = dict(kinds='Curses and marks', weapons='Omens and Evil Eye', dash=('Left Behind', 'Ordinary soldiers within 4 tiles go for the place you left, for 0.6 s.', None),
  open=('Open Graves', 'Whoever dies cursed sends out a pulse of 50 spirit damage, once for each use of the weapon. **Price:** curses stack only twice.', 'curse', '54'),
  shut=('The Last Candle', 'You do 25% more damage and your dash is ready 1 s sooner. **Price:** half your maximum health.', None, None), deed='Fell the Wraith',
  wheels=[('Eye', [('Hard Look', 'Curse the same enemy a second time and he is also marked for 2 s. Once for each enemy.', 'curse', None), ('A Name on the List', 'The first time you hit a marshal, a grand master or a night spirit, he is cursed once for 6 s.', None, None), ('Nothing to Lose', '8% more damage while you are below half your health.', None, None), ('Not So Close', 'Below half your health, a kill within 2 tiles slows the nearest ordinary soldier by 20% for 1 s.', None, None)],
             ('An Old Grudge', 'A curse lasts twice as long on someone with nobody within 3 tiles.', 'curse', None)),
          ('Moon', [('Pale Light', 'At night, someone you hit with nobody within 2 tiles of him is marked for 4 s. Once for each enemy.', None, None), ('Clean Linen', 'Curses last 1 s longer.', 'curse', '50'), ('Flax Thread', 'Marks last 1 s longer.', 'mark', '06'), ('Long Shadow', 'When you kill from at least 5 tiles away, the acorn flies halfway to you.', None, None)],
             ('The Call of the Graves', CALL.format('a weapon that curses'), None, None)),
          ('Candle', [('Steady Flame', 'After standing still for 1 s, the next hit you take does 5 less damage. Moving ends it.', None, None), ('Short Wake', 'A kill within 2 tiles makes your dash ready 0.2 s sooner, once for each strike.', None, '56'), ('Wide Funeral', 'Pulses from the dead reach 1 tile farther.', 'curse', '55'), ('Quick Hands', 'Pick up an acorn within 1 s after its owner died, and your next weapon strikes at once. Once every 6 s.', None, None)],
             ('One for Each: curse and spirit', MIX.format('a weapon that curses and a different one that does spirit damage, such as a song'), 'pair', None))])
ORDER = ['River', 'Forge', 'Song', 'Graves', 'Hive', 'Storm']  # against the clock, River at the right, as ChatGPT drew it
X = {('River', 'Forge'): ('Splash', 'When you shove a wet man into something, he splashes: everyone within 1.5 tiles becomes wet and takes 40 damage.', 'push'),
     ('Forge', 'Song'): ('A Crack in the Beat', 'The first hit by another weapon on someone who has just been stunned does 50% more damage, once for each stun.', 'stun'),
     ('Song', 'Graves'): ('Sung Loose', 'A wave uses up one layer of a curse and does 40% more damage to that enemy, once for each use of the wave.', 'wave+curse'),
     ('Graves', 'Hive'): ('A Coal Goes Out', 'The first enemy in each use of a weapon who dies burning and not cursed sends out a pulse of 35% damage that reaches 2 tiles.', 'burn'),
     ('Hive', 'Storm'): ('Any Wound Will Do', '10% more damage against whoever bleeds, burns or is poisoned. One wound counts as much as three.', 'wound'),
     ('Storm', 'River'): ('Dry Shot', 'A shot or throw that hits someone wet and not marked hits as if he were marked, 50% harder, and dries him. Once every 4 s for each enemy.', 'projectile+wet')}

S, links = {}, collections.defaultdict(set)
def add(i, **k): S[i] = dict(id=i, **k)
def join(*ids):
    for a, b in zip(ids, ids[1:]): links[a].add(b); links[b].add(a)
ROAD = 'Choose one: 2% more damage, 2% more attack speed or 2% more area.'
for r in ORDER:
    v, p = R[r], r.lower() + '.'
    add(p + 'gate', region=r, kind='gate', name='Gate of the ' + r, effect='Begin here. It costs nothing.', need=None)
    for q in ('road1', 'road2', 'road3', 'road4', 'fork', 'inner'): add(p + q, region=r, kind='road', name='Road' if q != 'inner' else 'Inner road', effect=ROAD, need=None)
    n, e, need = v['dash']; add(p + 'dash', region=r, kind='dash', name=n, effect=e, need=need)
    for q in ('open', 'shut'):
        n, e, need, old = v[q]; add(p + q, region=r, kind='keystone', name=n, effect=e, need=need, old=old, **({'deed': v['deed']} if q == 'shut' else {}))
    join(p + 'gate', p + 'road1', p + 'road2', p + 'road3', p + 'road4', p + 'fork', p + 'inner'); join(p + 'road3', p + 'dash', p + 'fork'); join(p + 'fork', p + 'open'); join(p + 'fork', p + 'shut')
    for w, (title, small, named) in enumerate(v['wheels']):
        q = p + title.lower()
        for j, (n, e, need, old) in enumerate(small): add(f'{q}{j+1}', region=r, kind='small', wheel=title, name=n, effect=e, need=need, old=old)
        add(q, region=r, kind='named', wheel=title, name=named[0], effect=named[1], need=named[2])
        at = p + ('road3' if w == 2 else 'road1')
        join(at, q + '1', q + '2', q, q + '3', q + '4', at)
for k, a in enumerate(ORDER):
    b = ORDER[(k + 1) % 6]; join(a.lower() + '.inner', b.lower() + '.inner')
    n, e, need = X[a, b]; i = f'{a.lower()}-{b.lower()}'
    add(i, region=a, other=b, kind='crossing', name=n, effect=e, need=need); join(a.lower() + '.road2', i, b.lower() + '.road2')

# ---- checks
def fail(t): sys.exit('PROBLEM: ' + t)
steps = [s for s in S.values() if s['kind'] != 'gate']
if len(steps) != 150: fail(f'{len(steps)} steps')
names = collections.Counter(s['name'] for s in steps if s['kind'] != 'road')
if [n for n, c in names.items() if c > 1]: fail('same name twice: ' + str([n for n, c in names.items() if c > 1]))
def reach(start, over=lambda i: True):
    far, todo = {start: 0}, [start]
    for a in todo:
        for b in links[a]:
            if b not in far and S[b]['kind'] != 'gate' and over(b): far[b] = far[a] + 1; todo.append(b)
    return far
for r in ORDER:
    if len(reach(r.lower() + '.gate')) != 151: fail('not connected from ' + r)
W = {s['name']: set(s['tags']) | set(s['facts']) for s in rules['skills']}
PERIOD = {s['name']: s['period'] for s in json.loads((here.parents[2] / 'MonoGame/Core/Oak/balance.json').read_text())['skills']}
def has(w, k): return {'slow': PERIOD[w] >= 2.5, 'fast': PERIOD[w] <= 1.5, 'stun': W[w] & {'stun', 'impact', 'wave'}, 'wound': W[w] & {'burn', 'poison', 'bleed'}, 'poison': W[w] & {'poison'}, 'wet': W[w] & {'wet'}, 'ticks': W[w] & {'minion', 'hearth'}, 'pair': set()}.get(k, W[w] & {k})
def works(s, carried): return s['need'] is None or all(any(has(w, k) for w in carried) for k in s['need'].split('+'))
PAIRS = {'Forge': ('impact', 'zone'), 'Song': ('wave', 'impact'), 'River': ('push', 'curse'), 'Storm': ('melee', 'sharp'), 'Hive': ('minion', 'zone'), 'Graves': ('curse', 'spirit')}
E = {'Morė': 'Pitchfork+Aukuras', 'The Cuckoo': 'Omens+Evil Eye', 'The Iron Wolf': 'Hammer Blow+Spear Thrust', 'The Palisade': 'Spear Thrust+Hunting Bow', 'The Black Ferry': 'Boat Pole Sweep+Rain Jar', 'The Midsummer Wheel': 'Hammer Blow+Aukuras',
     'The Procession': 'Sutartinė+Wake Drum', 'The Mead Barrel': 'Angry Swarm+Rain Jar', 'Aitvaras': 'Angry Swarm+Aukuras', 'Laumė’s Sash': 'Sutartinė+Evil Eye', 'The Fisher’s Net': 'Boat Pole Sweep+Hunting Bow', 'Žemyna’s Plough': 'Pitchfork+Omens'}
helped = {n: [r for r, (a, b) in PAIRS.items() if any(a in W[x] and b in W[y] for x, y in (p.split('+'), p.split('+')[::-1]))] for n, p in E.items()}
if not all(helped.values()): fail('evolution without a mix: ' + str(helped))
CALLS = {'Song': {'wave'}, 'Forge': {'melee'}, 'River': {'wet', 'push'}, 'Storm': {'projectile'}, 'Hive': {'flame', 'minion'}, 'Graves': {'curse'}}
called = {r: [w for w in W if W[w] & k] for r, k in CALLS.items()}
if set(sum(called.values(), [])) != set(W): fail('a weapon that no call names')
def wheel(r, t, *q): return [f'{r}.{t}{x}' for x in q]
rain = ['river.gate', 'river.road1', 'river.road2', 'storm-river', 'storm.road2', 'storm.road1', *wheel('storm', 'arrow', 1, 2, '')]
bees = ['forge.gate', 'forge.road1', 'forge.road2', 'forge.road3', *wheel('forge', 'anvil', 1, 2), 'forge.dash', 'forge.fork', 'forge.open', 'forge.inner', 'river.inner', 'storm.inner', 'hive.inner', 'hive.fork', 'hive.open']
choir = ['hive.gate', 'hive.road1', 'hive.road2', 'graves-hive', 'graves.road2', 'graves.road3', 'graves.dash', 'graves.fork', 'graves.open', 'song-graves', 'song.road2', 'song.road1', *wheel('song', 'voice', 1, 2, '')]
full = choir + ['hive.road3', 'hive.dash', 'hive.fork', *wheel('hive', 'hearth', 1, 2, ''), *wheel('hive', 'embers', 1, 2, ''), 'graves.road1', *wheel('graves', 'eye', 1, 2, ''), *wheel('graves', 'candle', 1, 2, ''), 'song.road3', 'song.dash', 'song.fork', 'song.open', *wheel('song', 'choir', 1, 2, ''), *wheel('song', 'rhythm', 1, 2, '')]
more = ['forge.gate', 'forge.road1', *wheel('forge', 'horn', 1, 2, ''), 'forge.road2', 'forge.road3', *wheel('forge', 'anvil', 1, 2, ''), 'forge.dash', 'forge.fork', 'forge.open']
B = [('The rain archer', rain, 'Rain Jar and Hunting Bow', 'Let a wet man come within two tiles. One arrow then has both bonuses.'),
     ('Bees against plate', bees, 'Angry Swarm and Hammer Blow', 'The bees loosen the armour. The hammer pushes the shield bearer against a tree and breaks it.'),
     ('The burning choir', choir, 'Aukuras, Omens and Sutartinė', 'Fire and curses kill with pulses, and the song uses up the curses.'),
     ('The full choir', full, 'The same three, and Hammer Blow', 'All 40 points. The hammer starts to sing.'),
     ('The road to Morė', more, 'Pitchfork and Aukuras', 'Call for the partner, then raise both with one level. Works just as well for the ferry and the wheel.')]
plain = {}
for n, path, w, t in B:
    if len(set(path)) != len(path) or len(path) - 1 > 40: fail(n)
    for k, i in enumerate(path[1:], 1):
        if i not in S: fail(n + ' unknown ' + i)
        if not links[i] & set(path[:k]): fail(f'{n}: {i} is not connected')
    if n == 'The full choir' and len(path) != 41: fail(f'full {len(path) - 1}')
    plain[n] = (len(path) - 1, 2 * sum(S[i]['kind'] == 'road' for i in path), sum(S[i]['effect'].startswith('3% more') for i in path) * 3, sum(S[i]['kind'] == 'keystone' for i in path))
always = sum(s['need'] is None for s in steps); kept = [s for s in steps if s.get('old')]
alone = {w: sum(bool(works(s, [w])) for s in steps) for w in W}
count = collections.Counter(s['kind'] for s in steps)
first = min(reach('song.gate')[r.lower() + '.open'] for r in ORDER)
print(dict(count), 'always', always, 'existing today', len(kept)); print('alone', alone); print('calls', called); print('evolutions', helped); print('builds: points, % from roads, % from plain steps, keystones', plain); print('first keystone after', first)
data = {'steps': list(S.values()), 'links': sorted([a, b] for a in links for b in links[a] if a < b), 'needs': NEEDS, 'regions': {r: {'kinds': R[r]['kinds'], 'weapons': R[r]['weapons'], 'wheels': [w[0] for w in R[r]['wheels']]} for r in ORDER},
           'builds': [dict(name=n, path=p, weapons=w, text=t) for n, p, w, t in B]}
(here / 'steps.json').write_text(json.dumps(data, ensure_ascii=False, indent=1))
(here / 'tree.html').write_text((here / 'template.html').read_text().replace('/*DATA*/null', json.dumps(data, ensure_ascii=False).replace('</', '<\\/')))
if __name__ == '__main__':
    def row(s): return f"| **{s['name']}** | {s['effect']} | {'Everything' if s['need'] is None else NEEDS[s['need']][0].upper() + NEEDS[s['need']][1:]} |"
    out = []
    for r in ['Song', 'Forge', 'River', 'Storm', 'Hive', 'Graves']:
        v, p = R[r], r.lower() + '.'
        out += [f'### {r} · {v["kinds"].lower()}', '', f'Its call can bring: {", ".join(called[r])}. Six road steps.', '', '| Step | What it does | Works with |', '|---|---|---|']
        for t, small, named in v['wheels']:
            out += [f'| *Wheel: {t}* | | |'] + [row(S[f'{p}{t.lower()}{j}']) for j in (1, 2, 3, 4)] + [row(S[p + t.lower()]).replace('| **', '| ◆ **', 1)]
        out += ['| *On the road* | | |', row(S[p + 'dash']).replace('| **', '| ➜ **', 1), row(S[p + 'open']).replace('| **', '| ★ **', 1), row({**S[p + 'shut'], 'effect': S[p + 'shut']['effect'] + f' *Opens when you {v["deed"][0].lower() + v["deed"][1:]}.*'}).replace('| **', '| 🔒 **', 1), '']
    out += ['### The six crossings', '', '| Between | Step | What it does | Works with |', '|---|---|---|---|'] + [f"| {s['region']} and {s['other']} {row(s)}" for s in steps if s['kind'] == 'crossing']
    head = (here / 'head.md').read_text(); tail = (here / 'tail.md').read_text()
    fill = {'ALWAYS': always, 'KEPT': len(kept), 'LOW': f'{min(alone.values())}', 'HIGH': f'{max(alone.values())}'}
    text = head + '\n'.join(out) + '\n\n' + tail
    for k, x in fill.items(): text = text.replace('{' + k + '}', str(x))
    (here.parent / 'T-006-all-150-steps.md').write_text(text)
