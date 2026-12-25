// The ids and resolver are shared with the systems planner. Display names follow Cast II.
function workshop(data,createRules){
 const R=createRules(data);
 const names={singer:'Vaidilutė',smith:'Herkus the Smith',boatman:'Ferryman Skirgaila',priest:'Krivis',keeper:'Beekeeper Birutė',rider:'Vingaudas the Guardian',seer:'Seer Rimgaila',hunt:'The Huntress Austėja',witch:'Ragana',farmer:'Butautas of the Village'};
 const rows=[
 ['song','Ribbon brooch','Two voices leave different seams. Ivory goes out, river-green answers. A red diamond closes where the voices meet.','aidas darna slow choir thunder','Across the river'],
 ['hammer','Smith’s hammer','A low fan of ochre dust, then a short crack in the earth. Only breaking mail throws bright metal.','heavy fracture shards echo after','Broken mail'],
 ['sweep','Ferry pole','The ferrule cuts a muddy crescent. A line of spray follows bodies pushed across the bank.','ram heavy fracture shards echo','Against the pilings'],
 ['altar','Offering bowl','A black stone circle, a bed of coals and a column of smoke. The red edge breathes with each tick.','widen coals mark slow blood','Banked embers'],
 ['swarm','Straw skep','Gold and charcoal pairs move on separate paths. The wing glint stops the instant a bee is spent.','hive tithe wax plague homing','The last comb'],
 ['spear','Leaf spear','One straight seam. The tassel lags behind the steel. Iron notches stay in pierced targets.','ram heavy fracture shards echo','Split the rank'],
 ['omen','Bone lots','Three pale slivers land over three heads. A black tally and a red stitch identify the chosen men.','mark plague wake haste coals','Black tally'],
 ['bow','Ash bow','The arrow travels on a thin shaft of flax light. A split always starts at the first body.','split volley homing bleed haste','Three flights'],
 ['eye','Thorn spindle','One red loop opens into an eye. On death its thread unravels towards two neighbours.','plague mark wake haste blood','Family resemblance'],
 ['fork','Two-tined fork','Twin iron points jab low. A straw-coloured V peels the two outer men away.','ram heavy skewer bleed haste','Clear the yard'],
 ['jar','Rain jar','A blue pot rises on a real arc. Clay falls outwards, then short bright rain rings stay on the ground.','bolt conduct charge release widen','Water to wire'],
 ['drum','Hide drum','A blunt double rim and four wooden lugs travel with each beat. Crossings leave a square of beaten hide.','after toll darna thunder widen','The buried answer']
 ];
 const order=rows.map(a=>a[0]);
 const field=Object.fromEntries(rows.map(([id,item,note,links,label],i)=>[id,{item,note,links:links.split(' '),label,i,owner:data.heroes.find(h=>h.starter===id)?.id||(['boatman','priest'][i-10])}]));
 const skin=(x)=>({hero:x.hero,choice:x.choice,god:x.god,nodes:x.nodes.slice(),slots:x.slots.map(({skill,links})=>({skill,links:links.slice()}))});
 function fresh(id,linked=false){
  return {hero:field[id].owner,choice:1,god:'none',nodes:[],slots:[{skill:id,links:linked?field[id].links.slice():[]}]}
 }
 const special=[
 ['Copper in the rain','hammer','rain bolt conduct charge release'],
 ['Winter ford','sweep','rain frost heavy ram after'],
 ['Pinned at the hedge','bow','return volley frost haste mark','jar'],
 ['The circling hunt','bow','orbit volley skewer bleed haste'],
 ['Iron rain','bow','pierce bolt conduct charge release','jar'],
 ['Two borrowed names','omen','rain coals plague wake mark'],
 ['The beekeeper’s debt','swarm','heir tithe wax plague hive','eye'],
 ['Held breath','song','silence aidas confuse darna choir'],
 ['What the river kept','hammer','after toll heavy fracture shards','song'],
 ['Three pots','jar','split volley widen coals slow'],
 ['Hot iron','hammer','rain coals focus crit blood'],
 ['The ringing tine','fork','aidas darna confuse heavy after',null,['00','01','02','03','04']],
 ['First frost','spear','frost ram after heavy fracture','jar']
 ];
 const examples=[...special.map(([name,id,links,second,nodes])=>{let b=fresh(id);b.slots[0].links=links.split(' ');if(second)b.slots.push({skill:second,links:[]});b.nodes=nodes||[];return {name,...b}}),...data.builds];
 // Independent one-gesture demonstrations. Each resolves all its own conditions.
 const takes={
 split:'bow',pierce:'bow',chain:'bow',orbit:'bow',homing:'bow',volley:'bow',return:'bow',
 after:'hammer',heavy:'hammer',fracture:'hammer heavy',shards:'hammer heavy fracture',echo:'hammer heavy fracture shards',ram:'sweep',skewer:'spear',
 rain:'hammer',bolt:'hammer',conduct:'hammer rain bolt',charge:'hammer bolt',release:'hammer rain bolt conduct charge',frost:'hammer rain',thunder:'song',
 aidas:'song',darna:'song',slow:'drum',confuse:'song',choir:'song',silence:'song',toll:'drum after',
 widen:'altar',focus:'hammer',hive:'swarm',wax:'swarm',tithe:'swarm',heir:'swarm +eye',coals:'altar',
 blood:'eye',bleed:'fork',plague:'eye',wake:'eye',mark:'omen',crit:'bow',haste:'fork'
 };
 function sample(id){
  const [skill,...args]=takes[id].split(' '),b=fresh(skill);
  for(const key of args)if(key[0]==='+')b.slots.push({skill:key.slice(1),links:[]});else b.slots[0].links.push(key);
  b.slots[0].links.push(id);return b
 }
 // Build a live set incrementally. A choice can enable a dependent link on the next pass.
 // Keep other skills' live shared prerequisites intact when replacing the selected links.
 function roll(build,index,random=Math.random){
  const b=skin(build),previous=R.check(build).sets,slot=b.slots[index];
  const keep=sets=>sets.every((s,i)=>i===index||[...previous[i].active].every(id=>s.active.has(id)));
  const ids=data.supports.map(l=>l.id);
  let best=null,quality=-1;
  for(let n=0;n<40;n++){
   slot.links=[];
   for(let j=ids.length-1;j>0;j--){
    const r=Math.floor(random()*(j+1));[ids[j],ids[r]]=[ids[r],ids[j]]
   }
   let advanced=true;
   while(advanced&&slot.links.length<5){
    advanced=false;
    for(let id of ids){
     if(R.block(b,index,id))continue;
     slot.links.push(id);
     if(R.check(b).sets[index].active.size<slot.links.length){slot.links.pop();continue}
     advanced=true;if(slot.links.length===5)break
    }
   }
   const state=R.check(b);
   if(!keep(state.sets)||slot.links.length===0)continue;
   const changed=slot.links.some(id=>!previous[index].links.includes(id));
   const value=slot.links.length*2+Number(changed);
   if(value>quality){quality=value;best=slot.links.slice()}
   if(quality===11)break
  }
  return best
 }
 return {names,order,field,R,examples,fresh,skin,sample,roll}
}
if(typeof module!=='undefined')module.exports=workshop;
