const f=require('../../Forest/forest.js'),r=f.report();console.log({...r,routes:r.routes.map(({name,length,seconds})=>[name,length,seconds])});
console.log(r.routes[6].path)
for(let i=0;i<7;i++)if(!f.clear(...f.Pt(i)))console.log(i,'site blocked');
