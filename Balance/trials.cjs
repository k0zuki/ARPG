'use strict';
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const db=require('./balance.json'),m=require('./model')(db,require('./director'));
const n=+(process.argv[2]||200),start=db.trial.seed;
const groups=[
 ['linked','regular',1,{}],['noLinks','regular',1,{nolinks:true}],['starter','regular',1,{starter:true}],
 ['learning','learning',1,{}],['practised','practised',4,{}],['route','regular',4,{}],['dressed','regular',4,{remedies:true}],['trainedDressed','practised',4,{remedies:true}],
 ['capped','regular',4,{remedies:true,remedyLimit:1}],['trainedCapped','practised',4,{remedies:true,remedyLimit:1}]
];
const round=x=>Math.round(x*100)/100;
function describe(v){
 const avg=f=>round(v.reduce((a,b)=>a+f(b),0)/v.length),count=f=>v.filter(f).length;
 const mid=f=>{const z=v.map(f).filter(n=>n!=null).sort((a,b)=>a-b);return z.length?round((z[Math.floor((z.length-1)/2)]+z[Math.floor(z.length/2)])/2):null};
 return {n:v.length,level2:count(x=>x.l2!=null),medianL2:mid(x=>x.l2),medianL3:mid(x=>x.l3),medianFirstHP:mid(x=>x.firstHP),
 at90:count(x=>x.hp90>0),medianHP90:mid(x=>x.hp90),at240:count(x=>x.hp>0),medianClearHP:mid(x=>x.hp||null),
 avgKills:avg(x=>x.kills),medianTime:mid(x=>x.time),avgHits:avg(x=>x.hits),avgThreats:avg(x=>x.threats),
 avgPeak:avg(x=>x.peak),avgLevel:avg(x=>x.level),plague:count(x=>x.visitor),spirit:avg(x=>x.night),
 passed:[1,2,3,4].map(t=>v[0].rooms>=t?count(x=>x.completed>=t):null)}
}
const out={seedStart:start,groups:{}},runs=[];
for(const [id,profile,rooms,opts] of groups){
 const byHero={},all=[];
 for(const h of db.heroes){
  let rows=[];
  for(let i=0;i<n;i++){
   const trial=m.run(h.id,start+i,profile,rooms,opts);const x=trial.summary[0];
   for(const z of trial.summary){
    assert(z.hp>=0&&z.hp<=h.hp);assert(z.kills<=z.generated);assert.equal(z.alive,z.hp>0);
    assert(z.plague<=1);assert(z.seconds<=db.trial.duration)
    if(opts.remedyLimit)assert(z.remedies<=opts.remedyLimit);
   }
   assert.equal(h.hp+x.healed-x.damageTaken,x.hp);
   let row={seed:start+i,hero:h.id,group:id,rooms,l2:x.firstLevel,l3:x.firstExtra,firstHP:x.firstLinkHP,hp90:x.hp90,hp:x.hp,kills:x.kills,level:x.level,hits:x.hits,threats:x.threats,peak:x.peak,time:x.seconds,visitor:x.plague,night:x.spirit,seen:x.generated,remedies:trial.summary.reduce((n,r)=>n+r.remedies,0),completed:trial.summary.filter(s=>s.alive).length};
   rows.push(row);all.push(row);runs.push(row)
  }
  byHero[h.id]=describe(rows)
 }
 const total=describe(all);out.groups[id]={profile,rooms,byHero,total};console.log(id,'90s',total.at90,'240s',total.at240,'route',total.passed,'of',total.n,'L2',total.medianL2)
}
for(const h of Object.keys(out.groups.linked.byHero)){
 for (let id of ['route','capped','dressed','trainedCapped','trainedDressed']) {
  const expected=id.startsWith('trained')?'practised':'linked';
  assert.equal(out.groups[expected].byHero[h].at240,out.groups[id].byHero[h].at240)
 }
}
fs.writeFileSync(path.join(__dirname,'summary.json'),JSON.stringify(out,null,1));
fs.writeFileSync(path.join(__dirname,'runs.ndjson'),runs.map(r=>JSON.stringify(r)).join('\n')+'\n');
console.log(runs.length,'runs recorded')
