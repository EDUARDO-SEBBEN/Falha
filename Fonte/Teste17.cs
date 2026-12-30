using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
partial class Falha{
 void Check17(){
  page=5;Render("video17.png");page=6;Render("audio17.png");page=1;Render("prefs17.png");
  StartGame(1);Render("arsenal17.png");
  for(int i=0;i<6;i++){ShopKey(Keys.D1+i);Assert(group17==i,"categorias");Render("grupo"+i+".png");}
  Assert(icons.Cast<Bitmap>().All(b=>b.Width>0),"sprites");
  Category17(2);int originalMoney=money;money=100;ShopAction(2);Assert(money==100&&me.primary<0,"saldo");money=originalMoney;
  for(int item=0;item<12;item++){StartGame(1);if(item==0)continue;int price=Price(item);ShopAction(item);Assert(Own(item)&&money==4000-price,"preço "+item);}
  StartGame(0);ShopAction(10);Assert(!me.kit,"kit proibido");StartGame(1);
  Category17(2);ShopClick(410,260,MouseButtons.Left);Assert(money==1600&&me.primary==2&&!fire&&!tap,"compra");
  ShopKey(Keys.D6);ShopKey(Keys.F2);Assert(money==700&&me.vest==2,"colete");
  me.hp=0;ResetRound();money=2600;Repeat17();Assert(money==200&&me.primary==2&&me.vest==0,"recompra");
  elapsed=14.99;TickGame(.02);Assert(!shop,"tempo");
  foreach(var size in new[]{new Size(1024,768),new Size(1280,800),new Size(1680,720)}){ClientSize=size;Open17();Render("tela"+size.Width+".png");Assert(Math.Abs(uiw*9-uih*16)<20,"aspecto");}
  ClientSize=new Size(1152,648);Shut17();scale17=70;Render("escala17.png");scale17=100;
  BackHome();OnKeyDown(new KeyEventArgs(Keys.Alt|Keys.Enter));OnKeyUp(new KeyEventArgs(Keys.Enter));Assert(full&&confirm17,"fullscreen");until17=Now17-1;CheckDisplay17();Assert(!confirm17&&full,"rollback");
  OnDeactivate(EventArgs.Empty);OnActivated(EventArgs.Empty);Render();
  Toggle17();Accept17();Assert(!full,"janela");Render();
  profileTest=true;mix17[2]=40;scale17=80;Save17();mix17[2]=100;scale17=100;Load17();Assert(mix17[2]==40&&scale17==80,"prefs");File.Delete(LocalFile("imersao.txt"));profileTest=false;
  StartGame(1);elapsed=21;Shut17();mixer=new Mixer(true);
  Assert(Ground17(new Pt(16,14))==2&&Ground17(wet17[0])==7&&Ground17(new Pt(5.5,15.5))==1,"pisos");
  me.speed=1.7;Steps17(me,.01);int v=me.variant17;Steps17(me,.5);Assert(me.variant17!=v,"passos");me.z=.4;v=me.variant17;Steps17(me,.4);Assert(me.variant17==v,"ar");me.z=0;
  bomb=new Pt(me.x,me.y);Use(me,.45,true);Use(me,.1,true);Assert(mixer.Count17(15)==1,"clique");Use(me,.4,true);Assert(mixer.Count17(18)>0,"ferramentas");Use(me,.01,false);Assert(me.use==0&&mixer.Count17(18)==0&&mixer.Count17(15)==1,"fake");
  Sound(3,bomb);Use(me,8,true);Assert(mixer.Count17(3)==0&&mixer.Count17(19)==1&&finish>0,"fim");
  mix17[0]=0;Sound(4,me);Assert(mixer.Count17(4)==0,"mute");
  for(int id=FirstStep;id<StepLimit;id++)mixer.Play(id,0,.2);mixer.Play(15,0,.8);Assert(mixer.Count17(15)>0,"prioridade");
  File.WriteAllText("teste17.txt","OK");
 }
}
