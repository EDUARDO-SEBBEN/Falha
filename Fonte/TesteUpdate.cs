using System;
using System.IO;
using System.IO.Compression;
partial class Falha{
 void CheckUpdate(){
  menu=true;page=0;
  string root=Path.Combine(Path.GetTempPath(),"falha-test-"+Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(root);
  try{
   string hash=new string('0',64);
   Assert(!BuildInfo.Read(VersionName+"|"+hash+"|1").Newer,"mesma versão");
   Assert(!BuildInfo.Read("0.9.0|"+hash+"|1").Newer,"antiga");
   var info=BuildInfo.Read("0.20.0|"+hash+"|14400000");Assert(info.Newer,"nova");
   offered=info;status="Versão "+info.version+" disponível";Render("atualizar.png");ClickPanel(1040,540);Assert(later,"adiar");Render("adiar.png");
   ClickPanel(907,682);Assert(!later,"reabrir");installing=true;percent=56;status="Baixando";Render("baixando.png");installing=false;
   string zip=Path.Combine(root,"teste.zip"),dest=Path.Combine(root,"teste");
   using(var f=File.Create(zip))using(var z=new ZipArchive(f,ZipArchiveMode.Create))using(var w=new StreamWriter(z.CreateEntry("../escape").Open()))w.Write("teste");
   info.size=new FileInfo(zip).Length;bool rejected=false;
   try{Unpack(zip,dest,info);}catch(InvalidDataException){rejected=true;}Assert(rejected&&!Directory.Exists(dest),"hash alterado");
   info.hash=HashFile(zip);rejected=false;
   try{Unpack(zip,dest,info);}catch(InvalidDataException){rejected=true;}Assert(rejected&&!File.Exists(Path.Combine(root,"escape")),"caminho inseguro");
   var args=Environment.GetCommandLineArgs();
   if(args.Length>2){
    string src=args[2];var release=BuildInfo.Read(File.ReadAllText(Path.Combine(src,"estavel.txt")));
    string marker=Path.Combine(root,"canal.txt");File.WriteAllText(marker,"A");
    Unpack(Path.Combine(src,"Atualizacao.zip"),dest,release);Activate(root,"A",dest);
    Assert(File.ReadAllText(marker)=="B"&&File.Exists(Path.Combine(root,"B","Jogo.exe")),"troca");
   }
  }finally{Directory.Delete(root,true);}
 }
}
