using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using M=System.Math;
partial class Falha {
 double heldSeconds;bool tap; int combo;double idle;
 static string[] guns={"Glock 17 Gen 5","Desert Eagle .50 AE","Kalashnikov AK-47","Colt M4A1 Carbine","Heckler & Koch MP5","FN P90","Accuracy International AWP","Faca de combate"};
 string ClassOf(int g){return g<2?"PISTOLA":g<4?"FUZIL":g<6?"SUBMETRALHADORA":g==6?"PRECISÃO":"CORPO A CORPO";}
 void WheelSelect(int dir){if(DeadLan){CycleAlly(dir);return;}
 if(menu||paused||shop||me==null||me.hp==0||finish>0||me.use>0)return;
 int[] slots=training?new[]{0,1,2,3,4,5,6,7}:new[]{me.primary,me.pistol,7}.Where(g=>g>=0).ToArray();
 int index=Array.IndexOf(slots,me.gun);Equip(slots[(index+dir+slots.Length)%slots.Length]);
 }
 protected override void OnMouseWheel(MouseEventArgs e){if(e.Delta!=0)WheelSelect(e.Delta<0?1:-1);}
 void Slash(Unit p){
 if(p.throwTime>0)return;
 p.cool=.52;p.flash=.15;p.inspect=0;Sound(13,p);
 for(int i=0;i<3;i++){
 double a=p.a+(i==0?0:i==1?.12:-.12),best=M.Min(.92,Ray(p,a));Unit victim=null;Zone zone=Zone.None;
 foreach(Unit q in all)if(q.hp>0&&p.side!=q.side){
 Zone part=Intersect(p,q,M.Cos(a),M.Sin(a),M.Tan(p.pitch),ref best);
 if(part!=Zone.None){victim=q;zone=part;}}
 if(victim!=null){Damage(victim,p,HitDamage(7,zone,best/M.Cos(p.pitch),victim.vest,false),zone==Zone.Head,zone);break;}}
 }
 void Trigger(Unit p,double dt){if(p.throwTime>0){tap=false;return;}
 idle+=dt;if(idle>.35)combo=0;
 if(tap||!fire)heldSeconds=0;if(fire)heldSeconds+=dt;if(!tap&&(!fire||heldSeconds<.155))return;tap=false;
 if(p.cool>0||p.swap>0||p.reload>0||p.use>0)return;
 if(p.gun==7){Slash(p);return;}
 if(p.ammo[p.gun]==0){Reload(p);return;}
 Shoot(p);idle=0;combo++;
 if(p.gun>=2&&p.gun<6&&combo%3==0)p.cool+=.105;
 }
 
 static readonly double[] kg={.88,1.95,3.8,3.15,2.55,2.6,6.5,.24};
 static readonly double[] cm={20,27,88,76,49,50,124,37};
 double SprintWeight(int g){return 1.145-.041*kg[g]-.00127*cm[g];
 }
 int carryPrimary,carryPistol,earnKill,earnObj,earnAssist,lastPay,streak;
 void EconomyStart(Unit old){
 carryPrimary=me.primary;carryPistol=me.pistol;
 earnKill=earnObj=earnAssist=0;combo=0;tap=false;if(round==1)streak=0;
 }
 int Sale(int gun,int old){return gun<0?0:(int)(cost[gun==6?11:gun]*(gun==old?.55:1));}
 int Net(int i){return NetPrice(me,i,carryPrimary,carryPistol);}
 int NetPrice(Unit p,int i,int primary,int pistol){
 if(i<2)return cost[i]-Sale(p.pistol,pistol);
 if(i<6||i==11)return cost[i]-Sale(p.primary,primary);
 if(i==8||i==9)return cost[i]-(p.vest>0?cost[p.vest+7]:0);
 return cost[i];
 }
 void AwardKill(Unit p){
 int val=p.gun==7?800:p.gun==6?150:p.gun>=4?400:p.gun<2?325:250;
 if(p!=me){p.pilot.extra+=val;return;}earnKill+=val;bonus+=val;
 }
 void Scope(){
 using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
 path.AddRectangle(new Rectangle(0,0,W,H));path.AddEllipse(340,60,600,600);
 using(var b=new SolidBrush(Color.FromArgb(232,3,7,10)))canvas.FillPath(b,path);}
 Line(340,360,940,360,0x131c20,2);Line(640,60,640,660,0x131c20,2);
 for(int i=-5;i<=5;i++){Line(636,360+40*i,644,360+40*i,0x131c20,2);Line(640+i*40,356,640+i*40,364,0x131c20,2);}
 Rect(638,358,4,4,orange);
 }
}

