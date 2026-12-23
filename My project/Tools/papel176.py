"""Original UI artwork for COLARES. Run from My project with Pillow and NumPy.
No source images, fonts or screenshots are required. No text on the map, so
localized names and the live player marker use the same projection as the art.
"""
from pathlib import Path
import sys, random, math
from math import cos, sin, pi
sys.path.insert(0, "QA/Recovery/Living176/art-tools")
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
root=Path("Assets/Resources/Colares/Folio176")
root.mkdir(exist_ok=True)
rng=np.random.default_rng(1977)
rnd=random.Random(1977)
R=rnd.randint
def noise(w,h,band):
    a=rng.standard_normal((max(2,h//band),max(2,w//band)),dtype=np.float32)
    return np.asarray(Image.fromarray(a).resize((w,h),Image.Resampling.BICUBIC))
def save(im,name):
    im.save(root/(name+".png"),compress_level=8)
def surface(w,h,colour,factor=1):
    grain=noise(w,h,1)*6+noise(w,h,3)*4+noise(w,h,12)*3+noise(w,h,67)*5
    return Image.fromarray(np.clip(np.float32(colour)+grain[:,:,None]*factor,0,255).astype('uint8'))

# Letterpress capitals. Didone contrast, individual counters and bracket feet.
def title():
    im=Image.new("L",(2060,960))
    d=ImageDraw.Draw(im)
    def box(x,y,w,h): d.rectangle((x,y,x+w,y+h),fill=255)
    def oval(x,y,w,h,ink=255): d.ellipse((x,y,x+w,y+h),ink)
    def poly(*coords):d.polygon(coords,255)
    def upright(x,h=704):
        box(x,16,78,h-31)
        for y in [9,h-22]:box(x-32,y,142,13)
    def loop(x):
        for y in range(4,713):
            t=abs(y-358)
            outer=round(130*max(0,1-(t/354)**3.2)**.39)
            inner=round(50*max(0,1-(t/340)**3.0)**.4)
            d.line((x+130-outer,y,x+130+outer,y),255)
            if inner:d.line((x+130-inner,y,x+130+inner,y),0)
    loop(4)
    d.rectangle((142,220,280,493),fill=0)
    poly((183,217),(258,217),(249,240),(198,240))
    poly((184,495),(260,495),(251,475),(200,475))
    loop(310)
    upright(660);box(691,682,154,13)
    poly((736,684),(782,656),(829,469),(844,469),(844,687))
    poly((879,687),(977,7),(1012,7),(1121,691),(1036,691),(961,208),(894,687))
    box(924,455,119,14);box(853,682,80,13);box(1008,682,140,13)
    upright(1193);oval(1216,9,226,321);oval(1244,23,118,293,0)
    box(1193,28,78,321)
    poly((1267,312),(1372,326),(1418,380),(1430,634),(1458,677),(1445,701),(1393,692),(1358,655),(1344,393),(1334,353),(1260,329))
    upright(1523);box(1550,9,161,14);box(1550,682,161,13)
    for y,j in ((19,1),(688,-1)):
        poly((1590,y),(1711,y),(1711,y+j*177),(1699,y+j*177),(1663,y+j*40))
    box(1590,338,81,14)
    poly((1638,345),(1669,234),(1677,234),(1677,457),(1669,457))
    # Tapered S, a continuous curve through two bowls.
    def cubic(p):
        return [tuple(sum(k*v for k,v in zip([(1-t)**3,3*t*(1-t)**2,3*t*t*(1-t),t**3],q)) for q in zip(*p)) for t in np.linspace(0,1,50)]
    curves=[[(2000,196),(2000,-102),(1660,-40),(1875,307)],
            [(1875,307),(2210,847),(1748,778),(1774,477)],
            [(1774,477),(1773,816),(2032,745),(1812,390)],
            [(1812,390),(1548,-79),(2014,-97),(2014,196)]]
    d.polygon(sum([cubic(p) for p in curves],[]),255)
    poly((1767,478),(1784,478),(1836,652),(1767,691))
    poly((2016,196),(1997,196),(1944,50),(2016,12))
    for a,b in ((175,600),(1460,1885)):box(a,834,b-a,6)
    box(766,755,33,177);box(744,929,77,7)
    poly((738,780),(796,751),(796,783))
    oval(890,752,110,119);oval(921,759,45,104,0)
    poly((969,815),(1000,808),(999,873),(988,910),(967,932),(937,938),(908,923),(922,912),(938,931),(961,914))
    for x in (1080,1266):
        poly((x,754),(x+113,754),(x+113,764),(x+53,937),(x+20,937),(x+101,787),(x+10,787),(x,820))
    for _ in range(12500):
        x,y=R(0,2060),R(0,960)
        if x<2060 and y<960 and im.getpixel((x,y)):
            size=rnd.choices([1,2,4,7],[35,20,6,1])[0]
            oval(x,y,size,size,R(0,179))
    texture=surface(*im.size,(230,207,165),1.66)
    texture.putalpha(im)
    save(texture,"Letreiro")

def binding():
    w,h=1696,1072
    cover=surface(w,h,(73,42,25),1.34)
    d=ImageDraw.Draw(cover)
    for x,color in [(5,'#150e09'),(10,'#65462a'),(14,'#26160f'),(31,'#2a180e'),(34,'#785334')]:
        d.rounded_rectangle((x,x,w-x-1,h-x-1),radius=68-x,outline=color,width=3)
    for i in range(64,w-64,19):
        for y in (23,h-24):
            d.line((i,y+1,i+12,y+1),'#130e08',5);d.line((i,y,i+11,y-1),'#ac7d49',2)
    for i in range(65,h-65,19):
        for x in (24,w-25):
            d.line((x+1,i,x+1,i+12),'#130e08',5);d.line((x,i,x-1,i+11),'#a17247',2)
    a=Image.new("L",(w,h));ImageDraw.Draw(a).rounded_rectangle((0,0,w-1,h-1),68,fill=255)
    cover.putalpha(a);save(cover,"Couro")
    w,h=830,1000
    paper=surface(w,h,(216,192,150))
    y,x=np.mgrid[0:h,0:w]
    dx=np.minimum(x,w-x);dy=np.minimum(y,h-y)
    dist=np.minimum(dx,dy)+noise(w,h,6)*1.3+noise(w,h,34)*1.6
    light=(np.exp(-dist/11)*.24+np.exp(-dist/66)*.11+np.exp(-x/22)*.28)
    c=Image.fromarray(np.uint8(np.clip(np.asarray(paper)*(1-light[:,:,None]),0,255)))
    d=ImageDraw.Draw(c,'RGBA')
    for i in range(950):
        x,y=R(7,w-9),R(9,h-9);s=R(1,4)
        d.ellipse((x,y,x+s,y+s),(71,34,12,R(12,64)))
    for i in range(85):
        x,y=R(0,4),R(0,4)
        d.arc((w-129+x,h-161+y,w+88+x,h+54+y),114,320,(91,39,12,4),R(1,9))
    d.polygon([(w-68,h-9),(w-8,h-83),(w-8,h-9)],fill=(100,62,24,95))
    d.polygon([(w-68,h-10),(w-10,h-84),(w-64,h-66)],fill=(239,216,174,220))
    c.putalpha(Image.fromarray(np.uint8((dist>4)*255)));save(c,"Papel")
    w,h=128,270
    c=Image.new("RGBA",(w,h));d=ImageDraw.Draw(c)
    arc=lambda x,y,r,a,b:[(x+r*cos(t),y+r*sin(t)) for t in np.linspace(a,b,72)]
    shape=[(27,192),(27,46)]+arc(62,46,35,pi,2*pi)+[(97,215)]+arc(69,215,28,0,pi)+[(41,78)]+arc(61,78,20,pi,2*pi)+[(81,184)]
    for dx,dy,color,n in [(5,5,'#301906ab',13),(0,0,'#392c22',11),(0,0,'#ad9162',7),(-2,0,'#f3dab5',3)]:
        d.line([(x+dx,y+dy)for x,y in shape],color,n)
    save(c.rotate(-9,expand=True,resample=Image.Resampling.BICUBIC),"Clipe")

def map_art(homes):
    # The grid matches Chart176.Project. The forest road and north fork use scene X,Z in metres.
    w,h=1600,920
    img=surface(w,h,(167,149,98),1.12)
    d=ImageDraw.Draw(img,'RGBA')
    def point(x,z):return int(539+x*(4.5 if x<0 else 3.8)),int(664-z*2.15)
    edge=[(int(258+28*sin(y*.013)+16*sin(y*.038)+7*cos(y*.086)+R(-3,3)),y) for y in range(0,h+4,4)]
    d.polygon([(0,0)]+edge+[(0,h)],'#677c75')
    for n in range(3200):
        x,y=R(0,287),R(0,h)
        if x>edge[y//4][0]-18:continue
        d.line((x,y,x+R(3,14),y-R(0,4)),(236,213,166,R(22,120)),R(1,2))
    for x,col,width in [(0,"#564932",6),(-5,"#c8ac77",4),(9,"#caaf7d",11),(-13,"#454d3c",1)]:
        d.line([(a+x,b)for a,b in edge],col,width)
    def tree(x,y,r):
        d.ellipse((x-r,y-r//4,x+r,y+r//3),(41,34,21,83))
        d.line((x+2,y,x,y-r*1.4),'#39291b',max(2,r//7))
        d.line((x,y,x-2,y-r*1.4),'#95773c',1)
        for t in [0,1,-1]:
            u,v=x+r*t*.61,y-r*1.23+abs(t)*r*.45
            rad=r*R(56,97)*.01
            p=[(u+cos(a)*rad*rnd.uniform(.7,1.03),v+sin(a)*rad*rnd.uniform(.8,1.12)) for a in np.arange(0,6.29,.24)]
            d.polygon(p,rnd.choice(['#626233','#434928','#50542c','#343a21']),'#33341e',2)
            d.polygon([(i-1,j-3)for i,j in p[11:]]+[(u+rad*.4,v),(u,v-3),(u-rad*.5,v+2)],rnd.choice(['#88833b','#777435','#66662e']))
            for j in range(10):
                a,b=u+R(-r//3,r//3),v+R(-r//3,r//3)
                d.line((a,b,a+3,b-4),(219,189,102,96),2)
    def palm(x,y,r):
        d.line((x,y,x-2,y-r,x+4,y-r*2),'#332714',5)
        for k in range(10):
            a=k*pi/5
            p=[(x+4+r*1.55*cos(a)*i/10,y-2*r+r*(sin(a)*i/12+(.5-i/10)**2*2-.5)) for i in range(11)]
            d.line(p,'#333419',5)
            for u,v in p:d.line((u,v,u-3,v+r*.29),'#434623',2)
            d.line(p,'#9e893f',2)
    for x,y in sorted([(R(252,w),R(0,h+40))for i in range(3350)],key=lambda t:t[1]):
        if x<edge[min(h,y)//4][0]+20 or (abs(x-552)<180 and R(0,10)<8) or abs(y-657)<32 or (x>1240 and y>690):continue
        if (x<414 and y<121):continue
        if R(0,19)==0:palm(x,y,R(12,25))
        else:tree(x,y,R(10,24))
    routes=[[(0,-77),(0,0),(0,90),(0,114),(0,159),(-6,171),(-6,189),(0,200),(0,211),(2,219),(-1,228),(1,237),(-1,244),(1,252),(-1,262),(0,275)],
      [(0,159),(6,171),(6,189),(0,200)],[(0,-32),(-62,-32)],[(0,0),(118,0),(144,0),(195,8),(238,35)],
      [(0,211),(7,209),(14,212),(22,212),(22,220)],[(1,237),(-15,236),(-26,235),(-26,244)],[(1,252),(13,254),(24,257),(24,265)],
      [(0,102),(-17,103),(-36,101),(-37,112)],[(0,130),(36,134),(36,145)],[(0,165),(-31,165),(-36,178)]]
    for p in routes:
        path=[point(a,b)for a,b in p]
        for color,line in [('#625133',18),('#d5ae72',14),('#e1c08b',5)]:d.line(path,color,line,joint="curve")
        for a,b in zip(path,path[1:]):
            for t in np.arange(.02,.97,11/max(1,math.dist(a,b))):
                x,y=(a[i]+(b[i]-a[i])*t for i in range(2))
                d.ellipse((x-1,y-1,x+2,y+2),'#694220')
    def building(x,y,s,tower=False):
        def p(a,b):return x+int(s*a),y+int(s*b)
        def poly(coords,color):d.polygon([p(a,b)for a,b in coords],color,'#382617',2)
        d.ellipse((*p(-23,-9),*p(23,6)),(43,36,17,110))
        poly([(-17,-16),(5,-13),(5,2),(-17,0)],'#a57546')
        poly([(5,-14),(13,-23),(21,-15),(21,-3),(5,2)],'#e0be86')
        poly([(-21,-15),(-12,-28),(14,-25),(6,-12)],rnd.choice(['#8e4828','#8e6843','#7b5b40']))
        for a in range(0,25,4):d.line([p(-20+a,-15+a*.11),p(a-12,-27+a*.1)],'#50321c',1)
        d.line([p(6,-12),p(14,-25),p(24,-15)],'#3a2516',2)
        d.polygon([p(11,1),p(11,-10),p(16,-11),p(16,0)],'#402615')
        d.line([p(-10,-12),p(-10,-6)],'#372412',4)
        if tower:
            poly([(-8,-3),(-8,-39),(5,-39),(5,-2)],'#dac398')
            poly([(-11,-37),(-2,-53),(8,-37)],'#75361e')
            d.line([p(-2,-31),p(-2,-25)],'#231711',4)
            for ends in [[(-2,-62),(-2,-51)],[(-6,-58),(2,-58)]]:d.line([p(*v)for v in ends],'#291b11',2)
    for x,z in homes:building(*point(x,z),.82)
    for z in (112,122,132,144):
        for x in (-17,17):building(*point(x,z),.83)
    for x,z in [(22,220),(-26,244),(24,265),(-37,112),(36,145),(-36,178),(238,35),(9,-46)]:building(*point(x,z),1.24)
    building(*point(0,183),1.42,True)
    for x in range(203,312,7):
        d.rectangle((x,721,x+6,739),'#95734c','#3f301d')
        if x%3==0:d.line((x,735,x,746),'#443421',4)
    for x,y in [(345,678),(434,640),(364,693),(645,540),(426,824),(723,179),(847,623)]:palm(x,y,26)
    for x in (398,799,1201):
        d.line((x,0,x,h),(57,30,12,85),4);d.line((x+4,0,x+4,h),(237,207,160,110),2)
    d.line((0,461,w,461),(60,35,12,79),4);d.line((0,465,w,465),(248,213,157,83),2)
    d.rectangle((15,15,w-16,h-16),outline='#533a1f',width=3)
    arr=np.asarray(img).astype(np.float32)
    arr+=(noise(w,h,1)*8+noise(w,h,8)*5+noise(w,h,72)*6)[:,:,None]
    save(Image.fromarray(np.clip(arr,0,255).astype('uint8')),"Cartografia")

if __name__=="__main__":
    title()
    binding()
    # Village homes and its original gap at Casa 4. Positions measured in Play Mode.
    map_art([(-13,-65),(13,-65),(-13,-47),(13.04,-47.65),(13.4,-28.65),(-13,-11),(13.95,-10.97),(-13,7),(14.09,6.6),(-13.23,24.37),(13.66,25.68),(-13.8,43.32),(13.13,42.17)])
