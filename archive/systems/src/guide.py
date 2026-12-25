from pathlib import Path
from html import escape as E
from playwright.sync_api import sync_playwright
import json,base64,re
from catalog import data
root=Path(__file__).resolve().parents[2]
src=root/'systems/src'
out=root/'output'
S,L,N,H,G=[{x['id']:x for x in data[k]} for k in ['skills','supports','nodes','heroes','blessings']]
def art(i):
 image=next((root/'reference/art').glob('0'+str(i)+'*.png'))
 return 'data:image/png;base64,'+base64.b64encode(image.read_bytes()).decode()
style="""
@page{size:840px 1080px;margin:0}
*{box-sizing:border-box}body{margin:0;color:#14282a;background:#ede2ca;font:17px/1.45 'Noto Serif',serif;-webkit-print-color-adjust:exact}
section{width:840px;height:1080px;position:relative;padding:47px 54px 75px;background:#f6eedb;page-break-after:always;overflow:hidden}
section:last-child{page-break-after:auto}
aside,footer{font:bold 11px/1.4 'Open Sans',sans-serif;letter-spacing:2px;color:#903620;text-transform:uppercase;display:flex;justify-content:space-between;align-items:center}
footer{position:absolute;bottom:30px;left:54px;right:54px;padding-top:12px;border-top:1px solid #b5ab92;font-size:10px}
h1,h2,h3,p{margin:0}h1{font-size:37px;line-height:1.16;margin:18px 0 11px;letter-spacing:-.7px}h2{font-size:21px;line-height:1.3;color:#204e4c;margin-bottom:6px}h3{font-size:17px;color:#8f3924}
.intro{font:italic 19px/1.48 'Noto Serif';color:#8e402a;margin-bottom:23px}
.item{border-top:1px solid #c7bca0;padding:16px 0 17px}
p+p{margin-top:7px}.meta{color:#7d3b24;font:600 13.5px/1.5 'Open Sans';margin:4px 0 7px}
.line{display:flex;gap:12px;align-items:baseline;justify-content:space-between}
.line .meta{text-align:right;margin:0}.line h2{flex-shrink:0}
.call{border-left:4px solid #ba8740;background:#eaddc1;padding:13px 20px;margin-top:8px;font-size:16px}
td,th{text-align:left;vertical-align:top;padding:10px 0;border-bottom:1px solid #c6b99b}table{width:100%;border-collapse:collapse;font-size:15px;line-height:1.42}th{font:700 12px/1.55 'Open Sans';letter-spacing:1px;text-transform:uppercase;color:#963e25}td:not(:last-child),th:not(:last-child){padding-right:17px}td:first-child{font-weight:bold;width:24%;color:#214e4c}
.subtle{color:#8d3c25}.dark{background:#112628;color:#f5e9d1}.dark aside,.dark footer,.dark .intro,.dark h2,.dark a,.dark .meta{color:#efb96b}.dark .item,.dark footer{border-color:#495955}.dark .call{background:#1b383b}.dark .subtle{color:#f3b69e}
.skill .item{padding:15px 0 16px}.skill p,.support p,.hero p{font-size:15.7px;line-height:1.45}.support .item{padding:13px 0 15px}.support .line .meta{font-size:13px}.hero .item{padding:10px 0 12px}.hero p+p{margin-top:4px}.hero .item b{color:#773620}
.tree td{padding:7px 0;font-size:14.5px}.tree td:first-child{width:26%}.tree td:nth-child(2){width:19%;font:13px/1.5 'Open Sans';color:#813324}
.tree h2{margin-top:14px}.build .item{padding:17px 0 20px}.build .item p{font-size:15.8px}.build .links{font:14px/1.6 'Open Sans';margin:6px 0 9px;color:#23514f}
a{color:#155a53;text-decoration:underline} .sources{font:14px/1.8 'Open Sans'}
.cover{padding:0;background:#0f2123}.cover .mast{padding:50px 52px 34px}.cover h1{font-size:61px;letter-spacing:3px;margin:20px 0}.cover h2{font:italic 27px/1.4 'Noto Serif';color:#f7edd6}
.cover img{display:block;width:100%;border-block:3px solid #bf8d50}
.cover .foot{padding:32px 54px}.cover .foot h2{font-size:26px;color:#efbc79;margin-bottom:15px}
.cover .foot p{font-size:17px}.compact .item{padding:13px 0 14px}.compact .item p{font-size:16px}.compact table{font-size:14px}
"""
style+="""
.tree td{padding:4.2px 6px 4.2px 0;font-size:14px;line-height:1.28}.tree td:first-child{width:24%}.tree td:nth-child(2){width:15%;font:12px/1.26 'Open Sans'}.tree h2{margin:9px 0 1px}.tree th{padding:6px 0}.tree .intro{font-size:17px;margin-bottom:12px}
.compact .item{padding:12px 0}.compact .item p{font-size:15.8px;line-height:1.41}.compact td,.compact th{padding-top:8px;padding-bottom:8px}.call{font-size:15px}
.hero .intro{font-size:18px}.hero .item p{font-size:15.5px}
"""
style+='section.support .item{padding:10.8px 0 11.6px}.support .call{font-size:14.5px}'
pages=[];md=[]
def page(part,title,lead,cls=''):
 pages.append([part,cls,'<h1>'+title+'</h1><p class="intro">'+lead+'</p>'])
 md.append('## '+title+'\n\n'+lead)
