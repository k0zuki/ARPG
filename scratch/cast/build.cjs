const fs=require('fs'),{chromium}=require('playwright');
const source='scratch/cast/',root='output/Cast/',get=p=>fs.readFileSync(p,'utf8');
const names=['Vaidilutė','Herkus the Smith','Ferryman Skirgaila','Krivis','Beekeeper Birutė','Vingaudas the Guardian','Seer Rimgaila','The Huntress Austėja','Ragana','Butautas of the Village'];
const q=[606,570,570,584,570,575,604,628,618,568,567,600],t=[1131,1126,1137,1145,1146,1162,1168,1176,1165,1145,1126,1124],u=[560,560,554,585,588,573,554,528,522,550,573,560];
let data=[
 [10,1077,1672,1380,907,550,82,80],
 [11,0,538,279,916,516,86,86],
 [11,538,1150,843,916,612,88,92],
 [11,1150,1672,1399,915,500,83,87],
 [12,0,u,321,926,497,78,79],
 [12,u,1146,837,926,580,93,76],
 [12,1146,1672,1387,926,470,91,78],
 [13,0,q,307,907,620,80,74],
 [13,q,t,872,907,573,85,81],
 [13,t,1672,1395,907,502,87,76]
].map(([sheet,left,right,centre,foot,width,size,focus],i)=>({name:names[i],sheet,left,right,centre,foot,width,size,focus}))
const files=[...fs.readdirSync(root+'Portraits').filter(f=>f.endsWith('.png')).sort().map(f=>'Portraits/'+f),...['01-Vaidilute.png','Trio-2,3,4.png','Trio-5,6,7.png','Trio-8,9,10.png','Ford.png'].map(f=>'Studies/'+f)]
fs.writeFileSync(root+'Cast.json',JSON.stringify({art:files,characters:data},null,2))
const url=(p,mime='image/png')=>'data:'+mime+';base64,'+fs.readFileSync(p).toString('base64');
let html=get(source+'board.html').replace('@@cast@@',JSON.stringify(data)).replace('@@license@@',()=>get('MonoGame/Game/Assets/Noto-LICENSE.txt'));
for(let [n,font] of [['serif','Serif-Regular'],['sans','Sans-Bold']])html=html.replace('@@'+n+'@@',url('/usr/share/fonts/truetype/noto/Noto'+font+'.ttf','font/ttf'));
const rel=html.replace('@@pics@@',()=>JSON.stringify(files));fs.writeFileSync(root+'Open-Cast.html',rel);
const out='output/VELNIO-NESTI-Cast.html';
fs.writeFileSync(out,html.replace('@@pics@@',()=>JSON.stringify(files.map(file=>url(root+file)))));
(async()=>{
 const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox']});
 try{
 const p=await browser.newPage({viewport:{width:1600,height:1200}});
 let errors=[];p.on('pageerror',err=>{errors.push(err);console.error(err)});
 await p.route('https://preview.invalid/**',route=>{const file=decodeURIComponent(new URL(route.request().url()).pathname.slice(1));return route.fulfill({path:file==='cast'?out:root+(file||'Open-Cast.html')})});
 await p.goto('https://preview.invalid/');await p.evaluate(async()=>{await window.loaded;return true});
 for(let i=0;i<3;i++){await p.locator('nav button').nth(i).click();
 const el=p.locator(i===2?'#fordview':'#folio');if(i===2)await p.addStyleTag({content:'main{width:1280px;padding:0}'});
 await el.screenshot({path:root+['Cast-Portraits.png','Cast-Figures.png','Cast-Ford.png'][i]});
 }
 await p.click('nav button:nth-child(1)');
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
