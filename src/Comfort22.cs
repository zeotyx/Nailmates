using System;
using UnityEngine;
public sealed partial class SharedBoss {
    bool contrast22,hide22;
    int hudPlace22,text22;
    string peers22="",version22="",remembered22="";
    float together22;
    int rooms22,damage22;
    string lastBuddy22="";
    string priorRoom22="";
    void RestorePrefs22(){
        ReadPrefs23();NetworkPrefs231(false);
        int v=PlayerPrefs.GetInt("nm.display",0);
        text22=(v&15)%3;hudPlace22=(v&15)/3%3;contrast22=(v&16)!=0;reduce22=(v&32)!=0;hide22=(v&64)!=0;
        hints22=(v&128)==0;wait22=(v&256)==0;
        peers22=PlayerPrefs.GetString("nm.partners","");
        remembered22=PlayerPrefs.GetString("nm.rules","");
        if(remembered22!="")ReadRules(remembered22);
    }
    void SavePrefs22(){
        Save30();WritePrefs23();NetworkPrefs231(true);
        PlayerPrefs.SetInt("nm.display",text22+3*hudPlace22+(contrast22?16:0)+(reduce22?32:0)+(hide22?64:0)+(hints22?0:128)+(wait22?0:256));
        if(Hosting||!Connected)PlayerPrefs.SetString("nm.rules",Rules());
        PlayerPrefs.Save();
    }
    void Remember22(string name){
        if(name==""||peers22.StartsWith(name+"|",StringComparison.Ordinal))return;
        string next=name+"|";int n=1;
        foreach(var part in peers22.Split('|'))if(part!=""&&name!=part&&n++<4)next+=part+"|";
        peers22=next;PlayerPrefs.SetString("nm.partners",next);
    }
    void Stats22(){
        if(!Fresh){priorRoom22="";return;}
        if(Same){
            together22+=Time.unscaledDeltaTime;
            if(priorRoom22!=Room22){priorRoom22=Room22;rooms22++;}
        }
        if(buddy!=lastBuddy22){Remember22(buddy);lastBuddy22=buddy;}
    }
    void Comfort22(Func<int,string,bool> row){
        if(row(0,"Text size    "+(100+15*text22)+"%"))text22=(text22+1)%3;
        if(row(1,"High contrast    "+OnOff(contrast22)))contrast22=!contrast22;
        if(row(2,"Reduced motion    "+OnOff(reduce22)))reduce22=!reduce22;
        if(row(3,"Partner HUD    "+OnOff(!hide22)))hide22=!hide22;
        if(row(4,"Position    "+new[]{"Right","Left","Bottom"}[hudPlace22]))hudPlace22=(hudPlace22+1)%3;
        if(row(5,"Keep these settings")){SavePrefs22();Tell("Preferences saved");}
    }
    string StatsLine22()=>Mathf.FloorToInt(together22/60)+" min   "+rooms22+" rooms   "+damage22+" damage   "+bonus+" combos";
    void Alerts22(){
        if(recovering&&!Fresh)Label(new Rect(0,Screen.height*.31f,Screen.width,30),(lastRetry>Now?"Reconnecting in "+Mathf.CeilToInt(lastRetry-Now)+" s":"Connecting")+"    Attempt "+retries+" / 12",19,Color.white);
        if(Fresh&&version22!=""&&version22!=GetVersion())Label(new Rect(0,Screen.height*.34f,Screen.width,30),"Partner uses "+version22+"   Match versions before playing",17,dyes[3]);
    }
}
