using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
class Inicio {
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static bool Boot(string slot,bool test){
  string dir=Path.Combine(root,slot);
  try {
   string ready=Guid.NewGuid().ToString("N");
   using(var ok=new EventWaitHandle(false,EventResetMode.ManualReset,"Local\\Falha"+ready)){
    var info=new ProcessStartInfo(Path.Combine(dir,"Jogo.exe"),(test?"--test-start ":"--inicio ")+ready){WorkingDirectory=dir,UseShellExecute=false};
    using(var game=Process.Start(info)){
     for(int i=0;i<300;i++){
      if(ok.WaitOne(150))return !test||(game.WaitForExit(10000)&&game.ExitCode==0);
      if(game.HasExited)return false;
     }
     return !game.HasExited&&!test;
    }
   }
  } catch {return false;}
 }
 [STAThread]static int Main(string[] args){
  bool test=args.Length>0&&args[0]=="--test-start";
  try{
   if(args.Length==2&&args[0]=="--retomar"){
    int id=int.Parse(args[1]);try{using(var p=Process.GetProcessById(id))if(!p.WaitForExit(30000))throw new TimeoutException();}catch(ArgumentException){}
   }
   string marker=Path.Combine(root,"canal.txt");
   string slot=File.Exists(marker)&&File.ReadAllText(marker).Trim()=="B"?"B":"A";
   if(Boot(slot,test))return 0;
   string anterior=slot=="A"?"B":"A";
   if(Boot(anterior,test)){
    File.WriteAllText(marker,anterior);
    if(!test)MessageBox.Show("A versão selecionada falhou ao iniciar. Recuperamos a instalação anterior.","FALHA");return 0;
   }
  }catch{}
  if(!test)MessageBox.Show("Falha ao iniciar. Extraia o pacote completo para uma pasta gravável.","FALHA");
  return 1;
 }
}
