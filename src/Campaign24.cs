using System;
using System.IO;
using System.Linq;
using UnityEngine;

// A campaign has its own persistent identity on each PC. Only a mutual
// invitation binds the two identities. Room codes may change between sessions.
public sealed partial class SharedBoss {
    string local24="",bound24="",peer24="",offer24="",remoteOffer24="",status24="";
    bool active24,dirty24,protecting24;
    float next24,due24,heartbeat24,seen24;
    string last24="";
    static readonly string[] milestones24=(
        "hasDash canDash hasWalljump canWallJump hasSuperDash canSuperDash hasShadowDash canShadowDash hasAcidArmour hasDoubleJump hasDreamNail hasDreamGate hasNailArt hasCyclone hasDashSlash hasUpwardSlash hasAllNailArts hasSpell hasKingsBrand "+
        "falseKnightDefeated falseKnightDreamDefeated mawlekDefeated giantBuzzerDefeated giantFlyDefeated blocker1Defeated blocker2Defeated hornet1Defeated collectorDefeated hornetOutskirtsDefeated mageLordDreamDefeated infectedKnightDreamDefeated whiteDefenderDefeated greyPrinceDefeated megaMossChargerDefeated defeatedDoubleBlockers defeatedMegaJelly defeatedMantisLords mageLordDefeated defeatedDungDefender flukeMotherDefeated defeatedMegaBeamMiner defeatedMegaBeamMiner2 duskKnightDefeated "+
        "lurienDefeated hegemolDefeated monomonDefeated "+
        "jijiDoorUnlocked gladeDoorOpened menderDoorOpened falseKnightWallBroken openedMageDoor openedMageDoor_v2 ruins1_5_tripleDoor openedCityGate bathHouseOpened city2_sewerDoor openedLoveDoor waterwaysGate openedWaterwaysManhole dungDefenderWallBroken abyssGateOpened blueVineDoor openedBlackEggPath openedBlackEggDoor bossDoorCageUnlocked blueRoomDoorUnlocked finalBossDoorUnlocked "+
        "deepnest26b_switch whitePalace05_lever openedTramLower openedTramRestingGrounds tramOpenedDeepnest tramOpenedCrossroads mineLiftOpened crossroadsMawlekWall deepnestWall cityBridge1 cityBridge2 cityLift1 cityLift2 bathHouseWall brokeMinersWall restingGroundsCryptWall outskirtsWall openedRestingGrounds02 openedGardensStagStation "+
        "openedTown openedTownBuilding openedCrossroads openedGreenpath openedRuins1 openedRuins2 openedFungalWastes openedRoyalGardens openedRestingGrounds openedDeepnest openedStagNest openedHiddenStation "+
        "openedMapperShop openedSlyShop openedPalaceGrounds metStag metRelicDealer metRelicDealerShop metIselda metSlyShop metNailsmith metNailmasterMato metNailmasterSheo metNailmasterOro metLegEater metHunter "+
        "visitedDirtmouth visitedCrossroads visitedGreenpath visitedFungus visitedHive visitedRuins visitedMines visitedRoyalGardens visitedFogCanyon visitedDeepnest visitedRestingGrounds visitedWaterways visitedAbyss visitedOutskirts visitedWhitePalace visitedCliffs visitedAbyssLower visitedGodhome visitedMines10"
    ).Split(' ').Concat(encounters28).ToArray();
    static readonly string[] ranks24={"fireballLevel","quakeLevel","screamLevel","guardiansDefeated","stationsOpened"};
    static readonly int[] max24={2,2,2,3,20};
    static bool Identity24(string id)=>Guid.TryParseExact(id,"N",out _);
    string PairPath24(int slot)=>Path.Combine(Folder22(slot),"partners");
    void Stop24(){
        ClearOffers28();
        active24=protecting24=false;peer24=offer24=remoteOffer24=last24="";
        status24="Link both campaigns to merge unlocks";
    }
    void Load24(int slot){
        Clear29();slot29=slot;trial29=slot>0&&File.Exists(Path.Combine(Folder22(slot),"trial"));
        pausedLink24=false;Stop24();local24=bound24="";dirty24=false;due24=Now+30;
        if(slot<1||slot>4||!File.Exists(Name22(slot)))return;
        try{
            string path=PairPath24(slot);
            if(!File.Exists(path))File.WriteAllText(path,Guid.NewGuid().ToString("N"));
            var ids=File.ReadAllLines(path);
            if(ids.Length<1||!Identity24(ids[0])||ids.Length>2||ids.Length==2&&!Identity24(ids[1]))return;
            local24=ids[0];if(ids.Length==2)bound24=ids[1];
        }catch(IOException e){LogError(e.Message);}
    }
    bool Safe24=>HeroController.instance&&PlayerData.instance!=null&&PlayerData.instance.permadeathMode==0&&
        !PlayerData.instance.bossRushMode&&!HeroController.instance.cState.dead&&!HeroController.instance.cState.hazardDeath&&
        down==0&&!InBossRoom()&&!travelStarted&&destination==""&&!copying22;
    bool Eligible24=>!trial29&&local24!=""&&Campaign22&&Fresh&&version22==GetVersion()&&PlayerData.instance!=null&&PlayerData.instance.permadeathMode==0;
    string Snapshot24(){
        var data=new byte[(milestones24.Length+7)/8+ranks24.Length];
        var p=PlayerData.instance;
        for(int i=0;i<milestones24.Length;i++)if(p.GetBool(milestones24[i]))data[i/8]|=(byte)(1<<(i%8));
        for(int i=0;i<ranks24.Length;i++)data[data.Length-ranks24.Length+i]=(byte)Mathf.Clamp(p.GetInt(ranks24[i]),0,max24[i]);
        return Convert.ToBase64String(data);
    }
    void Merge24(string encoded){
        if(!Safe24)return;
        byte[] data;
        try{data=Convert.FromBase64String(encoded);}catch(FormatException){return;}
        if(data.Length!=(milestones24.Length+7)/8+ranks24.Length)return;
        int offset=data.Length-ranks24.Length;
        for(int i=0;i<ranks24.Length;i++)if(data[offset+i]>max24[i])return;
        var p=PlayerData.instance;
        bool changed=false;
        for(int i=0;i<milestones24.Length;i++){
            string key=milestones24[i];
            if(Skip28(p,key)||(data[i/8]&(1<<(i%8)))==0||p.GetBool(key))continue;
            p.SetBool(key,true);changed=true;
        }
        for(int i=0;i<ranks24.Length;i++){
            int v=data[offset+i];
            if(i==3)v=Math.Max(v,(p.lurienDefeated?1:0)+(p.hegemolDefeated?1:0)+(p.monomonDefeated?1:0));
            if(v>p.GetInt(ranks24[i])){p.SetInt(ranks24[i],v);changed=true;}
        }
        if(changed){dirty24=true;due24=Mathf.Min(due24,Now+3);Tell("Campaign updated - revisit rooms to refresh");}
    }
    void Link24(){
        if(offer24!=""||active24||protecting24){pausedLink24=true;All19("camp24|"+local24+"|-|-");Stop24();return;}
        if(!Eligible24||!Safe24||!Same||peer24==""||Now-seen24>4){Tell("Meet in one room on matching campaign builds");return;}
        if(bound24!=""&&peer24!=bound24){Tell("Different partner - use a separate campaign");return;}
        pausedLink24=false;string id=local24,other=peer24;
        protecting24=true;status24="Saving before merge";
        string stamp=Stamp24();
        Backup22(stamp,()=>{
            if(!protecting24||id!=local24||other!=peer24||!Eligible24)return;
            protecting24=false;offer24=other;status24="Waiting for partner to link";next24=0;
        });
    }
    void Receive24(string[] a){
        if(!Eligible24||a.Length!=5||!Identity24(a[2])||a[2]==local24)return;
        if(bound24!=""&&a[2]!=bound24){Stop24();status24="Different campaign partner";return;}
        if(peer24!=""&&peer24!=a[2])Stop24();
        peer24=a[2];seen24=Now;remoteOffer24=a[3];
        if(offer24!=peer24||remoteOffer24!=local24){
            if(active24)Stop24();
            return;
        }
        if(!active24){
            if(!Same||(!Safe24&&bound24==""))return;
            if(bound24==""){
                try{File.AppendAllText(PairPath24(Current22),Environment.NewLine+peer24);bound24=peer24;}
                catch(IOException e){LogError(e.Message);Stop24();return;}
            }
            active24=true;allowBackup22=true;status24="Linked - automatic checkpoints";last24="";progress=share22=false;
        }
        if(a[4]!="-")Merge24(a[4]);
    }
    static string Stamp24()=>DateTime.UtcNow.ToString("yyyyMMddHHmmssfff",System.Globalization.CultureInfo.InvariantCulture);
    void Tick24(){
        if(local24==""||Now<next24)return;
        next24=Now+.75f;
        if(!Eligible24||Now-seen24>6&&peer24!=""){Stop24();return;}
        // Re-establish consent only for an already bound pair during a boss.
        // Merge24 and checkpoint writes still require Safe24.
        if(!pausedLink24&&!active24&&!protecting24&&bound24!=""&&peer24==bound24&&Same&&
           Now-seen24<3&&!Safe24&&InBossRoom())offer24=peer24;
        if(!pausedLink24&&!active24&&!protecting24&&offer24==""&&bound24!=""&&bound24==peer24&&Now-seen24<3&&Safe24&&Same&&Now>=retryLink24){retryLink24=Now+8;Link24();}
        if(protecting24&&!copying22){protecting24=false;status24="Backup failed - sync paused";}
        string state=active24&&Safe24?Snapshot24():"-";
        All19("camp24|"+local24+"|"+(offer24==""?"-":offer24)+"|"+state);
        if(!active24||state=="-")return;
        if(state!=last24){last24=state;dirty24=true;due24=Mathf.Min(due24,Now+4);}
        if(Now<due24||GameManager.instance.IsGamePaused()||Time.timeScale==0)return;
        due24=Now+60;
        if(Hosting&&Same)Checkpoint22();
        else if(!Same||dirty24&&Now-heartbeat24>12)Backup22(Stamp24());
    }
    bool pausedLink24,leaving24;
    float retryLink24;
    System.Collections.IEnumerator Leave24(On.UIManager.orig_ReturnToMainMenu original,UIManager ui){
        starterSlot32=0;
        if(leaving24)yield break;
        leaving24=true;
        try{
            if(Campaign22&&local24!=""&&bound24!=""){
                float limit=Time.realtimeSinceStartup+5;
                while(copying22&&Time.realtimeSinceStartup<limit)yield return null;
                if(Safe24){
                    string stamp=Stamp24();
                    bool paired=active24&&Eligible24;
                    Tell("Saving journey...");
                    if(paired)SocialSend("leave24|"+stamp+"|"+local24);
                    Backup22(stamp);
                    while(Time.realtimeSinceStartup<limit&&(copying22||
                        paired&&Fresh&&theirCheckpoint22!=stamp))yield return null;
                    Log("Exit checkpoint "+stamp+" local="+(checkpoint22==stamp)+" partner="+(theirCheckpoint22==stamp));
                }
            }
            yield return original(ui);
        }finally{leaving24=false;}
    }
}
