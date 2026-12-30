using System;
using System.Runtime.InteropServices;
partial class Falha {
 delegate void SetInt(int loc,int value);
 delegate void Active(int unit);
 Active active16;
 int viewport16;
 int material16,occlusion16,aoSize,depthW,depthH;
 SetPixelSize aoPixels;
 int Fragment16(string source){
  var create=Proc<GenShader>("glCreateShader");var set=Proc<SetSource>("glShaderSource");
  var check=Proc<GetStatus>("glGetShaderiv");int shader=create(35632),ok;
  if(shader==0)return 0;
  IntPtr code=Marshal.StringToHGlobalAnsi(source);
  try{set(shader,1,ref code,IntPtr.Zero);}finally{Marshal.FreeHGlobal(code);}
  Proc<OpShader>("glCompileShader")(shader);check(shader,35713,out ok);
  if(ok==0){Proc<OpShader>("glDeleteShader")(shader);return 0;}
  int id=Proc<GenProgram>("glCreateProgram")();Proc<AttachShader>("glAttachShader")(id,shader);
  Proc<OpShader>("glDeleteShader")(shader);Proc<OpShader>("glLinkProgram")(id);
  Proc<GetStatus>("glGetProgramiv")(id,35714,out ok);return ok==0?0:id;
 }
 void Setup16(){
  if(gradeProgram==0)return;
  try{
   active16=Proc<Active>("glActiveTexture");
   var loc=Proc<Locate>("glGetUniformLocation");var bind=Proc<SetInt>("glUniform1i");
   material16=Fragment16(@"#version 120
uniform vec2 viewport;
uniform sampler2D baseMap;
uniform sampler2D packedMap;
void main(){
 vec2 uv=gl_TexCoord[0].xy;
 vec3 tex=texture2D(baseMap,uv).rgb;
 vec3 nr=texture2D(packedMap,uv).rgb;
 vec2 xy=nr.xy*2.-1.;
 vec3 n=normalize(vec3(xy,sqrt(max(.001,1.-dot(xy,xy)))));
 vec3 light=normalize(vec3(-.49,.76,.55));
 float diffuse=clamp(dot(n,light)-light.z,-.44,.42);
 vec2 gaze=(gl_FragCoord.xy*viewport-.5)*.5;
 float spec=pow(max(dot(n,normalize(vec3(light.xy*.4-gaze,1.))),0.),mix(55.,6.,nr.z));
 vec3 surface=tex*(1.+.49*diffuse)+vec3(.135,.126,.105)*spec*(1.-nr.z);
 float fog=clamp((34.-1./gl_FragCoord.w)/30.8,0.,1.);
 gl_FragColor=vec4(mix(gl_Fog.color.rgb,surface*gl_Color.rgb,fog),1.);
}");
   if(material16!=0){useProgram(material16);bind(loc(material16,"packedMap"),1);viewport16=loc(material16,"viewport");useProgram(0);}
   occlusion16=Fragment16(@"#version 120
uniform sampler2D depthMap;
uniform vec2 px;
float distanceAt(vec2 uv){return .04/(1.-texture2D(depthMap,uv).r*(1.-.04/65.));}
float pairAO(vec2 uv,vec2 delta,float z){
 float a=z-distanceAt(uv+delta),b=z-distanceAt(uv-delta);
 float curvature=max(a+b,0.);
 return smoothstep(.003,.065,curvature)*(1.-smoothstep(.095,.29,max(abs(a),abs(b))));
}
void main(){
 vec2 uv=gl_TexCoord[0].xy;float z=distanceAt(uv);
 vec2 span=px*clamp(.043/max(.001,z*px.y),1.5,21.);
 float ao=pairAO(uv,vec2(span.x,0.),z)+pairAO(uv,vec2(0.,span.y),z)
         +pairAO(uv,span*.42,z)+pairAO(uv,span*vec2(-.42,.42),z);
 gl_FragColor=vec4(.024,.033,.048,.071*ao*(1.-smoothstep(6.,14.,z)));
}");
   aoPixels=Proc<SetPixelSize>("glUniform2f");
   if(occlusion16!=0)aoSize=loc(occlusion16,"px");
  }catch(NotSupportedException){material16=occlusion16=0;}
 }
 void WallMaps(int index){
  if(material16==0||!detail)return;
  active16(33985);glBindTexture(3553,64+index);active16(33984);
  useProgram(material16);aoPixels(viewport16,1f/vw,1f/vh);
 }
 void ContactPass(){
  if(occlusion16==0||!gradeOn)return; if(!detail){if(fogShader==0)return;bool smoke=false;foreach(var fx in effects)if(fx.kind==2)smoke=true;if(!smoke)return;}
  glBindTexture(3553,68);
  if(depthW!=vw||depthH!=vh){
   glTexParameteri(3553,10242,33071);glTexParameteri(3553,10243,33071);
   glTexParameteri(3553,10241,9728);glTexParameteri(3553,10240,9728);
   glTexImage2D(3553,0,33190,vw,vh,0,6402,5125,IntPtr.Zero);
   depthW=vw;depthH=vh;
  }
  glCopyTexSubImage2D(3553,0,0,0,0,0,vw,vh);
  if(glGetError()!=0){occlusion16=0;return;}if(!detail)return;
  glMatrixMode(5889);glPushMatrix();glMatrixMode(5888);glPushMatrix();Flat();
  glDisable(2929);glEnable(3042);glEnable(3553);useProgram(occlusion16);aoPixels(aoSize,1f/vw,1f/vh);
  glBegin(7);glTexCoord2d(0,0);glVertex3d(-1,-1,0);glTexCoord2d(1,0);glVertex3d(1,-1,0);
  glTexCoord2d(1,1);glVertex3d(1,1,0);glTexCoord2d(0,1);glVertex3d(-1,1,0);glEnd();
  useProgram(0);glDisable(3553);glDisable(3042);glEnable(2929);
  glPopMatrix();glMatrixMode(5889);glPopMatrix();glMatrixMode(5888);
 }
}
