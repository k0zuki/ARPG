// Gameplay-scale art. Each swatch is painted on the logical pixel grid.
const fs=require('fs'),{PNG}=require('pngjs'),data=require('./rules.json');
const {round,cos,sin,abs,min,max,PI,hypot}=Math;
const jet='16141b',ink='281e1f',plum='462134',pitch='431e1b',red='9d3024',cord='e26039',honey='deb052',gold='f5d485',flax='efe0b3',pale='fff9df',dull='bf9363',bronze='a66630',bark='613723',oak='9d5a31',leather='81412b',hide='ca8950',fog='8c8783',steel='a5b3b3',ice='d9e8d9',metal='57616c',slate='374452',pine='365445',jade='69aaa1';
const items=['song','hammer','sweep','altar','swarm','spear','omen','bow','eye','fork','jar','drum'];
const anchors=[[15,16],[9,24],[12,20],[16,23],[16,22],[10,22],[16,23],[14,15],[15,17],[10,23],[15,17],[16,17]];
const dirs=[0,-45,-45,0,0,-45,0,-45,-45,-45,0,0];
const meta={weapons:{},actors:{},supports:{}};
let pix,W;
function reset(w){W=w;pix=Array(W*W).fill(null)}
function p(x,y,c){x=round(x);y=round(y);if(x>=0&&y>=0&&x<W&&y<W)pix[y*W+x]=c}
function b(x,y,w,h,c){for(let j=0;j<h;j++)for(let i=0;i<w;i++)p(x+i,y+j,c)}
function l(x,y,u,v,c,r=1){let n=max(1,abs(x-u),abs(y-v));for(let i=0;i<=n;i++)b(x+i*(u-x)/n,y+i*(v-y)/n,r,r,c)}
function poly(coords,c,r){for(let i=2;i<coords.length;i+=2)l(...coords.slice(i-2,i+2),c,r)}
function o(x,y,w,h,c){for(let i=-w;i<=w;i++)for(let j=-h;j<=h;j++)if(i*i*h*h+j*j*w*w<=w*w*h*h)p(x+i,y+j,c)}
function arc(x,y,w,h,c,s=0,e=2*PI){for(let a=s;a<e;a+=.029)p(x+cos(a)*w,y+sin(a)*h,c)}
function stamp(page,xo,yo){
 for(let y=0;y<W;y++)for(let x=0;x<W;x++){
  let n=x+y*W,clr=pix[n]||([n+W,n-W,n+1,n-1].some(j=>pix[j])?'161219':null);
  if(!clr)continue;let i=((y+yo)*page.width+xo+x)*4;
  for(let k=0;k<3;k++)page.data[i+k]=parseInt(clr.slice(k*2,k*2+2),16);page.data[i+3]=255
 }
}
function shaft(end){for(let i=-1;i<3;i++)l(3,28+i,end,31-end+i,[hide,dull,oak,bark][i+1]);for(let i=0;i<4;i++)l(4+i,25-i,7+i,28-i,i%2?leather:pitch)}
let weapons=new PNG({width:128,height:96});
for(let [n,id] of items.entries()){
 reset(32);
 if(id==='song'){
  for(let i=0;i<4;i++)arc(18,13,10-i,10-i,[bronze,gold,honey,bark][i],-1.10,4.24);
  for(let x of [14,22]){o(x,5,3,3,bronze);arc(x,5,2,2,gold);p(x,5,flax)}
  l(6,19,28,10,bronze);l(6,18,28,9,flax);
  for(let i=0;i<7;i++){let x=i+6;poly([x+4,16,x+2,22,x-3,26,x-4,28],[red,cord,red,pitch,red,cord,red][i]);p(x-1,24,i%2?flax:red)}
 }
 if(['hammer','sweep','spear','fork'].includes(id))shaft({hammer:20,sweep:28,spear:19,fork:18}[id]);
 if(id==='hammer'){
  for(let i=0;i<8;i++){let u=19-i; l(u,2+i,29-i,12+i,[steel,ice,steel,metal,metal,slate,metal,slate][i]);l(u,3+i,29-i,13+i,[metal,steel,metal,metal,slate,slate,slate,ink][i])}
  poly([13,8,11,3,18,3],metal,2);l(12,3,17,3,steel);l(23,18,29,12,bronze);l(24,18,29,13,red);p(26,15,cord);p(24,14,honey);p(17,9,steel)
 }
 if(id==='sweep'){
  for(let i=0;i<6;i++)l(15+i,13-i,19+i,17-i,[bronze,flax,oak,dull,metal,steel][i]);
  arc(17,21,3,6,oak);arc(18,21,3,6,honey);
  poly([20,13,25,17,28,21],red,2);l(22,14,26,16,cord)
 }
 if(id==='altar'){
  b(8,24,16,3,bronze);l(8,24,22,24,flax);
  for(let j=0;j<9;j++){let w=13-round(j*.75);b(16-w,15+j,2*w,1,[gold,bronze,bark,oak,dull,bronze,bark,bronze,bark][j])}
  for(let x=7;x<25;x+=5)poly([x-1,20,x+1,17,x+3,20],pitch);
  for(let x=6;x<27;x+=2){let y=11+round(sin(x*8));b(x,y,3,3,red);b(x,y+1,2,1,cord);p(x+1,y,honey)}
  poly([13,12,10,10,11,7,17,6,18,4,16,2],steel);poly([15,10,20,8,22,5],fog)
 }
 if(id==='swarm'){
  arc(16,6,3,3,hide);
  for(let j=0;j<21;j++){let w=min(12,5+round(Math.sqrt(j*4)*1.13));b(16-w,7+j,2*w,1,[bark,bronze,honey,hide][j%4]);b(16-w+3,7+j,5,1,[leather,honey,gold,honey][j%4]);for(let x=9;x<27&&x<16+w;x+=5)p(x+(j%4>1?1:0),7+j,oak)}
  o(16,24,4,3,ink);arc(16,24,5,4,honey,PI,6.3);
  for(let [x,y] of [[5,10],[24,3],[27,16]]){b(x,y,4,2,jet);b(x+1,y,1,2,honey);b(x,y-2,2,2,ice)}
 }
 if(id==='spear'){
  for(let j=0;j<12;j++){let h=round(4*sin(j*PI/12));l(29-j-h,2+j,29-j,2+j,steel);l(29-j,2+j,29-j+h,2+j,metal);p(29-j,2+j,ice);p(29-j-h,2+j,flax)}
  l(15,13,19,17,slate,2);l(15,13,19,17,steel);poly([18,16,24,19,27,24],red,2);l(19,16,26,18,cord);
 }
 if(id==='omen'){
  for(let i of [-1,1,0]){
   let x=16+i*10,y=i===0?3:i<0?8:6;
   for(let j=-2;j<3;j++)l(x+j,y,16+j+i*2,27,[dull,pale,flax,flax,dull][j+2]);
   b(x-1,y+3,2,2,red);l(x-1-i,y+8,x+1-i,y+7,bark);l(x-1-i,y+10,x+1-i,y+9,bark)
  }
  for(let j=21;j<25;j++)l(10,j+1,21,j,j%2?slate:fog)
 }
 if(id==='bow'){
  l(4,3,28,27,dull);
  for(let j=0;j<3;j++)poly([4+j,3,4+j,8,7+j,13,17+j,23,23+j,26,28+j,27],[bark,hide,honey][j]);
  l(10,15,16,21,pine,3);l(4,27,26,5,flax);poly([21,5,28,3,26,10,24,6,21,5],steel);l(24,6,28,3,pale);
  l(3,25,8,22,red,2);l(5,28,9,24,flax,2)
 }
 if(id==='fork'){
  poly([16,15,17,11,25,3],metal,2);poly([16,15,17,11,25,3],ice);
  poly([17,16,21,15,29,7],metal,2);poly([17,16,21,15,29,7],steel);l(15,15,18,18,slate);l(13,16,16,19,dull)
 }
 if(id==='eye'){
  shaft(27);
  for(let i=0;i<14;i++){let m=round(5*sin(i/13*PI));l(9+i-m,22-i-m,9+i+m,22-i+m,[red,cord,pitch,red][i%4],2)}
  poly([19,7,25,10,22,21,27,24,25,28],red);o(16,15,5,3,ink);o(16,15,3,3,honey);b(15,13,2,5,ink);p(14,14,pale);l(12,10,10,6,metal);
 }
 if(id==='jar'){
  o(16,18,11,11,slate);o(14,18,9,9,metal);o(12,15,5,5,'70848b');
  for(let x=6;x<27;x++){p(x,17+sin(x),steel);p(x,19+sin(x),slate)}
  b(10,5,12,5,dull);b(11,3,10,2,oak);l(8,6,24,6,flax);
  for(let x of [8,14,19,23]){l(16+(x-16)*.65,8,x+Math.sign(x-16),20,honey);l(x+Math.sign(x-16),20,x,26,dull)}
  b(7,8,17,2,slate);l(8,8,21,8,jade);poly([9,8,4,9,3,14,9,11],slate)
 }
 if(id==='drum'){
  o(17,17,12,11,oak);o(15,14,12,11,dull);o(15,14,11,10,flax);arc(15,14,10,9,honey);
  for(let i=0;i<13;i++){let a=i*PI/6.5;l(15+12*cos(a),14+11*sin(a),17+12*cos(a),17+11*sin(a),bronze)}
  poly([15,10,19,14,15,18,11,14,15,10],red);l(4,28,25,5,oak,2);l(4,28,25,5,hide);o(25,6,3,3,bark);arc(25,6,2,2,red)
 }
 const x=n%4*32,y=Math.floor(n/4)*32;stamp(weapons,x,y);meta.weapons[id]={rect:[x,y,32,32],grip:anchors[n],angle:dirs[n]}
}
const save=(name,img)=>fs.writeFileSync('Arms/art/'+name+'.png',PNG.sync.write(img));save('weapons',weapons);

