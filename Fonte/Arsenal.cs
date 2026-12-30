using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Linq;
using M=System.Math;
partial class Falha{
 readonly Stopwatch motion17=Stopwatch.StartNew();
 double Now17{get{return motion17.Elapsed.TotalSeconds;}}
 double Tween(double start){double v=test?1:Clamp((Now17-start)/.16,0,1);return v*v*(3-2*v);}
 readonly Bitmap[,] icons=new Bitmap[14,3];
 static readonly int[][] catalog={new[]{0,1},new[]{4,5},new[]{2,3},new[]{11},new[]{6,7},new[]{8,9,10}};
 static readonly string[] titles={"Pistolas","Submetralhadoras","Fuzis","Precisão","Granadas","Equipamentos"};
 const int lime=0x82e7ac,amber=0xffce64,red17=0xff776b;
 int group17=2,focus17=2,order17,prior17,receipt17,oldCash,seenCash;
 double openAt=-1,closeAt=-1,selectAt=-1,groupAt=-1,paidAt=-1,cashAt=-1;
 string tip17="";
 void LoadIcons(){
 using(var reader=new BinaryReader(File.OpenRead(Data("arsenal.bin"))))
 for(int i=0;i<14;i++)using(var stream=new MemoryStream(reader.ReadBytes(reader.ReadInt32())))using(var src=new Bitmap(stream)){
  int k=0;foreach(int w in new[]{60,182,268}){
   var dst=icons[i,k++]=new Bitmap(w,(int)(w*.475));
   using(var g=Graphics.FromImage(dst)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(src,0,0,w,dst.Height);}
  }
 }}
 void Illustration(int id,int x,int y,int size){
 var bmp=icons[id,size];int w=bmp.Width,h=bmp.Height;
 if(size>0)for(int j=0;j<5;j++)using(var b=new SolidBrush(Color.FromArgb(18,0,0,0)))canvas.FillEllipse(b,x-w/4-j*4,y+h/2-5-j,w/2+j*8,4+j*2);
 canvas.DrawImageUnscaled(bmp,x-w/2,y-h/2);
 }
 void Open17(){shop=true;Release();openAt=Now17;closeAt=-1;oldCash=seenCash=money;}
 void Shut17(){shop=false;closeAt=Now17;Release();CaptureMouse();}
 void Category17(int n){if(n==group17)return;group17=n;focus17=catalog[n][0];groupAt=selectAt=Now17;UiTone(20);}
 void Receipt(string msg,bool ok){paidAt=Now17;tip17=msg;receipt17=ok?lime:red17;UiTone(ok?21:22);}
 void Track17(int item,bool sell){
  order17&=~GroupMask(item);if(!sell)order17|=1<<item;
  Receipt(sell?"VENDA CONFIRMADA":"COMPRA CONFIRMADA",true);
 }
 void ShopAction(int i,bool sell=false){
 if(!shop||elapsed>=BuySeconds||finish>0)return;
 if(sell){
 if(!Own(i)||(me.refunds&(1<<i))==0||money+cost[i]>10000){Receipt("VENDA INDISPONÍVEL",false);return;}
 if(Guest)Request(48+i);else{Sell(me,i);Track17(i,true);}return;}
 if(i==10&&team==0||Own(i)||Price(i)>money){Receipt(Own(i)?"JÁ EQUIPADO":i==10&&team==0?"SOMENTE CT":"SALDO INSUFICIENTE",false);return;}
 Buy(i);if(!Guest)Track17(i,false);
 }
 void Repeat17(){
 bool any=false;
 foreach(int i in new[]{11,2,3,4,5,1,0,9,8,10,6,7})
 if((prior17&(1<<i))!=0&&!Own(i)&&!(i==10&&team==0)&&Price(i)<=money){ShopAction(i);any=true;}
 if(!any)Receipt("SEM ITENS ELEGÍVEIS",false);
 }
 Rectangle Card17(int j){return new Rectangle(385+j%2*202,196+j/2*164,194,156);}
 void ShopClick(int x,int y,MouseButtons b){
 if(Key(Keys.Tab)||b!=MouseButtons.Left&&b!=MouseButtons.Right)return;
 if(x>=184&&x<374&&y>=196&&y<520){Category17((y-196)/54);return;}
 for(int j=0;j<catalog[group17].Length;j++)if(Card17(j).Contains(x,y)){ShopAction(catalog[group17][j],b==MouseButtons.Right);return;}
 if(y>=562&&y<610){if(x>=920&&x<1094)Shut17();else if(x>=738&&x<910)Repeat17();}
 }
 void ShopKey(Keys k){
 if(k>=Keys.D1&&k<=Keys.D6)Category17(k-Keys.D1);
 if(k==Keys.R)Repeat17();
 if(k==Keys.Enter)ShopAction(focus17);
 int j=k-Keys.F1;if(j>=0&&j<catalog[group17].Length)ShopAction(catalog[group17][j]);
 }
 void Bar17(string label,string val,int y,double f){
 Txt(label,817,y,13,dim);Txt(val,1024,y,13,white,true);
 Rect(819,y+20,258,3,0x314752);Rect(819,y+20,(int)(258*Clamp(f,0,1)*Tween(selectAt)),3,mint);
 }
 void Specs17(int i){
 int g=i==11?6:i;Rect(801,166,293,374,0x132731);
 Txt(names[i],947,174,17,white,true);
 Illustration(i,947,253,2);
 if(i==9)Illustration(13,1035,267,0);
 Txt(cost[i]+" CR   /   "+(Own(i)?"EQUIPADO":"LÍQUIDO "+Price(i)+" CR"),947,316,14,Own(i)?amber:mint,true);
 if(i>=6&&i!=11){
 Txt(new[]{"Fragmentação em área","Cortina de fumaça • 15 s","Protege o tronco","Colete e capacete","Desarme em 4 s"}[i-6],947,386,18,white,true);
 Txt(i<8?"Lançar   ["+LabelKey(i==6?Keys.G:Keys.F)+"]":i==10?"Exclusivo da defesa":"Proteção passiva",947,430,15,dim,true);return;}
 Bar17("Dano base",power[g].ToString(),340,power[g]/119.0);
 Bar17("Cadência nominal",(60/delay[g]).ToString("0")+" rpm",369,.072/delay[g]);
 Bar17("Dispersão base",(disp[g]*180/PI).ToString("F2")+"°",398,1-disp[g]/.04);
 Bar17("Controle • impulso",(impulse[g]*180/PI).ToString("F2")+"°",427,1-impulse[g]/.055);
 Txt("Alcance a 80%   "+M.Min(38,-M.Log(.8)/falloff[g]).ToString("F1")+" m     •     "+kg[g]+" kg",818,459,14);
 Txt(cap[g]+" + "+cap[g]*3+" tiros     /     Recarga "+reload[g]+" s",818,482,14);
 Txt("Vel. "+SprintWeight(g).ToString("P0")+"   •   "+(g==6?"Ferrolho":g<2?"Toque / contínuo":"Toque / rajadas"),818,508,14,mint);
 }
 void Arsenal(){
 double t=shop?Tween(openAt):1-Tween(closeAt);if(t<=0)return;
 var state=canvas.Save();canvas.SetClip(new Rectangle(160,82,960,(int)(550*t)));canvas.TranslateTransform(0,(float)(10*(1-t)));
 Point a=test?new Point(-1,-1):PointToClient(Cursor.Position);
 Point point=new Point((a.X-ox)*W/uiw,(a.Y-oy)*H/uih);
 Rect(170,99,946,533,0,65);Rect(168,92,944,532,0x091923,239);Rect(168,92,944,3,mint);
 Txt("ARSENAL",185,105,30);Txt((team==0?"TR  /  ATAQUE":"CT  /  DEFESA")+"     •     RODADA "+round,362,118,15,team==0?orange:mint);
 int left=(int)M.Ceiling(BuySeconds-elapsed);
 Txt("COMPRA   "+M.Max(0,left)+" s",754,113,18,left<=5?red17:dim,true);
 if(money!=seenCash){oldCash=seenCash;seenCash=money;cashAt=Now17;}
 Txt((int)M.Round(oldCash+(money-oldCash)*Tween(cashAt))+" CR",999,105,28,lime,true);
 Rect(184,150,(int)(910*Clamp(left/15.0,0,1)),2,left<=5?red17:mint);
 Txt("CATEGORIAS",185,167,13,dim);Txt(titles[group17].ToUpperInvariant()+"   /   "+catalog[group17].Length,385,165,16);
 for(int n=0;n<6;n++){
 int y=196+54*n;bool on=n==group17;
 Rect(184,y,190,49,on?0x24494d:new Rectangle(184,y,190,49).Contains(point)?0x243b47:panel);
 if(on)Rect(184,y,3,49,mint);
 Txt((n+1).ToString(),194,y+14,14,on?mint:dim);
 Illustration(catalog[n][0],236,y+24,0);Txt(titles[n],267,y+15,n==1?11:13,on?mint:white);
 }
 var list=catalog[group17];
 for(int j=0;j<list.Length;j++)if(Card17(j).Contains(point)&&focus17!=list[j]){focus17=list[j];selectAt=Now17;}
 for(int j=0;j<list.Length;j++){
 int i=list[j];var r=Card17(j);int x=r.X,y=r.Y+(int)(8*(1-Tween(groupAt)));
 bool on=i==focus17,own=Own(i),locked17=i==10&&team==0;
 int c=locked17?dim:own?amber:Price(i)>money?red17:lime;
 Rect(x,y,194,156,on?white:0x304450);Rect(x+1,y+1,192,154,on?0x25404c:panel);
 Txt("F"+(j+1),x+10,y+8,13,dim);Txt(locked17?"SÓ CT":own?((me.refunds&(1<<i))!=0?"VENDER":"EQUIPADO"):c==red17?"SEM SALDO":"DISPONÍVEL",x+135,y+8,12,c,true);
 Rect(x+2,y+30,190,85,0x74929c,on?100+(int)(75*Tween(selectAt)):85);
 Illustration(i,x+97,y+71,1);if(i==9)Illustration(13,x+158,y+89,0);
 Txt(names[i],x+97,y+116,i==11?12:14,white,true);Txt((own?cost[i]:Price(i))+" CR",x+97,y+135,13,c,true);
 }
 Specs17(focus17);
 if(list.Length<=2){
 Rect(385,370,396,120,0x132731,217);
 Txt("APÓS A COMPRA",399,383,13,dim);
 int balance=money-(Own(focus17)||focus17==10&&team==0?0:Price(focus17));
 Txt(balance+" CR",399,407,23,balance<0?red17:lime);
 Txt("Crédito de troca",625,385,13,dim);
 Txt((Own(focus17)?0:cost[focus17]-Price(focus17))+" CR",625,408,19);
 Rect(399,451,366,4,0x39535c);Rect(399,451,(int)Clamp(366.0*balance/Math.Max(1,money),0,366),4,balance>=0?mint:red17);
 Txt("ENTER   /   Comprar seleção",399,463,13,dim);
 }
 if(Now17-paidAt<.95)Txt(tip17,591,526-(int)(5*Tween(paidAt)),14,receipt17,true);
 Rect(184,549,910,1,0x304752);Txt("CARGA",186,569,13,dim);
 int xx=267;foreach(int id in new[]{me.primary==6?11:me.primary,me.pistol,12,me.he?6:-1,me.smoke?7:-1,me.vest>0?me.vest+7:-1,me.kit?10:-1})if(id>=0){Illustration(id,xx,580,0);xx+=65;}
 Rect(738,562,172,44,panel);Txt("RECOMPRAR  [R]",824,574,14,prior17!=0?mint:dim,true);
 Rect(920,562,174,44,mint);Txt("VOLTAR  ["+LabelKey(Keys.B)+"]",1007,574,14,dark,true);
 Txt("Clique para comprar   /   Direito para vender nesta rodada   /   Troca de arma anterior rende 55%",185,601,12,dim);
 canvas.Restore(state);
 }
}
