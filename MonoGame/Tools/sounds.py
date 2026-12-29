"""Builds the sound effects of the game from plain mathematics. Nothing here is a recording.

Run from MonoGame/:  python3 Tools/sounds.py
Needs only numpy. The same script always gives the same files.

Writes Game/Assets/Sounds/<id>-<take>.wav and Game/Assets/Sounds/sounds.json. Sounds that are heard
all the time get three takes, so that they do not repeat like a machine. In sounds.json, "volume" is
the playing volume that puts a sound at its intended loudness, and "gap" is the shortest time in
seconds before the same sound may start again.

Weather, campfire, singing and the curse are recordings, prepared by Tools/recordings.py. The older tones
from Tools/sound.py stay for the original 90-second game and are not touched.
"""
import json
import wave
import zlib
from pathlib import Path

import numpy as np

RATE = 44100
OUT = Path(__file__).resolve().parent.parent / "Game/Assets/Sounds"
rng = np.random.default_rng(0)


# ---------------------------------------------------------------- building blocks

def clock(seconds):
    return np.arange(int(RATE * seconds)) / RATE


def noise(seconds):
    return rng.normal(size=int(RATE * seconds))


def fade(seconds, half, attack=.002):
    """Quick start, then half as loud after every `half` seconds."""
    t = clock(seconds)
    return np.minimum(t / attack, 1) * .5 ** (t / half)


def swell(seconds, peak, power=1.5):
    """Rises to its loudest at `peak` seconds, then falls to nothing at the end."""
    t = clock(seconds)
    return np.where(t < peak, t / peak, (seconds - t) / (seconds - peak)).clip(0, 1) ** power


def band(x, low, high):
    """Keeps what lies between two pitches, with soft edges."""
    f = np.fft.rfftfreq(len(x), 1 / RATE)
    f[0] = 1e-6
    shape = 1 / np.sqrt((1 + (low / f) ** 4) * (1 + (f / high) ** 4))
    return np.fft.irfft(np.fft.rfft(x) * shape, len(x))


def air(seconds, pitch, width=.7):
    """Rushing air. `pitch` lists the centre pitch over time, `width` is in octaves."""
    size, hop = 1024, 256
    count = int(RATE * seconds)
    x = noise(seconds + 2 * size / RATE)
    out = np.zeros(len(x) + size)
    window = np.hanning(size + 1)[:-1]
    f = np.log2(np.maximum(np.fft.rfftfreq(size, 1 / RATE), 1))
    spots = np.linspace(0, 1, len(pitch))
    for i in range(0, len(x) - size, hop):
        centre = np.interp((i - size / 2) / count, spots, np.log2(pitch))
        shape = np.exp(-((f - centre) / width) ** 2)
        out[i:i + size] += np.fft.irfft(np.fft.rfft(x[i:i + size] * window) * shape) * window
    out = out[size:size + count]
    return out / np.std(out)


def ring(seconds, modes, attack=.001):
    """A struck body. Every mode is (pitch, strength, seconds to half loudness)."""
    t = clock(seconds)
    x = sum(a * np.sin(2 * np.pi * f * t + rng.uniform(0, .6)) * .5 ** (t / h) for f, a, h in modes)
    return x * np.minimum(t / attack, 1)


def thump(seconds, start, end, half, drop=.03):
    """A low knock whose pitch falls from start to end."""
    t = clock(seconds)
    f = end + (start - end) * np.exp(-t / drop)
    return np.sin(2 * np.pi * np.cumsum(f) / RATE) * fade(seconds, half)


def click(seconds, low, high, half=.004):
    return band(noise(seconds), low, high) * fade(seconds, half, .0005)


def level(x):
    return x / max(1e-9, np.abs(x).max())


def mix(*layers):
    """Every layer is (start in seconds, strength, sound)."""
    end = max(int(at * RATE) + len(x) for at, _, x in layers)
    out = np.zeros(end)
    for at, gain, x in layers:
        i = int(at * RATE)
        out[i:i + len(x)] += gain * level(x)
    return out