def append(s):
 pages[-1][2]+=s
def item(title,body,meta=''):
 append('<div class="item"><div class="line"><h2>'+title+'</h2><div class="meta">'+meta+'</div></div><p>'+body+'</p></div>')
 md.append('### '+title+(' · '+meta if meta else '')+'\n\n'+re.sub('<[^>]*>','',body.replace('</p><p>','\n\n')))
def call(t):
 append('<div class="call">'+t+'</div>');md.append('> '+t)
def table(headers,rows):
 v='<table><thead><tr>'+''.join('<th>'+k+'</th>' for k in headers)+'</tr></thead><tbody>'
 m=['| '+' | '.join(headers)+' |','|'+'---|'*len(headers)]
 for r in rows:
  v+='<tr>'+''.join('<td>'+k+'</td>' for k in r)+'</tr>'
  m.append('| '+' | '.join(r)+' |')
 append(v+'</tbody></table>');md.append('\n'.join(m))
def sub(t):append('<h2>'+t+'</h2>');md.append('### '+t)
def index(a):return list(a.values())
pages.append(['','dark cover','''<div class="mast"><aside><span>Žemaitija &nbsp; / &nbsp; 1259</span><span>System design &nbsp; / &nbsp; 02</span></aside>
<h1>VELNIO NEŠTI</h1><h2>Skills, supports and the sacred grove</h2></div>
<img src="'''+art(3)+'''"><div class="foot"><h2>“How many bees is a funeral allowed?”</h2>
<p>A working design for a single-player action roguelite. Pick a rule to bend before departure. Discover the tools to exploit it on the road.</p>
<p style="color:#eabb77;margin-top:22px">12 skills &nbsp; / &nbsp; 42 supports &nbsp; / &nbsp; 60 tree nodes &nbsp; / &nbsp; 30 hero masteries</p></div>'''])
md.append('# VELNIO NEŠTI · Skills, supports and the sacred grove\n\nDesign pass 02. Pick a rule to bend before departure. Discover the tools to exploit it on the road.')
page('01   /   Direction','Choose the trick. Earn the pieces.','A beekeeper can leave home knowing that bees count as projectiles. She should still have to decide what to do when the first reward is a hammer.')
item('Before a run','Select a hero, one personal mastery, a route through the grove and a village keepsake. The grove changes rules. Your first choice can already turn a lost bee into a hammer blow. No need to farm ten evenings for permission to experiment.')
item('During a run','Steer, break away, collect amber and pause to rewire a build. Skills determine how attacks reach enemies. Supports change their behaviour. Conditions on the battlefield connect different skills. A bargain with a god adds one more rule.')
item('The test for a new support','A player should change where they stand, what they aim at or which reward they take next. Aidas asks them to double back through a crowd. Buried Bell asks them to make a crossing where a hammer never swung.')
item('What persists','Each hero keeps build plans and access to a shared point budget. The village keeps rescued patterns. A run loses its skills, links, temporary levels, active bargain and combat counters. Preserve the weaver’s ferry decision from the first pass.')
call('Reading order  ·  3–6 cover combat and progression. 7–8 list the skills. 9–14 list supports. 15–20 cover the grove and heroes. 21–24 give example builds. 25–27 cover bargains, implementation and the engine decision.')
page('02   /   Run economy','How a build comes together','Aim for a wild combination by the first boss of a 20 to 25 minute run. These figures are proposals for testing.','compact')
table(['Moment','What the player receives'],[
 ('At the oak','One starter, one open socket, Break Away on Space and one keepsake. No forced menu in combat. Automatic targeting unless the player aims.'),
 ('First patrol','At about 20 s choose one of three usable supports. Vaidilutė sees Aidas, Darnumas and Ilgesys. Use 6 amber for level 2, then add 3 to the cost each level.'),
 ('Levels 3, 5, 7','Offer a new active with one open socket or open a socket on an existing active. At level 3 Vaidilutė is always offered Hunting Bow. Each hero can replace the starter once two actives exist.'),
 ('Other levels','Deal three options including a working support and a way to build toward a new interaction. Give the first post-unlock support immediately if the player has an empty new socket.'),
 ('Four fights','Survival, hunt or hold. Each clear gives one socket and a choice of two supports. Before leaving, preview the next hazards and reward family. Optional shrines or elites grant another link or a bargain.'),
 ('Boss gates','First boss grants two sockets and one support. At the final boss aim for 9–13 linked supports. Four skills with five each is a ceiling reached only with extra rewards.'),
 ('After death','Keep newly earned milestones. Show the largest chain, its cause and one missed condition. Retry immediately with the same menu plan and a new draw.')])
