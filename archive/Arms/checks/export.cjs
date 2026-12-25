const fs=require('fs'),path=require('path'),assert=require('node:assert/strict');
const root='output/Arsenal/Sheets';
require('./browser.cjs')(async p=>{
 const list=await p.evaluate(()=>[
  ...order.map(id=>({id,group:'Basic',name:S[id].name,b:fresh(id)})),
  ...order.map(id=>({id,group:'Linked',name:field[id].label,b:fresh(id,true)})),
  ...data.supports.map(({id,name})=>({id,group:'Support',name,b:sample(id)}))]);
 const registry=[];
 for(let [i,item] of list.entries()){
  let entry={id:item.id,type:item.group,title:item.name,build:item.b,files:{}};
  const dir=path.join(root,item.group);fs.mkdirSync(dir,{recursive:true});
  for(let layer of ['cast','fx']){
   const {base64,meta,count,edge}=await p.evaluate(({item,layer})=>{
    const sc=score(kit,item.b),{out,meta}=takeSheet(sc,layer),ctx=out.getContext('2d',{willReadFrequently:true});
    const px=ctx.getImageData(0,0,out.width,out.height).data,[w,h]=meta.cell;
    let count=0,edge=0;
    for(let j=3;j<px.length;j+=4){
     if(!px[j])continue;
     count++;let x=(j>>2)%out.width%w,y=Math.floor((j>>2)/out.width)%h;
     if(!x||!y||x===w-1||y===h-1)edge++
    }
    const base64=out.toDataURL().split(',')[1];
    out.width=0;return {base64,meta,count,edge}
   },{item,layer});
   assert(count>1000,'Empty sheet '+item.id+' '+layer);assert(!edge,'Edge contact '+item.id+' '+layer+' '+edge);
   let file=item.group+'/'+item.id+'-'+layer+'.png';entry.files[layer]=file;delete meta.layer;entry.layout=meta;
   fs.writeFileSync(path.join(root,file),Buffer.from(base64,'base64'));
  }
  registry.push(entry);if(i%5===0)console.log(i+1,entry.title)
 }
 fs.writeFileSync(root+'/index.json',JSON.stringify({order:'row-major',units:'pixels and seconds',trigger:'Show triggers',entries:registry},null,1));
 console.log(registry.length*2,'sheets checked')
})
