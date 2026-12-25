const fs=require('fs');
const get=p=>fs.readFileSync(p,'utf8'),uri=(p,mime='image/png')=>'data:'+mime+';base64,'+fs.readFileSync(p).toString('base64');
const root='Forest/',dir='output/Skuodas/';
fs.mkdirSync(dir,{recursive:true});
const files={floor:'floor',alder:'alder',timber:'timber',undergrowth:'undergrowth',title:'after-rain',vaidilute:'vaidilute'};
const base=get(root+'index.tpl').replace('@@font1@@',uri(root+'art/NotoSerif-Regular.ttf','font/ttf')).replace('@@font2@@',uri(root+'art/NotoSans-Bold.ttf','font/ttf')).replace('@@license@@',()=>get(root+'art/Noto-LICENSE.txt')).replace('@@scene@@',()=>get(root+'scene.json')).replace('@@engine@@',()=>get(root+'forest.js')+'\n'+get(root+'ambient.js')+'\n'+get(root+'live.js'));
for(const single of [false,true]){
 const assets={};for(const [k,v] of Object.entries(files)){let path='art/'+v+'.png';assets[k]=single?uri(root+path):path}
 fs.writeFileSync(single?dir+'Forest-near-Skuodas.html':root+'Explore.html',base.replace('@@assets@@',()=>JSON.stringify(assets)))
}

