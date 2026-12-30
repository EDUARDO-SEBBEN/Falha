using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using M=System.Math;

partial class Falha:Form {
 const double PI=M.PI;
 const int W=1280,H=720;
 static Random rng=new Random();
 static double R(){return rng.NextDouble();}
 static double Clamp(double x,double lo,double hi){return M.Max(lo,M.Min(hi,x));}
 static double Len(double x,double y){return M.Sqrt(x*x+y*y);}
 class Pt{
 public double x,y;
 public Pt(double a=0,double b=0){x=a;y=b;}
 public double D(Pt b){return Len(x-b.x,y-b.y);}
 public double Angle(Pt b){return M.Atan2(b.y-y,b.x-x);}
 }
 class Unit:Pt{public bool silentStride,click17;public double stride17,peak17;public int foot17,variant17=-1;public double sinceDeath,fallSign;public bool fallen;public double throwTime;public bool tossSmoke;public int refunds;public Pilot pilot; public double bolt,back,push,lift,spin,rise,riseSpeed,sway,swaySpeed;
 public int side,id,hp=100,gun,primary=-1,pistol,vest,burst;
 public int cash,reward;public double swap,inspect,fatigue;public int[] reserve=cap.Select(x=>x*3).ToArray();public int[] ammo=(int[])cap.Clone();
 public bool kit,he,smoke,sprint,save;
 public double a,pitch,z,vz,vx,vy,speed,duck,zoom,bob,kick,drift,heat,cool,reload,flash,use,wait,think,look,remember;
 public double Eye{get{return z+.68-.23*duck;}}
 public Pt goal,step,via;
 public Unit focus;
 }
 class Effect:Pt{public int bounces;public double z,vx,vy,vz,spin,angle;public int syncId;public Unit owner;public double sx,sy,flight;public Cloud cloud;public double life;public int kind;}
 static string[] names={"Glock 17 Gen 5","Desert Eagle .50 AE","Kalashnikov AK-47","Colt M4A1 Carbine","Heckler & Koch MP5","FN P90","M67 Fragmentação","M18 Fumígena","Colete I","Colete II","Kit de desarme","Accuracy International AWP"};
 static int[] cost={0,550,2400,2700,1550,1900,350,300,500,900,400,3600},power={23,42,30,38,18,22,119,78},cap={14,8,30,24,35,48,5,0};
 static double[] delay={.26,.43,.108,.145,.072,.092,1.12,.52},disp={.018,.012,.014,.011,.031,.035,.005,0},impulse={.011,.026,.012,.019,.008,.011,.047,0},reload={1.15,1.45,1.85,2.1,1.55,2.4,2.62,1},recover={10,7,6,5,8,6,4,8};
  int[,] map=new int[33,33];
 Pt[] sites={new Pt(5.5,10.5),new Pt(27.5,10.5)};
 Unit[] all=new Unit[8];Unit me;
 List<Effect> effects=new List<Effect>();
 int team,round,money,loss,bonus,site,target;
 int[] score=new int[2];
 double clock,elapsed,fuse,finish,hurt,hit,beep;
 string result="",ledger="",feed="";
 double feedTime;
 Pt bomb;
 bool menu=true,paused,shop,fire,aim,test;
 HashSet<Keys> keys=new HashSet<Keys>();
 bool Key(Keys k){return keys.Contains(Physical(k));}
 void Block(int x,int y,int w,int h,int t=1,bool mirror=false){
 for(int i=x;i<x+w;i++)for(int j=y;j<y+h;j++){map[i,j]=t;if(mirror)map[32-i,j]=t;}}
 void InitMap(){
 Block(0,0,33,1);Block(0,32,33,1);Block(0,0,1,33);Block(32,0,1,33);
 int[,] boxes={{3,3,6,2,2},{11,1,2,5,1},{9,7,4,2,3},{9,9,1,4,1},{2,8,2,1,2},{6,12,2,2,2},{1,15,4,1,3},{6,15,5,1,3},{5,15,1,1,4},{9,16,2,5,1},{13,11,2,7,2},{3,18,3,3,2},{1,23,3,2,1},{6,23,4,2,3},{11,23,2,6,1},{4,27,4,2,2},{13,20,2,1,2}};
 for(int i=0;i<boxes.GetLength(0);i++)Block(boxes[i,0],boxes[i,1],boxes[i,2],boxes[i,3],boxes[i,4],true);
 Block(15,6,3,2,2);Block(16,14,1,2,3);Block(15,24,3,2,2);
 }
 void StartGame(int side){
 if(training){training=false;Build();}page=0;actions.Clear();session=DateTime.Now.Ticks;totals=Enumerable.Range(0,8).Select(n=>new Row()).ToArray();
 team=side;round=loss=0;money=4000;score=new int[2];menu=paused=false;ledger="Início de partida   /   Limite de 10.000 CR";ResetRound();
 }
 void ResetRound(){prior17=round==0?0:order17;order17=0;lastSubject=watching=null;transition=0;foreach(Pulse s in pulses)s.age=1;Array.Clear(debris,0,debris.Length);cursorFx=bounces=0;
 dealt=new int[8,8];marks.Clear();Unit old=me;round++;loot.Clear();if(!training)map[5,15]=map[27,15]=4;if(Lan&&round==13)HalfTime();elapsed=finish=hit=hurt=beep=feedTime=0;clock=Lan?70:RoundSeconds;bomb=null;bonus=0;effects.Clear();target=rng.Next(2);
 for(int n=0;n<8;n++){
 int d=n/4,i=n%4;
 Unit last=all[n];Unit p=all[n]=new Unit{side=d,id=i,flash=-1,x=new[]{16.5,14.5,18.5,17.5}[i],y=d==1?2.5:30.5,a=d==1?PI/2:-PI/2,goal=sites[d==1?i%2:target],kit=d==1&&i%2==0,vest=1,gun=2+i%2,primary=2+i%2};
 if(Lan){SpawnHuman(p,last);continue;}
 if(n!=team*4)BotLoad(p,last);if(d==0&&i==3&&R()<.55)p.via=new Pt(target==0?15.5:17.5,9.5);
 if(d==0&&i==2)p.via=new Pt(target==0?11.5:21.5,14.5);
 }
 IssueC4();if(Lan){me=all[localSeat];EconomyStart(old);Open17();netEvents.Clear();return;}
 me=all[team*4];me.vest=0;me.kit=false;me.gun=0;me.primary=-1;
 if(round>1&&old.hp>0){me.vest=old.vest;me.kit=old.kit;me.primary=old.primary;me.pistol=old.pistol;me.gun=Backup(me);me.he=old.he;me.smoke=old.smoke;}
 EconomyStart(old);Open17();
 }
 void Win(int side,string why){
 if(finish>0)return;if(Lan)PayOthers(side,why);foreach(Unit a in all)a.reward=a.side==side?3000:1750;score[side]++;finish=FinalLan?8:4;result=(side==team?"VITÓRIA":"DERROTA")+"   /   "+why;
 loss=side==team?0:M.Min(4,loss+1);int award=loss==0?3000:1500+(loss-1)*350;
 streak=side==team?streak+1:0;award+=M.Min(300,M.Max(0,streak-1)*100);if(team==0&&bomb!=null&&side!=team)award+=300;lastPay=money;money=M.Min(10000,money+award+bonus);ledger="Base +"+award+"   •   Baixas +"+earnKill+"   •   C4 +"+earnObj+"   •   Assist. +"+earnAssist+"   /   Saldo +"+(money-lastPay);
 UpdateHistory();shop=false;Release();if(why=="C4 detonada")Sound(C4Blast,bomb);else if(why!="C4 desarmada")Sound(side==team?3:16);
 }
 bool Own(int i){return Owned(me,i);}
 bool Owned(Unit p,int i){return i==11?p.primary==6:i<2?p.pistol==i:i<6?p.primary==i:i==6?p.he:i==7?p.smoke:i<10?p.vest==i-7:p.kit;}
 int Price(int i){return Net(i);}
 void Buy(int i){
 if(!shop||i<0||i>11||i==10&&team==0||Own(i)||money<Price(i)||elapsed>=BuySeconds)return;
 if(Guest){Request(i);return;}
 money=M.Min(10000,money-Price(i));Purchase(me,i,true);
 }
 void Equip(int i){if(i<0)return;if(Guest){Request(32+i);return;}SelectGun(me,i,shop);}
 bool Free(double x,double y){
 for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)if(map[(int)(x+i*.17),(int)(y+j*.17)]>0)return false;return true;
 }
 void Walk(Unit p,double x,double y){
 if(Free(p.x+x,p.y))p.x+=x;if(Free(p.x,p.y+y))p.y+=y;
 }
 double Ray(Pt p,double a){
 double dx=M.Cos(a),dy=M.Sin(a);int x=(int)p.x,y=(int)p.y,sx=dx<0?-1:1,sy=dy<0?-1:1;
 double ux=1/M.Max(.0000001,M.Abs(dx)),uy=1/M.Max(.0000001,M.Abs(dy)),tx=(sx>0?x+1-p.x:p.x-x)*ux,ty=(sy>0?y+1-p.y:p.y-y)*uy;
 while(true){if(tx<ty){x+=sx;if(map[x,y]>0)return tx;tx+=ux;}else{y+=sy;if(map[x,y]>0)return ty;ty+=uy;}}
 }
 bool Clear(Pt a,Pt b,bool smoke=true){
 double d=a.D(b);if(Ray(a,a.Angle(b))<d)return false;
 return !smoke||Obscurity(a,b)<.945;
 }
 int[] prev=new int[1089],queue=new int[1089],neighbors={1,-1,33,-33};
 Pt Next(Unit p,Pt g){
 int from=(int)p.x+33*(int)p.y,to=(int)g.x+33*(int)g.y;if(from==to)return g;
 Array.Clear(prev,0,1089);prev[from]=from;queue[0]=from;int count=1;
 for(int i=0;i<count;i++)foreach(int offset in neighbors){
 int j=queue[i]+offset;if(prev[j]!=0)continue;int wall=map[j%33,j/33];if(wall!=0&&wall!=4)continue;
 prev[j]=queue[i];if(j==to){while(prev[j]!=from)j=prev[j];return new Pt(j%33+.5,j/33+.5);}queue[count++]=j;
 }return p;
 }
 void Damage(Unit p,Unit from,int dmg,bool head,Zone zone=Zone.None){
 if(p.hp<=0)return;int before=p.hp;p.hp=M.Max(0,p.hp-(zone!=Zone.None&&zone!=Zone.Blast?dmg:(int)M.Round(dmg*(head?(p.vest==2?1.1:1.9):(p.vest>0?.69:1)))));
 LogDamage(p,from,before-p.hp,head);if(p==me)hurt=.27;if(p!=from){if(from==me)Confirm(before-p.hp,head,p.hp==0,zone);EventLan(33,Slot(from),before-p.hp,head?1:0,p.hp==0?1:0,(int)zone);}
 if(p.hp==0){DropC4(p,false);Death(p);if(training&&p!=me){kills++;p.wait=1.2;}StopUse17(p);if(p!=from&&(from==me||Lan))AwardKill(from);feed=NameOf(from)+"   ×   "+NameOf(p)+(head?"   /   CABEÇA":"");feedTime=3;}
 }
 string NameOf(Unit u){if(Lan)return roster[Slot(u)]??"Saiu";return u==me?"VOCÊ":(u.side==0?"ATQ ":"DEF ")+(u.id+1);}
 double Spread(Unit p){return (p.gun==6?.005+.048*(1-p.zoom):disp[p.gun])*(.52+p.speed/(p.gun>=4?2.6:1.8)*2+p.heat*.37)*(1-.36*p.duck)*(1-.38*p.zoom)+(p.z>0?.086:0);}
 void Reload(Unit p){if(p.throwTime>0||p.gun==6&&p.bolt>0)return;if(p.reserve[p.gun]>0&&p.reload<=0&&p.use==0&&p.ammo[p.gun]<cap[p.gun]){p.reload=reload[p.gun];p.inspect=0;Sound(12,p);}}
 void Shoot(Unit p,Unit enemy=null){if(p.throwTime>0||p.gun==6&&p.bolt>0)return;
 if(p.swap>0||p.cool>0||p.reload>0||p.use>0)return;int g=p.gun;
 if(p.ammo[g]==0){Reload(p);return;}
 p.ammo[g]--;p.cool=delay[g];p.flash=.054;p.inspect=0;Noise(p,g==6?5:4+g,12);if(training&&p==me)shots++;
 double a,v;
 if(enemy!=null){
 double range=M.Max(.25,p.D(enemy));
 a=p.Angle(enemy)+(R()+R()-1)*(.24+.022*range+.04*p.burst+.04*enemy.speed)*Clamp(1.14-level*.14,.65,1.3)/range;
 v=M.Atan((Base(enemy)+enemy.z+(.58+.43*(R()+R()-1))*(1-.32*enemy.duck)-Base(p)-p.Eye)/range);
 if(++p.burst>=(range>6?3:5)){p.wait=.24+.14*R();p.burst=0;}
 }else{
 double rad=(g==6?0:Spread(p))*M.Sqrt(R()),theta=R()*PI*2;
 a=p.a+p.drift+p.sway+rad*M.Cos(theta);v=p.pitch+p.kick+p.rise+rad*M.Sin(theta);}
 double dx=M.Cos(a),dy=M.Sin(a),best=Ray(p,a),stone=best;
 bool thin=false;
 if(g==2||g==3||g==6){
 double x=p.x+(best+.015)*dx,y=p.y+(best+.015)*dy;
 if(x>0&&x<33&&y>0&&y<33&&map[(int)x,(int)y]==3){
 for(double d=best+.03;d<stone+1.31;d+=.03){
 Pt spot=new Pt(p.x+d*dx,p.y+d*dy);
 if(spot.x<1||spot.y<1||spot.x>32||spot.y>32)break;
 int t=map[(int)spot.x,(int)spot.y];if(t==0){thin=true;best=d+Ray(spot,a);break;}if(t!=3)break;}
 }}
 Zone zone=Zone.None;Unit victim=null;
 foreach(var q in all)if(q.hp>0&&q.side!=p.side){
 Zone part=Intersect(p,q,dx,dy,M.Tan(v),ref best);if(part!=Zone.None){victim=q;zone=part;}}
 Pierce(p,dx,dy,M.Tan(v),victim==null?stone:M.Min(best,stone));
 if(Lan&&host){
 EventLan(32,Slot(p),p.x,p.y,p.z);
 EventLan(31,Slot(p),dx,dy,M.Tan(v),victim==null?stone:M.Min(stone,best),victim==null&&stone<38?1:0);}
 if(victim!=null){
 Damage(victim,p,HitDamage(g,zone,best/M.Cos(v),victim.vest,thin&&best>stone),zone==Zone.Head,zone);
 if(training){hits++;if(startAt>=0){react=elapsed-startAt;startAt=-1;}}
 }else if(stone<38)Trace(p,dx,dy,M.Tan(v),stone);
 
 double strength=(1-.28*p.duck)*(1-.24*p.zoom)*(1+.055*p.heat);
 Discharge(p,strength);if(enemy!=null||g==6)return;
 p.kick=M.Min(.14,p.kick+impulse[g]*strength);p.drift=Clamp(p.drift+(.003+g*.00085)*strength*(M.Sin(p.heat*(1.1+.13*g))+.14*(R()-.5)),-.04,.04);p.heat=M.Min(8,p.heat+1.8);
 }
 void Throw(bool smoke){if(Guest){Request(smoke?23:22);return;}Launch(me,smoke);}
 void Launch(Unit p,bool smoke){Toss(p,smoke);}
 int Near(Pt p){return p.D(sites[0])<2.45?0:p.D(sites[1])<2.45?1:-1;}
 bool CanUse(Unit p){return !training&&(p.side==0?p==carrier&&bomb==null&&Near(p)>=0:bomb!=null&&p.D(bomb)<1.35&&Clear(p,bomb,false));}
 double Duration(Unit p){return p.side==0?5:p.kit?4:8;}
 void Use(Unit p,double dt,bool want){
 if(p.throwTime>0||!want||!CanUse(p)){p.click17=false;StopUse17(p);return;}
 if(p.use==0){if(!p.click17)Sound(p.side==0?14:15,p);p.click17=false;}
 else if(p.side==1&&(int)(p.use/.44)!=(int)((p.use+dt)/.44))Sound(p.kit?17:18,p);
 p.use+=dt;
 if(p.use+1e-8<Duration(p))return;
 p.use=0;if(p.side==0)totals[Slot(p)].plant++;else totals[Slot(p)].defuse++;if(p==me){bonus+=300;earnObj+=300;}else if(Lan)p.pilot.extra+=300;
 if(p.side==1){Sound(19,p);Win(1,"C4 desarmada");return;}
 carrier=null;looseC4=null;bomb=new Pt(p.x,p.y);site=Near(p);fuse=FuseSeconds;beep=0;Sound(16,p);foreach(Unit q in all){q.think=q.use=0;}
 }

 Pt Guard(Unit p,Pt s){
 double sign=s.x<16?1:-1;
 double[] xs={-3.8,2.8,1.9,-.5},ys={.3,-3.8,.5,-4.8};
 return new Pt((s.x<16?5.5:27.5)+xs[p.id]*sign,10.5+ys[p.id]);
 }
 void Bot(Unit p,double dt){
 bool def=p.side==1,post=bomb!=null;Unit foe=null;double nearest=14;
 foreach(Unit q in all)if(q.hp>0&&q.side!=p.side){
 double d=p.D(q);if(d<nearest&&Clear(p,q)){foe=q;nearest=d;}}
 p.wait-=dt;
 // O último defensor pode preservar o equipamento em uma retomada inviável.
 if(post&&def&&p.use==0&&foe==null){
 double eta=p.D(bomb)/1.5+Duration(p);
 if(eta>=fuse||(!p.kit&&p.D(bomb)>7&&all.Count(q=>q.hp>0&&q.side==1)==1&&all.Count(q=>q.hp>0&&q.side==0)>=3))p.save=true;
 if(p.save){
 Pt safe=new Pt(bomb.x<16?27.5:5.5,3.5);
 if(p.D(safe)>.45){p.think-=dt;if(p.think<=0||p.step==null||p.D(p.step)<.08){p.step=Next(p,safe);p.think=.35;}
 BotDoor(p);p.a=p.Angle(p.step);Walk(p,1.6*dt*M.Cos(p.a),1.6*dt*M.Sin(p.a));}return;}
 }
 
 if(p.focus!=foe){p.focus=foe;p.wait=(def?.1:.24)+R()*.16+(1-level)*.041;p.burst=0;}
 if(foe!=null){
 Tactical(p,foe,nearest);p.look=p.Angle(foe);p.remember=1.8;
 if(def&&!post&&M.Abs(foe.x-16.5)>3)foreach(Unit q in all)if(q.side==1&&q!=me)q.goal=sites[foe.x<16?0:1];
 }
 p.remember-=dt;
 if(post&&!def){
 foreach(Unit q in all)if(q.side==1&&q.use>0&&q.hp>0&&Clear(p,q)){foe=q;p.look=p.Angle(q);p.wait=0;break;}
 }
 Unit operatorBot=null;double rank=1e5;
 foreach(Unit q in all)if(q.hp>0&&!q.save&&q.side==p.side&&(!def&& !post||def&&post)){
 double value=q.use>0?-1:q==me?999:q.D(post?bomb:p.goal)+(q.kit?-2:0);
 if(value<rank){rank=value;operatorBot=q;}}
 if(!def&&!post){
  operatorBot=carrier??Retriever();
  if(operatorBot==p&&WithinC4(p))TakeC4(p);
 }
 bool assigned=operatorBot==p,urgent=def&&post&&fuse<Duration(p)+2;
 Use(p,dt,assigned&&(foe==null||p.use>0||urgent||!def&&clock<8));
 if(p.use>0||finish>0||post!=(bomb!=null))return;
 bool cover=post&&!def||def&&!post||post&&!assigned;
 Pt goal=post?bomb:p.goal;
 if(!post&&!def&&assigned&&looseC4!=null){goal=looseC4;p.via=null;}else if(!post&&!def&&p.via!=null){if(p.D(p.via)<.65||clock<23)p.via=null;else goal=p.via;}
 if(post&&!def)goal=Guard(p,bomb);
 else if(cover||!assigned&&p.via==null){
 double sign=goal.x<16?1:-1;
 Pt loc=new Pt((goal.x<16?5.5:27.5)+sign*new[]{-.6,1.2,-1.7,1.9}[p.id],10.5+new[]{2.6,2.9,-1.1,.1}[p.id]);
 if(Free(loc.x,loc.y))goal=loc;
 }
 if(post&&!def&&foe==null&&operatorBot==null&&all.Any(q=>q.side==1&&q.use>0&&p.D(bomb)<5))goal=bomb;
 if(foe!=null){
 p.a=p.look;
 if(p.wait<=0)Shoot(p,foe);
 if(!(assigned&&(urgent||def&&post&&fuse<14||!def&&clock<11))&&!(post&&!def&&p.D(goal)>1.2&&nearest>3)){
 double lateral=M.Sin(elapsed*2.8+p.id)*dt*.62;
 Walk(p,-M.Sin(p.a)*lateral,M.Cos(p.a)*lateral);p.think=0;return;}
 }else if(p.ammo[p.gun]<cap[p.gun]*.28)Reload(p);
 if(p.D(goal)<.37){if(foe==null)p.a=p.remember>0?p.look:post?p.Angle(bomb):def?PI/2:-PI/2;return;}
 p.think-=dt;if(p.think<=0||p.step==null||p.D(p.step)<.08){p.step=Next(p,goal);p.think=.32;}
 BotDoor(p);double a=p.Angle(p.step),speed=(1.39+p.id*.09)*dt;
 if(foe==null)p.a=a;Walk(p,M.Cos(a)*speed,M.Sin(a)*speed);
 }
 void Motion(double dt){HumanMotion(me,dt);}
 void HumanMotion(Unit p,double dt){
 bool local=p==me,blocked=local&&(shop||paused),adsKey=local?aim:(p.pilot.buttons&8192)!=0,shootKey=local?fire:(p.pilot.buttons&4096)!=0;int f=(Pressed(p,Keys.W)?1:0)-(Pressed(p,Keys.S)?1:0),r=(Pressed(p,Keys.D)?1:0)-(Pressed(p,Keys.A)?1:0);
 p.a+=((Pressed(p,Keys.Right)?1:0)-(Pressed(p,Keys.Left)?1:0))*dt*2;
 bool crouch=(Pressed(p,Keys.C)||Pressed(p,Keys.ControlKey))&&p.z==0,ads=p.throwTime<=0&&adsKey&&(p.gun!=6||p.bolt<=0)&&p.gun!=7&&p.reload<=0&&p.z==0&&!blocked;
 p.duck+=((crouch?1:0)-p.duck)*dt*15;p.zoom+=((ads?1:0)-p.zoom)*dt*14;
 p.fatigue=M.Max(0,p.fatigue-dt*.8);p.sprint=!Pressed(p,Keys.Q)&&Pressed(p,Keys.ShiftKey)&&f>0&&!crouch&&!ads&&!shootKey&&p.reload<=0;
 double speed=(Pressed(p,Keys.Q)?.47:1)*1.72*SprintWeight(p.gun)*(p.sprint?1.35:1)*(1-.51*p.duck)*(1-.35*p.zoom)/M.Max(1,Len(f,r));
 double k=dt*(p.z>0?2.3:f!=0||r!=0?14:24);
 p.vx+=((M.Cos(p.a)*f-M.Sin(p.a)*r)*speed-p.vx)*k;p.vy+=((M.Sin(p.a)*f+M.Cos(p.a)*r)*speed-p.vy)*k;
 p.vz-=8.8*dt;p.z+=p.vz*dt;if(p.z<=0)p.z=p.vz=0;
 double decay=M.Exp(-dt*recover[p.gun]);p.kick*=decay;p.drift*=decay;p.heat=M.Max(0,p.heat-dt*6);
 Use(p,dt,Pressed(p,Keys.E)&&f==0&&r==0&&!blocked&&p.z==0&&Len(p.vx,p.vy)<.1);
 if(p.use==0&&!blocked&&finish<=0){Walk(p,p.vx*dt,p.vy*dt);if(local)Trigger(p,dt);else HumanTrigger(p,dt);}
 }
 void TickGame(double dt,bool auto=false){AdvanceFx(dt);StepChips(dt);StepSpectator(dt);
 if(finish>0){foreach(var fx in effects)if(fx.kind==3)fx.life-=dt;effects.RemoveAll(fx=>fx.kind==3&&fx.life<=0);finish-=dt;if(finish<=0){if(FinalLan)LobbyAgain();else ResetRound();}return;}
 double beforeStart=elapsed;elapsed+=dt;if(shop&&elapsed>=BuySeconds){Shut17();}
 if(elapsed<BuySeconds){if(!shop)tap=false;return;}if(beforeStart<BuySeconds){dt=elapsed-BuySeconds;if(dt<1e-8)return;}
 if(training)TargetTick(dt);else if(bomb!=null){fuse-=dt;beep-=dt;if(beep<=0){beep=M.Min(1,.12+fuse/25);Sound(3,bomb);}
 if(fuse<=0){Win(0,"C4 detonada");return;}}
 else if((clock-=dt)<=0){Win(1,"Tempo esgotado");return;}
 if(!training&&bomb==null&&clock<=10&&clock+dt>10)Sound(16);hurt-=dt;hit-=dt;feedTime-=dt;
 for(int i=effects.Count-1;i>=0;i--){
 Effect e=effects[i];e.life-=dt;if(e.kind<=1)Flight(e,dt);if(e.life>0)continue;
 if(e.kind==0)Detonate(e);
 else if(e.kind==1){Bloom(e);}else effects.RemoveAt(i);
 }

 foreach(Unit p in all){
 if(p.hp==0||finish>0||training&&p!=me)continue;p.swap=M.Max(0,p.swap-dt);p.inspect=M.Max(0,p.inspect-dt);p.cool-=dt;p.flash-=dt;
 if(p.reload>0&&(p.reload-=dt)<=0){p.reload=0;int g=p.gun,n=M.Min(cap[g]-p.ammo[g],p.reserve[g]);p.ammo[g]+=n;if(!training)p.reserve[g]-=n;}
 double x=p.x,y=p.y;
 if(Lan)HumanMotion(p,dt);else if(p==me&&!auto)Motion(dt);else Bot(p,dt);
 p.speed=Len(p.x-x,p.y-y)/dt;p.bob+=p.speed*dt*6;
 if(!training&&p.use==0)Posture(p);
 Steps17(p,dt);
 if(!Lan&&p!=me&&p.reserve[p.gun]==0&&p.ammo[p.gun]==0)p.gun=0;
 }
 if(training)return;if(!all.Any(q=>q.hp>0&&q.side==1))Win(0,"Defesa eliminada");
 else if(bomb==null&&!all.Any(q=>q.hp>0&&q.side==0))Win(1,"Ataque eliminado");
 }
 // Coordenadas do mundo: X para leste, Y para sul, Z para cima.
 IntPtr dc,rc;
 void Setup(){
 dc=GetDC(Handle);byte[] p=new byte[40];p[0]=40;p[2]=1;p[4]=37;p[9]=32;p[23]=24;
 int fmt=ChoosePixelFormat(dc,p);
 if(fmt==0||!SetPixelFormat(dc,fmt,p)||!wglMakeCurrent(dc,rc=wglCreateContext(dc)))throw new Exception("Não foi possível iniciar o OpenGL.");
 LoadIcons();Load17();InitGrade();Setup16();InitFog16();InitPulses();glClearColor(.59f,.78f,.88f,1);glBlendFunc(770,771);
 glFogf(2917,9729);glFogf(2915,3.2f);glFogf(2916,34);Grain();InitPatio();glFogfv(2918,new float[]{.69f,.79f,.85f,1});
 Build();
 }
 void Color3(int col,double shade=1,double alpha=1){glColor4d(((col>>16)&255)*shade/255,((col>>8)&255)*shade/255,(col&255)*shade/255,alpha);}
 void Box(double x,double y,double z,double w,double d,double h,int color){
 if(w>=.08&&d>=.08&&h>=.05&&(w>=.45||d>=.45)&&w<12&&d<12&&color!=0x324857){Bevel(x,y,z,w,d,h,color);return;}
 double l=x-w/2,r=x+w/2,t=y-d/2,b=y+d/2,u=z+h/2,v=z-h/2;
 glBegin(7);Color3(color);
 glTexCoord2d(l+t,u+t*.6);glVertex3d(l,t,u);glTexCoord2d(r+t,u+t*.6);glVertex3d(r,t,u);glTexCoord2d(r+b,u+b*.6);glVertex3d(r,b,u);glTexCoord2d(l+b,u+b*.6);glVertex3d(l,b,u);
 Color3(color,.55);glTexCoord2d(l+t,v+t*.6);glVertex3d(l,t,v);glTexCoord2d(r+t,v+t*.6);glVertex3d(r,t,v);glTexCoord2d(r+b,v+b*.6);glVertex3d(r,b,v);glTexCoord2d(l+b,v+b*.6);glVertex3d(l,b,v);
 Color3(color,.86);glTexCoord2d(l+b,v+b*.6);glVertex3d(l,b,v);glTexCoord2d(r+b,v+b*.6);glVertex3d(r,b,v);glTexCoord2d(r+b,u+b*.6);glVertex3d(r,b,u);glTexCoord2d(l+b,u+b*.6);glVertex3d(l,b,u);
 Color3(color,.66);glTexCoord2d(l+t,v+t*.6);glVertex3d(l,t,v);glTexCoord2d(l+t,u+t*.6);glVertex3d(l,t,u);glTexCoord2d(r+t,u+t*.6);glVertex3d(r,t,u);glTexCoord2d(r+t,v+t*.6);glVertex3d(r,t,v);
 Color3(color,.73);glTexCoord2d(l+t,u+t*.6);glVertex3d(l,t,u);glTexCoord2d(l+b,u+b*.6);glVertex3d(l,b,u);glTexCoord2d(l+b,v+b*.6);glVertex3d(l,b,v);glTexCoord2d(l+t,v+t*.6);glVertex3d(l,t,v);
 Color3(color,.92);glTexCoord2d(r+t,u+t*.6);glVertex3d(r,t,u);glTexCoord2d(r+b,u+b*.6);glVertex3d(r,b,u);glTexCoord2d(r+b,v+b*.6);glVertex3d(r,b,v);glTexCoord2d(r+t,v+t*.6);glVertex3d(r,t,v);glEnd();
 }
 void Ring(double x,double y,double z,double radius,double width,int col){
 glBegin(8);Color3(col);for(int i=0;i<=64;i++){double a=i*PI/32;glVertex3d(x+radius*M.Cos(a),y+radius*M.Sin(a),z);glVertex3d(x+(radius-width)*M.Cos(a),y+(radius-width)*M.Sin(a),z);}glEnd();}
 void Terminal(){
 Random paint=new Random(17);
 Box(16,16,-.05,35,35,.08,0x686866);
 for(int x=1;x<32;x++)for(int y=1;y<32;y++){
 int t=map[x,y];double a=x+.5,b=y+.5;
 if(t==0||t==4){
 Soil(x,y);
 if((x==5||x==27)&&y>15&&y%2==0)Box(a,b,.003,.052,.84,.004,0xf7bd55);
 if(t==4){Box(a,b,1.43,1,.35,.19,0x203845);Box(a,b,1.39,.65,.38,.045,0x65f6dc);}
 }
 }
 for(int x=0;x<33;x++)for(int y=0;y<33;y++){
 int t=map[x,y];if(t==0||t==4)continue;
 double a=x+.5,b=y+.5,h=t==1?1.85:1.38;
 int col=t==1?0xdac9af:t==2?0x426574:0xac5033;
 if(t==1){Plaster(x,y,h);continue;}glBindTexture(3553,11);
 if((x==4||x==28)&&y==9||(x==2||x==30)&&y==21)continue;
 Box(a,b,h/2,.999,.999,h,col);if((x+y)%3!=0)DoorHardware(x,y);
 if(t==1){
 Box(a,b,1.64,1.04,1.04,.065,0x485865);
 Box(a,b,.344,1.012,1.012,.021,0xffbe60);
 for(int side=-1;side<=1;side+=2){
 Box(a+side*.435,b,.98,.022,1.012,.025,0x716b60);
 Box(a,b+side*.435,.98,1.012,.022,.025,0x716b60);}
 }else{
 for(int j=-1;j<=1;j+=2){
 Box(a+.464*j,b,.68,.044,1.048,1.28,0x344650);
 Box(a,b+.464*j,.68,1.048,.044,1.28,0x344650);}
 if((x+y)%3==0){
 Box(a,b,.93,.58,1.055,.184,0x193038);
 for(int k=0;k<3;k++)Box(a-.18+k*.091,b,.93,.049,1.06,.109,0xfbb542);
 Box(a+.119,b,.96,.191,1.061,.028,0xe8ebe5);
 Box(a+.103,b,.902,.156,1.061,.018,0xe8ebe5);}
 }
 Box(a,b,h,1.008,1.008,.06,0x344451);Box(a,b,.065,1.007,1.007,.13,0x364552);
 if(t==1){Box(a,b,.44,1.009,1.009,.103,0xdf6535);Box(a,b,1.52,1.003,1.003,.018,0x9e917e);}
 else for(int j=0;j<6;j++){double f=(j+.5)/6;Box(x+f,b,h*.51,.048,1.022,h*.86,col+0x0e1010);Box(a,y+f,h*.51,1.022,.048,h*.86,col+0x0e1010);}
 }
 Area(0);Area(1);
 for(int i=0;i<14;i++){
 double x=i*3-4,y=i%2==0?-3:36;
 Box(x,y,1.7,2.8,2,3+paint.NextDouble()*3,0x7a8c94);
 if(i%3==1){
 for(int j=-5;j<5;j++){glPushMatrix();glTranslated(x+j+.5,y,7.78);glRotated(j%2==0?33:-33,0,1,0);Box(0,0,0,1.19,.21,.095,0xc26c38);glPopMatrix();}
 Box(x,y,8.1,10,.24,.09,0xc26c38);Box(x,y,4,.4,.4,8,0xc07641);Box(x,y,7.45,10,.36,.15,0xe39543);Box(x+3,y,6.5,.045,.045,2.5,0x1e2d32);Box(x+3,y,5.3,.6,.5,.28,0x414549);}
 }
 }

 void Soldier(Unit p){
 glPushMatrix();glTranslated(p.x,p.y,p.z+Base(p));glRotated(p.a*180/PI-90,0,0,1);
 Ring(0,0,.007,.235,.235,0x585a56);int color=p.side==0?0xfc663e:0x35decb;
 double walk=M.Sin(p.bob)*M.Min(p.speed,1);
 for(int i=-1;i<=1;i+=2){
 glPushMatrix();glTranslated(.078*i,0,.38);glRotated(24*walk*i,1,0,0);
 Box(0,0,-.097,.114,.133,.199,0x344651);glTranslated(0,0,-.18);glRotated(-M.Abs(walk)*18,1,0,0);
 Box(0,0,-.085,.093,.11,.18,0x1d2c35);Box(0,.028,-.16,.11,.174,.064,0x111921);glPopMatrix();}
 Box(0,0,.487,.302,.18,.31,0x253646);Box(0,-.09,.51,.24,.09,.205,color);
 Box(0,.088,.545,.267,.04,.127,color);
 for(int i=-1;i<=1;i++)Box(i*.084,.106,.424,.073,.054,.085,0x39474c);
 Box(0,0,.735,.185,.175,.192,0x182833);Box(0,0,.801,.213,.21,.092,color);Box(0,.09,.744,.182,.045,.05,0x8bd0e5);
 for(int i=-1;i<=1;i+=2){Box(i*.173,.018,.547,.085,.115,.17,color);Box(i*.147,.121,.508,.09,.22,.089,0x1c303a);}
 Box(.07,.224,.564,.085,.442,.086,0x162331);Box(.07,.45,.564,.045,.15,.045,0x303841);
 glPopMatrix();
 }
 void World(Unit eye){
 glMatrixMode(5889);glLoadIdentity();glMatrixMode(5888);glLoadIdentity();
 Skyline(eye);
 glEnable(2929);glEnable(2912);glMatrixMode(5889);glLoadIdentity();
 double f=.04*M.Tan(fov*PI/360)*H/W/(1+(eye.gun==6?2.85:.42)*eye.zoom),aspect=(double)vw/vh;glFrustum(-f*aspect,f*aspect,-f,f,.04,65);
 glMatrixMode(5888);glLoadIdentity();glRotated(-(eye.pitch+eye.kick+eye.rise)*180/PI,1,0,0);
 glScaled(1,1,-1);glRotated(-90,1,0,0);glRotated(-90-(eye.a+eye.drift+eye.sway)*180/PI,0,0,1);
 glTranslated(-eye.x,-eye.y,-eye.Eye-Base(eye));bool lit=Illuminate();
 if(detail){glBindTexture(3553,5);glEnable(3553);}glCallList(1);glDisable(3553);if(!training){Facades(eye);Props(eye);Shadows(eye);}Extras(eye);DrawLoot();ShowC4();
 for(int x=5;x<=27;x+=22)if(map[x,15]==4)Gate(x);
 double yaw=eye.a+eye.drift+eye.sway,cx=M.Cos(yaw),cy=M.Sin(yaw);
 foreach(Unit p in all)if(p!=eye&&p.hp>0){
  double dx=p.x-eye.x,dy=p.y-eye.y,along=cx*dx+cy*dy;
  if(along< -1.4||M.Abs(dx*cy-dy*cx)>(M.Max(0,along)+2)*f*aspect/.04+1.6)continue;
  Agent(p);
 }
 if(Lan)foreach(Unit p in all)if(p.fallen&&p.sinceDeath<1.85&&roster[Slot(p)]!=null)FallenBody(p);
 if(bomb!=null)Device();
 foreach(Effect e in effects){
 if(e.kind<=1)Canister(e);}
 glDisable(2896);ContactPass();if(!training)Rays(eye);glDisable(2912);DrawDebris(eye);foreach(var fx in effects)if(fx.kind==3)Explosion(fx,eye);SmokePass(eye);Tint(eye);if(eye!=deathCamera&&(eye.throwTime>0||eye.gun!=6||eye.zoom<=.74)){if(lit)LightHands(eye);Hands(eye);glDisable(2896);}glDisable(2929);
 }
 bool uiAllocated;
 [System.Runtime.InteropServices.DllImport("opengl32")]static extern void glTexSubImage2D(int t,int level,int x,int y,int w,int h,int fmt,int type,IntPtr data);
 Bitmap ui=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
 Graphics canvas;
 Dictionary<int,Font> fonts=new Dictionary<int,Font>();
 static Color Ink(int c,int alpha=255){return Color.FromArgb(alpha,c>>16,(c>>8)&255,c&255);}
 const int white=0xf3f6ef,orange=0xff7950,mint=0x70e4d1,dark=0x0a1820;
 void Rect(int x,int y,int w,int h,int col,int alpha=255){using(var b=new SolidBrush(Ink(col,alpha)))canvas.FillRectangle(b,x,y,w,h);}
 void Txt(string s,int x,int y,int size,int col=white,bool center=false){
 if(!fonts.ContainsKey(size))fonts[size]=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel);
 var font=fonts[size];using(var br=new SolidBrush(Ink(col)))canvas.DrawString(s,font,br,center?x-canvas.MeasureString(s,font).Width/2:x,y);
 }
 Bitmap radar17;int radarKey17;
 void Radar(int x,int y,int k,bool title=false){
 if(title)RadarBase17(x,y,k,true);
 else{
 int key=k*100+map[5,15]*10+map[27,15];
 if(radar17==null||radarKey17!=key){
 if(radar17!=null)radar17.Dispose();radar17=new Bitmap(33*k,33*k,PixelFormat.Format32bppPArgb);radarKey17=key;
 Graphics original=canvas;using(var g=Graphics.FromImage(radar17)){try{canvas=g;g.TextRenderingHint=original.TextRenderingHint;RadarBase17(0,0,k,false);}finally{canvas=original;}}}
 canvas.DrawImageUnscaled(radar17,x,y);RadarUnits17(x,y,k);
 }}
 void RadarBase17(int x,int y,int k,bool title){
 Rect(x,y,33*k,33*k,dark,235);
 int[] cols={0x1b343b,0x637b80,0x425c66,0x879ca0,0xf2c464};
 for(int j=0;j<33;j++)for(int i=0;i<33;i++){int t=map[i,j];if(t>0||title){
   int begin=i;
   if(!title)while(i<32&&map[i+1,j]==t)i++;
   Rect(x+begin*k,y+j*k,k*(1+i-begin)-(title?1:0),k-(title?1:0),cols[t]);}}
 for(int i=0;i<2;i++){int a=x+(int)(sites[i].x*k),b=y+(int)(10.5*k);Rect(a-k*2,b-k*2,k*4,k*4,0xf9ad34,102);Txt(i==0?"A":"B",a,b-k-2,k*2+2,0xffcf66,true);}
 if(title){Txt("DEF",x+16*k,y+2*k,17,mint,true);Txt("ATQ",x+16*k,y+29*k,17,orange,true);return;}
 }
 void RadarUnits17(int x,int y,int k){foreach(Unit p in all)if(p.hp>0&&p.side==team){
 int a=x+(int)(p.x*k),b=y+(int)(p.y*k);Rect(a-4,b-4,8,8,p==(DeadLan?watching:me)?white:team==0?orange:mint);
 if(p==(DeadLan?watching:me))using(var pen=new Pen(Color.White,2))canvas.DrawLine(pen,a,b,a+(float)(15*M.Cos(p.a)),b+(float)(15*M.Sin(p.a)));}
 if(bomb!=null)Rect(x+(int)(bomb.x*k)-4,y+(int)(bomb.y*k)-4,9,9,0xff3838);
 }
 void Button(int x,int y,int w,string text,bool primary){
 Rect(x,y,w,58,primary?orange:0x243c45);Txt(text,x+w/2,y+16,18,primary?dark:white,true);}
 void ControlsInfo(int x,int y){
 Txt(LabelKey(Keys.W)+" "+LabelKey(Keys.A)+" "+LabelKey(Keys.S)+" "+LabelKey(Keys.D)+"   mover     "+LabelKey(Keys.ShiftKey)+"   correr     "+LabelKey(Keys.Space)+"   pular",x,y,16);
 Txt(LabelKey(Keys.ControlKey)+" / "+LabelKey(Keys.C)+"   agachar     "+LabelKey(Keys.R)+"   recarregar     "+LabelKey(Keys.B)+"   loja",x,y+30,16);
 Txt(LabelKey(Keys.G)+"   explosiva     "+LabelKey(Keys.F)+"   fumaça     "+LabelKey(Keys.E)+"   porta / segurar para C4",x,y+60,16);
 Txt(LabelKey(Keys.Z)+"   soltar arma      "+LabelKey(Keys.X)+"   pegar / trocar arma",x,y+90,16,mint);}
 void Overlay(Unit eye){
 bool reuse17=SameHud17(eye);if(radarOnly19){
 // Only the radar, area label and objective pointers moved. Preserve the lower HUD.
 canvas.SetClip(new Rectangle(0,0,W,240));
 canvas.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceCopy;
 canvas.FillRectangle(Brushes.Transparent,0,0,W,240);
 canvas.CompositingMode=System.Drawing.Drawing2D.CompositingMode.SourceOver;
 MatchHud();FpsHud();BadgeC4();canvas.ResetClip();
 }else if(!reuse17){canvas.Clear(Color.Transparent);actions.Clear();
 if(menu||paused){
 Point pt=test?new Point(-1,-1):PointToClient(Cursor.Position);
 pointer=new Point((pt.X-ox)*W/uiw,(pt.Y-oy)*H/uih);Shell();
 }else if(shop){MatchHud();FpsHud();Arsenal();
 }else{
 
 if(hurt>0)Rect(0,0,W,H,0xbd2314,(int)(hurt*280));
 if(training)PracticeHud();else MatchHud();
 FpsHud();
 if(feedTime>0){Rect(952,20,305,38,dark,220);Txt(feed,1104,28,15,white,true);}
 if(eye!=deathCamera){if(eye.throwTime<=0&&eye.gun==6&&eye.zoom>.74)Scope();else Reticle(640,360,(int)Clamp((Spread(eye)-disp[eye.gun]*.52)*550,0,44));Feedback();
 StatusBar(eye);InteractionHud();}
 if(DeadLan)SpectatorHud(eye);else
 if(elapsed>=BuySeconds&&(me.hp==0||CanUse(me))){Rect(430,488,420,46,dark,220);Txt(me.hp==0?"OBSERVANDO    /    "+NameOf(eye):"SEGURE "+LabelKey(Keys.E)+" PARA "+(team==0?"PLANTAR":"DESARMAR")+"    /    "+Duration(me)+" s",640,498,18,white,true);Rect(430,530,(int)(420*me.use/Duration(me)),4,orange);}
 if(finish>0&&!Falling){Rect(0,277,W,166,dark,240);Txt(FinalLan?FinalText():result,640,307,35,white,true);Txt(ledger,640,368,18,mint,true);Txt((FinalLan?"Voltando à sala em ":Lan&&round==12?"Troca de lados em ":"Próxima rodada em ")+M.Ceiling(finish),640,403,14,white,true);}
 }
 if(!menu&&!paused&&!shop&&Now17-closeAt<.16)Arsenal();if(!menu&&!paused){BadgeC4();if(!training&&Key(Keys.Tab))Board();}if(confirm17)ConfirmPanel17();}
 glEnable(3553);glEnable(3042);glBindTexture(3553,2);glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
 glBlendFunc(1,771);if(!reuse17){var bits=ui.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
 if(!uiAllocated){glTexImage2D(3553,0,6408,W,H,0,32993,5121,bits.Scan0);uiAllocated=true;}else glTexSubImage2D(3553,0,0,0,W,radarOnly19?240:H,32993,5121,bits.Scan0);ui.UnlockBits(bits);}
 glMatrixMode(5889);glLoadIdentity();glOrtho(0,1,1,0,-1,1);glMatrixMode(5888);glLoadIdentity();
 Color3(whitePure);glBegin(7);glTexCoord2d(0,0);glVertex3d(0,0,0);glTexCoord2d(1,0);glVertex3d(1,0,0);glTexCoord2d(1,1);glVertex3d(1,1,0);glTexCoord2d(0,1);glVertex3d(0,1,0);glEnd();glBlendFunc(770,771);glDisable(3553);glDisable(3042);
 }
 const int whitePure=0xffffff;

 bool locked,full;
 int ox,oy,vw,vh,uiw,uih;
 
 void View(){
 vw=ClientSize.Width;vh=ClientSize.Height;uiw=M.Max(1,M.Min(vw,vh*16/9));uih=M.Max(1,M.Min(vh,vw*9/16));ox=(vw-uiw)/2;oy=(vh-uih)/2;
 }
 void Render(string file=null){
 View();int nativeW=vw,nativeH=vh;if(!menu&&!paused&&scale17<100){vw=vw*scale17/100;vh=vh*scale17/100;}if(vw<1||vh<1)return;glViewport(0,0,vw,vh);glClearColor(.039f,.094f,.126f,1);glClear(16640);
 Unit eye=menu?null:Viewpoint();
 if(!menu&&!paused&&(eye!=deathCamera||Falling)){RenderView(eye);if(gradeOn)Grade();}if(nativeW!=vw){Upscale17(nativeW,nativeH);vw=nativeW;vh=nativeH;}
 if(!menu&&!paused&&!shop&&eye.throwTime<=0&&eye.gun==6&&eye.zoom>.74){
 glMatrixMode(5889);glLoadIdentity();glOrtho(0,vw,vh,0,-1,1);glMatrixMode(5888);glLoadIdentity();
 glBegin(7);Color3(0x05090d);
 foreach(Rectangle b in new[]{new Rectangle(0,0,ox,vh),new Rectangle(ox+uiw,0,vw-ox-uiw,vh),new Rectangle(0,0,vw,oy),new Rectangle(0,oy+uih,vw,vh-oy-uih)}){
 glVertex3d(b.Left,b.Top,0);glVertex3d(b.Right,b.Top,0);glVertex3d(b.Right,b.Bottom,0);glVertex3d(b.Left,b.Bottom,0);}glEnd();}
 glViewport(ox,oy,uiw,uih);Overlay(eye);
 if(file!=null)using(Bitmap pic=new Bitmap(vw,vh,PixelFormat.Format32bppArgb)){
 var data=pic.LockBits(new Rectangle(0,0,vw,vh),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
 glReadPixels(0,0,vw,vh,32993,5121,data.Scan0);pic.UnlockBits(data);pic.RotateFlip(RotateFlipType.RotateNoneFlipY);pic.Save(file,ImageFormat.Png);}
 SwapBuffers(dc);
 }
 Point Center(){return PointToScreen(new Point(ClientSize.Width/2,ClientSize.Height/2));}
 void Release(){tap=fire=aim=false;keys.Clear();if(locked){locked=false;Cursor.Clip=Rectangle.Empty;Cursor.Show();}}
 void CaptureMouse(){
 if(test||menu||paused||shop||finish>0||confirm17||!ContainsFocus)return;
 if(!locked){Cursor.Hide();locked=true;}Cursor.Clip=RectangleToScreen(ClientRectangle);Cursor.Position=Center();
 }
 void PauseGame(){if(!menu){paused=true;Release();}}
 void ResumeGame(){page=0;actions.Clear();paused=false;CaptureMouse();}
 protected override void OnDeactivate(EventArgs e){if(!changing17){PauseGame();Restore17();}base.OnDeactivate(e);}
 protected override void OnActivated(EventArgs e){base.OnActivated(e);if(!changing17&&!test&&exclusive17==null&&active17.mode==2&&!Apply17(active17)){active17.mode=1;Apply17(active17);}}
 protected override void OnResize(EventArgs e){base.OnResize(e);if(locked)CaptureMouse();}
 protected override void OnMouseDown(MouseEventArgs e){
 if(vw==0)return;int x=(e.X-ox)*W/uiw,y=(e.Y-oy)*H/uih;
 if(confirm17){if(e.Button==MouseButtons.Left)ClickPanel(x,y);return;}if(menu||paused){if(e.Button==MouseButtons.Left)ClickPanel(x,y);return;}
 if(shop){ShopClick(x,y,e.Button);return;}
 if(DeadLan){if(e.Button==MouseButtons.Left||e.Button==MouseButtons.Right)CycleAlly(e.Button==MouseButtons.Left?1:-1);return;}
 if(!locked){CaptureMouse();return;}if(e.Button==MouseButtons.Left){tap=true;fire=true;}if(e.Button==MouseButtons.Right)aim=true;
 }
 protected override void OnMouseUp(MouseEventArgs e){if(e.Button==MouseButtons.Left)fire=false;if(e.Button==MouseButtons.Right)aim=false;}
 protected override void OnKeyUp(KeyEventArgs e){keys.Remove(e.KeyCode);}
 protected override void OnKeyDown(KeyEventArgs e){
 if(installing||!keys.Add(e.KeyCode))return;
 if(confirm17){keys.Remove(e.KeyCode);if(e.KeyCode==Keys.Enter)Accept17();if(e.KeyCode==Keys.Escape)Undo17();return;}
 if(e.Alt&&e.KeyCode==Keys.Enter||e.KeyCode==Keys.F11){e.SuppressKeyPress=true;Toggle17();return;}
 if(shop&&!menu&&!paused&&e.KeyCode!=Keys.F12){if(e.KeyCode==Keys.Escape||ActionKey(e.KeyCode)==Keys.B){Shut17();keys.Add(e.KeyCode);}else ShopKey(e.KeyCode);return;}
 if((menu||paused)&&page==4&&waiting>=0){Bind(e.KeyCode);return;}
 if(menu&&page==3&&e.KeyCode!=Keys.F11&&e.KeyCode!=Keys.F12){LanKey(e.KeyCode);return;}
 if(e.KeyCode==Keys.F12&&!full){CycleWindow17();return;}
 Settings(e.KeyCode);if(e.KeyCode>=Keys.F1&&e.KeyCode<=Keys.F10)SavePrefs();
 if((menu||paused)&&page>0){if(e.KeyCode==Keys.Escape){if(selected!=null)selected=null;else page=0;actions.Clear();}return;}
 if(menu){if(e.KeyCode==Keys.D4){e.SuppressKeyPress=true;keys.Remove(Keys.D4);OpenLan();return;}if(e.KeyCode==Keys.D3)Practice();if(e.KeyCode==Keys.D1)StartGame(0);if(e.KeyCode==Keys.D2)StartGame(1);if(e.KeyCode==Keys.Escape)Close();return;}
 if(e.KeyCode==Keys.Escape){if(paused)ResumeGame();else PauseGame();return;}
 if(DeadLan&&(ActionKey(e.KeyCode)==Keys.Left||ActionKey(e.KeyCode)==Keys.Right))CycleAlly(ActionKey(e.KeyCode)==Keys.Left?-1:1);
 if(paused||finish>0||me.hp==0)return;
 Keys action=ActionKey(e.KeyCode);
 if(training&&action==Keys.T){Practice();return;}
 if(training&&e.KeyCode>=Keys.D1&&e.KeyCode<=Keys.D8){Equip((int)e.KeyCode-(int)Keys.D1);return;}
 if(action==Keys.V&&me.bolt<=0&&me.reload<=0&&!shop){if(Guest)Request(24);else me.inspect=1.55;}
 if(action==Keys.B&&elapsed<BuySeconds){Open17();keys.Add(e.KeyCode);return;}
 if(shop)return;
 switch(action){
 case Keys.D4:case Keys.E:case Keys.Z:case Keys.X:
 int cmd=action==Keys.D4?28:action==Keys.E?25:action==Keys.Z?26:27;
 if(Guest)Request(cmd);else Interact(me,cmd);break;
 case Keys.D3:Equip(7);break;case Keys.D1:Equip(me.primary);break;case Keys.D2:Equip(me.pistol);break;
 case Keys.Space:if(Guest)Request(20);else Jump(me);break;
 case Keys.R:if(Guest)Request(21);else Reload(me);break;case Keys.G:Throw(false);break;case Keys.F:Throw(true);break;}
 }
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ClassStyle|=32;return p;}}
 public Falha(bool diagnostic){
 test=diagnostic;storage=test?Path.Combine(Path.GetTempPath(),"Falha-test-"+Guid.NewGuid().ToString("N")):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Mezzold","Falha");
 if(!test){ReadProfile();LoadBindings();}if(test){rng=new Random(713);cosmetics=new Random(207); }Text="FALHA    /    Terminal 07    •    0.19.0";StartPosition=FormStartPosition.CenterScreen;
 ClientSize=new Size(1152,648);MinimumSize=new Size(820,510);
 SetStyle(ControlStyles.Opaque|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);
 InitMap();canvas=Graphics.FromImage(ui);canvas.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 }
 protected override void OnFormClosing(FormClosingEventArgs e){if(installing&&!readyToExit)e.Cancel=true;base.OnFormClosing(e);}
 protected override void OnFormClosed(FormClosedEventArgs e){LeaveLan();Release();Restore17();if(radar17!=null)radar17.Dispose();foreach(var pic in icons)if(pic!=null)pic.Dispose();if(mixer!=null)mixer.Dispose();wglMakeCurrent(IntPtr.Zero,IntPtr.Zero);wglDeleteContext(rc);ReleaseDC(Handle,dc);base.OnFormClosed(e);}
 [System.Runtime.InteropServices.DllImport("winmm.dll")]static extern uint timeBeginPeriod(uint n);
 [System.Runtime.InteropServices.DllImport("winmm.dll")]static extern uint timeEndPeriod(uint n);
 double nextWind;void Run(){
 Setup();string[] cmd=Environment.GetCommandLineArgs();
 if(cmd.Length>1&&(cmd[1]=="--test-start"||cmd[1]=="--inicio")){
 Render();if(cmd.Length==3)using(var signal=System.Threading.EventWaitHandle.OpenExisting("Local\\"+"Falha"+cmd[2]))signal.Set();
 if(test)return;}
 if(test){string mode=Environment.GetCommandLineArgs()[1];if(mode=="--test17")Check17();else if(mode=="--test-update"){CheckUpdate();}else if(mode=="--test-view"){CheckVisual();CheckSeven();CheckTwelve();}else if(mode=="--test-host"||mode=="--test-client")PairTest(mode=="--test-host");else if(mode=="--test-lan")CheckLan();else Check();return;}
 StartSound17();
 bool fineTimer=timeBeginPeriod(1)==0;try{
 Stopwatch sw=Stopwatch.StartNew();double last=0;
 while(!IsDisposed){
 Application.DoEvents();if(IsDisposed)break;CheckDisplay17();ChannelLoop();if(IsDisposed)break;if(mixer!=null)mixer.Pump();if(IsDisposed)break;
 if(!menu&&!paused&&Now17>nextWind){nextWind=Now17+.123;Local17(25,null,0,.12,0);}if(!online&&WindowState==FormWindowState.Minimized){System.Threading.Thread.Sleep(50);last=sw.Elapsed.TotalSeconds;continue;}
 double now=sw.Elapsed.TotalSeconds,dt=M.Min(.25,now-last);
 if(dt<(Lan?1.0/limit:paused||menu?.04:1.0/limit)){System.Threading.Thread.Sleep(1);continue;}last=now;framesCount++;perfTime+=dt;if(perfTime>=.55){fps=framesCount/perfTime;frameMs=1000/fps;perfTime=0;framesCount=0;}
 if(!menu&&(!paused||Lan)){
 if(!locked&&!confirm17&&!shop&&finish<=0&&ContainsFocus)CaptureMouse();
 if(locked&&me.hp>0&&finish<=0){Point m=Cursor.Position,o=Center();double scale=sens*.00235/(1+(me.gun==6?2.85:.42)*me.zoom);
 me.a+=(m.X-o.X)*scale;me.pitch=Clamp(me.pitch-(m.Y-o.Y)*scale,-1.27,1.23);if(m!=o)Cursor.Position=o;}
 double remaining=dt;
 while(remaining>0&&!menu){double step=M.Min(remaining,1.0/90);if(Guest)StepGuest(step);else TickGame(step);remaining-=step;}
 }
 if(online)NetworkStep(dt);
 if(!IsDisposed&&WindowState!=FormWindowState.Minimized)Render();
 }
 }finally{if(fineTimer)timeEndPeriod(1);}
 }
 static void Assert(bool ok,string name){if(!ok)throw new Exception(name);}
 void Check(){CheckPassos();CheckCarga();
 Render("home.png");StartGame(0);Buy(2);Buy(9);Render("shop.png");shop=false;elapsed=16;me.a=-1.97;Render("game.png");
 me.x=5.5;me.y=14.4;me.a=-PI/2;map[5,15]=0;all[4].x=5;all[4].y=10;Render("site.png");
 me.zoom=1;Render("ads.png");
 Assert(money==700&&me.gun==2&&me.vest==2,"shop");Shoot(me);Assert(me.kick>0&&me.ammo[2]==29,"fire");
 me.vz=2.75;for(int j=0;j<16;j++)Motion(1.0/60);Assert(me.z>.35,"jump");for(int j=0;j<30;j++)Motion(1.0/60);Assert(me.z==0,"land");
 keys.Add(Keys.C);for(int j=0;j<30;j++)Motion(1.0/60);Assert(me.Eye<.46,"duck");keys.Clear();
 for(int i=0;i<2;i++){
 StartGame(0);me.x=sites[i].x;me.y=10.5;Use(me,4.99,true);Assert(bomb==null,"early");Use(me,.01,true);Assert(fuse==45&&site==i,"plant");
 Unit q=all[4];q.x=me.x;q.y=me.y;q.kit=i==0;Use(q,i==0?3.99:7.99,true);Assert(finish==0,"early defuse");Use(q,.01,true);Assert(score[1]==1,"defuse");
 }
 StartGame(0);me.x=5.5;me.y=10.5;Use(me,5,true);elapsed=20;shop=false;
 for(int j=0;j<8;j++)all[j].hp=0;all[4].hp=100;all[4].x=30;all[4].y=30;all[4].kit=false;
 all[4].save=true;for(int j=0;j<2699;j++)TickGame(1.0/60);
 Assert(finish==0&&fuse>0,"early explosion");TickGame(.02);Assert(result.Contains("detonada"),"detonação");
 StartGame(1);Buy(10);Buy(2);Win(1,"teste");ResetRound();Assert(me.kit&&me.primary==2&&money==4200,"economia");
 PauseGame();Assert(paused&&!locked,"pause");ResumeGame();Assert(!paused,"resume");
 using(Mixer m=new Mixer(true)){m.Play(4,1,1);short[] buf=m.Mix();double left=0,right=0;for(int j=0;j<buf.Length;j+=2){left+=M.Abs((int)buf[j]);right+=M.Abs((int)buf[j+1]);}Assert(right>left*3,"pan");}
 StartGame(1);shop=false;elapsed=15;me.x=16.5;me.y=9.5;me.a=-PI/2;me.pitch=0;all[1].x=16.5;all[1].y=8.5;
 Shoot(me);Assert(all[1].hp<100,"hit center");
 me.he=me.smoke=true;Throw(true);AdvanceFx(.67);Throw(false);Assert(!me.he&&!me.smoke&&effects.Count==2,"grenades");
 
 Practice();Render("range.png");Assert(training&&me.gun==2,"treino");
 me.a=me.Angle(all[4]);me.pitch=-.012;me.gun=6;Shoot(me);Assert(shots==1&&hits==1,"alvo fixo");
 double sx=all[5].x;TickGame(.02);Assert(sx!=all[5].x,"alvo móvel");
 StartGame(1);shop=false;me.x=16.5;me.y=19.75;me.a=-PI/2;Render("central.png");
 Assert(Base(me)>0&&Floor(16.5,17)>.35,"piso");
 me.ammo[0]=1;Reload(me);me.reload=.001;elapsed=16;TickGame(.01);Assert(me.reserve[0]==29&&me.ammo[0]==14,"reserva");
 Assert(!training&&map[9,18]==0&&map[11,26]==0,"atalhos");
 Dictionary<string,int> results=new Dictionary<string,int>();
 for(int i=0;i<240;i++){
 StartGame(0);me.gun=2;me.vest=1;shop=false;elapsed=15;
 for(int j=0;j<5600&&finish<=0;j++)TickGame(1.0/30,true);
 Assert(finish>0,"timeout");if(!results.ContainsKey(result))results[result]=0;results[result]++;
 }
 File.WriteAllLines("report.txt",results.Select(a=>a.Key+" "+a.Value));
 Practice();for(int g=0;g<6;g++){Equip(g);me.swap=0;me.cool=0;int n=me.ammo[g];Shoot(me);Assert(me.ammo[g]==n-1,"arma "+g);}
 PauseGame();Render("pause.png");ResumeGame();Assert(!paused,"retomar");Settings(Keys.F6);Settings(Keys.F8);Assert(sens>1&&fov==94,"settings");
 StartGame(1);shop=false;me.x=5.5;me.y=7.45;me.a=M.PI/2;elapsed=22;Render("gallery.png");
 CheckSeven();CheckEightNine();CheckNine();CheckVisual();CheckTwelve();CheckLan();
 profileTest=true;StartGame(0);shop=false;
 Damage(all[4],me,50,false);Damage(all[4],all[1],250,true);
 Assert(totals[0].assists==1&&totals[1].kills==1&&totals[1].head==1&&totals[4].deaths==1,"assist");
 me.x=5.5;me.y=10.5;Use(me,5,true);Assert(totals[0].plant==1,"plant count");
 Win(0,"Teste");ResetRound();shop=false;Damage(all[5],me,200,true);Win(1,"Teste");
 Assert(history.Count==1&&history[0].data[1]==1&&history[0].data[2]==1,"session");
 keys.Add(Keys.Tab);Render("board.png");keys.Clear();
 BackHome();page=1;Render("prefs.png");ClickPanel(345,610);Assert(!debug,"ocultar FPS");Render();ClickPanel(700,140);Assert(flashMode==1,"reduzir");Render();ClickPanel(1166,241);Assert(colorIndex==1,"click");
 debug=true;colorIndex=flashMode=0;history.Clear();ReadProfile();Assert(!debug,"salvar FPS");Assert(flashMode==1,"persistencia clarao");Assert(colorIndex==1&&history.Count==1&&history[0].data[3]==1,"persistence");
 Practice();BackHome();Assert(history.Count==1,"training excluded");page=2;Render("history.png");ClickPanel(455,270);Assert(selected!=null,"detail");Render("detail.png");selected=null;
 page=0;showMap=true;Render("map.png");showMap=false;
 for(int n=0;n<52;n++){session+=1;UpdateHistory();}
 Assert(history.Count==50,"history limit");history.Clear();ReadProfile();Assert(history.Count==50,"reload limit");
 File.Delete(LocalFile("historico.txt"));File.Delete(LocalFile("opcoes.txt"));Directory.Delete(storage);profileTest=false;
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [STAThread]static void Main(string[] args){
 SetProcessDPIAware();bool diag=args.Length>0&&(args[0]=="--test17"||args[0]=="--test"||args[0]=="--test-start"||args[0]=="--test-update"||args[0]=="--test-lan"||args[0]=="--test-host"||args[0]=="--test-client"||args[0]=="--test-view");
 try{Application.EnableVisualStyles();using(Falha f=new Falha(diag)){if(!diag)f.Show();f.Run();}}
 catch(Exception e){if(diag)File.WriteAllText("error.txt",e.ToString());else{try{File.WriteAllText(Path.Combine(Path.GetTempPath(),"Falha13.log"),e.ToString());}catch{}MessageBox.Show(e.Message,"Falha");}Environment.ExitCode=1;}
 }
}

