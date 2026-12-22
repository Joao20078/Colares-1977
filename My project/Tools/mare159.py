"""Partituras e paisagens de Colares. Python padrão e FFmpeg. Nenhum sample externo.
Execute em My project com um diretório de saída novo. Pastas relativas a Resources.
"""
from array import array
from math import sin, exp, tau, pi, sqrt, tanh
from pathlib import Path
from random import Random
import subprocess
import sys
from score156 import render

# Pausas, síncopes e inversões do intervalo que aparece em Colares, 1977.
pieces = [
 (11,"Linha de maré",66,38,[0,5,-2,0,3,0,5,0],
  ". . 19 . . 18 15 . | 17 . 12 . . . 10 . | . 14 17 . . 12 . . | 7 . . . 10 12 . . | 19 . 22 . 19 . . 15 | . 14 12 . . 7 . . | 10 . . 17 . 15 14 . | . 12 . . . . . .","nylon",.38),
 (12,"Retrato na cristaleira",53,38,[3,3,0,-2,3,5,0,0],
  ". 19 . . . 22 . . | 18 . 19 . . . . . | 15 . . 14 . 12 . . | . . 10 . 7 . . . | . 15 . . 19 . 22 . | . . 24 . 22 . 17 . | 18 . 19 . . 15 . 14 | . . 12 . . . . .","tine",.31),
 (13,"Sob a copa fechada",46,35,[0,0,1,-5,0,1,-1,0],
  ". . . . 12 . 19 . | . . . 18 . . . . | 13 . . . . 20 . . | . . 19 . . . . . | . 24 . . 18 . . . | 13 . . . . . 12 . | . . . 11 . . 19 . | 18 . . . . . . .","hollow",.86),
 (14,"Dois remos no escuro",72,38,[0,-2,0,1,5,3,1,0],
  "12 . 19 . . . 18 . | 17 . . . 10 . . . | 12 . . 19 . 24 . . | . 25 . 20 . . 13 . | . . 17 . . 22 . . | 19 . . . 15 . . 14 | . 13 . 20 . . . . | 19 . . 18 . . 12 .","wire",.58)
]
rate=32000
def capture(folder,name,duration,events,seed):
    # Each event is a frequency contour, amplitude, noise band and vibrato.
    rng=Random(1977+seed)
    frames=array('f',[0])*int(rate*duration)
    for start,length,f0,f1,level,air,warble in events:
        phase=low=slow=0.0
        wobble=rng.uniform(0,tau)
        for j in range(int(length*rate)):
            t=j/rate
            x=t/length
            freq=f0+(f1-f0)*x+warble*sin(tau*t*7.4+wobble)
            phase+=tau*freq/rate
            noise=rng.uniform(-1,1)
            low+=min(.85,5.4*freq/rate)*(noise-low)
            slow+=min(.65,1.76*freq/rate)*(low-slow)
            voice=sin(phase+.17*sin(phase*2.01))+.24*sin(phase*2.014)+.11*sin(phase*3.01)
            tube=(low-slow)*sqrt(rate/max(freq,40))*1.9
            idx=int(start*rate)+j
            if idx>=len(frames):break
            frames[idx]+=level*sin(pi*x)**(.68 if air<.65 else 1.6)*(.82+.18*sin(t*26+wobble))*((1-air)*voice+air*tube)
    for delay,amp in ((.046,.14),(.147,.11),(.298,.072)):
        shift=int(rate*delay)
        for i in range(shift,len(frames)):frames[i]+=amp*frames[i-shift]
    gain=.76/max(map(abs,frames))
    data=array('h',(round(31400*tanh(sample*gain)*min(1,i/400,(len(frames)-i)/2400)) for i,sample in enumerate(frames)))
    subprocess.run(['ffmpeg','-loglevel','error','-n','-f','s16le','-ar',str(rate),'-ac','1','-i','pipe:0',
                    '-metadata','title='+name,'-c:a','libvorbis','-q:a','6',str(folder/(name+'.ogg'))],input=data.tobytes(),check=True)

