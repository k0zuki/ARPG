"""Prepares the music of the game from the recordings the director chose.

Run from MonoGame/:  python3 Tools/music.py [folder with the downloaded recordings]
Needs ffmpeg. A recording that is not in the folder is downloaded from its author's site.

Each piece is brought to a similar loudness, silence at both ends is cut, and it is saved as
Game/Assets/Music/<id>.ogg. Which piece plays when, and how loud, is in music.json there, written by hand.
The authors and the licence are in THIRD-PARTY.txt and must stay there.
"""
import json, re, subprocess, sys, tempfile, urllib.request
from pathlib import Path

OUT = Path(__file__).resolve().parent.parent / "Game/Assets/Music"
BUCKLEY = "https://www.scottbuckley.com.au/library/wp-content/uploads/"
MACLEOD = "https://incompetech.com/music/royalty-free/mp3-royaltyfree/"
IVERS = "https://www.silvermansound.com/wp-content/uploads/"
ELYVILON = "https://opengameart.org/sites/default/files/"
SOURCES = {
    "memories-of-stone": BUCKLEY + "2026/02/MemoriesOfStone.mp3",
    "virtutes-instrumenti": MACLEOD + "Virtutes%20Instrumenti.mp3",
    "drums-in-the-deepwood": ELYVILON + "elyvilon_-_drums_in_the_deepwood_-_09_drums_in_the_deepwood.mp3",
    "moorland": MACLEOD + "Moorland.mp3",
    "the-witch-trial": IVERS + "the-witch-trial.mp3",
    "heavy-heart": MACLEOD + "Heavy%20Heart.mp3",
    "night-vigil": MACLEOD + "Night%20Vigil.mp3",
}
LOUDNESS, PEAK, SILENCE = -18, -1, "-60dB"


def ffmpeg(*args):
    done = subprocess.run(["ffmpeg", "-hide_banner", "-nostats", "-y", *map(str, args)], capture_output=True, text=True)
    if done.returncode:
        sys.exit(done.stderr[-2000:])
    return done.stderr


def prepare(name, source):
    log = ffmpeg("-i", source, "-map", "0:a", "-af", "loudnorm=print_format=json", "-f", "null", "-")
    heard = json.loads(re.search(r"\{[^{}]*\}\s*$", log[: log.rindex("}") + 1]).group())
    gain = min(LOUDNESS - float(heard["input_i"]), PEAK - float(heard["input_tp"]))
    # Cut the silence at the start, turn the piece round, cut again, and turn it back.
    cut = f"silenceremove=start_periods=1:start_threshold={SILENCE}"
    ffmpeg("-i", source, "-map", "0:a", "-map_metadata", "-1", "-fflags", "+bitexact", "-flags:a", "+bitexact",
           "-af", f"volume={gain:.2f}dB,{cut},areverse,{cut},areverse", "-ar", "44100", "-ac", "2",
           "-c:a", "libvorbis", "-q:a", "3", OUT / f"{name}.ogg")
    print(f"{name}: {gain:+.1f} dB, {(OUT / f'{name}.ogg').stat().st_size / 1e6:.1f} MB")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    folder = Path(sys.argv[1] if len(sys.argv) > 1 else tempfile.mkdtemp())
    for name, url in SOURCES.items():
        source = folder / f"{name}.mp3"
        if not source.exists():
            urllib.request.urlretrieve(url, source)
        prepare(name, source)
