using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {

public sealed class Interaction17 : MonoBehaviour {
 public Camera view;
 public Light flashlight;
 InteractiveProp17 focus;
 Rigidbody held;
 bool oldGravity; float holdDistance=1.5f; readonly RaycastHit[] holdHits=new RaycastHit[24];
 float oldDrag; Investigation11 journal; StoryExpansion19 expansion; PhotoArchive45 photo; AudioSource feedback; AudioClip click;
 void Start(){if(!view)view=Camera.main;journal=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();photo=FindFirstObjectByType<PhotoArchive45>();feedback=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(feedback,AmbientSound130.Bus.Efeitos);feedback.playOnAwake=false;click=AudioClip.Create("Wood click",4410,1,44100,false);var data=new float[4410];for(int i=0;i<data.Length;i++)data[i]=Mathf.Sin(i*.19f)*Mathf.Exp(-i/450f)*.18f;click.SetData(data,0);}
 bool Blocked()=>!view||Time.timeScale==0||!view.enabled||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||(journal&&journal.JournalOpen)||(expansion&&expansion.JournalOpen)||(photo&&(photo.AlbumOpen||photo.Aiming));
 void Update(){
 view=InteractionFocus120.View();if(Blocked()||InteractionFocus120.Blocked()){focus=null;Release();return;}
 var k=Keyboard.current;if(k==null)return;
 // Flashlight input is owned by FoundationPlayer.
 focus=InteractionFocus120.Target() as InteractiveProp17;
 if(k.hKey.wasPressedThisFrame||(k.eKey.wasPressedThisFrame&&(focus||held)&&!VillageDialogue10.Speaking)){
 if(held){Release();}
 else if(focus){if(focus.kind==InteractiveProp17.Kind.Pickup){held=focus.GetComponent<Rigidbody>();if(held){holdDistance=Mathf.Clamp(Vector3.Distance(view.transform.position,held.worldCenterOfMass),.85f,1.5f);oldGravity=held.useGravity;held.useGravity=false;oldDrag=held.linearDamping;held.linearDamping=4;}}else {focus.Toggle();if(feedback&&click)feedback.PlayOneShot(click);}}
 }
 }
 void FixedUpdate(){if(held&&view){
 if(Vector3.Distance(view.transform.position,held.worldCenterOfMass)>3.5f){Release();return;}
 var origin=view.transform.position;var direction=view.transform.forward;float distance=holdDistance;
 int count=Physics.SphereCastNonAlloc(origin,.12f,direction,holdHits,holdDistance,~0,QueryTriggerInteraction.Ignore);
 for(int i=0;i<count;i++){var hit=holdHits[i];if(!hit.collider||hit.rigidbody==held||hit.collider.GetComponentInParent<FoundationPlayer>())continue;distance=Mathf.Min(distance,Mathf.Max(.25f,hit.distance-.18f));}
 Vector3 target=origin+direction*distance;held.linearVelocity=Vector3.ClampMagnitude((target-held.worldCenterOfMass)*8,4);held.angularVelocity*=Mathf.Exp(-Time.fixedDeltaTime*8);
 }}
 void Release(){if(held){held.useGravity=oldGravity;held.linearDamping=oldDrag;held.linearVelocity=Vector3.ClampMagnitude(held.linearVelocity,2f);held=null;}}
 void OnDisable(){Release();}
 void OnDestroy(){if(click)Destroy(click);}
 void OnGUI(){if(Blocked()||InteractionFocus120.Blocked())return;if(held||focus)RetroPrompt143.Draw("E",held?"Soltar objeto":focus.kind==InteractiveProp17.Kind.Pickup?"Pegar: "+focus.label:focus.ActionLabel);}
}
}