using System;
using UnityEngine;
public sealed partial class SharedBoss {
    int pane31,notesPage31;
    HealthManager attacked31;
    bool guestHit31,recover31;
    float until31,peerPlate31,hold31,armUntil31,sample31;
    Vector2 anchor31;
    string save31="",buddy31="",room31="";
    void Pane31(int n){pane31=n;focus26=0;press26=false;opened27=Now;}
    void Menu31(Func<float,float,float,float,Rect> r,float s){
        bool Row(int i,string title)=>Choice24(r(230,105+i*40,464,38),title,.84f*s);
        void Note(int i,string title)=>Label(r(222,105+i*40,480,38),title,16*s,dyes[1]);
        if(pane31==1){
            if(Row(0,"Wheel slot    "+(slot31+1)+"    ·    "+actions31[ring31[slot31]]))slot31=(slot31+1)%8;
            if(Row(1,"Previous gesture"))selection31=(selection31+actions31.Length-1)%actions31.Length;
            Note(2,actions31[selection31]);
            if(Row(3,"Next gesture"))selection31=(selection31+1)%actions31.Length;
            if(Row(4,"Try together"))Use31(selection31);
            if(Row(5,"Assign to slot "+(slot31+1))){
                ring31[slot31]=selection31;PlayerPrefs.SetInt("nm31.wheel."+slot31,selection31);
            }
            if(Row(6,"Done"))Pane31(0);
        }else if(pane31==2){
            for(int i=0;i<5;i++)Note(i,Identity24(local24)?PlayerPrefs.GetString(LogKey31+(notesPage31*5+i),i==0?"No memories here yet":""):i==0?"Open a linked save":"");
            if(Row(5,notesPage31==0?"Older entries":"Recent entries"))notesPage31=1-notesPage31;
            if(Row(6,"Open photo album")){Go261(2,4);return32=2;}
        }else{
            if(peerWant>=10&&want==0){
                if(Row(0,"Accept    "+PairName31(peerWant))){Toggle261();RequestPair(peerWant);return;}
            }else if(Row(0,"Gestures and wheel"))Pane31(1);
            if(Row(1,"Memories")){notesPage31=0;Pane31(2);}
            if(Row(2,"Shared photos this session    "+OnOff(sharedPhotos31))){
                sharedPhotos31=!sharedPhotos31;
                pendingShot31="";readyShot31=shutter31=0;
            }
            Note(3,KeyText(keys19[8])+"    Camera        "+KeyText(keys19[9])+"    Shutter");
            if(Row(4,"Face partner at rest    "+OnOff(reactions31))){
                reactions31=!reactions31;PlayerPrefs.SetInt("nm31.react",reactions31?1:0);
            }
            if(Row(5,"Restore position on reconnect    "+OnOff(recover31))){
                recover31=!recover31;armUntil31=sample31=0;
            }
            if(Row(6,plateEnd31>Now||plate31>Now?"Cancel twin seals":peerPlate31>Now?"Accept twin seals":"Invite to twin seals")){
                if(plateEnd31>Now||plate31>Now){
                    plateEnd31=peerPlate31=plate31=0;SocialSend("together31|plate|"+Room22+"|stop");
                }else if(Linked28&&!trial29&&HeroController.instance.cState.onGround){
                    plate31=Now+10;plateRoom31=Room22;SocialSend("together31|plate|"+Room22+"|ready");Toggle261();
                }else Tell("Stand on level ground in a linked campaign");
            }
        }
    }
    void Arm31(){
        if(recover31&&sample31>0&&Now-sample31<12&&armUntil31<=0){
            armUntil31=Now+45;sample31=0;
        }
    }
    void Anchor31(){
        if(!recover31)return;
        if(armUntil31>0&&Now>armUntil31)armUntil31=0;
        if(!Linked28||trial29||book||!Still()||!Identity24(local24))return;
        var body=HeroController.instance.GetComponent<Rigidbody2D>();
        if(!body)return;
        if(armUntil31>0){
            armUntil31=0;
            if(local24!=save31||peer24!=buddy31||Room22!=room31||body.velocity.sqrMagnitude>.04f)return;
            Vector2 diff=anchor31-body.position;
            if(diff.magnitude<.5f||diff.magnitude>6||Mathf.Abs(diff.y)>.4f)return;
            for(int i=1;i<=16;i++){
                var p=body.position+diff*(i/16f);
                if(Physics2D.OverlapBox(p,new Vector2(.8f,1.4f),0,1<<8)||!Physics2D.Raycast(p,Vector2.down,1.45f,1<<8).collider)return;
            }
            body.position=anchor31;Tell("Returned to your last position");
        }
        if(body.velocity.sqrMagnitude>.04f||Now-sample31<.5f)return;
        sample31=Now;anchor31=body.position;room31=Room22;save31=local24;buddy31=peer24;
    }
    void StartPuzzle31(Vector2 origin){
        plateRoom31=Room22;plateEnd31=Now+35;plate31=peerPlate31=hold31=0;
        plateOrigin31=origin;
        Tell("Stand on opposite seals together");
    }
    void WinPuzzle31(){
        plateEnd31=hold31=0;Remember31("Twin seals in "+Room22,true);
        Tell("Twin seals complete");
    }
    void PuzzleTick31(){
        if(!Linked28||trial29||plateRoom31!=Room22){plateEnd31=plate31=hold31=0;return;}
        var h=HeroController.instance;
        if(Hosting&&plate31>Now&&peerPlate31>Now&&Still()&&grounded){
            StartPuzzle31(h.transform.position);
            SocialSend("together31|plate|"+Room22+"|start|"+plateOrigin31.x.ToString("R",inv)+"|"+plateOrigin31.y.ToString("R",inv));
        }
        if(!Hosting||plateEnd31<=Now)return;
        Vector2 a=(Vector2)h.transform.position-plateOrigin31,b=partnerPos-plateOrigin31;
        bool OnSeal(Vector2 p)=>Mathf.Abs(Mathf.Abs(p.x)-2.2f)<.72f&&Mathf.Abs(p.y)<.5f;
        if(!grounded||!Still()||!OnSeal(a)||!OnSeal(b)||a.x*b.x>=0){hold31=0;return;}
        if(hold31==0)hold31=Now;
        if(Now-hold31>=1.5f){SocialSend("together31|plate|"+Room22+"|win");WinPuzzle31();}
    }
    void Draw31(){
        if(plateEnd31<=Now||plateRoom31!=Room22||!Same||!Camera.main||book||photo||hide22||Event.current.type!=EventType.Repaint)return;
        for(int i=-1;i<=1;i+=2){
            var p=plateOrigin31+new Vector2(2.2f*i,-.85f);
            var c=ScreenAt(p);var d=ScreenAt(p+Vector2.right)-c;
            Stroke(c-.75f*d,c+.75f*d,3,dyes[1]);Star30(c,d.magnitude*.23f,Color.white);
        }
    }
}
