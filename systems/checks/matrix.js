const fs=require('node:fs'),path=require('node:path');
const d=require('../src/rules.json'),R=require('../src/rules.js')(d);
const matrix=[['Base skill',...d.skills.map(s=>s.name),'Conditions','Exclusion family','Rule','Cost']];
let ready=0,waiting=0,wrong=0,unavailable=0;
for(const a of d.supports){
 const row=[a.name];
 for(const s of d.skills){
  const res=R.check({hero:'farmer',choice:0,god:'none',nodes:[],slots:[{skill:s.id,links:[a.id]}]}).sets[0];
  const missing=res.missing[a.id];
  if(!missing){row.push('Live');ready++}
  else if(missing.some(k=>k.startsWith('form:'))){row.push('Other form');wrong++}
  else if(R.unsupported(s,a)){row.push('Unavailable · '+R.unsupported(s,a));unavailable++}
  else{row.push('Needs '+missing.join(' and '));waiting++}
 }
 matrix.push([...row,R.descriptor(a),a.group||'none',a.effect,a.cost]);
}
const q=k=>'"'+k.replaceAll('"','""')+'"';
fs.writeFileSync(path.resolve(__dirname,'../Compatibility.csv'),'\ufeff'+matrix.map(r=>r.map(q).join(',')).join('\r\n')+'\r\n');
console.log({ready,waiting,wrong,unavailable});