item('Keep the draft honest','Offer two working links and at most one speculative link when available. Put its missing condition on the card. Exclude duplicates and hard conflicts. If choices run dry, offer a socket, a 25% heal or a reroll. One free reroll per fight. Store six spare supports. Swaps are free while paused except for clearly marked divine debt.')
call('Default Break Away travels 5 tiles on a 7 s cooldown through bodies, never through trees. Start with plain boots. The rescued weaver unlocks a belt with a 0.45 s crossing window and trail boots with a 5 s cooldown as alternatives.')
page('03   /   Interaction rules','What can link to what?','Give each skill a way to deliver its hit, a damage type and a short list of things it can cause. Let those facts decide what works.','compact')
item('1   Form','A projectile can fork. A wave can return. An area can grow. A minion can inherit. The grove may add a form before compatibility is checked. Last Rites adds impact to the bee’s death slam. It never makes every ordinary sting a slam.')
item('2   Local requirements','“Here” applies only to the skill with that support. Shrapnel needs an armour break here. Echo needs secondary projectiles here. A bow shedding fragments in another slot does nothing for a hammer’s Echo.')
item('3   Shared conditions','“Anywhere” accepts sources from different slots or talents. A Rain Jar can wet a knight for a lightning hammer. The victim must still be wet when struck. Removing the jar leaves Conduction dormant unless an alternate source remains.')
item('4   Hard conflicts','One copy of each active and each support per loadout. One path modifier from Fork, Pierce, Chain, Orbit or Barbed Return. One conversion from frost or lightning. One reach modifier from Open Ground or Narrow Gate. No socket order puzzles.')
item('5   Rebuild on every edit','Resolve forms, then damage conversion, then sources. Repeatedly enable rules whose requirements are present until nothing changes. Never seed two rules from each other. Dormant links occupy space and pay no cost. Preview every lost link before confirming.')
call('Planner scope  ·  Max-level planning assumes a skill can reach its stated conditions. The library separates live, conditional and incompatible links. It models forms, sources, socket limits, talent access and attack intervals. It does not roll enemies, simulate positions, spend HP or calculate final damage.')
page('04   /   Combat','One hit, one owner','Every attack carries a cast ID, a skill ID, an owner, a parent, a target, a depth and a record of the rules already used on this path. Resolve ties by stable entity ID.','compact')
table(['Order','Resolution'],[
 ('01   Commit','Lock the skill version and origins, check costs and reserve the cast ID. An unpaid Blood Price skips the premium. A banked Tyla cast spends its cost once.'),
 ('02   Deliver','Convert base physical damage, determine shape and pre-hit terrain, then collide. Raincaller wets before a lightning hit. Apply the same hit only once per target and front.'),
 ('03   Damage','Use a base weapon of 100 for comparisons. Multiply the listed skill percentage by the product of active damage modifiers. Round once at the end. Apply armour to physical damage before rounding. Then add stagger, stun and armour break, in that order.'),
 ('04   Conditions','Apply marks, ailments, charge and environmental reactions, then reserve the first lethal hit. Bow reads an existing mark before applying a fresh one. Shock is present for Overcharge on the same hit.'),
 ('05   Death','Pay one kill, one amber drop and at most one offering per real enemy life, even inside several fires. Natural minion expiry or sacrifice can cause a blast. Neither counts as a kill.'),
 ('06   Children','Queue eligible effects in stable order. Resolve breadth first. A dead target keeps its last position for bursts. It cannot be hit twice for rewards. Release the queue when the encounter ends.')])
