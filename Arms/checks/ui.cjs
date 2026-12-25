const fs=require('fs'),assert=require('node:assert/strict');
require('./browser.cjs')(async p=>{
 const click=sel=>p.locator(sel).click({timeout:3500});
 const take=async sel=>{
   const promise=p.waitForEvent('download',{timeout:8000});await click(sel);
   const item=await promise;return fs.readFileSync(await item.path())
 };
 await p.locator('main').screenshot({path:'output/Arsenal/Arsenal-preview.png'});
 assert.equal(await p.locator('#bases button').count(),12);
 await click('#inspectArt');await click('#next');
 assert.equal(await p.locator('#artName').innerText(),'Ferry pole');
 assert.equal((await take('#small')).readUInt32BE(16),32);
 assert.equal((await take('#large')).readUInt32BE(16),627);await click('#dismiss');
 const at=await p.evaluate(()=>t);
 await click('#bare');assert.equal(await p.evaluate(()=>script.focal.active.size),0);
 await click('#linked');assert.equal(await p.evaluate(()=>t),at);
 await click('#sockets .sock:first-child .cross');assert.equal(await p.locator('.sleep').count(),1);
 await click('#edit');await p.fill('#query','Raincaller');await click('#pool .opt');
 assert.equal(await p.locator('.sleep').count(),0);
 await click('#samples');assert.equal(await p.locator('#pool button').count(),42);
 await p.fill('#query','Darnumas');await click('#pool .opt');
 assert.equal(await p.evaluate(()=>active().skill),'song');
 await click('#signature');await click('#roll');assert.equal(await p.evaluate(()=>script.focal.active.size),5);
 const exported=await take('#save');const plan=JSON.parse(exported);assert.equal(plan.version,1);assert.equal(plan.build.slots[0].skill,'song');
 await click('#clear');await p.setInputFiles('#upload',{name:'test.json',mimeType:'application/json',buffer:exported});
 await p.waitForFunction(()=>build.slots[0].links.length===5);
 for(let i=2;i<=4;i++){await click('#cast button:nth-child('+i+')');await click('#pool .opt:first-child')}
 assert.equal(await p.evaluate(()=>script.slots.length),4);await click('#multi');assert.equal(await p.evaluate(()=>script.slots.length),1);
 await click('#roll');await click('#crowd');await click('#zoom');assert.equal(await p.evaluate(()=>q.width),640);
 await p.selectOption('#stagePick',{index:2});await p.selectOption('#trigger','3');
 await p.locator('#cursor').fill('410');
 assert.equal(await p.evaluate(()=>Math.round(t/script.end*1000)),410);
 const frame=await take('#still'),fx=await take('#fx'),sheet=await take('#strip');
 assert.equal(frame.readUInt32BE(16)*6,sheet.readUInt32BE(16));assert(fx.length>10000);assert.notDeepEqual(fx,sheet);
 await click('#one');await p.selectOption('#library','0');await click('#crowd');await click('#zoom');
 await p.selectOption('#stagePick',{index:0});
 for(let width of [1440,1120,980,810,768,741,530,390,360,320]){
   await p.setViewportSize({width,height:900});
   assert.equal(await p.evaluate(()=>document.documentElement.scrollWidth),width,'Page too wide for '+width);
   if(width===390)await p.screenshot({path:'output/Arsenal/Arsenal-mobile.png',fullPage:true})
 }
 await p.setViewportSize({width:1380,height:940});
 const result=await p.evaluate(()=>{
   let n=0;
   for(let b of [...examples,...data.supports.map(l=>sample(l.id)),...order.map(id=>fresh(id,true))]){
     for(let i=0;i<b.slots.length;i++){
      const sc=score(kit,b,i,{multi:true,dense:i===1});
      for(let j=0;j<20;j++){paint(sc,j*sc.end/20,{stage:j%4});n++}
     }
   }
   return n
 });
 console.log('Offline controls, planner import, PNG exports, responsive widths and '+result+' sampled frames passed.')
},true)
