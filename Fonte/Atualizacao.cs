using System;
using System.Net;
using System.Threading;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Windows.Forms;
partial class Falha {
 const string Releases="https://github.com/EDUARDO-SEBBEN/Falha/releases/";
 const string VersionName="0.16.0";
 class BuildInfo {
  public string version,hash;public long size;
  public static BuildInfo Read(string text){
   string[] s=text.Trim().Split('|');long n;
   if(s.Length!=3||!Regex.IsMatch(s[0],@"\A\d{1,4}\.\d{1,4}\.\d{1,4}\z")||!Regex.IsMatch(s[1],@"\A[a-fA-F0-9]{64}\z")||
      !long.TryParse(s[2],out n)||n<1||n>300000000)throw new InvalidDataException();
   return new BuildInfo{version=s[0],hash=s[1],size=n};
  }
  public bool Newer {get{return new Version(version)>new Version(VersionName);}}
 }
 volatile BuildInfo offered;
 volatile string status="Verificar versão";
 volatile bool checking,installing,readyToExit;
 volatile int percent;
 bool later;
 DateTime nextCheck;
 static string HashFile(string f){
  using(var h=SHA256.Create())using(var input=File.OpenRead(f))return BitConverter.ToString(h.ComputeHash(input)).Replace("-","");
 }
 void Fetch(string suffix,Stream output,long length,bool report){
  ServicePointManager.SecurityProtocol|=(SecurityProtocolType)3072;
  Uri url=new Uri(Releases+suffix);
  for(int pass=0;pass<6;pass++){
   if(url.Scheme!="https"||!url.IsDefaultPort||!(url.Host=="github.com"||url.Host=="release-assets.githubusercontent.com"||url.Host=="objects.githubusercontent.com"))throw new InvalidDataException();
   var req=(HttpWebRequest)WebRequest.Create(url);
   req.AllowAutoRedirect=false;req.UserAgent="Falha-Windows/"+VersionName;req.Timeout=report?30000:8000;req.ReadWriteTimeout=req.Timeout;
   using(var res=(HttpWebResponse)req.GetResponse()){
    if((int)res.StatusCode>=300&&(int)res.StatusCode<400){url=new Uri(url,res.Headers["Location"]);continue;}
    if(res.StatusCode!=HttpStatusCode.OK||res.ContentLength>length)throw new InvalidDataException();
    using(var stream=res.GetResponseStream()){
     byte[] buf=new byte[65536];long total=0;int n;
     while((n=stream.Read(buf,0,buf.Length))>0){
      total+=n;if(total>length)throw new InvalidDataException();
      output.Write(buf,0,n);if(report)percent=(int)(total*90/length);
     }
     if(report&&total!=length)throw new InvalidDataException();
     return;
    }
   }
  }
  throw new WebException();
 }
 void CheckChannel(){
  if(test||checking||installing)return;
  nextCheck=DateTime.UtcNow.AddMinutes(30);checking=true;status="Consultando GitHub…";
  ThreadPool.QueueUserWorkItem(delegate{
   try{
    using(var mem=new MemoryStream()){
     Fetch("latest/download/estavel.txt",mem,256,false);
     var item=BuildInfo.Read(Encoding.UTF8.GetString(mem.ToArray()).TrimStart('\uFEFF'));
     if(item.Newer){if(offered==null||offered.version!=item.version)later=false;offered=item;status="Versão "+item.version+" disponível";}
     else{offered=null;status="Jogo atualizado";}
    }
   }catch{status="Sem conexão com o canal";}
   finally{checking=false;}
  });
 }
 static void Unpack(string zip,string dir,BuildInfo info){
  if(new FileInfo(zip).Length!=info.size||!HashFile(zip).Equals(info.hash,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
  using(var input=File.OpenRead(zip))using(var archive=new ZipArchive(input,ZipArchiveMode.Read)){
   long total=0;
   if(archive.Entries.Count>2000)throw new InvalidDataException();
   Directory.CreateDirectory(Path.Combine(dir,"dados"));
   foreach(var e in archive.Entries){
    string name=e.FullName.Replace('\\','/');
    if(name=="dados/")continue;
    if(!Regex.IsMatch(name,@"\A(Jogo\.exe|versao\.txt|dados/[a-zA-Z0-9_-]+\.(bin|rgb))\z")||
       e.Length<=0||(total+=e.Length)>850000000)throw new InvalidDataException();
    using(var src=e.Open())using(var dest=new FileStream(Path.Combine(dir,name),FileMode.CreateNew,FileAccess.Write)){
     byte[] bytes=new byte[65536];int n;
     while((n=src.Read(bytes,0,bytes.Length))>0){if(dest.Length+n>e.Length)throw new InvalidDataException();dest.Write(bytes,0,n);}
     if(dest.Length!=e.Length)throw new InvalidDataException();
    }
   }
  }
  if(File.ReadAllText(Path.Combine(dir,"versao.txt")).Trim()!=info.version||!File.Exists(Path.Combine(dir,"Jogo.exe"))||!File.Exists(Path.Combine(dir,"dados","ak47.bin")))throw new InvalidDataException();
 }
 static void Activate(string root,string current,string dir){
  string slot=current=="A"?"B":"A",dest=Path.Combine(root,slot),marker=Path.Combine(root,"canal.txt");
  if(Directory.Exists(dest)){
   if(!File.Exists(Path.Combine(dest,"versao.txt"))||!File.Exists(Path.Combine(dest,"Jogo.exe")))throw new IOException();
   Directory.Move(dest,Path.Combine(root,"anterior-"+Guid.NewGuid().ToString("N")));
  }
  Directory.Move(dir,dest);
  string temp=marker+Guid.NewGuid().ToString("N");File.WriteAllText(temp,slot);
  if(File.Exists(marker))File.Replace(temp,marker,null);else File.Move(temp,marker);
 }
 void InstallChannel(){
  if(!menu||online||installing||checking||offered==null||test)return;
  var item=offered;installing=true;percent=0;status="Baixando";
  ThreadPool.QueueUserWorkItem(delegate{
   var current=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
   string root=current.Parent.FullName,stage=Path.Combine(root,".falha-"+Guid.NewGuid().ToString("N"));
   try{
    if((current.Name!="A"&&current.Name!="B")||!File.Exists(Path.Combine(root,"Falha.exe")))throw new IOException();
    using(var guard=new FileStream(Path.Combine(root,"atualizacao.lock"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None)){
     if(File.ReadAllText(Path.Combine(root,"canal.txt")).Trim()!=current.Name)throw new IOException();
     Directory.CreateDirectory(stage);
     string zip=Path.Combine(stage,"pacote.zip"),unpacked=Path.Combine(stage,"jogo");
     using(var output=File.Create(zip))Fetch("download/v"+item.version+"/Atualizacao.zip",output,item.size,true);
     status="Verificando";Unpack(zip,unpacked,item);percent=95;status="Testando inicialização";
     using(var p=Process.Start(new ProcessStartInfo(Path.Combine(unpacked,"Jogo.exe"),"--test-start"){WorkingDirectory=unpacked,UseShellExecute=false,CreateNoWindow=true})){
      if(!p.WaitForExit(60000)||p.ExitCode!=0)throw new InvalidDataException();
     }
     Activate(root,current.Name,unpacked);percent=100;status="Reiniciando";readyToExit=true;
    }
   }catch(Exception ex){
    status=ex is InvalidDataException?"Pacote recusado":ex is WebException?"Download interrompido":"Não foi possível instalar";
    installing=false;later=true;
   }finally{try{if(Directory.Exists(stage))Directory.Delete(stage,true);}catch{}}
  });
 }
 void ChannelLoop(){
  if(readyToExit){
   try{
    string root=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).Parent.FullName;
    Process.Start(new ProcessStartInfo(Path.Combine(root,"Falha.exe"),"--retomar "+Process.GetCurrentProcess().Id){WorkingDirectory=root,UseShellExecute=false});Close();
   }catch{readyToExit=false;installing=false;status="Reabra Falha.exe";offered=null;}
  }else if(menu&&page==0&&!online&&DateTime.UtcNow>=nextCheck)CheckChannel();
 }
 void ChannelUI(){
  if(!menu||page!=0)return;
  var item=offered;
  if(installing){
   actions.Clear();Rect(0,0,1280,720,0x041219,202);Rect(336,245,608,213,panel);
   Txt("ATUALIZANDO   /   FALHA",378,282,20,mint);Txt(status+"    "+percent+"%",378,332,24);
   Rect(378,398,520,7,dark);Rect(378,398,520*percent/100,7,mint);return;
  }
  Txt(status,605,675,15,dim);
  if(!checking)Btn(859,668,188,36,item==null?"VERIFICAR":later?"ATUALIZAR":"NOVA VERSÃO",()=>{if(item==null)CheckChannel();else later=false;},item==null?0:2,14);
  if(item==null||later||checking)return;
  Rect(650,348,544,249,dark,248);Rect(650,348,5,249,mint);
  Txt("ATUALIZAÇÃO DISPONÍVEL",678,369,16,mint);
  Txt("FALHA   /   "+item.version,677,397,30);
  Txt((item.size/1048576.0).ToString("0.0")+" MB    •    O jogo reinicia após a instalação.",679,452,17,white);
  Btn(678,512,265,56,"ATUALIZAR AGORA",InstallChannel,2,17);
  Btn(957,512,209,56,"MAIS TARDE",()=>later=true);
 }
}
