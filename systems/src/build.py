from pathlib import Path
import base64
import catalog
p=Path(__file__).resolve().parent
r=p.parents[1]
(r/'output/pdf').mkdir(parents=True,exist_ok=True)
(r/'scratch').mkdir(exist_ok=True)
s=(p/'planner.html').read_text()
for i,slot in [(4,'PORTRAIT_DATA'),(1,'CAST_DATA'),(3,'FERRY_DATA')]:
 path=next((r/'reference/art').glob(f'0{i}*png'))
 s=s.replace(slot,'data:image/png;base64,'+base64.b64encode(path.read_bytes()).decode())
for f,tag in [('rules.json','RULE_DATA'),('rules.js','RULE_SCRIPT'),('app.js','APP_SCRIPT')]:
 s=s.replace(tag,(p/f).read_text())
(r/'output/VELNIO-NESTI-Planner.html').write_text(s)
