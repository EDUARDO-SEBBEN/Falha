using System;
using System.IO;
using System.Windows.Forms;
partial class Falha {
 void CheckSeven(){
 StartGame(0);Buy(1);Buy(2);Assert(me.primary==2&&me.pistol==1&&money==1050,"slots");
 shop=false;elapsed=17;WheelSelect(1);Assert(me.gun==1,"scroll secondary");WheelSelect(1);Assert(me.gun==7,"scroll knife");
 me.swap=0;Render("faca.png");WheelSelect(-1);Assert(me.gun==1,"reverse");
 Assert(SprintWeight(7)>SprintWeight(1)&&SprintWeight(1)>SprintWeight(2)&&SprintWeight(2)>SprintWeight(6),"speed");
 StartGame(0);Buy(2);Win(0,"teste");ResetRound();Assert(Price(3)==1380,"crédito de 55%");
 StartGame(0);Buy(11);Assert(me.gun==6&&money==400,"sniper");shop=false;elapsed=18;me.a=-2;Render("rifle.png");me.zoom=1;Render("scope.png");me.zoom=0;me.reload=1.31;Render("pente.png");me.reload=0;elapsed=8;shop=true;Buy(2);Assert(money==1600,"troca AWP");
 Practice();me.gun=2;me.cool=0;tap=true;fire=false;Trigger(me,.01);Assert(me.ammo[2]==29,"tap");
 for(int i=0;i<100;i++){me.cool-=.01;Trigger(me,.01);}Assert(me.ammo[2]==29,"no repetition");
 fire=true;tap=true;for(int i=0;i<13;i++){me.cool-=.01;Trigger(me,.01);}Assert(me.ammo[2]==28,"clique curto 130ms");for(int i=0;i<100;i++){me.cool-=.01;Trigger(me,.01);}
 Assert(me.ammo[2]<26&&me.heat>1,"spray");fire=false;
 me.gun=7;me.cool=0;me.a=-PI/2;all[4].x=me.x;all[4].y=me.y-.6;Slash(me);Assert(all[4].hp<100,"knife damage");
 StartGame(1);shop=false;elapsed=18;me.x=1.92;me.y=11.5;me.a=PI;
 for(int i=0;i<68;i++)Trace(me,-1,0,.14*Math.Sin(i),.92);
 Assert(marks.Count==60&&marks[0].face!=null,"decals");
 StepChips(2);Render("parede.png");
 me.y=12.5;for(int j=0;j<10;j++)Trace(me,-1,.012*j,.044*j,.92);
 StepChips(2);Render("tijolos.png");
 Assert(marks.Count==60,"fila cheia");
 Assert(probes.Length==9801&&gi.Length==768*768*3&&heightMap.Length==262144,"dados iluminação");
 Assert(System.Linq.Enumerable.Any(walls,f=>Depth(f,.5,.44)<-.014),"deslocamento real");
 Assert(Sun(4.5,6.25,.02),"luz pelo vão");Assert(!Sun(5.5,6.25,.02),"sombra do teto");me.x=5.5;me.y=6.96;me.a=-2.76;Render("luz.png");
 me.x=5.4;me.y=12.4;me.a=-PI/2;me.pitch=0;all[0].x=5.45;all[0].y=10.45;all[0].a=PI/2;Render("agente.png");
 me.x=5.35;me.y=6.76;me.pitch=.06;me.a=-2.68;Render("feixes.png");me.pitch=0;
 me.x=5.4;me.y=12.4;me.a=-PI/2;var sw=System.Diagnostics.Stopwatch.StartNew();
 for(int f=0;f<12;f++)Render();
 sw.Stop();File.WriteAllText("tempo.txt",sw.Elapsed.TotalMilliseconds/12+" ms / quadro no diagnóstico oculto");
 ClientSize=new System.Drawing.Size(1024,768);Render("4x3.png");Assert(vw==1024&&vh==768,"4x3");
 ClientSize=new System.Drawing.Size(1344,576);Render("wide.png");Assert(vw==1344&&vh==576,"wide");ClientSize=new System.Drawing.Size(1152,648);
 }
}



