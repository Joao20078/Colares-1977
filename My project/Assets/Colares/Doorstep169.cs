using System.Collections.Generic;
using UnityEngine;

namespace Colares {
 // One approach per residence. House-local axes also work on the opposite bank of the street.
 public static class Doorstep169 {
  const float HalfWidth=1.3f,Street=-11.6f;
  public static bool Reserved(Transform home,Vector3 point,float radius){
   var p=home.InverseTransformPoint(point);
   return Mathf.Abs(p.x)<HalfWidth+radius&&p.z>Street-radius&&p.z< -2.46f+radius;
  }
  internal static bool Any(Transform[] homes,Vector3 point,float radius){
   foreach(var h in homes)if(Reserved(h,point,radius))return true;
   return false;
  }
  internal static Transform[] Gardens(Transform street){
   var doors=new List<Transform>();
   foreach(Transform h in street)if(h.name.StartsWith("Casa ")&&h.Find("RC06 Interior"))doors.Add(h);
   var homes=doors.ToArray();
   if(homes.Length==0)return homes;
   int moved=0;
   var bank=GameObject.Find("Mata e rio 155");
   var road=GameObject.Find("RC51 Environmental details");
   var path=GameObject.Find("Caminhos 157");
   void Clear(Transform part,bool palm,float radius){
    var p=part.position;
    if(Mathf.Abs(p.x)>25||p.y>2.4f)return;
    foreach(var house in homes){
     if(!Reserved(house,p,radius))continue;
     var local=house.InverseTransformPoint(p);
     float sign=local.x<0?-1:1;
     for(int i=0;i<10;i++){
      var destination=house.TransformPoint(sign*(HalfWidth+radius+.41f+.38f*(i/2))*(i%2==1?-1:1),0,
       Mathf.Clamp(local.z,-9.18f,-7.28f));
      if(Mathf.Abs(destination.z+32)<2.66f||Mathf.Abs(destination.z)<2.4f||
         Any(homes,destination,radius)||!Physics.Raycast(destination+Vector3.up*.64f,Vector3.down,out var hit,
           1.2f,~0,QueryTriggerInteraction.Ignore)||hit.normal.y<.83f||hit.point.y>.22f)continue;
      destination.y=hit.point.y;
      if(palm&&Physics.CheckCapsule(destination+Vector3.up*.42f,destination+Vector3.up*2,.39f,~0,QueryTriggerInteraction.Ignore))continue;
      if(palm)destination.y-=.03f;
      else if(part.name=="Folhagem de margem")destination.y-=.036f;
      else destination.y=p.y;
      int next=part.GetSiblingIndex()+1;
      // World155 places the crown / roadside cap immediately after its support.
      if((palm||part.name=="Weathered roadside post")&&next<part.parent.childCount){
       var pair=part.parent.GetChild(next);
       if(pair.name==(palm?"Folhagem de margem":"Post cap"))pair.position+=destination-p;
      }
      part.position=destination;
      moved++;return;
     }
    }
   }
   if(bank)foreach(Transform t in bank.transform){
    if(t.name=="Açaizeiro")Clear(t,true,1.28f);
    if(t.name=="Folhagem de margem"&&t.position.y<1&&Mathf.Abs(t.position.x)<24&&t.TryGetComponent<MeshRenderer>(out var r)){
     var extent=r.bounds.extents;
     Clear(t,false,Mathf.Max(extent.x,extent.z)+.15f);
    }
   }
   if(road)foreach(Transform t in road.transform)if(t.name=="Weathered roadside post")Clear(t,false,.19f);
   if(path)foreach(Transform patch in path.transform)
    if(patch.name=="Picada da rua"&&patch.gameObject.activeInHierarchy&&Slide(patch,homes))moved++;
   if(moved>0)Physics.SyncTransforms();
   #if UNITY_EDITOR
   Debug.Log($"RC169 acessos={homes.Length} conjuntos realocados={moved}");
   #endif
   return homes;
  }
  // The first road meshes contain entire banana groves, wheel tracks and ground litter.
  // Translate each intact strip along the road, testing just its canopy against the
  // approaches on both sides. No per-frame foliage checks or runtime mesh copies.
  static bool Slide(Transform patch,Transform[] homes){
   var occupied=new HashSet<Vector2Int>();
   foreach(Transform part in patch){
    if(!part.name.Contains("Dossel")||!part.TryGetComponent<MeshFilter>(out var filter))continue;
    var mesh=filter.sharedMesh;
    if(!mesh||!mesh.isReadable)continue;
    foreach(var v in mesh.vertices){
     var p=part.TransformPoint(v);
     if(p.y<.09f||p.y>2.86f)continue;
     occupied.Add(new Vector2Int(p.x<0?-1:1,Mathf.RoundToInt(p.z*5)));
    }
   }
   float best=0;int score=int.MaxValue;
   for(int j=0;j<=100;j++){
    int conflicts=0;
    float dz=(j%2==1?-1:1)*((j+1)/2)*.2f;
    foreach(var cell in occupied){
     float at=cell.y*.2f+dz;
     if(Mathf.Abs(at)<2.15f||Mathf.Abs(at+32)<2.42f)conflicts+=8;
     else foreach(var home in homes){
      var p=home.position;
      if(p.x*cell.x>0&&Mathf.Abs(p.z-at)<HalfWidth+.31f){conflicts++;break;}
     }
     if(conflicts>=score)break;
    }
    if(conflicts<score){best=dz;score=conflicts;}
    if(score==0)break;
   }
   if(best==0)return false;
   patch.position+=Vector3.forward*best;
   return true;
  }
 }
}
