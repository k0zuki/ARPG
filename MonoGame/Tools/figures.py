"""Bring ChatGPT's final art from art/source into the game folder.
Run from the MonoGame folder with Pillow installed: python Tools/figures.py
The originals are never changed. Every file it writes can be made again."""
from PIL import Image
from pathlib import Path
import json

art = Path('../art/source')
out = Path('Game/Assets/Oak')
CELL = (160, 112)

# The order of heroes is the order in balance.json.
heroes = dict(singer='Vaidilute', smith='Herkus', boatman='Skirgaila', priest='Krivis', keeper='Birute',
              rider='Vingaudas', seer='Rimgaila', hunt='Austeja', witch='Ragana', farmer='Butautas')
weapons = 'hammer sweep spear fork bow jar song altar swarm omen eye drum'.split()
orders = {
    'Orders-02': 'livonian.levy teutonic.levy livonian.spear teutonic.spear teutonic.shield',
    'Orders-03': 'livonian.bow teutonic.bow livonian.knight teutonic.knight livonian.banner teutonic.banner',
    'Orders-04C': 'livonian.marshal teutonic.marshal teutonic.master',
    'Enemy-Polish-01': 'livonian.shield livonian.master',
    'Night-01': 'night.wraith night.vele night.kaukas night.zaltys',
    'Plague-01': 'plague.sheet plague.grain',
}


def read(path):
    return Image.open(art / path).convert('RGBA')


def save(image, name, size=None):
    if size and image.size != size:
        raise SystemExit(f'{name} is {image.size}, expected {size}')
    path = out / name
    path.parent.mkdir(parents=True, exist_ok=True)
    image.save(path, optimize=True)


