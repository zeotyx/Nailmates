using System.Net;
using System.Net.Sockets;
using System;
using System.Collections.Generic;
using HkmpPouch;
using UnityEngine;
using HutongGames.PlayMaker;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Scenes = UnityEngine.SceneManagement.SceneManager;

public sealed partial class SharedBoss : Modding.Mod, Modding.IMenuMod {
    PipeClient pipe;
    readonly string token = Guid.NewGuid().ToString("N");
    readonly HashSet<string> seen = new HashSet<string>();
    readonly Queue<string> recent = new Queue<string>();
    long sequence;
    bool applying;
    public override string GetVersion() => "0.31.0";
    static SharedBoss instance;
    Hook gate, enter;
    readonly Dictionary<Fsm,float> leases=new Dictionary<Fsm,float>();
    readonly Dictionary<Fsm,string> owners=new Dictionary<Fsm,string>();
    delegate bool Transition(Fsm f,FsmTransition t,bool b);
    static bool Gate(Transition orig,Fsm f,FsmTransition t,bool b) {
        if(instance.leases.TryGetValue(f,out var until) && Time.realtimeSinceStartup<until) return false;
        return orig(f,t,b);
    }
    static void Enter(Action<Fsm,FsmState> orig,Fsm f,FsmState state) {
        if(state!=null && instance.owners.TryGetValue(f,out var key) && instance.Connected && instance.Hosting)
            instance.server.BroadcastInScene("enter7",key+"|"+(++instance.sequence)+"|"+state.Name,Scenes.GetActiveScene().name,new byte[0],true);
        orig(f,state);
    }
    static bool Script(string s) {
        var n=s.ToLowerInvariant();
        return n.Contains("death")||n.Contains("dead")||n.Contains("die")||n.Contains("intro")||n.Contains("init")||n.Contains("end battle")||n.Contains("defeat");
    }
    void Step(string msg,bool entered) {
        if(Hosting || msg==null || msg.Length>512 || scene!=Scenes.GetActiveScene().handle) return;
        var p=msg.Split('|');
        if(p.Length!=3 || !long.TryParse(p[1],out var seq) || !bosses.TryGetValue(p[0].Split('#')[0],out var h) || !h || h.hp<=0) return;
        Follow(h,p[0],seq,p[2],entered);
    }
    void Follow(HealthManager h,string key,long seq,string state,bool entered=false) {
        var f=Control(h);
        if(key.Contains("#")) {
            f=null;
            foreach(var other in h.GetComponents<PlayMakerFSM>())
                if(other.isActiveAndEnabled && Auxiliary(h,other) && key.EndsWith("#"+other.FsmName,StringComparison.Ordinal)) f=other;
        }
        if(!f || state=="" || f.Fsm.GetState(state)==null)return;
        bool statue=workshopFight && Room22=="GG_Radiance" && !key.Contains("#") && h.name.EndsWith("Radiance");
        bool ending=statue && (state=="Statue Death 1"||state=="Statue Death 2"||state=="Death Ready");
        if(ending && (h.hp>1100||!Same))return;
        if(!ending && (Script(state) || (Script(f.ActiveStateName??"") && !(key.Contains("#") && f.ActiveStateName=="Init") &&
            !(statue && (f.ActiveStateName=="Death Ready"||f.ActiveStateName.StartsWith("Statue Death "))))))return;
        if(statue && (state=="Godseeker Dialogue"||state=="Return to workshop")){
            leases.Remove(f.Fsm);
            if(state=="Return to workshop" || f.ActiveStateName=="Godseeker Dialogue")return;
        }
        if(last.TryGetValue(key,out var before) && before>=seq) return;
        last[key]=seq;
        if(statue && state=="Godseeker Dialogue")leases.Remove(f.Fsm);
        else leases[f.Fsm]=Time.realtimeSinceStartup+0.45f;
        if(f.ActiveStateName!=state || (entered && key.EndsWith("#Attack Commands") && state.StartsWith("Comb "))) f.SetState(state);
    }
    readonly Dictionary<string,GameObject> replicas=new Dictionary<string,GameObject>();
    readonly Dictionary<string,float> expires=new Dictionary<string,float>();
    readonly Dictionary<string,DamageHero> templates=new Dictionary<string,DamageHero>();
    void Drop(string key) {
        if(replicas.TryGetValue(key,out var go) && go) {
            var damage=go.GetComponent<DamageHero>();if(damage)poses.Remove(damage);
            go.SetActive(false); UnityEngine.Object.Destroy(go);
        }
        replicas.Remove(key); expires.Remove(key);
    }
    void Cleanup(bool all) {
        foreach(var k in new List<string>(replicas.Keys))
            if(all || Time.time>=expires[k]) Drop(k);
        if(all) templates.Clear();
    }
    void Replica(string key,string name,Vector2 point,float angle) {
        if(!replicas.TryGetValue(key,out var go) || !go) {
            if(replicas.Count>=96 || !templates.TryGetValue(name,out var src) || !src) return;
            var mesh=src.GetComponentInChildren<MeshFilter>(true);
            var render=mesh?mesh.GetComponent<MeshRenderer>():null;
            var col=src.GetComponent<Collider2D>();
            if(!mesh || !mesh.sharedMesh || !render || !render.sharedMaterial || !col || !col.isTrigger) return;
            go=new GameObject("SharedBoss replica");
            go.SetActive(false);
            go.layer=src.gameObject.layer;
            go.transform.localScale=src.transform.lossyScale;
            go.AddComponent<MeshFilter>().sharedMesh=mesh.sharedMesh;
            var view=go.AddComponent<MeshRenderer>();
            view.sharedMaterials=render.sharedMaterials;
            view.sortingLayerID=render.sortingLayerID; view.sortingOrder=render.sortingOrder;
            if(col is CircleCollider2D circle) go.AddComponent<CircleCollider2D>().radius=circle.radius;
            else if(col is BoxCollider2D box) go.AddComponent<BoxCollider2D>().size=box.size;
            else if(col is PolygonCollider2D poly) {
                var pc=go.AddComponent<PolygonCollider2D>();pc.pathCount=poly.pathCount;
                for(int i=0;i<poly.pathCount;i++)pc.SetPath(i,poly.GetPath(i));
            } else if(col is CapsuleCollider2D capsule){
                var cc=go.AddComponent<CapsuleCollider2D>();cc.size=capsule.size;cc.direction=capsule.direction;
            } else { UnityEngine.Object.Destroy(go); return; }
            var copy=go.GetComponent<Collider2D>(); copy.offset=col.offset; copy.isTrigger=true;
            go.AddComponent<Rigidbody2D>().isKinematic=true;
            var damage=go.AddComponent<DamageHero>();
            damage.damageDealt=src.damageDealt; damage.hazardType=src.hazardType;
            damage.shadowDashHazard=src.shadowDashHazard;
            go.transform.position=new Vector3(point.x,point.y,src.transform.position.z);
            replicas[key]=go;
        }
        expires[key]=Time.time+0.22f;
        go.transform.position=new Vector3(point.x,point.y,go.transform.position.z);
        go.transform.rotation=Quaternion.Euler(0,0,angle);
        go.SetActive(true);
    }
    static bool PhaseVar(string n) {
        return n.Equals("Phase",StringComparison.OrdinalIgnoreCase) || n.Equals("Current Phase",StringComparison.OrdinalIgnoreCase) || n=="Phase Number";
    }
    void Phases(HealthManager h,string key,string room) {
        foreach(var f in h.GetComponents<PlayMakerFSM>()) {
            if(!f.isActiveAndEnabled) continue;
            foreach(var v in f.FsmVariables.IntVariables) {
                if(!PhaseVar(v.Name) || v.Value<0 || v.Value>20) continue;
                string path=key+"|"+f.FsmName+"|"+v.Name;
                var state=f.ActiveStateName??"";
                string value=v.Value+"|"+(Phase(state)?state:"");
                if(states.TryGetValue(path,out var old) && old==value && Time.time<refresh) continue;
                states[path]=value;
                server.BroadcastInScene("phase4",path+"|"+value+"|"+(++sequence),room,new byte[0],true);
            }
        }
    }
    float refresh;
    void ApplyPhase(string msg) {
        if(Hosting || msg==null || msg.Length>512 || scene!=Scenes.GetActiveScene().handle || Time.timeScale==0) return;
        var a=msg.Split('|');
        if(a.Length!=6 || !bosses.TryGetValue(a[0],out var h) || !h || h.hp<=0 || !PhaseVar(a[2]) ||
           !int.TryParse(a[3],out int phase) || phase<0 || phase>20 || !long.TryParse(a[5],out long seq)) return;
        string k=a[0]+"|"+a[1]+"|"+a[2];
        if(last.TryGetValue(k,out var prior) && prior>=seq) return;
        foreach(var f in h.GetComponents<PlayMakerFSM>()) {
            if(!f.isActiveAndEnabled || f.FsmName!=a[1]) continue;
            foreach(var v in f.FsmVariables.IntVariables) {
                if(v.Name!=a[2]) continue;
                last[k]=seq;
                if(v.Value!=phase)Repair22();
                if(v.Value==phase || (v.Value+1!=phase && !(Now<catchUntil && catchRoom==Scenes.GetActiveScene().name))) return;
                v.Value=phase;
                if(Phase(a[4]) && f.ActiveStateName!=a[4] && f.Fsm.GetState(a[4])!=null) f.SetState(a[4]);
                return;
            }
        }
    }
    readonly HashSet<int> known = new HashSet<int>();
    readonly List<Rigidbody2D> shots = new List<Rigidbody2D>();
    readonly Dictionary<string,Rigidbody2D> links = new Dictionary<string,Rigidbody2D>();
    float shotScan;
    static bool Phase(string s) {
        return s!=null && (s.StartsWith("Phase ",StringComparison.OrdinalIgnoreCase) ||
            s=="Rage" || s=="Enrage" || s=="Stagger" || s=="Stun" || s=="Roar");
    }
    bool Recognize(HealthManager h) {
        if(known.Contains(h.GetInstanceID())) return true;
        var registry=BossSceneController.Instance;
        if(Boss(h.name) || (registry && registry.BossHealthLookup!=null && registry.BossHealthLookup.ContainsKey(h))
            || (h.hp>=100 && Control(h)!=null)) {
            known.Add(h.GetInstanceID()); return true;
        }
        return false;
    }
    readonly Dictionary<string,DamageHero> hazards=new Dictionary<string,DamageHero>();
    readonly Dictionary<DamageHero,float> touched=new Dictionary<DamageHero,float>();
    readonly HashSet<DamageHero> muted=new HashSet<DamageHero>();
    readonly List<DamageHero> available=new List<DamageHero>();
    float stream;
    HashSet<int> live=new HashSet<int>(), previous=new HashSet<int>();
    struct Pose { public Vector2 pos,velocity; public float angle,time,lead; }
    readonly Dictionary<DamageHero,Pose> poses=new Dictionary<DamageHero,Pose>();
    bool sync=true, projectiles=true;
    object group;
    MethodInfo visible;
    float retry;
    bool showBars;
    HealthManager barTarget;
    int barScene=-1;
    float barUntil,trail;
    bool large;
    readonly Dictionary<HealthManager,int> peaks=new Dictionary<HealthManager,int>();
    readonly Dictionary<string,Texture2D> art=new Dictionary<string,Texture2D>();
    Texture2D BarImage(string key){
        if(art.TryGetValue(key,out var tex))return tex;
        using(var src=Art27(key+".png"))
        using(var buf=new System.IO.MemoryStream()){
            src.CopyTo(buf);
            tex=new Texture2D(2,2,TextureFormat.RGBA32,key=="glyphs");
            if(key=="glyphs")tex.filterMode=FilterMode.Trilinear;
            ImageConversion.LoadImage(tex,buf.ToArray(),true);
            tex.wrapMode=TextureWrapMode.Clamp;
            art[key]=tex;return tex;
        }
    }
    void ShowHit(HealthManager h,int before){
        if(!grimm || !showBars || !h || before<=0 || h.hp>=before)return;
        int room=Scenes.GetActiveScene().handle;
        if(room!=barScene){barScene=room;peaks.Clear();barTarget=null;}
        if(!peaks.TryGetValue(h,out int peak) || before>peak)peaks[h]=peak=before;
        var registry=BossSceneController.Instance;
        bool boss=Boss(h.name) || (registry && registry.BossHealthLookup!=null && registry.BossHealthLookup.ContainsKey(h))
            || (peak>=100 && Control(h)!=null);
        if(!boss && large && barTarget && barTarget.hp>0 && Time.time<barUntil)return;
        if(h!=barTarget)trail=(float)before/peak;
        barTarget=h;large=boss;barUntil=Time.time+(large?15:4);
    }
    void FillBar(Rect area,Texture2D tex,float ratio){
        ratio=Mathf.Clamp01(ratio);
        if(ratio<=0)return;
        area.width*=ratio;
        GUI.DrawTextureWithTexCoords(area,tex,new Rect(0,0,ratio,1));
    }
    void DrawBars(){
        if(!showBars || !grimm || !barTarget || !barTarget.isActiveAndEnabled || barTarget.hp<=0 ||
           Time.time>=barUntil || Time.timeScale==0 || Scenes.GetActiveScene().handle!=barScene ||
           Event.current.type!=EventType.Repaint || !peaks.TryGetValue(barTarget,out int max))return;
        float hp=Mathf.Clamp01((float)barTarget.hp/max);
        if(large||Now<scoreAt){if(Now>=scoreAt)Silver(Screen.width*.61f,Screen.height*.89f,hp);return;}
        float w=large?Mathf.Min(Screen.width*0.68f,Screen.height*0.93f):Mathf.Clamp(Screen.width*0.18f,140,320);
        float height=w*(large?27f/923:19f/175);
        var box=new Rect((Screen.width-w)/2,Screen.height*0.94f-height,w,height);
        string prefix=large?"boss":"";
        GUI.DrawTexture(box,BarImage(prefix+"bg"));
        var inner=box;
        if(!large){
            inner=new Rect(box.x+w*29/175,box.y+height*4/19,w*117/175,height*10/19);
            trail=Mathf.MoveTowards(trail,hp,Time.deltaTime*0.55f);
            FillBar(inner,BarImage("mg"),Mathf.Max(trail,hp));
        }
        FillBar(inner,BarImage(prefix+"fg"),hp);
        GUI.DrawTexture(box,BarImage(prefix+"ol"));
    }
    public bool ToggleButtonInsideMenu=>false;
    public List<Modding.IMenuMod.MenuEntry> GetMenuData(Modding.IMenuMod.MenuEntry? toggle){
        var items=new List<Modding.IMenuMod.MenuEntry>();
        if(toggle.HasValue)items.Add(toggle.Value);
        items.Add(new Modding.IMenuMod.MenuEntry("Skin",labels,"Visible to other Nailmates players",Choose,()=>skin));
        return items;
    }
    void Choose(int id){
        skin=Mathf.Clamp(id,0,labels.Length-1);
        PlayerPrefs.SetInt("SharedBoss.SelectedSkin",skin);
        styleNumber++;sent=0;
        if(Connected)SocialSend("skin|"+styleNumber+"|"+skin);
    }
    object panel;
    static object Field(object obj,string name)=>obj?.GetType().GetField(name,(BindingFlags)52)?.GetValue(obj);
    int HostPort(){
        object net=server.ServerApi.NetServer;
        var sock=Field(Field(net,"_netServer")??net,"_udpSocket") as Socket;
        return (sock?.LocalEndPoint as IPEndPoint)?.Port??0;
    }
    RoomLink link;
    string codeInput="",roomMessage="";
    bool attempted,wasConnected;
    float deadline;
    bool entering,owned,connecting;
    float copiedUntil;
    string alias;
    object settingsGroup;
    static object CallManager(object manager,string method,params object[] args){
        var m=manager.GetType().GetMethod(method);
        if(m!=null)return m.Invoke(manager,args);
        foreach(var f in manager.GetType().GetFields((BindingFlags)52)){
            var obj=f.GetValue(manager);
            if(obj==null)continue;
            m=obj.GetType().GetMethod(method);
            if(m!=null)return m.Invoke(obj,args);
        }
        throw new MissingMethodException(method);
    }
    void Leave(string msg=""){
        Reset27();myReady=peerReady=false;ping=-1;access="";settings=false;pose=peerPose=peerChange=-1;Clear19();ResetPair();ResetWorld();kickAt=0;joining=false;catchUntil=0;retryCode=null;recovering=false;heard=-100;stable=0;Release();destination="";travelStarted=false;
        bool disconnect=connecting||Connected;
        connecting=false;entering=false;attempted=wasConnected=false;
        var old=link;link=null;old?.Dispose();
        if(disconnect)try{pipe.ClientApi.ClientManager.Disconnect();}catch(Exception e){Log(e.Message);}
        if(owned && Hosting)try{CallManager(server.ServerApi.ServerManager,"Stop");}catch(Exception e){Log(e.Message);}
        owned=false;roomMessage=msg;
    }
    internal void Shutdown(){Leave();}
    void StartRoom(bool hosting,string input){

        if(link!=null||Connected||Hosting)return;
        if(retryCode==null && !recovering){retries=0;myReady=peerReady=false;ping=-1;}
        roomMessage="";
        string code=hosting?(input==""?RoomLink.Generate():input):ParseInvite231(input);
        if(!RoomLink.Valid(code)){if(roomMessage=="")roomMessage="Enter a 12-character code";return;}
        if(!recovering){Backup19();damage22=rooms22=0;together22=0;}
        try{
            int port=0;
            if(hosting){
                using(var temp=new UdpClient(0))port=((IPEndPoint)temp.Client.LocalEndPoint).Port;
                CallManager(server.ServerApi.ServerManager,"Start",port);
                owned=true;MapSettings();
                if(!Hosting)throw new Exception("HKMP did not start");
            }
            roomMessage="";entering=false;copiedUntil=0;link=new RoomLink(port,code,roomName,listed,allowFight,access);
        }catch(Exception e){Log("Room setup: "+e.GetBaseException().Message);Leave("Unable to start room");}
    }
    internal void UpdateRoom(){
        Unshift22();ResetCamera27();
        if(link==null && retryCode!=null && Now>=lastRetry && retryHost && Hosting && Connected){
            link=new RoomLink(HostPort(),retryCode,roomName,listed,allowFight,access);retryCode=null;attempted=wasConnected=true;stable=0;roomMessage="";
        }
        if(link==null && retryCode!=null && Now>=lastRetry && !Connected && !Hosting){
            var key=retryCode;retryCode=null;StartRoom(retryHost,key);
        }
        if(link==null)return;
        // A dropped guest may leave the relay socket open without forwarding packets.
        if(link.host&&link.paired&&wasConnected&&heard>=0&&Now-heard>10&&Hosting&&Connected){
            Retry();return;
        }
        if(!link.host&&wasConnected&&((heard>=0&&Now-heard>9)||(heard<0&&stable>0&&Now-stable>15))){Retry();return;}
        if(link.closed || (link.host && !Hosting)){
            if(link.error!=null)Log("Room connection: "+link.error);
            if(wasConnected||recovering)Retry();else Leave(link.ready?"Room closed":"Check code or connection");return;
        }
        if(!link.ready){if(recovering&&Now-lastRetry>25)Retry();return;}
        if(!attempted){
            attempted=true;deadline=Time.realtimeSinceStartup+25;
            try{
                connecting=true;
                CallManager(pipe.ClientApi.ClientManager,"Connect","127.0.0.1",link.host?HostPort():link.port,alias);
            }catch(Exception e){Log("Join: "+e.GetBaseException().Message);if(recovering)Retry();else Leave("Connection failed");return;}
        }
        if(Connected){wasConnected=true;connecting=false;
            if(stable==0)stable=Now;
            if(Now-stable>10 && Fresh){retries=0;recovering=false;}
        }
        else if(wasConnected || Time.realtimeSinceStartup>=deadline)Retry();
    }
    static void SetGroup(object g,bool value){
        if(g!=null && (bool)Field(g,"_activeSelf")!=value)g.GetType().GetMethod("SetActive",(BindingFlags)52).Invoke(g,new object[]{value});
    }
    internal bool MenuActive(){
        if(group==null && Time.realtimeSinceStartup>=retry){
            retry=Time.realtimeSinceStartup+2;
            var ui=pipe.ClientApi?.UiManager;
            if(ui==null)return false;
            panel=ui.GetType().GetProperty("ConnectInterface",(BindingFlags)52)?.GetValue(ui,null);
            group=Field(panel,"_connectGroup");
            settingsGroup=Field(panel,"_settingsGroup");
            visible=group?.GetType().GetMethod("IsHierarchyActive",(BindingFlags)52);

        }
        if(visible==null||group==null)return false;
        var parent=Field(group,"_parent");
        if(parent==null)return false;
        SetGroup(group,false);SetGroup(settingsGroup,false);
        return (bool)visible.Invoke(parent,null) || (GameManager.instance && GameManager.instance.IsGamePaused() && UIManager.instance && UIManager.instance.menuState==GlobalEnums.MainMenuState.PAUSE_MENU) || (UIManager.instance && UIManager.instance.uiState==GlobalEnums.UIState.PAUSED && UIManager.instance.menuState==GlobalEnums.MainMenuState.PAUSE_MENU);
    }
    static readonly float[] widths={0.275f,0.3581f,0.4332f,0.525f,0.525f,0.8581f,0.8029f,0.2152f,0.3581f,0.3581f,0.525f,0.5889f,0.275f,0.3581f,0.275f,0.3029f,0.525f,0.525f,0.525f,0.525f,0.525f,0.525f,0.525f,0.525f,0.525f,0.525f,0.3029f,0.3029f,0.5889f,0.5889f,0.5889f,0.4689f,0.946f,0.7471f,0.6921f,0.6921f,0.7471f,0.6358f,0.5811f,0.7471f,0.7471f,0.3581f,0.4142f,0.7471f,0.6358f,0.9142f,0.7471f,0.7471f,0.5811f,0.7471f,0.6921f,0.5811f,0.6358f,0.7471f,0.7471f,0.9689f,0.7471f,0.7471f,0.6358f,0.3581f,0.3029f,0.3581f,0.4943f,0.525f,0.3581f,0.4689f,0.525f,0.4689f,0.525f,0.4689f,0.3581f,0.525f,0.525f,0.3029f,0.3029f,0.525f,0.3029f,0.8029f,0.525f,0.525f,0.525f,0.525f,0.3581f,0.4142f,0.3029f,0.525f,0.525f,0.7471f,0.525f,0.525f,0.4689f,0.5049f,0.2253f,0.5049f,0.566f};
    static float Advance(char c)=>c>=32&&c<=126?widths[c-32]:.55f;
    void Label(Rect area,string caption,float size,Color color){
        if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(caption))return;
        size*=(book?1.06f:1f)+.15f*text22;if(contrast22)color=Color.white;
        caption=caption.Replace("…","...");
        var atlas=BarImage("glyphs");
        float width=0;foreach(char c in caption)width+=Advance(c);
        size=Mathf.Min(Mathf.Max(13f,size*1.09f),Mathf.Min(area.height*.94f,area.width/width));
        float x=area.center.x-width*size/2;
        Color old=GUI.color;color.a*=old.a;GUI.color=color;
        foreach(char c in caption){
            int i=c-32;float step=Advance(c)*size;
            if(i>0 && i<95)GUI.DrawTextureWithTexCoords(new Rect(Mathf.Round(x+step/2-size*40/56),Mathf.Round(area.center.y-size*48/56),size*80/56,size*96/56),atlas,new Rect((i%16)/16f,1-(1+i/16)/6f,1f/16,1f/6));
            x+=step;
        }
        GUI.color=old;
    }
    bool ActionButton(Rect area,string caption,float scale){
        if(book)return Choice24(area,caption,scale);
        bool over=area.Contains(Event.current.mousePosition);
        Color old=GUI.color;
        GUI.color=over?Color.white:new Color(.83f,.92f,1f,.68f);
        GUI.DrawTexture(area,BarImage("button"));
        GUI.color=old;
        Label(new Rect(area.x+area.width*.145f,area.y,area.width*.71f,area.height),caption,(area.width<150*scale?17:22)*scale,over?Color.white:new Color(.97f,.99f,1f));
        return PadButton26(area)||GUI.Button(area,GUIContent.none,GUIStyle.none);
    }
    bool configuring,browsing,listed,allowFight=true;
    int page;
    string roomName="Hallownest";
    internal void Draw(){
        BeginPad26();
        if(Title24())return;
        if(Seeking30){
            Draw30();Hud29();return;
        }
        if(!book&&!MenuActive())Draw30();
        if(photo&&!book&&!MenuActive()){PairDraw();Frame27();PhotoDraw31();return;}
        Draw31();
        if(!book&&!hide22&&Fresh&&!MenuActive()){if(Running29)Hud29();else Hud27();}
        if(book){Menu22();return;}Hud22();Draw26();if(!hide22)PairDraw();ExtraDraw();if(!hide22)DrawBars();CoopHUD();Shield();
        if(!MenuActive())return;
        float scale=Mathf.Min(Screen.width*.31f/320f,Screen.height*.76f/400f,1.65f);
        float x=Screen.width*.054f, y=(Screen.height-400*scale)/2;
        Rect R(float a,float b,float w,float h)=>new Rect(x+a*scale,y+b*scale,w*scale,h*scale);
        GUI.depth=-50;
        GUI.DrawTexture(R(0,0,320,400),BarImage("panel"));
        var pale=new Color(.72f,.84f,.93f);
        string info=roomMessage;
        if(settings){
            if(!Connected){
                Label(R(35,111,250,22),"Player name",14*scale,pale);
                alias=Edit(R(38,134,244,36),alias,false,scale);
                Label(R(35,172,250,22),"Room password",14*scale,pale);
                access=Edit(R(38,196,244,36),access,true,scale);
                if(ActionButton(R(38,236,244,36),"Done",scale)){
                    if(alias=="")alias="Knight"+token.Substring(0,5);
                    PlayerPrefs.SetString("SharedBoss.Alias",alias);settings=false;
                }
            }else{
                if(worldPage){

                    if(ActionButton(R(38,158,244,34),confirmProgress?"Confirm save merge":progress?"Sharing on":"Share progress",scale)){
                        if(progress){progress=false;confirmProgress=false;}
                        else if(confirmProgress){progress=true;confirmProgress=false;}
                        else confirmProgress=true;
                    }
                    Label(R(25,193,270,30),confirmProgress?"Permanent save changes":progress&&peerProgress?"Sharing active":"Both must opt in",15*scale,pale);
                }else if(Hosting){
                    if(ActionButton(R(38,120,244,34),"Friendly fire  "+(pvp?"On":"Off"),scale)){pvp=!pvp;MapSettings();}
                    if(ActionButton(R(38,157,244,34),"Travel  "+Fare+" Geo",scale))Fare=(Fare+25)%125;
                    if(ActionButton(R(38,194,244,34),kickConfirm?"Confirm kick":"Kick guest",scale)){
                        if(kickConfirm){Kick();settings=false;}kickConfirm=!kickConfirm;
                    }
                }
                if(ActionButton(R(36,232,118,36),"Back",scale)){confirmProgress=kickConfirm=false;settings=false;}
                if(Hosting&&ActionButton(R(166,232,118,36),worldPage?"Server":"World",scale)){worldPage=!worldPage;confirmProgress=kickConfirm=false;}
            }
            info="";
        }else if(retryCode!=null){if(ActionButton(R(38,160,244,46),"Cancel retry",scale))Leave();}
        else if(link!=null||Connected||Hosting){
            if(link!=null && link.host && link.ready){
                if(ActionButton(R(38,134,244,46),link.code,scale)){GUIUtility.systemCopyBuffer=link.code;copiedUntil=Time.realtimeSinceStartup+2;}
                info=Time.realtimeSinceStartup<copiedUntil?"Code copied":roomName+(link.paired?"  /  Full":listed?"  /  Listed":"  /  Private");
            }else Label(R(35,134,250,46),Connected?"Connected":"Connecting…",17*scale,pale);
            if(ActionButton(R(38,189,244,46),owned?"End Game":"Leave Game",scale))Leave();
        }else if(configuring){
            var field=R(35,119,250,36);
            GUI.DrawTexture(field,BarImage("button"));
            roomName=System.Text.RegularExpressions.Regex.Replace(GUI.TextField(field,roomName,18,GUIStyle.none),"[^a-zA-Z0-9 _-]","");
            Label(field,roomName.Length==0?"Server name":roomName,17*scale,Color.white);
            if(ActionButton(R(38,155,244,34),listed?"Listed":"Private",scale))listed=!listed;
            if(ActionButton(R(38,189,244,34),allowFight?"Join fights   On":"Join fights   Off",scale))allowFight=!allowFight;
            if(ActionButton(R(36,224,119,38),"Back",scale))configuring=false;
            if(ActionButton(R(165,224,119,38),"Host",scale)){
                roomName=roomName.Trim();if(roomName=="")roomName="Hallownest";configuring=false;StartRoom(true,"");
            }
            info="";
        }else if(browsing){
            string raw=RoomLink.list;
            var rows=(raw??"").Split('\n');
            if(favorite!="")Array.Sort(rows,(a,b)=>b.Contains("|"+favorite+"|").CompareTo(a.Contains("|"+favorite+"|")));
            bool any=raw!=null && raw!="-" && raw!="!";
            if(!any)Label(R(30,145,260,40),raw==null?"Searching...":raw=="!"?"Relay unavailable":"No open servers",18*scale,pale);
            else for(int i=0;i<3 && page*3+i<rows.Length;i++){
                var a=rows[page*3+i].Split('|');
                if(a.Length==3 && RoomLink.Valid(a[0]) && ActionButton(R(30,117+i*35,260,35),a[1]+(a[2]=="1"?"  +":""),scale)){browsing=false;StartRoom(false,a[0]);}
            }
            if(ActionButton(R(26,225,91,36),"Back",scale))browsing=false;
            if(ActionButton(R(117,225,91,36),"Refresh",scale)){page=0;RoomLink.Browse();}
            if(ActionButton(R(208,225,88,36),"Next",scale))page=(page+1)*3<rows.Length?page+1:0;
            info="";
        }else if(entering){
            var area=R(42,134,236,44);
            GUI.DrawTexture(area,BarImage("button"));
            GUI.SetNextControlName("SharedBossCode");
            codeInput=GUI.TextField(area,codeInput,100,GUIStyle.none);
            Label(area,codeInput.Length==0?"Code or invite link":codeInput.StartsWith(InviteRoot,StringComparison.OrdinalIgnoreCase)?"Invite link":codeInput,17*scale,Color.white);
            if(ActionButton(R(38,189,118,46),"Back",scale)){entering=false;roomMessage="";}
            if(ActionButton(R(164,189,118,46),"Join",scale))StartRoom(false,codeInput);
            if(ActionButton(R(38,232,244,34),"Browse servers",scale)){entering=false;browsing=true;page=0;RoomLink.Browse();}
            info=roomMessage;
        }else{
            if(ActionButton(R(38,134,244,46),"Host Game",scale)){configuring=true;roomMessage="";}
            if(ActionButton(R(38,189,244,46),"Join Game",scale)){entering=true;roomMessage="";codeInput="";}
        }
        if(!settings && !configuring && !entering && !browsing && retryCode==null){
            if(!Connected && link==null){
                bool resume=Campaign22&&resumeCode22!="";
                if(ActionButton(R(38,242,resume?118:244,32),resume?"Settings":"Name / Password",scale))settings=true;
                if(resume&&ActionButton(R(164,242,118,32),resumeHost22?"Rehost":"Rejoin",scale))ResumeRoom22();
            }
            if(Connected){
                if(ActionButton(R(38,242,118,32),myReady?"Ready":"Ready?",scale))ToggleReady();
                if(ActionButton(R(164,242,118,32),Hosting?"Server":"World",scale)){settings=true;worldPage=!Hosting;}
            }
        }
        if(ActionButton(R(38,358,244,32),configuring||Hosting?"Room rules   F12":"Companion   F12",scale)){book=true;if(configuring||Hosting)Go261(3,1);else Go261(0,0);}
        Label(R(14,104,292,30),info,13*scale,pale);
        PreviewSkin(R(125,261,70,53));
        var selector=R(30,313,260,45);
        bool previous=Event.current.mousePosition.x<selector.x+52*scale;
        if(ActionButton(selector,labels[skin],scale))Choose((skin+(previous?labels.Length-1:1))%labels.Length);
    }
    internal void Correct(){
        PresentVolley();

        if(!sync || !projectiles || Time.timeScale==0 || Time.realtimeSinceStartup>stream)return;
        foreach(var pair in poses){
            var d=pair.Key;var p=pair.Value;
            float age=Time.time-p.time;
            if(!d || !d.isActiveAndEnabled || age>0.11f)continue;
            // Include one-way transport time, bounded to avoid overshooting a turn.
            float transit=Mathf.Clamp(ping*.0005f,0,.09f)*Time.timeScale;
            var target=p.pos+Vector2.ClampMagnitude(p.velocity*Mathf.Clamp(age+(p.lead>0?p.lead:transit),0,.14f),3.5f);
            var t=d.transform;
            t.position=new Vector3(target.x,target.y,t.position.z);
            t.rotation=Quaternion.Euler(0,0,p.angle);
        }
    }
    void ResetHazards() {
        ClearVolley();
        poses.Clear();radiantSamples.Clear();nailIds.Clear();nailSerial=0;nailRefresh=0;
        live.Clear();previous.Clear();
        foreach(var d in muted) if(d) d.enabled=true;
        muted.Clear(); hazards.Clear(); available.Clear(); touched.Clear();stream=0;
    }
    void Hazard(string packet) {
        if(Hosting || packet==null || packet.Length>300 || bosses.Count==0 || scene!=Scenes.GetActiveScene().handle) return;
        var fields=packet.Split('|');
        if((fields.Length!=9 && fields.Length!=10 && fields.Length!=3) || fields[0]!=Scenes.GetActiveScene().name || !int.TryParse(fields[1],out var id) ||
           !long.TryParse(fields[2],out var seq)) return;
        string k="haz"+id;
        if(last.TryGetValue(k,out var old) && old>=seq) return;
        if(fields.Length==3){
            last[k]=seq; radiantSamples.Remove(id);Drop(k);
            if(hazards.TryGetValue(k,out var expired)&&expired){poses.Remove(expired);}
            if(hazards.TryGetValue(k,out var gone) && gone && muted.Add(gone)) gone.enabled=false;
            hazards.Remove(k);return;
        }
        if(!Number(fields[8],out var angle)||!Number(fields[3],out var x)||!Number(fields[4],out var y)||!Number(fields[6],out var vx)||!Number(fields[7],out var vy)||Math.Abs(vx)>100||Math.Abs(vy)>100)return;
        last[k]=seq;
        var goal=new Vector2(x,y);
        bool timed=fields.Length==10 && Room22=="GG_Radiance";
        Pose sample=default;
        if(timed){
            if(!long.TryParse(fields[9],out var stamp)||stamp<=0)return;
            sample=RadiantSample(id,goal,new Vector2(vx,vy),angle,stamp);
        }
        if(!hazards.TryGetValue(k,out var d) || !d || !d.gameObject.activeInHierarchy || d.name!=fields[5]) {
            if(d){poses.Remove(d);}
            hazards.Remove(k); d=null; float dist=60;
            foreach(var a in available) {
                if(!a || a.name!=fields[5] || hazards.ContainsValue(a))continue;
                float gap=Vector2.Distance(a.transform.position,goal);
                if(gap<dist){dist=gap;d=a;}
            }
            if(!d){
                Replica(k,fields[5],goal,angle);
                if(!replicas.TryGetValue(k,out var replacement)||!replacement)Repair22();
                else if(timed)poses[replacement.GetComponent<DamageHero>()]=sample;
                return;
            }
            hazards[k]=d;
        }
        Drop(k);
        touched[d]=Time.time;
        if(timed)poses[d]=sample;
        else if(d.name=="No Eyes Head(Clone)" || d.name=="Radiant Nail(Clone)")
        {
            Vector2 speed=new Vector2(vx,vy);
            if(d.name=="No Eyes Head(Clone)"&&poses.TryGetValue(d,out var prior)){
                float dt=Time.time-prior.time;
                if(dt>.015f&&dt<.1f){
                    Vector2 measured=(goal-prior.pos)/dt;
                    if(measured.sqrMagnitude<625f&&speed.sqrMagnitude<1f)
                        speed=Vector2.Lerp(prior.velocity,measured,.55f);
                }
            }
            poses[d]=new Pose{pos=goal,velocity=speed,angle=angle,time=Time.time};
        }
        muted.Remove(d);if(!d.enabled)d.enabled=true;
        var t=d.transform;
        var body=d.GetComponentInParent<Rigidbody2D>();
        if(body && (!body.GetComponent<HealthManager>() || body.gameObject==d.gameObject)){body.position+=goal-(Vector2)t.position;body.velocity=new Vector2(vx,vy);}
        else t.position=new Vector3(x,y,t.position.z);
    }
    static bool Tracked(DamageHero d) {
        switch(d.name) {
            case "Hero Hurter": case "Needle": return !d.GetComponentInParent<HealthManager>();
            case "Shot Mawlek NoDrip(Clone)": case "Shot Slug Spear(Clone)":
            case "Shot Markoth Nail(Clone)": case "No Eyes Head(Clone)":
            case "Vomit Glob(Clone)": case "Grimm UP Ball(Clone)":
            case "Shot Mantis Lord(Clone)": case "Oblobble Shot(Clone)":
            case "Radiant Nail(Clone)": case "Falling Barrel(Clone)": case "IK Projectile DS(Clone)":
                return !d.GetComponentInParent<HealthManager>() || d.GetComponent<HealthManager>();
            default: return false;
        }
    }
    void Projectiles(string room,bool host) {
        bool sharedVolley=room=="GG_Radiance" && Same && version22==GetVersion();
        if(!sharedVolley && (masked.Count!=0||volleys.Count!=0))ResetHazards();
        if(Time.time>=shotScan) {
            shotScan=Time.time+(room=="GG_Radiance"?0.018f:0.03f);
            shots.Clear(); available.Clear(); live.Clear();
            string stamp=host&&sharedVolley?"|"+DateTime.UtcNow.Ticks:"";
            foreach(var d in UnityEngine.Object.FindObjectsOfType<DamageHero>()) {
                if((d.gameObject.scene.name==room || (d.name.EndsWith("(Clone)") && d.gameObject.scene.name=="DontDestroyOnLoad")) && Tracked(d) && (d.isActiveAndEnabled || muted.Contains(d))) {
                    available.Add(d);templates[d.name]=d;
                    if(sharedVolley && d.name==NailName)MaskNail(d);
                    if(host){
                        if(sharedVolley && d.name==NailName)continue;
                        int id=d.GetInstanceID();live.Add(id);
                        var rb=d.GetComponentInParent<Rigidbody2D>();
                        var vel=rb?rb.velocity:Vector2.zero;
                        server.BroadcastInScene("haz7",string.Format(inv,"{0}|{1}|{2}|{3:R}|{4:R}|{5}|{6:R}|{7:R}|{8:R}",room,id,++sequence,d.transform.position.x,d.transform.position.y,d.name,vel.x,vel.y,d.transform.eulerAngles.z)+stamp,room,new byte[0],!previous.Contains(id)||Now<force22);
                    }
                    continue;
                }
                if(!d.isActiveAndEnabled || d.gameObject.scene.name!=room || d.GetComponentInParent<HealthManager>()) continue;
                var b=d.GetComponentInParent<Rigidbody2D>();
                if(!b || !b.simulated || b.name=="SharedBoss replica" || shots.Contains(b)) continue;
                var n=b.name.ToLowerInvariant();
                if(d.name=="Hero Hurter" || n.Contains("barrel") || n.Contains("no eyes head") || n.Contains("grimm up ball") || n.Contains("shot") || n.Contains("orb") || n.Contains("projectile") || n.Contains("fireball") ||
                   n.Contains("spear") || n.Contains("needle") || n.Contains("spit") || n.Contains("bullet") ||
                   n.Contains("blob") || n.Contains("balloon") || n.Contains("sword") || n.Contains("glob")) shots.Add(b);
            }
            if(host){
                if(stamp!="")SendNails(long.Parse(stamp.Substring(1),inv));
                foreach(int id in previous) if(!live.Contains(id))
                    server.BroadcastInScene("haz7",room+"|"+id+"|"+(++sequence),room,new byte[0],true);
                var swap=previous; previous=live;live=swap;
            }
            foreach(var b in shots) templates[b.name]=b.GetComponent<DamageHero>();
            foreach(var key in new List<string>(links.Keys)) if(!shots.Contains(links[key])) links.Remove(key);
        }
        if(!host) {
            if(Time.realtimeSinceStartup>stream){ResetHazards();return;}
            foreach(var k in new List<string>(hazards.Keys)) {
                var d=hazards[k];
                if(!d || !available.Contains(d) || !touched.TryGetValue(d,out var updated) || Time.time-updated>0.22f){
                    if(d){poses.Remove(d);}
                    hazards.Remove(k);
                }
            }
            foreach(var d in available) {
                if(!d)continue;
                if(!touched.ContainsKey(d)) touched[d]=Time.time;
                if(Time.time-touched[d]>0.22f && muted.Add(d))d.enabled=false;
            }
            return;
        }
        int count=0;shots22.Clear();
        foreach(var b in shots) {
            if(!b || !b.gameObject.activeInHierarchy || count++>=32) continue;
            shots22.Add(b.GetInstanceID());
            var v=b.velocity; var x=b.position;
            server.BroadcastInScene("shot3",string.Format(inv,"{0}|{1}|{2}|{3}|{4:R}|{5:R}|{6:R}|{7:R}|{8:R}",
                room,b.name,b.GetInstanceID(),++sequence,x.x,x.y,v.x,v.y,b.rotation),room,new byte[0],first22.Add(b.GetInstanceID())||Now<force22);
        }
        Expire22(room);
    }
    void Shot(string msg) {
        if(Hosting || Time.timeScale==0 || msg==null || msg.Length>400 || bosses.Count==0) return;
        var p=msg.Split('|');
        if(p.Length==4){End22(p);return;}
        if(p.Length!=9 || p[0]!=Scenes.GetActiveScene().name || scene!=Scenes.GetActiveScene().handle ||
           !int.TryParse(p[2],out var id) || !long.TryParse(p[3],out var seq) ||
           !Number(p[4],out var x) || !Number(p[5],out var y) || !Number(p[6],out var vx) ||
           !Number(p[7],out var vy) || !Number(p[8],out var angle) || Math.Abs(vx)>100 || Math.Abs(vy)>100) return;
        var key="shot/"+id;
        if(last.TryGetValue(key,out var prior) && prior>=seq) return;
        var goal=new Vector2(x,y);
        if(!links.TryGetValue(key,out var b) || !b || b.name!=p[1] || Vector2.Distance(b.position,goal)>8) {
            links.Remove(key); b=null; float best=4;
            foreach(var candidate in shots) {
                if(!candidate || candidate.name!=p[1] || links.ContainsValue(candidate)) continue;
                var distance=Vector2.Distance(candidate.position,goal);
                if(distance<best) { best=distance; b=candidate; }
            }
            if(!b) { last[key]=seq; Replica(key,p[1],goal,angle); return; }
            links[key]=b;
        }
        Drop(key);
        var damage=b.GetComponent<DamageHero>();if(damage&&muted.Remove(damage))damage.enabled=true;
        if(!b.gameObject.activeInHierarchy) return;
        last[key]=seq; b.position=goal;
        b.velocity=new Vector2(vx,vy); b.rotation=angle;
    }
    PipeServer server;
    bool Hosting { get { try { return server.ServerApi?.NetServer?.IsStarted == true; } catch(NullReferenceException) { return false; } } }
    bool Connected { get { try { return pipe.ClientApi?.NetClient?.IsConnected == true; } catch(NullReferenceException) { return false; } } }
    readonly Dictionary<string,HealthManager> bosses = new Dictionary<string,HealthManager>();
    readonly Dictionary<string,long> last = new Dictionary<string,long>();
    readonly Dictionary<string,string> states = new Dictionary<string,string>();
    static readonly System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture;
    int scene = -1;
    float scan, send;
    static bool Boss(string name) {
        switch(name.Replace("(Clone)","").Trim()) {
            case "Hornet Boss": case "False Knight New": case "False Knight Dream":
            case "Mawlek Body": case "Mage Lord": case "Mage Lord Phase2":
            case "Dung Defender": case "White Defender": case "Lost Kin":
            case "Infected Knight": case "Broken Vessel": case "Hollow Knight Boss":
            case "HK Prime": case "Grimm Boss": case "Nightmare Grimm Boss":
            case "Hive Knight": case "Nosk": case "Mantis Traitor Lord":
            case "Grey Prince": case "Sly Boss": return true;
            default: return false;
        }
    }
    static bool Attack(string s) {
        if (string.IsNullOrEmpty(s)) return false;
        foreach(var word in new[]{"Attack","Slash","Dash","Throw","Lunge","Slam","Stomp","Jump","A Dash","G Dash","Sphere","Fireball","Spit","Charge","Dive","Antic","Cast","Evade","Air Dash","Range","Run"})
            if (s == word || s.StartsWith(word+" ",StringComparison.Ordinal)) return true;
        return false;
    }
    static bool Auxiliary(HealthManager h,PlayMakerFSM f) {
        return (h.name=="Jar Collector" && f.FsmName=="Phase Control") || (h.name.EndsWith("Radiance") && (f.FsmName=="Phase Control" || f.FsmName=="Teleport" || f.FsmName=="Attack Choices" || f.FsmName=="Attack Commands")) || (h.name.StartsWith("Mega Fat Bee") && f.FsmName=="fat fly bounce") || h.name.StartsWith("Ghost Warrior ") && (f.FsmName=="Attacking" || f.FsmName=="Escalation" || f.FsmName=="Rage Check" || f.FsmName=="Shot Spawn" || f.FsmName=="Sword Summon");
    }
    static PlayMakerFSM Control(HealthManager h) {
        PlayMakerFSM fallback=null;
        foreach(var f in h.GetComponents<PlayMakerFSM>()) {
            if(f.isActiveAndEnabled && (f.FsmName=="Control" || f.FsmName=="Hornet Control" || f.FsmName=="FalseyControl" || f.FsmName=="Mage Lord" || f.FsmName=="Mage Lord 2" || (h.name.StartsWith("Ghost Warrior ") && f.FsmName=="Movement") || f.FsmName=="IK Control" || f.FsmName=="Beam Miner" || f.FsmName=="Dung Defender" || f.FsmName=="Fluke Mother" || f.FsmName=="Mawlek Control" || f.FsmName=="Mantis Lord" || f.FsmName=="nailmaster" || f.FsmName=="Mimic Spider" || f.FsmName=="Hornet Nosk" || f.FsmName=="Fatty Fly Attack" || f.FsmName=="nailmaster_sheo" || f.FsmName=="Mantis" || f.FsmName=="Mega Jellyfish" || f.FsmName=="Big Buzzer" || f.FsmName=="Black Knight" || f.FsmName=="Mage Knight")) return f;
            if(fallback==null && f.isActiveAndEnabled && f.FsmName!="Stun Control" && f.FsmName!="Phase Control" && (f.FsmName.EndsWith(" Control") || f.FsmName=="Attacks" || f.FsmName=="Boss Control")) fallback=f;
        }
        return fallback;
    }
    int skin;
    bool grimm => skin==1;
    static readonly string[] labels=HasArt27("LittleGrimm.png")&&HasArt27("Lace.png")?
        new[]{"Normal Knight","Little Grimm","Lace"}:new[]{"Normal Knight"};
    readonly Texture2D[] sheets=new Texture2D[labels.Length];
    int styleNumber,receivedStyle=-1;
    string styleOwner="";
    readonly MaterialPropertyBlock skinBlock=new MaterialPropertyBlock();
    readonly Dictionary<Renderer,Texture> oldSheets=new Dictionary<Renderer,Texture>();
    readonly HashSet<Renderer> activeSkins=new HashSet<Renderer>();
    void LearnSkin(string owner,int serial,int id){
        if(owner==token||owner.Length!=32||id<0||id>=sheets.Length||serial<0)return;
        if(styleOwner!=owner){receivedStyle=-1;styleOwner=owner;}
        if(serial<receivedStyle)return;
        receivedStyle=serial;remoteStyle=id;
    }
    readonly List<tk2dSprite> skinParts27=new List<tk2dSprite>();
    void Wear(GameObject obj,int id){
        if(!obj||id<=0||id>=sheets.Length)return;
        var sprite=obj.GetComponent<tk2dSprite>() ?? obj.GetComponentInChildren<tk2dSprite>();
        var r=sprite?sprite.GetComponent<Renderer>():obj.GetComponent<Renderer>();
        if(sprite&&r){
            obj.GetComponentsInChildren<tk2dSprite>(false,skinParts27);
            foreach(var extra in skinParts27){
                if(extra==sprite||extra.Collection!=sprite.Collection)continue;
                var child=extra.GetComponent<Renderer>();
                if(child&&child.enabled)ApplySheet27(child,id);
            }
        }
        ApplySheet27(r,id);
    }
    void ApplySheet27(Renderer r,int id){
        if(!r||!r.sharedMaterial||!r.sharedMaterial.mainTexture)return;
        var sheet=LoadSheet(id);
        activeSkins.Add(r);
        r.GetPropertyBlock(skinBlock);
        var tex=skinBlock.GetTexture("_MainTex");
        if(!oldSheets.ContainsKey(r))oldSheets[r]=tex;
        if(tex!=sheet){skinBlock.SetTexture("_MainTex",sheet);r.SetPropertyBlock(skinBlock);}
    }
    internal void Skins(){
        Smooth22();
        activeSkins.Clear();
        if(HeroController.instance)Wear(HeroController.instance.gameObject,skin);
        if(Connected){
            foreach(var player in pipe.ClientApi.ClientManager.Players)
                if(player.IsInLocalScene && player.Username!=alias)Wear(player.PlayerObject,remoteStyle);
        }else {remoteStyle=0;receivedStyle=-1;styleOwner="";}
        if(oldSheets.Count!=activeSkins.Count)foreach(var r in new List<Renderer>(oldSheets.Keys)){
            if(r && activeSkins.Contains(r))continue;
            if(r&&r.sharedMaterial){
                r.GetPropertyBlock(skinBlock);
                var prev=oldSheets[r]?oldSheets[r]:r.sharedMaterial.mainTexture;
                if(prev){skinBlock.SetTexture("_MainTex",prev);r.SetPropertyBlock(skinBlock);}
            }
            oldSheets.Remove(r);
        }
    }
    void Tick() {

        if(!sync || !Connected) {
            if(scene!=-1) {Cleanup(true); ResetHazards();leases.Clear();owners.Clear();}
            scene=-1; return;
        }
        var current=Scenes.GetActiveScene();
        if(scene!=current.handle) {
            priorShots22.Clear();first22.Clear();joined22=false;
            if(!current.name.StartsWith("GG_"))myReady=false;
            workshopFight=current.name=="GG_Radiance"&&lastArena=="GG_Workshop";
            lastArena=current.name;
            if(workshopFight && PlayerData.instance!=null && !string.IsNullOrEmpty(PlayerData.instance.bossReturnEntryGate))
                PlayerData.instance.dreamReturnScene="GG_Workshop";
            scene=current.handle; scan=0; last.Clear(); states.Clear(); bosses.Clear();
            leases.Clear();owners.Clear(); ResetHazards();
            Cleanup(true); links.Clear(); shots.Clear(); known.Clear(); shotScan=send=refresh=0;
        }
        if(Time.time>=scan) {
            scan=Time.time+0.15f; bosses.Clear();owners.Clear();
            foreach(var h in UnityEngine.Object.FindObjectsOfType<HealthManager>()) {
                if(h.gameObject.scene!=current || h.hp<=0 || !Recognize(h)) continue;
                if(Running29)Scale29(h);else Scale26(h);var key=Key(h);
                if(bosses.TryGetValue(key,out var existing)) {if(!existing || existing.gameObject!=h.gameObject)bosses[key]=null;continue;} bosses[key]=h;
                var controller=Control(h);
                if(controller && Hosting) owners[controller.Fsm]=key;
                if(Hosting && current.name=="GG_Radiance")
                    foreach(var aux in h.GetComponents<PlayMakerFSM>())
                        if(Auxiliary(h,aux))owners[aux.Fsm]=key+"#"+aux.FsmName;
            }
        }
        if(Time.time<send) return;
        Cleanup(false);
        if(bosses.Count==0) {if(muted.Count>0||volleys.Count>0)ResetHazards();return;}
        send=Time.time+(current.name=="GG_Radiance"?0.018f:0.03f);
        bool host=Hosting;
        if(projectiles) Projectiles(current.name,host);else if(masked.Count>0||volleys.Count>0)ResetHazards();
        if(!host) return;
        foreach(var entry in bosses) {
            var h=entry.Value;
            if(!h || !h.isActiveAndEnabled || h.hp<=0) continue;
            Phases(h,entry.Key,current.name);
            var f=Control(h);
            if(f) owners[f.Fsm]=entry.Key;
            if(h.name=="Jar Collector" || h.name.EndsWith("Radiance") || h.name.StartsWith("Ghost Warrior ") || h.name.StartsWith("Mega Fat Bee")) foreach(var other in h.GetComponents<PlayMakerFSM>()) {
                if(!other.isActiveAndEnabled || !Auxiliary(h,other)) continue;
                string sub=entry.Key+"#"+other.FsmName;
                owners[other.Fsm]=sub;
                if(current.name=="GG_Radiance"&&other.FsmName=="Phase Control"){
                    CheckRadiance(h,other);
                    if(!states.TryGetValue(sub,out var knownPhase)||knownPhase!=other.ActiveStateName||Time.time>=refresh){
                        states[sub]=other.ActiveStateName;
                        server.BroadcastInScene("step5",sub+"|"+(++sequence)+"|"+other.ActiveStateName,current.name,new byte[0],true);
                    }
                    continue;
                }
                server.BroadcastInScene("step5",sub+"|"+(++sequence)+"|"+other.ActiveStateName,current.name,new byte[0],false);
            }
            var pos=h.transform.position;
            var state=f ? f.ActiveStateName??"" : "";
            bool changed=!states.TryGetValue(entry.Key,out var old) || old!=state;
            states[entry.Key]=state;
            var body=h.GetComponent<Rigidbody2D>();
            var vel=body?body.velocity:Vector2.zero;
            var message=string.Format(inv,"{0}|{1}|{2:R}|{3:R}|{4}|{5}|{6:R}|{7:R}|{8}|{9}|{10}",entry.Key,++sequence,pos.x,pos.y,Math.Sign(h.transform.localScale.x),state,vel.x,vel.y,token,h.hp,scores.TryGetValue(h,out var shared)?shared[2]:0);
            server.BroadcastInScene("motion3",message,current.name,new byte[0],changed||Now<force22);
        }
        if(Time.time>=refresh) refresh=Time.time+1;
    }
    static bool Number(string s,out float n) => float.TryParse(s,System.Globalization.NumberStyles.Float,inv,out n) && Math.Abs(n)<1000;
    void Motion(string msg) {
        if(Hosting || Time.timeScale==0 || scene!=Scenes.GetActiveScene().handle || msg==null || msg.Length>512) return;
        var p=msg.Split('|');
        if(p.Length!=11 || !bosses.TryGetValue(p[0],out var h) || !h || !h.isActiveAndEnabled || h.hp<=0 ||
           !long.TryParse(p[1],out var seq) || !Number(p[2],out var x) || !Number(p[3],out var y) ||
           !Number(p[6],out var vx) || !Number(p[7],out var vy) || Math.Abs(vx)>100 || Math.Abs(vy)>100) return;
        if(last.TryGetValue(p[0],out var step) && seq<step) return;
        var k=p[0]+p[8];
        if(last.TryGetValue(k,out var prev) && seq<=prev) return;
        var f=Control(h);
        var t=h.transform;
        var goal=new Vector3(x,y,t.position.z);
        float distance=Vector3.Distance(t.position,goal);
        if(distance>45 && !Scenes.GetActiveScene().name.StartsWith("GG_")) return;
        last[k]=seq;
        if(distance>5f)Repair22();
        if(int.TryParse(p[9],out int live)&&live>0&&live<=100000){
            if(int.TryParse(p[10],out int ceiling)&&ceiling>=live&&ceiling<=100000&&(!scores.TryGetValue(h,out var previous)||previous[2]<ceiling)){scores[h]=new[]{0,0,ceiling};h.hp=live;}
            if((Running29||Room22=="GG_Radiance"||hard26&&(Room22=="GG_Gruz_Mother"||Room22=="GG_Brooding_Mawlek"||Room22=="GG_Hive_Knight"))&&h.hp!=live)h.hp=live;
            if(Now<catchUntil&&catchRoom==Scenes.GetActiveScene().name){caughtUp=true;h.hp=live;}
        }
        var local=f ? f.ActiveStateName??"" : "";
        stream=Time.realtimeSinceStartup+0.45f;
        Follow(h,p[0],seq,p[5]);
        if(!h) return;
        var scale=t.localScale;
        if(p[4]=="1" || p[4]=="-1") {
            scale.x=Math.Abs(scale.x)*(p[4]=="1"?1:-1); t.localScale=scale;
        }
        var body=h.GetComponent<Rigidbody2D>();
        var next=slow231&&distance<.6f&&body&&!body.isKinematic?Vector3.Lerp(t.position,goal,.82f):goal;
        if(body && !body.isKinematic) { body.position=next; body.velocity=new Vector2(vx,vy); }
        else t.position=next;
    }
    public override void Initialize() {
        instance=this;Load30();Init31();RestorePrefs22();Init27();
        On.UIManager.ReturnToMainMenu+=Leave24;
        Modding.ModHooks.SavegameLoadHook+=Resume22;
        Modding.ModHooks.AfterSaveGameClearHook+=Archive24;
        On.BossSceneController.Start+=Gate22;
        showBars=PlayerPrefs.GetInt("SharedBoss.Bars",1)==1;
        skin=Mathf.Clamp(PlayerPrefs.GetInt("SharedBoss.SelectedSkin",0),0,labels.Length-1);
        alias=PlayerPrefs.GetString("SharedBoss.Alias","");
        if(alias.Length==0){alias="Knight"+Guid.NewGuid().ToString("N").Substring(0,5);PlayerPrefs.SetString("SharedBoss.Alias",alias);}
        gate=new Hook(typeof(Fsm).GetMethod("DoTransition",(BindingFlags)52),typeof(SharedBoss).GetMethod("Gate",(BindingFlags)40));
        enter=new Hook(typeof(Fsm).GetMethod("EnterState",(BindingFlags)52),typeof(SharedBoss).GetMethod("Enter",(BindingFlags)40));
        pipe = new PipeClient("SharedBoss");
        server = new PipeServer("SharedBoss");
        Modding.ModHooks.HeroUpdateHook += Tick;
        pipe.OnRecieve += Receive;Modding.ModHooks.TakeHealthHook+=RescueHealth;
        Modding.ModHooks.BeforeAddHealthHook+=Heal29;
        var panel=new GameObject("SharedBoss.HKMP");
        UnityEngine.Object.DontDestroyOnLoad(panel);
        panel.AddComponent<SharedBossPanel>().mod=this;
        On.HeroController.DoDoubleJump+=Wing30;
        On.HealthManager.Die+=PracticeDeath22;
        On.HealthManager.TakeDamage += Hit;
        On.HeroController.TakeDamage += (orig,hero,source,side,amount,hazard)=>{
            if(Running29&&mode29==6&&(!live29||Now<intro29+3f||Now<linkedUntil29))return;
            // Unity can deliver trigger callbacks to disabled scripts.
            if(source && masked.Count!=0 && source.name==NailName &&
               source.GetComponent<DamageHero>() is DamageHero original && masked.ContainsKey(original))return;
            if(amount>0&&PracticeShield30&&hazard==1)return;
            if(amount>0&&Time.time>=shieldUntil&&Guard28(hazard))return;
            if(Time.time>=shieldUntil && !(joining&&travelStarted&&Now<travelUntil&&Connected)){
                var health=PlayerData.instance;
                int before=health==null?0:health.health+health.healthBlue;
                orig(hero,source,side,amount,hazard);
                DamageHint231(source,hero,before);
            }
        };

    }
    static string Key(HealthManager h) {
        var t = h.transform;
        string path = t.name;
        if(t.name=="Mantis Lord" && t.parent) path+="@"+t.GetSiblingIndex();
        while (t.parent != null) {
            path = t.parent.name + (h.name=="Mantis Lord" && t.parent.parent ? "@"+t.parent.GetSiblingIndex() : "") + "/" + path;
            t = t.parent;
        }
        return h.gameObject.scene.name + "/" + path;
    }
    void Hit(On.HealthManager.orig_TakeDamage orig, HealthManager h, HitInstance hit) {
        if (!sync || applying || h.hp <= 0 || !Connected || h.GetComponent<EnemyHitEffectsShade>()) {
            int prior=h.hp;orig(h,hit);ShowHit(h,prior);
            return;
        }
        int before = h.hp;
        if(hit.AttackType==AttackTypes.Nail&&hit.Source&&(hit.Source.name.Contains("Great Slash")||hit.Source.name.Contains("Dash Slash")||hit.Source.name.Contains("Cyclone")))Charged26();
        string key = Room22=="Crossroads_01"&&!Recognize(h)?BugKey22(h):Key(h);
        orig(h,hit);
        ShowHit(h,before);
        int amount = before - Math.Max(0,h.hp);
        if(amount>0 && !Hosting && Same && Recognize(h))damage22+=amount;
        if(amount>0 && Hosting){int more=Math.Min(Math.Max(0,h.hp-1),Strike19(h,false,amount)+(hit.AttackType==AttackTypes.Spell?Combine28(h,false):0)+(Recognize(h)?Bonus26():0));h.hp-=more;amount+=more;Credit(h,amount,false);}
        if (amount <= 0 || amount > 9999) return;
        try {
            pipe.Broadcast("hit", token + "." + (++sequence) + "|" + amount + "|" + key + (hit.AttackType==AttackTypes.Spell?"|spell":""),true,true);
        } catch(Exception e) { LogError(e.Message); }
    }
    void Receive(object sender, ReceivedEventArgs args) {
        var data = args.Data;

        if(data.EventName=="social19"){SocialMessage(data.EventData);return;}
        if(!Compatible27)return;
        if(data.EventName=="bug22"){ReadBug22(data.EventData);return;}
        if(data.EventName=="coop19"){Status(data.EventData);return;}
        if(!sync)return;
        if(!projectiles && (data.EventName=="haz7" || data.EventName=="shot3"))return;
        if(data.EventName=="volley23"){ReadNails(data.EventData);return;}
        if(data.EventName=="haz7") { Hazard(data.EventData); return; }
        if(data.EventName=="step5" || data.EventName=="enter7") { Step(data.EventData,data.EventName=="enter7"); return; }
        if(data.EventName=="phase4") { ApplyPhase(data.EventData); return; }
        if(data.EventName=="motion3") { Motion(data.EventData); return; }
        if(data.EventName=="shot3") { Shot(data.EventData); return; }
        if (data.EventName != "hit" || data.EventData == null || data.EventData.Length > 512) return;
        var fields = data.EventData.Split('|');
        if ((fields.Length!=3&&(fields.Length!=4||fields[3]!="spell"))||!fields[0].StartsWith(peer27+".",StringComparison.Ordinal)||
            !int.TryParse(fields[1],out int amount) || amount < 1 || amount > 9999 ||
            !seen.Add(fields[0])) return;
        recent.Enqueue(fields[0]);
        if (recent.Count > 512) seen.Remove(recent.Dequeue());
        HealthManager target = null;
        foreach (var h in UnityEngine.Object.FindObjectsOfType<HealthManager>()) {
            if (h.hp <= 0 || h.gameObject.scene != Scenes.GetActiveScene() || (Room22=="Crossroads_01"&&!Recognize(h)?BugKey22(h):Key(h)) != fields[2]) continue;
            if (target != null) { if(target.gameObject==h.gameObject)continue; return; }
            target = h;
        }
        if (target == null||target.GetComponent<EnemyHitEffectsShade>()) return;
        applying = true;
        try {
            int prior=target.hp;
            if(Hosting)amount+=Strike19(target,true,amount)+(fields.Length==4?Combine28(target,true):0)+(Recognize(target)?Bonus26():0);if(Hosting)Credit(target,Math.Min(prior,amount),true);
            target.hp = Math.Max(0,target.hp - amount);
            ShowHit(target,prior);
            if (target.hp == 0) target.Die(null, AttackTypes.Generic, true);

        } finally { applying = false; }
    }
}

