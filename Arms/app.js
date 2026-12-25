'use strict';
const kit=workshop(data,createRules),{R,order,names,field,fresh,skin,sample,examples}=kit,{S,L}=R,$=id=>document.getElementById(id);
const art={},q=$('view'),key=i=>String(i+1).padStart(2,'0');
let build=skin(examples[0]),index=0,mode='link',family='All',chosen=0,run=!matchMedia('(prefers-reduced-motion: reduce)').matches,t=0,script,paint,then=0,lastPaint=0;
const opts={stage:0,plain:false,phase:0,multi:false,dense:false};
const active=()=>build.slots[index],button=(name,action,cl='')=>{let b=document.createElement('button');b.textContent=name;b.onclick=action;b.className=cl;return b};
const icon=(id,ct=null)=>{
 let a=ct||document.createElement('canvas'),i=field[id]?.i;
 if(i!==undefined){
  const n=i%4;a.width=a.height=627;
  a.getContext('2d').drawImage(art[['oak','ash','rye'][Math.floor(i/4)]],627*(n%2),627*Math.floor(n/2),627,627,0,0,627,627);
  if(!ct)a.className='art'
 }else{a.width=a.height=24;a.getContext('2d').drawImage(art.seals,...atlas.supports[id].rect,0,0,24,24)}
 return a
};
function msg(v){$('banner').textContent=v}
function draw(){
 if(!paint||!script)return;
 paint(script,t,opts);
 $('cursor').value=Math.round(1000*t/script.end);
 $('timer').textContent=t.toFixed(2)+' s';
}
function rescore(preserve=false){
 script=score(kit,build,index,opts);t=preserve?Math.min(t,script.end-.001):(run?.03:peak(script.id));
 $('bare').classList.toggle('active',opts.plain);$('linked').classList.toggle('active',!opts.plain);
 $('multi').classList.toggle('active',opts.multi);$('multi').disabled=build.slots.length<2;
 $('multi').textContent=opts.multi?'Play solo':'Play together';
 $('pause').textContent=run?'Pause':'Play';
 $('caption').textContent=(opts.plain?'Bare':opts.multi?'All actives':script.focal.active.size+' live links')+'  /  '+script.focal.interval+' s interval';
 $('spell').textContent=names[build.hero];draw()
}
const peak=id=>({song:1.98,drum:1.97,altar:1.48,swarm:1.19,eye:1.29,omen:1.37,jar:1.38,bow:.74})[id]||.71;
function play(now){
 if(run){if(then)t=(t+Math.min(.10,(now-then)*.001)*Number($('speed').value))%script.end;if(now-lastPaint>=1000/48){draw();lastPaint=now}}
 then=now;requestAnimationFrame(play)
}
function inspect(id){
 const detail=$('detail');let r=R.check(build).sets[index];
 if(!id){detail.innerHTML='<small>Empty sockets</small><p>Choose supports, or load a signature set to see five links in use.</p>';return}
 let l=L[id],miss=r.missing[id];
 detail.innerHTML='<small>'+l.name+' &nbsp; / &nbsp; '+l.family+'</small><p>'+l.effect+'</p><p class="watch">'+cues[id][0]+'</p><strong>'+(miss?'Dormant · Needs '+miss.join(' and '):l.cost)+'</strong>'
}
function refresh(reason='',focus){
 let s=active(),k=s.skill,c=R.check(build),r=c.sets[index];
 if(!R.valid(build))throw Error('Invalid loadout');
 chosen=focus||s.links.find(x=>r.missing[x])||s.links[0];
 $('item').textContent=key(field[k].i)+'    /    '+field[k].item;
 $('title').textContent=S[k].name;$('player').value=build.hero;$('note').textContent=field[k].note;
 icon(k,$('heroicon'));
 $('desc').textContent=S[k].effect;
 $('library').value=examples.findIndex(e=>JSON.stringify(skin(e))===JSON.stringify(build));
 $('place').textContent=$('stagePick').selectedOptions[0].textContent;
 $('bases').replaceChildren();for(let id of order){
  let j=build.slots.findIndex(o=>o.skill===id),b=button('',()=>equip(id),k===id?'active':'');
  b.title=S[id].name;b.setAttribute('aria-label',b.title);b.append(icon(id));const v=document.createElement('span');v.textContent=b.title;b.append(v);
  if(j!==-1){let e=document.createElement('i');e.textContent=j+1;b.append(e)}
  $('bases').append(b)
 }
 $('cast').replaceChildren();for(let i=0;i<4;i++){
  const a=build.slots[i];
  let b=button(a?'':'+',()=>{if(a){index=i;refresh()}else openMenu('add')},i===index?'active':'');b.title=a?S[a.skill].name:'Add an active';b.setAttribute('aria-label',b.title);
  if(a)b.append(icon(a.skill));b.insertAdjacentHTML('beforeend','<i>'+(i+1)+'</i>');$('cast').append(b)
 }
 $('remove').disabled=build.slots.length===1;
 $('linkedTo').textContent='Supports   /   '+r.active.size+' live';
 $('clear').disabled=!s.links.length;
 $('edit').disabled=s.links.length>=5;
 $('sockets').replaceChildren();for(let i=0;i<5;i++){
  const id=s.links[i],miss=r.missing[id];let item=document.createElement('div');item.className='sock'+(!id?' idle':miss?' sleep':'');
  let b=button(id?L[id].name:'Open socket',()=>{if(id){chosen=id;inspect(id);msg(miss?'Requires '+miss.join(' and '):'')}else openMenu('link')});
  if(id){b.prepend(icon(id));b.title=miss?'Dormant · '+miss.join(' and '):L[id].effect;item.append(b);
   if(miss)b.append(' · Dormant');
   let x=button('×',()=>{s.links.splice(i,1);opts.plain=false;refresh('Removed '+L[id].name)},'cross');x.title='Remove '+L[id].name;x.setAttribute('aria-label',x.title);item.append(x)
  }else{b.insertAdjacentHTML('afterbegin','<b>+</b>');item.append(b)}
  $('sockets').append(item)
 }
 $('talents').textContent=build.nodes.length?'Active plan   /   '+build.nodes.map(x=>R.N[x].name).join(' · '):'';
 inspect(chosen);msg(c.ready<c.total?(c.total-c.ready)+' dormant · Select for details':reason);rescore()
}
function reset(b,why=''){
 build=skin(b);index=0;opts.multi=false;opts.plain=false;opts.phase=0;$('trigger').value='0';refresh(why)
}
function equip(k){
 let n=build.slots.findIndex(x=>x.skill===k);if(n>=0){index=n;refresh();return}
 if(build.slots.length===1)reset(fresh(k));else{build.slots[index]={skill:k,links:[]};opts.plain=false;refresh('Replaced the selected skill.')}
}
function openMenu(task){
 mode=task;family='All';$('query').value='';$('query').placeholder=mode==='add'?'Find an active':'Find a support';
 $('modTitle').textContent=mode==='add'?'Add a skill':mode==='sample'?'Support studies':'Link to '+S[active().skill].name;
 $('help').textContent=mode==='add'?'Keep the current hero and choose another skill.':mode==='sample'?'Each example opens a new plan with the sources needed for that effect. Export your current plan first to keep it.':'Choose an effect. Dormant links become live once the listed sources are present.';
 fill();$('modal').showModal()
}
function fill(){
 const query=$('query').value.trim().toLowerCase();
 $('filters').replaceChildren();if(mode!=='add')for(let f of ['All',...data.families]){
  $('filters').append(button(f,()=>{family=f;fill()},family===f?'active':''))
 }
 const pool=$('pool');pool.replaceChildren();let cards=[];
 if(mode==='add'){
  for(let id of order)if(!build.slots.some(o=>o.skill===id))cards.push([S[id],null,'',()=>{build.slots.push({skill:id,links:[]});index=build.slots.length-1;opts.plain=false;opts.multi=true;refresh('Added '+S[id].name)}])
 }else for(let l of data.supports){
  if(family!=='All'&&family!==l.family)continue;
  if(mode==='sample'){
   let demo=sample(l.id);cards.push([l,null,S[demo.slots[0].skill].name,()=>reset(demo,l.name+' study')]);continue
  }
  let reason=R.block(build,index,l.id),missing;
  if(!reason){
   const b=skin(build);b.slots[index].links.push(l.id);
   const report=R.check(b);const s=report.sets[index];
   if(s.missing[l.id]?.some(x=>x.startsWith('form:')))reason='Requires '+l.fit.join(' or ')+ ' form.';
   else if(s.missing[l.id])missing='Needs '+s.missing[l.id].join(' and ');
   else{const before=R.check(build).sets[index];let lost=Array.from(before.active).filter(x=>!s.active.has(x));if(lost.length)missing='Suspends '+lost.map(x=>L[x].name).join(', ')}
  }
  cards.push([l,reason,missing,()=>{active().links.push(l.id);opts.plain=false;refresh('',l.id)}])
 }
 cards.sort((a,b)=>mode==='link'?(a[1]?2:a[2]?1:0)-(b[1]?2:b[2]?1:0):0);
 for(let [it,blocked,hint,change] of cards){
  if(query&&!(it.name+' '+it.effect+' '+it.id).toLowerCase().includes(query))continue;
  let b=button('',()=>{$('modal').close();change()},'opt');b.disabled=!!blocked;
  b.append(icon(it.id));let copy=document.createElement('div');copy.innerHTML='<h3>'+it.name+'</h3><div class="hint">'+(blocked||hint||it.family||field[it.id].item)+'</div><p>'+it.effect+'</p>'+(it.cost?'<p>'+it.cost+'</p>':'');b.append(copy);pool.append(b)
 }
 if(!pool.children.length)pool.textContent='No matches. Clear the filter to see more.';pool.scrollTop=0
}
$('close').onclick=()=>$('modal').close();$('query').oninput=fill;
$('player').onchange=e=>{build.hero=e.target.value;refresh()};
$('one').onclick=()=>reset(fresh(active().skill));
$('remove').onclick=()=>{build.slots.splice(index,1);index=Math.max(0,index-1);if(build.slots.length===1)opts.multi=false;refresh()};
$('clear').onclick=()=>{active().links=[];opts.plain=false;refresh()};
$('samples').onclick=()=>openMenu('sample');$('edit').onclick=()=>openMenu('link');
$('signature').onclick=()=>{
 const id=active().skill,used=build.slots.flatMap((s,i)=>i===index?[]:s.links);
 active().links=field[id].links.filter(k=>!used.includes(k));opts.plain=false;
 refresh(active().links.length===5?field[id].label:'Kept supports used by other skills.')
};
$('library').onchange=e=>{let n=Number(e.target.value);if(n>=0)reset(examples[n],examples[n].name)};
$('stagePick').onchange=e=>{opts.stage=e.target.selectedIndex;$('place').textContent=e.target.selectedOptions[0].textContent;draw()};
$('trigger').onchange=e=>{opts.phase=Number(e.target.value);rescore()};
$('pause').onclick=()=>{run=!run;then=0;$('pause').textContent=run?'Pause':'Play'};
$('cursor').oninput=e=>{run=false;$('pause').textContent='Play';t=Number(e.target.value)*script.end/1000;draw()};
$('multi').onclick=()=>{opts.multi=!opts.multi;rescore()};
$('crowd').onclick=()=>{opts.dense=!opts.dense;$('crowd').classList.toggle('active',opts.dense);rescore(true)};
$('zoom').onclick=()=>{q.width=q.width===384?640:384;q.height=q.width*9/16;$('zoom').textContent=q.width===640?'Close':'Wide';draw()};
$('full').onclick=()=>document.fullscreenElement?document.exitFullscreen():$('stage').requestFullscreen().catch(()=>msg('Full screen is unavailable.'));
$('bare').onclick=()=>{opts.plain=true;rescore(true)};$('linked').onclick=()=>{opts.plain=false;rescore(true)};
$('load').onclick=()=>$('upload').click();
$('upload').onchange=async e=>{
 const f=e.target.files[0];if(!f)return;
 try{const x=JSON.parse(await f.text());if(x.version!==1||!R.valid(x.build))throw Error();reset(x.build,'Imported plan.')}catch{msg('Choose a valid version 1 planner file.')}e.target.value=''
};
function download(blob,name){
 const link=document.createElement('a'),url=URL.createObjectURL(blob);link.href=url;link.download=name;link.click();setTimeout(()=>URL.revokeObjectURL(url),4000)
}
$('save').onclick=()=>download(new Blob([JSON.stringify({version:1,build:skin(build)},null,2)],{type:'application/json'}),'Skuodas-'+active().skill+'.json');
document.addEventListener('keydown',e=>{
 if(e.altKey||e.ctrlKey||e.metaKey||!script||$('modal').open||$('artifact').open||['INPUT','SELECT'].includes(e.target.tagName))return;
 if([' ','ArrowLeft','ArrowRight','b','B'].includes(e.key))e.preventDefault();
 if(e.key===' '){$('pause').click()}else if(e.key.toLowerCase()==='b'){ $(opts.plain?'linked':'bare').click() }
 else if(['ArrowLeft','ArrowRight'].includes(e.key)){run=false;$('pause').textContent='Play';t=Math.max(0,Math.min(script.end,t+(e.key==='ArrowRight'?1:-1)/24));draw()}
});
window.loaded=Promise.all([...Object.entries(assets).map(async([k,url])=>{const img=art[k]=new Image();img.src=url;await img.decode()}),document.fonts.load('14px Ink'),document.fonts.load('13px Salt')]).then(()=>{
 for(let [k,v] of Object.entries(names))$('player').append(new Option(v,k));
 $('library').append(new Option('Example builds…',-1));examples.forEach((v,i)=>$('library').append(new Option(v.name,i)));
 paint=painter(q,art,atlas);if(window.testing)run=false;refresh();if(!window.testing)requestAnimationFrame(play)
});
function saveTake(layer,still=false){
 if(!script)return;
 const {out,meta}=takeSheet(script,layer,still?t:null);
 const name=['Skuodas',script.id,opts.plain?'bare':'linked',still?'frame':layer,meta.cell.join('x'),Math.round(1000*(still?t:script.end))+'ms'].join('-');
 out.toBlob(blob=>{
  if(!blob){msg('Could not export this image.');return}
  download(blob,name+'.png');msg(still?'Frame saved.':meta.cell.join(' × ')+' px per frame · 6 × 6 cells · '+meta.duration.toFixed(2)+' s')
 })
}
$('strip').onclick=()=>saveTake('cast');
$('fx').onclick=()=>saveTake('fx');
$('still').onclick=()=>saveTake('cast',true);
$('roll').onclick=()=>{
 const next=kit.roll(build,index);
 if(!next){msg('Other skills rely on these sources. Clear a link to roll again.');return}
 active().links=next;opts.plain=false;refresh('New support set for '+S[active().skill].name)
};
function exhibit(i){
 const id=order[(i+order.length)%order.length],menu=icon(id),sprite=document.createElement('canvas');
 sprite.width=sprite.height=32;sprite.className='pixel';
 sprite.getContext('2d').drawImage(art.weapons,...atlas.weapons[id].rect,0,0,32,32);
 $('pair').replaceChildren(menu,sprite);$('artName').textContent=field[id].item;
 $('previous').onclick=()=>exhibit(field[id].i-1);$('next').onclick=()=>exhibit(field[id].i+1);
 $('large').onclick=()=>menu.toBlob(b=>download(b,id+'-menu.png'));
 $('small').onclick=()=>sprite.toBlob(b=>download(b,id+'-32.png'));
}
$('inspectArt').onclick=()=>{exhibit(field[active().skill].i);$('artifact').showModal()};
$('dismiss').onclick=()=>$('artifact').close();
