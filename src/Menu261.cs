using UnityEngine;
public sealed partial class SharedBoss {
    // Each route points directly at an existing screen and its optional subpage.
    static readonly string[] categories261={"Party","Adventure","Appearance","Settings"};
    static readonly (string title,int tab,int page)[][] sections261={
        new[]{("Chat and travel",0,0),("Fellowship",12,0),("Partners",13,0),("Gestures",13,1),("Friends",5,0),("Friendly duel",13,2),("Lobby",14,0),("Teamwork",18,0),("Photos and gestures",23,0)},
        new[]{("Campaign",8,0),("Gifts",16,0),("Story",17,0),("Journey",9,0),("Objectives",3,0),("Field notes",12,1),("Combat",2,0),("Godhome",19,0),("Boss bingo",13,3),("Shared dreams",13,5),("Battle record",12,2)},
        new[]{("Wardrobe",1,0),("Titles and looks",11,0),("Nail color",11,1),("Keepsakes",12,3),("Memories",13,4),("Soul effects",21,0)},
        new[]{("Controls",4,0),("Room rules",6,0),("Connection",7,0),("Display",10,0),("Partner inventory",11,2),("History",11,4),("Updates",15,0),("Experiments",20,0),("Partner masks",22,0)}
    };
    float Scale261=>Mathf.Min(Screen.width/590f,Screen.height/490f);
    int category261=-1,section261=-1;
    void Go261(int category,int section=-1){
        pane31=0;panel30=0;pane29=0;opened27=Now;bind=-1;press26=false;focus26=0;
        DropImage26();
        starterPage32=0;return32=0;nav32=category;group32=-1;category261=category;section261=section;
        if(section<0)return;
        Locate32(category*100+section);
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
        if(section261>=0&&tab19==14&&starterPage32!=0){StarterPage32(0);return;}
        if(tab19==23&&pane31!=0){pane31=0;focus26=0;return;}
        if(tab19==21&&section261>=0&&panel30!=0){Panel30(0);return;}
        if(tab19==19&&section261>=0&&pane29!=0){Page29(0);return;}
        if(return32==1){Go261(0,6);focus26=1;return;}
        if(return32==2){Go261(0,8);Pane31(2);focus26=1;return;}
        Up32();
    }
    bool Index261(float s){
        GUI.depth=-100;
        var tint=GUI.color;
        GUI.color=new Color(.009f,.018f,.04f,contrast22?1:.94f);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
        GUI.color=tint;Atmosphere32(s);Lights27(s);
        bool root=category261<0,leaf=section261>=0;
        var groups=root?null:groups32[nav32];
        var group=group32<0?null:groups[group32];
        string title=root?"Nailmates":leaf?sections261[category261][section261].title:group!=null?group.name:categories261[nav32];
        if(leaf&&tab19==14&&(Fresh||Hosting))title=Plain(Hosting?roomName:otherServer,24);
        if(string.IsNullOrWhiteSpace(title))title="Lobby";
        string parent=root?"":group==null?"Nailmates":leaf&&group.ids.Length>1?group.name:categories261[nav32];
        if(parent==title)parent=categories261[nav32];
        if(!root)Label(Row32(-6,460,24),parent,15*s,new Color(.70f,.79f,.9f));
        float slide=reduce22?0:6*Mathf.Exp(-16*(Now-opened27));
        Label(Row32((root?22:14)+slide,482,42),title,(root?36:29)*s,Color.white);
        Ornament261(Row32(root?80:63,0,0).center,s);
        string hint=group==null?"":group.hint;
        if(!leaf){
            int count=root?4:group==null?groups.Length:group.ids.Length;
            float pitch=Mathf.Min(root?58:54,292f/count);
            for(int i=0;i<count;i++){
                int id=group==null?0:group.ids[i];
                string name=root?categories261[i]:group==null?groups[i].name:sections261[id/100][id%100].title;
                var area=Row32(231+(i-count*.5f)*pitch,420,pitch-2);
                if((pad26?focus26==i:area.Contains(Event.current.mousePosition))||hint==""&&i==0)
                    hint=root?hints32[i]:group==null?groups[i].hint:group.hint;
                if(Choice24(area,name,s*(root?1.14f:1))){
                    if(root)Go261(i);
                    else if(group==null&&groups[i].ids.Length>1)GroupPage32(nav32,i,0);
                    else{
                        if(group==null)id=groups[i].ids[0];
                        Go261(id/100,id%100);
                    }
                    return true;
                }
            }
            if(!Split32)Label(Row32(366,500,28),hint,16*s,new Color(.76f,.84f,.94f));
        }
        if(Split32)Bench32(s,leaf?Context32(hint):hint);
        if(!leaf)Footer32(s);
        return !leaf;
    }
}
