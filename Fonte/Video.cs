using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
partial class Falha{
 [StructLayout(LayoutKind.Explicit,Size=220)]struct Mode17{
 [FieldOffset(68)]public ushort size;
 [FieldOffset(72)]public int fields;
 [FieldOffset(168)]public int bits;
 [FieldOffset(172)]public int w;
 [FieldOffset(176)]public int h;
 [FieldOffset(184)]public int hz;
 }
 [DllImport("user32",CharSet=CharSet.Unicode)]static extern bool EnumDisplaySettingsW(string name,int i,ref Mode17 m);
 [DllImport("user32",CharSet=CharSet.Unicode)]static extern int ChangeDisplaySettingsExW(string name,ref Mode17 m,IntPtr win,int flags,IntPtr arg);
 [DllImport("user32",CharSet=CharSet.Unicode)]static extern int ChangeDisplaySettingsExW(string name,IntPtr mode,IntPtr win,int flags,IntPtr arg);
 delegate int Interval17(int v);
 Interval17 swap17;
 class Screen17{
 public int mode=1,monitor,w,h,hz;
 public Screen17 Copy(){return (Screen17)MemberwiseClone();}
 }
 Screen17 active17=new Screen17(),draft17,backup17;
 bool sync17,confirm17,changing17;
 int scale17=100,upW,upH;
 double until17;
 string exclusive17,displayMsg17="";
 List<Mode17> modes17=new List<Mode17>();
 static Screen Target17(Screen17 v){var a=Screen.AllScreens;return v.monitor>=0&&v.monitor<a.Length?a[v.monitor]:Screen.PrimaryScreen;}
 void ReadModes17(Screen17 v,bool reset){
 var screen=Target17(v);modes17.Clear();
 Mode17 m=new Mode17{size=220};EnumDisplaySettingsW(screen.DeviceName,-1,ref m);
 if(reset||v.mode==1){v.w=screen.Bounds.Width;v.h=screen.Bounds.Height;v.hz=m.hz;}
 for(int n=0;EnumDisplaySettingsW(screen.DeviceName,n,ref m);n++)
 if(m.bits==32&&m.w>=820&&m.h>=510&&m.hz>1&&!modes17.Any(a=>a.w==m.w&&a.h==m.h&&a.hz==m.hz))modes17.Add(m);
 modes17=modes17.OrderBy(a=>a.w).ThenBy(a=>a.h).ThenBy(a=>a.hz).ToList();
 }
 void Save17(){
 var a=active17;Store("imersao.txt",new[]{string.Join("|",new[]{a.mode,a.monitor,a.w,a.h,a.hz,scale17,sync17?1:0,space17?1:0,device17}.Concat(mix17))});
 }
 void Load17(){
 try{swap17=Proc<Interval17>("wglSwapIntervalEXT");}catch(NotSupportedException){}
 active17.monitor=Array.FindIndex(Screen.AllScreens,s=>s.Primary);ReadModes17(active17,true);
 try{if(File.Exists(LocalFile("imersao.txt"))){
 var v=File.ReadAllText(LocalFile("imersao.txt")).Trim().Split('|').Select(int.Parse).ToArray();
 if(v.Length==16&&v[0]>=0&&v[0]<=2&&v[1]>=0&&v[1]<Screen.AllScreens.Length&&v[2]>=820&&v[2]<=16384&&v[3]>=510&&v[3]<=16384){
 active17=new Screen17{mode=v[0],monitor=v[1],w=v[2],h=v[3],hz=v[4]};scale17=(int)Clamp(v[5],50,100);sync17=v[6]==1;space17=v[7]==1;
 device17=(int)Clamp(v[8],-1,waveOutGetNumDevs()-1);for(int i=0;i<7;i++)mix17[i]=(int)Clamp(v[i+9],0,100);
 }}}catch{warning="Preferências de vídeo restauradas";}
 if(!test){if(!Apply17(active17)){active17.mode=1;Apply17(active17);}Sync17();}
 draft17=active17.Copy();ReadModes17(draft17,false);
 }
 void Sync17(){if(swap17==null||swap17(sync17?1:0)==0)sync17=false;}
 void Restore17(){if(exclusive17!=null){ChangeDisplaySettingsExW(exclusive17,IntPtr.Zero,IntPtr.Zero,0,IntPtr.Zero);exclusive17=null;}}
 bool Apply17(Screen17 v){
 changing17=true;try{
 Restore17();ReadModes17(v,false);var screen=Target17(v);var bounds=screen.Bounds;
 if(v.mode==2){
 var m=modes17.FirstOrDefault(a=>a.w==v.w&&a.h==v.h&&a.hz==v.hz);m.fields=0x5c0000;
 if(test||m.w==0||ChangeDisplaySettingsExW(screen.DeviceName,ref m,IntPtr.Zero,2,IntPtr.Zero)!=0||ChangeDisplaySettingsExW(screen.DeviceName,ref m,IntPtr.Zero,4,IntPtr.Zero)!=0)return false;
 exclusive17=screen.DeviceName;bounds.Size=new Size(v.w,v.h);
 }
 full=v.mode!=0;WindowState=FormWindowState.Normal;FormBorderStyle=full?FormBorderStyle.None:FormBorderStyle.Sizable;
 if(full)Bounds=bounds;
 else{var area=screen.WorkingArea;ClientSize=new Size(v.w,v.h);Size=new Size(Math.Min(Width,area.Width),Math.Min(Height,area.Height));Location=new Point(area.Left+(area.Width-Width)/2,area.Top+(area.Height-Height)/2);v.w=ClientSize.Width;v.h=ClientSize.Height;}
 View();if(locked)CaptureMouse();return true;
 }finally{changing17=false;}
 }
 void Try17(){
 backup17=active17.Copy();var next=draft17.Copy();displayMsg17="";
 if(!Apply17(next)){displayMsg17="Modo indisponível neste monitor";Apply17(active17);return;}
 active17=next;confirm17=true;until17=Now17+15;Release();actions.Clear();
 }
 void Accept17(){confirm17=false;draft17=active17.Copy();Save17();actions.Clear();CaptureMouse();}
 void Undo17(){confirm17=false;active17=backup17;if(!Apply17(active17)){active17.mode=1;Apply17(active17);}draft17=active17.Copy();actions.Clear();CaptureMouse();}
 void CheckDisplay17(){if(confirm17&&Now17>=until17)Undo17();}
 void Toggle17(){draft17=active17.Copy();draft17.mode=full?0:1;if(full){draft17.w=1152;draft17.h=648;}Try17();}
 void CycleWindow17(){draft17=active17.Copy();draft17.w=ClientSize.Width==960?1152:ClientSize.Width==1152?1280:ClientSize.Width==1280?1600:960;draft17.h=draft17.w*9/16;Try17();}
 void ConfirmPanel17(){
 actions.Clear();Rect(0,0,W,H,0,165);Rect(350,250,580,211,panel);
 Txt("Manter esta exibição?",640,274,28,white,true);
 Txt("Reversão em "+Math.Ceiling(until17-Now17)+" segundos",640,323,17,mint,true);
 Btn(378,379,252,54,"Manter  [ENTER]",Accept17,2);Btn(650,379,252,54,"Reverter  [ESC]",Undo17);
 }
 void Video17(){
 var v=draft17;Txt("Vídeo",70,111,36);Btn(899,117,145,43,"Geral",()=>page=1);Btn(1056,117,150,43,"Áudio",()=>page=6,2);
 Txt("EXIBIÇÃO",70,185,14,mint);Txt("RENDERIZAÇÃO",656,185,14,mint);
 Option(70,213,"Modo",new[]{"Janela","Sem bordas","Exclusiva"}[v.mode],d=>{v.mode=(v.mode+3+d)%3;ReadModes17(v,true);if(v.mode==0){v.w=1152;v.h=648;}});
 Option(70,274,"Monitor","Tela "+(v.monitor+1),d=>{int n=Screen.AllScreens.Length;v.monitor=(v.monitor+n+d)%n;ReadModes17(v,true);});
 Option(70,335,"Resolução",v.w+" × "+v.h,d=>{
 if(v.mode==1)return;var list=modes17.GroupBy(a=>new Size(a.w,a.h)).Select(g=>g.Last()).ToList();
 if(list.Count==0)return;int i=list.FindIndex(a=>a.w==v.w&&a.h==v.h);var m=list[(i+list.Count+d)%list.Count];v.w=m.w;v.h=m.h;v.hz=m.hz;});
 Option(70,396,"Atualização",v.mode==0?"Windows":v.hz+" Hz",d=>{
 if(v.mode!=2)return;var list=modes17.Where(a=>a.w==v.w&&a.h==v.h).ToList();if(list.Count>0)v.hz=list[(list.FindIndex(a=>a.hz==v.hz)+list.Count+d)%list.Count].hz;});
 Txt(v.mode==1?"Sem bordas usa a resolução e a frequência do monitor.":v.mode==0?"A janela respeita a área útil do monitor.":"A frequência depende do suporte do monitor.",70,469,15,dim);
 Btn(70,518,550,56,"Aplicar modo de exibição",Try17,2);
 Txt(displayMsg17,70,592,16,orange);
 Option(656,213,"V-Sync",swap17==null?"Sem suporte":sync17?"Ligado":"Desligado",d=>{sync17=!sync17;Sync17();Save17();});
 int[] limits={60,90,120,144};
 Option(656,274,"Limite de FPS",limit.ToString(),d=>limit=limits[(Array.IndexOf(limits,limit)+4+d)%4]);
 Option(656,335,"Mostrar FPS",debug?"Sim":"Não",d=>debug=!debug);
 Option(656,396,"Escala de renderização",scale17+"%",d=>{scale17=(int)Clamp(scale17+10*d,50,100);Save17();});
 Option(656,457,"Qualidade gráfica",detail?"Alta":"Baixa",d=>detail=!detail);
 Txt("ALT + ENTER    /    Alternar tela cheia",658,546,17,mint);
 Txt("A escala afeta apenas a cena 3D. O HUD mantém a nitidez.",658,582,15,dim);
 }
 void Upscale17(int w,int h){
 glBindTexture(3553,91);if(upW!=vw||upH!=vh){
 glTexParameteri(3553,10242,33071);glTexParameteri(3553,10243,33071);glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
 glTexImage2D(3553,0,6408,vw,vh,0,6408,5121,IntPtr.Zero);upW=vw;upH=vh;}
 glCopyTexSubImage2D(3553,0,0,0,0,0,vw,vh);glViewport(0,0,w,h);Flat();glEnable(3553);Color3(whitePure);glBegin(7);
 glTexCoord2d(0,0);glVertex3d(-1,-1,0);glTexCoord2d(1,0);glVertex3d(1,-1,0);glTexCoord2d(1,1);glVertex3d(1,1,0);glTexCoord2d(0,1);glVertex3d(-1,1,0);glEnd();glDisable(3553);
 }
}
