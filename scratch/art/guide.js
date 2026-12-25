const chapters=[
 ['Portrait','The Listener  /  Character select','The ferryman is waiting. Vaidilutė has turned away from his boat to listen. Her braid, the fold of her mantle and one point of firelight on the bronze carry into combat.'],
 ['Costume','Three lives in one costume','From left to right, the Listener at the ford, the Wader on the road and the Mourner at a burial. The woven juosta sits at the waist in all three. These are costume concepts for a historical fantasy.'],
 ['Dialogue','The third voice  /  Ferry encounter','The hand at her ear tells us she expects an answer. Silence the oars before the stranger joins her song. The dialogue line can be read in Lithuanian or English.'],
 ['Poses','A song needs a body','At rest she holds the wrap shut. In motion the braid and sash stream behind her. When she sings, her shoulders open and her weight settles into both feet. This painted pixel study establishes the poses.'],
 ['Sprites','The compact sprite  /  One facing','Three eight-frame tests share one foot position. A bare jaw separates her face from the braid. The cloth carries the red accent below her waist. Frame sizes assume a 1,280 × 720 display at actual size.'],
 ['The ford','Alder ford  /  Gameplay art target','Compare both treatments with the patrol and song light switched on or off. Amber marks the call, pale blue the reply. A broken red line warns of a crossbow. This is an art mockup.']
];
let current=0, frameNum=4, playing=false, timer,ready=false;
const nav=document.querySelector('nav');
chapters.forEach((c,i)=>{const a=document.createElement('button');a.textContent=c[0];a.onclick=()=>go(i);nav.append(a)});
function toggleMotion(value){
 playing=value;clearInterval(timer);get('motion').setAttribute('aria-pressed',String(playing));
 get('motion').textContent=playing?'Pause frames':'Play frames';
 if(playing)timer=setInterval(()=>step(1),145)
}
function step(n){
 frameNum=(frameNum+n+8)%8;get('counter').textContent='Frame '+(frameNum+1)+' / 8';if(ready)specimen()
}
get('backFrame').onclick=()=>{toggleMotion(false);step(-1)};
get('forwardFrame').onclick=()=>{toggleMotion(false);step(1)};
get('motion').onclick=()=>toggleMotion(!playing);
let translated=false;
get('translate').onclick=()=>{
 translated=!translated;
 get('saying').lang=translated?'en':'lt';
 get('saying').innerHTML=translated?'“I came alone.<br>Listen again.”':'„Atėjau viena.<br>Paklausyk dar kartą.“';
 get('translate').innerHTML=(translated?'Lietuviškai':'English')+' <span>↔</span>'
}
function go(n){
 current=(n+6)%6;
 Array.from(nav.children).forEach((a,i)=>{
  if(current===i)a.setAttribute('aria-current','page');else a.removeAttribute('aria-current');
  get('pt'+i).hidden=i!==current;
 });
 get('stageTools').hidden=current!==5;get('motionTools').hidden=current!==4;
 if(current!==4)toggleMotion(false);
 get('folio').textContent='0'+(current+1)+' / 06';
 get('cap').textContent=chapters[current][1];get('notes').textContent=chapters[current][2];
 if(current===5)refresh();if(current===4)step(0)
}
document.addEventListener('keydown',e=>{if(e.altKey||e.ctrlKey||e.metaKey)return;
 if(e.key==='ArrowRight')go(current+1);
 if(e.key==='ArrowLeft')go(current-1);
 if('123456'.includes(e.key))go(Number(e.key)-1)
});
function refresh(){
 const settings={pose,crowd,spell,lite};
 document.querySelectorAll('[data-option]').forEach(a=>{
 const name=a.dataset.option,active=a.dataset.val===undefined?settings[name]:a.dataset.val===String(settings[name]);
 a.setAttribute('aria-pressed',String(active))
 });
 get('scale').textContent=(lite?66:heroheight)+' px ↕';get('scale').disabled=lite;get('scale').style.opacity=lite?'.45':'1';
 if(ready)paint()
}
document.querySelectorAll('[data-option]').forEach(b=>b.onclick=()=>{
 const n=b.dataset.option;
 if(n==='lite')lite=b.dataset.val==='true';
 if(n==='pose')pose=+b.dataset.val;
 if(n==='spell')spell=!spell;
 if(n==='crowd')crowd=!crowd;
 refresh()
});
get('scale').onclick=()=>{heroheight=heroheight===78?96:heroheight===96?66:78;refresh()};
get('scale').title='Cycle detailed figure heights between 66, 78 and 96 pixels';
const tokens=[['Alder','#182727'],['Pine','#334934'],['Flax','#e6ce9e'],['Madder','#9b3527'],['Bronze','#c48b4e'],['Reply','#94cbc1']];
get('tokens').innerHTML=tokens.map(([n,c])=>'<span class="swatch" title="'+c+'"><i style="background:'+c+'"></i><strong>'+n+'</strong></span>').join('');
go(0);
window.loaded=Promise.all([...Array.from(document.images).map(i=>i.decode()),document.fonts.load('bold 14px Label'),document.fonts.load('23px Book')]).then(()=>{ready=true;step(0);refresh()})

