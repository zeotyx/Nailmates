using System;
using UnityEngine;
public sealed partial class SharedBoss {
    string profile27="",peer27="",news27="",lastArea27="",fight27="",unlock27="";
    float opened27,refresh27,hello27,newsEnd27,intro27,scan27,ready27;
    bool lobby27,bench27;
    float releaseReady27;
    bool Compatible27=>version22==GetVersion()&&peer27!="";
    bool BenchTogether27=>Same&&HeroController.instance&&PlayerData.instance.atBench&&wasBench&&
        Vector2.Distance(HeroController.instance.transform.position,partnerPos)<3;
    string Me27=>Plain(string.IsNullOrEmpty(nick)?alias:nick,14);
    string Them27=>string.IsNullOrEmpty(buddy)?"Partner":Plain(buddy,14);
    void Reset27(){
        Reset31();Reset30();Clear29();
        Reset28();
        peer27=profile27=version22=lastArea27=fight27=unlock27="";
        lobby27=bench27=false;releaseReady27=0;hello27=refresh27=ready27=intro27=newsEnd27=0;
    }
    void Announce27(){
        if(Now<hello27&&Fresh)return;
        hello27=Now+5;All19("version22|"+GetVersion());
    }
    void Hello27(string[] a){
        if(!Connected||a.Length!=3||a[0].Length!=32)return;
        if(a[2]!=GetVersion()){
            if(!Hosting)Leave("Partner needs Nailmates "+GetVersion());
            else {Tell("Different version   /   Ask your partner to update");if(link!=null)Retry();}
            return;
        }
        if(peer27==a[0])return;
        if(peer27!=""){Reset31();Reset30();Clear29();lobby27=false;myReady=false;}
        peer27=a[0];version22=a[2];next19=hello27=refresh27=sent=0;
        peerChange=receivedStyle=-1;peerReady=false;
        SocialSend("version22|"+GetVersion());
    }
    void News27(string text){news27=text;newsEnd27=Now+3.4f;}
    void Discover27(string room){
        var area=Plain(room.Split('_')[0],22);
        switch(area){
            case "Crossroads":area="Forgotten Crossroads";break;
            case "Fungus1":area="Greenpath";break;
            case "Fungus2":area="Fungal Wastes";break;
            case "Fungus3":area="Queen's Gardens";break;
            case "Ruins":area="City of Tears";break;
            case "Mines":area="Crystal Peak";break;
            case "Waterways":area="Royal Waterways";break;
            case "Town":area="Dirtmouth";break;
        }
        if(area==lastArea27||area=="GG"||area=="")return;
        lastArea27=area;Remember31("Discovered "+area,true);News27("Discovered    "+area);SocialSend("found27|"+area);
    }
    static readonly string[] abilities27={"hasDash","hasWalljump","hasSuperDash","hasDoubleJump","hasAcidArmour","hasDreamNail","hasShadowDash"};
    static readonly string[] names27={"Mothwing Cloak","Mantis Claw","Crystal Heart","Monarch Wings","Isma's Tear","Dream Nail","Shade Cloak"};
    int starterSlot32,starterPage32;
    void Tick27(){
        if(starterSlot32!=0&&Room22!="Menu_Title"&&HeroController.instance&&PlayerData.instance!=null&&Still()&&!MenuActive()){
            if(Current22==starterSlot32&&Campaign22&&!Connected&&link==null){
                book=true;Go261(0,6);
            }
            starterSlot32=0;
        }
        if(!Fresh||!Compatible27||!HeroController.instance||PlayerData.instance==null)return;
        var p=PlayerData.instance;
        if(!lobby27&&recovering)lobby27=true;
        if(!lobby27&&!recovering&&!MenuActive()&&!book&&!photo&&Still()&&!InBossRoom()){
            lobby27=true;book=true;Go261(0,6);
        }
        if(releaseReady27>0&&Now>releaseReady27){releaseReady27=0;if(!InBossRoom()){myReady=false;sent=0;}}
        if(book&&section261>=0&&tab19==14&&myReady&&peerReady){
            if(ready27==0)ready27=Now+1;
            if(Now>ready27){Toggle261();releaseReady27=Now+3;sent=0;}
        }else ready27=0;
        if(photo)PhotoInput27();
        if(Now<scan27)return;
        scan27=Now+.5f;
        string bits="";
        for(int i=0;i<abilities27.Length;i++){
            bool has=p.GetBool(abilities27[i]);bits+=has?"1":"0";
            if(has&&unlock27.Length==abilities27.Length&&unlock27[i]=='0'){
                News27("Acquired    "+names27[i]);SocialSend("found27|"+names27[i]);
            }
        }
        unlock27=bits;
        if(fight27!=Room22){fight27="";intro27=0;}
        if(Same&&fight27==""&&!waiting22&&ActiveFight()){
            fight27=Room22;intro27=Now+2.6f;
        }
    }
    void Bench27(){
        if(!BenchTogether27){bench27=false;return;}
        if(!bench27)News27("Resting together");
        bench27=true;
        // Only move the rendered child, never either player's respawn point.
        foreach(var player in pipe.ClientApi.ClientManager.Players){
            if(!player.IsInLocalScene||player.Username==alias||!player.PlayerObject)continue;
            var root=player.PlayerObject.transform;
            var sprite=root.GetComponentInChildren<tk2dSprite>();
            if(!sprite||sprite.transform==root)return;
            var delta=HeroController.instance.transform.position.x-root.position.x;
            if(Mathf.Abs(delta)<.85f){
                visual22=sprite.transform;offset22=Vector3.right*(delta+(Hosting?1:-1)*.92f);
                visual22.position+=offset22;
            }
            break;
        }
    }
    void Lights27(float s){
        if(reduce22||contrast22||Event.current.type!=EventType.Repaint)return;
        var old=GUI.color;
        for(int i=0;i<24;i++){
            float y=Mathf.Repeat(i*.618f-Now*(.009f+.001f*(i%5)),1);
            float x=(.5f+.45f*Mathf.Sin(13.71f*i+.08f*Now))*Screen.width;
            float radius=(1+i%3)*s*.65f;
            GUI.color=new Color(.73f,.86f,1,.28f*Mathf.Sin(y*Mathf.PI));
            GUI.DrawTexture(new Rect(x,y*Screen.height,radius,radius),Texture2D.whiteTexture);
        }
        GUI.color=old;
    }
    void StarterPage32(int page){
        starterPage32=page;press26=false;focus26=0;roomMessage="";
        if(page==2)codeInput="";
    }
    void Starter32(Func<float,float,float,float,Rect> r,float s){
        bool Row(int i,string title)=>Choice24(r(238,127+i*46,448,42),title,.93f*s);
        void Note(int i,string title)=>Label(r(238,127+i*46,448,42),title,17*s,dyes[1]);
        if(link!=null||Connected||Hosting||retryCode!=null){
            if(link!=null&&link.host&&link.ready){
                Note(0,Now<copiedUntil?"Code copied":"Select the room code to copy it");
                if(Row(1,link.code)){GUIUtility.systemCopyBuffer=link.code;copiedUntil=Now+2;}
                Note(2,listed?"Listed room":"Private room");
            }else Note(1,Fresh?"Check your partner's version":"Connecting...");
            if(Row(4,owned?"End room":"Leave room"))Leave();
            return;
        }
        if(starterPage32==0){
            if(Row(0,"Host game")){listed=false;StarterPage32(1);}
            if(Row(1,"Join game"))StarterPage32(2);
            if(Campaign22&&RoomLink.Valid(resumeCode22)&&Row(2,resumeHost22?"Rehost last room":"Rejoin last room"))ResumeRoom22();
            if(Row(3,"Change skin")){Go261(2,0);return32=1;}
        }else if(starterPage32==1){
            var field=r(245,127,434,42);
            roomName=System.Text.RegularExpressions.Regex.Replace(GUI.TextField(field,roomName,18,GUIStyle.none),"[^a-zA-Z0-9 _-]","");
            Note(0,roomName==""?"Enter room name":roomName);
            if(Row(1,listed?"Listed room":"Private room"))listed=!listed;
            if(Row(2,"Join fights    "+OnOff(allowFight)))allowFight=!allowFight;
            if(Row(3,"Create room")){
                roomName=roomName.Trim();if(roomName=="")roomName="Hallownest";
                StartRoom(true,"");
            }
        }else{
            Note(0,"Enter a room code or invite link");
            codeInput=GUI.TextField(r(245,173,434,42),codeInput,100,GUIStyle.none);
            Note(1,codeInput==""?"Click here to enter code":codeInput.Length>24?"Invite link":codeInput);
            if(Row(2,"Paste from clipboard"))codeInput=(GUIUtility.systemCopyBuffer??"").Trim();
            if(Row(3,"Join room"))StartRoom(false,codeInput.Trim());
        }
        if(roomMessage!="")Note(5,roomMessage);
    }
    void Lobby27(Func<float,float,float,float,Rect> r,float s){
        if(!Fresh||!Compatible27){Starter32(r,s);return;}
        lobby27=true;
        if(Split32){
            bool connected=Fresh&&Compatible27;
            Label(r(238,165,448,42),connected?(peerReady?Them27+" is ready":"Waiting for "+Them27):"Waiting for a partner",19*s,Color.white);
            if(connected){
                if(Choice24(r(265,219,394,50),myReady?"Cancel ready":"Ready up",s)){ToggleReady();sent=0;}
                if(Choice24(r(265,276,394,46),"Change skin",.92f*s)){Go261(2,0);return32=1;}
            }else Label(r(235,224,454,44),"Pause to host or join a room",18*s,dyes[1]);
            return;
        }
        // The illustration is 576 x 224. The seat runs along y = 142.
        var scene=r(174,100,576,224);
        GUI.DrawTexture(scene,BarImage("waystation"));
        bool together=Fresh&&Compatible27;
        foreach(int side in new[]{-1,1}){
            bool mine=side<0;
            bool present=mine||together;
            bool ready=present&&(mine?myReady:peerReady);
            if(present){
                int id=mine?skin:remoteStyle;
                if(id<0||id>=sheets.Length)id=0;
                if(id>0)LoadSheet(id);
                PreviewSkin(r(406+side*56,130,112,112),id,true);
            }
            var name=r(358+side*100,300,208,32);
            Label(name,mine?Me27:present?Them27:"Waiting for a player",20*s,Color.white);
            if(!present)continue;
            var status=r(378+side*100,332,168,24);
            Label(status,ready?"Ready":"Not ready",16*s,ready?Color.white:new Color(.72f,.79f,.84f));
            if(ready){
                var stem=status.center+new Vector2(-44,4)*s;
                var tip=stem+new Vector2(12,-10)*s;
                foreach(var bend in new[]{new Vector2(1,-9),new Vector2(10,0)}){
                    var mid=stem+bend*s;
                    Stroke(stem,mid,s,Color.white);Stroke(mid,tip,s,Color.white);
                }
            }
        }
        if(together){
            if(Choice24(r(342,368,240,44),myReady?"Cancel ready":"Ready up",s)){ToggleReady();sent=0;}
        }else Label(r(222,368,480,44),"Pause to host or join",18*s,dyes[1]);
    }
    void Hud27(){
        if(!Fresh||!HeroController.instance||!Camera.main||MapOpen)return;
        Hints28();
        float s=Scale261;
        if(Now<intro27&&Same&&!waiting22){
            float fade=reduce22?1:Mathf.Clamp01(Mathf.Min(intro27-Now,2.6f-intro27+Now)*4);
            var old=GUI.color;GUI.color=new Color(1,1,1,fade);
            Label(new Rect(0,Screen.height*.19f,Screen.width,40*s),Me27+"    &    "+Them27,26*s,Color.white);
            Ornament261(new Vector2(Screen.width/2,Screen.height*.19f+44*s),s);GUI.color=old;
        }else if(Now<newsEnd27)Label(new Rect(0,Screen.height*.72f,Screen.width,30*s),news27,18*s,Color.white);
        if(!Same||!hints22||Event.current.type!=EventType.Repaint)return;
        Vector2 at=ScreenAt(partnerPos),center=new Vector2(Screen.width,Screen.height)*.5f;
        if(new Rect(0,0,Screen.width,Screen.height).Contains(at))return;
        Vector2 dir=(at-center).normalized,normal=new Vector2(-dir.y,dir.x);
        var tip=center+dir*Mathf.Min((center.x-24*s)/Mathf.Max(.001f,Mathf.Abs(dir.x)),(center.y-32*s)/Mathf.Max(.001f,Mathf.Abs(dir.y)));
        foreach(int sign in new[]{-1,1}){
            var wing=tip-dir*16*s+normal*sign*7*s;
            Stroke(tip,wing,2*s,Color.white);Stroke(wing,tip-dir*11*s,s,dyes[1]);
        }
    }
}
