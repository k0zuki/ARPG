const {chromium}=require('playwright'),fs=require('fs');
(async()=>{
const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']})
try{
const p=await browser.newPage({viewport:{width:1280,height:844},deviceScaleFactor:1});
p.on('pageerror',e=>console.log(e.message.slice(0,200)))
await p.addInitScript(()=>window.testing=true);
await p.route('https://local.invalid/**',r=>{let file=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:'Forest/'+(file||'Explore.html')})});
await p.goto('https://local.invalid/');await p.evaluate(async()=>{await window.loaded;return true});
for(let i=0;i<7;i++){
 const name=await p.evaluate(i=>{
  if(!window.scenes)window.scenes=[];
  local=[3.06,5.3,1.08,4.2,6.1,4,2.1][i];sky=[16.2,22,17.42,6.9,13,16.9,18.7][i];
  mode=[1,2,3,1,1,2,1][i];wetness=mode===3?1:mode===2?.76:0;
  atmosphere();go(i);draw();
  const c=canvas(512,288);let ctx=c.getContext('2d');ctx.imageSmoothingQuality='high';ctx.drawImage(q('play'),0,0,512,288);
  window.scenes.push(c);return sites[i][0].replaceAll(' ','-')
 },i);
 await p.locator('#frame').screenshot({path:'output/Skuodas/Views/0'+(i+1)+'-'+name+'.png'})
}
await p.setViewportSize({width:1600,height:950});
await p.evaluate(()=>{
 mapView(true);
 const paper=document.createElement('section');paper.id='paper';
 const symbol=document.querySelector('.mark').outerHTML;
 paper.innerHTML=`<style>
 #paper{width:1600px; padding:26px 32px 32px;background:linear-gradient(125deg,#151f1f,#081113 55%,#111b1b);color:#e7ddc6;}
 .kicker{display:flex;align-items:center;gap:12px;font:14px Salt;letter-spacing:3.3px;color:#d9ab6e}
 #paper h2{color:#f8eaca;margin:4px 0 0;font:normal 43px Ink;letter-spacing:0}
 #paper .intro{display:flex;align-items:flex-end;justify-content:space-between;margin-bottom:22px}
 #paper .group{display:flex;align-items:flex-end;gap:34px;padding-bottom:5px}
 #paper .group div{display:grid;gap:3px;min-width:135px}
 #paper .group strong{font:normal 28px Ink}
 #paper small{font:13px Salt;letter-spacing:1.55px;color:#b1bfaf;text-transform:uppercase}
 #paper .grid{display:grid;grid-template-columns:1000px 512px;gap:24px}
 #paper .pic{width:512px;display:grid;grid-template-rows:288px 55px 288px 55px;row-gap:0;align-content:space-between}
 #paper .pic canvas{display:block;box-shadow:0 0 0 1px #8a6c45}
 #paper .label{display:flex;justify-content:space-between;align-items:center;font:23px Ink;}
 #paper .label b{font:15px Salt;color:#d9ab6e;margin-right:10px}
 #paper .label small{letter-spacing:1.5px}
 </style><div class="intro"><div><div class="kicker">${symbol} VELNIO NEŠTI &nbsp; / &nbsp; ŽEMAITIJA &nbsp; · &nbsp; 1259</div><h2>Forest near Skuodas</h2></div>
 <div class="group"><div><small>Camera spans</small><strong>5 × 6</strong></div><div><small>Walkable</small><strong>67.2%</strong></div><div><small>West to east</small><strong>32–40 s</strong></div><div><small>Both circuits</small><strong>70 s</strong></div></div></div>
 <div class="grid"><div id="land"></div><div class="pic">
 <div id="oaktop"></div><div class="label"><span><b>01</b> Split Oak</span><small>Afternoon &nbsp; / &nbsp; Clear</small></div>
 <div id="fordtop"></div><div class="label"><span><b>03</b> Alder Ford</span><small>Dusk &nbsp; / &nbsp; Storm</small></div>
 </div></div>`;
 paper.querySelector('#land').append(q('chart'));
 paper.querySelector('#oaktop').append(window.scenes[0]);
 paper.querySelector('#fordtop').append(window.scenes[2]);
 document.body.replaceChildren(paper);
});
await p.locator('#paper').screenshot({path:'output/Skuodas/Forest-map.png'})
}finally{await browser.close()}})().catch(e=>{console.error(e.message.slice(0,400));process.exitCode=1})

