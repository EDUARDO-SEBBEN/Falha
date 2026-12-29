using System;
using System.Runtime.InteropServices;
using M=System.Math;
partial class Falha {
 const double CycleTime=1.12;
 int flashMode;
 double Exposure {get{return flashMode==0?1:flashMode==1?.16:0;}}
 Random cosmetics=new Random();
 class Pulse {
  public double age=1,x,y,z,energy,seed;
  public int gun;
  public readonly float[] position={0,0,0,1},color={0,0,0,1};
  public double Power {get{return age>=.05?0:energy*(1-age*age*400);}}
 }
 readonly Pulse[] pulses=new Pulse[8];
 [DllImport("opengl32")] static extern void glLightfv(int l,int what,float[] v);
 [DllImport("opengl32")] static extern void glLightf(int l,int what,float v);
 [DllImport("opengl32")] static extern void glLightModelfv(int what,float[] v);
 void InitPulses(){
  glLightModelfv(2899,new float[]{1,1,1,1});
  glEnable(2903); // GL_COLOR_MATERIAL
  for(int i=0;i<8;i++){
   Pulse s=pulses[i]=new Pulse();int l=16384+i;
   for(int j=4608;j<=4610;j++)glLightfv(l,j,s.color);
   glLightf(l,4617,5.4f);glEnable(l);
  }
 }
 bool Illuminate(){
  bool on=false;
  for(int i=0;i<8;i++){
   Pulse s=pulses[i];double v=s.Power*Exposure;Effect fireball=null;
   foreach(Effect fx in effects)if(fx.kind==3&&Slot(fx.owner)==i&&FlameStrength(fx)>v){v=FlameStrength(fx);fireball=fx;}
   if(v==0&&s.color[0]==0)continue;
   s.color[0]=(float)(2.7*v);s.color[1]=(float)(1.04*v);s.color[2]=(float)(.26*v);
   glLightfv(16384+i,4608,s.color);
   if(v==0)continue;
   on=true;s.position[0]=(float)s.x;s.position[1]=(float)s.y;s.position[2]=(float)s.z;
   if(fireball!=null){s.position[0]=(float)fireball.x;s.position[1]=(float)fireball.y;s.position[2]=(float)fireball.z+.34f;}glLightfv(16384+i,4611,s.position);
  }
  if(on)glEnable(2896);
  return on;
 }
 // The view model uses Blender units while the map uses reduced dimensions.
 void LightHands(Unit eye){
  glEnable(2896);
  Pulse s=pulses[Slot(eye)];
  if(s.Power*Exposure<=0)return;
  glLoadIdentity();
  s.position[0]=(float)(.09*(1-eye.zoom));s.position[1]=-.10f;
  s.position[2]=eye.gun==6?-1.29f:eye.gun<2?-.61f:-.84f;
  glLightfv(16384+Slot(eye),4611,s.position);
 }
 static double Smooth(double t,double a,double b){
  double k=Clamp((t-a)/(b-a),0,1);return k*k*(3-2*k);
 }
 static void Spring(ref double x,ref double speed,double dt,double w){
  double h=speed+w*x,e=M.Exp(-w*dt);
  x=(x+h*dt)*e;speed=(speed-w*h*dt)*e;
 }
 void AdvanceFx(double dt){
  foreach(Unit p in all){
   p.throwTime=M.Max(0,p.throwTime-dt);pulses[Slot(p)].age+=dt;
   p.bolt=M.Max(0,p.bolt-dt);
   Spring(ref p.back,ref p.push,dt,22);
   Spring(ref p.lift,ref p.spin,dt,21);
   Spring(ref p.rise,ref p.riseSpeed,dt,23);
   Spring(ref p.sway,ref p.swaySpeed,dt,24);
  }
 }
 void Discharge(Unit p,double strength){
  Pulse s=pulses[Slot(p)];
  double a=p.a+p.drift+p.sway,d=M.Min(.565,M.Max(0,Ray(p,a)-.07));
  s.age=0;s.seed=cosmetics.NextDouble()*6.283;s.gun=p.gun;
  s.x=p.x+d*M.Cos(a);s.y=p.y+d*M.Sin(a);
  s.z=Base(p)+p.Eye-.029+d*M.Tan(Clamp(p.pitch+p.kick+p.rise,-1.2,1.2));
  s.energy=Sun(s.x,s.y,s.z)?.105:1;EventLan(30,Slot(p),s.x,s.y,s.z,s.energy);
  if(p.gun!=6)return;
  p.bolt=CycleTime;
  double k=strength*(.89+cosmetics.NextDouble()*.22);
  p.push=3.65*k;p.spin=(300+80*cosmetics.NextDouble())*k;
  p.riseSpeed=1.28*k;p.swaySpeed=(cosmetics.NextDouble()-.5)*.55*k;
 }
 void ActionParts(Unit p,double t,double pull){
  glPushMatrix();glTranslated(-pull,0,.013);
  glRotated(-36*(Smooth(t,.29,.39)-Smooth(t,.76,.84)),1,0,0);
  glTranslated(0,0,-.013);Material("rifle/Ferrolho",p.a,LightAt(p));glPopMatrix();
  double u=t-.477;
  if(u<0||u>.39)return;
  glPushMatrix();glTranslated(-.043-.17*u,-.043-1.52*u,.044+1.43*u-5.1*u*u);
  glRotated(1540*u,1,1,.2);Barrel(0,0,-.029,.055,.007,0xf6bd50);
  Barrel(0,0,-.032,.004,.009,0x986525);Barrel(0,0,.026,.008,.005,0xe1ab49);glPopMatrix();
 }
 // Local forward is +X. Radial fan and smoke share the exact barrel transform.
 void Plume(Unit p,double x,double z){
  Pulse s=pulses[Slot(p)];double t=s.age;
  if(s.gun!=p.gun||t>=.44)return;
  glPushMatrix();glTranslated(x,0,z);
  glEnable(3042);glDepthMask(0);
  if(s.Power*Exposure>0){
   glBlendFunc(770,1);
   double intensity=Exposure*s.Power;
   for(int j=0;j<3;j++){
    glBegin(6);Color3(j==0?0xff8a22:0xffefae,1,intensity);glVertex3d(.015,0,0);
    for(int i=0;i<=24;i++){
     double a=(i%24)*PI/12+s.seed+j,rand=.5+.5*M.Sin(a*13+s.seed*27+j*4);
     double r=j==0?.17:j==1?.035+(i%2)*(.056+.107*rand):.053;
     Color3(j==1?0xffa422:0xff7818,1,0);
     glVertex3d(j==1?.24*rand:.045,r*M.Cos(a),r*M.Sin(a));
    }glEnd();
   }
   glBlendFunc(770,771);
  }
  if(t>.035){
   double k=(t-.035)/.405;
   for(int i=0;i<10;i++){
    double f=i*.1,u=k*(.25+f),r=.011+.034*u;
    double y=.019*M.Sin(6*u+s.seed+4*f)+.035*u,h=.23*u+.02*M.Cos(8*u+f);
    glBegin(6);Color3(0xe4e7ed,1,.32*(1-k));glVertex3d(u*.13,y,h);
    for(int j=0;j<=10;j++){double a=j*PI/5;Color3(0xc9cfd6,1,0);glVertex3d(u*.13,y+r*M.Cos(a),h+r*M.Sin(a));}glEnd();
   }
  }
  glDepthMask(1);glDisable(3042);glPopMatrix();
 }
}
