const {chromium}=require('playwright'),fs=require('fs');
(async()=>{
 const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']})
 try{
 const p=await browser.newPage({viewport:{width:1360,height:975},deviceScaleFactor:1,offline:true});
 p.on('pageerror',e=>console.log('error',e.message.slice(0,250)))
 await p.route('https://local.invalid/**',r=>r.fulfill({path:'output/Bestiary/Field-Guide.html'}));
 await p.goto('https://local.invalid/',{timeout:90000});await p.evaluate(async()=>{await window.loaded;await document.fonts.ready;return true});
 await p.locator('main').screenshot({path:'output/Bestiary/Field-Guide.png'});
 console.log(await p.evaluate(()=>{
 let records=[];
 for(let [s,f] of book.factions.entries()){
  $('tabs').children[s].click();
  for(let [i,id] of f.order.entries()){
    $('roles').children[i].click();
    if($('name').textContent!==book.roles[id].name||!$('orders').textContent)throw Error('wrong role');
    records.push($('name').textContent)
  }
 }
 return records.join(' / ')
 }));
 await p.locator('nav button').nth(2).click();await p.click('#window');await p.locator('dialog').screenshot({path:'scratch/rev/ground.png'});
 await p.keyboard.press('Escape');
 await p.keyboard.press('ArrowRight');console.log(await p.locator('#name').textContent());
 await p.setViewportSize({width:390,height:900});await p.locator('nav button').nth(3).click();
 console.log('phone',await p.evaluate(()=>document.documentElement.scrollWidth));
 await p.screenshot({path:'scratch/rev/phone.png'});
 await p.setViewportSize({width:1560,height:1240});
 await p.evaluate(async()=>{
 const main=document.createElement('section');main.id='roster';
 main.innerHTML=`<style>#roster{padding:32px 38px 35px;background:linear-gradient(120deg,#171e1c,#0b1114 65%);width:1560px;color:#eddfbb}.cells{display:flex;gap:12px;padding:12px 0 17px;border-bottom:1px solid #554735}.one{flex:1;min-width:0;background:radial-gradient(ellipse at 50% 40%,#4e4b3b64,transparent 71%);position:relative;text-align:center;padding:0 3px}.one .art{width:100%;height:258px;object-fit:contain;display:block;filter:drop-shadow(2px 6px 6px #0009)}.one h2{font-size:17px;margin:9px 0 0}.one small{font-size:10px;color:#b8bca9;letter-spacing:1.55px}.one .px{display:block;width:80px;height:80px;image-rendering:pixelated;margin:auto}#roster header{background:transparent;padding:0 0 20px;height:auto}#roster .cat{font:12px Salt;letter-spacing:2.7px;color:var(--metal);text-transform:uppercase;margin-top:22px}#roster h1{font-size:34px;text-transform:none;letter-spacing:-.3px}.spooky .art{height:285px}.one .twins{display:flex;justify-content:center}.twins .px{margin:0 -5px;flex-shrink:0}.spooky .one:nth-child(3) .art,.spooky .one:nth-child(4) .art{height:148px;margin-top:137px}#roster footer{background:none;padding:17px 0 0;color:#a8ad9d;font-size:15px}</style>
 <header><h1>Those who walk after Skuodas</h1><div class="ribbon">Velnio Nešti &nbsp; / &nbsp; Enemy field guide &nbsp; · &nbsp; 1259</div></header>
 <div class="cat">01 &nbsp; Livonian Order &nbsp; / &nbsp; 02 &nbsp; Teutonic Crusaders</div>
 <div class="cells"></div><div style="display:grid;grid-template-columns:2fr 1fr;gap:12px"><div class="cat">03 &nbsp; Night Spirits &nbsp; / &nbsp; 20:00 – 05:00</div><div class="cat">04 &nbsp; Deities of Plague &nbsp; / &nbsp; Giltinė’s companions</div></div>
 <div class="cells spooky"></div>
 <footer><span>Military figures appear in pairs, with Livonian colors on the left and Teutonic on the right.</span><span>15 roles &nbsp; / &nbsp; 24 pixel figures</span></footer>`;
 for(let [id,r] of book.roles.entries()){
 const elem=document.createElement('div');elem.className='one';
 const fig=document.createElement('canvas');fig.className='art';portrait(id,fig);
 elem.innerHTML='<h2>'+r.name+'</h2><small>'+r.job+'</small><div class="twins"></div>';elem.prepend(fig);
 for(let s of id<9?[0,1]:id<13?[2]:[3]){
 const c=document.createElement('canvas');c.width=c.height=40;c.className='px';sprite(c.getContext('2d'),s,id,20,36);elem.lastChild.append(c)
 }
 main.querySelectorAll('.cells')[id<9?0:1].append(elem)
 }
 document.body.replaceChildren(main);await document.fonts.ready
 });
 console.log('layout',await p.evaluate(()=>[document.documentElement.scrollWidth,...[...document.querySelectorAll('.one')].map(el=>Math.floor(el.getBoundingClientRect().right))]));await p.locator('#roster').screenshot({path:'output/Bestiary/Enemy-lineup.png'})
 }finally{await browser.close()}
})().catch(e=>{console.error(e.message.slice(0,500));process.exitCode=1})
