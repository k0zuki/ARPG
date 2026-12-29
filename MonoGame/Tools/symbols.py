"""Bring ChatGPT's symbols for the grove and the skill smithy into the game folder (orders A-008 and A-011).
Run from the MonoGame folder with Pillow installed: python Tools/symbols.py
The originals are never changed. Every file it writes can be made again."""
from PIL import Image
from pathlib import Path
import json

source, choices, out = Path('../art/source/A-008'), Path('../art/source/A-011'), Path('Game/Assets/Oak/Symbols')
out.mkdir(parents=True, exist_ok=True)
# The lines of the smithy, by the names of their pictures. The manifest of the sample gives them no names, so they stand here in its order.
trades = {'smithy.armour': 'armour', 'smithy.protection': 'ward', 'smithy.walking-speed': 'walk', 'smithy.lifesteal': 'sap', 'smithy.experience': 'wisdom'}
sample = {'Sample/smithy-large.png': ['health', 'dash', 'reach']}

large, small = {}, {}
for folder in (source, source / 'Rest', choices):   # The rest comes after the sample, because it redraws Clean Escape.
    for item in json.loads((folder / 'manifest.json').read_text())['items']:
        file = item['file']
        if not file.endswith('-large.png'): continue
        ids = item.get('stepIds') or ['smithy.' + trades.get(k, k.removeprefix('smithy.')) for k in item.get('traitIds', [])] or ['smithy.' + k for k in sample[file]]
        for size, cells in ((128, large), (24, small)):
            strip = Image.open(folder / (file if size == 128 else file.replace('-large', '-small'))).convert('RGBA')
            assert strip.size == (size * len(ids), size), file
            for i, key in enumerate(ids): cells[key] = strip.crop((i * size, 0, (i + 1) * size, size))

ids = sorted(large)
def white(alpha): return Image.merge('RGBA', [Image.new('L', alpha.size, 255)] * 3 + [alpha])
for name, cells, size in (('large', large, 64), ('small', small, 24)):
    sheet = Image.new('RGBA', (size * len(ids), size))
    for i, key in enumerate(ids): sheet.paste(white(cells[key].getchannel('A').resize((size, size), Image.LANCZOS) if size == 64 else cells[key].getchannel('A')), (i * size, 0))
    sheet.save(out / f'{name}.png', optimize=True)
# Only the closed lock is used, at half its size.
white(Image.open(source / 'Sample/lock.png').convert('RGBA').getchannel('A').crop((0, 0, 48, 48)).resize((24, 24), Image.LANCZOS)).save(out / 'lock.png', optimize=True)
(out / 'symbols.json').write_text(json.dumps({'ids': ids}, indent=1) + '\n')
print(len(ids), 'symbols', ids)
