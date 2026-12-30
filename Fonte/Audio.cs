using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using M=System.Math;
partial class Falha {
 sealed class Mixer:IDisposable {
 [StructLayout(LayoutKind.Sequential,Pack=2)]struct Format{public ushort tag,ch;public uint hz,rate;public ushort block,bits,extra;}
 [DllImport("winmm.dll")]static extern int waveOutOpen(out IntPtr dev,uint id,ref Format f,IntPtr a,IntPtr b,uint flags);
 [DllImport("winmm.dll")]static extern int waveOutPrepareHeader(IntPtr d,IntPtr h,int size);
 [DllImport("winmm.dll")]static extern int waveOutWrite(IntPtr d,IntPtr h,int size);
 [DllImport("winmm.dll")]static extern int waveOutUnprepareHeader(IntPtr d,IntPtr h,int size);
 [DllImport("winmm.dll")]static extern int waveOutReset(IntPtr d);
 [DllImport("winmm.dll")]static extern int waveOutClose(IntPtr d);
 const int frames=512,rate=24000;
 IntPtr dev;int size=IntPtr.Size==8?48:32;
 IntPtr[] buffers=new IntPtr[4];
 class Voice{public double[] sample;public int offset,priority,id,seat;public double left,right,filter,prev;}
 Voice[] pool=new Voice[32];int liveCount;
 double[][] sounds=new double[StepLimit][];
 public int Footsteps(){int n=0;for(int i=0;i<liveCount;i++)if(pool[i].id>=FirstStep)n++;return n;}
 public int Count17(int id){int n=0;for(int j=0;j<liveCount;j++)if(pool[j].id==id)n++;return n;}
 void Remove17(int j){var t=pool[j];pool[j]=pool[--liveCount];pool[liveCount]=t;}
 public void Stop17(int id,int seat=-1){for(int j=liveCount-1;j>=0;j--)if(pool[j].id==id&&(seat<0||pool[j].seat==seat))Remove17(j);}
  short[] pcm=new short[frames*2];
 public bool Active{get{return dev!=IntPtr.Zero;}}
 public Mixer(bool silent,int device=-1){for(int i=0;i<32;i++)pool[i]=new Voice();
 var noise=new Random(42);
 for(int i=0;i<sounds.Length;i++){
 int n=(int)(rate*(i==2?.65:i==19?.38:i>=FirstStep?.22:i==12?.52:i==3?.105:i>=4&&i<=9?.21:.14));
 double[] samples=sounds[i]=new double[n];double low=0;
 for(int j=0;j<n;j++){
 double t=(double)j/n,s=(double)j/rate,r=noise.NextDouble()*2-1;
 low+=.19*(r-low);double value;
 if(i>=4&&i<=9)value=(low*1.8+r*.22+M.Sin((620+(i-4)*109)*s*(1-.37*t))*.41)*M.Exp(-6*t);
 else if(i==2)value=(low*1.6+.55*M.Sin(367*s*(1-.48*t)))*M.Exp(-4*t);
 else if(i==3||i>=14)value=.34*M.Sin((i==3?6020:i==14?3550:i==15?4620:2500)*s)*M.Exp(-3*t);
 else if(i==12)value=.55*r*(M.Exp(-32*t)+(t>.62?M.Exp(-29*(t-.62)):0));
 else value=(.6*low+.18*M.Sin((i==10?582:967)*s)+r*(i==11?.22:.055))*M.Exp(-6*t);
 if(i>=FirstStep){
 int surface=(i-FirstStep)/6,variation=(i-FirstStep)%6;
 double u=s*(.936+.024*variation),heel=M.Exp(-42*u),toe=u>.067?M.Exp(-34*(u-.067)):0;
 double body=M.Sin(u*(563+surface*43+variation*11))*heel*.33;
 double scratch=(heel+.64*toe),grit=(.35+.65*M.Pow(M.Sin(u*(145+variation*29)),6));
 switch(surface){
 case 0:value=body+(.3*r+.55*low)*scratch;break;
 case 1:value=body+.29*M.Sin(u*1510)*M.Exp(-28*u)+low*scratch;break;
 case 2:value=body+.18*r*heel+(.17*M.Sin(6730*u)+.12*M.Sin(9437*u))*M.Exp(-19*u);break;
 case 3:value=body*.77+low*scratch;break;
 case 4:value=body*.43+(.37*r+.37*low)*grit*M.Exp(-12*u);break;
 case 5:value=body*.28+(.24*r-.12*low)*grit*(scratch+M.Exp(-9*u));break;
 case 6:value=body+.35*r*heel+.16*M.Sin(12410*u)*M.Exp(-37*u);break;
 case 7:value=low*scratch+.14*M.Sin((1760+26100*u)*u)*grit*M.Exp(-12*u)+.28*r*toe;break;
 default:value=body*.55+(.48*r+low)*grit*(scratch+.48*M.Exp(-10*u));break;
 }
 value+=low*.09*M.Exp(-9*u);
 }else if(i==15||i==17||i==18||i==19||i==20||i==21||i==22){
 double u=s%(i==18?.053:.042);
 value=(r*.53+.31*M.Sin(14560*u)+.2*M.Sin(7760*u))*M.Exp(-215*u)*M.Exp(-11*s);
 if(i!=18&&i!=17)value+=.21*M.Sin(s*(i==22?1520:i==20?5200:i==19?(s<.11?5890:8850):i==21?9625:7220))*M.Exp(-8*s);
 }else if(i==23||i==24)value=(low+.28*M.Sin(571*s)+.15*r)*M.Exp(-22*s);
 else if(i==25)value=.27*low*M.Sin(M.PI*t);
 samples[j]=value*17000;
 }}
 if(silent)return;
 var fmt=new Format{tag=1,ch=2,hz=rate,rate=rate*4,block=4,bits=16};
 if(waveOutOpen(out dev,(uint)device,ref fmt,IntPtr.Zero,IntPtr.Zero,0)!=0){dev=IntPtr.Zero;return;}
 for(int i=0;i<4;i++){
 IntPtr h=buffers[i]=Marshal.AllocHGlobal(size+frames*4);
 for(int k=0;k<size;k++)Marshal.WriteByte(h,k,0);
 Marshal.WriteIntPtr(h,IntPtr.Add(h,size));Marshal.WriteInt32(h,IntPtr.Size,frames*4);
 if(waveOutPrepareHeader(dev,h,size)!=0){Dispose();return;}
 }}
 public void Play(int id,double pan,double volume,double filter=1,int seat=-1){
 if((uint)id>=(uint)sounds.Length)return;
 int priority=id==15||id==19?5:id>=14&&id<=18||id==3?4:id==25?0:id>=26?2:3;
 if(liveCount==32){int k=0;for(int j=1;j<32;j++)if(pool[j].priority<pool[k].priority)k=j;if(pool[k].priority>priority)return;Remove17(k);}
 Voice v=pool[liveCount++];v.sample=sounds[id];v.id=id;v.seat=seat;v.offset=0;v.priority=priority;v.prev=0;v.filter=filter;
 v.left=volume*M.Sqrt(.5-.47*pan);v.right=volume*M.Sqrt(.5+.47*pan);
 }
  public short[] Mix(){
 for(int i=0;i<frames;i++){
 double l=0,r=0;
 for(int j=liveCount-1;j>=0;j--){Voice v=pool[j];double k=v.prev+=v.filter*(v.sample[v.offset++]-v.prev);l+=k*v.left;r+=k*v.right;if(v.offset==v.sample.Length)Remove17(j);}
 pcm[i*2]=(short)Clamp(l,-32767,32767);pcm[i*2+1]=(short)Clamp(r,-32767,32767);
 }return pcm;}
 public void Pump(){
 if(!Active)return;
 foreach(IntPtr h in buffers)if((Marshal.ReadInt32(h,IntPtr.Size==8?24:16)&16)==0){
 Marshal.Copy(Mix(),0,IntPtr.Add(h,size),frames*2);waveOutWrite(dev,h,size);}
 }
 public void Dispose(){if(!Active)return;waveOutReset(dev);foreach(IntPtr h in buffers)if(h!=IntPtr.Zero){waveOutUnprepareHeader(dev,h,size);Marshal.FreeHGlobal(h);}waveOutClose(dev);dev=IntPtr.Zero;}
 }
 Mixer mixer;double volume=.8;
 void Sound(int id,Pt origin=null,double strength=1){
 Unit player=origin as Unit;int seat=player==null?0:Slot(player);
 double z=origin==null?0:Base(origin)+(player==null?0:player.z);
 EventLan(35,seat,origin==null?-1:origin.x,origin==null?-1:origin.y,z,id,strength);
 Local17(id,origin,z,strength,seat);
 }
  Unit allFirst(){foreach(var p in all)if(p.hp>0&&p.side==team)return p;return me;}
}
