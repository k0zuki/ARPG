"""Draw the mouse pointer of the game: a plain one, and an amber one over everything that can be clicked.
Run from the MonoGame folder with Pillow installed: python Tools/pointer.py
A stand-in by Claude until ChatGPT draws one. The tip lies at (4, 4) of a cell of 64 x 64."""
from PIL import Image, ImageDraw
from pathlib import Path

out = Path('Game/Assets/Oak/Pointer'); out.mkdir(parents=True, exist_ok=True)
shape = [(6, 6), (6, 46), (16, 37), (24, 55), (33, 51), (25, 34), (39, 33)]
ink, z = (11, 19, 21, 255), 8
sheet = Image.new('RGBA', (128, 64))
for i, (body, light) in enumerate((((232, 214, 176, 255), (250, 235, 197, 255)), ((238, 175, 79, 255), (255, 214, 130, 255)))):
    big = Image.new('RGBA', (64 * z, 64 * z)); draw = ImageDraw.Draw(big)
    points = [(x * z, y * z) for x, y in shape]
    draw.line(points + points[:2], fill=ink, width=6 * z, joint='curve')
    draw.polygon(points, fill=body)
    draw.line([(8.5 * z, 12 * z), (8.5 * z, 40 * z)], fill=light, width=3 * z)
    sheet.paste(big.resize((64, 64), Image.LANCZOS), (i * 64, 0))
sheet.save(out / 'arrow.png', optimize=True)
