using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using M=System.Math;
partial class Falha{
 int page;bool showMap;Entry selected;
 const int dim=0x9fb5be,panel=0x152934;
 List<KeyValuePair<Rectangle,Action>> actions=new List<KeyValuePair<Rectangle,Action>>();
 Point pointer;
 void ClickPanel(int x,int y){
 foreach(var a in actions.ToArray())if(a.Key.Contains(x,y)){actions.Clear();a.Value();return;}
 }
 void Btn(int x,int y,int w,int h,string title,Action click,int style=0,int size=16){
 Rectangle zone=new Rectangle(x,y,w,h);
 actions.Add(new KeyValuePair<Rectangle,Action>(zone,click));
 bool hot=zone.Contains(pointer);
 Rect(x,y,w,h,style==1?(hot?0xffaa78:orange):style==2?(hot?0xafffee:mint):hot?0x395765:0x203743);
 Txt(title,x+w/2,y+(h-size)/2-3,size,style==0?white:dark,true);
 }
 void Line(int x,int y,int x2,int y2,int c,int w=1){using(Pen p=new Pen(Ink(c),w))canvas.DrawLine(p,x,y,x2,y2);}
 void Harbor(){
 var state=canvas.Save();canvas.SetClip(new Rectangle(632,120,580,495));canvas.SmoothingMode=SmoothingMode.AntiAlias;
 using(var b=new LinearGradientBrush(new Rectangle(632,120,580,495),Ink(0x476f82),Ink(0xffc080),90f))canvas.FillRectangle(b,632,120,580,495);
 using(var b=new SolidBrush(Ink(0xffdfa0)))canvas.FillEllipse(b,952,188,154,154);
 for(int glow=11;glow>0;glow--){using(var b=new SolidBrush(Ink(0xffe3a0,9)))canvas.FillEllipse(b,952-5*glow,188-5*glow,154+10*glow,154+10*glow);}
 Random gen=new Random(52);
 for(int i=0;i<55;i++){int x=632+i*11,h=gen.Next(25,101);Rect(x,450-h,21,h,0x5c7579,185);if(i%6==0)Rect(x,330,5,95,0x5c7579);}
 for(int j=0;j<2;j++){
 int x=j==0?782:1135,y=j==0?249:314,d=j==0?1:-1,c=j==0?0x213f4a:0x385661;
 Line(x,y,x-38,474,c,13);Line(x,y,x+36,474,c,14);
 Line(x-110*d,y,x+222*d,y,c,12);Line(x,y,x,y-70,c,9);
 for(int k=-4;k<=8;k++)Line(x+k*24*d,y,x+(k+1)*24*d,y-16,c,3);
 Line(x-102*d,y-16,x+217*d,y-16,c,3);Line(x-86*d,y-16,x,y-67,c,3);Line(x,y-67,x+176*d,y-16,c,3);
 Rect(x-26,y+3,65,25,c);Rect(x-16,y+8,24,11,0xc99468);
 Line(x+140*d,y,x+140*d,y+88,c,2);Line(x+158*d,y,x+158*d,y+88,c,2);
 Rect(x+149*d-34,y+85,68,24,c);for(int k=0;k<7;k++)Rect(x+149*d-29+9*k,y+87,3,20,0x47616b);
 }
 Rect(632,433,580,182,0x375461);
 for(int i=0;i<52;i++){int wide=12+(i*53)%97;Rect(1028-wide/2,438+i*2,wide,1,0xffd499,150-i*2);}
 for(int i=0;i<145;i++)Rect(gen.Next(632,1212),gen.Next(434,554),gen.Next(5,50),2,0xf4b77e,gen.Next(15,100));
 for(int i=0;i<5;i++){
 int x=new[]{650,813,976,1105,640}[i],y=new[]{407,438,459,379,485}[i],col=new[]{0x225467,0xad5139,0x274856,0x944836,0x173946}[i];
 Rect(x,y,159,75,col);for(int k=0;k<14;k++)Rect(x+6+k*11,y+6,5,64,0x061923,82);
 Rect(x,y,159,4,0xf8d2a0,110);Rect(x,y+71,159,5,0x0b2330);
 }
 using(var b=new LinearGradientBrush(new Rectangle(632,450,580,165),Ink(dark,0),Ink(0x08171e),90f))canvas.FillRectangle(b,632,450,580,165);
 Txt("MAPA    01      /      DISTRITO PORTUÁRIO",663,511,14,mint);Txt("Terminal 07",660,532,42);
 canvas.Restore(state);
 }
 void Home(){
 if(showMap){Rect(632,120,580,495,panel);Radar(674,177,12,true);Txt("ATQ",1112,297,16,orange);Txt("DEF",1112,346,16,mint);}else Harbor();
 Btn(978,134,215,41,showMap?"FECHAR MAPA":"VER MAPA",()=>showMap=!showMap);
 Txt("DEMOLIÇÃO     /     4 × 4",68,134,17,mint);
 Txt("FALHA",57,149,106);Rect(432,246,22,22,orange);
 Txt("Escolha sua equipe",68,300,26);
 Txt("Um jogador e sete bots   •   "+levels[level],69,345,18,dim);
 Btn(72,405,238,67,"1    ATACAR",()=>StartGame(0),1,19);
 Btn(324,405,238,67,"2    DEFENDER",()=>StartGame(1),2,19);
 Btn(72,486,490,58,"3    CAMPO DE TREINO",Practice);
 Btn(72,558,490,65,"4    JOGAR EM LAN    /    SEM BOTS",OpenLan,2,19);
 }
 void BackHome(){if(online)LeaveLan();page=0;menu=true;paused=shop=false;Release();if(training){training=false;Build();}}
 void PausePanel(){
 Txt(Lan?"Partida em andamento":training?"Campo de treino":"Partida pausada",69,134,46);
 Txt("TERMINAL 07     /     "+(training?"TREINO":"RODADA "+round+"     •     "+score[0]+"  ×  "+score[1]),72,206,16,mint);
 Btn(74,282,457,65,"CONTINUAR     [ESC]",ResumeGame,1);
 Btn(74,363,457,58,"CONFIGURAÇÕES",()=>page=1);
 Btn(74,437,457,58,Lan?(host?"ENCERRAR SALA":"SAIR DA SALA"):"VOLTAR AO MENU",BackHome);
 Txt(Lan?"O relógio continua enquanto o menu está aberto.":training?"O treino não entra no histórico.":"O histórico preserva as rodadas concluídas.",72,538,16,dim);
 Rect(580,139,628,455,panel);Txt("Controles",612,175,29);ControlsInfo(613,243);
 Txt("Scroll   armas     "+LabelKey(Keys.D3)+"   faca     "+LabelKey(Keys.V)+"   inspecionar     "+LabelKey(Keys.Tab)+"   placar",613,386,16,mint);
 Txt(training?"1 a 8   armas     /     "+LabelKey(Keys.T)+"   reiniciar":"Plantio  5 s      /      Desarme  8 s ou 4 s com kit",613,440,17);
 Txt(training?"Use os alvos para medir sua precisão.":"A C4 detona 45 s após o plantio.",613,480,16,dim);
 }
 void Option(int x,int y,string title,string val,Action<int> set){
 Rect(x,y,550,54,panel);Txt(title,x+14,y+14,17);
 Btn(x+265,y+7,42,40,"−",()=>{set(-1);SavePrefs();},0,21);
 Txt(val,x+402,y+14,17,mint,true);
 Btn(x+499,y+7,42,40,"+",()=>{set(1);SavePrefs();},0,21);
 }
 void Preferences(){
 Txt("Configurações",66,111,39);
 Txt("JOGO E DESEMPENHO",68,188,15,mint);Txt("MIRA",655,188,15,mint);
 int a=71,b=656;
 Option(a,220,"Dificuldade dos bots",levels[level],d=>level=(4+level+d)%4);
 Option(a,281,"Sensibilidade",sens.ToString("0.0"),d=>sens=Clamp(sens+.1*d,.2,3));
 Option(a,342,"FOV  /  campo de visão",fov+"°",d=>fov=Clamp(fov+d*2,74,112));
 Option(a,403,"Volume",M.Round(volume*100)+"%",d=>volume=Clamp(volume+.1*d,0,1));
 int[] caps={60,90,120,144};
 Option(a,464,"Limite de FPS",limit.ToString(),d=>limit=caps[(Array.IndexOf(caps,limit)+4+d)%4]);
 Option(a,525,"Detalhes",detail?"Altos":"Baixos",d=>detail=!detail);
 Btn(a,586,550,54,"Mostrar FPS no canto superior direito    /    "+(debug?"SIM":"NÃO"),()=>{debug=!debug;SavePrefs();},debug?2:0,17);
 Option(b,220,"Cor",shadeNames[colorIndex],d=>colorIndex=(colorIndex+d+6)%6);
 Option(b,281,"Comprimento",len.ToString(),d=>len=(int)Clamp(len+d,2,18));
 Option(b,342,"Espessura",thick.ToString(),d=>thick=(int)Clamp(thick+d,1,5));
 Option(b,403,"Espaçamento",space.ToString(),d=>space=(int)Clamp(space+d,0,16));
 Btn(b,468,176,43,"Ponto "+(dot?"✓":"–"),()=>{dot=!dot;SavePrefs();},dot?2:0);
 Btn(b+187,468,176,43,"Contorno "+(outline?"✓":"–"),()=>{outline=!outline;SavePrefs();},outline?2:0);
 Btn(b+374,468,176,43,dynamicSight?"Dinâmica":"Fixa",()=>{dynamicSight=!dynamicSight;SavePrefs();},dynamicSight?2:0);
 Rect(b,524,550,116,0x627b84);Rect(b+275,524,275,116,0x223b45);
 Reticle(b+137,570,0);Reticle(b+412,570,16);
 Txt("PARADO",b+137,605,13,white,true);Txt("EM MOVIMENTO",b+412,605,13,white,true);
 Btn(358,119,160,44,"Controles",()=>{page=4;waiting=-1;},2);Btn(532,119,408,44,"Clarão dos tiros   /   "+new[]{"Normal","Reduzido","Desligado"}[flashMode],()=>{flashMode=(flashMode+1)%3;SavePrefs();},flashMode==0?0:2);
 Btn(951,119,119,44,"Vídeo",()=>{page=5;},2);Btn(1079,119,126,44,"Áudio",()=>{page=6;},2);Btn(968,172,236,39,"Restaurar padrões",()=>{ApplyPrefs(new[]{1,120,1,1,10,92,8,0,8,2,3,1,1,1,0});SavePrefs();});
 }
 void History(){
 if(selected!=null){Detail();return;}
 Txt("Histórico de partidas",67,114,37);
 Txt("Últimas 50 sessões   /   Seu placar primeiro   /   Clique em uma linha para ver os detalhes",69,173,16,dim);
 if(history.Count==0){Txt("Nenhuma rodada concluída ainda.",640,325,26,white,true);Txt("Jogue no ataque ou na defesa para começar seu histórico.",640,375,18,dim,true);return;}
 int pages=(history.Count+6)/7;historyPage=M.Min(historyPage,pages-1);
 string[] heads={"INÍCIO","EQUIPE","PLACAR","B / M / A","DANO","CABEÇA","C4","BOTS"};
 int[] x={167,350,505,655,785,891,985,1124};
 for(int i=0;i<x.Length;i++)Txt(heads[i],x[i],222,14,mint,true);
 int j=0;
 foreach(Entry e in history.Skip(historyPage*7).Take(7)){
 int[] d=e.data;int y=255+48*j++;var zone=new Rectangle(72,y,1137,44);Entry item=e;
 actions.Add(new KeyValuePair<Rectangle,Action>(zone,()=>selected=item));
 Rect(72,y,1137,44,zone.Contains(pointer)?0x2f4b54:panel);Rect(72,y,4,44,d[1]==d[2]?dim:d[1]>d[2]?mint:orange);
 string[] fields={new DateTime(e.id).ToString("dd/MM/yy  HH:mm"),d[0]==0?"Ataque":"Defesa",d[1]+" × "+d[2],d[3]+" / "+d[4]+" / "+d[5],d[6].ToString(),d[7].ToString(),(d[8]+d[9]).ToString(),levels[d[10]]};
 for(int i=0;i<x.Length;i++)Txt(fields[i],x[i],y+10,16,i==1?(d[0]==0?orange:mint):white,true);
 }
 Txt("B / M / A   Baixas, mortes e assistências      •      C4   Plantios e desarmes",70,611,16,dim);
 if(historyPage>0)Btn(901,602,97,43,"Anterior",()=>historyPage--);
 Txt((historyPage+1)+" / "+pages,1052,612,16,white,true);
 if(historyPage+1<pages)Btn(1105,602,102,43,"Próxima",()=>historyPage++);
 }
 void Detail(){
 int[] d=selected.data;
 Txt("Terminal 07",67,119,42);
 Txt(new DateTime(selected.id).ToString("dd/MM/yyyy   •   HH:mm")+"     /     "+(d[0]==0?"Ataque":"Defesa")+"     /     Bots "+levels[d[10]],69,190,19,mint);
 Btn(952,141,256,48,"Voltar ao histórico",()=>selected=null);
 Rect(72,248,1136,106,panel);
 Txt("SUA EQUIPE",170,287,18,dim);Txt("ADVERSÁRIOS",946,287,18,dim);
 Txt(d[1]+"    ×    "+d[2],640,263,50,white,true);
 string[] labels={"Baixas","Mortes","Assistências","Dano causado","Baixas na cabeça","Plantios","Desarmes","Dano por rodada"};
 for(int i=0;i<8;i++){
 int x=72+i%4*286,y=375+i/4*114;
 Rect(x,y,277,104,panel);Txt(labels[i],x+17,y+14,16,dim);
 Txt((i==7?M.Round((double)d[6]/M.Max(1,d[1]+d[2])):d[i+3]).ToString(),x+15,y+40,36,white);
 }
 }
 void Shell(){if(menu&&page==3){LanPage();return;}
 Rect(0,0,W,H,dark);Rect(0,0,W,86,0x10222b);
 for(int i=0;i<3;i++)Line(72+i*12,56,85+i*12,29,orange,6);
 Txt("MEZZOLD",129,28,21);
 Btn(370,20,142,46,menu?"JOGAR":"PAUSA",()=>{selected=null;page=0;},page==0?2:0);
 Btn(525,20,215,46,"CONFIGURAÇÕES",()=>{selected=null;page=1;},page==1?2:0);
 Btn(753,20,160,46,"HISTÓRICO",()=>{selected=null;historyPage=0;page=2;},page==2?2:0);
 Btn(1073,20,135,46,page>0?"VOLTAR":menu?"SAIR":"RETOMAR",()=>{if(selected!=null)selected=null;else if(page>0)page=0;else if(menu)Close();else ResumeGame();});
 if(page!=4)waiting=-1;if(page==5)Video17();else if(page==6)Audio17();else if(page==4)KeyboardPage();else if(page==1)Preferences();else if(page==2)History();else if(menu)Home();else PausePanel();
 Line(72,660,1208,660,0x2a4049);
 Txt(warning!=""?warning:page==4?"Esc   Voltar      /      F1 a F12 reservadas":page==1?"Salvamento automático   /   F11 tela cheia   •   F12 tamanho da janela":page==2?"Somente rodadas concluídas. A dificuldade exibida é a da última rodada.":"ESC   "+(menu?"Sair":"Retomar")+"      /      F11   Tela cheia      /      F12   Janela",69,675,15,warning!=""?orange:dim);
 Txt("FALHA     /     0.18.0",1079,675,15,mint);ChannelUI();
 }
}
