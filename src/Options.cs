using UnityEngine;
using System;
public sealed partial class SharedBoss {
 bool autoAccept,autoSit,mirroredSit,teamBonus=true,allowRest=true;
 int accepted,bleed=20,revive=2,restDelay=4,shieldSeconds=3;
 static string OnOff(bool value)=>value?"On":"Off";
 static KeyCode DefaultKey(int i)=>i>=10?extra22[i-10]:i<6?(KeyCode)((int)KeyCode.F1+i):i==9?KeyCode.Alpha0:(KeyCode)((int)KeyCode.Alpha1+i);
 static string KeyText(KeyCode k)=>k.ToString().Replace("Alpha","").Replace("JoystickButton","Pad ");
 void AutoPair(){
 if(!Same){autoSit=false;accepted=0;mirroredSit=false;return;}
 if(peerWant==0)accepted=0;
 if(peerPose!=4)autoSit=false;
 if(!autoAccept||MenuActive()||book||photo||InBossRoom())return;
 if(peerWant!=12&&peerWant!=16&&peerWant!=0&&accepted!=peerWant&&want==0&&paired==0&&Vector2.Distance(HeroController.instance.transform.position,partnerPos)<3.5f&&
 (peerWant==3?(down==0)!=(remoteDown==0):down==0&&remoteDown==0&&Still())){
 accepted=peerWant;RequestPair(peerWant);
 }
 if(peerPose!=4){if(mirroredSit&&pose==4)ChangePose(-1);mirroredSit=false;autoSit=false;}
 else if(!autoSit&&pose<0&&want==0&&down==0&&Still()&&Vector2.Distance(HeroController.instance.transform.position,partnerPos)<3.5f){
 autoSit=mirroredSit=true;ChangePose(4);}
 }
 string Rules()=>string.Join(",",bleed,revive,restDelay,shieldSeconds,teamBonus?1:0,allowRest?1:0);
 void ReadRules(string value){
 if(Hosting)return;var fields=value.Split(',');int[] n=new int[6];if(fields.Length!=6)return;
 for(int i=0;i<6;i++)if(!int.TryParse(fields[i],out n[i]))return;
 if(n[0]<10||n[0]>60||n[1]<1||n[1]>5||n[2]<2||n[2]>8||n[3]<1||n[3]>6)return;
 bleed=n[0];revive=n[1];restDelay=n[2];shieldSeconds=n[3];teamBonus=n[4]==1;allowRest=n[5]==1;
 }
 void ResetRules(){bleed=20;revive=2;restDelay=4;shieldSeconds=3;teamBonus=allowRest=true;}
 void RulePage(Func<int,string,bool> b){
 bool edit=Hosting||(!Connected&&link==null);
 if(b(0,"Revive time     "+revive+" s")&&edit)revive=revive%5+1;
 if(b(1,"Downed timer     "+bleed+" s")&&edit)bleed=bleed%60+10;
 if(b(2,"Arrival shield     "+shieldSeconds+" s")&&edit)shieldSeconds=shieldSeconds%6+1;
 if(b(3,"Team strikes     "+OnOff(teamBonus))&&edit)teamBonus=!teamBonus;
 if(b(4,"Shared healing     "+OnOff(allowRest))&&edit)allowRest=!allowRest;
 if(b(5,"Rest per mask     "+restDelay+" s")&&edit)restDelay=restDelay==8?2:restDelay+1;
 if(b(6,edit?"Restore defaults":"Host controls these rules")&&edit)ResetRules();
 }
 void Frame20(Rect frame,float s){
 var before=GUI.color;
 GUI.color=new Color(.01f,.018f,.045f,contrast22?1:.95f);GUI.DrawTexture(frame,Texture2D.whiteTexture);
 GUI.color=Color.white;
 if(!contrast22)GUI.DrawTextureWithTexCoords(frame,BarImage("panel"),new Rect(.16f,.32f,.68f,.32f));
 foreach(float sign in new[]{-1f,1f}){
 Vector2 c=frame.center+Vector2.up*(frame.height/2-14*s)*sign;
 var ice=new Color(.72f,.81f,.94f);
 for(int side=-1;side<=1;side+=2){
 Vector2 Point(float x,float y)=>c+new Vector2(side*x*s,sign*y*s);
 Stroke(Point(22,0),Point(174,0),s,ice);
 for(int j=0;j<3;j++){
 Vector2 prev=Point(6,0);
 for(int i=1;i<=16;i++){float t=i/16f;var end=Point(6+(36+14*j)*t,(float)Math.Sin(t*Math.PI)*(8-3*j));
 Stroke(prev,end,s*(2.2f-1.6f*t),ice);prev=end;}
 }
 Stroke(Point(0,8),Point(6,0),2*s,Color.white);Stroke(Point(0,-8),Point(6,0),2*s,Color.white);
 }
 }
 GUI.color=before;
 }
}
