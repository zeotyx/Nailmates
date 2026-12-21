using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
public sealed partial class SharedBoss {
    string campaign22="Our journey",campaignPeer22="",checkpoint22="",theirCheckpoint22="";
    int slot22,restore22;
    bool copying22;
    string Root22=>Path.Combine(Application.persistentDataPath,"Nailmates");
    string Slot22(int n,string suffix=".dat")=>Path.Combine(Application.persistentDataPath,"user"+n+suffix);
    string Folder22(int n)=>Path.Combine(Root22,"campaign-"+n);
    string Name22(int n)=>Path.Combine(Folder22(n),"profile.txt");
    int Current22=>GameManager.instance?GameManager.instance.profileID:0;
    bool Campaign22=>Current22>0&&Current22<=4&&File.Exists(Name22(Current22));
    int Free22(){
        for(int n=1;n<=4;n++)if(n!=Current22&&!File.Exists(Slot22(n))&&!File.Exists(Slot22(n,".modded.json"))&&!Directory.Exists(Folder22(n)))return n;
        return 0;
    }
    void Copy22(int source,string from,string title){
        int n=Free22();
        if(n==0||source<1||source>4||!File.Exists(from)){Tell("Need a saved game and an empty slot");return;}
        string folder=Folder22(n);
        Directory.CreateDirectory(folder);
        try{
            string side=Path.ChangeExtension(from,"modded.json");
            if(File.Exists(side))File.Copy(side,Slot22(n,".modded.json"));
            File.WriteAllLines(Name22(n),new[]{Plain(title,22),Plain(buddy,14),Rules()});
            StoreRoom22(n);
            File.Copy(from,Slot22(n));
            slot22=n;Tell("Campaign copied - load slot "+n+" from the title");
        }catch(IOException e){LogError(e.Message);Tell("Copy stopped - check the empty slot");}
    }
    void Create22(){
        if(copying22||Current22<1||Current22>4||Free22()==0||InBossRoom()||PlayerData.instance.permadeathMode!=0){Tell("Use a normal save and leave one slot empty");return;}
        int n=Current22;copying22=true;
        GameManager.instance.SaveGame(ok=>{
            copying22=false;
            if(ok&&Current22==n)Copy22(n,Slot22(n),campaign22);
            else Tell("Save incomplete - no copy made");
        });
    }
    string[] Backups22(){
        var dir=Folder22(Current22);
        if(!Directory.Exists(dir))return new string[0];
        var files=Directory.GetFiles(dir,"*.dat");Array.Sort(files,StringComparer.Ordinal);Array.Reverse(files);return files;
    }
    void Backup22(string id,Action done=null){
        if(!Campaign22||copying22||InBossRoom()||PlayerData.instance.permadeathMode!=0)return;
        int n=Current22;copying22=true;
        GameManager.instance.SaveGame(ok=>{
            copying22=false;
            if(!ok||Current22!=n)return;
            try{
                SnapshotFiles24(n,id);
                StoreRoom22(n);checkpoint22=id;All19("saved22|"+id);
                File.WriteAllLines(Name22(n),new[]{campaign22,Plain(buddy,14),Rules(),Room22});
                dirty24=false;heartbeat24=Now;due24=Now+60;done?.Invoke();
                Tell("Checkpoint saved");
            }catch(IOException e){LogError(e.Message);Tell("Checkpoint failed");}
        });
    }
    string resumeCode22="";
    bool resumeHost22;
    void StoreRoom22(int n){
        if(link==null||!link.ready||!Same||!RoomLink.Valid(link.code))return;
        File.WriteAllLines(Path.Combine(Folder22(n),"session"),new[]{link.code,Hosting?"host":"guest",Plain(roomName,24)});
    }
    void ResumeRoom22(){
        if(!Campaign22||!RoomLink.Valid(resumeCode22)||Connected||Hosting||link!=null)return;
        listed=false;
        StartRoom(resumeHost22,resumeCode22);
    }
    void Resume22(int n){
        Load24(n);
        resumeCode22="";outgoing22="";station22=int.MinValue;pendingStop22=stag22=0;confirmGeo22=0;
        var path=Path.Combine(Folder22(n),"session");
        if(n>=1&&n<=4&&File.Exists(path)){
            var r=File.ReadAllLines(path);
            if(r.Length==3&&RoomLink.Valid(r[0])){resumeCode22=r[0];resumeHost22=r[1]=="host";roomName=Plain(r[2],24);}
        }
        allowBackup22=false;checkpoint22=theirCheckpoint22=campaignPeer22="";restore22=0;
        if(n<1||n>4||!File.Exists(Name22(n)))return;
        var a=File.ReadAllLines(Name22(n));if(a.Length<3)return;
        campaign22=Plain(a[0],22);campaignPeer22=Plain(a[1],14);ReadRules(a[2]);
        Tell(campaign22+"   "+campaignPeer22);
    }
    int amount22=25;
    string outgoing22="",receipt22="";
    float confirmGeo22,resend22;
    readonly HashSet<string> gifts22=new HashSet<string>();
    void Give22(){
        var p=PlayerData.instance;var h=HeroController.instance;
        if(savePartner.Length!=32||!Fresh||!h||p.geo<amount22||outgoing22!=""||down!=0||InBossRoom()){Tell("Check balance, partner and pending gifts");return;}
        if(confirmGeo22<Now){confirmGeo22=Now+5;return;}
        confirmGeo22=0;h.TakeGeo(amount22);
        outgoing22=Guid.NewGuid().ToString("N")+"|"+amount22+"|"+savePartner;
        resend22=0;SendGeo22();
    }
    void SendGeo22(){
        if(outgoing22==""||!Fresh||Now<resend22||!outgoing22.EndsWith("|"+savePartner,StringComparison.Ordinal))return;
        resend22=Now+2;All19("geo22|"+outgoing22);
    }
    static readonly string[] doors22={"deepnest26b_switch","whitePalace05_lever","openedCityGate","openedLoveDoor","openedMageDoor","openedBlackEggDoor","jijiDoorUnlocked","gladeDoorOpened","waterwaysGate","abyssGateOpened","openedWaterwaysManhole","falseKnightWallBroken"};
    bool share22;
    int DoorMask22(){
        int bits=0;for(int i=0;i<doors22.Length;i++)if(PlayerData.instance.GetBool(doors22[i]))bits|=1<<i;
        return bits;
    }
    int station22=int.MinValue;
    float stag22;
    string stop22="";
    void Offer22(){
        if(Now>=pendingStop22||!Fresh||!PlayerData.instance.metStag||InBossRoom())return;
        pendingStop22=0;All19("stag22|"+Room22);Tell("Invited partner to this station");
    }
    void CampaignMessage22(string[] a){
        if(!Fresh||a[0]!=savePartner||!HeroController.instance)return;
        if(a[1]=="camp24"){Receive24(a);return;}
        string x=a[2];var h=HeroController.instance;
        switch(a[1]){
        case "leave24":
            if(active24&&Eligible24&&Safe24&&allowBackup22&&Now>=nextBackup22&&a.Length==4&&a[3]==bound24&&System.Text.RegularExpressions.Regex.IsMatch(x,@"^[0-9]{17}\z")){nextBackup22=Now+2;Backup22(x);}
            break;
        case "backup22":
            if(!Hosting&&allowBackup22&&Campaign22&&Same&&Now>=nextBackup22&&System.Text.RegularExpressions.Regex.IsMatch(x,@"^[0-9]{17}\z")){nextBackup22=Now+2;Backup22(x);}
            break;
        case "saved22":if(x.Length==17)theirCheckpoint22=x;break;
        case "geo22":
            if(a.Length!=5||a[4]!=token||!Guid.TryParseExact(x,"N",out _)||!int.TryParse(a[3],out int amount)||amount<1||amount>500||down!=0)return;
            if(!gifts22.Contains(x)&&gifts22.Count>=4096)return;
            if(gifts22.Add(x)){h.AddGeo(amount);Tell("Received "+amount+" Geo");}
            All19("paid22|"+x);break;
        case "paid22":
            if(outgoing22!=""&&outgoing22.StartsWith(x+"|",StringComparison.Ordinal)){receipt22=x;outgoing22="";Tell("Geo delivered");}
            break;
        case "doors22":
            if(!share22||!Campaign22||!int.TryParse(x,out int bits)||bits<0||bits>=(1<<doors22.Length))return;
            for(int i=0;i<doors22.Length;i++)if((bits&(1<<i))!=0)PlayerData.instance.SetBool(doors22[i],true);
            break;
        case "stag22":
            if(x==partnerRoom&&x!=Room22&&PlayerData.instance.metStag&&!InBossRoom()){stop22=x;stag22=Now+30;Tell("Stag invite - Journey");}
            break;
        }
    }
    float world22,nextBackup22;
    bool wasRest22,allowBackup22;
    void CampaignTick22(){
        Tick24();Tick25();
        if(!Connected||!HeroController.instance||!Fresh||Now<world22)return;
        world22=Now+.5f;SendGeo22();
        var p=PlayerData.instance;
        if(station22!=int.MinValue&&p.stagPosition!=station22&&p.metStag){pendingStop22=Now+45;Tell("Stag arrived - invite from Journey");}
        if(stag22>Now&&partnerRoom!=stop22)stag22=0;
        station22=p.stagPosition;
        if(Campaign22&&share22)All19("doors22|"+DoorMask22());
        bool rest=resting&&Time.time-restStart>3f;
        if(Campaign22&&Hosting&&rest&&!wasRest22)Checkpoint22();
        wasRest22=rest;
    }
    float pendingStop22;
    void Checkpoint22(){
        if(!Hosting||!Same||!Campaign22||InBossRoom()||copying22)return;
        var stamp=DateTime.UtcNow.ToString("yyyyMMddHHmmssfff",inv);
        All19("backup22|"+stamp);Backup22(stamp);
    }
    void Journey22(Func<int,string,bool> b){
        if(b(0,"Amount     "+amount22+" Geo")){amount22=amount22==25?50:amount22==50?100:amount22==100?500:25;confirmGeo22=0;}
        if(b(1,outgoing22!=""?"Waiting for receipt":Now<confirmGeo22?"Confirm "+amount22+" Geo":"Send Geo"))Give22();
        if(b(2,"Share doors in campaign     "+OnOff(share22)))share22=!share22;
        if(Now<pendingStop22&&b(3,"Invite to Stag stop"))Offer22();
        if(stag22>Now&&stop22==partnerRoom){
            if(b(4,(confirmRoom==stop22&&Now<confirmUntil?"Confirm":"Travel to "+stop22)+"   "+Fare+" Geo")){RequestTravel();if(destination==stop22)stag22=0;}
            if(b(5,"Decline invitation"))stag22=0;
        }
    }
}
