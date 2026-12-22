using UnityEngine;
public sealed partial class SharedBoss {
    // Each route points directly at an existing screen and its optional subpage.
    static readonly string[] categories261={"Party","Adventure","Appearance","Settings"};
    static readonly (string title,int tab,int page)[][] sections261={
        new[]{("Chat and travel",0,0),("Fellowship",12,0),("Partners",13,0),("Gestures",13,1),("Friends",5,0),("Friendly duel",13,2),("Lobby",14,0),("Teamwork",18,0),("Together",23,0)},
        new[]{("Campaign",8,0),("Gifts",16,0),("Story",17,0),("Journey",9,0),("Objectives",3,0),("Field notes",12,1),("Combat",2,0),("Godhome",19,0),("Boss bingo",13,3),("Shared dreams",13,5),("Battle record",12,2)},
        new[]{("Wardrobe",1,0),("Titles and looks",11,0),("Nail color",11,1),("Keepsakes",12,3),("Memories",13,4),("Soul effects",21,0)},
        new[]{("Controls",4,0),("Room rules",6,0),("Connection",7,0),("Display",10,0),("Party display",11,2),("History",11,4),("Updates",15,0),("Experiments",20,0),("HUD and privacy",22,0)}
    };
    float Scale261=>Mathf.Min(Screen.width/590f,Screen.height/490f);
    int category261=-1,section261=-1;
    void Go261(int category,int section=-1){
        pane31=0;panel30=0;pane29=0;opened27=Now;bind=-1;press26=false;focus26=0;
        DropImage26();
        category261=category;section261=section;
        if(section<0)return;
        var route=sections261[category][section];
        tab19=route.tab;
        if(tab19==11)page23=route.page;
        if(tab19==12)page25=route.page;
        if(tab19==13)Page26(route.page);
    }
    void Toggle261(){
        if(book)Save19();
        book=!book;Go261(-1);
    }
    void Back261(){
        if(tab19==23&&pane31!=0){pane31=0;focus26=0;return;}
        if(tab19==21&&section261>=0&&panel30!=0){Panel30(0);return;}
        if(tab19==19&&section261>=0&&pane29!=0){Page29(0);return;}
        if(section261>=0){int old=section261;Go261(category261);focus26=old;}
        else if(category261>=0){int old=category261;Go261(-1);focus26=old;}
        else Toggle261();
    }
    bool Index261(float s){
        GUI.depth=-100;
        var tint=GUI.color;
        GUI.color=new Color(.009f,.018f,.04f,contrast22?1:.92f);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
        bool lobby=section261>=0&&tab19==14;
        GUI.color=tint;if(!lobby)Lights27(s);
        Rect Row(float y,float w,float h)=>new Rect((Screen.width-w*s)/2,(Screen.height-460*s)/2+y*s,w*s,h*s);
        bool root=category261<0;
        var list=root?null:sections261[category261];
        string title=root?"Nailmates":section261<0?categories261[category261]:list[section261].title;
        if(lobby)title=Plain(Hosting?roomName:otherServer,24);
        if(string.IsNullOrWhiteSpace(title))title="Lobby";
        Label(Row(8+(reduce22?0:8*Mathf.Exp(-16*(Now-opened27))),520,46),title,32*s,Color.white);
        Ornament261(Row(61,0,0).center,s);
        if(section261<0){
            int count=root?4:list.Length;
            float pitch=Mathf.Min(root?60:48,310f/count);
            for(int i=0;i<count;i++){
                var area=Row(235+(i-count*.5f)*pitch,350,pitch-1);
                if(Choice24(area,root?categories261[i]:list[i].title,s*(root?1.2f:1))){
                    if(root)Go261(i);else Go261(category261,i);
                    return true;
                }
            }
        }
        if(Now<noticeUntil)Label(Row(396,540,24),notice,15*s,dyes[3]);
        if(Choice24(Row(421,212,36),root?"Close   "+KeyText(keys19[13]):"Back",s*.86f)){
            Back261();return true;
        }
        return section261<0;
    }
}
