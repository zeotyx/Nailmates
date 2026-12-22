using UnityEngine;
public sealed partial class SharedBoss {
    // IDs preserve the original shortcut targets. Hundreds identify the source category.
    sealed class Group32 {
        public readonly string name,hint;
        public readonly int[] ids;
        public Group32(string title,string description,params int[] routes){name=title;hint=description;ids=routes;}
    }
    static readonly Group32[][] groups32={
        new[]{
            new Group32("Lobby","See who is ready to set out.",6),
            new Group32("Friends and invites","Remember a friend or copy an invitation.",4,1),
            new Group32("Chat and travel","Send a message, pin a room or travel.",0),
            new Group32("Together","Shared photos, gestures and gifts.",8,101),
            new Group32("Teamwork","Partner abilities, combat and friendly duels.",7,2,106,5)
        },
        new[]{
            new Group32("Campaign","Pair your saves and manage checkpoints.",100,102),
            new Group32("Journey","Objectives, discoveries and field notes.",103,104,105),
            new Group32("Boss records","Review your battles and past runs.",110,305),
            new Group32("Challenges","Godhome, boss bingo and shared dreams.",107,108,109),
            new Group32("Memories","Browse your local photo album.",204)
        },
        new[]{
            new Group32("Wardrobe","Choose your skin and display name.",200),
            new Group32("Nail and Soul","Preview colours, wings and trails.",202,205),
            new Group32("Titles and keepsakes","Choose a title or recall a saved look.",201,203),
            new Group32("Gestures","Dance, high five or rest together.",3)
        },
        new[]{
            new Group32("Controls","Rebind keys and controller buttons.",300),
            new Group32("Display and privacy","Text, motion, partner masks and sharing.",303,304,308),
            new Group32("Room rules","Choose the rules for this room.",301),
            new Group32("Connection","Check latency and repair a fight.",302),
            new Group32("Updates","Check for a compatible update.",306),
            new Group32("Experiments","Optional challenge modifiers.",307)
        }
    };
    static readonly string[] hints32={"Meet up, travel or take a photo.","Campaign, objectives and memories.","Skins, gestures and Soul effects.","Controls, room rules and privacy."};
    int group32=-1,nav32=-1,return32;
    Texture2D glow32;
    void Atmosphere32(float s){
        if(contrast22||Event.current.type!=EventType.Repaint)return;
        if(!glow32){
            glow32=new Texture2D(96,96,TextureFormat.RGBA32,false);
            glow32.wrapMode=TextureWrapMode.Clamp;
            for(int y=0;y<96;y++)for(int x=0;x<96;x++){
                float a=Mathf.Clamp01(1-((x-47.5f)*(x-47.5f)+(y-47.5f)*(y-47.5f))/2240f);
                glow32.SetPixel(x,y,new Color(.19f,.32f,.48f,a*a*.44f));
            }
            glow32.Apply(false,true);
        }
        float cx=Split32?Right32:Left32;
        GUI.DrawTexture(new Rect(cx-480*s,Screen.height*.43f-375*s,960*s,750*s),glow32);
    }
    string Context32(string fallback){
        switch(tab19){
            case 14:return Fresh?"Both players must ready up to leave.":"Choose a room when you are ready.";
            case 21:return panel30==1?"Select an effect to change its colour.":panel30==2?"Saved looks stay on this device.":panel30==3?"Adjust the nail colour on the left.":"Partner effects change only your view.";
            case 22:return "Move the masks to keep the view clear.";
            case 11:if(page23==2)return "Sharing ends when you disconnect.";break;
            case 23:return pane31==2?"The ten latest campaign memories.":"Both cameras must opt in for a shared shot.";
            case 4:return "Select a binding, then press a key or button.";
            case 6:return Connected&&!Hosting?"Only the host can change room rules.":"Rules apply to both players.";
            case 8:return "Your solo save stays in its own slot.";
            case 1:return "Choose a skin to show your partner.";
            case 13:if(page26==4)return "Photos stay on this device.";break;
        }
        return fallback;
    }
    bool Split32=>category261>=0&&Screen.width>=Screen.height*1.52f&&Screen.width>=840;
    float Unit32=>Split32?Mathf.Min(Screen.width/994f,Screen.height/490f):Scale261;
    float Left32=>Screen.width*.5f-(Split32?226*Unit32:0);
    float Right32=>Screen.width*.5f+253*Unit32;
    Rect Row32(float y,float w,float h)=>new Rect(Left32-w*Unit32/2,(Screen.height-460*Unit32)/2+y*Unit32,w*Unit32,h*Unit32);
    void Locate32(int id){
        for(int c=0;c<groups32.Length;c++)
            for(int g=0;g<groups32[c].Length;g++)
                if(System.Array.IndexOf(groups32[c][g].ids,id)>=0){nav32=c;group32=g;return;}
    }
    void GroupPage32(int c,int g,int focus){
        Go261(c);group32=g;focus26=focus;
    }
    void Up32(){
        if(section261>=0){
            var group=groups32[nav32][group32];
            int i=System.Array.IndexOf(group.ids,category261*100+section261);
            if(group.ids.Length>1)GroupPage32(nav32,group32,i);
            else GroupPage32(nav32,-1,group32);
        }else if(group32>=0)GroupPage32(nav32,-1,group32);
        else if(category261>=0)GroupPage32(-1,-1,nav32);
        else Toggle261();
    }
    void Bench32(float s,string hint){
        float cx=Right32;
        Rect R(float x,float y,float w,float h)=>new Rect(cx+(x-w/2)*s,(Screen.height-460*s)/2+y*s,w*s,h*s);
        if(section261>=0&&tab19==22&&Fresh){
            float factor=sizes23[scale23]*.01f;
            var masks=R(offsetX30*.82f,35+offsetY30*.28f,205*factor,38*factor);
            GUI.DrawTexture(masks,BarImage("button"));Masks(masks);
        }
        bool lobby=section261>=0&&tab19==14;
        bool album=section261>=0&&tab19==13&&page26==4;
        bool effects=section261>=0&&(tab19==21||tab19==11&&page23==1);
        bool both=Fresh&&Compatible27;
        if(album&&memory26){
            GUI.DrawTexture(R(0,90,444,250),memory26,ScaleMode.ScaleToFit);
            Label(R(0,350,400,30),"Memory   "+(album26+1)+" / "+photos26.Length,19*s,Color.white);return;
        }
        GUI.DrawTexture(R(0,105,472,184),BarImage("waystation"));
        if(!reduce22&&!contrast22&&Event.current.type==EventType.Repaint){
            var light=R(-139,171,0,0).center;
            for(int i=1;i<=5;i++)Stroke(light,light,(3+i*3)*s,new Color(1,.79f,.42f,.035f*(1+Mathf.Sin(Now*2))));
        }
        for(int side=-1;side<=1;side+=2){
            bool mine=side<0;
            int id=mine?skin:remoteStyle;
            if(id<0||id>=sheets.Length)id=0;
            float x=both?side*48:0;
            if(!mine&&!both)continue;
            if(id>0&&!sheets[id])LoadSheet(id);
            if(effects&&mine&&Event.current.type==EventType.Repaint){
                var p=R(x,183,0,0).center;
                float pulse=reduce22?.5f:.5f+.5f*Mathf.Sin(Now*2);
                int wing=Part30(look30,2);
                if(wing!=0)Wings30(p,50*s,Dye30(wing,false),wing,pulse);
                for(int i=0;i<4;i++){
                    int k=Part30(look30,i);
                    if(k>0)Star30(p+new Vector2(-60-i*12,12*i-16)*s,(4+pulse*3)*s,Dye30(k,false));
                }
                if(custom23){
                    var tip=p+new Vector2(-70,24)*s;
                    Stroke(p,tip,4*s,Color23(rgb23));Star30(tip,6*s,Color23(rgb23));
                }
            }
            PreviewSkin(R(x,129,93,93),id,true);
            float nx=both?side*90:0;
            Label(R(nx,282,172,33),mine?Me27:Them27,21*s,Color.white);
            bool ready=mine?myReady:peerReady;
            string state=lobby&&both?(ready?"Ready":"Not ready"):labels[id];
            Label(R(nx,314,174,27),state,16*s,ready&&lobby?dyes[3]:new Color(.75f,.83f,.93f));
        }
        Ornament261(R(0,366,0,0).center,.63f*s);
        Label(R(0,382,435,36),hint,17*s,new Color(.83f,.89f,.97f));
    }
    void Footer32(float s){
        if(Now<noticeUntil)Label(Row32(395,510,25),notice,15*s,dyes[3]);
        if(Choice24(Row32(421,270,36),category261<0?"Close   "+KeyText(keys19[13]):"Back",s*.86f))Back261();
    }
}
