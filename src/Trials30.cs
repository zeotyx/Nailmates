using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class SharedBoss {
    int radius30,guardHits30,lights30,statsIndex30,phaseStep30;
    float phaseDue30,hallDue30,targetDue30,stageTime30;
    bool lifted30,phaseReady30,originSet30,finished30;
    Vector2 origin30;
    readonly List<Vector2> lightsAt30=new List<Vector2>();
    readonly Dictionary<HutongGames.PlayMaker.FsmGameObject,GameObject> targets30=new Dictionary<HutongGames.PlayMaker.FsmGameObject,GameObject>();
    bool HallGame30=>Running29&&(mode29==10||mode29==11);
    bool Seeking30=>HallGame30&&mode29==10&&Hosting&&live29&&elapsed29<12;
    bool PracticeShield30=>Running29&&(mode29==8||mode29==9)&&!phaseReady30;
    int Radius30=>20+radius30*20;
    string Range30=>"Hall radius   "+Radius30;
    string Status30{
        get{
            switch(mode29){
                case 8:case 9:return phaseReady30?"Practice":"Preparing phase";
                case 10:return elapsed29<12?(Hosting?"Wait   ":"Hide   ")+Mathf.CeilToInt(12-elapsed29):"Seek   "+Mathf.Max(0,Mathf.CeilToInt(72-elapsed29))+" s";
                case 11:return lights30+" / 5    "+Mathf.Max(0,Mathf.CeilToInt(90-elapsed29))+" s";
                case 12:return "Guest   "+guardHits30+" / 3";
                default:return "Wave "+(wave29+1)+" / 5";
            }
        }
    }
    void Send30(string s)=>SocialSend("echo30|"+s);
    void Read30(string[] a){
        if(a.Length<4)return;
        if(a[2]=="look"){PeerLook30(a);return;}
        if(a[2]=="fx"){PeerFx30(a);return;}
        if(a[2]=="bag"&&Fresh&&Now>=askDue30){askDue30=Now+15;bagUntil30=Now+15;Tell("Inventory request   /   Display and privacy   /   Partner inventory");return;}
        if(!Running29||a[3]!=Stage29)return;
        if(a[2]=="guard"&&mode29==12&&Hosting&&a.Length==5&&int.TryParse(a[4],out int hits)&&hits>=0&&hits<=guardHits30)guardHits30=hits;
        if(Hosting)return;
        if(a[2]=="hidden"&&mode29==10){elapsed29=72;fail29=true;return;}
        if(a[2]=="phase"&&(mode29==8||mode29==9))phaseReady30=true;
        if(!HallGame30||a[2]!="hall"||a.Length!=9||!Number(a[4],out float x)||!Number(a[5],out float y)||
           !int.TryParse(a[6],out int count)||count<0||count>5||!Number(a[7],out float u)||!Number(a[8],out float v))return;
        origin30=new Vector2(x,y);originSet30=true;lights30=count;
        lightsAt30.Clear();lightsAt30.Add(new Vector2(u,v));
    }
    void RestoreTargets30(){
        foreach(var pair in targets30)if(pair.Value)pair.Key.Value=pair.Value;
        targets30.Clear();
    }
    void Prepare30(){
        RestoreTargets30();
        lifted30=originSet30=phaseReady30=finished30=false;lightsAt30.Clear();
        phaseStep30=lights30=0;guardHits30=3;phaseDue30=hallDue30=targetDue30=0;
        if(!HallGame30||!Hosting)return;
        origin30=HeroController.instance.transform.position;originSet30=true;
        if(mode29!=11)return;
        // Put each light at a real statue approach and skip duplicate dream gates.
        foreach(var statue in Resources.FindObjectsOfTypeAll<BossStatue>().Where(b=>b&&b.gameObject.scene.name==Hall29&&b.dreamReturnGate).OrderBy(b=>Guid.NewGuid())){
            Vector2 point=statue.dreamReturnGate.transform.position;
            if(Vector2.Distance(origin30,point)>Radius30||lightsAt30.Any(q=>Vector2.Distance(point,q)<2))continue;
            lightsAt30.Add(point);if(lightsAt30.Count==5)break;
        }
        if(lightsAt30.Count<5){Tell("Meet near the statues or increase the range");fail29=true;}
    }
    string Stat30(string room)=>"nm30."+local24+"."+room+".";
    void Entered30(){
        stageTime30=Now;
        if(HallGame30)return;
        string key=Stat30(Target29)+"attempts";
        PlayerPrefs.SetInt(key,PlayerPrefs.GetInt(key)+1);
    }
    void ClearStage30(){
        if(finished30||!live29||HallGame30||!Profile29)return;
        finished30=true;
        string key=Stat30(Target29);
        PlayerPrefs.SetInt(key+"wins",PlayerPrefs.GetInt(key+"wins")+1);
        int ms=Math.Max(1,Mathf.RoundToInt((Now-stageTime30)*1000));
        if(mode29>=8||mode29==3||rules29!="0000")return;
        if(ms<PlayerPrefs.GetInt(key+"best",int.MaxValue))PlayerPrefs.SetInt(key+"best",ms);
    }
    void Finish30(){RestoreTargets30();if(Profile29)PlayerPrefs.Save();}
    void Stats30(Func<float,float,float,float,Rect> r,float s){
        if(bosses29.Count==0)return;
        statsIndex30%=bosses29.Count;
        string room=bosses29[statsIndex30],key=Stat30(room);
        if(Choice24(r(230,120,464,43),Name29(room),s))statsIndex30=(statsIndex30+1)%bosses29.Count;
        Ornament261(r(462,185,0,0).center,s);
        Label(r(222,212,480,37),"Attempts   "+PlayerPrefs.GetInt(key+"attempts")+"      Clears   "+PlayerPrefs.GetInt(key+"wins"),19*s,Color.white);
        int best=PlayerPrefs.GetInt(key+"best");
        Label(r(222,259,480,37),best>0?"Best standard clear   "+Time29(best):"No standard clear yet",18*s,dyes[1]);
    }
    void Trial30(){
        if(!Same||Room22!=Target29||!HeroController.instance||fail29)return;
        if(mode29==10&&Hosting&&elapsed29<12&&originSet30){
            var hero=HeroController.instance;
            if(Vector2.Distance(hero.transform.position,origin30)>.25f){
                var body=hero.GetComponent<Rigidbody2D>();
                if(body){body.velocity=Vector2.zero;body.position=origin30;}
            }
        }
        if(HallGame30){if(Hosting)HallTick30();return;}
        if(PracticeShield30){
            // The abyss only recedes once the hero reaches the upper platform.
            // Move each client once, after the arena has created the platforms.
            if(mode29==8&&!lifted30){
                foreach(var boss in bosses.Values){
                    if(!boss||!boss.name.EndsWith("Radiance"))continue;
                    var control=Control(boss);
                    if(!control||control.ActiveStateName!="Abyss Antic"&&control.ActiveStateName!="Abyss Up")continue;
                    var hero=HeroController.instance;
                    var rb=hero.GetComponent<Rigidbody2D>();
                    if(rb&&hero.transform.position.y<45){
                        rb.velocity=Vector2.zero;
                        rb.position=new Vector2(Hosting?60f:62f,47f);
                    }
                    lifted30=true;break;
                }
            }
            if(Now-intro29>75){Tell("Phase unavailable");fail29=true;return;}
            if(Hosting&&Now>phaseDue30&&Now-intro29>2)Advance30();
        }
        if(Hosting&&Now>=targetDue30&&mode29!=8&&mode29!=9){
            targetDue30=Now+2;TargetPartner30();
        }
    }
    void TargetPartner30(){
        // Limit reassignment to explicit actor targets, leaving scripted points alone.
        var hero=HeroController.instance.gameObject;
        var peer=PeerObject30();
        if(!peer||remoteDown!=0){RestoreTargets30();return;}
        foreach(var h in bosses.Values){
            if(!h||!h.isActiveAndEnabled||h.hp<=0)continue;
            var f=Control(h);if(!f)continue;
            var target=f.FsmVariables.FindFsmGameObject("Target");
            if(target==null||target.Value!=hero&&target.Value!=peer)continue;
            if(!targets30.ContainsKey(target)){
                if(target.Value!=hero)continue;
                targets30.Add(target,hero);
            }
            Vector2 pos=h.transform.position;
            float local=Vector2.Distance(hero.transform.position,pos),other=Vector2.Distance(partnerPos,pos);
            if(down==0&&h==attacked31&&Now<until31)target.Value=guestHit31?peer:hero;
            else if(down!=0||other+2<local)target.Value=peer;
            else if(local+2<other)target.Value=hero;
        }
    }
    void Advance30(){
        phaseDue30=Now+.5f;
        foreach(var h in bosses.Values){
            if(!h||h.hp<=0||!h.isActiveAndEnabled||h.gameObject.scene.name!=Target29)continue;
            if(mode29==9){
                if(h.hp<100)continue;
                h.hp=Math.Max(1,h.hp/3);phaseReady30=true;
            }else{
                var f=h.GetComponents<PlayMakerFSM>().FirstOrDefault(b=>b.FsmName=="Phase Control");
                if(!f)continue;
                if(phaseStep30==4){
                    if(f.ActiveStateName!="Set Ascend")return;
                    phaseReady30=true;
                }else{
                    int step=phaseStep30+1;
                    // A native gate can already have advanced while this scene was loading.
                    for(int i=step+1;i<=4;i++)if(f.ActiveStateName=="Idle "+i){phaseStep30=i-1;return;}
                    if(f.ActiveStateName!="Idle "+step)return;
                    var threshold=f.FsmVariables.FindFsmInt(RadThreshold[step-1]);
                    if(threshold==null||threshold.Value<1||f.Fsm.GetState("Check "+step)==null)return;
                    h.hp=Math.Min(h.hp,threshold.Value);f.SetState("Check "+step);phaseStep30++;return;
                }
            }
            if(phaseReady30){Send30("phase|"+Stage29);stageTime30=Now;return;}
        }
    }
    void HallTick30(){
        Vector2 me=HeroController.instance.transform.position;
        if(Vector2.Distance(me,origin30)>Radius30||Vector2.Distance(partnerPos,origin30)>Radius30){
            Tell("Outside the agreed range");fail29=true;return;
        }
        bool found=false;
        if(mode29==10){
            if(elapsed29>=72){Send30("hidden|"+Stage29);fail29=true;return;}
            found=elapsed29>=12&&Vector2.Distance(me,partnerPos)<2.2f;
        }else{
            if(elapsed29>=90||lightsAt30.Count<5){fail29=true;return;}
            var point=lightsAt30[lights30];
            if(Vector2.Distance(me,point)<2.6f||Vector2.Distance(partnerPos,point)<2.6f){
                lights30++;hallDue30=0;found=lights30==5;
            }
        }
        if(found){Send29("finish|"+Stage29+"|"+Mathf.RoundToInt(elapsed29*1000));End29(true);return;}
        if(Now<hallDue30)return;
        hallDue30=Now+1;
        Vector2 goal=mode29==11?lightsAt30[lights30]:origin30;
        Send30(string.Format(inv,"hall|{0}|{1:R}|{2:R}|{3}|{4:R}|{5:R}",Stage29,origin30.x,origin30.y,lights30,goal.x,goal.y));
    }
    void DrawHall30(){
        if(!HallGame30||!live29||!Camera.main||!HeroController.instance)return;
        if(Seeking30){
            var old=GUI.color;GUI.color=new Color(.01f,.025f,.055f,1);
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;
            Ornament261(new Vector2(Screen.width/2,Screen.height/2),Scale261);
        }
        if(!originSet30)return;
        float distance=Vector2.Distance(origin30,HeroController.instance.transform.position);
        Label(new Rect(0,Screen.height*.8f,Screen.width,34),"Range   "+Mathf.CeilToInt(distance)+" / "+Radius30,18,distance>Radius30-5?dyes[3]:Color.white);
        if(mode29!=11||lightsAt30.Count==0)return;
        var p=ScreenAt(lightsAt30[Hosting?lights30:0]);
        p.x=Mathf.Clamp(p.x,30,Screen.width-30);p.y=Mathf.Clamp(p.y,55,Screen.height-30);
        Star30(p,reduce22?12:12+Mathf.Sin(Now*3)*3,dyes[3]);
    }
}
