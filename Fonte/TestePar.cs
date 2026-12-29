using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;
partial class Falha{
 [DllImport("opengl32")]static extern void glFinish();
 void PairTest(bool serve){
  var timer=Stopwatch.StartNew();
  OpenLan();
  bool vpn=Environment.GetCommandLineArgs().Contains("--radmin");
  if(vpn)Assert(UsingRadmin,"Radmin VPN desconectado");else adapter=adapters.Count-1;
  nick=serve?"Azul":"Laranja";
  if(serve){
   requested=1;HostLan();Assert(host,"teste host");
   File.WriteAllText("codigo-local.txt",pin);
  }else{
   requested=0;roomIP=LocalIp;pin=File.ReadAllText("codigo-local.txt").Trim();JoinLan();
  }
  bool bought=false,fired=false,painted=false;
  while(timer.Elapsed.TotalSeconds<42){
   NetworkStep(.012);
   Assert(online,"par "+notice);
   if(serve&&!Lan&&BothTeams())StartLan();
   if(Lan){
    if(!bought){Buy(2);bought=true;}
    if(serve)TickGame(.012);else StepGuest(.012);
    if(!serve&&elapsed>15.1&&!fired){
     shop=false;keys.Add(Keys.W);me.a=-Math.PI/2;tap=true;fired=true;
    }
    if(elapsed>15.6&&!painted){
     shop=false;
     Assert(all[0].ammo[2]==29&&all[0].y<30.35&&all[4].gun==2,"controles entre processos");
     Render(serve?"host.png":"convidado.png");painted=true;
    }
    if(elapsed>(serve?16.6:16.1)){
     if(!serve){while(online&&timer.Elapsed.TotalSeconds<42){NetworkStep(.01);Thread.Sleep(5);}}
     Assert(painted,"captura");LeaveLan();return;
    }
    if(elapsed>15&&((int)(elapsed*1000))%3==0)Render();
   }
   Thread.Sleep(5);
  }
  throw new TimeoutException("teste par");
 }
 void MapPerf(System.Collections.Generic.List<Falha> users){
  var lines=new System.Collections.Generic.List<string>();keys.Clear();shop=false;
  me.x=5.5;me.y=12.1;me.a=Math.PI/2;all[4].x=5.5;all[4].y=17.5;
  var original=ClientSize;
  foreach(int width in new[]{1152,1920}){
  ClientSize=new System.Drawing.Size(width,width*9/16);
  for(int trial=0;trial<3;trial++){
   bool smoke=trial!=0;detail=trial!=2;effects.Clear();
   if(smoke){var e=new Effect{x=5.5,y=14.72,owner=me};Bloom(e);e.life=10;effects.Add(e);}
   double[] ms=new double[100];var w=Stopwatch.StartNew();
   for(int i=-10;i<100;i++){
    double start=w.Elapsed.TotalMilliseconds;
    TickGame(.01);NetworkStep(.01);Render();glFinish();
    if(i>=0)ms[i]=w.Elapsed.TotalMilliseconds-start;
    foreach(var u in users)u.NetworkStep(.01);
   }
   Array.Sort(ms);
   lines.Add((detail?"Alto":"Baixo")+" | Terminal 4x4 local "+(smoke?"com smoke":"sem smoke")+" | "+vw+"x"+vh+" | média "+ms.Average().ToString("F2")+" ms | p95 "+ms[94].ToString("F2")+" ms");
  }
  }detail=true;ClientSize=original;File.WriteAllLines("terminal-lan.txt",lines);
 }
}
