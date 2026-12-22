using System;
using System.IO;
using UnityEngine;
public sealed partial class SharedBoss {
    static readonly string[] actions31={"Wave","Bow","Laugh","Heart","Sit","Hug","Hold hands","Carry","Forehead touch","Shoulder nap","Running hug","Duet","Nail tap","Celebrate","Flower","Kiss","Comfort","Walk together"};
    readonly int[] ring31={0,1,2,3,4,5,6,7};
    int slot31,selection31=8;
    float shutter31,readyShot31,reaction31,guard31,boost31;
    string pendingShot31="",shotRoom31="",lastNote31="";
    bool joint31,reactions31,sharedPhotos31,pressed31;
    float plate31,plateEnd31;
    Vector2 plateOrigin31;
    string plateRoom31="";
    bool NewPair31=>paired>=10&&paired<=16;
    string LogKey31=>"nm31."+local24+".";
    void Init31(){
        for(int i=0;i<8;i++)ring31[i]=Mathf.Clamp(PlayerPrefs.GetInt("nm31.wheel."+i,i),0,actions31.Length-1);
        reactions31=PlayerPrefs.GetInt("nm31.react",1)==1;
    }
    void Reset31(){
        shutter31=readyShot31=plate31=plateEnd31=reaction31=guard31=boost31=0;
        pendingShot31=shotRoom31=plateRoom31=lastNote31="";
        sharedPhotos31=pressed31=false;peerPlate31=hold31=until31=0;attacked31=null;
        if(photo)Photo(false);
    }
    void Remember31(string name,bool once=false){
        if(!active24||!Identity24(local24)||trial29||name==""||name==lastNote31)return;
        if(once){
            string key=LogKey31+"seen."+name;
            if(PlayerPrefs.HasKey(key))return;
            PlayerPrefs.SetInt(key,1);
        }
        lastNote31=name;
        for(int i=9;i>0;i--)PlayerPrefs.SetString(LogKey31+i,PlayerPrefs.GetString(LogKey31+(i-1),""));
        PlayerPrefs.SetString(LogKey31+"0",DateTime.Now.ToString("dd MMM")+"    "+Plain(name,42));
    }
    void Use31(int action){
        if(action<0||action>=actions31.Length)return;
        if(book)Toggle261();
        if(action<5){Gesture(action);return;}
        if(action<=7){RequestPair(action-4);return;}
        if(action==14||action==15){Gesture28(action-1);return;}
        if(action==16){
            if(!Comfort25){Tell("Stand beside your downed partner");return;}
            SocialSend("together31|comfort|"+Room22);shine26=Now+1;return;
        }
        RequestPair(action==17?16:action+2);
    }
    string PairName31(int n)=>n==16?actions31[17]:actions31[n-2];
    void PairMotion31(HeroController h){
        if(!NewPair31)return;
        var body=h.GetComponent<Rigidbody2D>();
        float elapsed=Now-pairStart;
        if(!body||!Still()||elapsed>(paired==16?120:paired==11?18:paired==13?8:3.6f)){
            RequestPair(0);return;
        }
        Vector2 delta=partnerPos-(Vector2)h.transform.position;
        if(paired==16){
            // Neither player is pulled. Slow only the leading player.
            if(Mathf.Abs(delta.x)>2.1f&&body.velocity.x*delta.x<0)
                body.velocity=new Vector2(body.velocity.x*.65f,body.velocity.y);
            return;
        }
        if(Math.Abs(body.velocity.x)>.5f){RequestPair(0);return;}
        float space=paired==14?2.45f:paired==13?1.6f:paired==15?1.85f:.88f;
        if(Mathf.Abs(delta.x)>.1f){if(delta.x>0)h.FaceRight();else h.FaceLeft();}
        if(Math.Abs(delta.x)>space+.06f&&Math.Abs(delta.y)<.45f){
            float step=Math.Min((Math.Abs(delta.x)-space)*.42f,Time.deltaTime*(paired==12?4:1.75f));
            var pos=body.position+Vector2.right*Mathf.Sign(delta.x)*step;
            if(!Physics2D.OverlapBox(pos,new Vector2(.7f,1.3f),0,1<<8)&&Physics2D.Raycast(pos,Vector2.down,1.5f,1<<8).collider)body.position=pos;
        }
    }
    int Pose31(bool remote){
        switch(paired){
            case 10:return 15;
            case 11:return Hosting!=remote?16:17;
            case 12:return Now-pairStart<.45f?18:15;
            case 13:return Hosting!=remote?19:20;
            case 14:return 21;
            case 15:return 22;
            default:return -1;
        }
    }
    void Hands31(Vector2 a,Vector2 b,float u){
        if(!NewPair31||u<2)return;
        float age=Now-pairStart;
        float reach=Mathf.SmoothStep(0,1,Mathf.Clamp01(age*3));
        Vector2 mid=(a+b)*.5f;
        if(paired==13)mid.y+=Mathf.Sin(Rhythm26*4)*u*.27f;
        if(paired==14)mid.y-=u*.85f;
        if(paired==15)mid.y-=u*1.1f;
        for(int i=0;i<2;i++){
            Vector2 start=i==0?a:b;
            Vector2 end=Vector2.Lerp(start,mid,reach);
            var elbow=Vector2.Lerp(start,end,.55f)+Vector2.down*u*.16f;
            var black=new Color(.07f,.075f,.12f);
            Stroke(start,elbow,u*.135f,black);Stroke(elbow,end,u*.12f,black);
            if(paired==14){
                var tip=Vector2.Lerp(start,mid,Mathf.SmoothStep(0,1,Mathf.Clamp01(age*1.6f)));
                Stroke(start,tip,u*.09f,dyes[1]);Stroke(start,tip,u*.04f,Color.white);
            }else Stroke(end,end+Vector2.right,u*.12f,Color.white);
        }
        if(paired==14&&age>.58f&&age<1)Star30(mid,u*(1-age),dyes[3]);
        if(paired==15)for(int i=0;i<6;i++)Star30(mid+u*new Vector2(Mathf.Sin(i*2.4f)*1.3f,-(age+i*.25f)%2),u*.12f,dyes[3]);
    }
    void Photo31(){
        if(shutter31>0||readyShot31>Now)return;
        joint31=false;
        help27=0;
        if(sharedPhotos31&&Same){
            if(!peerPhoto){Tell("Both players must open the camera");return;}
            joint31=true;shotRoom31=Room22;
            pendingShot31=Guid.NewGuid().ToString("N");readyShot31=Now+4;
            SocialSend("together31|invite|"+Room22+"|"+pendingShot31);
        }else StartShot31(3);
    }
    void StartShot31(float delay){
        pendingShot31="";readyShot31=help27=0;shutter31=Now+delay;shotRoom31=Room22;
    }
    void PhotoDraw31(){
        if(shutter31>Now){
            Label(new Rect(0,Screen.height*.28f,Screen.width,60),Mathf.CeilToInt(shutter31-Now).ToString(),38*Scale261,Color.white);
        }else if(readyShot31>Now)Label(new Rect(0,Screen.height*.23f,Screen.width,40),"Waiting for both cameras",18,Color.white);
    }
    void Read31(string[] a){
        if(a.Length<4||!Same||a[3]!=Room22)return;
        string op=a[2];
        if(op=="comfort"&&down!=0&&Near28(3)){shine26=Now+1;Tell("Your partner is here");}
        if(op=="spring"&&Ready26&&Near28(2.6f)&&Now>=boost31){
            var h=HeroController.instance;
            if(!h||h.cState.onGround||!h.acceptingInput||h.transform.position.y<partnerPos.y+.45f)return;
            var rb=h.GetComponent<Rigidbody2D>();
            if(rb&&rb.velocity.y<0){rb.velocity=new Vector2(rb.velocity.x,21);boost31=Now+1;shine26=Now+.5f;}
        }
        if(op=="plate"&&Linked28&&a.Length==5){
            if(a[4]=="stop"){plateEnd31=peerPlate31=plate31=0;}
            if(a[4]=="ready"&&peerPlate31<=Now){
                peerPlate31=Now+10;plateRoom31=Room22;
                Tell("Twin seals invite    Party  /  Together");
            }
            if(a[4]=="win"&&!Hosting&&plateEnd31>Now&&plateRoom31==Room22)WinPuzzle31();
        }
        if(op=="plate"&&Linked28&&!Hosting&&plate31>Now&&plateRoom31==Room22&&a.Length==7&&a[4]=="start"){
            if(float.TryParse(a[5],System.Globalization.NumberStyles.Float,inv,out float x)&&
               float.TryParse(a[6],System.Globalization.NumberStyles.Float,inv,out float y)&&
               Vector2.Distance(new Vector2(x,y),partnerPos)<3){
                StartPuzzle31(new Vector2(x,y));
            }
        }
        if(a.Length!=5||!Identity24(a[4])||!photo||!sharedPhotos31||shutter31>0)return;
        if(op=="invite"&&(pendingShot31==""||!Hosting)){
            joint31=true;shotRoom31=Room22;pendingShot31=a[4];readyShot31=Now+4;help27=0;
            SocialSend("together31|ack|"+Room22+"|"+pendingShot31);
        }else if(pendingShot31==a[4]&&Now<readyShot31){
            if(op=="ack"){
                SocialSend("together31|go|"+Room22+"|"+pendingShot31);StartShot31(3);
            }else if(op=="go")StartShot31(3-Mathf.Clamp(ping*.0005f,0,.4f));
        }
    }
    void Tick31(){
        if(!photo||!Same||joint31&&!peerPhoto||(shutter31>0||readyShot31>0)&&shotRoom31!=Room22){shutter31=readyShot31=0;pendingShot31="";}
        if(pendingShot31!=""&&Now>readyShot31){pendingShot31="";help27=Now+3;Tell("Both cameras need shared capture");}
        if(shutter31>0&&Now>=shutter31){
            shutter31=0;
            try{
                string dir=Path.Combine(Application.persistentDataPath,"Nailmates","Victories");
                Directory.CreateDirectory(dir);
                ScreenCapture.CaptureScreenshot(Path.Combine(dir,"Victory-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".png"));
                Remember31("Portrait in "+Room22);
            }catch(Exception e) when(e is IOException||e is UnauthorizedAccessException){LogError(e.Message);Tell("Photo folder unavailable");}
        }
        if(!Same||!HeroController.instance){plateEnd31=plate31=peerPlate31=0;return;}
        var h=HeroController.instance;
        if(Ready26&&h.cState.attacking&&!pressed31&&Near28(2.6f))SocialSend("together31|spring|"+Room22);
        pressed31=h.cState.attacking;
        if(help26&&peerHelp26&&remoteDown!=0&&down==0&&Near28(2.8f)&&Now>=guard31){
            wardEnd=Mathf.Max(wardEnd,Time.time+.75f);guard31=Now+12;
        }
        if(reactions31&&Now>=reaction31&&Still()&&Near28(2.8f)&&!InBossRoom()&&!book&&!photo&&paired==0&&pose<0&&!PlayerData.instance.atBench){
            reaction31=Now+5;
            if(Mathf.Abs(h.GetComponent<Rigidbody2D>().velocity.x)<.05f){
                if(partnerPos.x>h.transform.position.x)h.FaceRight();else h.FaceLeft();
            }
        }
        PuzzleTick31();
        Anchor31();
    }
}
