"""Prepares the recorded sounds of the game: weather, campfire, thunder, singing, the curse, the menu and the joined weapons.

Run from MonoGame/:  python3 Tools/recordings.py [folder with the downloaded recordings]
Needs numpy and ffmpeg. A recording that is not in the folder is downloaded from its page.
It uses the echo and the loudness measure of Tools/sounds.py.

Writes Game/Assets/Recordings/<id>-<take>.wav and recordings.json there, in the form of Sounds/sounds.json.
For wind, rain and embers, "volume" multiplies the loudness that the game asks for, so it may be above 1.
Every sound plays as loud as the older one it replaces, unless SOFTER says otherwise. The director picked them all by ear on
29 and 31 December 2026 (decisions 117, 121 and 147). The authors and licences are in THIRD-PARTY.txt and must stay there.
"""
import json
import subprocess
import sys
import tempfile
import urllib.request
import wave
import zipfile
import zlib
from pathlib import Path

import numpy as np

import sounds as S

RATE = S.RATE
ASSETS = Path(__file__).resolve().parent.parent / "Game/Assets"
OUT = ASSETS / "Recordings"
SOURCES = {
    "birches.mp3": "https://archive.org/download/aporee_18579_21581/windblast.mp3",
    "rain.mp3": "https://archive.org/download/aporee_47589_54069/rainintheforest.mp3",
    "fire.wav": "https://opengameart.org/sites/default/files/fire.wav",
    "thunder.mp3": "https://opengameart.org/sites/default/files/gregor_quendel_-_free_thunder_ambience_-_mp3_0.mp3",
    "rage.wav": "https://opengameart.org/sites/default/files/rage.wav",
    "torch.wav": "https://opengameart.org/sites/default/files/Waving%20Torch.wav",
    "cuckoo-pirna.mp3": "https://archive.org/download/aporee_51119_58350/Kuckuck.mp3",
    "Wolf_howls.ogg": "https://upload.wikimedia.org/wikipedia/commons/8/87/Wolf_howls.ogg",
    "whip.wav": "https://opengameart.org/sites/default/files/whip.wav",
    "wave_03.flac": "https://opengameart.org/sites/default/files/wave_03_cc0-11505__transitking__wavesound.flac",
}
# Small collections of short sounds, and the files taken from each.
PACKS = {
    "80-CC0-RPG-SFX_0.zip": ["item_stone_02.ogg", "stones_04.ogg"],
    "bones_rattle.zip": ["0.ogg", "3.ogg", "4.ogg", "7.ogg", "9.ogg"],
    "100-CC0-wood-metal-SFX.zip": ["wood_hit_05.ogg"],
    "water-splash-slime-sfx.zip": ["splash_02.ogg", "splash_07.ogg", "splash_08.ogg"],
    "sfx_breaking_and_falling.zip": ["bfh1_wood_breaking_02.ogg"],
    "sfx_loops.zip": ["rolling.ogg"],
    # Python cannot open these three. They must be unpacked by hand, and the files laid into the folder.
    "splash.7z": ["splash2.wav"],
    "independent_nu_ljudbank-wood_crack_hit_destruction.7z": ["crack08.mp3.flac"],
    "pirate_pack_vol_1.7z": ["sfx_rope_pull_02.wav", "sfx_rope_pull_03.wav", "amb_deck_creaks.wav", "sfx_chest_close.wav"],
}
# Three files out of the singing collection VocalSet, which is one zip of 6 GB: where they start and how long they are.
VOCALSET = "https://zenodo.org/records/1442513/files/VocalSet1-2.zip?download=1"
SINGERS = {
    "f8_scales_belt_o.wav": (2262171243, 725130),
    "f1_scales_belt_o.wav": (2055231689, 736354),
    "f1_scales_belt_a.wav": (2055968423, 761958),
}
KEYS = [59, 62, 64, 66, 67, 69]  # B D E F# G A, the six notes of the song, as before


# ---------------------------------------------------------------- getting and reading

