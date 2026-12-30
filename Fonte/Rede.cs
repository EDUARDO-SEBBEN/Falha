using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Forms;
using M=System.Math;
partial class Falha {
 const int LanPort=28761;
 const int Protocol=1800;
 class LanPeer {
  public Socket sock;public int seat=-1,count,offset;public double seen;
  public byte[] rx=new byte[65536];
  public Queue<byte[]> tx=new Queue<byte[]>();
  readonly MemoryStream incoming=new MemoryStream(2048);
  readonly BinaryReader reader;
  public LanPeer(Socket s,double now){reader=new BinaryReader(incoming);sock=s;s.NoDelay=true;s.Blocking=false;seen=now;}
  public void Close(){try{sock.Close();}catch{}}
  public void Send(byte[] b){if(tx.Count<32)tx.Enqueue(b);else Close();}
  public void Pump(Falha game){
   for(int i=0;i<12&&sock.Poll(0,SelectMode.SelectRead);i++){
    int n=sock.Receive(rx,count,rx.Length-count,SocketFlags.None);
    if(n<=0)throw new EndOfStreamException();count+=n;
    int read=0;
    while(count-read>=2){
     int size=rx[read]+256*rx[read+1];
     if(size<1||size>(game.host?128:32768))throw new InvalidDataException();
     if(count-read<size+2)break;
     incoming.SetLength(0);incoming.Write(rx,read+2,size);incoming.Position=0;
     game.ReceiveLan(this,reader);
     if(incoming.Position!=size)throw new InvalidDataException();
     seen=game.netTime;read+=2+size;
     if(!game.online)return;
    }
    if(read>0){count-=read;Buffer.BlockCopy(rx,read,rx,0,count);}
   }
   if(game.netTime-seen>7)throw new TimeoutException();
   while(tx.Count>0&&sock.Poll(0,SelectMode.SelectWrite)){
    byte[] msg=tx.Peek();int n=sock.Send(msg,offset,msg.Length-offset,SocketFlags.None);
    if(n==0)throw new EndOfStreamException();
    offset+=n;if(offset==msg.Length){tx.Dequeue();offset=0;}
   }
  }
 }
 [ThreadStatic]static MemoryStream packetBuffer;
 [ThreadStatic]static BinaryWriter packetWriter;
 static byte[] Packet(int tag,Action<BinaryWriter> body){
  // A queued packet always owns its byte array, including partial TCP writes.
  if(packetBuffer==null){packetBuffer=new MemoryStream(2048);packetWriter=new BinaryWriter(packetBuffer);}
  var m=packetBuffer;var w=packetWriter;m.SetLength(0);{
   w.Write((ushort)0);w.Write((byte)tag);body(w);
   if(m.Length>32770)throw new InvalidDataException();
   m.Position=0;w.Write((ushort)(m.Length-2));return m.ToArray();
  }
 }
 class Address {public IPAddress ip,mask;public bool vpn;}
 List<Address> adapters=new List<Address>();
 int adapter;
 static bool Radmin(string name,string desc,IPAddress ip){
  return ip.AddressFamily==AddressFamily.InterNetwork&&ip.GetAddressBytes()[0]==26&&
   (name.Equals("Radmin VPN",StringComparison.OrdinalIgnoreCase)||desc.IndexOf("Radmin VPN",StringComparison.OrdinalIgnoreCase)>=0);
 }
 bool UsingRadmin {get{return adapter>=0&&adapter<adapters.Count&&adapters[adapter].vpn;}}
 void Interfaces(){
  adapters.Clear();adapter=0;
  try{foreach(var dev in NetworkInterface.GetAllNetworkInterfaces().OrderBy(d=>d.NetworkInterfaceType==NetworkInterfaceType.Ethernet||d.NetworkInterfaceType==NetworkInterfaceType.Wireless80211?0:1)){
   if(dev.OperationalStatus!=OperationalStatus.Up)continue;
   foreach(var a in dev.GetIPProperties().UnicastAddresses){
    if(a.Address.AddressFamily!=AddressFamily.InterNetwork)continue;
    byte[] v=a.Address.GetAddressBytes();
    bool vpn=Radmin(dev.Name,dev.Description,a.Address);
    if(vpn||v[0]==10||v[0]==192&&v[1]==168||v[0]==172&&v[1]>=16&&v[1]<=31||v[0]==169&&v[1]==254)
     adapters.Add(new Address{ip=a.Address,mask=a.IPv4Mask,vpn=vpn});
   }
  }}catch(NetworkInformationException){}
  adapter=Math.Max(0,adapters.FindIndex(a=>a.vpn));
  if(test)adapters.Add(new Address{ip=IPAddress.Loopback,mask=IPAddress.Parse("255.0.0.0")});
 }
 bool SameLan(IPAddress addr,Address local){
  if(addr.AddressFamily!=AddressFamily.InterNetwork||local.mask==null)return false;
  var x=addr.GetAddressBytes();var y=local.ip.GetAddressBytes();var m=local.mask.GetAddressBytes();
  if((x[0]==26)!=local.vpn||m[0]!=255)return false;
  for(int i=0;i<4;i++)if((x[i]&m[i])!=(y[i]&m[i]))return false;
  return true;
 }
 TcpListener listener;TcpClient connecting;IAsyncResult pending;
 readonly List<LanPeer> peers=new List<LanPeer>();
 readonly string[] roster=new string[8];
 int localSeat=-1,requested=1;
 bool host,online,live,dirty;
 bool Lan {get{return online&&live;}}
 bool Guest {get{return Lan&&!host;}}
 double netTime,nextSend,deadline;
 string nick="Jogador",roomIP="",pin="",notice="";
 string LocalIp {get{return adapters.Count==0?"Sem IPv4 local":adapters[adapter].ip.ToString();}}
 static string CleanName(string n){return new string(n.Where(x=>char.IsLetterOrDigit(x)||x=='_'||x=='-').Take(11).ToArray());}
 void SendAll(byte[] msg){foreach(LanPeer p in peers)if(p.seat>=0)p.Send(msg);}
 void LeaveLan(string reason=""){
  bool was=online;
  if(listener!=null)listener.Stop();listener=null;
  if(connecting!=null)connecting.Close();connecting=null;pending=null;
  foreach(var p in peers)p.Close();peers.Clear();
  online=host=live=dirty=false;localSeat=-1;Array.Clear(roster,0,8);
  netEvents.Clear();commands.Clear();notice=reason;nextSend=netTime=0;
  if(was){Release();menu=true;paused=shop=false;page=reason==""?0:3;actions.Clear();}
 }
 void HostLan(){
  if(nick.Length==0||adapters.Count==0){notice="Informe seu nome e conecte-se a uma rede local.";return;}
  try{
   listener=new TcpListener(adapters[adapter].ip,LanPort);listener.Start(12);
   byte[] b=new byte[4];using(var r=RandomNumberGenerator.Create())r.GetBytes(b);
   pin=(100000+BitConverter.ToUInt32(b,0)%900000).ToString();
   localSeat=4*requested;roster[localSeat]=nick;
   online=host=dirty=true;notice="";page=3;
  }catch(SocketException){if(listener!=null)listener.Stop();listener=null;notice="Porta TCP 28761 indisponível. Verifique o IP escolhido e se outra sala está aberta.";}
 }
 void JoinLan(){
  IPAddress addr;
  if(!host)Interfaces();
  if(roomIP.StartsWith("26.")&&!adapters.Any(a=>a.vpn)){
   notice="Conecte o Radmin VPN à rede do anfitrião e tente novamente.";return;
  }
  if(nick.Length==0||pin.Length!=6||!IPAddress.TryParse(roomIP,out addr)||roomIP.Split('.').Length!=4||!adapters.Any(a=>SameLan(addr,a))){
   notice="Confira o apelido, o IPv4 da rede local e os seis dígitos do código.";return;
  }
  online=true;host=false;page=3;notice="Conectando à sala…";
  try{
   adapter=adapters.FindIndex(a=>SameLan(addr,a));
   connecting=UsingRadmin?new TcpClient(new IPEndPoint(adapters[adapter].ip,0)):new TcpClient(AddressFamily.InterNetwork);
   pending=connecting.BeginConnect(addr,LanPort,null,null);deadline=netTime+5;
  }catch(SocketException){LeaveLan("Conexão indisponível. Confira o IP e a rede.");}
 }
 int SeatFor(int side){for(int i=side*4;i<side*4+4;i++)if(roster[i]==null)return i;return -1;}
 void SwitchSeat(LanPeer who){
  int prev=who==null?localSeat:who.seat;
  int next=SeatFor(1-prev/4);if(next<0)return;
  roster[next]=roster[prev];roster[prev]=null;
  if(who==null)localSeat=next;else who.seat=next;dirty=true;
 }
 bool BothTeams(){return roster.Take(4).Any(n=>n!=null)&&roster.Skip(4).Any(n=>n!=null);}
 void StartLan(){
  if(!online||!host||live||!BothTeams())return;
  LobbyUpdate();listener.Stop();listener=null;
  foreach(LanPeer p in peers.Where(q=>q.seat<0).ToArray()){p.Close();peers.Remove(p);}
  live=true;StartGame(localSeat/4);nextSend=0;
 }
 void LobbyUpdate(){
  foreach(var p in peers)if(p.seat>=0)p.Send(Packet(2,w=>{
   w.Write((byte)p.seat);foreach(string n in roster)w.Write(n??"");
  }));dirty=false;
 }
 void ReceiveLan(LanPeer p,BinaryReader r){
  int tag=r.ReadByte();
  if(host){
   if(p.seat<0){
    if(tag!=1||live||r.ReadInt32()!=Protocol||r.ReadString()!=pin)throw new InvalidDataException();
    string n=CleanName(r.ReadString());int side=r.ReadByte();
    if(n.Length==0||side>1)throw new InvalidDataException();
    int seat=SeatFor(side);if(seat<0)seat=SeatFor(1-side);
    if(seat<0)throw new InvalidDataException();
    string basis=n.Substring(0,M.Min(n.Length,8));int suffix=2;
    while(roster.Any(s=>string.Equals(n,s,StringComparison.OrdinalIgnoreCase)))n=basis+"_"+suffix++;
    roster[seat]=n;p.seat=seat;dirty=true;
   }else if(tag==3&&!live)SwitchSeat(p);
   else if(tag==4&&live)ReadInput(r,all[p.seat]);
   else if(tag==4&&!live)r.BaseStream.Position=r.BaseStream.Length;
   else if(tag!=5&&tag!=3)throw new InvalidDataException();
  }else if(tag==7&&live){LobbyAgain();}else if(tag==2&&!live){
   localSeat=r.ReadByte();if(localSeat>=8)throw new InvalidDataException();
   for(int i=0;i<8;i++){string n=CleanName(r.ReadString());roster[i]=n.Length>0?n:null;}
   notice="";
  }else if(tag==6&&localSeat>=0){
   if(!live){live=true;StartGame(localSeat/4);nextSend=0;}
   ReadWorld(r);
  }else throw new InvalidDataException();
 }
 void Drop(LanPeer p){
  peers.Remove(p);p.Close();
  if(!host){LeaveLan(localSeat<0?"Entrada recusada. Confira código, versão e vagas.":"Conexão encerrada pelo anfitrião ou pela rede.");return;}
  if(p.seat<0)return;
  roster[p.seat]=null;dirty=true;
  if(live){DropC4(all[p.seat],false);all[p.seat].hp=0;if(!BothTeams())LeaveLan("Sala encerrada. Uma equipe ficou sem jogadores conectados.");}
 }
 void NetworkStep(double dt){
  if(!online)return;
  netTime+=dt;
  if(pending!=null){
   if(netTime>deadline){LeaveLan("Tempo esgotado. Confira IP, rede e acesso do jogo à LAN.");return;}
   if(!pending.IsCompleted)return;
   try{connecting.EndConnect(pending);pending=null;
    var q=new LanPeer(connecting.Client,netTime);peers.Add(q);
    q.Send(Packet(1,w=>{w.Write(Protocol);w.Write(pin);w.Write(nick);w.Write((byte)requested);}));
   }catch(SocketException){LeaveLan("Sala inacessível. Confira o IP e se o anfitrião criou a sala.");return;}
  }
  if(host&&!live&&listener!=null){
   try{for(int k=0;k<4&&listener.Pending();k++){
    var s=listener.AcceptSocket();
    if(peers.Count>=12||!SameLan(((IPEndPoint)s.RemoteEndPoint).Address,adapters[adapter]))s.Close();
    else peers.Add(new LanPeer(s,netTime));
   }}catch(SocketException){LeaveLan("A rede local ficou indisponível.");return;}
  }
  if(netTime>=nextSend||dirty&&!live){
   nextSend=live?M.Max(netTime,nextSend+1.0/60):netTime+.8;
   if(host){if(live){SendAll(Packet(6,WriteWorld));netEvents.Clear();dirty=false;}else LobbyUpdate();}
   else if(peers.Count>0){
    peers[0].Send(live?Packet(4,WriteInput):Packet(5,w=>{}));
   }
  }
  for(int i=peers.Count-1;i>=0&&online;i--){
   var q=peers[i];
   try{q.Pump(this);
    if(host&&live&&q.seat>=0&&netTime-q.seen>.35){all[q.seat].pilot.buttons=0;all[q.seat].pilot.tap=false;}
   }
   catch(Exception ex){
    if(!(ex is IOException||ex is SocketException||ex is TimeoutException||ex is ObjectDisposedException||ex is ArgumentException||ex is FormatException||ex is InvalidDataException||ex is IndexOutOfRangeException))throw;
    Drop(q);
   }
  }
 }
}

