"""Bring ChatGPT's paintings for single screens, the title page, the frames and the Tab map into the game folder.
Run from the MonoGame folder with Pillow installed: python Tools/pictures.py
The originals are never changed. Every file it writes can be made again."""
from PIL import Image
from pathlib import Path

oak, art = Path('Game/Assets/Oak'), Path('../art/source')
def save(image, name):
    file = oak / f'{name}.png'
    file.parent.mkdir(parents=True, exist_ok=True)
    image.save(file, optimize=True); print(name, image.size)

# The game draws one pixel of the file to one pixel of the 1280 x 720 frame.
save(Image.open('../art/concepts/T-001/Same-bank.png').convert('RGB').resize((540, 360), Image.LANCZOS), 'Moments/same-bank')
save(Image.open(art / 'A-009/Moments/other-bank.png').convert('RGB'), 'Moments/other-bank')

# The title painting lies in layers on one canvas of 1672 x 941.
title = art / 'A-009/Title'
save(Image.open(title / 'back.png').convert('RGB').resize((1280, 720), Image.LANCZOS), 'Title/back')
save(Image.open(title / 'boat.png').convert('RGBA').resize((1280, 720), Image.LANCZOS), 'Title/boat')
# The front is a little larger than the frame, so that swaying never shows its edge.
save(Image.open(title / 'front.png').convert('RGBA').resize((1306, 735), Image.LANCZOS), 'Title/front')
# Every pose of the duck goes through the same canvas as the boat, so that its feet stay on the helmet. The cut starts at (780, 116).
duck = Image.open(title / 'duck.png').convert('RGBA'); poses = Image.new('RGBA', (320, 68))
for i in range(4):
    canvas = Image.new('RGBA', (1672, 941)); canvas.paste(duck.crop((i * 96, 0, i * 96 + 96, 80)), (1023, 156))
    poses.paste(canvas.resize((1280, 720), Image.LANCZOS).crop((780, 116, 860, 184)), (i * 80, 0))
save(poses, 'Title/duck')
save(Image.open(title / 'lettering.png').convert('RGBA').resize((283, 148), Image.LANCZOS), 'Title/lettering')

for name in ('panel', 'panel-chosen', 'button', 'button-chosen', 'knob'): save(Image.open(art / f'A-009/Frames/{name}.png').convert('RGBA'), f'Frames/{name}')
for name in ('sheet', 'map', 'marks'): save(Image.open(art / f'A-010/{name}.png').convert('RGBA'), f'Chart/{name}')

# Upcoming maps: the scenes the director chose in map studies 04, by day and by night. The page draws them pixel for pixel.
# The cards are one sheet, days above nights, in the order of Core/Oak/places.json.
studies = Path('../art/concepts/Map-studies-04')
sights = [('Bog', 'Eel-Shed', 'eel-shed'), ('Bog', 'Low-Boards', 'low-boards'), ('Bog', 'The-Landing', 'landing'),
          ('Fort', 'Lower-Village', 'lower-village'), ('Fort', 'Grain-Store', 'grain-store'), ('Fort', 'High-Hall', 'high-hall')]
cards = Image.new('RGB', (184 * len(sights), 208))
for i, (land, source, name) in enumerate(sights):
    for row, time in enumerate(('Day', 'Night')):
        scene = Image.open(studies / land / f'{source}-{time}.png').convert('RGB')
        save(scene, f'Places/{name}-{time.lower()}'); cards.paste(scene.resize((184, 104), Image.LANCZOS), (i * 184, row * 104))
save(cards, 'Places/cards')
