using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
partial class Falha{
 static readonly Keys[] defaults={Keys.W,Keys.S,Keys.A,Keys.D,Keys.Space,Keys.ShiftKey,Keys.ControlKey,Keys.C,Keys.Q,Keys.Left,Keys.Right,Keys.E,Keys.R,Keys.B,Keys.D1,Keys.D2,Keys.D3,Keys.G,Keys.F,Keys.V,Keys.Z,Keys.X,Keys.Tab,Keys.T,Keys.D4};
 static readonly string[] labels={"Avançar","Recuar","Esquerda","Direita","Pular","Correr","Agachar","Agachar (alternativa)","Andar devagar","Virar à esquerda","Virar à direita","Porta / usar C4","Recarregar","Loja","Arma primária","Pistola","Faca","Granada HE","Smoke","Inspecionar","Soltar arma","Pegar / trocar","Placar","Reiniciar treino","Soltar C4"};
 Keys[] binds=(Keys[])defaults.Clone();
 int waiting=-1;
 Keys Physical(Keys k){int i=Array.IndexOf(defaults,k);return i<0?k:binds[i];}
 Keys ActionKey(Keys k){int i=Array.IndexOf(binds,k);return i<0?Keys.None:defaults[i];}
 string LabelKey(Keys k){
  k=Physical(k);
  if(k>=Keys.D0&&k<=Keys.D9)return ((int)k-48).ToString();
  return k==Keys.ControlKey?"Ctrl":k==Keys.ShiftKey?"Shift":k==Keys.Space?"Espaço":k==Keys.Left?"←":k==Keys.Right?"→":k.ToString();
 }
 bool Allowed(Keys k){return Enum.IsDefined(typeof(Keys),k)&&k>=Keys.Tab&&k<=Keys.OemBackslash&&k!=Keys.Menu&&k!=Keys.Escape&&k!=Keys.LWin&&k!=Keys.RWin&&!(k>=Keys.F1&&k<=Keys.F24);}
 Keys AllowedFree(Keys[] used){return new[]{Keys.D4,Keys.H,Keys.J,Keys.K}.Concat(defaults).First(k=>!used.Contains(k));}
 void LoadBindings(){
  try{
   if(!File.Exists(LocalFile("teclas.txt")))return;
   var v=File.ReadAllLines(LocalFile("teclas.txt")).Select(s=>(Keys)int.Parse(s)).ToArray();
   if(v.Length==defaults.Length-1)v=v.Concat(new[]{AllowedFree(v)}).ToArray();
   if(v.Length==defaults.Length&&v.Distinct().Count()==v.Length&&v.All(Allowed))binds=v;
  }catch{warning="Falha ao ler os controles.";}
 }
 void SaveKeys(){Store("teclas.txt",binds.Select(k=>((int)k).ToString()).ToArray());}
 void Bind(Keys k){
  if(k==Keys.Escape){waiting=-1;return;}
  if(!Allowed(k))return;
  int other=Array.IndexOf(binds,k);
  if(other>=0)binds[other]=binds[waiting];
  binds[waiting]=k;waiting=-1;SaveKeys();
 }
 void KeyboardPage(){
  Txt("Controles",68,107,36);Txt(waiting<0?"Clique e pressione a nova tecla. Teclas em uso trocam de função.":"Pressione uma tecla para "+labels[waiting]+"   /   Esc cancela",69,159,16,mint);
  Btn(786,117,200,44,"Restaurar teclas",()=>{waiting=-1;binds=(Keys[])defaults.Clone();SaveKeys();});
  Btn(1000,117,205,44,"Voltar",()=>{waiting=-1;page=1;},2);
  for(int i=0;i<labels.Length;i++){
   int j=i,x=70+i/9*382,y=197+i%9*50;
   Rect(x,y,366,44,0x172b35);Txt(labels[i],x+14,y+11,16);
   Btn(x+225,y,141,44,j==waiting?"...":LabelKey(defaults[i]),()=>waiting=j,j==waiting?2:0,16);
  }
 }
}
