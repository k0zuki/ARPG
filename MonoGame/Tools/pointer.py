"""The mouse pointer of the game: a plain one, one over everything that can be clicked, and one while the button is held.
Run from the MonoGame folder with Pillow installed: python Tools/pointer.py
Takes ChatGPT's drawing (order A-012) once it is there. Until then it draws a stand-in, which has no third picture.
The tip lies at (8, 8) of a cell of 128 x 128. The game shows a cell 40 pixels wide on a frame of 1280 x 720."""
from PIL import Image, ImageDraw
from pathlib import Path

out = Path('Game/Assets/Oak/Pointer'); out.mkdir(parents=True, exist_ok=True)
drawn = Path('../art/source/A-012/Pointer/arrow.png')
if drawn.exists():
    sheet = Image.open(drawn).convert('RGBA'); assert sheet.size == (384, 128), sheet.size
    sheet.save(out / 'arrow.png', optimize=True); print('drawn by ChatGPT'); raise SystemExit
shape = [(6, 6), (6, 46), (16, 37), (24, 55), (33, 51), (25, 34), (39, 33)]
ink, z = (11, 19, 21, 255), 16
sheet = Image.new('RGBA', (256, 128))
for i, (body, light) in enumerate((((232, 214, 176, 255), (250, 235, 197, 255)), ((238, 175, 79, 255), (255, 214, 130, 255)))):
    big = Image.new('RGBA', (64 * z, 64 * z)); draw = ImageDraw.Draw(big)
    points = [(x * z, y * z) for x, y in shape]
    draw.line(points + points[:2], fill=ink, width=6 * z, joint='curve')
    draw.polygon(points, fill=body)
    draw.line([(8.5 * z, 12 * z), (8.5 * z, 40 * z)], fill=light, width=3 * z)
    sheet.paste(big.resize((128, 128), Image.LANCZOS), (i * 128, 0))
sheet.save(out / 'arrow.png', optimize=True)
