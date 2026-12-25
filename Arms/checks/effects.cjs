// Bake small reusable effects from the compositor, without a particular formation or hero.
const fs=require('fs'),assert=require('node:assert/strict');
require('./browser.cjs')(async p=>{
 const {pages,manifest}=await p.evaluate(()=>{
  const recipes=[],add=(id,type,col,d,params={},anchor='target')=>recipes.push({id,anchor,event:{type,col,t:0,x:0,y:0,k:0,d,...params}});
  for(let col of ['iron','bolt','frost','fire','eye','answer','honey','water','song','bone','drum','bow','straw','moss'])add('hit-'+col,'hit',col,.37,{size:1});
  for(let skill of ['hammer','sweep','spear','fork']){
   const size={hammer:48,sweep:64,spear:80,fork:48}[skill],col={hammer:'iron',sweep:'water',fork:'straw',spear:'iron'}[skill];
   add(skill,'blow',col,.635,{skill,size},'caster');
   add(skill+'-after','blow',col,.58,{skill,size,repeat:true},'cast origin')
  }
  add('call','front','song',1,{rad:64},'cast origin');
  add('answer','front','answer',1,{rad:64,flip:1},'cast origin');
  add('return','front','song',1,{rad:64,back:true},'cast origin');
  add('beat','front','drum',1,{rad:64,drum:true},'cast origin');
  add('shade','shade','answer',2.1,{},'cast origin');
  add('knot','knot','song',.78);
  add('darnumas','knot','song',.78,{double:true});
  add('discord','knot','eye',.78,{double:true});
  add('lightning','strike','bolt',.38);
  add('lifting','lift','iron',.47,{heavy:true},'caster');
  add('tithe','burst','answer',.67,{rad:32});
  add('wax','burst','fire',.59,{rad:21});
  add('discharge','burst','bolt',.72,{rad:48});
  add('bell','burst','drum',.67,{rad:51});
  add('last-word','burst','answer',.74,{rad:44});
  add('altar','hearth','fire',5,{rad:48},'ground');
  add('coals','hearth','fire',2,{rad:32,minor:true},'ground');
  add('wet','pool','water',4,{rad:48},'ground');
  add('rain','rain','water',.71,{rad:52},'ground');
  add('bee','bee','honey',1.25,{j:1},'target');
  add('bee-wax','bee','fire',1.25,{j:1},'target');
  add('splash','dust','water',.65,{count:18});
  add('dust','dust','iron',.45,{count:8});
  add('critical','star','honey',.43,{size:19});
  add('banked-hit','star','song',.72,{size:28});
  add('impale','tines','iron',1.12);
  add('extra-tines','tines','iron',1.38,{extra:true});
  for(let j=1;j<=3;j++)add('charge-'+j,'charge','bolt',.82,{charged:j});
  for(let [type,col,d] of [
   ['shatter','iron',.45],['break','iron',.7],['pin','eye',1.38],['eye','eye',1.53],['omen','bone',1.53],
   ['bleed','eye',1.38],['poison','moss',1.38],['slow','water',1.38],['ice','frost',1],['steam','bone',.9],
   ['store','honey',1.36],['bank','song',1.5],['price','eye',.52],['speed','straw',.46]
  ])add(type,type,col,d,{},['price','speed','bank'].includes(type)?'caster':'target');
  for(let [style,col] of [['arrow','bow'],['arc','bolt'],['thread','eye'],['copy','answer'],['shard','iron'],['dart','honey'],['jar','water'],['chip','water']]){
   add(style,'flight',col,style==='jar'?.57:.31,{style,to:[48,0],lob:style==='jar'?32:0},'source')
  }
  add('orbit','orbit','bow',2,{style:'arrow',n:1},'caster');
  add('three-arrows','orbit','bow',2,{style:'arrow',n:3},'caster');
  const canvas=(w,h)=>{let c=document.createElement('canvas');c.width=w;c.height=h;return c};
  const cell=canvas(320,320),ctx=cell.getContext('2d',{willReadFrequently:true}),render=painter(cell,art,atlas);
  const defs={},buffer=[],width=2048;
  for(let {id,anchor,event:e} of recipes){
   const count=Math.max(6,Math.min(24,Math.ceil(e.d*18)));
   const frames=[];
   if(defs[id])throw Error('Duplicate '+id);
   defs[id]={event:e.type,palette:e.col,anchor,duration:e.d,frames};
   if(e.type==='flight')defs[id].displacement=[48,0];
   if(e.rad)defs[id].radius=e.rad;
   for(let j=0;j<count;j++){
    const time=(j+.5)*e.d/count;
    render({events:[e]},time,{layer:'fx',center:true});
    const pixels=ctx.getImageData(0,0,320,320).data;
    let left=320,top=320,right=-1,bottom=-1;
    for(let i=3;i<pixels.length;i+=4)if(pixels[i]){
     const x=(i>>2)%320,y=Math.floor((i>>2)/320);
     left=Math.min(x,left);right=Math.max(x,right);top=Math.min(top,y);bottom=Math.max(bottom,y)
    }
    if(!left||!top||right===319||bottom===319)throw Error('Clipped '+id);
    if(right===-1){frames.push(null);continue}
    const w=right-left+1,h=bottom-top+1,record={origin:[160-left,160-top]};
    frames.push(record);buffer.push({w,h,data:ctx.getImageData(left,top,w,h),record})
   }
  }
  const pages=[],textures=[];let x=1,y=1,height=0,tex=canvas(width,width),dst=tex.getContext('2d');
  function finish(){
   const out=canvas(width,Math.ceil((y+height+1)/32)*32);
   out.getContext('2d').drawImage(tex,0,0);
   textures.push({file:'effects-'+pages.length+'.png',width,height:out.height});
   pages.push(out.toDataURL().split(',')[1]);dst.clearRect(0,0,width,width);x=y=1;height=0
  }
  for(const z of buffer.sort((a,b)=>b.h-a.h||b.w-a.w)){
   if(x+z.w+1>width){x=1;y+=height+2;height=0}
   if(y+z.h+1>width)finish();
   dst.putImageData(z.data,x,y);
   z.record.page=pages.length;z.record.rect=[x,y,z.w,z.h];height=Math.max(height,z.h);x+=z.w+2
  }
  finish();
  return {pages,manifest:{format:1,units:'pixels and seconds',rect:'x y width height',origin:'anchor relative to top left',textures,clips:defs}}
 });
 const dir='Arms/art/';
 pages.forEach((v,i)=>fs.writeFileSync(dir+manifest.textures[i].file,Buffer.from(v,'base64')));
 fs.writeFileSync(dir+'effects.json',JSON.stringify(manifest,null,1));
 const all=Object.values(manifest.clips),frames=all.flatMap(v=>v.frames);
 assert(all.every(v=>v.frames.every(Boolean)));
 console.log(manifest.textures,all.length,'clips',frames.length,'frames',frames.filter(x=>!x).length,'blank frames')
})
