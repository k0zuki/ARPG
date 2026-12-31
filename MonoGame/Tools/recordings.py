"""Prepares the recorded sounds of the game: weather, campfire, thunder, singing, the curse and the menu.

Run from MonoGame/:  python3 Tools/recordings.py [folder with the downloaded recordings]
Needs numpy and ffmpeg. A recording that is not in the folder is downloaded from its page.
It uses the echo and the loudness measure of Tools/sounds.py.

Writes Game/Assets/Recordings/<id>-<take>.wav and recordings.json there, in the form of Sounds/sounds.json.
For wind, rain and embers, "volume" multiplies the loudness that the game asks for, so it may be above 1.
Every sound plays as loud as the older one it replaces, unless SOFTER says otherwise. The director picked them all by ear on
29 December 2026 (decisions 117 and 121). The authors and licences are in THIRD-PARTY.txt and must stay there.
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
}
# Small collections of short sounds, and the files taken from each.
PACKS = {
    "80-CC0-RPG-SFX_0.zip": ["item_stone_02.ogg", "stones_04.ogg"],
    "bones_rattle.zip": ["0.ogg", "3.ogg", "4.ogg", "7.ogg", "9.ogg"],
    "100-CC0-wood-metal-SFX.zip": ["wood_hit_05.ogg"],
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
    for name, (takes, loud, gap) in menu(folder).items():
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
