using System;
using M=System.Math;
partial class Falha {
 void CheckTwelve(){
  for(int g=0;g<8;g++)for(int j=1;j<=11;j++){
   Zone region=(Zone)j;int n=HitDamage(g,region,0,0,false);
   Assert(n>HitDamage(g,region,g==7?.9:25,0,false),"queda por distancia");
   Assert(n>HitDamage(g,region,0,0,true),"barreira");
   Assert((n>HitDamage(g,region,0,2,false))==(j==1||j==3||j==4),"armadura");
  }
  Practice();Unit q=all[4];q.x=me.x;q.y=me.y-3;q.a=PI/2;
  bool[] seen=new bool[12];
  for(int side=0;side<4;side++){
   q.a=side*PI/2;
   for(int col=-32;col<=32;col++)for(int row=1;row<=110;row++){
    double dx=.008*col/3,dy=-M.Sqrt(1-dx*dx),limit=4;
    Zone part=Intersect(me,q,dx,dy,(row*.008-me.Eye)/3,ref limit);seen[(int)part]=true;
   }
  }
  for(int j=1;j<12;j++)Assert(seen[j],"zona inacessivel "+location[j]);
  q.a=PI/2;
  double best=6;Assert(Intersect(me,q,0,-1,(.79-me.Eye)/3,ref best)==Zone.Head,"cabeca");
  q.duck=1;best=6;Assert(Intersect(me,q,0,-1,(.79-me.Eye)/3,ref best)==Zone.None,"abaixou");
  q.duck=0;best=2;Assert(Intersect(me,q,0,-1,0,ref best)==Zone.None,"parede");
  q.x+=.19;best=6;Assert(Intersect(me,q,0,-1,0,ref best)==Zone.None,"fora da silhueta");
  q.x=me.x;me.gun=6;me.pitch=M.Atan((.79-me.Eye)/3);Shoot(me);Assert(hitZone==Zone.Head&&q.hp==0,"impacto na mira");Render("precisao.png");
  Practice();me.pitch=-.21;Throw(false);Throw(true);int ammo=me.ammo[2];Shoot(me);
  Assert(effects.Count==1&&me.ammo[2]==ammo,"bloqueio");
  Effect e=effects[0];
  for(int i=1;i<=310;i++){
   TickGame(.01);
   if(i==18)Render("preparo.png");
   if(i==49){Assert(e.angle>0&&e.y<me.y,"giro");Render("voo.png");}
   if(i==176){Assert(e.kind==3&&e.bounces>0,"explosao");me.y=e.y+3.4;me.pitch=-.106;Render("fogo.png");}
   if(i==216){Assert(FlameStrength(e)==0,"apaga");Render("residuo.png");}
  }
  Assert(!effects.Contains(e),"limpeza");Throw(true);
  for(int i=0;i<18;i++)TickGame(.01);Render("preparo-smoke.png");
  Assert(glGetError()==0,"GL12");
 }
}
