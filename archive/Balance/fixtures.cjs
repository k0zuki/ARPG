'use strict';
// Reference outputs for a future C# damage resolver. Neutral sky, open flank, no statuses.
const fs=require('node:fs'),path=require('node:path'),db=require('./balance.json');
const model=require('./model')(db,require('./director'));
function expected(source,target,raw,type){
 const damage=model.packet(raw,type,target);
 return {source,target:target.id,raw,type,damage,hits:Math.ceil(target.hp/damage)}
}
const out={
 version:db.version,
 skills:db.skills.flatMap(s=>db.enemies.map(e=>expected(s.id,e,s.raw,s.type))),
 enemies:db.enemies.flatMap(e=>db.heroes.map(h=>expected(e.id,h,e.attack.raw,e.attack.type)))
};
fs.writeFileSync(path.join(__dirname,'fixtures.json'),JSON.stringify(out,null,1)+'\n');
console.log('Reference cases exported',out.skills.length,out.enemies.length);
