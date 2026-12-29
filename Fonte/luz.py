import bpy,math,re,struct
import numpy as np
from mathutils import Vector
from pathlib import Path
P=Path(__file__).resolve().parent.parent
D=P/'dados';D.mkdir(exist_ok=True)
B=bpy.ops;B.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene;s.render.engine='CYCLES';s.cycles.samples=10;s.cycles.max_bounces=3;s.cycles.diffuse_bounces=2
G=np.zeros((33,33),int);G[[0,-1],:]=1;G[:,[0,-1]]=1
def block(x,y,w,h,t,b=True):
 G[x:x+w,y:y+h]=t
 if b:G[33-x-w:33-x,y:y+h]=t
src=(P/'Fonte'/'Falha.cs').read_text(encoding='utf-8-sig').split('int[,] boxes=')[1].split(';')[0]
for row in re.findall(r'{([0-9,]+)}',src):block(*map(int,row.split(',')))
for z in [(15,6,3,2,2),(16,15,1,1,2),(15,24,3,2,2)]:block(*z,False)
for z in [(9,18,2,1,0),(11,26,2,1,0),(9,10,1,1,0),(2,21,1,1,3),(7,5,1,1,2),(4,9,1,1,2)]:block(*z)
verts=[];faces=[];colors=[];ids=[]
def quad(coords,c,id):
 k=len(verts);verts.extend(coords);faces.append((k,k+1,k+2,k+3));colors.append(c);ids.append(id)
for x in range(33):
 for y in range(33):
  t=int(G[x,y]);h=[0,1.85,1.38,1.38,0][t]
  quad([(x,y,h),(x+1,y,h),(x+1,y+1,h),(x,y+1,h)],t if h else 0,x*33+y)
  if h:
   for i,(a,b,c,d) in enumerate([(x,y,x+1,y),(x+1,y,x+1,y+1),(x+1,y+1,x,y+1),(x,y+1,x,y)]):
    quad([(a,b,0),(c,d,0),(c,d,h),(a,b,h)],t,1089+(x*33+y)*4+i)
for a in [1,24]:
 for b in [5,21]:
  for x in range(a,a+8):
   for y in range(b,b+2):
    if x in [a+2,a+5] and y==b:continue
    quad([(x,y,1.75),(x,y+1,1.75),(x+1,y+1,1.75),(x+1,y,1.75)],2,5445+len(faces))
m=bpy.data.meshes.new('Terminal');m.from_pydata(verts,[],faces);m.update();o=bpy.data.objects.new('Terminal07',m);s.collection.objects.link(o);bpy.context.view_layer.objects.active=o;o.select_set(True)
img=bpy.data.images.new('Luz_indireta',width=768,height=768,float_buffer=True);img.colorspace_settings.name='Non-Color'
for j,color in enumerate([(.57,.43,.28,1),(.15,.44,.67,1),(.12,.33,.39,1),(.62,.19,.09,1)]):
 mat=bpy.data.materials.new(str(j));mat.use_nodes=True;nodes=mat.node_tree.nodes;nodes.get('Principled BSDF').inputs['Base Color'].default_value=color
 n=nodes.new('ShaderNodeTexImage');n.image=img;nodes.active=n;m.materials.append(mat)
uv=m.uv_layers.new(name='UV0')
for i,p in enumerate(m.polygons):
 p.material_index=colors[i]
 for j,k in enumerate(p.loop_indices):uv.data[k].uv=[(0,0),(1,0),(1,1),(0,1)][j]