item('Let it get silly within a budget','Depth zero is a primary cast. Allow four child generations and 48 child actions per cast, including delayed actions. One burst is one action even when it hits twelve enemies. Keep primary hits. Drop excess children in stable order and log the cause. Give each side effect a once-per-target or once-per-cast key.')
call('Children inherit the original owner, element unless explicitly changed, and relevant hit modifiers once. They do not inherit generic cast triggers. Shards may Echo once. Echo copies cannot Echo. Arcs may shock and charge. Discharge cannot charge. A triggered death still pays for a real enemy once.')
page('05   /   Conditions','The battlefield remembers','Conditions belong to enemies or the ground. Different skills can use them. Use seconds for time and ground tiles for distance.','compact')
table(['Condition','Starting rule'],[
 ('Armour','Standard armoured targets start at 30. Physical damage is multiplied by 100 / (100 + armour). Breaking armour matters on the following hit. A target with zero armour cannot break again until repaired.'),
 ('Stun & collision','At 100 stagger, reset to 0 and stun infantry for 1.2 s. After 1 s of quiet decay by 20/s. A push hits the first body or wall for 40 × mass and 60 stagger once. A collision counts as a possible stun source. Mass is 1, 2 or 3. Merge duplicate push sources.'),
 ('Wet & shock','Wet ground refreshes Wet for 3 s. Lightning applies Shock for 3 s, increasing subsequent damage taken by 10%. Charges persist 8 s, refreshing together. One charge per originating cast per target, with an explicit Tall Pine exception.'),
 ('Cold & burning','Cold on Wet consumes Wet to freeze once per 3 s. Burn deals 12 fire/s for 3 s, refresh only. If burning and wet coincide, end both with a harmless puff of steam after lightning and cold checks. A puddle can reapply Wet next tick.'),
 ('Wounds','Poison deals 4 damage/s per stack for 4 s, up to five. Bleed deals 10/s for 3 s, doubled while moving. Impale stores 30 physical per tine, maximum three, released by the next direct hit from a different cast.'),
 ('Mark & curse','A mark lasts 4 s. The next arrow consumes it for a single 50% bonus. A curse lasts 6 s and adds 10% damage taken per stack, up to three. Apply each distinct vulnerability multiplier once.'),
 ('Crossings','A call and its own answer on one target within 0.30 s stagger for 0.5 s, once per pair and target. Steady movement at 6 tiles/s can outrun fronts at 4. Displace over 4 tiles to cross the fronts exactly. No beat input.'),
 ('Control','Pin or root prevents walking. Slow caps at 60%. On bosses replace hard control with 25 stagger per attempt. A full boss bar exposes it for 2 s, counting as stunned for Fracture. Give 4 s of control immunity after exposure.')])
