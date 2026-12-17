using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class InteractiveProp17 : MonoBehaviour {
 public enum Kind { Door, Drawer, Switch, Pickup }
 public Kind kind;
 public Light targetLight;
 public string label="Interagir";
 public Vector3 travel=new Vector3(0,0,.35f);
 Vector3 rest;Quaternion rotation;bool open;float amount;
 void Awake(){rest=transform.localPosition;rotation=transform.localRotation;if(kind==Kind.Switch&&targetLight)open=targetLight.enabled;}
 public void Toggle(){open=!open;if(kind==Kind.Switch&&targetLight)targetLight.enabled=open;}
 void Update(){amount=Mathf.MoveTowards(amount,open?1:0,Time.deltaTime*2.5f);float t=Mathf.SmoothStep(0,1,amount);if(kind==Kind.Door)transform.localRotation=rotation*Quaternion.Euler(0,85*t,0);if(kind==Kind.Drawer)transform.localPosition=rest+travel*t;}
}
public sealed class Interaction17 : MonoBehaviour {
 public Camera view;
 public Light flashlight;
 InteractiveProp17 focus;
 Rigidbody held;
 bool oldGravity;
 float oldDrag; Investigation11 journal; StoryExpansion19 expansion; PhotoArchive45 photo; AudioSource feedback; AudioClip click;
 void Start(){if(!view)view=Camera.main;journal=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();photo=FindFirstObjectByType<PhotoArchive45>();feedback=gameObject.AddComponent<AudioSource>();feedback.playOnAwake=false;click=AudioClip.Create("Wood click",4410,1,44100,false);var data=new float[4410];for(int i=0;i<data.Length;i++)data[i]=Mathf.Sin(i*.19f)*Mathf.Exp(-i/450f)*.18f;click.SetData(data,0);}
 bool Blocked()=>!view||Time.timeScale==0||!view.enabled||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||(journal&&journal.JournalOpen)||(expansion&&expansion.JournalOpen)||(photo&&(photo.AlbumOpen||photo.Aiming));
 void Update(){
 if(Blocked()){focus=null;Release();return;}
 var k=Keyboard.current;if(k==null)return;
 // Flashlight input is owned by FoundationPlayer.
 focus=null;
 if(Physics.Raycast(view.transform.position,view.transform.forward,out RaycastHit hit,3,~0,QueryTriggerInteraction.Ignore))focus=hit.collider.GetComponentInParent<InteractiveProp17>();
 if(k.hKey.wasPressedThisFrame){
 if(held){Release();}
 else if(focus){if(focus.kind==InteractiveProp17.Kind.Pickup){held=focus.GetComponent<Rigidbody>();if(held){oldGravity=held.useGravity;held.useGravity=false;oldDrag=held.linearDamping;held.linearDamping=4;}}else {focus.Toggle();if(feedback&&click)feedback.PlayOneShot(click);}}
 }
 }
 void FixedUpdate(){if(held&&view){Vector3 target=view.transform.position+view.transform.forward*1.5f;held.linearVelocity=Vector3.ClampMagnitude((target-held.position)*9,6);held.angularVelocity*=.8f;}}
 void Release(){if(held){held.useGravity=oldGravity;held.linearDamping=oldDrag;held=null;}}
 void OnDisable(){Release();}
 void OnDestroy(){if(click)Destroy(click);}
 void OnGUI(){if(Blocked())return;if(held||focus){var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=16};GUI.Box(new Rect(Screen.width/2-140,Screen.height*.72f,280,34),GUIContent.none);GUI.Label(new Rect(Screen.width/2-140,Screen.height*.72f,280,34),held?"[H] Soltar objeto":"[H] "+focus.label,style);}}
}
}
