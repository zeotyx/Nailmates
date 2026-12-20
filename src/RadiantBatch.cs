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
    readonly Dictionary<DamageHero,bool> localCollider=new Dictionary<DamageHero,bool>();
    void RestoreCollider(DamageHero d){
        if(!d||!localCollider.TryGetValue(d,out bool enabled))return;
        var c=d.GetComponent<Collider2D>();
        if(c)c.enabled=enabled;
        localCollider.Remove(d);
    }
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
                var body=d.GetComponentInParent<Rigidbody2D>();
                var v=body?body.velocity:Vector2.zero;
                w.Write(id);
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(pos.x*128),-32768,32767));
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(pos.y*128),-32768,32767));
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v.x*128),-12799,12799));
                w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v.y*128),-12799,12799));
                // The top bit carries the collider flag without adding a packet byte.
                var collider=d.GetComponent<Collider2D>();
                int angle=Mathf.RoundToInt(d.transform.eulerAngles.z*80);
                w.Write((ushort)(angle|((collider&&collider.enabled)?32768:0)));
            }
            bool changed=!nailIds.SetEquals(ids);
            if(!changed&&ids.Count==0&&Now<nailRefresh)return;
            nailIds.Clear();nailIds.UnionWith(ids);
            nailRefresh=Now+.5f;
            server.BroadcastInScene("volley",Convert.ToBase64String(bytes.ToArray()),Room22,new byte[0],changed||Now<force22);
        }
    }
    void ReadNails(string message){
        if(Hosting||!projectiles||!Same||Room22!="GG_Radiance"||bosses.Count==0||message==null||message.Length>1820)return;
        byte[] bytes;
        try{bytes=Convert.FromBase64String(message);}catch(FormatException){return;}
        if(bytes.Length<16||(bytes.Length-16)%14!=0||bytes.Length>16+96*14)return;
        using(var r=new BinaryReader(new MemoryStream(bytes))){
            long serial=r.ReadInt64(),stamp=r.ReadInt64();
            if(serial<=nailSerial||stamp<=0)return;
            nailSerial=serial;
            var ids=new HashSet<int>();
            for(int offset=16;offset<bytes.Length;offset+=14){
                int id=r.ReadInt32();
                ids.Add(id);
                float x=r.ReadInt16()/128f,y=r.ReadInt16()/128f,vx=r.ReadInt16()/128f,vy=r.ReadInt16()/128f,angleBits=r.ReadUInt16();
                float angle=((int)angleBits&32767)/80f;
                Hazard(string.Format(inv,"GG_Radiance|{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}",id,serial,x,y,NailName,vx,vy,angle,stamp));
                string key="haz"+id;
                if(hazards.TryGetValue(key,out var native)&&native){
                    var collider=native.GetComponent<Collider2D>();
                    if(collider){
                        if(!localCollider.ContainsKey(native))localCollider[native]=collider.enabled;
                        collider.enabled=angleBits>=32768;
                    }
                }else if(replicas.TryGetValue(key,out var replica)&&replica){
                    var collider=replica.GetComponent<Collider2D>();
                    if(collider)collider.enabled=angleBits>=32768;
                }
            }
            foreach(int id in nailIds)if(!ids.Contains(id))Hazard("GG_Radiance|"+id+"|"+serial);
            nailIds.Clear();nailIds.UnionWith(ids);
        }
    }
}
