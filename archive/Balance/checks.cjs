'use strict';
const fs=require('node:fs'),path=require('node:path'),assert=require('node:assert/strict');
const db=require('./balance.json'),dir=require('./director'),M=require('./model')(db,dir),G=require('./summary.json');
assert.deepEqual([db.heroes.length,db.enemies.length,db.skills.length,db.supports.length],[10,24,12,42]);
for(const list of [db.heroes,db.enemies,db.skills,db.supports])assert.equal(list.length,new Set(list.map(x=>x.id)).size);
for(let unit of [...db.heroes,...db.enemies]){
 assert(unit.hp>0&&unit.armour>=0);assert.deepEqual(Object.keys(unit.resist),db.elements);
 for(let [k,v] of Object.entries(unit.resist)){
  assert(v>=-25&&v<=60);assert.equal(M.packet(100,k,unit),100-v)
 }
}
for(const s of db.skills)for(const e of db.enemies){
 let hit=M.packet(s.raw,s.type,e),ref=s.type==='physical'?s.raw*100/(100+e.armour):s.raw*(100-e.resist[s.type])/100;
 assert.equal(hit,Math.round(ref));
 if(s.type==='physical')assert.equal(M.packet(s.raw,s.type,e,{armour:0}),s.raw)
}
for(const h of db.heroes)for(const e of db.enemies){
 const a=e.attack;assert(a.period>a.tell&&a.tell>0);
 const dmg=M.packet(a.raw,a.type,h),n=Math.ceil(h.hp/dmg);assert(n>=4);assert((n-1)*dmg<h.hp&&n*dmg>=h.hp)
}
const m=M.enemies['livonian.shield'],k=M.enemies['teutonic.knight'];
assert.equal(M.packet(120,'physical',m),92);
assert.equal(M.packet(120,'physical',m,{power:.9*.85}),71);
assert.equal(M.packet(120,'physical',m,{guard:25}),69);
assert.equal(M.packet(120,'physical',m,{armour:0}),120);
assert.equal(M.packet(120,'lightning',k,{bonus:M.bonus('lightning',12,true)}),152);
assert.equal(M.packet(120,'lightning',m,{power:.85*.85}),95);
assert.equal(M.packet(100,'spirit',m,{shock:true,curses:99}),143);
assert.equal(M.packet(100,'cold',{resist:{cold:95}}),40);assert.equal(M.packet(100,'cold',{resist:{cold:-99}}),125);
assert.equal(M.bonus('fire',14,false),8);assert.equal(M.bonus('spirit',23,true),8);
assert.equal(M.bonus('physical',12,true),0);assert.equal(M.bonus('cold',0,true),10);
const d=dir({encounters:db.trial.encounters},()=>0);assert.equal(d.night(5),false);assert.equal(d.night(20),true);
assert.equal(d.next({hour:12,elapsed:44}).length,5);assert.equal(d.next({hour:12,elapsed:45}).length,1);assert.equal(d.next({hour:12,elapsed:46}).length,5);
const rows=fs.readFileSync(path.join(__dirname,'runs.ndjson'),'utf8').trim().split('\n').map(l=>JSON.parse(l));
for(const [id,g] of Object.entries(G.groups)){
 const block=rows.filter(x=>x.group===id);assert.equal(block.length,g.total.n);
 assert.equal(new Set(block.map(x=>x.hero+'-'+x.seed)).size,g.total.n);
 for(const h of db.heroes){
  const samples=block.filter(r=>r.hero===h.id),sum=g.byHero[h.id];
  assert.equal(samples.length,sum.n);assert.equal(sum.at240,samples.filter(x=>x.hp>0).length);
  assert.equal(sum.at90,samples.filter(x=>x.hp90>0).length);
  assert.equal(sum.level2,samples.filter(x=>x.l2!=null).length);
  assert.deepEqual(sum.passed.slice(0,g.rooms),Array.from({length:g.rooms},(_,i)=>samples.filter(x=>x.completed>i).length))
 }
}
for(let id of ['singer','smith','keeper','witch']){
 const a=M.run(id,5000,'regular',4,{remedies:true});
 assert.deepEqual(a,M.run(id,5000,'regular',4,{remedies:true}));
 const record=rows.find(x=>x.seed===5000&&x.hero===id&&x.group==='dressed');assert.equal(a.summary[0].kills,record.kills);
 assert.equal(a.summary.filter(x=>x.alive).length,record.completed)
}
console.log('Passed. 288 player packet checks, 240 hostile packet checks, armour, conversion, weather, timing gates, summary counts and deterministic replays.');
