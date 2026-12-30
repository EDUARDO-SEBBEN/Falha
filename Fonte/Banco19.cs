#if PERF19
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Falha {
 public static void Measure19(){
 SetProcessDPIAware();Application.EnableVisualStyles();
 AppDomain.MonitoringIsEnabled=true;
 using(var f=new Falha(true)){ f.Setup(); f.Trial19(); }
 }
 void Trial19(){
 var group=new List<Falha>();BackHome();OpenLan();adapter=adapters.Count-1;nick="Anfitriao";requested=0;HostLan();
 for(int i=1;i<4;i++){group.Add(ConnectTest(i,pin));Exchange(group,14);}
 StartLan();Exchange(group);Assert(live&&group.All(g=>g.live),"live");shop=false;elapsed=22;detail=true;debug=false;
 ClientSize=new System.Drawing.Size(1152,648);map[5,15]=0;
 File.WriteAllText("bench19.txt","");var w=Stopwatch.StartNew();
 foreach(int mode in new[]{0,1,2,3}){
 effects.Clear();for(int j=0;j<Math.Min(mode,2);j++){var e=new Effect{x=5.5,y=13.8+j,owner=me};Bloom(e);e.life=10;effects.Add(e);}
 const int n=150;double[] ms=new double[n];double sim=0,net=0;long mem=0;int gc=0;
 for(int i=-20;i<n;i++){
 if(i==0){gc=GC.CollectionCount(0);mem=AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize;}
 double start=w.Elapsed.TotalMilliseconds;
 foreach(var p in all)if(p.hp>0){p.x=5.5+.26*Math.Sin(.06*i+p.id)+.22*p.id;p.y=p==me?11:14+p.side*2+p.id;p.a=(p==me?1:-1)*Math.PI/2+.08*Math.Cos(.06*i);p.bob=.12*i;}
 if(mode==3&&i%14==0)Pierce(me,0,1,0,8);
 TickGame(.01);double t=w.Elapsed.TotalMilliseconds;
 foreach(var g in group)g.NetworkStep(.01);NetworkStep(.01);double u=w.Elapsed.TotalMilliseconds;
 Render();glFinish();if(i>=0){sim+=t-start;net+=u-t;ms[i]=w.Elapsed.TotalMilliseconds-start;}
 }
 Assert(live&&group.All(g=>g.live),"connected");Array.Sort(ms);
 File.AppendAllText("bench19.txt",String.Format("{0} avg {1:F2} p95 {2:F2} max {3:F2} sim {4:F3} net {5:F3} bytes {6} GC {7}\n",mode,ms.Average(),ms[142],ms[149],sim/n,net/n,(AppDomain.CurrentDomain.MonitoringTotalAllocatedMemorySize-mem)/n,GC.CollectionCount(0)-gc));Render("cmp"+mode+".png");
 }
 var guest=group.First(g=>g.team!=team);
 Damage(me,all[guest.localSeat],300,false);Damage(all[guest.localSeat],all[1],300,false);Exchange(group);
 for(int i=0;i<110;i++){StepSpectator(.01);guest.StepGuest(.01);}
 Assert(Viewpoint()==all[1]&&guest.Viewpoint()==guest.all[5],"2v2 automatico");
 for(int i=0;i<25;i++){
  all[1].x=5+i*.02;all[5].x=5-i*.02;
  foreach(var g in group){g.me.a=.01*i;g.NetworkStep(.02);}
  NetworkStep(.02);StepSpectator(.02);guest.StepGuest(.02);Render();
 }
 Exchange(group);
 Assert(Math.Abs(guest.Viewpoint().x-4.52)<.001&&Math.Abs(guest.Viewpoint().a-.24)<.001&&Math.Abs(lastView.x-5.48)<.03,"seguir 2v2");
 File.AppendAllText("bench19.txt","2v2 OK\n");
 foreach(var g in group){g.LeaveLan();g.Dispose();}LeaveLan();
 }
}
class BenchEntry{[STAThread]static void Main(){try{Falha.Measure19();}catch(Exception e){File.WriteAllText("bencherr.txt",e.ToString());Environment.ExitCode=1;}}}

#endif
