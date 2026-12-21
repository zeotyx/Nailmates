using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Scenes=UnityEngine.SceneManagement.SceneManager;
public sealed partial class SharedBoss {
    bool waiting22,joined22;
    float release22,request22,lastRequest22,force22;
    int repairs22;
    string Room22=>Scenes.GetActiveScene().name;
    IEnumerator Gate22(On.BossSceneController.orig_Start orig,BossSceneController arena){
        if(Running29){
            string stage=Stage29;
            while(arena&&Running29&&stage==Stage29&&!live29)yield return null;
            if(arena&&Running29&&stage==Stage29)yield return orig(arena);
            yield break;
        }
        // Wait before starting the Godhome controller, never inside an attack.
        if(Connected&&Fresh&&wait22&&!(peerFight&&Same&&joined22)){
            waiting22=true;
            release22=Now+45;
            try{
                while(arena&&Connected&&Fresh&&Now<release22&&!(Same&&myReady&&peerReady))
                    yield return null;
            }finally{waiting22=false;}
        }
        if(arena){Begin23(arena);yield return orig(arena);}
    }
    bool wait22=true;
    void Repair22(){
        if(!Same||Hosting||!sync||Now<request22)return;
        request22=Now+.8f;
        catchRoom=Room22;catchUntil=Now+2;
        SocialSend("repair22|"+Room22);
        repairs22++;
    }
    void Snapshot22(string room){
        if(!Hosting||!Same||room!=Room22||Now<lastRequest22)return;
        lastRequest22=Now+.4f;force22=Now+.12f;
        refresh=scan=send=shotScan=0;states.Clear();
    }
    void Rejoin22(){
        if(!Same){joined22=false;return;}
        if(!joined22&&(peerFight||ActiveFight())){
            joined22=true;
            if(!Hosting){ResetHazards();Cleanup(true);last.Clear();Repair22();}
        }
        if(!Hosting&&peerFight&&Now>stream+.35f)Repair22();
    }
    Vector2 smooth22;
    string smoothRoom22="";
    void Smooth22(){
        if(!Same||BenchTogether27){smoothRoom22="";return;}
        float delta=Vector2.Distance(smooth22,partnerPos);
        smooth22=smoothRoom22!=partnerRoom||delta>3.5f||Now-heard>.45f||reduce22?
            partnerPos:Vector2.Lerp(smooth22,partnerPos,1-Mathf.Exp(-Mathf.Lerp(Rate231(),40f,Mathf.Clamp01(delta/2f))*Time.unscaledDeltaTime));
        smoothRoom22=partnerRoom;
        foreach(var p in pipe.ClientApi.ClientManager.Players){
            if(!p.IsInLocalScene||p.Username==alias||!p.PlayerObject)continue;
            var t=p.PlayerObject.transform;
            // Keep the HKMP collision root authoritative. Offset the sprite only.
            var sprite=t.GetComponentInChildren<tk2dSprite>();
            if(!sprite||sprite.transform==t)continue;
            var shift=Vector2.ClampMagnitude(smooth22-(Vector2)t.position,slow231?.23f:.32f);
            if(shift.sqrMagnitude<.0009f)shift=Vector2.zero;
            if(delta<3.5f&&!reduce22){
                visual22=sprite.transform;offset22=shift;visual22.position+=offset22;
            }
            break;
        }
    }
    Transform visual22;Vector3 offset22;
    void Unshift22(){if(visual22)visual22.position-=offset22;visual22=null;}
    readonly HashSet<int> priorShots22=new HashSet<int>();
    readonly HashSet<int> shots22=new HashSet<int>();
    readonly HashSet<int> first22=new HashSet<int>();
    void Expire22(string room){
        foreach(var id in priorShots22)if(!shots22.Contains(id)){
            server.BroadcastInScene("shot3",room+"|end|"+id+"|"+(++sequence),room,new byte[0],true);
            first22.Remove(id);
        }
        priorShots22.Clear();priorShots22.UnionWith(shots22);
    }
    void End22(string[] p){
        if(p[0]!=Room22||p[1]!="end"||!int.TryParse(p[2],out int id)||!long.TryParse(p[3],out long seq))return;
        var k="shot/"+id;
        if(last.TryGetValue(k,out var old)&&seq<=old)return;
        last[k]=seq;Drop(k);
        if(links.TryGetValue(k,out var b)&&b&&!b.GetComponentInParent<HealthManager>()){
            var d=b.GetComponent<DamageHero>();
            if(d&&d.enabled){d.enabled=false;muted.Add(d);}
        }
        links.Remove(k);
    }
    readonly List<int> latency22=new List<int>();
    void Record22(int ms){if(latency22.Count==60)latency22.RemoveAt(0);latency22.Add(ms);}
    string Network22(){
        var values=latency22.ToArray();Array.Sort(values);
        return (ping<0?"Measuring":ping+" ms")+(values.Length==0?"":"    p95 "+values[(values.Length*95+99)/100-1]+" ms")+
        (Fresh?"    Last "+Mathf.RoundToInt((Now-heard)*1000)+" ms":"    No partner")+"    Repairs "+repairs22;
    }
}
