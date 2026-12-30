using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using M=System.Math;
partial class Falha {
 readonly Queue<byte> commands=new Queue<byte>();
 class Pilot{
  public int buttons,combo,carry,sidearm,cash=4000,extra,loss,streak;
  public double hold,idle;
  public bool tap;
 }
 static readonly Keys[] controls={Keys.W,Keys.A,Keys.S,Keys.D,Keys.ShiftKey,Keys.ControlKey,Keys.C,Keys.Q,Keys.E,Keys.Left,Keys.Right};
 void Request(int cmd){if(commands.Count<12)commands.Enqueue((byte)cmd);}
 void WriteInput(BinaryWriter w){
  int bits=0;
  if(!paused&&!shop&&finish<=0&&me.hp>0){
   for(int i=0;i<controls.Length;i++)if(Key(controls[i]))bits|=1<<i;
   if(tap)bits|=2048;if(fire)bits|=4096;if(aim)bits|=8192;
  }
  w.Write(round);w.Write(bits);w.Write((float)me.a);w.Write((float)me.pitch);
  w.Write((byte)commands.Count);while(commands.Count>0)w.Write(commands.Dequeue());tap=false;
 }
 void ReadInput(BinaryReader r,Unit p){
  int turn=r.ReadInt32(),bits=r.ReadInt32();double a=r.ReadSingle(),v=r.ReadSingle();int count=r.ReadByte();
  if(!(M.Abs(a)<100000&&M.Abs(v)<2)||count>12)throw new InvalidDataException();
  bool valid=turn==round&&p.hp>0&&finish<=0;
  if(valid){
   p.a=a;p.pitch=Clamp(v,-1.27,1.23);p.pilot.buttons=bits;
   if((bits&2048)!=0&&elapsed>=BuySeconds)p.pilot.tap=true;
  }
  for(int k=0;k<count;k++){int cmd=r.ReadByte();if(valid)RemoteCommand(p,cmd);}
 }
 void RemoteCommand(Unit p,int cmd){
  if(p.use>0)return;
  if(cmd>=25&&cmd<=28){Interact(p,cmd);return;}
  if(cmd>=48&&cmd<60){int before=p.pilot.cash;Sell(p,cmd-48);EventLan(34,Slot(p),cmd-48,p.pilot.cash>before?1:-1);return;}
  if(cmd==20){Jump(p);return;}
  if(cmd==21){Reload(p);return;}
  if(cmd==22||cmd==23){Launch(p,cmd==23);return;}
  if(cmd==24){if(p.bolt<=0&&p.reload<=0)p.inspect=1.55;return;}
  Pilot c=p.pilot;
  if(cmd<12&&elapsed<BuySeconds){
   
   int price=NetPrice(p,cmd,c.carry,c.sidearm);if(cmd==10&&p.side==0||Owned(p,cmd)||price>c.cash){EventLan(34,Slot(p),cmd,-1);return;}EventLan(34,Slot(p),cmd,0);
   c.cash=M.Min(10000,c.cash-price);Purchase(p,cmd,true);
  }else if(cmd>=32&&cmd<=39){
   int g=cmd-32;if(g==p.primary||g==p.pistol||g==7)SelectGun(p,g,false);
  }
 }
 void Jump(Unit p){
  if(elapsed>=BuySeconds&&p.z==0&&p.vz==0&&p.use==0&&!Pressed(p,Keys.C)&&!Pressed(p,Keys.ControlKey)){
   Sound(23,p);p.vz=2.75*(1-p.fatigue*.33);p.fatigue=M.Min(1,p.fatigue+.82);
  }
 }
 bool Pressed(Unit p,Keys key){
  if(p==me)return !paused&&Key(key);
  int i=Array.IndexOf(controls,key);return i>=0&&(p.pilot.buttons&(1<<i))!=0;
 }
 void HumanTrigger(Unit p,double dt){
  Pilot c=p.pilot;bool pressing=(c.buttons&4096)!=0;
  c.idle+=dt;if(c.idle>.35)c.combo=0;
  if(c.tap||!pressing)c.hold=0;if(pressing)c.hold+=dt;
  if(!c.tap&&(!pressing||c.hold<.155))return;c.tap=false;
  if(p.cool>0||p.swap>0||p.reload>0||p.use>0)return;
  if(p.gun==7){Slash(p);return;}
  if(p.ammo[p.gun]==0){Reload(p);return;}
  Shoot(p);c.idle=0;c.combo++;
  if(p.gun>=2&&p.gun<6&&c.combo%3==0)p.cool+=.105;
 }
 void SelectGun(Unit p,int g,bool buying){
  if(g<0)return;
  p.gun=g;p.heat=0;p.reload=0;p.swap=buying?0:g<2?.2:.34;p.inspect=0;
  if(p==me){tap=false;combo=0;}else{p.pilot.tap=false;p.pilot.combo=0;}
 }
 void Purchase(Unit p,int i,bool buying){
  p.refunds=(p.refunds&~GroupMask(i))|(cost[i]>0?1<<i:0);
  if(i<6||i==11){int g=i==11?6:i;p.ammo[g]=cap[g];p.reserve[g]=cap[g]*3;}
  if(i==11){p.primary=6;SelectGun(p,6,buying);}
  else if(i<6){if(i<2)p.pistol=i;else p.primary=i;SelectGun(p,i,buying);}
  else if(i==6)p.he=true;else if(i==7)p.smoke=true;else if(i<10)p.vest=i-7;else p.kit=true;
 }
 void SpawnHuman(Unit p,Unit previous){
  int seat=Slot(p);p.pilot=new Pilot();p.hp=roster[seat]==null?0:100;
  p.vest=0;p.kit=false;p.gun=0;p.primary=-1;
  if(round>1&&previous!=null){
   if(previous.hp>0){
    p.vest=previous.vest;p.kit=previous.kit;p.primary=previous.primary;p.pistol=previous.pistol;
    p.gun=Backup(p);p.he=previous.he;p.smoke=previous.smoke;
   }
   Pilot old=previous.pilot;
   if(old!=null){p.pilot.cash=old.cash;p.pilot.loss=old.loss;p.pilot.streak=old.streak;}
  }
  p.pilot.carry=p.primary;p.pilot.sidearm=p.pistol;
 }
 string endReason="";
 int victor;
 void PayOthers(int side,string why){
  endReason=why;victor=side;
  foreach(Unit q in all)if(q!=me&&roster[Slot(q)]!=null){
   Pilot c=q.pilot;c.loss=q.side==side?0:M.Min(4,c.loss+1);c.streak=q.side==side?c.streak+1:0;
   int pay=c.loss==0?3000:1500+(c.loss-1)*350;
   pay+=M.Min(300,M.Max(0,c.streak-1)*100);
   if(q.side==0&&bomb!=null&&side!=0)pay+=300;
   c.cash=M.Min(10000,c.cash+pay+c.extra);
  }
 }
}
