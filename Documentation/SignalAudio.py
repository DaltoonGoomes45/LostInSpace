"""Original score and electronic cues. Run from project root."""
import math as m, wave, array
from pathlib import Path
R=24000
def start(seconds):
 global samples
 samples=[0.0]*round(seconds*R)
def tone(at,note,length,gain,end=None,attack=.015,decay=3,shine=.18):
 f=440*2**((note-69)/12)
 target=f if end is None else 440*2**((end-69)/12)
 for i in range(round(length*R)):
  t=i/R
  phase=m.tau*t*(f+(target-f)*t/(2*length))
  env=min(1,t/attack)*min(1,(length-t)/.08)*m.exp(-decay*t/length)
  samples[(round(at*R)+i)%len(samples)]+=gain*env*(m.sin(phase)+shine*m.sin(2*phase+.25*m.sin(phase)))
def save(path,peak):
 p=Path('Assets/Audio/'+path+'.wav')
 p.parent.mkdir(exist_ok=True,parents=True)
 if p.exists():return
 scale=peak*32767/max(map(abs,samples))
 with wave.open(str(p),'wb') as out:
  out.setparams((1,2,R,0,'NONE','NONE'))
  out.writeframes(array.array('h',(round(x*scale) for x in samples)).tobytes())
start(48)
for bar,notes in enumerate([(38,57,60,65,69),(34,53,57,62,65),(41,57,60,64,67),(36,55,60,62,64),(38,53,57,60,64),(34,53,57,60,65),(43,58,62,65,69),(36,55,58,62,67)]):
 base=bar*6
 for j,n in enumerate(notes):
  tone(base+j*.035,n,7.2,.22 if j==0 else .102,n+.06,1.1,.74)
  tone(base+j*.035,n+.09,6.9,.045,n-.05,1.4,.8)
 for step,k in enumerate([1,3,2,4,3,2,1,2]):
  if (bar+step)%5==0:continue
  tone(base+step*.75,notes[k]+12,2.1,.095,attack=.04,decay=5)
  tone(base+step*.75+.375,notes[k]+12,1.8,.025)
 for j,k in enumerate([3,4,2] if bar%2 else [4,2,3]):
  tone(base+.375+1.5*j,notes[k]+(12 if bar>=4 else 0),2.7,.12,attack=.16)
save('Music/Orbit',.72)
for name,seq,dur in [('Jump',[(53,77)],.23),('Cell',[76,83],.12),('Hurt',[(55,36),(49,32)],.13),('Fall',[(74,40),(52,30)],.26),('Shot',[(87,42)],.19),('Beacon',[62,69,76],.15),('Module',[65,69,72,79],.14),('Defeat',[62,57,53,50],.32),('Victory',[62,65,69,74,76,77,81],.21),('Select',[72,79],.065)]:
 start((len(seq)+2)*dur)
 for i,n in enumerate(seq):
  x,y=n if isinstance(n,tuple) else (n,n)
  tone(i*dur,x,dur*(1 if x!=y else 2.7),.6,y,.006,1.9,.3)
  tone(i*dur+.025,x-12,dur*1.4,.23,y-12,.008,3)
 save('SFX/'+name,.63)
