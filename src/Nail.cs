using UnityEngine;
using System.Collections.Generic;
public sealed partial class SharedBoss {
 sealed class NailTint {
 GameObject owner;Transform attacks;
 readonly List<tk2dSprite> sprites=new List<tk2dSprite>();
 readonly Dictionary<tk2dSprite,Color> originals=new Dictionary<tk2dSprite,Color>();
 readonly List<tk2dSprite> scan=new List<tk2dSprite>();
 float refresh;int count;
 public void Paint(GameObject root,int id,int rgb,bool cycle){
 if(root!=owner||!root||id==0){
 foreach(var item in originals)if(item.Key){var c=item.Value;c.a=item.Key.color.a;item.Key.color=c;}
 originals.Clear();sprites.Clear();owner=null;attacks=null;
 if(!root||id==0)return;
 }
 if(!owner){owner=root;refresh=0;}
 if(!attacks||Time.unscaledTime>=refresh||attacks.childCount!=count){
 refresh=Time.unscaledTime+.25f;
 if(!attacks)attacks=root.transform.Find("Attacks");
 count=attacks?attacks.childCount:0;scan.Clear();(attacks?attacks:root.transform).GetComponentsInChildren<tk2dSprite>(true,scan);
 sprites.Clear();
 foreach(var sp in scan)if(sp&&sp.name.IndexOf("slash",System.StringComparison.OrdinalIgnoreCase)>=0)sprites.Add(sp);
 }
 foreach(var sp in sprites){
 if(!sp||!sp.gameObject.activeInHierarchy)continue;
 var old=sp.color;if(!originals.ContainsKey(sp))originals[sp]=old;
 var c=id==1?new Color(.25f,.82f,1):id==2?new Color(1,.27f,.53f):new Color(1,.65f,.14f);
 if(id==4){
 c=Color23(rgb);
 if(cycle)c=Color.Lerp(c,new Color(c.b,c.r,c.g),Mathf.PingPong((float)(System.DateTime.UtcNow.TimeOfDay.TotalSeconds%4)*.5f,1));
 }
 c.a=old.a;if(c!=old)sp.color=c;
 }
 }
 }
 readonly NailTint myNail=new NailTint(),peerNail=new NailTint();
 internal void PaintNails(){
 var hero=HeroController.instance;
 myNail.Paint(hero?hero.gameObject:null,custom23?4:blade,rgb23,gradient23&&!reduce22);
 GameObject other=null;
 if(Same&&(peerCustom23||peerBlade!=0))foreach(var player in pipe.ClientApi.ClientManager.Players)
 if(player.IsInLocalScene&&player.Username!=alias&&player.PlayerObject){other=player.PlayerObject;break;}
 peerNail.Paint(other,peerCustom23?4:peerBlade,peerRgb23,peerGradient23&&!reduce22);
 }
}
