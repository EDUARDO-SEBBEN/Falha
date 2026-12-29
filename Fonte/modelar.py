import bpy,math,os,struct,json,random
from mathutils import Vector as V
from math import pi,cos,sin
from pathlib import Path
P=Path(__file__).resolve().parent.parent
for f in ['pecas','renders','dados']:(P/f).mkdir(exist_ok=True)
B=bpy.ops
def reset():
 global sc,materials,bones,parts
 B.wm.read_factory_settings(use_empty=True)
 bpy.context.preferences.filepaths.save_version=0;sc=bpy.context.scene;sc.unit_settings.system='METRIC';sc.unit_settings.scale_length=1
 materials={};bones=[];parts=[]
def mat(c):
 if c not in materials:
  m=bpy.data.materials.new('Cor_'+c);m.diffuse_color=tuple((int(c[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,);m.use_nodes=True;m.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=m.diffuse_color;materials[c]=m
  bs=m.node_tree.nodes.get('Principled BSDF');bs.inputs['Metallic'].default_value=.64 if c in ('70808d','475461','425365','a9afb1') else .05;bs.inputs['Roughness'].default_value=.34 if c in ('70808d','475461','425365','a9afb1') else .67
 return materials[c]
def obj(n,c,b):
 o=bpy.context.object;o.name=n;o.data.materials.append(mat(c));parts.append((o,b,c));return o
def box(n,p,d,c,b='',bevel=.0,a=0):
 B.mesh.primitive_cube_add(size=1,location=p);o=obj(n,c,b);o.scale=d;B.object.transform_apply(location=False,rotation=False,scale=True);o.rotation_euler[1]=a
 if bevel:
  mod=o.modifiers.new('Chanfro','BEVEL');mod.width=bevel;mod.segments=2;B.object.modifier_apply(modifier=mod.name)
 return o
def tube(n,p,q,r,s,c,b='',k=10):
 v=V(q)-V(p);B.mesh.primitive_cone_add(vertices=k,radius1=r,radius2=s,depth=v.length,location=(V(p)+V(q))/2)
 o=obj(n,c,b);o.rotation_euler=v.to_track_quat('Z','Y').to_euler();return o
def ball(n,p,d,c,b=''):
 B.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1,location=p);o=obj(n,c,b);o.scale=d;return o
def plate(n,pts,w,c,b=''):
 m=bpy.data.meshes.new(n);k=len(pts);m.from_pydata([(x,y,z) for y in [-w/2,w/2] for x,z in pts],[],[list(range(k)),list(reversed(range(k,2*k)))]+[(j,(j+1)%k,(j+1)%k+k,j+k) for j in range(k)])
 o=bpy.data.objects.new(n,m);sc.collection.objects.link(o);bpy.context.view_layer.objects.active=o;obj(n,c,b)
def bone(n,p,q,parent=''):bones.append((n,p,q,parent));return n
steel='425365';black='172331';white='e8ece7';orange='fa6427';wood='8a4b30';glove='252f37';fabric='465c62';red='862b36';jean='395671'
def rifle():
 box('Corpo',(.095,0,.0),(.58,.079,.09),white,'',.012)
 plate('Coronha',[(-.38,-.08),(-.38,.04),(-.18,.04),(-.11,.016),(-.11,-.048),(-.23,-.04)],.068,white)
 box('Soleira',(-.388,0,-.024),(.026,.081,.145),black,'',.008)
 box('Apoio',(-.268,0,.048),(.186,.071,.034),wood,'',.009)
 box('Punho',(-.089,0,-.092),(.054,.052,.142),wood,'',.009,.25)
 box('Guarda',(-.016,0,-.088),(.088,.024,.009),steel);box('Arco',(.024,0,-.065),(.009,.024,.052),steel)
 box('Gatilho',(-.042,0,-.058),(.008,.012,.039),black,'',0,-.21)
 box('Pente',(.089,0,-.09),(.098,.055,.128),steel,'Pente',.007,-.07)
 box('Base_pente',(.093,0,-.151),(.104,.061,.016),orange,'Pente',.002)
 for i in range(3):box('Friso',(.059+i*.027,0,-.094),(.01,.058,.077),black,'Pente')
 def barrel(n,x1,x2,z,r,c,rr=None,b=''):
  tube(n,(x1,0,z),(x2,0,z),r,rr or r,c,b,16)
 barrel('Cano',.36,.81,.019,.023,steel,.017)
 barrel('Freio',.767,.853,.019,.033,black);barrel('Boca',.851,.855,.019,.018,'080e18')
 for i in range(3):barrel('Anel',.777+i*.022,.789+i*.022,.019,.034,steel)
 box('Guarda_mao',(.304,0,-.014),(.269,.081,.064),orange,'',.009)
 for i in range(7):box('Respiro',(.209+.032*i,0,-.008),(.018,.083,.02),black,'',.004,-.2)
 box('Trilho',(.011,0,.05),(.305,.056,.02),black)
 for x in [-.072,.074]:
  box('Suporte',(x,0,.079),(.026,.047,.063),steel);barrel('Anel_luneta',x-.013,x+.013,.115,.036,steel)
 barrel('Luneta',-.171,.151,.115,.029,black);barrel('Ocular',-.207,-.139,.115,.039,black)
 barrel('Objetiva',.108,.185,.115,.03,black,.052);barrel('Tubo',.185,.231,.115,.052,black)
 barrel('Faixa',.203,.217,.115,.053,orange);barrel('Vidro',.231,.233,.115,.045,'35879a')
 barrel('Lente',-.21,-.207,.115,.032,'38778c')
 tube('Ajuste',(0,0,.13),(0,0,.169),.019,.019,steel)
 barrel('Ferrolho',-.147,.084,.013,.029,steel,None,'Ferrolho')
 tube('Alavanca',(-.114,-.01,.021),(-.129,-.09,-.004),.009,.009,steel,'Ferrolho')
 ball('Botao',(-.129,-.09,-.004),(.018,)*3,black,'Ferrolho')
 for x in [-.177,.135,.177]:
  tube('Parafuso',(x,-.043,.004),(x,.043,.004),.007,.007,steel,'',8)
 box('Detalhe',(-.332,0,-.007),(.04,.07,.084),orange,'',0,-.23)
def knife():
 plate('Lamina',[(0,-.023),(.153,-.021),(.24,.018),(.013,.021)],.009,'8ba0ae')
 plate('Fio',[(0,-.024),(.153,-.022),(.24,.018),(.14,-.01),(.01,-.011)],.01,'dae1e2')
 box('Guarda',(0,0,0),(.018,.034,.092),steel,'',.006)
 box('Cabo',(-.083,0,0),(.15,.034,.045),wood,'',.008)
 for i in range(2):tube('Parafuso',(-.04-i*.08,-.019,0),(-.04-i*.08,.019,0),.005,.005,steel)
 box('Pomo',(-.158,0,0),(.016,.036,.05),orange,'',.003)
def arms(body=False):
 for sign,side in [(-1,'R'),(1,'L')]:
  y=.212*sign;z=1.47 if body else 0
  shoulder=(0,y,z);elbow=(.311,y,z-.045);wrist=(.584,y,z)
  u=bone('Ombro.'+side,shoulder,elbow,'Coluna' if body else '')
  v=bone('Cotovelo.'+side,elbow,wrist,u)
  h=bone('Punho.'+side,wrist,(.675,y,z),v)
  tube('Manga',shoulder,elbow,.086,.062,red if body else fabric,u)
  ball('Articulacao',elbow,(.066,)*3,red if body else fabric,v)
  tube('Antebraco',elbow,wrist,.065,.038,red if body else fabric,v)
  tube('Tala',(.495,y,z-.015),wrist,.056,.05,glove,v)
  tube('Costura',(.535,y,z-.008),(.548,y,z-.006),.055,.055,orange,v)
  box('Palma',(.625,y,z),(.107,.097,.055),glove,h,.012)
  box('Reforco',(.626,y,z+.027),(.063,.078,.013),steel,h,.004)
  for j,name in enumerate(['Indicador','Medio','Anelar','Minimo','Polegar']):
   thumb=j==4
   a=(.613,y-sign*.04,z) if thumb else (.667,y+sign*(j-1.5)*.022,z)
   b=(.658,y-sign*.068,z-.011) if thumb else (.71-.005*abs(j-1),a[1],z-.004)
   c=(b[0]+.026,b[1],b[2]-.023)
   f=bone(name+'.'+side,a,b,h);tip=bone(name+'2.'+side,b,c,f)
   tube('Dedo',a,b,.013,.011,glove,f,7);tube('Ponta',b,c,.012,.009,black,tip,7)
def enemy():
 bone('Quadril',(0,0,.875),(0,0,1.07));bone('Coluna',(0,0,1.07),(0,0,1.51),'Quadril')
 bone('Cabeca',(0,0,1.51),(0,0,1.8),'Coluna')
 for sign,side in [(-1,'R'),(1,'L')]:
  y=sign*.104;a=(0,y,.935);b=(.034,y,.518);c=(0,y,.106)
  t=bone('Coxa.'+side,a,b,'Quadril');k=bone('Joelho.'+side,b,c,t);p=bone('Tornozelo.'+side,c,(.17,y,.06),k)
  tube('Jeans',a,b,.108,.082,jean,t);tube('Calca',b,c,.086,.059,'30475c',k)
  box('Bolso',(.006,y*1.79,.78),(.122,.033,.127),jean,t,.01)
  box('Bota',(.05,y,.072),(.257,.139,.136),black,p,.025)
  box('Sola',(.05,y,.021),(.269,.144,.042),'101922',p,.009)
 box('Cintura',(0,0,.953),(.232,.38,.151),jean,'Quadril',.042)
 box('Cinto',(0,0,1.02),(.248,.39,.05),black,'Quadril',.015)
 arms(True)
def crate(i):
 w,d,h=[(.88,.88,.88),(1.18,.79,.64),(.65,.63,.78)][i]
 box('Nucleo',(0,0,h/2),(w-.08,d-.08,h-.06),'66422e')
 for a in range(2):
  span,deep=(w,d) if not a else (d,w)
  for s in [-1,1]:
   def board(u,v,z,x,y,t,c,ang=0):
    o=box('Tabua',(u,v,z) if not a else (-v,u,z),(x,y,t),c,'',0,ang)
    o.rotation_euler.z=a*pi/2
   for j in range(6):board(span*((j+.5)/6-.5),s*(deep/2-.04),h/2,span/6-.006,.035,h-.03,['b17640','c28950','996137'][(j+i)%3])
   for j in [-1,1]:
    board(j*(span/2-.046),s*(deep/2-.018),h/2,.087,.038,h,'d4995e')
    board(0,s*(deep/2-.018),h/2+j*(h/2-.05),span-.17,.038,.1,'ce9054')
   board(0,s*deep/2,h/2,math.hypot(span-.21,h-.21),.031,.074,'dba162',(-1)**i*math.atan2(h-.21,span-.21))
 for j in range(6):box('Tampa',(w*((j+.5)/6-.5),0,h-.015),(w/6-.005,d-.081,.03),'bc8047')
def drum():
 for i in range(6):tube('Chapa',(0,0,.15*i),(0,0,.15*(i+1)),.299,.299,'b64d2e' if i not in (2,3) else 'dbb777','',16)
 for z in [.018,.265,.63,.885]:tube('Aro',(0,0,z-.016),(0,0,z+.016),.315,.315,steel,'',16)
 tube('Bocal',(.165,0,.899),(.165,0,.924),.04,.041,black)
def palm():
 for i in range(14):tube('Tronco',(.002*i*i,0,.3*i),(.002*(i+1)**2,0,.3*i+.321),.175-i*.005,.149-i*.005,'98613e' if i%2 else '815137')
 for i in range(15):
  a=i*2.4;v=V((cos(a),sin(a),0));side=V((-sin(a),cos(a),0));root=V((.39,0,4.14))
  def at(t):return root+v*(t*(2.05-i%3*.24))+V((0,0,(1.75+i%3*.57)*t-2.3*t*t))
  for j in range(7):
   u=j/7;r=at(u);q=at(u+1/7);tube('Ramo',r,q,.028-u*.02,.023-u*.019,'557f38','',5)
   for k in [-1,1]:
    tip=r+side*k*(.33*(1-u)+.09)+v*.39+V((0,0,-.15))
    m=bpy.data.meshes.new('Folha');m.from_pydata([r,q,tip,tip-v*.14+side*k*.03,r.lerp(tip,.5)+V((0,0,.052))],[],[(0,1,4),(4,1,2),(4,2,3),(4,3,0)])
    o=bpy.data.objects.new('Folha',m);sc.collection.objects.link(o);bpy.context.view_layer.objects.active=o;obj('Folha',['38764b','599543','80af4b'][i%3],'')

def finish(name):
 bpy.context.view_layer.update()
 rig=None
 if bones:
  arm=bpy.data.armatures.new('Esqueleto');rig=bpy.data.objects.new('Rig',arm);sc.collection.objects.link(rig)
  bpy.context.view_layer.objects.active=rig;rig.select_set(True);B.object.mode_set(mode='EDIT')
  for n,a,b,parent in bones:
   e=arm.edit_bones.new(n);e.head=a;e.tail=b
   if parent:e.parent=arm.edit_bones[parent]
  B.object.mode_set(mode='OBJECT')
 groups={};points=[];runtime={}
 for o,b,c in parts:
  groups.setdefault(b if not bones else 'Pele',[]).append(o)
  if bones:
   g=o.vertex_groups.new(name=b);g.add(list(range(len(o.data.vertices))),1,'REPLACE')
  o.data.calc_loop_triangles()
  for t in o.data.loop_triangles:
   tri=[o.matrix_world@o.data.vertices[i].co for i in t.vertices];points+=tri
   runtime.setdefault(b or 'Base',[]).append(struct.pack('<I9f',int(c,16),*(f for pt in tri for f in pt)))
 with open(P/'dados'/(name+'.bin'),'wb') as fp:
  fp.write(struct.pack('<i',len(runtime)))
  for key,tri in runtime.items():
   fp.write(bytes([len(key)])+key.encode()+struct.pack('<i',len(tri))+b''.join(tri))
 meshes=[]
 for key,obs in groups.items():
  B.object.select_all(action='DESELECT')
  for o in obs:o.select_set(True)
  bpy.context.view_layer.objects.active=obs[0]
  if len(obs)>1:B.object.join()
  o=obs[0];o.name=key or name;B.object.transform_apply(location=True,rotation=True,scale=True)
  if rig:o.parent=rig;o.modifiers.new('Ossos','ARMATURE').object=rig
  meshes.append(o)
 B.object.select_all(action='DESELECT')
 for o in meshes:o.select_set(True)
 bpy.context.view_layer.objects.active=meshes[0]
 B.object.mode_set(mode='EDIT');B.mesh.select_all(action='SELECT');B.mesh.normals_make_consistent(inside=False);B.uv.smart_project(angle_limit=1.13,island_margin=.002);B.object.mode_set(mode='OBJECT')
 B.export_scene.gltf(filepath=str(P/'pecas'/(name+'.glb')),export_format='GLB',export_animations=False,export_skins=True,export_texcoords=True,export_yup=True)
 B.wm.save_as_mainfile(filepath=str(P/'pecas'/(name+'.blend')),compress=True)
 sc.render.engine='CYCLES';sc.cycles.samples=6;sc.view_settings.exposure=-1.15;sc.cycles.use_denoising=False;sc.render.resolution_percentage=100
 sc.render.resolution_x=960;sc.render.resolution_y=660;sc.render.image_settings.file_format='PNG'
 sc.world=bpy.data.worlds.new('Studio');sc.world.color=(.17,.20,.26)
 lo=V(tuple(min(p[k] for p in points) for k in range(3)));hi=V(tuple(max(p[k] for p in points) for k in range(3)));center=(lo+hi)*.5;size=max(hi-lo)
 look={'rifle':(1.5,-5,1.45),'faca':(1,-5,2),'inimigo':(4,-1.45,1.35),'bracos':(1,-1,3)}.get(name,(2.6,-4,2.3))
 B.object.camera_add(location=center+V(look)*size);cam=sc.camera=bpy.context.object;cam.rotation_euler=(center-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.clip_start=.001
 inv=cam.rotation_euler.to_matrix().transposed();pts=[inv@(p-center) for p in points]
 cam.data.ortho_scale=2.27*max(max(abs(p.x),abs(p.y)*960/660) for p in pts)
 B.mesh.primitive_plane_add(size=size*50,location=(0,0,lo.z-.003));bpy.context.object.data.materials.append(mat('384b60'))
 for pos,w in [((1,-3,4),440),((-1,3,2),275),((3,1,1),140)]:
  B.object.light_add(type='AREA',location=center+V(pos)*size);l=bpy.context.object;l.data.energy=w*size*size;l.data.shape='DISK';l.data.size=size*3;l.rotation_euler=(center-l.location).to_track_quat('-Z','Y').to_euler()
 sc.render.filepath=str(P/'renders'/(name+'.png'));B.render.render(write_still=True)
 print('FALHA_OK',name,len(points)//3,len(bones),flush=True)
def lathe(n,rings,c,b='',N=16):
 vs=[];fs=[]
 for x,y,z,rx,ry in rings:
  for i in range(N):
   a=2*pi*i/N;vs.append((x+rx*cos(a),y+ry*sin(a),z))
 for j in range(len(rings)-1):
  for i in range(N):
   k=j*N+i;l=j*N+(i+1)%N;fs.append((k,l,l+N,k+N))
 fs.extend([list(reversed(range(N))),list(range(len(vs)-N,len(vs)))])
 m=bpy.data.meshes.new(n);m.from_pydata(vs,[],fs)
 o=bpy.data.objects.new(n,m);sc.collection.objects.link(o);bpy.context.view_layer.objects.active=o;obj(n,c,b)
graphite='242b33';edge='70808d';ink='10161c';russet='a55b30';tan='948166';alloy='475461'
def b11(p,d,c=graphite,n='Corpo',group='',be=.002,a=0):return box(n,p,d,c,group,be,a)
def cyl(x1,x2,z,r,c,n='Tubo',group='',y=0,r2=None):
 return tube(n,(x1,y,z),(x2,y,z),r,r2 or r,c,group,20)
def sight(back,front,h,group=''):
 for s in (-1,1):
  b11((back,.012*s,h),(.017,.009,.014),ink,'Alça',group,.001)
  cyl(back-.010,back-.009,h+.002,.0024,'d5edd2','Fibra',group,.012*s)
 b11((front,0,h),(.014,.006,.014),graphite,'Massa de mira',group)
 cyl(front-.008,front-.007,h+.002,.0023,'ff7736','Fibra',group)
def handgun(g):
 d=g==1;L=.199 if d else .153
 color='a9afb1' if d else '424e57'
 b11((.025,0,-.018),(.159,.039,.031),graphite,'Armação',be=.005)
 b11((-.024,0,-.078),(.054,.04,.121),ink,'Empunhadura',be=.009,a=.25)
 b11((-.041,0,-.134),(.057,.043,.012),alloy,'Carregador','Pente',.003,.12)
 b11((.028,0,-.058),(.061,.015,.008),graphite,'Guarda-mato')
 b11((.056,0,-.044),(.008,.016,.032),graphite,'Arco',a=-.17)
 b11((.017,0,-.041),(.008,.012,.026),edge,'Gatilho',a=-.22)
 for i in range(6):
  b11((-.02-.003*i,0,-.061-.011*i),(.049,.042,.005),alloy if d else graphite,'Textura do punho',be=.001)
 for side in (-1,1):
  b11((-.025,side*.021,-.076),(.039,.004,.084),russet if d else graphite,'Tala',be=.002,a=.25)
  for z in [-.105,-.05]:
   tube('Pino',(-.027,.024*side,z),(-.027,.026*side,z),.004,.004,edge)
 b11(((L-.062)/2,0,.016),(L+.062,.043,.043),color,'Corrediça','Slide',.006)
 if d:cyl(-.048,L,.033,.014,edge,'Coroa','Slide')
 cyl(.085,L+.006,.019,.014,graphite,'Cano')
 cyl(L+.006,L+.007,.019,.009,ink,'Boca')
 b11((.04,0,.037),(.055,.028,.006),ink,'Janela','Slide')
 b11((.04,0,.039),(.045,.023,.004),edge,'Câmara','Slide')
 for s in (-1,1):
  for j in range(10):
   b11((-.054+j*.0047,.0214*s,.016),(.0022,.002,.027),alloy if d else ink,'Serrilha','Slide',0,.18)
  b11((-.014,s*.022,-.011),(.039,.008,.009),edge,'Retém',be=.001)
 for j in range(4):b11((L-.016-j*.011,0,.036),(.006,.024,.004),ink,'Canal','Slide',.001)
 sight(-.045,L-.014,.053 if d else .044,'Slide')
def carbine(g):
 ak=g==2;m4=g==3;mp=g==4;pd=g==5
 h=[0,0,.592,.615,.39,.345][g]
 body=[None,None,'41474c','596970','303945','655e50'][g]
 hand=russet if ak else tan if m4 else graphite
 b11((.034,0,0),(.325,.074,.079),body,'Caixa da culatra',be=.009)
 cyl(-.123,.20,.023,.037,body,'Tampa')
 b11((-.073,0,-.097),(.055,.049,.123),wood if ak else graphite,'Punho',be=.009,a=.245)
 b11((-.006,0,-.078),(.088,.02,.008),ink,'Guarda-mato')
 b11((.034,0,-.053),(.011,.022,.055),graphite,'Arco',a=.2)
 b11((-.021,0,-.053),(.009,.014,.036),edge,'Gatilho',a=-.28)
 if ak:
  plate('Coronha',[(-.375,-.092),(-.375,.024),(-.286,.034),(-.164,.013),(-.108,.02),(-.112,-.04),(-.229,-.039)],.061,russet)
  b11((-.376,0,-.031),(.019,.065,.129),ink,'Soleira')
  for j in range(4):cyl(-.13,.147,.043,.004,alloy,'Nervura',y=(j-1.5)*.017)
 elif pd:
  b11((-.17,0,-.02),(.275,.083,.146),body,'Carcaça',be=.032)
  b11((-.302,0,-.02),(.029,.086,.141),ink,'Soleira',be=.012)
  b11((.127,0,-.112),(.303,.06,.037),body,'Base',be=.015)
  b11((.212,0,-.071),(.05,.055,.096),graphite,'Apoio',be=.017,a=.28)
  b11((.08,0,.062),(.39,.068,.036),'715637','Carregador','Pente',.009)
  for j in range(22):b11((-.085+.015*j,0,.08),(.011,.054,.004),'b69961','Janela','Pente',.001)
 else:
  cyl(-.344,-.1,.005,.025,alloy,'Guia')
  b11((-.279,0,-.007),(.159,.063,.072),hand,'Coronha',be=.014)
  b11((-.348,0,-.023),(.029,.073,.132),ink,'Soleira',be=.007)
  b11((-.287,0,-.051),(.127,.048,.03),graphite,'Alavanca',a=-.31)
  for i in range(4):cyl(-.194+i*.015,-.19+i*.015,.005,.026,ink,'Ajuste')
 if not pd:
  w=.048 if mp else .076
  for j in range(6):
   x=.089+(.0029 if ak else .0012)*j*j;z=-.055-.03*j;angle=-(.184 if ak else .073)*j
   b11((x,0,z),(w,.049,.046),graphite if not m4 else alloy,'Carregador','Pente',.004,angle)
   for k in [-1,0,1]:b11((x+k*w*.25,0,z+k*w*.25*sin(-angle)),(.006,.051,.032),ink,'Canal','Pente',.001,angle)
  b11((x,0,z-.02),(w+.006,.056,.017),ink,'Base','Pente',.002,angle)
 end=.377 if ak else .453 if m4 else .308
 cyl(.134,h-.035,.019,.017,alloy,'Cano')
 b11(((end+.151)/2,0,.004),(end-.151,.083,.082),hand,'Guarda-mão',be=.016)
 if ak:
  cyl(.168,.403,.056,.017,graphite,'Gás')
  b11((.254,0,.052),(.136,.067,.041),wood,'Madeira',be=.012)
 for i in range(9):
  x=.17+i*(end-.184)/9
  b11((x,0,.012),(.011,.086,.017),ink,'Ventilação',be=.003,a=.18)
  b11((x,0,-.031),(.005,.079,.013),graphite,'Aderência',be=.001)
 for s in [-1,1]:
  b11((.04,s*.037,.011),(.124,.006,.024),ink,'Ejetor')
  b11((.055,s*.041,.012),(.075,.006,.017),edge,'Ferrolho')
  tube('Alavanca',(.018,s*.036,.009),(.018,s*.066,.009),.007,.008,alloy)
  for j in range(5):
   xx=-.11+j*.068
   tube('Rebite',(xx,s*.036,-.016),(xx,s*.04,-.016),.004,.004,edge)
 if not ak:
  height=.099 if pd else .066
  b11((.047,0,height-.009),(.294,.049,.017),ink,'Base da mira')
  for j in range(20):b11((-.09+.014*j,0,height),(.009,.053,.008),alloy,'Trilho',be=.001)
  if pd or m4:
   for s in (-1,1):b11((.053,s*.026,height+.032),(.066,.009,.066),graphite,'Mira',be=.004)
   b11((.053,0,height+.064),(.066,.057,.009),ink,'Arco superior')
   b11((.048,0,height+.005),(.069,.052,.016),graphite,'Encaixe')
  else:sight(-.068,.308,height+.012)
 else:sight(.112,.517,.08)
 cyl(h-.074,h,.019,.024,graphite,'Freio')
 for i in range(4):cyl(h-.066+i*.014,h-.062+i*.014,.019,.025,edge,'Anel')
 cyl(h,h+.001,.019,.015,ink,'Boca')
 if not pd:b11((h-.082,0,.044),(.021,.022,.071),graphite,'Alça frontal',be=.003,a=.21)
def precision():
 rifle()
 for j in range(18):b11((-.123+.015*j,0,.06),(.009,.055,.008),edge,'Trilho',be=.001)
 for j in range(12):cyl(-.204+j*.004,-.202+j*.004,.115,.041,alloy,'Anel de foco')
 for j in range(4):cyl(.409+j*.071,.416+j*.071,.019,.024,ink,'Anel do cano')
 for s in (-1,1):
  for x in [-.164,-.095,.096,.191]:
   tube('Fixação',(x,.038*s,.015),(x,.043*s,.015),.006,.006,ink,'',12)
  b11((.036,s*.041,.018),(.153,.008,.021),graphite,'Placa')
  for j in range(3):b11((.019+j*.019,s*.046,.017),(.008,.003,.013),orange,'Sinal',be=.001,a=-.39)
 for j in range(3):cyl(-.215-j*.001,-.216-j*.001,.115,.03-j*.005,['15394b','24566a','38778c'][j],'Ocular')
def blade():
 knife()
 for j in range(8):b11((-.138+j*.015,0,0),(.006,.038,.047),graphite,'Anel de couro',be=.002)
 plate('Desbaste',[(.019,.017),(.157,.015),(.217,.016),(.103,.005),(.023,.004)],.011,'45596c')
 for j in range(7):b11((.024+j*.008,0,.019),(.004,.012,.006),steel,'Dorso',be=.001)

def operator():
 enemy()
 b='Coluna';h='Cabeca';skin='b87b56'
 def skinform(n,rows,c,group):lathe(n,[(x,0,z,rx,ry) for z,x,rx,ry in rows],c,group,20)
 skinform('Camisa',[(1.009,0,.113,.184),(1.073,.006,.139,.205),(1.115,0,.124,.18),(1.24,0,.141,.201),(1.36,0,.152,.228),(1.45,-.007,.128,.248),(1.494,-.01,.096,.205),(1.54,-.012,.071,.106)],red,b)
 skinform('Colete leve',[(1.118,0,.144,.187),(1.31,.006,.165,.222),(1.425,0,.16,.208),(1.462,0,.144,.171)],'303a3c',b)
 skinform('Pescoço',[(1.489,-.012,.073,.085),(1.575,.01,.068,.077),(1.64,.009,.079,.08)],'995d43',h)
 skinform('Rosto',[(1.525,.056,.056,.054),(1.546,.041,.078,.074),(1.602,.018,.102,.093),(1.65,.008,.115,.106),(1.69,.002,.116,.106),(1.748,-.001,.121,.11),(1.802,-.01,.096,.091),(1.83,-.015,.046,.053)],skin,h)
 skinform('Barba',[(1.511,.058,.046,.055),(1.535,.049,.074,.074),(1.559,.036,.088,.085),(1.595,.018,.104,.097)],'442e28',h)
 skinform('Gorro',[(1.705,-.006,.127,.113),(1.79,-.011,.131,.121),(1.839,-.022,.11,.102),(1.873,-.043,.067,.075),(1.882,-.05,.023,.025)],'26313b',h)
 skinform('Dobra',[(1.703,-.007,.129,.121),(1.711,-.007,.136,.126),(1.757,-.009,.136,.126),(1.765,-.009,.13,.117)],'37414a',h)
 for j in range(34):
  a=j*2*pi/34
  tube('Tricô',(.136*cos(a)-.007,.126*sin(a),1.713),(.136*cos(a)-.009,.126*sin(a),1.755),.002,.002,'20282f',h,5)
 ball('Nariz',(.124,0,1.636),(.026,.018,.022),'c28661',h)
 tube('Ponte',(.116,0,1.683),(.134,0,1.637),.01,.014,skin,h)
 ball('Lábio',(.124,0,1.588),(.009,.032,.007),'945541',h)
 ball('Boca',(.132,0,1.588),(.003,.028,.002),'412c27',h)
 for s in [-1,1]:
  ball('Orelha',(.001,s*.104,1.641),(.021,.018,.036),skin,h)
  ball('Ouvido',(.01,s*.119,1.643),(.009,.004,.02),'864a39',h)
  ball('Órbita',(.111,.042*s,1.669),(.009,.026,.012),'89523c',h)
  ball('Olho',(.118,s*.04,1.667),(.005,.017,.006),'e6cfad',h)
  ball('Íris',(.123,s*.04,1.667),(.003,.005,.006),'231d1a',h)
  tube('Sobrancelha',(.122,s*.019,1.681),(.104,s*.069,1.69),.006,.004,'382e26',h)
  tube('Bigode',(.127,s*.003,1.607),(.117,s*.044,1.594),.007,.005,'4d3227',h)
  tube('Patilha',(.037,s*.097,1.706),(.05,s*.092,1.582),.012,.014,'392b26',h)
  tube('Colarinho',(.112,s*.056,1.474),(-.048,s*.09,1.535),.027,.029,'a33b41',b)
  tube('Alça',(.126,s*.114,1.401),(.037,s*.126,1.518),.033,.029,'343e40',b)
  tube('Alça',(.037,s*.126,1.518),(-.147,s*.106,1.403),.031,.028,'293233',b)
  for k in range(3):b11((.163,s*.059,1.342+k*.032),(.019,.103,.017),'4e5853','Fita',b)
  b11((.158,s*.065,1.224),(.071,.105,.142),'4b534e','Bolso',b,.012)
  b11((.19,s*.065,1.268),(.023,.109,.04),'303a39','Aba',b,.005)
  b11((.14,s*.124,1.426),(.023,.046,.032),edge,'Fivela',b)
  b11((-.166,s*.077,1.297),(.057,.146,.221),'454c49','Mochila',b,.023)
  b11((-.186,s*.077,1.352),(.033,.149,.024),red,'Faixa',b)
  b11((.054,s*.102,.519),(.13,.142,.137),'222e37','Joelheira','Joelho.'+('L' if s>0 else 'R'),.027)
  b11((0,s*.205,.979),(.132,.069,.114),'323b3f','Bolsa','Quadril',.012)
  for k in range(3):b11((.083+k*.025,s*.104,.136-k*.006),(.011,.121,.015),'455052','Cadarço','Tornozelo.'+('L' if s>0 else 'R'),.003)
 b11((.127,0,1.021),(.021,.085,.044),alloy,'Fivela','Quadril')
def gloves():
 arms()
 for s,side in [(-1,'R'),(1,'L')]:
  y=s*.212;u='Cotovelo.'+side;v='Punho.'+side
  for j in range(5):
   x=.335+j*.033;r=.069-j*.0039
   tube('Dobra',(x,y,-.04+j*.0055),(x+.019,y,-.038+j*.0055),r,r-.004,['465c62','394d56'][j%2],u,14)
  for j in range(4):ball('Nó',(.65,y+(j-1.5)*.019,.031),(.015,.01,.01),'1d242a',v)
  tube('Correia',(.513,y,-.011),(.542,y,-.008),.058,.057,black,u,16)
  b11((.528,y,.044),(.041,.052,.013),alloy,'Fivela',u,.004)
  for k in (-1,1):b11((.624,y+k*.035,.03),(.048,.004,.004),'9a8871','Costura',v,.001)
def boxset(i):
 crate(i);w,d,h=[(.88,.88,.88),(1.18,.79,.64),(.65,.63,.78)][i]
 for s in (-1,1):
  for t in (-1,1):
   for z in (.075,h-.075):
    tube('Prego',(s*(w/2-.045),t*d/2,z),(s*(w/2-.045),t*(d/2+.008),z),.011,.011,steel,'',8)
    tube('Prego',(s*w/2,t*(d/2-.046),z),(s*(w/2+.008),t*(d/2-.046),z),.011,.011,steel,'',8)
   b11((s*(w*.5-.044),t*(d*.5-.047),h-.005),(.102,.106,.024),'555959','Canto')
def tank():
 drum()
 for j in range(24):
  a=j*pi/12;x=.299*cos(a);y=.299*sin(a)
  tube('Textura',(x,y,.05),(x,y,.24),.003,.003,'803f2c','',6)
 for z in [.065,.21,.309,.593,.675,.83]:tube('Reforço',(0,0,z),(0,0,z+.007),.302,.302,graphite,'',32)
 tube('Tampa',(.165,0,.924),(.165,0,.931),.035,.035,alloy)
def fern():
 palm()
 for i in range(10):
  a=i*2.4;tube('Raiz',(0,0,.28),(.23*cos(a),.23*sin(a),.01),.072,.048,'68452e')
  ball('Coco',(.39+.18*cos(a),.18*sin(a),4.05-.12*(i%2)),(.087,.085,.133),'71582e')
def charge():
 b11((0,0,.026),(.31,.202,.048),graphite,'Bandeja',be=.009)
 for i in range(4):
  y=(i-1.5)*.046;cyl(-.143,.143,.074,.024,'8f8754','Carga',y=y)
 for x in (-.108,.108):b11((x,0,.076),(.034,.204,.063),'343e39','Fita',be=.009)
 b11((0,0,.116),(.153,.165,.033),alloy,'Controle',be=.008)
 b11((0,.046,.135),(.133,.051,.01),'163038','Visor')
 for i in range(4):
  for j in range(3):b11(((i-1.5)*.032,-.008-j*.025,.135),(.026,.021,.01),orange if i==3 else graphite,'Tecla')
 for j in range(2):
  pts=[(.062,.077,.124),(.08,.112,.14+j*.02),(.14,.099,.102),(.139,.073,.076)]
  for p,q in zip(pts,pts[1:]):tube('Cabo',p,q,.004,.004,['db4c2c','2c4848'][j])
def sitekit():
 for side in (-1,1):
  x=side*.48
  b11((x,0,.725),(.08,.075,1.45),alloy,'Coluna',be=.009)
  for z in (.12,.58,1.27):b11((x,0,z),(.104,.09,.054),ink,'Fixador')
 b11((0,0,1.355),(1.06,.088,.402),graphite,'Painel',be=.018)
 for s in (-1,1):
  b11((0,0,1.36+s*.177),(1.04,.106,.019),edge,'Moldura')
  for j in range(4):b11((s*(.31+j*.042),0,1.356),(.021,.095,.122),tan,'Indicador',a=-.36)
def kit():
 b11((0,0,0),(1,.096,1.4),'4e6871','Painel',be=.009)
 for j in range(7):b11(((j-3)*.145,0,0),(.064,.137,1.305),'58787d','Friso',be=.016)
 for s in (-1,1):
  b11((s*.46,0,0),(.067,.155,1.394),graphite,'Trava',be=.006)
  for z in [-.57,-.17,.17,.57]:b11((s*.46,0,z),(.08,.17,.036),alloy,'Dobradiça')
def grenade(sm):
 tube('Corpo',(0,0,-.067),(0,0,.057),.041,.041,'6a7a6e' if sm else '55583e','',20)
 for z in [-.058,-.01,.038]:tube('Anel',(0,0,z),(0,0,z+.012),.043,.043,'c7d8d2' if sm else 'a9a372','',20)
 b11((0,0,.068),(.048,.056,.03),graphite,'Cabeça')
 b11((.028,0,.03),(.014,.024,.116),steel,'Alavanca',a=-.33)


for n,fn in [('glock17',lambda:handgun(0)),('desert',lambda:handgun(1)),('ak47',lambda:carbine(2)),('m4a1',lambda:carbine(3)),('mp5',lambda:carbine(4)),('p90',lambda:carbine(5)),('rifle',precision),('faca',blade),('bracos',gloves),('inimigo',operator),('caixa1',lambda:boxset(0)),('caixa2',lambda:boxset(1)),('caixa3',lambda:boxset(2)),('barril',tank),('palmeira',fern),('c4',charge),('posto',sitekit),('porta',kit),('m67',lambda:grenade(False)),('m18',lambda:grenade(True))]:
 reset();fn();finish(n)
