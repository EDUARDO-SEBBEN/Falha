using System;
using System.Runtime.InteropServices;
partial class Falha{
 delegate void Texture3(int target,int level,int internalFormat,int w,int h,int d,int border,int format,int type,byte[] data);
 delegate void Set3(int loc,float x,float y,float z);
 delegate void FboTexture(int target,int attachment,int textureTarget,int texture,int level);
 delegate void MakeFbo(int count,out int fb);
 delegate void BindFbo(int target,int fb);
 delegate int CheckFbo(int target);
 BindFbo bindFbo;FboTexture fboTex;CheckFbo checkFbo;Set3 set3;
 int fogShader,fbo16,gpuW,gpuH,fogFrames;
 int[] params16=new int[33];
 const string fogCode=@"#version 120
 uniform sampler2D sceneZ,visibility;
 uniform sampler3D grain;
 uniform vec3 eye,front,across,vertical,center,shape,phase,flags;
 uniform vec3 hole[8],axis[8],extent[8],holes;
 float density(vec3 p,out float g){
  vec3 v=p-center;
  float r=dot(v.xy,v.xy)*shape.x+v.z*v.z*shape.y;
  if(r>=1.24||p.z<0.||texture2D(visibility,(v.xy*14.+32.)/64.).r<.5)return 0.;
  if(flags.x>0.&&p.x>15.&&p.x<18.&&p.y>=10.&&p.y<=20.){
   float edge=min((p.y-10.)*.5,(20.-p.y)*.5);
   if(p.y>18.)edge=floor(edge*8.)*.125;
   if(p.z<.38*min(1.,min(edge,min(p.x-15.,18.-p.x)*1.8)))return 0.;
  }
  vec3 q=vec3(v.x*phase.x-v.y*phase.y,v.x*phase.y+v.y*phase.x,v.z-phase.z);
  g=texture3D(grain,(q*vec3(2.6,2.6,3.2)+.5)/32.).r-.5+
   .43*(texture3D(grain,(q*vec3(6.,6.,7.)+.5)/32.).r-.5);
  float densityValue=clamp((1.-r+g*.59)*1.85,0.,1.)*(.92+.50*g)*4.6*shape.z;
  for(int i=0;i<8;i++){
   if(float(i)>=holes.x)break;
   vec3 a=p-hole[i];
   vec3 delta=a-axis[i]*clamp(dot(a,axis[i]),0.,extent[i].x);
   densityValue*=smoothstep(extent[i].y*.35,extent[i].y,dot(delta,delta));
  }
  return densityValue;
 }
 void main(){
  vec2 uv=gl_TexCoord[0].xy;
  vec3 ray=front+(uv.x*2.-1.)*across+(uv.y*2.-1.)*vertical;
  float limit=length(ray)*.04/(1.-texture2D(sceneZ,uv).r*(1.-.04/65.));
  ray=normalize(ray);
  vec3 s=vec3(1.,1.,2./1.12),v=ray*s,d=(center-eye)*s;
  float span=length(v),along=dot(d,v)/span,disc=flags.y-dot(d,d)+along*along;
  gl_FragColor=vec4(0.);
  if(disc<=0.)return;
  float offset=sqrt(disc),start=max(.001,(along-offset)/span),stop=min(limit,(along+offset)/span);
  if(stop<=start)return;
  float count=ceil((stop-start)/flags.z),stepLen=(stop-start)/count,tr=1.,l=0.;
  for(int j=0;j<36;j++){
   if(float(j)>=count)break;
   vec3 p=eye+ray*(start+(float(j)+.5)*stepLen);
   float g,den=density(p,g);if(den<=0.)continue;
   float a=tr*(1.-exp(-stepLen*den));
   l+=a*clamp(.535+dot(p-center,vec3(-.135,-.084,.15))+g*.34,.26,.92);
   tr-=a;if(tr<.004){tr=0.;break;}
  }
  gl_FragColor=vec4(l*vec3(.95686,.97255,1.),1.-tr);
 }";
 void InitFog16(){
  if(occlusion16==0)return;
  try{
   bindFbo=Proc<BindFbo>("glBindFramebuffer");fboTex=Proc<FboTexture>("glFramebufferTexture2D");
   checkFbo=Proc<CheckFbo>("glCheckFramebufferStatus");set3=Proc<Set3>("glUniform3f");
   var tex=Proc<Texture3>("glTexImage3D");var gen=Proc<MakeFbo>("glGenFramebuffers");
   var loc=Proc<Locate>("glGetUniformLocation");var assign=Proc<SetInt>("glUniform1i");
   int id=Fragment16(fogCode);if(id==0)return;
   gen(1,out fbo16);if(fbo16==0)return;
   byte[] values=new byte[fogNoise.Length];
   for(int i=0;i<values.Length;i++)values[i]=(byte)((fogNoise[i]+.5)*255+.5);
   glBindTexture(32879,70);glTexParameteri(32879,10241,9729);glTexParameteri(32879,10240,9729);
   tex(32879,0,6409,32,32,32,0,6409,5121,values);
   useProgram(id);assign(loc(id,"visibility"),1);assign(loc(id,"grain"),2);useProgram(0);
   string[] keys={"eye","front","across","vertical","center","shape","phase","flags"};
   for(int i=0;i<keys.Length;i++)params16[i]=loc(id,keys[i]);
   params16[8]=loc(id,"holes");
   for(int j=0;j<8;j++){
    params16[9+j]=loc(id,"hole["+j+"]");params16[17+j]=loc(id,"axis["+j+"]");params16[25+j]=loc(id,"extent["+j+"]");
   }
   if(glGetError()==0)fogShader=id;
  }catch(NotSupportedException){fogShader=0;}
 }
 readonly byte[] cloudMask=new byte[4096];
 void Uniform16(int i,Vec v){set3(params16[i],(float)v.x,(float)v.y,(float)v.z);}
 bool DrawFog16(int clouds,Vec eye,Vec forward,Vec right,Vec up,double scale,int w,int h){
  if(fogShader==0||occlusion16==0||!gradeOn)return false;

  glBindTexture(3553,71);
  if(gpuW!=w||gpuH!=h){
   glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
   glTexParameteri(3553,10242,33071);glTexParameteri(3553,10243,33071);
   glTexImage2D(3553,0,6408,w,h,0,6408,5121,IntPtr.Zero);
   bindFbo(36160,fbo16);fboTex(36160,36064,3553,71,0);
   bool complete=checkFbo(36160)==36053;bindFbo(36160,0);
   if(!complete){fogShader=0;return false;}gpuW=w;gpuH=h;
  }
  // Composite premultiplied layers from far to near against the same scene depth.
  for(int layer=clouds-1;layer>=0;layer--){
  Cloud c=volumes[layer];
  for(int i=0;i<4096;i++)cloudMask[i]=(byte)(c.open[i]*255);
  active16(33985);glBindTexture(3553,69);
  glTexParameteri(3553,10241,9728);glTexParameteri(3553,10240,9728);
  FogPixels(3553,0,6409,64,64,0,6409,5121,cloudMask);
  active16(33986);glBindTexture(32879,70);active16(33984);glBindTexture(3553,68);
  bindFbo(36160,fbo16);glViewport(0,0,w,h);glDisable(2929);if(layer==clouds-1)glDisable(3042);else{glEnable(3042);glBlendFunc(1,771);}
  glMatrixMode(5889);glPushMatrix();glMatrixMode(5888);glPushMatrix();Flat();
  useProgram(fogShader);
  Uniform16(0,eye);Uniform16(1,forward);Uniform16(2,right*(scale*vw/vh));Uniform16(3,up*scale);
  Uniform16(4,c.mid);Uniform16(5,new Vec(c.r2,c.h2,c.fade));Uniform16(6,new Vec(c.cs,c.sn,c.clock*.09));
  Uniform16(7,new Vec(training?0:1,c.radius*c.radius*1.118*1.118,detail?.136:.186));
  int holes=0;
  foreach(var t in c.cuts)if(t.until>c.clock){
   double r=.155*Smooth(t.until-c.clock,0,.46);
   Uniform16(9+holes,t.start);Uniform16(17+holes,t.dir);Uniform16(25+holes,new Vec(t.length,Math.Max(1e-14,r*r),0));holes++;
  }
  Uniform16(8,new Vec(holes,0,0));
  glBegin(7);glTexCoord2d(0,0);glVertex3d(-1,-1,0);glTexCoord2d(1,0);glVertex3d(1,-1,0);
  glTexCoord2d(1,1);glVertex3d(1,1,0);glTexCoord2d(0,1);glVertex3d(-1,1,0);glEnd();
  useProgram(0);bindFbo(36160,0);glViewport(0,0,vw,vh);glEnable(2929);
  glPopMatrix();glMatrixMode(5889);glPopMatrix();glMatrixMode(5888);
  }glDisable(3042);
  if(glGetError()!=0){fogShader=0;return false;}fogFrames++;return true;
 }
}
