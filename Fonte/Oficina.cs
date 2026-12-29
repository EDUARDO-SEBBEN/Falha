using System;
using M=System.Math;
partial class Falha {
 static readonly string[] items={"glock17","desert","ak47","m4a1","mp5","p90","rifle","faca"};
 static readonly double[] muzzle={.16,.206,.593,.616,.391,.346,.855,0};
 static readonly double[] sights={.044,.053,.081,.10,.082,.133,.115,0};
 void Firearm(Unit p,bool bot){
  int g=p.gun;string key=items[g]+"/";
  bool handgun=g<2;
  double re=M.Sin(PI*Clamp(p.reload/reload[g],0,1)),kick=Clamp(p.flash/.054,0,1);
  if(detail){glEnable(3553);glBindTexture(3553,11);}
  Mesh(key+"Base");
  if(handgun){
   glPushMatrix();glTranslated(-.033*M.Sin(kick*PI),0,0);Mesh(key+"Slide");glPopMatrix();
  }
  glPushMatrix();glTranslated(g==5?.064*re:0,0,(g==5?.149:-.165)*re);Mesh(key+"Pente");glPopMatrix();glDisable(3553);
  if(detail){glEnable(3553);glBindTexture(3553,cloth);}
  ArmsAt(p,bot);
  glDisable(3553);
  Plume(p,muzzle[g],.019);
  if(detail&&p.flash>-.19&&p.flash<.054){
   double t=.054-p.flash;glPushMatrix();glTranslated(.032-t*.41,-.044-t*1.69,.052+t*1.32-t*t*5.1);
   glRotated(1620*t,1,1,.3);Barrel(0,0,-.015,.031,.006,0xe2a946);glPopMatrix();
  }
 }
 void Hands(Unit p){armTeam=p.side;
  // Keep the scale of the view model stable while the field of view changes.
  glMatrixMode(5889);glLoadIdentity();
  double aspect=(double)vw/vh,half=.04*.566/(1+p.zoom*.22);
  glFrustum(-half*aspect,half*aspect,-half,half,.04,8);glMatrixMode(5888);
  if(p.throwTime>0){ThrowPose(p,true);return;}
  if(p.gun>=6){FirstPerson(p);return;}
  glClear(256);glLoadIdentity();
  int g=p.gun;double z=p.zoom,breath=M.Sin(elapsed*1.73)*.0026;
  double walk=M.Sin(p.bob)*.009*M.Min(1,p.speed)*(1-z),re=M.Sin(PI*p.reload/reload[g]);
  double inspect=M.Sin(PI*p.inspect/1.55),run=p.sprint?1:0;
  glTranslated((g<2?.129:.154)*(1-z)+walk-.068*re-.056*inspect,
    (-.163+breath-M.Abs(walk))*(1-z)-sights[g]*z-p.swap*.23-.027*p.z+.048*re-.045*run,
    (g<2?-.398:-.449)+p.kick*.69-.089*re-.04*inspect);
  glRotated(90,0,0,1);glRotated(90,0,1,0);
  glRotated(8.4*(1-z)+inspect*36+run*17,0,0,1);
  glRotated(-4*(1-z)-p.kick*108+run*9,0,1,0);
  glRotated(-29*re-34*inspect,1,0,0);
  Firearm(p,false);
 }
 void Gate(int x){
  glPushMatrix();glTranslated(x+.5,15.5,.68);glScaled(.976,6.08,.975);
  glEnable(3553);glBindTexture(3553,11);Mesh("porta/Base");glDisable(3553);glPopMatrix();
  for(int j=0;j<8;j++)Box(x+.069+.122*j,15.5,.535,.066,.99,.072,j%2==0?0xffb844:0x273340);
 }
 void Device(){
  glPushMatrix();glTranslated(bomb.x,bomb.y,.008);Mesh("c4/Base");
  Box(0,.046,.145,.107,.029,.007,beep<.135?0xff3d19:0x4d211e);
  for(int j=0;j<5;j++)Box(-.047+.023*j,.046,.151,.009,.015,.004,0xffd194);
  glPopMatrix();
 }
 int SiteColor(int id){return id==0?0xff994b:0x47dfd3;}
 void Area(int id){
  Pt s=sites[id];int col=SiteColor(id);
  glDisable(3553);Ring(s.x,s.y,.013,2.45,.043,col);
  Ring(s.x,s.y,.012,2.32,.014,col);
  for(int i=0;i<48;i++){
   double a=PI*i/24;
   glPushMatrix();glTranslated(s.x+2.389*M.Cos(a),s.y+2.389*M.Sin(a),.015);
   glRotated(i*7.5,0,0,1);Box(0,0,0,.097,.071,.004,col);glPopMatrix();
  }
  string[] letters=id==0?new[]{"01110","10001","11111","10001","10001"}:new[]{"11110","10001","11110","10001","11110"};
  glPushMatrix();glTranslated(s.x,s.y,.017);
  for(int r=0;r<5;r++)for(int k=0;k<5;k++)if(letters[r][k]=='1')Box((k-2)*.208,(r-2)*.208,0,.211,.211,.006,col);
  glPopMatrix();
  glPushMatrix();glTranslated(s.x,15.5,.563);glScaled(1.24,1,.88);Mesh("posto/Base");
  for(int sign=-1;sign<=1;sign+=2){
   for(int r=0;r<5;r++)for(int k=0;k<5;k++)if(letters[r][k]=='1')Box(sign*(k-2)*.042,sign*.054,1.35+(2-r)*.061,.043,.008,.063,col);
   Box(0,sign*.051,1.515,.83,.008,.015,col);
  }
  glPopMatrix();glEnable(3553);glBindTexture(3553,5);
 }
}
