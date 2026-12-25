// Silhouette study. Original 40 px cells with a shared floor at (20,36).
const fs=require('fs'),{PNG}=require('pngjs'),data=require('./roster.json');
const atlas=new PNG({width:360,height:160}),legend=[];
const dark='17151a',black='111317',iron='747576',steel='b5bbc0',lit='e6dfc3',mail='49464a',straw='dfb15d',wood='965c32',oak='61361e',ash='b39971',red='963824',rust='b25632',bone='d0c29f',dim='816852',skin='bf7648',shine='f0b37b',smoke='393944',peat='473428',blue='548183',cool='9dbab4';
for(let row=0;row<4;row++)for(const [col,role] of data.factions[row].order.entries()){
 const tile=Array(1600).fill(null),liv=row===0,pale=liv?'af6b45':bone,high=liv?'e39d69':lit,low=liv?'61352b':'726357';
 let base=0;
 function p(x,y,h){x=Math.round(x)+20;y=36-Math.round(y+base);if(h&&x>=0&&y>=0&&x<40&&y<40)tile[y*40+x]=h}
 function b(x,y,w,h,c){for(let j=0;j<h;j++)for(let i=0;i<w;i++)p(x+i,j+y,c)}
 function l(x,y,u,v,c){let n=Math.max(Math.abs(x-u),Math.abs(y-v),1);for(let i=0;i<=n;i++)p(x+(u-x)*i/n,y+(v-y)*i/n,c)}
 function o(x,y,a,d,h){for(let j=-d;j<=d;j++)for(let i=-a;i<=a;i++)if(i*i*d*d+j*j*a*a<=a*a*d*d)p(x+i,y+j,h)}
 function cross(x,y,w,h,c){b(x,y,2,h,c);b(x-Math.floor(w/2),y+h-3,w+1,2,c)}
 function boots(){
  for(const x of [-4,3]){b(x,1,3,7,peat);b(x,4,3,4,dim);b(x-1,0,4,2,peat);b(x-1,1,2,1,wood);l(x,3,x+2,4,oak);p(x,5,ash)}
 }
 function robe(w,hem,neck,shade,main,edge){
  for(let y=hem;y<=neck;y++){
   let k=Math.round(w-2.1*(y-hem)/(neck-hem));
   for(let x=-k;x<=k;x++)p(x,y,x>=k-1||x===2&&y<neck-4||x===-2&&y<neck-6||y===hem?shade:x===-k||x===-k+1&&y>hem+4||x===0&&y<neck-3?edge:main)
  }
 }
 function helm(x,y){
  o(x,y+3,4,3,mail);o(x-1,y+4,3,2,iron);l(x-3,y+5,x-1,y+6,steel);b(x-5,y+2,11,1,dark);b(x-5,y+3,10,1,steel);b(x+1,y+3,4,1,iron);b(x,y+4,1,3,steel);p(x-1,y+6,lit)
 }
 function face(x,y,beard){
  o(x,y+2,3,3,peat);b(x-3,y,4,5,skin);b(x-3,y+1,2,4,shine);b(x-4,y+1,2,1,skin);b(x-3,y+2,2,1,dark);p(x,y+2,wood);p(x+1,y+2,skin);
  if(beard){b(x-3,y-1,4,2,beard);b(x-2,y-2,2,1,beard);p(x-3,y,lit)}
 }
 function fingers(x,y){b(x-1,y-1,3,3,peat);b(x-1,y,2,2,skin);p(x-1,y+1,shine)}
 if(role<9){
  const lord=role===8,brother=role===4,marshal=role===7,priest=role===6,H=[16,18,16,17,19,17,16,19,21][role];
  boots();
  if(lord||marshal||brother)robe(lord?10:8,2,H-1,mail,lord?bone:smoke,lord?lit:iron);
  robe(lord?7:5,priest?1:lord?3:6,H,priest?'272124':low,priest?'46352f':role===0?'86523b':pale,priest?'695246':high);
  o(0,H-2,6,3,priest?peat:role===2?'655c42':pale);b(-5,9,10,2,peat);b(-4,10,8,1,wood);b(-2,9,2,2,straw);
  for(const x of [-6,4]){
   b(x,10,3,H-11,priest?peat:role===0?oak:mail);b(x,12,1,H-13,priest?dim:role===0?wood:iron);
   if(!priest&&role!==0)for(let y=11;y<H-1;y+=2)p(x+1,y,steel)
  }
  if(role===4||role===8||role===7)cross(-2,H-7,4,7,dark);
  if(priest||marshal||lord||role===5){
   const clr=priest?dim:lord?lit:iron;
   for(let j=0;j<3;j++){l(-6,H-3+j,-2,H+j,clr);l(-2,H+j,5,H-3+j,clr)}
   b(-2,H-1,2,2,straw)
  }
  if(liv){b(3,H-4,3,4,red);b(3,H-1,3,1,rust)}
  if(role===0){
   face(-2,H);o(-2,H+5,4,2,wood);b(-6,H+4,9,2,ash);p(-4,H+6,straw);
   l(-9,4,-5,13,wood);fingers(-6,10);l(-8,6,-11,5,iron);b(-12,3,3,3,iron);b(-12,3,1,4,steel);p(-12,6,lit);fingers(5,9)
  }
  if(role===1||role===5){
   face(-1,H);helm(-1,H);b(-8,1,2,29,oak);b(-8,1,1,28,ash);fingers(-7,12);fingers(-7,16);
   if(role===1){o(-8,30,1,4,iron);l(-8,27,-8,34,lit);b(-9,26,3,1,rust)}
   else{
    b(-9,32,12,1,wood);p(-8,33,straw);
    for(let i=0;i<9;i++){let h=liv?Math.abs(4-i):1;b(-6+i,23-h,1,9+h,liv?red:bone)}
    cross(-3,24,5,7,liv?bone:dark);b(-6,31,9,1,liv?rust:lit)
   }
  }
  if(role===2){
   o(-2,H+2,5,5,'676447');face(-3,H,ash);l(-7,H+3,-2,H+6,'a19872');l(-1,H+6,2,H+3,'a19872');
   l(-10,7,4,16,oak);l(-10,8,4,17,ash);l(-10,6,-6,12,iron);l(-6,12,-2,7,dark);l(-3,7,-10,5,iron);
   l(-7,12,-13,13,steel);l(-13,13,-15,11,iron);l(-7,12,-4,5,steel);fingers(2,15);fingers(-6,9)
  }
  if(role===3){
   face(-1,H);helm(-1,H);
   for(let j=0;j<17;j++){let w=Math.min(6,1+Math.floor(j*.65));b(-5-w,j+1,w*2+1,1,iron);b(-4-w,j+1,w*2-1,1,j<4?low:bone);p(-5-w,j+1,steel)}
   b(-9,18,9,1,steel);cross(-6,4,8,13,dark);if(liv){b(-10,15,2,3,rust);b(-2,4,1,4,wood)}
  }
  if(brother){
   b(-5,H-1,9,8,mail);b(-5,H,7,7,iron);b(-4,H,2,7,steel);b(-5,H+6,8,1,lit);b(-5,H+3,9,1,black);b(-2,H+2,1,4,steel);
   p(-4,H+1,black);p(0,H+1,black);fingers(-6,10);l(-13,1,-7,8,steel);l(-13,0,-6,8,lit);l(-10,10,-5,6,straw)
  }
  if(priest){
   face(-3,H);o(-3,H+4,3,2,skin);b(-5,H+5,4,1,shine);l(-6,H+3,-1,H+4,dim);
   b(-7,8,9,7,dark);b(-6,9,7,5,'843326');b(-6,13,7,1,ash);p(-2,11,straw);fingers(1,10);fingers(-6,8)
  }
  if(marshal){
   o(-1,H+2,4,5,iron);face(-1,H,rust);l(-4,H+4,0,H+6,steel);b(-9,8,2,14,wood);o(-9,23,3,4,mail);o(-9,23,2,3,iron);b(-10,20,1,7,steel);p(-9,27,lit);fingers(-8,13)
  }
  if(lord){
   face(-1,H,lit);b(-3,H+4,5,2,shine);l(2,H+4,2,H+1,lit);b(-9,9,3,9,bone);b(6,8,3,10,lit);cross(5,H-6,4,6,dark);
   b(-3,1,2,14,steel);b(-3,1,1,12,lit);b(-7,12,10,1,straw);fingers(-4,15);fingers(-1,15);p(-2,17,straw)
  }
  // Cloth and an asymmetric shoulder fastening identify the local chapter
  // even where the larger silhouettes are shared by both armies.
  if(liv&&role!==5){
   b(4,H-4,2,5,red);b(5,H-3,1,3,rust);p(4,H,straw);
   if(marshal||lord||priest){l(5,H-4,7,H-10,red);l(6,H-4,8,H-9,rust)}
  }
  if(!liv&&role!==5&&role!==3){
   b(4,H-4,3,5,bone);b(5,H-4,1,4,dark);b(4,H-2,3,1,dark);p(4,H,lit)
  }
 }else if(role===9){
  for(let i=-6;i<=6;i++){let n=2+Math.floor(3*Math.abs(Math.sin(i*1.7)));l(i,n,Math.round(i*.55),23,(i%3)?'242432':mail);p(i,n-1,blue)}
  o(-2,23,6,6,'3b4148');o(-4,22,4,4,black);l(-8,24,-3,29,blue);p(-6,22,'f8dfab');
  for(const i of [-1,1]){l(4*i,20,9*i,8,dim);l(5*i,20,10*i,8,mail);l(9*i,9,10*i,5,ash);p(9*i,6,dim);l(3*i,20,5*i,12,blue)}
 }else if(role===10||role===13||role===14){
  const v=role===10,w=role===14,h=v?21:w?18:23;
  robe(w?9:7,1,h,w?oak:v?blue:dim,w?'936225':v?cool:ash,w?straw:lit);
  o(0,h+2,5,5,w?'7b5d31':bone);face(0,h);b(-3,h+1,4,4,v?cool:ash);b(-3,h+2,2,1,dark);p(-3,h+2,lit);l(-4,h+4,0,h+7,lit);l(-5,h+3,-6,h-6,v?lit:bone);p(3,h+1,straw);
  for(let i=-5;i<6;i+=2)p(i,3,v?red:straw);
  if(v){l(-6,15,3,18,lit);l(5,15,-3,18,bone);p(-2,19,straw);l(3,5,4,13,lit);b(-3,0,3,1,cool)}
  else if(w){for(let i=-5;i<5;i+=2)l(i,h+5,i+2,h+8+(i%3),straw);o(-3,12,8,5,oak);o(-3,15,7,2,dark);for(let i=0;i<30;i++)p(i%13-9,9+i*3%5,i%2?wood:ash);fingers(4,13);fingers(-10,11);p(-11,7,straw);p(-10,4,ash)}
  else{for(const i of [-1,1]){l(3*i,21,11*i,15,ash);l(3*i,20,11*i,14,lit);fingers(i*11,14);b(i*11,3,2,10,bone)}
   for(let x=-10;x<=10;x++){let y=Math.round(7+.06*x*x);b(x,y-2,1,3,bone);p(x,y,lit);p(x,y-2,ash)}
  }
 }else if(role===11){
  o(2,8,7,6,dim);l(2,13,0,16,ash);l(3,13,5,15,ash);b(0,12,6,1,oak);
  o(-3,6,6,6,peat);for(let i=0;i<9;i++)l(i-7,10+Math.round(Math.sin(i*.65)*2),i-9,7,i%2?wood:ash);
  b(-8,6,5,2,dark);p(-7,7,straw);p(-4,7,straw);b(-9,5,3,1,skin);
  for(let i of [-5,1,6]){l(i,6,i-2,1,dim);b(i-5,0,4,1,ash)}
 }else{
  o(0,3,10,3,'394544');o(-1,3,7,2,'76805b');o(-1,4,5,1,black);
  for(let j=0;j<12;j++){let x=Math.round(4*Math.sin(j*.42));b(x-1,j+2,4,1,'536252');p(x-1,j+2,cool);if(j%2)p(x+1,j+2,dark)}
  o(-5,13,4,2,'76815b');b(-4,12,2,3,straw);p(-7,14,black);l(-9,12,-6,12,ash);l(1,2,7,3,ash)
 }
 for(let y=0;y<40;y++)for(let x=0;x<40;x++){
  let i=y*40+x,c=tile[i]||([i-1,i+1,i+40,i-40].some(j=>tile[j])?'100f14':null);
  if(!c)continue;
  const n=((row*40+y)*360+col*40+x)*4;
  for(let k=0;k<3;k++)atlas.data[n+k]=parseInt(c.slice(k*2,k*2+2),16);
  atlas.data[n+3]=255
 }
 legend.push({id:data.factions[row].id+'.'+data.roles[role].id,source:[40*col,40*row,40,40],pivot:[20,36]})
}
fs.writeFileSync('Enemies/art/units.png',PNG.sync.write(atlas));fs.writeFileSync('Enemies/atlas.json',JSON.stringify(legend,null,1))

