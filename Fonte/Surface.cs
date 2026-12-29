using System;
using M=System.Math;
using System.Runtime.InteropServices;
partial class Falha {
 void Grain(){
 Random rng2=new Random(17);byte[] tile=new byte[128*128*4];
 for(int j=0;j<128;j++)for(int i=0;i<128;i++){
 int offset=(i+128*j)*4;
 int v=220+rng2.Next(35)-(rng2.Next(180)==1?69:0)-(j%32==0?10:0);
 for(int k=0;k<3;k++)tile[offset+k]=(byte)v;tile[offset+3]=255;
 }
 IntPtr mem=Marshal.AllocHGlobal(tile.Length);
 try{Marshal.Copy(tile,0,mem,tile.Length);glBindTexture(3553,5);
 glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
 glTexImage2D(3553,0,6408,128,128,0,6408,5121,mem);}
 finally{Marshal.FreeHGlobal(mem);}
 }
 void Barrel(double x,double y,double z,double length,double radius,int col){
 glBegin(8);
 for(int i=0;i<=16;i++){double a=i*PI/8,dx=radius*M.Cos(a),dy=radius*M.Sin(a);
 Color3(col,.68+.26*M.Sin(a));glVertex3d(x+dx,y+dy,z);glVertex3d(x+dx,y+dy,z+length);}
 glEnd();
 }
 void Hardware(int gun,double tip,int trim,double flash){
 int steel=0x455364;
 Barrel(0,0,tip-.134,.14,gun==1?.03:.024,steel);
 for(int i=0;i<4;i++)Barrel(0,0,tip-.122+i*.016,.007,.028,0x172632);
 if(gun>=2){
 for(int i=0;i<7;i++){
 double z=tip+.023+i*.029;
 Box(0,.047,z,.091,.013,.014,0x1c2931);
 Box(0,.014,z,.088,.018,.014,0x0a151c);}
 Box(-.048,-.009,-.039,.019,.02,.093,0x182831);
 Box(-.058,-.01,-.079,.014,.018,.027,steel);
 if(gun==3||gun==5){Box(0,-.02,.099,.084,.082,.023,0x2f3f48);
 for(int i=-1;i<=1;i+=2)Box(i*.033,-.019,.113,.006,.048,.007,trim);}
 }else{
 for(int i=0;i<5;i++)Box(0,.012,.036+i*.011,.085,.039,.005,0x1d2d35);
 Box(0,.05,tip+.016,.014,.018,.018,trim);}
 if(detail&&flash>-.24&&flash<=.054){
 double t=.054-flash;
 glPushMatrix();glTranslated(.061+t*.91,.035+.88*t-5.7*t*t,-.057+t*.17);
 glRotated(1900*t,1,1,0);Box(0,0,0,.014,.012,.032,0xd2a13e);glPopMatrix();}
 }
}
