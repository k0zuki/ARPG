<!doctype html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Velnio Nešti · The arsenal at Skuodas</title>
<style>
@font-face{font-family:Ink;src:url("@SERIF@")}@font-face{font-family:Salt;src:url("@SANS@")}
:root{color-scheme:dark;--ink:#091012;--line:#423f30;--muted:#a9b0a7;--gold:#dfa95d;--cream:#f2e3c3;--smooth:#1c2524;--teal:#98cbc1}
*{box-sizing:border-box}
body{margin:0;background:#060b0c;color:var(--cream);font:14px/1.53 system-ui,sans-serif}
button,select,input{font:inherit;color:inherit;cursor:pointer;min-width:0}button,select{border:0;background:none;text-align:left;padding:0}
button:hover,select:hover{color:#ffd892}button:disabled,select:disabled{opacity:.42;cursor:default}
button:focus-visible,select:focus-visible,input:focus-visible{outline:2px solid var(--gold);outline-offset:2px}
select{background-color:#101818;border:1px solid #474737;padding:7px 10px;border-radius:2px;max-width:100%}option,optgroup{background:#121a1c;color:#eadac0}
section,h1,h2,h3,p{margin:0}h1,h2,h3{font-weight:400;font-family:Ink,serif}
main{width:min(1460px,100%);margin:0 auto;background:#0e1517;box-shadow:0 12px 70px #000b}
header,.row,.toolbar,.between{display:flex;align-items:center;gap:12px}
header,.between,.toolbar{justify-content:space-between}
header{height:67px;padding:0 22px;background:#0b1214;border-bottom:1px solid var(--line)}
header h1{font-size:20px;letter-spacing:.16em}
.mark{width:24px;stroke:var(--gold);stroke-width:1.55;fill:none}
small,.tiny,.btn,.seg button,label,summary{font:11px/1.55 Salt,sans-serif;letter-spacing:.12em;text-transform:uppercase}
small,.tiny,label{color:var(--gold)}
h2{font-size:clamp(25px,2.7vw,39px);line-height:1.15;letter-spacing:-.03em}
h3{font-size:21px}p{color:#bfc2b7}#library{width:234px}
.btn{display:inline-flex;align-items:center;justify-content:center;gap:6px;min-height:33px;border:1px solid #615235;padding:7px 12px;letter-spacing:.07em;color:#e5c28a;white-space:nowrap}button.active,.btn:hover{background:#28251f;border-color:#967344;color:#f6cb84}
.btn.go{color:#171711;background:#d3a462;border-color:#dbb071}.btn.go:hover{background:#f4c783}
.grid{display:grid;grid-template-columns:18% 55% 27%;min-height:674px}
aside{padding:21px 14px;border-right:1px solid var(--line)}
#bases{margin-top:13px;display:grid;gap:1px}
#bases button{display:flex;align-items:center;gap:10px;position:relative;width:100%;min-height:48px;padding:4px 8px;font:15px Ink;color:#d0cab7;border-bottom:1px solid #283131}
#bases button.active{color:var(--cream);box-shadow:inset 2px 0 var(--gold);background:linear-gradient(90deg,#403023,#211e19)}
#bases button:hover{background:#222827}#bases .art{width:36px;height:36px;flex-shrink:0}
#bases i{color:var(--teal);font:12px Salt;margin-left:auto}
.middle{min-width:0;background:#101719}
.identity{position:relative;display:grid;grid-template-columns:115px 1fr;align-items:center;gap:10px;min-height:142px;padding:14px 20px 14px 12px;background:linear-gradient(110deg,#25251e,#151d1d 57%,#101719)}
#heroicon{width:107px;filter:drop-shadow(3px 5px 5px #0008)}
.identity h2{margin:3px 0 7px}.identity p{max-width:650px;font-size:13px;line-height:1.43}
#stage{aspect-ratio:16/9;position:relative;width:100%;overflow:hidden;isolation:isolate;border-block:1px solid var(--line);background:#0b1114}
#view{display:block;width:100%;height:100%;image-rendering:pixelated}
#stage:after{content:'';position:absolute;inset:0;pointer-events:none;background:linear-gradient(#03070abf,transparent 17%,transparent 84%,#05090dc9)}
#stage .between{position:absolute;inset:12px 15px auto;z-index:1}
#stage .bottom{inset:auto 15px 11px;gap:6px}
#stage .bottom span{font:12px Salt;color:#dcd2b9;text-shadow:0 1px 3px #000}
#stage .tiny{color:#f5dcad;text-shadow:0 1px 3px #000}
#stage button{padding:4px 9px;background:#0c1416ae;font:11px Salt;color:#dbc598;border:1px solid #a48d5c66}
#stage button:hover,#stage button.active{background:#594630c9;color:#fff4cc}
.toolbar{padding:10px 14px;gap:9px;min-height:56px;border-bottom:1px solid var(--line)}
#cursor{flex:1;accent-color:var(--gold);height:12px;min-width:44px}
#timer{white-space:nowrap;font:12px Salt;color:var(--muted);font-variant-numeric:tabular-nums}
.toolbar select{padding:5px;font-size:13px}
#pause{min-width:66px}
.seg{display:flex}.seg button{border:1px solid #5b523a;min-height:32px;padding:6px 10px;letter-spacing:.05em}.seg button+button{border-left:0}
#stage:fullscreen{height:100%;background:#030604;display:flex;align-items:center}#stage:fullscreen canvas{object-fit:contain}
.under{padding:14px 18px}.under .row{flex-wrap:wrap;gap:8px}.under select{font-size:13px;padding:5px 9px;flex:1}
#desc{margin-top:10px;font:15px/1.48 Ink;color:#dad2bf}
#tools{padding:20px 18px;border-left:1px solid var(--line);display:flex;flex-direction:column;gap:14px;background:#0e1617}
#tools .row{gap:7px}
#cast{display:flex;align-items:center;gap:6px}
#cast button{position:relative;width:calc((100% - 18px)/4);height:56px;display:grid;place-items:center;border:1px solid #484539;background:#111b1c;font:22px Ink;color:#b4986e}
#cast .active{border-color:var(--gold);background:#332c20}
#cast i{position:absolute;font:11px Salt;top:3px;left:6px;color:#beb096}
#cast .art{width:39px;height:39px}
#tools .line{border-top:1px solid var(--line);padding-top:13px}
#sockets{display:grid;gap:4px;margin-top:8px}
.sock{display:flex;align-items:center;border:1px solid #363b34;background:#141e1f;min-height:43px;gap:7px}
.sock button:first-child{display:flex;align-items:center;gap:11px;padding:6px 9px;flex:1;font:14px Ink}
.sock canvas{width:28px;height:28px;image-rendering:pixelated;flex-shrink:0}.sock .cross{padding:8px 12px;font-size:16px;color:#ba9f74}
.sock.idle{border-style:dashed;color:#aab1a1;background:transparent}.sock.idle button:first-child{color:#a7afa1;font:13px system-ui}.idle b{width:28px;text-align:center;font-weight:400;font-size:17px}
.sock.sleep{opacity:.78;background:#2c1f19;color:#f3b192}
#detail{border-top:1px solid var(--line);padding-top:10px;font-size:13px;min-height:95px}
#detail .watch{color:#e4cfaa;margin-top:5px}#detail strong{color:var(--teal);font-weight:500;display:block;margin:3px 0}
#quick{margin-top:auto;display:grid;grid-template-columns:1fr 1fr;gap:7px}
#quick .btn{width:100%;padding:7px 4px;white-space:normal;text-align:center}
.acts{font-size:12px;color:#b6bca9}
footer{padding:13px 22px;border-top:1px solid var(--line);color:#909c93;font-size:12px;background:#0a1112}
summary{cursor:pointer;color:var(--gold)}details p{max-width:970px;font-size:14px;margin:12px 0}#banner{min-height:21px;color:#e9ba76;font-size:13px}
dialog{background:#101819;border:1px solid #756348;color:var(--cream);width:min(935px,96%);padding:22px;max-height:91dvh;box-shadow:0 20px 90px #000c}dialog::backdrop{background:#020709ca}
#filters{display:flex;flex-wrap:wrap;gap:5px;margin:12px 0}#filters button{font:12px Salt;padding:6px 10px;border:1px solid var(--line)}
#grip{display:flex;align-items:center;gap:14px;flex-wrap:wrap}#grip input{background:#0c1314;border:1px solid #55543c;color:var(--cream);height:34px;padding:8px;flex:1;min-width:130px}
#pool{display:grid;grid-template-columns:1fr 1fr;gap:8px;overflow:auto;max-height:55vh;padding:1px 7px 2px 1px;scrollbar-color:#786142 #151c1c}
.opt{display:grid;grid-template-columns:30px 1fr;gap:10px;align-content:start;border:1px solid #38433e;padding:12px;background:#152020;text-align:left}
.opt .art{width:38px;height:38px;margin-left:-4px}.opt canvas{width:29px;image-rendering:pixelated}.opt p{font-size:13px;line-height:1.4;margin-top:4px}
.opt h3{font-size:16px}.opt:hover{border-color:#c49b5b}.opt .hint{color:#d8aa71;font:12px Salt}.opt:disabled{opacity:.57}
#help{color:var(--muted);font-size:13px;margin:8px 0}
@media(min-width:1470px){main{margin:2vh auto}}
@media(max-width:1180px){.grid{grid-template-columns:19% 52% 29%}#bases button{font-size:13px;gap:6px;padding:4px}aside,#tools{padding:14px 10px}#tools .btn,.btn{font-size:10px}.identity{grid-template-columns:89px 1fr}#heroicon{width:84px}#bases .art{width:31px;height:31px}header h1{font-size:16px}.identity p{font-size:12px}.row{gap:7px}#library{width:185px}.toolbar{padding-inline:7px;gap:5px}.seg button{padding:4px}.sock button:first-child{font-size:13px;gap:6px}#quick .btn{font-size:10px}}
@media(max-width:970px){.grid{grid-template-columns:65% 35%}aside{grid-column:span 2;border-bottom:1px solid var(--line);padding:5px 12px}aside>div:first-child{display:none!important}#bases{display:flex;overflow:auto;margin:0}#bases button{min-width:45px;padding:4px;justify-content:center;flex:1}#bases span{display:none}header{padding:0 12px}.wide{display:none}#tools{gap:9px}.identity{min-height:123px}#bases i{position:absolute;right:2px;top:2px}}
@media(max-width:760px){header{height:auto;min-height:76px;flex-wrap:wrap;gap:7px;padding:9px 10px}header h1{font-size:15px}header>.row:last-child{flex:1 1 420px;justify-content:space-between}#library{flex:1;width:auto}header .btn{padding:6px;font-size:9px}.grid{display:block}.toolbar{flex-wrap:wrap}#tools{border-top:1px solid var(--line);padding:13px}#cast button{height:48px}#pool{grid-template-columns:1fr}dialog{padding:13px}.under{padding:12px}#desc{font-size:13px}.under .row{gap:5px}#stage .bottom span{font-size:10px}#timer{font-size:10px}#pause{min-width:46px;padding:5px}#stage .bottom{inset:auto 8px 6px}#stage .between:not(.bottom){inset:6px 8px auto}#stage button{font-size:10px;padding:3px 5px}.identity{grid-template-columns:66px 1fr;padding:12px;gap:11px;min-height:106px}#heroicon{width:66px}.identity h2{font-size:24px}.tiny,small{font-size:10px}.toolbar select{font-size:12px}.seg button{font-size:10px;padding:4px 7px}#bases button{min-width:42px}#tools .between{gap:7px}.under select{min-width:115px;max-width:calc(50% - 4px)}footer{padding:12px}.row{gap:6px}}
.output{display:flex;align-items:center;gap:8px;flex-wrap:wrap;margin-top:12px}
.output button{font-size:10px;padding:4px 10px;min-height:28px}
.output small{margin-right:auto;letter-spacing:.08em}
#inspectArt{cursor:zoom-in}
#inspectArt:hover{filter:brightness(1.18)}
#artifact{width:min(720px,94%);background:radial-gradient(ellipse at 42% 50%,#343028 0%,#111819 65%)}
#artifact .plate{display:flex;align-items:center;justify-content:center;gap:4%}
#artifact .art{width:63%;max-height:62vh;object-fit:contain;filter:drop-shadow(3px 11px 9px #0009)}
#artifact .pixel{width:26%;image-rendering:pixelated}
#artifact .row{justify-content:center;flex-wrap:wrap}
#roll{color:#e2b974}
@media(max-width:760px){
 header>.row:last-child{min-width:0;display:grid;grid-template-columns:1fr auto auto auto}
 #library{width:100%;min-width:0;font-size:12px}
 #stagePick,#trigger,#player{flex:1 1 43%;max-width:100%}
 .output small{flex:1 0 100%}
}
@media(max-width:530px){
 header>.row:last-child{grid-template-columns:1fr auto auto}
 #library{grid-column:1/-1}
 #player{flex-basis:100%}
}
</style></head>
<body><main>
<header>
<div class="row"><svg class="mark" viewBox="0 0 36 36"><path d="M18 1 35 18 18 35 1 18Z M18 6 30 18 18 30 6 18Z M18 12 24 18 18 24 12 18Z M5 5l8 8m10 10 8 8M5 31l8-8m10-10 8-8"/></svg><h1>VELNIO NEŠTI</h1><small> &nbsp; / &nbsp; Arsenal</small></div>
<div class="row"><select id="library" aria-label="Example builds"></select><button class="btn" id="samples">42 support studies</button><button class="btn" id="load">Import</button><button class="btn" id="save">Export</button><input id="upload" type="file" accept=".json,application/json" hidden></div></header>
<div class="grid">
<aside><div class="between"><small>Basic skills</small><span class="tiny">12</span></div><div id="bases"></div></aside>
<div class="middle">
<div class="identity"><button id="inspectArt" title="Inspect and save the equipment art" aria-label="Inspect equipment"><canvas id="heroicon" width="627" height="627"></canvas></button><div><small id="item"></small><h2 id="title"></h2><p id="note"></p></div></div>
<div id="stage"><canvas id="view" width="384" height="216" aria-label="Animated equipment and skill demonstration"></canvas>
<div class="between"><span class="tiny" id="place"></span><div class="row"><button id="crowd">Crowd</button><button id="zoom">Wide</button><button id="full">Fullscreen</button></div></div>
<div class="between bottom"><span id="spell"></span><span id="caption"></span></div></div>
<div class="toolbar"><button class="btn" id="pause">Pause</button><input id="cursor" type="range" min="0" max="1000" value="0" aria-label="Animation time"><span id="timer"></span><select id="speed" aria-label="Playback speed"><option value="1">1×</option><option value=".5">½×</option><option value=".25">¼×</option></select><div class="seg"><button id="bare">Bare</button><button id="linked" class="active">Linked</button></div></div>
<div class="under">
<div class="row"><select id="player" aria-label="Actor"></select><select id="stagePick" aria-label="Location"><option>Split Oak</option><option>Alder Ford · Rain</option><option>Burned Farm</option><option>Split Oak · Night</option></select><select id="trigger" aria-label="Trigger example"><option value="0">Show triggers</option><option value="1">First cast</option><option value="3">Third cast</option><option value="4">Fourth cast</option></select></div>
<div id="desc"></div>
<div class="output"><small>Transparent PNG</small><button class="btn" id="still">Frame</button><button class="btn" id="strip">Cast sheet</button><button class="btn" id="fx">Effects sheet</button></div></div>
</div>
<div id="tools">
<div class="between"><small>Active skills</small><button class="btn" id="multi">Play together</button></div>
<div id="cast"></div>
<div class="between"><button class="acts" id="remove">Remove active</button><button class="acts" id="one">Fresh start</button></div>
<div class="line"><div class="between"><small id="linkedTo">Links</small><button id="roll" class="acts" title="Try a new set of live supports">Roll links</button><button id="clear" class="acts">Clear links</button></div><div id="sockets"></div></div>
<div id="detail"></div>
<div id="quick"><button class="btn" id="signature">Signature set</button><button id="edit" class="btn go">Choose support</button></div>
<div id="banner" role="status"></div>
</div>
</div>
<footer><details><summary>About the study &nbsp; / &nbsp; Timing, triggers and controls</summary>
<p>Select a basic skill to replace the current one. Use the plus sign to add a second, third or fourth skill. Select a filled socket to inspect it. A dimmed socket keeps its place but contributes no effect. Switching to Bare keeps your build and hides its links and talents. Fresh start restores this skill’s original user and clears the rest of the build.</p>
<p>The forest is staged for comparison. Scrub or use Space to pause, ← and → to step and B to compare. Each loop shows one exchange, including the answer to a call. Play together offsets entries by 0.36 s for readability. The listed interval is the planner’s value. The animation loop is independent of cooldowns.</p>
<p>Show triggers stages representative moments together, including a prior charge, a broken guard, a paid cost, a cursed death or a previous call when required. First, third and fourth cast isolate recurring cues. Shared sources are assumed to have reached a target. Rain alone does not grant Wet. The characters and targets illustrate relative size. This study does not simulate health, precise hits, damage, talents in full or combat AI.</p>
<p>Frame saves the current pose and effects. Each sheet contains 36 frames of the selected exchange, six across and six down. Cast includes the character. Effects keeps only the skill layers. The filename includes the cell dimensions and total duration in milliseconds. Each cell has the same centre point. The two calls of a song or drum begin 48 pixels either side of centre.</p>
<p>Import and Export use the planner’s version 1 JSON. Current hero, chosen talents, patron and sockets travel with a build. Use the planner for talent allocation. The two shared tools use Skirgaila and Krivis as models.</p>
</details><div id="talents"></div></footer>
</main>
<dialog id="modal"><div class="between"><h3 id="modTitle"></h3><button class="btn" id="close">Close</button></div><p id="help"></p><div id="grip"><input id="query" type="search" placeholder="Find a support" aria-label="Filter choices"><div id="filters"></div></div><div id="pool"></div></dialog>
<dialog id="artifact"><div class="between"><h3 id="artName"></h3><button class="btn" id="dismiss">Close</button></div>
<div class="plate" id="pair"></div><div class="row"><button id="previous" class="btn" aria-label="Previous item">←</button><button class="btn" id="large">Menu PNG</button><button class="btn" id="small">Sprite PNG</button><button class="btn" id="next" aria-label="Next item">→</button></div></dialog>
<script>const data=@DATA@,assets=@ART@,atlas=@ATLAS@;
@SCRIPT@
</script><!-- @LICENSE@ --></body></html>
