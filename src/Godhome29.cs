using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public sealed partial class SharedBoss {
    const string Hall29="GG_Workshop";
    readonly List<string> bosses29=new List<string>(),order29=new List<string>(),route29=new List<string>();
    readonly List<string[]> circuits29=new List<string[]>();
    readonly HashSet<int> scaled29=new HashSet<int>();
    string gate29="",partner29="",id29="",proposal29="",rules29="0000",draft29="0000",result29="";
    int slot29,mode29,pick29,circuit29,wave29,pool29,oldScene29,loadedScene29;
    float linkedUntil29,clock29,beat29,heard29,expires29,start29,intro29,elapsed29;
    bool trial29,opt29,otherOpt29,accepted29,live29,ready29,won29,otherWon29,vote29,otherVote29,fail29,mirror29;
    bool Running29=>id29!="";
    string Stage29=>id29+"."+wave29;
    string Target29=>route29[wave29%route29.Count];
    bool Profile29=>trial29&&slot29==Current22&&local24!=""&&Current22>0&&PlayerData.instance!=null&&PlayerData.instance.permadeathMode==0;
    bool Both29=>Profile29&&Compatible27&&partner29!=""&&Now-heard29<5;
    bool HallReady29=>Both29&&HeroController.instance&&Same&&Room22==Hall29&&gate29!=""&&down==0&&remoteDown==0&&!travelStarted;
    bool Custom29=>Both29&&opt29&&otherOpt29;
    void Copy29(int source){
        int n=Free22();
        if(n==0){message24="An empty save slot is required";return;}
        try{
            Directory.CreateDirectory(Folder22(n));
            CopyFiles24(Slot22(source),Slot22(n));
            File.WriteAllText(Path.Combine(Folder22(n),"trial"),"29");
            File.WriteAllLines(Name22(n),new[]{"Godhome trials "+n,"",Rules()});
            SnapshotFiles24(n,Stamp24());Open24();message24="Challenge copy in slot "+n;
        }catch(IOException e){LogError(e.Message);message24="Copy failed. Check slot "+n;}
    }
    void Catalog29(){
        if(Room22!=Hall29||gate29!="")return;
        var list=new SortedSet<string>(StringComparer.Ordinal);
        foreach(var statue in Resources.FindObjectsOfTypeAll<BossStatue>()){
            if(statue.gameObject.scene.name!=Hall29)continue;
            if(statue.dreamReturnGate&&gate29=="")gate29=statue.dreamReturnGate.name;
            void Add(BossScene b,bool always){
                if(b&&b.sceneName!=null&&b.sceneName.StartsWith("GG_")&&(always||b.IsUnlocked(BossSceneCheckSource.Statue)))list.Add(b.sceneName);
            }
            Add(statue.bossScene,statue.isAlwaysUnlocked);Add(statue.dreamBossScene,statue.isAlwaysUnlockedDream);
        }
        bosses29.Clear();bosses29.AddRange(list);circuits29.Clear();
        foreach(var seq in Resources.FindObjectsOfTypeAll<BossSequence>().OrderBy(x=>x.name,StringComparer.Ordinal)){
            if(!seq.IsUnlocked())continue;
            var rooms=Enumerable.Range(0,seq.Count).Where(i=>seq.CanLoad(i)).Select(i=>seq.GetSceneAt(i)).Where(list.Contains).ToArray();
            if(rooms.Length>1)circuits29.Add(rooms);
        }
        // Workshop loads can omit the Atrium sequence assets.
        if(circuits29.Count==0){
            string[] masters={"GG_Vengefly","GG_Gruz_Mother","GG_False_Knight","GG_Mega_Moss_Charger","GG_Hornet_1","GG_Ghost_Gorb","GG_Dung_Defender","GG_Mage_Knight","GG_Brooding_Mawlek","GG_Nailmasters"};
            var practice=masters.Where(list.Contains).ToArray();
            if(practice.Length>1)circuits29.Add(practice);
        }
        if(list.Count==0)gate29="";
        pick29=circuit29=0;order29.Clear();
    }
    // Fingerprint the actual ordered scene names. No network string is used as a scene.
    static string Tag29(IEnumerable<string> rooms){
        uint h=2166136261;
        foreach(char c in string.Join(",",rooms.ToArray()))h=unchecked((h^c)*16777619);
        return h.ToString("x8");
    }
    void Send29(string body)=>SocialSend("trial29|"+body);
    void Offer29(){
        if(!HallReady29||!Hosting||Running29||bosses29.Count==0)return;
        var route=new List<string>();
        if(mode29==0){
            if(circuits29.Count==0){Tell("No unlocked circuit loaded");return;}
            route.AddRange(circuits29[circuit29]);
        }else if(mode29==1)route.AddRange(order29);
        else if(mode29==2||mode29==3||mode29==13)route.AddRange(bosses29.OrderBy(x=>Guid.NewGuid()).Take(5));
        else if(mode29==8||mode29==9)route.Add(mode29==8?"GG_Radiance":"GG_Ghost_No_Eyes");
        else if(mode29==10||mode29==11)route.Add(Hall29);
        else route.Add(bosses29[pick29]);
        if(route.Count==0||!route.All(x=>x==Hall29||bosses29.Contains(x))){Tell("Unlock the required statue first");return;}
        rules29=Custom29&&mode29!=10&&mode29!=11?draft29:"0000";
        route29.Clear();route29.AddRange(route);
        proposal29=Guid.NewGuid().ToString("N");expires29=Now+45;result29="";
        Send29("offer|"+proposal29+"|"+mode29+"|"+rules29+"|"+Tag29(route)+"|"+
            (mode29==0?"p":mode29==10||mode29==11?radius30.ToString():string.Join(",",route.Select(x=>bosses29.IndexOf(x).ToString()).ToArray())));
    }
    void Read29(string[] a){
        if(a.Length<4)return;
        string op=a[2],key=a[3];
        if(op=="profile"&&a.Length==5){
            string next=Identity24(key)?key:"";
            if(partner29!=next&&!Running29){proposal29=result29="";vote29=otherVote29=false;}
            if(Running29&&partner29!=next){fail29=true;return;}
            partner29=next;heard29=Now;otherOpt29=a[4]=="1";
            if(!otherOpt29)draft29="0000";
            return;
        }
        if(!Running29){
            if(result29!=""&&key==last29&&op=="retry"){otherVote29=true;return;}
            if(result29!=""&&key==last29&&op=="again"&&!Hosting&&vote29&&otherVote29&&a.Length==5&&Identity24(a[4])){
                retryId29=a[4];return;
            }
            if(!HallReady29)return;
            if(op=="offer"&&proposal29==""&&!Hosting&&a.Length==8&&Identity24(key)){
                int m;
                if(!int.TryParse(a[4],out m)||m<0||m>13||a[5].Length!=4||a[5].Any(c=>c!='0'&&c!='1')||
                    (a[5]!="0000"&&!Custom29))return;
                var route=new List<string>();
                if(m==10||m==11){
                    if(a[5]!="0000"||!int.TryParse(a[7],out int radius)||radius<0||radius>2)return;
                    radius30=radius;route.Add(Hall29);
                }else if(m==0){
                    var found=circuits29.FirstOrDefault(x=>Tag29(x)==a[6]);
                    if(found!=null)route.AddRange(found);
                }else foreach(string field in a[7].Split(',')){
                    int i;if(!int.TryParse(field,out i)||i<0||i>=bosses29.Count||route.Count>=8)return;
                    route.Add(bosses29[i]);
                }
                if(route.Count==0||m>=4&&m!=13&&route.Count!=1||(m==2||m==3||m==13)&&route.Count>5||m==8&&route[0]!="GG_Radiance"||m==9&&route[0]!="GG_Ghost_No_Eyes"||Tag29(route)!=a[6]){Tell("Different unlocked bosses");return;}
                mode29=m;rules29=a[5];route29.Clear();route29.AddRange(route);
                proposal29=key;expires29=Now+45;accepted29=false;result29="";Page29(0);
                Tell("Godhome invitation   •   Adventure / Challenges / Godhome");
            }else if(proposal29!=""&&key==proposal29){
                if(op=="cancel")proposal29="";
                else if(op=="yes"&&Hosting)Start29(key);
                else if(op=="begin"&&!Hosting&&accepted29)Start29(key);
            }
            return;
        }
        if(key!=Stage29)return;
        int n;
        switch(op){
            case "clock":
                if(!Hosting&&mode29==7&&live29&&a.Length==5&&int.TryParse(a[4],out n)&&n>=0&&n<=90000)start29=Now-n/1000f;
                break;
            case "ready":ready29=true;break;
            case "go":if(!Hosting&&!live29&&a.Length==5&&int.TryParse(a[4],out n)&&n>=2&&n<=100){pool29=n;Go29();}break;
            case "won":if(live29&&!HallGame30)otherWon29=true;break;
            case "next":if(!Hosting&&won29&&(mode29==3||wave29+1<route29.Count||mode29==13&&wave29<4))Load29(wave29+1);break;
            case "lost":fail29=true;break;
            case "finish":if(!Hosting&&(won29||HallGame30)&&a.Length==5&&int.TryParse(a[4],out n)&&n>=0){elapsed29=n/1000f;End29(true);}break;
            case "hit":
                if(!live29||a.Length!=5||!int.TryParse(a[4],out n)||n<1||n>100)return;
                if(mode29==5&&Hosting)Pool29(n);
                if(mode29==6&&HeroController.instance){
                    mirror29=true;try{HeroController.instance.TakeHealth(n);}finally{mirror29=false;}
                }
                break;
            case "pool":if(mode29==5&&!Hosting&&a.Length==5&&int.TryParse(a[4],out n)&&n>=0&&n<=pool29)pool29=n;break;
        }
    }
    string last29="",retryId29="";
    void Retry29(){
        if(rules29!="0000"&&!Custom29||!Hosting||!vote29||!otherVote29||!HallReady29)return;
        string next=Guid.NewGuid().ToString("N");
        Send29("again|"+last29+"|"+next);Start29(next);
    }
    void Start29(string key){
        if(!HallReady29||proposal29!=""&&Now>expires29||rules29!="0000"&&!Custom29||route29.Count==0)return;
        if(Hosting&&proposal29!="")Send29("begin|"+key);
        retryId29="";draft29="0000";id29=key;proposal29=result29="";vote29=otherVote29=fail29=false;book=false;
        elapsed29=0;Load29(0);
    }
    void Load29(int index){
        Release();wave29=index;live29=ready29=won29=otherWon29=false;scaled29.Clear();
        loadedScene29=-1;oldScene29=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
        expires29=Now+40;string stage=Stage29;
        Prepare30();
        if(HallGame30){Send29("ready|"+Stage29);return;}
        var p=PlayerData.instance;p.dreamReturnScene=Hall29;p.bossReturnEntryGate=gate29;
        BossSceneController.SetupEvent=arena=>{
            if(!Running29||Stage29!=stage)return;
            arena.BossLevel=0;arena.DreamReturnEvent="DREAM RETURN";
            arena.OnBossesDead+=()=>{if(Stage29==stage&&live29){ClearStage30();won29=true;Send29("won|"+stage);}};
        };
        GameManager.instance.ChangeToScene(Target29,"door1",0f);
    }
    void Go29(){
        // Protect the spawn during the boss introduction, including retries.
        linkedUntil29=0;
        live29=true;intro29=Now;Entered30();if(wave29==0)start29=Now;
    }
    void Tick29(){
        if(!Connected||!Compatible27){if(Running29)Clear29();return;}
        if(Now>=beat29){
            beat29=Now+.75f;Send29("profile|"+(Profile29?local24:"-")+"|"+(opt29?"1":"0"));
            if(Profile29&&Room22==Hall29)Catalog29();
        }
        if(!Running29){
            if(result29!=""&&vote29&&otherVote29&&HallReady29){
                if(Hosting)Retry29();
                else if(retryId29!="")Start29(retryId29);
                return;
            }
            if(proposal29!=""&&(!HallReady29||Now>expires29||rules29!="0000"&&!Custom29))proposal29="";
            return;
        }
        if(fail29||!Profile29||Now-heard29>15||rules29!="0000"&&(!opt29||!otherOpt29)){
            Send29("lost|"+Stage29);End29(false);return;
        }
        if(!live29){
            if(Now>expires29){fail29=true;return;}
            int handle=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
            if((!HallGame30&&handle==oldScene29)||Room22!=Target29||!HeroController.instance)return;
            if(!HallGame30&&loadedScene29!=handle){loadedScene29=handle;Send29("ready|"+Stage29);}
            if(Hosting&&ready29&&Same){
                if(wave29==0)pool29=Mathf.Clamp(PlayerData.instance.maxHealth+maxHp,2,100);
                Send29("go|"+Stage29+"|"+pool29);Go29();
            }
            return;
        }
        elapsed29=Now-start29;
        Trial30();
        if(!Running29||fail29)return;
        if(mode29==7&&Hosting&&Now>=clock29){
            clock29=Now+1;Send29("clock|"+Stage29+"|"+Mathf.RoundToInt(elapsed29*1000));
        }
        if(Room22!=Target29||down!=0&&(remoteDown!=0||remaining<=Time.deltaTime)||mode29==7&&Hosting&&elapsed29>=90){
            fail29=true;return;
        }
        if(Hosting&&won29&&otherWon29&&!HallGame30){
            if(mode29==3||mode29==13&&wave29<4||wave29+1<route29.Count){Send29("next|"+Stage29);Load29(wave29+1);}
            else{Send29("finish|"+Stage29+"|"+Mathf.RoundToInt(elapsed29*1000));End29(true);}
        }
    }
    string Record29(bool duo){
        string pair=string.CompareOrdinal(local24,partner29)<0?local24+partner29:partner29+local24;
        return "nm29."+(duo?pair:local24)+"."+mode29+"."+rules29+"."+Tag29(route29)+(mode29==10||mode29==11?"."+radius30:"");
    }
    void End29(bool success){
        if(success&&mode29==11)lights30=5;
        Finish30();view29=0;retryId29="";last29=id29;id29="";live29=false;Release();
        int score=mode29==3?wave29:Mathf.Max(1,Mathf.RoundToInt(elapsed29*1000));
        result29=mode29==10&&!success&&elapsed29>=72?"Hider wins":mode29==3?wave29+" cleared":success?"Victory   "+Time29(score):"Trial ended";
        if(Profile29&&(success||mode29==3)){
            foreach(bool duo in new[]{false,true}){
                string k=Record29(duo);int prev=PlayerPrefs.GetInt(k);
                if(prev==0||(mode29==3?score>prev:score<prev))PlayerPrefs.SetInt(k,score);
            }
            PlayerPrefs.Save();
        }
        Tell(result29+"   •   Godhome to retry");
        if(Profile29&&Target29!=Hall29&&Room22==Target29)GameManager.instance.ChangeToScene(Hall29,gate29,0f);
    }
    void Clear29(){
        if(Running29)End29(false);
        partner29=gate29=result29=proposal29="";vote29=otherVote29=false;opt29=otherOpt29=false;draft29="0000";
    }
    void Scale29(HealthManager h){
        if(!live29||!Hosting||Room22!=Target29||h.hp<=0||!scaled29.Add(h.GetInstanceID()))return;
        float scale=(rules29[0]=='1'?1.5f:1f)+(mode29==3||mode29==13?Mathf.Min(3f,wave29*.15f):0);
        h.hp=Mathf.CeilToInt(h.hp*scale);
    }
    void Pool29(int n){
        pool29=Math.Max(0,pool29-n);Send29("pool|"+Stage29+"|"+pool29);
        if(pool29==0)fail29=true;
    }
    int Heal29(int n)=>Running29&&(rules29[2]=='1'||mode29==4||mode29==5)?0:n;
    int Damage29(int n){
        if(!live29||fail29||PracticeShield30||HallGame30)return 0;
        // A local collision and the partner's copy share one invulnerability window.
        // Mirrored damage already includes the sender's multiplier.
        if(mode29==6){
            if(Now<intro29+3f||Now<linkedUntil29)return 0;
            linkedUntil29=Now+.65f;
        }
        if(!mirror29&&rules29[1]=='1')n*=2;
        if(mode29==12&&!Hosting){
            guardHits30=Math.Max(0,guardHits30-n);
            Send30("guard|"+Stage29+"|"+guardHits30);
            if(guardHits30==0)fail29=true;
            return 0;
        }
        if(mode29==4){fail29=true;return 0;}
        if(mode29==5){if(Hosting)Pool29(n);else Send29("hit|"+Stage29+"|"+n);return 0;}
        if(mode29==6&&!mirror29)Send29("hit|"+Stage29+"|"+n);
        var p=PlayerData.instance;
        if(p.health+p.healthBlue>n)return n;
        if(rules29[3]=='1'||remoteDown!=0||!Same){fail29=true;return 0;}
        knockdown28=knockdown28==int.MaxValue?1:knockdown28+1;down=knockdown28;
        downScene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
        remaining=bleed;remoteDream28=0;sent=rescue=0;
        return p.health+p.healthBlue-1;
    }
}
