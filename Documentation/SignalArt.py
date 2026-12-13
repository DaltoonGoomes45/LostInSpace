"""Run from project root. Existing PNGs are always preserved."""
import struct,zlib,math,random
from pathlib import Path
random.seed(621)
def new(w=32,h=32):
 global W,H,a
 W,H=w,h
 a=[['']*w for _ in range(h)]
def r(x,y,w,h,c):
 for j in range(max(0,y),min(H,y+h)):
  for i in range(max(0,x),min(W,x+w)):a[j][i]=c
def e(x,y,w,h,c):
 for j in range(-h,h+1):
  d=int(w*math.sqrt(1-(j/h)**2))
  r(x-d,y+j,2*d+1,1,c)
def line(x,y,u,v,c,t=1):
 n=max(abs(x-u),abs(y-v),1)
 for i in range(n+1):r(round(x+(u-x)*i/n),round(y+(v-y)*i/n),t,t,c)
def box(x,y,w,h,c):
 r(x+2,y,w-4,h,c);r(x,y+2,w,h-4,c);r(x+1,y+1,w-2,h-2,c)
def save(name):
 p=Path('Assets/Sprites/'+name+'.png');p.parent.mkdir(parents=True,exist_ok=True)
 if p.exists():return
 def chunk(k,b):return struct.pack('>I',len(b))+k+b+struct.pack('>I',zlib.crc32(k+b))
 raw=b''.join(b'\0'+b''.join(bytes.fromhex(c+'ff' if c else '00000000') for c in row) for row in a)
 p.write_bytes(b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('>IIBBBBB',W,H,8,6,0,0,0))+chunk(b'IDAT',zlib.compress(raw,9))+chunk(b'IEND',b''))
k,d,m,s,w,c,b,o,f,g='080D1C 192745 42567B 93B2CE E8F1FA 00D9FF 1262A1 FFAD42 FF4057 65E572'.split()
for state in 'Idle Walk Run Jump Fall Climb Hurt'.split():
 for i in range(4):
  new(32,48)
  q=[0,1,0,-1][i];y=[1,0,0,1][i];cl=state=='Climb'
  stride=dict(Walk=4*q,Run=7*q,Jump=4,Fall=-4,Hurt=-3,Climb=2*q).get(state,0)
  for z in (1,-1):
   x=14+z*4+stride*z;h=42-(4 if cl and z*q>0 or state=='Jump' and z==1 else 0)
   line(14+z*3,31,x,h,k,6);line(15+z*3,32,x+1,h,s if z>0 else w,4)
   r(x,h-3,6,3,m);box(x-1,h,10,6,k);r(x,h+1,6,2,s);r(x+5,h+2,3,2,o)
  box(2,20+y,10,16,k);box(3,21+y,8,13,m);r(3,24+y,3,6,o);r(4,22+y,4,1,w)
  box(8,17+y,17,19,k);box(9,19+y,15,14,s);r(15,21+y,8,10,w);r(16,24+y,7,5,d);r(18,25+y,4,1,c);r(20,27+y,2,1,o);r(10,32+y,12,2,d)
  box(5,1+y,23,21,k);box(6,2+y,21,18,s);box(8,2+y,18,15,w);r(12,2+y,10,2,o)
  box(11,6+y,19,13,d);box(13,7+y,16,10,b);box(14,7+y,14,7,c);r(16,8+y,6,2,w);r(15,10+y,2,2,w);r(20,15+y,6,1,c)
  box(6,9+y,6,8,m);r(7,11+y,3,4,o)
  for z in ([1,-1] if cl else [-1]):
   x=10 if z<0 else 21;u=x+stride if not cl else x+z*3
   v=22+z*q*6 if cl else (16+i if state=='Hurt' else 24 if state=='Fall' else 29+y)
   line(x-3,22+y,u-3,v,k,7);line(x-2,22+y,u-2,v,s,5);box(x-3,21+y,7,7,w);r(x-2,25+y,5,2,o);box(u-3,v,7,5,d);r(u-2,v,5,2,w)
  save('Characters/Signal/'+state+str(i))
