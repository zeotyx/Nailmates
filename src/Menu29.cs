using System;
using UnityEngine;
public sealed partial class SharedBoss {
    static readonly string[] modes29={"Duo Pantheon","Boss rush","Shuffled five","Endless","One mask","Shared masks","Soul Link","Against the clock","Radiance climb","No Eyes finale","Hide and Seek","Treasure Hunt","Bodyguard","Survival Night"};
    static readonly string[] hints29={"Practice only   •   Unlocked fights in order","Choose up to eight fights in order","One draw for both players","Each wave adds 15% health, up to 4×","One hit ends the trial","One combined pool, no healing","Each hit also wounds your partner","Defeat one boss in 90 seconds","Advance through native phase gates","Begin at one third health","Host seeks after 12 s   /   Hall only","Find five lights together in 90 s","Guest has three hits   /   Host guards","Survive five rising boss waves"};
    static readonly string[] mods29={"Boss health   x1.5","Damage taken   x2","No healing","No revives"};
    int pane29,view29;
    void Page29(int pane){pane29=pane;focus26=view29=0;press26=false;}
    static string Time29(int ms)=>ms==0?"—":(ms/1000f).ToString("0.00")+" s";
    static string Name29(string scene)=>scene==Hall29?"Hall of Gods":scene.Substring(3).Replace('_',' ');
    string Best29(bool duo){
        int n=PlayerPrefs.GetInt(Record29(duo));
        return mode29==3?n+" waves":Time29(n);
    }
    void Menu29(Func<float,float,float,float,Rect> r,float s){
        bool Row(int i,string title)=>Choice24(r(230,110+i*39,464,38),title,s*.83f);
        void Note(int i,string title)=>Label(r(220,110+i*39,484,38),title,16*s,dyes[1]);
        void Line(int i)=>Ornament261(r(462,129+i*39,0,0).center,s*.82f);
        bool pending=proposal29!="";
        if(tab19==20){
            Note(0,"Experimental Godhome rules");Line(1);
            Note(2,"Both players must opt in for this session.");
            Note(3,"Only challenge copies can use these rules.");
            if(!Connected)Note(5,"Connect first");
            else if(Running29||pending)Note(5,"Locked during invitations and trials");
            else if(Row(5,"Custom modifiers     "+OnOff(opt29))){
                opt29=!opt29;beat29=0;draft29="0000";
            }
            Note(6,otherOpt29?"Partner opted in":"Partner has not opted in");return;
        }
        if(Running29){
            Note(0,modes29[mode29]);Line(1);Note(2,Name29(Target29));
            Note(3,live29&&mode29>=8?Status30:won29?"Waiting for partner":live29?"In battle":"Gathering both players");
            if(Row(6,"End trial together")){fail29=true;book=false;}return;
        }
        if(pane29==3){page23=3;AdventureMenu23(r,s);return;}
        if(!HallReady29||bosses29.Count==0){
            Note(0,"Hall of Gods");Line(1);
            Note(2,Profile29?"Meet in the Hall on two challenge saves.":"Multiplayer   /   Choose your campaign");
            Note(3,Profile29?"Both players need Nailmates 0.30.":"Copy it to a free challenge slot first.");
            if(Row(6,"Godhome settings"))Page29(3);
            return;
        }
        if(pending||result29!=""){
            Note(0,modes29[mode29]+"    •    "+(pending?"Invitation":result29));
            if(Row(1,(view29+1)+" / "+route29.Count+"     "+Name29(route29[view29])))view29=(view29+1)%route29.Count;
            Note(2,mode29==10||mode29==11?Range30:rules29=="0000"?"Standard rules":"Experimental   •   "+(rules29[0]=='1'?"HP x1.5":"HP x1")+"   "+(rules29[1]=='1'?"Damage x2":"Damage x1"));
            Note(3,mode29>=8&&rules29=="0000"?hints29[mode29]:(rules29[2]=='1'||mode29==5||mode29==4?"No healing":"Healing on")+"    /    "+(rules29[3]=='1'||mode29==4||mode29==5?"No revives":"Revives on"));
            Note(4,"Personal   "+Best29(false)+"      Duo   "+Best29(true));
            if(pending){
                if(Hosting||accepted29)Note(5,"Waiting for partner");
                else if(Row(5,"Accept trial")){accepted29=true;Send29("yes|"+proposal29);}
                if(Row(6,"Decline or cancel")){Send29("cancel|"+proposal29);proposal29="";Page29(0);}
            }else{
                if(rules29!="0000"&&!Custom29)Note(5,"Experimental rules unavailable");
                else if(vote29)Note(5,"Waiting for a second vote");
                else if(Row(5,otherVote29?"Accept retry":"Vote to retry")){vote29=true;Send29("retry|"+last29);Retry29();}
                if(Row(6,"Leave results")){result29="";Page29(0);}
            }
            return;
        }
        if(pane29==4){Stats30(r,s);return;}
        if(!Hosting){
            if(Row(5,"Boss records"))Page29(4);Note(1,"Waiting for a trial");Line(2);Note(3,"Your host chooses the route.");
            if(Row(6,"Godhome settings"))Page29(3);return;
        }
        if(pane29==2&&Custom29){
            Note(0,"Experimental   •   This trial only");
            for(int i=0;i<4;i++)if(Row(i+1,mods29[i]+"     "+OnOff(draft29[i]=='1'))){
                var chars=draft29.ToCharArray();chars[i]=chars[i]=='1'?'0':'1';draft29=new string(chars);
            }
            if(Row(5,"Restore standard rules"))draft29="0000";
            if(Row(6,"Done"))Page29(0);return;
        }
        if(pane29==1){
            if(Row(0,"Choose    "+Name29(bosses29[pick29])))pick29=(pick29+1)%bosses29.Count;
            if(Row(1,"Add to route     "+order29.Count+" / 8")&&order29.Count<8)order29.Add(bosses29[pick29]);
            if(order29.Count>0){
                view29%=order29.Count;
                if(Row(2,(view29+1)+"     "+Name29(order29[view29])))view29=(view29+1)%order29.Count;
                if(Row(3,"Remove selected fight"))order29.RemoveAt(view29);
            }
            if(Row(5,"Done"))Page29(0);return;
        }
        if(Choice24(r(230,110,90,38),"Prev",s*.76f))mode29=(mode29+modes29.Length-1)%modes29.Length;
        Label(r(322,110,280,38),modes29[mode29],20*s,Color.white);
        if(Choice24(r(604,110,90,38),"Next",s*.76f))mode29=(mode29+1)%modes29.Length;
        Note(1,hints29[mode29]);
        if(mode29==0){
            if(circuits29.Count==0)Note(2,"No unlocked Pantheon loaded");
            else if(Row(2,"Circuit "+(circuit29+1)+"    •    "+circuits29[circuit29].Length+" fights"))circuit29=(circuit29+1)%circuits29.Count;
        }else if(mode29==1){if(Row(2,"Edit route    •    "+order29.Count+" fights"))Page29(1);}
        else if(mode29>=4&&mode29<=7||mode29==12){if(Row(2,Name29(bosses29[pick29])))pick29=(pick29+1)%bosses29.Count;}
        if((mode29==10||mode29==11)&&Row(2,Range30))radius30=(radius30+1)%3;
        if(Custom29&&mode29!=10&&mode29!=11&&Row(3,"Experimental modifiers"))Page29(2);
        if(Row(4,"Boss records"))Page29(4);
        if(Row(5,"Invite partner")){Page29(0);Offer29();}
        if(Row(6,"Godhome settings"))Page29(3);
    }
    void Hud29(){
        float s=Scale261,x=Screen.width*.5f;
        string status=mode29>=8&&live29?Status30:!live29?"Waiting for both players":won29?"Waiting for partner":mode29==5?pool29+" masks":mode29==7?Mathf.Max(0,90-elapsed29).ToString("0.0")+" s":Time29((int)(elapsed29*1000));
        Label(new Rect(x-220*s,14*s,440*s,32*s),modes29[mode29]+"   •   "+(wave29+1)+"    "+status,16*s,Color.white);
        float t=Now-intro29;
        if(!live29||t>3||HallGame30)return;
        float fade=reduce22?1:Mathf.Clamp01(Mathf.Min(t*4,(3-t)*2));
        Color old=GUI.color;GUI.color=new Color(1,1,1,fade);
        float y=Screen.height*.28f+(1-fade)*12*s;
        Ornament261(new Vector2(x,y),s*(.55f+.35f*fade));
        Label(new Rect(x-240*s,y+6*s,480*s,46*s),Name29(Target29),26*s,Color.white);
        GUI.color=old;
    }
}
