"""Restore all file contents of one prior kit into a new directory."""
from pathlib import Path
import csv,hashlib,sys
base=Path(__file__).resolve().parents[2]
# packages.tsv keeps the paths of the original export (commit d4fbcbc). Most folders now live in archive/.
def place(name):
    return base/name if name.split('/')[0] in ('MonoGame','playtest','reference','.gitignore') else base/'archive'/name
with (base/'archive'/'history'/'packages.tsv').open(encoding='utf-8') as f:
    rows=list(csv.DictReader(f,delimiter='\t'))
kits=sorted({r['Package'] for r in rows})
if len(sys.argv)!=3 or sys.argv[1] not in kits:
    print('Run python archive/history/restore.py PACKAGE NEW_DIRECTORY')
    print(*kits,sep='\n')
    raise SystemExit(0 if len(sys.argv)==1 else 2)
out=Path(sys.argv[2]).resolve()
out.mkdir(parents=True,exist_ok=False)
for r in rows:
    if r['Package']!=sys.argv[1]:continue
    dest=(out/r['Entry']).resolve()
    src=place(r['Stored file']).resolve()
    if not dest.is_relative_to(out) or not src.is_relative_to(base):
        raise ValueError('Unsafe path')
    data=src.read_bytes()
    if hashlib.sha256(data).hexdigest()!=r['SHA256']:
        raise ValueError('Changed file '+str(src))
    dest.parent.mkdir(parents=True,exist_ok=True)
    with dest.open('xb') as f:f.write(data)
    dest.chmod(int(r['Mode'],8)&0o777)
print('Restored',sys.argv[1])
