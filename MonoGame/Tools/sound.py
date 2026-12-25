"""Temporary synthetic vowels and combat cues. No sampled performances."""
import numpy as np
from pathlib import Path
import wave
rate=24000
rng=np.random.default_rng(1259)
def save(name,raw):
    out=Path('Game/Assets')/(name+'.wav')
    x=raw/max(.0001,np.max(np.abs(raw)))
    with wave.open(str(out),'wb') as f:
        f.setparams((1,2,rate,len(raw),'NONE','not compressed'))
        f.writeframes(np.int16(26500*x).tobytes())
def tone(name,time,base,drop,noise,decay):
    t=np.arange(int(rate*time))/rate
    sig=np.sin(2*np.pi*(t*base+drop*(1-np.exp(-19*t))/19))
    sig+=noise*rng.normal(size=len(t))
    save(name,sig*np.minimum(t*230,1)*(1-t/time)**decay)
tone('impact',.42,49,164,.23,4)
tone('arc',.26,145,1720,.45,3)
tone('hurt',.35,76,45,.38,3)
tone('bolt',.15,415,-90,.4,4)
tone('start',.73,440,440,.006,2)
tone('dash',.25,69,101,1,3)
tone('crack',.085,292,231,.59,3)
tone('drop',.27,880,440,.002,3)
for index,base in enumerate([246.94,293.66,329.63,369.99,392.0,440]):
    t=np.arange(int(rate*1.12))/rate
    f=base*(1+0.0065*np.sin(t*34)-.038*np.exp(-t*42)-.014*t)
    phase=2*np.pi*np.cumsum(f)/rate
    formants=[(670,105),(1140,95),(2690,160)] if index%2==0 else [(410,100),(980,100),(2520,140)]
    harmonics=[(.12+sum(np.exp(-((base*k-a)/b)**2) for a,b in formants))*np.sin(phase*k)/k**.64 for k in range(1,29)]
    y=sum(harmonics)+rng.normal(size=len(t))*.003
    y*=np.minimum(t/.12,1)*(np.clip((1.12-t)/.55,0,1)**1.25)
    save('v'+str(index),y)

