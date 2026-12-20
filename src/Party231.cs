using System;
using UnityEngine;
public sealed partial class SharedBoss {
    const string InviteRoot="https://zeotyx.github.io/Nailmates/#join=";
    string Invite231(string key)=>InviteRoot+GetVersion()+"/"+key;
    string ParseInvite231(string input){
        string value=(input??"").Trim();
        if(value.StartsWith(InviteRoot,StringComparison.OrdinalIgnoreCase)){
            var parts=value.Substring(InviteRoot.Length).Split('/');
            if(parts.Length!=2||!RoomLink.Valid(parts[1]))return "";
            if(parts[0]!=GetVersion()){roomMessage="Invite needs a matching Nailmates version";return "";}
            return parts[1];
        }
        return value.ToUpperInvariant().Replace(" ","").Replace("-","");
    }
    int profile231;
    bool slow231,showGoal231,hitHints231=true;
    float nextReview231,damageUntil231,secondsAt231;
    int seconds231;
    string side231="",lastLook231="";
    float lookDue231;
    static readonly string[] profiles231={"Auto","Stable","Responsive"};
    void NetworkPrefs231(bool save){
        if(save)PlayerPrefs.SetInt("nm.network231",profile231+(showGoal231?4:0)+(hitHints231?0:8));
        else{
            int v=PlayerPrefs.GetInt("nm.network231",0);
            profile231=(v&3)%3;showGoal231=(v&4)!=0;hitHints231=(v&8)==0;
        }
    }
    int Variation231(){
        if(latency22.Count<2)return 0;
        long total=0;
        for(int i=1;i<latency22.Count;i++)total+=Math.Abs((long)latency22[i]-latency22[i-1]);
        return (int)(total/(latency22.Count-1));
    }
    string Summary231(){
        if(latency22.Count==0)return "Waiting for ping replies";
        var a=latency22.ToArray();Array.Sort(a);
        int median=(int)(((long)a[(a.Length-1)/2]+a[a.Length/2])/2);
        return "Median "+median+" ms    Jitter "+Variation231()+" ms    "+a.Length+" replies";
    }
    float Rate231(){
        if(profile231==0&&Now>=nextReview231){
            nextReview231=Now+3;
            int delta=Variation231();
            if(latency22.Count>=4&&(delta>=35||ping>250))slow231=true;
            else if(delta<22&&ping<190)slow231=false;
        }
        return profile231==2?42:profile231==1||slow231?18:28;
    }
    void RepairParty231(){
        if(!Same||!sync){Tell("Meet in the same room with sync on");return;}
        if(Hosting)Snapshot22(Room22);else Repair22();
        Tell(Hosting?"Refreshing fight state":"Requested fight state");
    }
    void DamageHint231(GameObject source,HeroController hero,int before){
        var p=PlayerData.instance;
        if(!source||!hero||!Fresh||!hitHints231||p==null||p.health+p.healthBlue>=before)return;
        Vector3 d=source.transform.position-hero.transform.position;
        if(d.sqrMagnitude<.01f)return;
        side231=Mathf.Abs(d.x)>Mathf.Abs(d.y)?(d.x<0?"<   Hit from left":"Hit from right   >"):(d.y>0?"Hit from above":"Hit from below");
        damageUntil231=Now+.85f;
    }
    string RescueTime231()=>Mathf.Max(0,seconds231-Mathf.FloorToInt(Now-secondsAt231))+" s";
    string Cost231(){
        var p=PlayerData.instance;
        if(p==null||down!=0||remoteDown!=0||Time.time<chargeEnd)return "";
        string soul=p.MPCharge>=11?KeyText(keys19[15])+"  Give 11 SOUL":"";
        string ward=p.health>1&&p.healthBlue==0?KeyText(keys19[16])+"  Ward for 1 mask":"";
        return (soul+"     "+ward).Trim();
    }
    void DrawParty231(){
        if(!Fresh||hide22||MapOpen||wheel22)return;
        if(hitHints231&&Now<damageUntil231)Label(new Rect(0,Screen.height*.72f,Screen.width,26),side231,17,dyes[2]);
        if(showGoal231&&theirGoal!=""&&!InBossRoom())
            Label(new Rect(Screen.width*.19f,Mathf.Max(116f,Screen.height*.16f),Screen.width*.62f,24),"Partner goal    "+theirGoal,16,dyes[1]);
    }
}