def drive(x, amount):
    """Thickens a sound, so that low knocks can also be heard on small speakers."""
    return np.tanh(level(x) * amount)


def room(x, wet=.2, seconds=.6, high=3500):
    """Echo of an open forest: soft, dark and short."""
    tail = band(noise(seconds), 150, high) * .5 ** (clock(seconds) / (seconds / 7))
    tail[:int(.012 * RATE)] = 0
    size = len(x) + len(tail)
    echo = np.fft.irfft(np.fft.rfft(x, size) * np.fft.rfft(tail, size), size)
    out = np.zeros(size)
    out[:len(x)] = level(x)
    return out + wet * level(echo)


def about(value, spread=.05):
    return value * (1 + rng.uniform(-spread, spread))


def pluck(seconds, pitch, damp):
    """A plucked string."""
    size = int(RATE / pitch)
    line = rng.uniform(-1, 1, size)
    line = list(line - line.mean())
    out = np.empty(int(RATE * seconds))
    for i in range(len(out)):
        j = i % size
        out[i] = line[j]
        line[j] = damp * .5 * (line[j] + line[(j + 1) % size])
    return band(out, pitch * .7, 3200)  # without the fizz of a perfectly hard pick


def horn(seconds, notes, bright=1.0):
    """War horn. `notes` lists (start second, pitch)."""
    t = clock(seconds)
    out = np.zeros(len(t))
    for detune, late in ((1, 0), (1.006, .03)):
        f = np.interp(t, *zip(*[p for at, n in notes for p in ((at + late, n * .94), (at + late + .07, n))]))
        f = f * detune * (1 + .004 * np.sin(2 * np.pi * 5.1 * t + late * 40))
        phase = 2 * np.pi * np.cumsum(f) / RATE
        push = np.minimum((t / .16).clip(0, 1), ((seconds - t) / .28).clip(0, 1))
        for k in range(1, 15):
            # Higher tones join only when the player blows hard.
            out += np.sin(k * phase) * push ** (1 + k * .33) * k ** -.2 * np.exp(-k / (4.5 * bright))
    breath = band(noise(seconds), 300, 1800) * push
    return level(out) + .035 * level(breath)


def iron(seconds, pitch, half, count=9):
    """Struck iron: uneven overtones that fade at different speeds."""
    steps = np.array([1, 1.47, 2.09, 2.56, 3.39, 4.08, 5.21, 6.37, 7.83])[:count]
    return ring(seconds, [(about(pitch * s, .02), 1 / (1 + i * .22), half / (1 + i * .35)) for i, s in enumerate(steps)])


def wood(seconds, pitch, half=.022):
    return ring(seconds, [(about(pitch * s, .03), a, half * h) for s, a, h in
                          ((1, 1, 1), (2.57, .6, .6), (4.2, .32, .4), (6.1, .16, .3))])


def skin(seconds, pitch, half):
    """A drum head."""
    body = thump(seconds, pitch * 1.6, pitch, half)
    over = ring(seconds, [(pitch * s, a, half * h) for s, a, h in
                          ((1.59, .55, .6), (2.14, .4, .45), (2.65, .3, .35), (3.5, .18, .25))])
    return mix((0, 1, body), (0, .8, over), (0, .45, click(.05, 400, 3500, .009)))


def bell(seconds, pitch, half):
    return ring(seconds, [(pitch * s, a, half * h) for s, a, h in
                          ((.5, .5, 1.3), (1, 1, 1), (1.19, .6, .8), (1.5, .35, .7), (2, .7, .55), (2.74, .35, .35),
                           (3.0, .3, .3), (4.1, .2, .2))])


def scatter(seconds, count, make, early=1.0):
    """Many small sounds thrown over a stretch of time, denser at the start when early > 1."""
    spots = np.sort(rng.uniform(0, 1, count) ** early) * seconds
    return mix(*[(at, rng.uniform(.3, 1) * (1 - .6 * at / seconds), make()) for at in spots])