def fetch(folder):
    for name, url in SOURCES.items():
        if not (folder / name).exists():
            urllib.request.urlretrieve(url, folder / name)
    for pack, names in PACKS.items():
        if not all((folder / name).exists() for name in names):
            urllib.request.urlretrieve("https://opengameart.org/sites/default/files/" + pack, folder / pack)
            if pack.endswith(".7z"):
                sys.exit(f"Unpack {folder / pack}, lay {', '.join(names)} beside it and start again")
            with zipfile.ZipFile(folder / pack) as z:
                for entry in z.namelist():
                    if entry.split("/")[-1] in names and "__MACOSX" not in entry:
                        (folder / entry.split("/")[-1]).write_bytes(z.read(entry))
    for name, (start, size) in SINGERS.items():
        if not (folder / name).exists():
            ask = urllib.request.Request(VOCALSET, headers={"Range": f"bytes={start}-{start + size + 999}"})
            with urllib.request.urlopen(ask, timeout=120) as answer:
                raw = answer.read()
            if raw[:4] != b"PK\3\4":
                sys.exit(f"{name} is not where it was in VocalSet")
            skip = 30 + int.from_bytes(raw[26:28], "little") + int.from_bytes(raw[28:30], "little")
            (folder / name).write_bytes(zlib.decompress(raw[skip:skip + size], -15))


def load(file, channels=1, start=0, seconds=None):
    length = ["-t", str(seconds)] if seconds else []
    done = subprocess.run(["ffmpeg", "-v", "error", "-ss", str(start), *length, "-i", str(file), "-ac", str(channels),
                           "-ar", str(RATE), "-f", "f32le", "-"], capture_output=True)
    if done.returncode or not done.stdout:
        sys.exit(f"{file}: {done.stderr.decode()[-500:]}")
    x = np.frombuffer(done.stdout, "<f4")
    return (x if channels == 1 else x.reshape(-1, channels)).astype(float)


# ---------------------------------------------------------------- cutting

def keep(x, low, high, order=4):
    """Keeps what lies between two pitches."""
    f = np.fft.rfftfreq(len(x), 1 / RATE)
    f[0] = 1e-6
    shape = 1 / np.sqrt((1 + (low / f) ** (2 * order)) * (1 + (f / high) ** (2 * order)))
    return np.fft.irfft(np.fft.rfft(x, axis=0) * (shape if x.ndim == 1 else shape[:, None]), len(x), axis=0)


def tame(x, crest):
    """Holds back single spikes that would force everything else to be quiet."""
    size = np.abs(x).max(1) if x.ndim == 2 else np.abs(x)
    limit = crest * np.sqrt((x ** 2).mean())
    w = int(.004 * RATE)
    gain = np.minimum(1, limit * (1 + np.tanh((size / limit - 1).clip(0) * .4) * .6) / np.maximum(size, 1e-9))
    gain = np.lib.stride_tricks.sliding_window_view(np.pad(gain, w, mode="edge"), 2 * w + 1).min(1)
    soft = np.hanning(2 * w + 1)
    gain = np.convolve(np.pad(gain, w, mode="edge"), soft / soft.sum(), "valid")
    return x * (gain[:, None] if x.ndim == 2 else gain)


def fades(x, rise, fall):
    x = x.copy()
    n, m = int(rise * RATE), int(fall * RATE)
    column = (slice(None),) + (None,) * (x.ndim - 1)
    x[:n] *= (np.sin(np.linspace(0, np.pi / 2, n)) ** 2)[column]
    x[-m:] *= (np.cos(np.linspace(0, np.pi / 2, m)) ** 2)[column]
    return x


def loop(file, start, seconds, low, channels=2, cross=2.5):
    """A stretch whose end runs on into its own start, so that it can go round for ever."""
    x = keep(load(file, channels, start, seconds + cross + .2), low, 15000)
    n, c = int(seconds * RATE), int(cross * RATE)
    k = np.linspace(0, np.pi / 2, c)
    k = k[:, None] if channels == 2 else k
    x = x[:n + c]
    y = x[:n].copy()
    y[:c] = x[:c] * np.sin(k) + x[n:n + c] * np.cos(k)
    return y


def quieter_floor(x, amount, size=2048):
    """Lowers the steady hiss of a quiet recording and leaves the crackles."""
    hop, window = size // 4, np.hanning(size + 1)[:-1]
    padded = np.pad(x, (size, size))
    out = np.zeros(len(padded))
    spots = range(0, len(padded) - size, hop)
    parts = np.stack([np.fft.rfft(padded[i:i + size] * window) for i in spots])
    floor = np.percentile(np.abs(parts), 40, axis=0)
    gain = np.clip(1 - amount * 2 * floor / (np.abs(parts) + 1e-12), 1 - amount, 1)
    for i, part, g in zip(spots, parts, gain):
        out[i:i + size] += np.fft.irfft(part * g) * window
    return out[size:-size] / 1.5


