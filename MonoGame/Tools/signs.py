"""The ferryman's pole with its cloth, the omen stick, and the six youngest icons of supports.
Run from the MonoGame folder with Pillow installed: python Tools/signs.py
Copies ChatGPT's drawings (RiverSigns) unchanged. The icons become a new last row of seals.png, the others stay as they are."""
from PIL import Image
from pathlib import Path
import json, hashlib

source, oak = Path('../art/source/RiverSigns'), Path('Game/Assets/Oak')
book = json.loads((source / 'manifest.json').read_text(encoding='utf-8'))
items = {i['file']: i for i in book['items']}

def read(name):
    path, item = source / name, items[name]
    assert hashlib.sha256(path.read_bytes()).hexdigest() == item['sha256'], name
    image = Image.open(path).convert('RGBA'); assert list(image.size) == item['size'], name
    return image

out = oak / 'Signs'; out.mkdir(parents=True, exist_ok=True)
for name in ('pole', 'binding', 'lot'): read(f'Signs/{name}.png').save(out / f'{name}.png', optimize=True)
pole, cloth, lot = (items[f'Signs/{n}.png'] for n in ('pole', 'binding', 'lot'))
(out / 'signs.json').write_text(json.dumps(dict(
    poleFoot=pole['anchor'], poleTip=pole['edgePivot'], poleTie=pole['landingTie'],
    cloth=cloth['cell'], clothTie=cloth['anchor'], sway=cloth['swayPixels'], lot=lot['anchor']), indent=1), encoding='utf-8')

# Places are counted from left to right and then down. The first 42 belong to the older icons.
FIRST, ACROSS, CELL = 42, 7, 24
new = ['guest', 'embers', 'warm', 'fed', 'stare', 'news']
atlas = json.loads((oak / 'atlas.json').read_text(encoding='utf-8'))
old = Image.open(oak / 'seals.png').convert('RGBA')
sheet = Image.new('RGBA', (ACROSS * CELL, ((FIRST + len(new) - 1) // ACROSS + 1) * CELL)); sheet.paste(old, (0, 0))
taken = {tuple(s['rect'][:2]) for k, s in atlas['supports'].items() if k not in new}
for i, name in enumerate(new, FIRST):
    at = (i % ACROSS * CELL, i // ACROSS * CELL); assert at not in taken, name
    sheet.paste(read(f'Supports/{name}.png'), at); atlas['supports'][name] = dict(rect=[*at, CELL, CELL])
sheet.save(oak / 'seals.png', optimize=True)
(oak / 'atlas.json').write_text(json.dumps(atlas, indent=1), encoding='utf-8')
print(len(atlas['supports']), 'icons of supports, seals', sheet.size)
