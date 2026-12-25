import os
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
f=Path('output/Skuodas')
e=Path('output/Bestiary')
def make(where,allwork):
 with ZipFile(where,'w',compression=ZIP_DEFLATED,compresslevel=3) as z:
  z.write(f/'Forest-near-Skuodas.md','Forest-notes.md' if allwork else 'README.md')
  for root in [Path('Forest')]+([Path('Enemies')] if allwork else []):
   for p in sorted(root.rglob('*')):
    if p.is_file(): z.write(p)
  for name in ['Edges.png','Watcher.png','Forest-map.png','Light-and-terrain.png','Skuodas-in-motion.mp4']:z.write(f/name,'Study/'+name)
  for p in sorted((f/'Views').glob('*.png')):z.write(p,'Study/Views/'+p.name)
  if allwork:
   z.writestr('README.md',"""# Velnio Nešti · Skuodas and the four factions

Extract this folder before you start. The two interactive studies open in a browser.

1. Open **Forest/Explore.html**. Use **WASD** or tap to walk. Press **B** for the boundary overlay. Try **G → Visit the treeline** for a guaranteed glimpse of the watcher. **M** opens the routes, **V** toggles sound and **L** toggles flashes.
2. Open **Field-Guide.html**. Choose a faction and an enemy. Click **View formation** to compare silhouettes in the forest.
3. See **Study/Light-and-terrain.png** for the matched before and after frames. The 24-second video includes sound and a storm flash. **Study/Enemy-lineup.png** shows the two military liveries and the six supernatural designs.

Forest-notes.md and Enemy-design.md document assumptions, proposed tuning and how to rebuild. Forest contains the interactive area and its assets. Enemies contains the four illustration sheets, pixel atlas, faction data, encounter-selection prototype and checks. The enemies are static formation studies. There is no combat or MonoGame runtime in this kit.
""")
   for name in ['Field-Guide.html','Enemy-design.md']:z.write(e/name,name)
   for name in ['Field-Guide.png','Enemy-lineup.png']:z.write(e/name,'Study/'+name)
 with ZipFile(where) as z:
  assert z.testzip() is None
  assert z.read('Forest/Explore.html')==Path('Forest/Explore.html').read_bytes()
  assert z.read('Forest/art/after-rain.png')==(f/'The-Split-Oak.png').read_bytes()
  if allwork:assert len(z.read('Field-Guide.html'))>10000000
  print(where,len(z.namelist()),'files',os.path.getsize(where))
make(f/'Skuodas-area-kit.zip',False)
make(Path('output/Skuodas-and-the-Four-Factions.zip'),True)