call('Only a primary cast can emit an original call and answer. A repeated front can mark or damage. It cannot form another crossing. A pulse from a corpse cannot create a new singer.')
def nice(k):
 return {'fragment':'secondary projectile','break':'armour break','charge':'stored charge','stun':'stun source','wet':'wet source','crossing':'wave crossing','curse':'curse source'}.get(k,k)
for idx in range(2):
 skillList=index(S)[6*idx:6*idx+6]
 page('06   /   Active skills     '+str(idx+1)+' of 2',['The first six tools','From bows to rain jars'][idx],['Any hero may wield any skill. Power is a percentage of one weapon hit, per direct strike, tick or sting. Intervals run on the simulation clock.','New proposals include Rain Jar for dependable Wet and Wake Drum so a character without the singer’s starter can build around crossings.'][idx],'skill')
 for r in skillList:
  tags=' · '.join(r['tags']+[r['facts'][0]])
  item(r['name'],r['effect'],str(r['power'])+'%  /  '+str(r['seconds'])+' s  /  '+tags)
 call(['Vaidilutė gains the answer at level 2. Heroes who find Sutartinė later receive both fronts immediately at level 2 or above. Only Vaidilutė gets the seven-part passive.','The first ten skills correspond to the ten starting identities. The two extra skills belong to the common reward pool. Default forms above can change through the grove.'][idx])
intros=['Pick one flight path. Volley and Homing can modify it. Every extra shot retains the same cast ID.','A stun from one skill can set up another. Armour break, shards and Echo must all be on the same delivery chain.','Water can come from any slot. Conduction needs lightning on its own skill. A separate thunderbolt does not convert an entire song.','Give a player reasons to retrace a path, hit the same place twice or bank damage. Keep the two original fronts clear.','A bee can die exactly once. Sacrificing it spends a real creature. It never pays amber, advances an altar or finances another sacrifice.','Blood, time and conditions can all pay for stronger effects. The selection preview must show who pays and when.']
lessons=[
'Rain Jar + Fork. Only the original jar leaves terrain. The two fragments splash once without spawning new puddles. A bee given projectile form fires its sting as a shot. Extra shots never hatch extra bees.',
'Heavy Impact + Fracture. Reaching 100 stagger on this hit is enough to strip armour immediately after damage. A later impact may use the lowered defence. The follow-up cannot break the same empty plate.',
'After conversion, the original type stops qualifying. Serration will sleep on a lightning arrow. A naturally physical shard produced later does not turn its parent skill back into physical damage.',
'Buried Bell is a listener on the hammer. It hears crossings from any equipped pair. Store the repeat instead of firing it locally. A delayed hit retains its original owner. One crossing spends one deposit.',
'If a bee expires on the tick of a sacrifice, process expiry first. Mark it gone before selecting a payment. Skip a summoning action at the cap. Never recycle a live bee just to farm loss effects.',
'Blood Price is paid once per primary cast, never per arrow, zone tick or bee. An empty purse cannot kill you. A boon, repeated fragment or lethal damage-over-time tick never consumes the next critical counter.'
]
for idx,fam in enumerate(data['families']):
 page('07   /   Support families     '+str(idx+1)+' of 6',fam,intros[idx],'support')
 for r in index(L)[7*idx:7*idx+7]:
  req=' · '.join(['any skill' if r['fit']==['*'] else ' or '.join(r['fit'])]+[nice(k[1:])+' anywhere' if k.startswith('+') else nice(k)+' here' for k in r['needs']])
  item(r['name'],r['effect']+' <span class="subtle">'+r['cost']+'</span>',req+(' · '+r['group'] if r['group'] else ''))

 call(lessons[idx])
