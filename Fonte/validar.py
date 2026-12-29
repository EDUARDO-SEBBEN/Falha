from pathlib import Path
import json,struct
root=Path(__file__).resolve().parent.parent
lines=[]
for f in sorted((root/'pecas').glob('*.glb')):
 b=f.read_bytes();magic,ver,length,n=struct.unpack_from('<4sIII',b)
 assert magic==b'glTF' and ver==2 and length==len(b)
 g=json.loads(b[20:20+n])
 primitives=[p for m in g['meshes'] for p in m['primitives']]
 assert all('TEXCOORD_0' in p['attributes'] for p in primitives)
 bones=sum(len(s['joints']) for s in g.get('skins',[]))
 if f.stem in ['bracos','inimigo']:
  assert bones>=26 and all({'JOINTS_0','WEIGHTS_0'}<=p['attributes'].keys() for p in primitives)
 if f.stem=='rifle':assert {'Ferrolho','Pente'}<=set(o.get('name','') for o in g['nodes'])
 assert (root/'renders'/(f.stem+'.png')).exists()
 tris=sum(g['accessors'][p['indices']]['count']//3 for p in primitives)
 lines.append(f'{f.name} | {tris} triângulos | {bones} ossos | UV0 OK')
assert len(lines)==24
print(*lines,sep='\n');(root/'validacao.txt').write_text('\n'.join(lines),encoding='utf-8-sig')

