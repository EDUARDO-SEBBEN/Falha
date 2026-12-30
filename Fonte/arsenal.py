import bpy as b, math,struct
from pathlib import Path
from mathutils import Vector as V
p=Path(__file__).resolve().parents[1]
o=b.ops
def piece(loc,scale,color,round=False):
 if round:o.mesh.primitive_uv_sphere_add(location=loc)
 else:o.mesh.primitive_cube_add(location=loc)
 obj=b.context.object;obj.scale=scale;o.object.transform_apply(location=False,rotation=False,scale=True)
 mat=b.data.materials.new("Nylon");mat.use_nodes=True;mat.node_tree.nodes.get("Principled BSDF").inputs["Base Color"].default_value=(*color,1);obj.data.materials.append(mat)
 m=obj.modifiers.new("Borda","BEVEL");m.width=.009;m.segments=3
 return obj
def equip(n):
 o.wm.read_factory_settings(use_empty=True)
 a=(.064,.099,.108);d=(.022,.029,.036);c=(.26,.29,.22);t=(.83,.35,.07)
 if n=='kit':
  piece((0,0,0),(.24,.055,.128),d)
  piece((0,-.05,0),(.215,.012,.104),a)
  for x in [-.16,.16]:piece((x,-.065,0),(.028,.012,.125),c)
  for x in [-.07,.07]:
   piece((x,0,.155),(.012,.012,.034),d)
  piece((0,0,.19),(.08,.014,.012),a)
  for i in range(4):piece((-.075+.05*i,-.08,.036),(.013,.01,.028),t)
  piece((0,-.08,-.04),(.085,.01,.009),c)
 elif n=='helmet':
  piece((0,0,.04),(.16,.18,.128),a,True)
  piece((0,-.11,.016),(.152,.083,.038),d,True)
  for x in [-.134,.134]:piece((x,-.006,-.012),(.03,.095,.077),a)
  piece((0,-.165,.084),(.038,.02,.042),d)
  piece((0,-.185,.08),(.019,.008,.023),c)
 else:
  piece((0,0,0),(.199,.07,.193),a)
  for x in [-.127,.127]:piece((x,0,.18),(.047,.045,.093),d)
  for i in range(6):piece((0,-.075,-.15+i*.057),(.192,.01,.015),d)
  for i in [-1,0,1]:
   x=i*.118;piece((x,-.109,-.077),(.053,.036,.098),a);piece((x,-.14,-.024),(.054,.011,.035),c if n=='heavy' else d)
  piece((0,-.095,.116),(.099,.01,.034),d)
  for i in range(2 if n=='heavy' else 1):piece((i*.026,-.109,.116),(.008,.006,.022),t)
with open(p/'dados/arsenal.bin','wb') as f:
 for n in 'glock17 desert ak47 m4a1 mp5 p90 m67 m18 vest heavy kit rifle faca helmet'.split():
  if n in ['vest','heavy','kit','helmet']:equip(n)
  else:o.wm.open_mainfile(filepath=str(p/'pecas'/(n+'.blend')))
  sc=b.context.scene
  pts=[j.matrix_world@v.co for j in sc.objects if j.type=='MESH' for v in j.data.vertices]
  lo,hi=[V([op(v[k] for v in pts) for k in range(3)]) for op in [min,max]]
  mid=(lo+hi)*.5;size=max(hi-lo)
  sc.render.engine='CYCLES';sc.cycles.samples=10;sc.cycles.use_denoising=True;sc.view_settings.exposure=-.85
  sc.render.resolution_x=800;sc.render.resolution_y=380;sc.render.resolution_percentage=100
  sc.render.film_transparent=True;sc.render.image_settings.file_format='PNG';sc.render.image_settings.color_mode='RGBA'
  sc.world=b.data.worlds.new('Studio');sc.world.color=(.34,.40,.49)
  o.object.camera_add(location=mid+V((.85,-5,.86))*size);cam=sc.camera=b.context.object;cam.rotation_euler=(mid-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.clip_start=.001
  inv=cam.rotation_euler.to_matrix().transposed();cam.data.ortho_scale=2.13*max(max(abs(q.x),abs(q.y)*800/380) for q in [inv@(v-mid) for v in pts])
  for pos,w in [((1,-3,4),440),((-1,3,2),370),((3,1,1),140)]:
   o.object.light_add(type='AREA',location=mid+V(pos)*size);l=b.context.object;l.data.energy=w*size*size;l.data.shape='DISK';l.data.size=size*3;l.rotation_euler=(mid-l.location).to_track_quat('-Z','Y').to_euler()
  dest=p/'renders'/('arsenal-'+n+'.png');sc.render.filepath=str(dest);o.render.render(write_still=True)
  data=dest.read_bytes();f.write(struct.pack('<I',len(data)));f.write(data)


