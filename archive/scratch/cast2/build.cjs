const fs=require('fs'),{chromium}=require('playwright');
const source='scratch/cast2/',root='output/Cast-II/',get=p=>fs.readFileSync(p,'utf8');
const names=['Vaidilutė','Herkus the Smith','Ferryman Skirgaila','Krivis','Beekeeper Birutė','Vingaudas the Guardian','Seer Rimgaila','The Huntress Austėja','Ragana','Butautas of the Village'];
const q=[606,570,570,584,570,575,604,628,618,568,567,600],t=[1131,1126,1137,1145,1146,1162,1168,1176,1165,1145,1126,1124],u=[560,560,554,585,588,573,554,528,522,550,573,560];
let data=[
 [10,1077,1672,1380,907,550,82,89],
 [15,0,768,409,987,418,84,89],
 [11,538,1150,843,916,612,88,96],
 [11,1150,1672,1399,915,500,83,87],
 [12,0,u,321,926,497,78,82],
 [15,768,1536,1096,987,570,85,88],
 [12,1146,1672,1387,926,470,91,81],
 [16,0,768,423,999,595,80,82],
 [13,q,t,872,907,573,85,88],
 [16,768,1536,1154,997,502,79,86]
].map(([sheet,left,right,centre,foot,width,size,focus],i)=>({name:names[i],sheet,left,right,centre,foot,width,size,focus}))
const files=[...fs.readdirSync(root+'Portraits').filter(f=>f.endsWith('.png')).sort().map(f=>'Portraits/'+f),...['01-Vaidilute.png','Trio-2,3,4.png','Trio-5,6,7.png','Trio-8,9,10.png','Ford.png','Pair-2,6.png','Pair-8,10.png'].map(f=>'Studies/'+f)]
if(files.length!==17)throw Error('Missing portraits')
fs.writeFileSync(root+'Cast.json',JSON.stringify({art:files,characters:data},null,2))
const url=(p,mime='image/png')=>'data:'+mime+';base64,'+fs.readFileSync(p).toString('base64');
let html=get(source+'board.html').replace('@@cast@@',JSON.stringify(data)).replace('@@license@@',()=>get('MonoGame/Game/Assets/Noto-LICENSE.txt'));
for(let [n,font] of [['serif','Serif-Regular'],['sans','Sans-Bold']])html=html.replace('@@'+n+'@@',url('/usr/share/fonts/truetype/noto/Noto'+font+'.ttf','font/ttf'));
const rel=html.replace('@@pics@@',()=>JSON.stringify(files.map((file,i)=>i<10||i===14?file:url(root+file))));fs.writeFileSync(root+'Open-Cast.html',rel);
const out='output/VELNIO-NESTI-Cast-II.html';
fs.writeFileSync(out,html.replace('@@pics@@',()=>JSON.stringify(files.map(file=>url(root+file)))));
(async()=>{
 const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox']});
 try{
 const p=await browser.newPage({viewport:{width:1600,height:1200}});
 let errors=[];p.on('pageerror',err=>{errors.push(err);console.error(err)});
 await p.route('https://preview.invalid/**',route=>{const file=decodeURIComponent(new URL(route.request().url()).pathname.slice(1));return route.fulfill({path:file==='cast'?out:root+(file||'Open-Cast.html')})});
 await p.goto('https://preview.invalid/');await p.evaluate(async()=>{await window.loaded;return true});
 fs.mkdirSync(root+'Figures',{recursive:true})
 for(let i=0;i<10;i++){
  const png=await p.evaluate(i=>{const el=document.createElement('canvas');el.width=760;el.height=1040;
   const h=data[i].sheet===15?(i===5?966:885):data[i].sheet===16?(i===7?900:964):900;
   figure(el.getContext('2d'),i,380,1000,h);return el.toDataURL('image/png').split(',')[1]},i)
  fs.writeFileSync(root+files[i].replace('Portraits','Figures'),Buffer.from(png,'base64'));
 }
 await p.evaluate(()=>{
  const el=document.createElement('section');el.id='review';
  document.body.append(el);
  for(const i of [1,5,7,9]){
   const div=document.createElement('div');div.className='review-item';
   div.append(art[i].cloneNode());
   const f=document.createElement('canvas');f.width=600;f.height=690;solo(f,i);
   div.append(f);
   const cap=document.createElement('strong');cap.textContent=names[i];div.append(cap);el.append(div)
  }
 });
 await p.addStyleTag({content:`
 #review{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));padding:16px;gap:14px;background:#0a1012;width:1600px}
 #review .review-item{position:relative;overflow:hidden;isolation:isolate;aspect-ratio:1.55;border:1px solid #554b39}
 #review .photo{width:100%;height:100%;object-position:88% 50%}
 #review .review-item:before{content:"";position:absolute;inset:0;z-index:-1;background:linear-gradient(90deg,#03090cbd,#03090c55 30%,transparent 55%),linear-gradient(0deg,#070e10d9,transparent 25%)}
 #review canvas{width:40%;height:78%;left:0%;bottom:16%;position:absolute;object-fit:contain;object-position:center bottom;filter:drop-shadow(0 6px 6px #050907bc)}
 #review strong{font:normal 26px Ink;letter-spacing:-.3px;position:absolute;bottom:5%;left:5%;color:#f3e5c4;text-shadow:0 2px 6px #000b}
 #review strong:before{content:'';position:absolute;width:72px;height:1px;background:#c39050;left:2px;bottom:118%}
 `});
 await p.evaluate(()=>Promise.all(Array.from(document.querySelectorAll('#review img')).map(i=>i.decode())));
 await p.locator('#review').screenshot({path:root+'Four.png'});
 await p.evaluate(()=>document.querySelector('#review').remove());
 for(let i=0;i<3;i++){await p.locator('nav button').nth(i).click();
 const el=p.locator(i===2?'#fordview':'#folio');if(i===2)await p.addStyleTag({content:'main{width:1280px;padding:0}'});
 await el.screenshot({path:root+['Cast-Portraits.png','Cast-Figures.png','Cast-Ford.png'][i]});
 }
 await p.click('nav button:nth-child(1)');
 await p.locator('.card').nth(6).click();
 await p.locator('#detail').screenshot({path:root+'Rimgaila.png'});
 await p.keyboard.press('Escape');
 await p.locator('.card').nth(3).click();
 await p.locator('#detail').screenshot({path:source+'test.png'});
 for(let i=0;i<10;i++){await p.keyboard.press('ArrowRight');const n=await p.innerText('#who');if(n!==names[(i+4)%10])throw Error(n)}
 await p.keyboard.press('Escape');
 console.log('names, views and navigation checked');
 await p.addStyleTag({content:'main{width:100%;padding:0 3vw}'});
 await p.setViewportSize({width:390,height:844});await p.screenshot({path:source+'small.png'});
 console.log(await p.evaluate(()=>Array.from(document.querySelectorAll('.label')).filter(el=>el.clientWidth<el.scrollWidth).map(el=>el.innerText)));
 await p.goto('https://preview.invalid/cast',{timeout:90000});await p.evaluate(async()=>{await window.loaded;return true});
 console.log('standalone',await p.evaluate(()=>[art.length,art.every(i=>i.complete&&i.naturalWidth>0),document.documentElement.scrollWidth]));
 if(errors.length)throw Error(errors)
 }finally{await browser.close()}})()
