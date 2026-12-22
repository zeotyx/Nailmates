using UnityEngine;
using System;
using System.Collections.Generic;
public sealed partial class SharedBoss {
 int want,peerWant,paired,pairHealth;
 bool photo,peerPhoto,resting;
 float pairStart,inviteUntil,restStart,healAt;
 int pairPhase=>resting?(int)((Time.time-restStart)*1000)%4000:0;
 bool Hugging=>paired==1||paired==9;
 bool Carried=>paired==3&&down!=0;
 bool Carrying=>paired==3&&remoteDown!=0;
 readonly List<Renderer> hidden=new List<Renderer>();
 void PairRead(string[] a){
    if(int.TryParse(a[24],out int state)&&state>=0&&state<=16)peerWant=state;
    peerPhoto=a[25]=="1";
    if(!Hosting&&resting&&int.TryParse(a[26],out int phase)&&phase>0&&phase<4000)restStart=Time.time-phase*.001f;
 }
 void Photo(bool on){
    photo=on;sent=0;help27=on?Now+4:0;zoom27=1;pan27=0;if(!on){ResetCamera27();shutter31=readyShot31=0;pendingShot31="";joint31=false;}
    if(!on){foreach(var r in hidden)if(r)r.enabled=true;hidden.Clear();return;}
    if(GameCameras.instance&&GameCameras.instance.hudCanvas)
        foreach(var r in GameCameras.instance.hudCanvas.GetComponentsInChildren<Renderer>())if(r.enabled){hidden.Add(r);r.enabled=false;}
 }
 void ResetPair(){Photo(false);resting=peerPhoto=false;paired=want=peerWant=0;}
 void RequestPair(int mode){
    if(mode==want)mode=0;if(mode==0&&peerWant!=0)accepted=peerWant;if(paired!=mode)paired=0;
    if(mode!=0&&(!Same||Vector2.Distance(HeroController.instance.transform.position,partnerPos)>3.6f||InBossRoom())){Tell("Stand together outside combat");return;}
    if(mode==3&&down==0&&remoteDown==0){Tell("Partner must be down");return;}
    if(mode!=0&&pose>=0)ChangePose(-1);
    want=mode;inviteUntil=Now+9;sent=0;
    if(mode==0)paired=0;
    SocialSend("pair|"+mode);
 }
 void PairTick(){
    AutoPair();
    var h=HeroController.instance;
    if(!Connected||!h||!Same){if(photo||paired!=0||want!=0||resting)ResetPair();return;}
    var p=PlayerData.instance;
    float dist=Vector2.Distance(h.transform.position,partnerPos);
    if(!MenuActive()){
        if(Press19(18))RequestPair(4);
        if(Press19(19))RequestPair(5);
        if(Press19(6-1))RequestPair(1);
        if(Press19(7-1))RequestPair(2);
        if(Press19(8-1))RequestPair(3);
        if(Press19(9-1))Photo(!photo);
        if(photo&&Press19(9))Photo31();
    }else if(photo)Photo(false);
    if(want!=0&&paired==0&&Now>inviteUntil)RequestPair(0);
    if(want!=0&&paired==0&&want==peerWant&&dist<3.6f&&!InBossRoom()){
        paired=want;pairStart=Now;pairHealth=p.health+p.healthBlue;
    }
    if(NewPair31)PairMotion31(h);
    if(paired>=6&&paired<=9&&(!Still()||Now-pairStart>(paired==7?2.1f:paired==8?3f:6f)))RequestPair(0);
    if(paired!=0){
        if(want!=peerWant||dist>4.5f||p.health+p.healthBlue<pairHealth||h.cState.dead||h.cState.hazardDeath||InBossRoom()||
            (paired==3?(down==0)==(remoteDown==0):down!=0||remoteDown!=0)||
            (Hugging&&(Now-pairStart>(paired==9?6:3.5f)||!Still()||Mathf.Abs(h.GetComponent<Rigidbody2D>().velocity.x)>.1f)))RequestPair(0);
        if(Hugging){
            float dx=partnerPos.x-h.transform.position.x;if(Mathf.Abs(dx)>(paired==9?.8f:1.35f)){var n=h.transform.position+Vector3.right*Mathf.Sign(dx)*Mathf.Min(.04f,Mathf.Abs(dx)-(paired==9?.8f:1.35f));if(Physics2D.Raycast(n,Vector2.down,1.6f,1<<8).collider && !Physics2D.OverlapBox(n,new Vector2(.7f,1.5f),0,1<<8))h.transform.position=n;}
            if(partnerPos.x>h.transform.position.x)h.FaceRight();else h.FaceLeft();
        }
        if(Carried){
            var body=h.GetComponent<Rigidbody2D>();var next=partnerPos+Vector2.up*1.6f;
            if(Physics2D.OverlapBox(next,new Vector2(.8f,1.7f),0,1<<8))RequestPair(0);
            else{body.velocity=Vector2.zero;body.position=next;h.transform.position=new Vector3(next.x,next.y,h.transform.position.z);}
        }
    }
    bool sit=pose==4&&peerPose==4&&dist<3.5f&&!InBossRoom()&&down==0&&remoteDown==0;
    if(sit&&!resting){restStart=Time.time;healAt=Time.time+Math.Max(1,restDelay-(Bond(2)?1:0));}
    resting=sit;
    if(allowRest&&resting&&Time.time>=healAt){if(p.health>0&&p.health<p.maxHealth)h.AddHealth(1);healAt=Time.time+Math.Max(1,restDelay-(Bond(2)?1:0));}
 }
 internal void PairLate(){Bench27();}
 static void Stroke(Vector2 a,Vector2 b,float w,Color c){
    var d=b-a;var old=GUI.matrix;var col=GUI.color;
    GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,a);
    GUI.color=c;GUI.DrawTexture(new Rect(a.x-w*.5f,a.y-w*.5f,d.magnitude+w,w),Texture2D.whiteTexture);GUI.matrix=old;GUI.color=col;
 }
 Vector2 ScreenAt(Vector3 pos){var v=Camera.main.WorldToScreenPoint(pos);return new Vector2(v.x,Screen.height-v.y);}
 void PairDraw(){
    if(!Same||!Camera.main||!HeroController.instance||MenuActive())return;
    if(!photo&&paired==0&&(want!=0||peerWant!=0)){
        string[] names={"",KeyText(keys19[5])+"   Hug",KeyText(keys19[6])+"   Hold hands",KeyText(keys19[7])+"   Carry",KeyText(keys19[18])+"   Ride",KeyText(keys19[19])+"   Sleep","Gestures   Dance","Gestures   High five","Gestures   Head pat","Gestures   Cuddle"};
        Label(new Rect(0,Screen.height*.19f,Screen.width,32),want==0?"Accept   "+(peerWant>=10?"Together   "+PairName31(peerWant):names[peerWant]):"Waiting   "+(want>=10?PairName31(want):names[want]),17,Color.white);
    }
    if(Event.current.type!=EventType.Repaint)return;
    var me=HeroController.instance.transform.position;
    Vector3 other=partnerPos;
    foreach(var player in pipe.ClientApi.ClientManager.Players)if(player.IsInLocalScene&&player.Username!=alias&&player.PlayerObject){other=player.PlayerObject.transform.position;break;}
    var a=ScreenAt(me);var b=ScreenAt(other);var mid=(a+b)*.5f;
    float u=Mathf.Abs(ScreenAt(me+Vector3.up).y-a.y);
    Hands31(a,b,u);
    {
        DrawGift28(a,b,pose,began,u);
        DrawGift28(b,a,peerPose,peerBegan,u);
    }
    if(Hugging||paired==2||paired==3||paired==7||paired==8){
        float t=Mathf.SmoothStep(0,1,(Now-pairStart)*3);
        for(int i=0;i<2;i++){
            Vector2 start=i==0?a:b,end=i==0?b:a;
            float dir=Mathf.Sign(end.x-start.x);
            if(paired==3){if(start.y<end.y)continue;start.x+=dir*u*.28f;end+=Vector2.up*u*.35f;}
            else{start+=new Vector2(dir*.22f,.16f)*u;end=Hugging?end+new Vector2(-dir*.28f,.09f)*u:mid+Vector2.up*u*(.35f+.08f*Mathf.Sin(Time.time*5));}
            if(paired==8){
                if((i==0)!=Hosting)continue;
                end=b;
                if(!Hosting)end=a;
                end.y-=u*(1.02f+.13f*Mathf.Cos(Rhythm26*12));
            }
            if(paired==7){end=mid-Vector2.up*u*1.1f;t=Mathf.Sin(Mathf.Clamp01((Now-pairStart)/2)*Mathf.PI);}
            end=Vector2.Lerp(start,end,t);var elbow=(start+end)*.5f+Vector2.up*u*.14f;
            var ink=new Color(.035f,.04f,.08f);
            Stroke(start,elbow,u*.15f,ink);Stroke(elbow,end,u*.14f,ink);
            Stroke(end,end,u*.22f,ink);Stroke(elbow-Vector2.up*u*.04f,end-Vector2.up*u*.04f,u*.04f,new Color(.58f,.64f,.78f));
        }
    }
    if(resting||Hugging||paired==5){
        for(int j=0;j<3;j++){
            float z=Mathf.Repeat((resting?Time.time-restStart:Now-pairStart)*.55f+j/3f,1);
            float size=u*(.4f+.32f*Mathf.Sin(z*Mathf.PI));
            var pos=mid+new Vector2(Mathf.Sin(z*5+j*3)*.65f,-1.45f-z*1.8f)*u;
            var old=GUI.color;GUI.color=new Color(1,.6f,.76f,Mathf.Sin(z*Mathf.PI));
            GUI.DrawTexture(new Rect(pos.x-size/2,pos.y-size/2,size,size),BarImage("silver3"));GUI.color=old;
        }
    }
 }
}