for key, name in heroes.items():
    folder = 'A-002-Weld/Gameplay' if key == 'boatman' else f'Roster-B-02/Gameplay/{name}'
    sheet = read(f'{folder}/{name}-72.png')
    if key == 'seer':
        sheet.paste(read('A-002/Omens/Rimgaila-idle.png'), (0, 0))
    # The five poses of Omens, cells 57 to 61.
    omens = read(f'Omens-Knights-01/Omens/{name}-full.png')
    for i in range(5):
        at = 57 + i
        sheet.paste(omens.crop((i * CELL[0], 0, (i + 1) * CELL[0], CELL[1])), (at % 8 * CELL[0], at // 8 * CELL[1]))
    save(sheet, f'Figures/{key}.png', (1280, 1008))

for folder, ids in orders.items():
    for key in ids.split():
        save(read(f'{folder}/Gameplay/{key}.png'), f'Figures/{key}.png', (960, 336))
for side in ('livonian', 'teutonic'):
    save(read(f'A-002/Priests/{side}.priest.png'), f'Figures/{side}.priest.png', (960, 336))
    save(read(f'A-002/Priests/{side}.priest.prayer.png'), f'Figures/{side}.priest.prayer.png', (800, 112))
    save(read(f'Omens-Knights-01/Knights/{side}.knight.charge.png'), f'Figures/{side}.knight.charge.png', (800, 112))
save(read('A-002-Weld/Giltine/patron.giltine.png'), 'Figures/patron.giltine.png', (960, 336))

# Warnings. Their cells and pivots go into figures.json, so the game and the art cannot drift apart.
polish = json.loads((art / 'Enemy-Polish-01/Signals/signals.json').read_text('utf-8'))
signals = {s['id']: (f"Enemy-Polish-01/Signals/{s['id']}.png", s) for s in polish['sheets'] if s['id'] != 'prayer'}
for path in ('A-002/Knights/charge', 'A-002/Priests/heal', 'Plague-01/Signals/plague.sheet',
             'Plague-01/Signals/plague.grain', 'Plague-01/Signals/patron.giltine'):
    signals[path.split('/')[-1]] = (path + '.png', json.loads((art / (path + '.json')).read_text('utf-8')))
# Blackthorn replaces every warning on the ground. The healing mark and Giltinė's sign stay.
for s in json.loads((art / 'A-003/Blackthorn-02/manifest.json').read_text('utf-8'))['items']:
    signals[s['file'][:-4]] = ('A-003/Blackthorn-02/' + s['file'], dict(tile=s['cell'], anchor=s['anchor']))
for key, (path, _) in signals.items():
    save(read(path), f'Signals/{key}.png')

icons = Path('../concepts/Arms/Armoury-01/Icons')
for key in weapons:
    for size in (32, 64):
        folder = Path('Omens-Knights-01/Omens') if key == 'omen' else icons
        save(read(folder / f'{key}-{size}.png'), f'Icons/{key}-{size}.png', (size, size))

for key, name in dict(thunderer='Perkunas', devil='Velnias', earth='Zemyna', death='Giltine').items():
    save(read(f'Patrons-01/{name}/card-64.png').convert('RGB'), f'Patrons/{key}-card.png', (64, 64))
    wide = 'A-002-Weld/Giltine/wide.png' if key == 'death' else f'Patrons-01/{name}/wide.png'
    save(read(wide).convert('RGB'), f'Patrons/{key}.png')
save(read('A-002-Weld/Masters/Skirgaila-Ford.png').convert('RGB'), '03-Skirgaila.png', (1672, 941))

# Finds and effects of order A-003. A later delivery of the same file wins.
effects = {}
for part in 'Weapons Damage Night Night-02 Supports Warnings Pickups'.split() + ['']:
    folder = Path('A-003') / part
    for s in json.loads((art / folder / 'manifest.json').read_text('utf-8'))['items']:
        name = Path(s['file']).stem
        if name.startswith('warn-') or name in ('nightmare', 'intent') or part == '' and name == 'hammer':
            continue
        if part == 'Pickups':
            save(read(folder / s['file']), f'Finds/{name}.png', (256, 64))
            continue
        save(read(folder / s['file']), f'Effects/{name}.png')
        effects[name] = dict(tile=s['cell'], anchor=s['anchor'], frames=s['frames'], ticks=round(s['seconds'] * 60), loop=s['loop'])

# Corrections after playtest 05. They replace single files of the same name and size.
polished = Path('Playtest-05-Polish')
for s in json.loads((art / polished / 'manifest.json').read_text('utf-8'))['items']:
    save(read(polished / s['file']), s['target'], tuple(s['size']))


def effect(folder, s):
    name = Path(s['file']).stem
    save(read(folder / s['file']), f'Effects/{name}.png')
    effects[name] = dict(tile=s['cell'], anchor=s['anchor'], frames=s['frames'], ticks=round((s.get('seconds') or 1) * 60), loop=s['loop'])


def items(folder):
    return json.loads((art / folder / 'manifest.json').read_text('utf-8'))['items']


# Boxes, bread and dust of order A-004. The fire at the ford is part of the map. Dust-02 replaces the first dust.
for folder in (Path('A-004'), Path('A-004/Dust-02')):
    for s in items(folder):
        if s['file'] in ('barrel.png', 'pot.png', 'crate.png', 'bread.png'):
            save(read(folder / s['file']), 'Finds/' + s['file'], (64, 64))
        elif s['file'] != 'alder-ford-fire.png':
            effect(folder, s)

# Being hit, dying, wounds and the look over the shoulder, order A-005. A later delivery of the same file wins.
wounds = {}
for s in items('A-005'):
    save(read(Path('A-005') / s['file']), 'Figures/' + s['file'], (960, 224))
for part in 'Sample Rest Sample-02 Blood-02'.split():
    folder = Path('A-005') / part
    for s in items(folder):
        if not s['file'].endswith('.hurt.png'):
            effect(folder, s)
            continue
        save(read(folder / s['file']), 'Figures/' + s['file'], tuple(s['size']))
        if 'placement' in s:
            wounds[s['file'][:-9]] = s['placement']
# The two soldiers of the first sample came without these points. Their brothers stand at the same height.
wounds.setdefault('livonian.levy', wounds['teutonic.levy'])
wounds.setdefault('teutonic.shield', wounds['livonian.shield'])

# figures.json also holds the timing of the poses, which is ours. Only the parts below come from the art.
book = json.loads((out / 'figures.json').read_text('utf-8'))
places = json.loads((art / 'Enemy-Polish-01/Signals/placement.json').read_text('utf-8'))
book['foes'] = {r['id']: {'bar': r['barFillY'], 'intent': r['intentCentreY']} for r in places['rows']}
for key, p in wounds.items():
    if key in book['foes']:
        book['foes'][key] |= dict(crown=p['idleCrown'], mouth=p['idleMouth'], fallen=p['hurtMouth'])
book['signals'] = {k: {'tile': s['tile'], 'anchor': s['anchor']} for k, (_, s) in sorted(signals.items())}
book['effects'] = dict(sorted(effects.items()))


def block(rows):
    return '{\n' + ',\n'.join(f'  {json.dumps(k)}: {json.dumps(v)}' for k, v in rows.items()) + '\n }'


lines = [f' {json.dumps(k)}: ' + (block(v) if k in ('actions', 'foes', 'signals', 'effects') else json.dumps(v)) for k, v in book.items()]
(out / 'figures.json').write_text('{\n' + ',\n'.join(lines) + '\n}\n', 'utf-8')
print(len(list((out / 'Figures').glob('*.png'))), 'figure sheets,', len(signals), 'warnings,', len(effects), 'effects,', 2 * len(weapons), 'icons')
