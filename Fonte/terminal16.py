"""Blender -b -t 4 --python-exit-code 1 -P Fonte/terminal16.py"""
import bpy,bmesh,struct,math
import numpy as np
from pathlib import Path
root=Path(__file__).resolve().parents[1]
D=root/'dados'
# Pack tangent-space X,Y and roughness into one RGB texture per plaster variant.
rng=np.random.default_rng(160)
height=np.fromfile(D/'altura.bin','<f4').reshape(4,256,256)
for i in range(4):
 c=np.fromfile(D/f'reboco{i}.rgb','u1').reshape(1024,512,3)/255
 g=c.mean(axis=2)
 h=height[i].repeat(4,0).repeat(2,1)
 h=(h+np.roll(h,1,0)+np.roll(h,1,1)+np.roll(h,(1,1),(0,1)))*.25
 relief=h*49+g*.98+rng.normal(0,.032,g.shape)
 y,x=np.gradient(relief)
 n=np.stack([-x,-y,np.ones_like(x)],2)
 n/=np.linalg.norm(n,axis=2,keepdims=True)
 rough=np.clip(.83-.27*g+.12*(h<-.01)+.12*np.sin(13*g),.45,.96)
 n[:,:,:2]=n[:,:,:2]*.5+.5;n[:,:,2]=rough
 (n*255+.5).astype('u1').tofile(D/f'nr{i}.rgb')
# Collapse coplanar bevel loops for distant props, keeping disconnected components.
bpy.ops.wm.read_factory_settings(use_empty=True)
with (D/'lod16.bin').open('wb') as out:
 for name in ['caixa1','caixa2','caixa3','barril','palmeira','fachada','janela','duto']:
  data=(D/(name+'.bin')).read_bytes()
  assert data[:9]==struct.pack('<iB4s',1,4,b'Base')
  rows=list(struct.iter_unpack('<i9f',data[13:]))
  vertices=[];faces=[];ids={};palette=[]
  for color,*v in rows:
   if color not in palette:palette.append(color)
   face=[]
   for j in range(0,9,3):
    xyz=tuple(v[j:j+3]);key=(color,*xyz)
    if key not in ids:ids[key]=len(vertices);vertices.append(xyz)
    face.append(ids[key])
   faces.append(face)
  mesh=bpy.data.meshes.new(name);mesh.from_pydata(vertices,[],faces);mesh.update()
  for col in palette:mesh.materials.append(bpy.data.materials.new(str(col)))
  for poly,row in zip(mesh.polygons,rows):poly.material_index=palette.index(row[0])
  ob=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(ob)
  mod=ob.modifiers.new('LOD','DECIMATE');mod.ratio=.46 if name=='palmeira' else .38;mod.use_collapse_triangulate=True
  m=ob.evaluated_get(bpy.context.evaluated_depsgraph_get()).data;m.calc_loop_triangles()
  print(name,len(rows),len(m.loop_triangles),flush=True)
  out.write(struct.pack('<i',len(m.loop_triangles)))
  for t in m.loop_triangles:out.write(struct.pack('<i9f',palette[t.material_index],*[c for k in t.vertices for c in m.vertices[k].co]))
bpy.ops.wm.open_mainfile(filepath=str(root/'Terminal.blend'))
scene=bpy.context.scene;scene.render.engine='CYCLES';scene.cycles.samples=12
obj=next(o for o in scene.objects if o.type=='MESH' and 'LightmapUV' in o.data.uv_layers)
bpy.ops.object.select_all(action='DESELECT');obj.select_set(True);bpy.context.view_layer.objects.active=obj
img=bpy.data.images.new('Sol16',width=768,height=768,float_buffer=True);img.colorspace_settings.name='Non-Color'
for mat in obj.data.materials:
 nodes=mat.node_tree.nodes;n=nodes.new('ShaderNodeTexImage');n.image=img;nodes.active=n
bpy.ops.object.bake(type='DIFFUSE',pass_filter={'DIRECT'},margin=1,margin_type='EXTEND',uv_layer='LightmapUV')
a=np.array(img.pixels[:],np.float32).reshape(768,768,4)[:,:,0]
print('Sol',a.max(),a.mean(),np.percentile(a,99),flush=True)
assert a.max()>0
(np.clip(a/np.percentile(a[a>0],97),0,1)*255).astype('u1').tofile(D/'sol16.bin')

