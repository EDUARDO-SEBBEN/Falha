using System;
using M=System.Math;
partial class Falha{
 void Decorate(Face f,bool far){string level=far?"/Far":"/Base";
  glPushMatrix();Vec p=f.At(.5,0,0);Translate(p);glRotated(M.Atan2(f.dy,f.dx)*180/PI,0,0,1);
  glBindTexture(3553,11);Mesh("fachada"+level);
  if(WallId(f)==0&&f.id%7!=0){
   if(f.id%3==1)Mesh("janela"+level);
   else if(f.id%5==2)Mesh("duto"+level);
  }
  glPopMatrix();
 }
 void Poster(Face f,bool hi){
  glEnable(3553);glBindTexture(3553,17);Color3(0xe5e1d5,.89,.91);glBegin(8);
  for(int k=0;k<=26;k++){
   double a=k/26.0,u=.28+.417*a,v=.593+.012*M.Sin(k*2.76)+.026*M.Cos(k*1.2)+.068*M.Pow(a,6);
   glTexCoord2d(a,0);DecalPoint(f,u,v,hi);
   glTexCoord2d(a,1);DecalPoint(f,u+.01,1.181+.008*M.Cos(k*1.7)-.042*M.Pow(1-a,7),hi);
  }
  glEnd();glDisable(3553);
 }
 void DoorHardware(int x,int y){
  for(int i=-1;i<=1;i+=2)if(map[x,y+i]==0||map[x,y+i]==4){
   glPushMatrix();glTranslated(x+.5,y+.5+i*.524,0);Mesh("trava/Base");glPopMatrix();
  }
 }
 void Skyline(Unit eye){
  double u=eye.a/(PI*2),v=.515+eye.pitch/PI;
  double h=M.Atan(M.Tan(fov*PI/360)*H/W/(1+(eye.gun==6?2.85:.42)*eye.zoom))/PI;
  double w=h*.5*vw/vh;
  glEnable(3553);glBindTexture(3553,16);Color3(0xffffff);glBegin(7);
  glTexCoord2d(u-w,v-h);glVertex3d(-1,-1,0);glTexCoord2d(u+w,v-h);glVertex3d(1,-1,0);
  glTexCoord2d(u+w,v+h);glVertex3d(1,1,0);glTexCoord2d(u-w,v+h);glVertex3d(-1,1,0);
  glEnd();glDisable(3553);
 }
 void Shadows(Unit eye){
  if(!detail)return;
  foreach(Unit q in all)if(q!=eye&&q.hp>0&&eye.D(q)<14&&Sun(q.x,q.y,.93)){
   for(int i=0;i<5;i++){
    double x=q.x+i*.092,y=q.y+i*.061;
    if(map[(int)x,(int)y]==0)Contact(x,y,Floor(x,y)+.007,.162+.013*i);
   }
  }
 }
}
