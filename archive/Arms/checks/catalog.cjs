const fs=require('fs'),{PNG}=require('pngjs'),assert=require('node:assert/strict');
const data=require('../rules.json'),kit=require('../bench')(data,require('../rules')),cues=require('../cues');
const {textures,clips}=require('../art/effects.json');
const sheets=textures.map(t=>PNG.sync.read(fs.readFileSync('Arms/art/'+t.file)));
const occupied=textures.map(t=>new Uint8Array(t.width*t.height));
for(const [id,clip] of Object.entries(clips)){
 for(const {page,rect:[x,y,w,h],origin:[dx,dy]} of clip.frames){
  const s=sheets[page];assert(x>=0&&y>=0&&x+w<=s.width&&y+h<=s.height);
  assert(Number.isInteger(dx)&&Number.isInteger(dy));let ok=false;
  for(let j=y;j<y+h;j++)for(let i=x;i<x+w;i++){
   const k=i+j*s.width;if(occupied[page][k]++)throw Error('Overlap '+id);
   if(s.data[4*k+3])ok=true
  }
  assert(ok,id+' empty')
 }
}
const csv=[['Support','ID','Family','Reference skill','Other supports','Other actives','Visual cue','Reusable clip IDs','Mechanic','Cost']];
for(const l of data.supports){
 const [cue,refs]=cues[l.id],b=kit.sample(l.id),s=b.slots[0],name=o=>kit.R.S[o.skill].name;
 for(const k of refs.split(' '))assert(clips[k],k+' missing');
 csv.push([l.name,l.id,l.family,name(s),s.links.filter(k=>k!==l.id).map(k=>kit.R.L[k].name).join(' + '),b.slots.slice(1).map(name).join(' + '),cue,refs,l.effect,l.cost])
}
const dir='output/Arsenal/';fs.mkdirSync(dir,{recursive:true});
fs.writeFileSync(dir+'Support-guide.csv','\ufeff'+csv.map(r=>r.map(s=>'"'+s.replaceAll('"','""')+'"').join(',')).join('\r\n')+'\r\n');
console.log(csv.length-1,'cue mappings. All effect frames have content and fit in disjoint rectangles.')
