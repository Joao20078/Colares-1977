using UnityEngine;
namespace Colares {
public static class InteractionFocus120 {
 // A downward ray can enter Miguel's capsule below the eyes. Keep the nearest
 // real obstacle, including thin cabinet doors, without changing global physics layers.
 static readonly RaycastHit[] sightHits=new RaycastHit[24];
 internal static bool Sight(Vector3 from,Vector3 dir,out RaycastHit hit,float range){
  if(!Physics.Raycast(from,dir,out hit,range,~0,QueryTriggerInteraction.Ignore))return false;
  if(!hit.collider.GetComponentInParent<FoundationPlayer>())return true;
  int count=Physics.RaycastNonAlloc(from,dir,sightHits,range,~0,QueryTriggerInteraction.Ignore);
  if(count==sightHits.Length)return true;
  hit=default;
  float best=float.PositiveInfinity;
  for(int i=0;i<count;i++){
   var candidate=sightHits[i];
   if(candidate.distance>=best||candidate.collider.GetComponentInParent<FoundationPlayer>())continue;
   best=candidate.distance;hit=candidate;
  }
  return hit.collider!=null;
 }
 // Compare paper centres by apparent miss, then distance. A single unobstructed
 // segment is required even for papers with no collider and for already-read notes.
 internal static int Paper(Camera view,Transform[] set,int length,System.Func<int,bool> skip,
     System.Func<int,Transform> item,ref float best){
  if(!view)return -1;
  var from=view.transform.position;var aim=view.transform.forward;int result=-1;
  for(int i=0;i<length;i++){
   if(skip!=null&&skip(i))continue;
   var t=set==null?item(i):set[i];
   if(!t)continue;
   var offset=t.position-from;
   if(offset.sqrMagnitude>3.16f*3.16f||!t.gameObject.activeInHierarchy)continue;
   // Sample the printed face, above the centre of the old paper prefab.
   var delta=offset+t.up*.009f;
   float square=delta.sqrMagnitude;
   if(square>3.15f*3.15f||square<.0001f)continue;
   float along=Vector3.Dot(aim,delta);
   if(along<=0)continue;
   float miss=Mathf.Sqrt(Mathf.Max(0,square-along*along));
   float radius=Mathf.Min(.515f,.133f+.224f*along);
   if(miss>radius)continue;
   float distance=Mathf.Sqrt(square);
   float rank=miss/radius+.026f*distance;
   if(rank>=best)continue;
   if(Sight(from,delta/distance,out var obstruction,distance-.004f)&&
      !obstruction.collider.transform.IsChildOf(t))continue;
   best=rank;result=i;
  }
  return result;
 }
 static ForestSecrets1174 forest;
 static AbandonedInvestigation1192 abandoned;
 static RadioInteraction29 radio;
 static Television106 tv;
 static Cinematic15 cinema;
 static FieldArchive134 field;
 static Interaction17 hands;
 static FoundationPlayer player; static Camera camera; static int frame=-1; static Component target;
 public static Camera View(){if(!player)player=Object.FindAnyObjectByType<FoundationPlayer>();if(player&&(!camera||!camera.transform.IsChildOf(player.transform)))camera=player.GetComponentInChildren<Camera>();return camera&&camera.isActiveAndEnabled?camera:null;}
 static Investigation11 journal; static StoryExpansion19 expansion; static PhotoArchive45 album;
 static UnityEngine.SceneManagement.Scene checkedScene; static float nextLookup;
 public static bool Blocked(bool allowViewfinder=false){if((!allowViewfinder&&PhotoArchive45.ClosedFrame==Time.frameCount)||FieldArchive134.IsOpen||FieldArchive134.ClosedFrame==Time.frameCount||Locations1213.IsOpen||Locations1213.ClosedFrame==Time.frameCount||Inventory1202.IsOpen||Inventory1202.ClosedFrame==Time.frameCount||Time.timeScale<=0||(!Application.isBatchMode&&Cursor.lockState!=CursorLockMode.Locked)||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount)return true;var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(scene!=checkedScene||Time.unscaledTime>=nextLookup){
  bool changed=scene!=checkedScene;checkedScene=scene;nextLookup=Time.unscaledTime+1;
  if(changed||!hands){
   forest=Object.FindAnyObjectByType<ForestSecrets1174>();
   abandoned=Object.FindAnyObjectByType<AbandonedInvestigation1192>();
   field=Object.FindAnyObjectByType<FieldArchive134>();
   cinema=Object.FindAnyObjectByType<Cinematic15>();
   radio=Object.FindAnyObjectByType<RadioInteraction29>();
   tv=Object.FindAnyObjectByType<Television106>();
   hands=Object.FindAnyObjectByType<Interaction17>();
  }
  if(changed||!journal)journal=Object.FindAnyObjectByType<Investigation11>();
  if(changed||!expansion)expansion=Object.FindAnyObjectByType<StoryExpansion19>();
  if(changed||!album)album=Object.FindAnyObjectByType<PhotoArchive45>();
 }
 return (journal&&journal.JournalOpen)||(expansion&&expansion.JournalOpen)||(album&&(album.AlbumOpen||(album.Aiming||album.Capturing)&&!allowViewfinder));}
 public static Component Target(){if(VillageDialogue10.ClosedFrame==Time.frameCount||Cinematic15.ClosedFrame==Time.frameCount)return null;if(frame==Time.frameCount)return target;frame=Time.frameCount;target=null;var c=View();if(!c||Blocked()||VillageDialogue10.Speaking)return null;if(hands&&hands.isActiveAndEnabled&&hands.Carrying)return target=hands;
 float rank=float.PositiveInfinity;
 var optional=OptionalArchive68.Current;
 if(journal&&journal.Focus(c,ref rank)>=0)target=journal;
 if(optional&&optional.Focus(c,ref rank)>=0)target=optional;
 if(abandoned&&abandoned.isActiveAndEnabled&&abandoned.Nearby(ref rank)>=0)target=abandoned;
 if(forest&&forest.isActiveAndEnabled&&forest.Nearby(ref rank)>=0)target=forest;
 if(target&&rank<.48f)return target;
 var pos=c.transform.position;var dir=c.transform.forward;float limit=3.5f;if(InteractionFocus120.Sight(pos,dir,out var hit,limit)){limit=hit.distance+.1f;
 var door=hit.collider.GetComponentInParent<HouseDoor91>();if(door)return target=door;}
 // A direct hit on a small drawer or handle wins over the wider appliance cones.
 if(hit.collider){var prop=hit.collider.GetComponentInParent<InteractiveProp17>();if(prop)return target=prop;}
 if(target)return target;
 if(radio&&radio.isActiveAndEnabled&&radio.Aim(c))return target=radio;
 if(tv&&tv.isActiveAndEnabled&&tv.Aim(c))return target=tv;
 float best=.82f;foreach(var n in VillageResident10.ActiveResidents){var delta=n.transform.position+Vector3.up*1.35f-pos;float d=delta.magnitude;if(d>3.5f||d<.01f)continue;float dot=Vector3.Dot(dir,delta/d);if(dot<best)continue;if(InteractionFocus120.Sight(pos,delta/d,out var obstruction,d)&&!obstruction.transform.IsChildOf(n.transform)&&obstruction.transform!=n.transform)continue;best=dot;target=n;}
 // Luzia works next to the chapel ribbons. Her broad conversation cone
 // must not capture Use when Miguel is aiming at the detail on the rack.
 if(field&&field.isActiveAndEnabled){
  int site=field.Nearby();
  if(site>=0&&site<4&&PhotoArchive45.VisibleSite(site,pos,6.4f,out var point)){
   float alignment=Vector3.Dot(dir,(point-pos).normalized);
   if(!target||alignment>Mathf.Max(.985f,best))return target=field;
  }else if(site>=4&&!target)return target=field;
 }
 if(!target&&cinema&&cinema.CanBoard)return target=cinema;
 return target;}
}
}