using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Threading.Tasks;
using UnityEngine;
public sealed partial class SharedBoss {
    [Serializable] sealed class Release27 {
        public string tag_name="";
        public bool prerelease=false,draft=false;
        public Asset27[] assets=null;
    }
    [Serializable] sealed class Asset27 { public string name="",digest=""; }
    volatile string update27="Stable releases only";
    volatile bool busy27,installed27;
    bool automatic27;
    string folder27;
    static readonly string[] optional27={"Lace.png","LittleGrimm.png","bg.png","bossbg.png","bossfg.png","fg.png","bossol.png","ol.png","mg.png"};
    static string AssetPath27(string name)=>Path.Combine(Application.dataPath,"Managed","Mods","SharedBoss","LocalArt",name);
    static bool HasArt27(string name)=>typeof(SharedBoss).Assembly.GetManifestResourceInfo(name)!=null||File.Exists(AssetPath27(name));
    static Stream Art27(string name)=>typeof(SharedBoss).Assembly.GetManifestResourceStream(name)??File.OpenRead(AssetPath27(name));
    void Init27(){
        folder27=Path.Combine(Application.dataPath,"Managed","Mods","SharedBoss");
        automatic27=PlayerPrefs.GetInt("nm27.update",0)==1;
        if(automatic27)Check27();
    }
    void Updates27(Func<float,float,float,float,Rect> r,float s){
        Label(r(215,92,495,36),"Nailmates    "+GetVersion(),22*s,Color.white);
        Label(r(215,140,495,36),update27,17*s,dyes[1]);
        if(Choice24(r(230,199,464,42),"Automatic updates    "+OnOff(automatic27),s)&&!busy27){
            automatic27=!automatic27;
            PlayerPrefs.SetInt("nm27.update",automatic27?1:0);PlayerPrefs.Save();
            if(automatic27)Check27();
        }
        if(Choice24(r(230,254,464,42),"Check and install update",s))Check27();
        Label(r(215,316,495,34),"Backs up this version before updating",16*s,dyes[1]);
        Label(r(215,350,495,34),"Restart the game to use the new version",16*s,dyes[1]);
    }
    static byte[] Read27(Stream source,int limit){
        using(var output=new MemoryStream()){
            var buf=new byte[32768];int n;
            while((n=source.Read(buf,0,buf.Length))>0){
                if(output.Length+n>limit)throw new IOException("Size limit exceeded");
                output.Write(buf,0,n);
            }
            return output.ToArray();
        }
    }
    static byte[] Fetch27(string url,int limit){
        var req=(HttpWebRequest)WebRequest.Create(url);
        req.UserAgent="Nailmates/0.32";req.Timeout=req.ReadWriteTimeout=20000;
        using(var response=req.GetResponse())
        using(var source=response.GetResponseStream()){
            if(response.ResponseUri.Scheme!="https")throw new IOException();
            return Read27(source,limit);
        }
    }
    static string Hash27(byte[] data){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","").ToLowerInvariant();
    }
    void Check27(){
        if(busy27||installed27)return;
        var current=GetVersion();
        string file=Path.Combine(folder27,"SharedBoss.dll");
        if(!File.Exists(file)||(!string.IsNullOrEmpty(typeof(SharedBoss).Assembly.Location)&&!string.Equals(Path.GetFullPath(typeof(SharedBoss).Assembly.Location),Path.GetFullPath(file),StringComparison.OrdinalIgnoreCase))){update27="Use the installer for this game folder";return;}
        busy27=true;update27="Checking GitHub...";
        Task.Run(()=>{
            string temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
            try{
                var raw=Fetch27("https://api.github.com/repos/zeotyx/Nailmates/releases/latest",1048576);
                var release=JsonUtility.FromJson<Release27>(System.Text.Encoding.UTF8.GetString(raw));
                if(release==null||release.draft||release.prerelease||!release.tag_name.StartsWith("v")||
                    !Version.TryParse(release.tag_name.Substring(1),out var version)||version.ToString(3)!=release.tag_name.Substring(1))throw new IOException();
                if(version<=new Version(current)){update27="No newer stable release";return;}
                if(version.Major!=0||version.Minor!=32){update27="Use the installer for "+version;return;}
                string zip="Nailmates-"+version+".zip";
                var asset=Array.Find(release.assets,a=>a.name==zip);
                if(asset==null||asset.digest.Length!=71)throw new IOException();
                var archive=Fetch27("https://github.com/zeotyx/Nailmates/releases/download/v"+version+"/"+zip,67108864);
                if("sha256:"+Hash27(archive)!=asset.digest)throw new IOException();
                using(var z=new ZipArchive(new MemoryStream(archive),ZipArchiveMode.Read)){
                    var entry=z.GetEntry("SharedBoss/SharedBoss.dll");
                    using(var input=entry.Open())File.WriteAllBytes(temp,Read27(input,50331648));
                }
                if(System.Reflection.AssemblyName.GetAssemblyName(temp).Name!="SharedBoss")throw new IOException();
                foreach(string name in optional27){
                    using(var stream=typeof(SharedBoss).Assembly.GetManifestResourceStream(name)){
                        if(stream==null)continue;
                        var path=Path.Combine(folder27,"LocalArt",name);
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                        var data=Read27(stream,33554432);
                        if(!File.Exists(path))File.WriteAllBytes(path,data);
                        if(Hash27(File.ReadAllBytes(path))!=Hash27(data))throw new IOException();
                    }
                }
                string backup=file+"."+current+"."+DateTime.UtcNow.Ticks+".bak";
                File.Copy(file,backup,false);
                if(Hash27(File.ReadAllBytes(file))!=Hash27(File.ReadAllBytes(backup)))throw new IOException();
                File.Replace(temp,file,null);
                installed27=true;update27="Restart for "+version;
            }catch(Exception){update27="Update unavailable   /   Keep this version";}
            finally{try{if(File.Exists(temp))File.Delete(temp);}catch(Exception){}busy27=false;}
        });
    }
}
