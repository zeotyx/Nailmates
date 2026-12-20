using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Reflection;
internal sealed class RoomLink:IDisposable {
 public readonly bool host;
 public readonly string code;
 public readonly int port;
 public volatile bool ready,closed,paired;
 public volatile string error;
 readonly UdpClient udp=new UdpClient(new IPEndPoint(IPAddress.Loopback,0));
 readonly ClientWebSocket ws=new ClientWebSocket();
 readonly CancellationTokenSource stop=new CancellationTokenSource();
 volatile IPEndPoint target;
 int disposed;
 const string alphabet="ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
 static readonly Uri endpoint=new Uri("wss://nailmates-public-rooms.noskinjebest.workers.dev/");
 public static string Generate(){
  var bytes=new byte[12];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(bytes);
  string value="";foreach(var b in bytes)value+=alphabet[b%32];return value;
 }
 public static bool Valid(string s){if(s.Length!=12)return false;foreach(char c in s)if(alphabet.IndexOf(c)<0)return false;return true;}
 public static volatile string list="-";
 public static async void Browse(){
   if(list==null)return;list=null;
   try{using(var socket=new ClientWebSocket())using(var timer=new CancellationTokenSource(9000)){
    socket.Options.SetRequestHeader("X-Role","browse");socket.Options.SetRequestHeader("X-Room",Generate());
    await socket.ConnectAsync(endpoint,timer.Token).ConfigureAwait(false);
    byte[] buf=new byte[8192];int n=0;WebSocketReceiveResult result;
    do{result=await socket.ReceiveAsync(new ArraySegment<byte>(buf,n,buf.Length-n),timer.Token).ConfigureAwait(false);n+=result.Count;}while(!result.EndOfMessage && n<buf.Length);
    list=n>0?System.Text.Encoding.UTF8.GetString(buf,0,n):"!";
   }}catch{list="!";}
 }
 public RoomLink(int hostPort,string key,string title,bool listed,bool fights,string access=""){
  code=key;host=hostPort>0;port=((IPEndPoint)udp.Client.LocalEndPoint).Port;
  if(host)target=new IPEndPoint(IPAddress.Loopback,hostPort);
  udp.Client.ReceiveBufferSize=1024*1024;
  if(access.Length>0)ws.Options.SetRequestHeader("X-Access",access);
  if(host){ws.Options.SetRequestHeader("X-Name",title);ws.Options.SetRequestHeader("X-Listed",listed?"yes":"no");ws.Options.SetRequestHeader("X-Fight",fights?"on":"off");}
  Task.Run(Run);
 }
 async Task Run(){
  try{
   ws.Options.SetRequestHeader("X-Role",host?"host":"guest");
   ws.Options.SetRequestHeader("X-Room",code);
   stop.CancelAfter(15000);
   await ws.ConnectAsync(endpoint,stop.Token);
   stop.CancelAfter(Timeout.Infinite);ready=true;
   var tx=Task.Run((Func<Task>)Send);var rx=Receive();
   await await Task.WhenAny(tx,rx);
  }catch(Exception e){if(!closed)error=e.GetBaseException().Message;}
  finally{Dispose();}
 }
 async Task Send(){
  byte[] batch=new byte[32768];
  while(!closed){
   int used=0;
   for(int i=0;i<100 && (i==0 || udp.Available>0);i++){
    IPEndPoint from=null;
    // Block for the first datagram, then drain the ready queue without a timer.
    var packet=udp.Receive(ref from);
    if(!IPAddress.IsLoopback(from.Address)||packet.Length==0||packet.Length>8192)continue;
    if(target==null)target=from;
    if(!from.Equals(target))continue;
    if(used+packet.Length+2>batch.Length)break;
    batch[used++]=(byte)(packet.Length>>8);batch[used++]=(byte)packet.Length;
    Buffer.BlockCopy(packet,0,batch,used,packet.Length);used+=packet.Length;
    if(used>24574)break;
   }
   if(used>0)await ws.SendAsync(new ArraySegment<byte>(batch,0,used),WebSocketMessageType.Binary,true,stop.Token);

  }
 }
 async Task Receive(){
  var data=new byte[32768];var packet=new byte[8192];
  while(!closed){
   int n=0;WebSocketReceiveResult result;
   do {
    if(n==data.Length)throw new InvalidDataException();
    result=await ws.ReceiveAsync(new ArraySegment<byte>(data,n,data.Length-n),stop.Token);
    if(result.MessageType==WebSocketMessageType.Close)return;
    n+=result.Count;
   }while(!result.EndOfMessage);
   if(result.MessageType==WebSocketMessageType.Text){paired=true;continue;}
   var dst=target;if(dst==null)continue;
   for(int i=0;i+2<=n;){
    int len=data[i]*256+data[i+1];i+=2;
    if(len<1||len>packet.Length||i+len>n)throw new InvalidDataException();
    Buffer.BlockCopy(data,i,packet,0,len);i+=len;
    udp.Send(packet,len,dst);
   }
  }
 }
 public void Dispose(){
  if(Interlocked.Exchange(ref disposed,1)!=0)return;
  closed=true;stop.Cancel();udp.Close();ws.Abort();ws.Dispose();
 }
}
