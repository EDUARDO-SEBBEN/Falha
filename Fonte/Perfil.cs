using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using M=System.Math;

partial class Falha {
 class Row { public int kills,deaths,assists,damage,head,plant,defuse; }
 Row[] totals;
 int[,] dealt;
 int Slot(Unit p){return 4*p.side+p.id;}
 void LogDamage(Unit p,Unit attacker,int amount,bool head){
 if(training)return;
 int i=Slot(p),j=Slot(attacker);
 if(i!=j){totals[j].damage+=amount;dealt[j,i]+=amount;}
 if(p.hp>0)return;
 totals[i].deaths++;
 if(i!=j){totals[j].kills++;if(head)totals[j].head++;}
 for(int a=0;a<8;a++)if(a!=j&&dealt[a,i]>=25){totals[a].assists++;if(a==Slot(me)){earnAssist+=100;bonus+=100;}else if(Lan)all[a].pilot.extra+=100;}
 }
 class Entry {
 public long id;public int[] data;
 public override string ToString(){return id+"|"+string.Join("|",data);}
 }
 long session;
 List<Entry> history=new List<Entry>();
 int historyPage=0;
 string storage,warning="";
 bool profileTest;
 string LocalFile(string file){return Path.Combine(storage,file);}
 void Store(string name,string[] text){
 if(test&&!profileTest)return;
 try{
 Directory.CreateDirectory(storage);string file=LocalFile(name),temp=file+"."+Guid.NewGuid().ToString("N");
 File.WriteAllLines(temp,text);
 if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);
 }catch{warning="Não foi possível gravar os dados locais.";}
 }
 void UpdateHistory(){
 if(Lan||training||test&&!profileTest)return;
 Row a=totals[Slot(me)];
 history.RemoveAll(e=>e.id==session);
 history.Insert(0,new Entry{id=session,data=new[]{team,score[team],score[1-team],a.kills,a.deaths,a.assists,a.damage,a.head,a.plant,a.defuse,level}});
 if(history.Count>50)history.RemoveRange(50,history.Count-50);
 Store("historico.txt",history.Select(e=>e.ToString()).ToArray());
 }
 int[] shades={0x74ffe7,0xffb52d,0xffffff,0xfb5a86,0x95ff4a,0x69b9ff};
 string[] shadeNames={"Turquesa","Âmbar","Branco","Rosa","Verde","Azul"};
 int colorIndex=0,len=8,thick=2,space=3;
 bool dynamicSight=true,dot=true,outline=true;
 int[] Prefs(){return new[]{level,limit,detail?1:0,debug?1:0,(int)M.Round(sens*10),(int)fov,(int)M.Round(volume*10),colorIndex,len,thick,space,dynamicSight?1:0,dot?1:0,outline?1:0,flashMode};}
 void ApplyPrefs(int[] p){
 if((p.Length!=14&&p.Length!=15)||!new[]{60,90,120,144}.Contains(p[1]))return;
 level=(int)Clamp(p[0],0,3);limit=p[1];detail=p[2]==1;debug=p[3]==1;
 sens=Clamp(p[4],2,30)/10;fov=Clamp(p[5],74,112);volume=Clamp(p[6],0,10)/10;
 colorIndex=(int)Clamp(p[7],0,5);len=(int)Clamp(p[8],2,18);thick=(int)Clamp(p[9],1,5);space=(int)Clamp(p[10],0,16);
 dynamicSight=p[11]==1;dot=p[12]==1;outline=p[13]==1;flashMode=p.Length>14?(int)Clamp(p[14],0,2):0;
 }
 void SavePrefs(){Store("opcoes.txt",new[]{string.Join("|",Prefs())});}
 void ReadProfile(){
 history.Clear();
 try{
 if(File.Exists(LocalFile("opcoes.txt")))ApplyPrefs(File.ReadAllText(LocalFile("opcoes.txt")).Trim().Split('|').Select(int.Parse).ToArray());
 }catch{warning="As opções salvas não puderam ser lidas.";}
 try{
 if(File.Exists(LocalFile("historico.txt")))foreach(string s in File.ReadLines(LocalFile("historico.txt")).Take(50)){
 try{string[] fields=s.Split('|');long id=long.Parse(fields[0]);int[] d=fields.Skip(1).Select(int.Parse).ToArray();
 if(d.Length==11&&d.All(k=>k>=0)&&d[0]<=1&&d[10]<=3&&id>0&&id<DateTime.MaxValue.Ticks)history.Add(new Entry{id=id,data=d});}catch{warning="Há registros inválidos no histórico.";}
 }
 }catch{warning="Não foi possível abrir o histórico.";}
 }
 void Reticle(int x,int y,int extra){
 int g=space+(dynamicSight?extra:0),offset=thick/2;
 for(int i=outline?1:0;i>=0;i--){
 int col=i==1?0x12212a:shades[colorIndex],w=thick+2*i,l=len+2*i;
 Rect(x-g-len-i,y-offset-i,l,w,col);Rect(x+g-i,y-offset-i,l,w,col);
 Rect(x-offset-i,y-g-len-i,w,l,col);Rect(x-offset-i,y+g-i,w,l,col);
 if(dot)Rect(x-offset-i,y-offset-i,w,w,col);
 }}
 void Board(){
 Rect(145,90,990,540,0x08161e,247);
 Txt("TERMINAL 07     /     RODADA "+round,174,109,19,mint);
 Txt("Segure TAB para consultar",898,112,15,0xaec1c9);
 for(int j=0;j<2;j++){
 int y=152+j*216;int col=j==0?orange:mint;
 Rect(170,y,940,37,0x1c303b);
 Txt((j==0?"ATAQUE    ":"DEFESA    ")+score[j],183,y+5,18,col);
 string[] titles={"BAIXAS","MORTES","ASSIST.","DANO","CABEÇA","PLANT.","DESARME"};
 for(int k=0;k<7;k++)Txt(titles[k],450+k*102,y+9,13,white,true);
 var list=all.Where(p=>p.side==j&&(!Lan||roster[Slot(p)]!=null)).OrderByDescending(q=>totals[Slot(q)].kills).ThenByDescending(q=>totals[Slot(q)].damage);
 int i=0;
 foreach(Unit p in list){
 Row a=totals[Slot(p)];int top=y+40+i++*39;
 Rect(170,top,940,37,p==me?0x2c484d:0x10252e);
 Rect(182,top+14,8,8,p.hp>0?col:0x50606a);
 Txt(NameOf(p),204,top+6,16,p==me?mint:white);
 Txt(p.hp>0?"ATIVO":"FORA",322,top+9,13,p.hp>0?col:0x8399a5);
 int[] vals={a.kills,a.deaths,a.assists,a.damage,a.head,a.plant,a.defuse};
 for(int k=0;k<7;k++)Txt(vals[k].ToString(),450+k*102,top+6,17,white,true);
 }}
 Txt("Assistência a partir de 25 de dano ao adversário eliminado.     Cabeça = baixa com tiro na cabeça.",173,590,15,0xb4c6c9);
 }
 protected override bool IsInputKey(Keys k){return (k&Keys.KeyCode)==Keys.Tab||base.IsInputKey(k);}
}
