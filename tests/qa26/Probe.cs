using System;
using System.IO;
using System.Collections;
using System.Reflection;
using UnityEngine;
using Scenes=UnityEngine.SceneManagement.SceneManager;
public class QA22:Modding.Mod{
 public override string GetVersion()=>"test";
 public override void Initialize(){if(Environment.GetEnvironmentVariable("QAOUT")?.StartsWith("Z:/tmp/nm22-")!=true)return;Application.runInBackground=true;var o=new GameObject("QA22");UnityEngine.Object.DontDestroyOnLoad(o);o.AddComponent<Trial22>();}
}
[DefaultExecutionOrder(-1000)] public class Trial22:MonoBehaviour{
 string role=Environment.GetEnvironmentVariable("HKROLE");
 string dir=Environment.GetEnvironmentVariable("QAOUT");
 Type t;object m;
 const BindingFlags flags=(BindingFlags)52;
 object Get(string k)=>t.GetField(k,flags)?.GetValue(m)??t.GetProperty(k,flags)?.GetValue(m,null);
 void Put(string k,object v)=>t.GetField(k,flags).SetValue(m,v);
 object Call(string k,params object[] a)=>t.GetMethod(k,flags).Invoke(m,a);
 void Note(string s)=>File.AppendAllText(dir+role+".txt",DateTime.UtcNow.ToString("HH:mm:ss")+" "+s+"\n");
 void Pic(string name)=>ScreenCapture.CaptureScreenshot(dir+role+name+".png");
 IEnumerator Wait(Func<bool> cond,string label,int seconds=35){
 float until=Time.realtimeSinceStartup+seconds;
 while(!cond()&&Time.realtimeSinceStartup<until)yield return null;
 Note(label+" "+cond());}
 IEnumerator Barrier(string name){
 File.WriteAllText(dir+role+name,"ok");
 yield return Wait(()=>File.Exists(dir+(role=="Host"?"Guest":"Host")+name),name,35);
 }
 void Reward(string title){var p=PlayerData.instance;Note(title+" "+Scenes.GetActiveScene().name+" tier1 "+p.statueStateRadiance.completedTier1+" geo "+p.geo+" hp "+p.health);}
 void Update(){if(Time.realtimeSinceStartup>365)Application.Quit();}
 StreamWriter log;
 System.Collections.Generic.HashSet<int> raw=new System.Collections.Generic.HashSet<int>();
 IEnumerator Frames(){
 var end=new WaitForEndOfFrame();
 using(log=new StreamWriter(dir+role+"seventh.dat",false,System.Text.Encoding.ASCII,65536)){
 while(Scenes.GetActiveScene().name=="GG_Radiance"){
 yield return end;
 var line=new System.Text.StringBuilder(DateTime.UtcNow.Ticks+" "+Time.frameCount);
 if(role=="Host"){
 foreach(var d in (System.Collections.Generic.IEnumerable<DamageHero>)Get("available"))
 if(d&&d.name=="Radiant Nail(Clone)"&&!d.enabled){if(raw.Add(d.GetInstanceID()))File.AppendAllText(dir+"native7.ids",d.GetInstanceID()+"\n");}else
 if(d&&d.isActiveAndEnabled)Record(line,d.GetInstanceID().ToString(),d.gameObject);
 }else{
 foreach(DictionaryEntry en in (IDictionary)Get("hazards")){
 var d=(DamageHero)en.Value;if(d&&d.isActiveAndEnabled)Record(line,en.Key.ToString().Substring(3),d.gameObject);}
 }
 {
 foreach(DictionaryEntry en in (IDictionary)Get("replicas")){
 var go=(GameObject)en.Value;if(go&&en.Key.ToString().StartsWith("haz")&&go.activeInHierarchy)Record(line,en.Key.ToString().Substring(3),go);}
 }
 log.WriteLine(line);if(Time.frameCount%30==0)log.Flush();
 }
 }
 }
 void Record(System.Text.StringBuilder line,string id,GameObject go){
 var v=go.transform.position;var r=go.GetComponentInChildren<Renderer>();var c=go.GetComponent<Collider2D>();
 line.AppendFormat(System.Globalization.CultureInfo.InvariantCulture," {0},{1:F4},{2:F4},{3},{4}",id,v.x,v.y,r&&r.enabled?1:0,c&&c.enabled?1:0);
 }
 IEnumerator Start(){
 bool host=role=="Host";
 yield return Wait(()=>Scenes.GetActiveScene().name=="Menu_Title","Title",100);
 foreach(var a in AppDomain.CurrentDomain.GetAssemblies())if(a.GetName().Name=="SharedBoss")t=a.GetType("SharedBoss");
 m=t.GetField("instance",(BindingFlags)40).GetValue(null);
 Note("Version "+Call("GetVersion"));
 yield return new WaitForSecondsRealtime(2);

 bool recover=File.Exists(dir+"recover");
 Note("main "+UIManager.instance.menuState);Pic("title");
 yield return new WaitForSecondsRealtime(.5f);
 Call("Open24");
 if(((string[])Get("summaries25"))[1]!=""){Put("preview25",1);yield return new WaitForSecondsRealtime(.55f);Pic("lobby");yield return new WaitForSecondsRealtime(.5f);Put("preview25",0);}
 if(!recover){
 if(!File.Exists(Path.Combine(Application.persistentDataPath,"Nailmates","campaign-1","profile.txt")))Call("New24",2);
 yield return Wait(()=>!(bool)Get("loading24"),"created",12);
 Note("copy "+Get("message24"));
 }
 yield return new WaitForSecondsRealtime(.5f);Pic("campaign");
 yield return new WaitForSecondsRealtime(.5f);
 Call("Launch24",1);
 yield return new WaitForSecondsRealtime(13);
 Note("scene "+Scenes.GetActiveScene().name+" slot "+Get("Current22")+" campaign "+Get("Campaign22")+" error "+Get("message24"));
 if(!(bool)Get("Campaign22")||!HeroController.instance){Application.Quit();yield break;}
 var p=PlayerData.instance;
 Note("loaded geo "+p.geo);
 Check(p);Note("recovery archive "+Directory.GetDirectories(Path.Combine(Application.persistentDataPath,"Nailmates","campaign-1"),"recovery-*").Length);
 if(recover){Check(p);Application.Quit();yield break;}
 Put("alias",host?"QAHost":"QAGuest");Put("nick",host?"QAHost":"QAGuest");
 Put("listed",false);
 p.geo=host?321:654;p.grubsCollected=host?3:6;p.simpleKeys=host?2:1;
 p.SetBool("nailsmithKilled",host);p.SetBool("nailsmithSpared",!host);
 p.hasDoubleJump=host;p.hasAcidArmour=!host;p.openedLoveDoor=host;p.openedCityGate=!host;
 p.hornet1Defeated=host;p.mawlekDefeated=!host;p.openedGreenpath=host;p.openedDeepnest=!host;
 p.fireballLevel=host?2:1;p.quakeLevel=host?1:2;
 if(host){Call("StartRoom",true,"");yield return Wait(()=>Get("link")!=null&&(bool)Get("link").GetType().GetField("ready").GetValue(Get("link")),"host");
 var l=Get("link");if(l==null)yield break;string key=(string)l.GetType().GetField("code").GetValue(l);
 File.WriteAllText(dir+"invite",(string)Call("Invite231",key));}
 else{yield return Wait(()=>File.Exists(dir+"invite"),"invite",80);string url=File.ReadAllText(dir+"invite");
 Call("StartRoom",false,url.Replace("0.26.0","0.23.0"));
 Note("mismatch rejected "+(Get("link")==null)+" "+Get("roomMessage"));
 Call("StartRoom",false,url);}
 yield return Wait(()=>(bool)Get("Fresh"),"connected",60);
 if(!(bool)Get("Fresh")){Note("failed "+Get("roomMessage"));yield break;}


 yield return Wait(()=>(string)Get("peer24")!="","campaign found",10);
 yield return Barrier("ready25");
 bool second=File.Exists(dir+"again");if(!second){
 if(host)Call("Link24");
 yield return new WaitForSecondsRealtime(2);
 Note("one-sided no merge "+(p.hasDoubleJump==host&&p.hasAcidArmour!=host));
 if(!host)Call("Link24");
 }else Note("automatic reconnect");
 yield return Wait(()=>(bool)Get("active24"),"linked",12);
 Note("status "+Get("status24")+" safe "+Get("Safe24")+" notice "+Get("notice"));
 yield return new WaitForSecondsRealtime(9);
 Note("state "+Get("Safe24")+" "+Get("active24")+" "+Get("dirty24")+" "+Get("due24")+" now "+Get("Now")+" "+Get("notice"));Check(p);
 Note("matched "+(Get("checkpoint22").Equals(Get("theirCheckpoint22")))+" "+Get("checkpoint22"));
 var gm=GameManager.instance;
 Note("restored pin "+Get("place25"));
 p.atBench=false;p.permadeathMode=0;p.health=9;p.maxHealth=9;
 Put("objective",host?"Meet at the station":"Find the next grub");Call("SendProfile");
 gm.ChangeToScene("GG_Workshop","door1",0f);
 yield return new WaitForSecondsRealtime(10);
 yield return Wait(()=>(bool)Get("Same"),"workshop together",12);
 var knight=HeroController.instance;
 knight.RegainControl();
 knight.transform.position+=Vector3.right*(host?5f:6.85f);
 yield return new WaitForSecondsRealtime(1);
 Note("standing "+Call("Still")+" "+knight.transform.position+" peer "+Get("partnerPos"));
 Put("pet26",host?1:3);Put("help26",true);Put("discover",true);Call("SendProfile");
 if(host){Put("hard26",true);Call("Board26");}
 yield return Wait(()=>(int)Get("otherPet26")!=0&&(bool)Get("peerHelp26")&&(int)Get("board26")!=0,"duo handshake",7);
 string region=host?"Crossroads_01":"Town",opposite=host?"Town":"Crossroads_01";
 p.scenesMapped.Remove(opposite);if(!p.scenesMapped.Contains(region))p.scenesMapped.Add(region);
 yield return Barrier("mapPrepared26");
 Put("mapIndex",p.scenesMapped.IndexOf(region));Put("next19",0f);
 yield return Wait(()=>p.scenesMapped.Contains(opposite),"map exchange",7);
 Note("pet "+Get("otherPet26")+" board "+Get("board26")+" hard "+Get("hard26"));
 Put("book",true);Put("tab19",13);
 for(int j=0;j<6;j++){Call("Page26",j);yield return new WaitForSecondsRealtime(.32f);Pic("duet"+j);yield return new WaitForSecondsRealtime(.35f);}
 Put("book",false);Call("Page26",0);
 yield return Barrier("test26");
 Call("Charged26");yield return new WaitForSecondsRealtime(.35f);
 if(host)Note("twin bonus "+Call("Bonus26")+" repeat "+Call("Bonus26"));
 yield return Barrier("duel26");
 Call("Consent26");yield return Wait(()=>(bool)Get("Duel26"),"duel agreed",5);
 for(int round=0;round<3;round++){
 if(host){knight.FaceRight();typeof(HeroController).GetMethod("Attack",flags).Invoke(knight,new object[]{(GlobalEnums.AttackDirection)0});}
 yield return new WaitForSecondsRealtime(.82f);
 if(round==0)Pic("dueling");
 }
 Note("duel "+Get("winner26")+" geo "+p.geo+" hp "+p.health);
 yield return Barrier("lift26");
 if(host)Call("Assist26");
 yield return new WaitForSecondsRealtime(.24f);
 Note("lift "+Get("notice")+" height "+knight.transform.position.y);Pic("lift");
 yield return new WaitForSecondsRealtime(2);
 if(!host){knight.transform.position=new Vector3(7.5f,8,0);knight.GetComponent<Rigidbody2D>().velocity=Vector2.down*14;Call("Lift26",true);Note("catch "+Get("notice")+" vy "+knight.GetComponent<Rigidbody2D>().velocity.y);}
 yield return new WaitForSecondsRealtime(2);
 if(!host)knight.transform.position=new Vector3(8.85f,6.4f,0);
 yield return new WaitForSecondsRealtime(.8f);
 if(host)Call("SharePin25",Scenes.GetActiveScene().name);
 yield return new WaitForSecondsRealtime(2);
 Note("pin "+Get("place25")+" rooms "+Get("areas25")+" stats "+Call("Quality25"));
 Put("book",true);Put("tab19",12);
 for(int j=0;j<4;j++){Put("page25",j);yield return new WaitForSecondsRealtime(.35f);Pic("page"+j);yield return new WaitForSecondsRealtime(.35f);}
 Put("book",false);
 foreach(int mode in new[]{6,7,4,1,2,5}){
 yield return Barrier("pose25"+mode);
 Call("RequestPair",mode);
 yield return new WaitForSecondsRealtime(mode==5?2.7f:1.2f);
 Note("position "+knight.transform.position+" peer "+Get("partnerPos"));Note("pose "+mode+" got "+Get("paired")+" local "+Get("localFrame")+" remote "+Get("otherFrame")+" reason "+Get("notice"));
 Call("Photo",true);yield return new WaitForSecondsRealtime(.2f);Pic("pair"+mode);yield return new WaitForSecondsRealtime(.3f);Call("Photo",false);
 Call("RequestPair",0);yield return new WaitForSecondsRealtime(.6f);
 }
 Note("unlocks "+Get("awards25"));
 Put("book",true);Put("tab19",4);yield return new WaitForSecondsRealtime(.4f);Pic("settings");yield return new WaitForSecondsRealtime(.4f);Put("book",false);

 yield return Barrier("rescue25");
 if(!host){Put("grace",0f);p.healthBlue=0;Note("rescue "+Call("RescueHealth",9));}
 yield return new WaitForSecondsRealtime(1);
 Note("comfort "+Get("localFrame")+" "+Get("otherFrame"));Pic("rescue");
 yield return new WaitForSecondsRealtime(3);
 Note("revived "+Get("revived25"));
 Put("grace",Time.time+250);Put("capture23",true);
 yield return Barrier("reconnect25");
 if(!host)((IDisposable)Get("link")).Dispose();
 yield return new WaitForSecondsRealtime(7);
 yield return Wait(()=>(bool)Get("Fresh")&&(bool)Get("active24"),"reconnected",60);
 if(!(bool)Get("Fresh")||!(bool)Get("active24")){Application.Quit();yield break;}
 Put("capture23",true);Put("grace",Time.time+250);
 if(host){Put("board26",8);Put("marks26",0);Put("next26",0f);}yield return new WaitForSecondsRealtime(1.2f);
  BossStatue statue=null;
 foreach(var b in Resources.FindObjectsOfTypeAll<BossStatue>())if(b.statueStatePD=="statueStateRadiance"&&b.gameObject.scene.name=="GG_Workshop")statue=b;
 if(!statue){Note("missing statue");Application.Quit();yield break;}
 var obj=new GameObject("QA challenge");obj.SetActive(false);
 var ui=obj.AddComponent<BossChallengeUI>();
 typeof(BossChallengeUI).GetField("bossStatue",flags).SetValue(ui,statue);
 typeof(BossChallengeUI).GetMethod("LoadBoss",flags,null,new[]{typeof(int),typeof(bool)},null).Invoke(ui,new object[]{0,false});
 Note("challenge "+(BossSceneController.SetupEvent!=null));
 yield return Barrier("Kill10");
 gm.ChangeToScene("GG_Radiance","door1",0f);
 yield return new WaitForSecondsRealtime(5);
 Note("time goal "+Get("limit23"));
 Note("workshop "+Get("workshopFight")+" target "+p.dreamReturnScene+" gate "+p.bossReturnEntryGate+" version "+Get("version22"));if(!(bool)Get("myReady"))Call("ToggleReady");
 yield return Wait(()=>BossSceneController.Instance!=null,"controller");
 var ctl=BossSceneController.Instance;
 StartCoroutine(Frames());Note("running "+Get("run23")+" active "+Get("active24"));
 if(ctl){ctl.OnBossesDead+=()=>Reward("dead");ctl.OnBossSceneComplete+=()=>Reward("complete");}
 int talk=0;string prev="";float since=Time.realtimeSinceStartup;int hits=0;HealthManager boss=null;
 for(int i=0;i<930;i++){
 yield return new WaitForSecondsRealtime(.18f);
 if(Scenes.GetActiveScene().name!="GG_Radiance"){Reward("exit");break;}
 foreach(DictionaryEntry item in (IDictionary)Get("bosses")){
 var h=(HealthManager)item.Value;if(h&&h.name.EndsWith("Radiance"))boss=h;}
 if(!boss)continue;
 string state="",phase="";
 foreach(var f in boss.GetComponents<PlayMakerFSM>()){
 if(f.FsmName=="Control")state=f.ActiveStateName;
 if(f.FsmName=="Phase Control")phase=f.ActiveStateName;
 }
 var hero=HeroController.instance;
 if(i%35==0)Note("linked="+Get("active24")+" photo option "+Get("capture23")+" frame "+(bool)(Texture2D)Get("victoryFrame")+" run "+(bool)(BossSceneController)Get("run23")+" active "+Call("ActiveFight")+" menu "+Call("MenuActive")+" book "+Get("book"));
 string row=boss.hp+" "+state+" / "+phase;
 if(row!=prev||i%40==0){Note(row+" boss "+boss.transform.position+" hero "+hero.transform.position+" same "+Get("Same"));prev=row;}
 if(i==130){Note("repair before "+Get("repairs22")+" "+Get("force22"));Call("RepairParty231");}
 if(i==139)Note("repair after "+Get("repairs22")+" "+Get("force22"));
 if(host&&(i==175||i==230||i==290||i==415))boss.hp=i==175?2500:i==230?2100:i==290?1800:1050;
 if(state=="Godseeker Dialogue"){
 talk++;
 if(talk==2){Pic("dialogue");foreach(var fs in boss.GetComponents<PlayMakerFSM>())if(fs.FsmName=="Control")foreach(var tr in fs.Fsm.GetState(state).Transitions)Note("dialogue expects "+tr.EventName);}
 if(talk%5==1){if(talk>55)foreach(var fs in boss.GetComponents<PlayMakerFSM>())if(fs.FsmName=="Control")foreach(var tr in fs.Fsm.GetState(state).Transitions){Note("dialogue advance "+tr.EventName);fs.SendEvent(tr.EventName);break;}
 foreach(var box in UnityEngine.Object.FindObjectsOfType<DialogueBox>()){
 var proxy=(PlayMakerFSM)typeof(DialogueBox).GetField("proxyFSM",flags).GetValue(box);
 if(!proxy)continue;
 Note("dialogue "+box.name+" "+proxy.ActiveStateName);
 if(talk>10)typeof(DialogueBox).GetMethod("SendConvEndEvent",flags).Invoke(box,null);
 }
 }
 }
 if(i>95&&i<455){
 var body=hero.GetComponent<Rigidbody2D>();body.velocity=Vector2.zero;
 hero.transform.position=new Vector3(host?60:62,i<330?22:47,0);
 }
 if(state=="Ascend Cast"&&i>435){
 var pos=hero.transform.position;pos.x=60;pos.y=Math.Min(155,Math.Max(50,pos.y+7));hero.transform.position=pos;hero.GetComponent<Rigidbody2D>().velocity=Vector2.zero;
 }
 if(i>460&&phase=="Set Ascend"&&state!="Ascend Cast"&&state!="Plat Setup"){
 if(state=="Final Idle"||state=="Final Antic"||state=="A1 Tele 4"||state=="Check Pos"||state=="Death Ready"||state=="Attack Idle"||state=="Kill?"){
 var rb=hero.GetComponent<Rigidbody2D>();
 var goal=boss.transform.position+new Vector3(-1.6f,-.5f,0);rb.velocity=Vector2.zero;rb.position=goal;hero.transform.position=goal;
 if(i%4==0){
 if(state=="Death Ready"&&hits==0)foreach(var f in boss.GetComponents<PlayMakerFSM>())if(f.FsmName=="Control")foreach(var tr in f.Fsm.GetState(state).Transitions)Note("transition "+tr.EventName+" "+tr.ToState);
 hero.FaceRight();typeof(HeroController).GetMethod("Attack",flags).Invoke(hero,new object[]{(GlobalEnums.AttackDirection)0});
 if(state=="Death Ready")hits++;
 if(host&&boss.hp>720&&state=="Final Idle"){var hit=new HitInstance{Source=hero.gameObject,AttackType=AttackTypes.Nail,DamageDealt=100,Multiplier=1,Direction=90};typeof(HealthManager).GetMethod("TakeDamage",flags).Invoke(boss,new object[]{hit});}
 }
 }
 }
 }
 Note("awards "+Get("awards25")+" stats "+Call("Stats25")+" peer "+Get("peerStats25"));
 Note("bingo "+Get("marks26"));Put("book",true);Put("tab19",13);Call("Page26",4);yield return new WaitForSecondsRealtime(.5f);Pic("album");yield return new WaitForSecondsRealtime(.4f);Put("book",false);
 Put("book",true);Put("tab19",12);Put("page25",2);yield return new WaitForSecondsRealtime(.4f);Pic("report");Put("page25",3);yield return new WaitForSecondsRealtime(.4f);Pic("unlocks");yield return new WaitForSecondsRealtime(.4f);Put("book",false);
 Note("result "+Get("lastResult23"));Reward("after");yield return new WaitForSecondsRealtime(6);Reward("settled");
 if(p.statueStateRadiance.completedTier1){
 yield return new WaitForSecondsRealtime(6);Reward("return");
 Call("EndSession23");Note("history "+PlayerPrefs.GetString("nm23.log0",""));yield return new WaitForSecondsRealtime(1);
 }
 Application.Quit();
 }
 void Check(PlayerData p){
 Note("merged "+(p.hasDoubleJump&&p.hasAcidArmour&&p.openedLoveDoor&&p.openedCityGate&&p.hornet1Defeated&&p.mawlekDefeated&&p.openedGreenpath&&p.openedDeepnest&&p.fireballLevel==2&&p.quakeLevel==2));
 Note("personal "+p.geo+" "+p.grubsCollected+" "+p.simpleKeys+" "+p.GetBool("nailsmithKilled")+" "+p.GetBool("nailsmithSpared"));
 }
}
