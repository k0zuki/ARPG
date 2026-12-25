const assert=require('node:assert/strict'),book=require('./roster.json'),make=require('./director.js');
const list=require('./atlas.json');assert.equal(new Set(list.map(a=>a.id)).size,24);
const d=make(book,()=>0);assert(d.night(20));assert(!d.night(19.999));assert(!d.night(5));assert(d.night(4.99));
const has=(a,s)=>a.some(t=>t.side===s);
for(let hour of [0,5,12,19,20,23]){
 const p=make(book,()=>0);
 assert(!has(p.next({hour,elapsed:44}),3));
 assert(!has(p.next({hour,elapsed:45,underCommand:true}),3));
 assert(!has(p.next({hour,elapsed:50,master:true}),3));
 assert(has(p.next({hour,elapsed:72}),3));
 assert(!has(p.next({hour,elapsed:141}),3));
 assert.equal(has(p.next({hour,elapsed:212}),2),p.night(hour));
 assert(!p.next({hour,elapsed:232,wraithActive:true}).some(t=>t.role===9));
}
let n=0,seed=1261;const rng=()=>((seed=(1664525*seed+1013904223)>>>0)/4294967296);
for(let i=0;i<10000;i++){
 const x=make(book,rng);let visits=0;
 for(let j=0;j<20;j++){
  const hour=(i+j)%24,wraithActive=j%3===0,master=j===17;
  const wave=x.next({hour,elapsed:j*12,army:i%2,wraithActive,master});
  if(has(wave,3)){visits++;assert(j*12>=45&&!master&&wave.length===1)}
  if(has(wave,2))assert(x.night(hour)&&!master);
  if(wraithActive)assert(wave.every(t=>t.role!==9));
  assert(wave.every(t=>book.factions[t.side].order.includes(t.role)))
 }
 assert(visits<=1);n+=visits
}
console.log('10,000 seeded encounters, 200,000 groups. Plague visits',n);
assert(n>220&&n<380);console.log('All rule checks passed.')
