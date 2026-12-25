from pathlib import Path
import stat,zipfile,subprocess,hashlib
game=Path('MonoGame')
dest=Path("outputs/skuodas")
test=Path("scratch/oak")
names=['README.md','TESTS.txt','CLASSIC.md','CLASSIC-TESTS.txt','THIRD-PARTY.txt']
for target,src in [('Windows',test/'win-x64'),('Linux',test/'linux-x64'),('Source',game)]:
    folder='VelnioNesti' if target!='Source' else 'VelnioNesti-MonoGame'
    files=[(f,f.relative_to(src)) for f in src.rglob('*') if f.is_file() and f.suffix not in ('.pdb','.pyc') and not set(f.relative_to(src).parts)&{'bin','obj','__pycache__','.vs'}]
    if target!='Source':files+=[(game/n,Path(n)) for n in names]+[(x,x.relative_to(game)) for x in (game/'Notices').glob('*')]
    zipname=dest/('Velnio-Nesti-Skuodas-'+target+'.zip')
    with zipfile.ZipFile(zipname,'w',compression=zipfile.ZIP_DEFLATED) as z:
        for path,rel in files:
            meta=zipfile.ZipInfo.from_file(path,arcname=folder+'/'+rel.as_posix())
            meta.external_attr=(stat.S_IFREG | (0o755 if path.name=='VelnioNesti' else 0o644))<<16
            z.writestr(meta,path.read_bytes(),compress_type=zipfile.ZIP_STORED if path.suffix=='.png' else zipfile.ZIP_DEFLATED,compresslevel=4)
    with zipfile.ZipFile(zipname) as z:
        assert z.testzip() is None
        def data(name):return z.read(folder+'/'+name)
        base='Game/' if target=='Source' else ''
        for f in (game/'Game'/'Assets').rglob('*'):
            if f.is_file():assert data(base+str(f.relative_to(game/'Game')))==f.read_bytes()
        assert 'Skuodas' in data('README.md').decode()
        if target=='Windows':
            assert all(data(f)[:2]==b'MZ' for f in ('VelnioNesti.exe','SDL2.dll','openal.dll','hostfxr.dll','coreclr.dll','MonoGame.Framework.dll','VelnioNesti.dll','Crossing.Core.dll'))
        elif target=='Linux':
            assert z.getinfo(folder+'/VelnioNesti').external_attr>>16 & stat.S_IXUSR
            for f in ('VelnioNesti','libSDL2-2.0.so.0','libopenal.so','libcoreclr.so'):
                assert data(f)[:4]==b'\x7fELF'
            z.extractall(test/'unpacked')
            exe=test/'unpacked'/folder/'VelnioNesti'
            exe.chmod(0o755)
            subprocess.run([str(exe),'--oak-check'],check=True)
        else:
            assert data('Core/Oak/balance.json')==Path('Balance/balance.json').read_bytes()
            assert data('Core/Oak/fixtures.json')==Path('Balance/fixtures.json').read_bytes()
            assert data('VelnioNesti.sln')
            z.extractall(test/'source')
        print(zipname,len(files),zipname.stat().st_size,hashlib.sha256(zipname.read_bytes()).hexdigest(),flush=True)

