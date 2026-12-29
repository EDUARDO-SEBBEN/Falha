using System;
using System.Threading.Tasks;
using M=System.Math;
partial class Falha {
 struct Tunnel {public Vec start,dir;public double length,until;}
 class Cloud {
  public readonly Tunnel[] cuts=new Tunnel[8];
  public readonly byte[] open=new byte[64*64];
  public int doors=-1,index;
  public double r2,h2;public double clock=-1,cs,sn,radius,height,fade,baseZ;
  public Vec mid;
 }
 static readonly float[] fogNoise=MakeNoise();
 static float[] MakeNoise(){
  var table=new float[32768];var r=new Random(963);
  for(int i=0;i<table.Length;i++)table[i]=(float)(r.NextDouble()-.5);
  return table;
 }
 [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
 static double Noise3(double x,double y,double z){
  int a=(int)x,b=(int)y,c=(int)z;if(a>x)a--;if(b>y)b--;if(c>z)c--;
  x-=a;y-=b;z-=c;
  int i=a&31,j=(a+1)&31,k=(b&31)<<5,l=((b+1)&31)<<5,m=(c&31)<<10,n=((c+1)&31)<<10;
  return ((fogNoise[i+k+m]*(1-x)+fogNoise[j+k+m]*x)*(1-y)+(fogNoise[i+l+m]*(1-x)+fogNoise[j+l+m]*x)*y)*(1-z)+
         ((fogNoise[i+k+n]*(1-x)+fogNoise[j+k+n]*x)*(1-y)+(fogNoise[i+l+n]*(1-x)+fogNoise[j+l+n]*x)*y)*z;
 }
 void Bloom(Effect e){
  // Keep the origin on the thrower's side if a moving door closed in flight.
  if(map[(int)e.x,(int)e.y]!=0&&e.owner!=null){
   double d=M.Max(0,M.Min(e.owner.D(e),Ray(e.owner,e.owner.Angle(e))-.08));
   double a=e.owner.Angle(e);e.x=e.owner.x+d*M.Cos(a);e.y=e.owner.y+d*M.Sin(a);
  }
  e.kind=2;e.life=15;e.cloud=new Cloud();Prepare(e);
 }
 Cloud Prepare(Effect e){
  Cloud c=e.cloud;int gates=map[5,15]+8*map[27,15];
  if(map[(int)e.x,(int)e.y]==4){
   e.y=e.sy<15.5?14.94:16.06;c.clock=-1;c.doors=-1;
  }
  if(map[(int)e.x,(int)e.y]!=0){c.fade=0;c.clock=-1;return c;}
  if(c.doors!=gates){
   c.doors=gates;
   // Quantize only lateral reach. Block solid cells and any path behind the first wall.
   for(int j=0;j<64;j++)for(int i=0;i<64;i++){
    double dx=(i-31.5)/14,dy=(j-31.5)/14;
    c.open[i+64*j]=(byte)(Ray(e,M.Atan2(dy,dx))>Len(dx,dy)?1:0);
   }
  }
  double age=15-e.life;if(c.clock==age)return c;
  c.clock=age;c.cs=M.Cos(age*.29);c.sn=M.Sin(age*.29);
  double k=.08+.92*Smooth(age,0,2);c.radius=2*k;c.height=1.12*k;c.r2=1/(c.radius*c.radius);c.h2=1/(c.height*c.height);
  c.baseZ=Base(e);c.mid=new Vec(e.x,e.y,c.baseZ+.73*k);
  c.fade=Smooth(age,0,.43)*Smooth(e.life,0,3.5);
  return c;
 }
 void Pierce(Unit p,double dx,double dy,double dz,double distance){
  foreach(Effect e in effects)if(e.kind==2){
   Cloud c=Prepare(e);
   Vec v=new Vec(dx,dy,dz),o=new Vec(p.x,p.y,p.Eye+Base(p)),delta=c.mid-o;
   if((delta-v*Clamp(delta.Dot(v)/v.Dot(v),0,distance)).Length>2.3)continue;
   c.cuts[c.index++%8]=new Tunnel{start=o,dir=v.Unit,length=v.Length*distance,until=c.clock+.52};
  }
 }
 double Density(Cloud c,Vec p,out double grain){
  grain=0;if(c.fade<=0)return 0;double x=p.x-c.mid.x,y=p.y-c.mid.y,z=p.z-c.mid.z;
  double r=(x*x+y*y)*c.r2+z*z*c.h2;
  if(r>=1.24||c.open[(int)(32+x*14)+64*(int)(32+y*14)]==0)return 0;
  if(p.x<0||p.y<0||p.x>=33||p.y>=33||map[(int)p.x,(int)p.y]!=0||p.z<(training?0:Floor(p.x,p.y)))return 0;
  double u=x*c.cs-y*c.sn,w=x*c.sn+y*c.cs,h=z-c.clock*.09;
  grain=Noise3(u*2.6,w*2.6,h*3.2)+.43*Noise3(u*6,w*6,h*7);
  double d=Clamp((1-r+grain*.59)*1.85,0,1)*(.92+.50*grain);
  if(d<=0)return 0;if(c.index==0)return d*4.6*c.fade;
  for(int j=0;j<M.Min(c.index,8);j++){
   Tunnel cut=c.cuts[j];double left=cut.until-c.clock;if(left<=0)continue;
   Vec v=p-cut.start;double t=Clamp(v.Dot(cut.dir),0,cut.length);
   Vec off=v-cut.dir*t;double radius=.155*Smooth(left,0,.46);
   d*=Smooth(off.Dot(off),radius*radius*.35,radius*radius);
  }
  return d*4.6*c.fade;
 }
 // Integrate only the part of this ray that is inside the cloud and in front of scene depth.
 double Integrate(Cloud c,Vec eye,Vec dir,double end,bool visual,out double light){
  light=0;Vec q=c.mid-eye;double scaleZ=c.radius/c.height;
  q.z*=scaleZ;Vec stretched=dir;stretched.z*=scaleZ;
  double span=stretched.Length,along=q.Dot(stretched)/span,rr=c.radius*1.118;
  double disc=rr*rr-q.Dot(q)+along*along;if(disc<=0)return 0;
  double half=M.Sqrt(disc),first=M.Max(.001,(along-half)/span),last=M.Min(end,(along+half)/span);
  if(first>=last)return 0;
  int count=(int)M.Ceiling((last-first)/(visual?(detail?.136:.186):.117));
  double ds=(last-first)/count,trans=1;
  for(int i=0;i<count;i++){
   double t=first+(i+.5)*ds;Vec pos=new Vec(eye.x+dir.x*t,eye.y+dir.y*t,eye.z+dir.z*t);double grain,d=Density(c,pos,out grain);
   if(d<=0)continue;
   double amount=trans*(1-M.Exp(-ds*d));
   if(visual){
    Vec local=new Vec(pos.x-c.mid.x,pos.y-c.mid.y,pos.z-c.mid.z);
    light+=amount*Clamp(.535+.15*local.z-.135*local.x-.084*local.y+grain*.34,.26,.92);
   }
   trans-=amount;if(trans<.004)return 1;
  }
  return 1-trans;
 }
 double Obscurity(Pt a,Pt b){
  double trans=1;
  foreach(Effect e in effects)if(e.kind==2){
   Vec from=new Vec(a.x,a.y,Base(a)+(a is Unit?((Unit)a).Eye:.62));
   Vec to=new Vec(b.x,b.y,Base(b)+(b is Unit?((Unit)b).Eye:.62));double l;
   trans*=1-Integrate(Prepare(e),from,(to-from).Unit,(to-from).Length,false,out l);
  }
  return 1-trans;
 }
}