const actors=new PNG({width:200,height:400});
const coat=[
 ['124337','2c7059',flax],['4c281e','915132','c98c5b'],['24383e','486063',red],['332929','64503e',flax],
 ['60361e','b97427',honey],['243046','3e526a',steel],['242334','4b4857',ashColor()],['26322a','495034','8c955e'],['321c28','58283b','99505c'],['755037','ad845e',flax]
];function ashColor(){return 'a49479'}
for(let i=0;i<10;i++){
 const id=data.heroes.find(h=>h.starter===items[i]).id;
 const [lo,mid,hi]=coat[i],wear=[0,3,4,6,8].includes(i),hand=[];
 for(let frame=0;frame<5;frame++){
  reset(40);
  const x=[20,18,22,21,20][frame],y=9+[0,1,1,2,-1][frame]+(i===4?2:0)-(i===5?1:0);
  const [hx,hy]=[[28,23],[24,14],[32,20],[29,24],[28,22]][frame];
  hand.push([hx,hy]);
  for(let f of [-1,1]){
   const foot=20+f*(frame===2?6:5);
   l(foot,33,x+f*2,y+14,ink,3);l(foot,31,x+f*2,y+14,lo,2);
   b(foot-1,33,5,3,bark);b(foot+1,33,3,1,hide);l(foot-1,35,foot+4,35,ink)
  }
  if([2,5,6,7,8,9].includes(i)){
   let h=i===2?red:mid;
   for(let j=0;j<20;j++){let sx=x-6-round(j*.32);b(sx,y+5+j,8,1,j===19?hi:lo);p(sx+1,y+5+j,h);p(sx+4,y+5+j,h)}
  }
  if(i===4){
   o(x-7,y+11,7,10,bronze);for(let z=4;z<20;z+=3){l(x-12,y+z,x-6,y+z,gold);l(x-12,y+z+1,x-5,y+z+1,bark)}
  }
  for(let yy=y+6;yy<=(wear?32:29);yy++){
   let j=yy-y,k=round(j<10?6:j<14?5:5+.26*(j-13));
   b(x-k,yy,k*2+1,1,lo);
   b(x-k+2,yy,k+1,1,mid);b(x+3,yy,max(1,k-4),1,mid);
   if(wear||i===5){p(x+1,yy,i===4?red:hi);p(x+2,yy,i===3?red:lo)}
   if(yy===(wear?31:28))for(let v=1;v<k*2;v++)p(x-k+v,yy,v%3?hi:lo)
  }
  b(x-5,y+12,12,2,[0,3,4,8].includes(i)?red:ink);b(x+1,y+12,2,2,honey);
  for(let j=0;j<4;j++)l(x-6,y+6+j,x+5,y+8+j,[lo,hi,mid,lo][j]);
  const hair=[honey,ink,bark,steel,steel,slate,fog,oak,'2b1d28',bark][i];
  o(x,y+3,5,5,hair);b(x,y+1,5,6,hide);b(x+2,y+2,3,4,'ecad77');b(x+1,y+2,4,1,ink);b(x+5,y+3,2,2,hide);p(x+3,y+3,jet);p(x+4,y+5,pitch);
  if(i===1){b(x-3,y-1,8,2,ink);b(x-3,y+1,3,1,oak);b(x,y+5,2,2,bark);b(x+1,y+6,3,1,leather)}
  if(i===2){arc(x,y+3,6,6,red);arc(x,y+3,5,6,cord,PI,5.8);b(x-4,y,8,2,red);o(x+3,y+6,4,2,ink);b(x+2,y+6,5,1,ashColor())}
  if(i===3){for(let j=0;j<10;j++){let k=5-(j>>1);b(x+2-k,y+4+j,2*k,1,j%2?steel:fog);l(x+1,y+4,x-2,y+12,ice);p(x+2,y+4+j,flax)}
    l(x-3,y+1,x+6,y+3,pale,2);b(x+3,y+3,2,1,ink)}
  if([4,6].includes(i)){b(x-4,y-1,9,3,i===4?flax:steel);l(x-4,y+1,x-6,y+7,ice,2);p(x-1,y+5,honey)}
  if(i===5){o(x,y,5,4,metal);o(x+1,y,4,3,steel);b(x-5,y+1,12,1,slate);l(x,y-4,x,y+3,ice);poly([x,y-4,x-7,y-6,x-12,y-2,x-13,y+1],red,3);l(x-7,y-6,x-1,y-4,cord)}
  if(i===7){o(x,y-1,5,3,oak);b(x-5,y,11,2,bronze);b(x-5,y+2,11,1,bark);for(let k=0;k<3;k++)l(x-8-k,y+7,x-11-k,y+1+k,honey)}
  if(i===8)for(let k=0;k<6;k++){for(let a=1;a<15;a++)p(x-a,y+k+sin(a*.5+k)*2+a*.45,k%2?plum:'69424b')}
  if(i===0){b(x-4,y,6,3,gold);for(let z=0;z<12;z++){b(x-4+sin(z),y+z,2,1,honey);b(x-8-z*.34,y+10+sin(z/2),1,2,red)}}
  if(i===5||i===2){
   o(x-5,y+13,7,8,ink);o(x-5,y+13,6,7,i===5?'405776':bark);arc(x-5,y+13,6,7,i===5?dull:metal);o(x-5,y+13,2,2,metal);p(x-6,y+12,ice)
  }
  l(x+3,y+8,hx-2,hy,lo,3);l(x+4,y+8,hx,hy,i===1?hide:hi,2);b(hx-1,hy-1,3,3,hide);p(hx+1,hy-1,flax);
  if(i===6){for(let v=0;v<3;v++)l(hx+2*v-2,hy-5-v,hx+2*v,hy-7-v,flax)}
  stamp(actors,frame*40,i*40)
 }
 meta.actors[id]={row:i,size:40,pivot:[20,36],hand}
}
save('actors',actors);
// One carved mark per link. The outer line carries family colour, the cut carries function.
const seals=new PNG({width:168,height:144});
const shapes=[
'4,19 11,12 18,5/11,12 18,17/14,5 18,5 18,9/14,17 18,17 18,13',
'3,12 21,12/17,8 21,12 17,16/8,5 8,19/12,7 12,17',
'3,17 8,5 14,17 20,5/16,5 20,5 20,10',
'6,6 12,3 19,7 20,14 14,20 7,19 3,12 6,8/4,13 6,8 10,10/10,12 14,12',
'3,16 7,16 10,14 13,6 20,6/16,3 20,6 16,10/10,18 13,15 16,18 13,21 10,18',
'5,19 5,7/3,10 5,7 7,10/12,19 12,3/9,6 12,3 15,6/19,19 19,7/17,10 19,7 21,10',
'4,7 17,7 20,11 17,16 4,16/9,11 4,16 9,20',
'3,13 8,9 12,13 16,9 21,13/3,18 8,14 12,18 16,14 21,18/12,3 12,9',
'5,5 18,5 15,11 8,11 5,5/12,11 12,20/8,16 12,20 16,16',
'5,5 12,3 19,5 18,15 12,21 5,15 5,5/14,4 10,10 14,12 10,19',
'4,6 9,7 8,12 4,6/13,11 17,3 20,9 13,11/11,15 18,18 9,20 11,15',
'3,5 10,12 3,19/9,5 16,12 9,19/15,5 21,12 15,19',
'3,8 12,8 12,4 20,12 12,20 12,16 3,16/3,12 15,12',
'5,6 5,15 12,19 19,15 19,6/12,3 12,21/9,7 12,3 15,7',
'12,3 19,14 16,19 8,19 5,14 12,3/9,13 10,16 13,16',
'14,3 5,13 11,13 9,21 19,10 12,10 14,3',
'3,7 7,7 5,12 13,12 11,17 19,17/4,4 4,9/18,14 18,20',
'5,8 5,16 18,16 18,8/8,12 8,6/12,12 12,3/15,12 15,6',
'12,2 14,9 20,5 16,12 22,14 14,15 12,21 9,15 2,17 7,12 3,6 10,9 12,2',
'12,2 12,22/4,7 20,17/4,17 20,7/9,5 12,8 15,5/9,19 12,16 15,19',
'3,9 7,4 17,4 21,9 4,9/12,9 8,15 13,15 11,21 17,13 13,13',
'3,9 12,16 21,9/6,5 12,10 18,5/8,20 12,16 16,20',
'3,11 9,5 16,12 9,19 3,11/8,11 15,5 21,12 15,19 8,11',
'4,6 20,6 12,12 20,18 4,18 12,12 4,6',
'3,4 9,12 4,19/20,4 15,10 19,19/7,6 17,17/6,16 18,6',
'4,18 5,9 8,6 11,9 12,18/11,12 14,4 17,7 20,18/8,10 8,12/15,9 15,11',
'5,9 12,4 18,9 19,16 12,20 5,16 5,9/4,20 20,4',
'3,15 7,12 8,6 12,4 16,6 17,12 21,15 3,15/10,18 14,18/12,2 12,4',
'3,9 3,3 9,3/3,3 10,10/20,9 20,3 14,3/20,3 14,9/3,14 3,20 9,20/3,20 9,14/20,14 20,20 14,20/20,20 14,14',
'4,4 10,10 4,10/10,4 10,10/20,20 14,14 14,20/14,14 20,14/4,20 9,15/20,4 15,9',
'7,4 12,7 12,13 7,16 3,13 3,7 7,4/12,7 17,4 21,7 21,13 17,16 12,13/7,16 12,21 17,16',
'4,19 7,6 11,12 15,3 20,15 16,20 4,19/10,19 13,14 15,19',
'4,6 12,15 20,6/5,17 12,20 19,17/12,3 12,10',
'4,18 9,10 12,13 18,5/12,5 18,5 19,11/5,5 5,9/3,7 7,7',
'3,15 7,9 10,14 14,5 20,13 19,19 5,19 3,15/12,17 15,12 16,17',
'12,3 19,12 18,17 12,21 6,17 5,12 12,3/8,12 16,12/12,8 12,16',
'4,4 4,20 8,15 8,19 13,12 13,16 19,6 4,4',
'5,8 12,4 19,8 18,15 12,20 6,15 5,8/9,13 12,9 15,13 12,16 9,13',
'4,16 8,19 16,19 20,16/7,13 11,10 10,5 16,8 14,14/4,8 6,10/18,12 20,10',
'3,13 8,7 14,16 20,9/3,9 7,16 15,7 20,13',
'4,17 12,11 20,17 12,20 4,17/6,10 4,6/12,8 13,3/16,10 20,5',
'3,7 11,7 16,12 11,17 3,17/9,3 14,3 21,12 14,21 9,21'
];
data.supports.forEach((v,i)=>{
 reset(24);let family=data.families.indexOf(v.family),highlight=[ice,'f6ad70','8bd5ef','84d0c0',gold,'eb8475'][family];
 for(const path of shapes[i].split('/')){
  const coords=path.split(/[ ,]/).map(Number);
  poly(coords,highlight);p(coords[0],coords[1],flax);
 }
 const x=i%7*24,y=~~(i/7)*24;stamp(seals,x,y);meta.supports[v.id]={rect:[x,y,24,24],family:v.family}
});
save('seals',seals);fs.writeFileSync('Arms/atlas.json',JSON.stringify(meta,null,1))

