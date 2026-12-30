using System;
using System.Windows.Forms;
using System.Collections.Generic;
using M=System.Math;
partial class Falha {
 int shots,hits,kills,level=1,limit=120;double react,startAt,sens=1,fov=92,fps,frameMs,perfTime;int framesCount;
 bool debug=true,detail=true;string[] levels={"Fácil","Médio","Difícil","Especialista"};
 class Mark:Pt{public Face face;public bool vertical;public double z,t;}
 List<Mark> marks=new List<Mark>();
 void Practice(){
 StartGame(0);training=true;carrier=null;looseC4=null;Build();shop=false;elapsed=16;me.x=16.5;me.y=24.5;me.a=-PI/2;
 me.primary=me.gun=2;me.he=me.smoke=true;me.kit=false;
 for(int i=1;i<=3;i++)all[i].hp=0;
 for(int i=4;i<8;i++){
 Unit p=all[i];p.x=11.5+(i-4)*3.33;p.y=16-(i-4)*3;p.vest=0;
 }
 shots=hits=kills=0;react=0;startAt=elapsed;CaptureMouse();
 }
 void TargetTick(double dt){
 for(int i=4;i<8;i++){
 Unit q=all[i];
 if(q.hp==0){if((q.wait-=dt)<=0){q.hp=100;startAt=elapsed;}continue;}
 if(i==5||i==7)q.x=11.5+(i-4)*3.33+1.39*M.Sin((i==5?1.48:2.25)*elapsed);
 }
 if(me.hp<=0){me.hp=100;me.x=16.5;me.y=24.5;}
 }
 void Settings(Keys k){
 if(k==Keys.F1)debug=!debug;
 if(k==Keys.F2)level=(level+1)%4;
 if(k==Keys.F3)limit=limit==60?90:limit==90?120:limit==120?144:60;
 if(k==Keys.F4&&!Key(Keys.Menu))detail=!detail;
 if(k==Keys.F5||k==Keys.F6)sens=Clamp(sens+(k==Keys.F5?-.1:.1),.2,3);
 if(k==Keys.F7||k==Keys.F8)fov=Clamp(fov+(k==Keys.F7?-2:2),74,112);
 if(k==Keys.F9||k==Keys.F10)volume=Clamp(volume+(k==Keys.F9?-.1:.1),0,1);
 }
 void ConfigLine(int y){
 Txt("F1  FPS     F2  Bots "+levels[level]+"     F3  "+limit+" FPS     F4  Detalhes "+(detail?"altos":"baixos"),640,y,16,mint,true);
 Txt("F5/F6  Mouse "+sens.ToString("0.0")+"     F7/F8  FOV "+fov+"°     F9/F10  Volume "+M.Round(volume*100)+"%",640,y+25,16,white,true);
 }
 void PracticeHud(){
 Rect(323,15,634,81,dark,235);
 Txt("TREINO    /    "+shots+" tiros    /    "+hits+" acertos    /    "+(shots>0?M.Round(100.0*hits/shots):0)+"%    /    "+kills+" baixas",640,25,20,mint,true);
 Txt("1 a 8   armas      T   reiniciar      G / F   granadas      Reação   "+(react>0?M.Round(react*1000)+" ms":"—"),640,61,16,white,true);
 }
 void Extras(Unit eye){
 glEnable(32823);glPolygonOffset(-2,-5);
 foreach(Mark m in marks)if(m.face==null){
 glBegin(6);Color3(0x201c1b);glVertex3d(m.x,m.y,m.z);
 for(int i=0;i<=12;i++){double a=i*PI/6,t=.022*M.Cos(a);glVertex3d(m.x+(m.vertical?0:t),m.y+(m.vertical?t:0),m.z+.022*M.Sin(a));}
 glEnd();}
 glDisable(32823);
 }
 void Posture(Unit p){
 // Colisão suave e separação lateral de aliados em corredores.
 foreach(Unit q in all)if(q!=p&&q.hp>0&&p.D(q)<.37){
 double a=p.Angle(q),n=(.37-p.D(q))*.52;
 double x=p.x-n*M.Cos(a),y=p.y-n*M.Sin(a);
 if(Free(x,y)){p.x=x;p.y=y;}
 }
 }
 void Noise(Unit p,int id,double radius){
 if(id>=0)Sound(id,p);
 foreach(Unit q in all)if(q!=me&&q.side!=p.side&&q.hp>0&&p.D(q)<radius&&q.focus==null){
 q.look=q.Angle(p);q.remember=1.5;
 if(q.side==1&&bomb==null&&p.y<20&&q.id%2==0)q.goal=sites[p.x<16?0:1];
 }}
 void Tactical(Unit p,Unit foe,double d){
 if(p.he&&p.hp>0&&d>4.7&&d<8&&p.id==1&&Array.TrueForAll(all,q=>q.hp<=0||q.side!=p.side||q.D(foe)>3.4)){
 Toss(p,false,foe);}
 if(p.smoke&&d>5&&p.hp<49&&p.id==2){
 Toss(p,true,foe);}
 }
 void BotLoad(Unit p,Unit old){
 p.cash=round==1?4000:M.Min(10000,old.cash+old.reward);
 if(round>1&&old.hp>0){p.gun=old.gun;p.vest=old.vest;p.kit=old.kit;p.he=old.he;p.smoke=old.smoke;}
 else{p.gun=p.cash>=3200?2+p.id%2:p.cash>=2050?4:0;p.cash-=cost[p.gun];p.vest=0;p.kit=false;}
 p.primary=p.gun<2?-1:p.gun;
 if(p.vest==0&&p.cash>=500){p.cash-=500;p.vest=1;}
 if(p.side==1&&!p.kit&&p.cash>=400&&p.id%2==0){p.cash-=400;p.kit=true;}
 if(p.id==1&&p.cash>=350&&!p.he){p.he=true;p.cash-=350;}
 if(p.id==2&&p.cash>=300&&!p.smoke){p.smoke=true;p.cash-=300;}
 }
}