def lower(x, halftones):
    """Slower and lower for a negative number, faster and higher for a positive one, like a tape."""
    return np.interp(np.arange(0, len(x) - 1, 2 ** (halftones / 12)), np.arange(len(x)), x)


# ---------------------------------------------------------------- singing

def track(x, hop=441, size=2048, low=150, high=1100):
    """Pitch, clearness and loudness, a hundred times a second."""
    window = np.hanning(size)
    count = (len(x) - size) // hop
    parts = np.stack([x[i * hop:i * hop + size] for i in range(count)])
    loud = np.sqrt((parts ** 2).mean(1))
    reach = RATE // low + 2
    alike = np.fft.irfft(np.abs(np.fft.rfft(parts * window, 8192)) ** 2)[:, :reach]
    own = np.fft.irfft(np.abs(np.fft.rfft(window, 8192)) ** 2)[:reach]
    alike = alike / (alike[:, :1] + 1e-12) / (own / own[0])
    a, b = RATE // high, RATE // low
    pitch, clear = np.zeros(count), np.zeros(count)
    for i, r in enumerate(alike):
        tops = np.where((r[a:b] > .9 * r[a:b].max()) & (r[a:b] >= r[a - 1:b - 1]) & (r[a:b] >= r[a + 1:b + 1]))[0]
        k = a + (tops[0] if len(tops) else r[a:b].argmax())
        before, here, after = r[k - 1:k + 2]
        pitch[i] = RATE / (k + .5 * (before - after) / (before - 2 * here + after - 1e-12))
        clear[i] = here
    return pitch, clear, loud


def notes(x, shortest=.35):
    """The steady notes in a sung scale: (start, length, note, unsteadiness)."""
    pitch, clear, loud = track(x)
    good = (clear > .9) & (loud > .08 * loud.max())
    with np.errstate(invalid="ignore"):
        key = 69 + 12 * np.log2(pitch / 440)
    found, i = [], 0
    while i < len(key):
        if not good[i]:
            i += 1
            continue
        j = i + 1
        while j < len(key) and good[j] and abs(key[j] - np.median(key[max(i, j - 12):j])) < .6 \
                and abs(key[j] - np.median(key[i:j])) < .8:
            j += 1
        if (j - i) * .01 >= shortest:
            found.append((i * .01, (j - i) * .01, np.median(key[i:j]), key[i:j].std() * 100))
        i = j
    return found


def hold(x, seconds):
    """Makes a sung note longer: repeats its steady middle, joined where the waves fit."""
    n, c = len(x), int(.09 * RATE)
    blend = np.linspace(0, 1, c)
    while len(x) < seconds * RATE:
        end = x[-c:]
        first, last = int(n * .28), int(n * .5)
        middle = x[first:last + c]
        fit = np.correlate(middle, end, "valid") / (np.sqrt(np.convolve(middle ** 2, np.ones(c), "valid")) + 1e-9)
        k = first + int(np.argmax(fit))
        x = np.concatenate([x[:-c], end * (1 - blend) + x[k:k + c] * blend, x[k + c:n]])
    return x[:int(seconds * RATE)]


def even(x):
    """Evens out the loudness inside a note."""
    w = int(.08 * RATE)
    soft = np.hanning(w) / np.hanning(w).sum()
    size = np.sqrt(np.convolve(np.pad(x ** 2, w, mode="edge"), soft, "same")[w:-w])
    return x / np.maximum(size, .25 * size.max())


def sing(file, want, seconds=1.0, attack=.035):
    """One note, cut from the steadiest place near it in a scale."""
    x = load(file)
    near = [n for n in notes(x) if abs(n[2] - want) < 1.6]
    at, length, own, _ = min(near, key=lambda n: abs(n[2] - want) + n[3] / 40 - min(n[1], .7) * 2)
    x = x[int((at + .02) * RATE):int((at + length - .02) * RATE)]
    x = hold(even(keep(lower(x, want - own), 160, 11000)), seconds)
    t = np.arange(len(x)) / RATE
    fall = np.where(t < .45, 1, np.clip((seconds - t) / (seconds - .45), 0, 1) ** 1.1)
    x = x * np.minimum(t / attack, 1) ** 1.3 * fall
    return x / np.sqrt((x ** 2).mean())


