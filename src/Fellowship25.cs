using System;
using UnityEngine;
using System.Collections.Generic;

public sealed partial class SharedBoss {
    string ledger25="",place25="",lastRoom25="",lastBoss25="",peerStats25="",theirSkin25="";
    int page25,seconds25,areas25,wins25,awards25,healed25,revived25,dodges25,startDamage25,lastHp25;
    float next25,save25;
    bool dashing25;
    readonly Queue<bool> replies25=new Queue<bool>();
    bool pending25;
    void Reply25(bool ok){
        if(!pending25)return;
        pending25=false;
        replies25.Enqueue(ok);
        if(replies25.Count>20)replies25.Dequeue();
    }
    string Quality25(){
        int miss=0;
        foreach(bool ok in replies25)if(!ok)miss++;
        return !Fresh?"Waiting for partner":ping<0?"Measuring":ping+" ms   "+(replies25.Count==0?"-":(100*miss/replies25.Count)+"%")+" probe loss   "+
            (Now-heard>1?"Stale":Variation231()>35||ping>180?"Uneven":"Stable");
    }
    string Stats25()=>Math.Max(0,damage22-startDamage25)+" damage   "+healed25+" healed   "+revived25+" revivals   "+dodges25+" escapes";
    void StartFight25(){
        startDamage25=damage22;healed25=revived25=dodges25=0;
        lastHp25=PlayerData.instance.health;peerStats25="";dashing25=false;
    }
    void Record25(){
        SocialSend("stats25|"+Stats25());
        if(!active24||ledger25!=("nm25."+local24+"."))return;
        wins25++;lastBoss25=arena23.Substring(3).Replace('_',' ');
        awards25|=4;
        Save25();
    }
    void Save25(){
        if(ledger25=="")return;
        if(active24&&Fresh&&buddy!=""&&theirSkin25!=""){
            PlayerPrefs.SetString(ledger25+"partner",Plain(buddy,14));
            PlayerPrefs.SetString(ledger25+"looks",labels[skin]+"  /  "+theirSkin25);
        }
        PlayerPrefs.SetInt(ledger25+"time",seconds25);
        PlayerPrefs.SetInt(ledger25+"areas",areas25);
        PlayerPrefs.SetInt(ledger25+"wins",wins25);
        PlayerPrefs.SetInt(ledger25+"bond",awards25);
        PlayerPrefs.SetString(ledger25+"boss",lastBoss25);
        PlayerPrefs.SetString(ledger25+"pin",place25);
        PlayerPrefs.Save();
    }
    void Load25(){
        string key=active24&&local24!=""?"nm25."+local24+".":"";
        if(key==ledger25)return;
        Save25();ledger25=key;lastRoom25="";
        seconds25=areas25=wins25=awards25=0;place25=lastBoss25="";
        if(key=="")return;
        seconds25=PlayerPrefs.GetInt(key+"time");
        areas25=PlayerPrefs.GetInt(key+"areas");
        wins25=PlayerPrefs.GetInt(key+"wins");
        awards25=PlayerPrefs.GetInt(key+"bond");
        place25=PlayerPrefs.GetString(key+"pin","");
        lastBoss25=PlayerPrefs.GetString(key+"boss","");
    }
    void Pin25(string room){
        if(ledger25==""||!active24||room.Length>64)return;
        place25=room;Save25();
    }
    void Receive25(string[] a){
        if(a[1]=="look25")theirSkin25=Plain(a[2],20);
        if(a[1]=="stats25"&&Same)peerStats25=Plain(a[2],68);
        if(!active24||!Fresh||a.Length!=4||a[2]!=bound24)return;
        if(Hosting&&a[1]=="pin25"&&(a[3]==partnerRoom||a[3]==""))Pin25(a[3]);
        if(a[1]=="hostpin25"&&!Hosting&&place25!=a[3]&&a[3].Length<=64)Pin25(Plain(a[3],64));
    }
    void SharePin25(string room){
        if(Hosting)Pin25(room);
        SocialSend("pin25|"+local24+"|"+room);
    }
    void Tick25(){
        Load25();
        if(!Fresh||!HeroController.instance)return;
        // Scene loading can outlast the first network heartbeat.
        if(Same&&!waiting22&&Room22.StartsWith("GG_")&&BossSceneController.Instance&&
           BossSceneController.Instance.gameObject.scene.name==Room22)Begin23(BossSceneController.Instance);
        if(run23&&Same&&Room22==arena23){
            var p=PlayerData.instance;
            if(p.health>lastHp25&&lastHp25>0)healed25+=p.health-lastHp25;
            lastHp25=p.health;
            bool dash=HeroController.instance.cState.dashing;
            if(dash&&!dashing25&&HeroController.instance.cState.shadowDashing){
                foreach(var c in Physics2D.OverlapCircleAll(HeroController.instance.transform.position,1.3f))
                    if(c.GetComponent<DamageHero>()){dodges25++;break;}
            }
            dashing25=dash;
        }
        if(Now<next25)return;
        next25=Now+1;
        SocialSend("look25|"+labels[skin]);
        if(run23&&Same)SocialSend("stats25|"+Stats25());
        if(ledger25=="")return;
        if(Hosting)SocialSend("hostpin25|"+local24+"|"+place25);
        seconds25++;
        int old=awards25;
        if(Same&&(Safe24||run23)&&Room22!=lastRoom25){
            lastRoom25=Room22;
            string k=ledger25+"room."+lastRoom25;
            if(!PlayerPrefs.HasKey(k)){areas25++;PlayerPrefs.SetInt(k,1);}
        }
        if(paired==1||paired==2)awards25|=1;
        if(Sleep22)awards25|=2;
        if(old!=awards25||Now>save25){Save25();save25=Now+15;}
    }
    GameMap atlas25;
    Transform marker25;
    string marked25="";
    void DrawMarker25(){
        Label(new Rect(0,40,Screen.width,32),"Rendezvous    "+place25.Replace('_',' '),18,dyes[3]);
        if(Event.current.type!=EventType.Repaint)return;
        if(!atlas25)atlas25=UnityEngine.Object.FindObjectOfType<GameMap>();
        if(!atlas25)return;
        if(marked25!=place25){
            marked25=place25;marker25=null;
            foreach(var t in atlas25.GetComponentsInChildren<Transform>(true))
                if(string.Equals(t.name,place25,StringComparison.OrdinalIgnoreCase)){marker25=t;break;}
        }
        if(!marker25||!marker25.gameObject.activeInHierarchy)return;
        var cam=Camera.main;
        foreach(var c in Camera.allCameras)
            if((c.cullingMask&(1<<marker25.gameObject.layer))!=0&&(!cam||c.depth>cam.depth))cam=c;
        if(!cam)return;
        var v=cam.WorldToScreenPoint(marker25.position);
        if(v.z<0)return;
        var center=new Vector2(v.x,Screen.height-v.y);
        foreach(int sign in new[]{-1,1}){
            var wing=center+Vector2.right*sign*7;
            Stroke(center-Vector2.up*12,wing,2,dyes[3]);
            Stroke(wing,center+Vector2.up*12,2,dyes[3]);
        }
    }
    static readonly string[] pages25={"Fellowship","Field notes","Battle record","Keepsakes"};
    void Hall25(Func<float,float,float,float,Rect> r,float s){
        void Line(int n,string v)=>Label(r(210,133+42*n,500,36),Plain(v,56),17*s,n==0?Color.white:dyes[1]);
        bool Do(int n,string v)=>ActionButton(r(246,134+42*n,428,39),v,s*.8f);
        if(ActionButton(r(218,79,86,42),"<",s))page25=(page25+3)%4;
        if(ActionButton(r(622,79,86,42),">",s))page25=(page25+1)%4;
        Label(r(306,79,314,42),pages25[page25],21*s,dyes[1]);
        if(page25==0){
            Line(0,active24?"Linked journey   /   Slot "+Current22:"Choose a partner in Campaign");
            Line(1,Plain(nick!=""?nick:alias,16)+"    /    "+labels[skin]);
            Line(2,Fresh?(buddy==""?"Partner":Plain(buddy,16))+"    /    "+theirSkin25:"Awaiting a traveller");
            Line(3,seconds25/3600+" h  "+seconds25/60%60+" min together     "+areas25+" rooms");
            Line(4,Quality25());
            if(Do(5,myReady?"Ready   /   Cancel":"Ready up")){ToggleReady();sent=0;}
        }else if(page25==1){
            Line(0,areas25+" rooms explored     "+wins25+" Godhome victories");
            Line(1,lastBoss25==""?"No victories recorded":lastBoss25);
            Line(2,"My goal   "+objective);Line(3,"Partner   "+theirGoal);
            Line(4,"Meeting place   "+(place25==""?"None":place25));
            if(active24&&Do(5,place25==""?"Pin this room":"Remove pin"))SharePin25(place25==""?Room22:"");
        }else if(page25==2){
            Line(0,"Your last encounter");Line(1,Stats25());
            Line(2,"Partner");Line(3,peerStats25);
            Line(4,"Escapes count nearby threats on a shadow dash");
            if(Do(5,"Victory album   "+(capture23?"On":"Off"))){capture23=!capture23;WritePrefs23();PlayerPrefs.Save();}
        }else{
            Line(0,"Earn a colour to wear together");
            string[] goals={"Embrace or hold hands","Fall asleep together","Win in Godhome"};
            string[] names={"Moonstone","Wisteria","Amber"};
            int[] colors={0xbfeaff,0xccaaff,0xffc270};
            for(int i=0;i<3;i++){
                if((awards25&(1<<i))==0)Line(i+1,goals[i]);
                else if(Do(i+1,"Wear   "+names[i])){custom23=true;rgb23=colors[i];WritePrefs23();PlayerPrefs.Save();Tell(names[i]);}
            }
            Line(4,Quality25());
            if(Do(5,"Return to party"))tab19=0;
        }
    }
}
