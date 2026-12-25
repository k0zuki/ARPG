const R=createRules(data),{S,L,N,H,P}=R,$=s=>document.querySelector(s),page=$('#page');
const copy=o=>JSON.parse(JSON.stringify(o));
const buildFields=o=>({hero:o.hero,choice:o.choice,god:o.god,nodes:o.nodes.slice(),slots:o.slots.map(({skill,links})=>({skill,links:links.slice()}))});
const fresh=i=>buildFields(data.builds[i]);
let b=fresh(2),selected=0,tab='links',node='08',family='All',search='',showAll=false,historyList=[],timer,check;
const stateKey='velnio-workshop-v1';
try{const saved=JSON.parse(localStorage.getItem(stateKey));if(R.valid(saved))b=buildFields(saved)}catch{}
const example=()=>data.builds.findIndex(o=>JSON.stringify(buildFields(o))===JSON.stringify(b));
const tell=t=>{clearTimeout(timer);$('#notice').textContent=t;timer=setTimeout(()=>$('#notice').textContent='',2900)};
const opt=(k,v,p)=>`<option value="${k}" ${k===p?'selected':''}>${v}</option>`;
const list=(items,selected)=>items.map(x=>opt(x.id,x.name,selected)).join('');
const details=(label,content)=>`<details><summary>${label}</summary><p>${content}</p></details>`;
const ix=a=>a.map(x=>x[0].toUpperCase()+x.slice(1)).join(' · ');
function icon(id){
 const paths={song:'M3 16Q9 23 15 16T27 16T39 16M3 23Q9 30 15 23T27 23T39 23M21 3V11M17 7H25M21 30V39',drum:'M4 13Q21 2 38 13V29Q21 39 4 29ZM4 13Q21 23 38 13M4 13L13 32L21 18L29 32L38 13',sweep:'M6 38L34 5L37 7L11 38ZM4 12Q18 7 28 16M7 16Q16 13 24 19',altar:'M4 34H38M8 29H34L29 34M21 27Q4 26 15 11L17 18Q24 12 21 3Q40 25 21 27ZM21 27L23 18L27 25',swarm:'M21 11L15 19L16 29L21 35L26 29L27 19ZM16 19Q2 3 3 18Q4 27 15 23M26 19Q40 3 39 18Q38 27 27 23M16 23H26M16 28H26M17 5L21 11L25 5',spear:'M5 38L29 14L26 11L39 3L32 17L29 14M19 18L25 24',bow:'M6 36L35 7L28 7M35 7V14M4 11Q29 11 31 38L4 11',hammer:'M6 35L21 19L24 22L10 38ZM11 10L18 3L38 22L30 30ZM24 8L28 4L36 12L32 16',eye:'M3 21Q20 1 39 21Q20 41 3 21ZM21 14L27 21L21 28L15 21ZM21 5V10M21 32V37',omen:'M21 3L30 17L21 39L12 17ZM4 10L38 30M4 30L38 10',fork:'M21 38V4M10 6V17L21 23L32 17V6M17 34H25',jar:'M15 5H27V13Q47 27 26 37H16Q-5 27 15 13ZM9 22H33L21 30ZM15 10H27'};
 return `<svg class="emblem" viewBox="0 0 42 42" aria-hidden="true"><path d="${paths[id]}" fill="none" stroke="currentColor" stroke-width="1.85" stroke-linejoin="round" stroke-linecap="round"/></svg>`;
}
function identity(){
 const h=H[b.hero],m=h.masteries[b.choice],ex=data.builds[example()],keys=b.nodes.filter(k=>N[k].kind==='Keystone');
 return `<aside class="identity panel"><div><div class="portrait ${h.id}"></div><div class="pad">
 <label class="lab" for="hero">Hero · ${S[h.starter].name}</label><select class="full mainselect" id="hero">${list(data.heroes,h.id)}</select>
 <p class="copy muted">${h.passive}</p><div class="rule"></div>
 <label class="lab" for="choice">Personal mastery</label><select class="full" id="choice">${h.masteries.map((x,i)=>opt(i,x.name,b.choice)).join('')}</select>
 <p class="copy">${m.effect}</p><div class="rule"></div><label class="lab" for="patron">Bargain</label><select class="full" id="patron">${list(data.blessings,b.god)}</select><p class="copy muted">${P[b.god].effect}</p></div></div>
 <div><div class="tip"><div class="between"><span class="lab">Mastery tree</span><button class="quiet small gold" data-tab="tree">${b.nodes.length} / 12 &nbsp; ›</button></div>
 ${keys.length?keys.map(k=>details(N[k].name,N[k].effect)).join(''):'<p class="small">Spend five points down a branch to change its rules.</p>'}</div>
 ${ex?`<div class="tip"><p class="serif">${ex.name}</p><p class="copy">${ex.demo}</p><p class="copy warn">${ex.risk}</p></div>`:''}</div></aside>`
}
function slotCard(r,i){
 const a=b.slots[i],s=S[a.skill],hot=selected===i;
 return `<section class="skill ${hot?'hot':''}"><div class="skillrow"><button data-slot="${i}" aria-pressed="${hot}">${icon(s.id)}<span><span class="serif">${s.name}</span><small class="muted">${r.interval} s · ${ix([...r.tags])}</small></span></button>${b.slots.length>1?`<button class="remove" aria-label="Remove ${s.name}" data-drop="${i}">×</button>`:''}</div>
 <div class="socks">${Array.from({length:5},(_,k)=>`<i class="${k<a.links.length?r.active.has(a.links[k])?'filled':'cold':''}"></i>`).join('')}<small class="${a.links.length===r.active.size?'muted':'warn'}">${r.active.size} live · ${5-a.links.length} free</small></div>
 ${hot?`<div class="detail"><p>${s.effect}</p><p class="good small">Base ${s.power}% &nbsp; / &nbsp; ${ix([...r.f].map(R.pretty))}</p><div style="height:12px"></div>
 ${a.links.map(k=>`<div class="link"><div>${details(L[k].name,L[k].effect+' <span class="warn">'+L[k].cost+'</span>')}${r.missing[k]?`<small class="warn">Dormant · needs ${r.missing[k].join(', ')}</small>`:''}</div><button data-unlink="${k}" aria-label="Remove ${L[k].name}" class="remove">×</button></div>`).join('')||'<p class="muted">Select supports from the library to attach them here.</p>'}</div>`:`<div class="strip">${a.links.map(k=>L[k].name).join(' · ')||'No supports linked'}</div>`}</section>`
}
function loadout(){
 const available=data.skills.filter(s=>!b.slots.some(a=>s.id===a.skill));
 return identity()+`<div class="stack"><div class="between"><h2>Active skills</h2><span class="lab">${b.slots.length} / 4 slots</span></div>
 ${check.sets.map(slotCard).join('')}
 ${b.slots.length===4?'':`<select id="extra" aria-label="Add a skill"><option value="">＋ Add a skill</option>${list(available)}</select>`}
 <section class="panel pad"><div class="between"><h3>Interactions</h3><span class="${check.ready===check.total?'good':'warn'}">${check.ready} / ${check.total} live</span></div>
 <p class="small muted" style="margin:9px 0">Available sources across the build. A target still has to meet the condition in combat.</p>
 ${[...check.shared].filter(k=>!['physical','fire','spirit','cold'].includes(k)).map(k=>`<div class="between small" style="padding:5px 0;border-top:1px solid var(--line)"><span class="good">${R.pretty(k)}</span><span>${[...check.src[k]].join(' · ')}</span></div>`).join('')}
 ${check.sets.flatMap(r=>Object.entries(r.missing).map(([id,why])=>`<p class="warn copy">${L[id].name} on ${r.skill.name} needs ${why.join(', ')}.</p>`)).join('')}</section>
 </div><section class="panel pad stack"><div class="between"><h2>Support library</h2><small class="muted" id="count"></small></div>
 <div class="lab">Link to ${S[b.slots[selected].skill].name}</div><div class="filter"><input type="search" id="search" placeholder="Search effects…" aria-label="Search supports"><select id="family" aria-label="Support family">${['All',...data.families].map(k=>opt(k,k==='All'?'All families':k,family)).join('')}</select></div>
 <label class="pick small"><input type="checkbox" id="all" ${showAll?'checked':''}> Show other forms and conflicts</label><div class="list" id="supports"></div></section>`
}
function library(){
 let rows=[];
 for(const l of data.supports){
  if(family!=='All'&&family!==l.family)continue;
  if(search&&!([l.name,l.effect,l.cost,l.family,R.descriptor(l)].join(' ').toLowerCase().includes(search.toLowerCase())))continue;
  const why=R.block(b,selected,l.id),form=l.fit.some(t=>t==='*'||check.sets[selected].tags.has(t));
  if(!showAll&&(!form||why&&!why.startsWith('Five sockets')))continue;
  let miss=[],lost=[];
  if(!why&&form){
   let pending=copy(b);pending.slots[selected].links.push(l.id);
   let after=R.check(pending);
   miss=after.sets[selected].missing[l.id]||[];
   after.sets.forEach((s,i)=>check.sets[i].active.forEach(k=>{if(!s.active.has(k))lost.push(L[k].name)}));
  }
  let blocked=why||(!form?'Requires '+l.fit.join(' or ')+'.':'');
  rows.push({order:blocked?2:miss.length?1:0,html:`<div class="sup"><div class="between"><h3>${l.name}</h3><button data-link="${l.id}" class="${miss.length?'warn':'plus'}" ${blocked?'disabled':''}>${blocked?'Locked':miss.length?'Plan +':'Link +'}</button></div>
  <div class="small gold">${l.family} · ${R.descriptor(l)}</div><p>${l.effect}</p><p class="warn">${l.cost}</p>
  ${blocked?`<p class="muted">${blocked}</p>`:miss.length?`<p class="gold">Dormant until you add ${miss.join(' and ')}.</p>`:lost.length?`<p class="warn">Will disable ${lost.join(', ')}.</p>`:''}</div>`})
 }
 $('#count').textContent=rows.length+' / 42';
 $('#supports').innerHTML=rows.sort((x,y)=>x.order-y.order).map(r=>r.html).join('')||'<p class="muted">No matching links. Try all families or show conflicts.</p>';
}
function coords(k){
 const i=+k[0],j=+k[1],t=(i*60-90+(j===0?0:j===9?30:(j>4?1:-1)*[0,12,16,19,19][(j-1)%4+1]))*Math.PI/180;
 const radius=j===0?77:j===9?133:132+((j-1)%4)*55;
 return [340+radius*Math.cos(t),340+radius*Math.sin(t)];
}
function graph(){
 const inks=['#edb974','#e9967d','#80cbbb','#87bfed','#ecd77d','#c2aad9'];
 const edge=(u,v)=>{const [x,y]=u?coords(u):[340,340],[a,d]=coords(v);return `<path d="M${x} ${y}L${a} ${d}" stroke="${b.nodes.includes(v)?'#e5b872':'#445952'}" stroke-width="${b.nodes.includes(v)?3:1.6}"/>`};
 let html=`<svg id="treeSVG" viewBox="0 0 680 680" role="group" aria-label="Mastery tree, six paths"><g fill="none" stroke="#304842">${[77,132,187,242,297].map(r=>`<circle cx="340" cy="340" r="${r}" stroke-dasharray="3 7"/>`).join('')}</g>`;
 for(let n of data.nodes)for(let k of n.parents.length?n.parents:[null])html+=edge(k,n.id);
 for(let [i,name] of data.branches.entries()){
  let t=(60*i-90)*Math.PI/180;
  html+=`<text x="${340+282*Math.cos(t)}" y="${345+282*Math.sin(t)}" font-family="Georgia,serif" font-size="18" text-anchor="middle" fill="${inks[i]}">${name}</text>`;
 }
 for(let n of data.nodes){
  const k=n.id,[x,y]=coords(k),lit=b.nodes.includes(k),inspect=node===k,accent=inks[+k[0]],key=n.kind==='Keystone',br=n.kind==='Bridge',can=!R.invest(b,k);
  let fill=lit?accent:'#142629',edgeCol=lit||can?accent:'#516560';
  html+=`<g role="button" class="node" data-node="${k}" tabindex="0" aria-label="${n.name} · ${lit?'spent':'unspent'}" transform="translate(${x},${y})"><title>${n.name} · ${n.effect}</title>
   ${inspect?'<circle r="23" stroke="#fff1ce" stroke-width="1.5" stroke-dasharray="4 3" fill="none"/>':''}
   <g fill="${fill}" stroke="${edgeCol}" stroke-width="2">${key?'<path class="outer" d="M0 -20L20 0L0 20L-20 0Z"/>':br?'<rect class="outer" x="-14" y="-14" width="28" height="28" rx="3"/>':'<circle class="outer" r="15"/>'}</g>
   <text y="5" text-anchor="middle" fill="${lit?'#102022':accent}" font-weight="600" font-size="14">${lit?'✓':key?'✧':br?'+':k[1]==='0'?'•':k[1]}</text></g>`
 }
 return html+`<circle cx="340" cy="340" r="42" stroke="#c89b5d" stroke-width="2" fill="#121f20"/><text x="340" y="343" text-anchor="middle" font-family="Georgia" font-size="26" fill="#ebc68a">${12-b.nodes.length}</text><text x="340" y="360" text-anchor="middle" font-size="10" fill="#eadbbc">LEFT</text></svg>`;
}
function previewTalent(id){
 const owned=b.nodes.includes(id);
 const temp=copy(b);
 if(owned)temp.nodes.splice(temp.nodes.indexOf(id),1);else temp.nodes.push(id);
 const next=R.check(temp);let hints=[];
 const diff=(a,q)=>[...a].filter(v=>!q.has(v));
 for(const [i,after] of next.sets.entries()){
  const before=check.sets[i];
  for(let tag of diff(after.tags,before.tags))hints.push(after.skill.name+' accepts '+tag+' supports.');
  for(let tag of diff(before.tags,after.tags))hints.push(after.skill.name+' loses '+tag+' form.');
  for(let l of diff(after.active,before.active))hints.push(L[l].name+' comes online.');
  for(let l of diff(before.active,after.active))hints.push(L[l].name+' becomes dormant.');
 }
 const changes=diff(next.shared,check.shared).map(R.pretty);
 if(changes.length)hints.push('Adds '+changes.join(', ')+'.');
 return hints.length?'<p style="margin-top:12px" class="good copy">'+hints.join(' ')+'</p>':'';
}
function tree(){
 const current=N[node],on=b.nodes.includes(node),why=R.invest(b,node);
 return `<div class="panel chart"><div class="between"><h2>The sacred grove</h2><span class="lab">${H[b.hero].name} · ${b.nodes.length} / 12</span></div>
 <p class="muted copy">Follow a path out from the centre. Diamonds change the rules. Squares need both adjacent roots.</p>${graph()}
 <div class="between"><span class="muted small">Two keystones maximum · one point per node</span><button data-clear>Refund all</button></div></div>
 <section class="panel pad"><div class="between"><span class="lab">${current.kind}</span><select id="branch" aria-label="Branch">${data.branches.map((k,i)=>opt(i,k,+node[0])).join('')}</select></div>
 <h2 style="margin:14px 0 8px">${current.name}</h2><p>${current.effect}</p>${why?"":previewTalent(node)}
 <div class="row" style="margin:12px 0"><button class="primary" data-spend ${why?'disabled':''}>${on?'Refund point':'Spend point'}</button>${why?`<small class="warn">${why}</small>`:''}</div>
 <p class="small muted">${check.ready} of ${check.total} supports live. <button data-tab="links" class="quiet gold">View loadout ›</button></p>
 <div class="rule"></div><div class="lab">${current.branch} · choose a talent</div>
 ${data.nodes.filter(n=>n.branch===current.branch).map(n=>`<button data-node="${n.id}" class="talent ${n.id===node?'cur':''} ${b.nodes.includes(n.id)?'on':''}">${b.nodes.includes(n.id)?'✓ ':n.kind==='Keystone'?'◇ ':n.kind==='Bridge'?'＋ ':'○ '}${n.name} <small>${n.parents.length?'From '+n.parents.map(k=>N[k].name).join(' + '):'Start here'}</small></button>`).join('')}</section>`
}
function guide(){
 return `<section class="panel pad stack"><h2>How to read a build</h2>
 <p>Pick an example, then a skill. Link a support to change that skill. A gold diamond is live. A red one is waiting for a source. The planner checks potential interactions, not enemy positions, actual damage, survival or combat timing.</p>
 <p>Anything labelled “here” must come from the same skill. “Anywhere” can come from another skill, hero or talent. An enemy still needs to be wet, stunned or cursed at the right moment. Planning a dormant support takes a socket. Its cost also sleeps.</p>
 <p>One copy of each skill and support. One flight path, one element conversion and one width modifier per skill. Conversion happens before physical checks. Swapping the order of supports changes nothing.</p>
 <p>Swapping heroes preserves the draft. Fresh start uses that hero’s starter. Each new tree path starts at the centre. Buy an entire arm for five points. The planner uses the final 12-point allowance. Any hero can learn every shared skill.</p>
 <p>Each power value is a percentage of one weapon hit before modifiers. The interval shown includes linked interval changes. Tree effects, mastery costs, situational effects and blessings are listed for reference. Use the field guide for the full combat contract.</p>
 <p>Local autosave stores a single draft where supported. Export individual builds to keep alternatives. Undo restores the previous edit until you close the page.</p>
 <h2>Heroes</h2>${data.heroes.map(h=>details(h.name+' · '+S[h.starter].name,h.passive+h.masteries.map(m=>`<p><b>${m.name}</b> · ${m.effect}</p>`).join(''))).join('')}</section>
 <section class="panel pad"><h2 style="margin-bottom:15px">Twelve shared skills</h2>${data.skills.map(s=>`<div class="row" style="margin:15px 0 5px">${icon(s.id)}<div><h3>${s.name}</h3><small class="gold">${s.power}% · ${s.seconds} s · ${ix(s.tags)}</small></div></div><p class="copy muted">${s.effect}</p>`).join('')}</section>`
}
function render(){
 check=R.check(b);const last=$('#supports')?.scrollTop||0;selected=Math.min(selected,b.slots.length-1);
 const idx=example();
 $('#example').innerHTML=(idx===-1?'<option value="-1">Custom build</option>':'')+data.builds.map((o,i)=>opt(i,o.name,idx)).join('');
 $('#undo').disabled=!historyList.length;document.querySelectorAll('nav button').forEach(t=>t.classList.toggle('current',t.dataset.tab===tab));
 page.className=tab;page.innerHTML=tab==='tree'?tree():tab==='guide'?guide():loadout();
 if(tab==='links'){$('#search').value=search;library();$('#supports').scrollTop=last}
 try{localStorage.setItem(stateKey,JSON.stringify(b))}catch{$('#saveState').textContent='Export to keep your draft'}
}
function change(fn){
 const before=copy(b);fn();
 if(!R.valid(b)){b=before;tell('This would break a loadout rule.');return}
 historyList.push(before);if(historyList.length>80)historyList.shift();render();
}
function resetFocus(){selected=0;family='All';search='';node=b.nodes.find(k=>N[k].kind==='Keystone')||'00'}
document.addEventListener('keydown',e=>{if(e.target.matches('g[data-node]')&&['Enter',' '].includes(e.key)){e.preventDefault();e.target.dispatchEvent(new MouseEvent('click',{bubbles:true}))}});
document.addEventListener('click',e=>{
 const el=e.target.closest('button,g[data-node]');if(!el||el.disabled)return;
 const d=el.dataset;
 if(d.tab){tab=d.tab;render();window.scrollTo(0,0)}
 if(d.slot!==undefined){selected=+d.slot;family='All';search='';render();$('#supports').scrollTop=0}
 if(d.drop!==undefined)change(()=>{b.slots.splice(+d.drop,1);if(selected>+d.drop)selected--});
 if(d.link&&!R.block(b,selected,d.link)){const prev=check.ready;change(()=>b.slots[selected].links.push(d.link));tell(check.ready<prev+1?'Linked. Check dormant supports.':L[d.link].name+' linked')}
 if(d.unlink)change(()=>b.slots[selected].links=b.slots[selected].links.filter(k=>k!==d.unlink));
 if(d.node){node=d.node;render();if(el.tagName.toLowerCase()==='g'){document.querySelector('g[data-node="'+node+'"]').focus({preventScroll:true});if(innerWidth<781)document.querySelector('#branch').scrollIntoView({block:'center'})}}
 if('spend' in d&&!R.invest(b,node))change(()=>b.nodes.includes(node)?b.nodes.splice(b.nodes.indexOf(node),1):b.nodes.push(node));
 if('clear'in d)change(()=>b.nodes=[]);
 if('new'in d)change(()=>{b={hero:b.hero,choice:0,god:'none',nodes:[],slots:[{skill:H[b.hero].starter,links:[]}]};resetFocus();tab='links'});
 if('undo'in d&&historyList.length){b=historyList.pop();resetFocus();render()}
 if('save'in d){
  const a=document.createElement('a');a.download='Velnio-'+b.hero+'.json';a.href=URL.createObjectURL(new Blob([JSON.stringify({version:1,build:b},null,2)],{type:'application/json'}));a.click();setTimeout(()=>URL.revokeObjectURL(a.href),2000)
 }
 if('open'in d)$('#upload').click()
});
document.addEventListener('input',e=>{if(e.target.id==='search'){search=e.target.value;library();$('#supports').scrollTop=0}});
document.addEventListener('change',async e=>{
 const {id,value}=e.target;
 if(id==='example'&&+value>=0)change(()=>{b=fresh(+value);resetFocus();tab='links'});
 if(id==='extra'&&value)change(()=>{b.slots.push({skill:value,links:[]});selected=b.slots.length-1;search='';family='All'});
 if(id==='hero')change(()=>{b.hero=value;b.choice=0});
 if(id==='choice')change(()=>b.choice=+value);
 if(id==='patron')change(()=>b.god=value);
 if(id==='branch'){node=value+'0';render()}
 if(id==='family'){family=value;library();$('#supports').scrollTop=0}
 if(id==='all'){showAll=e.target.checked;library()}
 if(id==='upload'){
  try{
   const file=e.target.files[0];if(!file||file.size>65536)throw Error();
   const v=JSON.parse(await file.text());
   if(v.version!==1||!R.valid(v.build)||typeof v.build.hero!=='string'||typeof v.build.god!=='string')throw Error();
   change(()=>{b=buildFields(v.build);tab='links';resetFocus()});tell('Imported build')
  }catch{tell('Invalid build. Your current plan is unchanged.')}
  e.target.value=''
 }
});
resetFocus();render();