def bubble():
    seconds = rng.uniform(.03, .08)
    t = clock(seconds)
    f = rng.uniform(420, 1300)
    return np.sin(2 * np.pi * (f * t + f * 2.2 * t * t)) * fade(seconds, seconds / 5)


def crackle():
    return click(.03, rng.uniform(700, 2000), rng.uniform(3000, 8000), rng.uniform(.001, .004))


def rustle(seconds, count=26):
    return scatter(seconds, count, lambda: click(.04, rng.uniform(900, 2200), rng.uniform(3000, 6500), rng.uniform(.003, .009)), 1.3)


def saw(pitch, top=24):
    phase = 2 * np.pi * np.cumsum(pitch) / RATE
    return sum(np.sin(k * phase) / k for k in range(1, top))


def buzz(seconds, count):
    t = clock(seconds)
    out = np.zeros(len(t))
    for _ in range(count):
        drift = band(noise(seconds), .5, 9)
        f = rng.uniform(185, 265) * (1 + .05 * level(drift))
        near = .55 + .45 * np.sin(2 * np.pi * rng.uniform(1.5, 4) * t + rng.uniform(0, 6))
        out += saw(f) * near
    return band(out, 260, 3400)


def chord(seconds, notes, half, spread=0.0):
    """Plucked kanklės-like strings, one after another."""
    return mix(*[(i * spread, 1 - .06 * i, pluck(seconds, f, half)) for i, f in enumerate(notes)])


# ---------------------------------------------------------------- the sounds
# Each entry: loudness (dB against the hammer), takes, gap in seconds, how it is made.

def hammer():
    return room(mix((0, .8, drive(thump(.4, about(260), about(78), .05), 2.6)),
                    (0, .7, wood(.2, about(235), .035)), (0, .75, click(.12, 200, 3000, .016)),
                    (.012, .45, band(noise(.3), 150, 1100) * fade(.3, .05))), .16)


def sweep():
    whoosh = air(.36, [260, 620, 900, 380], .75) * swell(.36, .17, 1.8)
    return room(mix((0, 1, whoosh), (.15, .75, wood(.2, about(240), .03)), (.15, .5, thump(.2, 170, 85, .035))), .12)


def spear():
    return room(mix((0, .5, air(.1, [1500, 3400], .45) * swell(.1, .07, 1.8)), (.06, 1, wood(.1, about(520), .012)),
                    (.06, .7, click(.09, 900, 4500, .014))), .07)


def fork():
    return room(mix((0, .6, air(.12, [1100, 2700], .55) * swell(.12, .07, 1.5)),
                    (.06, .8, thump(.14, about(300), 140, .02)), (.06, .4, iron(.25, about(1250), .03, 6)),
                    (.074, .25, iron(.2, about(1420), .025, 6))), .1)


def bow():
    return room(mix((0, .8, click(.04, 700, 4000, .005)), (0, .5, wood(.06, about(640), .008)),
                    (.01, .8, air(.34, [1700, 3100, 2300, 1500], .28) * swell(.34, .07, 1.3))), .1)


def crossbow():
    return room(mix((0, 1, wood(.14, about(300), .018)), (0, .5, iron(.12, about(900), .012, 5)),
                    (0, .6, pluck(.2, about(92), .94) * fade(.2, .03)),
                    (.01, .4, air(.2, [2000, 1200], .6) * swell(.2, .04, 1.5))), .16)


def jar_throw():
    return air(.3, [350, 700, 480], .6) * swell(.3, .13, 1.7)


def jar_break():
    def shard():
        f = rng.uniform(1300, 4200)
        return ring(.14, [(f, 1, .012), (f * 1.63, .7, .009), (f * 2.41, .4, .006)])
    splash = air(.5, [2600, 1400, 700], 1.0) * fade(.5, .07, .012)
    return room(mix((0, .8, wood(.12, 520, .014)), (0, .8, click(.08, 900, 6000, .01)),
                    (0, .7, scatter(.26, 11, shard, 1.8)), (.02, .75, splash),
                    (.09, .4, scatter(.35, 9, bubble))), .14)


