using UnityEngine;
using static Colares.Controls159;
namespace Colares {

public sealed class Interaction17 : MonoBehaviour {
 public Camera view;
 public Light flashlight;
 InteractiveProp17 focus;
 Rigidbody held;
 bool oldGravity; float holdDistance=1.5f; readonly RaycastHit[] holdHits=new RaycastHit[24];
 float oldDrag; Investigation11 journal; StoryExpansion19 expansion; PhotoArchive45 photo; AudioSource feedback; AudioClip click;
 // The RC17 stations were placed before the houses were raised and rotated.
 // Keep their hierarchy (including save keys) and align the whole unit to its room.
 readonly Keepsakes175.Street households=new();
 internal Transform RoomPhoto(Vector3 at,out int number)=>households.RoomPhoto(at,out number);
 internal int Portrait(Camera lens)=>households.Portrait(lens);
 void Awake(){
  var homes=GameObject.Find("Village homes");
  if(!homes)return;
  var memories=Keepsakes175.Stock;
  var kit=Resources.Load<Domestic159>("Colares/Casa159");
  var papers=FindAnyObjectByType<Investigation11>();
  foreach(Transform cabinet in transform){
   if(cabinet.name!="RC17 interactive cabinet"||!cabinet.Find("Cabinet base"))continue;
   Transform room=null;float best=16;
   foreach(Transform home in homes.transform){
    var interior=home.Find("RC06 Interior");
    if(!interior)continue;
    float distance=(cabinet.position-interior.position).sqrMagnitude;
    if(distance>=best)continue;
    room=interior;best=distance;
   }
   if(!room)continue;
   if(kit)kit.Fit(room,cabinet,papers);
   if(memories&&room.parent.name.StartsWith("Casa "))households.Dress(memories,room);
   if(cabinet.position.y>=room.position.y-.25f)continue;
   cabinet.SetPositionAndRotation(room.TransformPoint(-.53f,.015f,2.48f),room.rotation*Quaternion.Euler(0,180,0));
   var box=cabinet.Find("Movable wooden box");
   if(box&&box.TryGetComponent<Rigidbody>(out var body)){body.position=box.position;body.rotation=box.rotation;}
  }
 }
 void Start(){if(!view)view=Camera.main;journal=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();photo=FindFirstObjectByType<PhotoArchive45>();feedback=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(feedback,AmbientSound130.Bus.Efeitos);feedback.playOnAwake=false;click=AudioClip.Create("Wood click",4410,1,44100,false);var data=new float[4410];for(int i=0;i<data.Length;i++)data[i]=Mathf.Sin(i*.19f)*Mathf.Exp(-i/450f)*.18f;click.SetData(data,0);}
 bool Blocked()=>!view||Time.timeScale==0||!view.enabled||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||(journal&&journal.JournalOpen)||(expansion&&expansion.JournalOpen)||(photo&&(photo.AlbumOpen||photo.Aiming));
 internal bool Carrying=>held;
 void Update(){
 households.Advance(journal,view);
 view=InteractionFocus120.View();if(Blocked()||InteractionFocus120.Blocked()){focus=null;Release();return;}

 // Flashlight input is owned by FoundationPlayer.
 focus=InteractionFocus120.Target() as InteractiveProp17;
 if((Tap(Cmd.Use)&&(focus||held)&&!VillageDialogue10.Speaking)){
 Arrival159.Done(Lesson.Use);
 if(held){Release();}
 else if(focus){if(focus.kind==InteractiveProp17.Kind.Pickup){held=focus.GetComponent<Rigidbody>();if(held){InteractionFeedback1203.Reach(held.worldCenterOfMass,InteractionFeedback1203.Grip.Lift);holdDistance=Mathf.Clamp(Vector3.Distance(view.transform.position,held.worldCenterOfMass),.85f,1.5f);oldGravity=held.useGravity;held.useGravity=false;oldDrag=held.linearDamping;held.linearDamping=4;}}else {focus.Toggle();if(focus.kind!=InteractiveProp17.Kind.Lid&&focus.kind!=InteractiveProp17.Kind.Crank&&feedback&&click)feedback.PlayOneShot(click);}}
 }
 }
 void FixedUpdate(){if(held&&view){
 if(Vector3.Distance(view.transform.position,held.worldCenterOfMass)>3.5f){Release();return;}
 var origin=view.transform.position;var direction=view.transform.forward;float distance=holdDistance;
 int count=Physics.SphereCastNonAlloc(origin,.12f,direction,holdHits,holdDistance,~0,QueryTriggerInteraction.Ignore);
 for(int i=0;i<count;i++){var hit=holdHits[i];if(!hit.collider||hit.rigidbody==held||hit.collider.GetComponentInParent<FoundationPlayer>())continue;distance=Mathf.Min(distance,Mathf.Max(.25f,hit.distance-.18f));}
 Vector3 target=origin+direction*distance;held.linearVelocity=Vector3.ClampMagnitude((target-held.worldCenterOfMass)*8,4);held.angularVelocity*=Mathf.Exp(-Time.fixedDeltaTime*8);
 }}
 void Release(){if(held){Campaign163.Request();held.useGravity=oldGravity;held.linearDamping=oldDrag;held.linearVelocity=Vector3.ClampMagnitude(held.linearVelocity,2f);held=null;}}
 void OnDisable(){Release();}
 void OnDestroy(){if(click)Destroy(click);}
 // One repaint for the focused interaction instead of an IMGUI handler
 // on every hinge in the village, including doors outside the camera.
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||Blocked()||InteractionFocus120.Blocked())return;
  if(!held&&InteractionFocus120.Target() is HouseDoor91 door&&door&&door.isActiveAndEnabled){
   door.DrawPrompt();return;
  }
  if(held||focus)RetroPrompt143.Draw(Label(Cmd.Use),held?Lex.Key("Interaction.4"):focus.kind==InteractiveProp17.Kind.Pickup?Lex.Key("Interaction.5")+focus.label:focus.ActionLabel);
 }
}
}