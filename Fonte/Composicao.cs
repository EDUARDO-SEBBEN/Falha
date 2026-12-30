using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using M=System.Math;
partial class Falha {
 [DllImport("opengl32",EntryPoint="glReadPixels")]static extern void DepthPixels(int x,int y,int w,int h,int fmt,int type,[Out] ushort[] data);
 [DllImport("opengl32",EntryPoint="glTexImage2D")]static extern void FogPixels(int tex,int level,int channels,int w,int h,int border,int fmt,int type,byte[] data);
 [DllImport("opengl32")]static extern void glRasterPos2d(double x,double y);
 [DllImport("opengl32")]static extern int glGetError();
 [DllImport("opengl32",EntryPoint="glTexSubImage2D")]static extern void FogUpdate(int target,int level,int x,int y,int w,int h,int format,int type,byte[] pixels);
 int fogW,fogH;
 ushort[] depthBuffer;
 byte[] fogBuffer;
 readonly Cloud[] volumes=new Cloud[16];
 void Flat(){
  glMatrixMode(5889);glLoadIdentity();glMatrixMode(5888);glLoadIdentity();
 }
 void SmokePass(Unit player){
  if(effects.Count==0)return;int num=0;
  Vec eye=new Vec(player.x,player.y,Base(player)+player.Eye);
  double a=player.a+player.drift+player.sway,pitch=player.pitch+player.kick+player.rise;
  Vec forward=new Vec(M.Cos(a)*M.Cos(pitch),M.Sin(a)*M.Cos(pitch),M.Sin(pitch));
  Vec right=new Vec(-M.Sin(a),M.Cos(a),0),up=forward.Cross(right);
  foreach(var e in effects)if(e.kind==2&&num<volumes.Length){
   Cloud c=Prepare(e);double d=(c.mid-eye).Dot(forward);
   double frame=M.Tan(fov*PI/360)*H/W/(1+(player.gun==6?2.85:.42)*player.zoom);
   if(c.fade<=0||d < -2.25||M.Abs((c.mid-eye).Dot(right))>2.25+(d+2.25)*frame*vw/vh||M.Abs((c.mid-eye).Dot(up))>2.25+(d+2.25)*frame)continue;
   int j=num++;while(j>0&&(volumes[j-1].mid-eye).Dot(forward)>d){volumes[j]=volumes[j-1];j--;}volumes[j]=c;
  }
  if(num==0)return;
  int w=M.Min(detail?224:144,(vw+3)/4),h=M.Max(1,(int)M.Round((double)w*vh/vw)),stride=(vw+1)&~1;
  if(depthBuffer==null||depthBuffer.Length!=stride*vh)depthBuffer=new ushort[stride*vh];
  if(fogBuffer==null||fogBuffer.Length!=w*h*4)fogBuffer=new byte[w*h*4];

  double scale=M.Tan(fov*PI/360)*H/W/(1+(player.gun==6?2.85:.42)*player.zoom);
  bool gpu=num==1&&DrawFog16(volumes[0],eye,forward,right,up,scale,w,h);
  if(!gpu){
  DepthPixels(0,0,vw,vh,6402,5123,depthBuffer);
  Parallel.For(0,h,row=>{
   int sy=(int)((row+.5)*vh/h);
   Vec baseDir=forward+up*((2*(row+.5)/h-1)*scale);
   for(int col=0;col<w;col++){
    int sx=(int)((col+.5)*vw/w),o=4*(col+w*row);
    double depth=depthBuffer[sx+sy*stride]/65535.0;
    Vec ray=baseDir+right*((2*(col+.5)/w-1)*scale*vw/vh);
    double len=ray.Length,end=len*.04/(1-depth*(1-.04/65));ray=ray*(1/len);
    double trans=1,value=0;
    for(int j=0;j<num&&trans>.005;j++){
     double glow;double opacity=Integrate(volumes[j],eye,ray,end,true,out glow);
     value+=glow*trans;trans*=1-opacity;
    }
    // Premultiplied color prevents dark seams in the bilinear upscale.
    fogBuffer[o]=(byte)(value*244);fogBuffer[o+1]=(byte)(value*248);fogBuffer[o+2]=(byte)(value*255);
    fogBuffer[o+3]=(byte)M.Round((1-trans)*255);
   }
  });
  glDisable(2929);glEnable(3553);glBindTexture(3553,39);
  glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
  glTexParameteri(3553,10242,10496);glTexParameteri(3553,10243,10496);
  if(w!=fogW||h!=fogH){FogPixels(3553,0,6408,w,h,0,6408,5121,fogBuffer);fogW=w;fogH=h;}
  else FogUpdate(3553,0,0,0,w,h,6408,5121,fogBuffer);
  }else{glDisable(2929);glEnable(3553);glBindTexture(3553,71);}
  glEnable(3042);glBlendFunc(1,771);
  glMatrixMode(5889);glPushMatrix();glMatrixMode(5888);glPushMatrix();Flat();
  Color3(0xffffff);glBegin(7);
  glTexCoord2d(0,0);glVertex3d(-1,-1,0);glTexCoord2d(1,0);glVertex3d(1,-1,0);
  glTexCoord2d(1,1);glVertex3d(1,1,0);glTexCoord2d(0,1);glVertex3d(-1,1,0);glEnd();
  glPopMatrix();glMatrixMode(5889);glPopMatrix();glMatrixMode(5888);
  glBlendFunc(770,771);glDisable(3042);glDisable(3553);glEnable(2929);
 }
}
