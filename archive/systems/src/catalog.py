from pathlib import Path
import json
base=Path(__file__).resolve().parent
def read(s,keys):
    result=[]
    for row in s.strip().splitlines():
        bits=row.split('|')
        assert len(bits)==len(keys.split()),row
        result.append(dict(zip(keys.split(),bits)))
    return result
skills=read("""
song|Sutartinė|wave area|spirit crossing|60|3.0|A ring expands at 4 tiles/s to radius 9. From level 2, answer from your new position after 1 s. Each front hits each foe once. A crossing staggers.
sweep|Boat Pole Sweep|melee area impact|physical push stun|85|1.6|Face the densest pack within 4 tiles. Sweep 160°, shove 3 tiles. A wall or body collision inflicts 40 physical per mass and 60 stagger.
altar|Aukuras|zone area|fire burn|32|4.0|Set a fire under the nearest pack for 5 s. Radius 3, hit once per second and burn. Two fires maximum. Overlap refreshes burn.
swarm|Angry Swarm|minion|physical poison|18|3.0|Send three bees after the nearest marked foe, otherwise the nearest. Each stings once per second for 4 s and poisons. Six living bees per skill.
spear|Spear Thrust|melee impact line|physical impale|95|1.3|Thrust 5 tiles through three enemies in your last movement direction. Add 35 stagger and one impale each. Aim at nearest if stationary.
omen|Omens|hex area|spirit curse mark|40|3.6|Mark and curse the strongest foe within 10 tiles and two neighbours. Their next direct hit taken within 4 s deals 30 extra spirit damage once.
bow|Hunting Bow|projectile line|physical|90|2.0|Shoot the closest marked foe within 15 tiles, otherwise the nearest. Consume a mark for 50% more damage. Stops at the first body.
hammer|Hammer Blow|melee area impact|physical|120|2.0|Slam a 100° arc 3 tiles toward the nearest foe. Add 45 stagger. A collision, heavy blow or second skill can complete the stun.
eye|Evil Eye|hex|spirit curse poison|55|2.4|Curse and poison the highest-health enemy within 9 tiles. If it dies cursed, pass one curse to two nearby foes once.
fork|Pitchfork|melee line impact|physical push stun|65|1.1|Jab a 3-tile line at the nearest enemy. The outer tines push one neighbour each by 2 tiles. The centre hit doubles against pinned foes.
jar|Rain Jar|projectile area zone|physical wet|35|3.2|Throw at a group within 10 tiles. Shatter on impact, leaving a radius 3 puddle for 4 s. The splash wets before damage.
drum|Wake Drum|wave area impact|spirit crossing stun|45|3.0|Two beats 1 s apart send the same fronts as the song from your feet. Each adds 55 stagger. The pair can cross even at level 1.
""","id name tags facts power seconds effect")
for a in skills:
    a.update(tags=a['tags'].split(),facts=a['facts'].split(),power=int(a['power']),seconds=float(a['seconds']),stagger={'hammer':45,'spear':35,'drum':55}.get(a['id'],0))