def effects(root):
    out=root/'Estuario'
    out.mkdir(parents=True,exist_ok=True)
    # Dawn call, distant reply, night pools, wind through a palm and ripples on the hull.
    sounds=[
     ("Assobio",2.95,[(.08,.44,1420,2080,.67,.075,41),(.71,.29,1890,1530,.54,.08,22),(1.16,.48,1450,1840,.6,.13,35),(1.94,.41,2130,1360,.38,.11,56)]),
     ("Resposta",2.56,[(.14,.37,2290,1640,.52,.06,82),(.66,.46,2010,1390,.51,.11,71),(1.38,.57,1580,2260,.52,.12,45)]),
     ("Brejo",4.3,[(t,.19,362,211,.49,.2,27) for t in (.1,.33,.58,1.43,1.69,3.1,3.38)]+[(t,.14,1420,1910,.14,.08,18) for t in (1,1.18,2.3,2.46,2.64,3.67)]),
     ("Palha",5.4,[(.1,4.83,251,496,.29,1,30)]+[(i*.19,.62,1730,864,.13+.11*sin(i*.6),1,70) for i in range(24)]),
     ("Costado",4.9,[(.1,1.7,330,135,.29,1,25),(2.03,2.36,380,96,.32,1,71)]+[(t,.39,501,1934,.11,.86,43) for t in (.56,.81,1.12,2.52,2.85,3.43)]+[(t,.27,147,65,.17,.17,3) for t in (.4,2.37,3.08)]),
     ("Corrente",6.8,[(.07,6.25,81,58,.44,.21,2),(.56,4.9,211,362,.17,.11,2.8),(2.1,3.7,720,194,.23,.89,12),(3.3,2.83,109,162,.34,.04,.6)]),
     ("Copa",5.8,[(.1,5.23,144,150,.26,.39,.87)]+[(t,.38,1500/(i+1),97,.5,.54,6)for i,t in enumerate((.34,.96,2.8,3.45,4.14))]),
     ("Fio",6.2,[(.06,5.7,119,121,.34,.09,.18),(.53,4.61,120,125,.33,.04,.45)]+[(t,.62,379,968,.16,.67,41)for t in (.47,1.12,3.41,4.32)]),
     ("Veneziana",5.4,[(.05,4.75,183,179,.24,.09,1.24)]+[(.46+i*.49,.91,368+i*29,380+i*28,.41,.11,1.93)for i in range(8)])]
    for i,(name,duration,events) in enumerate(sounds):capture(out,name,duration,events,i)

def crafts(root):
    out=root/'Estuario'
    out.mkdir(parents=True,exist_ok=True)
    # Ratchet, bobbin, coffee mill and grater. Match the wheel easing curve.
    for index,name in enumerate(('Carretilha','Costura','Moinho','Ralador')):
        beats=(18,14,9,12)[index]
        pulse=[]
        if index==0:
            # Clacking pin makes two close knocks. It catches again on the last turn.
            for at,hz in ((.04,273),(.41,286),(1.44,187)):
                pulse.extend([(at,.049,1180,561,.45,.65,4),
                              (at+.005,.136,hz,hz*.81,.64,.19,3)])
        for step in range(beats):
            lo,hi=0.,1.
            for _ in range(16):
                t=(lo+hi)*.5
                if t*t*(3-2*t)<(step+.35)/beats:lo=t
                else:hi=t
            start=t*1.85
            weight=1 if step%2==0 else .64
            if index==0:
                if step%6==2:continue
                pulse.extend([(start,.04,981,338,.064*weight,.58,2),(start+.006,.06,368,207,.049,.38,5)])
            elif index==1:
                pulse.extend([(start,.065,201,121,.58*weight,.36,4),(start+.017,.031,2262,530,.55,.85,3)])
            elif index==2:
                pulse.extend([(start,.165,361,119,.44,.96,37),(start+.04,.066,120,78,.26*weight,.62,5)])
            else:
                pulse.extend([(start,.104,1423,273,.26*weight,.98,62),(start+.012,.124,288,101,.27,.89,27)])
        if index==0:pulse.append((1.81,.138,181,103,.065,.62,3))
        else:pulse.extend([(.015,.124,131,67,.38,.45,4),(1.795,.138,181,103,.32,.62,3)])
        capture(out,name,2.08,pulse,31+index)

def batel(root):
    # Dois golpes secos na borda da canoa. A resposta chega atrasada e mais grave.
    out=root/'Estuario'
    out.mkdir(parents=True,exist_ok=True)
    hits=[]
    for at,hz,gain in ((.04,273,1.),(.41,286,.8),(1.44,159,.93)):
        hits.extend([(at,.033,hz*6,hz*2,.43*gain,.72,1),
                     (at+.005,.142,hz,hz*.81,.66*gain,.17,3),
                     (at+.033,.36,hz*.54,hz*.48,.29*gain,.27,2)])
    hits.extend([(1.5,.84,94,81,.145,.33,4),(1.67,.78,443,310,.074,.97,16)])
    capture(out,"Batel",2.7,hits,160)

if __name__=='__main__':
    root=Path(sys.argv[1])
    folder=root/'ColaresOST'/'Ilha'
    folder.mkdir(parents=True,exist_ok=True)
    for item in pieces:render(item,folder)
    effects(root)
    crafts(root)
    batel(root)
