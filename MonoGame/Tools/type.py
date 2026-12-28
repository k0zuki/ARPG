"""Draw the letters of the game into Game/Assets/Type.png and Type.json.
Run from the MonoGame folder: python Tools/type.py [grenze | alegreya | texturina]
Without a name it draws the letters in use now. All fonts are in Tools/Fonts with their licences (SIL Open Font License 1.1)."""
from pathlib import Path
import json
import math
import shutil
import sys
from PIL import Image, ImageDraw, ImageFont, features

IN_USE = 'grenze'
fonts, out = Path('Tools/Fonts'), Path('Game/Assets')
# For each choice: how much larger than the nominal size it is drawn, so that all choices look equally tall, then
# the six letters of the game: small, reading, bold, heading, title, name of the game. File, weight, optical size.
choices = dict(
    grenze=(1.2, [('Grenze', 600), ('Grenze', 500), ('Grenze', 700), ('Grenze', 700), ('Grenze', 700), ('Grenze', 700)], ['Grenze']),
    alegreya=(1.12, [('AlegreyaSans-Bold',), ('AlegreyaSans-Medium',), ('AlegreyaSans-Bold',), ('Alegreya', 700), ('Alegreya', 700), ('Alegreya', 700)], ['Alegreya', 'AlegreyaSans']),
    texturina=(1.02, [('Texturina', 700, 12), ('Texturina', 500, 12), ('Texturina', 700, 12), ('Texturina', 700, 24), ('Texturina', 700, 38), ('Texturina', 700, 68)], ['Texturina']))
sizes = [14, 17, 18, 24, 38, 68]
chars = ''.join(dict.fromkeys(''.join(map(chr, range(32, 127))) + 'ĄČĘĖĮŠŲŪŽąčęėįšųūž’“”·—–×◆„…'))
assert features.check('raqm'), 'Pillow without raqm cannot choose the numerals'
scale, faces, licences = choices[sys.argv[1] if len(sys.argv) > 1 else IN_USE]
sheet = Image.new('RGBA', (2048, 1024))
draw = ImageDraw.Draw(sheet)
info, x, y = [], 0, 0
for (file, *axes), size in zip(faces, sizes):
    font = ImageFont.truetype(fonts / f'{file}.ttf', round(size * scale))
    if axes:
        font.set_variation_by_axes(axes)
    row, h, base = {}, round(size * 1.6), int(size * 1.2)
    # Numerals as tall as capitals and all equally wide, so that a clock does not tremble.
    figures = dict(features=['lnum', 'tnum', '-liga'])
    for k in chars:
        if k == '◆':
            w, r = round(size * .7), size * .3
        else:
            w = math.ceil(font.getlength(k, **figures) - .25)
        if k == ' ':
            w += round(size * .08)  # Without kerning the words would stand too close.
        if x + w + 14 >= 2048:
            y += h + 4
            x = 0
        if k == '◆':
            mx, my = x + 4 + w / 2, y + base - size * .36
            draw.polygon([(mx - r, my), (mx, my - r), (mx + r, my), (mx, my + r)], fill='white')
        else:
            draw.text((x + 4, y + base), k, fill='white', font=font, anchor='ls', **figures)
        row[k] = [x, y, w + 9, h, w]
        x += w + 12
    x = 0
    y += h + 4
    info.append(row)
assert y < 1024, y
sheet.save(out / 'Type.png')
(out / 'Type.json').write_text(json.dumps(info), 'utf-8')
for old in out.glob('Font-*-LICENSE.txt'):
    old.unlink()
for name in licences:
    shutil.copyfile(fonts / f'{name}-OFL.txt', out / f'Font-{name}-LICENSE.txt')
print(licences, y)
