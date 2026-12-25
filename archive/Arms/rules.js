function createRules(data){
 const map=list=>Object.fromEntries(list.map(x=>[x.id,x]));
 const S=map(data.skills),L=map(data.supports),N=map(data.nodes),H=map(data.heroes),P=map(data.blessings);
 const pretty=k=>({fragment:'secondary projectile',break:'armour break',shock:'shock',charge:'stored charge',crossing:'wave crossing',aftershock:'aftershock',wet:'wet source',stun:'stun source',curse:'curse source',physical:'physical damage',lightning:'lightning damage'})[k]||k;
 const descriptor=l=>[l.fit[0]==='*'?'any skill':l.fit.join(' or '),...l.needs.map(k=>k[0]==='+'?pretty(k.slice(1))+' anywhere':pretty(k)+' here')].join(' · ');
 function invest(b,id){
  const n=N[id];
  if(!n)return 'Unknown talent';
  if(b.nodes.includes(id)){
    const child=b.nodes.map(k=>N[k]).find(x=>x.parents.includes(id));
    return child?'Refund '+child.name+' first.':'';
  }
  const parents=n.parents.filter(k=>!b.nodes.includes(k));
  if(parents.length)return 'Requires '+parents.map(k=>N[k].name).join(' and ')+'.';
  if(b.nodes.length>=12)return 'All 12 points spent. Refund another talent first.';
  if(n.kind==='Keystone'&&b.nodes.filter(k=>N[k].kind==='Keystone').length>=2)return 'Only two keystones.';
  return '';
 }
 function valid(b){
  if(!b||typeof b.hero!=='string'||typeof b.god!=='string'||!Object.hasOwn(H,b.hero)||!Object.hasOwn(P,b.god)||![0,1,2].includes(b.choice))return false;
  if(!Array.isArray(b.nodes)||!Array.isArray(b.slots)||b.slots.length<1||b.slots.length>4)return false;
  if(b.nodes.some(k=>typeof k!=='string'||!Object.hasOwn(N,k)))return false;
  if(b.nodes.length>12||b.nodes.some(k=>N[k].parents.some(p=>!b.nodes.includes(p)))||new Set(b.nodes).size!==b.nodes.length||b.nodes.filter(k=>N[k].kind==='Keystone').length>2)return false;
  const ids=new Set(),skills=new Set();
  for(const a of b.slots){
   if(!a||typeof a.skill!=='string'||!Object.hasOwn(S,a.skill)||skills.has(a.skill)||!Array.isArray(a.links)||a.links.length>5)return false;
   skills.add(a.skill);
   const groups=new Set();
   for(const k of a.links){
    if(typeof k!=='string'||!Object.hasOwn(L,k)||ids.has(k))return false;
    ids.add(k);const g=L[k].group;
    if(g&&groups.has(g))return false;
    if(g)groups.add(g);
   }
  }
  return true;
 }
 function unsupported(skill,l){
  if(l.needs.some(k=>['physical','lightning','charge'].includes(k))&&!skill.facts.includes('physical'))return 'No base physical damage to convert or scale.';
  if(l.needs.includes('break')&&!skill.tags.some(t=>t==='impact'||t==='minion'))return 'This skill cannot produce a local armour break.';
  return '';
 }
 function block(b,i,id){
  let a=b.slots[i],l=L[id],used=b.slots.find(x=>x.links.includes(id));
  if(used)return 'Already on '+S[used.skill].name+'. Remove it there first.';
  if(l.group){const rival=a.links.find(k=>L[k].group===l.group);if(rival)return 'Conflicts with '+L[rival].name+'. Choose one '+l.group+' modifier.'}
  if(unsupported(S[a.skill],l))return unsupported(S[a.skill],l);
  if(a.links.length===5)return 'Five sockets filled. Remove a support first.';
  return '';
 }
 // Positive dependencies resolve to a least fixed point after conversion. No socket-order dependence.
 function check(b){
  const on=k=>b.nodes.includes(k), shared=new Set(),src={};
  function provide(f,label){shared.add(f);src[f]??=new Set();src[f].add(label)}
  if(on('28')||on('27'))provide('wet',on('28')?'Inland Sea':'Oarlock');
  if(on('34'))provide('conductor','Bad Weather');
  if(b.hero==='singer'&&b.slots.some(x=>x.skill==='song')){provide('curse','Voice V');provide('mark','Voice III')}
  if(b.hero==='rider'&&b.choice===1&&b.slots.some(x=>x.skill==='spear'))provide('stun','Banner Thief');
  if(b.hero==='hunt')provide('mark','Medžiotoja');
  if(b.hero==='boatman'&&b.choice===1&&b.slots.some(a=>S[a.skill].facts.includes('push')||a.links.includes('ram')))provide('wet','Pilot');
  const sets=b.slots.map((a,i)=>{
   const skill=S[a.skill],tags=new Set(skill.tags),f=new Set(skill.facts);
   const local=k=>a.links.includes(k);
   if(on('04')&&tags.has('impact')&&!tags.has('wave')){tags.add('wave');f.add('crossing')}
   if(on('38')&&tags.has('minion'))tags.add('projectile');
   if(on('48')&&tags.has('minion'))tags.add('impact');
   if(on('14')&&tags.has('impact'))f.add('aftershock');
   if(on('18')&&tags.has('melee'))f.add('fragment');
   const stagger=skill.stagger+(tags.has('melee')?((b.hero==='smith'?15:0)+(on('10')?10:0)):0)+(tags.has('impact')&&on('13')?30:0);
   if(stagger>=100)f.add('stun');
   if(f.has('physical')&&(local('bolt')||local('frost'))){
    f.delete('physical');
    f.add(local('bolt')?'lightning':'cold');
    if(local('bolt'))f.add('shock');
   }
   for(const fact of f)provide(fact,skill.name);
   return {skill,tags,f,links:a.links,active:new Set(),missing:{},i};
  });
  const missing=(r,l)=>{
   let needs=[];
   if(!l.fit.some(t=>t==='*'||r.tags.has(t)))needs.push('form: '+l.fit.join(' or '));
   for(const k of l.needs){
    if(k[0]==='+'){
     if(!shared.has(k.slice(1))&&!(l.id==='conduct'&&shared.has('conductor')))needs.push(pretty(k.slice(1))+' anywhere');
    }else if(l.group==='element'? !r.skill.facts.includes(k):!r.f.has(k))needs.push(pretty(k)+' on this skill');
   }
   return needs;
  };
  let changed=true;
  while(changed){
   changed=false;
   for(const r of sets){
    for(const id of r.links){
     const l=L[id];
     if(r.active.has(id)||missing(r,l).length)continue;
     r.active.add(id);changed=true;
     for(const fact of l.gives){r.f.add(fact);provide(fact,r.skill.name)}
    }
   }
   if(on('02')&&shared.has('crossing'))provide('mark','Second Row');
   if(on('51')&&shared.has('curse'))provide('mark','Shroud');
   if(on('16')&&shared.has('break'))provide('bleed','Split Rivet');
   if(on('29')&&shared.has('wet')&&shared.has('push'))provide('shock','Ferry Wire');
   if(on('58')&&b.slots.some(x=>x.skill==='swarm')&&sets.some(x=>x.active.has('blood'))&&!shared.has('sacrifice')){provide('sacrifice','The Parish Collects');changed=true}
   if(on('53')&&shared.has('curse')&&!shared.has('wet')){provide('wet','Pallbearer');changed=true}
   if(on('49')&&shared.has('sacrifice')&&!shared.has('curse')){provide('curse','Wax Effigy');changed=true}
  }
  for(const r of sets){
   for(const id of r.links)if(!r.active.has(id))r.missing[id]=missing(r,L[id]);
   r.interval=r.skill.seconds;
   for(const [id,m] of Object.entries({heavy:1.25,after:1.1,release:1.1,haste:.7}))if(r.active.has(id))r.interval*=m;
   if(b.hero==='hunt'&&b.choice===0&&r.skill.id==='bow')r.interval*=1.2;
   r.interval=Number(r.interval.toFixed(3));
  }
  return {sets,shared,src,missing,total:sets.reduce((n,r)=>n+r.links.length,0),ready:sets.reduce((n,r)=>n+r.active.size,0)};
 }
 return {S,L,H,P,N,pretty,descriptor,valid,invest,block,check,unsupported};
}
if(typeof module!=='undefined')module.exports=createRules;
