using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.Net;
using System.IO.Compression;
using System.Collections.Generic;
using System.Threading.Tasks;
partial class Setup {
 static string Digest(byte[] bytes){
  using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
 }
 static void Fetch(Dictionary<string,byte[]> files,string url,string expected,params string[] names){
  using(var client=new WebClient()){
   client.Headers[HttpRequestHeader.UserAgent]="Nailmates-Installer/0.26";
   var bytes=Download(client,url,names[0]);
   if(Digest(bytes)!=expected)throw new InvalidDataException("Download verification failed for "+names[0]+". No game files changed.");
   using(var zip=new ZipArchive(new MemoryStream(bytes),ZipArchiveMode.Read)){
    foreach(var name in names){
     var entry=zip.GetEntry(name+".dll");
     if(entry==null||entry.Length==0)throw new InvalidDataException("Missing dependency "+name);
     using(var stream=entry.Open())using(var buffer=new MemoryStream()){stream.CopyTo(buffer);files.Add(name,buffer.ToArray());}
    }
   }
  }
 }
 static readonly Dictionary<string,string> Pinned=new Dictionary<string,string>{
   {"Assembly-CSharp","5944411bd93830369390a4b51766ee68c4ab26195b299e25a07b5e7d0e00086d"},
   {"HKMP","bccf6a881c940a028087b9e2bc6ef71a65d5b1ca12664b86dbac103c3822f174"},
   {"HkmpPouch","74d985391cc951a4ad848d77ebb3fe122f46743014dfe3214bee00f10fb61248"},
   {"MMHOOK_Assembly-CSharp","8f88e808f31e6cf05c17b0d34fbecf33eee14a2c977a33239a86be61f9408222"},
   {"MMHOOK_PlayMaker","d012e32231075b69815168578dc56083ea75ca622ea20a4ee52a2bac88a68b4b"},
   {"Mono.Cecil","96fa99d63cd84b76eb37505afc603d404e12fd5cb27e8caa1581aad97b74ae69"},
   {"MonoMod.RuntimeDetour","eb9675467415eee630deaaab6564cd8cf21a8b560cfc831d212b869d74f3732f"},
   {"MonoMod.Utils","0dbf037994d4b3876fd2653b04807947f7898b479365c74de8b183d15489d1fe"},
   {"Newtonsoft.Json","22c023edcb9735956886d5b7227cfe6570da37611e367e23cb1bc64ce7537d99"},
   {"mscorlib","356e3b1f103313773263feb40e505403bf93f17a86d646d395717f19399ab819"},
   {"unityscenerepacker","12d8eb22befe001f8a92e1df05af5db25efa9b4d95345e8e12615feba4a6b004"},
 };
 static readonly string[] Mods={"HKMP","HkmpPouch","SharedBoss"};
 static bool IsMod(string name){return Array.IndexOf(Mods,name)>=0;}
 static string Destination(string dir,string name){
  return Path.Combine(IsMod(name)?Path.Combine(dir,"Mods",name):dir,name+".dll");
 }
 static void Scan(string dir){
  var mods=Path.Combine(dir,"Mods");
  if(!Directory.Exists(mods))return;
  var pending=new Stack<string>();pending.Push(mods);
  while(pending.Count>0){
   var folder=pending.Pop();
   if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)
    throw new IOException("Cannot check linked mod folder. Inspect it before installing: "+folder);
   foreach(var sub in Directory.GetDirectories(folder))pending.Push(sub);
   foreach(var path in Directory.GetFiles(folder)){
    if(!path.EndsWith(".dll",StringComparison.OrdinalIgnoreCase))continue;
    var file=Path.GetFileNameWithoutExtension(path);
    string id=file;
    try{id=AssemblyName.GetAssemblyName(path).Name;}catch(BadImageFormatException){}
    foreach(var mod in Mods){
     if(!String.Equals(file,mod,StringComparison.OrdinalIgnoreCase)&&!String.Equals(id,mod,StringComparison.OrdinalIgnoreCase)
      &&!(mod=="SharedBoss"&&(String.Equals(file,"Nailmates",StringComparison.OrdinalIgnoreCase)||String.Equals(id,"Nailmates",StringComparison.OrdinalIgnoreCase))))continue;
     if(!String.Equals(Path.GetFullPath(path),Path.GetFullPath(Destination(dir,mod)),StringComparison.OrdinalIgnoreCase))
      throw new IOException("Extra or disabled copy of "+mod+" found. Enable it in its usual folder or move it outside Mods before retrying. No changes made.\n"+path);
    }
   }
  }
 }
 static Dictionary<string,byte[]> Payload(string[] names,HashSet<string> needed){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  var files=new Dictionary<string,byte[]>();
  using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("SharedBoss.dll"))
  using(var buffer=new MemoryStream()){input.CopyTo(buffer);files.Add("SharedBoss",buffer.ToArray());}
