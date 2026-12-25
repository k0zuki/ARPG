const fs=require('fs');
require('./browser.cjs')(async p=>{
 const images=await p.evaluate(()=>{
  const canvas=(w,h)=>{let c=document.createElement('canvas');c.width=w;c.height=h;return c};
  const page=canvas(1920,1510),g=page.getContext('2d',{alpha:false});
  const gold='#dda965',paper='#f2e4c4',soft='#b8bbaf',line='#534636';
  function rect(x,y,w,h,c){g.fillStyle=c;g.fillRect(x,y,w,h)}
  function write(txt,x,y,size,color=paper,font='Ink',align='left'){
   g.font=size+'px '+font;g.textAlign=align;g.fillStyle=color;g.fillText(txt,x,y)
  }
  function head(title,subtitle,num){
   let bg=g.createLinearGradient(0,0,1560,1240);bg.addColorStop(0,'#26241d');bg.addColorStop(.4,'#101819');bg.addColorStop(1,'#0c1316');rect(0,0,1920,1510,bg);
   write('V E L N I O   N E Š T I     /     S K U O D A S',56,54,18,gold,'Salt');
   write(title,53,129,58);
   write(num+'      /      FIELD STUDIES',1865,57,17,gold,'Salt','right');
   write(subtitle,1865,119,24,soft,'Ink','right');
   rect(56,158,1808,1,'#95734a');
   g.save();g.translate(960,158);g.rotate(Math.PI/4);rect(-10,-10,20,20,'#141a18');g.strokeStyle=gold;g.lineWidth=2;g.strokeRect(-7,-7,14,14);rect(-3,-3,6,6,gold);g.restore()
  }
  head('Weapons & rites','Ten starters  /  Two shared tools  /  Five supports on each attack','01');
  const times=[1.93,.84,.69,1.52,1.08,.67,1.38,.805,2.29,.62,1.36,1.98],stages=[3,0,1,2,0,0,3,1,3,0,1,2];
  for(let [i,id] of order.entries()){
   const x=56+(i%3)*615,y=188+Math.floor(i/3)*325,v=field[id];
   rect(x,y+301,578,1,line);
   write(key(i)+'    /    '+v.item.toUpperCase(),x,y+21,15,gold,'Salt');
   write(S[id].name,x,y+61,30);
   write(i<10?names[v.owner]:'Shared',x+577,y+59,18,soft,'Ink','right');
   const stage=stages[i],source=canvas(206,104),render=painter(source,art,atlas);
   let b=fresh(id,true);render(score(kit,b),times[i],{stage});
   g.save();g.beginPath();g.rect(x,y+78,578,208);g.clip();
   g.imageSmoothingEnabled=false;
   g.drawImage(source,x+166,y+78,412,208);
   const v1=g.createLinearGradient(x,y,x+247,y);
   v1.addColorStop(0,'#231f18');v1.addColorStop(.58,'#181b19');v1.addColorStop(.69,'#141917');v1.addColorStop(1,'#14191700');
   rect(x,y+78,247,208,v1);
   const edge=g.createLinearGradient(x,y+78,x,y+286);
   edge.addColorStop(0,'#02080a65');edge.addColorStop(.24,'#02080a00');edge.addColorStop(.72,'#02080a00');edge.addColorStop(1,'#02080a80');rect(x,y+78,578,208,edge);
   g.imageSmoothingEnabled=true;g.imageSmoothingQuality='high';
   g.shadowColor='#080a09';g.shadowBlur=9;g.shadowOffsetY=6;g.drawImage(icon(id),x+6,y+82,166,166);g.shadowOffsetY=0;g.shadowBlur=0;
   g.imageSmoothingEnabled=false;g.drawImage(art.weapons,...atlas.weapons[id].rect,x+137,y+218,64,64);
   g.restore();
  }
  const cover=page.toDataURL().split(',')[1];
  head('The support marks','Six families  /  Seven marks per family  /  Suggested skills for testing','02');
  for(const [j,family] of data.families.entries()){
   const x=56+j%3*615,y=188+Math.floor(j/3)*650;
   write(key(j)+'    /',x,y+35,16,gold,'Salt');write(family,x+68,y+36,30);rect(x,y+57,579,1,'#8e7349');
   for(let [i,l] of data.supports.filter(l=>l.family===family).entries()){
    const top=y+64+i*80,s=sample(l.id).slots[0].skill;
    g.imageSmoothingEnabled=false;g.drawImage(art.seals,...atlas.supports[l.id].rect,x+3,top+2,72,72);
    write(l.name,x+90,top+46,23);
    write(S[s].name,x+577,top+46,18,soft,'Ink','right');
    rect(x,top+76,578,1,line)
   }
  }
  return {'Weapon-studies':cover,'Support-marks':page.toDataURL().split(',')[1]}
 });
 for(let [name,v] of Object.entries(images))fs.writeFileSync('output/Arsenal/'+name+'.png',Buffer.from(v,'base64'));
})
