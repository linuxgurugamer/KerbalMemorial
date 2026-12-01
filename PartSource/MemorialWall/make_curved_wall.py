"""Generate the outdoor-only curved model with the flat model's shared texture atlas.
Run with Python 3 and NumPy; the original part/model and textures are not modified.
"""
from pathlib import Path
import math
import struct
import json
import argparse
import numpy as np

BASE = Path(__file__).resolve().parent
PART = BASE.parent.parent / 'GameData/KerbalMemorial/Parts/MemorialWall/ThreeRows'
W, H = 2048, 1002
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--shallow", action="store_true", help="Generate the half-depth curved model")
parser.add_argument("--convex", action="store_true", help="Bend outward instead of inward")
parser.add_argument("--deep", action="store_true", help="Generate the deeper convex model")
parser.add_argument("--three-quarter", action="store_true", help="Generate three-quarter-depth convex model")
parser.add_argument("--seven-eighths", action="store_true", help="Generate seven-eighths-depth convex model")
args = parser.parse_args()
if args.seven_eighths and (not args.convex or args.shallow or args.deep or args.three_quarter):
    parser.error("--seven-eighths requires --convex and excludes other depth options")
if args.three_quarter and (not args.convex or args.shallow or args.deep):
    parser.error("--three-quarter requires --convex and excludes --shallow and --deep")
if args.deep and (not args.convex or args.shallow):
    parser.error("--deep requires --convex and cannot be combined with --shallow")
DEPTH = .4375 if args.seven_eighths else .375 if args.three_quarter else (.75 if args.deep else (.25 if args.shallow else .5))
if args.convex:
    DEPTH = -DEPTH
suffix = "ShallowCurved" if args.shallow else "Curved"
if args.convex:
    suffix = "SevenEighthsConvex" if args.seven_eighths else "ThreeQuarterConvex" if args.three_quarter else ("DeepConvex" if args.deep else ("ShallowConvex" if args.shallow else "Convex"))
model_name = "MemorialWall" + suffix
slots = [(84+c*318,340+r*178,84+c*318+290,340+r*178+150) for r in range(3) for c in range(6)]

def xy(px, py):
    return (-3+px/W*6, 1.4677734375-py/H*2.935546875)

centers = [xy((a+c)/2,0)[0] for a,b,c,d in slots[:6]]
edges = [-3] + [(a+b)/2 for a,b in zip(centers,centers[1:])] + [3]
heights = [-DEPTH*(x/3)**2 for x in edges]
slopes = [(b-a)/(r-l) for a,b,l,r in zip(heights,heights[1:],edges,edges[1:])]

def segment(x):
    return next((i for i in range(5) if x < edges[i+1]),5)

def bend(x, y, z, i):
    return (x, y, z+heights[i]+slopes[i]*(x-edges[i]))

def rotation(i):
    angle = -math.atan(slopes[i])
    return (0, math.sin(angle/2), 0, math.cos(angle/2))

verts, normals, uvs, tris = [], [], [], []

def uv(x,y):
    return (x/2048,1-y/2048)

body_uv = [uv(32,2016),uv(32,1568),uv(2016,1568),uv(2016,2016)]

def quad(points, i, tex=body_uv):
    points = [bend(*v,i) for v in points]
    a,b,c = np.array(points[:3])
    normal = np.cross(b-a,c-a)
    assert np.linalg.norm(normal)>0
    normal /= np.linalg.norm(normal)
    j = len(verts)
    verts.extend(points)
    normals.extend([tuple(normal)]*4)
    uvs.extend(tex)
    tris.extend([(j,j+1,j+2),(j,j+2,j+3)])

def box(x0,x1,y0,y1,z0,z1,i,front=None,left=True,right=True):
    quad([(x0,y0,z0),(x0,y1,z0),(x1,y1,z0),(x1,y0,z0)],i,front or body_uv)
    quad([(x1,y0,z1),(x1,y1,z1),(x0,y1,z1),(x0,y0,z1)],i)
    if left:
        quad([(x0,y0,z1),(x0,y1,z1),(x0,y1,z0),(x0,y0,z0)],i)
    if right:
        quad([(x1,y0,z0),(x1,y1,z0),(x1,y1,z1),(x1,y0,z1)],i)
    quad([(x0,y1,z0),(x0,y1,z1),(x1,y1,z1),(x1,y1,z0)],i)
    quad([(x0,y0,z1),(x0,y0,z0),(x1,y0,z0),(x1,y0,z1)],i)

