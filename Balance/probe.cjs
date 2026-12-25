const db=require('./balance.json'),make=require('./model'),director=require('./director');
if(process.argv[4])db.trial.profiles.regular=Number(process.argv[4]);
const M=make(db,director),n=Number(process.argv[2]||80),rooms=Number(process.argv[3]||1);
let table=[];
for(let h of db.heroes){
 let runs=Array.from({length:n},(_,i)=>M.run(h.id,i+1259,'regular',rooms)),a=runs.map(x=>x.summary[0]),sum=f=>Math.round(a.reduce((s,r)=>s+f(r),0)/a.length*10)/10;
 table.push([h.id,sum(x=>100*(x.hp90>0)),sum(x=>100*x.alive),sum(x=>x.hp),sum(x=>x.hits),sum(x=>x.threats),sum(x=>x.kills),sum(x=>x.firstLevel||240),sum(x=>x.level),sum(x=>x.kills90),Math.round(100*runs.filter(x=>x.alive).length/n)])
}
console.log('hero     90s    240s    hp   hits    threats   kills  L2  lvl   K90    end');for(let row of table)console.log(row.map(t=>('       '+t).slice(-7)).join(' '))
