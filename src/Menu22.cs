using System;
using UnityEngine;
public sealed partial class SharedBoss {
    bool reduce22,hints22=true,wheel22;
    int keyPage22,undoIndex22=-1,choice22=-1;
    KeyCode undo22;
    readonly string[] actions22={"Wave","Bow","Laugh","Heart","Sit","Hug","Hold","Carry","Photo","Capture","Wheel","Ready","Travel","Menu","Ping","SOUL","Ward","Retry","Ride","Sleep"};
    readonly string[] tabs22={"Party","Wardrobe","Combat","Journal","Controls","Friends","Room rules","Connection","Campaign","Journey","Display","Adventure","Together","Duet"};
    static readonly KeyCode[] extra22={KeyCode.Tab,KeyCode.R,KeyCode.T,KeyCode.F12,KeyCode.P,KeyCode.F7,KeyCode.F8,KeyCode.F9,KeyCode.B,KeyCode.N};
    void Capture22(int i,KeyCode k){
        if(k==KeyCode.Escape){bind=-1;return;}
        if(k==KeyCode.F11||Array.FindIndex(keys19,v=>v==k)>=0&&keys19[i]!=k){Tell("Already bound - choose another key");return;}
        undoIndex22=i;undo22=keys19[i];Bind19(i,k);
    }
    void UndoKey22(){if(undoIndex22>=0){Bind19(undoIndex22,undo22);undoIndex22=-1;}}
    void Input22(){
        if(bind>=0){
            if(Input.anyKeyDown)foreach(KeyCode k in Enum.GetValues(typeof(KeyCode)))
                if(((int)k<323||(int)k>=330)&&Input.GetKeyDown(k)){Capture22(bind,k);break;}
            return;
        }
        if(Input.GetKeyDown(keys19[13])||Input.GetKeyDown(KeyCode.F11)){
            if(photo)Photo(false);if(book)Save19();book=!book;wheel22=false;
        }
        if(!Connected||book||!HeroController.instance||MenuActive()){wheel22=false;return;}
        if(Press19(11)){ToggleReady();sent=0;}
        if(Press19(12))RequestTravel();
        if(Press19(14))Ping19();
        if(Press19(15))Gift19(false);
        if(Press19(16))Gift19(true);
        if(Press19(17)&&Arena19()){vote=Now+12;SocialSend("vote|"+partnerRoom);}
        if(Press19(10)){wheel22=true;choice22=-1;}
        if(!wheel22)return;
        Vector2 v=(Vector2)Input.mousePosition-new Vector2(Screen.width,Screen.height)*.5f;
        if((int)keys19[10]>=330)v=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"))*100;
        choice22=v.magnitude<38?-1:((Mathf.RoundToInt(Mathf.Atan2(v.x,v.y)*4/Mathf.PI)+8)%8);
        if(!Input.GetKey(keys19[10])){
            ReleaseWheel22();
        }
    }
    void ReleaseWheel22(){
        if(wheel22){
            wheel22=false;
            if(choice22>=0&&choice22<5)Gesture(choice22);
            else if(choice22>=5)RequestPair(choice22-4);
        }
    }
    void Hud22(){
        Alerts22();
        if(!Connected||!HeroController.instance||MenuActive()||photo)return;
        Clock23();DrawParty231();
        if(wheel22){
            var c=new Vector2(Screen.width,Screen.height)/2;
            float r=Mathf.Min(Screen.height*.28f,Screen.width*.32f,174);
            for(int i=0;i<8;i++){
                float a=i*Mathf.PI/4;
                var p=c+new Vector2(Mathf.Sin(a),-Mathf.Cos(a))*r;
                var box=new Rect(p.x-r*.37f,p.y-21,r*.74f,42);
                GUI.DrawTexture(box,BarImage("button"));
                Label(box,actions22[i],18,i==choice22?dyes[3]:Color.white);
            }
            Label(new Rect(c.x-75,c.y-16,150,32),choice22<0?"Cancel":"Release",17,dyes[1]);
        }
        if(waiting22)Label(new Rect(Screen.width*.11f,Screen.height*.32f,Screen.width*.78f,30),
            KeyText(keys19[11])+"  Ready   You "+OnOff(myReady)+"   Partner "+OnOff(peerReady)+"   "+Mathf.CeilToInt(release22-Now)+" s",22,Color.white);
        else if(hints22&&Fresh&&!wheel22){
            string hint=Same&&remoteDown!=0?KeyText(keys19[7])+"   Carry   /   Revive in "+revive+"s    "+RescueTime231()+" left":
                CanTravel()?KeyText(keys19[12])+"   "+(confirmUntil>Now?"Confirm":"Travel")+"   "+Fare+" Geo":
                Same&&!InBossRoom()&&Vector2.Distance(partnerPos,HeroController.instance.transform.position)<4&&Cost231()!=""?Cost231():
                Same&&!InBossRoom()?KeyText(keys19[10])+"   Gestures     "+KeyText(keys19[13])+"   Party":"";
            Label(new Rect(0,Screen.height*.88f,Screen.width,24),hint,16,Color.white);
        }
    }
    void Menu22(){
        float s=Mathf.Min(Screen.width/770f,Screen.height/490f,1.65f);
        Rect R(float x,float y,float w,float h)=>new Rect((Screen.width-740*s)/2+x*s,(Screen.height-460*s)/2+y*s,w*s,h*s);
        GUI.depth=-100;Frame20(R(0,0,740,460),s);
        int[] group=tab19==1||tab19==4||tab19==6||tab19==7||tab19==10||tab19==11
            ?new[]{1,4,6,7,10,11}:new[]{0,13,12,8,9,2,3,5};
        bool options=group.Length==6;
        if(ActionButton(R(22,30,170,42),options?"Party":"Settings",s*.83f)){bind=-1;tab19=options?0:4;}
        for(int row=0;row<group.Length;row++){
            int i=group[row];
            var rect=R(25,76+row*38,166,36);
            if(tab19==i)GUI.DrawTexture(rect,BarImage("button"));
            Label(rect,tabs22[i],17*s,i==tab19?Color.white:dyes[1]);
            if(PadButton26(rect)||GUI.Button(rect,GUIContent.none,GUIStyle.none)){tab19=i;bind=-1;GUI.FocusControl(null);}
        }
        Stroke(R(199,40,0,0).center,R(199,415,0,0).center,s,new Color(.4f,.55f,.67f));
        Label(R(220,32,486,38),tabs22[tab19],25*s,Color.white);
        if(ActionButton(R(22,384,170,40),"Close   "+KeyText(keys19[13]),s*.76f)){Save19();book=false;bind=-1;}
        if(Now<noticeUntil)Label(R(205,404,520,26),notice,15*s,dyes[3]);
        if(tab19==13)Menu26(R,s);
        else if(tab19==12)Hall25(R,s);
        else if(tab19==11)AdventureMenu23(R,s);
        else if(tab19==4){
            for(int j=0;j<6;j++){
                int i=keyPage22*6+j;if(i>=actions22.Length)break;
                if(ActionButton(R(214,79+j*43,365,40),actions22[i]+"     "+(bind==i?"Press key or pad":KeyText(keys19[i])),s*.83f))bind=i;
                if(ActionButton(R(574,79+j*43,140,40),"Reset",s*.76f))Capture22(i,DefaultKey(i));
            }
            if(ActionButton(R(212,348,240,40),"Next   "+(keyPage22+1)+" / "+((keys19.Length+5)/6),s*.8f)){keyPage22=(keyPage22+1)%((keys19.Length+5)/6);bind=-1;}
            if(ActionButton(R(465,348,235,40),"Undo",s*.8f))UndoKey22();
        }else if(tab19==7){
            Label(R(220,262,490,32),StatsLine22(),17*s,Color.white);
            Label(R(220,120,490,32),Summary231(),16*s,dyes[1]);
            if(ActionButton(R(216,303,240,41),profiles231[profile231]+" motion",.76f*s))profile231=(profile231+1)%3;
            if(ActionButton(R(462,303,240,41),"Refresh fight",.76f*s))RepairParty231();
            if(ActionButton(R(216,350,240,41),"Hit direction   "+OnOff(hitHints231),.74f*s))hitHints231=!hitHints231;
            if(ActionButton(R(462,350,240,41),"Partner goal   "+OnOff(showGoal231),.74f*s))showGoal231=!showGoal231;
            Label(R(220,80,490,36),Network22(),16*s,dyes[1]);
            if(ActionButton(R(220,157,486,43),"Wait in Godhome    "+OnOff(wait22),s))wait22=!wait22;
            if(ActionButton(R(220,215,486,43),"Action hints    "+OnOff(hints22),s))hints22=!hints22;
        }else if(tab19==8||tab19==9){
            bool Row(int i,string text)=>ActionButton(R(216,78+i*45,492,41),text,s*.86f);
            if(tab19==9)Journey22(Row);
            else{
                var box=R(240,78,440,40);
                campaign22=Plain(GUI.TextField(box,campaign22,22,GUIStyle.none),22);
                Label(box,campaign22==""?"Name your adventure":campaign22,20*s,dyes[1]);
                if(!Campaign22){if(Row(1,"Copy to new campaign slot"))Create22();}
                else if(Row(1,active24?"Pause sync for this session":offer24!=""?"Cancel linking":"Pair campaigns"))Link24();
                if(Campaign22){
                    if(Hosting){if(Row(2,"Save checkpoint together"))Checkpoint22();}
                    else if(Row(2,"Allow host checkpoints     "+(allowBackup22?"On":"Off")))allowBackup22=!allowBackup22;
                    var files=Backups22();
                    if(files.Length>0){
                        restore22%=files.Length;
                        int selected=restore22;string id=System.IO.Path.GetFileNameWithoutExtension(files[selected]);
                        if(Row(3,(id==theirCheckpoint22?"Matched   ":"Backup   ")+id+"   >"))restore22=(restore22+1)%files.Length;
                        if(Row(4,"Restore into empty slot"))Copy22(Current22,files[selected],campaign22);
                    }
                    Label(R(220,324,475,42),"Slot "+Current22+"   "+status24,17*s,dyes[1]);
                }else Label(R(215,238,490,50),"Load the new slot from the title screen.",17*s,dyes[1]);
            }
        }else if(tab19==10)Comfort22((i,title)=>ActionButton(R(216,78+i*49,492,44),title,s*.87f));
        else ExtraDraw();
    }
}
