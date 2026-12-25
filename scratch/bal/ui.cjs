const {chromium}=require('playwright'),assert=require('node:assert/strict');
(async()=>{
let b=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--disable-dev-shm-usage']})
try{
const p=await b.newPage({viewport:{width:1280,height:950},offline:true});let errors=[];
p.on('pageerror',x=>{console.log(x.message);errors.push(x.message)});
await p.route('https://local.invalid/**',r=>r.fulfill({path:'outputs/skuodas-balance/First-Crossing.html'}));await p.goto('https://local.invalid/');
await p.evaluate(async()=>{await window.ready;return true});
await p.screenshot({path:'scratch/bal/front.png'});
await p.click('[data-screen=duel]');
await p.screenshot({path:'scratch/bal/duel.png'});
assert.equal(await p.locator('#damage .value').first().textContent(),'80');
await p.selectOption('#conversion','lightning');await p.check('#rain');assert.equal(await p.locator('#damage .value').first().textContent(),'152');
await p.click('#reset');await p.check('#broken');assert.equal(await p.locator('#damage .value').first().textContent(),'120');
await p.click('[data-screen=book]');await p.click('[data-k=night]');await p.click('tr[data-id="night.vele"]');
assert.equal(await p.locator('#foe').inputValue(),'night.vele');
const pairs=await p.evaluate(()=>{let n=0;for(let h of db.heroes)for(let f of db.enemies){
 $('hero').value=h.id;$('foe').value=f.id;$('weapon').value=h.starter;duel();n++;if($('damage').textContent.includes('NaN'))throw Error('Missing number')
}return n});console.log('matchups',pairs);
await p.click('[data-screen=test]');await p.click('#again');await p.selectOption('#who','keeper');
await p.locator('#trace').screenshot({path:'scratch/bal/plot.png'});
await p.setViewportSize({width:390,height:884});for(let id of ['test','duel','book']){await p.click('[data-screen='+id+']');if(id==='duel')await p.screenshot({path:'scratch/bal/small.png'});assert.equal(await p.evaluate(()=>document.documentElement.scrollWidth),390)}
assert.equal(errors.length,0);console.log('UI OK')
}finally{await b.close()}
})().catch(err=>{console.error(err.message.slice(0,480),err.stack.slice(0,320));process.exitCode=1})
