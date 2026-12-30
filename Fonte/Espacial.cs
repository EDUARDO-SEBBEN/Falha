using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using M=System.Math;
partial class Falha{
 const int FirstStep=26,StepLimit=FirstStep+9*6,GrenadeSound=StepLimit,C4Blast=StepLimit+1;
 int[] mix17={100,100,100,100,100,100,100};
 bool space17=true;int device17=-1;
 [DllImport("winmm.dll")]static extern int waveOutGetNumDevs();
 [DllImport("winmm.dll",CharSet=CharSet.Unicode)]static extern int waveOutGetDevCapsW(UIntPtr id,IntPtr buf,int size);
 string Output17(){
 if(device17<0)return "Padrão do Windows";
 IntPtr buf=Marshal.AllocHGlobal(84);
 try{if(waveOutGetDevCapsW((UIntPtr)(uint)device17,buf,84)==0)return Marshal.PtrToStringUni(IntPtr.Add(buf,8),32).TrimEnd('\0');}finally{Marshal.FreeHGlobal(buf);}
 return "Saída "+(device17+1);
 }
 void StartSound17(){
 if(test)return;
 if(mixer!=null)mixer.Dispose();mixer=null;
 try{mixer=new Mixer(false,device17);if(!mixer.Active&&device17!=-1){device17=-1;mixer=new Mixer(false);}}catch{warning="Saída de áudio indisponível";}
 }
 void UiTone(int id){Local17(id,null,0,.72,0);}
 void StopUse17(Unit p){
 if(p.use>0&&p.side==1)Sound(1,p);
 p.use=0;
 }
 void Local17(int id,Pt source,double z,double gain,int seat){
 if(mixer==null)return;
 if(id==1||id==19){mixer.Stop17(17,id==1?seat:-1);mixer.Stop17(18,id==1?seat:-1);if(id==1)return;mixer.Stop17(3);}
 int channel=id>=4&&id<=9?0:(id>=FirstStep&&id<StepLimit)||id==23||id==24?1:id==2||id==GrenadeSound?4:id==C4Blast||id==3||id>=14&&id<=19?3:id>=20&&id<=22?5:id==25?6:2;
 gain*=volume*mix17[channel]*.01;if(gain<=0)return;
 double pan=0,filter=1;
 if(source!=null&&me!=null){
 Unit ear=me.hp>0?me:Lan?(Ally(watching)?watching:me):allFirst();
 double d=ear.D(source);if(d>19&&channel==1)return;
 double dy=z-Base(ear)-ear.z,angle=ear.Angle(source)-ear.a;
 gain/=1+.17*d+.012*(d*d+dy*dy);
 if(d>.01&&space17){
 pan=M.Sin(angle);double rear=M.Max(0,-M.Cos(angle));
 filter=Clamp(.86-.51*rear+.36*dy,.17,1);gain*=1-.24*rear;
 if(!Clear(ear,source,false)){gain*=.44;filter*=.28;}
 }}
 if(gain>.001)mixer.Play(id==C4Blast?2:id==GrenadeSound?13:id,pan,gain,filter,seat);
 }
 static readonly Pt[] wet17={new Pt(4.81,13.51),new Pt(26.82,17.28),new Pt(12.3,22.35),new Pt(20.62,9.52)};
 readonly System.Collections.Generic.List<Pt> grass17=new System.Collections.Generic.List<Pt>();
 int Ground17(Pt p){
 if(training)return 0;
 if(Base(p)>0)return 2;
 foreach(var q in wet17)if(q.D(p)<.38)return 7;
 foreach(var q in grass17)if(q.D(p)<.24)return 5;
 double x=M.Min(p.x,33-p.x),y=p.y;
 if(x<9&&M.Abs(y-22)<1)return 6;
 if(x<9&&M.Abs(y-6)<1)return 0;
 if(M.Abs(x-5.5)<.5&&M.Abs(y-15.5)<.55)return 1;
 if(x<4)return 4;
 if(y<4||y>29)return 8;
 return 3;
 }
 readonly Random steps17=new Random(89);
 void Steps17(Unit p,double dt){
 if(p.z>0){p.peak17=M.Max(p.z,p.peak17);return;}
 if(p.peak17>0){Sound(24,p,Clamp(.28+2*p.peak17,.3,1.65));p.peak17=0;p.stride17=.26;}
 if(p==me||Lan){
  if(Pressed(p,Keys.Q))p.silentStride=true;
  else if(p.speed<.15||Pressed(p,Keys.W)||Pressed(p,Keys.S)||Pressed(p,Keys.A)||Pressed(p,Keys.D))p.silentStride=false;
  if(p.silentStride){p.stride17=0;return;}
 }
 if(p.speed<.15){p.stride17=0;return;}
 p.stride17-=p.speed*dt;if(p.stride17>0)return;
 
 double gain=p.duck>.45?.14:p.sprint?1.28:.82;
 p.stride17+=p.duck>.45?.42:p.sprint?.68:.62;
 p.foot17^=1;int variant=steps17.Next(3)*2+p.foot17;p.variant17=variant;
 Sound(FirstStep+Ground17(p)*6+variant,p,gain*(.93+.12*steps17.NextDouble()));
 if(p.duck<.45)Noise(p,-1,p.sprint?9:5);
 }
 void Audio17(){
 Txt("Áudio",70,111,36);Btn(899,117,145,43,"Geral",()=>page=1);Btn(1056,117,150,43,"Vídeo",()=>page=5,2);
 Txt("MIXAGEM    /    VOLUME",70,185,14,mint);Txt("ESPAÇO E SAÍDA",656,185,14,mint);
 Option(70,213,"Volume geral",M.Round(volume*100)+"%",d=>volume=Clamp(volume+.1*d,0,1));
 string[] channels={"Disparos","Passos","Equipamentos","C4","Granadas","Interface","Ambiente"};
 for(int i=0;i<7;i++){int j=i;Option(i<6?70:656,i<6?274+i*61:213,channels[i],mix17[i]+"%",d=>{mix17[j]=(int)Clamp(mix17[j]+d*10,0,100);Save17();UiTone(new[]{4,26,12,15,2,21,25}[j]);});}
 Option(656,274,"Áudio espacial",space17?"Ligado":"Desligado",d=>{space17=!space17;Save17();});
 int n=waveOutGetNumDevs()+1;
 Option(656,335,"Dispositivo",device17<0?"Windows":"Saída "+(device17+1),d=>{device17=(device17+1+d+n)%n-1;StartSound17();Save17();UiTone(21);});
 Txt(Output17(),668,401,16,dim);
 Rect(656,458,550,174,panel);Txt("TESTE DE POSIÇÃO",675,478,14,mint);
 for(int k=0;k<3;k++){int j=k;Btn(674+174*k,515,162,46,new[]{"Esquerda","Centro","Direita"}[k],()=>{if(mixer!=null)mixer.Play(38,space17?j-1:0,volume*mix17[1]/100);});}
 Txt("Use fones estéreo para identificar passos e obstáculos.",673,583,16,dim);
 }
}
