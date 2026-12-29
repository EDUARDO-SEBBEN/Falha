from pathlib import Path
here=Path(__file__).resolve().parent
# Reuse the original studio, metric meshes, rig and real-time exporter.
base=(here/'modelar.py').read_text(encoding='utf-8-sig').split('for n,fn in [')[0]
exec(base.replace(" B.export_scene.gltf("," surface(name,meshes)\n B.export_scene.gltf(").replace("sc.cycles.samples=6","sc.cycles.samples=10"))
import numpy as np
rng=np.random.default_rng(202612)
Y,X=np.mgrid[0:256,0:512].astype('f');X/=512;Y/=256
exec("def noise"+(here/'materiais.py').read_text(encoding='utf-8-sig').split('def noise')[1].split('def save')[0])
# Finish palettes: receiver, fittings, stock, grip.
profiles={
'glock17':('44484a','676c6d','303333','282d2e'),
'desert':('a6a39b','d2cfc5','65402d','282628'),
'ak47':('494848','76746e','96512a','2f2c29'),
'm4a1':('454b4c','737779','393c38','2c3231'),
'mp5':('383c40','646b70','272b2e','202527'),
'p90':('474b40','74786d','77613e','32382e'),
'rifle':('464f4d','8b9189','49513b','232926'),
'faca':('8d989e','ced5d9','5a3823','262624'),
'm18':('415b53','a8b7ae','afc0bc','2a3333'),
'm67':('505637','828461','ccaf4d','292e21')}
def zone(n,c):
 if c in ('8a4b30','a55b30','948166','715637','e8ece7','fa6427','ff7736','c7d8d2','a9a372','655e50'):return 2
 if c in ('172331','10161c','080e18','242b33','26313b','252f37'):return 3
 if c in ('70808d','a9afb1','dae1e2','d5edd2','b69961','8ba0ae','38778c','35879a'):return 1
 return 0
def uv(x,y,z,i):
 return (.393+.686*x+.58*y,(i+.5+z*1.9+y*.92)/4)
def surface(name,meshes):
 layers=[]
 for i,c in enumerate(profiles[name]):
  col=np.array(tuple(bytes.fromhex(c)),dtype='f')
  grain=noise(420,234)
  variation=.06*noise(9,5)+.03*noise(34,13)+.072*grain
  if i==2 and name in ('ak47','desert','faca'):
   # Rings of stained wood with irregular pores and a long directional grain.
   cut=Y*38+1.9*noise(3,4)+.21*noise(11,8)+.04*grain
   variation+=.14*np.sin(cut*6.28)+.056*np.sin(cut*19)+.088*noise(8,140)
  elif i in (0,1):
   variation+=.054*noise(6,238)+.05*np.sin(1402*Y)*noise(6,20)
   for j in range(112):
    x,y=rng.random(2);dx=X-x;dy=Y-y
    variation+=rng.uniform(.07,.47)*np.exp(-(dx/rng.uniform(.004,.076))**2-((dy+dx*rng.normal(0,.46))/.0019)**2)
  else:
   variation+=.083*noise(223,177)+.032*np.sin(510*X+Y*190)*np.sin(620*X-Y*165)
  layers.append(np.clip(col*(1+variation[:,:,None]),3,248))
 data=np.vstack(layers).astype('uint8')
 data.tofile(P/'dados'/('acab_'+name+'.rgb'))
 img=bpy.data.images.new('Acabamento '+name,width=512,height=1024,alpha=False)
 buf=np.ones((1024,512,4),dtype='f');buf[:,:,:3]=(data.astype('f')/255.)**2.2
 img.pixels.foreach_set(buf.ravel());img.filepath_raw=str(P/'dados'/('acab_'+name+'.png'));img.file_format='PNG';img.save();img.pack()
 for ob in meshes:
  m=ob.data;layer=m.uv_layers.new(name='Superficie');layer.active_render=True
  for poly in m.polygons:
   code=m.materials[poly.material_index].name[4:10];i=zone(name,code)
   for k in poly.loop_indices:
    xyz=m.vertices[m.loops[k].vertex_index].co
    u,v=uv(*xyz,i);layer.data[k].uv=(u,v)
 for code,m in materials.items():
  bs=m.node_tree.nodes.get('Principled BSDF');i=zone(name,code)
  bs.inputs['Metallic'].default_value=[.74,.88,.04,.08][i]
  bs.inputs['Roughness'].default_value=[.4,.31,.54,.72][i]
  tx=m.node_tree.nodes.new('ShaderNodeTexImage');tx.image=img;tx.location=(-630,300)
  uvnode=m.node_tree.nodes.new('ShaderNodeUVMap');uvnode.uv_map='Superficie';uvnode.location=(-890,300)
  m.node_tree.links.new(uvnode.outputs[0],tx.inputs[0]);m.node_tree.links.new(tx.outputs[0],bs.inputs['Base Color'])
  bump=m.node_tree.nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.14;bump.inputs['Distance'].default_value=.0004;bump.location=(-320,-150)
  m.node_tree.links.new(tx.outputs[0],bump.inputs['Height']);m.node_tree.links.new(bump.outputs[0],bs.inputs['Normal'])
def can(sm):
 if sm:
  grenade(True)
  for z in [-.064,.05]:tube('Rebordo',(0,0,z),(0,0,z+.006),.044,.044,alloy,'',24)
 else:
  lathe('Casco',[(0,0,z,r,r) for z,r in [(-.054,.011),(-.048,.027),(-.032,.044),(-.01,.051),(.014,.048),(.028,.038),(.041,.022)]],'505637','',24)
  tube('Faixa',(0,0,.009),(0,0,.015),.0495,.0485,'a9a372','',24)
  tube('Cabeça',(0,0,.04),(0,0,.062),.02,.018,graphite)
  b11((.018,0,.065),(.065,.021,.011),steel,'Presilha')
  b11((.051,0,.026),(.009,.021,.085),alloy,'Alavanca',a=-.24)
 B.mesh.primitive_torus_add(major_segments=24,minor_segments=6,major_radius=.02,minor_radius=.0024,location=(-.027,-.019,.071),rotation=(pi/2,0,0));obj('Argola',edge,'')
for name,fn in zip(profiles,[lambda:handgun(0),lambda:handgun(1),lambda:carbine(2),lambda:carbine(3),lambda:carbine(4),lambda:carbine(5),precision,blade,lambda:can(True),lambda:can(False)]):
 reset();fn();finish(name)