def altar():
    whoomph = air(.75, [140, 420, 300, 190], .9) * swell(.75, .13, 1.6)
    return room(mix((0, 1, whoomph), (0, .5, thump(.35, 130, 60, .07)),
                    (.08, .45, scatter(.75, 22, crackle))), .14)


def swarm():
    return buzz(.75, 5) * swell(.75, .2, 1.1)


def eye():
    t = clock(.7)
    low = saw(np.interp(t, [0, .7], [174, 128]), 9) + saw(np.interp(t, [0, .7], [184.5, 131]), 9)
    hiss = air(.7, [900, 2300, 700], .45)
    return room(mix((0, 1, band(low, 90, 900) * swell(.7, .12, 1.4)), (0, .4, hiss * swell(.7, .2, 1.7))), .3, .8)


def omen():
    bones = scatter(.22, 7, lambda: wood(.08, rng.uniform(700, 1500), .009), 1.2)
    return room(mix((0, .75, bones), (.16, 1, bell(1.1, about(146.8, .004), .2))), .28, .9)


def drum():
    return room(skin(.75, about(98, .02), .1), .2, .7)


def crossing():
    return room(chord(.8, [440, 659.3], .992, .05), .25, .8)


def iron_hit():
    return room(mix((0, 1, iron(.5, about(640), .05)), (0, .6, click(.05, 1500, 7000, .005)),
                    (0, .5, thump(.15, 260, 130, .02))), .14)


def armour_break():
    return room(mix((0, 1, wood(.16, about(290), .025)), (0, .9, scatter(.13, 12, crackle, 1.2)), (.02, .6, iron(.4, about(330), .05, 6))), .14)


def wall_crash():
    rubble = scatter(.5, 20, lambda: click(.05, rng.uniform(250, 700), rng.uniform(1500, 3500), rng.uniform(.004, .012)), 1.6)
    return room(mix((0, 1, band(noise(.3), 130, 1500) * fade(.3, .035)), (0, .6, wood(.14, about(170), .025)), (.03, .8, rubble)), .15)


def fall():
    return mix((0, 1, wood(.08, about(260), .012)), (0, .4, click(.04, 300, 1500, .006)))


