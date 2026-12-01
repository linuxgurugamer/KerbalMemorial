from pathlib import Path
import math, struct, json, shutil, zipfile
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

BASE=Path(__file__).resolve().parent
REF=BASE/'Reference' if (BASE/'Reference').exists() else BASE/'KerbalMemorial/Artwork'
OUT=BASE/'Package'
PART=OUT/'GameData/KerbalMemorial/Parts/MemorialWall/ThreeRows'
SRC=OUT/'Source'
PRE=OUT/'Previews'
for p in (PART,SRC,PRE): p.mkdir(parents=True,exist_ok=True)
W,H=2048,1002
slots=[(84+c*318,340+r*178,84+c*318+290,340+r*178+150) for r in range(3) for c in range(6)]

def noise_texture(size, color, seed, strength):
    w,h=size; rng=np.random.default_rng(seed)
    n=np.zeros((h,w),dtype=np.float32)
    for scale,weight in ((7,.4),(26,.25),(100,.18),(400,.09),(1024,.08)):
        a=rng.integers(0,256,(max(2,int(scale*h/w)),scale),dtype=np.uint8)
        n+= (np.asarray(Image.fromarray(a).resize(size,Image.Resampling.BICUBIC),dtype=np.float32)-127.5)*weight
    n+=rng.normal(0,2,(h,w))
    return Image.fromarray(np.uint8(np.clip(np.array(color)[None,None,:]+n[:,:,None]*strength,0,255)))

