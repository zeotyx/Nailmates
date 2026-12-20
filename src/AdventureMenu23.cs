using UnityEngine;
public sealed partial class SharedBoss {
    static readonly string[] pages23={"Appearance","Nail color","Party","Godhome","History"};
    static readonly int[] sizes23={100,115,130,85};
    void AdventureMenu23(System.Func<float,float,float,float,Rect> rect,float s){
        bool Row(int i,string text)=>ActionButton(rect(219,133+51*i,488,44),text,.84f*s);
        void Text(int i,string text)=>Label(rect(221,133+51*i,484,44),text,17*s,dyes[1]);
        if(ActionButton(rect(219,78,78,42),"<",s))page23=(page23+pages23.Length-1)%pages23.Length;
        if(ActionButton(rect(629,78,78,42),">",s))page23=(page23+1)%pages23.Length;
        Label(rect(300,78,326,42),pages23[page23],20*s,Color.white);
        switch(page23){
        case 0:
            if(Row(0,"Title    "+(title23==0?"None":titles23[title23]))){title23=(title23+1)%titles23.Length;next19=0;}
            if(Row(1,"Look    "+(preset23+1)+" / 3"))preset23=(preset23+1)%3;
            if(Row(2,PlayerPrefs.HasKey(Slot23)?"Replace saved look":"Save current look"))Store23();
            if(Row(3,"Apply saved look"))Apply23();
            Text(4,Named23(nick,title23)+"    "+labels[skin]);
            break;
        case 1:
            if(Row(0,"Custom nail    "+OnOff(custom23)))custom23=!custom23;
            if(Row(1,"Color cycle    "+OnOff(gradient23)))gradient23=!gradient23;
            for(int i=0;i<3;i++){
                int shift=16-i*8,y=241+i*44;
                Label(rect(220,y,95,32),new[]{"Red","Green","Blue"}[i],15*s,Color.white);
                int n=(rgb23>>shift)&255;
                int value=Mathf.RoundToInt(GUI.HorizontalSlider(rect(316,y+9,255,22),n,0,255));
                if(value!=n){rgb23=(rgb23&~(255<<shift))|(value<<shift);custom23=true;next19=0;}
                Label(rect(575,y,54,32),value.ToString(),16*s,Color.white);
            }
            Color old=GUI.color;GUI.color=Color23(rgb23);
            GUI.DrawTexture(rect(642,242,48,116),Texture2D.whiteTexture);GUI.color=old;
            break;
        case 2:
            if(Row(0,"Partner HUD size    "+sizes23[scale23]+"%"))scale23=(scale23+1)%sizes23.Length;
            if(Row(1,"Share my inventory    "+OnOff(inventory23))){
                inventory23=!inventory23;next19=0;
                if(!inventory23)All19("bag23|off");
            }
            Text(2,"Shares Geo, grubs, essence and keys until you leave.");
            Text(3,"Partner inventory");
            Text(4,Fresh&&Now<itemsUntil23?items23:"Private");
            break;
        case 3:
            if(Row(0,"Next time goal    "+(target23==0?"Off":limits23[target23]+" seconds")))target23=(target23+1)%limits23.Length;
            if(Row(1,"Victory screenshots    "+OnOff(capture23)))capture23=!capture23;
            Text(2,"Local timer starts after the ready check.");
            Text(3,"Last co-op clear");
            Text(4,lastResult23==""?"No clears yet":lastResult23);
            break;
        case 4:
            Text(0,"Current session");Text(1,StatsLine22());
            if(Row(2,"Previous sessions    "+(history23+1)+" / 5"))history23=(history23+1)%5;
            Text(3,PlayerPrefs.GetString("nm23.log"+history23,"Empty"));
            if(Row(4,"Clear local history")){
                for(int i=0;i<5;i++)PlayerPrefs.DeleteKey("nm23.log"+i);
                PlayerPrefs.Save();history23=0;
            }
            break;
        }
    }
}
