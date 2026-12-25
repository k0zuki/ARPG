const {chromium}=require('playwright'),fs=require('fs'),{spawn}=require('child_process'),{once}=require('events');
(async()=>{
const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']})
try{
const p=await browser.newPage({viewport:{width:1280,height:844},deviceScaleFactor:1});
p.on('pageerror',e=>console.log(e.message.slice(0,200)))
await p.addInitScript(()=>window.testing=true);
await p.route('https://local.invalid/**',r=>{let file=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:'Forest/'+(file||'Explore.html')})});
await p.goto('https://local.invalid/');await p.evaluate(async()=>{await window.loaded;return true});
await p.evaluate(()=>{
 const frame=canvas(1280,720),z=frame.getContext('2d',{alpha:false});
 window.makeFrame=i=>{
   const t=i/24,l=t%6;
   if(i%144===0){
    let idx=floor(i/144);local=0;light=0;flock=[];flyAt=100;watcher=null;watchAt=100;survey=false;wetUntil=-1;flash=true;flashAt=100;
    sky=[15.8,18.3,22.2,5.3][idx];mode=[1,3,2,1][idx];wetness=mode===3?1:mode===2?.76:0;
    me.right=false;atmosphere();go([0,2,1,3][idx]);
    if(idx===0){flyAt=.08}
    if(idx===1){flashAt=2.15}
    if(idx===3){visitEdge()}
   }
   if(t<6){sky=15.8+l*.69;if(i===54)walkTo([104,64]);if(i===100)cast(0)}
   else if(t<12){if(i===216)walkTo([34,70])}
   else if(t<18){if(i===354)walkTo([49,40])}
   else {sky=19.2+l*.084;if(i===508)walkTo([10,70])}
   let count=floor((i+1)*60/24)-floor(i*60/24);
   for(let j=0;j<count;j++)tick(1/60);
   if(t>=6&&t<12)survey=(t>9.6&&t<11.48);
   world();drawHUD();
   z.imageSmoothingEnabled=false;z.drawImage(screen,0,0,1280,720);z.drawImage(hud,0,0);
   z.textAlign='right';z.font='16px Salt';z.fillStyle='#ffdfa8';z.shadowColor='#080a0c';z.shadowBlur=5;
   if(t>=18){z.textAlign='left';z.fillStyle='#ffedcd';z.font='29px Ink';const v=z.createLinearGradient(0,0,290,0);v.addColorStop(0,'#081219');v.addColorStop(.8,'#081219');v.addColorStop(1,'#08121900');z.fillStyle=v;z.fillRect(0,43,286,50);z.fillStyle='#ffedcd';z.fillText('West Bank',29,76);z.font='16px Salt';z.textAlign='right';z.fillStyle='#ffdfa8'}
   z.fillText(phase.toUpperCase()+'     /     '+pad(floor(sky))+':'+pad(floor(sky*60)%60),1248,49);z.shadowBlur=0;
   z.fillStyle='#05090d';z.globalAlpha=clamp(1-min(l,6-l)*4.7);z.fillRect(0,0,1280,720);z.globalAlpha=1;
   return frame.toDataURL('image/jpeg',.952).split(',')[1]
 }
});
const ff=spawn('ffmpeg',['-hide_banner','-loglevel','error','-y','-threads','2','-f','image2pipe','-framerate','24','-vcodec','mjpeg','-i','-','-vf','scale=1280:720:out_range=tv,format=yuv420p','-an','-vcodec','libx264','-preset','veryfast','-threads','2','-crf','16','scratch/rev/cut.mp4'],{stdio:['pipe','ignore','inherit']});
for(let i=0;i<576;i+=6){
 const list=await p.evaluate(n=>Array.from({length:6},(_,j)=>makeFrame(n+j)),i);
 for(let [j,f] of list.entries()){const bytes=Buffer.from(f,'base64');if((i+j)%72===36)fs.writeFileSync('scratch/rev/check-'+(i+j)+'.jpg',bytes);if(!ff.stdin.write(bytes))await once(ff.stdin,'drain')}
 if(i%72===0)console.log(i)
}
ff.stdin.end();console.log(await once(ff,'close'));
}finally{await browser.close()}})().catch(e=>{console.error(e.message.slice(0,500));process.exitCode=1})

