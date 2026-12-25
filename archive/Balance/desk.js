const M=engine(db,createDirector),G=results.groups,R=db.rules,$=id=>document.getElementById(id);
const art={},faction={livonian:'Livonian Order',teutonic:'Teutonic Crusaders',night:'Night Spirits',plague:'Deities of Plague'};
const seeds=G.linked.total.n/db.heroes.length;
const cap=s=>s[0].toUpperCase()+s.slice(1),rate=(x,n=seeds)=>(100*x/n+1e-8).toFixed(1)+'%';
const stat=(key,val,note)=>'<div class="stat"><small>'+key+'</small><div class="value">'+val+'</div><div class="caption">'+note+'</div></div>';
const table=(cols,rows,keys=[])=>'<table><thead><tr>'+cols.map(x=>'<th>'+x+'</th>').join('')+'</tr></thead><tbody>'+rows.map((r,j)=>'<tr'+(keys.length?' data-id="'+keys[j]+'" tabindex="0" style="cursor:pointer"':'')+'>'+r.map(s=>'<td>'+s+'</td>').join('')+'</tr>').join('')+'</tbody></table>';
const res=(v)=>'<strong class="'+(v>0?'pos':v<0?'neg':'muted')+'">'+v+'%</strong>';
const resRow=x=>'<div class="res">'+db.elements.map(k=>'<div><small>'+k+'</small>'+res(x.resist[k])+'</div>').join('')+'</div>';
function go(id){for(let el of document.querySelectorAll('section'))el.hidden=el.id!==id;document.querySelectorAll('[data-screen]').forEach(x=>x.classList.toggle('on',x.dataset.screen===id));window.scrollTo(0,0)}
function interactive(el,fn){
 for(let tr of $(el).querySelectorAll('[data-id]')){
  tr.onclick=()=>fn(tr.dataset.id);tr.onkeydown=e=>{if(e.key==='Enter'||e.key===' '){e.preventDefault();tr.click()}}
 }
}
function sprite(ctx,id,x,y,skill){
 const actor=atlas.actors[id];ctx.save();ctx.translate(x,y);
 if(actor){
  ctx.drawImage(art.actors,0,40*actor.row,40,40,-20,-36,40,40);
  if(skill&&skill!=='song'){
   const w=atlas.weapons[skill];ctx.translate(actor.hand[0][0]-20,actor.hand[0][1]-36);
   const k=['hammer','sweep','spear','bow','fork'].includes(skill)?.86:.54;
   ctx.scale(k,k);ctx.drawImage(art.weapons,...w.rect,-w.grip[0],-w.grip[1],32,32)
  }
 }else if(M.enemies[id]){const u=units.find(b=>b.id===id);ctx.drawImage(art.units,...u.source,-20,-36,40,40)}
 else ctx.drawImage(art.weapons,...atlas.weapons[id].rect,-16,-33,32,32);
 ctx.restore()
}
const mini=id=>'<canvas width="40" height="40" data-unit="'+id+'"></canvas>';
function paintMini(){for(let c of document.querySelectorAll('canvas[data-unit]'))sprite(c.getContext('2d'),c.dataset.unit,20,36)}
function first(){
 const a=G.linked.total;
 $('headlines').innerHTML=stat('First support',a.medianL2+' s','Median time to level 2')+stat('At 90 seconds',rate(a.at90,a.n),'With earned supports')+stat('At four minutes',rate(a.at240,a.n),'With earned supports')+stat('HP remaining',a.medianClearHP,'Median among survivors');
 $('sample').textContent=seeds+' seeds per hero';
 $('starts').textContent=a.n.toLocaleString('en-US');
 const bar=(n,active)=>rate(n)+'<div class="bar"><i class="'+(active?'y':'')+'" style="width:'+100*n/seeds+'%"></i></div>';
 $('results').innerHTML=table(['Hero','Level 2','Linked at 90 s','Starter at 4 min','No links at 4 min','Linked at 4 min','HP left'],db.heroes.map(h=>{
  const id=h.id,z=G.linked.byHero[id];return [mini(id)+h.name,z.medianL2.toFixed(1)+' s',rate(z.at90),rate(G.starter.byHero[id].at240),bar(G.noLinks.byHero[id].at240),bar(z.at240,true),z.medianClearHP]
 }),db.heroes.map(h=>h.id));
 interactive('results',id=>{$('who').value=id;trace();$('trace').scrollIntoView({block:'center'})});
 $('route').innerHTML=table(['Dodging and recovery',...db.trial.phases.map(p=>p.name)],
 [['Standard','route'],['Standard · one per fight','capped'],['Standard · every eligible level','dressed'],['Practised','practised'],['Practised · one per fight','trainedCapped'],['Practised · every eligible level','trainedDressed']].map(([label,key])=>[label,...G[key].total.passed.map(x=>rate(x,G[key].total.n))]));
}
function trace(){
 const h=M.heroes[$('who').value],seed=Math.max(1,Math.min(9999999,Math.floor(+$('seed').value||5000)));$('seed').value=seed;
 const run=opt=>M.run(h.id,seed,$('effort').value,1,{trace:true,...opt});
 const linked=run({}),rows=[run({starter:true}),run({nolinks:true}),linked],p=$('plot'),mobile=window.innerWidth<650;
 p.width=mobile?480:1090;p.height=mobile?240:210;
 let g=p.getContext('2d'),X=s=>49+s/240*(p.width-74),Y=v=>16+(h.hp-v)/h.hp*(p.height-54);
 g.font=(mobile?15:13)+'px Label';g.fillStyle='#b8c5c0';g.textAlign='right';
 for(let n of [0,Math.round(h.hp*.5),h.hp]){
  g.fillText(n,36,Y(n)+4);g.fillStyle='#364745';g.fillRect(46,Y(n),p.width-71,1);g.fillStyle='#b8c5c0'
 }
 g.textAlign='center';for(let j=0;j<=4;j++)g.fillText(j+':00',X(j*60),p.height-8);
 rows.forEach((v,i)=>{
  let old=h.hp;const s=v.summary[0];g.beginPath();g.moveTo(X(0),Y(h.hp));
  for(let [t,,,hp] of v.log)if(hp!==old){g.lineTo(X(t),Y(old));g.lineTo(X(t),Y(hp));old=hp}
  g.lineTo(X(s.seconds),Y(old));g.lineTo(X(s.seconds),Y(s.hp));g.strokeStyle=['#be8b84','#e8b363','#9cd8be'][i];g.lineWidth=i===2?3:2;g.stroke()
 });
 const x=linked.summary[0];
 $('traceText').innerHTML='<b>'+h.name+'</b> '+(x.alive?'survived with '+x.hp+' HP':'fell after '+x.seconds.toFixed(1)+' seconds')+' in the linked run. '+x.kills+' kills, '+x.hits+' hits taken, level '+x.level+'.';
 const names=Object.fromEntries(db.supports.map(l=>[l.id,l.name]));
 $('path').textContent='Earned skills and links through level 8 · '+h.path.filter(u=>x.level>=u.level).map(u=>M.skills[u.skill].name+(x.level>=u.linkLevel?' + '+names[u.link]:'')).join('   /   ')
}
function summary(e){
 const a=e.attack;
 if(a.heal)return 'One prayer heals '+a.heal+' HP on up to '+a.targets+(a.targets===1?' ally.':' allies.');
 if(a.secondRaw)return 'The second cut can deal '+a.secondRaw+' physical after '+a.delay+' seconds.';
 if(a.frontReductionPct)return 'A frontal brace reduces eligible direct hits by '+a.frontReductionPct+'%.';
 if(a.slowPct)return 'Slows by '+a.slowPct+'% for '+a.slowSeconds+' s.';
 if(a.sickness)return 'Sickness reduces healing by 30% and takes 1% of max HP three times. The ticks cannot kill.';
 if(a.echoAt)return 'Nightmare leaves two delayed echoes of 7 spirit each.';
 if(e.role==='banner')return 'Rallies surviving soldiers. No new spawns.';
 if(e.role==='master')return 'Mini-boss. Full stagger exposes the commander for two seconds.';
 return 'An incoming hit requires a completed warning and a failed dodge.'
}
function roster(k){
 for(let b of $('group').children)b.classList.toggle('on',b.dataset.k===k);
 let list=k==='heroes'?db.heroes:k==='skills'?db.skills:db.enemies.filter(x=>x.faction===k),rows,header;
 if(k==='skills'){
  header=['Skill','Type','Raw','Cast interval','Stagger','Previous raw','Previous interval'];
  rows=list.map(x=>[mini(x.id)+x.name,cap(x.type),x.raw,x.period+' s',x.stagger,x.originalRaw,x.originalPeriod+' s'])
 }else{
  header=[k==='heroes'?'Hero':'Enemy','HP','Armour',...db.elements.map(cap),...(k==='heroes'?['Starter']:['Raw','Type','Tell','Cycle'])];
  rows=list.map(x=>[mini(x.id)+x.name,x.hp,x.armour,...db.elements.map(t=>res(x.resist[t])),...(x.starter?[M.skills[x.starter].name]:[x.attack.raw,cap(x.attack.type),x.attack.tell+' s',x.attack.period+' s'])])
 }
 $('roster').innerHTML=table(header,rows,list.map(x=>x.id));
 $('sideNotes').innerHTML=k==='heroes'?'<p>Each hero starts with one active, zero supports and no village bonuses. Shields and temporary buffs are excluded.</p>':k==='skills'?'<p>Raw is a single strike, wave, tick or sting. Previous values come from the Arsenal. Select any skill for details.</p>':list.map(e=>'<p class="small"><b>'+e.name+'</b> · '+summary(e)+'</p>').join('');
 interactive('roster',id=>{
  if(k==='heroes'){$('hero').value=id;$('weapon').value=M.heroes[id].starter}
  else if(k==='skills')$('weapon').value=id;
  else $('foe').value=id;
  reset(false);go('duel')
 });paintMini()
}
function reset(all=true){
 if(all){$('hero').value='smith';$('weapon').value='hammer';$('foe').value='teutonic.knight'}
 for(const el of ['rain','broken','shock'])$(el).checked=false;
 for(const el of ['conversion','light','curse','facing'])$(el).selectedIndex=0;
 duel()
}
function duel(){
 const h=M.heroes[$('hero').value],s=M.skills[$('weapon').value],e=M.enemies[$('foe').value],a=e.attack;
 const eligible=['spear','fork','hammer','bow'].includes(s.id)&&!!a.frontReductionPct;
 $('facing').disabled=!eligible;if(!eligible)$('facing').value='0';
 $('conversion').disabled=s.type!=='physical';if(s.type!=='physical')$('conversion').value='';
 const kind=$('conversion').value||s.type,armour=$('broken').checked?0:e.armour,guard=+($('facing').value)?a.frontReductionPct:0;
 const rain=$('rain').checked,hour=$('light').value;
 const bonus=hour==='base'?(rain&&['cold','lightning'].includes(kind)?R.rainColdLightningPct:0):M.bonus(kind,+hour,rain);
 const shock=$('shock').checked,curses=+$('curse').value,out=M.packet(s.raw,kind,e,{armour,guard,bonus,shock,curses}),into=M.packet(a.raw,a.type,h);
 const fig=(x,sub,title)=>'<small>'+sub+'</small><h2>'+x.name+'</h2><p><strong>'+x.hp+' HP</strong> &nbsp; '+x.armour+' armour</p><p>'+title+'</p>';
 $('left').innerHTML=fig(h,'Hero',s.name);$('right').innerHTML=fig(e,faction[e.faction],a.name);
 const g=$('duo').getContext('2d');g.clearRect(0,0,126,58);g.imageSmoothingEnabled=false;
 for(const x of [30,96]){g.fillStyle='#09090bbe';g.beginPath();g.ellipse(x,46,13,4,0,0,2*Math.PI);g.fill()}
 sprite(g,h.id,30,46,s.id);sprite(g,e.id,96,46);
 $('damage').innerHTML=stat('Hero hit',out,cap(kind)+' damage')+stat('Hits to kill',Math.ceil(e.hp/out),'On one target')+stat('Enemy hit',into,cap(a.type)+' damage')+stat('Hits to die',Math.ceil(h.hp/into),'No healing or follow-ups');
 const factor=(type,o,arm)=>type==='physical'?'100 / '+(100+arm):((100-o.resist[type])/100).toFixed(2);
 const mul=x=>x?' × '+(1+x/100).toFixed(2):'';
 $('out').innerHTML='<small>Against '+e.name+'</small><h3>'+s.name+'</h3><div class="calc">'+s.raw+mul(bonus)+' × '+factor(kind,e,armour)+mul(-guard)+mul(shock?R.shock.pct:0)+mul(curses*R.curse.perStackPct)+' = '+out+'</div><p>'+s.effect+'</p><p>Every '+s.period+' s. '+(s.type!==kind?'Converted before mitigation. ':'')+($('broken').checked?'Armour is zero for this hit.':'')+'</p>'+resRow(e);
 $('into').innerHTML='<small>Against '+h.name+'</small><h3>'+a.name+'</h3><div class="calc">'+a.raw+' × '+factor(a.type,h,h.armour)+' = '+into+'</div><p>'+summary(e)+'</p><p>'+a.tell+' s warning. Attack cycle of '+a.period+' s.</p>'+resRow(h)
}
window.ready=Promise.all(Object.entries(artURLs).map(async([k,url])=>{let img=art[k]=new Image();img.src=url;await img.decode()})).then(async()=>{
 await document.fonts.load('14px Label');await document.fonts.load('18px Ink');
 for(const b of document.querySelectorAll('nav button'))b.onclick=()=>go(b.dataset.screen);
 for(const id of ['hero','who'])for(const h of db.heroes)$(id).append(new Option(h.name,h.id));
 for(const s of db.skills)$('weapon').append(new Option(s.name,s.id));
 for(const f of Object.keys(faction)){
  let o=document.createElement('optgroup');o.label=faction[f];$('foe').append(o);
  for(const z of db.enemies.filter(x=>x.faction===f))o.append(new Option(z.name,z.id))
 }
 for(const [k,v] of Object.entries({heroes:'Heroes',...faction,skills:'Skills'})){
  let b=document.createElement('button');b.textContent=v;b.dataset.k=k;b.onclick=()=>roster(k);$('group').append(b)
 }
 for(const el of document.querySelectorAll('#duel select,#duel input'))el.onchange=()=>{if(el.id==='hero')$('weapon').value=M.heroes[el.value].starter;duel()};
 $('reset').onclick=()=>reset();$('again').onclick=()=>{$('seed').value=Number($('seed').value)+1;trace()};
 for(const id of ['seed','effort','who'])$(id).onchange=trace;
 first();roster('heroes');reset();trace()
})
