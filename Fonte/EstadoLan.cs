using System.Windows.Forms;using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using M=System.Math;
partial class Falha {
 struct NetEvent{public int tag,seat;public float x,y,z,a,b;}
 readonly List<NetEvent> netEvents=new List<NetEvent>();
 int effectId;
 void EventLan(int tag,int seat,double x=0,double y=0,double z=0,double a=0,double b=0){
  if(Lan&&host&&netEvents.Count<96)netEvents.Add(new NetEvent{tag=tag,seat=seat,x=(float)x,y=(float)y,z=(float)z,a=(float)a,b=(float)b});
 }
 void WriteWorld(BinaryWriter w){
  w.Write(round);w.Write(score[0]);w.Write(score[1]);w.Write((float)elapsed);w.Write((float)clock);w.Write((float)finish);
  w.Write((byte)victor);w.Write(endReason);w.Write(feed);w.Write((float)feedTime);
  w.Write((byte)map[5,15]);w.Write((byte)map[27,15]);w.Write(bomb!=null);
  if(bomb!=null){w.Write((float)bomb.x);w.Write((float)bomb.y);w.Write((byte)site);w.Write((float)fuse);w.Write((float)beep);}
  for(int i=0;i<8;i++){
   Unit p=all[i];w.Write(roster[i]!=null);if(roster[i]==null)continue;
   w.Write((byte)p.hp);w.Write((byte)p.gun);w.Write((byte)(p.primary+1));w.Write((byte)(p.pistol+1));w.Write(p.refunds);w.Write((byte)p.vest);
   w.Write(p.kit);w.Write(p.he);w.Write(p.smoke);w.Write(p.sprint);
   w.Write(p==me?money:p.pilot.cash);w.Write((byte)(p.pilot.carry+1));w.Write((byte)(p.pilot.sidearm+1));
   for(int g=0;g<8;g++){w.Write((byte)p.ammo[g]);w.Write((byte)p.reserve[g]);}
   w.Write((float)p.x);w.Write((float)p.y);w.Write((float)p.z);w.Write((float)p.a);w.Write((float)p.pitch);
   w.Write((float)p.duck);w.Write((float)p.zoom);w.Write((float)p.speed);w.Write((float)p.bob);
   w.Write((float)p.heat);w.Write((float)p.cool);w.Write((float)p.reload);w.Write((float)p.swap);w.Write((float)p.flash);
   w.Write((float)p.use);w.Write((float)p.inspect);w.Write((float)p.kick);w.Write((float)p.drift);
   w.Write((float)p.bolt);w.Write((float)p.rise);w.Write((float)p.sway);w.Write((float)p.back);w.Write((float)p.lift);w.Write((float)p.throwTime);w.Write(p.tossSmoke);
   Row t=totals[i];w.Write(t.kills);w.Write(t.deaths);w.Write(t.assists);w.Write(t.damage);w.Write(t.head);w.Write(t.plant);w.Write(t.defuse);
  }
  WriteC4(w);w.Write((byte)loot.Count);
  foreach(var q in loot){w.Write((float)q.x);w.Write((float)q.y);w.Write((byte)q.gun);w.Write((byte)q.ammo);w.Write((byte)q.spare);}
  w.Write((byte)effects.Count);
  foreach(Effect e in effects){
   if(e.syncId==0)e.syncId=++effectId;
   w.Write(e.syncId);w.Write((byte)e.kind);w.Write((byte)Slot(e.owner));
   w.Write((float)e.x);w.Write((float)e.y);w.Write((float)e.life);w.Write((float)e.flight);w.Write((float)e.sx);w.Write((float)e.sy);w.Write((float)e.z);w.Write((float)e.angle);
  }
  w.Write((byte)netEvents.Count);
  foreach(var e in netEvents){w.Write((byte)e.tag);w.Write((byte)e.seat);w.Write(e.x);w.Write(e.y);w.Write(e.z);w.Write(e.a);w.Write(e.b);}
 }
 static int ByteIn(BinaryReader r,int max){
  int n=r.ReadByte();if(n>max)throw new InvalidDataException();return n;
 }
 static double Value(BinaryReader r,double min=-100000,double max=100000){
  float n=r.ReadSingle();if(!(n>=min&&n<=max))throw new InvalidDataException();return n;
 }
 static double Coord(BinaryReader r){return Value(r,.01,32.99);}
 void ReadWorld(BinaryReader r){
  int turn=r.ReadInt32();if(turn<round||turn>round+1)throw new InvalidDataException();
  if(turn!=round){ResetRound();commands.Clear();}
  score[0]=r.ReadInt32();score[1]=r.ReadInt32();elapsed=Value(r);clock=Value(r);double oldFinish=finish;finish=Value(r);
  victor=ByteIn(r,1);endReason=r.ReadString();feed=r.ReadString();feedTime=Value(r);
  map[5,15]=ByteIn(r,4);map[27,15]=ByteIn(r,4);
  if(r.ReadBoolean()){bomb=new Pt(Coord(r),Coord(r));site=ByteIn(r,1);fuse=Value(r);beep=Value(r);}else bomb=null;
  for(int i=0;i<8;i++){
   Unit p=all[i];if(!r.ReadBoolean()){p.hp=0;roster[i]=null;continue;}
   int hp=ByteIn(r,100);bool died=p.hp>0&&hp==0;if(p==me&&p.hp>hp)hurt=.27;p.hp=hp;
   p.gun=ByteIn(r,7);p.primary=ByteIn(r,7)-1;p.pistol=ByteIn(r,2)-1;p.refunds=r.ReadInt32();p.vest=ByteIn(r,2);
   p.kit=r.ReadBoolean();p.he=r.ReadBoolean();p.smoke=r.ReadBoolean();p.sprint=r.ReadBoolean();
   p.pilot.cash=r.ReadInt32();p.pilot.carry=ByteIn(r,7)-1;p.pilot.sidearm=ByteIn(r,2)-1;
   if(p==me){money=p.pilot.cash;carryPrimary=p.pilot.carry;carryPistol=p.pilot.sidearm;}
   for(int g=0;g<8;g++){p.ammo[g]=r.ReadByte();p.reserve[g]=r.ReadByte();}
   p.x=Coord(r);p.y=Coord(r);p.z=Value(r,0,4);double a=Value(r),pitch=Value(r,-2,2);
   if(p!=me){p.a=a;p.pitch=pitch;}
   p.duck=Value(r,0,1);p.zoom=Value(r,0,1);p.speed=Value(r);p.bob=Value(r);
   p.heat=Value(r);p.cool=Value(r);p.reload=Value(r);p.swap=Value(r);p.flash=Value(r);
   p.use=Value(r);p.inspect=Value(r);p.kick=Value(r);p.drift=Value(r);
   p.bolt=Value(r);p.rise=Value(r);p.sway=Value(r);p.back=Value(r);p.lift=Value(r);p.throwTime=Value(r);p.tossSmoke=r.ReadBoolean();if(died)Death(p);
   Row t=totals[i];t.kills=r.ReadInt32();t.deaths=r.ReadInt32();t.assists=r.ReadInt32();
   int damage=r.ReadInt32();t.damage=damage;
   t.head=r.ReadInt32();t.plant=r.ReadInt32();t.defuse=r.ReadInt32();
  }
  ReadC4(r);int drops=ByteIn(r,48);
  while(loot.Count>drops)loot.RemoveAt(loot.Count-1);
  for(int j=0;j<drops;j++){
   if(j==loot.Count)loot.Add(new Pickup());
   var q=loot[j];q.x=Coord(r);q.y=Coord(r);q.gun=ByteIn(r,6);q.ammo=r.ReadByte();q.spare=r.ReadByte();
  }
  int count=ByteIn(r,24);
  for(int i=0;i<count;i++){
   int id=r.ReadInt32();int kind=ByteIn(r,3);Unit owner=all[ByteIn(r,7)];
   int j=i;while(j<effects.Count&&effects[j].syncId!=id)j++;
   if(j>=effects.Count)effects.Insert(i,new Effect{syncId=id});
   else if(j!=i){var tmp=effects[j];effects[j]=effects[i];effects[i]=tmp;}
   Effect e=effects[i];e.owner=owner;e.kind=kind;e.x=Coord(r);e.y=Coord(r);
   e.life=Value(r);e.flight=Value(r);e.sx=Value(r);e.sy=Value(r);e.z=Value(r);e.angle=Value(r);
   if(kind==1&&e.flight<=0)throw new InvalidDataException();
   if(kind==2&&e.cloud==null)e.cloud=new Cloud();
  }
  if(effects.Count>count)effects.RemoveRange(count,effects.Count-count);
  count=ByteIn(r,96);Vec origin=new Vec();int shooter=-1;
  for(int i=0;i<count;i++){
   int tag=ByteIn(r,35);Unit p=all[ByteIn(r,7)];double x=Value(r),y=Value(r),z=Value(r),a=Value(r),b=Value(r);
   if(tag==34){if(p==me&&x>=0&&x<12){if(y<0)Receipt("PEDIDO RECUSADO",false);else Track17((int)x,y>0);}continue;}
   if(tag==35){if(a>=0&&a<=C4Blast)Local17((int)a,x<0?null:new Pt(Clamp(x,1,31.99),Clamp(y,1,31.99)),z,Clamp(b,0,2),Slot(p));continue;}
   if(tag==33&&p==me)Confirm((int)x,y>0,z>0,(Zone)(int)Clamp(a,0,12));
   if(tag==30){
    Pulse fl=pulses[Slot(p)];fl.age=0;fl.seed=RandFx()*6.28;fl.gun=p.gun;fl.x=x;fl.y=y;fl.z=z;fl.energy=Clamp(a,0,1);
   }
   if(tag==31){
    if(shooter!=Slot(p)||!(a>=0&&a<48&&M.Abs(x)<=1.01&&M.Abs(y)<=1.01))throw new InvalidDataException();
    double px=p.x,py=p.y,pz=p.z;
    p.x=origin.x;p.y=origin.y;p.z=origin.z;shooter=-1;
    Pierce(p,x,y,z,a);
    if(b>0&&p.x+x*a>0&&p.x+x*a<32.99&&p.y+y*a>0&&p.y+y*a<32.99)Trace(p,x,y,z,a);
    p.x=px;p.y=py;p.z=pz;
   }
   if(tag==32){origin=new Vec(Clamp(x,1,31.99),Clamp(y,1,31.99),z);shooter=Slot(p);}
  }
  if(finish>0&&oldFinish<=0){
   result=(team==victor?"VITÓRIA":"DERROTA")+"   /   "+endReason;
   ledger="Saldo   "+money+" CR";Release();UpdateHistory();
  }
  if(shop&&(elapsed>=BuySeconds||finish>0)){Shut17();}
 }
 void StepGuest(double dt){StepSpectator(dt);
  foreach(var p in pulses)p.age+=dt;
  hurt-=dt;hit-=dt;StepChips(dt);
  if(!paused&&!shop&&me.hp>0&&finish<=0)me.a+=((Key(Keys.Right)?1:0)-(Key(Keys.Left)?1:0))*dt*2;
 }
}

