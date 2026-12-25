// Movement, weather and ambient events use independent clocks and random streams.
// The preview runner can supply a known seed for reproducible takes.
const ambience=randgen(window.forestSeed??(window.testing?3721:(Math.random()*4294967296)>>>0));
const range=(lo,hi)=>lo+(hi-lo)*ambience();
let flock=[],flyAt=range(3,10),watcher=null,watchAt=range(22,51),survey=false,contact=null;
const rimRows=Array.from({length:H},()=>[]);
for(const r of rims)rimRows[floor(r[1])].push(r);
function contactAt(x,y,wide=false){
 contact={x,y,when:local,wide}
}
function toggleSurvey(){
 survey=!survey;q('bounds').setAttribute('aria-pressed',String(survey));
 if(view!=='ground')toggleView(view);
 if(survey)inform('Amber · solid ground features     Blue · deep water',3);
 else until=0;
 draw()
}
function drawRims(){
 const hot=contact?clamp((contact.when+.78-local)*2.65):0;
 if(!hot&&!survey)return;
 const at=contact||{x:0,y:0};
 g.save();g.lineCap='round';g.lineJoin='round';
 for(let j=max(0,floor(cy/T)-1);j<=min(H-1,floor((cy+360)/T)+1);j++){
 for(const [x,y,a,b,k] of rimRows[j]){
  if(x*T<cx-T||x*T>cx+640+T)continue;
  const d=hot?hypot(.5*(a+x)-at.x,.5*(y+b)-at.y):100;
  const v=clamp(1-d/(at.wide?4:2.55))*hot;
  const strength=max(survey?.71:0,v);
  if(!strength)continue;
  const x0=x*T-cx,y0=y*T-cy,x1=a*T-cx,y1=b*T-cy;
  g.globalAlpha=strength*.7;line(x0,y0,x1,y1,'#0c100e',2.7);
  g.globalAlpha=strength;line(x0,y0,x1,y1,k===2?'#9ae0ec':'#f1cb85',1.05)
 }}
 g.restore()
}
// Every route is a separate flight. World coordinates keep birds from sticking to the camera.
function fly(){
 const dir=ambience()<.5?1:-1,z=ambience(),n=z<.46?1:z<.74?2:z<.92?3:4+floor(ambience()*3);
 const speed=range(54,99),lane=range(50,227),slope=range(-.16,.11);
 let lag=0;
 for(let i=0;i<n;i++){
  flock.push({start:local+lag,x:cx+(dir>0?-28:668),y:cy+lane+range(-24,24),dir,speed:speed+range(-6,6),slope,
    wave:range(4,23),phase:range(0,7),span:range(.7,1.22),beat:range(.82,1.32)});
  lag+=range(.20,.72)
 }
 flyAt=local+range(14,39)+(night>.78?range(8,24):0)
}
function drawFlight(t){
 for(const f of flock){
  const age=t-f.start;
  if(age<0)continue;
  const a=f.x+age*f.speed*f.dir-cx,b=f.y+age*f.speed*f.slope+sin(age*.72+f.phase)*f.wave-cy;
  if(a< -20||a>660||b< -100||b>369)continue;
  g.save();g.globalAlpha=.31;ellipse(a-15,b+79,5*f.span,1.65,'#030d0e');
  g.globalAlpha=.95;g.translate(round(a),round(b));g.scale(f.dir,1);
  const glide=sin(age*2.25+f.phase)>.73;
  raven(0,0,glide?0:age*f.beat,glide?0:f.phase,f.span);
  g.restore()
 }
}
// Look for a visible tree beyond the outside edge, never in a navigable island.
function beyond(x,y){
 return x>0&&x<W-1&&y>0&&y<H-1&&!border[key(round(x),round(y))]&&cell(x,y)===1
}
function watch(preview=false){
 let candidates=[];
 for(let j=max(1,floor(cy/16)+5);j<min(H-1,floor(cy/16)+19);j++)
 for(let i=max(1,floor(cx/16)+2);i<min(W-1,floor(cx/16)+38);i++){
  if(!beyond(i,j)||!beyond(i,j-1)||!beyond(i+.46,j)||!beyond(i-.46,j))continue;
  if(!beyond(i,j-1.6)||hypot(i-me.x,j-me.y)<5)continue;
  let xx=i*T-cx,yy=j*T-cy;
  if(xx>521&&yy<108)continue;
  if(![[-3,0],[3,0],[0,-3],[0,3]].some(([x,y])=>!solid(cell(i+x,j+y))))continue;
  candidates.push([i,j])
 }
 if(candidates.length){
  const [x,y]=preview?[6,66]:candidates[floor(ambience()*candidates.length)];
  watcher={x,y,start:local+(preview?.65:0),duration:preview?5.8:range(2.9,5.3),tall:preview||ambience()<.52,blink:range(.9,2.1)};
  watchAt=local+range(42,91)
 }else watchAt=local+range(3,8)
}
function ambientTick(){
 if(local>=flyAt)fly();
 if(flock.length&&local>flock[0].start+15)flock=flock.filter(f=>local<f.start+15);
 if(watcher&&(local>watcher.start+watcher.duration||hypot(me.x-watcher.x,me.y-watcher.y)<3.2))watcher=null;
 if(local>=watchAt)watch()
}
function drawWatcher(t){
 if(!watcher)return;
 const {x,y,start,duration,tall,blink}=watcher,age=t-start;
 const fade=clamp(min(age*1.65,(duration-age)*1.45))*clamp((hypot(me.x-x,me.y-y)-3.2)/2.3);
 if(!fade)return;
 let X=x*T-cx,Y=y*T-cy;
 if(X<5||Y<20||X>634||Y>375)return;
 g.save();g.translate(X,Y);
 const top=tall?-22:-11,shade='#05090a';
 if(tall){
  haze(0,-12,16,24,'#758783',fade*.18);
  g.globalAlpha=.85*fade;
  // A glimpse of shoulder, a bowed head. The hem disappears into the brush.
  ellipse(0,-22,3.8,5,shade);
  g.fillStyle=shade;g.beginPath();g.moveTo(-2,-20);g.lineTo(-5,-17);g.lineTo(-7,-3);g.lineTo(-3,-8);
  g.lineTo(-4,0);g.lineTo(1,-5);g.lineTo(5,-2);g.lineTo(4,-11);g.lineTo(7,-7);
  g.lineTo(5,-17);g.lineTo(3,-19);g.closePath();g.fill()
 }else haze(0,-10,10,8,'#020805',.86*fade);
 if(abs(age-blink)>.10&&age>0.38&&duration-age>.43){
  for(const s of [-1,1]){
   haze(s*2,top,4,3,'#b3b58a',.26*fade,'lighter');
   g.globalAlpha=.88*fade;block(s*2,top,1+(s===-1),1,'#eadeaa')
  }
 }
 g.restore()
}
function visitEdge(){
 paused=false;go(2);me.x=12;me.y=71;sky=19.55;wetness=0;mode=1;light=0;thunderAt=0;
 contact=null;survey=false;q('bounds').setAttribute('aria-pressed','false');
 jumpCamera();atmosphere();watch(true);updateUI();draw()
}
