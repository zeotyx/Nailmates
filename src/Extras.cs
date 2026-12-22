using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
using Scenes=UnityEngine.SceneManagement.SceneManager;
public sealed partial class SharedBoss {
 string nick="",buddy="",draft="",line="",pin="",pal="",favorite="",otherServer="",objective="",theirGoal="";
 int tint,peerTint,flair,peerFlair,charm,peerCharm,blade,peerBlade,tab19,bind=-1,slot19,mapIndex,bonus;
 bool book,linked,otherLinked,discover,otherDiscover,loaded19;
 float next19,chatEnd,pinEnd,inviteEnd,wardEnd,chargeEnd,flashEnd,trailAt,giftAt,vote,peerVote;
 readonly Queue<Vector3> tracks=new Queue<Vector3>();
 readonly Color[] dyes={Color.white,new Color(.58f,.87f,1),new Color(1,.58f,.75f),new Color(1,.81f,.46f)};
 readonly KeyCode[] keys19=new KeyCode[10+extra22.Length];
 static string Plain(string s,int n){string r="";foreach(char c in s??"")if(c>=' '&&c<='~'&&c!='|'&&c!='<'&&c!='>'&&r.Length<n)r+=c;return r;}
 void All19(string s){if(Connected)try{pipe.Broadcast("social19",token+"|"+s,false,true);}catch(InvalidOperationException){}}
 void Clear19(){Reset26();Save25();pending25=false;replies25.Clear();theirSkin25=peerStats25="";Stop24();slow231=false;lastLook231="";damageUntil231=0;EndSession23();allowBackup22=false;version22="";latency22.Clear();repairs22=0;share22=false;ResetRules();accepted=0;autoSit=mirroredSit=false;buddy=pin=line=theirGoal=otherServer="";tracks.Clear();book=linked=otherLinked=discover=otherDiscover=false;vote=peerVote=wardEnd=inviteEnd=flashEnd=pinEnd=chargeEnd=0;peerCharm=bonus=mapIndex=0;bind=-1;}
 void Save19(){
 SavePrefs22();
 PlayerPrefs.SetInt("sb.accept",autoAccept?1:0);
 PlayerPrefs.SetString("sb.nick",nick);PlayerPrefs.SetString("sb.friend",pal);PlayerPrefs.SetString("sb.favorite",favorite);
 PlayerPrefs.SetInt("sb.look",tint+4*flair+16*blade+64*charm);PlayerPrefs.Save();next19=0;}
 void Backup19(){
 try{var dir=Application.persistentDataPath;var dest=Path.Combine(dir,"SharedBoss-backups",DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff"));
 foreach(var f in Directory.GetFiles(dir,"user*.dat")){Directory.CreateDirectory(dest);File.Copy(f,Path.Combine(dest,Path.GetFileName(f)));}Tell("Backup complete");}
 catch(Exception e){LogError(e.Message);Tell("Backup failed");}}
 bool Press19(int i)=>loaded19&&!book&&Input.GetKeyDown(keys19[i]);
 void Bind19(int i,KeyCode k){if(Array.IndexOf(keys19,k)>=0&&keys19[i]!=k)return;keys19[i]=k;PlayerPrefs.SetInt("sb.key"+i,(int)k);PlayerPrefs.Save();bind=-1;}
 void SendProfile(){
 Send23();
 Announce27();
 string profile="profile|"+Plain(nick,14)+"|"+tint+"|"+flair+"|"+blade+"|"+charm+"|"+(linked?1:0)+"|"+(discover?1:0)+"|"+Plain(roomName,24)+"|"+Plain(objective,36);
 if(profile!=profile27||Now>refresh27){All19(profile);profile27=profile;refresh27=Now+4;}
 }
 void Read19(string[] a){
 if(!Connected)return;
 var p=PlayerData.instance;var h=HeroController.instance;string x=a[2];Receive23(a);
 switch(a[1]){
 case "portrait27":if(photo&&Same&&Still()&&!InBossRoom()&&int.TryParse(x,out int poseId)&&poseId>=0&&poseId<=4&&poseId!=3)ChangePose(poseId);break;
 case "found27":if(Fresh)News27(Them27+"    /    "+Plain(x,26));break;
 case "profile":
 if(a.Length!=11)return;
 for(int i=3;i<=6;i++)if(a[i].Length!=1||a[i][0]<'0'||a[i][0]>'3')return;
 buddy=Plain(x,14);peerTint=a[3][0]-48;peerFlair=a[4][0]-48;peerBlade=a[5][0]-48;peerCharm=a[6][0]-48;otherLinked=a[7]=="1";otherDiscover=a[8]=="1";otherServer=Plain(a[9],24);theirGoal=Plain(a[10],36);break;
 case "say":line=buddy+" - "+Plain(x,64);chatEnd=Now+7;break;
 case "mark":pin=Plain(x,42);pinEnd=Now+12;break;
 case "come":inviteEnd=Now+20;Tell("Summoned - F12 / Party");break;
 case "map26":
 if(discover&&otherDiscover&&p!=null&&p.permadeathMode==0&&Fresh){
    foreach(string room in x.Split(','))if(room.Length>0&&room.Length<60&&!p.scenesMapped.Contains(room)&&Application.CanStreamedLevelBeLoaded(room))p.scenesMapped.Add(room);
 }
 break;
 case "chart":if(discover&&otherDiscover&&p!=null&&p.permadeathMode==0&&x.Length<60&&Application.CanStreamedLevelBeLoaded(x)&&!p.scenesMapped.Contains(x))p.scenesMapped.Add(x);break;
 case "practice22":if(Same&&PracticeRoom22&&int.TryParse(x,out int mode)&&mode>=1&&mode<=4){remotePractice22=mode;otherPracticeUntil22=Now+18;}break;
 case "vote":if(Same&&x==partnerRoom)peerVote=Now+12;break;
 case "gift":if(Same&&h&&down==0&&Time.time>=giftAt){giftAt=Time.time+.6f;if(x=="soul"){h.AddMPCharge(11);chargeEnd=Time.time+1;}else if(x=="mask")wardEnd=Time.time+(Bond(3)?12:8);}break;
 case "strike":if(Same&&!Hosting){flashEnd=Time.time+.45f;bonus++;}break;
 }}
 void Gift19(bool maskGift){var h=HeroController.instance;var p=PlayerData.instance;if(!Same||!h||down!=0||remoteDown!=0||Time.time<chargeEnd)return;
 if(maskGift){if(p.health<=1||p.healthBlue>0)return;h.TakeHealth(1);}else{if(p.MPCharge<11)return;h.TakeMP(11);}
 chargeEnd=Time.time+1;SocialSend("gift|"+(maskGift?"mask":"soul"));}
 void Chat19(){if(draft.Trim()=="")return;All19("say|"+draft);line=nick+" - "+draft;chatEnd=Now+7;draft="";}
 void Ping19(){if(active24)SharePin25(Room22);pin=Scenes.GetActiveScene().name;pinEnd=Now+12;All19("mark|"+pin);}
 // Batch chart entries so a dropped datagram does not cost a full scan.
 void SendMap26(PlayerData p){
    int count=p.scenesMapped.Count;
    int remaining=Math.Min(count,36);
    for(int batch=0;batch<4&&remaining>0;batch++){
        string rooms="";
        while(remaining>0){
            string room=p.scenesMapped[mapIndex%count];
            if(!string.IsNullOrEmpty(room)&&room.Length<60&&rooms.Length+room.Length+1>240)break;
            mapIndex=(mapIndex+1)%count;remaining--;
            if(!string.IsNullOrEmpty(room)&&room.Length<60&&room.IndexOfAny(new[]{',','|'})<0)rooms+=(rooms==""?"":",")+room;
        }
        if(rooms!="")SocialSend("map26|"+rooms);
    }
 }
 void ExtraTick(){
 if(!loaded19){loaded19=true;autoAccept=PlayerPrefs.GetInt("sb.accept",0)==1;nick=PlayerPrefs.GetString("sb.nick",alias??"Knight");pal=PlayerPrefs.GetString("sb.friend","");favorite=PlayerPrefs.GetString("sb.favorite","");
 int v=PlayerPrefs.GetInt("sb.look",0);tint=v%4;flair=v/4%4;blade=v/16%4;charm=v/64%4;
 for(int i=0;i<keys19.Length;i++)keys19[i]=(KeyCode)PlayerPrefs.GetInt("sb.key"+i,(int)DefaultKey(i));}
 Pad26();Input22();Tick26();
 var h=HeroController.instance;if(!Connected||!h)return;
 if(Now>=next19){next19=Now+1;SendProfile();var p=PlayerData.instance;
 if(discover&&otherDiscover&&p.permadeathMode==0&&p.scenesMapped.Count>0)SendMap26(p);}
 if(!Same){tracks.Clear();return;}
 if(linked&&otherLinked&&!Hosting&&remoteStyle!=skin&&remoteStyle>=0&&remoteStyle<labels.Length)Choose(remoteStyle);
 if(Time.time>=trailAt){trailAt=Time.time+.07f;tracks.Enqueue(partnerPos);if(tracks.Count>12)tracks.Dequeue();}
 if(vote>Now&&peerVote>Now&&Arena19()&&!MenuActive()){vote=peerVote=0;GameManager.instance.ChangeToScene(partnerRoom,"door1",0f);}
 }
 bool Arena19()=>Same&&partnerRoom.StartsWith("GG_")&&InBossRoom()&&down==0&&remoteDown==0;
 HealthManager lastTarget;bool lastSide;float lastBlow;
 bool Bond(int type)=>Same&&charm==type&&peerCharm==type;
 int Strike19(HealthManager h,bool guest,int damage){
 if(!teamBonus||!Hosting||!Same||!Recognize(h))return 0;
 bool joint=h==lastTarget&&guest!=lastSide&&Time.time-lastBlow<.65f;
 lastTarget=h;lastSide=guest;lastBlow=Time.time;
 if(!joint)return 0;lastTarget=null;bonus++;flashEnd=Time.time+.45f;SocialSend("strike|1");return Bond(1)?4:2;}
 void Paint19(Vector3 w,int shade,int wings,string name){
 Vector2 c=ScreenAt(w);float u=Mathf.Abs(ScreenAt(w+Vector3.up).y-c.y);var dye=dyes[shade];
 if(!photo&&paired==0&&!resting&&name!=""){
 var box=new Rect(c.x-88,c.y-u*2-15,176,18);
 if(name==Named23(buddy,peerTitle23)&&Vector2.Distance(w,HeroController.instance.transform.position)<4)box.y-=20;
 Stroke(new Vector2(box.x+10,box.yMax),new Vector2(box.xMax-10,box.yMax),1,dye);
 Label(box,name,14,dye);}
 if(!reduce22&&wings%2==1)for(int side=-1;side<=1;side+=2)for(int j=0;j<5;j++){
 var tip=c+new Vector2(side*(1.3f-.12f*j),-.9f+.21f*j+.25f*Mathf.Sin(Time.time*6))*u;
 var a=c+new Vector2(side*.22f,-.2f)*u;Stroke(a,tip,u*.09f,dye);}
 }
 void ExtraDraw(){
 if(photo||HallGame30)return;
 if(!hide22&&!book&&Connected&&Same&&!MenuActive()&&HeroController.instance&&Camera.main&&!MapOpen&&Event.current.type==EventType.Repaint){
 Vector3 me=HeroController.instance.transform.position, other=smooth22;
 if(!reduce22&&peerFlair>=2){int j=0;foreach(var w in tracks){var col=dyes[peerTint];col.a=++j*.05f;Stroke(ScreenAt(w),ScreenAt(w+Vector3.up*.08f),j*.42f,col);}}
 Paint19(me,tint,flair,Named23(nick,title23));Paint19(other,peerTint,peerFlair,Named23(buddy,peerTitle23));
 if(flashEnd>Time.time||chargeEnd>Time.time){var a=ScreenAt(me);var b=ScreenAt(other);var point=Vector2.Lerp(a,b,Mathf.PingPong(Time.time*3,1));Stroke(a,b,2,dyes[1]);Stroke(point,point,8,Color.white);}
 if(wardEnd>Time.time){var c=ScreenAt(me);for(int j=0;j<32;j++){float z=j*Mathf.PI/16;Stroke(c+new Vector2(Mathf.Cos(z),Mathf.Sin(z))*22,c+new Vector2(Mathf.Cos(z+.2f),Mathf.Sin(z+.2f))*22,2,dyes[3]);}}
 }
 if(!book&&Now<chatEnd)Label(new Rect(0,Screen.height*.72f,Screen.width,26),line,17,Color.white);
 if(!book&&Now<pinEnd)Label(new Rect(0,Screen.height*.78f,Screen.width,24),"Meet at "+pin,16,dyes[3]);
 if(!book)return;
 float s=Scale261;
 Rect R(float x,float y,float w,float h)=>new Rect(Screen.width*.5f+(x-225)*1.27f*s,(Screen.height-460*s)/2+(y*1.19f-12)*s,w*1.27f*s,h*1.14f*s);
 bool B(int i,string title)=>ActionButton(R(38,77+i*36,374,34),title,s*.88f);
 string Edit(int i,string value,int n){var box=R(68,81+i*36,314,26);GUI.DrawTexture(box,BarImage("button"));var v=Plain(GUI.TextField(box,value,n,GUIStyle.none),n);Label(box,v==""?(tab19==0?"Write a message":tab19==1?"Nickname":"My objective"):v,16*s,Color.white);return v;}
 switch(tab19){
 case 0:
 if(B(6,"Auto-accept gestures     "+OnOff(autoAccept))){autoAccept=!autoAccept;Save19();}
 draft=Edit(0,draft,64);if(B(1,"Send message"))Chat19();
 if(B(2,"Pin my room"))Ping19();
 if(B(3,"Invite partner here"))All19("come|1");
 if(inviteEnd>Now&&B(4,(confirmRoom==partnerRoom&&confirmUntil>Now?"Confirm":"Travel")+" - "+Fare+" Geo"))RequestTravel();
 if(B(5,"Share explored rooms   "+OnOff(discover))){discover=!discover;next19=0;}
 if(inviteEnd<=Now)Label(R(40,224,370,24),line,15*s,dyes[1]);break;
 case 1:
 nick=Edit(0,nick,14);if(B(1,"Name   "+new[]{"Silver","Frost","Rose","Amber"}[tint]))tint=(tint+1)%4;
 if(B(2,new[]{"No effects","Wings","Trail","Wings and trail"}[flair]))flair=(flair+1)%4;
 if(B(3,"Nail   "+(custom23?"Custom":new[]{"Original","Frost","Rose","Amber"}[blade]))){custom23=false;blade=(blade+1)%4;}
 for(int i=0;i<labels.Length;i++){if(i>0&&!sheets[i])LoadSheet(i);PreviewSkin(R(61+114*i,218,94,49),i);if(ActionButton(R(46+120*i,265,120,30),labels[i],s*.65f))Choose(i);}
 if(B(6,"Match host   "+OnOff(linked)))linked=!linked;break;
 case 2:
 if(PracticeRoom22&&Arena19()){
 if(B(5,"Practice   "+(practice22<=1?"Start":practice22==2?(rehearsal22?"Retry checkpoint":"Current phase"):"Phase "+(practice22-1))))practice22=practice22%4+1;
 if(B(6,"Vote practice   "+remotePractice22)){practice22=Math.Max(1,practice22);practiceUntil22=Now+18;SocialSend("practice22|"+practice22);}
 }
 if(B(0,"Offer 11 SOUL"))Gift19(false);if(B(1,"Offer mask for ward"))Gift19(true);
 if(B(2,"Bond   "+new[]{"Off","Strike","Rest","Ward"}[charm]+(Bond(charm)&&charm!=0?" Active":"")))charm=(charm+1)%4;
 if(Arena19()&&B(3,peerVote>Now?"Accept rematch":"Vote rematch")){vote=Now+12;SocialSend("vote|"+partnerRoom);}
 Label(R(35,244,380,30),"Damage   "+ownHits+" / "+otherHits+"    Team hits   "+bonus,17*s,Color.white);break;
 case 3:objective=Edit(0,objective,36);
 Label(R(38,115,374,30),"Partner   "+theirGoal,16*s,dyes[1]);
 for(int i=0;i<5;i++){int j=18+i+slot19*5;if(j>=flags.Length)break;
 Label(R(38,146+30*i,374,28),(PlayerData.instance.GetBool(flags[j])?"Done   ":"Open   ")+System.Text.RegularExpressions.Regex.Replace(flags[j],"([A-Z])"," $1"),15*s,Color.white);}
 if(B(6,"Next objectives"))slot19=(slot19+1)%Math.Max(1,(flags.Length-18+4)/5);break;
 case 6:RulePage(B);break;
 case 5:
 if(B(0,"Remember   "+buddy)&&buddy!="")pal=buddy;if(B(1,"Favorite   "+(Hosting?roomName:otherServer)))favorite=Hosting?roomName:otherServer;
 Label(R(38,157,374,30),"Friend   "+pal+"    Server   "+favorite,16*s,Color.white);
 Label(R(40,232,370,30),"Recent   "+peers22.Replace("|","   "),16*s,dyes[1]);
 if(B(3,"Back up saves"))Backup19();
 if(Hosting&&link!=null&&link.ready&&B(5,"Copy invite link")){GUIUtility.systemCopyBuffer=Invite231(link.code);Tell("Invite copied - share privately");}
 if(Now<noticeUntil)Label(R(40,267,370,24),notice,15*s,Color.white);break;
 }

 }
 void Check19(){
 var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads");
 try{foreach(var file in Directory.GetFiles(dir,"SharedBoss-Setup-*.exe")){
 string f=Path.GetFileNameWithoutExtension(file);if(Version.TryParse(f.Substring("SharedBoss-Setup-".Length),out var v)&&v>new Version(GetVersion())){Tell("New installer in Downloads "+v);return;}}}catch(IOException){}catch(UnauthorizedAccessException){}
 Tell("No newer local installer");}
}
