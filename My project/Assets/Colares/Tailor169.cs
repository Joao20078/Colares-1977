using System.Collections.Generic;
using UnityEngine;

namespace Colares {
 public static class Tailor169 {
  const string Library="Colares/Oficina169";
  static Material paint;
  static readonly Dictionary<string,Mesh> pieces=new();
  static readonly string[] features={"Rosto158-","Expressao158-","Labio158-","Penteado158-","Olhar158-"};
  static bool Ready(){
   if(paint)return true;
   paint=Resources.Load<Material>(Library);
   if(!paint)return false;
   pieces.Clear();
   foreach(var item in Resources.LoadAll<Mesh>(Library))pieces.Add(item.name,item);
   return true;
  }
  static Transform Place(Transform parent,string key,Vector3 local=default){
   var t=new GameObject(key).transform;
   t.SetParent(parent,false);t.localPosition=local;
   t.gameObject.AddComponent<MeshFilter>().sharedMesh=pieces[key];
   t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=paint;
   return t;
  }
  public static void Shoulders(VillageResident10 actor,int id){
   foreach(var joint in new[]{actor.leftArm,actor.rightArm}){
    var p=joint.localPosition;
    p.x=Mathf.Sign(p.x)*(id==6?.195f:.209f);
    joint.localPosition=p;
   }
  }
  static Transform Foot(Transform knee){
   var joint=knee.Find("Tornozelo");
   if(joint)return joint;
   joint=new GameObject("Tornozelo").transform;
   joint.SetParent(knee,false);joint.localPosition=new(0,-.352f,0);
   return joint;
  }
  // Use the same pivots, work props and conversation drivers as the original cast.
  public static void Fit(ResidentAnimation14 rig,int id){
   var actor=rig.resident;
   if(id is not (6 or 7)||!rig.head||!rig.torso||!actor.leftArm||!actor.rightArm||
      !rig.leftKnee||!rig.rightKnee||!rig.leftElbow||!rig.rightElbow||!actor.leftLeg||!actor.rightLeg||
      rig.head.Find("Rosto158-"+id)||!Ready())return;
   if(!pieces.TryGetValue("Corpo158-"+id,out var suit)||suit.bindposeCount!=12||
      (id==6&&!pieces.ContainsKey("Saia158-6")))return;
   foreach(var prefix in features)if(!pieces.ContainsKey(prefix+id))return;
   foreach(var item in actor.GetComponentsInChildren<Renderer>(true))
    if(item is MeshRenderer or SkinnedMeshRenderer)item.enabled=false;
   Shoulders(actor,id);
   var root=actor.transform;
   var body=new GameObject(suit.name).AddComponent<SkinnedMeshRenderer>();
   body.transform.SetParent(root,false);
   body.bones=new[]{rig.torso,actor.leftArm,actor.rightArm,rig.leftElbow,rig.rightElbow,
    actor.leftLeg,actor.rightLeg,rig.leftKnee,rig.rightKnee,rig.head,Foot(rig.leftKnee),Foot(rig.rightKnee)};
   body.rootBone=root;body.quality=SkinQuality.Bone2;
   body.sharedMesh=suit;body.sharedMaterial=paint;
   body.localBounds=new Bounds(new(0,.96f,.12f),new(2.2f,2.16f,2.14f));
   if(id==6){
    var old=rig.torso.Find("Saia de algodão");
    if(old)old.name="Saia anterior";
    Place(rig.torso,"Saia158-6").name="Saia de algodão";
   }
   foreach(var prefix in features)Place(rig.head,prefix+id,prefix=="Olhar158-"?Vector3.up*.016f:default);
  }

  public static void Porch(Transform home,int id,int side){
   if(!Ready()||home.Find("Recortes de madeira"))return;
   int pattern=id%3;
   if(!pieces.ContainsKey("Folha-"+pattern))return;
   foreach(var hinge in home.GetComponentsInChildren<HouseDoor91>()){
    if(!hinge.transform.Find("Door"))continue;
    foreach(Transform part in hinge.transform){
     if((part.name.StartsWith("Porta155-")||part.name=="Handle")&&part.TryGetComponent<Renderer>(out var r))r.enabled=false;
    }
    Place(hinge.transform,"Folha-"+pattern);
    break;
   }
   Place(home,"Beiral-"+pattern).name="Recortes de madeira";
   foreach(int s in new[]{-1,1})Place(home,"Peitoril-"+pattern,new Vector3(s*2.1f,1.511f,-3.123f));
   var table=home.Find("RC06 Interior/Dining table");
   if(table&&pieces.ContainsKey("Mesa-"+pattern))Place(table,"Mesa-"+pattern);
   for(int j=home.childCount-1;j>=0;j--){
    var fence=home.GetChild(j);
    if(fence.name!="Cerca de frente")continue;
    var at=fence.localPosition;
    int type=Mathf.Clamp(Mathf.RoundToInt((Mathf.Abs(at.x)-2.93f)/.37f),0,2);
    if(pieces.ContainsKey("Mourões-"+type))Place(home,"Mourões-"+type,new Vector3(at.x,0,at.z+.01f));
   }
   Place(home,"Pano-"+(id/2%3),new Vector3(side*2.11f,1.561f,-4.964f));
  }
 }
}
