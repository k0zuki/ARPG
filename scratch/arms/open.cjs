const {chromium}=require('playwright'),fs=require('fs');
module.exports=async function run(fn,full=false){
 const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']});
 let errors=[];
 try{
 const p=await browser.newPage({viewport:{width:1380,height:940},deviceScaleFactor:1,offline:true});
 p.on('pageerror',e=>{errors.push(e.message);console.log('Error',e.message.slice(0,200))});
 p.on('console',m=>{if(m.type()==='error')console.log(m.text().slice(0,120))});
 await p.addInitScript(()=>window.testing=true);
 await p.route('https://local.invalid/**',r=>{let file=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:full?'output/Arsenal/The-Arsenal.html':'Arms/'+(file||'Explore.html')})});
 await p.goto('https://local.invalid/',{timeout:90000});await p.evaluate(async()=>{await window.loaded;return true});
 await fn(p);
 if(errors.length)throw Error(errors[0]);
 }catch(e){console.error(e.message.slice(0,480),e.stack.slice(0,520));process.exitCode=1}
 finally{await browser.close()}
}
