const {chromium}=require('playwright'),fs=require('fs');
(async()=>{
const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']})
try{
const p=await browser.newPage({viewport:{width:1280,height:844},deviceScaleFactor:1});
p.on('pageerror',e=>console.log('error',e.message.slice(0,200)));p.on('console',m=>{if(m.type()==='error')console.log(m.text().slice(0,120))})
await p.addInitScript(()=>window.testing=true);
await p.route('https://local.invalid/**',r=>{let file=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:'Forest/'+(file||'Explore.html')})});
await p.goto('https://local.invalid/');await p.evaluate(async()=>{await window.loaded;return true});
console.log(await p.evaluate(()=>[ready,phase,boosts,visible.length]));
await p.screenshot({path:'scratch/forest/full.png'});
const snap=async file=>p.locator('#frame').screenshot({path:'scratch/forest/'+file+'.png'});
for(let i=0;i<7;i++){
await p.evaluate(i=>{sky=i===1?20:i===2?14:i===3?6.6:i===0?17.33:12;local=2.2+i*.4;mode=i===2?3:1;wetness=mode===3?1:0;atmosphere();go(i);draw()},i);
await snap('place'+i)}
await p.click('#map');await snap('overview');await p.click('#info');await snap('notes');
}finally{await browser.close()}})().catch(e=>{console.error(e.message.slice(0,300));process.exitCode=1})