families=['Flight','Impact','Storm','Chorus','Hearth','Debt']
# A local requirement must be supplied by the linked skill. A +prefix looks across the loadout.
supports=read("""
split|Fork|projectile|||Split on the first hit into two 55% shots at fresh targets.|The original shot ends there.|path
pierce|Pierce|projectile|||Pass through three more bodies.|Lose 15% damage per body crossed.|path
chain|Chain|projectile|||Bounce twice to new foes within 5 tiles.|Each jump retains 70% of the previous hit.|path
orbit|Orbit|projectile|||Circle the caster at radius 3 for 2 s, hitting each target once.|Lose straight flight.|path
homing|Homing|projectile minion|||Seek marked enemies first and bend toward them each tick.|20% slower flight or pursuit.|
volley|Volley|projectile|||Launch two extra shots at ±18°. One direct hit per target per volley.|Each shot deals 60%.|
return|Barbed Return|projectile|||Retrace flight once after expiry. Return hits for 50% and pins for 1 s.|Outward shots deal 15% less.|path
after|Aftershock|impact||aftershock|Repeat the footprint at its original location after 0.6 s for 60% damage and stagger.|10% longer interval.|
heavy|Heavy Impact|impact||stun|Add 60 stagger to the initial blow. Reaching 100 stuns immediately.|25% longer interval.|
fracture|Fracture|impact|+stun|break|Against a stunned target, remove its remaining armour after damage. A positive-to-zero change counts once.|10% less hit damage.|
shards|Shrapnel|*|break|fragment|On breaking armour fire three physical shards at nearby foes, each at 35% power.|Lose 15% direct damage.|
echo|Echo|*|fragment||Repeat each secondary projectile once after 0.25 s at 60% of its power.|Original fragments deal 15% less.|
ram|Battering Ram|impact||push stun|Push 3 extra tiles. Body and wall impacts add 60 stagger and 40 physical per mass once.|20% less direct damage.|
skewer|Iron Tines|melee projectile|physical|impale|Lodge an extra impale on hit. The next other direct hit rips it free.|10% less direct damage.|
rain|Raincaller|area||wet|Before the primary hit, wet its footprint for 3 s. The original delivery still hits.|15% less hit damage.|
bolt|Perkūnas’ Favour|*|physical|lightning shock|Convert all base physical damage to lightning. Lightning hits shock.|Lose physical-only effects.|element
conduct|Conduction|*|lightning +wet||On first wet hit per cast, jump to up to three other wet targets within 5 tiles of the last. Each arc hits for 45% and shocks.|15% less hit damage.|
charge|Overcharge|*|lightning|charge|On shocking grant one charge per target per cast, up to three. Includes arcs.|Shock expires 1 s sooner.|
release|Discharge|*|charge||At three charges consume them and burst for 150% lightning in radius 3. Cannot charge.|10% longer interval.|
frost|Winter Debt|*|physical|cold|Convert base physical to cold. Freeze wet infantry for 1 s.|Lose physical-only effects.|element
thunder|Perkūnija|wave||shock|Every third primary front calls one 100% lightning strike on the first enemy hit. It shocks.|Each front deals 15% less.|
aidas|Aidas|wave|||Return the first front at half power. May mark again. Return cannot cross.|Outgoing call deals 20% less.|
darna|Darnumas|wave|crossing||A crossing refunds both damage penalties as bonus damage and adds one full hit.|Unpaired hits deal 20% less.|
slow|Ilgesys|wave area|||Slow those hit by 30% for 1 s.|Lose 2 tiles of reach or 25% zone radius.|
confuse|Disonansas|wave|crossing||A crossing turns the next infantry attack against a neighbour within 2 s.|Replaces the normal crossing stagger.|
choir|Vėlių choras|wave|||A stationary shade repeats the call from the previous origin at 45% power. One shade. No extra crossing.|First cast leaves only the anchor.|
silence|Tyla|wave area|||Bank every third primary cast. Add 160% of it to the next primary hit per target.|The banked cast deals no damage and is lost at scene end.|
toll|Buried Bell|impact|aftershock +crossing||Hold one aftershock. The next crossing anywhere releases it under that enemy at 140% of stored power.|Expires after 4 s. A new deposit replaces the old one.|
widen|Open Ground|area|||Gain 45% radius or arc reach.|25% less damage.|width
focus|Narrow Gate|area|||Gain 50% hit damage.|35% smaller radius or reach.|width
hive|Brood Comb|minion|||Two additional bees per cast. Raise the skill cap by two.|Each sting deals 20% less.|
wax|Burning Wax|minion||burn|Stings burn. Each bee leaves one 60% fire burst on expiry or sacrifice.|Bees live 1 s less.|
tithe|Living Tithe|minion||sacrifice|Every 2 s consume the oldest bee for an 80% spirit burst at its position.|Costs one real bee. No amber or offering.|
heir|Inheritance|minion|+curse||On cursed enemy death, redirect the nearest bee to its killer’s next target with +2 s life and 50% extra sting damage.|Each bee can inherit once. Base life falls by 1 s.|
coals|Walking Coals|zone area||burn|Ignite an enemy on the first hit and leave a radius 2 fire patch for 2 s, once per cast.|Fire patches deal 25% per second. Direct hits lose 15%.|
blood|Blood Price|*|||Gain 40% hit damage when paid.|Spend 3% maximum HP on cast. At or below cost skip both cost and bonus.|
bleed|Serration|melee projectile|physical|bleed|Apply bleed. A moving victim takes twice its normal bleed damage.|15% less hit damage.|
plague|Black Honey|hex minion||poison|Apply two poison stacks per hit. At five stacks slow by 40%.|20% less direct damage.|
wake|Last Word|*|+curse||On killing a cursed foe, deal a 70% spirit pulse around the corpse once per cast.|10% less direct damage.|
mark|Red Thread|*||mark|Mark the first two targets per primary cast for the bow or seeking attacks.|10% less hit damage.|
crit|Flint|*||fragment|Every fourth primary cast that connects is a critical for 150% and fires two 30% physical shards from its first target.|Other casts deal 10% less.|
haste|Hasty Hands|projectile melee hex minion|||Shorten the interval by 30%.|25% less hit damage. Summon caps still apply.|
""",'id name fit needs gives effect cost group')
for i,a in enumerate(supports):
    a.update(family=families[i//7],fit=a['fit'].split(),needs=a['needs'].split(),gives=a['gives'].split())
assert len(supports)==42
heroes=read("""
singer|Vaidilutė|song|Learn one part on each level. The third voice marks, the fourth interrupts, the fifth curses, the sixth sings on death and the seventh bursts curses.|The Soloist|Calls deal 60% more. Answers cause crossings but no direct damage.|The Weaver|Crossings mark a second foe within 4 tiles. Marks last only 2 s.|The Mourner|Each first cursed kill per phrase calls a second short pulse. Bow marks lose their bonus.
boatman|Keltininkas|sweep|Add 1 mass to pushed enemies for collision damage. Travel 10% slower on dry ground.|Tollkeeper|First collision each second heals 1 HP. Lose one tile of push.|Pilot|Pushed enemies leave wet tracks for 2 s. Lose the mass bonus.|Ballast|No dry penalty. Break Away goes only 3 tiles.
priest|Krivis|altar|Real enemy deaths within 4 tiles of your altar give Auka once. The fire grants five escalating miracles.|The Keeper|Fires last 2 s longer. Only one can be lit.|The Guest|Double Auka from elites. Ordinary enemies pay only every second death.|The Wick|Carry a radius 2 altar. Take 1 HP per second while lit, stopping at 1.
keeper|Bitininkė|swarm|One extra bee per distinct active damage-over-time type on the chosen target, up to three. Respect cap. Your own non-bee hits lose 15%.|The Queen|One bee with sixfold sting power replaces the colony. No extra bees.|The Tenant|Bees hatch at the nearest fire with +2 s life. Without a fire, lose 1 s.|The Smoker|Bee poison lasts twice as long. Stings lose half their direct damage.
rider|Karžygys|spear|Every 6 tiles walked primes a double stagger thrust. Standing still for 1 s clears momentum.|Lancer|Prime after 4 tiles. Lose one target per thrust.|Banner Thief|Primed thrusts push 4 tiles instead of doubling stagger.|The Fence|Impales pin for 1 s. Each holds only half damage.
seer|Žynys|omen|Every fifth primary cast repeats its mark or curse application on one neighbour. The next cast count is visible.|Bad News|Omens predicts two additional foes. Its own hit deals no damage.|Forethought|Delay the bonus hit by 2 s to double it. Dead targets waste it.|The Witness|Every fifth cast marks the highest-health enemy instead of the neighbour.
hunt|Medžiotoja|bow|Mark the nearest new foe every 3 s. Arrows against marked targets also bleed.|Long Watch|Arrows pass through one unmarked foe without hitting it. Interval +20%.|The Snare|Consuming a mark pins for 2 s. Lose its bonus damage.|The Pack|Marked kills mark two more foes once per cast. Marks last only 2 s.
smith|Kalvis|hammer|Heavy work adds 15 stagger to melee. On first armour break per cast gain a 10 HP shield for 2 s. No stacking.|Hammermaster|Aftershocks deal 80% instead of 60%. Primary melee hits lose 10%.|Ironclad|Shield doubles. Break Away cooldown rises 2 s.|Forgemaster|Armour breaks grant one extra shard if shards exist. Fragments travel half as far.
witch|Ragana|eye|First cursed enemy death per cast transfers its longest damage-over-time effect to a fresh target.|The Aunt|Transferred afflictions affect two targets at half duration.|The Guest|First curse on a foe also marks it. Curse duration halves.|The Widow|Hexes hit 50% harder against isolated targets and 15% softer in crowds.
farmer|Kaimietis|fork|Each empty active slot gives the pitchfork one extra side target, capped at three.|Field Hand|Empty slots instead add 1 tile of pitchfork reach each.|The Landlord|Triple pitchfork centre damage against pinned targets instead of double. No side hits.|Bad Harvest|Each empty active slot adds 10% bleed damage instead of another target.
""","id name starter passive a ae b be c ce")
for h in heroes:
    h['masteries']=[dict(id=h['id']+'_'+k,name=h.pop(k),effect=h.pop(k+'e')) for k in 'abc']
branches=['Song','Forge','River','Storm','Hive','Graves']
rows=read("""
First Breath|Your first wave in each fight reaches two tiles farther.
Near Harmony|Crossing tolerance increases by 0.05 s.
Second Row|Crossings mark one foe per pair.
Hold Still|Stagger from crossings lasts 0.2 s longer.
Wrong Choir|Natural impact skills also accept wave supports. Send a half-power answering pair every second impact cast. Impact hits lose 30%.
Long Note|Returning fronts travel 20% faster.
Flax Thread|Marks last 1 s longer.
Hard Refrain|First crossing per phrase adds 50 stagger.
The Empty Chair|The call starts at your previous answer. The answer stays with you. Crossings deal one extra hit, but the first pair starts at your feet.
Tempered|Melee adds 10 stagger.
Deep Dent|Stuns last 0.2 s longer on infantry.
Crooked Nail|Impales store 10 more physical power.
One Good Blow|Impact hits add 30 more stagger.
All Nails|Every impact has a built-in 60% aftershock. Lose 25% primary impact damage. Equipping Aftershock adds 20 percentage points instead of another repeat.
Burr|Shards fly 2 tiles farther.
Split Rivet|Breaking armour inflicts bleed.
Anvil|Gain 10% damage reduction while within 2 tiles of a stunned foe.
Penny Mint|Every melee cast’s first hit fires two 30% physical shards. Your melee wind-up increases by 0.35 s.
Reed Shoes|Ignore movement penalties from shallow water.
Canal|Puddles last 1 s longer.
Keel|Push 1 tile farther.
Low Bridge|Collisions add 25 stagger.
Everyone Aboard|One pushed body can carry a second body for the rest of its push. Both count as mass 3. Push distance halves.
Silt|Wet lasts 1 s longer after leaving water.
Ford|Wet enemies move 15% slower.
Oarlock|Break Away leaves a 2 s puddle at its origin.
Inland Sea|Every primary hit wets its target before damage. Move 12% slower outside wet ground.
Tin Ring|Shock lasts 1 s longer.
Two Prongs|Arcs may travel 2 tiles farther.
Tall Pine|First lightning hit each encounter gives one bonus charge with Overcharge.
Storm Cell|Charge lifetime increases by 2 s.
Bad Weather|Lightning hits on dry targets count as wet for Conduction. Dry arcs jump back once for 2 HP per cast, stopping at 1.
Cold Iron|Frozen enemies take 15% extra impact damage.
White Sky|Shock also slows infantry by 10%.
Copper Wire|Wet targets take 10% extra lightning damage.
The Wrong Rod|Your minion stings also count as projectile hits and accept projectile supports. Only two bees may live per skill, overriding all cap bonuses.
A Little Smoke|Bee pursuit speed increases 15%.
Pollen|Bee poison lasts 1 s longer.
Full Comb|Raise each colony cap by one.
Wax Seal|Bee sacrifice bursts pin for 1 s.
Every Man a Hive|Every third poisoned enemy death hatches two bees for 3 s with your swarm supports. Natural hatching loses one bee. Requires a swarm.
Smoker|Burn duration increases by 1 s.
Warm Wax|Your nearest fire attracts idle bees from 6 tiles away.
Drone|Sacrificing a bee refreshes the nearest fire by 0.5 s, capped at +2 s per fire.
Last Rites|Minions accept impact supports. Each lost bee slams for 60 physical and 45 stagger in radius 2. Stings lose half damage.
Clean Linen|Curses last 1 s longer.
Shroud|First curse on a fresh enemy inflicts a mark.
Old Names|The first cursed kill in a fight heals 5 HP.
Pallbearer|Cursed deaths wet the ground for 2 s.
Open Graves|Cursed deaths send a 50% spirit pulse once per cast. Curses can stack only twice. The pulse cannot spawn another pulse.
Undertow|Corpse pulses gain 1 tile of reach.
Short Wake|A kill within 2 tiles reduces Break Away cooldown by 0.2 s, once per cast.
Heavy Purse|Killing a marked elite grants 10 extra amber once per enemy.
The Parish Collects|Pay for Blood Price with your oldest living bee if available. If no bee is alive, pay double HP. Both cases grant the usual bonus.
""","name effect")
bridges=read("""
Hammer Song|A crossing adds 40 stagger to the nearest other foe.
Cold Quench|Hitting a wet enemy with a melee attack adds 50 stagger.
Ferry Wire|A wet collision shocks its victim for 3 s.
Amber Wings|One sting per cast adds one charge to a shocked target if Overcharge is in the build.
Wax Effigy|Every second sacrificed bee curses one nearby foe.
The Late Verse|The first cursed death each phrase marks the nearest enemy.
""","name effect")
nodes=[]
for i,b in enumerate(branches):
    for j in range(9):
        x=rows[i*9+j]
        x.update(id=str(i)+str(j),branch=b,kind='Root' if j==0 else 'Keystone' if j in [4,8] else 'Talent',parents=[] if j==0 else [str(i)+str(0 if j==5 else j-1)])
        nodes.append(x)
    x=bridges[i];x.update(id=str(i)+'9',branch=b,kind='Bridge',parents=[str(i)+'0',str((i+1)%6)+'0'])
    nodes.append(x)
assert len(nodes)==60
blessings=read("""
none|No patron|Walk into the forest without a bargain.
thunderer|Perkūnas|Every 50 direct primary hits call a 200% lightning bolt on the last victim’s location. Secondary hits never advance the count.
devil|Velnias|Open two locked sockets within the normal caps. Removing a support from either costs 5 maximum HP until death or victory. Preview and refuse below 25 maximum HP.
earth|Žemyna|Offering three morsels roots infantry near the first three successful crossing pairs each fight for 2 s. Eating the bread instead heals 30% once and forfeits the favour.
death|Giltinė|Once per run, lethal damage gives 30 s at 1 HP to kill a marked elite and recover 40%. Supply a reachable substitute or give the heal immediately.
""","id name effect")
# Build examples use road-end sockets. Order is presentational.
builds=read("""
The bailiff’s hailstorm|smith|2|hammer heavy fracture shards echo after;bow pierce mark|14 18 13|thunderer|First stun an armoured man. Breaking mail fires four shards with Forgemaster. Penny Mint adds two more on first contact. Echo repeats each once. The hammer’s delayed footprint catches his friends.|Unarmoured enemies pay no dividends. Let the bow handle runners.
A spoonful of thunder|smith|1|hammer rain bolt conduct charge release;jar widen;swarm chain|34 38 39|none|Make rain fall before the hammer lands. The same hit shocks, chains across the puddle and banks charge. Repeated casts burst on three. The first target can burst on cast two thanks to Tall Pine.|Dry leaps cost health. No neighbours means no jumps.
A very heavy lullaby|singer|1|song darna aidas;hammer after toll heavy;bow mark|08 14 09|earth|Leave a hammer blow in the earth. Move six tiles between call and answer. A crossing releases the stored blow under the soldier and roots his neighbours.|Miss the crossing and the next hammer overwrites the deposit.
Beekeeping in a thunderstorm|keeper|2|swarm bolt conduct charge release chain;jar widen;eye wake|38 28 29|thunderer|The Wrong Rod makes two bees into projectile carriers. A sting bounces twice. A separate set of arcs walks the wet pack. Each victim gains at most one charge per colony cast.|Two living bees, no third. The hive is very well insured. You are not.
Mass for the very small|priest|0|altar focus;swarm tithe wax after heavy fracture;eye plague|48 13 49|death|Last Rites turns a lost bee into a hammer. It can stun, break armour and leave an aftershock. The altar counts real victims only.|A shortage of bees interrupts the minute of silence.
The unpaid ferryman|boatman|1|sweep ram heavy fracture shards echo;jar widen;drum slow|24 13 19|earth|Drive two levies into a bank. Their borrowed mass makes the collision hurt. Fracture checks for stun as each sweep lands. Breaking mail throws splinters.|Half push range makes open fields an expensive mistake.
A choir of farm tools|farmer|0|fork darna aidas heavy;eye wake|04 18 09|none|Wrong Choir gives the fork an answering pair every second jab. Each jab also sheds shards. Leaving two active slots empty lengthens the tines.|Crowds are your orchestra. A lone archer is not.
The parish apiary|witch|0|eye plague wake;swarm wax heir;bow bleed blood|58 44 49|devil|Arrows spend bees. Hot wax bursts, poison spreads, and every third genuine poisoned death hatches two replacements. Enemies fund the next volley.|A boss with no attendants makes you pay in blood.
""","name hero choice links paths god demo risk")
for b in builds:
    b['choice']=int(b['choice'])
    b['slots']=[{'skill':s.split()[0],'links':s.split()[1:]} for s in b.pop('links').split(';')]
    ids=[]
    for n in b.pop('paths').split():
        def visit(t):
            for par in next(k['parents'] for k in nodes if k['id']==t):visit(par)
            if t not in ids:ids.append(t)
        visit(n)
    b['nodes']=ids
    assert len(ids)<=12,(b['name'],ids)
data=dict(version=1,skills=skills,supports=supports,families=families,heroes=heroes,branches=branches,nodes=nodes,blessings=blessings,builds=builds)
(base/'rules.json').write_text(json.dumps(data,ensure_ascii=False,indent=2))
