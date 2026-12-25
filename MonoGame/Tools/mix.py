"""Mix the temporary cues at the frame they fire during --reel. Run from the solution folder."""
import sys, wave
import numpy as np
from pathlib import Path
p=Path(sys.argv[1])
rate=24000
frames=(p/'trial.rgba').stat().st_size//(1280*720*4)
mix=np.zeros(frames*(rate//30))
for line in (p/'events.tsv').read_text().splitlines():
    frame,name,gain=line.split()
    start=int(frame)*(rate//30)
    with wave.open(str(Path('Game/Assets')/(name+'.wav')),'rb') as f:
        assert (f.getframerate(),f.getsampwidth(),f.getnchannels())==(rate,2,1)
        x=np.frombuffer(f.readframes(f.getnframes()),dtype='<i2').astype(float)/32768
    n=min(len(x), len(mix)-start)
    mix[start:start+n]+=x[:n]*float(gain)
mix[-1200:]*=np.linspace(1,0,1200)
with wave.open(str(p/'preview.wav'),'wb') as f:
    f.setparams((1,2,rate,len(mix),'NONE','not compressed'))
    f.writeframes(np.int16(30000*np.tanh(2.2*mix)).tobytes())
