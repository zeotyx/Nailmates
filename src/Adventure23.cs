using System;
using UnityEngine;
using Scenes=UnityEngine.SceneManagement.SceneManager;

public sealed partial class SharedBoss {
    static readonly string[] titles23={"","Wanderer","Guardian","Dreamer","Champion","Wayfinder"};
    int title23,peerTitle23,preset23,page23,scale23,history23;
    int rgb23=0x70D9FF,peerRgb23;
    bool custom23,gradient23,peerCustom23,peerGradient23,inventory23,capture23;
    string items23="",lastResult23="";
    float itemsUntil23;
    int target23;
    static readonly int[] limits23={0,60,120,180,300};
    static string Named23(string name,int title)=>title==0||name==""?name:titles23[title]+" "+name;
    static Color Color23(int rgb)=>new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f);
    int Style23=>title23+8*(custom23?1:0)+16*(gradient23?1:0);
    void ReadPrefs23(){
        int v=PlayerPrefs.GetInt("nm23.style",0);
        title23=Mathf.Clamp(v&7,0,titles23.Length-1);
        custom23=(v&8)!=0;gradient23=(v&16)!=0;
        rgb23=PlayerPrefs.GetInt("nm23.rgb",rgb23)&0xffffff;
        scale23=Mathf.Clamp(PlayerPrefs.GetInt("nm23.scale",0),0,3);
        capture23=PlayerPrefs.GetInt("nm23.capture",0)==1;
        target23=Mathf.Clamp(PlayerPrefs.GetInt("nm23.limit",0),0,limits23.Length-1);
        lastResult23=PlayerPrefs.GetString("nm23.result","");
    }
    void WritePrefs23(){
        PlayerPrefs.SetInt("nm23.style",Style23);
        PlayerPrefs.SetInt("nm23.rgb",rgb23);
        PlayerPrefs.SetInt("nm23.scale",scale23);
        PlayerPrefs.SetInt("nm23.capture",capture23?1:0);
        PlayerPrefs.SetInt("nm23.limit",target23);
    }
    string Slot23=>"nm23.look."+preset23;
    void Store23(){
        PlayerPrefs.SetString(Slot23,string.Join(",",new[]{skin,tint,flair,blade,Style23,rgb23}));
        PlayerPrefs.SetInt(Slot23+".effects",look30);PlayerPrefs.Save();Tell("Look saved");
    }
    void Apply23(){
        var values=PlayerPrefs.GetString(Slot23,"").Split(',');
        int[] v=new int[6];
        if(values.Length!=6){Tell("Empty preset");return;}
        for(int i=0;i<6;i++)if(!int.TryParse(values[i],out v[i])||v[i]<0)return;
        if(v[0]>=labels.Length||v[1]>3||v[2]>3||v[3]>3||v[4]>31||(v[4]&7)>=titles23.Length||v[5]>0xffffff){
            Tell("This look is unavailable");return;
        }
        tint=v[1];flair=v[2];blade=v[3];title23=v[4]&7;
        custom23=(v[4]&8)!=0;gradient23=(v[4]&16)!=0;rgb23=v[5];
        look30=ValidLook30(PlayerPrefs.GetInt(Slot23+".effects",0));linked=false;Choose(v[0]);Save19();Tell("Look applied");
    }
    void Send23(){
        if(CombatBusy30&&Now<cosmeticDue30)return;
        cosmeticDue30=Now+(slow231?2f:1f);
        string look=Style23+"|"+rgb23;
        if(!Fresh)lastLook231="";
        else if(look!=lastLook231||Now>=lookDue231){
            All19("look23|"+look);lastLook231=look;lookDue231=Now+5;
        }
        var p=PlayerData.instance;
        if(!inventory23||!Fresh||p==null)return;
        All19("bag23|"+p.geo+"|"+p.grubsCollected+"|"+p.dreamOrbs+"|"+p.simpleKeys);
    }
    void Receive23(string[] a){
        if(a[1]=="look23"&&a.Length==4&&int.TryParse(a[2],out int style)&&style>=0&&style<=31&&
           (style&7)<titles23.Length&&int.TryParse(a[3],out int rgb)&&rgb>=0&&rgb<=0xffffff){
            peerTitle23=style&7;peerCustom23=(style&8)!=0;peerGradient23=(style&16)!=0;peerRgb23=rgb;
        }
        if(a[1]!="bag23")return;
        items23="";itemsUntil23=0;
        if(a.Length!=6)return;
        for(int i=2;i<6;i++)if(!int.TryParse(a[i],out int n)||n<0)return;
        items23=a[2]+" Geo    "+a[3]+" grubs    "+a[4]+" essence    "+a[5]+" keys";
        itemsUntil23=Now+3;
    }
    void EndSession23(){
        inventory23=peerCustom23=peerGradient23=false;
        items23="";peerTitle23=0;run23=null;priorRoom22=lastBuddy22="";
        if(rooms22==0&&together22<=0)return;
        for(int i=4;i>0;i--)PlayerPrefs.SetString("nm23.log"+i,PlayerPrefs.GetString("nm23.log"+(i-1),""));
        PlayerPrefs.SetString("nm23.log0",DateTime.Now.ToString("MMM d HH:mm")+"   "+Plain(buddy,14)+"   "+StatsLine22());
        PlayerPrefs.Save();history23=0;
        together22=0;rooms22=damage22=0;
    }

    BossSceneController run23;
    float start23;
    int limit23;
    string arena23;
    BossSceneController observed25;
    void Begin23(BossSceneController arena){
        if(Running29)return;
        if(!arena||arena==observed25||!Fresh||!Room22.StartsWith("GG_",StringComparison.Ordinal))return;
        observed25=arena;
        StartFight25();DiscardVictory();run23=arena;arena23=Room22;start23=Now;limit23=limits23[target23];
        arena.OnBossesDead+=()=>Finish23(arena);
    }
    void Finish23(BossSceneController arena){
        if(!arena||arena!=run23||Room22!=arena23||!Same||rehearsal22)return;
        run23=null;
        float elapsed=Now-start23;
        string key="nm23.boss."+arena23;
        int clears=PlayerPrefs.GetInt(key,0)+1;
        float best=Mathf.Min(elapsed,PlayerPrefs.GetFloat(key+".best",elapsed));
        PlayerPrefs.SetInt(key,clears);PlayerPrefs.SetFloat(key+".best",best);
        lastResult23=arena23.Substring(3).Replace('_',' ')+"   "+elapsed.ToString("0.0",inv)+"s   Best "+
            best.ToString("0.0",inv)+"s   Clears "+clears+(limit23==0?"":elapsed<=limit23?"   On time":"   Over time");
        PlayerPrefs.SetString("nm23.result",lastResult23);PlayerPrefs.Save();
        Record25();Remember31("First clear "+arena23,true);Tell(lastResult23);Win26(arena23);
        if(capture23)SaveVictory();
    }
    void Clock23(){
        if(run23&&limit23>0&&!hide22&&!rehearsal22&&Room22==arena23&&Same){
            float left=limit23-(Now-start23);
            Label(new Rect(Screen.width*.5f-100,8,200,26),(left<0?"Over  ":"Time  ")+Mathf.Abs(left).ToString("0.0",inv)+" s",17,left<0?dyes[2]:Color.white);
        }
    }
}
