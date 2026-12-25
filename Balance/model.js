'use strict';
// Combat arithmetic and a seeded, event-based pressure test. No map or input simulation.
// A threat is a telegraphed attack that can land if its source survives until release.
function engine(db,createDirector) {
 const R=db.rules,T=db.trial, byID=a=>Object.fromEntries(a.map(x=>[x.id,x]));
 const heroes=byID(db.heroes),enemies=byID(db.enemies),skills=byID(db.skills);
 const clip=(v,l,h)=>Math.max(l,Math.min(v,h));
 function packet(raw,type,target,opt={}){
  if(raw<=0)return 0;
  let def=type==='physical'?R.armourK/(R.armourK+Math.max(0,opt.armour??target.armour)):1-clip(target.resist[type],R.minResistPct,R.maxResistPct)/100;
  const n=raw*(opt.power??1)*(1+(opt.bonus??0)/100)*def*(1-(opt.guard??0)/100)*(opt.shock?1+R.shock.pct/100:1)*(1+R.curse.perStackPct*clip(opt.curses||0,0,R.curse.cap)/100);
  return Math.max(1,Math.floor(n+0.500000001))
 }
 function bonus(type,hour,wetSky){
  let day=hour<5||hour>=20?0:hour<8?(hour-5)/3:hour<17?1:(20-hour)/3;
  return type==='fire'?R.dayFirePct*day:type==='spirit'?R.nightSpiritPct*(1-day):wetSky&&['cold','lightning'].includes(type)?R.rainColdLightningPct:0
 }
 const cost=level=>R.firstCost+(level-1)*R.costStep;
 function rng(seed){
  let n=seed>>>0;
  return ()=>{n=(n+0x6d2b79f5)|0;let a=Math.imul(n^(n>>>15),1|n);a^=a+Math.imul(a^(a>>>7),61|a);return ((a^(a>>>14))>>>0)/4294967296}
 }
 function run(heroId,seed,profile='regular',rooms=1,options={}){
  const h=heroes[heroId],baseError=T.profiles[profile],factions=['livonian','teutonic','night','plague'];
  const roles=Object.fromEntries(factions.map(f=>[f,db.enemies.filter(e=>e.faction===f)]));
  let hp=h.hp,level=1,xp=0,alive=true,summary=[],log=[],secondsAlive=0,firstLevel=null;
  const track=(s,a,v)=>{if(options.trace)log.push([s,a,v,hp,level])};
  for(let room=0;room<rooms&&alive;room++){
   const phase=T.phases[room],r=rng(seed+room*5189),deck=rng(seed+room*5189+197833),director=createDirector({encounters:T.encounters},deck);
   let list=[],time=0,clock=0,sky=false,stamp=0,kills=0,hits=0,damageTaken=0,healed=0,threats=0,generated=0,peak=0,pressure=0,damage=0,prev=-10;
   let nightmare=-1,sick=-1,slow=-1,slowPct=0,plague=0,spirit=0,levelAt90=0,hp90=0,kills90=0;
   let next=0,queue=[],ready=h.path.map((v,i)=>2+i*.32),dmgBy={},nCast=0;
   let remedies=0,meter=0, offerings=0,bowCount=0,firstExtra=null,firstLinkHP=null;
   const later=(delay,action)=>queue.push({at:time+Math.round(delay*10),action});
   const heal=amt=>{const n=Math.min(h.hp-hp,Math.round(amt*(time<=sick?1-R.sickness.healLossPct/100:1)));hp+=n;healed+=n};
   const living=e=>e&&e.hp>0;
   function spawn(unit,i){
    const def=roles[factions[unit.side]][unit.role-(unit.side===2?9:unit.side===3?13:0)],a=def.attack;
    const wind=Math.round(a.tell*10),approach=['bow','priest','wraith','sheet','grain'].includes(def.role)?4:16;
    const hp=Math.round(def.hp*phase.hp);
    const e={d:def,hp,cap:hp,armour:def.armour,next:time+approach+Math.floor(deck()*9)+wind,near:time+14+Math.floor(deck()*6),stun:0,stagger:0,lastStun:0,
     curse:0,curseEnd:-1,mark:-1,doom:-1,heal:a.charges||0,impale:0,bleed:-1,burn:-1,poison:[],id:++stamp};
    generated++;list.push(e);if(unit.side===3)plague++;if(unit.side===2)spirit++
   }
   function patrol(){
    const t=time/10,under=list.some(e=>living(e)&&['master','marshal'].includes(e.d.role)),wraith=list.some(e=>e.d.role==='wraith'&&living(e)),visitor=list.some(e=>e.d.faction==='plague'&&living(e));
    const army=deck()<phase.teutonic?1:0,u=(role,side=army)=>({role,side});
    let units;
    if(t===200)units=[u({banner:5,marshal:7,master:8}[phase.boss],room===2?0:1),u(3),u(1),u(0)];
    else if(room===0&&t<45){
     units=(t===0?[0,0,0,1,2]:t===17?[0,0,1,0,1]:[0,0,1,2,3]).map(k=>u(k,0));
     if(wraith===false&&director.night(clock)&&deck()<T.encounters.nightShare)units[4]=u(10,2);
    }else{
     units=director.next({hour:clock,elapsed:t,army,underCommand:under,wraithActive:wraith,plagueActive:visitor});
     if(units[0].side!==3&&t>=60)for(let k=0;k<(t<120?2:t<175?4:6)+Math.min(room,1);k++)units.push(u(k%3===2?1:0));
    }
    if(!list.length)for(let k=0;k<ready.length;k++){
     // Delay target acquisition or release when new enemies enter the clearing.
     ready[k]=Math.max(ready[k],t+.35+Math.min(1.65,skills[h.path[k].skill].period*.6)*r())
    }
    units.forEach(spawn);track(t,'arrival',units.length)
   }
   function die(e,source){
    e.hp=0;kills++;xp+=e.d.amber;
    track(time/10,'kill',e.d.id);
    if(h.id==='priest'&&e.burn>=time&&++offerings===10){heal(10);track(time/10,'offering',10)}
    if((time<e.curseEnd||source==='eye')&&e.eye){
     const next=list.filter(z=>living(z)&&z!==e).slice(0,2);
     for(const z of next){z.curse=Math.min(R.curse.cap,(z.curseEnd>time?z.curse:0)+1);z.curseEnd=time+R.curse.seconds*10}
     if(h.id==='witch'&&next.length&&e.poison.some(t=>t>time))next[0].poison=[...next[0].poison,Math.max(...e.poison)].slice(-R.poison.cap)
    }
    if((time<e.curseEnd||source==='eye')&&e.wake&&source!=='wake'){
     for(const z of list.filter(x=>living(x)&&x!==e).slice(0,3))deal(z,70,'spirit','wake')
    }
    while(xp>=cost(level)){
     xp-=cost(level++);heal(R.levelHeal);
     if(options.remedies&&remedies<(options.remedyLimit??Infinity)&&room>0&&R.remedyLevels.includes(level)&&hp<=h.hp*R.remedyAtPct/100&&!h.path.some(p=>p.more[level])){heal(R.remedyHP);remedies++}
     if(!firstLevel){firstLevel=time/10;firstLinkHP=hp}
     if(level===3)firstExtra=time/10;
     track(time/10,'level',level)
    }
   }
   function deal(e,raw,type,source,opts={}){
    if(!living(e))return;
     const n=packet(raw,type,e.d,{armour:e.armour,bonus:bonus(type,clock,sky),shock:e.shock>time,curses:time<e.curseEnd?e.curse:0,...opts});
     if(type==='lightning')e.shock=time+R.shock.seconds*10;
    const actual=Math.min(e.hp,n);damage+=actual;dmgBy[source]=(dmgBy[source]||0)+actual;
    e.hp-=actual;if(e.hp===0)die(e,source)
   }
   function stagger(e,n){
    if(!n||!living(e))return;
    const s=R.stun;
    if(e.d.role==='master'&&e.stun+s.immunity*10>time&&e.stun>0)return;
    e.stagger=Math.max(0,e.stagger-Math.max(0,(time-e.lastStun)/10-s.decayDelay)*s.decayPerSecond)+n;e.lastStun=time;
    if(e.stagger>=s.threshold){
     e.stagger=0;e.stun=time+10*(e.d.role==='master'?s.expose:s.seconds);
     e.next=Math.max(e.next,e.stun+Math.ceil(10*e.d.attack.tell))
    }
   }
   function cast(slot,j){
    const id=slot.skill,s=skills[id],link=!options.nolinks&&!options.starter&&level>=slot.linkLevel?slot.link:'',rank=level;
    const extra=link?Object.keys(slot.more).filter(n=>+n<=rank).map(n=>slot.more[n]):[],L=k=>link===k||extra.includes(k);
    const melee=['spear','sweep','hammer','fork'].includes(id);
    const targets=list.filter(e=>living(e)&&(!melee||e.near<=time));
    if(!targets.length)return;
    const hex=id==='eye'||id==='omen';
    targets.sort((a,b)=>hex?b.hp-a.hp:a.id-b.id);
    const base=targets[0],num=n=>targets.slice(0,n),group=(n,chance)=>[base,...targets.slice(1).filter(()=>r()<chance).slice(0,n-1)];
    const timer=s.period*(L('after')?1.1:1),serial=++nCast;
    ready[j]=time/10+timer;
    const crit=L('crit')&&++bowCount%4===0;
    const weapon=1+(options.starter?0:T.weaponUpgradePct*room/100);
    const pow=weapon*(h.id==='keeper'&&id!=='swarm'?.85:1)*(L('skewer')||L('wake')?.9:L('hive')||L('aidas')?.8:L('coals')||L('bleed')?.85:L('widen')?.75:L('focus')?1.5:1)*(L('crit')?(crit?1.5:.9):1)*(L('mark')?.9:1)*(L('rain')?.85:1)*(L('conduct')?.85:1);
    function strike(e,mult=1,primary=true){
     if(!living(e))return;
     const guard=e.d.attack.frontReductionPct&&['bow','spear','hammer','fork'].includes(id)&&r()<.5?e.d.attack.frontReductionPct:0;
     const marked=id==='bow'&&e.mark>time;
     const bonus=marked?1+R.mark.bonusPct/100:1;
     const release=e.impale&&e.impaleFrom!==serial&&primary;
     const stored=release?e.impale:0;
     if(release)e.impale=0;
     const doom=e.doom>time&&primary;
     if(doom)e.doom=-1;
     deal(e,s.raw,L('bolt')?'lightning':s.type,id,{power:pow*mult*bonus,guard});
     if(marked)e.mark=-1;
     if(doom)deal(e,R.omen.spirit,'spirit','omen');
     if(stored)deal(e,R.impale.damage*stored,'physical','impale');
     if(!living(e))return;
     stagger(e,s.stagger*(h.id==='rider'&&id==='spear'?2:1)+(h.id==='smith'&&melee?15:0));
     if(primary&&id==='spear'){e.impale=Math.min(R.impale.cap,e.impale+1+Number(L('skewer')));e.impaleFrom=serial}
     if(primary&&(L('bleed')||marked&&h.id==='hunt'))e.bleed=time+R.bleed.seconds*10;
     if(primary&&(id==='sweep'||id==='fork'&&e!==base)&&r()<.32){
      deal(e,R.collision.perMass*(e.d.mass+Number(h.id==='boatman')),'physical','collision');stagger(e,R.collision.stagger);e.next+=6
     }
    }
    const curse=e=>{e.curse=Math.min(R.curse.cap,1+(time<e.curseEnd?e.curse:0));e.curseEnd=time+R.curse.seconds*10};
    const poison=e=>{e.poison=e.poison.filter(t=>t>time);if(e.poison.length>=R.poison.cap)e.poison.shift();e.poison.push(time+R.poison.seconds*10)};
    if(id==='song'||id==='drum'){
     const pack=group(9,.70);
     for(const e of pack){
      if(L('rain')){e.wet=time+30;e.burn=-1}
      strike(e);
      if(id==='song'&&rank>=3||L('mark')&&pack.indexOf(e)<2)e.mark=time+R.mark.seconds*10;
      if((id==='drum'||rank>=2)&&r()<.79)later(1,()=>{
       strike(e,1,false);
       if(r()<.32&&living(e)){
        e.next+=5;
        if(id==='song'&&rank>=5)curse(e)
       }
      });
      if(L('aidas')&&r()<.7)later(2.4,()=>strike(e,.625,false))
     }
    }else if(id==='altar'){
     const pack=group(L('widen')?6:4,L('widen')?.75:.56);
     for(const e of pack){
      const ticks=1+Math.floor(r()*5);
      for(let k=0;k<ticks;k++)later(k,()=>{deal(e,s.raw*pow,'fire',id);if(e.wet>time){e.wet=-1;e.burn=-1}else e.burn=time+R.burn.seconds*10})
     }
    }else if(id==='swarm'){
     const count=3+(L('hive')?2:0)+Number(h.id==='keeper'&&base.poison.some(t=>t>time));
     for(let k=0;k<count;k++){
      const offered=L('tithe')&&k===0,life=offered?2:L('wax')?3:4;
      const find=()=>living(targets[k%targets.length])?targets[k%targets.length]:list.find(living);
      for(let q=0;q<life;q++)later(.5+q,()=>{
       const dest=find();
       if(dest){deal(dest,s.raw*pow,s.type,id);poison(dest);if(L('wax')&&!(dest.wet>time))dest.burn=time+R.burn.seconds*10}
      });
      if(L('wax'))later(life,()=>{
       const dest=find();if(!dest)return;
       for(const z of [dest,...list.filter(x=>x!==dest&&living(x)).slice(0,1)]){
        deal(z,60,'fire','wax');if(offered)deal(z,80,'spirit','tithe')
       }
      })
     }
    }else if(hex){
     for(const e of num(id==='eye'?1:L('focus')?2:3)){
      if(id==='eye'){e.eye=true;e.wake=L('wake');poison(e)}
      strike(e);
      if(id==='omen'){e.mark=time+R.mark.seconds*10;e.doom=time+R.omen.seconds*10}
      curse(e)
     }
    }else if(id==='bow'){
     if(h.id==='hunt'&&time>=meter){base.mark=time+R.mark.seconds*10;meter=time+30}
     const target=targets.find(e=>e.mark>time)||base;
     strike(target);
     const other=targets.filter(e=>e!==target);
     if(L('split'))for(const e of other.slice(0,2))strike(e,.55,false);
     if(crit)for(const e of other.filter(living).slice(0,2)){
      deal(e,30*(L('echo')?.85:1),'physical','flint');
      if(L('echo'))later(.25,()=>deal(e,18,'physical','echo'))
     }
     if(L('conduct')&&target.wet>time)for(const e of other.filter(x=>living(x)&&x.wet>time).slice(0,3))deal(e,45,'lightning','arc')
    }else if(melee){
     const n={hammer:4,sweep:5,spear:3,fork:3+(h.id==='farmer'?4-h.path.filter(x=>x.level<=rank).length:0)}[id];
     const pack=group(n,{hammer:.53,sweep:.65,spear:.44,fork:.34}[id]);
     for(const e of pack){
      strike(e);
      if(L('after')&&r()<.72)later(.6,()=>strike(e,.6,false))
     }
    }else throw Error('Skill outside trial path '+id);
    if(L('coals')){
     base.burn=time+R.burn.seconds*10;
     for(let q=1;q<=2;q++)later(q,()=>deal(base,25,'fire','coals'))
    }
   }
   function hostile(e,raw,kind,effect=true){
    if(!alive||time-prev<Math.round(10*R.hitGrace))return;
    threats++;
    const a=e.d.attack,roll=clip(baseError*(1+(1-a.tell)*.35)*(1+(time<slow?slowPct/100:0))*(1+.035*Math.min(9,Math.max(0,list.length-4))),.02,.92);
    if(r()>roll)return;
    const n=packet(raw,kind,h,{power:phase.hit});
    damageTaken+=Math.min(hp,n);hp=Math.max(0,hp-n);prev=time;hits++;track(time/10,'hurt',n);
    if(hp<=0){alive=false;return}
    if(!effect)return;
    if(a.slowPct&&time>=slow+10*R.slow.grace||a.slowPct&&time<slow&&slowPct<a.slowPct){
      slow=time+10*a.slowSeconds;slowPct=a.slowPct
    }
    if(a.echoAt&&time>=nightmare){
     nightmare=time+a.markSeconds*10;
     for(const q of a.echoAt)later(q,()=>hostile(e,a.echoRaw,a.echoType,false))
    }
    if(a.sickness&&time>sick){
     sick=time+60;
     for(const sec of R.sickness.at)later(sec,()=>{
      const tick=Math.max(0,Math.min(hp-R.sickness.minimumHP,Math.max(1,Math.round(h.hp*R.sickness.tickMaxPct/100))));
      damageTaken+=tick;hp-=tick;track(time/10,'sickness',tick)
     })
    }
   }
   for(time=0;time<T.duration*10&&alive;time++){
    const t=time/10;
    clock=(T.startHour+(room*T.duration+t)*24/R.daySeconds)%24;
    sky=t%112>=35&&t%112<65;
    if(T.arrivals[next]===t){patrol();next++}
    if(time%10===0){
     for(const e of list){
      if(!living(e))continue;
      if(e.burn>=time)deal(e,R.burn.damage,'fire','burn');
      if(e.bleed>=time)deal(e,R.bleed.damage*(r()<.6?R.bleed.moving:1),'physical','bleed');
      e.poison=e.poison.filter(z=>z>=time);
      if(e.poison.length)deal(e,e.poison.length*R.poison.damage,'poison','poison')
     }
    }
    for(let i=0;i<queue.length&&alive;){
     if(queue[i].at>time){i++;continue}
     const task=queue.splice(i,1)[0];task.action()
    }
    if(!alive)break;
    for(let j=0;j<h.path.length;j++)if(list.length&&(!options.starter||!j)&&h.path[j].level<=level&&t+1e-6>=ready[j])cast(h.path[j],j);
    for(const e of list){
     if(!alive||!living(e)||e.next>time)continue;
     const a=e.d.attack;
     e.next=time+Math.round(a.period*10);
     if(e.d.faction==='night'&&!director.night(clock)){e.hp=0;continue}
     if(e.heal){
      let injured=list.filter(z=>living(z)&&z!==e&&z.hp<z.cap&&z.d.faction===e.d.faction).slice(0,a.targets);
      if(injured.length){e.heal--;for(const z of injured)z.hp=Math.min(z.cap,z.hp+a.heal);continue}
     }
     hostile(e,a.raw,a.type);
     if(a.secondRaw)later(a.delay,()=>{if(living(e)&&time>=e.stun)hostile(e,a.secondRaw,a.type,false)})
    }
    if(list.length)list=list.filter(living);peak=Math.max(peak,list.length);pressure+=list.length;
    if(time===899){hp90=hp;levelAt90=level;kills90=kills}
    if(!list.length&&!queue.length&&next<T.arrivals.length&&T.arrivals[next]*10>time+1){
     const target=T.arrivals[next]*10;
     time=time<899&&target>899?898:target-1
    }
   }
   const end=Math.min(T.duration,time/10);secondsAlive+=end;
   summary.push({room:room+1,remedies,alive,seconds:end,hp,level,kills,hp90,kills90,levelAt90,firstLevel,firstExtra,firstLinkHP,generated,damage,damageTaken,hits,threats,healed,peak,remaining:list.length,meanActive:pressure/Math.max(1,time),plague,spirit,dmgBy});
   if(alive&&room+1<rooms)hp=Math.min(h.hp,hp+Math.round(h.hp*R.restHealPct/100))
  }
  return {seed,heroId,profile,alive,secondsAlive,summary,log}
 }
 return {run,heroes,enemies,skills,packet,bonus,cost,rng}
}
if(typeof module!=='undefined')module.exports=engine;
