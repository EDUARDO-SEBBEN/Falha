using System;
using System.Windows.Forms;
using M=System.Math;
partial class Falha {
 const double ReplayTime=.94;
 readonly Unit deathCamera=new Unit();
 Unit watching;
 double deathAngle,transition,deathStart19;bool skip19;
 bool DeadLan {get{return Lan&&me!=null&&me.hp==0;}}
 bool Falling {get{return DeadLan&&me.fallen&&!skip19&&me.sinceDeath<ReplayTime&&(test||Now17-deathStart19<ReplayTime);}}
 bool Ally(Unit p){
  return p!=null&&p!=me&&p.side==team&&p.hp>0&&roster[Slot(p)]!=null&&all[Slot(p)]==p;
 }
 void PickAlly(int direction){
  int start=watching==null?me.id:watching.id;
  for(int i=1;i<=4;i++){
   Unit p=all[team*4+((start+i*direction+8)%4)];
   if(!Ally(p))continue;
   if(watching!=p){lastSubject=null;watching=p;transition=.13;}
   return;
  }
  watching=null;
 }
 void CycleAlly(int direction){
  if(!DeadLan||paused||menu||finish>0)return;
  if(Falling){skip19=true;watching=null;}
  PickAlly(direction);
 }
 void Death(Unit p){
  if(!Lan||p.fallen)return;
  p.fallen=true;p.sinceDeath=0;
  p.fallSign=Ray(p,p.a+PI)>.68?-1:1;
  if(p!=me)return;
  deathStart19=Now17;skip19=false;watching=null;lastSubject=null;PickAlly(1);shop=false;tap=fire=aim=false;commands.Clear();keys.Clear();
  double best=-1;
  for(int j=0;j<12;j++){
   double a=p.a+PI*.62+j*PI/6;
   double clearance=M.Min(1.65,Ray(p,a)-.16)-.08*(1-M.Cos(a-p.a-PI*.62));
   if(clearance>best){best=clearance;deathAngle=a;}
  }
 }
 void StepSpectator(double dt){
  if(!Lan)return;
  foreach(Unit p in all)if(p.fallen&&p.sinceDeath<2)p.sinceDeath+=dt;
  transition=M.Max(0,transition-dt);
  if(DeadLan){
   if(!Ally(watching))PickAlly(1);
   if(Falling&&watching!=null)transition=.13;
  }
 }
 Unit Viewpoint(){
  if(me.hp>0)return me;
  if(!Lan)return allFirst();
  if(!me.fallen)Death(me);
  if(!Falling){
   if(!Ally(watching))PickAlly(1);
   return watching??deathCamera;
  }
  double t=me.sinceDeath,s=Smooth(t,0,.83);
  double d=M.Max(.02,M.Min(.84+.68*s,Ray(me,deathAngle)-.14));
  Unit cam=deathCamera;
  cam.x=me.x+d*M.Cos(deathAngle);cam.y=me.y+d*M.Sin(deathAngle);
  double z=M.Min(1.54,Base(me)+.88+.3*s+me.z*(1-s));
  cam.z=z-.68-Base(cam);
  double shift=.18*me.fallSign*s;
  double dx=me.x+shift*M.Cos(me.a)-cam.x,dy=me.y+shift*M.Sin(me.a)-cam.y;
  cam.a=M.Atan2(dy,dx);cam.pitch=M.Atan2(Base(me)+.45-.28*s+me.z*(1-s)-z,Len(dx,dy));
  return cam;
 }
 // Smooth only the observed viewpoint. Never feed interpolated positions into simulation or packets.
 struct CameraPose{
  public double x,y,z,a,pitch,duck;
  public CameraPose(Unit p){x=p.x;y=p.y;z=p.z;a=p.a;pitch=p.pitch;duck=p.duck;}
  public void Apply(Unit p){p.x=x;p.y=y;p.z=z;p.a=a;p.pitch=pitch;p.duck=duck;}
 }
 CameraPose lastView;
 Unit lastSubject;
 double lastTime;
 void RenderView(Unit eye){
  if(!DeadLan||eye==deathCamera){lastSubject=null;World(eye);return;}
  var snapshot=new CameraPose(eye);
  double dt=netTime-lastTime;
  if(eye==lastSubject&&dt>0&&dt<.1&&Len(lastView.x-eye.x,lastView.y-eye.y)<.25){
   double w=M.Exp(-dt*63);
   double x=eye.x+(lastView.x-eye.x)*w,y=eye.y+(lastView.y-eye.y)*w;
   if(Free(x,y)){eye.x=x;eye.y=y;}
   eye.z+=(lastView.z-eye.z)*w;eye.duck+=(lastView.duck-eye.duck)*w;
   eye.a+=M.IEEERemainder(lastView.a-eye.a,2*PI)*w;
   eye.pitch+=(lastView.pitch-eye.pitch)*w;
  }
  lastView=new CameraPose(eye);lastTime=netTime;lastSubject=eye;
  try{World(eye);}finally{snapshot.Apply(eye);}
 }
 void SpectatorHud(Unit eye){
  if(Falling){
   Rect(0,0,W,H,0x081219,(int)(110*Smooth(me.sinceDeath,.76,ReplayTime)));
   return;
  }
  if(transition>0)Rect(0,0,W,H,dark,(int)(110*Smooth(transition,0,.13)));
  if(finish>0)return;
  if(eye==deathCamera){Txt("SEM ALIADOS VIVOS    /    AGUARDE A RODADA",640,340,19,mint,true);return;}
  Rect(405,578,470,80,0x08161e,226);Rect(405,578,470,3,mint);
  Txt("ASSISTINDO    /    "+NameOf(eye),640,588,20,white,true);
  Txt("Scroll ou cliques para trocar    •    "+LabelKey(Keys.Tab)+" para o placar",640,623,14,mint,true);
  if(eye.use>0){Rect(405,655,(int)(470*eye.use/Duration(eye)),3,orange);}
 }
 // Local render transforms only. Living rigs and hit tests use their original pose.
 void FallenBody(Unit p){
  double t=p.sinceDeath,k=Smooth(t,0,.39),fall=Smooth(t,.14,.69);
  double bounce=M.Sin(PI*Smooth(t,.69,.88)),dir=p.fallSign;
  double z=p.z>0?M.Max(0,p.z+p.vz*t-4.4*t*t):0;
  double hip=(.935-.36*k-.34*fall+.047*bounce)*(1-.32*p.duck*(1-fall));
  double hipX=dir*(.14*k+.29*fall);
  double tilt=dir*(87*fall-5*bounce)-12*k*(1-fall);
  Tint(p);armTeam=p.side;
  glPushMatrix();glTranslated(p.x,p.y,Base(p)+z-.37*Smooth(t,1.23,1.85));
  glRotated(p.a*180/PI,0,0,1);glScaled(.46,-.46,.46);
  string id=p.side==1?"definimigo/":"inimigo/";
  if(detail){glEnable(3553);glBindTexture(3553,cloth);}
  for(int sign=-1;sign<=1;sign+=2){
   string suffix=sign<0?".R":".L";double y=.104*sign;
   Vec a=new Vec(0,y,.935),b=new Vec(.034,y,.518),c=new Vec(0,y,.106),knee,foot;
   LegPose(p,sign,out knee,out foot);
   Vec h=new Vec(hipX,y,hip);
   foot=foot*(1-k)+new Vec(-dir*(.31+.045*sign)*fall,y*(1+.55*fall),.106)*k;
   Vec axis=(foot-h).Unit;
   Vec joint=(h+foot)*.5+new Vec(-axis.z,0,axis.x)*M.Sqrt(M.Max(.001,.427*.427-(foot-h).Dot(foot-h)*.25));
   if(joint.z<.14)joint.z=.14;
   Link(id+"Coxa"+suffix,a,b,h,joint);Link(id+"Joelho"+suffix,b,c,joint,foot);
   glPushMatrix();Translate(foot-c);glRotated(sign*35*fall,0,0,1);Mesh(id+"Tornozelo"+suffix);glPopMatrix();
  }
  glTranslated(hipX,0,hip);glRotated(tilt,0,1,0);glRotated((p.id%2==0?1:-1)*12*fall,1,0,0);
  glTranslated(0,0,-.935);glScaled(1,1,1-.32*p.duck*(1-fall));
  Mesh(id+"Quadril");Mesh(id+"Coluna");Mesh(id+"Cabeca");
  glDisable(3553);glTranslated(.37,-.057,1.414);
  glRotated(-p.pitch*180/PI*(1-k)+dir*15*k,0,1,0);Held(p,true);
  glPopMatrix();
 }
}
