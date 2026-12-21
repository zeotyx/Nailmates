using UnityEngine;
using System;
using System.Collections.Generic;
using Scenes=UnityEngine.SceneManagement.SceneManager;
public sealed partial class SharedBoss {
 readonly string[] gestures={"Wave","Bow","Laugh","Heart","Sit"};
 int mine=-1,theirs=-1,arena=-1,ownHits,otherHits,totalLife,liveLife;
 float myUntil,theirUntil,scoreAt,nextScore;
 bool spectating,arrow;
 Texture2D mask;
 HealthManager focus;
 readonly Dictionary<HealthManager,int[]> scores=new Dictionary<HealthManager,int[]>();
 void Credit(HealthManager h,int n,bool guest){
    if(!h||!Recognize(h))return;
    if(!scores.TryGetValue(h,out var s))scores[h]=s=new[]{0,0,h.hp+(guest?0:n)};
    if(!guest)damage22+=n;
    s[guest?1:0]+=n;focus=h;nextScore=0;
 }
 void SocialSend(string msg){if(Connected)try{pipe.Broadcast("social19",token+"|"+msg,true,true);}catch(InvalidOperationException){}}
 void Gesture(int i){if(i<0||i>=5)return;if(i!=3&&want!=0)RequestPair(0);if(i==3){mine=i;myUntil=Now+3;SocialSend("e|3");return;}
    if(pose==4&&i==4){autoSit=peerPose==4;ChangePose(-1);return;}
    if(Still())ChangePose(i);}
 void SocialMessage(string msg){
    if(msg==null||msg.Length>300)return;var a=msg.Split('|');
    if(a.Length<3||a[0]==token)return;
    Receive26(a);Receive25(a);Read19(a);CampaignMessage22(a);if(a[1]=="repair22")Snapshot22(a[2]);

    if(a[1]=="pair"&&a.Length==3&&int.TryParse(a[2],out int req)&&req>=0&&req<=7)peerWant=req;
    if(a[1]=="ping"&&int.TryParse(a[2],out int probeId))pipe.Broadcast("social19",token+"|pong|"+probeId,false,false);
    if(a[1]=="pong"&&a[2]==probe.ToString()){ping=(int)((Now-pingStart)*1000);Record22(ping);Reply25(true);nextPing=Now+1.5f;probe++;}
    if(a[1]=="skin"&&a.Length==4&&int.TryParse(a[2],out int sn)&&int.TryParse(a[3],out int sid))LearnSkin(a[0],sn,sid);
    if(a[1]=="pose"&&a.Length==4)ReadPose(a[2],a[3]);
    if(a[1]=="e"&&int.TryParse(a[2],out int i)&&i>=0&&i<5){theirs=i;theirUntil=Now+3;}
    if(a[1]=="b"&&!Hosting&&a.Length==7&&a[2]==Scenes.GetActiveScene().name&&int.TryParse(a[3],out int life)&&int.TryParse(a[4],out int max)&&int.TryParse(a[5],out int host)&&int.TryParse(a[6],out int guest)&&max>0&&life>=0){
        liveLife=life;totalLife=max;ownHits=guest;otherHits=host;scoreAt=Now+1;
    }
 }
 void SocialTick(){
    SessionTick();
    int id=Scenes.GetActiveScene().handle;
    if(id!=arena||!Connected){arena=id;scores.Clear();focus=null;scoreAt=0;ownHits=otherHits=0;mine=theirs=-1;pose=peerPose=peerChange=-1;change++;}
    if(!Connected||!HeroController.instance)return;
    PoseTick();
    if(!MenuActive())for(int i=0;i<5;i++)if(Press19(i))Gesture(i);
    if(!Hosting||Now<nextScore)return;
    nextScore=Now+.12f;
    if(!focus||focus.hp<=0||!focus.isActiveAndEnabled){
        focus=null;foreach(var h in bosses.Values)if(h&&h.hp>0&&h.isActiveAndEnabled){focus=h;break;}
    }
    if(!focus)return;
    if(!scores.TryGetValue(focus,out var s)){
        if(Fresh&&multiplier>100)focus.hp=Mathf.CeilToInt(focus.hp*multiplier/100f);
        scores[focus]=s=new[]{0,0,focus.hp};
    }
    liveLife=focus.hp;totalLife=s[2]=Math.Max(s[2],liveLife);ownHits=s[0];otherHits=s[1];scoreAt=Now+1;
    if(Same)SocialSend("b|"+Scenes.GetActiveScene().name+"|"+liveLife+"|"+totalLife+"|"+ownHits+"|"+otherHits);
 }
 internal void Watch(){
    var c=Camera.main;
    spectating=!Carried&&down!=0&&Same&&remoteDown==0&&c;
    if(spectating){var p=c.transform.position;c.transform.position=new Vector3(partnerPos.x,partnerPos.y,p.z);}
 }
 int lastMasks23=-1;float pulse23;
 void Masks(Rect r){
    if(!mask){
        mask=new Texture2D(40,44,TextureFormat.RGBA32,false);
        for(int x=0;x<40;x++)for(int y=0;y<44;y++){
            float u=Mathf.Abs(x-19.5f),v=y-17;
            bool face=u*u+v*v<284 || (v>4&&v<25&&Mathf.Abs(u-14+0.013f*(v-11)*(v-11))<(26-v)*.25f);
            bool eye=(u-6)*(u-6)*2+(v+2)*(v+2)<23;
            mask.SetPixel(x,y,face?(eye?Color.black:Color.white):Color.clear);
        }mask.Apply();
    }
    if(lastMasks23!=hp+blue){pulse23=Now;lastMasks23=hp+blue;}
    float pulse=reduce22?1:1+.16f*Mathf.Sin(Mathf.Clamp01((Now-pulse23)/.35f)*Mathf.PI);
    int n=Math.Min(24,maxHp+blue);float w=Mathf.Min(r.height*.57f,r.width*.69f/Math.Max(1,n));
    var old=GUI.color;
    for(int i=0;i<n;i++){GUI.color=i>=maxHp?Color.cyan:i<hp?Color.white:new Color(.4f,.46f,.58f);GUI.DrawTexture(new Rect(r.center.x+(i-n*.5f)*w,r.center.y-w*.55f*pulse,w,w*1.1f*pulse),mask);}
    GUI.color=old;
 }
 void Silver(float w,float y,float ratio){
    float h=w*48/900f;
    GUI.DrawTexture(new Rect((Screen.width-w)/2,y-h/2,w,h),BarImage("silverFrame"));
    FillBar(new Rect(Screen.width/2f-w*.404f,y-w*.0045f,w*.808f,w*.009f),BarImage("silverFill"),ratio);
 }
 string PartnerName(){
    foreach(var player in pipe.ClientApi.ClientManager.Players)if(player.Username!=alias)return player.Username;
    return "Partner";
 }
 void DownBadge(Rect r,float s){
    float pulse=.5f+.5f*Mathf.Cos(7*Now);
    float size=(29+6*pulse)*s;
    var old=GUI.color;
    GUI.color=new Color(.8f+.2f*pulse,.91f,1,.65f+.35f*pulse);
    GUI.DrawTexture(new Rect(r.x+51*s-size/2,r.center.y-size/2,size,size),BarImage("silver5"));
    GUI.color=old;
    Label(new Rect(r.x+70*s,r.y,112*s,r.height),PartnerName()+"   "+RescueTime231(),16*s,Color.white);
 }
 void Bubble(Vector3 pos,int i,float until){
    var p=Camera.main.WorldToScreenPoint(pos+Vector3.up*3.1f);
    float t=3-(until-Now),fade=Mathf.Clamp01(Mathf.Min(t*7,(3-t)*4));
    float size=Mathf.Clamp(Screen.height*.099f,45,94),a=0,y=3*Mathf.Sin(5*t);
    if(i!=3)return;
    size*=1+.19f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*10)),3);y-=7*t;
    size*=.8f+.2f*fade;
    var center=new Vector2(Mathf.Clamp(p.x,74,Screen.width-74),Mathf.Max(40+size*.5f,Screen.height-p.y+y));
    var old=GUI.color;var matrix=GUI.matrix;GUI.color=new Color(1,.71f,.81f,fade);
    GUIUtility.RotateAroundPivot(a,center+Vector2.up*size*.24f);
    GUI.DrawTexture(new Rect(center.x-size/2,center.y-size/2,size,size),BarImage("silver"+i));
    GUI.matrix=matrix;GUI.color=new Color(1,1,1,fade);
    var box=new Rect(center.x-73,center.y-size*.5f-25,146,30);
    GUI.DrawTexture(box,BarImage("button"));
    Label(box,"I love you",16,new Color(1,.86f,.91f));
    GUI.color=old;
 }
 void SocialDraw(){
    SessionHUD();
    arrow=false;
    if(!Connected||MenuActive()||!HeroController.instance||!Camera.main||MapOpen)return;
    Spark(HeroController.instance.transform.position,burst);if(Same)Spark(partnerPos,otherBurst);
    if(Now<scoreAt){
        float w=Mathf.Min(Screen.width*.65f,Screen.height*.98f),barY=Screen.height*.866f;
        Silver(w,barY,Mathf.Clamp01((float)liveLife/Math.Max(1,totalLife)));
        Label(new Rect((Screen.width-w)/2,barY-w*.093f,w,w*.064f),"You "+ownHits+"     "+liveLife+" / "+totalLife+" HP     Partner "+otherHits,Mathf.Max(14,w*.034f),Color.white);
    }
    bool together=Same&&mine==3&&theirs==3&&Now<myUntil&&Now<theirUntil&&Vector2.Distance(HeroController.instance.transform.position,partnerPos)<8;
    if(together)Bubble((HeroController.instance.transform.position+(Vector3)partnerPos)*.5f,3,Mathf.Max(myUntil,theirUntil));
    else if(mine>=0&&Now<myUntil)Bubble(HeroController.instance.transform.position,mine,myUntil);
    if(!Same)return;
    if(!together&&theirs>=0&&Now<theirUntil)Bubble(partnerPos,theirs,theirUntil);
    if(spectating)Label(new Rect(0,55,Screen.width,26),"Spectating partner",17,Color.white);
    var p=Camera.main.WorldToScreenPoint(partnerPos);
    float x=Screen.width/2f,y=Screen.height/2f;
    var d=new Vector2(p.x-x,y-p.y);
    float edge=Mathf.Max(Mathf.Abs(d.x)/(x-34),Mathf.Abs(d.y)/(y-44));
    if(edge<=1)return;
    arrow=true;var a=new Vector2(x,y)+d/edge;var save=GUI.matrix;
    GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,a);
    Label(new Rect(a.x-26,a.y-18,52,36),">>",26,new Color(.72f,.94f,1));GUI.matrix=save;
 }
}
public sealed partial class SharedBoss {
 string access="";
 bool settings,pvp,kickConfirm,myReady,peerReady;
 float nextPing,pingStart;
 int ping=-1,probe,remoteStyle;
 bool renderedMarker;
 string Edit(Rect r,string value,bool secret,float scale){
    GUI.DrawTexture(r,BarImage("button"));
    string v=secret?GUI.PasswordField(r,value,'*',18,GUIStyle.none):GUI.TextField(r,value,16,GUIStyle.none);
    v=System.Text.RegularExpressions.Regex.Replace(v,"[^A-Za-z0-9_-]","");
    Label(r,secret?(v==""?"None":new string('*',v.Length)):v,17*scale,Color.white);
    return v;
 }
 void ToggleReady(){myReady=!myReady;nextPing=0;}
 void Kick(){
    if(!Hosting)return;
    kickAt=Now+1;sent=0;
 }
 float kickAt;
 int echo;
 void FinishKick(){
    inventory23=false;items23="";kickAt=0;if(!Hosting)return;listed=false;
    retryCode=RoomLink.Generate();retryHost=true;recovering=true;lastRetry=Now+.8f;
    var old=link;link=null;old?.Dispose();
    var sm=server.ServerApi.ServerManager;
    foreach(var p in new List<Hkmp.Api.Server.IServerPlayer>(sm.Players))if(p.Username!=alias)sm.DisconnectPlayer(p.Id,Hkmp.Networking.Packet.Data.DisconnectReason.Shutdown);
    heard=-100;myReady=peerReady=false;
 }
 void SessionTick(){
    if(kickAt>0&&Now>=kickAt)FinishKick();
    if(!Connected){probe=0;echo=0;return;}
    if(Now>=nextPing){Reply25(false);pending25=Fresh;probe++;pingStart=Now;nextPing=Now+2;try{pipe.Broadcast("social19",token+"|ping|"+probe,false,false);}catch(InvalidOperationException){}}
 }
 void SessionHUD(){
    renderedMarker=false;
    if(!Connected||!Fresh)return;
    if(!MenuActive()){
        Label(new Rect(Screen.width-210,60,205,20),ping<0?"Connecting":ping+" ms  "+(ping<100?"Good":ping<200?"Fair":"Slow"),13,Color.white);
        if(myReady||peerReady)Label(new Rect(Screen.width-210,82,205,20),myReady&&peerReady?"Both ready":myReady?"Waiting for partner":"Partner ready",14,Color.white);
    }
    if(MapOpen&&active24&&place25!="")DrawMarker25();else marked25="";
    if(!MapOpen||(remoteStyle==0&&Now>=pinEnd)||!Camera.main)return;
    var cm=pipe.ClientApi.ClientManager;
    foreach(var player in cm.Players){
        if(!cm.MapManager.TryGetEntry(player.Id,out var map)||!map.HasMapIcon)continue;
        var obj=Field(map,"<GameObject>k__BackingField") as GameObject;
        if(!obj||!obj.activeInHierarchy)continue;
        var cam=Camera.main;
        foreach(var c in Camera.allCameras)if((c.cullingMask&(1<<obj.layer))!=0&&c.depth>cam.depth)cam=c;
        var p=cam.WorldToScreenPoint(obj.transform.position);
        if(p.x<0||p.y<0||p.x>Screen.width||p.y>Screen.height)continue;
        if(Now<pinEnd&&pin==partnerRoom)Label(new Rect(p.x-42,Screen.height-p.y-66,84,20),"Meet here",15,dyes[3]);if(remoteStyle==0)continue;
        if(!sheets[remoteStyle])LoadSheet(remoteStyle);
        PreviewSkin(new Rect(p.x-18,Screen.height-p.y-44,36,32),remoteStyle);renderedMarker=true;
    }
 }
}