#if !STORE
  if(Selected!=Current)files["SharedBoss"]=ReleaseBytes();
#endif
  if(needed.Overlaps(Array.FindAll(names,n=>!IsMod(n))))Fetch(files,"https://github.com/hk-modding/api/releases/download/1.5.78.11833-77/moddingapi.v77.windows.zip","bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6",Array.FindAll(names,n=>n!="HKMP"&&n!="HkmpPouch"&&n!="SharedBoss"));
  if(needed.Contains("HKMP"))Fetch(files,"https://github.com/Extremelyd1/HKMP/releases/download/v2.4.3/HKMP.zip","1a31d197e4a843d012daabfa940298ac58f1502bda51e9611d875a8a62e70948","HKMP");
  if(needed.Contains("HkmpPouch"))Fetch(files,"https://github.com/PrashantMohta/HkmpPouch/releases/download/v2.0.0r/HkmpPouch.zip","654782b5ffb2a79eeb008d5e39d287b8e55addb9695e8aeb598efc828c2b9e42","HkmpPouch");
  return files;
 }

 static string Game(string root) { return Path.Combine(root,"steamapps","common","Hollow Knight"); }
 static bool Valid(string dir) { return File.Exists(Path.Combine(dir,"hollow_knight.exe")); }
 static string Find() {
  string steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
  if(Valid(Game(steam))) return Game(steam);
  string vdf=Path.Combine(steam,"steamapps","libraryfolders.vdf");
  if(File.Exists(vdf)) foreach(string line in File.ReadLines(vdf)) {
   string[] parts=line.Split('"');
   if(parts.Length>3 && parts[1]=="path") {
    string game=Game(parts[3].Replace(@"\\",@"\"));
    if(Valid(game)) return game;
   }
  }
  using(var picker=new FolderBrowserDialog{Description="Choose the Hollow Knight folder containing hollow_knight.exe"})
   return picker.ShowDialog()==DialogResult.OK?picker.SelectedPath:null;
 }
 static string Hash(string path) {
  if(!File.Exists(path))return "";
  using(var sha=SHA256.Create())using(var f=File.OpenRead(path))return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant();
 }
 public static string Install(string root){return Apply(root,false);}
 public static string Apply(string root,bool replace) {
  if(!Valid(root))throw new Exception("Choose the folder containing hollow_knight.exe.");
  string dir=Path.Combine(root,"hollow_knight_Data","Managed");
  string version=Hash(Path.Combine(dir,"Assembly-CSharp.dll"));
  bool vanilla=version=="fcc01e0df1b841a8faf6b5e39f27030f63204ad02f430b3defa262134ae4e8a0";
  if(!vanilla && version!="5944411bd93830369390a4b51766ee68c4ab26195b299e25a07b5e7d0e00086d")
    throw new WrongVersion("Missing or incompatible game. Select Hollow Knight 1.5.78.11833 for Windows, vanilla or Modding API 77. No files changed.");
  var names=new[]{"MMHOOK_Assembly-CSharp","MMHOOK_PlayMaker","Mono.Cecil","MonoMod.RuntimeDetour","MonoMod.Utils","Newtonsoft.Json","mscorlib","unityscenerepacker","Assembly-CSharp","HKMP","HkmpPouch","SharedBoss"};
  var undo=new System.Collections.Generic.Stack<Action>();
  string tag="."+Guid.NewGuid().ToString("N");
  Scan(dir);
  var expected=new Dictionary<string,string>(Pinned);
  var embedded=Payload(names,new HashSet<string>());
  expected["SharedBoss"]=Digest(embedded["SharedBoss"]);
  var needed=new HashSet<string>();
  var prior=new Dictionary<string,string>();
  var conflicts=new List<string>();
  foreach(var name in names){
   var path=Destination(dir,name);
   var hash=prior[name]=Hash(path);
   if(hash==expected[name])continue;
   needed.Add(name);
   if(File.Exists(path)&&(IsMod(name)||!vanilla))conflicts.Add(name);
  }
  if(Inspect)return "Game 1.5.78.11833 • "+(12-needed.Count)+"/12 verified. Missing or different: "+(needed.Count==0?"none":String.Join(", ",needed));
  if(conflicts.Count>0&&!replace)throw new Conflict("Different versions or damaged files found: "+String.Join(", ",conflicts)+".\n\nBack up and replace these files with the supported versions? This can change compatibility with other mods.");
  if(needed.Count==0)return "Nailmates and all dependencies are already installed and verified. No changes needed.";
  var files=Payload(names,needed);
  Scan(dir);
  foreach(var name in names)if(Hash(Destination(dir,name))!=prior[name])throw new IOException("Game files changed during setup. Retry after closing other installers.");
  var record=ReadRecord(root);
  var garbage=new List<string>();
  try {
   if(version!=Hash(Path.Combine(dir,"Assembly-CSharp.dll"))||System.Diagnostics.Process.GetProcessesByName("hollow_knight").Length>0)throw new Exception("Close the game and retry.");
   Report("Backing up saves",0);
   Snapshot();
   int written=0;
   foreach(string name in names){
    bool mod=name=="HKMP"||name=="HkmpPouch"||name=="SharedBoss";
    var folder=mod?Path.Combine(dir,"Mods",name):dir;
    string dest=Path.Combine(folder,name+".dll");
    if(!needed.Contains(name))continue;
    if(Digest(files[name])!=expected[name])throw new IOException("Unexpected dependency: "+name);
    Report(name,100*written++/needed.Count);
    Directory.CreateDirectory(folder);
    string temp=dest+tag+".tmp",bak=dest+tag+".bak";
    try{
     using(var input=new MemoryStream(files[name]))
     using(var output=File.Open(temp,FileMode.CreateNew))input.CopyTo(output);
     if(Hash(temp)==Hash(dest))continue;
     if(File.Exists(dest)){
      File.Replace(temp,dest,bak);
      undo.Push(delegate{File.Copy(bak,dest,true);File.Delete(bak);});
     }else{
      File.Move(temp,dest);
      undo.Push(delegate{File.Delete(dest);});
     }
     if(!record.ContainsKey(name))record[name]=new[]{name,prior[name],tag,""};
     else if(prior[name]==record[name][3])garbage.Add(bak);
     record[name][3]=expected[name];
    }finally{if(File.Exists(temp))File.Delete(temp);}
   }
   foreach(var name in names)if(Hash(Destination(dir,name))!=expected[name])throw new IOException("Verification failed for "+name);
   SaveRecord(root,record);
   foreach(var path in garbage)try{File.Delete(path);}catch{}
   return "Nailmates installed. All 12 files verified. Pause to host or join. F12 opens Party and Room rules.";
  }catch(Exception e){
   bool restored=true;
   while(undo.Count>0)try{undo.Pop()();}catch{restored=false;}
   throw new Exception(e.Message+(restored?" Changes rolled back.":" Recovery incomplete. Keep the .bak files."));
  }
 }
 class Conflict:Exception{public Conflict(string reason):base(reason){}}
 class WrongVersion:Exception{public WrongVersion(string reason):base(reason){}}
 static void Steam(){
  System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("steam://gameproperties/367520/betas"){UseShellExecute=true});
 }
}
