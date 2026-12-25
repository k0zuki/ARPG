// Sample the same deterministic timeline as the viewer. Keep a fixed origin for all poses.
// Centre all cells on the staging origin so it stays stable as hands and projectiles move.
function takeSheet(plan,layer='cast',instant=null){
 const wide=plan.events.some(e=>e.type==='front');
 const w=wide?640:384,h=wide?480:256,side=instant===null?6:1;
 const frame=document.createElement('canvas'),out=document.createElement('canvas');
 frame.width=w;frame.height=h;out.width=w*side;out.height=h*side;
 const render=painter(frame,art,atlas),g=out.getContext('2d');
 const meta={layer,cell:[w,h],grid:[side,side],anchor:[w/2,h/2],count:side*side,duration:plan.end,seconds:[]};
 for(let i=0;i<side*side;i++){
  const sec=instant??plan.end*i/(side*side);
  render(plan,sec,{layer,center:true});
  meta.seconds.push(+sec.toFixed(5));
  g.drawImage(frame,i%side*w,Math.floor(i/side)*h)
 }
 return {out,meta}
}
