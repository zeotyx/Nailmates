using UnityEngine;
public sealed partial class SharedBoss {
    void Gesture28(int id){
        if(!Near28(4)||!Still()||InBossRoom()||want!=0||paired!=0){
            Tell("Stand together outside combat");return;
        }
        if(book)Toggle261();
        ChangePose(pose==id?-1:id);
    }
    void DrawGift28(Vector2 from,Vector2 to,int id,float start,float unit){
        if((id!=13&&id!=14)||unit<3||Now-start>=2)return;
        float t=Mathf.Clamp01((Now-start)/2);
        float reach=Mathf.SmoothStep(0,1,Mathf.Min(t,1-t)*5);
        var direction=Mathf.Sign(to.x-from.x);
        var hand=from+unit*new Vector2(direction*(.25f+.54f*reach),-.1f-.42f*reach);
        var elbow=from+unit*new Vector2(direction*.38f,.06f);
        var ink=new Color(.065f,.07f,.105f);
        Stroke(from,elbow,unit*.14f,ink);Stroke(elbow,hand,unit*.12f,ink);
        Stroke(hand,hand,unit*.19f,Color.white);
        float flight=Mathf.SmoothStep(0,1,(t-.23f)*1.6f);
        var tip=Vector2.Lerp(hand,to+Vector2.up*unit*.56f,flight);
        if(!reduce22)tip.y-=Mathf.Sin(flight*Mathf.PI)*unit*.55f;
        float size=unit*.24f*reach;
        if(size<1)return;
        if(id==13){
            var bud=tip+new Vector2(direction*.45f,-1.7f)*size;
            Stroke(tip,bud,.16f*size,dyes[1]);
            Stroke(tip+Vector2.up*size*.4f,tip+new Vector2(-1,-1)*size,.26f*size,dyes[1]);
            for(int i=0;i<5;i++){
                float angle=i*2*Mathf.PI/5+flight;
                Stroke(bud,bud+new Vector2(Mathf.Sin(angle),Mathf.Cos(angle))*size*.74f,size*.48f,Color.white);
            }
            Stroke(bud,bud,size*.45f,dyes[3]);
        }else{
            foreach(int side in new[]{-1,1}){
                var edge=tip+new Vector2(side*.74f,-.2f)*size;
                Stroke(tip+Vector2.up*size*.8f,edge,size*.32f,dyes[2]);
                Stroke(edge,tip+new Vector2(side*.48f,-.63f)*size,size*.32f,dyes[2]);
                Stroke(tip+new Vector2(side*.48f,-.63f)*size,tip-Vector2.up*size*.24f,size*.32f,dyes[2]);
            }
        }
    }
}
