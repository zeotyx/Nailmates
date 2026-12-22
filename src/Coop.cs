using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Scenes=UnityEngine.SceneManagement.SceneManager;
public sealed partial class SharedBoss {
    int Fare=50;
    const float Range=40f;
    string peerGate="",travelGate="",partnerRoom="",destination="",confirmRoom="",notice="";
    int hp,maxHp,blue,remoteDown,down,downScene;
    bool grounded,locked,travelStarted;
    float lastStatus,sent,heard=-100,rescue,remaining,grace,confirmUntil,noticeUntil,travelUntil,lastRetry;
    string retryCode;
    int retries;
    bool retryHost;
    readonly Dictionary<string,string> gates=new Dictionary<string,string>();
    Vector2 partnerPos,landing;
    float Now=>Time.realtimeSinceStartup;
    bool Fresh=>Connected && Now-heard<3;
    bool Same=>Fresh && partnerRoom==Scenes.GetActiveScene().name;
    bool MapOpen=>Connected && Field(pipe.ClientApi.ClientManager.MapManager,"_displayingIcons") is bool open && open;
    bool Far=>!Running29&&Fresh && HeroController.instance && (!Same || Vector2.Distance(HeroController.instance.transform.position,partnerPos)>=Range);
    void MapSettings(){
        var manager=server.ServerApi.ServerManager;
        var source=manager.ServerSettings;
        var copy=typeof(object).GetMethod("MemberwiseClone",(BindingFlags)36).Invoke(source,null);
        var type=copy.GetType();
        if(type.GetProperty("DisplayNames")?.CanWrite==true)type.GetProperty("DisplayNames").SetValue(copy,false,null);
        type.GetProperty("AlwaysShowMapIcons").SetValue(copy,true,null);
        type.GetProperty("OnlyBroadcastMapIconWithWaywardCompass").SetValue(copy,false,null);
        type.GetProperty("IsPvpEnabled").SetValue(copy,pvp,null);
        manager.ApplyServerSettings((Hkmp.Game.Settings.ServerSettings)copy);

    }
    bool peerFight,joining;
    float shieldUntil,catchUntil;bool caughtUp;
    string catchRoom="";
    Texture2D ward;
    void Shield(){
        if(Time.time>=shieldUntil||!HeroController.instance||Event.current.type!=EventType.Repaint||!Camera.main)return;
        if(!ward){
            ward=new Texture2D(192,192,TextureFormat.RGBA32,false);
            for(int y=0;y<192;y++)for(int x=0;x<192;x++){
                float u=(x-95.5f)/96,v=(y-95.5f)/96,r=Mathf.Sqrt(u*u+v*v),a=Mathf.Atan2(v,u);
                float edge=Mathf.Abs(r-.76f),filigree=Mathf.Abs(r-.7f-.036f*Mathf.Cos(12*a));
                float glow=.34f*Mathf.Exp(-edge*18)+.9f*Mathf.Exp(-edge*180)+.65f*Mathf.Exp(-filigree*160)*Mathf.Pow(Mathf.Abs(Mathf.Cos(2*a)),3);
                float star=Mathf.Max(0,1-Mathf.Abs(Mathf.Sin(6*a))*6-Mathf.Abs(r-.81f)*8);
                ward.SetPixel(x,y,new Color(.68f+star,.9f+star,1,Mathf.Clamp01(glow+star)));
            }
            ward.Apply();
        }
        var cam=Camera.main;var point=HeroController.instance.transform.position;
        var center=cam.WorldToScreenPoint(point);
        float size=Mathf.Abs(cam.WorldToScreenPoint(point+Vector3.up).y-center.y)*(4.7f+.18f*Mathf.Sin(Time.time*6));
        var old=GUI.color;GUI.color=new Color(1,1,1,Mathf.Clamp01((shieldUntil-Time.time)*3));
        GUI.DrawTexture(new Rect(center.x-size/2,Screen.height-center.y-size/2,size,size),ward);GUI.color=old;
    }
    bool ActiveFight(){
        foreach(var b in bosses.Values)if(b && b.hp>0 && b.isActiveAndEnabled && b.gameObject.scene==Scenes.GetActiveScene())return true;
        return false;
    }
    Vector3 lastPosition;int lastLife,lastBlue,lastScene;
    void SendStatus(){
        var h=HeroController.instance; var p=PlayerData.instance;
        var sc=Scenes.GetActiveScene();var v=h.transform.position;
        lastPosition=v;lastLife=p.health;lastBlue=p.healthBlue;lastScene=sc.handle;
        bool fight=Hosting && !waiting22 && allowFight && ActiveFight();
        bool safe=h.cState.onGround && !h.cState.dead && !h.cState.hazardDeath && !p.atBench && down==0 && (!InBossRoom()||fight);
        gates.TryGetValue(sc.name,out string entry);
        if(fight && sc.name.StartsWith("GG_"))entry="door1";
        pipe.Broadcast("coop19",string.Format(inv,"{0}|{1}|{2}|{3}|{4}|{5}|{6:R}|{7:R}|{8}|{9}|{10}|{11}|{12}|{13}|{14}|{15}|{16}|{17}|{18}|{19}|{20}|{21}|{22}|{23}|{24}|{25}|{26}|{27}",token,sc.name,p.health,p.maxHealth,p.healthBlue,down,v.x,v.y,safe?1:0,Mathf.CeilToInt(remaining),entry,fight?1:0,myReady?1:0,Fare,skin,probe,echo,kickAt>0?1:0,p.atBench?1:0,arrival,p.permadeathMode==0?SaveBits(p):"-",pose,change,styleNumber,want,photo?1:0,pairPhase,Rules()),false,false);
    }
    void Status(string msg){
        if(!Connected||msg==null||msg.Length>350)return;
        var a=msg.Split('|');
        if(a.Length<21||a[0]==token||a[0].Length!=32||!int.TryParse(a[2],out int life)||!int.TryParse(a[3],out int max)||
           !int.TryParse(a[4],out int shields)||!int.TryParse(a[5],out int fallen)||!Number(a[6],out float x)||!Number(a[7],out float y))return;
        if(life<0||max<1||max>200||life>200||shields<0||shields>200)return;
        if(a[0]!=peer27)return;
        if(a.Length>=23)ReadPose(a[21],a[22]);WorldStatus(a);peerReady=a[12]=="1";
        if(!Hosting&&int.TryParse(a[13],out int price)&&price>=0&&price<=100)Fare=price;
        if(int.TryParse(a[14],out int style))LearnSkin(a[0],a.Length>23&&int.TryParse(a[23],out int order)?order:0,style);
        int.TryParse(a[15],out echo);

        if(!Hosting&&a[17]=="1"){Leave("Removed by host");return;}
        if(int.TryParse(a[9],out int timer)){seconds231=Mathf.Clamp(timer,0,120);secondsAt231=Now;}
        peerFight=!Hosting && a[11]=="1";peerGate=a[10];heard=Now;partnerRoom=a[1];hp=life;maxHp=max;blue=shields;remoteDown=fallen;
        if(a.Length>=28)ReadRules(a[27]);if(a.Length>=27)PairRead(a);partnerPos=new Vector2(x,y);grounded=a[8]=="1";
    }
    bool InBossRoom(){
        if(Room22!="GG_Workshop"&&Room22.StartsWith("GG_"))return true;
        foreach(var b in bosses.Values)if(b && b.hp>0 && b.isActiveAndEnabled)return true;
        return false;
    }
    int RescueHealth(int n){
        if(n<=0||finishing)return n;
        if(Connected&&wardEnd>Time.time&&down==0){wardEnd=0;return 0;}
        if(down!=0||Time.time<grace||(joining&&travelStarted&&Now<travelUntil&&Connected))return 0;
        var p=PlayerData.instance;var h=HeroController.instance;
        if(Running29)return Damage29(n);
        if(!h||!Same||hp<1||remoteDown!=0||p.permadeathMode!=0||p.health<1||p.healthBlue>0||p.health>n||
           h.cState.dead||h.cState.hazardDeath||p.atBench||!h.cState.onGround||!h.acceptingInput)return n;
        knockdown28=knockdown28==int.MaxValue?1:knockdown28+1;down=knockdown28;remoteDream28=0;downScene=Scenes.GetActiveScene().handle;remaining=bleed;rescue=0;sent=0;
        return p.health-1;
    }
    void Release(){
        var h=HeroController.instance;
        if(locked && h && !h.cState.dead && downScene==Scenes.GetActiveScene().handle)h.RegainControl();
        locked=false;down=0;remoteDream28=0;remaining=rescue=0;sent=0;
    }
    void Rescue(){
        var h=HeroController.instance;
        if(down==0)return;
        if(!h||h.cState.dead||downScene!=Scenes.GetActiveScene().handle||!Connected){Release();return;}
        if(h.acceptingInput){h.RelinquishControl();locked=true;}
        remaining-=Time.deltaTime;if(Carried){rescue=0;if(remaining>0)return;}
        if(Same && remoteDown==0 && hp>0 && Vector2.Distance(h.transform.position,partnerPos)<3f)rescue+=Time.deltaTime;
        else rescue=0;
        if(rescue>=revive||Now<remoteDream28&&Same&&remoteDown==0&&Near28(5)){remoteDream28=0;revived25++;
            Release();grace=Time.time+2;h.AddHealth(2);Tell("Revived");return;
        }
        if(remaining<=0 || (Same && remoteDown!=0)){
            if(Running29){fail29=true;Release();return;}
            Release();finishing=true;try{h.TakeHealth(PlayerData.instance.health+PlayerData.instance.healthBlue);}finally{finishing=false;}
            if(PlayerData.instance.health<=0&&!h.cState.dead)h.StartCoroutine((System.Collections.IEnumerator)typeof(HeroController).GetMethod("Die",(BindingFlags)52).Invoke(h,null));
        }
    }
    void Tell(string s){notice=s;noticeUntil=Now+3;}
    string EntryForPartner(){
        if(Same)return "";
        if(gates.TryGetValue(partnerRoom,out var gate))return gate;
        if(!System.Text.RegularExpressions.Regex.IsMatch(partnerRoom,@"^[A-Za-z][A-Za-z0-9_]{1,63}\z") ||
            (partnerRoom.StartsWith("GG_") && !peerFight) || partnerRoom.StartsWith("Menu") ||
            !System.Text.RegularExpressions.Regex.IsMatch(peerGate,@"^(left|right|top|bot|door)[A-Za-z0-9_ ]{0,32}\z") ||
            !Application.CanStreamedLevelBeLoaded(partnerRoom))return "";
        return peerGate;
    }
    bool CanTravel(){
        var p=PlayerData.instance;var h=HeroController.instance;
        return Far && grounded && hp>0 && down==0 && remoteDown==0 && !InBossRoom() && !p.atBench && !h.cState.dead && !h.cState.hazardDeath &&
        (Same || EntryForPartner()!="");
    }
    void RequestTravel(){
        if(!CanTravel()||PlayerData.instance.geo<Fare)return;
        if(confirmRoom!=partnerRoom||Now>confirmUntil){confirmRoom=partnerRoom;confirmUntil=Now+5;return;}
        joining=peerFight && !Same;confirmRoom="";travelGate=EntryForPartner();destination=partnerRoom;travelUntil=Now+12;Tell("Close map to travel");
    }
    float nextGate22;
    void Travel(){
        var h=HeroController.instance;var gm=GameManager.instance;var p=PlayerData.instance;
        string room=Scenes.GetActiveScene().name;
        if(h.cState.onGround && h.acceptingInput && !gates.ContainsKey(room) && Now>=nextGate22){
            nextGate22=Now+1;
            // A Stag arrival can have no entry gate. Advertise a real, active scene entrance.
            foreach(var point in UnityEngine.Object.FindObjectsOfType<TransitionPoint>()){
                if(!point.isActiveAndEnabled||point.gameObject.scene.name!=room||!System.Text.RegularExpressions.Regex.IsMatch(point.name,@"^(left|right|top|bot|door)[0-9]{1,3}\z"))continue;
                gates[room]=point.name;
                if(point.name==gm.entryGateName)break;
            }
        }
        if(h.cState.onGround && h.acceptingInput && !string.IsNullOrEmpty(gm.entryGateName) && !gates.ContainsKey(room)){
            var gate=GameObject.Find(gm.entryGateName);
            if(gate && gate.GetComponent<TransitionPoint>())gates[room]=gm.entryGateName;
        }
        if(destination=="")return;
        if(Now>travelUntil||!Connected){CancelTravel();return;}
        if(joining && travelStarted && room==destination && caughtUp && Fresh && peerFight && partnerRoom==room && h.acceptingInput && h.cState.onGround && !h.cState.dead && !h.cState.hazardDeath && !p.atBench && p.geo>=Fare && down==0 && remoteDown==0 && Vector2.Distance(h.transform.position,partnerPos)<3){
            FinishLanding(h);return;
        }
        if(MapOpen||gm.IsGamePaused()||!h.acceptingInput||!h.cState.onGround)return;
        if(joining && travelStarted && room==destination && (!Fresh||!grounded||!ActiveFight()))return;
        if(!Fresh||partnerRoom!=destination||!grounded||p.geo<Fare||down!=0||remoteDown!=0||(InBossRoom()&&!(joining&&travelStarted))||(joining&&!peerFight)){CancelTravel();return;}
        if(!travelStarted && !Far){CancelTravel();return;}
        if(room!=destination){
            if(travelStarted)return;
            if(!CanTravel()||travelGate==""||EntryForPartner()!=travelGate){CancelTravel();return;}
            travelStarted=true;travelUntil=Now+20;
            if(joining){caughtUp=false;catchRoom=destination;catchUntil=Now+25;}
            gm.ChangeToScene(destination,travelGate,0f);return;
        }
        bool found=false;
        foreach(float offset in new[]{1.5f,-1.5f,2.25f,-2.25f,3f,-3f,3.75f,-3.75f,4.5f,-4.5f,5.25f,-5.25f,6f,-6f,0f}){
            var hit=Physics2D.Raycast(partnerPos+new Vector2(offset,.5f),Vector2.down,3,1<<8);
            if(!hit.collider||hit.normal.y<.85f)continue;
            landing=hit.point+Vector2.up*1.1f;
            if(Physics2D.OverlapBox(landing,new Vector2(.9f,2),0,1<<8))continue;
            bool danger=false;
            foreach(var c in Physics2D.OverlapBoxAll(landing,new Vector2(1.3f,2.4f),0))
                if(c.GetComponentInParent<DamageHero>()||c.GetComponentInParent<TransitionPoint>()){danger=true;break;}
            if(!danger){found=true;break;}
        }
        if(!found && joining && h.cState.onGround && !h.cState.hazardDeath && Vector2.Distance(h.transform.position,partnerPos)<3f){
            landing=h.transform.position;found=true;
            foreach(var c in Physics2D.OverlapBoxAll(landing,new Vector2(.8f,1.5f),0))if(c.GetComponentInParent<DamageHero>())found=false;
        }
        if(!found){if(joining)return;CancelTravel();return;}
        var body=h.GetComponent<Rigidbody2D>();
        body.velocity=Vector2.zero;body.position=landing;h.transform.position=new Vector3(landing.x,landing.y,h.transform.position.z);
        FinishLanding(h);
    }
    void FinishLanding(HeroController h){
        if(joining){shieldUntil=grace=Time.time+shieldSeconds;catchUntil=Now+6;joining=false;}
        destination="";travelStarted=false;Arrival();if(Fare>0)h.TakeGeo(Fare);Tell("Travelled  -"+Fare+" Geo");
    }
    void CancelTravel(){joining=false;destination="";travelStarted=false;Tell("Travel cancelled");}
    internal void CoopUpdate(){
        Stats22();Rejoin22();ExtraTick();Tick27();CampaignTick22();Bugs22();Practice22();PairTick();Pair22();Tick28();Tick29();Tick30();Tick31();Rescue();
        SocialTick();
        if(!Connected||!HeroController.instance||!GameManager.instance)return;
        var player=PlayerData.instance;
        var moved=(HeroController.instance.transform.position-lastPosition).sqrMagnitude>.0025f;
        if(player==null)return;
        if(Now>=sent || player.health!=lastLife || player.healthBlue!=lastBlue || Scenes.GetActiveScene().handle!=lastScene || (moved&&Now>=lastStatus+.06f)){
            lastStatus=Now;sent=Now+(paired==3?.033f:want!=0||peerWant!=0?.06f:InBossRoom()||moved?.25f:.49f);
            try{SendStatus();}catch(InvalidOperationException){}
        }
        Travel();
    }
    void CoopHUD(){
        if(HallGame30)return;
        if(!hide22)SocialDraw();
        float s=Mathf.Clamp(Screen.height/800f,.72f,1.5f);
        if(!hide22&&!MenuActive() && Fresh){
            float scale=s;s*=sizes23[scale23]*.01f;
            Rect r=new Rect(hudPlace22==1?12*s:Screen.width-228*s,hudPlace22==2?Screen.height-84*s:20*s,216*s,42*s);
            r.x=Mathf.Clamp(r.x+offsetX30*Screen.width/100f,0,Mathf.Max(0,Screen.width-r.width));
            r.y=Mathf.Clamp(r.y+offsetY30*Screen.height/100f,0,Mathf.Max(0,Screen.height-r.height));
            GUI.DrawTexture(r,BarImage("button"));
            if(remoteDown!=0)DownBadge(r,s);else Masks(r);s=scale;
        }
        if(MapOpen && Fresh){
            var r=new Rect(Screen.width*.5f-146*s,Screen.height-90*s,292*s,43*s);
            Label(new Rect(r.x,r.y-32*s,r.width,30*s),"Partner   "+partnerRoom.Replace('_',' '),15*s,Color.white);
            if(CanTravel() && destination==""){
                string caption=PlayerData.instance.geo<Fare?"Need "+Fare+" Geo":confirmRoom==partnerRoom&&Now<confirmUntil?"Confirm "+Fare+" Geo":peerFight&&!Same?"Join Fight  "+Fare+" Geo":"Travel   "+Fare+" Geo";
                if(ActionButton(r,caption,s))RequestTravel();
            }else if(Far && destination=="")Label(r,"Travel unavailable",16*s,Color.white);
        }
        string msg=paired==3?"Carrying   "+KeyText(keys19[7])+" to release":down!=0?"Down   "+Mathf.CeilToInt(remaining)+"s   "+Mathf.FloorToInt(rescue*100/revive)+"%":Same&&remoteDown!=0?"Stand by partner for "+revive+"s":Now<noticeUntil?notice:"";
        if(msg!="")Label(new Rect(0,Screen.height*.68f,Screen.width,36*s),msg,20*s,Color.white);
    }
    bool finishing,recovering;
    float stable;
    void Retry(){
        Arm31();
        inventory23=false;items23="";if(kickAt>0){FinishKick();return;}if(link==null||(!recovering&&!wasConnected)||retries>=12){Leave("Room closed");return;}
        string key=link.code;bool hosting=link.host;
        if(hosting && Hosting && Connected){
            link.Dispose();link=null;heard=-100;stable=0;Reset27();
            try{
                var sm=server.ServerApi.ServerManager;
                foreach(var player in new List<Hkmp.Api.Server.IServerPlayer>(sm.Players))
                    if(player.Username!=alias)sm.DisconnectPlayer(player.Id,Hkmp.Networking.Packet.Data.DisconnectReason.Shutdown);
            }catch(Exception e){Log(e.Message);}
        }else {string pass=access;Leave();access=pass;}
        retryCode=key;retryHost=hosting;recovering=true;retries++;
        lastRetry=Now+(hosting?.6f:1.6f)+Math.Min(8,retries*.85f);
        roomMessage="Reconnecting  "+retries+"/12";
    }
    void PreviewSkin(Rect box,int id=-1,bool seated=false){
        if(id<0)id=skin;
        var h=HeroController.instance;if(!h)return;
        var sprite=h.GetComponent<tk2dSprite>();if(!sprite)return;
        var animator=h.GetComponent<tk2dSpriteAnimator>();
        var clip=animator?animator.GetClipByName("Idle"):null;
        var def=sprite.CurrentSprite;
        if(clip!=null && clip.frames.Length>0){
            var frame=clip.frames[seated&&reduce22?0:(int)(Now*Mathf.Max(1f,clip.fps))%clip.frames.Length];
            def=frame.spriteCollection.spriteDefinitions[frame.spriteId];
        }
        var uv=def.uvs;if(uv==null||uv.Length<4)return;
        var tex=id==0?sprite.GetComponent<Renderer>().sharedMaterial.mainTexture:sheets[id];
        if(!tex)return;
        Vector2 a=uv[2],b=uv[3],c=uv[0];
        float w=box.width,hgt=box.height;
        bool rot=Mathf.Abs(b.y-a.y)>Mathf.Abs(b.x-a.x);
        float ratio=Vector2.Distance(b,a)/Mathf.Max(.0001f,Vector2.Distance(c,a));
        if(w/hgt>ratio)w=hgt*ratio;else hgt=w/ratio;
        var center=seated?new Vector2(box.center.x,box.yMax-hgt*.5f):box.center+Vector2.up*(Mathf.Sin(Now*2.7f)*box.height*.04f);
        var saved=GUI.matrix;
        if(rot)GUIUtility.RotateAroundPivot(90,center);
        Rect src=rot?new Rect(a.x,b.y,c.x-a.x,a.y-b.y):new Rect(a.x,a.y,b.x-a.x,c.y-a.y);
        float width=rot?hgt:w,height=rot?w:hgt;
        GUI.DrawTextureWithTexCoords(new Rect(center.x-width/2,center.y-height/2,width,height),tex,src);
        GUI.matrix=saved;
    }
}