def voice(folder, i):
    """Two women a second apart, as in a sutartinė: the two notes rub against each other."""
    key = KEYS[i]
    beside = {59: 61, 62: 64, 64: 62, 66: 64, 67: 69, 69: 67}[key]
    first = sing(folder / "f8_scales_belt_o.wav", key)
    second = sing(folder / f"f1_scales_belt_{'a' if beside == 64 else 'o'}.wav", beside)
    pair = S.mix((0, 1, first), (.03, .72, second))
    S.rng = np.random.default_rng(i)
    return S.room(pair, .22, 1.1, 3200)


# ---------------------------------------------------------------- the rest

def thunder(folder, start, seconds, high, fall):
    x = keep(load(folder / "thunder.mp3", 2, start, seconds), 28, high, 3)
    return tame(fades(x, .5, fall), 6)


def curse(folder):
    man = load(folder / "rage.wav")[int(.55 * RATE):int(3.4 * RATE)]
    # The yell itself begins at 1.57. The quiet growl before it sounded like a delay to the director.
    man = fades(lower(man, -4)[int(1.57 * RATE):int(2.6 * RATE)], .012, .7)
    S.rng = np.random.default_rng(1)
    return S.room(keep(man, 60, 9000), .3, 1.6, 3000)


# What the director found too loud while playing (29 December 2026, decision 119). Everything else is as loud as the sound it replaced.
SOFTER = {"rain": .8, **{f"v{i}": .4 for i in range(6)}}


