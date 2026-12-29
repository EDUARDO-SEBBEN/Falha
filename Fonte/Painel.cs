using System;
using System.Linq;
using M=System.Math;
partial class Falha{
 const int BuySeconds=15,RoundSeconds=130,FuseSeconds=45;
 Zone hitZone;int hitAmount;bool hitHead,hitKill;
 void Confirm(int amount,bool head,bool kill,Zone zone=Zone.None){hitZone=zone;
  hitAmount=amount;hitHead=head;hitKill=kill;hit=.43;
 }
 void Feedback(){
  if(hit<=0||me.hp<=0)return;
  int c=hitKill?0xff684d:hitHead?0xffcf63:white;
  int d=14+(int)(7*Smooth(hit,.31,.43));
  for(int i=-1;i<2;i+=2)for(int j=-1;j<2;j+=2){
   Line(640+i*d,360+j*d,640+i*(d+8),360+j*(d+8),0x241e1b,4);
   Line(640+i*d,360+j*d,640+i*(d+8),360+j*(d+8),c,2);
  }
  int y=309-(int)((.43-hit)*35);
  string msg=hitAmount+"  "+(hitZone!=Zone.None?location[(int)hitZone]:hitHead?"CABEÇA":hitKill?"BAIXA":"DANO");
  Rect(555,y-1,170,24,0x08131b,205);Txt(msg,640,y,15,c,true);
 }
 void StatusBar(Unit p){
  int hp=p.hp>60?mint:p.hp>30?0xffbf62:0xff6551;
  Rect(23,616,275,82,0x07151e,209);Rect(23,616,3,82,hp);
  Rect(40,640,19,5,hp);Rect(47,633,5,19,hp);
  Txt(p.hp.ToString(),67,619,33);
  Txt(p.vest==0?"SEM COLETE":p.vest==1?"COLETE":"COLETE + CAPACETE",143,634,13,white);
  Rect(41,664,239,5,0x435561);Rect(41,664,(int)(2.39*p.hp),5,hp);
  Txt((training?"TREINO":(DeadLan&&p!=me?p.pilot.cash:money)+" CR")+"    "+(p.kit?"KIT   ":"")+(p.he?LabelKey(System.Windows.Forms.Keys.G)+"   HE    ":"")+(p.smoke?LabelKey(System.Windows.Forms.Keys.F)+"   SMOKE":""),39,675,13,mint);
  int g=p.gun;
  Rect(923,616,334,82,0x07151e,211);Rect(1254,616,3,82,mint);
  Txt(ClassOf(g),937,625,12,mint);Txt(guns[g],937,646,g==6?14:16);
  string state=p.inspect>0?"INSPEÇÃO":p.swap>0?"EQUIPANDO":p.reload>0?"RECARREGANDO":g==7?"CORPO A CORPO":g==6?(p.bolt>0?"FERROLHO EM CICLO":"PRONTA"):g<2?"SEMIAUTOMÁTICA":"RAJADA  /  3";
  Txt(state,937,675,12,0xb1c1ca);
  if(g!=7){
   Txt(p.ammo[g].ToString(),1205,620,33,p.ammo[g]<=cap[g]*.25?orange:white,true);
   Txt(training?"∞":"/  "+p.reserve[g],1206,665,16,dim,true);
   Rect(1154,630,1,54,0x42515a);
  }
  if(p.reload>0){Rect(923,613,334,3,panel);Rect(923,613,(int)(334*(1-p.reload/reload[g])),3,mint);}
 }
 void MatchHud(){
  Radar(19,19,5);bool prep=elapsed<BuySeconds;
  int t=(int)M.Max(0,M.Ceiling(prep?BuySeconds-elapsed:bomb==null?clock:fuse));
  int accent=bomb!=null?0xff7456:prep?mint:white;
  Rect(470,16,340,67,0x091820,216);
  for(int j=0;j<2;j++){
   int x=523+234*j,c=j==0?orange:mint;
   Rect(x-53,16,106,3,c);Txt((j==0?"ATQ   ":"DEF   ")+score[j],x,24,20,c,true);
   int total=0,alive=0;foreach(Unit v in all)if(v.side==j&&(!Lan||roster[Slot(v)]!=null)){total++;if(v.hp>0)alive++;}
   for(int i=0;i<total;i++)Rect(x-total*10+i*20+2,61,16,6,i<alive?c:0x52616a);
  }
  Txt((t/60)+":"+(t%60).ToString("00"),640,19,27,accent,true);
  Txt(prep?"COMPRA":bomb!=null?"C4   "+(site==0?"A":"B"):"RODADA "+round+(Lan?"/24":""),640,55,12,accent,true);
  if(!DeadLan&&(prep||bomb!=null||elapsed<BuySeconds+3)){
   Rect(512,88,256,29,0x091820,218);
   Txt(prep?"BASE    /    "+LabelKey(System.Windows.Forms.Keys.B)+"   LOJA":bomb!=null?(team==0?"PROTEJA A C4":"DESARME A C4"):(team==0?"PLANTE EM A OU B":"DEFENDA A E B"),640,93,14,accent,true);
  }
  if(!DeadLan&&!prep&&bomb==null){
   for(int j=0;j<2;j++){
    double a=me.Angle(sites[j])-me.a;
    if(M.Cos(a)<.18||me.D(sites[j])<2.45)continue;
    int px=640+(int)(345*M.Sin(a));
    int py=elapsed<BuySeconds+3?122:90;
    Rect(px-15,py,30,25,0x101e26,220);Txt(j==0?"A":"B",px,py+1,16,SiteColor(j),true);
   }
   int id=Near(me);
   if(id>=0){Rect(26,192,150,27,0x091820,222);Txt("ÁREA   "+(id==0?"A":"B"),100,196,15,SiteColor(id),true);}
  }
 }
}