for state in 'Rest Bounce Hover Patrol Stand Charge Fire Cell Beacon Beam Bolt Lift'.split():
 for i in range(4):
  new();q=[0,1,2,1][i]
  if state in ('Rest','Bounce'):
   t=q*(2 if state=='Bounce' else 1)
   for x,y,rx,ry,col in [(15,20,13+t//2,10-t,k),(15,20,12+t//2,9-t,'127365'),(16,18,11,7-t,g),(11,15,4,2,'BDFF97')]:e(x,y+t//2,rx,ry,col)
   for x in (13,22):
    e(x,18+t,3,4,k);r(x,16+t,2,2,w)
   for x in (5,14,24):e(x,27,4,2,'30B76B')
   r(16,24+t,4,1,k);r(8,21+t,3,1,w)
  elif state in ('Hover','Patrol'):
   y=q if state=='Hover' else 1
   for x in (2,23):
    box(x,9+y,7,14,k);r(x+1,11+y,5,9,m);r(x,12+y,7,2,s);r(x+1,22+y,5,3,c);r(x+2,23+y,3,3+q,w)
   box(5,6+y,23,16,k);box(6,7+y,21,13,m);box(9,7+y,16,5,s);box(10,10+y,18,9,d);r(14,13+y,12,3,f);r(20,13+y,4,2,w);r(8,18+y,5,2,o)
  elif state in ('Stand','Charge','Fire'):
   box(4,23,26,9,k);r(6,24,22,5,m);r(9,20,15,5,d);box(8,4,22,19,k);box(9,5,20,15,m);box(11,5,16,6,s)
   for x in (15,19,23):r(x,7,3,2,c if state=='Stand' else f)
   box(0,11,21,10,d);r(1,12,17,3,s);r(3,11,3,10,m);r(9,16,9,2,o)
   if state!='Stand':e(3,16,2+q,3+q,c if state=='Fire' else f);r(1,14,3,4,w)
  elif state=='Cell':
   box(3,1,26,30,k);box(5,3,22,26,m);r(7,6,18,20,d);r(9,8,14,16,b);r(11,9,10,14,c);r(12,10+q,8,6,w)
   for y in (3,26):r(8,y,16,3,s);r(12,y,8,2,o)
  elif state=='Beacon':
   r(12,2,8,28,s);r(14,4,3,24,w);box(2,0,28,12,w);r(6,3,20,6,d);r(8,4,5+q*5,3,w);r(2,29,28,3,w)
  elif state=='Beam':
   r(12,0,8,32,w);r(2,0,2,32,s);r(28,0,2,32,s)
   for y in range(0,32,8):line(4,y,12,y+q+2,w,2);line(19,y+q+2,27,y,w,2)
  elif state=='Bolt':
   for j,col in enumerate((b,c,w)):e(17,15,14-j*4,12-j*3,col)
  else:
   box(0,0,32,32,k);r(1,2,30,26,m);r(1,2,30,4,s);r(3,9,26,14,d)
   for x in range(4,28,6):line(x,19,x+3,11,o,2)
   r(10,25,10+q,3,c)
  save(('Enemies/' if state in ('Rest','Bounce','Hover','Patrol','Stand','Charge','Fire','Bolt') else 'Collectibles/' if state=='Cell' else 'Environments/')+'Signal/'+state+str(i))

for j,name in enumerate(['Planet','Caves','Station']):
 base='Environments/'+name+'/'
 new()
 if j<2:
  for y in range(32):
   for x in range(32):
    v=math.sin(x*.5+y*.2)+math.sin(y*.62-x*.24)+random.random()*.45
    a[y][x]=[k,'241B45','3D365F',m][min(3,max(0,int(v+1.6)))]
  for x in range(32):
   t=int(4+2*math.sin(x*.6));r(x,0,1,t,'537999' if not j else '5164AF');r(x,0,1,2,s if not j else c)
 else:
  r(0,0,32,32,k);box(1,1,30,29,m);box(3,5,26,23,d);r(2,1,28,2,s)
  for x in range(6,26,4):line(x,11,x-3,19,m,2)
  r(20,24,6,2,o)
 save(base+'Deck')
 new()
 if not j:
  for x in range(2,31,5):
   h=random.randrange(3,22);line(15,31,x,h,'286379',2);e(x,h,2,3,'6EC7B9');r(x,h,1,2,w)
 elif j==1:
  for x,h in [(6,12),(24,9),(14,1)]:
   for y in range(h,32):
    t=min(6,(y-h)//2);r(x-t,y,t*2+1,1,'6854BF');r(x-t,y,t,1,b);r(x-t,y,2,1,c)
 else:
  box(1,4,30,28,m);r(3,6,26,24,d);r(6,9,20,9,b);r(7,10,11,2,c)
  for x in range(6,27,4):r(x,21,2,5,f if x==6 else s)
 save(base+'Prop')
 for layer in range(2):
  new(512,384)
  if not layer:r(0,0,W,H,['100F2D','0D1028','10182B'][j])
  if not j and not layer:
   for _ in range(470):r(random.randrange(W),random.randrange(H),1,1,random.choice([m,s,w]))
   e(346,148,59,59,'81559B');e(338,153,56,55,'523B82')
   for _ in range(26):
    x=random.randrange(-43,43);y=random.randrange(-35,35)
    if x*x+y*y<1900:e(342+x,150+y,6,3,'432F70')
   for x in range(252,441):r(x,148-(x-346)//4,1,3,'D08DAA')
  if j<2:
   for x in range(W):
    u=x*math.pi/256
    h=int(212+layer*45+28*math.sin(4*u)+12*math.sin(11*u)+6*math.sin(25*u)+random.randrange(4))
    r(x,h,1,H-h,'252047' if layer else '382957');r(x,h,1,4,'46356F' if layer else '564184')
    if j:r(x,0,1,int(60+layer*35+abs(math.sin(u*17))*44+15*math.sin(u*7)),'241B45' if layer else '383265')
  else:
   for x in range(0,512,128):
    if not layer:
     box(x+2,34,124,310,d);box(x+10,115,108,100,k)
     for n in range(4):r(x+14,122+n*22,98,3,m)
     r(x+25,134,39,3,'346888');r(x+84,134,12,3,'983958')
    else:
     r(x,0,14,H,'1B253F');r(x+2,0,3,H,m)
     for y in (67,82,280):r(x,y,128,12,d);r(x,y,128,2,m)
     for t in range(128):r(x+t,90+int(46*math.sin(t*math.pi/128)),2,3,k)
     r(x,153,12,4,f)
  save('Backgrounds/'+name+str(layer))
new()
for x in [5,16,26]:
 for y in range(4,32):
  t=(y-4)//5;r(x-t,y,t*2+1,1,f);r(x-t,y,1,1,w)
save('Environments/Signal/Thorns')
new()
for x in (1,26):r(x,0,5,32,m);r(x,0,2,32,s)
for y in (4,20):r(4,y,24,5,d);r(4,y,24,2,o)
save('Environments/Signal/Rail')