[DefaultExecutionOrder(30000)]
public class SharedBossPanel:MonoBehaviour {
    internal SharedBoss mod;
    void Update(){mod?.UpdateRoom();mod?.CoopUpdate();mod?.MenuActive();}
    void OnDestroy(){mod?.ResetCamera27();mod?.DiscardVictory();mod?.Shutdown();}
    void OnGUI(){mod?.Draw();}
    void LateUpdate(){mod?.Correct();mod?.Watch();mod?.PaintPoses();mod?.Skins();mod?.PairLate();mod?.Camera27();mod?.PaintNails();mod?.UpdateVictory(this);}
    void FixedUpdate(){mod?.Correct();}
}

public sealed partial class SharedBoss{
    Texture2D LoadSheet(int id){
        Texture2D sheet=sheets[id];
        if(!sheet){
            using(var src=Art27(id==1?"LittleGrimm.png":"Lace.png"))
            using(var buf=new System.IO.MemoryStream()){
                src.CopyTo(buf); sheet=new Texture2D(2,2,TextureFormat.RGBA32,false);
                ImageConversion.LoadImage(sheet,buf.ToArray(),true);
                sheets[id]=sheet; sheet.name=labels[id];sheet.wrapMode=TextureWrapMode.Clamp;
            }
        }
        return sheet;
    }
}