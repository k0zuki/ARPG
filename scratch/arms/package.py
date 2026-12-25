from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import json, struct
out=Path('output/Arsenal')
mini=[(out/f,f) for f in ('Sprites.md','Support-guide.csv')]+[(Path(n),n) for n in ('Arms/atlas.json','Arms/art/actors.png','Arms/art/vaidilute.png','Arms/art/weapons.png','Arms/art/seals.png','Arms/art/effects.json','Arms/art/effects-0.png')]
full=[(n,n.relative_to(out)) for n in out.rglob('*') if n.is_file() and n.suffix!='.zip']+[(n,n) for n in Path('Arms').rglob('*') if n.is_file()]+[(Path('output/VELNIO-NESTI-Planner.html'),'Build-Planner.html')]
entries=json.loads((out/'Sheets/index.json').read_text())['entries']
assert len(entries)==66
for entry in entries:
    for file in entry['files'].values():
        layout=entry['layout']
        name=out/'Sheets'/file
        head=name.read_bytes()[:32]
        assert struct.unpack('>II',head[16:24])==tuple(d*6 for d in layout['cell'])
        assert len(layout['seconds'])==layout['count']==36
        assert head[25]==6
for filename,files in [('Gameplay-sprites.zip',mini),('Skuodas-Arsenal.zip',full)]:
    path=out/filename
    with ZipFile(path,'w',compression=ZIP_DEFLATED,compresslevel=5) as z:
        for local,dest in files:
            assert local.stat().st_size>0
            z.write(local,str(dest))
    with ZipFile(path) as z:
        assert len(z.namelist())==len(set(z.namelist()))==len(files)
        assert not z.testzip()
        print(filename,len(z.namelist()),'files',round(path.stat().st_size/1048576,2),'MiB')
        if filename.startswith('Skuodas'):
            assert all(str(t) in z.namelist() for _,t in mini)
            assert all(k in z.namelist() for k in ['The-Arsenal.html','Weapon-studies.png','Sheets/index.json','Arms/rules.json','Arms/Explore.html','Arsenal-in-motion.mp4','Build-Planner.html'])
            assert len([n for n in z.namelist() if n.startswith('Sheets/') and n.endswith('.png')])==132

