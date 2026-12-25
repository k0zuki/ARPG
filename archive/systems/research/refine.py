from pathlib import Path
src=Path('systems/src/catalog.py')
s=src.read_text().replace('14 08 19|thunderer','14 18 19|thunderer').replace('The blow breaks his mail and throws three shards. Echo repeats them once.', 'Breaking mail fires four shards with Forgemaster. Penny Mint adds two more on first contact. Echo repeats each once.').replace('34 24 29|none','34 38 29|none').replace('hammer rain bolt conduct charge release;jar widen','hammer rain bolt conduct charge release;jar widen;swarm chain').replace('Dry leaps cost health. Isolated targets give no chain.', 'The bees cover the flanks. Dry leaps cost health and isolated targets give no chain.').replace('Each new','Each new')
s=s.replace('14 18 19|thunderer','14 18 19|thunderer').replace('08 14 09|earth','08 14 09|earth').replace('A second sweep against stunned armour starts the shower of splinters.', 'Fracture checks for stun as each sweep lands. Breaking mail throws splinters.').replace('Thrust 5 tiles through three enemies in the last movement direction. Lodge one impale in each.', 'Thrust 5 tiles through three enemies in your last movement direction. Add 35 stagger and one impale each.').replace('An extra','An extra')
s=s.replace('Apply two poison stacks on hit instead of the usual one.', 'Apply two poison stacks per hit.').replace('Same','Same')
s=s.replace('Fracture strips','Fracture strips').replace('Ferry Wire|A wet collision','Ferry Wire|A wet collision')
s=s.replace('34 38 29|none','34 38 39|none').replace('14 18 19|thunderer','14 18 13|thunderer')
s=s.replace('08 14 09|earth','08 14 09|earth').replace('24 13 19|earth','24 13 19|earth')
s=s.replace('The bees cover the flanks. Dry leaps cost health and isolated targets give no chain.', 'Dry leaps cost health. No neighbours means no jumps.')
s=s.replace('First lightning strike each encounter grants an extra charge if Overcharge is linked.', 'First lightning hit each encounter gives one bonus charge with Overcharge.')
s=s.replace('Ferry Wire|A wet collision shocks its victim for 3 s.', 'Ferry Wire|A wet collision shocks its victim for 3 s.')
s=s.replace('bank','bank')
src.write_text(s)
p=Path('systems/src/guide.py')
t=p.read_text().replace('The tree in the main menu answers one question. Which rule do I want to break tonight?', 'Which rule do I want to break tonight?').replace('A 20 to 25 minute target run should produce at least one ridiculous interaction while there is still time to enjoy it. All timings and values are initial tuning proposals.', 'Aim for a wild combination by the first boss of a 20 to 25 minute run. These figures are proposals for testing.').replace('Apply armour to physical damage only.','Apply armour to physical damage before rounding.')
t=t.replace('Each arm begins at the root. Follow its four rows in order. A diamond marks a keystone. The last row connects to the next branch.', 'Each path starts at its root. Follow A or B to a diamond. The bridge needs both roots.')
t=t.replace('The two extra skills belong to the common reward pool.', 'The two extra skills belong to the common reward pool.').replace('A single tap of movement is enough to start aiming.','Displace over 4 tiles to cross the fronts exactly.')
t=t.replace('The starter','The starter').replace('A different skill can take advantage of them.', 'Different skills can use them.')
t=t.replace('Spend one','Spend one')
t=t.replace('A strong build lets players do something a single attack cannot.', 'In a strong build, one skill creates an opening for another.')
t=t.replace('These gifts, their prices, the choir and the combat rites are game inventions. The first design pass gives the historical and musical context. Ask Lithuanian practitioners to review names, lyrics and delivery.', 'The divine gifts and rites are inventions. Invite Lithuanian practitioners to review names, lyrics and delivery before production.')
t=t.replace('every','every')
t=t.replace('When a branch needs a locked item, display its unlock condition and offer a viable alternate route.', 'Show the unlock condition for missing tools.')
t=t.replace('A curse lasts 6 s, raising incoming damage by 10% per stack up to three.', 'A curse lasts 6 s and adds 10% damage taken per stack, up to three.')
t=t.replace('Median tick','p50 tick')
t=t.replace('Each target', 'Each target')
t=t.replace('An empty hand offers a socket, a 25% heal or a reroll.', 'If choices run dry, offer a socket, a 25% heal or a reroll.')
t=t.replace('style="""','style="""').replace('pages=[];md=[]','''style+="""
.tree td{padding:4.2px 6px 4.2px 0;font-size:14px;line-height:1.28}.tree td:first-child{width:24%}.tree td:nth-child(2){width:15%;font:12px/1.26 'Open Sans'}.tree h2{margin:9px 0 1px}.tree th{padding:6px 0}.tree .intro{font-size:17px;margin-bottom:12px}
.compact .item{padding:12px 0}.compact .item p{font-size:15.8px;line-height:1.41}.compact td,.compact th{padding-top:8px;padding-bottom:8px}.call{font-size:15px}
.hero .intro{font-size:18px}.hero .item p{font-size:15.5px}
"""
pages=[];md=[]''')
p.write_text(t)
