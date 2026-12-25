"""Render the forest's wind, water, embers and thunder as original PCM cues."""
from pathlib import Path
import numpy as np
from scipy.signal import butter,sosfilt
import wave
rate=24000
rng=np.random.default_rng(1259)
def noise(count,cutoff,kind="lowpass"):
    return sosfilt(butter(3,cutoff,fs=rate,output='sos',btype=kind),rng.standard_normal(count))
def write(name,data):
    samples=np.int16(data*24000/np.max(np.abs(data)))
    with wave.open(str(Path(__file__).parent.parent/'Game'/'Assets'/(name+'.wav')),'wb') as f:
        f.setparams((1,2,rate,len(samples),'NONE','uncompressed'))
        f.writeframes(samples.tobytes())
def loop(name,data):
    n=rate//2
    ramp=np.linspace(0,1,n)
    data[:n]=data[:n]*ramp+data[-n:]*(1-ramp)
    write(name,data[:-n])
n=rate*10
t=np.arange(n)/rate
loop('wind',noise(n,240)*(.78+.18*np.sin(t*1.14)+.13*np.cos(t*2.7))+.04*noise(n,[510,690],'bandpass'))
rain=noise(n,[800,5800],'bandpass')
for i in rng.integers(0,n-600,480):
    rain[i:i+600]+=2*np.sin(t[:600]*rng.uniform(13000,24300))*np.exp(-t[:600]*189)
loop('rain',rain)
crackle=noise(n,[185,1050],'bandpass')
for i in rng.integers(0,n-400,92):
    crackle[i:i+400]+=rng.standard_normal(400)*np.exp(-t[:400]*374)
loop('embers',crackle)
thunder=np.zeros(rate*5)
for k in range(3):
    start=int(k*.36*rate)
    a=t[:len(thunder)-start]
    thunder[start:]+=noise(len(a),185-47*k)*np.minimum(1,a*11)*np.exp(-1.67*a)
write('rumble',thunder)

