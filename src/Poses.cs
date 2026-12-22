using UnityEngine;
using System;
public sealed partial class SharedBoss {
    int pose=-1,peerPose=-1,change,peerChange=-1,lifeAt;
    float began,peerBegan;
    Vector2 sitAt;
    string localFrame="",otherFrame="";
    readonly DisplayPose ownPose=new DisplayPose(),otherPose=new DisplayPose();
    sealed class DisplayPose {
        tk2dSprite target;
        int original,shown=-1;
        Mesh adjusted;
        Vector3[] baseline;
        void Restore(){
            if(adjusted&&target&&target.spriteId==shown&&baseline!=null&&adjusted.vertexCount==baseline.Length)adjusted.vertices=baseline;
            adjusted=null;baseline=null;
        }
        public void Clear(){
            Restore();
            if(target&&target.spriteId==shown)target.SetSprite(original);
            target=null;shown=-1;
        }
        public string Paint(GameObject go,tk2dSpriteAnimator anim,int id,float elapsed){
            if(!go||!anim||id<0){Clear();return "";}
            var sprite=go.GetComponent<tk2dSprite>()??go.GetComponentInChildren<tk2dSprite>();
            if(!sprite){Clear();return "no sprite";}
            if(target!=sprite){Clear();target=sprite;original=sprite.spriteId;}
            if(sprite.spriteId!=shown){Restore();original=sprite.spriteId;}
            if(id!=4&&id!=0&&id<10)Restore();
            string clip;float f;
            if(id>=15){
                clip=id==16?"Sitting Asleep":id==17?"Sit Idle":id==18||id==19||id==20||id==22?"Airborne":id==21?"LookUp":"LookDown";
                f=id==16||id==17?-1:Mathf.Clamp01(elapsed*3);
            }else if(id==13){clip="LookDown";f=Mathf.Clamp01(Mathf.Min(elapsed,2-elapsed)*3);}
            else if(id==14){clip="LookUp";f=Mathf.Clamp01(Mathf.Min(elapsed,2-elapsed)*4);}
            else if(id==10){clip="Sit Idle";f=-1;}
            else if(id==11){clip="Sitting Asleep";f=-1;}
            else if(id==12){clip="Airborne";f=.5f-.5f*Mathf.Cos(elapsed*8);}
            else if(id==9){clip="LookUp";f=.5f-.5f*Mathf.Cos(elapsed*3);}
            else if(id==7){clip="LookUp";f=.45f-.42f*Mathf.Cos(elapsed*3);}
            else if(id==8){clip="LookDown";f=.72f-.27f*Mathf.Cos(elapsed*5);}
            else if(id==5){clip="LookDown";f=Mathf.Clamp01(elapsed*3);}
            else if(id==6){clip="Sitting Asleep";f=-1;}
            else if(id==4){clip="Sit Idle";f=-1;}
            else if(id==0){
                float phase=elapsed%.82f;
                if(elapsed>=1.64f){clip="LookUp";f=Mathf.Clamp01((2-elapsed)*5);}
                else if(phase<.12f){clip="LookDown";f=phase/.12f;}
                else if(phase<.62f){clip="Airborne";f=(phase-.12f)/.5f;}
                else {clip="Land";f=(phase-.62f)/.2f;}
            }
            else if(id==1){clip="LookDown";f=Mathf.Clamp01(Mathf.Min(elapsed,2-elapsed)*3);}
            else {clip="LookUp";f=.5f-.5f*Mathf.Cos(elapsed*14);}
            var c=anim.GetClipByName(clip);
            if(c==null||c.frames.Length==0){Clear();return "missing "+clip;}
            int n=c.frames.Length;
            int k=f<0?(int)(elapsed*Mathf.Max(1,c.fps))%n:Mathf.Clamp(Mathf.RoundToInt(f*(n-1)),0,n-1);
            var frame=c.frames[k];shown=frame.spriteId;
            if(sprite.spriteId!=shown){adjusted=null;baseline=null;}
            if(sprite.spriteId!=shown)sprite.SetSprite(frame.spriteCollection,shown);
            if(id==4||id==0||id>=10){
                var mf=sprite.GetComponent<MeshFilter>();
                if(mf&&mf.sharedMesh){
                    var mesh=mf.sharedMesh;
                    if(adjusted!=mesh){adjusted=mesh;baseline=mesh.vertices;}
                    var v=mesh.vertices;
                    if(v.Length==baseline.Length){
                        float shift=(.26f+.025f*Mathf.Sin(elapsed*3f))*Mathf.Clamp01(elapsed*5);
                        if(id==0){
                            float u=Mathf.Clamp01((elapsed%.82f-.12f)/.5f);
                            shift=elapsed>=1.64f?0:-4*u*(1-u)*(elapsed<.82f?1.05f:1.55f);
                        }
                        if(id>=13){shift=.09f*Mathf.Sin(elapsed*Mathf.PI);}
                        else if(id>=10){
                            shift=id==10?.08f*Mathf.Sin(elapsed*7):id==11?.22f+.03f*Mathf.Cos(elapsed*3):-.65f*Mathf.Abs(Mathf.Sin(elapsed*5));
                        }
                        float tilt=id==12?.21f*Mathf.Sin(elapsed*5):id==11?.16f*Mathf.Sin(elapsed*2):0;
                        if(id>=15){
                            float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed*3));
                            float beat=Mathf.Sin(elapsed*5+(id==20?Mathf.PI:0));
                            tilt=t*(id==15?.16f:id==16?.22f:id==19||id==20?.24f*beat:.05f*beat);
                            shift=t*(id==22?-.85f*Mathf.Abs(beat):id==19||id==20?-.4f*Mathf.Max(0,beat):id==18?-.3f:.04f*beat);
                        }
                        for(int j=0;j<v.Length;j++){
                            v[j].x=baseline[j].x-tilt*baseline[j].y;
                            v[j].y=baseline[j].y-shift+tilt*baseline[j].x;
                        }
                        mesh.vertices=v;
                    }
                }
            }
            return clip+" "+k+"/"+n;
        }
    }
    void ChangePose(int id){
        pose=id;began=Now;sent=0;change++;
        if(id>=0){sitAt=HeroController.instance.transform.position;lifeAt=PlayerData.instance.health+PlayerData.instance.healthBlue;}
        SocialSend("pose|"+id+"|"+change);
    }
    void ReadPose(string id,string seq){
        if(!int.TryParse(id,out int v)||v< -1||(v>4&&v!=13&&v!=14)||v==3||!int.TryParse(seq,out int version)||version<=peerChange)return;
        peerChange=version;peerPose=v;peerBegan=Now;
    }
    bool Still(){
        var h=HeroController.instance;
        return h && h.cState.onGround && h.acceptingInput && !h.cState.dead && !h.cState.hazardDeath && !h.cState.attacking && !h.cState.dashing && down==0 && !PlayerData.instance.atBench;
    }
    void PoseTick(){
        if(pose<0)return;
        var h=HeroController.instance;
        if(!Connected||!h||down!=0||PlayerData.instance.health+PlayerData.instance.healthBlue<lifeAt||
           (!MenuActive()&&(!Still()||Vector2.Distance(h.transform.position,sitAt)>.06f||Mathf.Abs(h.GetComponent<Rigidbody2D>().velocity.x)>.1f))||
           (pose!=4&&Now-began>2))ChangePose(-1);
    }
    bool Comfort25=>Same&&remoteDown!=0&&down==0&&paired==0&&Still()&&Vector2.Distance(HeroController.instance.transform.position,partnerPos)<3;
    bool ComfortPeer25=>Same&&down!=0&&remoteDown==0&&rescue>0;
    internal void PaintPoses(){
        var h=HeroController.instance;
        if(!Connected||!h){ownPose.Clear();otherPose.Clear();return;}
        var anim=h.GetComponent<tk2dSpriteAnimator>();
        localFrame=ownPose.Paint(h.gameObject,anim,NewPair31?Pose31(false):paired==9?11:paired==8?8:paired==6?12:paired==7?9:Comfort25?8:paired==2?7:Rider22?10:Sleep22?11:Carried?6:paired==5?4:Hugging?5:pose,NewPair31?Now-pairStart:paired>=4&&paired!=7?Rhythm26:Comfort25?Rhythm26:paired!=0?Now-pairStart:Now-began);
        GameObject remote=null;
        if(Same&&(BenchTogether27||paired>=6||ComfortPeer25||paired==2||Hugging||Carrying||Mount22||paired==5||peerPose>=0&&remoteDown==0&&(peerPose==4||Now-peerBegan<2.1f)))
            foreach(var p in pipe.ClientApi.ClientManager.Players)if(p.IsInLocalScene&&p.Username!=alias){remote=p.PlayerObject;break;}
        otherFrame=otherPose.Paint(remote,anim,NewPair31?Pose31(true):BenchTogether27?4:paired==9?11:paired==8?8:paired==6?12:paired==7?9:ComfortPeer25?8:paired==2?7:Mount22?10:Sleep22?11:Carrying?6:paired==5?4:Hugging?5:peerPose,NewPair31?Now-pairStart:BenchTogether27?Rhythm26:paired>=4&&paired!=7?Rhythm26:ComfortPeer25?Rhythm26:paired!=0?Now-pairStart:Now-peerBegan);
    }
}
