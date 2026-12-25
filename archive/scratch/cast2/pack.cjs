const fs=require('fs'), {chromium}=require('playwright')
const dir='output/Cast-II/', read=f=>fs.readFileSync(dir+f,'utf8')
const prior=JSON.parse(read('Cast.json'))
const current=prior.art.slice(0,10), art=[...current,...current.map(x=>x.replace('Portraits','Figures')), 'Studies/Ford.png']
const characters=prior.characters.map(({name,width,size,focus},i)=>({name,sheet:10+i,left:0,right:760,centre:380,foot:1000,width,size,focus,height:[900,885,900,900,900,966,900,900,900,964][i]}))
const home=read('Open-Cast.html').replace(/const images=.*?;\n/,()=> 'const images='+JSON.stringify(art)+';\n')
.replace(/const data=.*?;\n/,()=> 'const data='+JSON.stringify(characters)+';\n')
.replace('art[14]','art[20]').replace(/z=height\/\(d.sheet[^;]+;/,'z=height/d.height;')
fs.writeFileSync(dir+'Gallery.html',home)
fs.writeFileSync(dir+'Roster.json',JSON.stringify({art,characters},null,2))
const url=f=>'data:image/png;base64,'+fs.readFileSync(dir+f).toString('base64')
const standalone='output/VELNIO-NESTI-Cast-II.html'
fs.writeFileSync(standalone,home.replace(/const images=.*?;\n/,()=> 'const images='+JSON.stringify(art.map(url))+';\n'))
;(async()=>{
 const b=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox']})
 try {
 for(let [file,w] of [['Gallery.html',1366],['single',390]]){
 const p=await b.newPage({viewport:{width:w,height:820}})
 const errors=[]
 p.on('pageerror',err=>errors.push(err.message.slice(0,90)))
 await p.route('https://preview.invalid/**',r=>{let f=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:f==='single'?standalone:dir+f})})
 await p.goto('https://preview.invalid/'+file,{timeout:90000});await p.evaluate(async()=>{await window.loaded;return true})
 const ok=await p.evaluate(()=>{if(!art.every(i=>i.complete&&i.naturalWidth>0))return false;
 const g=document.getElementById('model').getContext('2d')
 for(let i=0;i<10;i++){select(i); if(!g.getImageData(0,0,600,690).data.some(v=>v>100))return false}
 return true})
 if(!ok||errors.length)throw Error('Asset error '+errors)
 await p.keyboard.press('Escape');await p.locator('nav button').nth(2).click()
 await p.locator('#stage').click({position:{x:Math.floor((await p.locator('#stage').boundingBox()).width/2),y:Math.floor((await p.locator('#stage').boundingBox()).height*.68)}})
 if(await p.innerText('#who')!=='The Huntress Austėja')throw Error('Ford navigation failed')
 await p.locator('#detail').screenshot({path:'scratch/cast2/final-'+w+'.png'})
 await p.close();console.log(file,w,'verified')
 }
 }finally{await b.close()}
})()
