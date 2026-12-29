from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import hashlib, shutil, re
r=Path(__file__).resolve().parent
d=r/'dist'
d.mkdir(exist_ok=True)
v=(r/'VERSAO').read_text('utf-8-sig').strip()
assert re.fullmatch(r'[0-9]{1,4}\.[0-9]{1,4}\.[0-9]{1,4}',v)
assert 'VersionName="'+v+'"' in (r/'Fonte/Atualizacao.cs').read_text('utf-8-sig')
def archive(name):return ZipFile(d/name,'w',ZIP_DEFLATED,compresslevel=5)
def game(z,prefix):
 z.write(r/'Jogo.exe',prefix+'Jogo.exe')
 z.writestr(prefix+'versao.txt',v)
 for f in sorted((r/'dados').iterdir()):
  if f.suffix in ('.rgb','.bin'):z.write(f,prefix+'dados/'+f.name)
with archive('Atualizacao.zip') as z:game(z,'')
f=d/'Atualizacao.zip'
(d/'estavel.txt').write_text(f'{v}|{hashlib.sha256(f.read_bytes()).hexdigest()}|{f.stat().st_size}\n',encoding='ascii')
with archive('Falha_Windows.zip') as z:
 z.write(r/'Falha.exe','Falha.exe')
 z.writestr('canal.txt','A')
 z.write(r/'JOGAR_LAN.txt','JOGAR_LAN.txt')
 game(z,'A/')
with archive('Falha_Completo.zip') as z:
 for name in ['VERSAO','JOGAR_LAN.txt','LEIA-ME.txt','TESTES.txt','README.md','Terminal.blend','compilar.ps1','empacotar.py','Falha.exe']:
  z.write(r/name,name)
 z.writestr('canal.txt','A')
 game(z,'A/')
 for folder in ['Fonte','Launcher','dados','pecas','renders','Imagens','.github']:
  for f in sorted((r/folder).rglob('*')):
   if f.is_file() and f.suffix not in ['.blend1','.pyc']:z.write(f,f.relative_to(r))
for name in ['Atualizacao.zip','Falha_Windows.zip','Falha_Completo.zip']:
 with ZipFile(d/name) as z:assert z.testzip()==None
 print(name,(d/name).stat().st_size)

