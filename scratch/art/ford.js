const game=document.getElementById('game'), g=game.getContext('2d');
const get=id=>document.getElementById(id);
let pose=2, lite=false, crowd=true, spell=true, heroheight=78;
const ux='#f2d69a', golden='#e5a450', teal='#99d7ce';
function pane(x,y,w,h,tone){g.fillStyle=tone;g.fillRect(x,y,w,h)}
function seg(col,weight,...p){g.strokeStyle=col;g.lineWidth=weight;g.beginPath();g.moveTo(p[0],p[1]);for(let i=2;i<p.length;i+=2)g.lineTo(p[i],p[i+1]);g.stroke()}
function rhombus(x,y,r,col,stroke=1){seg(col,stroke,x,y-r,x+r,y,x,y+r,x-r,y,x,y-r)}
function oval(x,y,r,s,shade,fill,weight=1){
 g.beginPath();g.ellipse(x,y,r,s,0,0,Math.PI*2);
 if(fill){g.fillStyle=shade;g.fill()}else{g.strokeStyle=shade;g.lineWidth=weight;g.stroke()}
}
function light(x,y,r,col){const halo=g.createRadialGradient(x,y,0,x,y,r);halo.addColorStop(0,col);halo.addColorStop(1,'#00000000');pane(x-r,y-r,2*r,2*r,halo)}
function wave(x,y,r,c,n,skew,step){
 g.save();g.globalAlpha=.78;g.setLineDash(step);oval(x,y,r,r*.72,c,false,1.7);g.setLineDash([]);
 g.globalAlpha=.27;oval(x,y,r-4,r*.72-3,c,false,1);
 for(let m=0;m<n;m++){
  let a=m*2*Math.PI/n+skew,xx=x+Math.cos(a)*r,yy=y+Math.sin(a)*r*.72;
  g.globalAlpha=.8;light(xx,yy,14,c+'5a');rhombus(xx,yy,m%2?4:8,c,1.6);if(m%2==0)rhombus(xx,yy,3,c,1.5)
 }
 g.restore()
}
const patrol=[
 [242,294,1],[259,331,0],[193,415,2],[298,459,0],[324,226,1],[360,313,0],[404,300,1],[362,396,0],[432,469,0],[401,530,1],[530,570,0],[485,232,0],[575,184,1],[615,213,0],[765,160,1],[812,195,0],[921,247,0],[958,218,2],[927,331,1],[1076,334,2],[983,409,0],[1049,444,1],[929,472,0],[856,482,1],[839,548,0],[765,586,2],[778,269,0],[565,433,1]];
