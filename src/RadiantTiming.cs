using System;
using System.Collections.Generic;
using UnityEngine;
public sealed partial class SharedBoss {
    string lastArena="";
    bool workshopFight;
    struct Sample { public long stamp;public Vector2 position,speed; }
    readonly Dictionary<int,Sample> radiantSamples=new Dictionary<int,Sample>();
    Pose RadiantSample(int id,Vector2 point,Vector2 velocity,float angle,long stamp){
        // Use the host sample interval for scripted movement without a rigidbody.
        if(radiantSamples.TryGetValue(id,out var previous)){
            if(stamp<=previous.stamp)return new Pose{pos=previous.position,velocity=previous.speed,angle=angle,time=Time.time,lead=0};
            float dt=(stamp-previous.stamp)*1e-7f;
            if(dt>.009f && dt<.12f){
                Vector2 measured=(point-previous.position)/dt;
                if(measured.sqrMagnitude<3600 && velocity.sqrMagnitude<1){
                    velocity=measured.sqrMagnitude<.01f?Vector2.zero:
                        Vector2.Lerp(previous.speed,measured,Vector2.Dot(previous.speed,measured)<0?1f:.65f);
                }
            }
        }
        radiantSamples[id]=new Sample{position=point,speed=velocity,stamp=stamp};
        float latency=(DateTime.UtcNow.Ticks-stamp)*1e-7f;
        float estimate=Mathf.Clamp(ping*.0005f,.015f,.105f);
        // Ignore clock skew outside a narrow range around half the RTT.
        float tolerance=Mathf.Clamp(.03f-Variation231()*.0003f,.008f,.03f);
        if(latency<0||Mathf.Abs(latency-estimate)>tolerance)latency=estimate;
        return new Pose{pos=point,velocity=velocity,angle=angle,time=Time.time,
                        lead=Mathf.Clamp(latency,0,.11f)*Time.timeScale};
    }
}
