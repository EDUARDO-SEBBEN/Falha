using System;
using System.Collections.Generic;
using System.IO;
using M=System.Math;
partial class Falha{
 struct Vec{
 public double x,y,z;
 public Vec(double a,double b,double c){x=a;y=b;z=c;}
 public static Vec operator+(Vec a,Vec b){return new Vec(a.x+b.x,a.y+b.y,a.z+b.z);}
 public static Vec operator-(Vec a,Vec b){return new Vec(a.x-b.x,a.y-b.y,a.z-b.z);}
 public static Vec operator*(Vec a,double k){return new Vec(a.x*k,a.y*k,a.z*k);}
 public double Dot(Vec b){return x*b.x+y*b.y+z*b.z;}
 public Vec Cross(Vec b){return new Vec(y*b.z-z*b.y,z*b.x-x*b.z,x*b.y-y*b.x);}
 public double Length{get{return M.Sqrt(Dot(this));}}
 public Vec Unit{get{return this*(1/M.Max(1e-8,Length));}}
 }
 static string Data(string f){return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"dados",f);}
 class Tri{public Vec a,b,c,n,na,nb,nc;public int col;}
 Dictionary<string,List<Tri>> meshes=new Dictionary<string,List<Tri>>();
 Dictionary<string,int> lists=new Dictionary<string,int>();
 static Vec ReadVec(BinaryReader r){return new Vec(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());}
 byte[] envmap,metalmap,roughmap;
 static readonly string[] finishes={"glock17","desert","ak47","m4a1","mp5","p90","rifle","faca","m18","m67"};
 int Band(int col){
 switch(col){
 case 0x8a4b30:case 0xa55b30:case 0x948166:case 0x715637:case 0xe8ece7:case 0xfa6427:case 0xff7736:case 0xc7d8d2:case 0xa9a372:case 0x655e50:return 2;
 case 0x172331:case 0x10161c:case 0x080e18:case 0x242b33:case 0x26313b:case 0x252f37:return 3;
 case 0x70808d:case 0xa9afb1:case 0xdae1e2:case 0xd5edd2:case 0xb69961:case 0x8ba0ae:case 0x38778c:case 0x35879a:return 1;
 default:return 0;}}
 void FinishVertex(Vec p,int band){glTexCoord2d(.393+.686*p.x+.58*p.y,(band+.5+p.z*1.9+p.y*.92)/4);glVertex3d(p.x,p.y,p.z);}
 void FinishMesh(List<Tri> tris,int index){
 glEnable(3553);glBindTexture(3553,50+index);glBegin(4);
 foreach(Tri t in tris){int b=Band(t.col);CoatedVertex(t.a,t.na,b);CoatedVertex(t.b,t.nb,b);CoatedVertex(t.c,t.nc,b);}
 glEnd();glDisable(3553);}
 void Models(){ReadLods();
 for(int i=0;i<finishes.Length;i++)Tex(50+i,"acab_"+finishes[i]);
 envmap=File.ReadAllBytes(Data("ambiente.rgb"));metalmap=File.ReadAllBytes(Data("metalness.bin"));roughmap=File.ReadAllBytes(Data("roughness.bin"));
 int list=200;
 foreach(string name in new[]{"fachada","janela","trava","duto","glock17","desert","ak47","m4a1","mp5","p90","m18","m67","c4","posto","porta","bracos","inimigo","rifle","faca","caixa1","caixa2","caixa3","barril","palmeira"}){
 using(var r=new BinaryReader(File.OpenRead(Data(name+".bin")))){
 int groups=r.ReadInt32();
 for(int j=0;j<groups;j++){
 string key=name+"/"+r.ReadString();int count=r.ReadInt32();var tris=meshes[key]=new List<Tri>();
 for(int i=0;i<count;i++){
 var t=new Tri{col=r.ReadInt32(),a=ReadVec(r),b=ReadVec(r),c=ReadVec(r)};
 t.n=(t.b-t.a).Cross(t.c-t.a).Unit;tris.Add(t);}
 
 SmoothMesh(tris,name=="bracos"||name=="inimigo"||name=="palmeira");lists[key]=list;glNewList(list++,4864);int idx=Array.IndexOf(finishes,name);if(idx>=0)FinishMesh(tris,idx);else StaticTriangles(tris,false);glEndList();
 if(name=="bracos"&&(key.Contains("Ombro")||key.Contains("Cotovelo"))){
  for(int side=0;side<2;side++){
   lists[side+key]=list;glNewList(list++,4864);StaticTriangles(tris,false,side);glEndList();
  }
 }
 if(name=="inimigo"){lists["def"+key]=list;glNewList(list++,4864);StaticTriangles(tris,true);glEndList();}
 }}}
 }
 void Vtx(Vec a){glTexCoord2d((a.x+.78*a.y)*2.3,(a.z+.6*a.y)*2.3);glVertex3d(a.x,a.y,a.z);}
 int armTeam;
 void StaticTriangles(List<Tri> tris,bool def,int side=-1){
 glBegin(4);
 foreach(var t in tris){int col=t.col;
 if(side>=0&&(col==0x465c62||col==0x394d56))col=side==0?(col==0x465c62?0x9b3442:0x782734):(col==0x465c62?0x2d858e:0x236b79);
 if(def&&(col==0x862b36||col==0xa33b41))col=0x288d95;
 SolidVertex(t.a,t.na,col);SolidVertex(t.b,t.nb,col);SolidVertex(t.c,t.nc,col);}
 glEnd();}
 void Mesh(string key){glCallList(lists[key]);}
 void Material(string key,double rotation,double brightness){glEnable(3553);glBindTexture(3553,key.StartsWith("rifle")?56:57);
 glBegin(4);
 foreach(var t in meshes[key]){
 bool wood=t.col==0x8a4b30,paint=t.col==0xe8ece7||t.col==0xfa6427;
 int u=wood?96:paint?160:t.col==0x35879a||t.col==0x38778c?224:32;
 Vec n=(t.na+t.nb+t.nc).Unit;bool bevel=M.Max(M.Abs(n.x),M.Max(M.Abs(n.y),M.Abs(n.z)))<.955;
 int v=paint&&bevel?6:120+(int)(t.a.x*55);
 int k=v*256+u;
 double metal=metalmap[k]/255.0,rough=roughmap[k]/255.0;
 double refl=2*n.x*n.z;
 int px=((int)((rotation+M.Atan2(2*n.x*n.y,2*n.x*n.x-1))*128/PI)+128)&255;
 int py=(int)Clamp(126+refl*124,0,255),idx=3*(py*256+px);
 double gain=(.69+.21*n.z-.15*n.y)*brightness,fac=(.12+metal*.77)*(1-rough);
 int b=Band(t.col);if(b>=2)fac*=.15;
 glColor4d(gain+envmap[idx]*fac/370,gain+envmap[idx+1]*fac/370,gain+envmap[idx+2]*fac/370,1);
 FinishVertex(t.a,b);FinishVertex(t.b,b);FinishVertex(t.c,b);}
 glEnd();glDisable(3553);}
 void Translate(Vec v){glTranslated(v.x,v.y,v.z);}
 void Align(Vec a,Vec b){
 Vec axis=a.Cross(b);if(axis.Length<1e-7){if(a.Dot(b)<0)glRotated(180,0,0,1);return;}
 glRotated(M.Acos(Clamp(a.Unit.Dot(b.Unit),-1,1))*180/PI,axis.x,axis.y,axis.z);
 }
 void Link(string id,Vec a,Vec b,Vec p,Vec q){
 glPushMatrix();Translate(p);Align(b-a,q-p);Align(new Vec(1,0,0),b-a);glScaled((q-p).Length/(b-a).Length,1,1);Align(b-a,new Vec(1,0,0));Translate(a*(-1));Mesh(id);glPopMatrix();}
 string[] fingers={"Indicador","Medio","Anelar","Minimo","Polegar"};
 void Grip(int side,Vec shoulder,Vec wrist,bool knife,bool bot){
 string suffix=side<0?".R":".L";double y=side*.212;
 Vec a=new Vec(0,y,0),b=new Vec(.311,y,-.045),c=new Vec(.584,y,0);
 Vec mid=Elbow(side,shoulder,wrist);
 Link(armTeam+"bracos/Ombro"+suffix,a,b,shoulder,mid);Link(armTeam+"bracos/Cotovelo"+suffix,b,c,mid,wrist);
 glPushMatrix();Translate(wrist);glRotated(side<0?-76:16,1,0,0);glRotated(side<0?-11:-7,0,1,0);Translate(c*(-1));
 Mesh("bracos/Punho"+suffix);
 for(int i=0;i<5;i++){
 string f=fingers[i];double x=i==4?.613:.667;glPushMatrix();glTranslated(x,y,0);glRotated(i==4?-8:i==0&&side<0?20:59,0,1,0);glTranslated(-x,-y,0);
 Mesh("bracos/"+f+suffix);Mesh("bracos/"+f+"2"+suffix);glPopMatrix();}
 glPopMatrix();
 }
 void Held(Unit p,bool bot){
 if(p.gun<6){Firearm(p,bot);return;}
 bool knife=p.gun==7;
 double r=M.Sin(PI*p.reload/reload[p.gun]),t=CycleTime-p.bolt,l=LightAt(p);
 if(knife)t=CycleTime;
 double phase=.088*(Smooth(t,.39,.53)-Smooth(t,.61,.76)),reach=Smooth(t,.125,.30)-Smooth(t,.84,1.04),turn=Smooth(t,.29,.39)-Smooth(t,.76,.84);
 glPushMatrix();
 if(knife){glRotated(17,1,0,0);if(bot)Mesh("faca/Base");else Material("faca/Base",p.a,l);}
 else{
 if(bot)Mesh("rifle/Base");else Material("rifle/Base",p.a,l);
 if(bot)Mesh("rifle/Ferrolho");else ActionParts(p,t,phase);
 glPushMatrix();glTranslated(-.025*r,0,-.218*r);if(bot)Mesh("rifle/Pente");else Material("rifle/Pente",p.a,l);glPopMatrix();}
 glPopMatrix();
 if(detail){glEnable(3553);glBindTexture(3553,cloth);}
 ArmsAt(p,bot);
 glDisable(3553);if(!knife)Plume(p,.855,.019);
 }
 void FirstPerson(Unit p){
 glClear(256);glLoadIdentity();
 double zoom=p.zoom,walk=M.Sin(p.bob)*.011*M.Min(1,p.speed)*(1-zoom),reloadMove=M.Sin(PI*p.reload/reload[p.gun]);
 double swing=p.gun==7?M.Sin(PI*Clamp(p.cool/.52,0,1)):0;
 if(p.gun==7)glTranslated(.119+walk-.167*swing,-.098-p.swap*.21-M.Abs(walk),-.39-.128*swing);
 else glTranslated(.194*(1-zoom)+walk-.089*reloadMove,-.202+.087*zoom-p.swap*.35+.107*reloadMove-M.Abs(walk),-.546+.036*zoom-.141*reloadMove);
 glRotated(90,0,0,1);glRotated(90,0,1,0);
 glRotated(12*(1-zoom)+swing*48-32*M.Sin(PI*p.inspect/1.55),0,0,1);
 if(p.gun==6){
 double bt=CycleTime-p.bolt,turn=Smooth(bt,.09,.31)-Smooth(bt,.84,1.09);
 glTranslated(.097*turn,.065*turn,.049*turn);
 glRotated(-33*turn,1,0,0);
 double breath=M.Sin(elapsed*1.92)*(1-zoom);glTranslated(-p.back,0,.003*breath);glRotated(-p.lift-.22*breath,0,1,0);}
 glRotated(p.gun==7?-15:-5*(1-zoom)-p.kick*60,0,1,0);glRotated(40*reloadMove,1,0,0);
 Held(p,false);
 }
 void Agent(Unit p){armTeam=p.side;
 Tint(p);double scale=.46;glPushMatrix();glTranslated(p.x,p.y,p.z+Base(p));glRotated(p.a*180/PI,0,0,1);glScaled(scale,-scale,scale*(1-.32*p.duck));
 string id=(p.side==1?"def":"")+"inimigo/";
 if(detail){glEnable(3553);glBindTexture(3553,cloth);}
 Mesh(id+"Quadril");Mesh(id+"Coluna");Mesh(id+"Cabeca");
 for(int sign=-1;sign<=1;sign+=2){
 string suffix=sign<0?".R":".L";
 double y=.104*sign;Vec a=new Vec(0,y,.935),b=new Vec(.034,y,.518),c=new Vec(0,y,.106),knee,q;LegPose(p,sign,out knee,out q);double footX=q.x,up=q.z-.106;
 Link(id+"Coxa"+suffix,a,b,a,knee);Link(id+"Joelho"+suffix,b,c,knee,q);
 glPushMatrix();Translate(q-c);Mesh(id+"Tornozelo"+suffix);glPopMatrix();
 if(p.z<.01&&up<.04){glDisable(3553);Contact(footX+.045,y,.008,.178);if(detail)glEnable(3553);}
 }
 glDisable(3553);glTranslated(.37,-.057,1.414);glRotated(-p.pitch*180/PI,0,1,0);if(p.throwTime>0)ThrowPose(p,false);else Held(p,true);glPopMatrix();
 }
}

