using System;
using System.Linq;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Falha{
 void Exchange(List<Falha> group,int frames=10){
  for(int k=0;k<frames;k++){
   foreach(var f in group)if(f.online)f.NetworkStep(.02);
   NetworkStep(.02);
   System.Threading.Thread.Sleep(1);
  }
 }
 Falha ConnectTest(int seat,string code){
  var c=new Falha(true);for(int j=0;j<8;j++)c.pulses[j]=new Pulse();c.Interfaces();c.nick="Pessoa"+seat;c.requested=seat%2;
  Assert(c.ParseInvite("FALHA 0.18.0  |  LAN  |  IPv4 127.0.0.1  |  Código "+code)&&c.pin==code&&c.roomIP=="127.0.0.1","colar convite");c.JoinLan();return c;
 }
 void CheckLan(){
  var ip=System.Net.IPAddress.Parse("26.10.20.30");
  Assert(Radmin("Ethernet","Famatech Radmin VPN Ethernet Adapter",ip)&&!Radmin("Ethernet","Generic",ip),"adaptador VPN");
  var vpn=new Address{ip=ip,mask=System.Net.IPAddress.Parse("255.0.0.0"),vpn=true};
  Assert(SameLan(System.Net.IPAddress.Parse("26.220.99.1"),vpn)&&!SameLan(System.Net.IPAddress.Parse("27.0.0.1"),vpn),"faixa VPN");
  vpn.vpn=false;Assert(!SameLan(ip,vpn),"26 somente na VPN");
  var group=new List<Falha>();
  try{
   BackHome();OpenLan();adapter=adapters.Count-1;nick="Anfitriao";requested=0;Render("lan.png");
   HostLan();Assert(host,"host "+notice);StartLan();Assert(!live,"sala vazia");
   var wrong=ConnectTest(1,"000000");group.Add(wrong);Exchange(group,24);
   Assert(!wrong.online&&roster.Count(n=>n!=null)==1,"codigo errado");group.Remove(wrong);wrong.Dispose();
   var c=ConnectTest(1,pin);group.Add(c);Exchange(group,24);
   Assert(c.localSeat==4&&BothTeams(),"entrada "+c.notice);
   c.peers[0].Send(Packet(3,w=>{}));Exchange(group);Assert(c.localSeat==1&&!BothTeams(),"troca de time");
   c.peers[0].Send(Packet(3,w=>{}));Exchange(group);Assert(c.localSeat==4,"volta");
   StartLan();Exchange(group);
   Assert(Lan&&c.Guest&&all.Count(u=>u.hp>0)==2&&c.all.Count(u=>u.hp>0)==2,"1x1 "+c.notice);
   Assert(carrier==me&&c.carrier==c.all[0],"C4 sincronizada");Assert(clock==70&&c.clock==70,"tempo LAN");
   c.Buy(11);Exchange(group);Assert(c.money==400&&c.me.gun==6,"AWP");
   c.Request(59);c.Request(59);Exchange(group);
   Assert(c.money==4000&&c.me.primary<0,"venda única");
   c.Buy(1);Exchange(group);c.Request(26);Exchange(group);
   Assert(c.me.pistol==-1&&c.me.gun==7&&c.loot.Count==1,"drop pistola");
   c.Request(27);Exchange(group);Assert(c.me.gun==1&&c.me.refunds==0,"recuperar pistola");
   c.Buy(0);Exchange(group);Assert(c.money==3752,"troca usada");
   all[4].pilot.cash=4000;Exchange(group);
   c.Buy(2);c.Buy(7);c.Buy(10);Exchange(group);
   Assert(c.me.primary==2&&c.me.kit&&c.me.smoke&&c.money==900&&money==4000,"loja por pessoa "+c.money);
   elapsed=21;shop=false;Exchange(group);c.keys.Add(Keys.W);Exchange(group);
   double y=c.me.y;
   for(int k=0;k<40;k++)TickGame(.01);
   c.keys.Clear();Exchange(group);Assert(c.me.y>y+.2&&Math.Abs(c.me.y-all[4].y)<.001,"movimento");
   c.Request(20);Exchange(group);TickGame(.01);Exchange(group);Assert(c.me.z>0,"pulo");
   for(int k=0;k<100;k++)TickGame(.01);
   c.Throw(true);Exchange(group);Assert(effects.Count==1&&c.effects.Count==1,"granada");
   for(int k=0;k<49;k++)TickGame(.01);Exchange(group);
   Assert(c.me.throwTime>0&&c.me.tossSmoke&&Math.Abs(c.effects[0].z-effects[0].z)<.01&&c.effects[0].angle>0,"voo LAN");
   for(int k=49;k<140;k++)TickGame(.01);Exchange(group);
   Assert(c.effects[0].cloud!=null,"smoke sincronizada");
   me.x=5.5;me.y=10.5;all[4].x=5.5;all[4].y=9.7;
   all[4].vx=all[4].vy=0;c.me.a=Math.PI/2;c.me.pitch=-.23;c.tap=true;Exchange(group);
   TickGame(.01);Exchange(group);
   Assert(me.hp<100&&c.hitZone!=Zone.None&&c.hitAmount==100-me.hp&&c.me.ammo[2]==29&&c.all[0].hp==me.hp&&c.totals[4].damage>0,"tiro remoto "+me.hp+" "+c.notice);
   c.Request(21);Exchange(group);TickGame(.01);Exchange(group);Assert(c.me.reload>0,"recarga");
   c.Equip(7);Exchange(group);Assert(c.me.gun==7,"equipar faca");
   c.Equip(2);Exchange(group);Assert(c.me.gun==2,"equipar fuzil");
   Use(me,5,true);Exchange(group);Assert(c.bomb!=null&&c.fuse==45,"bomba");
   c.mixer=new Mixer(true);c.Request(25);c.keys.Add(Keys.E);Exchange(group);
   for(int k=0;k<52;k++)TickGame(.01);Exchange(group);
   Assert(c.mixer.Count17(15)==1&&c.mixer.Count17(17)==1,"clique único na LAN");
   c.keys.Clear();Exchange(group);TickGame(.01);Exchange(group);
   Assert(c.me.use==0&&c.mixer.Count17(15)==1&&c.mixer.Count17(17)==0,"fake LAN");
   c.keys.Add(Keys.E);Exchange(group);for(int k=0;k<402;k++)TickGame(.01);Exchange(group);
   Assert(c.mixer.Count17(19)==1&&c.mixer.Count17(3)==0,"fim LAN");c.mixer.Dispose();c.mixer=null;Assert(c.score[1]==1&&c.finish>0&&c.totals[4].defuse==1,"desarme "+c.notice);
   for(int k=0;k<410;k++)TickGame(.01);Exchange(group);
   Assert(c.round==2&&c.me.kit&&c.money==4200&&c.shop,"rodada e saldo "+c.money);
   Buy(11);shop=false;elapsed=16;all[4].x=me.x=5.5;me.y=all[4].y=14.4;me.a=Math.PI/2;
   TickGame(.01);Assert(map[5,15]==4,"porta fechada");
   Exchange(group);c.Request(25);Exchange(group);Assert(c.map[5,15]==0,"abrir porta");
   me.y=15.5;c.Request(25);Exchange(group);Assert(map[5,15]==0,"evitar esmagamento");
   me.y=14.4;c.Request(25);Exchange(group);Assert(map[5,15]==4,"fechar porta");
   me.ammo[6]=3;Interact(me,26);Exchange(group);Assert(c.loot.Count==1&&me.primary<0,"drop AWP");
   Render("drop.png");c.Request(27);Exchange(group);Interact(me,27);
   Assert(c.me.gun==6&&c.me.ammo[6]==3&&me.primary==2&&loot.Count==0,"troca sem duplicar");
   c.Request(59);Exchange(group);Assert(c.me.primary==6,"venda bloqueada");
   string who=c.nick;
   for(int n=2;n<=12;n++){Win(1,"teste");Exchange(group);TickGame(4.1);Exchange(group);}
   Assert(c.carrier==c.me&&carrier==all[0],"troca C4");Assert(round==13&&team==1&&c.team==0&&roster[0]==who&&c.me.side==0&&c.totals[0].defuse==1&&c.score[0]==12&&c.money==10000&&!c.me.kit,"virada");
   for(int n=13;n<=17;n++){Win(0,"teste");Exchange(group);if(n<17){TickGame(4.1);Exchange(group);}}
   Assert(c.FinalLan&&c.score[0]==17&&round==17,"vitória antecipada");
   TickGame(8.1);Exchange(group);Assert(online&&!live&&c.online&&!c.live,"revanche");
   StartLan();Exchange(group);
   for(int n=1;n<=24;n++){Win(0,"teste");Exchange(group);if(n<24){TickGame(4.1);Exchange(group);}}
   Assert(c.round==24&&c.FinalLan&&c.FinalText().Contains("EMPATE"),"limite");
   TickGame(8.1);Exchange(group);StartLan();Exchange(group);
   Assert(c.round==1&&score.Sum()==0,"reiniciar");
   c.LeaveLan();Exchange(group);Assert(!online,"sair sem adversario");c.Dispose();group.Clear();
   OpenLan();adapter=adapters.Count-1;requested=0;HostLan();Assert(host,"reabrir "+notice);
   for(int i=1;i<8;i++)group.Add(ConnectTest(i,pin));
   Exchange(group,40);Assert(roster.All(n=>n!=null)&&group.All(q=>q.localSeat>=0),"quatro contra quatro");
   Render("sala.png");StartLan();Exchange(group);
   Assert(group.All(q=>q.Guest&&q.all.All(u=>u.hp>0)),"8 participantes");
   shop=false;elapsed=22;keys.Add(Keys.Tab);Render("placar-lan.png");keys.Clear();
   for(int i=0;i<120;i++){
    TickGame(.01);Exchange(group,1);
   }
   Assert(all.All(u=>u.hp==100&&u.speed==0)&&group.All(q=>q.online&&q.elapsed>22.9),"sem bots");
   MapPerf(group);
   var mate=group.First(q=>q.team==0);var taker=all[mate.localSeat];
   me.x=5.5;me.y=12;me.a=-Math.PI/2;taker.x=5.5;taker.y=11;
   Interact(me,28);Exchange(group);
   Assert(group.All(q=>q.looseC4!=null&&q.carrier==null),"C4 no chão LAN");
   mate.Request(27);Exchange(group);
   Assert(carrier==taker&&mate.carrier==mate.me,"pegar LAN");
   mate.Request(28);Exchange(group);Assert(looseC4!=null,"soltar remoto");
   mate.Request(27);Exchange(group);Assert(carrier==taker,"retomar");
   mate.keys.Add(Keys.Q);Exchange(group);taker.speed=1;int start=netEvents.Count;Steps17(taker,.5);
   Assert(netEvents.Count==start,"Q sem som LAN");mate.keys.Clear();Exchange(group);Steps17(taker,.5);Assert(netEvents.Count==start,"inércia silenciosa");mate.keys.Add(Keys.W);Exchange(group);Steps17(taker,.5);Assert(netEvents.Count>start,"passos normais");
   mate.LeaveLan();Exchange(group);Assert(looseC4!=null&&carrier==null,"queda por desconexão");Exchange(group);
   Assert(online&&all.Count(u=>u.hp>0)==7&&group[0].all.Count(u=>u.hp>0)==7,"sem reposicao");
   TestSpectators(group);
   LeaveLan();Exchange(group);Assert(group.All(q=>!q.online),"fim da sala");
   page=4;Render("teclas.png");profileTest=true;
   var oldKeys=defaults.Take(24).ToArray();oldKeys[Array.IndexOf(oldKeys,Keys.Q)]=Keys.D4;
   Directory.CreateDirectory(storage);File.WriteAllLines(LocalFile("teclas.txt"),oldKeys.Select(k=>((int)k).ToString()).ToArray());LoadBindings();
   Assert(Physical(Keys.Q)==Keys.D4&&Physical(Keys.D4)!=Keys.D4&&binds.Distinct().Count()==25,"migração de atalhos");
   binds=(Keys[])defaults.Clone();waiting=6;Bind(Keys.Z);
   Assert(Physical(Keys.ControlKey)==Keys.Z&&ActionKey(Keys.ControlKey)==Keys.Z,"troca de teclas");
   binds=(Keys[])defaults.Clone();LoadBindings();Assert(Physical(Keys.ControlKey)==Keys.Z,"persistir teclas");
   File.Delete(LocalFile("teclas.txt"));profileTest=false;binds=(Keys[])defaults.Clone();page=0;
   Practice();fps=0;debug=true;CheckPerf();BackHome();
  }finally{
   LeaveLan();foreach(var f in group){f.LeaveLan();f.Dispose();}
  }
 }
 void CheckPerf(){
  var lines=new List<string>();
  foreach(bool fog in new[]{false,true}){
   if(fog){Effect e=new Effect{x=16.5,y=21};Bloom(e);e.life=10;effects.Add(e);}
   for(int j=0;j<8;j++)Render();
   double[] samples=new double[90];var watch=Stopwatch.StartNew();
   for(int j=0;j<samples.Length;j++){
    double start=watch.Elapsed.TotalMilliseconds;
    TickGame(.01);Render();samples[j]=watch.Elapsed.TotalMilliseconds-start;
   }
   Array.Sort(samples);frameMs=samples.Average();fps=1000/frameMs;
   lines.Add((fog?"Smoke":"Treino")+" | "+vw+"x"+vh+" | "+(gradeProgram>0?"GLSL":"CPU")+" | 90 quadros | média "+frameMs.ToString("F2")+" ms | p95 "+samples[85].ToString("F2")+" ms");
   Render(fog?"fps-smoke.png":"fps.png");
  }
  File.WriteAllLines("desempenho.txt",lines);fps=frameMs=0;
 }
}


