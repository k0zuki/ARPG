<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Velnio Nešti · The first crossing</title>
<style>
@font-face{font-family:Ink;src:url(@SERIF@)}@font-face{font-family:Label;src:url(@SANS@)}
*{box-sizing:border-box}body{margin:0;background:#0a1012;color:#ecdebd;font:15px/1.53 system-ui,sans-serif;color-scheme:dark;--dim:#b3bdb3;--line:#38433f;--gold:#e5b16b;--green:#99d1bd;--red:#efa384}
main{width:min(1200px,96%);margin:0 auto 60px}header,.row,nav,.stats,.pair,.phases,.tool,.steps,.label{display:flex;gap:12px;align-items:center}header{justify-content:space-between;min-height:77px;border-bottom:1px solid #594d36}
.brand{font:19px Ink;letter-spacing:3px}.brand b{color:var(--gold)}.eyebrow,small,button,th,.flag{font:12px/1.45 Label,system-ui,sans-serif;color:var(--gold);letter-spacing:1.3px;text-transform:uppercase}
nav{gap:4px}button,select,input{font:inherit;color:inherit;background:#152022;border:1px solid #4a544b;padding:9px 11px;border-radius:3px;max-width:100%;min-width:0}button,select,label,input[type=checkbox]{cursor:pointer}button{font:13px Label;color:#ecd1a3;text-transform:none;letter-spacing:.2px}
button:hover,button.on{color:#ffdc95;border-color:#967340;background:#2c2a22}nav button{background:transparent;border-color:transparent;padding:10px 15px}
h1,h2,h3,p{margin:0}h1{font:clamp(29px,3vw,39px)/1.3 Ink}h2{font:26px Ink}h3{font:21px Ink}p,.caption{color:var(--dim)}.caption{font-size:13px}.top{margin:27px 0 21px}.top p{margin-top:5px}
[hidden]{display:none!important}.tool{align-items:flex-end;flex-wrap:wrap;margin-bottom:16px}.field{display:grid;flex:1;gap:6px;min-width:148px}select{width:100%;text-overflow:ellipsis}
#arena{background:linear-gradient(90deg,#0b1316f7,#0b1316cf 25%,#0b131625 48%,#0b131625 52%,#0b1316cf 75%,#0b1316f7),url(@SET@) 50% 54%/cover;border-block:1px solid #675337;display:grid;grid-template-columns:1fr 350px 1fr;padding:20px 26px;gap:12px;align-items:center;min-height:214px}
#duo{width:100%;image-rendering:pixelated}#arena h2{margin:4px 0 8px}#arena .side:last-child{text-align:right}#arena p{color:#e0e1ce}#arena strong{color:var(--green)}#arena .side:last-child strong{color:var(--red)}
.stats{align-items:stretch;gap:0;display:grid;grid-template-columns:repeat(4,1fr);background:#121c1e}
.stat{border:1px solid var(--line);border-left:0;padding:16px 21px}.stat:first-child{border-left:1px solid var(--line)}
.value{font:33px Ink;color:#fff0d3}.options{display:flex;gap:16px;flex-wrap:wrap;align-items:center;margin:15px 0}
input[type=checkbox],input[type=range]{accent-color:#e0ad63;vertical-align:middle}.options label{white-space:nowrap;font-size:14px}.options select{width:auto}.options button{margin-left:auto}
.pair{display:grid;grid-template-columns:1fr 1fr;gap:18px;align-items:start;margin:15px 0}.box{padding:20px 22px;background:#121b1d;border:1px solid var(--line)}
.box h3{margin-bottom:7px}.box p+p{margin-top:7px}.box p{font-size:14px}.calc{color:#f3d9aa;font:18px/1.8 Ink}
.res{display:grid;grid-template-columns:repeat(5,1fr);gap:4px;border-top:1px solid var(--line);padding-top:12px;margin-top:12px;text-align:center}.res strong{display:block;font:19px Ink}.res small{font-size:10px}
.pos{color:var(--green)}.neg{color:var(--red)}.muted{color:var(--dim)}.scroll{overflow:auto}table{width:100%;border-collapse:collapse;white-space:nowrap;font-size:14px;font-variant-numeric:tabular-nums}th,td{text-align:right;padding:8px 11px;border-bottom:1px solid #303c3b}th{font-size:11px;background:#1a2526}th:first-child,td:first-child{text-align:left;position:sticky;left:0;background:#121b1d}
tr:hover td{background:#242d2b}td:first-child{font-family:Ink}td canvas{width:38px;vertical-align:middle;image-rendering:pixelated;margin-right:10px}
.tabline{margin:17px 0 14px;display:flex;gap:7px;flex-wrap:wrap}.label{justify-content:space-between;flex-wrap:wrap}
b{color:#e7d3ad}.bar{height:6px;background:#253337;margin:6px 0 0;width:100%;text-align:left}.bar i{display:block;height:100%;background:#c29159}.bar i.y{background:#74af9d}
#plot{width:100%;display:block;margin:10px auto 0}#trace{margin-top:24px}.row{flex-wrap:wrap}.key{display:inline-block;width:10px;height:10px;margin:0 6px 0 12px}.intro{max-width:880px}.small{font-size:13px}.break{margin-top:26px}
details{border-block:1px solid var(--line);padding:13px 0;margin-top:20px}summary{cursor:pointer;color:var(--gold)}details p{max-width:970px;margin:11px 0}footer{margin-top:20px;font-size:13px;color:#90a099}
@media(max-width:940px){#arena{grid-template-columns:1fr 200px 1fr;padding:14px}#arena h2{font-size:22px}.field{flex:1 1 43%}.pair{grid-template-columns:1fr}#arena .side{overflow-wrap:anywhere}.stats{grid-template-columns:1fr 1fr}.stat{padding:13px;border-left:1px solid var(--line)}.res small{letter-spacing:.3px}}
@media(max-width:660px){header{flex-wrap:wrap;padding:16px 0 12px;gap:12px}.brand{font-size:16px}nav{width:100%}nav button{flex:1;font-size:12px;padding:8px 4px}main{width:94%}#arena{grid-template-columns:1fr 1fr}#duo{grid-area:1/1/2/3;width:210px;margin:auto}#arena .side:last-child{grid-area:2/2}#arena h2{font-size:18px}#arena p{font-size:13px}.field{min-width:0}.field select{font-size:13px;padding:8px 5px}small,.eyebrow{font-size:10px}.options{gap:9px}.box{padding:14px}.res small{font-size:9px}.value{font-size:26px}td{padding:7px 8px}.options button{margin:0}.top{margin:19px 0 14px}.stat .caption{font-size:12px}}
</style>
<main><header><div class="brand"><b>◇</b> VELNIO NEŠTI</div><nav><button data-screen="test" class="on">First run</button><button data-screen="duel">Damage calculator</button><button data-screen="book">Roster</button></nav></header>
<section id="test">
<div class="top"><small>Skuodas • Survival trial</small><h1>Four minutes at the Split Oak</h1><p class="intro">The first patrol has five soldiers. By the last minute, eleven can enter together. Survive until the ferryman calls. Killing the standard bearer is optional.</p></div>
<div class="stats" id="headlines"></div>
<div class="box break"><div class="label"><h2>What the supports buy</h2><small id="sample"></small></div>
<p class="small">Each column uses the same opening patrol schedule. The full build earns a first support at level 2 and a second skill at level 3. No links keeps all four skill unlocks.</p><div id="results" class="scroll"></div>
<p class="caption">Survival rates use all starts. Level times are medians. HP left is the median among four-minute survivors. Select a hero to inspect a run.</p></div>
<div id="trace" class="box"><div class="label"><h2>Replay the numbers</h2><small>One seed • health over time</small></div>
<div class="tool"><label class="field"><small>Hero</small><select id="who"></select></label><label class="field"><small>Dodging</small><select id="effort"><option value="regular">Standard</option><option value="learning">Learning</option><option value="practised">Practised</option></select></label><label class="field"><small>Seed</small><input type="number" id="seed" value="5000" min="1" max="9999999"></label><button id="again">Next seed</button></div>
<div class="caption"><span class="key" style="background:#9cd8be"></span>Linked<span class="key" style="background:#e8b363"></span>No links<span class="key" style="background:#be8b84"></span>Starter only</div><canvas id="plot" width="1090" height="210" aria-label="Remaining HP through the four-minute fight"></canvas>
<p id="traceText"></p><p id="path"></p></div>
<div class="box break"><h2>Beyond the oak</h2><p>Each clear restores 30% of max HP and improves weapon damage. From the second fight, some builds can earn a 15 HP dressing at low health. Compare one per fight with one at every eligible level.</p><div class="scroll" id="route"></div><p class="caption">Each column shows the share of the original <span id="starts"></span> runs still alive. All three recovery rules share the same opening. This test excludes major bosses.</p></div>
<details><summary>How to read these estimates</summary>
<p>These figures come from a seeded timing model. A threatened hit begins with a 22.5%, 15% or 8.5% chance to land for learning, standard or practised dodging. Warning length, crowd size, slows and 0.7 seconds of immunity after a hit modify the result. These are assumptions about exposure. They have not been measured on players.</p>
<p>The model checks individual attacks, delayed hits, damage types, control, rewards and scripted support choices in tenths of a second. Grouping and movement use probabilities. The simulation has no navigation, manual aim, full talent tree or pathfinding. Use results to compare builds and find early difficulty spikes.</p>
<p>All heroes start without village upgrades. Starter only keeps class features, XP and the level heal but never takes another skill or support. Every fight lasts 240 seconds. The route uses the same rules as the opening with extra enemies, tougher ranks and later commanders. See the trial notes for exact limits.</p></details>
</section>
<section id="duel" hidden><div class="top"><small>Damage calculator</small><h1>One clean hit</h1><p>Compare a single unmodified event or add weather, exposure and a damage conversion.</p></div>
<div class="tool"><label class="field"><small>Hero</small><select id="hero"></select></label><label class="field"><small>Weapon or rite</small><select id="weapon"></select></label><label class="field"><small>Enemy</small><select id="foe"></select></label><label class="field"><small>Facing</small><select id="facing"><option value="0">Open flank</option><option value="1">Braced shield</option></select></label></div>
<div id="arena"><div class="side" id="left"></div><canvas id="duo" width="126" height="58"></canvas><div class="side" id="right"></div></div>
<div class="stats" id="damage"></div>
<div class="options"><select aria-label="Conversion" id="conversion"><option value="">Original type</option><option value="lightning">Convert to lightning</option><option value="cold">Convert to cold</option></select>
<select id="light" aria-label="Sky"><option value="base">Neutral</option><option value="12">Day</option><option value="23">Night</option></select>
<label><input id="rain" type="checkbox"> Rain</label><label><input id="broken" type="checkbox"> Armour broken</label><label><input id="shock" type="checkbox"> Shocked</label><select aria-label="Curses" id="curse"><option value="0">No curse</option><option value="1">1 curse</option><option value="2">2 curses</option><option value="3">3 curses</option></select><button id="reset">Reset</button></div>
<div class="pair"><div class="box" id="out"></div><div class="box" id="into"></div></div>
<p class="caption">The calculator counts repeated identical packets. A swarm sting and an altar tick are single packets. Timing, movement, character passives and secondary effects enter the survival trial separately. Sky bonuses here apply to the hero only.</p>
</section>
<section id="book" hidden><div class="top"><small>Health • armour • resistances</small><h1>The field roster</h1><p>Negative resistance means extra damage. Armour only affects physical damage. Select a row to inspect the matchup.</p></div>
<div class="tabline" id="group"></div><div class="scroll" id="roster"></div><div class="break" id="sideNotes"></div></section>
<footer>VELNIO NEŠTI &nbsp; / &nbsp; Balance study 01 &nbsp; · &nbsp; Offline simulation &nbsp; · &nbsp; No live player data</footer></main>
<script>const db=@DB@,results=@RESULTS@,artURLs=@ART@,atlas=@ATLAS@,units=@UNITS@;
@SCRIPT@
</script></html>