def lightning():
    t = clock(.38)
    gate = (np.repeat(rng.uniform(0, 1, 60), len(t) // 60 + 1)[:len(t)]) ** 2
    zap = band(noise(.38), 900, 9000) * gate * fade(.38, .06)
    hum = saw(np.interp(t, [0, .38], [310, 95]), 20) * fade(.38, .05)
    return room(mix((0, 1, zap), (0, .6, band(hum, 150, 4000)), (0, .6, click(.05, 1500, 9000, .004))), .15)


def lightning_strike():
    tail = air(1.5, [600, 190, 110, 80], .9) * fade(1.5, .24, .01)
    return room(mix((0, 1, click(.16, 500, 9000, .02)), (.03, .7, click(.16, 300, 6000, .025)),
                    (0, .9, drive(thump(.6, 160, 48, .11), 2.4)), (.02, .85, tail)), .3, 1.2)


def ice():
    def tick():
        f = rng.uniform(2200, 5200)
        return ring(.12, [(f, 1, .014), (f * 1.52, .6, .01), (f * 2.07, .3, .007)])
    return room(mix((0, 1, scatter(.24, 14, tick, 1.3)), (0, .5, click(.08, 2000, 8000, .012)),
                    (.02, .5, ring(.6, [(1865, 1, .09), (2794, .6, .07), (3729, .3, .05)]))), .22)


def steam():
    return air(.6, [5200, 3800, 2600], .7) * fade(.6, .1, .02)


def acorn():
    return mix((0, 1, wood(.09, about(980, .06), .011)), (.028, .5, wood(.07, about(1310, .06), .008)))


def amber():
    base = about(1318.5, .004)
    modes = [(1, 1, .09), (2.01, .45, .06), (2.98, .25, .035)]
    return room(mix((0, 1, ring(.5, [(base * s, a, h) for s, a, h in modes], .002)),
                    (.055, .8, ring(.5, [(base * 1.5 * s, a, h) for s, a, h in modes], .002))), .16)


def bread():
    crust = scatter(.12, 7, lambda: click(.03, 500, 3000, .004))
    return room(mix((0, .6, crust), (.05, 1, chord(.5, [293.7, 440], .985, .07) * 1)), .15)


def box_break():
    return room(mix((0, .8, scatter(.3, 34, crackle, 1.5)), (0, .7, wood(.08, about(700), .01)), (.02, .5, rustle(.22, 14))), .08)


def rake():
    sparkle = scatter(.7, 16, lambda: wood(.08, rng.uniform(900, 2000), .012), .8)
    return room(mix((0, 1, air(.95, [300, 900, 2300], .6) * swell(.95, .75, 1.5)), (.15, .6, sparkle)), .22, .8)


def weapon_found():
    draw = air(.4, [1800, 4200], .5) * swell(.4, .3, 1.5)
    return room(mix((0, .3, draw), (.22, .55, iron(1.0, 1108.7, .14, 6)), (.25, 1, chord(1.1, [146.8, 220, 293.7], .994, .06))), .25, 1)


def level_up():
    return room(mix((0, 1, chord(1.2, [293.7, 349.2, 440, 587.3], .994, .085)),
                    (0, .45, skin(.4, 98, .07)), (.255, .35, bell(1.1, 1174.7, .15))), .28, 1)


def choose():
    return room(mix((0, 1, wood(.12, 330, .02)), (.02, .8, chord(.6, [293.7, 440], .99, .04))), .18)


def heal():
    return room(ring(.9, [(587.3, 1, .13), (1174.7, .3, .08), (880, .4, .1)], .006), .3, .8)


def hurt():
    t = clock(.45)
    sink = np.sin(2 * np.pi * np.cumsum(np.interp(t, [0, .45], [330, 165])) / RATE) * fade(.45, .09, .004)
    return room(mix((0, 1, wood(.14, about(190), .025)), (0, .6, band(noise(.1), 200, 1300) * fade(.1, .014)), (.01, .55, sink)), .1)


def dash():
    t = clock(.3)
    flap = .45 + .55 * np.abs(np.sin(2 * np.pi * 17 * t))
    return air(.3, [380, 800, 500], .8) * swell(.3, .08, 1.3) * flap


def heartbeat():
    beat = drive(thump(.22, 150, 80, .035), 3)
    return mix((0, 1, beat), (.21, .7, beat))


def marshal():
    return room(horn(1.75, [(0, 146.8), (.55, 220)], 1.1), .35, 1.6, 2600)


def orders():
    return room(mix((0, 1, bell(.9, 698.5, .12)), (.16, .8, bell(.9, 698.5, .12))), .22, .9)


def charge():
    t = clock(.85)
    scrape = air(.85, [1500, 2100, 3900], .3) * (.6 + .4 * np.sign(np.sin(2 * np.pi * 46 * t))) * swell(.85, .74, 1.2)
    return room(mix((0, .8, scrape), (.72, 1, iron(.6, 1480, .08, 7))), .2, .8)


def spirits_near():
    t = clock(2.4)
    moan = np.zeros(len(t))
    for f in (98, 103.8, 146.8, 155.6):
        bend = f * (1 + .035 * np.sin(2 * np.pi * rng.uniform(.3, .6) * t + rng.uniform(0, 6)))
        moan += saw(bend, 7)
    wind = air(2.4, [300, 640, 420, 760, 350], .3)
    return room(mix((0, 1, band(moan, 80, 700) * swell(2.4, 1.3, 1.6)), (0, .55, wind * swell(2.4, 1.2, 1.3))), .45, 1.8)


def spirit_strike():
    return room(mix((0, .9, air(.42, [3600, 1500, 500], .4) * swell(.42, .3, 1.8)), (.3, 1, band(noise(.35), 250, 2600) * fade(.35, .04)),
                    (.3, .5, ring(.5, [(1244.5, 1, .07), (1318.5, 1, .07), (1864.7, .5, .05)]))), .35, 1.1)


def begin():
    return room(mix((0, 1, skin(.8, 82, .11)), (.32, 1, skin(.8, 82, .11)), (.64, .95, horn(1.3, [(0, 146.8)], 1))), .3, 1.3)


def victory():
    fanfare = horn(2.0, [(0, 146.8), (.4, 220), (.8, 293.7)], 1.2)
    return room(mix((0, 1, fanfare), (.8, .7, chord(1.9, [146.8, 220, 293.7, 440], .996, .07)), (.8, .6, skin(.8, 82, .12))), .32, 1.6)


def defeat():
    toll = bell(2.6, 196, .4)
    return room(mix((0, 1, toll), (0, .5, skin(.8, 65, .12)), (1.25, .75, bell(2.4, 185, .4))), .4, 1.8)


def ferry_bell():
    """A small bronze bell across the water: two pulls on the rope, the second one weaker."""
    return room(mix((0, 1, bell(2.4, 392, .45)), (0, .15, click(.02, 1500, 5000)), (.85, .7, bell(2.2, 392, .4))), .45, 2.0)


def bolt():
    """A shot or a heavy blow is coming: a bowstring drawn tight, creaking wood that climbs."""
    creaks = np.cumsum(np.linspace(.024, .012, 13))
    return mix(*[(at, .5 + .5 * i / 13, wood(.05, 520 + 34 * i, .008)) for i, at in enumerate(creaks)],
               (0, .16, air(.3, [900, 2200], .5) * swell(.3, .22)))


def crack():
    """A prayer is broken off: a cord tears and its beads scatter."""
    return mix((0, 1, click(.03, 1200, 6500, .004)), (0, .45, thump(.12, 300, 150, .025)),
               (.03, .7, scatter(.42, 12, lambda: wood(.04, rng.uniform(1500, 2700), .006), 1.3)))


SOUNDS = {
    # id: (make, loudness, takes, gap)
    "hammer": (hammer, 0, 3, .05), "sweep": (sweep, -2, 3, .05), "spear": (spear, -2, 3, .05),
    "fork": (fork, -3, 3, .05), "bow": (bow, -3, 3, .05), "jar-throw": (jar_throw, -7, 1, .05),
    "jar-break": (jar_break, -2, 2, .05), "altar": (altar, -3, 2, .1), "swarm": (swarm, -7, 2, .3),
    "eye": (eye, -5, 1, .2), "omen": (omen, -4, 1, .2), "drum": (drum, 0, 2, .05),
    "crossing": (crossing, -5, 1, .12),
    "iron-hit": (iron_hit, -5, 3, .08), "armour-break": (armour_break, 0, 2, .1),
    "wall-crash": (wall_crash, 1, 2, .1), "fall": (fall, -7, 3, .05),
    "lightning": (lightning, -3, 2, .08), "lightning-strike": (lightning_strike, 2, 1, .2),
    "ice": (ice, -5, 2, .1), "steam": (steam, -9, 1, .15),
    "acorn": (acorn, -9, 3, .045), "amber": (amber, -5, 2, .06), "bread": (bread, -4, 1, .1),
    "box-break": (box_break, -1, 2, .05), "rake": (rake, -3, 1, .5), "weapon-found": (weapon_found, -1, 1, .3),
    "level-up": (level_up, 0, 1, .3), "choose": (choose, -4, 1, .05), "heal": (heal, -9, 1, .4),
    "hurt": (hurt, 3, 2, .1), "dash": (dash, -5, 2, .05), "heartbeat": (heartbeat, -1, 1, 1),
    "marshal": (marshal, 3, 1, 2), "orders": (orders, -2, 1, .6), "charge": (charge, 0, 1, .4),
    "spirits-near": (spirits_near, 2, 1, 3), "spirit-strike": (spirit_strike, 4, 2, .12),
    "crossbow": (crossbow, -4, 2, .06), "ferry-bell": (ferry_bell, 1, 1, 2),
    "bolt": (bolt, -11, 3, .06), "crack": (crack, -5, 2, .06),
    "begin": (begin, 2, 1, 1), "victory": (victory, 2, 1, 1), "defeat": (defeat, 2, 1, 1),
}
# Take 1 of these is exactly the version that the director picked on 27 December 2026.
PICKED = {"spear": "A", "bow": "B", "crossing": "A", "armour-break": "C", "wall-crash": "A", "fall": "C", "box-break": "B",
          "hurt": "C", "dash": "A", "heal": "B", "orders": "C", "charge": "C", "spirit-strike": "A"}
# The same for the two that were picked on 29 December: where their random numbers begin.
STARTS = {"bolt": 0, "crack": 8186}
HAMMER = .50  # playing volume of the hammer. Every other volume follows from its loudness

LOW_HEALTH = .25  # the heartbeat starts below this share of full health


def loudness(x):
    """Loudest tenth of a second, weighted roughly like the ear (A curve), in dB."""
    f = np.maximum(np.fft.rfftfreq(len(x), 1 / RATE), 1) ** 2
    ear = 1.2589 * 12194 ** 2 * f ** 2 / ((f + 20.6 ** 2) * np.sqrt((f + 107.7 ** 2) * (f + 737.9 ** 2)) * (f + 12194 ** 2))
    y = np.fft.irfft(np.fft.rfft(x) * ear, len(x)) ** 2
    size = int(.1 * RATE)
    total = np.concatenate([[0], np.cumsum(np.pad(y, (0, size)))])
    return 10 * np.log10((total[size:] - total[:-size]).max() / size + 1e-12)


def finish(x):
    """Cuts silence at the end, removes rumble nobody hears and sets the peak."""
    x = band(x - x.mean(), 35, 15000)
    loud = np.nonzero(np.abs(x) > .0015 * np.abs(x).max())[0]
    x = x[:loud[-1] + 1].copy()
    out = min(len(x), int(.02 * RATE))
    x[-out:] *= np.linspace(1, 0, out)
    x[:44] *= np.linspace(0, 1, 44)
    return level(x) * .89


def build():
    global rng
    OUT.mkdir(parents=True, exist_ok=True)
    for old in OUT.glob("*.wav"):
        old.unlink()
    made = {}
    for name, (make, _, takes, _) in SOUNDS.items():
        made[name] = []
        for take in range(takes):
            rng = np.random.default_rng(zlib.crc32(f"{name}-{PICKED.get(name, 0) if take == 0 else take}".encode()))
            if take == 0 and name in STARTS:
                rng = np.random.Generator(np.random.PCG64(zlib.crc32(name.encode())).advance(STARTS[name]))
            x = finish(make())
            made[name].append(x)
            with wave.open(str(OUT / f"{name}-{take + 1}.wav"), "wb") as f:
                f.setparams((1, 2, RATE, len(x), "NONE", "not compressed"))
                f.writeframes(np.int16(np.round(x * 32767)).astype("<i2").tobytes())
    base = np.mean([loudness(x) for x in made["hammer"]])
    table = {}
    for name, (_, loud, takes, gap) in SOUNDS.items():
        own = np.mean([loudness(x) for x in made[name]])
        volume = HAMMER * 10 ** ((base + loud - own) / 20)
        table[name] = {"takes": takes, "volume": round(min(1, volume), 3), "gap": gap}
    table["heartbeat"]["below"] = LOW_HEALTH
    lines = ",\n".join(f"  {json.dumps(k)}: {json.dumps(v)}" for k, v in table.items())
    (OUT / "sounds.json").write_text("{\n" + lines + "\n}\n", encoding="utf-8")
    return made, table


if __name__ == "__main__":
    made, table = build()
    print(f"{len(made)} sounds, {sum(map(len, made.values()))} files in {OUT}")
