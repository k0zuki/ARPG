const fs=require('fs'),{spawn}=require('child_process'),{once}=require('events');
require('./browser.cjs')(async p=>{
await p.evaluate(()=>{
 const canvas=(w,h)=>{let c=document.createElement('canvas');c.width=w;c.height=h;return c};
 const base=canvas(1280,572),frame=canvas(1280,572),source=canvas(304,171),render=painter(source,art,atlas);
 const g=base.getContext('2d',{alpha:false}),z=frame.getContext('2d',{alpha:false});z.imageSmoothingEnabled=false;
 const gold='#e6ac63',cream='#f3e5c4',pale='#bcbeb2',line='#50422f';
 function txt(s,x,y,size,color=cream,font='Ink',align='left'){
  g.font=size+'px '+font;g.textAlign=align;g.fillStyle=color;g.fillText(s,x,y)
 }
 let timings=[3.45,1.96,2.1,3.55,3.97,1.94,2.75,1.69,3.24,1.92,2.98,3.35,2.17];
 let stages=[3,0,1,2,0,0,3,1,3,2,1,3,0];
 let plans,stage;
 window.makeFrame=i=>{
  const n=Math.floor(i/84),f=i%84,sec=timings[n]*f/84;
  if(f===0){
   const id=order[n]||'hammer',v=field[id],b=n===12?skin(examples[0]):fresh(id,true);
   stage=stages[n];plans=[score(kit,b,0,{plain:true}),score(kit,b)];
   const background=g.createLinearGradient(0,0,1000,460);
   background.addColorStop(0,'#26241d');background.addColorStop(.52,'#101819');background.addColorStop(1,'#0c1316');
   g.fillStyle=background;g.fillRect(0,0,1280,572);
   g.imageSmoothingEnabled=true;g.imageSmoothingQuality='high';g.drawImage(icon(id),35,5,97,97);
   txt(S[id].name,154,54,39);txt(names[b.hero]+'    /    '+v.item,156,84,18,pale);
   txt('V E L N I O   N E Š T I',1256,47,19,cream,'Ink','right');
   txt('SKUODAS     /     '+(n===12?'ALTERNATE SET':key(n)+'   OF   12'),1256,79,15,gold,'Salt','right');
   g.fillStyle=line;g.fillRect(20,103,1240,1);
   txt('BARE',22,137,16,gold,'Salt');txt('FIVE LINKS',654,137,16,gold,'Salt');
   txt(n===12?examples[0].name:v.label,1257,137,21,cream,'Ink','right');
   for(let x of [20,652]){g.strokeStyle=line;g.strokeRect(x-.5,150.5,609,343)}
   g.imageSmoothingEnabled=false;
   for(let [j,l] of b.slots[0].links.entries()){
    const x=22+249*j;
    g.drawImage(art.seals,...atlas.supports[l].rect,x,509,48,48);
    txt(L[l].name,x+53,539,17,cream,'Ink');
   }
  }
  z.drawImage(base,0,0);
  for(let j=0;j<2;j++){render(plans[j],sec,{stage});z.drawImage(source,20+632*j,151,608,342)}
  z.fillStyle=gold;z.fillRect(20,494,1240*(f+1)/84,2);
  z.fillStyle='#080d11';z.globalAlpha=Math.max(0,1-Math.min(f,83-f)*.3);z.fillRect(0,0,1280,572);z.globalAlpha=1;
  return frame.toDataURL('image/jpeg',.965).split(',')[1]
 }
});
const ff=spawn('ffmpeg',['-hide_banner','-loglevel','error','-y','-threads','2','-f','image2pipe','-framerate','24','-vcodec','mjpeg','-i','-','-vf','scale=1280:572:out_range=tv,format=yuv420p','-an','-vcodec','libx264','-preset','veryfast','-threads','2','-crf','16','-movflags','+faststart','output/Arsenal/Arsenal-in-motion.mp4'],{stdio:['pipe','ignore','inherit']});
try {
for(let i=0;i<84*13;i+=6){
 const list=await p.evaluate(n=>Array.from({length:6},(_,j)=>makeFrame(n+j)),i);
 for(let [j,f] of list.entries()){const bytes=Buffer.from(f,'base64');if(!ff.stdin.write(bytes))await once(ff.stdin,'drain')}
 if(i%84===0)console.log(i)
}
} finally{ff.stdin.end();console.log(await once(ff,'close'))}
})
