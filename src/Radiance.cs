using UnityEngine;
public sealed partial class SharedBoss {
    // Use the encounter's own thresholds and Check states. They also run
    // the arena events that a direct change to the next idle would skip.
    static readonly string[] RadThreshold={"P2 Spike Waves","P3 A1 Rage","P4 Stun1","P5 Acend"};
    float nextRadCheck;
    void CheckRadiance(HealthManager h,PlayMakerFSM f){
        if(Room22!="GG_Radiance"||!Hosting||!Same||f.FsmName!="Phase Control"||Now<nextRadCheck||h.hp<=0)return;
        for(int i=1;i<=4;i++){
            if(f.ActiveStateName!="Idle "+i)continue;
            var threshold=f.FsmVariables.FindFsmInt(RadThreshold[i-1]);
            if(threshold==null||threshold.Value<=0||h.hp>threshold.Value||f.Fsm.GetState("Check "+i)==null)return;
            nextRadCheck=Now+.5f;
            f.SetState("Check "+i);
            return;
        }
    }
}
