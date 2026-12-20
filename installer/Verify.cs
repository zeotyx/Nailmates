using System;
using System.IO;
using System.Reflection;
using System.Linq;
class Verify {
 static void Main(string[] args){
 var install=Assembly.LoadFrom("build/Nailmates-Setup-0.21.0.exe").GetType("Setup").GetMethod("Install");
 string root=Path.Combine(Path.GetTempPath(),"nm-check-"+Guid.NewGuid());
 string d=root+"/hollow_knight_Data/Managed/";
 Directory.CreateDirectory(d);
 try{
 File.WriteAllText(root+"/hollow_knight.exe","");
 Action run=()=>install.Invoke(null,new object[]{root});
 Action<string> fails=expected=>{try{run();throw new Exception("Expected refusal");}catch(TargetInvocationException ex){if(!ex.InnerException.Message.Contains(expected))throw;}};
 fails("incompatible");Console.WriteLine("Incompatible game refused");
 var asm=d+"Assembly-CSharp.dll";
 File.Copy(args[0],asm);
 Directory.CreateDirectory(d+"Mods");File.WriteAllText(d+"Mods/HKMP","");
 fails("rolled back");
 if(!File.ReadAllBytes(asm).SequenceEqual(File.ReadAllBytes(args[0])))throw new Exception("Rollback failed");
 Console.WriteLine("Forced failure rolled back");
 File.Delete(d+"Mods/HKMP");run();
 Action verify=()=>{
 var files=Directory.GetFiles(d,"*.dll",SearchOption.AllDirectories);
 if(files.Length!=12)throw new Exception("Count "+files.Length);
 foreach(var path in files){
 var name=Path.GetFileName(path);
 var source=name=="SharedBoss.dll"?"build/SharedBoss/SharedBoss.dll":Path.Combine(args[1],name);
 if(!File.ReadAllBytes(path).SequenceEqual(File.ReadAllBytes(source)))throw new Exception(name);}
 };
 verify();Console.WriteLine("Clean install matched all 12 reference DLLs");
 File.WriteAllText(d+"Mods/SharedBoss/SharedBoss.dll","old");
 run();verify();
 if(!Directory.GetFiles(d+"Mods/SharedBoss","*.bak").Any(x=>File.ReadAllText(x)=="old"))throw new Exception("Backup failed");
 Console.WriteLine("Repair and backup passed");
 }finally{Directory.Delete(root,true);}
 }
}
