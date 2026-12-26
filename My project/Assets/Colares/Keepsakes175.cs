using System.Collections.Generic;
using UnityEngine;

namespace Colares {
 // Geometry is baked once. A house keeps its original anchors, station and save paths.
 public sealed class Keepsakes175 : ScriptableObject {
  public Material stain;
  public Material[] paper;
  public Mesh[] rooms,porches;
  public Mesh frame,photo,shroud,strap,collar,dial,face;
  static Keepsakes175 stock;
  internal static Keepsakes175 Stock=>stock?stock:stock=Resources.Load<Keepsakes175>("Colares/Memorias175");

  internal Transform Mount(Transform parent,Mesh mesh,Vector3 at=default,Material finish=null,bool held=false){
   var t=new GameObject(mesh.name).transform;
   t.SetParent(parent,false);t.localPosition=at;
   int layer=held?parent.gameObject.layer:LayerMask.NameToLayer("Detalhes da vila");
   if(layer>=0)t.gameObject.layer=layer;
   t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
   var r=t.gameObject.AddComponent<MeshRenderer>();
   r.sharedMaterial=finish?finish:stain;
   r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   return t;
  }

  // Negative values are already vacant on arrival. A resident is never
  // forcibly evicted, and a player's switch or open door is never reset.
  static readonly int[] absence={0,10,12,0,0,8,0,14,-1,0,12,-2,10,8};
  internal sealed class Street {
   struct House {
    internal int number;
    internal Transform frame,radio;
    internal GameObject cover;
    internal Light bulb;
   }
   readonly List<House> homes=new(13);
   int stage=-1,slot=-2,turned;
   internal Transform RoomPhoto(Vector3 eye,out int number){
    number=-1;
    foreach(var h in homes){
     if(!h.frame)continue;
     var room=h.frame.parent.parent;
     var p=room.InverseTransformPoint(eye);
     if(Mathf.Abs(p.x)>3.65f||Mathf.Abs(p.z)>3.6f||Mathf.Abs(p.y)>4)continue;
     number=h.number;
     return h.frame;
    }
    return null;
   }
   internal void Dress(Keepsakes175 stock,Transform room){
    if(!int.TryParse(room.parent.name.Substring(5),out int id)||id<0||id>=absence.Length||!stock.rooms[id])return;
    var root=room.Find("Enxoval da casa");
    if(!root||root.Find(stock.rooms[id].name))return;
    var original=root.Find("Gravura do rio");
    if(!original)return;
    var hang=stock.Mount(root,stock.frame,original.localPosition);
    stock.Mount(hang,stock.photo,default,stock.paper[id]);
    original.gameObject.SetActive(false);
    stock.Mount(root,stock.rooms[id]);
    var radio=room.Find("Period radio");
    if(radio)stock.Mount(radio,stock.dial);
    // Joinery159 weaves the actual top of the quilt at 0.60–0.62 m.
    // Allow for 9 mm of variation across the new sheet's folds.
    var cover=stock.Mount(root,stock.shroud,new(-2.35f,.056f,1.28f));
    cover.gameObject.SetActive(false);
    homes.Add(new House{number=id,frame=hang,radio=radio,cover=cover.gameObject,
     bulb=room.Find("Interior lamp")?.GetComponent<Light>()});
   }
   internal void Advance(Investigation11 story,Camera eye){
    int count=story&&!Menu16.FreeExploration?story.Pace:0;
    int mark=Campaign163.Active<0?0:Campaign163.GetInt(AnomalyDirector.Tilted);
    if(stage==count&&slot==Campaign163.Active&&turned==mark)return;
    turned=mark;
    foreach(var h in homes){
     int threshold=absence[h.number];
     bool empty=threshold!=0&&count>=threshold;
     if(!h.frame)continue;
     h.frame.localRotation=Quaternion.Euler(mark==h.number+1?-26:empty?(h.number%2==0?-11:8):h.number%3-1,0,0);
     h.cover.SetActive(empty);
     if(h.bulb&&threshold!=0)h.bulb.enabled=!empty;
     if(stage>=0&&slot==Campaign163.Active&&stage<threshold&&empty&&eye&&h.radio&&
       (eye.transform.position-h.radio.position).sqrMagnitude<81){
      AmbientSound130.Play(AmbientSound130.Cue.Static,AmbientSound130.Bus.Fenomenos,h.radio.position,.27f,true,.79f);
     }
    }
    stage=count;slot=Campaign163.Active;
   }
   internal int Portrait(Camera eye){
    if(!eye)return -1;
    var lens=eye.transform;
    foreach(var home in homes){
     if(!home.frame)continue;
     var ray=home.frame.TransformPoint(.06f,0,0)-lens.position;
     float range=ray.magnitude;
     if(range<.56f||range>3.5f||Vector3.Dot(lens.forward,ray/range)<.981f||
        Vector3.Dot(home.frame.right,ray/range)>-.49f)continue;
     if(!Physics.Raycast(lens.position,ray/range,range-.09f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
      return home.number;
    }
    return -1;
   }
  }
 }
}
