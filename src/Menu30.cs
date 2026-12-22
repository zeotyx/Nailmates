using System;
using UnityEngine;
public sealed partial class SharedBoss {
    void Panel30(int page){panel30=page;focus26=0;press26=false;opened27=Now;}
    float requestDue30;
    void Menu30(Func<float,float,float,float,Rect> r,float s){
        float open=reduce22?1:Mathf.Clamp01((Now-opened27)*5);
        float y=105+(1-open)*(1-open)*12;
        bool Row(int i,string title)=>Choice24(r(230,y+i*40,464,38),title,.88f*s);
        void Note(int i,string title)=>Label(r(222,y+i*40,480,38),title,16*s,dyes[1]);
        if(tab19==22){
            if(Row(0,"Partner masks    "+sizes23[scale23]+"%"))scale23=(scale23+1)%sizes23.Length;
            if(Row(1,"Horizontal offset    "+offsetX30+"%"))offsetX30=offsetX30==0?(hudPlace22==1?10:-10):Math.Abs(offsetX30)>=100?0:offsetX30+Math.Sign(offsetX30)*10;
            if(Row(2,"Vertical offset    "+offsetY30+"%"))offsetY30=offsetY30==0?(hudPlace22==2?-10:10):Math.Abs(offsetY30)>=100?0:offsetY30+Math.Sign(offsetY30)*10;
            if(Row(3,"Reset position"))offsetX30=offsetY30=0;
            if(!Fresh){Note(5,"Connect to request a partner inventory");return;}
            if(Row(4,inventory23?"Stop sharing my inventory":Now<bagUntil30?"Allow inventory request":"Share my inventory this session")){
                inventory23=!inventory23;bagUntil30=0;next19=0;
                if(!inventory23)All19("bag23|off");
            }
            if(Now<itemsUntil23)Note(5,items23);
            else if(Now<requestDue30)Note(5,"Request sent");
            else if(Row(5,"Ask to see partner inventory")){Send30("bag|request");requestDue30=Now+15;}
            Note(6,"Geo, grubs, essence and keys only");return;
        }
        var p=r(462,y+58,0,0).center;
        if(Event.current.type==EventType.Repaint){
            float pulse=reduce22?.5f:.5f+.5f*Mathf.Sin(Now*2);
            int wing=Part30(look30,2);
            if(wing!=0)Wings30(p,60*s,Dye30(wing,false),wing,pulse);
            for(int i=0;i<4;i++){
                int k=Part30(look30,i);if(k==0)continue;
                for(int d=-1;d<=1;d+=2){
                    Vector2 q=p+new Vector2(d*(95+i*15),i*12-18+pulse*5)*s;
                    Star30(q,(4+pulse*3)*s,Dye30(k,false));
                }
            }
        }
        PreviewSkin(r(404,y-3,116,110),skin);
        Ornament261(r(462,y+106,0,0).center,s*(.63f+.24f*open));
        y+=117;
        if(panel30==0){
            if(Row(0,"Choose effects"))Panel30(1);
            if(Row(1,"Saved looks    "+(preset23+1)+" / 3"))Panel30(2);
            if(Row(2,"Partner effects    "+intensity30+"%"))intensity30=(intensity30+25)%125;
            if(Row(3,"Nail RGB and gradient"))Panel30(3);
            return;
        }
        if(panel30==1){
            string[] names={"Spells","Dash trail","Wings","Death and return"};
            for(int i=0;i<4;i++){
                int k=Part30(look30,i);
                if(Row(i,names[i]+"     "+palette30[k])){
                    look30=(look30&~(7<<(i*3)))|(((k+1)%7)<<(i*3));lookDue30=0;
                }
            }
        }else if(panel30==2){
            if(Row(0,"Look    "+(preset23+1)+" / 3"))preset23=(preset23+1)%3;
            if(Row(1,PlayerPrefs.HasKey(Slot23)?"Replace saved look":"Save current look"))Store23();
            if(Row(2,"Wear saved look"))Apply23();
            if(Row(3,"Match partner"))Match30();
        }else{
            for(int i=0;i<3;i++){
                int shift=16-i*8,n=(rgb23>>shift)&255;
                if(Row(i,new[]{"Red","Green","Blue"}[i]+"    "+n)){
                    int next=(n+17)%256;
                    rgb23=(rgb23&~(255<<shift))|(next<<shift);custom23=true;
                }
                var c=GUI.color;GUI.color=Color23(rgb23);
                GUI.DrawTexture(r(310,y+i*40+36,304*n/255f,2),Texture2D.whiteTexture);GUI.color=c;
            }
            if(Row(3,"Gradient    "+OnOff(gradient23))){custom23=true;gradient23=!gradient23;}
        }
    }
}
