using System;
using UnityEngine;
using System.Reflection;

// Both travellers must be present at the Hall of Gods and explicitly agree.
// Only local statue assets are allowed to initialize the native challenge.
public sealed partial class SharedBoss {
    int selected26;
    string offered26="";
    float expires26;
    BossStatue Statue26(string scene){
        if(!Same||Room22!="GG_Workshop"||!active24||down!=0||remoteDown!=0||!Safe24)return null;
        if(Array.IndexOf(arenas26,scene)<0)return null;
        foreach(var b in Resources.FindObjectsOfTypeAll<BossStatue>())
            if(b&&b.gameObject.scene.name==Room22&&b.bossScene&&b.bossScene.sceneName=="GG_"+scene)
                return b;
        return null;
    }
    void Offer26(){
        if(!Hosting)return;
        var scene=arenas26[selected26];
        if(!Statue26(scene)){Tell("Meet at the linked Hall of Gods");return;}
        offered26=scene;expires26=Now+25;SocialSend("dream26|"+scene);Tell("Waiting for your partner");
    }
    void Accept26(){
        if(Hosting||expires26<Now||!Statue26(offered26))return;
        SocialSend("accept26|"+offered26);awaiting26=true;Tell("Waiting for host");
    }
    bool awaiting26;
    void DreamMessage26(string action,string scene){
        if(!Same||Room22!="GG_Workshop")return;
        if(action=="dream26"&&!Hosting&&Array.IndexOf(arenas26,scene)>=0){
            offered26=scene;expires26=Now+25;awaiting26=false;
            Tell("Dream invitation   /   Duet");return;
        }
        if(offered26==""||scene!=offered26||Now>expires26)return;
        if(Hosting?action!="accept26":action!="start26"||!awaiting26)return;
        var statue=Statue26(scene);if(!statue)return;
        offered26="";awaiting26=false;
        var obj=new GameObject("Nailmates dream challenge");
        obj.SetActive(false);
        try{
            var ui=obj.AddComponent<BossChallengeUI>();
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
            typeof(BossChallengeUI).GetField("bossStatue",flags).SetValue(ui,statue);
            typeof(BossChallengeUI).GetMethod("LoadBoss",flags,null,new[]{typeof(int),typeof(bool)},null).Invoke(ui,new object[]{0,false});
            if(BossSceneController.SetupEvent==null){Tell("Dream unavailable");return;}
            if(Hosting)SocialSend("start26|"+scene);
            book=false;myReady=true;sent=0;
            GameManager.instance.ChangeToScene("GG_"+scene,"door1",0f);
        }catch(Exception e){LogError(e.Message);Tell("Dream setup failed");}
        finally{UnityEngine.Object.Destroy(obj);}
    }
}
