using System;
using UnityEngine;
public sealed partial class SharedBoss {
    string area28="",spellKey28="",otherSpell28="";
    bool slash28,dash28,helpShade28,otherHelp28;
    float ward28,block28,spellAt28,otherAt28,hitAt28,next28,dream28,remoteDream28,shadeAt28,remoteShade28;
    int dreamTarget28,knockdown28;
    HealthManager shade28;
    Vector2 shadePos28;
    bool Near28(float radius)=>Same&&HeroController.instance&&
        Vector2.Distance(HeroController.instance.transform.position,partnerPos)<=radius;
    void Reset28(){
        area28=spellKey28=otherSpell28="";
        ward28=block28=spellAt28=otherAt28=hitAt28=next28=dream28=remoteDream28=shadeAt28=remoteShade28=0;
        slash28=dash28=helpShade28=otherHelp28=false;
        shade28=null;ClearOffers28();
    }
    void Pulse28(string kind)=>SocialSend("bond28|"+Room22+"|"+kind);
    bool Guard28(int hazard){
        if(hazard!=1||!teamBonus||!Near28(4)||down!=0||remoteDown!=0||Time.time>=ward28||Time.time<block28)return false;
        ward28=0;block28=Time.time+2;News27("Partner guard");Pulse28("guard");return true;
    }
    // Resolve only the second matching spell impact, on the host.
    int Combine28(HealthManager target,bool remote){
        if(!Hosting||!Same||!teamBonus||!Recognize(target))return 0;
        string key=Key(target);
        if(remote){otherSpell28=key;otherAt28=Now;}
        else {spellKey28=key;spellAt28=Now;}
        if(Now<hitAt28||spellKey28!=otherSpell28||Now-spellAt28>.85f||Now-otherAt28>.85f)return 0;
        spellKey28=otherSpell28="";hitAt28=Now+.85f;
        shine26=Now+.6f;News27("Combined spell");Pulse28("burst");
        return 12;
    }
    void BondRead28(string[] a){
        if(!Same||a.Length<4||a[2]!=Room22||!HeroController.instance)return;
        switch(a[3]){
            case "parry":case "dash":
                if(teamBonus&&Near28(4)&&Time.time>=block28&&down==0&&remoteDown==0)
                    ward28=Time.time+(a[3]=="dash"?.4f:.22f);
                break;
            case "guard":News27("Partner protected");break;
            case "burst":if(!Hosting){shine26=Now+.6f;News27("Combined spell");}break;
            case "dream":
                if(a.Length==5&&int.TryParse(a[4],out int id)&&id==down&&down!=0&&remoteDown==0&&Near28(5)&&!Carried){
                    remoteDream28=Now+.7f;News27("Dream Nail rescue");
                }
                break;
            case "shade":
                if(a.Length!=7||!active24||!helpShade28)return;
                otherHelp28=true;
                if(Number(a[4],out float x)&&Number(a[5],out float y)&&a[6]=="1"){
                    shadePos28=new Vector2(x,y);remoteShade28=Now+1;
                }else remoteShade28=0;
                break;
            case "strike":
                if(!Linked28||!helpShade28||!otherHelp28||!shade28||!shade28.isActiveAndEnabled||
                   shade28.hp<=0||Now<shadeAt28||PlayerData.instance.shadeScene!=Room22||
                   Vector2.Distance(partnerPos,shade28.transform.position)>3.5f)return;
                shadeAt28=Now+.42f;
                // Let the owner's native Shade death sequence restore soul and Geo.
                shade28.Hit(new HitInstance{Source=HeroController.instance.gameObject,AttackType=AttackTypes.Nail,
                    DamageDealt=5,Multiplier=1,Direction=0,MagnitudeMultiplier=1});
                break;
        }
    }
    void Tick28(){
        if(Now>=expires28)pending28=choice28=invite28="";
        if(Now>=giftUntil28)incoming28=-1;
        if(!Same||!HeroController.instance||PlayerData.instance==null){
            if(area28!="")Reset28();
            return;
        }
        if(area28!=Room22){Reset28();area28=Room22;}
        if(!active24){ClearOffers28();helpShade28=otherHelp28=false;}
        var h=HeroController.instance;
        if(helpShade28&&Linked28&&Now>=next28){
            next28=Now+.6f;
            if(PlayerData.instance.shadeScene!=Room22)shade28=null;
            else if(!shade28){
                foreach(var shade in UnityEngine.Object.FindObjectsOfType<EnemyHitEffectsShade>()){
                    if(shade.gameObject.scene!=h.gameObject.scene)continue;
                    shade28=shade.GetComponent<HealthManager>();if(shade28)break;
                }
            }
            Vector3 at=shade28?shade28.transform.position:Vector3.zero;
            Pulse28("shade|"+at.x.ToString("R",inv)+"|"+at.y.ToString("R",inv)+"|"+(shade28?"1":"0"));
        }
        if(book||photo||MenuActive()||Time.timeScale<=0||down!=0||h.cState.dead){dream28=0;return;}
        var c=h.cState;
        if(c.attacking&&!slash28){
            if(teamBonus&&Near28(4))Pulse28("parry");
            if(helpShade28&&Linked28&&Now<remoteShade28&&Vector2.Distance(h.transform.position,shadePos28)<3)Pulse28("strike");
        }
        if(c.dashing&&!dash28&&teamBonus&&Near28(4))Pulse28("dash");
        slash28=c.attacking;dash28=c.dashing;
        bool hold=PlayerData.instance.hasDreamNail&&remoteDown!=0&&Near28(5)&&
            GameManager.instance.inputHandler.inputActions.dreamNail.IsPressed;
        if(!hold){dream28=0;return;}
        if(dream28==0||dreamTarget28!=remoteDown){dream28=Time.time;dreamTarget28=remoteDown;}
        if(Time.time-dream28>=.85f){Pulse28("dream|"+remoteDown);dream28=Time.time+.5f;}
    }
    void Hints28(){
        if(!Same||!hints22||photo||book||!HeroController.instance||!Camera.main)return;
        if(remoteDown!=0&&Near28(5)&&PlayerData.instance.hasDreamNail)
            Label(new Rect(0,Screen.height*.8f,Screen.width,26),"Hold Dream Nail to revive",18,Color.white);
        if(helpShade28&&Now<remoteShade28){
            var at=ScreenAt(shadePos28);
            Label(new Rect(at.x-95,at.y-56,190,28),"Partner's Shade",16,dyes[1]);
        }
    }
    void Team28(Func<float,float,float,float,Rect> r,float s){
        bool Row(int i,string t)=>Choice24(r(230,110+i*46,464,42),t,s*.85f);
        void Line(int i,string t)=>Label(r(220,110+i*46,484,42),t,s*16,dyes[1]);
        Line(0,"With team strikes on, slash or dash near your partner");
        Line(1,"Block one hit every two seconds");
        Line(2,"Hit the same boss with spells within 0.85 s for +12");
        Line(3,"Hold Dream Nail beside a fallen partner");
        if(Row(4,"Help recover Shades    "+OnOff(helpShade28))){
            if(Linked28){helpShade28=!helpShade28;otherHelp28=false;remoteShade28=0;next28=0;}
            else Tell("Meet in a linked campaign outside combat");
        }
        Line(5,helpShade28&&otherHelp28?"Slash near their Shade. Its owner keeps the Geo.":"Both players must opt in for this room");
    }
}
