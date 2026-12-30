using System;
using System.IO;
using System.Windows.Forms;

partial class Falha {
 // Before planting the objective belongs to one attacker or lies on the floor.
 Unit carrier;
 Pt looseC4;
 void IssueC4(){
  carrier=null;looseC4=null;
  int first=Lan?(round-1)%4:0;
  for(int j=0;j<4;j++){
   Unit p=all[(first+j)%4];
   if(p.hp>0){carrier=p;break;}
  }
 }
 void DropC4(Unit p,bool manual){
  if(Guest||training||p!=carrier||bomb!=null)return;
  if(manual&&(p.hp<=0||p.use>0||p.throwTime>0||finish>0))return;
  double d=manual?Math.Min(.88,Math.Max(0,Ray(p,p.a)-.21)):0;
  double dx=Math.Cos(p.a),dy=Math.Sin(p.a);
  while(d>0&&!Free(p.x+d*dx,p.y+d*dy))d=Math.Max(0,d-.08);
  looseC4=new Pt(p.x+d*dx,p.y+d*dy);carrier=null;p.use=0;
 }
 bool WithinC4(Unit p){
  return looseC4!=null&&p.hp>0&&p.side==0&&p.D(looseC4)<=1.25&&Clear(p,looseC4,false);
 }
 void TakeC4(Unit p){
  if(Guest||training||finish>0||!WithinC4(p))return;
  carrier=p;looseC4=null;p.think=0;p.step=null;p.via=null;
 }
 Unit Retriever(){
  Unit best=null;double dist=double.MaxValue;
  for(int i=0;i<4;i++){
   Unit q=all[i];if(q.hp<=0||q==me)continue;
   double d=q.D(looseC4);if(d<dist){dist=d;best=q;}
  }
  return best;
 }
 void WriteC4(BinaryWriter w){
  w.Write((byte)(carrier!=null?Slot(carrier):looseC4!=null?4:5));
  if(looseC4!=null){w.Write((float)looseC4.x);w.Write((float)looseC4.y);}
 }
 void ReadC4(BinaryReader r){
  int id=ByteIn(r,5);
  if((id==5)!=(bomb!=null)||id<4&&all[id].hp<=0)throw new InvalidDataException("C4");
  carrier=id<4?all[id]:null;looseC4=id==4?new Pt(Coord(r),Coord(r)):null;
 }
 void ShowC4(){
  if(looseC4==null||training)return;
  glPushMatrix();glTranslated(looseC4.x,looseC4.y,Base(looseC4)+.014);
  Mesh("c4/Base");glPopMatrix();
 }
 void BadgeC4(){
  if(training||finish>0||team!=0||bomb!=null)return;
  const int gold=0xffcd62;
  Pt at=looseC4??carrier;if(at==null)return;
  int x=19+(int)(5*at.x),y=19+(int)(5*at.y);
  Rect(x-6,y-6,12,12,dark);Rect(x-4,y-4,8,8,gold);
  if(shop){if(carrier==me)Txt("C4",714,570,14,gold,true);return;}
  if(me.hp<=0)return;
  string msg=looseC4!=null?"C4 NO CHÃO":carrier==me?"C4   /   ["+LabelKey(Keys.D4)+"] Soltar":"C4   /   "+NameOf(carrier);
  Rect(23,572,275,36,dark,225);Rect(23,572,3,36,gold);Txt(msg,36,580,14,gold);
 }
 void CheckCarga(){
  StartGame(0);Shut17();elapsed=20;
  Assert(carrier==me,"C4 inicial");
  me.x=5.5;me.y=10.5;me.a=0;
  OnKeyDown(new KeyEventArgs(Keys.D4));OnKeyUp(new KeyEventArgs(Keys.D4));
  Assert(carrier==null&&WithinC4(me)&&me.pistol==0,"soltar C4");
  me.pitch=-.55;Render("carga18.png");me.pitch=0;Use(me,5,true);Assert(bomb==null&&me.use==0,"sem posse");
  Unit ct=all[4];ct.x=me.x;ct.y=me.y;Interact(ct,27);Assert(carrier==null,"bloquear CT");
  Unit ally=all[1];ally.x=me.x;ally.y=me.y;Bot(ally,.01);Assert(carrier==ally,"bot coleta");
  Damage(ally,ct,500,false);Assert(WithinC4(me),"queda na morte");
  Interact(me,27);Use(me,2,true);Interact(me,28);Assert(carrier==me&&me.use==2,"plantio protegido");
  Use(me,3,true);Assert(bomb!=null&&carrier==null&&looseC4==null&&fuse==45,"plantio único");
  ResetRound();Assert(carrier==me&&bomb==null&&looseC4==null,"reinício");
  me.x=5.5;me.y=14.6;me.a=PI/2;DropC4(me,true);Assert(looseC4.y<15,"parede");
  me.y=16.2;Assert(!WithinC4(me),"através da porta");
  me.y=14.6;TakeC4(me);map[5,15]=0;DropC4(me,true);ToggleDoor(me);Assert(map[5,15]==0,"porta e C4");
  StartGame(1);Assert(carrier!=null&&carrier.side==0,"portador bot");
  BackHome();
 }
}
partial class Falha{
 void CheckPassos(){
  mixer=new Mixer(true);
  try{
   for(int id=FirstStep;id<StepLimit;id++){
    Sound(id);Assert(mixer.Count17(id)==1,"amostra "+id);
    mixer.Mix();mixer.Stop17(id);
   }
   Sound(C4Blast);Assert(mixer.Count17(2)==1&&mixer.Footsteps()==0,"explosão separada");
   mixer.Play(999,0,.5);mixer.Mix();
   for(int side=0;side<2;side++){
    StartGame(side);elapsed=14.995;TickGame(.01);Assert(!shop,"saída da loja");
    for(int n=0;n<100;n++){TickGame(.01);mixer.Mix();}
   }
   StartGame(0);Shut17();me.speed=.8;me.variant17=-1;
   keys.Add(Physical(Keys.Q));Steps17(me,.5);keys.Clear();Steps17(me,.1);
   Assert(me.variant17==-1,"passo residual");
   keys.Add(Physical(Keys.W));Steps17(me,.5);keys.Clear();Assert(me.variant17>=0,"retomada");
  }finally{mixer.Dispose();mixer=null;}
  BackHome();
 }
}

