from pathlib import Path
import zipfile
import json
base=Path('output')
source=base/'Cast-II'
files=json.loads((source/'Roster.json').read_text())['art']
assert len(files)==21
files+=['README.txt','Gallery.html','Roster.json','Cast-Figures.png','Cast-Ford.png','Cast-Portraits.png','Four.png','Rimgaila.png']
assert len(set(files))==len(files)
dest=base/'VELNIO-NESTI-Cast-II.zip'
with zipfile.ZipFile(dest,'w',zipfile.ZIP_DEFLATED,compresslevel=2) as z:
 for name in sorted(files):
  f=source/name
  z.write(f,f.relative_to(base))
with zipfile.ZipFile(dest) as z:
 assert z.testzip() is None
 assert all(z.read('Cast-II/'+a)==(source/a).read_bytes() for a in files)
 print(dest,dest.stat().st_size,len(z.namelist()))
