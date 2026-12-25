const assert=require('node:assert/strict'),d=require('../src/rules.json');
const {S,L,H,N,valid,check,invest,block}=require('../src/rules.js')(d);
function plan(rows,nodes=[],hero='farmer'){return {hero,choice:0,god:'none',nodes,slots:rows.map(([skill,...links])=>({skill,links}))}}
let pairs=0,base=0;
for(let a in S)for(let l in L){
 let b=plan([[a,l]]);assert(valid(b));let r=check(b);pairs++;base+=r.ready;
 assert.equal(r.ready+Object.keys(r.sets[0].missing).length,1)
}
const pass=b=>{assert(valid(b));let r=check(b);assert.equal(r.total,r.ready,b.name+' '+JSON.stringify(r.sets.map(q=>q.missing)))}
for(let b of d.builds){
 pass(b);let q=structuredClone(b);q.slots.reverse().forEach(x=>x.links.reverse());pass(q);
 let bt={nodes:[]};for(let k of b.nodes){assert(!invest(bt,k));bt.nodes.push(k)}
}
const p=plan([['hammer','charge','conduct','release','bolt'],['jar']]);pass(p);
p.slots.pop();assert.deepEqual(Object.keys(check(p).sets[0].missing),['conduct']);
p.nodes=['30','31','32','33','34'];pass(p);
assert(check(plan([['bow','bolt','bleed']])).sets[0].missing.bleed);
assert(!valid(plan([['bow','chain','pierce']])));
assert(!valid(plan([['hammer','bolt','frost']])));
assert(!valid(plan([['sweep','rain'],['hammer','rain']])));
assert(!valid(plan([['sweep'],['sweep']])));
assert(!valid(plan([['hammer','heavy','after','shards','echo','fracture','blood']])));
assert(!valid(plan([['sweep'],['fork'],['eye'],['omen'],['hammer']])));
assert(!valid(plan([['bow']],['37'])));
assert(!valid(plan([['bow']],['00','01','02','03','04','05','06','07','08','10','11','12','13'])));
assert.equal(check(plan([['swarm','chain']])).ready,0);
pass(plan([['swarm','chain']],['30','35','36','37','38']));
pass(plan([['hammer','toll','after'],['song']]));
assert.equal(check(plan([['hammer','toll','after']])).ready,1);
pass(plan([['hammer','fracture','shards','echo'],['sweep']]));
assert.equal(check(plan([['hammer','echo','shards','fracture']])).ready,0);
assert(block(plan([['bow','orbit']]),0,'return'));
for(const k in N){
 let nodes=[];function add(i){if(nodes.includes(i))return;N[i].parents.forEach(add);assert(!invest({nodes},i));nodes.push(i)} add(k);assert(valid(plan([['bow']],nodes)))
}
for(const k in H)assert(S[H[k].starter]&&H[k].masteries.length===3);
let unlock={};
for(let l in L)for(let a in S){
 const group=[['hammer','heavy','fracture','shards','echo'],['song'],['eye'],['jar'],['bow','flint'],['swarm'],['sweep'],['spear'],['altar'],['drum'],['fork'],['omen']];
 for(const extra of [[],['bolt'],['bolt','charge'],['after'],['flint'],['heavy','fracture'],['heavy','fracture','shards']]){
 let b=plan([[a,l,...extra],...group.filter(x=>['song','eye','jar'].includes(x[0])&&x[0]!==a)]);
 if(valid(b)&&check(b).sets[0].active.has(l))unlock[l]=true;
 }
}
assert.deepEqual(Object.keys(L).filter(k=>!unlock[k]),[]);
console.log({pairs,readyWithoutOtherLinks:base,allSupportsReachable:Object.keys(unlock).length,treeNodes:Object.keys(N).length,presets:d.builds.length});
const r=require('../src/rules.js')(d);
assert(r.block(plan([['song']]),0,'bolt'));
assert(r.block(plan([['bow']]),0,'shards'));
assert(r.check(plan([['fork','fracture']])).ready===1);
let swap=plan([['hammer','toll'],['song']],['10','11','12','13','14']);
pass(swap);
swap.nodes.pop();
assert(check(swap).ready===0);
let shapes=0;
function perm(xs){
 if(!xs.length)return [[]];
 return xs.flatMap((x,i)=>perm(xs.filter((_,k)=>k!==i)).map(rest=>[x,...rest]));
}
for(const t of d.builds){
 const b=structuredClone(t);
 const before=check(t);
 for(const [idx,a] of b.slots.entries())for(const order of perm(a.links)){
  b.slots[idx].links=order;pass(b);
  const c=check(b);assert.deepEqual([...c.shared].sort(),[...before.shared].sort());
  assert.equal(c.sets[idx].interval,before.sets[idx].interval);shapes++;
 }
}
console.log('Full within-slot permutations checked:',shapes);
