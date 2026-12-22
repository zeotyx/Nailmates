using System;
using System.Collections.Generic;
using UnityEngine;
public sealed partial class SharedBoss {
    static readonly string[] palette30={"Original","Crystal","Dream","Ember","Void","Petal","Nail RGB"};
    static readonly Color[] colors30={Color.white,new Color(.45f,.86f,1),new Color(.97f,.81f,.5f),new Color(1,.24f,.16f),new Color(.39f,.35f,.71f),new Color(1,.62f,.8f)};
    int look30,peerLook30,peerColor30,peerSkin30,peerStyle30,peerBlade30,peerTint30,peerFlair30,intensity30=75,offsetX30,offsetY30,panel30;
    float askDue30,bagUntil30,cosmeticDue30,lookDue30,peerDue30,fxDue30,castDue30;
    string lastLook30="",roomFx30="";
    bool wasDash30,wasDead30,wasCast30;
    readonly List<Ink30> ink30=new List<Ink30>();
    readonly Dictionary<tk2dSprite,Color> painted30=new Dictionary<tk2dSprite,Color>();
    readonly List<tk2dSprite> scan30=new List<tk2dSprite>();
    struct Ink30{public int kind,theme;public float start;public Vector3 at,other;public Color color;public bool peer;}
    bool CombatBusy30=>Running29||bosses.Count!=0&&Same;
    static int Part30(int look,int i)=>(look>>(i*3))&7;
    static int ValidLook30(int look){
        if(look<0||look>4095)return 0;
        for(int i=0;i<4;i++)if(Part30(look,i)>6)return 0;
        return look;
    }
    void Load30(){
        look30=ValidLook30(PlayerPrefs.GetInt("nm30.look"));
        intensity30=Mathf.Clamp(PlayerPrefs.GetInt("nm30.intensity",75),0,100);
        offsetX30=Mathf.Clamp(PlayerPrefs.GetInt("nm30.x"),-100,100);
        offsetY30=Mathf.Clamp(PlayerPrefs.GetInt("nm30.y"),-100,100);
    }
    void Save30(){
        PlayerPrefs.SetInt("nm30.look",look30);PlayerPrefs.SetInt("nm30.intensity",intensity30);
        PlayerPrefs.SetInt("nm30.x",offsetX30);PlayerPrefs.SetInt("nm30.y",offsetY30);
    }
    void Reset30(){
        RestoreTargets30();RestoreSpells30();casters30.Clear();
        peerLook30=0;lastLook30=roomFx30="";ink30.Clear();
        requestDue30=peerDue30=bagUntil30=askDue30=fxDue30=lookDue30=0;
        inventory23=false;items23="";
    }
    GameObject PeerObject30(){
        if(Same)foreach(var p in pipe.ClientApi.ClientManager.Players)
            if(p.IsInLocalScene&&p.Username!=alias&&p.PlayerObject)return p.PlayerObject;
        return null;
    }
    void PeerLook30(string[] a){
        if(a.Length!=10)return;
        int[] limits={4095,0xffffff,labels.Length-1,31,3,3,3},v=new int[7];
        for(int i=0;i<7;i++)if(!int.TryParse(a[i+3],out v[i])||v[i]<0||v[i]>limits[i])return;
        if((v[3]&7)>=titles23.Length)return;
        peerLook30=ValidLook30(v[0]);peerColor30=v[1];peerSkin30=v[2];peerStyle30=v[3];
        peerBlade30=v[4];peerTint30=v[5];peerFlair30=v[6];peerDue30=Now+16;
    }
    void Match30(){
        if(!Fresh||Now>=peerDue30){Tell("Waiting for partner appearance");return;}
        look30=peerLook30;rgb23=peerColor30;gradient23=(peerStyle30&16)!=0;custom23=(peerStyle30&8)!=0;
        blade=peerBlade30;tint=peerTint30;flair=peerFlair30;title23=peerStyle30&7;
        linked=false;Choose(peerSkin30);Save19();Tell("Partner look applied");
    }
    Color Dye30(int theme,bool peer){
        if(theme<6)return colors30[theme];
        Color c=Color23(peer?peerColor30:rgb23);
        if(!reduce22&&(peer?(peerStyle30&16)!=0:gradient23))
            c=Color.Lerp(c,new Color(c.b,c.r,c.g),Mathf.PingPong((float)(DateTime.UtcNow.TimeOfDay.TotalSeconds%4)*.5f,1));
        return c;
    }
    void PeerFx30(string[] a){
        if(!Same||intensity30==0||a.Length!=6||a[3]!=Room22||Now<fxDue30||
           !int.TryParse(a[4],out int kind)||kind<0||kind>4||!int.TryParse(a[5],out int dir)||Math.Abs((long)dir)!=1)return;
        if(kind==0){peerSpell30=Now;spellEnd30=Now+1;castDue30=0;}
        fxDue30=Now+.04f;Emit30(kind,true,partnerPos,dir);
    }
    void Emit30(int kind,bool peer,Vector3 pos,int dir){
        int theme=Part30(peer?peerLook30:look30,Math.Min(3,kind));
        if(theme==0)return;
        if(!peer&&Same&&Compatible27&&!(slow231&&CombatBusy30&&kind==1)){
            // Best effort only. Never queue a cosmetic resend behind a combat update.
            try{pipe.Broadcast("social19",token+"|echo30|fx|"+Room22+"|"+kind+"|"+dir,false,false);}
            catch(InvalidOperationException){}
        }
        if(ink30.Count>=24)ink30.RemoveAt(0);
        ink30.Add(new Ink30{kind=kind,theme=theme,start=Now,at=pos,other=pos+Vector3.right*dir,color=Dye30(theme,peer),peer=peer});
    }
    void RestoreSpells30(){
        foreach(var pair in painted30)if(pair.Key){Color c=pair.Value;c.a=pair.Key.color.a;pair.Key.color=c;}
        painted30.Clear();
    }
    void SpellRoot30(GameObject actor,bool peer){
        int theme=Part30(peer?peerLook30:look30,0);
        if(!actor||theme==0||peer&&intensity30==0)return;
        var root=actor.transform.Find("Spells");
        if(!root)return;
        scan30.Clear();root.GetComponentsInChildren<tk2dSprite>(false,scan30);
        foreach(var sprite in scan30)Tint30(sprite,theme,peer);
    }
    void Spells30(HeroController hero){
        RestoreSpells30();
        SpellRoot30(hero.gameObject,false);
        if(Same)SpellRoot30(PeerObject30(),true);
        // Fireballs leave the actor hierarchy. Keep the original caster as they travel.
        foreach(var sp in UnityEngine.Object.FindObjectsOfType<tk2dSprite>()){
            if(!sp||!sp.name.StartsWith("Fireball",StringComparison.Ordinal))continue;
            var root=sp.transform.root;
            if(root.name!="Fireball(Clone)"&&root.name!="Fireball Top(Clone)"&&root.name!="Fireball Blast(Clone)")continue;
            if(!casters30.TryGetValue(sp,out bool peer)){
                peer=Same&&peerSpell30>localSpell30;
                if(Same&&Mathf.Abs(peerSpell30-localSpell30)<.4f&&Now-Mathf.Max(peerSpell30,localSpell30)<1){
                    Vector2 origin=sp.transform.position;
                    peer=Vector2.Distance(origin,partnerPos)<Vector2.Distance(origin,hero.transform.position);
                }
                casters30[sp]=peer;
            }
            int theme=Part30(peer?peerLook30:look30,0);
            if(theme!=0&&(!peer||intensity30!=0))Tint30(sp,theme,peer);
        }
    }
    readonly Dictionary<tk2dSprite,bool> casters30=new Dictionary<tk2dSprite,bool>();
    float peerSpell30,localSpell30;
    void Wing30(On.HeroController.orig_DoDoubleJump orig,HeroController hero){
        orig(hero);
        if(hero&&hero==HeroController.instance&&hero.cState.doubleJumping)
            Emit30(2,false,hero.transform.position,hero.cState.facingRight?1:-1);
    }
    void Tint30(tk2dSprite sp,int theme,bool peer){
        if(!sp||painted30.ContainsKey(sp))return;
        var c=sp.color;painted30.Add(sp,c);
        var dye=Color.Lerp(c,Dye30(theme,peer),peer?intensity30*.01f:1);dye.a=c.a;sp.color=dye;
    }
    void Tick30(){
        var h=HeroController.instance;
        if(!h){RestoreSpells30();ink30.Clear();return;}
        if(Room22!=roomFx30){
            ink30.Clear();roomFx30=Room22;casters30.Clear();RestoreSpells30();castDue30=0;
            wasDash30=wasCast30=false;
        }
        if(Fresh&&Compatible27&&Now>=lookDue30){
            string value=look30+"|"+rgb23+"|"+skin+"|"+Style23+"|"+blade+"|"+tint+"|"+flair;
            if(lastLook30!=value||Now>=sentLook30){
                Send30("look|"+value);lastLook30=value;sentLook30=Now+9;
            }
            lookDue30=Now+(CombatBusy30?1.5f:.35f);
        }
        var c=h.cState;var at=h.transform.position;int dir=c.facingRight?1:-1;
        // The spell controller can enter a cast before the hero casting flag is set.
        string state=h.spellControl?h.spellControl.ActiveStateName:null;
        bool casting=c.casting||state!=null&&(state.StartsWith("Fireball",StringComparison.Ordinal)||
            state.StartsWith("Quake",StringComparison.Ordinal)||state.StartsWith("Scream Antic",StringComparison.Ordinal)||
            state.StartsWith("Scream Burst",StringComparison.Ordinal));
        if(casting&&!wasCast30){localSpell30=Now;castDue30=0;Emit30(0,false,at,dir);}
        if(c.dashing&&!wasDash30)Emit30(1,false,at,dir);
        bool fallen=c.dead||down!=0;
        if(fallen!=wasDead30)Emit30(fallen?3:4,false,at,dir);
        wasCast30=casting;wasDash30=c.dashing;wasDead30=fallen;
        if(Now>=spellEnd30&&!casting&&(painted30.Count>0||casters30.Count>0)){RestoreSpells30();casters30.Clear();}
        if(Now>=castDue30&&(casting||Now<spellEnd30)){
            castDue30=Now+.08f;
            if(Part30(look30,0)!=0||Same&&Part30(peerLook30,0)!=0)Spells30(h);else RestoreSpells30();
        }
        if(casting)spellEnd30=Now+1;
        for(int i=ink30.Count-1;i>=0;i--){
            var e=ink30[i];
            if(Now-e.start>.85f){ink30.RemoveAt(i);continue;}
            if(e.kind==1&&Now-e.start<.22f){e.other=e.peer?(Vector3)partnerPos:at;ink30[i]=e;}
        }
    }
    float sentLook30,spellEnd30;
    static void Star30(Vector2 p,float size,Color c){
        for(int i=0;i<4;i++){
            Vector2 v=i%2==0?Vector2.up:Vector2.right;
            Stroke(p,p+v*(i<2?size:-size)*(i%2==0?1:.6f),Mathf.Max(1,size*.14f),c);
        }
    }
    void Wings30(Vector2 p,float size,Color c,int theme,float t){
        int feathers=theme==1?4:theme==4?3:6;
        for(int d=-1;d<=1;d+=2)for(int j=0;j<feathers;j++){
            float a=j/(float)feathers;
            Vector2 tip=p+new Vector2(d*(1-a*.47f),a*.98f-.72f-t*.32f)*size;
            Vector2 mid=Vector2.Lerp(p,tip,.56f)+Vector2.up*size*(theme==1?0:.19f);
            Stroke(p,mid,Mathf.Max(1,size*.054f),c);Stroke(mid,tip,Mathf.Max(1,size*.029f),c);
            Stroke(tip,Vector2.Lerp(p,tip,.37f)+Vector2.down*size*.05f,1,c);
        }
    }
    void Draw30(){
        if(Event.current.type!=EventType.Repaint||!Camera.main||MapOpen&&!Seeking30)return;
        DrawHall30();
        if(Seeking30||MapOpen)return;
        foreach(var e in ink30){
            float t=Mathf.Clamp01((Now-e.start)/(e.kind==1?.38f:.8f));
            if(t>=1)continue;
            Color c=e.color;c.a=(1-t)*(e.peer?intensity30*.01f:1);
            Vector2 at=ScreenAt(e.at),to=ScreenAt(e.other);
            float unit=Mathf.Clamp(Mathf.Abs(ScreenAt(e.at+Vector3.up).y-at.y),8,110);
            if(reduce22)t=.25f;
            if(e.kind==2){Wings30(at,unit*1.7f,c,e.theme,t);continue;}
            if(e.kind==1){
                for(int j=-2;j<=2;j++){
                    var dy=Vector2.up*unit*j*.1f;
                    Stroke(Vector2.Lerp(at,to,t)+dy*.3f,to+dy,Mathf.Max(1,unit*.08f),c);
                }
            }
            int count=reduce22?3:e.kind==1?7:14;
            for(int j=0;j<count;j++){
                float angle=j*2.4f,life=e.kind==4?1-t:t;
                var v=new Vector2(Mathf.Sin(angle),Mathf.Cos(angle));
                var p=e.kind==1?Vector2.Lerp(at,to,j/(float)count)+v*unit*t:at+v*unit*life*(1+j%4*.35f);
                if(e.theme==3||e.theme==5)p+=Vector2.up*unit*t*(e.theme==3?-1:1);
                if(e.theme==4||e.theme==5)Stroke(p,p+v*unit*.22f,unit*.1f,c);
                else Star30(p,unit*(.07f+.05f*(j%3)),c);
            }
        }
    }
}