function foot(x,y,r){oval(x,y,r+3,r*.28,'#0c0e1299',true);oval(x,y-1,r-3,r*.18,'#090e10ab',true)}
function fighter(x,y,k){
 let L=[10,573,1043][k],R=[568,1040,1650][k];
 let z=([.075,.079,.075][k]);
 g.save();g.translate(x,y);if(x<640)g.scale(-1,1);
 foot(0,0,21*z/.075);
 g.globalAlpha=.9;g.imageSmoothingEnabled=true;g.imageSmoothingQuality='high';
 g.drawImage(get('patrol'),L,1,R-L,923,-([287,813,1421][k]-L)*z,-912*z,(R-L)*z,923*z);g.restore()
}
function listener(ctx,x,y,h,m,small,frame=4){
 ctx.save();
 if(!small){
   let u=[0,448,1078][m],v=[448,1078,1672][m],axis=[229,724,1380][m],z=h/870;
   ctx.imageSmoothingEnabled=true;ctx.imageSmoothingQuality='high';
   ctx.filter='brightness(1.31) saturate(1.13)';
   ctx.shadowColor='#ffe4b2da';ctx.shadowBlur=1;ctx.shadowOffsetX=-1;ctx.shadowOffsetY=-1;
   ctx.drawImage(get('poses'),u,0,v-u,941,x-(axis-u)*z,y-906*z,(v-u)*z,941*z)
 }else{
   let z=Math.round(h/33);ctx.imageSmoothingEnabled=false;
   ctx.drawImage(get('strip'),frame*56,m*48,56,48,x-28*z,y-42*z,56*z,48*z)
 }
 ctx.restore()
}
function HUD(){
 const shade=g.createLinearGradient(0,0,0,115);
 shade.addColorStop(0,'#070d11f2');shade.addColorStop(1,'#070d1100');pane(0,0,1280,115,shade);
 let base=g.createLinearGradient(0,606,0,720);
 base.addColorStop(0,'#070d1100');base.addColorStop(1,'#070e12df');pane(0,606,1280,114,base);
 // woven health and amber meters
 pane(55,39,231,15,'#151616');g.lineWidth=1;g.strokeStyle='#b88b55';g.strokeRect(54.5,38.5,232,16);
 pane(57,41,178,11,'#8e2922');pane(57,41,178,3,'#d75c3f');pane(57,45,178,2,'#b0382a');
 pane(31,35,22,22,'#171514');rhombus(42,46,19,ux,2);rhombus(42,46,13,golden,2);rhombus(42,46,7,ux,2);pane(40,44,4,4,golden);
 seg('#694729',2,404,30,876,30);seg('#d89339',4,405,30,696,30);
 for(let x of [400,696,880]){rhombus(x,30,6,golden,1.8);pane(x-2,28,4,4,ux)}
 g.textAlign='center';g.fillStyle='#efe3c5';g.shadowColor='#080a09';g.shadowBlur=4;g.font='23px Book,serif';g.fillText('03:17',640,65);
 g.textAlign='right';g.font='bold 14px Label,sans-serif';g.letterSpacing='2px';g.fillStyle='#d5ccad';g.fillText('ŽEMAITIJA',1242,48);
 g.font='13px Label,sans-serif';g.textAlign='left';g.letterSpacing='1.5px';g.fillStyle=ux;g.fillText('VAIDILUTĖ    /    VII',62,77);
 g.letterSpacing='0px';g.shadowBlur=0;g.textAlign='center';
 for(let i=0;i<3;i++){
  let x=640+(i-1)*65,y=660,c=i==0?golden:i==1?teal:ux;
  pane(x-24,y-24,48,48,'#101618ed');g.strokeStyle=i===0?c:'#8e7554';g.lineWidth=1.5;g.strokeRect(x-24,y-24,48,48);
  if(i==0){for(let j of [-9,0,9])seg(c,2,x+j+2,y-13,x+j-1,y-6,x+j+3,y,x+j-1,y+6,x+j+2,y+12)}
  if(i==1){for(let j=0;j<4;j++)rhombus(x+(j-1)%2*8,y+(j-2)%2*8,6,c,2)}
  if(i==2){for(let j=0;j<4;j++){let a=j*.785398;let u=Math.sin(a)*14,v=Math.cos(a)*14;seg(c,2,x-u,y-v,x+u,y+v)}rhombus(x,y,10,c)}
  for(let n=-1;n<=1;n++){rhombus(x+n*10,y+30,3,n==1&&i==2?'#75694f':c,1.5)}
 }
}
function paint(){
 g.clearRect(0,0,1280,720);g.imageSmoothingEnabled=true;g.imageSmoothingQuality='high';g.drawImage(get('ford'),0,0,1280,720);
 let edge=g.createRadialGradient(640,374,265,640,374,729);edge.addColorStop(0,'#040b1100');edge.addColorStop(1,'#050d12a5');pane(0,0,1280,720,edge);
 if(spell){
 wave(528,370,221,'#f3ab53',16,.1,[7,4,2,4]);wave(686,355,126,'#8ad6cb',12,.09,[3,5]);
 // Narrow bands of borrowed fire at the two intersections
 for(const [x,y] of [[693,264],[726,441]]){
   light(x,y,33,'#f7b25855');glint(x,y,'#ffe5a0',9)
 }
 }
 if(crowd){
   g.save();g.setLineDash([12,5,3,5]);seg('#ef7254d8',1.8,1051,297,617,389);g.restore();
   seg('#f38560',2,1030,296,1022,303,1031,307);
   for(const p of patrol)fighter(...p)
 }
 const x=686,y=355;
 foot(x,y,25);oval(x,y,26,8,'#fce4b5de',false,1.5);
 const h=lite?66:heroheight;
 if(spell){light(x-4,y-h*.6,54,'#ffc47149');light(x-5,y-h*.57,26,'#fcc47440')}
 listener(g,x,y,h,pose,lite);
 if(spell){
  let k=x-h*.05,l=y-h*.8;light(k,l,10,'#ffc45786');glint(k,l,'#ffecae',3);
  for(let n of [1,2,3,4])pane(k-10-6*n,l+Math.sin(n*2)*6-n*4,2,2,n%2?ux:golden)
 }
 HUD()
}
function glint(x,y,c,s){seg(c,1.3,x-s*.6,y,x+s*.6,y);seg(c,1.5,x,y-s,x,y+s);rhombus(x,y,s*.45,c,1.2)}
function specimen(){
 let can=get('specimen'),ctx=can.getContext('2d');
 ctx.clearRect(0,0,1280,720);
 const positions=[245,640,1035];
 for(let i=0;i<3;i++){
  let x=positions[i];
  for(let y of [232,485]){ctx.strokeStyle='#94835d63';ctx.lineWidth=1;ctx.beginPath();ctx.moveTo(x-154,y+.5);ctx.lineTo(x+154,y+.5);ctx.stroke()}
  listener(ctx,x,231,66,i,true,frameNum);listener(ctx,x,485,132,i,true,frameNum);
 }
}