page('08   /   Persistent mastery','The sacred grove','Which rule do I want to break tonight?','dark compact')
append('<div style="display:grid;grid-template-columns:420px 1fr;gap:23px;align-items:center;margin-bottom:16px"><div id="grove"></div><div>')
item('Five points at the start','Pick a root, then four nodes along either arm. A new player can take a keystone on the first run. A second keystone costs four more on the same branch or five on a different one.')
item('Twelve at the limit','Each node costs one point. Two keystones maximum. A bridge needs both neighbouring roots. Refund leaves first. Respec at the village for free.')
append('</div></div>')
item('Seven points to earn','Earn one permanent point for each first achievement. Reach level 3, visit the idol, defeat a standard bearer, cross the ferry, defeat a regional boss, enter the bog and complete a run. Award on the event, even if the run ends in death. Share the budget across all heroes.')
item('A plan for every hero','Each hero keeps an independent allocation with the same allowance and a separate choice of one personal mastery. Offer three saved plans per hero in the game. Show how a new keystone changes support access. The companion planner uses one draft and portable exports.')
call('A five-point example  ·  Tin Ring → Cold Iron → White Sky → Copper Wire → The Wrong Rod. Now a bee can take Chain. Two bees is a hard limit. Saving a plan never guarantees the Chain drop.')
md.append('The diagram shows a two-keystone loadout. Each branch has one root and two arms of four nodes each. The last row is a bridge to the next root.')
for pageidx in range(3):
 branches=data['branches'][2*pageidx:2*pageidx+2]
 page('08   /   Shared tree     '+str(pageidx+1)+' of 3',' & '.join(branches),'Each path starts at its root. Follow A or B to a diamond. The bridge needs both roots.','tree')
 for branch in branches:
  sub(branch)
  rows=[]
  for n in data['nodes']:
   if n['branch']!=branch:continue
   j=int(n['id'][1])
   kind='Root' if j==0 else 'Bridge · '+N[n['parents'][1]]['branch'] if j==9 else ('A' if j<=4 else 'B')+' · '+str((j-1)%4+1)+(' ◇' if j in [4,8] else '')
   rows.append([n['name'],kind,n['effect']])
  table(['Talent','Path','Effect'],rows)
for i in range(2):
 page('09   /   Hero mastery     '+str(i+1)+' of 2',['The village roster','Five more ways to start'][i],['Each hero keeps the first passive below and chooses one of three masteries. The first three heroes are the proposed initial production group.','Choose a different mastery in the village whenever a plan needs it. A mastery changes an identity without restricting the shared rewards.'][i],'hero')
 for h in index(H)[5*i:5*i+5]:
  item(h['name'],h['passive']+'</p><p>'+' '.join('<b>'+v['name']+'</b> '+v['effect'] for v in h['masteries']),S[h['starter']]['name'])
examples=[
 ('Two hammers, one rulebook','Start with the exact same 120% frontal slam. Every consequence below follows a general rule a different skill could use.','With no talents or hero bonuses, Heavy Impact makes 45 + 60 stagger. On a 30-armour target, the first hit deals 120 × 0.90 × 0.85 × 100 / 130 ≈ 71. Break follows damage. Storm hits for 120 × 0.85 × 0.85 ≈ 87 lightning before shock.'),
 ('One skill finishes another','In a strong build, one skill creates an opening for another. Each example depends on the order of events in the world.','Move the hammer between call and answer. Its banked footprint belongs to the hammer even when released by the song. In the hive, Chain changes where a sting goes. Conduction is a separate response to a wet target. Neither can restart the other.'),
 ('A funeral and a fare','What counts as a death? What counts as a wall? Clear answers make the absurd combinations feel fair.','When the oldest bee dies, record one minion loss. Wax and Last Rites may both respond once. The slam can land an aftershock. Even if both kill the same levy near a fire, he pays one offering. The bee pays none.'),
 ('Bad ideas worth keeping','An empty slot can be a choice. A resource can be a creature. Every joke needs a moment when the player regrets it.','Under The Parish Collects, a paid arrow consumes one actual bee. A bee can be sold or sacrificed once, never both. Without bees, the shot asks for 6% maximum HP. If the cost would be lethal, fire an ordinary arrow for free.')]
