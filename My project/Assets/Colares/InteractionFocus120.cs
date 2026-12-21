using UnityEngine;
namespace Colares {
public static class InteractionFocus120 {
 static FoundationPlayer player; static Camera camera; static int frame=-1; static Component target;
 public static Camera View(){if(!player)player=Object.FindFirstObjectByType<FoundationPlayer>();if(player&&(!camera||!camera.transform.IsChildOf(player.transform)))camera=player.GetComponentInChildren<Camera>();return camera&&camera.isActiveAndEnabled?camera:null;}
 static Investigation11 journal; static StoryExpansion19 expansion; static PhotoArchive45 album;
 static UnityEngine.SceneManagement.Scene checkedScene; static float nextLookup;
 public static bool Blocked(){if(FieldArchive134.IsOpen||FieldArchive134.ClosedFrame==Time.frameCount||Locations1213.IsOpen||Locations1213.ClosedFrame==Time.frameCount||Inventory1202.IsOpen||Inventory1202.ClosedFrame==Time.frameCount||Time.timeScale<=0||(!Application.isBatchMode&&Cursor.lockState!=CursorLockMode.Locked)||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount)return true;var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(scene!=checkedScene||Time.unscaledTime>=nextLookup){
  bool changed=scene!=checkedScene;checkedScene=scene;nextLookup=Time.unscaledTime+1;
  if(changed||!journal)journal=Object.FindFirstObjectByType<Investigation11>();
  if(changed||!expansion)expansion=Object.FindFirstObjectByType<StoryExpansion19>();
  if(changed||!album)album=Object.FindFirstObjectByType<PhotoArchive45>();
 }
 return (journal&&journal.JournalOpen)||(expansion&&expansion.JournalOpen)||(album&&(album.AlbumOpen||album.Aiming));}
 public static Component Target(){if(frame==Time.frameCount)return target;frame=Time.frameCount;target=null;var c=View();if(!c||Blocked()||VillageDialogue10.Speaking)return null;if(journal && journal.Aim(c)>=0)return target=journal;
 var pos=c.transform.position;var dir=c.transform.forward;float limit=3.5f;if(Physics.Raycast(pos,dir,out var hit,limit,~0,QueryTriggerInteraction.Ignore)){limit=hit.distance+.1f;var archive=OptionalArchive68.Current;
 if(archive && archive.Index(hit.transform)>=0 && hit.distance<=3)return target=archive;
 var door=hit.collider.GetComponentInParent<HouseDoor91>();if(door)return target=door;var prop=hit.collider.GetComponentInParent<InteractiveProp17>();if(prop)return target=prop;}
 float best=.82f;foreach(var n in VillageResident10.ActiveResidents){var delta=n.transform.position+Vector3.up*1.35f-pos;float d=delta.magnitude;if(d>3.5f||d<.01f)continue;float dot=Vector3.Dot(dir,delta/d);if(dot<best)continue;if(Physics.Raycast(pos,delta/d,out var obstruction,d,~0,QueryTriggerInteraction.Ignore)&&!obstruction.transform.IsChildOf(n.transform)&&obstruction.transform!=n.transform)continue;best=dot;target=n;}return target;}
}
}