using System;
using System.Linq;
partial class Falha {
 void CheckEightNine(){
  StartGame(1);shop=false;elapsed=19;me.x=1.92;me.y=11.5;me.a=PI;me.gun=6;
  Assert(pulses.Length==8&&pulses.All(q=>q.Power==0),"pool vazio");
  int n=me.ammo[6];Shoot(me);
  Assert(me.ammo[6]==n-1&&me.rise==0&&me.lift==0&&me.back==0&&marks.Count==1&&Math.Abs(marks[0].x-.5)<.002&&Math.Abs(marks[0].z-me.Eye-Base(me))<.002,"centro antes do coice");
  Pulse s=pulses[Slot(me)];double seed=s.seed,spin=me.spin;
  AdvanceFx(.045);Assert(s.Power>0&&me.rise>.01&&me.lift>3&&me.back>.04,"impulso");
  AdvanceFx(.0051);Assert(s.Power==0,"fim luz");
  AdvanceFx(.3999);Assert(me.lift<.02&&me.rise<.0001&&me.back<.0001,"mola 450ms");
  me.cool=0;Shoot(me);Reload(me);Assert(me.ammo[6]==n-1&&me.reload==0,"ferrolho bloqueia");
  AdvanceFx(.09);Render("ferrolho.png");
  AdvanceFx(.581);Shoot(me);Assert(me.ammo[6]==n-2&&s.seed!=seed&&spin!=me.spin&&s==pulses[Slot(me)],"novo disparo");
  StartGame(1);shop=false;elapsed=18;me.gun=6;me.x=5.5;me.y=6.96;me.a=-2.76;me.primary=6;
  Render("repouso.png");Shoot(me);s=pulses[Slot(me)];
  Assert(s.energy==1,"corredor");Render("clarao.png");
  flashMode=1;Assert(Exposure<.2,"menos luz");Render("reduzido.png");
  flashMode=2;Render("sem-luz.png");Assert(pulses.All(q=>q.color[0]==0),"desligar");
  flashMode=0;AdvanceFx(.045);Render("recuo.png");AdvanceFx(.151);Render("fumaca.png");
  AdvanceFx(.20);Render("alavanca.png");AdvanceFx(.16);Render("capsula.png");AdvanceFx(.62);
  me.x=5.4;me.y=12.4;me.a=-PI/2;Unit bot=all[0];bot.x=5.45;bot.y=10.45;bot.a=PI/2;bot.cool=bot.swap=0;bot.gun=2;Shoot(bot,me);
  Assert(pulses[Slot(bot)].Power>0,"tiro bot");Render("bot-tiro.png");
  StartGame(1);shop=false;elapsed=22;me.x=1.89;me.y=12.5;me.a=PI;me.gun=6;
  Shoot(me);Render("parede-tiro.png");flashMode=2;Render("parede-off.png");flashMode=0;
  Practice();me.gun=6;Shoot(me);
  Assert(pulses[Slot(me)].energy<.12,"sol");
  Render("sol.png");
  StartGame(1);shop=false;elapsed=22;me.x=5.5;me.y=7.59;me.a=-PI/2;me.gun=2;
  bot=all[0];bot.x=5.4;bot.y=6.05;bot.a=PI/2;bot.gun=3;bot.swap=bot.cool=0;
  Shoot(bot,me);Render("bot-corredor.png");
  Shoot(me);Assert(pulses.Count(q=>q.Power>0)==2,"simultaneos");Render("cruzado.png");
  flashMode=2;Render("cruzado-off.png");Assert(pulses.All(q=>q.color[0]==0),"bots sem luz");flashMode=0;
  Practice();me.gun=6;me.zoom=1;aim=true;Shoot(me);
  for(int i=0;i<40;i++)TickGame(.01);Assert(me.zoom<.01,"abre luneta");
  for(int i=0;i<120;i++)TickGame(.01);Assert(me.zoom>.99,"retoma luneta");aim=false;
  ApplyPrefs(Prefs().Take(14).ToArray());Assert(flashMode==0,"perfil anterior");
 }
}

