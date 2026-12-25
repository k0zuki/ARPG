/* Velnio Nešti — Forest near Skuodas. All distances are in ground tiles.
   Each tile is centred on its integer coordinate. The map is finite. */
'use strict';
const W=200,H=135,T=16,SPEED=6,R=.45,SEED=1259,PI=Math.PI,TAU=PI*2;
const {floor,round,abs,min,max,sin,cos,hypot,sqrt,pow}=Math;
const clamp=(v,l=0,h=1)=>max(l,min(h,v)),mix=(a,b,u)=>a+(b-a)*u;
function randgen(seed){return ()=>{seed=(Math.imul(seed,1664525)+1013904223)>>>0;return seed/4294967296}}
const sites=[
 ['Split Oak',100,68,'The clearing','The two circuits meet here. Watch the red cords on the oak.'],
 ['Burned Farm',46,37,'Western loop','A gap in the wattle leads east along the high road.'],
 ['Alder Ford',27,73,'Western loop','Cross on the pale stones. The dark channels are too deep.'],
 ['Fallen Idol',61,105,'Western loop','A narrow approach opens into a sheltered grove.'],
 ['Watch Platform',145,31,'Eastern loop','Open ground under the tower. The ridge road runs west.'],
 ['Abandoned Cart',177,69,'Eastern loop','The old cart road divides around a stand of spruce.'],
 ['Burial Mound',148,104,'Eastern loop','A southern path runs along the edge of the marsh.']
];
// A waypoint spine describes a protected lane through each mass of trees.
// Any clear floor outside the spines is fully traversable.
const Pt=i=>sites[i].slice(1,3);
const links=[
 [0,1,11, [87,59],[78,48],[63,41]],
 [1,2,10, [39,45],[37,58],[32,65]],
 [2,3,11, [37,81],[41,91],[51,98]],
 [3,0,10, [73,98],[77,87],[91,80]],
 [0,4,11, [113,55],[126,49],[135,38]],
 [4,5,12, [157,40],[168,44],[172,59]],
 [5,6,10, [172,81],[161,89],[157,98]],
 [6,0,12, [137,92],[121,87],[114,76]],
 [1,4,9, [60,28],[78,25],[91,30],[111,26],[127,31]],
 [3,6,10, [76,113],[96,108],[109,115],[127,110]],
 [2,0,9, [41,61],[48,61],[59,78],[65,78],[76,63],[85,63]],
 [0,5,9, [114,72],[125,56],[132,56],[146,68],[154,75],[163,74]]
];
const edges=links.map(([a,b,w,...mid],i)=>({a,b,w,via:[Pt(a),...mid,Pt(b)]}));
const side=[[[13,73],[27,73]],[[14,72],[17,55],[22,47],[39,47]],[[177,69],[190,68]],[[100,68],[101,55],[93,43],[91,30]],[[100,68],[98,90],[107,100],[109,115]]];
const valley=(x,y)=>(1-pow(abs((x-100)/95),4)-pow(abs((y-67)/62),4))*16+1.5*sin(y*.26+x*.14)+.68*cos(x*.48-y*.33)+sin(x*.07-y*.22);
const channel=y=>26.7+sin((y-73)*.144)*3.1+sin((y-73)*.29)*1.25;
const widthAt=y=>4.35+sin(y*.19)*1.17+.6*sin(y*.4+1);
const patch=[
 [31,21,14,9],[45,20,10,5],[64,14,13,9],[84,17,8,7],[106,15,12,9],[132,13,16,8],[160,23,11,8],[175,31,9,7],
 [53,55,12,11],[61,60,8,8],[45,60,6,4],[32,52,5,4],[66,33,5,4],[84,39,9,7],[74,61,6,5],
 [97,48,14,9],[105,42,10,9],[120,38,10,6],[131,56,8,8],[153,49,10,9],[159,53,6,4],[183,54,9,13],
 [15,39,6,12],[13,62,4,7],[13,93,9,10],[34,105,6,10],[47,117,12,7],[62,123,7,5],
 [55,88,10,9],[66,90,8,8],[78,78,6,5],[87,93,7,9],[93,98,8,5],[106,86,9,8],[115,98,8,10],[128,101,8,6],
 [128,78,9,6],[143,74,8,12],[153,78,6,8],[185,85,6,9],[174,106,11,9],[156,119,7,7],[138,120,7,4],[93,121,11,6]
];
patch.forEach(p=>{p[2]*=.79;p[3]*=.76});
patch.push([45,77,6,12],[64,63,7,12],[80,74,6,7],[110,54,10,7],[129,73,9,11],[151,60,8,11],[165,80,5,4]);
const lakes=[[60,57,7,5],[55,87,7,6],[63,90,5,6],[113,101,5,6],[142,73,4,7],[17,102,6,9],[171,112,9,7],[86,122,12,4],[112,15,10,6]];
const radius=(x,y,cx,cy,rx,ry)=>(hypot((x-cx)/rx,(y-cy)/ry)-1)*min(rx,ry);
function polyDist(x,y,via){
 let d=1e5;
 for(let k=1;k<via.length;k++){
  const [a,b]=via[k-1],dx=via[k][0]-a,dy=via[k][1]-b,u=clamp(((x-a)*dx+(y-b)*dy)/(dx*dx+dy*dy));
  let xx=x-a-dx*u,yy=y-b-dy*u;d=min(d,xx*xx+yy*yy)
 }
 return sqrt(d);
}
const key=(x,y)=>y*W+x;
const at=(x,y)=>[round(x),round(y)];
const grid=new Uint8Array(W*H),border=new Uint8Array(W*H),road=new Float32Array(W*H),depth=new Float32Array(W*H);
const cell=(x,y)=>x<-.49||y<-.49||x>=W-.5||y>=H-.5?1:grid[key(round(x),round(y))];
const solid=k=>k===1||k===2||k===5;
const wet=k=>k===3;
const cut=(x,y)=>x>69&&x<81&&y>20&&y<38||x>99&&x<117&&y>107&&y<122||x>92&&x<109&&y>36&&y<56;
const dis=(x,y,arr)=>arr.reduce((v,p)=>min(v,radius(x,y,...p)),99);
const fields=[[100,68,18,12],[46,37,11,9],[27,73,10,8],[62,105,10,9],[145,31,15,10],[177,69,11,10],[148,104,13,10],[128,48,12,8],[72,70,10,6]];
const features=[
 // source ID, x,y (ground centre), drawn width in tiles, footprint radii
 [0,94,66,10.8,1.9,1.1],[6,42,34,8,3.55,1.8],[7,150,29,5.6,2.1,1.35],[8,153,103,7.8,3.35,1.8],
 [9,56,104,5.5,1.65,.85],[10,174,66,4.7,1.5,.85],[11,29.8,66,4.4,0,0],
 [12,83,63,4.8,1.7,.58],[14,111,72,3.2,1.35,.8],[16,88,74,1.6,0,0],
 [13,49,32,4,1.9,.45],[13,53,32,4,1.9,.45],[13,38,41,4,1.9,.45],[13,42,41,4,1.9,.45],
 [12,52,41,3.5,1.2,.6],[14,33,77,2.8,1,.6],[14,53,109,3.5,1.25,.55],
 [13,144,26,4,1.9,.45],[13,140,26,4,1.9,.45],[12,153,38,4,1.3,.5],[12,171,74,4,1.45,.65],
 [14,138,104,3.5,1.4,.7],[14,149,111,3,1.1,.7],[14,158,99,2,.75,.5],
 [13,178,61,4,1.9,.45],[13,182,61,4,1.9,.45],[13,166,63,3.6,1.6,.45],
 [13,62,100,3,1.35,.48],[13,65,100,3,1.35,.48],[14,59,101,2.4,.8,.55],
 [13,104,61,4,1.8,.46],[13,108,61,4,1.8,.46],[14,102,61,1.8,.7,.5]
];
const trunkPoints=[[85,62],[83,60],[116,63],[114,62],[87,78],[117,78],[104,80],[33,66],[34,78],[17,69],[40,31],[46,31],[50,32],[55,101],[64,100],[147,26],[167,64],[184,69],[157,103]];
const fires=[[97.4,66.1,1],[41.45,34.3,1.6],[44.2,32,1.05],[38.8,33.2,.78],[47,38,.68],[56.9,104.7,.73],[149,30.5,.9],[154,104.6,.8],[32,69,.65],[177,65.6,.56],[111,26,.76]];
function build(){
 for(let y=0;y<H;y++)for(let x=0;x<W;x++){
  const k=key(x,y),j=.77*sin(x*.45+y*.34)+.69*cos(y*.68-x*.12)+.36*cos(x*.87+y*.75);
  let d=40,pass=45;
  for(const path of edges){
   const f=polyDist(x,y,path.via);
   d=min(d,f);pass=min(pass,f-(cut(x,y)?2.4:path.w*.5))
  }
  for(const path of side){const f=polyDist(x,y,path);pass=min(pass,f-2.7);d=min(d,f+.7)}
  road[k]=d;
  const inside=valley(x,y)>0;
  border[k]=inside?1:0;
  let terrain=1; // 0 soil / 1 wood / 2 deep / 3 ford / 4 boards / 5 prop
  let river=abs(x-channel(y))-widthAt(y);
  let pond=dis(x,y,lakes)+j*.55;
  depth[k]=min(river,pond);
  if(inside){
   let stand=dis(x,y,patch)+j;
   let open=dis(x,y,fields);
   // The two short narrows curve into the adjoining thickets.
   stand=min(stand,radius(x,y,73,26,6.9,10)+j*.66,radius(x,y,108,114,6.4,11.4)+j*.73);
   terrain=pass<0||open<0||stand>0?0:1;
   if(pond<0&&pass>=0&&open>0)terrain=2;
   if(river<0)terrain=abs(y-73+.18*(x-27))<5.25?3:2;
   if(abs(y-47)<=2&&x>=17&&x<=34)terrain=4;
   if(features.some(([,a,b,,r,h])=>r>0&&radius(x,y,a,b,r,h)<.12)||trunkPoints.some(([a,b])=>x===a&&y===b))terrain=5;
  }else if(river<0||pond<0)terrain=2;
  grid[k]=terrain;
 }
}
build();
// Seal disconnected pockets beyond the outer forest and thin gaps between trees.
function seal(){
 let reachable=new Set([100+68*W]);
 for(let k of reachable)for(let step of [1,-1,W,-W])if(!solid(grid[k+step]))reachable.add(k+step)
 for(let k=0;k<grid.length;k++)if(!solid(grid[k])&&!reachable.has(k))grid[k]=1;
}
seal()
// March the boundary midway between adjacent walkable and blocked tile centres.
// In a diagonal pinch draw around each walkable corner. Navigation forbids corner cutting.
function contours(){
 const lines=[];
 for(let y=0;y<H-1;y++)for(let x=0;x<W-1;x++){
  const ring=[cell(x,y),cell(x+1,y),cell(x+1,y+1),cell(x,y+1)];
  const bits=ring.map(solid),hits=[];
  if(bits.every(Boolean)||!bits.some(Boolean))continue;
  const mid=[[x+.5,y],[x+1,y+.5],[x+.5,y+1],[x,y+.5]];
  for(let i=0;i<4;i++)if(bits[i]!==bits[(i+1)%4])hits.push(i);
  if(hits.length===4&&!bits[0])hits.unshift(hits.pop());
  for(let i=0;i<hits.length;i+=2){
   const a=hits[i],b=hits[i+1],type=bits[a]?ring[a]:ring[(a+1)%4];
   const [u,v]=mid[a],[s,t]=mid[b];
   // Positive normal points into the blocked terrain in screen coordinates.
   lines.push(bits[a]?[u,v,s,t,type]:[s,t,u,v,type])
  }
 }
 return lines
}
const rims=contours();
function clear(x,y,r=R){
 for(let i=round(x-r);i<=round(x+r);i++)for(let j=round(y-r);j<=round(y+r);j++){
 if(solid(cell(i,j))&&max(0,abs(i-x)-.5)**2+max(0,abs(j-y)-.5)**2<r*r+1e-8)return false
 }return true
}
function lineFree(a,b){
 let n=max(1,Math.ceil(hypot(a[0]-b[0],a[1]-b[1])/.10));
 // 0.01 extra clearance protects a grazing corner between two samples.
 for(let i=0;i<=n;i++)if(!clear(mix(a[0],b[0],i/n),mix(a[1],b[1],i/n),R+.01))return false;
 return true
}
const node=p=>key(round(p[0]),round(p[1])),xy=k=>[k%W,floor(k/W)],dist=(a,b)=>hypot(a[0]-b[0],a[1]-b[1]);
function snap(p){
 let [x,y]=p.map(round);if(clear(x,y))return [x,y];
 for(let r=1;r<24;r++){
 let best=null,D=1e5;
 for(let a=-r;a<=r;a++)for(let b=-r;b<=r;b++)if(max(abs(a),abs(b))===r&&clear(x+a,y+b)){
 let v=hypot(a,b);if(v<D){D=v;best=[x+a,y+b]}}
 if(best)return best
 }return Pt(0)
}
function pathfind(from,to){
 const start=node(from),goal=node(snap(to)),prev=new Int32Array(W*H),cost=new Float32Array(W*H).fill(1e6),done=new Uint8Array(W*H);
 const heap=[];const put=(k,w)=>{let i=heap.length;while(i>0){let a=(i-1)>>1;if(w>=heap[a][1])break;heap[i]=heap[a];i=a}heap[i]=[k,w]};
 function pop(){let k=heap[0][0],z=heap.pop();if(!heap.length)return k;
 let i=0;while(i*2+1<heap.length){let c=i*2+1;if(c+1<heap.length&&heap[c+1][1]<heap[c][1])c++;if(heap[c][1]>=z[1])break;heap[i]=heap[c];i=c}
 heap[i]=z;return k}
 put(start,0);prev[start]=-1;cost[start]=0;
 const [gx,gy]=xy(goal);
 while(heap.length){
 const k=pop();if(done[k])continue;done[k]=1;
 if(k===goal)break;const [x,y]=xy(k);
 for(let i=-1;i<=1;i++)for(let j=-1;j<=1;j++){
  const h=k+i+j*W;if(done[h]||solid(grid[h]))continue;
  if(i&&j&&(solid(grid[k+i])||solid(grid[k+j*W])))continue;
  const costHere=cost[k]+(i&&j?1.414214:1);
  if(costHere>=cost[h])continue;
  cost[h]=costHere;prev[h]=k;
  put(h,costHere+hypot(gx-x-i,gy-y-j))
 }}
 if(!done[goal])return [];
 let rev=[];for(let k=goal;k!==start;k=prev[k])rev.push(xy(k));
 if(dist(xy(start),from)>.001)rev.push(xy(start));rev.push(from);
 let path=[from],a=rev.length-1;
 while(a>0){
 let b=a-1;while(b>0&&lineFree(rev[a],rev[b-1]))b--;
 path.push(rev[b]);a=b
 }
 return path
}
function pathVia(pairs){
 let result=[pairs[0]];
 for(let i=1;i<pairs.length;i++){const p=pathfind(result.at(-1),pairs[i]);if(!p.length)throw Error('Disconnected route '+pairs);result.push(...p.slice(1))}
 return result
}
function stats(path){let length=0;for(let i=1;i<path.length;i++)length+=dist(path[i-1],path[i]);return {length:+length.toFixed(2),seconds:+(length/SPEED).toFixed(2)}}
const routeGroups=[
 ['West circuit',[0,1,2,3,0]],['East circuit',[0,4,5,6,0]],['Northern bypass',[1,4]],['Southern bypass',[3,6]],['Oak to ford',[0,2]],['Oak to cart',[0,5]]
];
function report(){
 let total=0,open=0;for(let i=0;i<grid.length;i++)if(border[i]){total++;if(!solid(grid[i]))open++}
 const seen=new Set([node(Pt(0))]);for(const k of seen)for(const step of [1,-1,W,-W])if(!solid(grid[k+step]))seen.add(k+step);
 const routes=routeGroups.map(([name,ids])=>[name,ids.map(Pt)]);
 routes.push(['Crossing by the idol and tower',[[11,73],Pt(2),Pt(3),Pt(0),Pt(4),Pt(5),[190,68]]])
 routes.push(['Edge to edge through oak',[[11,73],Pt(2),Pt(0),Pt(5),[190,68]]],['Western road to oak',[[11,73],Pt(2),Pt(0)]],['Oak to eastern road',[Pt(0),Pt(5),[190,68]]],['Farm road crossing',[[11,73],Pt(2),Pt(1),[78,25],Pt(4),Pt(5),[190,68]]]);
 return {width:W,height:H,total,open,reachable:seen.size,percent:+(100*open/total).toFixed(2),routes:routes.map(([name,via])=>{let path=pathVia(via);return {name,via,...stats(path),path}})}
}
if(typeof module!=='undefined')module.exports={W,H,T,grid,border,road,depth,features,sites,fires,edges,side,routeGroups,clear,solid,cell,channel,Pt,stats,report,pathVia,randgen,clamp,mix,snap,dist,xy,key,rims};
