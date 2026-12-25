"""Original short, gravelly shout. Glottal pulses pass through three vowel formants."""
from pathlib import Path
import numpy as np
from scipy.signal import iirpeak, lfilter
import wave
rate=24000
t=np.arange(round(rate*.76))/rate
rng=np.random.default_rng(440)
freq=101+53*np.exp(-((t-.18)*9)**2)-39*t+3*np.sin(t*115)+rng.normal(0,5,len(t))
p=np.cumsum(freq/rate)
voice=np.sin(2*np.pi*p)*.52+np.power((p%1),4)+rng.normal(0,.086,len(t))
voice*=.88+.12*np.sin(p*np.pi)
shout=sum(w*lfilter(*iirpeak(hz, q,fs=rate),voice) for hz,q,w in [(725,4,1),(1120,7,.6),(2430,9,.24)])
shout=np.tanh(5*shout)*np.clip(t*16,0,1)*np.clip((.55-t)*4,0,1)
for lag in [1283,2331,3153]:
    shout[lag:]+=shout[:-lag]*.19
with wave.open(str(Path(__file__).parent.parent/'Game'/'Assets'/'roar.wav'),'wb') as f:
    f.setparams((1,2,rate,len(t),'NONE','uncompressed'))
    f.writeframes(np.int16(28000*shout/abs(shout).max()).tobytes())
