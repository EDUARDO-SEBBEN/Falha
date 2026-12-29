using System;
using M=System.Math;
partial class Falha {
 enum Zone {None,Head,Neck,Chest,Belly,Hip,Arm,Forearm,Hand,Thigh,Leg,Foot,Blast}
 static readonly string[] location={"DANO","CABEÇA","PESCOÇO","PEITO","ABDÔMEN","QUADRIL","BRAÇO","ANTEBRAÇO","MÃO","COXA","PERNA","PÉ","EXPLOSÃO"};
 // Coefficients are game balance values. Distance is in Terminal map units.
 static readonly double[] falloff={.045,.028,.014,.019,.039,.033,.006,.24};
 static readonly double[,] modifier={
  {1,2.10,1.35,1,.93,.85,.75,.67,.52,.74,.63,.49},
  {1,2.25,1.50,1,.98,.90,.82,.74,.63,.80,.70,.55},
  {1,2.65,1.55,1,1.03,.93,.86,.77,.65,.84,.72,.58},
  {1,2.45,1.48,1,.99,.89,.81,.73,.61,.79,.68,.54},
  {1,2.02,1.26,1,.91,.84,.72,.64,.50,.73,.60,.47},
  {1,2.18,1.32,1,.96,.87,.78,.70,.57,.76,.67,.52},
  {1,2.55,1.62,1,.96,.88,.81,.75,.61,.82,.73,.58},
  {1,1.42,1.24,1,.97,.90,.79,.73,.60,.82,.65,.50}};
 static int HitDamage(int gun,Zone part,double distance,int armor,bool through){
  double d=power[gun]*modifier[gun,(int)part]*M.Exp(-M.Max(0,distance)*falloff[gun]);
  if(part==Zone.Head&&armor==2)d*=.62;
  if(armor>0&&(part==Zone.Chest||part==Zone.Belly))d*=.69;
  if(through)d*=.5;
  return M.Max(1,(int)M.Round(d));
 }
 struct RayBody {
  public Vec o,v;public double best;public Zone part;
  public void Ellipsoid(Vec p,double x,double y,double z,Zone id){
   Vec r=o-p;
   Vec a=new Vec(r.x/x,r.y/y,r.z/z),b=new Vec(v.x/x,v.y/y,v.z/z);
   double bb=b.Dot(b),ab=a.Dot(b),delta=ab*ab-bb*(a.Dot(a)-1);
   if(delta<0)return;
   double near=(-ab-M.Sqrt(delta))/bb;
   if(near<0&&a.Dot(a)<=1)near=.0001;
   if(near>0&&near<best){best=near;part=id;}
  }
  public void Bone(Vec a,Vec b,double radius,Zone id){
   Vec axis=b-a,w=o-a;double l=axis.Dot(axis);
   if(l>.000001){
    double t=w.Dot(axis)/l,s=v.Dot(axis)/l;
    Vec u=w-axis*t,q=v-axis*s;
    double qq=q.Dot(q),uq=u.Dot(q),delta=uq*uq-qq*(u.Dot(u)-radius*radius);
    if(qq>.000001&&delta>=0){
     double d=(-uq-M.Sqrt(delta))/qq,h=t+s*d;
     if(h>=0&&h<=1&&d>0&&d<best){best=d;part=id;}
    }
   }
   Ellipsoid(a,radius,radius,radius,id);Ellipsoid(b,radius,radius,radius,id);
  }
 }
 static Vec Elbow(int sign,Vec shoulder,Vec wrist){
  Vec dir=(wrist-shoulder).Unit,pole=new Vec(0,sign*.55,-1);
  double d=Clamp((wrist-shoulder).Length,.09,.59),reach=(d*d+.314*.314-.277*.277)/(2*d);
  return shoulder+dir*reach+(pole-dir*pole.Dot(dir)).Unit*M.Sqrt(M.Max(0,.314*.314-reach*reach));
 }
 static void LegPose(Unit p,int sign,out Vec knee,out Vec foot){
  double y=.104*sign,phase=(p.bob*1.9+(sign<0?PI:0))%(2*PI),stride=M.Min(1,p.speed*5);
  double x=(phase<PI?.5-phase/PI:phase/PI-1.5)*stride*.60,h=phase>PI?-M.Sin(phase)*.148*stride:0;
  foot=new Vec(x,y,.106+h);Vec hip=new Vec(0,y,.935),axis=(foot-hip).Unit;
  knee=(hip+foot)*.5+new Vec(-axis.z,0,axis.x)*M.Sqrt(M.Max(.001,.427*.427-(foot-hip).Dot(foot-hip)*.25));
 }
 static Vec ArmSpace(Unit p,Vec q){
  double c=M.Cos(p.pitch),s=M.Sin(p.pitch);
  return new Vec(.37+q.x*c-q.z*s,-.057+q.y,1.414+q.x*s+q.z*c);
 }
 static void ArmPose(Unit p,int sign,out Vec shoulder,out Vec hand){
  bool right=sign<0,pistol=p.gun<2;
  if(p.throwTime>0){
   double age=ThrowDuration-p.throwTime,pull=Smooth(age,.145,.253);
   shoulder=right?new Vec(-.353,-.167,-.165):new Vec(-.4,.233,-.188);
   hand=ThrowWrist(age);if(!right)hand+=new Vec(.092-.115*pull,.084+.298*pull,.082-.36*pull);return;
  }
  double r=M.Sin(PI*Clamp(p.reload/reload[p.gun],0,1));
  if(p.gun<6){
   shoulder=right?new Vec(-.389,-.189,-.123):new Vec(-.239,.238,-.195-.12*r);
   if(right)hand=pistol?new Vec(-.093,-.036,-.079):new Vec(-.14,-.042,-.086);
   else hand=pistol?new Vec(.009-.127*r,.049,-.086-.144*r):new Vec(.204-.16*r,.036,-.085+(p.gun==5?.234:-.163)*r);
  }else{
   double t=CycleTime-(p.gun==6?p.bolt:0);
   double slide=.088*(Smooth(t,.39,.53)-Smooth(t,.61,.76)),reach=Smooth(t,.125,.30)-Smooth(t,.84,1.04),turn=Smooth(t,.29,.39)-Smooth(t,.76,.84);
   shoulder=right?new Vec(-.444,-.184-.16*r,-.105):new Vec(-.29,.235-.216*r,-.11-.31*r);
   hand=right?new Vec(-.151-reach*.054-slide,-.041-.072*reach-.041*M.Sin(PI*reach),p.gun==7?-.012:-.082+.053*reach+.057*turn):new Vec(.191-.16*r,.03,-.077-.218*r);
  }
 }
 void ArmsAt(Unit p,bool bot){
  for(int sign=-1;sign<=1;sign+=2){
   if(sign==1&&p.gun==7)continue;
   Vec shoulder,hand;ArmPose(p,sign,out shoulder,out hand);Grip(sign,shoulder,hand,p.gun==7,bot);
  }
 }
 Zone Intersect(Unit p,Unit q,double dx,double dy,double dz,ref double best){
  double x=p.x-q.x,y=p.y-q.y;
  if(M.Abs(x*dy-y*dx)>.56||x*dx+y*dy>.56||-x*dx-y*dy>best+.56)return Zone.None;
  double c=M.Cos(q.a)/.46,s=M.Sin(q.a)/.46,sz=.46*(1-.32*q.duck);
  RayBody ray=new RayBody{best=best,o=new Vec(x*c+y*s,x*s-y*c,(Base(p)+p.Eye-q.z-Base(q))/sz),v=new Vec(dx*c+dy*s,dx*s-dy*c,dz/sz)};
  ray.Ellipsoid(new Vec(.004,0,1.701),.143,.122,.187,Zone.Head);
  ray.Bone(new Vec(0,0,1.48),new Vec(0,0,1.564),.081,Zone.Neck);
  ray.Ellipsoid(new Vec(0,0,1.367),.177,.24,.191,Zone.Chest);
  ray.Ellipsoid(new Vec(.008,0,1.164),.17,.201,.167,Zone.Belly);
  ray.Ellipsoid(new Vec(0,0,.975),.138,.197,.126,Zone.Hip);
  for(int sign=-1;sign<=1;sign+=2){
   Vec knee,foot;LegPose(q,sign,out knee,out foot);
   ray.Bone(new Vec(0,.104*sign,.923),knee,.097,Zone.Thigh);
   ray.Bone(knee,foot,.077,Zone.Leg);
   ray.Ellipsoid(foot+new Vec(.05,0,-.032),.14,.075,.074,Zone.Foot);
   if(q.gun==7&&sign==1&&q.throwTime<=0)continue;
   Vec shoulder,wrist;ArmPose(q,sign,out shoulder,out wrist);Vec mid=Elbow(sign,shoulder,wrist);
   ray.Bone(ArmSpace(q,shoulder),ArmSpace(q,mid),.078,Zone.Arm);
   ray.Bone(ArmSpace(q,mid),ArmSpace(q,wrist),.059,Zone.Forearm);
   ray.Bone(ArmSpace(q,wrist),ArmSpace(q,wrist+new Vec(.095,0,.014)),.048,Zone.Hand);
  }
  best=ray.best;return ray.part;
 }
}