def recordings(folder):
    """id: (takes, the older sound it replaces, how loud the game asks for that one, shortest gap, rate, loops?)"""
    return {
        "wind": ([loop(folder / "birches.mp3", 92, 26, 90)], "wind", .105, 0, RATE, True),
        "rain": ([tame(tame(loop(folder / "rain.mp3", 125, 24, 150), 9), 7)], "rain", .14, 0, RATE, True),
        "embers": ([tame(quieter_floor(loop(folder / "fire.wav", 1, 24, 90, 1), .5), 14)], "embers", .14, 0, RATE, True),
        # Nothing in the thunder lies above 11 kHz, so half the rate is enough.
        "thunder": ([thunder(folder, 197, 15, 1800, 4), thunder(folder, 133, 14, 1500, 4)], "rumble", .54, 1, RATE // 2, False),
        "roar": ([curse(folder)], "roar", .25, .1, RATE, False),
        **{f"v{i}": ([voice(folder, i)], None, .25, .05, RATE, False) for i in range(6)},
    }


def piece(file, start, end, halftones, fall, low=70):
    """A short sound out of a file, higher or lower like a tape, with a soft end."""
    x = lower(S.band(load(file), low, 15000)[int(start * RATE):int(end * RATE)], halftones)
    x[:35] *= np.linspace(0, 1, 35)
    n = int(fall * RATE)
    x[-n:] *= np.cos(np.linspace(0, np.pi / 2, n)) ** 2
    return x


def menu(folder):
    """id: (takes, loudness against the hammer as in sounds.py, shortest gap). The hover comes often, so it is very quiet."""
    pebbles, few = folder / "item_stone_02.ogg", folder / "stones_04.ogg"

    def bone(number, end, halftones):
        return piece(folder / f"{number}.ogg", 0, end, halftones, .03)

    S.rng = np.random.default_rng(zlib.crc32(b"menu-choose-B-0"))
    lots = S.mix((0, 1, bone(9, .1, -4)), (.07, .75, bone(0, .14, -3)), (.17, .55, bone(4, .11, -1)), (.29, .35, bone(3, .13, 0)),
                 (.38, .2, bone(7, .06, -1)), (0, .4, piece(folder / "wood_hit_05.ogg", .056, .16, 0, .06)))
    return {
        "menu-hover": ([piece(pebbles, .023, .1, h, .05) for h in (-3, -5, -1)], -15, .05),
        "menu-click": ([piece(few, .021, .11, h, .04) for h in (-3, -5)], -9, .05),
        "menu-choose": ([S.room(lots, .12, .6)], -3, .05),
    }


# ---------------------------------------------------------------- the joined weapons

def cut(file, start, end, halftones, rise, fall, low=60, high=16000):
    x = keep(load(file, 1, max(0, start - .2), end - start + .4), low, high)[int(min(start, .2) * RATE):]
    return fades(lower(x[:int((end - start) * RATE)], halftones), rise, fall)


def alone(x, low, high):
    """Follows the loudest voice of a pack and holds the others back."""
    size, hop = 4096, 512
    window = np.sqrt(np.hanning(size + 1)[:-1])
    x = np.pad(x, size)
    frames = np.stack([np.fft.rfft(x[i:i + size] * window) for i in range(0, len(x) - size, hop)])
    f = np.fft.rfftfreq(size, 1 / RATE)
    near = np.where((f > low) & (f < high))[0]
    strength = np.log(np.abs(frames)[:, near] + 1e-6)
    leap = np.abs(near[:, None] - near[None]) * .35  # A voice glides, it does not jump.
    best, back = strength[0].copy(), []
    for row in strength[1:]:
        ways = best[None] - leap
        back.append(ways.argmax(1))
        best = ways.max(1) + row
    path = [best.argmax()]
    for way in back[::-1]:
        path.append(way[path[-1]])
    pitch = np.convolve(np.pad(f[near[np.array(path[::-1])]], 3, "edge"), np.ones(7) / 7, "valid")
    share = np.zeros(frames.shape)
    for tone in range(1, 14):
        share = np.maximum(share, np.exp(-((f[None] - tone * pitch[:, None]) / (34 * (1 + .25 * tone))) ** 2))
    frames = frames * (.12 + .88 * share)
    out = np.zeros(len(x))
    for i, frame in enumerate(frames):
        out[i * hop:i * hop + size] += np.fft.irfft(frame) * window
    return out[size:-size] / 4


def mead(folder, take):
    """A little wood, then mead that pours, foams and bubbles."""
    down = (take - 1) * -1.5  # The second take is a little lower.
    S.rng = np.random.default_rng(zlib.crc32(f"C{take}".encode()))
    foam = S.band(S.noise(.9), 2500, 9000) * S.swell(.9, .12, 2.2)
    bubbles = S.scatter(.8, 34, S.bubble, 1.4)
    first = folder / ("splash_08.ogg" if take == 1 else "splash_02.ogg")
    return S.room(S.mix((0, .45, S.wood(.15, 300 + 30 * take, .02)), (0, .5, cut(folder / "bfh1_wood_breaking_02.ogg", .04, .1, -4 + down, .001, .03)),
                        (.01, .95, cut(first, .03, .6, -4 + down, .002, .25)), (.12, .7, cut(folder / "splash_07.ogg", .35, 1.1, -5 + down, .05, .3)),
                        (.1, .18, foam), (.15, .3, bubbles)), .1, .5)


def bonfire(folder):
    """Three seconds: she flares up, roars and dies down."""
    torch, seconds = folder / "torch.wav", 3.2
    life = np.interp(S.clock(seconds), [0, .03, .25, 1.6, 2.6, seconds], [.3, .9, 1, .7, .35, 0])
    S.rng = np.random.default_rng(zlib.crc32(b"mB"))
    gusts = np.concatenate([cut(torch, a, b, -7, .05, .12) for a, b in ((3.5, 4.05), (1.95, 2.45), (.95, 1.4), (2.7, 3.2))])
    roar = S.band(S.noise(seconds), 45, 420)
    flutter = 1 + .35 * S.level(S.band(S.noise(seconds), 3, 11))
    x = S.mix((0, 1, cut(torch, 3.52, 4.15, -6, .02, .25)), (0, .75, roar * flutter * life),
              (.25, .6, fades(gusts, .05, .4)[:int(2.8 * RATE)]), (.1, .4, S.air(3, [260, 420, 300], .9) * life[:3 * RATE]),
              (.1, .4, S.scatter(2.8, 45, S.crackle)))
    return fades(tame(x[:int(seconds * RATE)], 7), .004, .6)


def cuckoo(folder):
    """One whole call, high and low, with the pause of the bird itself."""
    S.rng = np.random.default_rng(zlib.crc32(b"cuckoo"))
    call = cut(folder / "cuckoo-pirna.mp3", 10.13, 10.76, -4, .015, .12, 430, 1500)
    return fades(S.room(call, .55, 1.6, 1600)[:int(1.7 * RATE)], .004, .08)


def howl(folder):
    """One wolf out of the pack, lower, and iron that rings with him."""
    x = alone(keep(load(folder / "Wolf_howls.ogg", 1, 20.35, 3.3), 300, 9000), 400, 820)
    x = S.drive(fades(lower(keep(x[int(.2 * RATE):][:int(2 * RATE)], 300, 9000), -7), .03, .8), 1.8)
    t = S.clock(1.2)
    body = sum(a * np.sin(2 * np.pi * f * t) * .5 ** (t / .16) for f, a in
               ((212, .5), (311, .9), (443, .7), (652, .6), (871, .5), (1290, .35), (1760, .25)))
    size = len(x) + len(body)
    ringing = np.fft.irfft(np.fft.rfft(x, size) * np.fft.rfft(body, size), size)
    S.rng = np.random.default_rng(zlib.crc32(b"wC"))
    return fades(S.mix((0, 1, x), (0, .55, ringing), (0, .25, S.iron(1.2, 340, .22)))[:int(3.2 * RATE)], .004, .8)


def snap(folder):
    """The net tightens for a moment, then the rope tears."""
    S.rng = np.random.default_rng(zlib.crc32(b"nA"))
    return S.room(S.mix((0, .45, cut(folder / "sfx_rope_pull_03.wav", .72, .95, -3, .002, .05)), (.13, 1, cut(folder / "whip.wav", .548, .85, -6, .001, .2)),
                        (.13, .6, S.thump(.25, 210, 75, .05)), (.16, .4, cut(folder / "sfx_rope_pull_02.wav", 2.25, 2.6, -4, .004, .2))), .14, .7)


def hull(folder):
    """An old boat under strain, and the water it pushes aside. As long as the boat is on its way: 2.2 seconds (decision 150)."""
    return S.mix((0, 1, tame(cut(folder / "amb_deck_creaks.wav", 5.2, 7, -4, .01, .7), 8)),
                 (.05, .55, cut(folder / "wave_03.flac", .3, 1.9, -5, .1, .7)), (0, .55, cut(folder / "splash2.wav", .1, .9, -6, .004, .5)))


def cart_wheel(folder):
    """It rolls for 1.7 seconds: wood that rumbles, spokes that knock, fire. Then it falls."""
    torch, seconds = folder / "torch.wav", 1.85
    count = int(seconds * RATE)

    def whole(x):
        return np.r_[x[:count], np.zeros(max(0, count - len(x)))]

    life = np.interp(S.clock(seconds), [0, .04, 1.5, seconds], [.4, 1, .85, 0])
    S.rng = np.random.default_rng(zlib.crc32(b"wA"))
    spokes = [S.wood(.12, pitch, .022) for pitch in (210, 185, 225, 170)]
    knocks, at, i = [], 0, 0
    while at < seconds - .2:
        knocks.append((at, 1 - .08 * (i % 2), spokes[i % 4]))
        at, i = at + .13, i + 1
    fire = np.concatenate([cut(torch, a, b, -2, .05, .12) for a, b in ((3.52, 4.1), (1.95, 2.45), (.95, 1.4))])
    fire = whole(fades(fire[:int(1.8 * RATE)], .01, .3))
    rumble = np.resize(cut(folder / "rolling.ogg", 0, 1.05, 0, .01, .01, 70), int(2.2 * RATE))
    rolls = S.mix((0, .8, lower(rumble, -4)[:count] * life), (0, .75, whole(S.mix(*knocks))), (0, .6, fire * life), (0, .25, S.scatter(1.6, 40, S.crackle)))
    falls = S.room(S.mix((0, .9, cut(folder / "sfx_chest_close.wav", .3, .68, -4, .002, .2)), (0, .8, S.drive(S.thump(.35, 150, 58, .07), 2)),
                         (.12, .5, cut(folder / "crack08.mp3.flac", .38, .56, -4, .002, .1)), (.02, .55, cut(torch, 3.6, 4.1, -4, .01, .25)),
                         (.1, .3, S.scatter(.7, 30, S.crackle, 1.4))), .12, .6)
    return fades(rolls[:count], .004, .3), falls


def joined(folder):
    """id: (takes, loudness against the hammer, shortest gap).

    The cuckoo is quiet, because she calls all the time. A real one never calls sooner than after 1.2 seconds."""
    rolls, falls = cart_wheel(folder)
    return {
        "mead-burst": ([mead(folder, 1), mead(folder, 2)], 1.21, .05),
        "more-burn": ([bonfire(folder)], -3.72, .1),
        "cuckoo-call": ([cuckoo(folder)], -6.93, 1.2),
        "wolf-howl": ([howl(folder)], 1.9, .1),
        "net-tear": ([snap(folder)], -2, .1),
        "ferry-pass": ([hull(folder)], -1, .1),
        "wheel-roll": ([rolls], -4, .1),
        "wheel-fall": ([falls], -1.5, .1),
    }


def ear(x, whole):
    """Loudness as the ear hears it: of the whole loop, or of the loudest tenth of a second."""
    if x.ndim == 2:
        return 10 * np.log10(np.mean([10 ** (ear(x[:, c], whole) / 10) for c in (0, 1)]))
    if not whole:
        return S.loudness(x)
    f = np.maximum(np.fft.rfftfreq(len(x), 1 / RATE), 1) ** 2
    curve = 1.2589 * 12194 ** 2 * f ** 2 / ((f + 20.6 ** 2) * np.sqrt((f + 107.7 ** 2) * (f + 737.9 ** 2)) * (f + 12194 ** 2))
    return 10 * np.log10((np.fft.irfft(np.fft.rfft(x) * curve, len(x)) ** 2).mean() + 1e-14)


def save(file, x, rate):
    if rate != RATE:
        n = len(x) * rate // RATE
        x = np.fft.irfft(np.fft.rfft(x, axis=0)[:n // 2 + 1], n, axis=0) * n / len(x)
    with wave.open(str(file), "wb") as f:
        f.setparams((x.ndim, 2, rate, len(x), "NONE", "not compressed"))
        f.writeframes(np.int16(np.round(x.clip(-1, 1) * 32767)).astype("<i2").tobytes())


def build(folder):
    OUT.mkdir(parents=True, exist_ok=True)
    for old in OUT.glob("*.wav"):
        old.unlink()
    song = np.mean([S.loudness(load(ASSETS / f"v{i}.wav")) for i in range(6)])
    table = {}
    for name, (takes, older, asked, gap, rate, loops) in recordings(folder).items():
        takes = [x / np.abs(x).max() * .89 for x in takes]
        goal = ear(load(ASSETS / f"{older}.wav"), loops) if older else song
        # All takes of a sound share one volume, so the louder ones are turned down in the file.
        gains = [10 ** ((goal - ear(x, loops)) / 20) for x in takes]
        for i, (x, gain) in enumerate(zip(takes, gains)):
            save(OUT / f"{name}-{i + 1}.wav", x * gain / max(gains), rate)
        volume = max(gains) * (1 if loops else asked) * SOFTER.get(name, 1)
        table[name] = {"takes": len(takes), "volume": round(volume, 3), "gap": gap}
    hammer = np.mean([S.loudness(load(ASSETS / f"Sounds/hammer-{i}.wav")) for i in (1, 2, 3)])
    for name, (takes, loud, gap) in {**menu(folder), **joined(folder)}.items():
        takes = [S.finish(x) for x in takes]
        gains = [S.HAMMER * 10 ** ((hammer + loud - S.loudness(x)) / 20) for x in takes]
        for i, (x, gain) in enumerate(zip(takes, gains)):
            save(OUT / f"{name}-{i + 1}.wav", x * gain / max(gains), RATE)
        table[name] = {"takes": len(takes), "volume": round(max(gains), 3), "gap": gap}
    lines = ",\n".join(f"  {json.dumps(k)}: {json.dumps(v)}" for k, v in table.items())
    (OUT / "recordings.json").write_text("{\n" + lines + "\n}\n", encoding="utf-8")
    return table


if __name__ == "__main__":
    folder = Path(sys.argv[1] if len(sys.argv) > 1 else tempfile.mkdtemp())
    fetch(folder)
    print(f"{len(build(folder))} recorded sounds in {OUT}")
