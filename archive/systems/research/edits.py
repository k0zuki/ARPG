from pathlib import Path
src=Path('systems/src')
p=src/'catalog.py'
s=p.read_text().replace('A successful crossing restores the single-hit penalty on both hits and adds one full hit.', 'A crossing refunds both damage penalties as bonus damage and adds one full hit.').replace("a.update(tags=a['tags'].split(),facts=a['facts'].split(),power=int(a['power']),seconds=float(a['seconds']))","a.update(tags=a['tags'].split(),facts=a['facts'].split(),power=int(a['power']),seconds=float(a['seconds']),stagger={'hammer':45,'spear':35,'drum':55}.get(a['id'],0))")
s=s.replace('The centre hit deals double to pinned foes.', 'The centre hit doubles against pinned foes.').replace('physical push|65','physical push stun|65')
s=s.replace('Each jump retains 70% damage.', 'Each jump retains 70% of the previous hit.').replace('Mass for the very small','Mass for the very small')
s=s.replace('Give 1','Give 1').replace('Quench|Hitting a wet enemy','Quench|Hitting a wet enemy')
s=s.replace('One bee sting per cast adds one charge to an already shocked target.', 'One sting per cast adds one charge to a shocked target if Overcharge is in the build.')
s=s.replace('The bees','The bees')
p.write_text(s)
p=src/'rules.js'
s=p.read_text().replace("if(on('13')&&tags.has('impact')&&tags.has('melee')&&(skill.id==='hammer'&&b.hero==='smith'))f.add('stun');","""const stagger=skill.stagger+(tags.has('melee')?((b.hero==='smith'?15:0)+(on('10')?10:0)):0)+(tags.has('impact')&&on('13')?30:0);
   if(stagger>=100)f.add('stun');""")
s=s.replace("if(b.hero==='singer'&&b.slots.some(x=>x.skill==='song'))provide('curse','Voice V');","""if(b.hero==='singer'&&b.slots.some(x=>x.skill==='song')){provide('curse','Voice V');provide('mark','Voice III')}
  if(b.hero==='rider'&&b.choice===1&&b.slots.some(x=>x.skill==='spear'))provide('stun','Banner Thief');""")
s=s.replace("if(on('53')&&shared.has('curse')","""if(on('02')&&shared.has('crossing'))provide('mark','Second Row');
   if(on('51')&&shared.has('curse'))provide('mark','Shroud');
   if(on('16')&&shared.has('break'))provide('bleed','Split Rivet');
   if(on('29')&&shared.has('wet')&&shared.has('push'))provide('shock','Ferry Wire');
   if(on('58')&&b.slots.some(x=>x.skill==='swarm')&&sets.some(x=>x.active.has('blood'))&&!shared.has('sacrifice')){provide('sacrifice','The Parish Collects');changed=true}
   if(on('53')&&shared.has('curse')""")
s=s.replace("if(!b||!Object.hasOwn(H,b.hero)","if(!b||typeof b.hero!=='string'||typeof b.god!=='string'||!Object.hasOwn(H,b.hero)")
s=s.replace("if(on('04')&&tags.has('impact'))","if(on('04')&&tags.has('impact')&&!tags.has('wave'))")
p.write_text(s)
p=src/'guide.py'
s=p.read_text().replace("The last row connects to the next branch.", "The last row connects to the next branch.")
s=s.replace("A push hits the first body or wall once for 40 × mass and 60 stagger.","A push hits the first body or wall for 40 × mass and 60 stagger once. A collision counts as a possible stun source.")
s=s.replace("for idx,fam in enumerate(data['families']):","""lessons=[
'Rain Jar + Fork. Only the original jar leaves terrain. The two fragments splash once without spawning new puddles. A bee given projectile form fires its sting as a shot. Extra shots never hatch extra bees.',
'Heavy Impact + Fracture. Reaching 100 stagger on this hit is enough to strip armour immediately after damage. A later impact may use the lowered defence. The follow-up cannot break the same empty plate.',
'After conversion, the original type stops qualifying. Serration will sleep on a lightning arrow. A naturally physical shard produced later does not turn its parent skill back into physical damage.',
'Buried Bell is a listener on the hammer. It hears crossings from any equipped pair. Store the repeat instead of firing it locally. A delayed hit retains its original owner. One crossing spends one deposit.',
'If a bee expires on the tick of a sacrifice, process expiry first. Mark it gone before selecting a payment. Skip a summoning action at the cap. Never recycle a live bee just to farm loss effects.',
'Blood Price is paid once per primary cast, never per arrow, zone tick or bee. An empty purse cannot kill you. A boon, repeated fragment or lethal damage-over-time tick never consumes the next critical counter.'
]
for idx,fam in enumerate(data['families']):""")
s=s.replace("page('08   /   Persistent mastery'", " call(lessons[idx])\npage('08   /   Persistent mastery'")
s=s.replace('Each extra shot inherits a cast ID, which limits how many times it can start a chain.', 'Every extra shot retains the same cast ID.')
s=s.replace("The weaver’s ferry decision","The weaver’s ferry decision")
s=s.replace("The first ten skills correspond", "The first ten skills correspond")
s=s.replace('The grove changes rules.', 'The grove changes rules.').replace("pages=[];md=[]","style+='section.support .item{padding:10.8px 0 11.6px}.support .call{font-size:14.5px}'\npages=[];md=[]")
s=s.replace('A strong build lets players do something a single attack cannot.', 'Decide when the second attack lands.')
s=s.replace('The first hit','The first hit')
p.write_text(s)
p=src/'app.js'
s=p.read_text().replace("function tree(){", """function previewTalent(id){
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
function tree(){""")
s=s.replace('<p>${current.effect}</p>','<p>${current.effect}</p>${why?"":previewTalent(node)}').replace("why&&why[0]!=='F'","why&&!why.startsWith('Five sockets')")
p.write_text(s)