def texture(theme):
    classic=theme=='Classic'
    body=(65,56,53) if classic else (80,83,88)
    face=noise_texture((W,H),body,23 if classic else 82,0.65 if classic else .16)
    d=ImageDraw.Draw(face)
    if classic:
        d.rectangle((22,22,W-23,H-23),outline=(37,29,24),width=13)
        d.rectangle((40,40,W-41,H-41),outline=(143,108,68),width=4)
        header=Image.open(REF/'WallHeader.png').convert('RGB').resize((1000,307),Image.Resampling.LANCZOS)
        face.paste(header,((W-1000)//2,26))
        d.line((84,324,W-84,324),fill=(155,116,68),width=3)
    else:
        header=Image.open(REF/'AltWallHeader.png').convert('RGB').resize((W,304),Image.Resampling.LANCZOS)
        face.paste(header,(0,0))
        d.rectangle((14,304,48,H-15),fill=(107,111,115),outline=(35,39,43),width=4)
        d.rectangle((W-49,304,W-15,H-15),fill=(107,111,115),outline=(35,39,43),width=4)
        for x in (31,W-31):
            for y in range(350,H-30,190):
                d.ellipse((x-8,y-8,x+8,y+8),fill=(44,46,49),outline=(166,169,174),width=2)
        d.line((66,324,W-66,324),fill=(127,131,137),width=4)
    for i,(x0,y0,x1,y1) in enumerate(slots):
        # Deliberately empty mounting well, not a finished memorial plaque.
        outer=(134,102,65) if classic else (122,128,134)
        light=(184,145,91) if classic else (169,176,182)
        dark=(35,26,22) if classic else (29,34,39)
        d.rectangle((x0,y0,x1,y1),fill=outer)
        d.line((x0,y1,x0,y0,x1,y0),fill=light,width=3)
        d.line((x1,y0,x1,y1,x0,y1),fill=dark,width=3)
        well=noise_texture((x1-x0-20,y1-y0-20),(40,34,32) if classic else (45,49,54),100+i, .20 if classic else .09)
        face.paste(well,(x0+10,y0+10))
        d.rectangle((x0+8,y0+8,x1-8,y1-8),outline=dark,width=2)
        # Tiny threaded holes indicate mounting points, but no names, dates, or portraits.
        for x in (x0+22,x1-22):
            for y in (y0+22,y1-22):
                d.ellipse((x-4,y-4,x+4,y+4),fill=(22,22,23),outline=outer,width=1)
    d.line((84,900,W-84,900),fill=(143,108,68) if classic else (126,130,135),width=3)
    if not classic:
        for x in (65,W-225):
            d.rectangle((x,929,x+160,971),fill=(34,37,40),outline=(110,115,120),width=2)
            for k in range(4):
                a=x+8+k*36; d.polygon([(a,966),(a+18,966),(a+36,934),(a+18,934)],fill=(192,153,55))
    atlas=noise_texture((2048,2048),body,63 if classic else 94,.8)
    atlas.paste(face,(0,0))
    # Separate body UV island for cap, plinth, sides and plain rear.
    rear=noise_texture((2048,512),body,39 if classic else 57,.55 if classic else .18)
    atlas.paste(rear,(0,1536))
    atlas.save(PART/f'Wall{theme}.png',optimize=True)
    face.save(PRE/f'{theme}_Front.png',optimize=True)
    return face

for t in ('Classic','Alternate'): texture(t)

# Coordinates in Unity's part-local system: Y up, -Z is the front.
verts=[]; normals=[]; uvs=[]; tris=[]

def uv(x,y): return (x/2048,1-y/2048)
body_uv=[uv(32,2016),uv(32,1568),uv(2016,1568),uv(2016,2016)]

def quad(points, normal, tex=body_uv):
    i=len(verts)
    verts.extend(points); normals.extend([normal]*4); uvs.extend(tex)
    tris.extend([(i,i+1,i+2),(i,i+2,i+3)])
    a,b,c=np.array(points[:3]); assert np.dot(np.cross(b-a,c-a),normal)>0

def box(x0,x1,y0,y1,z0,z1,front=None):
    quad([(x0,y0,z0),(x0,y1,z0),(x1,y1,z0),(x1,y0,z0)],(0,0,-1),front or body_uv)
    quad([(x1,y0,z1),(x1,y1,z1),(x0,y1,z1),(x0,y0,z1)],(0,0,1))
    quad([(x0,y0,z1),(x0,y1,z1),(x0,y1,z0),(x0,y0,z0)],(-1,0,0))
    quad([(x1,y0,z0),(x1,y1,z0),(x1,y1,z1),(x1,y0,z1)],(1,0,0))
    quad([(x0,y1,z0),(x0,y1,z1),(x1,y1,z1),(x1,y1,z0)],(0,1,0))
    quad([(x0,y0,z1),(x0,y0,z0),(x1,y0,z0),(x1,y0,z1)],(0,-1,0))

box(-3,3,-1.4677734375,1.4677734375,-.18,.18,[uv(.5,H-.5),uv(.5,.5),uv(W-.5,.5),uv(W-.5,H-.5)])
box(-3.12,3.12,-1.6677734375,-1.4677734375,-.32,.32)
box(-3.06,3.06,1.4677734375,1.6177734375,-.24,.24)

def xy(px,py): return (-3+px/W*6,1.4677734375-py/H*2.935546875)
anchors=[]
for i,(a,b,c,d) in enumerate(slots):
    # Low raised rectangular mounting frame; UVs correspond to the front artwork.
    for l,t,r,bot in [(a,b,c,b+9),(a,d-9,c,d),(a,b+9,a+9,d-9),(c-9,b+9,c,d-9)]:
        x0,y1=xy(l,t); x1,y0=xy(r,bot)
        box(x0,x1,y0,y1,-.22,-.179,[uv(l,bot),uv(l,t),uv(r,t),uv(r,bot)])
    x,y=xy((a+c)/2,(b+d)/2)
    anchors.append(dict(name=f'Plaque_{i//6+1:02d}_{i%6+1:02d}',position=[x,y,-.225],width= (c-a-20)/W*6,height=(d-b-20)/H*2.935546875))

# Compact native KSP .mu v5 writer, based on the documented binary layout.
# All coordinates are written directly in Unity's coordinate system.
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
    def transform(self,name,pos=(0,0,0)):
        self.s(name); self.f(*pos); self.f(0,0,0,1); self.f(1,1,1)
        self.i(24); self.s('Untagged'); self.i(0)
    def child(self,name,pos=(0,0,0)):
        self.i(0); self.transform(name,pos)
    def end(self): self.i(1)
    def collider(self,name,size,center):
        self.child(name); self.i(28); self.b(0); self.f(*size); self.f(*center); self.end()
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

w=Writer(); w.i(76543,5); w.s('MemorialWall'); w.transform('MemorialWall')
w.child('WallMesh'); w.mesh(); w.end()
w.collider('WallCollider',(6,2.935546875,.40),(0,0,-.02))
w.collider('BaseCollider',(6.24,.20,.64),(0,-1.5677734375,0))
w.collider('CapCollider',(6.12,.15,.48),(0,1.5427734375,0))
for a in anchors: w.child(a['name'],a['position']); w.end()
w.material(); (PART/'model.mu').write_bytes(w.data)

# Editable Wavefront geometry, front +Z in right-handed coordinates.
with (SRC/'MemorialWall.obj').open('w') as f:
    f.write('mtllib MemorialWall.mtl\no MemorialWall\n')
    for x,y,z in verts: f.write(f'v {x:.7f} {y:.7f} {-z:.7f}\n')
    for u,v in uvs: f.write(f'vt {u:.7f} {v:.7f}\n')
    for x,y,z in normals: f.write(f'vn {x:.7f} {y:.7f} {-z:.7f}\n')
    f.write('usemtl MemorialWallMaterial\n')
    for a,b,c in tris: f.write('f '+' '.join(f'{j+1}/{j+1}/{j+1}' for j in (a,c,b))+'\n')
(SRC/'MemorialWall.mtl').write_text('newmtl MemorialWallMaterial\nKd 1 1 1\nKa 0.2 0.2 0.2\nmap_Kd ../GameData/KerbalMemorial/Parts/MemorialWall/ThreeRows/WallClassic.png\n')
(SRC/'PlaqueTransforms.json').write_text(json.dumps({'coordinates':'KSP local XYZ; -Z front, +Y up','anchors':anchors},indent=2)+'\n')

cfg='''PART
{
    name = KerbalMemorialWall36
    module = Part
    author = KerbalMemorial
    MODEL
    {
        model = KerbalMemorial/Parts/MemorialWall/ThreeRows/model
    }
    rescaleFactor = 1
    node_stack_bottom = 0, -1.6677734375, 0, 0, -1, 0, 2
    node_attach = 0, 0, 0.18, 0, 0, 1, 2
    TechRequired = advConstruction
    entryCost = 1200
    cost = 500
    category = Structural
    subcategory = 0
    title = Kerbal Memorial Wall
    manufacturer = Kerbal Memorial
    description = A memorial wall displaying up to 18 confirmed Kerbal fatalities per page. Choose Classic stone or Alternate industrial metal, and use the part action window to change pages.
    attachRules = 1,1,1,1,0
    mass = 1.5
    dragModelType = default
    maximum_drag = 0.2
    minimum_drag = 0.2
    angularDrag = 2
    crashTolerance = 20
    breakingForce = 200
    breakingTorque = 200
    maxTemp = 1200
    bulkheadProfiles = size2, srf
    tags = memorial kerbal wall plaque monument structural
    MODULE
    {
        name = ModulePartVariants
        baseVariant = Classic
        VARIANT
        {
            name = Classic
            displayName = Classic
            primaryColor = #51443E
            secondaryColor = #B38B54
            TEXTURE
            {
                mainTextureURL = KerbalMemorial/Parts/MemorialWall/ThreeRows/WallClassic
            }
        }
        VARIANT
        {
            name = Alternate
            displayName = Alternate
            primaryColor = #575D65
            secondaryColor = #AEB5BB
            TEXTURE
            {
                mainTextureURL = KerbalMemorial/Parts/MemorialWall/ThreeRows/WallAlternate
            }
        }
    }
    MODULE
    {
        name = ModuleMemorialWall
    }
}
'''
(PART/'part.cfg').write_text(cfg)
print('slots',len(anchors),'vertices',len(verts),'triangles',len(tris),'model bytes',len(w.data))
