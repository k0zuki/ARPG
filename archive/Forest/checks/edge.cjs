const {chromium}=require('playwright'),fs=require('fs');
(async()=>{
const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']})
try{
const p=await browser.newPage({viewport:{width:1280,height:844},deviceScaleFactor:1});
p.on('pageerror',e=>console.log(e.message.slice(0,200)))
await p.addInitScript(()=>window.testing=true);
const folder='output/Skuodas/';
fs.mkdirSync(folder,{recursive:true});
await p.route('https://local.invalid/**',r=>r.fulfill({path:folder+'Forest-near-Skuodas.html'}));
await p.goto('https://local.invalid/',{timeout:90000});await p.evaluate(async()=>{await window.loaded;return true});
await p.keyboard.press('g');await p.click('#edge');
const result=await p.evaluate(()=>{
 for(let i=0;i<161;i++)tick(1/60);
 draw();return {position:vp(),watcher,offMap:beyond(watcher.x,watcher.y),atRest:clear(...vp()),art:q('play').toDataURL().split(',')[1]}
});
fs.writeFileSync(folder+'Watcher.png',Buffer.from(result.art,'base64'));delete result.art;
if(!result.offMap||!result.atRest)throw Error('treeline preview failed');
console.log(result);
await p.keyboard.press('b');
await p.evaluate(()=>{go(2);sky=16;mode=1;wetness=0;watcher=null;atmosphere();draw()});
await p.locator('#frame').screenshot({path:folder+'Edges.png'});
await p.keyboard.press('b');
console.log(await p.evaluate(()=>{
 if(survey)throw Error('survey key');
 const groups=new Set(),dirs=new Set(),seen=new Set();let log=[];
 for(let i=0;i<26;i++){
  local=watchAt+.08;atmosphere();go(2);me.x=12;me.y=71;jumpCamera();
  watcher=null;flyAt=local;flock=[];ambientTick();
  if(!watcher||!beyond(watcher.x,watcher.y)||!solid(cell(watcher.x,watcher.y)))throw Error('bad placement');
  groups.add(flock.length);dirs.add(flock[0].dir);seen.add(watcher.tall);
  log.push([watcher.x,watcher.y,watcher.duration]);
  local+=7;ambientTick();if(watcher)throw Error('did not fade')
 }
 if(groups.size<3||dirs.size!==2||seen.size!==2)throw Error('missing ambient variation');
 go(2);me.x=12;me.y=71;jumpCamera();keys.add('a');for(let i=0;i<80;i++)tick(1/60);keys.clear();
 if(!contact||!clear(...vp()))throw Error('missing contact');
 const a=vp();walkTo([0,71]);const obstructed=notice;
 if(obstructed!=='Dense woodland')throw Error('blocked click');
 const bridge=pathfind([18,47],[36,47]);
 if(!bridge.length||bridge.some(p=>Math.abs(p[1]-47)>1))throw Error('bridge approach');
 return {groups:[...groups],dirs:[...dirs],seen:[...seen],touch:a,obstructed,bridge,eventCount:log.length}
}));
}finally{await browser.close()}})().catch(e=>{console.error(e.message.slice(0,400));process.exitCode=1})
