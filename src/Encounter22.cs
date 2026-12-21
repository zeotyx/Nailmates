using UnityEngine;
using System;
using System.Collections.Generic;
public sealed partial class SharedBoss {
    readonly Dictionary<string,HealthManager> bugs22=new Dictionary<string,HealthManager>();
    float bugScan22,bugSend22;
    long bugSequence22;
    void Bugs22(){
        if(!Same||!sync||Room22!="Crossroads_01"){bugs22.Clear();bugSequence22=0;return;}
        if(Now>=bugScan22){
            bugScan22=Now+1;
            foreach(var h in UnityEngine.Object.FindObjectsOfType<HealthManager>()){
                if(!h||h.hp<=0||h.hp>=100||h.gameObject.scene.name!=Room22||Recognize(h))continue;
                string key=BugKey22(h);
                if(key.Length<145)bugs22[key]=h;
            }
        }
        if(!Hosting||Now<bugSend22)return;
        bugSend22=Now+.1f;
        foreach(var item in bugs22){
            var h=item.Value;
            var pos=h?h.transform.position:Vector3.zero;
            pipe.Broadcast("bug22",string.Format(inv,"{0}|{1}|{2}|{3:R}|{4:R}",++sequence,item.Key,h?Math.Max(0,h.hp):0,pos.x,pos.y),true,false);
        }
    }
    static string BugKey22(HealthManager h){
        var t=h.transform;string key=t.name;
        while(t.parent){key=t.GetSiblingIndex()+"/"+key;t=t.parent;}
        return t.name+"/"+key;
    }
    void ReadBug22(string packet){
        if(!sync||Hosting||!Same||Room22!="Crossroads_01"||packet==null||packet.Length>240)return;
        var a=packet.Split('|');
        if(a.Length!=5||!long.TryParse(a[0],out long seq)||seq<=bugSequence22||
            !bugs22.TryGetValue(a[1],out var h)||!h||h.hp<=0||!int.TryParse(a[2],out int life)||life<0||life>99||
            !Number(a[3],out float x)||!Number(a[4],out float y))return;
        bugSequence22=seq;
        h.hp=life;
        if(life==0){h.Die(null,AttackTypes.Generic,true);return;}
        var p=h.transform.position;var goal=new Vector3(x,y,p.z);
        h.transform.position=Vector3.Distance(p,goal)>3?goal:Vector3.Lerp(p,goal,.65f);
    }

    bool Rider22=>paired==4&&!Hosting;
    bool Mount22=>paired==4&&Hosting;
    bool Sleep22=>paired==5&&Now-pairStart>2;
    void Pair22(){
        if(!Same||paired<4||paired>5)return;
        var h=HeroController.instance;
        if((paired==5&&!Still())||(Rider22&&(h.cState.attacking||h.cState.dashing))){
            RequestPair(0);return;
        }
        if(Rider22||paired==5&&!Hosting){
            var next=partnerPos+(Rider22?Vector2.up*1.35f:Vector2.right*1.62f);
            if(Physics2D.OverlapBox(next,new Vector2(.7f,1.3f),0,1<<8)){RequestPair(0);return;}
            var rb=h.GetComponent<Rigidbody2D>();
            rb.velocity=Vector2.zero;rb.position=next;
        }
    }

    // Only the two target Godhome arenas can enter this practice mode.
    int practice22,remotePractice22;
    float practiceUntil22,otherPracticeUntil22;
    bool PracticeRoom22=>Room22=="GG_Radiance"||Room22=="GG_Ghost_No_Eyes";
    bool rehearsal22;
    int checkpointHP22,practiceScene22;
    string checkpointState22,checkpointBoss22;
    Vector3 checkpointPos22;
    void RetryPhase22(HealthManager h){
        h.hp=checkpointHP22;h.transform.position=checkpointPos22;
        var f=Control(h);
        if(f&&f.Fsm.GetState(checkpointState22)!=null)f.SetState(checkpointState22);
        refresh=0;send=0;ResetHazards();Cleanup(true);
        Tell("Practice checkpoint restored");
    }
    void PracticeDeath22(On.HealthManager.orig_Die orig,HealthManager h,float? angle,AttackTypes attack,bool ignore){
        if(rehearsal22&&practiceScene22==scene&&PracticeRoom22&&Key(h)==checkpointBoss22){RetryPhase22(h);return;}
        orig(h,angle,attack,ignore);
    }
    void Practice22(){
        if(practiceScene22!=scene||!PracticeRoom22)rehearsal22=false;
        if(!Same||!PracticeRoom22){practice22=remotePractice22=0;return;}
        if(practice22==0||practice22!=remotePractice22||Now>practiceUntil22||Now>otherPracticeUntil22||MenuActive()||book)return;
        if(!ActiveFight())return;
        int choice=practice22;
        practice22=remotePractice22=0;
        if(choice==1){rehearsal22=false;GameManager.instance.ChangeToScene(Room22,"door1",0f);return;}
        foreach(var h in bosses.Values){
            if(!h||!h.isActiveAndEnabled)continue;
            var f=Control(h);
            if(!f)continue;
            if(choice==2){
                if(rehearsal22&&checkpointBoss22==Key(h)){RetryPhase22(h);return;}
                checkpointState22=f.ActiveStateName;checkpointHP22=h.hp;checkpointPos22=h.transform.position;
                checkpointBoss22=Key(h);practiceScene22=scene;rehearsal22=true;
                Tell("Practice checkpoint set");return;
            }
            foreach(var v in f.FsmVariables.IntVariables)if(PhaseVar(v.Name)&&v.Value==choice-1){
                if(rehearsal22&&checkpointBoss22==Key(h)){RetryPhase22(h);return;}
                checkpointState22=f.ActiveStateName;checkpointHP22=h.hp;checkpointPos22=h.transform.position;
                checkpointBoss22=Key(h);practiceScene22=scene;rehearsal22=true;
                Tell("Practice checkpoint set");return;
            }
        }
        Tell("Reach the selected phase first");
    }
}
