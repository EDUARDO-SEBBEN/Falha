using System;
using M=System.Math;
partial class Falha {
 bool training;
 static double Floor(double x,double y){
 if(x<=15||x>=18||y<10||y>20)return 0;
 double end=M.Min((y-10)/2,(20-y)/2);
 if(y>18)end=M.Floor(end*8)/8;
 return .38*Clamp(M.Min(end,M.Min(x-15,18-x)*1.8),0,1);
 }
 double Base(Pt p){return training?0:Floor(p.x,p.y);}
 void Build(){
 walls.Clear();Array.Clear(map,0,map.Length);
 if(!training){
 InitMap();
 Block(9,18,2,1,0,true);Block(11,26,2,1,0,true);
 Block(9,10,1,1,0,true);
 Block(2,21,1,1,3,true);Block(7,5,1,1,2,true);
 Block(16,14,1,2,0);Block(16,15,1,1,2);
 Block(4,9,1,1,2,true);
 }else{
 Block(0,0,33,4);Block(0,4,9,29);Block(24,4,9,29);Block(9,31,15,2);
 }
 glNewList(1,4864);
 if(training)RangeScene();else{Terminal();Renovation();}
 glEndList();if(!training)CompileFacades();
 }

 void Renovation(){
 for(int i=0;i<24;i++)for(int j=0;j<80;j++){
 double x=15+(i+.5)/8,y=10+(j+.5)/8,z=Floor(x,y);
 Box(x,y,z-.052,.126,.126,.104,i==4||i==19?0xffb540:j%2==0?0x495965:0x536776);
 }
 for(int side=0;side<2;side++){
 double x=side==0?5:28;int col=side==0?0xe66934:0x169a9c;
 foreach(double y in new[]{6.0,22.0}){
 for(int a=-4;a<4;a++)for(int b=-1;b<1;b++)if(b==0||a!=-2&&a!=1)Box(x+a+.5,y+b+.5,1.79,1,1,.17,0x293e4d);
 for(int i=-3;i<=3;i+=2){Box(x+i,y,1.67,.12,2.04,.14,0x536a75);Box(x+i,y,1.58,.19,1.34,.041,0xfff3c2);}
 Box(x,y+1,1.59,8.07,.13,.09,col);Box(x,y-1,1.59,8.07,.13,.09,col);
 
 for(int i=-3;i<=3;i++)Box(x+i,y,.012,.052,1.94,.009,0x75808a);
 }
 // Placa voltada ao ataque e à defesa
 double gate=side==0?5.5:27.5;
 for(int i=0;i<8;i++)Box(gate-.46+i*.13,15.5,.012,.066,1.1,.013,0xf9c34b);
 for(int i=0;i<10;i++){
 double u=side==0?2.2:30.8;
 Box(u,9.1+i*.56,.011,.065,.29,.007,col);}
 }
 for(int i=0;i<10;i++){double u=2+i*3.2;
 Box(u,32.06,1.96,.13,.38,.53,0x273746);Box(u,31.92,2.17,.65,.15,.13,0xffdc92);}
 }
 void RangeScene(){
 Box(16.5,17.5,-.07,15,27,.14,0x3d505a);
 for(int j=0;j<27;j++){
 Box(16.5,4+j,.005,15,.026,.01,0x607582);
 for(int f=-1;f<=1;f+=2){
 Box(16.5+f*7.6,4.5+j,1.9,.2,1,3.8,j%3==0?0x385764:0x213745);
 Box(16.5+f*7.46,4.5+j,.82,.095,1,.14,0xfe7137);}
 }
 Box(16.5,3.9,2,15,.2,4,0x1d313e);Box(16.5,31.1,2,15,.2,4,0x263a45);
 for(int i=-7;i<=7;i++)Box(16.5+i,17.5,.009,.025,27,.013,i%3==0?0xe6b856:0x52636b);
 for(int i=0;i<9;i++){Box(16.5,5+3*i,3.6,15,.17,.28,0x24343d);Box(16.5,5+3*i,3.44,11,.16,.05,0xfff7d8);}
 Box(16.5,23,.016,15,.19,.016,0x54d3ba);
 }
 void Dummy(Unit p){
 double x=p.x,y=p.y;
 Box(x,y,.034,.48,.4,.063,0x202e39);Box(x,y,.29,.08,.065,.55,0x384854);
 Box(x,y,.38,.405,.09,.55,0xda603b);Box(x,y,.753,.226,.09,.199,0xf6ce64);
 Box(x,y+.05,.494,.213,.02,.188,0xffe8ba);Box(x,y+.067,.494,.098,.02,.097,0xbc422a);
 }
}


