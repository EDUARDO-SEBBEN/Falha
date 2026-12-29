from pathlib import Path
pasta=Path(__file__).resolve().parent
exec((pasta/'modelar.py').read_text('utf-8-sig').split('for n,fn in [')[0])
def fachada():
 b11((0,0,1.76),(1,.094,.105),'495660','Viga')
 b11((0,0,1.82),(1,.136,.038),'9c998a','Rufo')
 b11((0,0,.067),(1,.062,.13),'6d7777','Rodapé')
 b11((0,0,.137),(1,.071,.013),'a3a49a','Friso')
 for k in (-1,1):
  x=k*.36
  b11((x,0,1.691),(.06,.105,.14),graphite,'Console')
  tube('Pino',(x,-.06,1.681),(x,.06,1.681),.012,.012,edge)
def janela():
 b11((0,0,1.34),(.689,.052,.438),'242e34','Caixilho')
 for i in range(4):
  for j in range(2):
   b11(((i-1.5)*.163,0,1.34+(j-.5)*.198),(.146,.065,.18),['506971','435660','677b7c','324754'][(i+j)%4],'Vidro')
 b11((0,0,1.11),(.764,.14,.039),'a6a093','Peitoril')
 b11((0,0,1.586),(.781,.201,.026),'98654d','Cobertura')
 for i in range(6):b11((0,0,1.19+i*.06),(.716,.079,.009),alloy,'Grade',be=0)
def lock():
 for x in [-.246,.246]:
  tube('Barra',(x,0,.076),(x,0,1.32),.015,.015,'8c9393','',10)
  for z in [.148,.376,1.06,1.275]:b11((x,0,z),(.049,.042,.039),'5f6b6e','Luva')
  b11((x*.68,0,.525),(.189,.038,.033),'99a0a0','Trinco',a=x*.8)
  for z in [.185,.617,1.167]:
   b11((x*1.79,0,z),(.083,.036,.059),'525c62','Dobradiça')
 b11((0,0,.69),(.022,.023,1.27),ink,'Vedação')
def pipe():
 tube('Tubo',(.279,0,.021),(.279,0,1.687),.035,.035,'6a7070','',14)
 for z in (.17,.628,1.14,1.643):
  tube('Braçadeira',(.279,0,z),(.279,0,z+.038),.042,.042,'353f44')
 b11((.111,0,1.19),(.228,.138,.317),'8f9082','Painel')
 for j in range(6):b11((.11,0,1.09+.021*j),(.169,.144,.009),graphite,'Grelha',be=0)
 b11((.11,0,1.291),(.16,.148,.021),'e6af42','Alerta')
for n,fn in [('fachada',fachada),('janela',janela),('trava',lock),('duto',pipe)]:
 reset();fn();finish(n)
exec((pasta/'materiais.py').read_text('utf-8-sig').split('dims(512,1024)')[0])
dims(512,512)
cloud=noise(9,4)*.39+noise(23,9)*.24+noise(63,31)*.15+noise(156,76)*.072+noise(258,168)*.033
sky=mix(np.array([239,219,186]),np.array([56,115,160]),np.clip(Y*2.1-.94,0,1)**.68)
sky=mix(sky,np.array([254,240,217]),np.clip((cloud-.065)*1.47,0,.78)*np.clip((Y-.47)*14,0,1))
save('ceu',sky)
U=X-.5;D=Y-.5
t=(noise(10)*15+noise(111)*8+noise(222)*6)[:,:,None]
poster=np.full((H,W,3),[218,201,162],float)
poster[(Y>.16)&(Y<.85)&(abs(U)<.42)]=[39,80,92]
poster[((U-.13)**2+(D-.13)**2)<.025]=[236,149,78]
poster[(Y<.5+.12*np.sin(X*8.8))&(Y>.16)&(abs(U)<.42)]=[105,129,129]
poster[(Y<.44+.10*np.sin(X*9+2))&(Y>.16)&(abs(U)<.42)]=[176,97,67]
poster[(Y<.29+.09*np.sin(X*9+5))&(Y>.16)&(abs(U)<.42)]=[37,66,74]
save('cartaz',poster+t)
# Keep the editable character files textured as well as their real-time exports.
for name in ['inimigo','bracos']:
 f=pasta.parent/'pecas'/(name+'.blend')
 B.wm.open_mainfile(filepath=str(f));bpy.context.preferences.filepaths.save_version=0
 tex=bpy.data.images.load(str(P/'tecido.png'));tex.pack()
 for m in bpy.data.materials:
  if not m.use_nodes or m.name[4:] not in ['862b36','a33b41','395671','30475c','252f37','465c62','394d56','303a3c','37414a','26313b','4b534e']:continue
  nodes=m.node_tree.nodes;links=m.node_tree.links;bs=nodes.get('Principled BSDF')
  t=nodes.new('ShaderNodeTexImage');t.image=tex;t.location=(-820,100)
  mixnode=nodes.new('ShaderNodeMixRGB');mixnode.blend_type='MULTIPLY';mixnode.inputs[0].default_value=.76;mixnode.inputs[1].default_value=m.diffuse_color;mixnode.location=(-510,100)
  links.new(t.outputs[0],mixnode.inputs[2]);links.new(mixnode.outputs[0],bs.inputs['Base Color'])
  bump=nodes.new('ShaderNodeBump');bump.inputs['Strength'].default_value=.17;bump.inputs['Distance'].default_value=.004
  links.new(t.outputs[0],bump.inputs['Height']);links.new(bump.outputs[0],bs.inputs['Normal'])
 B.wm.save_as_mainfile(filepath=str(f),compress=True)
print("ACABAMENTO OK")

