from playwright.sync_api import sync_playwright
from pathlib import Path
src=Path('output/crossing-voices.html').read_text()
with sync_playwright() as p:
 b=p.chromium.launch(executable_path='/usr/bin/chromium',args=['--disable-gpu'])
 for w in [736,320]:
  for dark in [True,False]:
   page=b.new_page(viewport={'width':w,'height':510})
   errors=[]
   page.on('pageerror',lambda e:errors.append(str(e)))
   page.set_content("""<style>:root{--background:%s;--foreground:%s;--viz-series-1:#ad791c;--viz-series-2:#28949d;--muted-foreground:#758580}body{font:14px sans-serif;background:var(--background);color:var(--foreground)}.viz-controls,.viz-row{display:flex;flex-wrap:wrap;gap:8px;align-items:center} button{padding:7px;background:var(--background);color:var(--foreground);border:1px solid grey;border-radius:4px}button[aria-pressed=true]{background:var(--foreground);color:var(--background)}</style>"""%(('#151b20','#f5ede1') if dark else ('#fff','#23282a'))+src)
   assert page.locator('output').inner_text().startswith('2 of')
   page.screenshot(path=f'tmp/pdfs/viz{w}-{dark}.png',full_page=True)
   for label,value in [('Hold still',0),('Retreat left',1),('Cut right',2)]:
    page.get_by_text(label,exact=True).click()
    assert page.locator('output').inner_text().startswith(str(value)+' of')
   if w==320 and dark:
    page.get_by_text('Replay',exact=True).click()
    page.wait_for_timeout(2250)
    assert page.locator('output').inner_text().startswith('2 of')
   assert not errors,errors
   assert page.evaluate('document.documentElement.scrollWidth')<=w
   print(w,dark,'ok')
   page.close()
 b.close()
