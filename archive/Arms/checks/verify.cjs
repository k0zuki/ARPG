// Root command: node Arms/checks/verify.cjs
const assert=require('node:assert/strict'),fs=require('fs');
const data=require('../rules.json'),kit=require('../bench')(data,require('../rules')),score=require('../score');
const {fresh,R,order,sample,examples,skin}=kit,{S,L}=R,atlas=require('../atlas.json');
const stats={skills:order.length,supports:data.supports.length,examplePlans:examples.length,isolatedPairs:0,livePairs:0,legalCombinations:0,activeCombinations:0};
assert.equal(order.length,12);assert.equal(data.supports.length,42);
function finitePlan(s){
 assert(s.end>0&&Number.isFinite(s.end));assert(s.events.length);
 for(let e of s.events){
  if(![e.t,e.d,e.x,e.y,...(e.to||[])].every(Number.isFinite)||e.d<=0||e.t<0)throw Error('Malformed cue '+JSON.stringify(e));
  if(e.k!==undefined)assert(s.foes[e.k])
 }
}
for(let id of order){
 assert(atlas.weapons[id]);let b=fresh(id,true);assert(R.valid(b));assert.equal(R.check(b).ready,5);
 assert.equal(score(kit,b,0,{plain:true}).focal.active.size,0);
 for(let h of data.heroes){
  b.hero=h.id;assert.equal(atlas.actors[h.id].hand.length,5);
  for(let phase of [0,1,3,4])finitePlan(score(kit,b,0,{phase,dense:phase===0}));
 }
 b=fresh(id);const bare=score(kit,b);
 for(let l of data.supports){
  b.slots[0].links=[l.id];let p=score(kit,b);
  stats.isolatedPairs++;finitePlan(p);
  if(p.focal.active.has(l.id)){
   stats.livePairs++;assert.notDeepEqual(p.events,bare.events,id+' + '+l.id+' has no visual cue')
  }else assert.deepEqual(p.events,bare.events,'Dormant '+id+' + '+l.id+' leaked into the preview');
 }
}
for(let l of data.supports){
 let b=sample(l.id);assert(atlas.supports[l.id]);assert(R.valid(b));
 let s=score(kit,b);assert.equal(s.state.ready,s.state.total);finitePlan(s);
 b.slots[0].links.pop();assert.notDeepEqual(s.events,score(kit,b).events,l.id+' has no visual cue')
}
for(let ex of examples){
 let b=skin(ex);assert(R.valid(b));assert.equal(R.check(b).ready,R.check(b).total,ex.name);
 for(let i=0;i<b.slots.length;i++)for(let phase of [0,1,3,4]){
   const s=score(kit,b,i,{multi:true,phase,dense:true});finitePlan(s);
   let rev=skin(b);rev.slots.forEach(a=>a.links.reverse());
   assert.deepEqual(s.events,score(kit,rev,i,{multi:true,phase,dense:true}).events,ex.name+' changes with socket order')
 }
}
const storm=skin(examples[0]),arcs=b=>score(kit,b).events.filter(e=>e.style==='arc').length;
assert.equal(arcs(storm),3);
storm.slots[0].links.shift();assert.equal(arcs(storm),0);
storm.slots.push({skill:'jar',links:[]});assert.equal(arcs(storm),3);
const single=[];
let seed=3739;
function random(){seed=(Math.imul(seed,1664525)+1013904223)>>>0;return seed/4294967296}
for(const ex of [...order.map(id=>fresh(id)),...examples]){
 for(let idx=0;idx<ex.slots.length;idx++)for(let n=0;n<10;n++){
  const b=skin(ex),rolled=kit.roll(b,idx,random);
  if(ex.slots.length===1)assert.equal(rolled.length,5);
  if(!rolled)continue;
  b.slots[idx].links=rolled;assert(R.valid(b));const p=score(kit,b,idx,{multi:true});
  assert.equal(p.state.ready,p.state.total);finitePlan(p)
 }
}
for(const id of order){
 const b=fresh(id),a=b.slots[0],skill=S[id];
 const pool=data.supports.filter(l=>l.fit.some(t=>t==='*'||skill.tags.includes(t))&&!R.unsupported(skill,l));
 const counts=[0,0,0,0,0,0];
 function walk(start){
  const n=a.links.length;stats.legalCombinations++;
  const report=R.check(b);if(report.ready===n){
   stats.activeCombinations++;counts[n]++;
   const p=score(kit,b);finitePlan(p);
  }
  if(n===5)return;
  for(let j=start;j<pool.length;j++){
    const l=pool[j];
    if(l.group&&a.links.some(k=>L[k].group===l.group))continue;
    a.links.push(l.id);walk(j+1);a.links.pop()
  }
 }
 walk(0);
 single.push({id,counts})
}
console.log(stats);console.table(single.map(({id,counts})=>({id,...counts,total:counts.reduce((x,y)=>x+y)})));
if(process.argv.includes('--report')){
 fs.mkdirSync('output/Arsenal',{recursive:true});
 fs.writeFileSync('output/Arsenal/Coverage.json',JSON.stringify({scope:'Default owner, choice 1, one active, no talents or patron, unordered unique compatible supports, all dependencies live. Counts by number of links start at zero. Counts are plans, not different pictures.',stats,skills:single},null,2))
}
