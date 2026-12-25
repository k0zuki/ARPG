const {chromium}=require('playwright'),fs=require('fs');
(async()=>{
 const browser=await chromium.launch({executablePath:'/usr/bin/chromium',args:['--no-sandbox','--disable-dev-shm-usage']})
 try{
 const p=await browser.newPage({viewport:{width:1360,height:940},deviceScaleFactor:1,offline:true});
 await p.route('https://local.invalid/**',r=>{let file=decodeURIComponent(new URL(r.request().url()).pathname.slice(1));return r.fulfill({path:file?file:'scratch/rev/comparison.html'})});
 fs.writeFileSync('scratch/rev/comparison.html',`<!doctype html><meta charset="utf-8"><style>
 @font-face{font-family:Ink;src:url('/Forest/art/NotoSerif-Regular.ttf')}
 @font-face{font-family:Salt;src:url('/Forest/art/NotoSans-Bold.ttf')}
 body{margin:0;background:#0d1416;color:#f6e5c4;padding:22px 30px 24px}
 header{display:flex;justify-content:space-between;align-items:center;padding:0 0 17px;border-bottom:1px solid #695536;font:31px Ink}
 small{color:#d8aa67;font:13px Salt;letter-spacing:2px;text-transform:uppercase}
 main{display:grid;grid-template-columns:640px 640px;gap:14px 20px;margin-top:18px}
 img{width:640px;height:360px;outline:1px solid #594d38}p{font:16px Ink;color:#d4cbba;margin-bottom:0}
 </style>
 <header>Forest near Skuodas<small>Žemaitija &nbsp; / &nbsp; Light and terrain</small></header>
 <main><small>First pass</small><small>Revised</small>
 <img src="/scratch/rev/old-1.png"><img src="/scratch/rev/new-1.png">
 <img src="/scratch/rev/old-3.png"><img src="/scratch/rev/new-3.png"></main>
 <p>Burned Farm at night and the western approach to Alder Ford at midday. Both pairs use the same camera position and time of day.</p>`)
 await p.goto('https://local.invalid/');await p.evaluate(async()=>{await document.fonts.ready;return true});
 await p.locator('body').screenshot({path:'output/Skuodas/Light-and-terrain.png'})
 }finally{await browser.close()}
})().catch(e=>{console.error(e.message.slice(0,500));process.exitCode=1})
