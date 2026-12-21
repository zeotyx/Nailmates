using System;
using UnityEngine;

[Serializable]
public sealed class Claims28 {
    public int relics;
}

public sealed partial class SharedBoss : Modding.ILocalSettings<Claims28> {
    Claims28 claims28=new Claims28();
    public void OnLoadLocal(Claims28 data){claims28=data??new Claims28();Reset28();}
    public Claims28 OnSaveLocal()=>claims28;

    // Conversation checkpoints only. Endings and reward flags stay out of automatic merges.
    static string[] encounters28=>new string[]{
        "metQuirrel","quirrelLeftEggTemple","quirrelLeftStation","quirrelCityEncountered",
        "quirrelMinesEncountered","quirrelMantisEncountered","quirrelSpaEncountered","quirrelArchiveEncountered",
        "tisoEncounteredTown","tisoEncounteredBench","tisoEncounteredLake","tisoEncounteredColosseum",
        "brettaSeenBench","brettaSeenBed","brettaSeenBenchDiary","brettaSeenBedDiary"
    };
    static bool Skip28(PlayerData p,string key){
        if(key.StartsWith("quirrel",StringComparison.Ordinal))return p.quirrelEpilogueCompleted;
        if(key.StartsWith("tiso",StringComparison.Ordinal))return p.tisoDead;
        if(key.StartsWith("bretta",StringComparison.Ordinal))return !p.brettaRescued||p.brettaLeftTown;
        return false;
    }
    static readonly string[] gifts28={"Wanderer's Journal","Hallownest Seal","King's Idol","Arcane Egg"};
    int relic28,incoming28=-1;
    string choice28="",invite28="",pending28="",sentGift28="";
    float expires28,giftUntil28;
    bool Linked28=>active24&&Eligible24&&bound24==peer24&&Identity24(peer24)&&Same&&Safe24;
    void ClearOffers28(){
        choice28=invite28=pending28=sentGift28="";incoming28=-1;
    }
    void SendCampaign28(string action,string value){
        SocialSend("campaign28|"+local24+"|"+peer24+"|"+action+"|"+value);
    }
    static bool Outcome28(PlayerData p,string side){
        return side=="spare"?p.nailsmithSpared&&!p.nailsmithKilled:
            side=="kill"&&p.nailsmithKilled&&!p.nailsmithSpared;
    }
    static bool CanChoose28(PlayerData p)=>p.nailsmithCliff&&!p.nailsmithKilled&&!p.nailsmithSpared;
    static string Explain28(string side)=>side=="spare"?"Spare the Nailsmith":"Kill the Nailsmith";
    void CampaignRead28(string[] a){
        if(a.Length!=6||!Linked28||a[2]!=peer24||a[3]!=local24)return;
        var p=PlayerData.instance;string op=a[4],value=a[5];
        if(op=="gift"&&int.TryParse(value,out int n)&&n>=0&&n<gifts28.Length){
            if((claims28.relics&(1<<n))!=0){SendCampaign28("claimed",value);return;}
            if(incoming28>=0)return;
            incoming28=n;giftUntil28=Now+45;News27("Gift offered   /   Adventure   /   Gifts");
        }
        if(op=="claimed"&&value==sentGift28&&value!=""){sentGift28="";News27("Partner has claimed this relic");}
        if(op=="cancel"){if(value==invite28)invite28="";if(value==choice28)choice28="";if(value==pending28)pending28="";return;}
        if(value!="kill"&&value!="spare")return;
        if(op=="choice"&&CanChoose28(p)&&invite28==""){
            invite28=value;expires28=Now+45;News27("Nailsmith decision   /   Adventure   /   Story");
        }
        if(op=="agree"&&pending28==value&&Now<expires28&&Outcome28(p,value)){
            SendCampaign28("confirm",value);pending28="";
        }
        if(op=="confirm"&&choice28==value&&Now<expires28&&CanChoose28(p)){
            choice28="";
            p.SetBool(value=="kill"?"nailsmithKilled":"nailsmithSpared",true);
            dirty24=true;due24=Now+2;News27("Nailsmith decision applied   /   Re-enter the room");
        }
    }
    void Gifts28(Func<float,float,float,float,Rect> r,float s){
        bool Row(int i,string text)=>Choice24(r(230,110+i*48,464,44),text,s*.9f);
        void Line(int i,string text)=>Label(r(220,110+i*48,484,44),text,s*17,dyes[1]);
        if(!Linked28){Line(1,"Meet in a linked campaign outside combat");return;}
        var p=PlayerData.instance;
        if(incoming28>=0){
            int id=incoming28;
            Line(0,Them27+" offers a "+gifts28[id]);Line(1,"One claim per relic type in this save");
            if(Row(2,"Accept")&&Linked28&&(claims28.relics&(1<<id))==0){
                string key="trinket"+(id+1);
                int count=p.GetInt(key);
                if(count<0||count>=999){Tell("Cannot carry another relic");return;}
                claims28.relics|=1<<id;
                p.SetInt(key,count+1);p.SetBool("foundTrinket"+(id+1),true);p.SetBool("noTrinket"+(id+1),false);
                incoming28=-1;dirty24=true;due24=Now+2;SendCampaign28("claimed",id.ToString());
                Tell("Received "+gifts28[id]);
            }
            if(Row(3,"Decline"))incoming28=-1;
            return;
        }
        Line(0,"Offer one copy. You keep the original.");
        if(Row(1,gifts28[relic28]+"    >"))relic28=(relic28+1)%gifts28.Length;
        int owned=p.GetInt("trinket"+(relic28+1));Line(2,"You have "+owned);
        if(owned>0&&Row(3,"Offer to "+Them27)){
            sentGift28=relic28.ToString();SendCampaign28("gift",sentGift28);Tell("Offer sent");
        }
        Line(5,"Each partner can claim each type once");
    }
    void Story28(Func<float,float,float,float,Rect> r,float s){
        bool Row(int i,string text)=>Choice24(r(230,110+i*48,464,44),text,s*.9f);
        void Line(int i,string text)=>Label(r(220,110+i*48,484,44),text,s*17,dyes[1]);
        if(!Linked28){Line(1,"Meet in a linked campaign outside combat");return;}
        var p=PlayerData.instance;
        Line(0,"The Nailsmith");
        if(invite28!=""&&CanChoose28(p)){
            Line(1,Explain28(invite28));Line(2,"This ends his quest in your save");
            if(Row(3,"Back up and accept")){
                string side=invite28,partner=peer24;
                Backup22(Stamp24(),()=>{
                    if(!Linked28||partner!=peer24||invite28!=side||Now>=expires28||!CanChoose28(p))return;
                    choice28=side;invite28="";SendCampaign28("agree",side);
                });
            }
            if(Row(4,"Keep my choice separate")){SendCampaign28("cancel",invite28);invite28="";}
            return;
        }
        if(pending28!=""||choice28!=""){
            Line(1,"Waiting for confirmation");
            if(Row(3,"Cancel")){SendCampaign28("cancel",pending28!=""?pending28:choice28);pending28=choice28="";}
            return;
        }
        string outcome=Outcome28(p,"kill")?"kill":Outcome28(p,"spare")?"spare":"";
        if(outcome==""){Line(1,"Your partner can offer a completed outcome");Line(2,"Both saves must have reached the cliff");return;}
        Line(1,Explain28(outcome));Line(2,"Your partner must agree to this ending");
        if(Row(3,"Offer this ending")){pending28=outcome;expires28=Now+45;SendCampaign28("choice",outcome);}
    }
}
