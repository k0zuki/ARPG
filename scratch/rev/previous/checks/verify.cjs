const {chromium}=require('playwright'),fs=require('fs');
fs.mkdirSync('output/Skuodas',{recursive:true});
(async()=>{
const browser=await chromium.launch({executablePath:process.env.CHROMIUM || (fs.existsSync('/usr/bin/chromium')?'/usr/bin/chromium':undefined),args:['--no-sandbox','--disable-dev-shm-usage']})
try{
const p=await browser.newPage({viewport:{width:1280,height:844},deviceScaleFactor:1});
let errors=[];p.on('pageerror',e=>errors.push(e.message.slice(0,200)));p.on('console',m=>{if(m.type()==='error')console.log(m.text().slice(0,120))})
await p.addInitScript(()=>window.testing=true);
await p.route('https://local.invalid/**',r=>{let file=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:file==='single'?'output/Skuodas/Forest-near-Skuodas.html':'Forest/'+(file||'Explore.html')})});
await p.goto('https://local.invalid/'+(process.argv.includes('single')?'single':''),{timeout:90000});await p.evaluate(async()=>{await window.loaded;return true});
for (let speedIndex=0;speedIndex<3;speedIndex++){let report=await p.evaluate(()=>{
 const log=[];
 for(let i=0;i<tours.length;i++)for(let rev of [false,true]){
  walkTour(i);let path=pathGroups[i].slice();
  if(rev){path.reverse();me.x=path[0][0];me.y=path[0][1];route=path.slice(1)}
  let frame=0;while(route.length&&frame<6000){tick(1/60);if(!clear(me.x,me.y))throw Error('walked into tree');frame++}
  log.push([tours[i][0]+(rev?' reverse':''),+stopwatch.toFixed(2),frame,dist(path.at(-1),vp())<.01?'OK':('blocked at '+vp()+' expected '+path.at(-1))])
 }
 let tests=0,fails=[];const random=randgen(798);
 for(let i=0;i<100;i++){
  const start=snap([random()*W,random()*H]),end=snap([random()*W,random()*H]);
  if(dist(start,end)<.01)continue;me.x=start[0];me.y=start[1];walkTo(end);
  let frame=0;while(route.length&&frame++<5600)walk(1/60);
  if(dist(end,vp())>.02)fails.push([start,end,vp()]);tests++
 }
 return {speed:moveSpeed(),log,tests,fails,buf:boosts,occ:report().percent,reach:report().reachable,ready}
});
console.log(JSON.stringify(report));
if(report.log.some(test=>test[3]!=='OK') || report.fails.length || !report.ready || report.speed!==6+speedIndex*1.5)process.exitCode=1;
await p.keyboard.press('m');await p.click('#pace');await p.keyboard.press('m')}
let r=await p.evaluate(()=>{
 go(0);local=0;sky=12;mode=1;wetness=0;atmosphere();cool=0;cast(1);const fire=pulses[0].hit;
 go(2);sky=23;atmosphere();cast(0);const song=pulses[0].hit,shallows=cell(me.x,me.y);
 go(0);mode=3;flash=true;flashAt=local+.72;let flashed=0;for(let i=0;i<480;i++){tick(1/60);flashed=Math.max(flashed,light)}
 cast(2);let bolt=pulses.at(-1).hit;
 flashControl();flashAt=local+.72;let after=0;for(let i=0;i<480;i++){tick(1/60);after=Math.max(after,light)}
 return {fire,song,bolt,shallows,flashed,after}
});console.log(r);
await p.keyboard.press('m');await p.locator('#route').selectOption('3');await p.click('#begin');
await p.evaluate(()=>{for(let i=0;i<120;i++)tick(1/60);draw()});
console.log('auto',await p.evaluate(()=>[view,goalName,stopwatch]));await p.keyboard.down('d');await p.evaluate(()=>tick(1/60));await p.keyboard.up('d');console.log('interruption',await p.evaluate(()=>route.length));
await p.click('#audio');await p.keyboard.press('p');console.log('sound/pause',await p.evaluate(()=>[sounds.on,paused]));
await p.keyboard.press('p');await p.click('#map');await p.keyboard.press('3');console.log('jump',await p.evaluate(()=>[current,vp()]));
await p.setViewportSize({width:390,height:844});await p.click('#map');await p.screenshot({path:'output/Skuodas/mobile-check.png'});console.log('mobile width',await p.evaluate(()=>document.documentElement.scrollWidth));
console.log('errors',errors); if(errors.length || r.fire!==35 || r.song!==65 || r.bolt!==110 || r.shallows!==3 || r.flashed!==1 || r.after!==0)process.exitCode=1
}finally{await browser.close()}})().catch(e=>{console.error(e.message.slice(0,500));process.exitCode=1})


