const fs=require('node:fs'),path=require('node:path');
const dir=path.join(__dirname,'../outputs/skuodas-balance');fs.mkdirSync(dir,{recursive:true});
const read=f=>fs.readFileSync(path.join(__dirname,f),'utf8');
const art=(n,type='image/png')=>'data:'+type+';base64,'+fs.readFileSync(path.join(__dirname,'../Arms/art/',n)).toString('base64');
const data={DB:read('balance.json'),RESULTS:read('summary.json'),ART:JSON.stringify(Object.fromEntries(['actors','weapons','units'].map(n=>[n,art(n+'.png')]))),ATLAS:read('../Arms/atlas.json'),UNITS:read('../Enemies/atlas.json'),SCRIPT:['director','model','desk'].map(n=>read(n+'.js')).join('\n'),SET:art('set0.png'),SERIF:art('NotoSerif-Regular.ttf','font/ttf'),SANS:art('NotoSans-Bold.ttf','font/ttf')};
const html=read('desk.tpl').replace(/@([A-Z]+)@/g,(_,n)=>data[n]);
fs.writeFileSync(path.join(dir,'First-Crossing.html'),html+'\n<!--'+read('../Arms/art/Noto-LICENSE.txt')+'-->');fs.copyFileSync(path.join(__dirname,'balance.json'),path.join(dir,'balance.json'))
