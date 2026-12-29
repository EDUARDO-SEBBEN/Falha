using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using M=System.Math;
partial class Falha {
 [DllImport("opengl32",EntryPoint="glReadPixels")]static extern void ScenePixels(int x,int y,int w,int h,int format,int type,[Out]int[] buffer);
 [DllImport("opengl32",EntryPoint="glDrawPixels")]static extern void DrawScene(int w,int h,int format,int type,int[] buffer);
 bool gradeOn=true;
 int[] sceneBuffer;
 readonly int[] reds=new int[65536],greens=new int[65536],blues=new int[65536];
 void InitGrade(){InitFilter();
  for(int lum=0;lum<256;lum++){
   double l=lum/255.0,bright=Smooth(l,.27,.92),shade=1-Smooth(l,.03,.57);
   double tone=.032+.918*(.61*l+.39*Smooth(l,0,1));
   for(int value=0;value<256;value++){
    int i=lum*256+value;
    double chroma=(value/255.0-l)*(1.02-.08*bright);
    double accent=Smooth(chroma,.03,.22);
    reds[i]=Channel(tone+chroma+.046*bright-.012*shade+.048*accent)<<16;
    greens[i]=Channel(tone+chroma*.95+.012*bright+.005*shade)<<8;
    blues[i]=Channel(tone+chroma+.052*shade-.029*bright+.035*accent);
   }
  }
 }
 static int Channel(double v){
  if(v>.88)v=.88+.118*(1-M.Exp(-8.47*(v-.88)));
  return (int)Clamp(v*255+.5,4,254);
 }
 void GradeCpu(){
  if(sceneBuffer==null||sceneBuffer.Length!=vw*vh)sceneBuffer=new int[vw*vh];
  ScenePixels(0,0,vw,vh,32993,5121,sceneBuffer);
  Parallel.For(0,(vh+15)/16,block=>{
   int end=M.Min((block+1)*16*vw,sceneBuffer.Length);
   for(int i=block*16*vw;i<end;i++){
    int p=sceneBuffer[i],r=(p>>16)&255,g=(p>>8)&255,b=p&255;
    int row=(r*54+g*183+b*19)&65280;
    sceneBuffer[i]=unchecked((int)0xff000000)|reds[row+r]|greens[row+g]|blues[row+b];
   }
  });
  Flat();glRasterPos2d(-1,-1);DrawScene(vw,vh,32993,5121,sceneBuffer);
 }
}
