// Prototype encounter selection. One state per encounter. No combat AI in this layer.
function createDirector(book,random=Math.random){
 const rules=book.encounters;
 const night=hour=>hour>=rules.nightStart||hour<rules.nightEnd;
 const pick=a=>a[Math.floor(random()*a.length)];
 const state={plague:random()<rules.plagueChance,visits:0};
 function next({hour,elapsed,army=0,underCommand=false,wraithActive=false,plagueActive=false,master=false}){
  if(army!==0&&army!==1)throw Error('Choose a military faction');
  const armies=army===0?[[0,0,1,2,3],[0,1,1,2,4],[0,0,2,5,6]]:[[3,3,1,1,2],[3,4,1,2,5],[3,3,1,2,6]];
  const unit=(side,role)=>({side,role});
  if(master)return [8,3,1,0].map(x=>unit(army,x));
  if(!underCommand&&!plagueActive&&state.plague&&state.visits<rules.plagueLimit&&elapsed>=rules.plagueEarliestSeconds){
   state.visits++;return [unit(3,pick([13,14]))]
  }
  const troops=pick(armies).map(x=>unit(army,x));
  if(!underCommand&&!plagueActive&&night(hour)&&random()<rules.nightShare){
   troops.pop();troops.push(unit(2,pick(wraithActive?[10,11,12]:[9,10,11,12])))
  }
  return troops
 }
 return {night,next}
}
if(typeof module!=='undefined')module.exports=createDirector;
