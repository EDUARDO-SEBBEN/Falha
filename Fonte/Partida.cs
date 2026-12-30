using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
partial class Falha {
 bool FinalLan {get{return Lan&&(round>=24||score.Max()>=17);}}
 string FinalText(){return "FIM   /   "+(score[team]==score[1-team]?"EMPATE":score[team]>score[1-team]?"VITÓRIA":"DERROTA")+"    "+score[team]+" × "+score[1-team];}
 static void Flip<T>(T[] a){for(int i=0;i<a.Length/2;i++){int j=i+a.Length/2;T tmp=a[i];a[i]=a[j];a[j]=tmp;}}
 void HalfTime(){
  Flip(roster);Flip(totals);Flip(all);Flip(score);
  team=1-team;localSeat^=4;
  if(host)foreach(var peer in peers)if(peer.seat>=0)peer.seat^=4;
  foreach(Unit p in all)p.kit=false;
 }
 void LobbyAgain(){
  live=false;Release();menu=true;page=3;paused=shop=false;actions.Clear();commands.Clear();netEvents.Clear();
  notice="Fim da partida. Escolham os lados para jogar novamente.";
  if(host){
   SendAll(Packet(7,w=>{}));dirty=true;
   try{listener=new System.Net.Sockets.TcpListener(adapters[adapter].ip,LanPort);listener.Start(12);}
   catch(System.Net.Sockets.SocketException){LeaveLan("Partida concluída. Crie uma nova sala.");}
  }
 }
 int Door(Unit p){
  if(training||elapsed<BuySeconds)return -1;
  int x=p.x<16?5:27;
  var center=new Pt(x+.5,15.5);
  if(p.D(center)>1.65)return -1;
  return Ray(p,p.Angle(center))+.72>=p.D(center)?x:-1;
 }
 void ToggleDoor(Unit p){
  int x=Door(p);if(x<0)return;
  if(map[x,15]==0&&(looseC4!=null&&(int)looseC4.x==x&&(int)looseC4.y==15||all.Any(q=>q.hp>0&&Math.Abs(q.x-x-.5)<.7&&Math.Abs(q.y-15.5)<.7)||loot.Any(q=>(int)q.x==x&&(int)q.y==15)))return;
  map[x,15]=map[x,15]==4?0:4;Sound(13,new Pt(x+.5,15.5));
 }
 class Pickup:Pt {public int gun,ammo,spare;}
 readonly List<Pickup> loot=new List<Pickup>();
 Pickup Nearby(Unit p){
  Pickup best=null;double d=1.25;
  foreach(var q in loot)if(p.D(q)<d&&Ray(p,p.Angle(q))>=p.D(q)){best=q;d=p.D(q);}
  return best;
 }
 int Card(int gun){return gun==6?11:gun;}
 int GroupMask(int i){return i<2?3:i<6||i==11?0x83c:i==8||i==9?768:1<<i;}
 void SetSlot(Unit p,bool pistol,int g){
  if(pistol)p.pistol=g;else p.primary=g;
  p.refunds&=~GroupMask(pistol?0:2);
  if(p==me){if(pistol)carryPistol=g;else carryPrimary=g;}
  if(p.pilot!=null){if(pistol)p.pilot.sidearm=g;else p.pilot.carry=g;}
 }
 int Backup(Unit p){return p.primary>=0?p.primary:p.pistol>=0?p.pistol:7;}
 void Interact(Unit p,int cmd){
  if(training||p.hp<=0||finish>0||p.use>0)return;
  if(cmd==25){if(!CanUse(p))ToggleDoor(p);else if(p.side==1&&p.throwTime<=0&&p.z==0&&Math.Abs(p.vx)+Math.Abs(p.vy)<.1&&!p.click17){Sound(15,p);p.click17=true;}return;}
  if(cmd==28){DropC4(p,true);return;}
  if(cmd==27&&WithinC4(p)){TakeC4(p);return;}
  if(p.throwTime>0||p.bolt>0)return;
  Pickup obj=cmd==27?Nearby(p):null;
  if(cmd==27&&obj==null)return;
  bool pistol=(obj==null?p.gun:obj.gun)<2;
  int old=pistol?p.pistol:p.primary;
  if(obj==null&&(p.gun==7||old<0||loot.Count>=48))return;
  if(obj!=null)loot.Remove(obj);
  if(old>=0){
   double a=p.a,d=Math.Min(.68,Math.Max(0,Ray(p,a)-.18));
   loot.Add(new Pickup{x=p.x+d*Math.Cos(a),y=p.y+d*Math.Sin(a),gun=old,ammo=p.ammo[old],spare=p.reserve[old]});
  }
  SetSlot(p,pistol,obj==null?-1:obj.gun);
  if(obj!=null){p.ammo[obj.gun]=obj.ammo;p.reserve[obj.gun]=obj.spare;}
  SelectGun(p,obj==null?Backup(p):obj.gun,false);
 }
 void Sell(Unit p,int i){
  if(elapsed>=BuySeconds||i<0||i>11||!Owned(p,i)||(p.refunds&(1<<i))==0)return;
  int cash=p==me?money:p.pilot.cash;
  if(cash+cost[i]>10000)return;
  p.refunds&=~(1<<i);
  if(i<6||i==11){
   int old=i==11?6:i;
   SetSlot(p,i<2,-1);if(p.gun==old)SelectGun(p,Backup(p),true);
  }else if(i==6)p.he=false;else if(i==7)p.smoke=false;else if(i<10)p.vest=0;else p.kit=false;
  if(p==me)money+=cost[i];else p.pilot.cash+=cost[i];
 }
 void DrawLoot(){
  foreach(var q in loot){
   glPushMatrix();glTranslated(q.x,q.y,Base(q)+.045);glRotated(90,1,0,0);glScaled(.46,.46,.46);
   string k=q.gun==6?"rifle/":items[q.gun]+"/";
   Mesh(k+"Base");Mesh(k+"Pente");if(q.gun==6)Mesh(k+"Ferrolho");else if(q.gun<2)Mesh(k+"Slide");
   glPopMatrix();
  }
 }
 void InteractionHud(){
  if(training||finish>0||me.hp<=0||elapsed>=BuySeconds&&CanUse(me))return;
  if(WithinC4(me)){
   Rect(470,484,340,36,dark,215);Txt("["+LabelKey(Keys.X)+"] Pegar C4",640,490,16,amber,true);return;
  }
  Pickup obj=Nearby(me);int door=Door(me);
  if(obj==null&&door<0)return;
  string msg=(door<0?"":"["+LabelKey(Keys.E)+"] "+(map[door,15]==4?"Abrir":"Fechar")+" porta    ")+(obj==null?"":"["+LabelKey(Keys.X)+"] Pegar "+guns[obj.gun]);
  Rect(390,484,500,36,dark,215);Txt(msg,640,490,16,mint,true);
 }
}
partial class Falha{void BotDoor(Unit p){int x=Door(p);if(x>=0&&map[x,15]==4&&(int)p.step.x==x&&(int)p.step.y==15)ToggleDoor(p);}}
