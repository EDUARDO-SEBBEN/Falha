using System;
using System.Runtime.InteropServices;
partial class Falha {
 [DllImport("opengl32",CharSet=CharSet.Ansi,ExactSpelling=true)]static extern IntPtr wglGetProcAddress(string fn);
 [DllImport("opengl32")]static extern void glCopyTexSubImage2D(int tex,int level,int dx,int dy,int x,int y,int w,int h);
 delegate int GenShader(int type);
 delegate int GenProgram();
 delegate void OpShader(int name);
 delegate void SetSource(int name,int n,ref IntPtr str,IntPtr len);
 delegate void GetStatus(int name,int what,out int val);
 delegate void AttachShader(int program,int shader);
 T Proc<T>(string name) where T:class{
  IntPtr fn=wglGetProcAddress(name);
  if(fn.ToInt64()>=-1&&fn.ToInt64()<=3)throw new NotSupportedException();
  return (T)(object)Marshal.GetDelegateForFunctionPointer(fn,typeof(T));
 }
 int gradeProgram,screenW,screenH;
 OpShader useProgram;
 delegate int Locate(int id,string name);
 delegate void SetPixelSize(int id,float x,float y);
 SetPixelSize setPixelSize;
 int pixelSlot;
 void InitFilter(){
  try{
   var create=Proc<GenShader>("glCreateShader");
   var set=Proc<SetSource>("glShaderSource");
   var compile=Proc<OpShader>("glCompileShader");
   var status=Proc<GetStatus>("glGetShaderiv");
   var program=Proc<GenProgram>("glCreateProgram");
   var attach=Proc<AttachShader>("glAttachShader");
   var link=Proc<OpShader>("glLinkProgram");
   var ready=Proc<GetStatus>("glGetProgramiv");
   var free=Proc<OpShader>("glDeleteShader");
   useProgram=Proc<OpShader>("glUseProgram");
   int shader=create(35632),ok;
   if(shader==0)return;
   IntPtr code=Marshal.StringToHGlobalAnsi(@"#version 120
uniform sampler2D frame;
uniform vec2 px;
vec3 sampleEdge(vec2 uv){
 vec3 middle=texture2D(frame,uv).rgb;
 if(px.x<=0.0)return middle;
 vec3 east=texture2D(frame,uv+vec2(px.x,0.0)).rgb;
 vec3 west=texture2D(frame,uv-vec2(px.x,0.0)).rgb;
 vec3 north=texture2D(frame,uv+vec2(0.0,px.y)).rgb;
 vec3 south=texture2D(frame,uv-vec2(0.0,px.y)).rgb;
 vec3 coeff=vec3(.29,.58,.13);
 float dx=abs(dot(east-west,coeff)),dy=abs(dot(north-south,coeff));
 vec3 along=dx>dy?(north+south)*.5:(east+west)*.5;
 float diagonal=smoothstep(.025,.19,min(dx,dy));
 return mix(middle,along,.53*diagonal);
}
vec3 glow(vec2 uv){
 vec3 c=texture2D(frame,uv).rgb;
 return c*smoothstep(.77,.98,dot(c,vec3(.21,.72,.07)));
}
vec3 filmic(vec3 x){
 x=max(x,vec3(0.));
 return clamp((x*(2.51*x+.03))/(x*(2.43*x+.59)+.14),0.,1.);
}
void main(){
 vec2 uv=gl_TexCoord[0].xy;
 vec3 rgb=sampleEdge(uv);
 float l=dot(rgb,vec3(0.21094,0.71484,0.07422));
 float sun=smoothstep(0.27,0.92,l),shadow=1.0-smoothstep(0.03,0.57,l);
 vec3 c=(rgb-l)*(1.02-0.08*sun);
 vec3 v=vec3(0.038+0.912*mix(l,smoothstep(0.0,1.0,l),0.39))+c*vec3(1.0,0.95,1.0);
 v+=sun*vec3(0.046,0.012,-0.029)+shadow*vec3(-0.012,0.007,0.044);
 v+=smoothstep(vec3(0.03),vec3(0.22),c)*vec3(0.048,0.0,0.035);
 vec3 high=max(v-0.88,vec3(0.0));
 v=min(v,vec3(0.88))+0.118*(1.0-exp(-8.47*high));
 if(px.x>0.){
  vec2 d=px*3.5;
  v+=.019*(glow(uv+d)+glow(uv-d)+glow(uv+d*vec2(1.,-1.))+glow(uv+d*vec2(-1.,1.)));
 }
 v=mix(v,sqrt(filmic(v*v*.94)),.54);
 v*=1.0-.26*dot(uv-.5,uv-.5);
 gl_FragColor=vec4(clamp(v,0.016,0.996),1.0);
}");
   try{set(shader,1,ref code,IntPtr.Zero);}finally{Marshal.FreeHGlobal(code);}
   compile(shader);status(shader,35713,out ok);
   if(ok==0){free(shader);return;}
   int id=program();attach(id,shader);free(shader);link(id);ready(id,35714,out ok);
   if(ok!=0){
    setPixelSize=Proc<SetPixelSize>("glUniform2f");
    pixelSlot=Proc<Locate>("glGetUniformLocation")(id,"px");gradeProgram=id;
   }
  }catch(NotSupportedException){gradeProgram=0;}
 }
 void Grade(){
  if(gradeProgram==0){GradeCpu();return;}
  glBindTexture(3553,40);
  if(screenW!=vw||screenH!=vh){
   glTexParameteri(3553,10242,33071);glTexParameteri(3553,10243,33071);glTexParameteri(3553,10241,9728);glTexParameteri(3553,10240,9728);
   glTexImage2D(3553,0,6408,vw,vh,0,6408,5121,IntPtr.Zero);
   if(glGetError()!=0){gradeProgram=0;GradeCpu();return;}
   screenW=vw;screenH=vh;
  }
  glCopyTexSubImage2D(3553,0,0,0,0,0,vw,vh);
  Flat();glEnable(3553);useProgram(gradeProgram);setPixelSize(pixelSlot,detail?1f/vw:0,1f/vh);
  glBegin(7);
  glTexCoord2d(0,0);glVertex3d(-1,-1,0);glTexCoord2d(1,0);glVertex3d(1,-1,0);
  glTexCoord2d(1,1);glVertex3d(1,1,0);glTexCoord2d(0,1);glVertex3d(-1,1,0);glEnd();
  useProgram(0);glDisable(3553);
 }
}
