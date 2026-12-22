using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;
public sealed partial class SharedBoss {
    bool menu24,loading24;
    string message24="";
    int selected24;
    static string Digest24(string file){
        using(var sha=SHA256.Create())using(var stream=File.OpenRead(file))
            return Convert.ToBase64String(sha.ComputeHash(stream));
    }
    static string Side24(string file)=>Path.ChangeExtension(file,"modded.json");
    static string Fingerprint24(string file)=>Digest24(file)+" "+(File.Exists(Side24(file))?Digest24(Side24(file)):"-");
    static bool Verified24(string file){
        try{return File.Exists(file)&&File.Exists(file+".ok")&&File.ReadAllText(file+".ok")==Fingerprint24(file);}
        catch(IOException){return false;}
    }
    static void CopyFiles24(string from,string to){
        if(File.Exists(to)||File.Exists(Side24(to)))throw new IOException("Destination occupied");
        string before=Fingerprint24(from);
        if(File.Exists(Side24(from)))File.Copy(Side24(from),Side24(to));
        File.Copy(from,to);
        if(Fingerprint24(to)!=before)throw new IOException("Campaign copy did not verify");
    }
    void SnapshotFiles24(int slot,string id){
        string path=Path.Combine(Folder22(slot),id+".dat");
        CopyFiles24(Slot22(slot),path);
        File.WriteAllText(path+".ok",Fingerprint24(path));
        if(!Verified24(path))throw new IOException("Checkpoint did not verify");
        foreach(var old in Directory.GetFiles(Folder22(slot),"*.dat").Where(Verified24).OrderByDescending(x=>x,StringComparer.Ordinal).Skip(5).ToArray()){
            File.Delete(old+".ok");File.Delete(old);File.Delete(Side24(old));
        }
    }
    void Archive24(int slot){
        if(slot<1||slot>4||!Directory.Exists(Folder22(slot)))return;
        Directory.Move(Folder22(slot),Folder22(slot)+"-retired-"+Guid.NewGuid().ToString("N"));
        if(slot==Current22)Load24(0);
    }
    void Fail24(string reason){loading24=false;menu24=true;message24=reason;}
    void Launch24(int slot){
        if(loading24||slot<1||slot>4||!File.Exists(Name22(slot)))return;
        loading24=true;message24="Checking campaign...";
        if(!File.Exists(Slot22(slot))||new FileInfo(Slot22(slot)).Length==0){Recover24(slot);return;}
        GameManager.instance.LoadGame(slot,ok=>{
            if(!ok){Recover24(slot);return;}
            Continue24(slot);
        });
    }
    void Continue24(int slot){
        Resume22(slot);starterSlot32=slot;menu24=false;loading24=false;message24="";
        GameManager.instance.ContinueGame();
    }
    void Recover24(int slot){
        try{
            var backups=Directory.GetFiles(Folder22(slot),"*.dat").Where(Verified24).OrderByDescending(x=>x,StringComparer.Ordinal).ToArray();
            if(backups.Length==0){Fail24("No verified checkpoint. Files left untouched.");return;}
            var dest=Slot22(slot);
            string archive=Path.Combine(Folder22(slot),"recovery-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(archive);
            foreach(string path in new[]{dest,Side24(dest)})if(File.Exists(path))File.Copy(path,Path.Combine(archive,Path.GetFileName(path)));
            TryBackup24(slot,backups,0,archive);
        }catch(Exception e){LogError(e.Message);Fail24("Recovery stopped. Check storage and backups.");}
    }
    void TryBackup24(int slot,string[] backups,int index,string archive){
        string dest=Slot22(slot);
        try{
            if(index==backups.Length){
                RestoreOriginal24(dest,archive);Fail24("No readable checkpoint. Original preserved.");return;
            }
            string from=backups[index];
            message24="Recovering checkpoint "+(index+1);
            if(!Verified24(from))throw new IOException("Checkpoint changed");
            File.Copy(from,dest,true);
            if(File.Exists(Side24(from)))File.Copy(Side24(from),Side24(dest),true);
            else File.Delete(Side24(dest));
            if(!Verified24(from)||Fingerprint24(from)!=Fingerprint24(dest))throw new IOException("Restore mismatch");
            GameManager.instance.LoadGame(slot,ok=>{
                if(!ok){TryBackup24(slot,backups,index+1,archive);return;}
                Continue24(slot);Tell("Recovered checkpoint "+Path.GetFileNameWithoutExtension(from));
            });
        }catch(Exception e){
            LogError(e.Message);
            try{RestoreOriginal24(dest,archive);}catch(IOException err){LogError(err.Message);}
            Fail24("Recovery stopped. Original archived in campaign folder.");
        }
    }
    static void RestoreOriginal24(string dest,string archive){
        foreach(string path in new[]{dest,Side24(dest)}){
            string old=Path.Combine(archive,Path.GetFileName(path));
            if(File.Exists(old))File.Copy(old,path,true);else File.Delete(path);
        }
    }
    readonly string[] names24=new string[5];
    readonly string[] summaries25=new string[5],looks25=new string[5];
    int preview25;
    void Open24(){
        preview25=0;press26=false;focus26=0;
        menu24=true;message24="";
        for(int n=1;n<=4;n++){
            summaries25[n]=looks25[n]="";
            if(File.Exists(PairPath24(n))){
                var ids=File.ReadAllLines(PairPath24(n));
                if(ids.Length==2&&Identity24(ids[0])){
                    string key="nm25."+ids[0]+".";
                    summaries25[n]=PlayerPrefs.GetString(key+"partner","Partner")+"    "+
                        PlayerPrefs.GetInt(key+"time")/60+" min    "+PlayerPrefs.GetInt(key+"areas")+" rooms    "+
                        PlayerPrefs.GetInt(key+"wins")+" wins";
                    looks25[n]=PlayerPrefs.GetString(key+"looks","")+(PlayerPrefs.HasKey(key+"completion")?"    /    "+PlayerPrefs.GetInt(key+"completion")+"% complete":"");
                }
            }
            names24[n]="";
            if(File.Exists(Name22(n)))using(var r=File.OpenText(Name22(n)))names24[n]=Plain(r.ReadLine(),22);
        }
    }
    void New24(int source){
        if(loading24||!File.Exists(Slot22(source))||File.Exists(Name22(source)))return;
        int n=Free22();
        if(n==0){Fail24("Keep one empty save slot for your campaign.");return;}
        loading24=true;
        GameManager.instance.GetSaveStatsForSlot(source,stats=>{
            if(stats==null||stats.permadeathMode!=0||stats.bossRushMode){Fail24("Choose a normal adventure save.");return;}
            try{
                if(Directory.Exists(Folder22(n))||File.Exists(Slot22(n)))throw new IOException("Slot occupied");
                Directory.CreateDirectory(Folder22(n));
                CopyFiles24(Slot22(source),Slot22(n));
                SnapshotFiles24(n,Stamp24());
                File.WriteAllLines(Name22(n),new[]{"Our journey "+n,"",Rules()});
                loading24=false;Open24();message24="Created slot "+n+". Choose it to play.";
            }catch(Exception e){LogError(e.Message);Fail24("Copy stopped. Your source save is unchanged.");}
        });
    }
    void Ornament261(Vector2 c,float s){
            foreach(int d in new[]{-1,1}){
                Vector2 P(float x,float h)=>c+new Vector2(d*x,h)*s;
                Stroke(P(9,0),P(166,0),s,dyes[1]);
                foreach(int v in new[]{-1,1}){
                    Stroke(P(0,7*v),P(8,0),1.6f*s,Color.white);
                    var last=P(8,0);
                    for(int i=1;i<=26;i++){
                        float t=i/26f;
                        var pt=P(8+t*52,v*Mathf.Sin(t*Mathf.PI)*5*(1-t));
                        Stroke(last,pt,(2-t)*s,Color.white);last=pt;
                    }
                }
            }
    }
    bool Choice24(Rect r,string text,float s){
        bool hover=pad26?focus26==count26:r.Contains(Event.current.mousePosition);
        Label(new Rect(r.x+24*s,r.y,r.width-48*s,r.height),text,(hover?22:21)*s,hover?Color.white:new Color(.89f,.92f,.97f));
        if(hover){
            foreach(int d in new[]{-1,1}){
                float span=0;foreach(char ch in text)span+=Advance(ch);
                float edge=Mathf.Min(r.width*.5f-11*s,(span*(book?1.06f:1f)+span*.15f*text22)*12*s+25*s);
                Vector2 c=r.center+Vector2.right*d*edge;
                Vector2 tip=c-Vector2.right*d*10*s;
                for(int j=-1;j<=1;j++)Stroke(tip,c+new Vector2(6*d,j*5)*s,1.3f*s,Color.white);
            }
        }
        return PadButton26(r,false)||GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    bool Title24(){
        if(Room22!="Menu_Title"){menu24=false;selected24=0;return false;}
        if(!UIManager.instance||UIManager.instance.menuState!=GlobalEnums.MainMenuState.MAIN_MENU)return true;
        float s=Mathf.Min(Screen.width/860f,Screen.height/540f,1.55f);
        GUI.depth=-200;
        TitleButtons261();if(!menu24)return true;
        Rect R(float x,float y,float w,float h)=>new Rect((Screen.width-510*s)/2+x*s,(Screen.height-450*s)/2+y*s,w*s,h*s);
        var tint=GUI.color;
        GUI.color=new Color(.008f,.016f,.035f,.88f);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
        GUI.color=tint;Lights27(s);
        foreach(float y in new[]{18f,425f}){
            var c=R(255,y,0,0).center;
            Ornament261(c,s);
        }
        Label(R(25,28,460,38),"Hallownest",30*s,Color.white);
        Label(R(26,69,458,28),"Choose a shared journey",16*s,dyes[1]);
        if(preview25!=0){
            int slot=preview25;
            Label(R(25,114,460,40),names24[slot],23*s,Color.white);
            Label(R(22,169,466,36),summaries25[slot],18*s,dyes[1]);
            Label(R(22,216,466,36),looks25[slot],17*s,Color.white);
            if(Choice24(R(55,276,400,48),"Open lobby",s)&&!loading24)Launch24(slot);
            if(!loading24&&message24==""&&!File.Exists(Path.Combine(Folder22(slot),"trial"))){
                if(Choice24(R(55,326,400,38),"Copy to a free challenge slot",s*.8f))Copy29(slot);
            }else Label(R(26,326,458,36),message24,15*s,dyes[1]);
            if(Choice24(R(130,369,250,42),"Back",s*.86f)&&!loading24)preview25=0;
            return true;
        }
        for(int i=1;i<=4;i++){
            int y=106+(i-1)*53;
            bool exists=File.Exists(Slot22(i)),campaign=names24[i]!="";
            if(!campaign&&!exists){Label(R(50,y,410,44),"Slot "+i+"    Empty",16*s,dyes[1]);continue;}
            string text=campaign?"Continue    "+names24[i]:selected24==i?"Confirm copy":"Copy solo save";
            if(Choice24(R(38,y,434,45),"Slot "+i+"    "+text,.88f*s)&&!loading24){
                if(campaign){focus26=0;message24="";preview25=i;if(summaries25[i]=="")summaries25[i]="Waiting for a partner";}
                else if(selected24==i){selected24=0;New24(i);}
                else{selected24=i;message24="Creates a separate slot. Solo save stays intact.";}
            }
        }
        Label(R(26,322,458,38),message24==""?"Choose a journey to host or join":message24,16*s,dyes[1]);
        if(Choice24(R(130,369,250,42),"Back",s*.86f)&&!loading24){menu24=false;selected24=0;}
        return true;
    }
}