colliders = []
for name,x0,x1,y0,y1,z0,z1,collider_depth in [
    ('Wall',-3,3,-1.4677734375,1.4677734375,-.18,.18,.40),
    ('Base',-3.12,3.12,-1.6677734375,-1.4677734375,-.32,.32,.64),
    ('Cap',-3.06,3.06,1.4677734375,1.6177734375,-.24,.24,.48)]:
    cuts = [x0]+edges[1:-1]+[x1]
    for i,(l,r) in enumerate(zip(cuts,cuts[1:])):
        front = None
        if name == 'Wall':
            u0 = .5+(l+3)/6*(W-1)
            u1 = .5+(r+3)/6*(W-1)
            front = [uv(u0,H-.5),uv(u0,.5),uv(u1,.5),uv(u1,H-.5)]
        box(l,r,y0,y1,z0,z1,i,front,i==0,i==5)
        # Overlap adjacent colliders slightly to cover facet seams. Preserve
        # the original collider thickness and height, following each tangent.
        length = (r-l)*math.hypot(1,slopes[i])
        center = bend((l+r)/2,(y0+y1)/2,-.02 if name=='Wall' else 0,i)
        colliders.append((f'{name}Collider_{i+1}',(length+.04,y1-y0,collider_depth),center,rotation(i)))

anchors = []
for j,(a,b,c,d) in enumerate(slots):
    i = j%6
    for l,t,r,bot in [(a,b,c,b+9),(a,d-9,c,d),(a,b+9,a+9,d-9),(c-9,b+9,c,d-9)]:
        x0,y1 = xy(l,t)
        x1,y0 = xy(r,bot)
        assert edges[i] <= x0 < x1 <= edges[i+1]
        box(x0,x1,y0,y1,-.22,-.179,i,[uv(l,bot),uv(l,t),uv(r,t),uv(r,bot)])
    x,y = xy((a+c)/2,(b+d)/2)
    anchors.append(dict(name=f'Plaque_{j//6+1:02d}_{i+1:02d}',position=bend(x,y,-.225,i),rotation=rotation(i),width=(c-a-20)/W*6,height=(d-b-20)/H*2.935546875))

class Writer:
    def __init__(self): self.data=bytearray()
    def i(self,*v): self.data.extend(struct.pack('<'+'i'*len(v),*v))
    def f(self,*v): self.data.extend(struct.pack('<'+'f'*len(v),*v))
    def b(self,*v): self.data.extend(bytes(v))
    def s(self,v):
        v=v.encode('utf-8'); n=len(v)
        while n>=128:
            self.b((n&127)|128); n>>=7
        self.b(n); self.data.extend(v)
    def transform(self,name,pos=(0,0,0),rot=(0,0,0,1)):
        self.s(name); self.f(*pos); self.f(*rot); self.f(1,1,1)
        self.i(24); self.s('Untagged'); self.i(0)
    def child(self,name,pos=(0,0,0),rot=(0,0,0,1)):
        self.i(0); self.transform(name,pos,rot)
    def end(self): self.i(1)
    def collider(self,name,size,center,rot):
        self.child(name,center,rot); self.i(28); self.b(0); self.f(*size); self.f(0,0,0); self.end()
    def mesh(self):
        self.i(7,13,len(verts),1,14)
        for v in verts: self.f(*v)
        self.i(15)
        for v in uvs: self.f(*v)
        self.i(17)
        for v in normals: self.f(*v)
        self.i(19,len(tris)*3)
        for v in tris: self.i(*v)
        self.i(22,8); self.b(1,1); self.i(1,0)
    def material(self):
        self.i(10,1); self.s('MemorialWallMaterial'); self.s('KSP/Diffuse'); self.i(2)
        self.s('_MainTex'); self.i(4,0); self.f(1,1,0,0)
        self.s('_Color'); self.i(0); self.f(1,1,1,1)
        self.i(12,1); self.s('WallClassic.png'); self.i(0)


w = Writer()
w.i(76543,5)
w.s(model_name)
w.transform(model_name)
w.child('WallMesh')
w.mesh()
w.end()
for name,size,center,rot in colliders:
    w.collider(name,size,center,rot)
for a in anchors:
    w.child(a['name'],a['position'],a['rotation'])
    w.end()
w.material()
(PART/('model' + suffix + '.mu')).write_bytes(w.data)

with (BASE/(model_name + '.obj')).open('w') as f:
    f.write('mtllib MemorialWall.mtl\no ' + model_name + '\n')
    for x,y,z in verts:
        f.write(f'v {x:.7f} {y:.7f} {-z:.7f}\n')
    for u,v in uvs:
        f.write(f'vt {u:.7f} {v:.7f}\n')
    for x,y,z in normals:
        f.write(f'vn {x:.7f} {y:.7f} {-z:.7f}\n')
    f.write('usemtl MemorialWallMaterial\n')
    for a,b,c in tris:
        f.write('f '+' '.join(f'{j+1}/{j+1}/{j+1}' for j in (a,c,b))+'\n')
(BASE/(suffix + 'PlaqueTransforms.json')).write_text(json.dumps({'coordinates':'KSP local XYZ; -Z front, +Y up; quaternion XYZW','anchors':anchors,'colliders':colliders},indent=2)+'\n')
assert len(anchors)==18 and len(colliders)==18
print('Curved model:',len(verts),'vertices,',len(tris),'triangles,',len(anchors),'anchors,',len(colliders),'colliders')
