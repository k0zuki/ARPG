const fs=require('fs');require('./open.cjs')(async p=>{
 console.log(await p.evaluate(()=>[build.hero,script.end,q.width]));
 await p.locator('main').screenshot({path:'scratch/arms/home.png'});
 const rows=await p.evaluate(()=>{
  let frames=[];
  for(let id of order){
   const b=fresh(id,true);let plan=score(kit,b);
   let k=peak(id);
   for(let j of [k,k+.37]){
    paint(plan,j);frames.push(q.toDataURL().split(',')[1])
   }
  }
  return frames
 });
 rows.forEach((v,i)=>fs.writeFileSync('scratch/arms/k'+i+'.png',Buffer.from(v,'base64')));
 await p.setViewportSize({width:390,height:900});await p.screenshot({path:'scratch/arms/m.png',fullPage:true});
},true)
