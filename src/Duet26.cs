using System;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public sealed partial class SharedBoss {
    int pet26,otherPet26,score26,rival26,board26,marks26,page26,album26;
    bool help26,peerHelp26,duel26,peerDuel26,hard26,attacking26;
    float next26,boost26,hit26,charge26,otherCharge26,shine26,peerClock26,phase26;
    string area26="",dream26="",winner26="",albumFile26="";
    Texture2D memory26;
    readonly HashSet<int> scaled26=new HashSet<int>();
    readonly Dictionary<tk2dSpriteAnimator,float> speeds26=new Dictionary<tk2dSpriteAnimator,float>();
    static readonly string[] arenas26={"Gruz_Mother","False_Knight","Hornet_1","Mantis_Lords","Dung_Defender","Broken_Vessel","Soul_Master","Watcher_Knights","Radiance","Hive_Knight","Collector","Nosk","Crystal_Guardian","Brooding_Mawlek","Traitor_Lord"};
    static readonly string[] pets26={"None","Glow moth","Dusk moth","Honey moth"};
    static readonly string[] acts26={"Dance","High five","Piggyback","Lean together","Head pat","Cuddle","Hold hands"};
    static readonly string[] chapters26={"Partners","Gestures","Friendly duel","Boss bingo","Memories","Shared dreams"};
    bool Duel26=>Same&&duel26&&peerDuel26&&!InBossRoom()&&!pvp&&down==0&&remoteDown==0;
    bool Ready26=>Same&&help26&&peerHelp26&&down==0&&remoteDown==0&&!InBossRoom();
    static bool Dream26(string room)=>room.StartsWith("Dream_")||room.StartsWith("Dreamers_")||room.StartsWith("GG_")&&room!="GG_Workshop";
    void Reset26(){
        help26=peerHelp26=duel26=peerDuel26=hard26=false;
        otherPet26=score26=rival26=board26=marks26=0;
        charge26=otherCharge26=next26=0;area26=dream26=winner26="";
        Restore26();DropImage26();offered26="";awaiting26=false;peerClock26=0;
    }
    void Restore26(){
        foreach(var entry in speeds26)if(entry.Key)entry.Key.ClipFps=entry.Value;
        speeds26.Clear();scaled26.Clear();
    }
    void Scale26(HealthManager h){
        // Only scale conventional single-body Godhome encounters, once per spawn.
        if(!Hosting||!Same||!hard26||!h||h.hp<100||h.hp>20000||
           (Room22!="GG_Gruz_Mother"&&Room22!="GG_Brooding_Mawlek"&&Room22!="GG_Hive_Knight")||
           !scaled26.Add(h.GetInstanceID()))return;
        h.hp+=h.hp/3;
        var a=h.GetComponent<tk2dSpriteAnimator>();
        if(a&&a.ClipFps>0){speeds26[a]=a.ClipFps;a.ClipFps*=1.08f;}
        foreach(var f in h.GetComponents<PlayMakerFSM>()){
            var v=f.FsmVariables.FindFsmFloat("Idle Time");
            if(v!=null&&v.Value>.25f)v.Value*=.86f;
        }
    }
    void Tag26(bool local){
        if(!Duel26||!Hosting||Now<hit26||Vector2.Distance(HeroController.instance.transform.position,partnerPos)>3.1f)return;
        hit26=Now+.65f;
        if(local)score26++;else rival26++;
        SocialSend("tag26|"+score26+"|"+rival26);
        if(Math.Max(score26,rival26)==3)EndDuel26();
    }
    void EndDuel26(){
        winner26=score26>rival26?"You won":"Partner won";
        duel26=peerDuel26=false;Tell(winner26);next26=0;
    }
    void Consent26(){
        if(!Same||pvp||InBossRoom()){Tell("Meet outside combat with friendly fire off");return;}
        duel26=!duel26;score26=rival26=0;winner26="";next26=0;
        SocialSend("duel26|"+(duel26?"1":"0"));
    }
    void Assist26(){
        if(!Ready26)return;
        var h=HeroController.instance;
        if(!h.cState.onGround||!h.acceptingInput||Vector2.Distance(h.transform.position,partnerPos)>3.4f)return;
        SocialSend("lift26|"+Room22);
    }
    void Lift26(bool automatic){
        var h=HeroController.instance;
        if(!Ready26||!h||Now<boost26||!h.acceptingInput||h.cState.dead||h.cState.hazardDeath||PlayerData.instance.atBench)return;
        Vector2 delta=(Vector2)h.transform.position-partnerPos;
        var body=h.GetComponent<Rigidbody2D>();
        if(delta.magnitude>3.5f||!body)return;
        if(automatic&&(!grounded||body.velocity.y> -12||Mathf.Abs(delta.x)>1.5f||delta.y<0||delta.y>2.4f))return;
        body.velocity=new Vector2(body.velocity.x,automatic?15:24);
        boost26=Now+1.4f;shine26=Now+.45f;sent=0;
        Tell(automatic?"Caught":"Lifted");
    }
    void Charged26(){
        if(!Same||Now<charge26-.7f)return;
        charge26=Now+.95f;SocialSend("art26|"+Room22);
    }
    int Bonus26(){
        if(!Hosting||!Same||!teamBonus||charge26<=0||otherCharge26<=0||charge26<Now||otherCharge26<Now)return 0;
        charge26=otherCharge26=0;shine26=Now+.55f;SocialSend("flare26|"+Room22);Tell("Twin strike");
        return 12;
    }
    void Board26(){
        if(!Hosting||!Fresh)return;
        board26=UnityEngine.Random.Range(1,1000000);marks26=0;next26=0;
    }
    string Cell26(int i)=>arenas26[(board26%arenas26.Length+i*7)%arenas26.Length];
    bool Bingo26(){
        foreach(int line in new[]{7,56,448,73,146,292,273,84})if((marks26&line)==line)return true;
        return false;
    }
    void Win26(string room){
        if(!Hosting||board26==0||!Same||rehearsal22)return;
        for(int i=0;i<9;i++)if(room=="GG_"+Cell26(i))marks26|=1<<i;
        next26=0;if(Bingo26())Tell("Bingo!");
    }
    void Receive26(string[] a){
        if(!Fresh||!HeroController.instance)return;
        string x=a[2];
        if(a[1]=="dream26"||a[1]=="accept26"||a[1]=="start26"){DreamMessage26(a[1],x);return;}
        if(a[1]=="duo26"&&a.Length==9&&int.TryParse(x,out int pet)&&pet>=0&&pet<4){
            otherPet26=pet;peerHelp26=a[3]=="1";
            if(!Hosting&&int.TryParse(a[4],out int b)&&b>=0&&b<=1000000&&int.TryParse(a[5],out int bits)&&bits>=0&&bits<512){
                board26=b;marks26=bits;hard26=a[6]=="1";
                if(int.TryParse(a[7],out int t)&&t>=0&&t<60000){peerClock26=Now;phase26=t*.001f+Mathf.Clamp(ping*.0005f,0,.2f);}
            }
            peerDuel26=Same&&a[8]=="1";
        }
        if(!Same)return;
        if(a[1]=="duel26"&&!InBossRoom()&&!pvp){peerDuel26=x=="1";if(peerDuel26)Tell("Duel invitation   /   Duet");}
        if(a[1]=="touch26"&&x==Room22)Tag26(false);
        if(a[1]=="tag26"&&!Hosting&&duel26&&a.Length==4&&int.TryParse(x,out int r)&&int.TryParse(a[3],out int s)&&r>=0&&r<=3&&s>=0&&s<=3){
            score26=s;rival26=r;if(Math.Max(s,r)==3)EndDuel26();
        }
        if(x!=Room22)return;
        if(a[1]=="lift26")Lift26(false);
        if(a[1]=="art26")otherCharge26=Now+.95f;
        if(a[1]=="flare26"&&!Hosting)shine26=Now+.55f;
    }
    float Rhythm26=>Hosting||peerClock26==0?Now%60:(phase26+Now-peerClock26)%60;
    void Tick26(){
        if(!Fresh||!HeroController.instance){offered26="";awaiting26=false;duel26=peerDuel26=peerHelp26=false;otherPet26=0;return;}
        var h=HeroController.instance;
        if(area26!=Room22){Restore26();area26=Room22;duel26=peerDuel26=false;charge26=otherCharge26=0;}
        if(!Same||Now>expires26||Room22!="GG_Workshop"){offered26="";awaiting26=false;}
        if((duel26||peerDuel26)&&(!Same||pvp||down!=0||remoteDown!=0||InBossRoom()))duel26=peerDuel26=false;
        if(Now>=next26){
            next26=Now+.8f;
            SocialSend("duo26|"+pet26+"|"+(help26?1:0)+"|"+board26+"|"+marks26+"|"+(hard26?1:0)+"|"+(int)((Now%60)*1000)+"|"+(duel26?1:0));
        }
        if(!Same&&Dream26(partnerRoom)&&peerFight&&dream26!=partnerRoom){dream26=partnerRoom;Tell("Partner dreaming   /   Duet to follow");}
        if(Same)dream26="";
        if(!Same||book||MenuActive()||!GameManager.instance||GameManager.instance.IsGamePaused())return;
        if(Input.GetKeyDown(KeyCode.G)||Input.GetKeyDown(KeyCode.JoystickButton8))Assist26();
        if(Ready26)Lift26(true);
        bool slash=h.cState.attacking;
        if(Duel26&&slash&&!attacking26){
            if(Hosting)Tag26(true);else SocialSend("touch26|"+Room22);
        }
        attacking26=slash;
        var anim=h.GetComponent<tk2dSpriteAnimator>();
        string clip=anim&&anim.CurrentClip!=null?anim.CurrentClip.name:"";
        if(clip=="Great Slash"||clip=="Dash Slash"||clip.StartsWith("Cyclone"))Charged26();
    }
    void Draw26(){
        if(!Fresh||!Camera.main||!HeroController.instance||MenuActive()||MapOpen||Event.current.type!=EventType.Repaint)return;
        var h=HeroController.instance;
        if(!photo&&Duel26)Label(new Rect(0,49,Screen.width,36),score26+"    /    First to three    /    "+rival26,18,dyes[3]);
        if(!photo&&Ready26)Label(new Rect(0,Screen.height-59,Screen.width,25),"G    Lift partner    /    Catch enabled",15,dyes[1]);
        if(hide22&&!photo)return;
        Vector2 me=ScreenAt(h.transform.position);
        float u=Mathf.Abs(ScreenAt(h.transform.position+Vector3.up).y-me.y);
        void Moth(Vector2 at,int id,float side){
            if(id==0)return;
            var col=dyes[id];
            float t=reduce22?0:Rhythm26*Mathf.PI*2;
            var c=at+new Vector2(side*1.1f,-1.7f+.15f*Mathf.Sin(t))*u;
            float w=u*(.26f+.08f*Mathf.Cos(3*t));
            foreach(int d in new[]{-1,1}){
                var tip=c+new Vector2(d*w,-u*.18f);
                Stroke(c,tip,u*.13f,col);Stroke(c,tip+Vector2.up*u*.27f,u*.075f,col);
                Stroke(c,tip,u*.035f,Color.white);
            }
            Stroke(c-Vector2.up*u*.08f,c+Vector2.up*u*.12f,u*.09f,Color.white);
        }
        Moth(me,pet26,Hosting?-1:1);
        if(!Same)return;
        var partner=ScreenAt(partnerPos);
        Moth(partner,otherPet26,Hosting?1:-1);
        if(Now<shine26&&!reduce22){
            var mid=(me+partner)*.5f;
            float f=Mathf.Clamp01((shine26-Now)*2);
            for(int i=0;i<12;i++){
                float angle=i*Mathf.PI/6;
                Vector2 v=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle))*u;
                Stroke(mid+v*(1-f),mid+v*(1+f),2*f,dyes[3]);
            }
        }
    }
}
