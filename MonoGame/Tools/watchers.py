"""The three watchers at the treeline (idea G-001), where they may stand and how rarely anything looks back.
Run from the MonoGame folder with Pillow installed: python Tools/watchers.py
Copies ChatGPT's sheets unchanged and writes Watchers/watchers.json. Change the numbers here, not there."""
from PIL import Image
from pathlib import Path
import json, hashlib

# One look at the forest after `wait` seconds, a random time between these two, and only with this chance does anything show. A miss waits as long as a hit.
CHANCE, WAIT = 1 / 3, (43, 87)
# Shares of the sightings, in percent. Eyes alone may appear at any edge of the forest, a figure only behind one of the eight trees.
EYES, FIGURES = 50, {'listener': 30, 'crooked-back': 15, 'thorn-crown': 5}

source, out = Path('../art/source/G-001'), Path('Game/Assets/Oak/Watchers'); out.mkdir(parents=True, exist_ok=True)
items = {i['file'].removesuffix('.png'): i for i in json.loads((source / 'manifest.json').read_text(encoding='utf-8'))['items']}
assert EYES + sum(FIGURES.values()) == 100
first = items['listener']
for name in FIGURES:
    i, path = items[name], source / f'{name}.png'
    assert hashlib.sha256(path.read_bytes()).hexdigest() == i['sha256'], name
    assert all(i[k] == first[k] for k in ('cell', 'anchor', 'columns', 'clips')), name
    sheet = Image.open(path).convert('RGBA'); assert list(sheet.size) == i['size'], name
    sheet.save(out / f'{name}.png', optimize=True)
places = json.loads((source / 'locations.json').read_text(encoding='utf-8'))['sites']
(out / 'watchers.json').write_text(json.dumps(dict(
    chance=round(CHANCE, 4), wait=WAIT, eyes=EYES, figures=[dict(file=n, share=s) for n, s in FIGURES.items()],
    cell=first['cell'], anchor=first['anchor'], columns=first['columns'], entrances=[c['firstFrame'] for c in first['clips']], frames=first['clips'][0]['frames'],
    places=[dict(tile=p['tile'], at=p['anchorPx']) for p in places]), indent=1), encoding='utf-8')
print(len(FIGURES), 'watchers,', len(places), 'trees')
