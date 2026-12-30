using System;
using System.IO;
using System.Collections.Generic;
using M=System.Math;
partial class Falha {
 // Preserve seams and sharp edges. Area weighting keeps planar faces flat near bevels.
 struct Fan {public Vec unit,area;}
 static void SmoothMesh(List<Tri> tris,bool organic){
  var vertex=new Dictionary<Vec,List<Fan>>();
  foreach(Tri t in tris){
   var f=new Fan{unit=t.n,area=(t.b-t.a).Cross(t.c-t.a)};
   foreach(Vec v in new[]{t.a,t.b,t.c}){
    List<Fan> group;if(!vertex.TryGetValue(v,out group))vertex[v]=group=new List<Fan>();
    group.Add(f);
   }
  }
  foreach(Tri t in tris){
   double limit=organic?.30:.64;
   t.na=Weighted(vertex[t.a],t.n,limit);t.nb=Weighted(vertex[t.b],t.n,limit);t.nc=Weighted(vertex[t.c],t.n,limit);
  }
 }
 static Vec Weighted(List<Fan> fan,Vec normal,double limit){
  Vec sum=new Vec();foreach(var f in fan)if(f.unit.Dot(normal)>limit)sum+=f.area;
  return sum.Length>1e-9?sum.Unit:normal;
 }
 void SolidVertex(Vec p,Vec n,int col){Color3(col,.81+.28*n.z-.11*n.y+.13*n.x);Vtx(p);}
 void CoatedVertex(Vec p,Vec n,int b){double k=.83+.23*n.z-.15*n.y+.12*n.x;glColor4d(k,k,k,1);FinishVertex(p,b);}
 static readonly string[] lodNames={"caixa1","caixa2","caixa3","barril","palmeira","fachada","janela","duto"};
 byte[] light16;
 void ReadLods(){
  light16=File.ReadAllBytes(Data("sol16.bin"));
  for(int i=0;i<4;i++)Tex(64+i,"nr"+i);
  using(var r=new BinaryReader(File.OpenRead(Data("lod16.bin")))){
   int list=700;
   foreach(string name in lodNames){
    int size=r.ReadInt32();var tris=new List<Tri>(size);
    for(int i=0;i<size;i++){
     Tri t=new Tri{col=r.ReadInt32(),a=ReadVec(r),b=ReadVec(r),c=ReadVec(r)};
     t.n=(t.b-t.a).Cross(t.c-t.a).Unit;tris.Add(t);
    }
    SmoothMesh(tris,name=="palmeira");lists[name+"/Far"]=list;
    glNewList(list++,4864);StaticTriangles(tris,false);glEndList();
   }
  }
 }
 double Solar(int id,double u,double v){
  double x=5*u,y=5*v;int i=(id/96*8+1+(int)y)*768+id%96*8+1+(int)x;
  x-=(int)x;y-=(int)y;
  return ((light16[i]*(1-x)+light16[i+1]*x)*(1-y)+(light16[i+768]*(1-x)+light16[i+769]*x)*y)/255;
 }
 // Six inset planes, twelve edge strips and eight corner triangles.
 void Bevel(double x,double y,double z,double w,double d,double h,int col){
  double radius=M.Min(.032,M.Min(w,M.Min(d,h))*.19);
  double[] half={w*.5-radius,d*.5-radius,h*.5-radius,x,y,z};
  glBegin(7);
  for(int axis=0;axis<3;axis++){
   int j=(axis+1)%3,k=(axis+2)%3;
   for(int s=-1;s<=1;s+=2){
    for(int a=0;a<4;a++)EdgePoint(half,axis,j,k,s,a==0||a==3?-1:1,a<2?-1:1,axis,radius,col);
    for(int b=-1;b<=1;b+=2){
     EdgePoint(half,axis,j,k,s,b,-1,axis,radius,col);
     EdgePoint(half,axis,j,k,s,b,1,axis,radius,col);
     EdgePoint(half,axis,j,k,s,b,1,j,radius,col);
     EdgePoint(half,axis,j,k,s,b,-1,j,radius,col);
    }
   }
  }
  glEnd();glBegin(4);
  for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)for(int k=-1;k<=1;k+=2)
   for(int a=0;a<3;a++)EdgePoint(half,0,1,2,i,j,k,a,radius,col);
  glEnd();
 }
 void EdgePoint(double[] half,int a,int b,int c,int i,int j,int k,int face,double rad,int color){
  int x=a==0?i:b==0?j:k,y=a==1?i:b==1?j:k,z=a==2?i:b==2?j:k;
  double u=x*(half[0]+(face==0?rad:0)),v=y*(half[1]+(face==1?rad:0)),w=z*(half[2]+(face==2?rad:0));
  Color3(color,face==2?(z>0?1.08:.55):face==0?.825+.095*x:.76+.10*y);
  u+=half[3];v+=half[4];w+=half[5];glTexCoord2d(u+v,w+v*.6);glVertex3d(u,v,w);
 }
 void Dressing(){grass17.Clear();
  var rnd=new Random(3704);
  glDisable(3553);glEnable(3042);glDepthMask(0);glEnable(32823);glPolygonOffset(-1,-2);
  foreach(Face f in walls){
   Vec p=f.At(.5,0,.2);if(p.x<1||p.y<1||p.x>=32||p.y>=32||Floor(p.x,p.y)>0||map[(int)p.x,(int)p.y]!=0)continue;
   glBegin(8);
   for(int j=0;j<=8;j++){
    double u=j/8.0;Vec a=f.At(u,.001,.002),b=f.At(u,.001,.09+rnd.NextDouble()*.22);
    Color3(0x33271b,1,.38);glVertex3d(a.x,a.y,a.z);Color3(0x58402a,1,0);glVertex3d(b.x,b.y,b.z);
   }glEnd();
   if(f.id%3==0){
    double start=.18+.64*rnd.NextDouble();Vec grass=f.At(start,0,.1);grass17.Add(new Pt(grass.x,grass.y));glBegin(4);
    for(int j=0;j<26;j++){
     double u=start+(rnd.NextDouble()-.5)*.32,d=.024+rnd.NextDouble()*.092;
     Vec a=f.At(u,0,d),b=f.At(u+.013,0,d+.006),tip=f.At(u+.11*rnd.NextDouble()-.055,.04+.12*rnd.NextDouble(),d+.038);
     Color3(0x393d20,1,.96);glVertex3d(a.x,a.y,.002);glVertex3d(b.x,b.y,.002);
     Color3(j%3==0?0xc2ab61:0x909448,1,.86);glVertex3d(tip.x,tip.y,tip.z);
    }glEnd();
   }
   if(f.id%5!=2)continue;
   Vec q=f.At(.33,.002,.39);glBegin(6);Color3(0x261d17,1,.46);glVertex3d(q.x,q.y,.002);
   for(int j=0;j<=18;j++){double a=j*PI/9,d=.17+.09*M.Sin(5*a+f.id);Color3(0x372819,1,0);glVertex3d(q.x+M.Cos(a)*d,q.y+M.Sin(a)*d,.002);}glEnd();
  }
  foreach(var q in wet17){
   glBegin(6);Color3(0x45596a,1,.62);glVertex3d(q.x,q.y,.003);
   for(int i=0;i<=40;i++){double a=i*PI/20,r=.38+.059*M.Cos(5*a)+.034*M.Sin(9*a);
    Color3(i<14?0xaabcc0:0x422f20,1,.34);glVertex3d(q.x+r*M.Cos(a),q.y+.58*r*M.Sin(a),.003);}
   glEnd();
  }
  glDisable(32823);glDepthMask(1);glDisable(3042);
 }
 void Crack(Face f,bool high){
  glBegin(8);Color3(0x292621,1,.46);
  for(int i=0;i<=18;i++){double u=.13+i*.027+.021*M.Cos(i*3.19+f.id),z=.83-i*.035+.026*M.Sin(i*2.17);
   DecalPoint(f,u,z,high);DecalPoint(f,u+.006*(1-i/21.0),z+.003,high);}
  glEnd();
 }
 void CompileProps(){
  for(int i=0;i<4;i++)for(int j=0;j<2;j++){
   glNewList(30+i*2+j,4864);Cargo(i,j==1);glEndList();
  }
  glNewList(39,4864);Dressing();glEndList();
 }
 void Props(Unit eye){
  for(int i=0;i<4;i++){
   double x=i==0?4.5:i==1?28.5:i==2?2.5:30.5,y=i<2?9.5:21.5;
   glCallList(30+i*2+(Len(eye.x-x,eye.y-y)>(detail?10:6)?1:0));
  }
  glCallList(39);
 }
}
