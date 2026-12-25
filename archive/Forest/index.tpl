<!doctype html>
<html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1,viewport-fit=cover"><title>Forest near Skuodas · Velnio Nešti</title>
<style>
@font-face{font-family:Ink;src:url("@@font1@@")}
@font-face{font-family:Salt;src:url("@@font2@@")}
:root{color-scheme:dark;--bg:#0a1012;--flax:#efdfbf;--gold:#dda55c;--text:#b5bbaf;--line:#57462f}
*{box-sizing:border-box}
body{margin:0;min-height:100dvh;background:#070c0e;color:var(--flax);display:flex;align-items:center;justify-content:center;font:14px/1.5 system-ui,sans-serif}
button,select{font:inherit;color:inherit;background:none;border:0;cursor:pointer;padding:0}
button:hover,select:hover{color:#ffcb77}button:focus-visible,select:focus-visible{outline:2px solid #e8ad5a;outline-offset:2px}
#folio{width:min(100%,1600px,calc((100dvh - 124px)*1.7778));min-width:min(100%,800px);background:#0d1416;box-shadow:0 12px 45px #000b}
main{width:100%;position:relative;container-type:inline-size}
header,footer,.row{display:flex;align-items:center;gap:12px}
header{height:51px;justify-content:space-between;border-bottom:1px solid var(--line);padding:0 1.65%}
h1{font:normal 16px Ink,serif;letter-spacing:.2em;display:flex;gap:14px;align-items:center;margin:0}
.mark{width:20px;height:20px;fill:none;stroke:var(--gold);stroke-width:1.55}
.small,header button,.badge{font:11px/1.4 Salt,sans-serif;text-transform:uppercase;letter-spacing:.125em}
.small{color:var(--gold)}
header button{color:#c3c6b8;padding:8px 4px}header button[aria-pressed=true]{color:var(--gold)}
header .row{gap:20px}button b{color:#988262;padding-right:4px;font-weight:normal}
#frame{aspect-ratio:16/9;width:100%;position:relative;background:#0a0f10;overflow:hidden}
#play,#hud,#cover,#guide,#overview{position:absolute;inset:0;width:100%;height:100%}
#play{image-rendering:pixelated;cursor:crosshair;touch-action:none}
#hud{pointer-events:none}
#mini{position:absolute;right:1.7%;top:3%;width:13%;height:16%;border:1px solid #c0904d99;background:#07101296;box-shadow:0 3px 19px #0006}
#mini:hover{border-color:var(--gold)}
#radar{width:100%;height:100%;display:block}
#cover{object-fit:cover}
#guide{background:linear-gradient(90deg,rgba(6,12,16,.22),rgba(7,13,16,.39) 30%,rgba(8,15,19,.97) 63%);display:flex;justify-content:flex-end;align-items:center;padding-right:3.6%}
#guide>div{width:41%}
h2{font:normal 3.1cqw/1.2 Ink;margin:.8cqw 0 1.7cqw}
p{font:1.17cqw/1.48 system-ui;margin:1.3cqw 0;color:#d0d1bf}
#guide em{font:1.5cqw Ink;color:var(--flax)}
#guide .small,#overview .small{font-size:.92cqw}
#overview{background:#0c1416;display:grid;grid-template-columns:68% 32%;align-items:center;padding:1.3%}
#chart{display:block;width:100%;aspect-ratio:1000/710;cursor:pointer}
#side{padding:1cqw 1cqw 1cqw 2cqw;border-left:1px solid var(--line)}
#side h2{font-size:2.55cqw}#sites{display:grid;gap:.22cqw;margin:.86cqw 0 1.45cqw}
#sites button{display:flex;text-align:left;gap:1cqw;font:1.31cqw/1.85 Ink;color:#d0cab7}
#sites button:hover,#sites button.on{color:#ffba64;background:#49372255}
#sites span{font:.98cqw/2.5 Salt;color:#c0925e;padding-left:.5cqw}
#route,.primary{width:100%;border:1px solid #725a37;padding:.7cqw 1cqw;font:1.13cqw Salt;background:#101719}
.primary{color:#141816;background:#dbad68;margin-top:.7cqw;border-color:#e4ba79}
.primary:hover{color:#110f0d;background:#f2c583}
.paceRow{display:flex;justify-content:space-between;align-items:center;margin:.55cqw 0 0;font:1.04cqw/1.3 system-ui;color:#b5beaf}
#pace{color:#ecd7b5;font-family:Salt;padding:.3cqw .6cqw;border:1px solid #725a37;font-size:max(12px,1.04cqw)}
#pace:hover{border-color:var(--gold);color:var(--gold)}
#route{color:#ecd7b5}
#stop{position:absolute;inset:0;background:#03090b80;display:flex;align-items:center;justify-content:center;flex-direction:column;gap:18px;font:3.2cqw Ink;cursor:pointer}
footer{justify-content:space-between;padding:0 1.35%;border-top:1px solid var(--line);height:70px;gap:0}
footer button{text-align:left;display:flex;flex-direction:column;gap:2px;white-space:nowrap;justify-content:center;padding:.1em 1.2%}
footer button+button{border-left:1px solid #473b2b}
footer button span{font:11px Salt;letter-spacing:.08em;text-transform:uppercase;color:#bfa173}
footer button i{font:normal 14px/1.55 Ink}footer button:hover i{color:#ffd799}
footer #audio,footer #flash,footer #rate{min-width:59px}
footer #walk{padding-right:0}
[hidden]{display:none!important}
#wait{position:absolute;inset:0;background:#0d171a;display:grid;place-items:center;z-index:5}
@media(max-width:1060px){header .row{gap:10px}footer button i{font-size:12px}footer button span{font-size:10px}header{height:42px}footer{height:60px}h1{font-size:14px}header button{font-size:10px}#folio{min-width:0;width:min(100%,max(730px,calc((100dvh - 103px)*1.7778)))}}
@media(max-width:740px){h1{font-size:12px;gap:7px;letter-spacing:.08em}header .row{gap:5px}header button{font-size:9px;letter-spacing:.06em}header button b,.mark,#walk{display:none!important}footer{display:grid;grid-template-columns:repeat(3,1fr);height:108px;padding:4px 0}footer button{padding-left:12%}footer button:nth-child(4){border:none}footer button i{font-size:12px}#folio{min-width:100%}#mini{width:16%;height:19%}.hideSm{display:none}}
@media(max-width:530px){#folio:has(#overview:not([hidden])) #frame{aspect-ratio:auto;height:660px}#overview{display:block;font-size:14px}#side{border:0;padding:2px 6%}#side h2{font-size:19px}#side .small,#overview .small{font-size:10px}#sites{grid-template-columns:1fr 1fr;gap:4px}#sites button,#sites span,#route,.primary,#timing{font-size:12px}#route,.primary{padding:9px}#folio:has(#guide:not([hidden])) #frame{aspect-ratio:auto;height:500px}#guide{padding:7%;background:#030b0ed9}#guide>div{width:100%}#guide .small{font-size:11px}h2{font-size:22px}p{font-size:13px;margin:12px 0}#guide em{font-size:16px}}
#edge{color:var(--flax);background:#10181a}#edge:hover{color:var(--gold)}@media(max-width:450px){header .row{gap:4px}header button{padding:4px 2px;font-size:8px}h1{font-size:10px;letter-spacing:.08em}}
</style></head>
<body>
<div id="folio"><header>
<h1><svg class="mark" viewBox="0 0 36 36"><path d="M18 1 35 18 18 35 1 18Z M18 6 30 18 18 30 6 18Z M18 12 24 18 18 24 12 18Z M5 5l8 8m10 10 8 8M5 31l8-8m10-10 8-8"/></svg>VELNIO NEŠTI</h1>
<div class="row"><button id="info"><b>G</b> Field notes</button><button id="bounds" title="Trace the walking limits" aria-pressed="false"><b>B</b> Edges</button><button id="map"><b>M</b> Map</button><button id="pause"><b>P</b> Pause</button><button class="hideSm" id="wide">Fullscreen</button></div></header>
<main><div id="frame">
<canvas id="play" width="640" height="360" aria-label="Walk through the forest using WASD, arrows or by tapping the ground."></canvas>
<canvas id="hud" width="1280" height="720"></canvas>
<button id="mini" aria-label="Open map"><canvas id="radar" width="200" height="135"></canvas></button>
<div id="stop" hidden>Paused<span class="small">Tap to resume</span></div>
<img id="cover" hidden alt="A split oak overlooks Alder Ford and the smoking farm.">
<div id="guide" hidden><div>
<span class="small">Žemaitija &nbsp; / &nbsp; 1259</span><h2>Forest near Skuodas</h2>
<p><em>Follow the smoke west.</em> Cross on the pale stones at Alder Ford or take the planks to the north. The cart road opens out beneath the watch platform.</p>
<p>Walk with WASD, arrows or a tap. M opens timed routes. B traces solid obstacles in amber and deep water in blue.</p>
<p>One day lasts eight minutes. Daylight favours fire, darkness favours spirit. Rain adds 10% to cold and lightning. Only the shallows apply Wet here.</p>
<p>Try song, fire and lightning with 1, 2 and 3. Power is shown before armour. The figures in the outer woods are scenery.</p>
<div class="row"><button class="primary" id="back">Return to forest</button><button class="primary" id="edge">Visit the treeline</button></div></div></div>
<section id="overview" hidden><canvas id="chart" width="1000" height="710" aria-label="Map of seven landmarks with the chosen route. Tap the terrain to walk there."></canvas>
<div id="side"><div class="small">Žemaitija &nbsp; / &nbsp; Area I</div><h2>Forest near Skuodas</h2><div class="small">Jump to a landmark</div><div id="sites"></div>
<label class="small" for="route">Walk a route</label><select id="route"></select><div class="paceRow"><div id="timing"></div><button id="pace" title="Change movement speed for all walks">Speed · Base ↻</button></div><button id="begin" class="primary">Start walk</button>
</div></section>
<div id="wait"><span class="small" id="loading">Entering the forest…</span></div>
</div></main>
<footer>
<button id="time" title="Change the time of day"><span>T &nbsp; Time of day</span><i></i></button>
<button id="weather" title="Cycle through automatic, clear, rain and storm"><span>R &nbsp; Weather</span><i></i></button>
<button id="rate" title="Time speed has no effect on walking speed"><span>Cycle</span><i></i></button>
<button id="cast" title="Try song, fire and lightning in turn"><span>Test a skill</span><i></i></button>
<button id="flash" title="Toggle storm lighting"><span>Flashes</span><i></i></button>
<button id="audio"><span>Sound</span><i></i></button>
<button id="walk" title="Walk both loops"><span>WASD · Tap ground</span><i>Walk both loops</i></button>
</footer></div>
<script>
const assets=@@assets@@,scene=@@scene@@;
@@engine@@
</script>
<!-- @@license@@ --></body></html>
