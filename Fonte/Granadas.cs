using System;
using M=System.Math;
partial class Falha{
 const double Prep=.34,ThrowDuration=.66,FlameLife=1.44;
 void Toss(Unit p,bool smoke,Unit target=null){
  if(p.hp<=0||p.throwTime>0||p.bolt>0||p.reload>0||elapsed<BuySeconds||p.use>0||(smoke?!p.smoke:!p.he))return;
  if(training&&effects.Count>=16)effects.RemoveAt(0);
  if(!training){if(smoke)p.smoke=false;else p.he=false;}
  p.throwTime=ThrowDuration;p.tossSmoke=smoke;p.inspect=0;Sound(GrenadeSound,p);
  double a=target==null?p.a:p.Angle(target),pitch=target==null?Clamp(p.pitch,-1.02,.9):0;
  double speed=target==null?7.8*M.Cos(pitch):Clamp(p.D(target)*(smoke?.48:1.02),1,8);
  double flight=smoke?1.37:1.62;
  effects.Add(new Effect{owner=p,x=p.x,y=p.y,z=Base(p)+p.Eye,kind=smoke?1:0,life=flight,flight=flight,
   sx=p.x,sy=p.y,vx=speed*M.Cos(a)+p.vx*.21,vy=speed*M.Sin(a)+p.vy*.21,vz=2.46+6.8*M.Sin(pitch),spin=16+RandFx()*6});
 }
 bool Solid(double x,double y,double z){
  if(x<1||y<1||x>=32||y>=32)return true;
  int tile=map[(int)x,(int)y];return tile>0&&z<(tile==1?1.91:1.46);
 }
 void Flight(Effect e,double dt){
  double age=e.flight-e.life;
  if(age<=Prep){
   e.x=e.owner.x;e.y=e.owner.y;e.z=Base(e.owner)+e.owner.Eye-.07;
   e.sx=e.x;e.sy=e.y;
   if(e.owner.hp<=0){e.vx=e.vy=e.vz=0;e.life=e.flight-Prep;}
   return;
  }
  if(age-dt<=Prep)Sound(GrenadeSound,e);
  double oldZ=e.z;
  e.vz-=10.8*dt;e.z+=e.vz*dt;
  double nx=e.x+e.vx*dt,ny=e.y+e.vy*dt;
  if(Solid(nx+M.Sign(e.vx)*.043,e.y,e.z))e.vx*=-.46;else e.x=nx;
  if(Solid(e.x,ny+M.Sign(e.vy)*.043,e.z))e.vy*=-.46;else e.y=ny;
  if(!training&&Roof(e.x,e.y)&&e.z>1.64&&oldZ<=1.64){e.z=1.64;e.vz=-M.Abs(e.vz)*.43;}
  double ground=Base(e)+.056;
  int block=map[(int)e.x,(int)e.y];
  if(block!=0)ground=M.Max(ground,block==1?1.907:1.454);
  if(!training&&Roof(e.x,e.y)&&oldZ>=1.87)ground=M.Max(ground,1.9);
  if(e.z<=ground){
   e.z=ground;
   if(e.vz< -1.3){Sound(GrenadeSound,e);e.bounces++;e.vz*=-.38;e.vx*=.53;e.vy*=.53;e.spin*=.58;}
   else{e.vz=0;double drag=M.Exp(-dt*9);e.vx*=drag;e.vy*=drag;e.spin*=drag;}
  }
  e.angle+=dt*e.spin;
 }
 void Detonate(Effect e){
  Sound(2,e);
  foreach(Unit q in all)if(q.hp>0&&(q==e.owner||q.side!=e.owner.side)&&q.D(e)<4&&Clear(q,e,false)){
   double h=e.z-Base(q)-q.z-.34,d=Len(q.D(e),h);
   if(d<4)Damage(q,e.owner,(int)(145*(1-d/4)),false,Zone.Blast);
  }
  e.kind=3;e.life=FlameLife;
 }
 void Canister(Effect e){
  if(e.flight-e.life<Prep)return;
  double floor=Base(e);
  if(e.z<floor+1.4)Contact(e.x,e.y,floor+.012,.095);
  glPushMatrix();glTranslated(e.x,e.y,e.z);glRotated(e.angle*180/PI,1,.52,.16);
  glScaled(.76,.76,.76);Mesh(e.kind==1?"m18/Base":"m67/Base");glPopMatrix();
 }
 static Vec ThrowWrist(double t){
  double draw=Smooth(t,0,.13),wind=Smooth(t,.09,.245),send=Smooth(t,.245,.389),drop=Smooth(t,.41,.66);
  return new Vec(-.155-.135*wind+.46*send-.285*drop,-.064-.066*wind+.083*send,-.35+.293*draw+.072*wind-.058*send-.362*drop);
 }
 void ThrowPose(Unit p,bool first){
  double t=ThrowDuration-p.throwTime,send=Smooth(t,.245,.389);
  Vec wrist=ThrowWrist(t);
  if(first){glClear(256);glLoadIdentity();glTranslated(.122,-.032,-.54);glRotated(90,0,0,1);glRotated(90,0,1,0);}
  if(detail){glEnable(3553);glBindTexture(3553,cloth);}
  Grip(-1,new Vec(-.353,-.167,-.165),wrist,true,!first);
  double pull=Smooth(t,.145,.253);
  Grip(1,new Vec(-.4,.233,-.188),wrist+new Vec(.092-.115*pull,.084+.298*pull,.082-.36*pull),false,!first);
  glDisable(3553);
  if(t<Prep){
   glPushMatrix();Translate(wrist+new Vec(.083,.025,.035));glRotated(-16+20*send,0,1,0);
   Mesh(p.tossSmoke?"m18/Base":"m67/Base");glPopMatrix();
  }
 }
 double FlameStrength(Effect e){return Exposure*2.05*(1-Smooth(FlameLife-e.life,.03,.245));}
 void Puff(Vec p,Vec width,Vec up,int color,int border,double alpha){
  glBegin(6);Color3(color,1,alpha);VertexFx(p);Color3(border,1,0);
  for(int k=0;k<=14;k++){double a=PI*k/7;VertexFx(p+width*M.Cos(a)+up*M.Sin(a));}glEnd();
 }
 void Explosion(Effect e,Unit eye){
  double t=FlameLife-e.life,a=eye.a+eye.drift+eye.sway;
  Vec right=new Vec(-M.Sin(a),M.Cos(a),0),up=new Vec(0,0,1),p=new Vec(e.x,e.y,e.z+.033);
  glEnable(3042);glDepthMask(0);glBlendFunc(770,771);
  // Soft residual smoke is purely visual, with no gameplay occlusion.
  double vapor=Smooth(t,.09,.34)*(1-Smooth(t,.36,FlameLife));
  if(vapor>0)for(int j=0;j<12;j++){
   double k=j*2.398,rad=.12+.13*t+.047*M.Sin(j*6.8);
   Vec q=p+new Vec(.24*M.Sin(k)*t+.15*t,.19*M.Cos(k)*t,(.21+.07*(j%5))*t);
   Puff(q,right*rad,up*(rad*1.21),j%2==0?0x776c60:0x514d4a,0xafa196,.158*vapor);
  }
  glBlendFunc(770,1);
  double burn=1-Smooth(t,.08,.43),strength=.34+.66*Exposure;
  if(burn>0){
   double grow=.06+.69*Smooth(t,0,.17);
   Puff(p,right*grow*1.38,up*grow,0xffac36,0xc52a06,.38*burn*strength);
   for(int j=0;j<19;j++){
    double k=j*2.398+.8*e.x,d=grow*(.21+.48*(.5+.5*M.Sin(j*3.78))),h=.17+.26*(.5+.5*M.Cos(k*4.2));
    Vec q=p+new Vec(M.Cos(k)*d,M.Sin(k)*d,h*grow+.56*t);
    double r=(.082+.108*(j%4)/3.0)*burn;
    double tongue=.22+.53*M.Abs(M.Sin(k*3.19));
    Vec tip=up*(tongue*grow)+right*(.15*M.Sin(k*5)*grow);
    Puff(q+tip*.45,right*r*.67,tip*.83,0xff5808,0xa82000,.64*burn*strength);
    Puff(q,right*r,up*(r*1.8)+right*(.17*M.Sin(k)*grow),j%3==0?0xffde71:0xff5106,0xac1900,.61*burn*strength);
   }
   Puff(p+up*.125,right*.48,up*.37,0xfff6ce,0xff9808,Exposure*(1-Smooth(t,.015,.15)));
  }
  if(t<.71)for(int i=0;i<(detail?28:12);i++){
   double k=i*2.4,span=1.06+.37*(i%6);
   Vec vel=new Vec(M.Cos(k)*span,M.Sin(k)*span,1.2+.43*(i%7)-t*4.9);
   Vec q=p+vel*t;
   if(q.z<Base(e)||Solid(q.x,q.y,q.z))continue;
   Puff(q,right*.017,vel*.057+up*(-.14*t),0xffed98,0xff5f0c,(1-t/.71)*strength);
  }
  glBlendFunc(770,771);glDepthMask(1);glDisable(3042);
 }
}
