using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.IO;
using M=System.Math;
partial class Falha{
 [DllImport("opengl32")]static extern void glPolygonOffset(float a,float b);
 class Face{
 public bool draw;public int id,tex,near;public double x,y,dx,dy,h;
 public Vec At(double u,double z,double offset){return new Vec(x+dx*u+dy*offset,y+dy*u-dx*offset,z);}
 public double U(double a,double b){return dx*(a-x)+dy*(b-y);}
 public double D(double a,double b){return dy*(a-x)-dx*(b-y);}
 }
 List<Face> walls=new List<Face>();
 float[] probes;int cloth=8;float[] heightMap,normalMap,gi;
 static float[] Floats(string name){byte[] bytes=File.ReadAllBytes(Data(name));var a=new float[bytes.Length/4];Buffer.BlockCopy(bytes,0,a,0,bytes.Length);return a;}
 [DllImport("glu32.dll")]static extern int gluBuild2DMipmaps(int target,int components,int width,int height,int format,int type,IntPtr data);
 void Tex(int id,string file){
 byte[] pix=File.ReadAllBytes(Data(file+".rgb"));
 if(id>=20&&id<26)for(int i=0;i<pix.Length;i++)pix[i]=(byte)Clamp(pix[i]*(.56+(id-20)*.112+(i%3==2?.042:0)),0,255);
 IntPtr ptr=Marshal.AllocHGlobal(pix.Length);try{Marshal.Copy(pix,0,ptr,pix.Length);
 glBindTexture(3553,id);glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
 int h=pix.Length/(512*3);
 if(pix.Length!=512*h*3||h!=512&&h!=1024)throw new InvalidDataException(file);
 glTexParameteri(3553,10241,9987);
 if(gluBuild2DMipmaps(3553,3,512,h,6407,5121,ptr)!=0)throw new InvalidDataException(file);}finally{Marshal.FreeHGlobal(ptr);}
 }
 void InitPatio(){
 heightMap=Floats("altura.bin");normalMap=Floats("normal.bin");gi=Floats("gi.bin");
 probes=Floats("sondas.bin");for(int n=0;n<6;n++)Tex(20+n,"tecido");
 for(int i=0;i<4;i++)Tex(12+i,"reboco"+i);Tex(11,"metal");Tex(16,"ceu");Tex(17,"cartaz");Tex(7,"terra");Tex(8,"tecido");Tex(9,"madeira");Models();
 }
 Vec Bounce(int id,double u,double v){
 int i=3*((id/96*8+1+(int)(5*v))*768+id%96*8+1+(int)(5*u));
 return new Vec(gi[i],gi[i+1],gi[i+2]);
 }
 bool Roof(double x,double y){
 if(x<1||x>32||x>=9&&x<24)return false;
 double a=x<9?1:24;
 for(int b=5;b<=21;b+=16)if(y>=b&&y<b+2)return !(y<b+1&&((int)(x-a)==2||(int)(x-a)==5));
 return false;
 }
 bool Sun(double x,double y,double z){
 if(z<1.75&&Roof(x-.58*(1.75-z),y-.39*(1.75-z)))return false;
 for(double h=.033;h+z<1.92;h+=.084){
 int a=(int)(x-.58*h),b=(int)(y-.39*h);if(a<0||b<0||a>=33||b>=33)return false;
 int t=map[a,b];if(t!=0&&t!=4&&h+z<(t==1?1.85:1.38))return false;
 }return true;
 }
 double LightAt(Unit p){
 if(training)return 1;
 double z=Clamp((p.Eye-.21)*2,0,1.999),x=Clamp(p.x-.5,0,31.99),y=Clamp(p.y-.5,0,31.99);
 Vec v=new Vec();
 for(int i=0;i<8;i++){
 int a=i%2,b=i/2%2,c=i/4;
 int k=3*(((int)z+c)*1089+((int)y+b)*33+(int)x+a);
 double w=(a==1?x%1:1-x%1)*(b==1?y%1:1-y%1)*(c==1?z%1:1-z%1);
 v=v+new Vec(probes[k],probes[k+1],probes[k+2])*w;
 }
 return Clamp((Sun(p.x,p.y,p.Eye)?.88:.45)+v.y*1.87+v.z*.52,.45,1.18);
 }
 void Tint(Unit p){cloth=20+(int)Clamp((LightAt(p)-.54)*9,0,5);}
  void FloorVertex(int x,int y,double u,double v){
 Vec b=Bounce(x*33+y,u,v);
 double a=.58+.42*Solar(x*33+y,u,v);
 double gap=M.Min(M.Min(map[x-1,y]>0?u:1,map[x+1,y]>0?1-u:1),M.Min(map[x,y-1]>0?v:1,map[x,y+1]>0?1-v:1));
 a*=.61+.39*Smooth(gap,0,.32);
 glColor4d(a+b.x*1.6,a*.98+b.y*1.6,a*.95+b.z*1.6,1);glTexCoord2d((x+u)/2.15,(y+v)/2.15);glVertex3d(x+u,y+v,0);
 }
 void Soil(int x,int y){
 glBindTexture(3553,7);glEnable(3553);
 for(int j=0;j<8;j++){glBegin(8);for(int i=0;i<=8;i++){FloorVertex(x,y,i/8.0,j/8.0);FloorVertex(x,y,i/8.0,(j+1)/8.0);}glEnd();}
 glBindTexture(3553,5);
 }
 void Plaster(int x,int y,double h){
 Box(x+.5,y+.5,.6,.89,.89,1.2,0x324857);
 for(int j=0;j<4;j++){
 double dx=new[]{1,0,-1,0}[j],dy=new[]{0,1,0,-1}[j];
 int xx=x+(int)dy,yy=y-(int)dx;if(xx<1||yy<1||xx>=32||yy>=32||map[xx,yy]!=0&&map[xx,yy]!=4)continue;
 var face=new Face{x=x+.5-.5*dx+.5*dy,y=y+.5-.5*dy-.5*dx,dx=dx,dy=dy,id=1089+(x*33+y)*4+j,h=h};
 face.tex=1000+walls.Count;face.near=2000+walls.Count;walls.Add(face);
 }}
 int Index(double u,double v){return (int)Clamp(u*255,0,255)+256*(int)Clamp(v*255,0,255);}
 int WallId(Face f){
  int code=(f.id*37+f.id/7)%13;
  return code<8?0:1+(f.id/4)%3;
 }
 int Sample(Face f,double u,double v){return WallId(f)*65536+Index(u,v);}
 double Depth(Face f,double u,double v){return heightMap[Sample(f,u,v)]*Smooth(M.Min(u,1-u),0,.07);}
 double Crest(Face f,double u){return f.h-.026+.009*M.Sin(31*(f.x+f.y+(f.dx+f.dy)*u))+.008*M.Sin(13*(f.x+f.y+(f.dx+f.dy)*u));}
 void PatchVertex(Face f,double u,double v,bool high){
 int i=Sample(f,u,v)*3;double h=Crest(f,u)*v;
 Vec p=f.At(u,h,high?Depth(f,u,v):0);
 double sun=.56+.38*Solar(f.id,u,v);
 double shade=sun*(.96+.19*normalMap[i]+.21*normalMap[i+1])*(.75+.25*Smooth(h,0,.39));
 Vec b=Bounce(f.id,u,v);
 int off=f.id-1089;int cell=off/4;
 for(int dir=-1;dir<=1;dir+=2){
  int other=cell+dir*((int)f.dx*33+(int)f.dy);
  if(other>=0&&other<1089&&map[other/33,other%33]==1){
   double blend=.5*(1-Smooth(dir==1?1-u:u,0,.25));
   if(blend>0)b=b*(1-blend)+Bounce(1089+other*4+off%4,dir==1?0:1,v)*blend;
  }
 }
 glColor4d(shade+b.x*1.4,shade+b.y*1.4,shade+b.z*1.4,1);
 glTexCoord2d(u,v);glVertex3d(p.x,p.y,p.z);
 }
 void CompileFacades(){
 CompileProps();
 foreach(Face f in walls)for(int detailLevel=0;detailLevel<=1;detailLevel++){
 bool hi=detailLevel==1;int n=hi?20:8;
 int wall=hi?f.near:f.tex;
 glNewList(wall+3000,4864);Fixed(f,hi);glEndList();
 glNewList(wall,4864);
 for(int j=0;j<n;j++){glBegin(8);
 for(int k=0;k<=n;k++){PatchVertex(f,(double)k/n,(double)j/n,hi);PatchVertex(f,(double)k/n,(double)(j+1)/n,hi);}glEnd();}
 glBegin(8);Color3(0xabb2a7);
 for(int k=0;k<=n;k++){double u=(double)k/n;foreach(double t in new[]{0.0,-.56}){Vec p=f.At(u,Crest(f,u),t);glVertex3d(p.x,p.y,p.z);}}
 glEnd();glEndList();
 }}
 bool CloseWall(Face f,Unit eye){return detail&&Len(eye.x-f.x-f.dx*.5,eye.y-f.y-f.dy*.5)<5.6;}
 double SurfaceAt(Face f,double u,double h,bool hi){
 if(!hi)return 0;
 double x=Clamp(u,0,.999999)*20,y=Clamp(h/Crest(f,u),0,.999999)*20,a=(int)x/20.0,b=(int)y/20.0;
 x%=1;y%=1;
 double p=Depth(f,a,b),q=Depth(f,a+.05,b),r=Depth(f,a,b+.05),s=Depth(f,a+.05,b+.05);
 return x+y<1?p+(q-p)*x+(r-p)*y:s+(r-s)*(1-x)+(q-s)*(1-y);
 }
 void DecalPoint(Face f,double u,double h,bool hi){
 Vec p=f.At(u,h,SurfaceAt(f,u,h,hi));glVertex3d(p.x,p.y,p.z);}
 void Hole(Face f,double u,double h,bool hi,double size){
 for(int j=0;j<2;j++){
 glPolygonOffset(-5-j,-16-j*12);glBegin(6);Color3(j==0?0x988572:0x231e1c);DecalPoint(f,u,h,hi);
 for(int i=0;i<=12;i++){double a=i*PI/6,d=size*(j==0?1:.64)*(1+.14*M.Cos(5*a));DecalPoint(f,u+d*M.Cos(a),h+d*M.Sin(a),hi);}glEnd();}
 }
 void Fixed(Face f,bool hi){
 if(f.id%9==3)Crack(f,hi);
 if(f.id%7==0&&WallId(f)==0)Poster(f,hi);
 if(f.id%5==0&&WallId(f)==0){glBegin(4);Color3(0x354947,.85,.52);for(int i=0;i<14;i++){double u=.1+i*.055;DecalPoint(f,u,1.8,hi);DecalPoint(f,u+.07,1.8,hi);DecalPoint(f,u+.04,1.52+.2*M.Sin(31*u),hi);}glEnd();}
 if(f.id%6==1&&WallId(f)==0&&f.id%7!=0&&f.id%5!=2){glBegin(8);Color3(0xf79044);for(int j=0;j<54;j++){double u=.095+j*.015,h=.88+.15*M.Sin(u*19)+.23*u;DecalPoint(f,u,h,hi);DecalPoint(f,u,h+.043,hi);}glEnd();}
 if(f.id%4==0)for(int j=0;j<3;j++)Hole(f,.26+j*.13,.67+.068*M.Cos(j*7.8),hi,.023);
 }
 void Facades(Unit eye){
 glEnable(3553);
 // Conservative test against camera side planes. Keep margin for trim and recessed tops.
 double a=eye.a+eye.drift+eye.sway,pitch=eye.pitch+eye.kick+eye.rise;
 double cx=M.Cos(a),cy=M.Sin(a),cp=M.Cos(pitch),sp=M.Sin(pitch),ez=eye.Eye+Base(eye);
 double ty=M.Tan(fov*PI/360)*H/W/(1+(eye.gun==6?2.85:.42)*eye.zoom),tx=ty*vw/vh;
 double mx=M.Sqrt(1+tx*tx),my=M.Sqrt(1+ty*ty);
 foreach(Face f in walls){
  f.draw=false;if(f.D(eye.x,eye.y)<=-.05)continue;
  double x=f.x+.5*f.dx-eye.x,y=f.y+.5*f.dy-eye.y,z=f.h*.5-ez;
  double flat=x*cx+y*cy,depth=flat*cp+z*sp,r=1.2+f.h*.5;
  if(depth< -r||M.Abs(y*cx-x*cy)>depth*tx+r*mx||M.Abs(z*cp-flat*sp)>depth*ty+r*my)continue;
  f.draw=true;int mat=WallId(f);glBindTexture(3553,12+mat);bool close=CloseWall(f,eye);
  if(close)WallMaps(mat);
  glCallList(close?f.near:f.tex);
  if(close&&material16!=0)useProgram(0);
  if(detail&&Len(f.x-eye.x,f.y-eye.y)<15)Decorate(f,Len(f.x-eye.x,f.y-eye.y)>8);}
 glDisable(3553);glEnable(3042);glEnable(32823);glPolygonOffset(-3,-6);
 foreach(Face f in walls)if(f.draw&&f.D(eye.x,eye.y)>0&&Len(eye.x-f.x,eye.y-f.y)<13)glCallList(3000+(CloseWall(f,eye)?f.near:f.tex));
 glPolygonOffset(-5,-20);foreach(Mark m in marks)if(m.face!=null)Hole(m.face,m.x,m.z,CloseWall(m.face,eye),.027);
 glDisable(32823);glDisable(3042);
 }
 void Trace(Unit p,double dx,double dy,double dz,double d,bool mark=true){
 double x=p.x+dx*d,y=p.y+dy*d,z=p.Eye+Base(p)+d*dz;
 
 if(!training)foreach(Face f in walls){
 if(M.Abs(f.D(x,y))>.0001||f.U(x,y)<0||f.U(x,y)>1)continue;
 double slope=dx*f.dy-dy*f.dx;if(slope>=-.001)continue;double u=f.U(x,y);
 double lo=0,hi=.05/-slope;
 for(int i=0;i<11;i++){double t=(lo+hi)/2;
 if(t*slope>SurfaceAt(f,u+t*(dx*f.dx+dy*f.dy),z+t*dz,CloseWall(f,p)))lo=t;else hi=t;}
 if(z+hi*dz<0||z+hi*dz>f.h)return;
 Impact(x+hi*dx,y+hi*dy,z+hi*dz,f.dy,-f.dx,Matter.Cal);
 if(!mark)return;
 if(marks.Count>=60)marks.RemoveAt(0);
 marks.Add(new Mark{face=f,x=Clamp(u+hi*(dx*f.dx+dy*f.dy),.027,.973),z=z+hi*dz});return;}
 if(z<=0||z>1.39&&!training)return;
 bool vertical=M.Abs(x-M.Round(x))<M.Abs(y-M.Round(y));
 double across=vertical?y%1:x%1;
 double depth=.0003;
 if(!training){
 int ix=(int)(x+.002*dx),iy=(int)(y+.002*dy);
 int t=map[ix,iy];
 if(t==4)depth=-.004;
 else if((ix==4||ix==28)&&iy==9)depth=ix==4?-.048:-.1;
 else if(z<.13)depth=.004;
 else if(M.Abs(across-.5)>.442&&M.Abs(across-.5)<.486)depth=.024;
 else if(M.Abs((across*6)%1-.5)<.144&&z<1.29)depth=.011;
 if(!vertical&&(ix+iy)%3==0&&M.Abs(z-.93)<.092&&M.Abs(across-.5)<.29)depth=.031;
 }
 int gx=(int)(x+.002*dx),gy=(int)(y+.002*dy);
 Matter mat=training||map[gx,gy]!=1?Matter.Metal:Matter.Cal;
 if(!training&&gy==9&&(gx==4||gx==28)){
  mat=gx==28&&z>.532?Matter.Metal:Matter.Madeira;
  depth=gx==4?(z>.898?-.222:-.048):mat==Matter.Metal?-.247:vertical?-.027:-.18;
 }
 double nx=vertical?-M.Sign(dx):0,ny=vertical?0:-M.Sign(dy);
 Impact(x+nx*depth,y+ny*depth,z,nx,ny,mat);
 if(!mark)return;
 if(marks.Count>=60)marks.RemoveAt(0);
 marks.Add(new Mark{vertical=vertical,x=x-(vertical?M.Sign(dx)*depth:0),y=y-(vertical?0:M.Sign(dy)*depth),z=z,t=elapsed});
 }
 void Contact(double x,double y,double z,double rad){
 glEnable(3042);glDepthMask(0);glBegin(6);Color3(0x071722,1,.92);glVertex3d(x,y,z);
 Color3(0x071722,1,0);for(int i=0;i<=24;i++)glVertex3d(x+rad*M.Cos(i*PI/12),y+rad*M.Sin(i*PI/12),z);glEnd();glDepthMask(1);glDisable(3042);
 }
 void Prop(string name,double x,double y,double z,double size,double rad,double angle,bool far){
 glPushMatrix();glTranslated(x,y,z);glRotated(angle,0,0,1);x=y=z=0;
 Contact(x,y,z+.009,rad*size);
 if(name.StartsWith("caixa")){
 double w=name=="caixa1"?.44:name=="caixa2"?.57:.316,dep=name=="caixa1"?.44:name=="caixa2"?.38:.303;
 for(int sign=-1;sign<=1;sign+=2)for(int i=-5;i<=5;i++){
 Contact(x+size*sign*w,y+i*.2*dep*size,z+.007,.108*size);
 Contact(x+i*.2*w*size,y+size*sign*dep,z+.007,.108*size);}
 }
 glPushMatrix();glTranslated(x,y,z);glScaled(size,size,size);
 if(name.StartsWith("caixa")){glEnable(3553);glBindTexture(3553,9);}
 Mesh(name+(far?"/Far":"/Base"));glDisable(3553);glPopMatrix();glPopMatrix();
 }
 void Cargo(int i,bool far){
 if(i==0){Prop("caixa1",4.5,9.5,0,1.02,.84,-4,far);Prop("caixa3",4.56,9.44,.898,.87,.58,9,far);}
 if(i==1){Prop("caixa2",28.5,9.5,0,.83,.85,3,far);Prop("barril",28.43,9.54,.532,.89,.48,-14,far);}
 if(i==2)Prop("palmeira",2.5,21.5,0,1.28,.39,27,far);
 if(i==3)Prop("palmeira",30.5,21.5,0,1.12,.4,-33,far);
 }
 static readonly double[] rayXs={3.5,6.5,26.5,29.5,5.5,27.5},rayYs={5.5,21.5};
 void Rays(Unit eye){
 if(!detail)return;
 glEnable(3042);glDepthMask(0);
 foreach(double x in rayXs)foreach(double yy in rayYs){
 bool door=x==5.5||x==27.5;double y=door?15.5:yy;
 if(door&&(yy>6||map[(int)x,15]!=0)||Len(eye.x-x,eye.y-y)>9)continue;
 double alpha=Roof(eye.x,eye.y)||door&&M.Abs(eye.y-y)<2?.14:.009;
 for(int slice=-1;slice<=1;slice++)for(int i=0;i<8;i++){
 double a=x-.36+i*.096;double end=1.64;
 foreach(Unit p in all)if(p.hp>0&&p!=eye&&M.Abs(p.x-(a+.55))<.24&&M.Abs(p.y-y-.38)<.27)end=.92;
 glBegin(8);for(int j=0;j<=6;j++){
 double t=end*j/6;Color3(0xffdb9b,1,alpha*(1-j/6.0)*(.87-.28*M.Abs(slice)));glVertex3d(a+t*.58,y+slice*.14+t*.39,1.7-t);glVertex3d(a+.096+t*.58,y+slice*.14+t*.39,1.7-t);}
 glEnd();
 double dust=(i*.27+elapsed*.091+(slice+1)*.43)%end;Color3(0xffde9d,1,alpha*6);glBegin(0);glVertex3d(a+dust*.58,y+slice*.14+dust*.39+.05,1.7-dust);glEnd();
 }}
 glDepthMask(1);glDisable(3042);
 }
}

