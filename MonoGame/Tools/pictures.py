"""Bring ChatGPT's paintings for single screens into the game folder.
Run from the MonoGame folder with Pillow installed: python Tools/pictures.py
The originals are never changed. Every file it writes can be made again."""
from PIL import Image
from pathlib import Path

out = Path('Game/Assets/Oak/Moments')
out.mkdir(parents=True, exist_ok=True)

# The game draws one pixel of the file to one pixel of the 1280 x 720 frame.
pictures = {'same-bank': ('../art/concepts/T-001/Same-bank.png', (540, 360))}

for name, (source, size) in pictures.items():
    image = Image.open(source).convert('RGB')
    image.resize(size, Image.LANCZOS).save(out / f'{name}.png', optimize=True)
    print(name, size)
