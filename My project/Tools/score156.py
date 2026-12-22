"""Render the original The Living Island cues. Python stdlib + FFmpeg with libvorbis.
Run from My project, specifying a fresh destination. No samples or external recordings.
"""
from array import array
from math import sin, cos, exp, pi, tau, sqrt, tanh
from pathlib import Path
from random import Random
import subprocess
import sys

RATE = 32000
# Each line is 8 measures. The main motif goes up a fifth then closes by a semitone.
# File id, name, bpm, bass note, changes, melody, instrument, amount of wash.
SCORE = [
 # Five dissolves over a descending minor ninth. A second voice never resolves the last question.
 (15, "Depois da última página", 56, 38, [0,3,5,0,-2,3,5,0],
  " . 19 . . 18 15 . . | 12 . . 10 . . 7 . | . 19 . . 22 . 24 . | 18 . . 15 14 . . . | . . 7 . 13 . 12 . | . 15 19 . . 18 . . | 10 . . 12 . 7 . . | 0 . . . . . . . ", "nylon", .81),
 # One-shot cues follow the edits in Cinematic15. Sustains and tape tails
 # decay before the return to gameplay. Leave a short handle for crossfades.
 (2, "Às Margens do Rio", 82, 38, [0,0,3,5,5,-2,0,0],
  ". . . . 7 . . . | 12 . . 19 . 18 . . | . 15 . . . 14 . 12 | . . 7 . . . . . | 12 . 15 . . 19 . . | 22 . 19 . . . . . | . 18 . . 12 . . . | . . . . . . . .", "wire", .57),
 (10, "O Que Vimos Naquela Noite", 96, 38, [0,-2,-2,3,0,1,0,0],
  ". . . 24 . . . . | . . 19 . . 18 . . | . 15 . . . . 12 . | . . . 10 . . . . | 12 . . 19 . 18 . . | . . . . 13 . . . | . 12 . . . . . . | . . . . . . . .", "felt", .72),
 (1, "Colares, 1977", 48, 38, [0,0,-2,-5,3,0,-2,0],
  "12 . 19 18 . 15 . . | . 12 . . 10 . . . | 12 . 17 . 19 . . . | 15 . 14 . . . . . | 22 . . 19 . 18 . . | 15 . . . 12 . . . | 10 . 14 . 13 . . . | 12 . . . . . . .", "felt", .68),
 (3, "A Vila", 62, 38, [0,5,0,-2,3,5,0,0],
  "12 . 19 . . 15 14 . | 17 . . 19 22 . . . | 19 . 15 . 14 . 12 . | 10 . . . . . . . | 15 . 22 19 . . 15 . | 17 . . 24 . 22 . . | 19 . 15 . . 14 12 . | 7 . 12 . . . . .","wire",.32),
 (4, "Além das Árvores", 43, 35, [0,0,1,1,-5,-5,0,0],
  ". . 19 . . . . . | . 18 . 19 . . . . | 13 . . . . . . 25 | . . . . 24 . . . | . 12 . . 7 . . . | . . . . . . . . | 19 . 18 . . 12 . . | . . . . . . . .","hollow",.82),
 (8, "O Rio à Noite", 46, 33, [0,0,5,3,0,-2,-2,0],
  "19 . . 24 . . 22 . | . 19 . . . . . . | 17 . . 20 . 19 . . | 15 . . . . . . . | . . 19 . . 18 . . | 15 . . . 12 . 10 . | . . 13 . . 12 . . | 7 . . . . . . .","glass",.58),
 (5, "Frequência Desconhecida", 55, 36, [0,0,0,1,0,-6,0,0],
  ". . 24 24 . 25 . . | . . 24 . . . . . | 12 . . 18 . . . . | 19 . 18 . . . 13 . | . . 24 24 . 25 . . | 18 . . . . . . . | . 12 . . 13 . . . | 12 . . . . . . .","tape",.83),
 (6, "Luzes no Horizonte", 51, 38, [0,0,3,3,5,1,0,0],
  "24 . . . 31 . 30 . | . . 27 . . . . . | 22 . . . 19 . . . | 27 . . . . . . . | 29 . 31 . . 34 . . | . . 31 . 30 . . . | 27 . . 24 . . . . | . . 19 . . . . .","glass",.61),
 (7, "A Ilha em Silêncio", 40, 38, [0,0,-2,-2,0,0,-5,0],
  "12 . . . . . . . | . . . . 19 . . . | . . 17 . . . . . | . . . . . . . . | . . . . . . . . | 15 . . . 14 . . . | 12 . . . . . . . | . . . . . . . .","felt",.23),
 (9, "O Mistério de Colares", 60, 38, [0,-5,0,1,3,1,0,0],
  "12 . 19 18 . 15 12 . | 7 . 12 . 13 . . . | 12 . . 19 18 . 15 . | 13 . 12 . . . . . | 27 . 22 19 . 18 15 . | 25 . 19 18 13 . . . | 24 . . 19 . 18 . . | 12 . . . . . . .","hollow",.85)
]

