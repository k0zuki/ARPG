from playwright.sync_api import sync_playwright
from pathlib import Path
root=Path(__file__).resolve().parents[2]
with sync_playwright() as pw:
 br=pw.chromium.launch(executable_path='/usr/bin/chromium',args=['--disable-gpu'])
 page=br.new_page(viewport={'width':1420,'height':1030})
 errors=[]
 page.on('pageerror',lambda e: errors.append(str(e)))
 page.set_default_timeout(4000)
 page.route('https://planner.test/**',lambda route:route.fulfill(path=root/'output/VELNIO-NESTI-Planner.html',content_type='text/html'))
 page.goto('https://planner.test/')
 page.wait_for_timeout(250)
 def capture(name):page.screenshot(path=str(root/'scratch'/(name+'.png')),full_page=True)
 print(errors)
 capture('loadout')
 page.click('nav [data-tab=tree]',timeout=2500)
 capture('tree')
 page.click('[data-clear]')
 for n in ['30','35','36','37','38']:
  page.locator('g[data-node="'+n+'"]').click()
  page.locator('[data-spend]').click()
 assert page.evaluate('b.nodes.length')==5
 page.click('nav [data-tab=links]')
 page.select_option('#extra','swarm')
 page.fill('#search','chain')
 page.click('[data-link=chain]')
 assert page.evaluate('check.sets[3].active.has("chain")')
 page.click('nav [data-tab=tree]');page.click('[data-clear]')
 assert page.evaluate('check.sets[3].missing.chain.length')==1
 page.click('[data-undo]')
 assert page.evaluate('check.sets[3].active.has("chain")')
 with page.expect_download() as save: page.click('[data-save]')
 save.value.save_as(root/'scratch/saved.json')
 page.click('[data-new]')
 page.set_input_files('#upload',root/'scratch/saved.json')
 page.wait_for_function('b.slots.length===4')
 page.reload()
 assert page.evaluate('b.slots.length')==4
 for i in range(8):
  page.select_option('#example',str(i))
  assert page.evaluate('check.ready===check.total')
 page.select_option('#example','0')
 page.click('[data-unlink=heavy]')
 page.click('[data-unlink=fracture]')
 assert page.evaluate('!!check.sets[0].missing.shards')
 page.click('[data-tab=guide]')
 for w in [380,760,1024,1440]:
  page.set_viewport_size(dict(width=w,height=880))
  for t in ['guide','tree','links']:
   page.click('nav [data-tab='+t+']')
   assert page.evaluate('document.documentElement.scrollWidth')<=w,(w,t)
  if w==380:capture('mobile')
 assert not errors,errors
 print('Tree, dependencies, switching tabs, import/export, persistence, eight examples, four widths passed')
 br.close()
