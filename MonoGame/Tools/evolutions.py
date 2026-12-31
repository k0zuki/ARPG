"""Brings the drawings of the twelve joined weapons into the game (decision 130).

Run from MonoGame/:  python Tools/evolutions.py

The originals in art/source/ stay as they are. Each sheet keeps its cells and their order. Only the empty edge that all cells of a
sheet share is cut off, so that the game loads less, and the anchor moves with it. Nothing is scaled or repainted. The pack of the
Iron Wolf is his own run without colour. sheets.json holds the size of the cells, the anchor and the number of columns.
"""
import json
from pathlib import Path
from PIL import Image

art = Path('../art/source')
out = Path('Game/Assets/Oak')
new = out / 'Evolutions'
new.mkdir(exist_ok=True)
sheets, books = {}, {}


def item(folder, file):
    if folder not in books:
        path = art / folder / 'manifest.json'
        books[folder] = json.loads(path.read_text('utf-8')) if path.exists() else {'items': []}
    return next((i for i in books[folder]['items'] if i['file'].endswith(file)), None)


def bring(name, folder, file, cell=None, anchor=None, grey=False):
    s = item(folder, file) or {}
    w, h = cell or s['cell']
    ax, ay = anchor or s['anchor']
    image = Image.open(art / folder / file).convert('RGBA')
    columns, rows = image.width // w, image.height // h
    if (columns * w, rows * h) != image.size:
        raise SystemExit(f'{file} is {image.size}, which is not a whole number of cells of {w} x {h}')
    cells = [image.crop((x * w, y * h, x * w + w, y * h + h)) for y in range(rows) for x in range(columns)]
    used = [c.getchannel('A').getbbox() for c in cells]
    used = [u for u in used if u]
    left, top = min(u[0] for u in used), min(u[1] for u in used)
    right, bottom = max(u[2] for u in used), max(u[3] for u in used)
    w, h = right - left, bottom - top
    sheet = Image.new('RGBA', (columns * w, rows * h))
    for i, c in enumerate(cells):
        sheet.paste(c.crop((left, top, right, bottom)), (i % columns * w, i // columns * h))
    if grey:
        light = sheet.convert('L')
        sheet = Image.merge('RGBA', (light, light, light, sheet.getchannel('A')))
    if max(sheet.size) > 4096:
        raise SystemExit(f'{name} is too large for a graphics card: {sheet.size}')
    sheet.save(new / f'{name}.png', optimize=True)
    sheets[name] = dict(tile=[w, h], anchor=[ax - left, ay - top], columns=columns)


# The Mead Barrel, Morė and the Cuckoo: orders A-007 Sample, Rest and More-02. The later Morė replaces the first one.
bring('cask', 'A-007/Sample', 'cask.png', (40, 40), (20, 20))
bring('mead', 'A-007/Sample', 'mead.png', (224, 224), (112, 112))
bring('bubbles', 'A-007/Rest', 'bubbles.png')
bring('cuckoo', 'A-007/Rest', 'cuckoo.png')
for name in ('lure', 'standing-fire', 'fall'):
    bring('more-' + name, 'A-007/More-02', f'more-{name}.png')
# The wolf, the procession and the plough: order A-013.
for name in ('run', 'bite', 'howl'):
    bring('wolf-' + name, 'A-013', f'wolf/{name}.png')
bring('grey-run', 'A-013', 'wolf/run.png', grey=True)
for part, names in (('Wolf-Vertical', ('run-up', 'run-down')), ('Wolf-Diagonal', ('run-up-right', 'run-down-right'))):
    for name in names:
        bring('wolf-' + name, 'A-013/' + part, name + '.png')
        bring('grey-' + name, 'A-013/' + part, name + '.png', grey=True)
for name in ('drummers', 'rise'):
    bring(name, 'A-013', f'procession/{name}.png')
bring('root', 'A-013', 'plough/break.png')
# The palisade.
for name in ('rise', 'rush', 'break', 'pin-break'):
    bring('palisade-' + name, 'T-002/Palisade-03', name + '.png')
# Seven-02, where the third pass has not replaced it.
seven = 'T-002/Seven-02'
for name in ('ferry/channel', 'net/towline', 'palisade/peg', 'sash/fringes', 'aitvaras/embers', 'wheel/coals', 'wheel/fallen-fire', 'wheel/fallen-licks'):
    folder, file = name.split('/')
    bring(file if folder == 'net' or file == 'channel' else f'{folder}-{file}', seven, name + '.png')
for way in ('right', 'down-right', 'down', 'up', 'up-right'):
    for name in ('roll', 'fire', 'licks', 'tip', 'under', 'over'):
        if (art / seven / f'wheel/{way}/{name}.png').exists():
            bring(f'wheel-{way}-{name}', seven, f'wheel/{way}/{name}.png')
# How the wheel burns down: order A-014.
for name in ('burn', 'burn-fire', 'burn-licks'):
    bring('wheel-' + name, 'T-002/Wheel-burn', f'wheel/{name}.png')
# The third pass.
third = 'T-002/Pass-03'
for name in ('spill-far', 'spill-near'):
    bring(name, third, f'mead/{name}.png')
for name in ('wake', 'ferry', 'bow', 'impact'):
    bring('boat' if name == 'ferry' else 'boat-' + name, third, f'ferry/{name}.png')
for name in ('rear', 'lift', 'front'):
    bring('kick-' + name, third, f'wheel/kick-{name}.png')
for name in ('echo', 'breath-back', 'breath-front'):
    bring(name, third, f'procession/{name}.png')
for name in ('flight-a', 'flight-b', 'coil-a', 'coil-b'):
    bring(name, third, f'aitvaras/{name}.png')
bring('wool', third, 'sash/wool.png')
bring('parting', third, 'sash/parting.png')
for name in ('net-far', 'net-near'):
    bring(name, third, f'net/{name}.png')
for name in ('clasp-rear', 'clasp-front'):
    bring(name, third, f'plough/{name}.png')

# Where the rope is tied to the net, for each heading and frame, and where the point of a palisade is, for each heading.
def find(x, key):
    if isinstance(x, dict):
        if key in x:
            return x[key]
        x = x.values()
    elif not isinstance(x, list):
        return None
    return next((r for r in (find(v, key) for v in x) if r is not None), None)


item(third, 'ferry.png'), item('T-002/Palisade-03', 'rush.png')
tow = find(books[third], 'towOffsetsFromAnchor')
tips = find(books['T-002/Palisade-03'], 'pinTipFromAnchor')
order = ('E', 'SE', 'S', 'SW', 'W', 'NW', 'N', 'NE')
tips = [tips[k] for k in order] if isinstance(tips, dict) else tips
if len(tow) != 8 * 48 or len(tips) != 8:
    raise SystemExit('The tables of the net or the palisade have changed.')

icons = dict(mead='A-007/Rest/Icons/mead', more='A-007/Rest/Icons/more', cuckoo='A-007/Rest/Icons/cuckoo', wolf='A-013/Wolf-Vertical/wolf', procession='A-013/procession/procession')
icons |= {k: f'{seven}/{k}/{k}' for k in ('palisade', 'ferry', 'wheel', 'aitvaras', 'sash', 'net', 'plough')}
for key, path in icons.items():
    for size in (32, 64):
        icon = Image.open(art / f'{path}-{size}.png').convert('RGBA')
        if icon.size != (size, size):
            raise SystemExit(f'{path}-{size} is {icon.size}')
        icon.save(out / f'Icons/{key}-{size}.png', optimize=True)

lines = [f'  {json.dumps(k)}: {json.dumps(v)}' for k, v in sorted(sheets.items())]
(new / 'sheets.json').write_text('{\n "sheets": {\n' + ',\n'.join(lines) + '\n },\n "tow": ' + json.dumps(tow) + ',\n "tips": ' + json.dumps(tips) + '\n}\n', 'utf-8')
print(len(sheets), 'sheets,', 2 * len(icons), 'icons,', round(sum(f.stat().st_size for f in new.glob('*.png')) / 1e6, 1), 'MB on the disk,',
      round(sum(Image.open(f).width * Image.open(f).height * 4 for f in new.glob('*.png')) / 1e6), 'MB in the graphics card if all were loaded')
