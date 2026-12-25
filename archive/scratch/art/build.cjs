const fs=require('fs'), {chromium}=require('playwright');
const source='scratch/art/', assets='output/Art-Direction/', read=p=>fs.readFileSync(p,'utf8');
const embed=(p,mime='image/png')=>'data:'+mime+';base64,'+fs.readFileSync(p).toString('base64');
let html=read(source+'folio.html');
for(let i=1;i<=8;i++)html=html.replace('@@'+i+'@@',embed(assets+fs.readdirSync(assets).find(n=>n.startsWith('0'+i+'-'))));
for(let [n,font] of [['serif','Serif-Regular'],['sans','Sans-Bold']])html=html.replace('@@'+n+'@@',embed('/usr/share/fonts/truetype/noto/Noto'+font+'.ttf','font/ttf'));
html=html.replace('@@script@@',()=>read(source+'ford.js')+'\n'+read(source+'guide.js')).replace('@@license@@',()=>read('MonoGame/Game/Assets/Noto-LICENSE.txt'));
const out='output/VELNIO-NESTI-Art-Direction.html';
fs.writeFileSync(out,html);
(async()=>{
const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox']});
try {
const p=await browser.newPage({viewport:{width:1376,height:960},deviceScaleFactor:1});
let errors=[];p.on('pageerror',err=>{errors.push(err);console.error(err)});p.on('console',m=>{if(m.type()=='error')console.log(m.text())});
await p.setContent(read(out));await p.evaluate(()=>window.loaded);
console.log('assets loaded',await p.evaluate(()=>Array.from(document.images).map(i=>[i.naturalWidth,i.naturalHeight])));
const stage=p.locator('.stage');
for(let k=0;k<6;k++){
 await p.locator('nav button').nth(k).click();
 const dims=await stage.boundingBox();console.log(k,dims);
 await p.screenshot({path:source+'test'+k+'.png'});
 if(k===2||k===5||k===4||k===0){
  await p.addStyleTag({content:'main{width:1280px !important;}'});
  await stage.screenshot({path:assets+({0:'13-Character-Select',2:'09-Ferry-Dialogue',5:'10-Alder-Ford-Target',4:'11-Pixel-Scale'}[k])+'.png'})
 }
 if(k==2){await p.locator('#translate').click();console.log(await p.locator('#saying').innerText())}
 if(k==4){await p.click('#motion');await p.waitForTimeout(360);await p.click('#motion');console.log('motion',await p.innerText('#counter'))}
}
await p.getByRole('button',{name:'Song light'}).click();await stage.screenshot({path:source+'dark.png'});
await p.getByRole('button',{name:'Song light'}).click();
await p.getByText('Compact',{exact:true}).click();await p.getByText('Song light',{exact:true}).click();await stage.screenshot({path:assets+'12-Compact-No-Light.png'});
await p.getByRole('button',{name:'Stride',exact:true}).click();await p.getByRole('button',{name:'Patrol',exact:true}).click();await p.getByText('Detailed',{exact:true}).click();await p.click('#scale');
console.log(await p.evaluate(()=>[heroheight,crowd,spell,pose,lite]));
await p.setViewportSize({width:390,height:820});await p.addStyleTag({content:'main{width:100% !important;}'});
await p.keyboard.press('3');await p.screenshot({path:source+'phone-dialogue.png'});await p.keyboard.press('1');await p.screenshot({path:source+'phone.png'});
for(let i=0;i<6;i++){await p.keyboard.press(''+(i+1));console.log('width '+i,await p.evaluate(()=>document.documentElement.scrollWidth))}
if(errors.length)throw Error('page errors')
}finally{await browser.close()}})()
