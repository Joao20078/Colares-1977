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
 void Awake(){rest=transform.localPosition;rotation=transform.localRotation;}
 public void Toggle(){open=!open;if(kind==Kind.Switch&&targetLight)targetLight.enabled=open;}
 void Update(){amount=Mathf.MoveTowards(amount,open?1:0,Time.deltaTime*2.5f);float t=Mathf.SmoothStep(0,1,amount);if(kind==Kind.Door)transform.localRotation=rotation*Quaternion.Euler(0,85*t,0);if(kind==Kind.Drawer)transform.localPosition=rest+travel*t;}
}
public sealed class Interaction17 : MonoBehaviour {
 public Camera view;
 public Light flashlight;
 InteractiveProp17 focus;
 Rigidbody held;
 bool oldGravity;
 void Start(){if(!view)view=Camera.main;}
 void Update(){
 if(!view||Time.timeScale==0||!view.enabled)return;
 var k=Keyboard.current;if(k==null)return;
 if(k.lKey.wasPressedThisFrame&&flashlight)flashlight.enabled=!flashlight.enabled;
 focus=null;
 if(Physics.Raycast(view.transform.position,view.transform.forward,out RaycastHit hit,3,~0,QueryTriggerInteraction.Ignore))focus=hit.collider.GetComponentInParent<InteractiveProp17>();
 if(k.hKey.wasPressedThisFrame){
 if(held){Release();}
 else if(focus){if(focus.kind==InteractiveProp17.Kind.Pickup){held=focus.GetComponent<Rigidbody>();if(held){oldGravity=held.useGravity;held.useGravity=false;}}else focus.Toggle();}
 }
 }
 void FixedUpdate(){if(held&&view){Vector3 target=view.transform.position+view.transform.forward*1.5f;held.linearVelocity=Vector3.ClampMagnitude((target-held.position)*9,6);held.angularVelocity*=.8f;}}
 void Release(){if(held){held.useGravity=oldGravity;held=null;}}
 void OnDisable(){Release();}
 void OnGUI(){if(Time.timeScale==0||!view||!view.enabled)return;if(held||focus)GUI.Label(new Rect(Screen.width/2-120,Screen.height*.72f,300,30),held?"H - Soltar":"H - "+focus.label);}
}
}
