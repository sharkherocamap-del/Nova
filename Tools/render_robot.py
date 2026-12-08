"""Offline asset generator: orthographic ray tracing of original 3D ellipsoid geometry.
Requires numpy and Pillow only to regenerate artwork; NOVA itself has no Python dependency.
"""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
N=384
x=np.linspace(-1.25,1.25,N); y=np.linspace(-1.25,1.25,N)
X,Y=np.meshgrid(x,y); O=np.stack([X,Y,np.full_like(X,4.)],axis=-1); D=np.array([0.,0.,-1.])
# coordinates: x right, y down, z forward. Materials: diffuse, specular, roughness.
objects=[]
def ell(c,r,col,spec=.38,shine=28):objects.append((np.array(c),np.array(r),np.array(col)/255.,spec,shine))
# ear pods, side seam, polished pearl ceramic shell, dark glass face and inset rims
for side in [-1,1]:
 ell((side*.83,.035,-.04),(.18,.31,.29),(103,139,168),.45,35)
 ell((side*.89,.035,.02),(.12,.24,.24),(210,229,242),.52,45)
 ell((side*.94,.035,.13),(.045,.135,.10),(78,206,234),.3,22)
ell((0,-.81,-.04),(.048,.20,.065),(114,151,180),.5,40)
ell((0,-1.00,-.02),(.105,.105,.105),(80,220,242),.45,30)
ell((0,-.02,0),(.87,.72,.60),(226,237,247),.68,45)
ell((0,.025,.46),(.72,.505,.205),(103,137,164),.52,45)
ell((0,.035,.54),(.679,.465,.205),(15,33,56),.70,58)
# small center status indicator on bottom chin, tiny metallic rim
ell((0,.584,.36),(.10,.028,.035),(98,133,159),.4,28)
ell((0,.584,.389),(.064,.012,.012),(100,221,235),.25,25)
def hit(origin,direction,c,r):
 q=(origin-c)/r; v=direction/r; a=np.sum(v*v,axis=-1); b=np.sum(q*v,axis=-1); cc=np.sum(q*q,axis=-1)-1; discr=b*b-a*cc
 t=(-b-np.sqrt(np.maximum(discr,0)))/a
 return np.where((discr>=0)&(t>1e-5),t,np.inf)
best=np.full((N,N),np.inf); ids=np.full((N,N),-1)
for i,(c,r,*_) in enumerate(objects):
 t=hit(O,D,c,r); sel=t<best; best[sel]=t[sel]; ids[sel]=i
out=np.zeros((N,N,4),np.uint8)
light=np.array([-.48,-.62,.82]);light/=np.linalg.norm(light)
fill=np.array([.85,.12,.43]);fill/=np.linalg.norm(fill)
for i,(c,r,col,spec,shine) in enumerate(objects):
 m=ids==i; p=O[m]+best[m,None]*D; n=(p-c)/(r*r); n/=np.linalg.norm(n,axis=1)[:,None]
 diffuse=np.maximum(n@light,0); bounce=np.maximum(n@fill,0); shadow=np.zeros(len(p),bool)
 for j,(c2,r2,*_) in enumerate(objects):
  if j!=i:shadow|=np.isfinite(hit(p+n*.002,light,c2,r2))
 diffuse*=np.where(shadow,.22,1.)
 h=light+np.array([0,0,1]);h/=np.linalg.norm(h); refl=np.maximum(n@h,0)**shine*spec*np.where(shadow,.25,1.)
 rim=(1-n[:,2].clip(0,1))**2
 rgb=col[None,:]*(.38+.64*diffuse[:,None]+.15*bounce[:,None])+refl[:,None]*np.array([1,.97,.92])+.08*rim[:,None]*np.array([.45,.72,1.])
 out[m,:3]=(np.clip(rgb,0,1)*255).astype('uint8');out[m,3]=255
# subtle ground shadow underneath floating model
base=Image.new('RGBA',(N,N)); shadow=Image.new('RGBA',(N,N)); ImageDraw.Draw(shadow).ellipse((N*.27,N*.855,N*.73,N*.91),fill=(24,45,68,85));base.alpha_composite(shadow.filter(ImageFilter.GaussianBlur(7)));base.alpha_composite(Image.fromarray(out,'RGBA'))
base=base.resize((256,256),Image.Resampling.LANCZOS)
path=Path(__file__).resolve().parents[1]/'Assets'/'robot-shell.png';base.save(path,optimize=True)