uv=m.uv_layers.new(name='LightmapUV');m.uv_layers.active_index=1;uv.active_render=True
for i,p in enumerate(m.polygons):
 for j,k in enumerate(p.loop_indices):
  u,v=[(1,1),(7,1),(7,7),(1,7)][j];uv.data[k].uv=((ids[i]%96*8+u)/768,(ids[i]//96*8+v)/768)
B.object.light_add(type='SUN',location=(8,8,10));sun=bpy.context.object;sun.data.energy=4;sun.rotation_euler=Vector((.58,.39,-1)).to_track_quat('-Z','Y').to_euler()
B.object.select_all(action='DESELECT');o.select_set(True);bpy.context.view_layer.objects.active=o
B.wm.save_as_mainfile(filepath=str(P/'Terminal.blend'),compress=True)
B.object.bake(type='DIFFUSE',pass_filter={'INDIRECT'},margin=1,margin_type='EXTEND',uv_layer='LightmapUV')
a=np.array(img.pixels[:],np.float32).reshape(768,768,4)[:,:,:3];print('INDIRETA',a.max(),a.mean(),flush=True)
a.tofile(D/'gi.bin');img.filepath_raw=str(D/'indireta.exr');img.file_format='OPEN_EXR';img.save()
def png(n,c):
 h,w=c.shape[:2];im=bpy.data.images.new(n,width=w,height=h);im.colorspace_settings.name='Non-Color';a=np.ones((h,w,4),np.float32);a[:,:,:3]=np.clip(c,0,1);im.pixels.foreach_set(a.ravel());im.filepath_raw=str(D/(n+'.png'));im.file_format='PNG';im.save()
v,u=np.mgrid[:256,:256]/256
rng=np.random.default_rng(318);noise=rng.normal(0,1,u.shape)
patch=np.sqrt(((u-.51)*1.1)**2+(v-.45)**2)+.032*np.sin(u*32+v*17)+.021*np.sin(v*54)+.011*noise
exposed=patch<.31
joint=((v*11%1<.085)|((u*6+np.floor(v*11)*.5)%1<.055))
height=np.where(exposed,-.031-joint*.013,-.002)+noise*.0009
height.astype('f').tofile(D/'altura.bin')
dy,dx=np.gradient(height*95);norm=np.stack([-dx,-dy,np.ones_like(u)],2);norm/=np.linalg.norm(norm,axis=2)[:,:,None]
png('normal',norm*.5+.5);norm.astype('f').tofile(D/'normal.bin')
brick=np.where(joint[:,:,None],np.array([.49,.38,.31]),np.array([.68,.32,.18]))
wall=np.where(exposed[:,:,None],brick,np.array([.33,.6,.75]))+noise[:,:,None]*.035
wall[(patch>=.31)&(patch<.332)]=(.77,.71,.56)
wall=np.clip(wall,0,1);png('reboco',wall)
ground=np.array([.56,.49,.398])+noise[:,:,None]*.047+.032*np.cos(u*51+v*49)[:,:,None]
for i in range(280):
 x,y=rng.random(2);r=.001+rng.random()*.019;ground[((u-x)**2+1.65*(v-y)**2)<r*r]=rng.uniform(.29,.55)
wood=np.array([.77,.53,.28])+(np.sin(130*v+np.sin(u*17+v*35)*1.9)*.05+noise*.032)[:,:,None]
png('terra',ground);png('madeira',wood)
for n,c in [('reboco',wall),('terra',ground),('madeira',wood),('tecido',np.repeat((.78+.08*np.sin(u*231)*np.sin(v*228)+noise*.044)[:,:,None],3,axis=2))]:
 png(n,c);(np.clip(c,0,1)*255).astype('uint8').tofile(D/(n+'.rgb'))
# Atlas de materiais em faixas: aço, madeira, pintura e vidro.
metal=np.where(u<.25,1.,np.where((u>.5)&(u<.75)&(v<.08+noise*.029),1.,0.))
rough=np.where(u<.25,.26,np.where(u<.5,.86,np.where(u<.75,.44,.11)))+.035*noise
for n,c in [('metalness',metal),('roughness',rough)]:
 png(n,c[:,:,None]);(np.clip(c,0,1)*255).astype('uint8').tofile(D/(n+'.bin'))
env=np.where((v>.55)[:,:,None],[.58,.79,.96],[.53,.43,.31]);env[(v>.36)&(v<.55+.11*np.sin(18*u)**2)]=[.22,.39,.48];env[(u-.31)**2+(v-.69)**2<.001]=1
png('ambiente',env);(env*255).astype('uint8').tofile(D/'ambiente.rgb')

