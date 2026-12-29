from pathlib import Path
import bpy,math,numpy as np
from mathutils.bvhtree import BVHTree
from mathutils import Vector
P=Path(__file__).resolve().parent.parent;D=P/'dados'
bpy.ops.wm.open_mainfile(filepath=str(P/'Terminal.blend'))
s=bpy.context.scene;o=bpy.data.objects['Terminal07'];m=o.data
bvh=BVHTree.FromPolygons([v.co for v in m.vertices],[list(f.vertices) for f in m.polygons])
ids=[]
for f in m.polygons:
 uv=m.uv_layers[1].data[f.loop_start].uv
 ids.append((int(uv.y*96)*8+4,int(uv.x*96)*8+4))
gi=np.fromfile(D/'gi.bin',dtype='f').reshape(768,768,3)
sun=Vector((-.58,-.39,1)).normalized()
colors=[np.array(mat.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value[:3]) for mat in m.materials]
dirs=[]
for i in range(32):
 z=(i+.5)/16-1;r=math.sqrt(1-z*z);dirs.append(Vector((r*math.cos(i*2.39996),r*math.sin(i*2.39996),z)))
probes=np.zeros((3,33,33,3),dtype=np.float32)
for iz,h in enumerate([.21,.71,1.21]):
 for x in range(33):
  for y in range(33):
   p=Vector((x+.5,y+.5,h))
   for v in dirs:
    loc,n,i,d=bvh.ray_cast(p,v,7)
    if loc is None:continue
    if n.dot(v)>0:n=-n
    direct=max(0,n.dot(sun)) if bvh.ray_cast(loc+n*.003,sun,7)[0] is None else 0
    probes[iz,y,x]+=colors[m.polygons[i].material_index]*(gi[ids[i]]+.65*direct)/32
probes.tofile(D/'sondas.bin')
s.world=bpy.data.worlds.new('Ceu');s.world.use_nodes=True;world=s.world.node_tree
sky=world.nodes.new('ShaderNodeTexSky');world.links.new(sky.outputs[0],world.nodes.get('Background').inputs[0]);world.nodes.get('Background').inputs[1].default_value=.18
bpy.ops.object.camera_add(location=(5.5,10.5,.85));cam=s.camera=bpy.context.object;cam.data.type='PANO';cam.data.panorama_type='EQUIRECTANGULAR';cam.rotation_euler=(math.pi/2,0,0)
s.render.resolution_percentage=100;s.render.resolution_x=512;s.render.resolution_y=256;s.render.image_settings.file_format='PNG';s.cycles.samples=8;s.cycles.use_denoising=False
s.render.filepath=str(D/'patio.png');bpy.ops.render.render(write_still=True)
im=bpy.data.images.load(s.render.filepath);im.colorspace_settings.name='Non-Color';a=np.array(im.pixels[:]).reshape(256,512,4)[:,::2,:3];(255*a).astype('uint8').tofile(D/'ambiente.rgb')
print('PROBES',probes.max(),probes.mean())

