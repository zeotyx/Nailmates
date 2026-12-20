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
class Setup {
 static string Digest(byte[] bytes){
  using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();
 }
 static void Fetch(Dictionary<string,byte[]> files,string url,string expected,params string[] names){
  using(var client=new WebClient()){
   client.Headers[HttpRequestHeader.UserAgent]="Nailmates-Installer/0.21";
   var bytes=client.DownloadData(url);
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
 static Dictionary<string,byte[]> Payload(string[] names){
  ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
  var files=new Dictionary<string,byte[]>();
  using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("SharedBoss.dll"))
  using(var buffer=new MemoryStream()){input.CopyTo(buffer);files.Add("SharedBoss",buffer.ToArray());}
  Fetch(files,"https://github.com/hk-modding/api/releases/download/1.5.78.11833-77/moddingapi.v77.windows.zip","bc9f0db3d0916b05cd5a2420bb602fb1b239ce3ff6c289fd84bffb682fb8f1d6",Array.FindAll(names,n=>n!="HKMP"&&n!="HkmpPouch"&&n!="SharedBoss"));
  Fetch(files,"https://github.com/Extremelyd1/HKMP/releases/download/v2.4.3/HKMP.zip","1a31d197e4a843d012daabfa940298ac58f1502bda51e9611d875a8a62e70948","HKMP");
  Fetch(files,"https://github.com/PrashantMohta/HkmpPouch/releases/download/v2.0.0r/HkmpPouch.zip","654782b5ffb2a79eeb008d5e39d287b8e55addb9695e8aeb598efc828c2b9e42","HkmpPouch");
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
 public static void Install(string root) {
  if(!Valid(root))throw new Exception("Choose the folder containing hollow_knight.exe.");
  string dir=Path.Combine(root,"hollow_knight_Data","Managed");
  string version=Hash(Path.Combine(dir,"Assembly-CSharp.dll"));
  bool vanilla=version=="fcc01e0df1b841a8faf6b5e39f27030f63204ad02f430b3defa262134ae4e8a0";
  if(!vanilla && version!="5944411bd93830369390a4b51766ee68c4ab26195b299e25a07b5e7d0e00086d")
    throw new Exception("Missing or incompatible game. Select Hollow Knight 1.5.78.11833 for Windows, vanilla or Modding API 77. No files changed.");
  var names=new[]{"MMHOOK_Assembly-CSharp","MMHOOK_PlayMaker","Mono.Cecil","MonoMod.RuntimeDetour","MonoMod.Utils","Newtonsoft.Json","mscorlib","unityscenerepacker","Assembly-CSharp","HKMP","HkmpPouch","SharedBoss"};
  var undo=new System.Collections.Generic.Stack<Action>();
  string tag="."+Guid.NewGuid().ToString("N");
  foreach(string mod in new[]{"HKMP","HkmpPouch","SharedBoss"})
   if(File.Exists(Path.Combine(dir,"Mods","Disabled",mod,mod+".dll")))throw new Exception("Enable "+mod+" in Lumafly first to avoid duplicate copies.");
  var files=Payload(names);
  var installed=new Dictionary<string,string>();
  try {
   if(version!=Hash(Path.Combine(dir,"Assembly-CSharp.dll"))||System.Diagnostics.Process.GetProcessesByName("hollow_knight").Length>0)throw new Exception("Close the game and retry.");
   foreach(string name in names){
    bool mod=name=="HKMP"||name=="HkmpPouch"||name=="SharedBoss";
    var folder=mod?Path.Combine(dir,"Mods",name):dir;
    string dest=Path.Combine(folder,name+".dll");
    installed[dest]=Digest(files[name]);
    Directory.CreateDirectory(folder);
    string temp=dest+tag+".tmp",bak=dest+tag+".bak";
    try{
     using(var input=new MemoryStream(files[name]))
     using(var output=File.Open(temp,FileMode.CreateNew))input.CopyTo(output);
     if(Hash(temp)==Hash(dest))continue;
     if(File.Exists(dest)){
      File.Replace(temp,dest,bak);
      undo.Push(delegate{File.Copy(bak,dest,true);});
     }else{
      File.Move(temp,dest);
      undo.Push(delegate{File.Delete(dest);});
     }
    }finally{if(File.Exists(temp))File.Delete(temp);}
   }
   foreach(var file in installed)if(Hash(file.Key)!=file.Value)throw new IOException("Verification failed for "+file.Key);
  }catch(Exception e){
   bool restored=true;
   while(undo.Count>0)try{undo.Pop()();}catch{restored=false;}
   throw new Exception(e.Message+(restored?" Changes rolled back.":" Recovery incomplete. Keep the .bak files."));
  }
 }
 [STAThread] static void Main() {
  Application.EnableVisualStyles();
  var window=new Form{Text="Nailmates 0.21 • Experimental",ClientSize=new Size(420,174),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false};
  var button=new Button{Text="Install to Hollow Knight",Dock=DockStyle.Fill,Font=new Font("Segoe UI",13)};
  window.Padding=new Padding(24); window.Controls.Add(button);
  window.Controls.Add(new Label{Dock=DockStyle.Top,Height=54,Text="Hollow Knight 1.5.78.11833  •  Windows\nDownloads Modding API 77, HKMP and HkmpPouch."});
  button.Click+=async delegate {
   try {
    if(System.Diagnostics.Process.GetProcessesByName("hollow_knight").Length>0) throw new Exception("Close Hollow Knight and try again.");
    string dir=Find(); if(dir==null)return;
    button.Enabled=false;button.Text="Downloading and verifying…";
    await Task.Run(()=>Install(dir)); MessageBox.Show("Nailmates 0.21 installed. Pause to host or join. F12 opens Party and Room rules."); button.Enabled=true;window.Close();
   } catch(Exception e){button.Text="Retry installation";button.Enabled=true;MessageBox.Show(e.Message,"Nailmates");}
  };
  window.FormClosing+=delegate(object sender,FormClosingEventArgs e){if(!button.Enabled)e.Cancel=true;};
  Application.Run(window);
 }
}
