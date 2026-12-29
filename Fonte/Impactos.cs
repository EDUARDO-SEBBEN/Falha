using System;
using M=System.Math;
partial class Falha {
 enum Matter {Cal,Madeira,Metal}
 struct Chip {
  public Vec pos,velocity;
  public double time,total,size;
  public int color,kind;
 }
 readonly Chip[] debris=new Chip[512];
 int cursorFx,bounces;
 double RandFx(){return cosmetics.NextDouble();}
 void Impact(double x,double y,double z,double nx,double ny,Matter type){
  Vec n=new Vec(nx,ny,0),side=new Vec(-ny,nx,0);
  for(int i=0;i<(type==Matter.Metal?13:21);i++){
   bool haze=type==Matter.Cal&&i<13||type==Matter.Madeira&&i<6;
   bool spark=type==Matter.Metal;
   double size=haze?.07+.089*RandFx():spark?.005:.008+.012*RandFx();
   double life=haze?.83+.29*RandFx():spark?.15+RandFx()*.34:.86+RandFx()*.48;
   Vec v=(n*(.31+RandFx()*1.32)+side*(RandFx()*2-1)+new Vec(0,0,RandFx()*2.05-.35))*(haze?.37:spark?1.93:1);
   int color=spark?(i%3==0?0xff9e25:0xffdf75):type==Matter.Madeira?(haze?0xc49867:i%2==0?0xe5b06c:0x995931):haze?0xebe3d1:i%2==0?0xcab898:0xf6edde;
   debris[cursorFx++%debris.Length]=new Chip{pos=new Vec(x,y,z)+n*.024,velocity=v,total=life,time=life,size=size,color=color,kind=haze?0:spark?2:type==Matter.Madeira?3:1};
  }
 }
 void StepChips(double dt){
  for(int i=0;i<debris.Length;i++){
   if(debris[i].time<=0)continue;
   Chip c=debris[i];c.time-=dt;
   Vec v=c.velocity,q=c.pos+v*dt;
   if(c.kind==0){v=v*M.Exp(-dt*2);v.z+=.19*dt;}
   else v.z-=8.9*dt;
   if(q.x<0||q.x>=33||q.y<0||q.y>=33){debris[i].time=0;continue;}
   if(map[(int)q.x,(int)q.y]!=0&&map[(int)c.pos.x,(int)c.pos.y]==0){
    q.x=c.pos.x;q.y=c.pos.y;v.x*=-.28;v.y*=-.28;
   }
   double h=(training?0:Floor(q.x,q.y))+.022;
   if(q.z<h){q.z=h;if(v.z<-.43){v.z*=-.39;bounces++;}else v.z=0;v.x*=.65;v.y*=.65;}
   c.pos=q;c.velocity=v;debris[i]=c;
  }
 }
 void DrawDebris(Unit eye){
  double a=eye.a+eye.drift+eye.sway;
  Vec right=new Vec(-M.Sin(a),M.Cos(a),0),up=new Vec(0,0,1);
  glEnable(3042);glDepthMask(0);
  for(int pass=0;pass<2;pass++){
   if(pass==1)glBlendFunc(770,1);
   for(int i=0;i<debris.Length;i++){
    Chip c=debris[i];if(c.time<=0||(c.kind==2)!=(pass==1))continue;
    double f=c.time/c.total,r=c.size;Vec p=c.pos;
    if(c.kind==0){
     r*=.33+1.26*(1-f);
     glBegin(6);Color3(c.color,1,.54*f);VertexFx(p);Color3(c.color,1,0);
     for(int k=0;k<=10;k++)VertexFx(p+right*(r*M.Cos(k*PI/5))+up*(r*M.Sin(k*PI/5)));glEnd();
    }else{
     double t=c.time*19+i;Vec w=right*(r*M.Cos(t))+up*(r*M.Sin(t));
     Vec h=pass==1?c.velocity*(-.037):(right*(-r*M.Sin(t))+up*(r*M.Cos(t)))*(c.kind==3?3.4:1.3);
     glBegin(7);Color3(c.color,1,M.Min(1,f*4));VertexFx(p-w);VertexFx(p+w);
     Color3(c.color,.74,pass==1?0:M.Min(1,f*4));VertexFx(p+h+w*.32);VertexFx(p+h-w*.32);glEnd();
    }
   }
  }
  glBlendFunc(770,771);glDepthMask(1);glDisable(3042);
 }
 void VertexFx(Vec v){glVertex3d(v.x,v.y,v.z);}
 void BotTrajectory(Unit p,Unit enemy,bool hitBody){
  double dist=p.D(enemy),a=p.Angle(enemy)+(hitBody?0:(RandFx()<.5?-1:1)*(.24+RandFx()*.5)/M.Max(1,dist));
  double dz=(Base(enemy)+enemy.Eye-.1-Base(p)-p.Eye)/M.Max(dist,.1);
  double d=Ray(p,a),dx=M.Cos(a),dy=M.Sin(a);
  Pierce(p,dx,dy,dz,hitBody?M.Min(d,dist):d);
  if(!hitBody&&d<38)Trace(p,dx,dy,dz,d,false);
 }
}
