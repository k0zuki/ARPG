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
const data=await p.evaluate((a)=>{
 return [[100,68,16],[46,37,22],[69,32,14],[7,67,13],[25,47,16],[184,75,15],[29,68,12],[53,44,16],[60,84,11],[104,119,15],[182,58,22],[24,70,21]].map(([x,y,h],i)=>{
 [me.x,me.y]=snap([x,y]);jumpCamera();sky=h;mode=1;wetness=0;local=3.35;atmosphere();world();return q('play').toDataURL().split(',')[1]})
},prefix);
data.forEach((v,i)=>fs.writeFileSync('scratch/rev/'+prefix+'-'+i+'.png',Buffer.from(v,'base64')));
}finally{await browser.close()}})().catch(e=>{console.error(e.message.slice(0,400));process.exitCode=1})
