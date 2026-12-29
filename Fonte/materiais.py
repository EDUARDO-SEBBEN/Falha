import bpy, numpy as np
from pathlib import Path
P=Path(__file__).resolve().parent.parent/'dados'
rng=np.random.default_rng(331)
def dims(w,h):
 global X,Y,W,H
 W=w;H=h
 Y,X=np.mgrid[0:h,0:w].astype(np.float32);X/=w;Y/=h
def noise(w,h=None):
 if not h:h=w
 a=rng.normal(size=(h,w)).astype('f')
 x=X*w;y=Y*h;i=x.astype(int);j=y.astype(int)
 u=x-i;v=y-j;u*=u*(3-2*u);v*=v*(3-2*v)
 return ((a[j,i]*(1-u)+a[j,(i+1)%w]*u)*(1-v)+(a[(j+1)%h,i]*(1-u)+a[(j+1)%h,(i+1)%w]*u)*v).astype('f')
def save(n,rgb):
 a=np.clip(rgb,0,255).astype('uint8');a.tofile(P/(n+'.rgb'))
 im=bpy.data.images.new(n,width=W,height=H,alpha=False)
 buf=np.ones((H,W,4),np.float32);buf[:,:,:3]=(a/255.)**2.2
 im.pixels.foreach_set(buf.flatten());im.filepath_raw=str(P/(n+'.png'));im.file_format='PNG';im.save()
def scale(c,v):return np.array(c,dtype='f')*v[:,:,None]
def mix(a,b,v):return a+(b-a)*np.clip(v,0,1)[:,:,None]
dims(512,1024)
broad=4*noise(4,7)+3*noise(17,22)+4*noise(62,94)
grain=5*noise(145,231)+rng.normal(0,5,X.shape)
stain=noise(32,3)
base=np.array([84,135,149])+scale([1,.98,.94],broad+grain)
base=mix(base,np.array([129,161,164]),noise(7,12)*.17+.14)
base=mix(base,np.array([71,80,74]),(1-Y)**9*(.69+stain*.16)+(Y**14)*np.clip(stain*.22,0,.5))
base-=scale([1,.88,.76],np.clip(noise(120,165)-1.8,0,2)*22)
rough=noise(40,80)*.006+noise(142,300)*.003+noise(10,20)*.009
joint=Y*23+rough;row=np.floor(joint);col=X*5+.5*(row%2)+rough*.4
gap=np.minimum(np.minimum(joint%1,1-joint%1)*.44,np.minimum(col%1,1-col%1))
tone=np.sin(np.floor(col)*765.12+row*91.418)
brick=np.array([160,86,55])+scale([1,.78,.63],tone*16+grain*1.8+broad*.9)
brick=mix(np.array([120,113,98])+scale([1,1,1],grain),brick,(gap-.013)*105)
brick+=scale([1,.95,.9],np.where(gap<.04,np.sign((joint%1)-.5)*12,0))
heights=[];normals=[]
for k in range(4):
 patch=(.26-((X-[.45,.49,.62,.36][k])*.98)**2*2.7-((Y-[.3,.24,.49,.16][k])*1.84)**2*1.6)+noise(8,14)*.078+noise(32,64)*.033+noise(92,184)*.016+noise(220,440)*.01
 patch=np.minimum(patch,np.minimum(X,1-X)-.059)
 if k==0:patch[:]=-.2
 reveal=np.clip(patch*105,0,1)
 albedo=mix(base,np.array([190,177,152])+scale([1,1,1],grain*2),(patch+.026)*90)
 albedo=mix(albedo,brick,reveal)
 albedo*=1-.25*np.exp(-np.abs(patch[:,:,None])*52)
 height=-reveal*(.016+.004*(gap<.025))-.006*np.clip((patch+.023)*48,0,1)
 gy,gx=np.gradient(height+grain*.000032,1.85/H,1/W)
 albedo*=np.clip(1+.29*gx-.51*gy,.59,1.24)[:,:,None]
 save('reboco'+str(k),albedo)
 a=height.reshape(256,4,256,2).mean((1,3));heights.append(a)
 y,x=np.gradient(a,1.85/256,1/256)
 n=np.stack([-x,-y,np.ones_like(x)],2);normals.append(n/np.linalg.norm(n,axis=2)[:,:,None])
np.array(heights,'f').tofile(P/'altura.bin');np.array(normals,'f').tofile(P/'normal.bin')
dims(512,512)
grain=noise(180)*7+noise(345)*6+noise(15)*3+noise(4)*5+rng.normal(0,6,X.shape)
earth=np.array([159,140,115])+scale([1,1,1],grain)
for i in range(3200):
 x,y=rng.integers(0,512,2);r=rng.integers(1,6);q=rng.uniform(.38,1.12)
 u,v=np.mgrid[-r:r+1,-r:r+1];m=u*u+(v/q)**2<r*r
 earth[(y+v[m])%H,(x+u[m])%W]=rng.choice([[139,126,113],[164,146,127],[193,178,146],[118,110,98]])+scale([1,1,1],v*6)[m]
save('terra',earth)
save('madeira',scale([229,217,202],.95+noise(83,4)*.041+noise(11,3)*.035+.028*noise(292,8)+.041*np.sin((X+noise(9,3)*.014)*510)))
save('tecido',scale([232,234,231],.98+noise(15)*.022+noise(111)*.026+.055*np.sin((X+Y)*548)*np.cos((X-Y)*548)))
save('metal',scale([225,229,233],.97+noise(7)*.022+noise(86,5)*.024+noise(207)*.018+np.maximum(noise(8,207)-1.75,0)*.12))
print('FALHA MATERIAL OK')

