import json,csv,zipfile,fitz,statistics
from pathlib import Path
d=json.loads(Path('systems/src/rules.json').read_text())
mat=list(csv.reader(Path('systems/Compatibility.csv').read_text(encoding='utf-8-sig').splitlines()))
assert len(mat)==43 and all(len(r)==17 for r in mat)
m=Path('output/VELNIO-NESTI-Systems.md').read_text()
doc=fitz.open('output/pdf/VELNIO-NESTI-Systems.pdf')
t=' '.join(' '.join(p.get_text().split()) for p in doc)
assert len(doc)==27 and len(doc[-1].get_links())==8
for group in ['skills','supports','heroes','nodes','builds']:
 for elem in d[group]:
  assert elem['name'] in m and elem['name'] in t,elem['name']
for hero in d['heroes']:
 for a in hero['masteries']: assert a['name'] in t
samples=[json.loads(line) for line in Path('systems/checks/samples.log').read_text().splitlines() if line.startswith('{')]
for n in [300,600,1200]:
 cohort=[a for a in samples if a['foes']==n]
 assert len(cohort)==3
 for k in ['p50_us','p95_us','p99_us']:
  assert ('%.3f ms'%(statistics.median(c[k] for c in cohort)/1000)) in t
print('27 pages, 8 source links, all names, metrics and table dimensions checked.')
kit=Path('output/VELNIO-NESTI-Systems-Kit.zip')
with zipfile.ZipFile(kit,'w',compression=zipfile.ZIP_DEFLATED) as z:
 z.write('systems/README.md','README.md')
 z.write('output/VELNIO-NESTI-Systems.md','Systems.md')
 z.write('systems/Compatibility.csv')
 z.write('systems/research/sources.json')
 for f in [*Path('systems/src').glob('*'),*Path('systems/checks').glob('*')]:
  if f.is_file():z.write(f)
 for i in [1,3,4]:z.write(next(Path('reference/art').glob(f'0{i}*png')))
 for i,b in enumerate(d['builds']):
  z.writestr('builds/%02d-%s.json'%(i+1,b['hero']),json.dumps(dict(version=1,build={k:b[k] for k in ('hero','choice','god','slots','nodes')}),ensure_ascii=False,indent=2))
with zipfile.ZipFile(kit) as z:
 assert z.testzip()==None
 print('Kit checked',len(z.namelist()),'files')
