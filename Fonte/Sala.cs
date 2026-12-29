using System;
using System.Linq;
using System.Windows.Forms;
partial class Falha{
 int field;
 void OpenLan(){Interfaces();page=3;field=0;notice="";pin="";requested=1;actions.Clear();}
 bool ParseInvite(string val){
  if(!val.StartsWith("FALHA 0.15.0  |  LAN  |  IPv4 "))return false;
  string[] parts=val.Split('|');
  if(parts.Length!=4)return false;
  string addr=parts[2].Trim().Substring(5),code=parts[3].Trim();
  if(!code.StartsWith("Código ")||code.Length!=13||!code.Substring(7).All(char.IsDigit))return false;
  System.Net.IPAddress ip;if(addr.Length>15||!System.Net.IPAddress.TryParse(addr,out ip))return false;
  roomIP=addr;pin=code.Substring(7);notice="Convite preenchido. Escolha a equipe e clique em Entrar na sala.";return true;
 }
 void LanKey(Keys key){
  if(key==Keys.Escape){if(online)LeaveLan();page=0;actions.Clear();return;}
  if(online)return;
  if(key==Keys.V&&Key(Keys.ControlKey)){
   try{
    string val=Clipboard.GetText().Trim();
    if(ParseInvite(val))return;
    if(field==0)nick=CleanName(val);
    if(field==1&&val.Length<=15&&val.All(c=>char.IsDigit(c)||c=='.'))roomIP=val;
    if(field==2&&val.Length==6&&val.All(char.IsDigit))pin=val;
   }catch(System.Runtime.InteropServices.ExternalException){notice="Digite o valor no campo.";}
   return;
  }
  if(key==Keys.Tab){field=(field+1)%3;return;}
  if(key==Keys.Enter){JoinLan();return;}
  if(key==Keys.Back){
   if(field==0&&nick.Length>0)nick=nick.Substring(0,nick.Length-1);
   if(field==1&&roomIP.Length>0)roomIP=roomIP.Substring(0,roomIP.Length-1);
   if(field==2&&pin.Length>0)pin=pin.Substring(0,pin.Length-1);
  }
 }
 protected override void OnKeyPress(KeyPressEventArgs e){
  base.OnKeyPress(e);if(!menu||page!=3||online)return;
  char c=e.KeyChar;if(char.IsControl(c))return;
  if(field==0){if(nick=="Jogador")nick="";nick=CleanName(nick+c);}
  if(field==1&&roomIP.Length<15&&(char.IsDigit(c)||c=='.'||c==','))roomIP+=c==','?'.':c;
  if(field==2&&pin.Length<6&&c>='0'&&c<='9')pin+=c;
 }
 void InputField(int i,int x,int y,int width,string label,string val){
  Txt(label,x,y,15,dim);Btn(x,y+28,width,50,val+(field==i?" |":""),()=>field=i,0,19);
  if(field==i)Rect(x,y+76,width,3,mint);
 }
 void LanPage(){
  Rect(0,0,W,H,dark);Rect(0,0,W,86,0x10222b);
  Txt("FALHA     /     LAN E RADMIN VPN",70,26,23,mint);
  Btn(970,20,238,46,online?(host?"ENCERRAR SALA":"SAIR DA SALA"):"VOLTAR",()=>{LeaveLan();page=0;});
  if(!online){
   Txt("Jogar com amigos",68,112,40);
   Txt("De 2 a 8 jogadores sem bots. À distância, entrem na mesma rede do Radmin VPN antes de criar a sala.",70,178,18,dim);
   InputField(0,72,225,356,"SEU APELIDO",nick);
   Txt("SUA EQUIPE",493,225,15,dim);
   Btn(493,253,198,50,"ATAQUE",()=>requested=0,requested==0?1:0);
   Btn(703,253,198,50,"DEFESA",()=>requested=1,requested==1?2:0);
   Rect(72,342,537,278,panel);Rect(632,342,576,278,panel);
   Txt("Criar uma sala",96,363,27);
   Txt("SEU IPv4    /    CLIQUE PARA TROCAR DE REDE",96,415,14,dim);
   Btn(96,443,486,50,(UsingRadmin?"Radmin VPN   •   ":"")+LocalIp,()=>{if(adapters.Count>0)adapter=(adapter+1)%adapters.Count;else Interfaces();});
   Btn(96,531,486,58,"CRIAR SALA",HostLan,1,18);
   Txt("Entrar com código",657,363,27);
   InputField(1,658,415,306,"IPv4 DO ANFITRIÃO",roomIP);InputField(2,978,415,201,"CÓDIGO",pin);
   Btn(658,531,521,58,"ENTRAR NA SALA",JoinLan,2,18);
  }else if(localSeat<0)Txt("Conectando…",71,164,38);
  else{
   Txt("Sala privada",68,111,40);
   Txt((UsingRadmin?"Radmin VPN    ":"IPv4     ")+(host?LocalIp:roomIP),72,184,23);
   Txt("CÓDIGO     "+pin,540,184,23,mint);Txt(roster.Count(n=>n!=null)+" / 8   JOGADORES",985,188,18,dim);
   for(int t=0;t<2;t++){
    int x=72+t*579;Rect(x,246,557,260,panel);Txt(t==0?"ATAQUE":"DEFESA",x+22,266,19,t==0?orange:mint);
    for(int i=0;i<4;i++){
     int s=t*4+i,y=308+46*i;
     Rect(x+18,y,521,39,s==localSeat?0x275252:0x0e202a);
     Txt(roster[s]??"Vaga livre",x+34,y+7,17,roster[s]==null?dim:white);
     if(s==localSeat)Txt("VOCÊ",x+460,y+10,14,mint);
    }
   }
   Btn(72,542,365,61,"TROCAR EQUIPE",()=>{if(host)SwitchSeat(null);else peers[0].Send(Packet(3,w=>{}));});
   if(host)Btn(451,542,267,61,"COPIAR CONVITE",()=>{
    try{Clipboard.SetText("FALHA 0.15.0  |  LAN  |  IPv4 "+LocalIp+"  |  Código "+pin);notice="Convite copiado. Envie apenas aos amigos da sua rede.";}
    catch(System.Runtime.InteropServices.ExternalException){notice="Use o IPv4 e o código exibidos acima.";}
   });
   if(host&&BothTeams())Btn(750,542,458,61,"INICIAR PARTIDA",StartLan,1,20);
   else Txt(host?"Aguardando jogadores nas duas equipes.":"Aguardando o anfitrião iniciar a partida.",769,559,19,mint);
  }
  Line(72,643,1208,643,0x2a4049);
  Txt(notice!=""?notice:online?"Compartilhe o IPv4 e o código apenas com os amigos da sala. A entrada fecha ao iniciar.":"Ctrl + V   Colar convite      /      TAB   Trocar campo      /      ENTER   Entrar      /      ESC   Voltar",71,665,17,notice!=""?orange:dim);
 }
 void FpsHud(){
  if(!debug||fps<=0)return;
  Rect(1094,67,163,35,0x071720,232);
  Txt(Math.Round(fps)+" FPS",1104,73,16,mint);Txt(frameMs.ToString("0.0")+" ms",1181,75,13,white);
 }
}
