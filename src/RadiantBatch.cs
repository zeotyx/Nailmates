using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class SharedBoss {
    // All nails in a volley share one timestamp and one delivery decision.
    const string NailName="Radiant Nail(Clone)";
    readonly HashSet<int> nailIds=new HashSet<int>();
    long nailSerial;
    float nailRefresh;
    void SendNails(long stamp){
        var ids=new HashSet<int>();
        using(var bytes=new MemoryStream())
        using(var w=new BinaryWriter(bytes)){
            w.Write(++sequence);w.Write(stamp);
            foreach(var d in available){
                if(!d||d.name!=NailName)continue;
                int id=d.GetInstanceID();
                ids.Add(id);
                Vector2 pos=d.transform.position;
                w.Write(id);
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(pos.x*128),-32768,32767));
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(pos.y*128),-32768,32767));
                // The top bit carries the collider flag without adding a packet byte.
                var collider=d.GetComponent<Collider2D>();
                int angle=Mathf.RoundToInt(d.transform.eulerAngles.z*80);
                w.Write((ushort)(angle|((collider&&collider.enabled)?32768:0)));
            }
            bool changed=!nailIds.SetEquals(ids);
            if(!changed&&ids.Count==0&&Now<nailRefresh)return;
            nailIds.Clear();nailIds.UnionWith(ids);
            nailRefresh=Now+.5f;
            var payload=bytes.ToArray();
            QueueVolley(payload,true);
            server.BroadcastInScene("volley23",Convert.ToBase64String(payload),Room22,new byte[0],changed||Now<force22);
        }
    }
    void ReadNails(string message){
        if(Hosting||!sync||version22!=GetVersion()||!projectiles||!Same||Room22!="GG_Radiance"||bosses.Count==0||message==null||message.Length>1820)return;
        byte[] bytes;
        try{bytes=Convert.FromBase64String(message);}catch(FormatException){return;}
        if(bytes.Length<16||(bytes.Length-16)%10!=0||bytes.Length>16+96*10)return;
        QueueVolley(bytes,false);
    }

    struct NailFrame {
        public Vector2 pos;
        public float angle;
        public bool hit;
    }
    class Volley : Dictionary<int,NailFrame> { public long stamp; }
    readonly List<Volley> volleys=new List<Volley>();
    readonly Dictionary<int,string> visibleNails=new Dictionary<int,string>();
    readonly List<int> retired=new List<int>();
    readonly Dictionary<DamageHero,Renderer> masked=new Dictionary<DamageHero,Renderer>();
    const long PlaybackDelay=175*TimeSpan.TicksPerMillisecond;
    long clockBias;
    float lastVolley,searchAfter;
    void MaskNail(DamageHero d){
        if(!masked.ContainsKey(d)){
            var view=d.GetComponentInChildren<MeshRenderer>(true);
            if(!view)return;
            masked[d]=view;
        }
        muted.Add(d);
        d.enabled=false;
        if(masked[d])masked[d].enabled=false;
    }
    void ClearVolley(){
        foreach(var p in masked)if(p.Value)p.Value.enabled=true;
        masked.Clear();
        foreach(var key in visibleNails.Values)Drop(key);
        visibleNails.Clear();volleys.Clear();clockBias=0;searchAfter=0;
    }
    void QueueVolley(byte[] bytes,bool local){
        using(var r=new BinaryReader(new MemoryStream(bytes))){
            long serial=r.ReadInt64(),stamp=r.ReadInt64();
            if(serial<=nailSerial||stamp<=0||stamp>DateTime.MaxValue.Ticks)return;
            long offset=DateTime.UtcNow.Ticks-stamp;
            if(!local && (nailSerial==0||Math.Abs(offset-clockBias)>10000000))
                clockBias=Math.Abs(offset)<2000000?0:offset-(long)(Mathf.Clamp(ping*.5f,0,180)*10000);
            nailSerial=serial;
            var frame=new Volley{stamp=stamp+clockBias};
            for(int i=16;i<bytes.Length;i+=10){
                int id=r.ReadInt32();
                var pos=new Vector2(r.ReadInt16()/128f,r.ReadInt16()/128f);
                int bits=r.ReadUInt16();
                frame[id]=new NailFrame{pos=pos,angle=(bits&32767)/80f,hit=bits>=32768};
            }
            if(volleys.Count>=32)volleys.RemoveAt(0);
            volleys.Add(frame);lastVolley=Now;
        }
    }
    void PresentVolley(){
        if(volleys.Count==0)return;
        if(!sync||!projectiles||Now-lastVolley>1f){ResetHazards();return;}
        if(Time.timeScale==0)return;
        foreach(var p in masked){
            if(p.Value&&p.Value.enabled)p.Value.enabled=false;
            if(p.Key&&p.Key.enabled)p.Key.enabled=false;
        }
        // Hold both visuals and trigger shapes on the same timeline.
        long target=DateTime.UtcNow.Ticks-PlaybackDelay;
        while(volleys.Count>1&&volleys[1].stamp<=target)volleys.RemoveAt(0);
        var a=volleys[0];
        if(a.stamp>target)return;
        var b=volleys.Count>1?volleys[1]:a;
        float t=b==a?0:Mathf.Clamp01((float)(target-a.stamp)/(b.stamp-a.stamp));
        retired.Clear();
        foreach(var p in visibleNails)if(!a.ContainsKey(p.Key)){Drop(p.Value);retired.Add(p.Key);}
        foreach(int id in retired)visibleNails.Remove(id);
        if(a.Count==0)return;
        if((!templates.TryGetValue(NailName,out var src)||!src)&&Now>=searchAfter){
            searchAfter=Now+.5f;
            foreach(var d in Resources.FindObjectsOfTypeAll<DamageHero>())
                if(d&&d.name==NailName){templates[NailName]=d;break;}
        }
        foreach(var p in a){
            if(!visibleNails.TryGetValue(p.Key,out var key))visibleNails[p.Key]=key="haz"+p.Key;
            var f=p.Value;
            if(b.TryGetValue(p.Key,out var next)&&Vector2.SqrMagnitude(next.pos-f.pos)<16){
                f.pos=Vector2.Lerp(f.pos,next.pos,t);
                f.angle=Mathf.LerpAngle(f.angle,next.angle,t);
            }
            Replica(key,NailName,f.pos,f.angle);
            if(replicas.TryGetValue(key,out var go)&&go)go.GetComponent<Collider2D>().enabled=f.hit;
        }
    }
}
