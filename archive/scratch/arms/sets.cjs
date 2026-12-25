const {chromium}=require('playwright'),fs=require('fs');
(async()=>{
const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']})
try{
const p=await browser.newPage({viewport:{width:1280,height:844},deviceScaleFactor:1});
p.on('pageerror',e=>console.log(e.message.slice(0,200)))
await p.addInitScript(()=>window.testing=true);
const prefix=process.argv[2]||'new';
await p.route('https://local.invalid/**',r=>{let file=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:(prefix==='old'?'scratch/rev/previous/':'Forest/')+(file||'Explore.html')})});
await p.goto('https://local.invalid/');await p.evaluate(async()=>{await window.loaded;return true});
const data=await p.evaluate(()=>{
 drawHero=()=>{};heat=(...x)=>{};drawFlight=()=>{};
 return [[100,68,16.3],[27,73,18.3],[46,37,22.2],[100,68,22.3]].map(([x,y,h],i)=>{
 [me.x,me.y]=snap([x,y]);jumpCamera();sky=h;mode=1;wetness=0;local=3.35;atmosphere();world();return q('play').toDataURL().split(',')[1]})
});
data.forEach((v,i)=>fs.writeFileSync('Arms/art/set'+i+'.png',Buffer.from(v,'base64')));
}finally{await browser.close()}})().catch(e=>{console.error(e.message.slice(0,400));process.exitCode=1})
