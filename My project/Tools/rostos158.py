"""Blender 5.x, background. Author the six heads and export the triangulated, painted surfaces.
Re-export artist edits by opening the blend and passing -- --export to this script.
Unity uses metres with forward along +Z. Blender uses -Y for forward and +Z up.
"""
import bpy, bmesh, math, json, sys
from pathlib import Path
from math import sin, cos, pi, exp

root = Path(__file__).resolve().parent
names = ['Bento','Celina','Raimundo','Luzia','Antonio','Francisca']
colors = ['985e42','be825e','ac7050','cd8f69','875239','aa664e']
# Jaw width, cheek fullness, tip projection, alar breadth, brow, chin length, age
features = [(1.07, .99, 1.14, 1.15, 1.12, 1.04, 1),
            (1.00, 1.06, .88, 1.01, .83, .96, .89),
            (.92, .96, 1.15, .88, 1.07, 1.09, .34),
            (.84, .99, .83, .87, .84, .93, .07),
            (1.12, 1.02, 1, 1.18, 1.19, 1.01, .31),
            (.96, 1.06, 1.03, .92, .95, 1.02, .70)]
# Vertical sections of the skull. Units in millimetres.
# elevation, half width, front, occiput, nasal ridge, wing
rows = [(-133,28,80,12,0,0),(-120,51,95,-22,0,0),
        (-98,73,100,-54,0,0),(-84,78,101,-67,0,0),
        (-69,83,105,-78,0,0),(-57,87,104,-88,0,0),
        (-46,90,103,-95,3,0),(-39,92,103,-101,19,7),
        (-31,94,104,-106,31,11),(-23,96,105,-108,29,9),
        (-9,99,105,-110,22,3),(2,100,104,-111,20,1),
        (15,101,104,-112,16,0),(27,102,105,-113,12,0),
        (39,102,106,-115,6,0),(49,102,105,-116,2,0),
        (65,101,99,-117,0,0),(99,92,85,-109,0,0),
        (128,68,57,-85,0,0),(145,30,19,-53,0,0)]
steps = [0,4.9,9.7,14.7,20,26,32,39,48,59,73,90,109,128,149,166,180]
angles = [math.radians(a) for a in steps+[-i for i in reversed(steps[1:-1])]]
def spot(x,y,center,h,w,r):
    return exp(-((abs(x)-center)/w)**2-((y-h)/r)**2)

def form(i):
    jaw, cheek, bridge, nose, brow, chin, age=features[i]
    palette=tuple(v/255 for v in bytes.fromhex(colors[i]))
    verts, rgb, polys=[],[],[]
    for y,r,f,back,crest,ala in rows:
        for a in angles:
            z=(f+back)/2+cos(a)*(f-back)/2
            x=sin(a)*r*(1+(jaw-1)*spot(0,y,0,-94,1,43)+(cheek-1)*spot(0,y,0,-23,1,43))
            k=abs(x)
            socket=spot(x,y,42,16,23,15)
            cheekbone=spot(x,y,53,-11,29,27)
            orbital=spot(x,y,40,39,28,13)
            fold=spot(x,y,25+(-y-43)*.37,-59,6,24)
            if cos(a)>0:
                z+=crest*bridge*exp(-(k/(nose*(11 if y>-15 else 13)))**2)
                z+=ala*exp(-((k-16*nose)/7.2)**2)
                z+=cheekbone*7.5-orbital*.4+orbital*brow*7-7.9*socket
                z+=2.6*spot(x,y,17,-67,23,16)-age*fold*2.7
                z+=1.4*sin(a*3+i)*spot(x,y,51,-46,27,35)
                warm=cheekbone*.14+.09*spot(x,y,0,-30,21,12)
                shade=1-.18*socket-.06*orbital-.12*fold*age-.09*spot(x,y,39,0,21,5)*age
                shade-=.17*spot(x,y,13,-42,13,4)+.08*spot(x,y,2,-81,18,5)
                shade+=.064*spot(x,y,0,63,71,22)+.07*spot(x,y,0,-27,10,17)
            else:
                shade,warm=.83,0
            height=y*(1+(chin-1)*max(0,(-y-70)/63))
            verts.append((x*.001,-z*.001,height*.001))
            rgb.append((min(1,palette[0]*(shade+warm*.45)),palette[1]*(shade-warm*.49),palette[2]*(shade-warm*.46),1))
    n=len(angles)
    for j in range(len(rows)-1):
        for k in range(n):
            a=j*n+k
            b=j*n+(k+1)%n
            polys.append((a,b,b+n,a+n))
    polys.append(tuple(reversed(range(n))))
    polys.append(tuple(range(len(verts)-n,len(verts))))
    mesh=bpy.data.meshes.new(names[i])
    mesh.from_pydata(verts,[],polys)
    mesh.update()
    obj=bpy.data.objects.new(names[i],mesh)
    bpy.context.collection.objects.link(obj)
    obj.location.x=(i-2.5)*.31
    paint=mesh.color_attributes.new(name="Pele",type='BYTE_COLOR',domain='POINT')
    for idx,value in enumerate(rgb):paint.data[idx].color_srgb=value
    mat=bpy.data.materials.new('Pele '+names[i])
    mat.use_nodes=True
    tree=mat.node_tree
    node=tree.nodes.new('ShaderNodeVertexColor')
    node.layer_name='Pele'
    tree.links.new(node.outputs['Color'],tree.nodes.get('Principled BSDF').inputs['Base Color'])
    mesh.materials.append(mat)

def read(obj):
    mesh=obj.data
    bm=bmesh.new()
    bm.from_mesh(mesh)
    assert all(e.is_manifold for e in bm.edges),obj.name
    assert bm.calc_volume(signed=True)>0
    bm.free()
    mesh.calc_loop_triangles()
    def xyz(v):
        return dict(x=round(v.x,7),y=round(v.z,7),z=round(-v.y,7))
    points=[xyz(v.co) for v in mesh.vertices]
    colors=[dict(zip('rgba',[round(s,5) for s in p.color_srgb])) for p in mesh.color_attributes['Pele'].data]
    return dict(v=points,c=colors,n=[xyz(v.normal) for v in mesh.vertices],
                tri=[i for t in mesh.loop_triangles for i in t.vertices])

if '--export' not in sys.argv:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    for i in range(6):form(i)
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(root/'Rostos158.blend'),compress=True)
heads=[read(bpy.data.objects[name]) for name in names]
(root/'Rostos158.json').write_text(json.dumps(dict(heads=heads),separators=(',',':')),encoding='utf8')
print("RC158",[(n,len(d['v']),len(d['tri'])//3) for n,d in zip(names,heads)])
