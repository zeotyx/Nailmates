using System;
using UnityEngine;
using System.IO;

public sealed partial class SharedBoss {
    int focus26,count26,total26;
    bool pad26,press26;
    Vector3 lastMouse32;
    void Pad26(){
        if((Input.mousePosition-lastMouse32).sqrMagnitude>4){pad26=false;lastMouse32=Input.mousePosition;}
        if(bind>=0)return;
        if(Room22!="Menu_Title"&&Input.GetKeyDown(KeyCode.JoystickButton9)){
            Toggle261();pad26=true;focus26=0;press26=false;return;
        }
        if(!book&&!menu24&&(!MenuActive()||Room22=="Menu_Title"))return;
        bool keyboard=book||menu24;
        var actions=GameManager.instance&&GameManager.instance.inputHandler?GameManager.instance.inputHandler.inputActions:null;
        bool cancel=Input.GetKeyDown(KeyCode.JoystickButton1)||actions!=null&&actions.menuCancel.WasPressed;
        if(menu24&&!loading24&&(Input.GetKeyDown(KeyCode.Escape)||cancel)){
            if(preview25!=0)preview25=0;else menu24=false;
            press26=false;focus26=0;return;
        }
        if(book&&Input.GetKeyDown(KeyCode.Escape)){Back261();return;}
        if(cancel&&book){Back261();return;}
        int move=Input.GetKeyDown(KeyCode.JoystickButton5)?1:Input.GetKeyDown(KeyCode.JoystickButton4)?-1:0;
        if(actions!=null){
            if(actions.up.WasPressed)move=-1;
            if(actions.down.WasPressed)move=1;
            if(actions.menuSubmit.WasPressed)press26=pad26=true;
        }
        if(keyboard){
            if(Input.GetKeyDown(KeyCode.DownArrow))move=1;
            if(Input.GetKeyDown(KeyCode.UpArrow))move=-1;
            if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){press26=pad26=true;}
        }
        if(keyboard&&move==0){
            if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.JoystickButton7))move=1;
            if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.JoystickButton6))move=-1;
        }
        if(move!=0){pad26=true;focus26=(focus26+move+Math.Max(1,total26))%Math.Max(1,total26);}
        if(Input.GetKeyDown(KeyCode.JoystickButton0))press26=pad26=true;
        if(Input.GetMouseButtonDown(0))pad26=false;
    }
    void BeginPad26(){
        if(Event.current.type==EventType.Repaint){
            total26=count26;count26=0;
            if(total26>0&&focus26>=total26)focus26=0;
        }
    }
    bool PadButton26(Rect r,bool arrows=true){
        if(Event.current.type!=EventType.Repaint)return false;
        int n=count26++;
        if(!pad26||focus26!=n)return false;
        if(arrows)foreach(float x in new[]{r.x+4,r.xMax-4}){
            var c=new Vector2(x,r.center.y);
            Stroke(c-Vector2.up*6,c+Vector2.right*4,2,dyes[3]);
            Stroke(c+Vector2.right*4,c+Vector2.up*6,2,dyes[3]);
        }
        if(!press26)return false;
        press26=false;return true;
    }
    void DropImage26(){
        if(memory26)UnityEngine.Object.Destroy(memory26);
        memory26=null;albumFile26="";
    }
    string[] photos26=new string[0];
    void Browse26(int step){
        try{
            string folder=Path.Combine(Application.persistentDataPath,"Nailmates","Victories");
            photos26=Directory.Exists(folder)?Directory.GetFiles(folder,"Victory-*.png"):new string[0];
            Array.Sort(photos26,StringComparer.Ordinal);Array.Reverse(photos26);
            DropImage26();
            if(photos26.Length==0)return;
            album26=step==0?0:(album26+step+photos26.Length)%photos26.Length;
            albumFile26=photos26[album26];
            if(new FileInfo(albumFile26).Length>32000000)return;
            memory26=new Texture2D(2,2);
            if(!memory26.LoadImage(File.ReadAllBytes(albumFile26),true))DropImage26();
        }catch(Exception e){DropImage26();Log(e.Message);Tell("Cannot read photo");}
    }
    void Page26(int n){
        page26=(n+chapters26.Length)%chapters26.Length;
        if(page26==4)Browse26(0);else DropImage26();
    }
    void Menu26(Func<float,float,float,float,Rect> r,float s){
        bool Row(int i,string title)=>ActionButton(r(228,135+i*43,467,40),title,s*.81f);
        void Text(int i,string title)=>Label(r(214,135+i*43,496,40),title,16*s,dyes[1]);
        if(page26==0){
            if(Row(0,"Companion    "+pets26[pet26])){pet26=(pet26+1)%4;next26=0;}
            if(Row(1,"Lift and catch    "+(help26?(peerHelp26?"Together":"Waiting"):"Off"))){help26=!help26;next26=0;}
            if(Row(2,"Share map    "+(discover?(otherDiscover?"Together":"Waiting"):"Off"))){discover=!discover;next19=0;}
            Text(3,"Challenge rules   /   Adventure   /   Challenges   /   Godhome");
            if(!Same&&Fresh&&Dream26(partnerRoom)){
                if(Row(4,confirmRoom==partnerRoom?"Confirm   "+Fare+" Geo":"Follow dream   "+Fare+" Geo")){
                    if(CanTravel())RequestTravel();else Tell("Waiting for a safe entrance");
                }
            }else Text(4,"G or Select to lift   /   Catch is automatic");
            Text(5,"Both use a charged nail art for a twin strike");
        }else if(page26==1){
            for(int i=0;i<acts26.Length;i++){
                int mode=i==6?2:i>=4?i+4:i==2?4:i==3?5:i+6;
                if(ActionButton(r(228,106+i*35,467,34),(want==mode?"Stop    ":peerWant==mode?"Accept    ":"")+acts26[i],s*.81f)){
                    RequestPair(mode);book=false;
                }
            }

            if(ActionButton(r(228,351,229,36),"Offer flower",s*.8f))Gesture28(13);
            if(ActionButton(r(463,351,232,36),"Blow kiss",s*.8f))Gesture28(14);
        }else if(page26==2){
            Text(0,"Both players must agree");
            Text(1,"Land three close nail swings to win");
            Text(2,"No Geo or masks at stake");
            Text(3,winner26!=""?winner26:score26+"    /    "+rival26);
            if(Row(4,duel26?"Leave duel":peerDuel26?"Accept duel":"Invite partner")){Consent26();book=false;}
            Text(5,"Keep friendly fire off");
        }else if(page26==3){
            for(int i=0;i<9;i++){
                var cell=r(225+i%3*160,136+i/3*64,154,58);
                bool won=(marks26&(1<<i))!=0;
                var old=GUI.color;
                GUI.color=won?new Color(.44f,.31f,.15f,.85f):new Color(.13f,.23f,.31f,.48f);
                GUI.DrawTexture(cell,Texture2D.whiteTexture);GUI.color=old;
                Label(cell,board26==0?"-":Cell26(i).Replace('_',' '),13*s,won?dyes[3]:Color.white);
                if(won)Stroke(cell.center-Vector2.right*38*s+Vector2.up*14*s,cell.center+Vector2.right*38*s+Vector2.up*14*s,s,dyes[3]);
            }
            if(Hosting){if(Row(5,Bingo26()?"Bingo!    New board":board26==0?"Draw a board":"Shuffle board"))Board26();}
            else Text(5,Bingo26()?"Bingo!":"Host draws the board");
        }else if(page26==5){
            Text(0,"Meet at the Hall of Gods in a linked campaign");
            if(Hosting){
                if(Row(1,arenas26[selected26].Replace('_',' ')+"    >"))selected26=(selected26+1)%arenas26.Length;
                if(Row(2,"Invite to dream"))Offer26();
                Text(3,offered26==""?"Attuned difficulty":"Waiting for partner");
            }else if(offered26!=""){
                Text(1,offered26.Replace('_',' '));
                if(Row(2,"Enter together"))Accept26();
                if(Row(3,"Decline")){offered26="";awaiting26=false;}
            }else Text(2,"Waiting for a dream invitation");
            Text(4,"Both players choose to enter");
        }else{
            if(Split32&&memory26)Text(1,"Your photo album");
            else if(memory26)GUI.DrawTexture(r(237,132,450,205),memory26,ScaleMode.ScaleToFit);
            else Text(1,"Capture a portrait in Party / Together");
            if(ActionButton(r(228,350,112,40),"<",s))Browse26(-1);
            if(ActionButton(r(580,350,112,40),">",s))Browse26(1);
            Label(r(344,346,230,44),memory26?(album26+1)+"  /  "+photos26.Length:"No memories yet",17*s,dyes[1]);
        }
    }
}
