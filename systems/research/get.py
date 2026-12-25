from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
from lxml import html
import subprocess,json
urls={'Resources':'https://docs.godotengine.org/en/4.7/tutorials/scripting/resources.html','GDExtension':'https://docs.godotengine.org/en/4.7/tutorials/scripting/cpp/gdextension_cpp_example.html','MultiMesh':'https://docs.godotengine.org/en/4.7/tutorials/performance/using_multimesh.html','Audio timing':'https://docs.godotengine.org/en/4.7/tutorials/audio/sync_with_audio.html','Unity Burst':'https://docs.unity3d.com/Packages/com.unity.burst@1.8/manual/index.html','Unity jobs':'https://docs.unity3d.com/6000.0/Documentation/Manual/job-system-overview.html','MonoGame':'https://docs.monogame.net/articles/getting_to_know/whatis/index.html','Godot license':'https://godotengine.org/license/'}
out=Path('systems/research')
def get(k):
 a=subprocess.run(['curl','-sSL','--max-time','20',urls[k]],capture_output=True)
 if a.returncode or len(a.stdout)<300: print('failed',k,a.stderr);return
 page=html.fromstring(a.stdout)
 words=' '.join(' '.join(t.text_content().split()) for t in page.xpath('//title|//main|//div[@id="content-wrap"]|//h1|//p'))
 print(k,len(words),words[:350]);(out/(k+'.txt')).write_text(words)
with ThreadPoolExecutor(5) as pool:list(pool.map(get,urls))
(out/'sources.json').write_text(json.dumps(urls))
