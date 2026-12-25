from pathlib import Path
import zipfile, stat
base=Path('MonoGame')
root=base.parent
for dest,src,folder in [('Source',base,'VelnioNesti-MonoGame'),('Windows',root/'scratch/publish-win','VelnioNesti'),('Linux',root/'scratch/publish-linux','VelnioNesti')]:
    fp=root/'output'/('VELNIO-NESTI-MonoGame-'+dest+'.zip')
    paths=[(x,x.relative_to(src)) for x in src.rglob('*') if x.is_file() and not any(p in ['.vs','obj','bin','__pycache__'] for p in x.relative_to(src).parts) and x.suffix not in ['.pdb','.pyc']]
    if base!=src:
        paths += [(f,f.relative_to(base)) for f in [*(base/'Notices').glob('*'), base/'THIRD-PARTY.txt',base/'README.md',base/'TESTS.txt']]
    with zipfile.ZipFile(fp,'w',compression=zipfile.ZIP_DEFLATED,compresslevel=5) as z:
        for path,rel in paths:
            n=folder+'/'+rel.as_posix()
            a=zipfile.ZipInfo.from_file(path,arcname=n)
            a.external_attr=(stat.S_IFREG | (0o755 if path.name=='VelnioNesti' else 0o644))<<16
            z.writestr(a,path.read_bytes(),compress_type=zipfile.ZIP_DEFLATED,compresslevel=5)
    with zipfile.ZipFile(fp) as z:
        assert z.testzip()==None
        if dest=='Windows':
            assert z.read(folder+'/VelnioNesti.exe')[:2]==b'MZ'
            for f in ['SDL2.dll','openal.dll','hostfxr.dll','coreclr.dll','MonoGame.Framework.dll','Assets/Cast.png','Assets/Ferry.png','Assets/Type.json']:
                assert z.getinfo(folder+'/'+f).file_size
        if dest=='Linux':
            assert z.getinfo(folder+'/VelnioNesti').external_attr>>16 & stat.S_IXUSR
        print(fp.name,fp.stat().st_size,len(paths),'OK',flush=True)