for i,(title,lead,end) in enumerate(examples):
 page('10   /   Worked builds     '+str(i+1)+' of 4',title,lead,'build')
 for b in data['builds'][2*i:2*i+2]:
  h=H[b['hero']]
  meta=h['name']+' · '+h['masteries'][b['choice']]['name']+' · '+G[b['god']]['name']
  tags=' + '.join(N[k]['name'] for k in b['nodes'] if N[k]['kind'] in ['Bridge','Keystone'])
  links=['<b>'+S[a['skill']]['name']+'</b>  /  '+' · '.join(L[k]['name'] for k in a['links']) for a in b['slots']]
  line='<div class="item"><h2>'+b['name']+'</h2><div class="meta">'+meta+'<br>'+str(len(b['nodes']))+' points · '+tags+'</div><div class="links">'+'<br>'.join(links)+'</div><p>'+b['demo']+'</p><p class="subtle">'+b['risk']+'</p></div>'
  append(line)
  md.append('### '+b['name']+'\n\n'+meta+'\n\n'+tags+'\n\n'+'\n'.join('- '+k.replace('<b>','**').replace('</b>','**') for k in links)+'\n\n'+b['demo']+' '+b['risk'])
 call(end)
page('11   /   Patron and village','The gods get one vote','Take one bargain per run. It changes what you risk, and never occupies a support socket. Preview the full exchange at the shrine.','compact')
table(['Patron','Terms'],[[g['name'],g['effect']] for g in index(G)[1:]])
item('A voice with a destination','At level 3 the dead weaver joins Vaidilutė. Preview both roads at the ferry. Send her on and lose the bow mark bonus for one encounter, securing her pattern. Keep her for the next fight and the reward is at risk until you win. Never remove the original call and answer.')
item('The priest’s count','At 10 Auka heal 10 HP. At 25 strike the nearest enemy for 200% lightning. At 50 summon two ancestors to each deliver one 120% blow. At 100 light every altar for a double tick. At 200 offer a 500% fire wave at the cost of 20% current HP, minimum 1 HP left. Each threshold pays once per run.')
item('What the village remembers','The apiary opens swarm rewards. The forge opens tool variants. The grove opens patrons. The ferry adds roads and keepsakes. Give new profiles a complete starting pool for the first heroes. Show the unlock condition for missing tools.')
call('Working fiction  ·  The divine gifts and rites are inventions. Invite Lithuanian practitioners to review names, lyrics and delivery before production.')
page('12   /   Combat implementation','Build one resolver first','Separate a skill definition from one hero’s equipped version, then from a particular cast. These are three different lifetimes.','compact')
item('Load once','Read stable IDs from versioned data. Compile tags into masks and route listeners by event kind. Keep Godot Resources immutable. A saved build stores IDs, never node paths. A missing ID goes back to inventory and produces a readable warning.')
item('On a loadout edit','Check caps and graph prerequisites, compute granted forms, convert the damage type, then find the live supports. Produce a list of concrete operators and a before-and-after preview. Old casts keep their snapshot. Removing a stored trigger cancels its pending deposit without a refund.')
item('At 60 simulation steps per second','Use integer ticks, a seeded random stream, pooled queues, packed arrays for crowds and a spatial grid. Traverse stable IDs. Reserve effect budgets at scheduling time. Log cast, parent, target, applied operators, output, rejected cause and remaining budget. Feed visuals and audio from events.')
item('What to build first','Use a fixed forest clearing, the singer and smith, plus a swarm test fixture. Implement song, hammer, jar, altar and bees. Reproduce the two hammer builds, Buried Bell and Last Rites. Add a dummy with 30 armour and one immune to crowd control. Only then author the rest.')
item('What would falsify the design','Automatically permute socket order. Compare output to a fixed trace. Verify that wet-before-hit enables the first arc, a replay cannot recurse, a dead enemy pays once, a lost bee never pays and a dry target ends the chain. Change the build while paused. Resume twice and restart ten times.')
call('Included evidence  ·  The companion planner checks static compatibility. The kit contains a catalogue, dependency resolver, planner tests and a separate Godot timing probe. Damage, audio, encounters and the event queue described here remain proposed gameplay.')
page('13   /   Engine decision','Keep Godot for the first build','Assume a small team, desktop first, a 2D pixel battlefield and no existing engine-specific code. Under those conditions, start with Godot 4 and typed GDScript.','compact')
item('Godot 4   /   Recommended','Author skills as data, menus as Control scenes and effects as pooled visuals. Start with a simple resolver. Use MultiMesh only for repeated draws that share a layer. Keep characters that need individual sorting separate. Profile costly loops before moving a narrow part to GDExtension.')
item('Unity   /   Strong alternative','Choose Unity if the team already ships C# games with Jobs and Burst, or if a representative test shows a material simulation bottleneck that the team can solve faster there. Burst targets suitable numeric code. A web of callbacks and allocations still needs redesign.')
item('MonoGame   /   Engine programmers','A good fit for a team wanting full ownership of the update and drawing loops. Building the content inspector, controller menus and scene authoring workflow would take time away from testing the song and grove.')
table(['Headless probe','p50 tick','p95 tick','p99 tick'],[['300 × 4','0.127 ms','0.185 ms','0.281 ms'],['600 × 12','0.645 ms','0.822 ms','1.252 ms'],['1,200 × 24','2.507 ms','3.053 ms','4.485 ms']])
append('<p class="meta">Godot 4.7.2 · Linux cloud VM · AMD EPYC 9V74 · 2 CPU quota · targets × fronts</p>')
item('Decision gate','These are medians of three trials of 1,800 measured ticks after 240 warm-up ticks. Only movement, ring checks and simple hit accounting ran. No GPU, AI, audio or full trigger queue. Test a Windows release at 1080p with 600 foes and heavy triggers. Aim for p95 simulation below 5 ms and p95 frames below 16.7 ms. Reconsider the engine only after profiling a missed budget.')
sources=json.loads((root/'systems/research/sources.json').read_text())
append('<div class="sources">Engineering references &nbsp; '+' &nbsp; · &nbsp; '.join('<a href="'+u+'">'+k+'</a>' for k,u in sources.items())+'</div>')
md.append('Godot 4.7.2 · Linux cloud VM · AMD EPYC 9V74 · 2 CPU quota · targets × fronts\n\n'+'  ·  '.join('['+k+']('+u+')' for k,u in sources.items()))
md.append('Working design, version 02. Concept art and project premise supplied in the production brief. All numeric values are initial design proposals except for the reported microbenchmark.')
def render():
 html='<!doctype html><meta charset="utf-8"><title>VELNIO NEŠTI | Skills, supports and the sacred grove</title><style>'+style+'</style>'
 for i,(top,cls,body) in enumerate(pages):
  header='<aside>'+top+'<span>VELNIO NEŠTI</span></aside>' if top else ''
  html+='<section class="'+cls+'">'+header+'<article>'+body+'</article><footer>Design 02 &nbsp; / &nbsp; Working rules<span>◆ &nbsp; '+str(i+1).zfill(2)+'</span></footer></section>'
 with sync_playwright() as pw:
  br=pw.chromium.launch(executable_path='/usr/bin/chromium',args=['--disable-gpu'])
  page=br.new_page()
  page.route('https://planner.test/**',lambda route:route.fulfill(path=out/'VELNIO-NESTI-Planner.html',content_type='text/html'))
  page.goto('https://planner.test/')
  graph=page.evaluate('graph()')
  page.set_content(html.replace('<div id="grove"></div>','<div id="grove">'+graph+'</div>'))
  page.emulate_media(media='print')
  page.evaluate('document.fonts.ready')
  for i,s in enumerate(page.query_selector_all('section')):
   gap=s.evaluate('(el)=>el.querySelector("footer").getBoundingClientRect().top-el.querySelector("article").getBoundingClientRect().bottom')
   print(i+1,round(gap),end='  ')
  print()
  page.pdf(path=out/'pdf/VELNIO-NESTI-Systems.pdf',print_background=True,prefer_css_page_size=True,outline=True,tagged=True)
  br.close()
 (out/'VELNIO-NESTI-Systems.md').write_text('\n\n'.join(md)+'\n')
if __name__=='__main__':render()