def render(spec, directory):
    code,title,bpm,root,changes,phrase,voice,depth = spec
    step = 30/bpm
    once = code in (2,10,15)
    total = round(RATE*64*step)
    left,right = array('f',[0])*total,array('f',[0])*total
    rng=Random(197700+code)

    def note(start,pitch,beats,gain,pan,kind):
        hz=440*2**((pitch-69)/12)
        duration=beats*step
        n=int(RATE*duration)
        onset=int(start*RATE*step)
        freq=tau*hz/RATE
        a,b=sqrt(.5-pan*.47)*gain,sqrt(.5+pan*.47)*gain
        offset=rng.random()*tau
        for j in range(n):
            t=j/RATE
            u=j/n
            if once and not 0<=onset+j<total:continue
            i=(onset+j)%total
            # tape speed fluctuation under a cent, with a slower beating oscillator
            p=freq*j+.072*sin(3.13*t+offset)+.013*sin(t*32)
            if kind=='pad':
                val=sin(pi*u)**2*(sin(p)+.39*sin(p*1.006+offset)+.18*sin(2.002*p)+.07*sin(p*3.009))
            elif kind=='tape':
                val=sin(pi*u)**2*(sin(p+1.74*sin(p*.503))+sin(p*1.009)*.45)
            elif kind=='glass':
                val=sin(pi*u)**2*(sin(p)+.4*sin(2.011*p)+.15*sin(3.95*p))
            elif kind=='tine':
                # Bent metal reed with a second, sympathetically vibrating tongue.
                env=(1-exp(-t*99))*exp(-2.12*t)*(1-u**4)
                val=env*(sin(p+.11*sin(2*p))+.32*sin(2.016*p)+.47*sin(4.26*p)*exp(-7*t))
            elif kind=='nylon':
                env=(1-exp(-105*t))*exp(-1.44*t)*(1-u**2)
                val=env*(sin(p)+.46*sin(2*p+.07)*exp(-t)+.3*sin(3.01*p)*exp(-2*t)+.22*sin(p*1.004))
            else:
                rate={'felt':1.72,'wire':2.95,'hollow':3.81,'pulse':8.4}[kind]
                env=(1-exp(-t*180))*exp(-rate*t)*(1-u**3)
                if kind=='hollow':
                    val=env*(sin(p)+.57*sin(2.73*p)+.22*sin(5.41*p)*exp(-9*t))
                elif kind=='pulse':
                    val=env*(sin(p-1.95*exp(-48*t))+.12*sin(3.02*p))
                else:
                    val=env*(sin(p)+.42*sin(p*2.002)*exp(-t)+.24*sin(p*3.007)*exp(-t*2))
                    if kind=='wire':val+=env*.31*sin(4.013*p+.32*sin(1.996*p))
            left[i]+=a*val
            right[i]+=b*val
    for m in range(4):
        pos=16*m
        note(pos-4,root+changes[2*m]-12,24,.38*depth,0,"pad")
        note(pos-6,root+changes[2*m+1]+7,21,.14*depth,(-1)**m*.39,"pad")
        if code==2:
            # A rocking pattern that breaks off when the boat lands.
            if m<2:
                for k in (0,3,8,11):
                    note(pos+k,root+(7 if k%2 else 0),3,.17,.26 if k%2 else -.26,'pulse')
            note(pos+3,root+changes[2*m]+19,12,.118,(-1)**m*.58,"glass")
        if code==15:
            # The last typewriter strokes give way to the interval first heard at the pier.
            note(pos+.5,root+(31,29,25,24)[m],11,.092,(-1)**m*.42,"glass")
            note(pos+4,root+(15,17,13,12)[m],12,.074,.31,"tape")
            for j in range(2 if m<3 else 1):
                note(pos+2.5+6*j,root+changes[2*m+j]+7,5,.15,-.38,"tine")
            if m<3:
                note(pos+11.5,root-5,3,.091,.25,"hollow")
        if code==10:
            note(pos+4,root+(19,18,13,12)[m],14,.122,(-1)**m*.65,"glass")
            if m==2:note(pos+6,root+13,14,.082,-.2,"tape")
        if code in (4,5,9):note(pos+4,root+13,15,.09,(-1)**m*.71,"tape")
        if code in (3,8,9):
            for k in (0,6,9,14):
                note(pos+k,root+changes[2*m+k//8],3,.17,.09,'pulse')
        if code in (11,12,13,14):
            for k in (0,8):
                base=root+changes[2*m+k//8]
                if code==11:
                    # Two hands across the gunwale, grouped 3 + 3 + 2.
                    for j,offset in enumerate((0,3,6)):
                        note(pos+k+offset,base+(0,7,12)[j],4,(.19,.12,.09)[j],-.42,'nylon')
                if code==12 and (m!=2 or k):
                    note(pos+k+1.5,base+12,10,.084,.38,'glass')
                    note(pos+k+4,base+7,7,.14,-.38,'felt')
                if code==13:
                    note(pos+k-3,base+13,13,.092,(-1)**m*.5,'tape')
                    if m!=3:note(pos+k+6.25,base+19,3,.085,-.5,'hollow')
                if code==14:
                    for j in (0,4.5):
                        note(pos+k+j,base+7,3,.19,.22 if j else -.22,'pulse')
                    note(pos+k+.4,base+19,7,.085,.54,'glass')
    notes=phrase.replace('|','').split()
    assert len(notes)==64
    for j,v in enumerate(notes):
        if v=='.':continue
        note(j+.02*rng.random(),root+int(v),5 if voice in ('tape','glass') else 6,
             (.16 if voice in ('glass','tape') else .39)*rng.uniform(.69,1),rng.uniform(-.48,.48),voice)
    # Alternating, diffused tape echoes wrap at the loop boundary.
    for delay,level in ((.193,.255),(.354,.208),(.622,.153),(1.213,.118)):
        off=int(delay*RATE)
        l,r=left[:],right[:]
        for i in range(off if once else 0,total):
            left[i]+=r[i-off]*level
            right[i]+=l[i-off]*level
    peak=max(max(map(abs,left)),max(map(abs,right)))
    factor=.77/peak
    out=array('h')
    for i in range(total):
        env=min(1,i/(RATE*.35),(total-i)/(RATE*3.3)) if once else 1
        out.append(round(30500*env*tanh(left[i]*factor)))
        out.append(round(30500*env*tanh(right[i]*factor)))
    dest=directory/f"{code:02}.ogg"
    subprocess.run(['ffmpeg','-loglevel','error','-n','-f','s16le','-ar',str(RATE),'-ac','2','-i','pipe:0',
                    '-metadata','title='+title,'-metadata','album=Colares 1977 - The Living Island',
                    '-codec:a','libvorbis','-q:a','5',str(dest)],input=out.tobytes(),check=True)
    print(dest, title, round(total/RATE,2),flush=True)

if __name__=='__main__':
    dest=Path(sys.argv[1])
    dest.mkdir(parents=True,exist_ok=True)
    for spec in SCORE:
        if len(sys.argv)>2 and str(spec[0]) not in sys.argv[2:]:continue
        render(spec,dest)
