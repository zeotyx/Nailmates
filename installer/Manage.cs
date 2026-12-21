using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Net;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Diagnostics;

[assembly: System.Reflection.AssemblyTitle("Nailmates Installer")]
[assembly: System.Reflection.AssemblyDescription("Hollow Knight multiplayer mod installer")]
[assembly: System.Reflection.AssemblyCompany("zeotyx")]
[assembly: System.Reflection.AssemblyProduct("Nailmates")]
[assembly: System.Reflection.AssemblyCopyright("Copyright 2026 zeotyx and respective contributors.")]
[assembly: System.Reflection.AssemblyVersion(Setup.Current + ".0")]
[assembly: System.Reflection.AssemblyFileVersion(Setup.Current + ".0")]
[assembly: System.Reflection.AssemblyInformationalVersion(Setup.Current)]

partial class Setup {
 internal const string Current="0.26.0";
 static string Selected=Current;
 static bool Inspect;
 static Action<string,int> Report=delegate{};
 static string Saves=Path.GetFullPath(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"..","LocalLow","Team Cherry","Hollow Knight"));
 static string Home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Nailmates");
 static void Snapshot(){
  if(!Directory.Exists(Saves))return;
  var folder=Path.Combine(Home,"Backups",DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
  foreach(var file in Directory.GetFiles(Saves,"user*.dat*")){
   Directory.CreateDirectory(folder);
   var dest=Path.Combine(folder,Path.GetFileName(file));
   File.Copy(file,dest);
   if(Hash(dest)!=Hash(file))throw new IOException("Save backup failed.");
  }
 }
 static string Manifest(string root){return Path.Combine(root,"Nailmates.restore");}
 static Dictionary<string,string[]> ReadRecord(string root){
  var record=new Dictionary<string,string[]>();
  if(File.Exists(Manifest(root)))foreach(var line in File.ReadAllLines(Manifest(root))){
   var a=line.Split('|');
   if(a.Length!=4||(!Pinned.ContainsKey(a[0])&&a[0]!="SharedBoss")||!Regex.IsMatch(a[2],@"^\.[a-f0-9]{32}$")||
    !Regex.IsMatch(a[3],"^[0-9a-f]{64}$")||(a[1]!=""&&!Regex.IsMatch(a[1],"^[0-9a-f]{64}$")))throw new IOException("Invalid restore record.");
   record.Add(a[0],a);
  }
  return record;
 }
 static void SaveRecord(string root,Dictionary<string,string[]> record){
  var path=Manifest(root);var tmp=path+"."+Guid.NewGuid();
  File.WriteAllLines(tmp,record.Values.Select(a=>String.Join("|",a)));
  if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
 }
 public static string Uninstall(string root){
  if(!Valid(root)||Process.GetProcessesByName("hollow_knight").Length>0)throw new IOException("Close the game and check the folder.");
  var record=ReadRecord(root);
  if(record.Count==0)throw new IOException("No restore record. For legacy installs, manually remove SharedBoss only.");
  var dir=Path.Combine(root,"hollow_knight_Data","Managed");
  Scan(dir);
  if(record.ContainsKey("Assembly-CSharp")&&Directory.Exists(Path.Combine(dir,"Mods"))&&
    Directory.GetFiles(Path.Combine(dir,"Mods"),"*",SearchOption.AllDirectories).Any(p=>p.EndsWith(".dll",StringComparison.OrdinalIgnoreCase)&&!Mods.Any(m=>Destination(dir,m)==p)))
    throw new IOException("Other mods may require the API. Move them outside Mods before restoring the game.");
  foreach(var a in record.Values){
   var dest=Destination(dir,a[0]);
   if((File.Exists(dest)&&Hash(dest)!=a[3])||(a[1]!=""&&Hash(dest+a[2]+".bak")!=a[1]))throw new IOException("Changed file or missing backup: "+dest);
  }
  var undo=new Stack<Action>();
  var garbage=new List<string>();
  try{
   foreach(var a in record.Values){
    var dest=Destination(dir,a[0]);var original=dest+a[2]+".bak";
    if(File.Exists(dest)){
     var temp=dest+"."+Guid.NewGuid();
     File.Move(dest,temp);undo.Push(()=>File.Move(temp,dest));garbage.Add(temp);
    }
    if(a[1]!=""){
     File.Move(original,dest);undo.Push(()=>File.Move(dest,original));
    }
    if(Hash(dest)!=a[1])throw new IOException("Restore failed: "+dest);
   }
   File.Delete(Manifest(root));
  }catch{while(undo.Count>0)undo.Pop()();throw;}
  foreach(var p in garbage)File.Delete(p);
  foreach(var m in Mods.Concat(new[]{""})){
   var path=Path.Combine(dir,"Mods",m);
   if(Directory.Exists(path)&&!Directory.EnumerateFileSystemEntries(path).Any())Directory.Delete(path);
  }
  return "Original files restored. Save backups retained.";
 }
 static byte[] Download(WebClient client,string url,string label){
  using(var stream=client.OpenRead(url))using(var buffer=new MemoryStream()){
   long length;long.TryParse(client.ResponseHeaders["Content-Length"],out length);
   int n,prev=-1;var chunk=new byte[65536];
   while((n=stream.Read(chunk,0,chunk.Length))>0){
    buffer.Write(chunk,0,n);
    if(buffer.Length>67108864)throw new IOException("Download too large.");
    int percent=length>0?(int)Math.Min(100,buffer.Length*100/length):0;
    if(prev!=percent)Report(label,prev=percent);
   }
   return buffer.ToArray();
  }
 }
 static WebClient Client(){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  var c=new WebClient();c.Headers["User-Agent"]="Nailmates/"+Current;return c;
 }
 static bool Relay(){
  using(var c=Client())return c.DownloadString("https://nailmates-public-rooms.noskinjebest.workers.dev/health").Contains("Nailmates");
 }
#if !STORE
 static Dictionary<string,string> Versions=new Dictionary<string,string>{{"0.21.0","d5b41518c3fbf5ed22750f1251882d315390a1b4f105794b2cb3646f4b99eb40"},{Current,""}};
 static string Latest(){
  using(var c=Client()){
   dynamic data=new JavaScriptSerializer().DeserializeObject(c.DownloadString("https://api.github.com/repos/zeotyx/Nailmates/releases"));
   foreach(dynamic item in data){
    string tag=item["tag_name"];
    if(!Regex.IsMatch(tag,@"^v0\.26\.[0-9]{1,5}$"))continue;
    var ver=tag.Substring(1);
    foreach(dynamic asset in item["assets"]){
     if(asset["name"]!="Nailmates-"+ver+".zip"||!asset.ContainsKey("digest"))continue;
     string digest=asset["digest"]??"";
     if(!Versions.ContainsKey(ver)&&Regex.IsMatch(digest,"^sha256:[0-9a-f]{64}$"))Versions.Add(ver,digest.Substring(7));
    }
   }
  }
  return Versions.Keys.OrderByDescending(x=>new Version(x)).First();
 }
 static Dictionary<string,byte[]> cache=new Dictionary<string,byte[]>();
 static byte[] ReleaseBytes(){
  if(cache.ContainsKey(Selected))return cache[Selected];
  using(var c=Client()){
   var data=Download(c,"https://github.com/zeotyx/Nailmates/releases/download/v"+Selected+"/Nailmates-"+Selected+".zip","Nailmates "+Selected);
   if(Digest(data)!=Versions[Selected])throw new IOException("Release checksum mismatch.");
   using(var zip=new ZipArchive(new MemoryStream(data),ZipArchiveMode.Read)){
    var entry=zip.GetEntry("SharedBoss/SharedBoss.dll");
    if(entry==null||entry.Length>16777216)throw new IOException("Invalid release.");
    using(var s=entry.Open())using(var b=new MemoryStream()){s.CopyTo(b);return cache[Selected]=b.ToArray();}
   }
  }
 }
#endif
 static void Launch(string root){
  if(!Valid(root))throw new IOException("Game not found.");
  Process.Start(new ProcessStartInfo(Path.Combine(root,"hollow_knight.exe")){WorkingDirectory=root,UseShellExecute=false});
 }
}
