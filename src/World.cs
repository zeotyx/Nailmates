using UnityEngine;
using System;
using Scenes=UnityEngine.SceneManagement.SceneManager;
public sealed partial class SharedBoss {
 bool progress,peerProgress,confirmProgress,worldPage,wasBench;
 int multiplier=100,arrival,otherArrival=-1;
 float burst,otherBurst;
 string savePartner="";
 static readonly string[] flags=("hasDash canDash hasWalljump canWallJump hasSuperDash canSuperDash hasShadowDash canShadowDash hasAcidArmour hasDoubleJump hasDreamNail hasDreamGate hasNailArt hasCyclone hasDashSlash hasUpwardSlash hasAllNailArts hasSpell "+
 "falseKnightDefeated falseKnightDreamDefeated mawlekDefeated giantBuzzerDefeated giantFlyDefeated blocker1Defeated blocker2Defeated hornet1Defeated collectorDefeated hornetOutskirtsDefeated mageLordDreamDefeated infectedKnightDreamDefeated whiteDefenderDefeated greyPrinceDefeated megaMossChargerDefeated defeatedDoubleBlockers defeatedMegaJelly defeatedMantisLords mageLordDefeated defeatedDungDefender flukeMotherDefeated defeatedMegaBeamMiner defeatedMegaBeamMiner2 duskKnightDefeated defeatedNightmareGrimm killedHiveKnight killedMimicSpider killedTraitorLord killedInfectedKnight killedHornet killedGrimm killedNightmareGrimm killedMantisLord "+
 "jijiDoorUnlocked gladeDoorOpened menderDoorOpened falseKnightWallBroken openedMageDoor openedMageDoor_v2 ruins1_5_tripleDoor openedCityGate bathHouseOpened city2_sewerDoor openedLoveDoor waterwaysGate openedWaterwaysManhole dungDefenderWallBroken abyssGateOpened blueVineDoor openedBlackEggPath openedBlackEggDoor bossDoorCageUnlocked blueRoomDoorUnlocked finalBossDoorUnlocked").Split(' ');
 static readonly string[] spells={"fireballLevel","quakeLevel","screamLevel"};
 static readonly System.Reflection.FieldInfo[] fields=Array.ConvertAll(flags,n=>typeof(PlayerData).GetField(n));
 string SaveBits(PlayerData p){
    if(!progress)return "-";
    byte[] bits=new byte[(flags.Length+7)/8+3];
    for(int i=0;i<fields.Length;i++)if(fields[i]?.FieldType==typeof(bool)&&(bool)fields[i].GetValue(p))bits[i/8]|=(byte)(1<<(i%8));
    for(int i=0;i<3;i++)bits[bits.Length-3+i]=(byte)Mathf.Clamp(p.GetInt(spells[i]),0,2);
    return Convert.ToBase64String(bits);
 }
 void WorldStatus(string[] a){
    var p=PlayerData.instance;if(p==null)return;
    if(savePartner!=a[0]){savePartner=a[0];otherArrival=-1;wasBench=false;}
    bool rest=a[18]=="1";
    if(rest&&!wasBench&&a[1]==Scenes.GetActiveScene().name&&p.health>0&&p.health<p.maxHealth&&down==0&&!InBossRoom()&&HeroController.instance&&!HeroController.instance.cState.dead){
        HeroController.instance.AddHealth(p.maxHealth-p.health);Tell("Partner rested");
    }
    wasBench=rest;
    if(int.TryParse(a[19],out int id)){
        if(otherArrival>=0&&otherArrival!=id)otherBurst=Time.time+1.4f;
        otherArrival=id;
    }
    peerProgress=a[20]!="-";
    if(!progress||!peerProgress||p.permadeathMode!=0)return;
    byte[] bits;try{bits=Convert.FromBase64String(a[20]);}catch(FormatException){return;}
    if(bits.Length!=(flags.Length+7)/8+3)return;
    for(int i=0;i<fields.Length;i++)if((bits[i/8]&(1<<(i%8)))!=0&&fields[i]?.FieldType==typeof(bool)&&!(bool)fields[i].GetValue(p))fields[i].SetValue(p,true);
    for(int i=0;i<3;i++){int v=bits[bits.Length-3+i];if(v<=2&&p.GetInt(spells[i])<v)p.SetInt(spells[i],v);}
 }
 void Arrival(){arrival++;burst=Time.time+1.4f;sent=0;}
 void Spark(Vector3 pos,float end){
    if(reduce22||Time.time>=end||!Camera.main)return;
    var c=Camera.main.WorldToScreenPoint(pos);float t=(end-Time.time)/1.4f;
    for(int i=0;i<14;i++){
        float a=i*2.4f+t,r=(1-t)*Screen.height*.15f;
        Label(new Rect(c.x+Mathf.Cos(a)*r-12,Screen.height-c.y+Mathf.Sin(a)*r-16,24,32),"*",14+12*t,new Color(.72f,.95f,1,t));
    }
 }
 void ResetWorld(){progress=peerProgress=confirmProgress=worldPage=wasBench=false;otherArrival=-1;savePartner="";}
}
