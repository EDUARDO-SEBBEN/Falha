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
 class Voice{public double[] sample;public int offset;public double left,right;}
 List<Voice> voices=new List<Voice>();
 double[][] sounds=new double[17][];
 short[] pcm=new short[frames*2];
 public bool Active{get{return dev!=IntPtr.Zero;}}
 public Mixer(bool silent){
 var noise=new Random(42);
 for(int i=0;i<sounds.Length;i++){
 int n=(int)(rate*(i==2?.65:i==12?.52:i==3?.105:i>=4&&i<=9?.21:.14));
 double[] samples=sounds[i]=new double[n];double low=0;
 for(int j=0;j<n;j++){
 double t=(double)j/n,s=(double)j/rate,r=noise.NextDouble()*2-1;
 low+=.19*(r-low);double value;
 if(i>=4&&i<=9)value=(low*1.8+r*.22+M.Sin((620+(i-4)*109)*s*(1-.37*t))*.41)*M.Exp(-6*t);
 else if(i==2)value=(low*1.6+.55*M.Sin(367*s*(1-.48*t)))*M.Exp(-4*t);
 else if(i==3||i>=14)value=.34*M.Sin((i==3?6020:i==14?3550:i==15?4620:2500)*s)*M.Exp(-3*t);
 else if(i==12)value=.55*r*(M.Exp(-32*t)+(t>.62?M.Exp(-29*(t-.62)):0));
 else value=(.6*low+.18*M.Sin((i==10?582:967)*s)+r*(i==11?.22:.055))*M.Exp(-6*t);
 samples[j]=value*17000;
 }}
 if(silent)return;
 var fmt=new Format{tag=1,ch=2,hz=rate,rate=rate*4,block=4,bits=16};
 if(waveOutOpen(out dev,uint.MaxValue,ref fmt,IntPtr.Zero,IntPtr.Zero,0)!=0){dev=IntPtr.Zero;return;}
 for(int i=0;i<4;i++){
 IntPtr h=buffers[i]=Marshal.AllocHGlobal(size+frames*4);
 for(int k=0;k<size;k++)Marshal.WriteByte(h,k,0);
 Marshal.WriteIntPtr(h,IntPtr.Add(h,size));Marshal.WriteInt32(h,IntPtr.Size,frames*4);
 if(waveOutPrepareHeader(dev,h,size)!=0){Dispose();return;}
 }}
 public void Play(int id,double pan,double volume){
 if(voices.Count>=32)return;
 voices.Add(new Voice{sample=sounds[id],left=volume*M.Sqrt(.5-.47*pan),right=volume*M.Sqrt(.5+.47*pan)});
 }
 public short[] Mix(){
 for(int i=0;i<frames;i++){
 double l=0,r=0;
 for(int j=voices.Count-1;j>=0;j--){Voice v=voices[j];double k=v.sample[v.offset++];l+=k*v.left;r+=k*v.right;if(v.offset==v.sample.Length)voices.RemoveAt(j);}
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
 void Sound(int id,Pt origin=null){if(Lan&&host)EventLan(id,0,origin==null?-1:origin.x,origin==null?-1:origin.y);
 if(test||mixer==null||!mixer.Active||me==null)return;
 Unit listener=me.hp>0?me:Lan?(Ally(watching)?watching:me):allFirst();
 double d=origin==null?0:listener.D(origin),pan=d<.01?0:M.Sin(listener.Angle(origin)-listener.a);
 double gain=volume/(1+.17*d+.012*d*d);
 if(d>.01&&!Clear(listener,origin,false))gain*=.45;
 mixer.Play(id,pan,gain);
 }
 Unit allFirst(){foreach(var p in all)if(p.hp>0&&p.side==team)return p;return me;}
}
