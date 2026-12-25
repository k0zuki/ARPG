// Compile a separate trial data set. Never rewrite the game catalogue.
const fs=require('node:fs'),path=require('node:path');
const src=require('../Arms/rules.json'),roster=require('../Enemies/roster.json'),kit=require('../Arms/bench')(src,require('../Arms/rules'));
const elements=['fire','cold','lightning','spirit','poison'];
function resist(v){return Object.fromEntries(elements.map((k,i)=>[k,v[i]]))}
const heroes=[
 // id, hp, armour, named resistances, starter support, next three skills
 ['singer',100,9,[10,5,0,22,5],'aidas','bow altar spear'],
 ['smith',111,20,[22,0,-5,0,5],'after','bow altar drum'],
 ['boatman',108,15,[0,20,5,12,0],'after','bow drum altar'],
 ['priest',107,12,[25,0,0,15,5],'coals','spear bow drum'],
 ['keeper',108,15,[5,0,5,5,25],'hive','drum bow spear'],
 ['rider',108,22,[5,10,-10,0,0],'skewer','hammer bow drum'],
 ['seer',105,10,[0,10,10,20,10],'focus','bow drum altar'],
 ['hunt',102,12,[0,12,5,5,15],'split','sweep drum altar'],
 ['witch',103,9,[0,10,0,20,22],'wake','drum bow sweep'],
 ['farmer',113,9,[5,5,0,5,12],'bleed','bow altar drum']
].map(([id,hp,armour,v,first,more])=>{
 const starter=src.heroes.find(h=>h.id===id).starter;
 const defaults={bow:'split',altar:'coals',spear:'skewer',hammer:'after',sweep:'after',drum:'aidas'};
 const path=[starter,...more.split(' ')].map((skill,i)=>({skill,level:2*i+1,link:i?defaults[skill]:first,linkLevel:2*i+2}));
 let used=new Set;for(let p of path){if(used.has(p.link))p.link=({coals:'widen',after:'heavy',aidas:'slow',skewer:'bleed'})[p.link];used.add(p.link)}
 for(const p of path)p.more=p.skill==='bow'?{9:'crit',11:'echo',13:'bolt',19:'conduct'}:['song','drum'].includes(p.skill)?{15:'mark',17:'rain'}:p.skill==='swarm'?{12:'wax',14:'tithe'}:{};
 return {id,name:kit.names[id],starter,hp,armour,resist:resist(v),path}
});
const combat={
 // hp, armour, fire cold lightning spirit poison, hit, attack start-to-start interval, mass, amber
 livonian:[
 [72,5,[0,0,0,0,0],10,2.4,1,1],
 [103,15,[0,5,0,0,0],14,3.2,1,1],
 [69,5,[0,5,0,0,0],12,4.7,1,1],
 [142,30,[5,5,-10,0,5],11,3.6,2,2],
 [210,40,[10,5,-10,5,10],21,4.2,2,3],
 [275,25,[5,10,-5,10,0],13,5.2,2,4],
 [96,5,[10,0,5,20,0],11,6.4,1,2],
 [385,35,[10,10,-10,10,10],23,5.5,3,6],
 [860,40,[10,15,-10,15,15],28,6.2,3,10]],
 teutonic:[
 [84,10,[5,5,0,0,0],11,2.7,1,1],
 [118,22,[5,5,-5,0,5],15,3.5,1,2],
 [80,10,[0,5,0,5,0],14,5.1,1,1],
 [168,40,[10,5,-10,5,5],12,3.9,2,2],
 [248,50,[10,10,-15,5,10],15,4.9,2,3],
 [315,30,[5,10,-5,10,5],15,5.6,2,4],
 [110,8,[10,5,0,25,5],13,7.2,1,2],
 [445,45,[10,15,-10,10,10],25,5.9,3,6],
 [990,50,[15,15,-15,15,15],30,6.7,3,10]],
 night:[
 [110,8,[-15,25,0,20,25],12,6,1,2],
 [81,0,[-10,25,5,15,20],9,4.2,1,1],
 [76,10,[0,10,0,5,15],11,3.4,1,1],
 [94,12,[5,-15,0,10,25],14,4.1,1,2]],
 plague:[
 [320,10,[-15,10,5,20,45],10,6.5,2,5],
 [290,15,[-10,5,0,15,40],9,7.1,2,5]]
};
const attacks=['Hatchet','Thrust','Bolt','Bash','Sword cut','Staff strike','Rebuke','Mace','Sword sweep','Reach','Drifting hem','Bound','Lunge','Linen strip','Seed patch'];
const enemies=roster.factions.flatMap(f=>f.order.map((n,i)=>{
 const role=roster.roles[n],[hp,armour,v,raw,period,mass,amber]=combat[f.id][i],id=f.id+'.'+role.id;
 const type=({6:'spirit',9:'spirit',10:'cold',13:'poison',14:'poison'})[n]||'physical';
 const extra={
 'teutonic.knight':{secondRaw:12,delay:0.9},'livonian.priest':{heal:25,targets:1,charges:1},
 'teutonic.priest':{heal:16,targets:3,charges:1},'night.wraith':{echoRaw:7,echoType:'spirit',echoAt:[1.1,3.1],markSeconds:4},
 'night.vele':{slowPct:20,slowSeconds:2},'night.kaukas':{slowPct:15,slowSeconds:1.5},
 'night.zaltys':{slowPct:25,slowSeconds:1.5},'plague.sheet':{sickness:true,patches:1,life:4},'plague.grain':{sickness:true,patches:3,life:5}
 }[id]||{};
 if(n===3)extra.frontReductionPct=f.id==='livonian'?25:35;
 return {id,faction:f.id,role:role.id,name:id==='livonian.master'?'Master of Livonia':role.name,hp,armour,resist:resist(v),mass,amber,attack:{name:attacks[n],type,raw,period,tell:role.tell,...extra}}
}));
const skills=kit.order.map(id=>{
 const {name,seconds,power,stagger,facts,effect}=kit.R.S[id];
 const adjust={omen:[58,2.7],eye:[76,1.8],swarm:[20,3],bow:[90,1.9]};
 return {id,name,raw:adjust[id]?.[0]??power,period:adjust[id]?.[1]??seconds,type:facts[0],stagger,originalRaw:power,originalPeriod:seconds,effect}
});
const rules={armourK:100,minResistPct:-25,maxResistPct:60,hitGrace:.7,levelHeal:2,restHealPct:30,remedyHP:15,remedyAtPct:65,remedyLevels:[14,16,18,20,22,24,26,28],firstCost:6,costStep:3,
dayFirePct:8,nightSpiritPct:8,rainColdLightningPct:10,daySeconds:480,
burn:{type:'fire',damage:12,seconds:3},poison:{type:'poison',damage:4,seconds:4,cap:5},bleed:{type:'physical',damage:10,seconds:3,moving:2},
impale:{type:'physical',damage:30,cap:3},curse:{perStackPct:10,cap:3,seconds:6},shock:{pct:10,seconds:3},sickness:{tickMaxPct:1,at:[2,4,6],healLossPct:30,minimumHP:1},slow:{capPct:25,grace:2},
stun:{threshold:100,seconds:1.2,decayDelay:1,decayPerSecond:20,expose:2,immunity:4},
collision:{perMass:40,stagger:60},mark:{bonusPct:50,seconds:4},omen:{spirit:30,seconds:4}};
const trial={weaponUpgradePct:12,duration:240,startHour:16,encounters:roster.encounters,
 arrivals:[0,17,28,37,48,59,69,79,89,99,108,117,126,134,142,150,158,166,174,182,190,200,208,216,224,232],
 phases:[{name:'Split Oak',teutonic:0.23,hp:1,hit:1,boss:'banner'},{name:'Alder Ford',teutonic:.42,hp:1.06,hit:1.02,boss:'marshal'},{name:'Western road',teutonic:.58,hp:1.12,hit:1.05,boss:'master'},{name:'Watch platform',teutonic:.72,hp:1.18,hit:1.08,boss:'master'}],
 profiles:{learning:.225,regular:.15,practised:.085},seed:5000};
const out={version:1,units:'Health and damage in points. Times in seconds. Resists in percentage points.',elements,rules,trial,heroes,enemies,skills,supports:src.supports};
fs.writeFileSync(path.join(__dirname,'balance.json'),JSON.stringify(out,null,2)+'\n');
for(let h of heroes){
 for(let lv=1;lv<=19;lv++){
 let b={hero:h.id,choice:1,god:'none',nodes:[],slots:h.path.filter(p=>lv>=p.level).map(p=>({skill:p.skill,links:lv>=p.linkLevel?[p.link,...Object.entries(p.more).filter(([a])=>lv>=+a).map(([,s])=>s)]:[]}))};
 let x=kit.R.check(b);if(!kit.R.valid(b)||x.ready!==x.total)throw Error(h.id+JSON.stringify(x.sets.map(l=>l.missing)))
 }
}
