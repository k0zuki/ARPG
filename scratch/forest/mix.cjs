// Original provisional sound bed for the location reel.
const fs=require('fs');const Hz=48000,buf=Buffer.alloc(24*Hz*4),gen=require('../../Forest/forest.js').randgen(449);
function rnd(){return gen()*2-1}
const {sin,cos,exp,min,max,pow,tanh}=Math,tau=Math.PI*2;
const clip=t=>Math.max(0,Math.min(1,t));
function wind(state,cutoff,x){return state+Math.min(1,tau*cutoff/Hz)*(x-state)}
let a=0,b=0,c=0,d=0,e=0,f=0,h=0,base=0;
for(let i=0;i<24*Hz;i++){
 let t=i/Hz,u=t-9.08,r=clip((t-5)*.8)*clip((18.8-t)*1.1),fire=clip(t-11)*clip(18-t)*.12+(t<6?.034:.018);
 const q=rnd(),breeze=.38+.1*cos(t*.62)+.07*sin(t*1.73);
 a=wind(a,186+80*sin(t*.58),q);base=wind(base,61,a);
 b=wind(b,510,rnd());c=wind(c,4200,rnd());h=wind(h,570,c);
 d=wind(d,55,rnd());e=wind(e,110,d);f=wind(f,80,e);
 let surge=0;
 for(let j=0;j<4;j++){
  const s=u-[0,.18,.81,1.56][j];
  if(s>0)surge+=clip(s*24)*exp(-s*(1.9-.18*j))*(3.52-.57*j);
 }
 const w=(a-base)*breeze+base*.41;
 let low=(f*.65+e*.57)*surge+sin(tau*46*u-3*Math.max(u,0)**2)*surge*.012;
 let hiss=(c-h)*(.013+r*.068)+r*b*.18+fire*b*(1.8+cos(t*14.1)*.52);
 let note=0;
 for(let start of [4.17,5.17,19.79,20.79]){
  let s=t-start;if(s<0||s>1.8)continue;
  const phase=s*tau*(start===5.17||start===20.79?329.4:246.94);
  note+=clip(s*13)*exp(-s*2.35)*(.052*sin(phase)+.019*sin(2*phase)+.014*sin(3*phase))
 }
 for(let j=0;j<2;j++){
 let n=w+low+note+hiss+rnd()*(.003+r*.012)+.011*sin(tau*73.42*t+j*.3)*sin(t*.71);
 let fade=clip(t*2)*clip((24-t)*1.3);
 buf.writeInt16LE(Math.round(31200*fade*tanh(n*1.53)),4*i+2*j)
 }
}
fs.writeFileSync('scratch/forest/mix.raw',buf)
