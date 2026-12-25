from pathlib import Path
from tempfile import TemporaryDirectory
import zipfile, subprocess
out=Path('outputs/skuodas-balance')
archive=out/'Skuodas-Balance-Kit.zip'
data=[p for p in Path("Balance").glob("*") if p.is_file() and p.name!='probe.cjs']
data += [Path('Arms')/s for s in ('bench.js','rules.json','rules.js','atlas.json','art/actors.png','art/units.png','art/weapons.png','art/set0.png','art/Noto-LICENSE.txt','art/NotoSerif-Regular.ttf','art/NotoSans-Bold.ttf')]
data += [Path('Enemies')/s for s in ('roster.json','atlas.json')]
with zipfile.ZipFile(archive,'w',zipfile.ZIP_DEFLATED) as z:
    for s in ('Trial-notes.md','First-Crossing.html','Skuodas-Balance.xlsx'):
        z.write(out/s,s)
    for p in sorted(data):
        z.write(p,p.as_posix())
assert (out/'balance.json').read_bytes()==Path('Balance/balance.json').read_bytes()
with TemporaryDirectory() as tmp, zipfile.ZipFile(archive) as z:
    assert z.testzip() is None
    z.extractall(tmp)
    for s in ('generate','checks','fixtures','build'):
        subprocess.run(['node','Balance/'+s+'.cjs'],cwd=tmp,check=True)
    for s in ('balance.json','fixtures.json'):
        assert (Path(tmp)/'Balance'/s).read_bytes()==Path('Balance',s).read_bytes()
    assert (Path(tmp)/out/'First-Crossing.html').read_bytes()==(out/'First-Crossing.html').read_bytes()
    print(len(z.namelist()),'files. Rebuilt JSON, fixtures and browser tool are identical.')
print(archive, archive.stat().st_size)
