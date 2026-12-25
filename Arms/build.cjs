const fs=require('fs'),dir='Arms/',out='output/Arsenal/';
fs.mkdirSync(out,{recursive:true});
const read=f=>fs.readFileSync(dir+f,'utf8'),uri=(f,type='image/png')=>'data:'+type+';base64,'+fs.readFileSync(dir+'art/'+f).toString('base64');
const names=['oak','ash','rye','actors','weapons','units','seals','set0','set1','set2','set3','vaidilute'];
const template=read('index.tpl').replace('@SERIF@',uri('NotoSerif-Regular.ttf','font/ttf')).replace('@SANS@',uri('NotoSans-Bold.ttf','font/ttf')).replace('@DATA@',()=>read('rules.json')).replace('@ATLAS@',()=>read('atlas.json')).replace('@SCRIPT@',()=>['rules','bench','score','paint','cues','strips','app'].map(x=>read(x+'.js')).join('\n')).replace('@LICENSE@',()=>read('art/Noto-LICENSE.txt'));
for(let full of [true,false]){
 const assets=Object.fromEntries(names.map(x=>[x,full?uri(x+'.png'):'art/'+x+'.png']));
 fs.writeFileSync(full?out+'The-Arsenal.html':dir+'Explore.html',template.replace('@ART@',()=>JSON.stringify(assets)))
}
