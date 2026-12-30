using System;
using System.Linq;
using System.Collections.Generic;
partial class Falha{
 void TestSpectators(List<Falha> group){
  effects.Clear();me.x=5.5;me.y=12.1;me.a=Math.PI/2;
  var guest=group.First(q=>q.online&&q.team!=team);
  Damage(me,all[guest.localSeat],300,false);Exchange(group);
  Assert(Falling&&Viewpoint()==deathCamera,"queda local");
  StepSpectator(.42);hurt=0;Render("queda.png");
  StepSpectator(.6);StepSpectator(.15);
  Assert(Ally(Viewpoint()),"observar aliado");Unit first=watching;
  WheelSelect(1);Assert(watching!=first&&Ally(watching),"scroll");
  WheelSelect(-1);Assert(watching==first,"anterior");
  StepSpectator(.15);Render("assistindo.png");
  double original=first.a;first.a+=.1;netTime+=.008;Render();
  Assert(first.a==original+.1&&lastView.a>original&&lastView.a<first.a,"interpolação apenas visual");
  Damage(first,all[guest.localSeat],300,false);Exchange(group);
  Assert(Viewpoint()!=first&&Ally(watching),"trocar no abate");
  Damage(all[guest.localSeat],watching,300,false);Exchange(group);
  Assert(guest.Falling,"queda cliente");guest.WheelSelect(1);
  Assert(!guest.Falling&&guest.Ally(guest.Viewpoint()),"pular queda");
  guest.StepGuest(1);
  Assert(guest.Ally(guest.Viewpoint()),"cliente assiste seu time");
  int seat=Slot(guest.watching);
  group.First(q=>q.online&&q.localSeat==seat).me.a=.73;all[seat].a=.73;all[seat].x=5.37;Exchange(group);guest.StepGuest(.02);
  Assert(Math.Abs(guest.Viewpoint().x-5.37)<.001&&Math.Abs(guest.Viewpoint().a-.73)<.001,"camera em movimento");
  var other=group.First(q=>q.online&&q.localSeat==seat);
  other.LeaveLan();Exchange(group);
  Assert(guest.Ally(guest.Viewpoint())&&Slot(guest.watching)!=seat,"trocar se desconectar");
  foreach(var p in all)if(p.side==team&&p.hp>0)Damage(p,guest.watching,300,false);
  Assert(Viewpoint()==deathCamera&&watching==null&&!Falling,"sem visão adversária");
  Win(1-team,"teste");Exchange(group);TickGame(4.1);Exchange(group);
  Assert(Viewpoint()==me&&guest.Viewpoint()==guest.me&&!DeadLan&&watching==null,"volta ao nascer");
 }
}
