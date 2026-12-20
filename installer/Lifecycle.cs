using System;
using System.IO;
using System.Reflection;
using System.Linq;
class Lifecycle{
 static Type setup;
 static void Set(string key,object value){setup.GetField(key,BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,value);}
 static object Run(string key,params object[] args){return setup.GetMethod(key,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Static).Invoke(null,args);}
 static void Check(bool success,string label){if(!success)throw new Exception(label);Console.WriteLine(label);}
 static void Main(string[] args){
  var root=args[1];
  if(!root.StartsWith("/tmp/nm-")||File.Exists(root+"/Nailmates.restore"))throw new Exception("Use a fresh disposable copy.");
  setup=Assembly.LoadFrom(args[0]).GetType("Setup");
  var temp=Path.Combine(Path.GetTempPath(),"test-"+Guid.NewGuid());Directory.CreateDirectory(temp);
  Set("Home",temp);Set("Saves",temp);
  File.WriteAllText(temp+"/user1.dat","save fixture");
  var dir=root+"/hollow_knight_Data/Managed/";
  var mod=dir+"Mods/SharedBoss/SharedBoss.dll";
  Func<string,string> hash=p=>(string)Run("Hash",p);
  Func<string> tree=()=>String.Join("\n",Directory.GetFiles(dir,"*",SearchOption.AllDirectories).OrderBy(p=>p).Select(p=>System.Text.RegularExpressions.Regex.Replace(p,@"\.[0-9a-f]{32}\.bak$",".bak")+" "+hash(p)));
  string before=tree();
  bool progress=false;
  Set("Report",(Action<string,int>)((name,p)=>{if(p>0&&p<100)progress=true;}));
  Set("Inspect",true);Console.WriteLine(Run("Install",root));Set("Inspect",false);
  Check(tree()==before,"Diagnostic read-only");
  Console.WriteLine(Run("Install",root));
  Check(progress,"Intermediate progress");
  Check(File.ReadAllText(Directory.GetFiles(temp+"/Backups","user1.dat",SearchOption.AllDirectories).Single())=="save fixture","Save snapshot verified");
  var installed=tree();var date=File.GetLastWriteTimeUtc(mod);
  Console.WriteLine(Run("Install",root));Check(tree()==installed&&date==File.GetLastWriteTimeUtc(mod),"Repeat install");
  Check((bool)Run("Relay"),"Live relay health");
  string latest=(string)Run("Latest");Console.WriteLine("GitHub selection "+latest);
  Set("Selected","0.21.0");Run("Apply",root,true);Check(tree()!=installed,"Downgraded");
  Set("Selected",latest);Run("Apply",root,true);Check(tree()==installed,"Updated");
  Console.WriteLine(Run("Uninstall",root));Check(before==tree()&&!File.Exists(root+"/Nailmates.restore"),"Clean restore");
  Run("Install",root);Check(installed==tree(),"Reinstall verified");
  Run("Uninstall",root);Check(before==tree(),"Second restore");
  File.WriteAllText(temp+"/hollow_knight.exe","#!/bin/sh\ntouch launched\n");
  System.Diagnostics.Process.Start("chmod","+x "+temp+"/hollow_knight.exe").WaitForExit();
  Run("Launch",temp);System.Threading.Thread.Sleep(500);Check(File.Exists(temp+"/launched"),"Launch stub");
 }
}
