using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class VillageResident10 : MonoBehaviour {
 public string residentName;
 [TextArea] public string testimony;
 public Vector3 destination;
 public Transform leftLeg,rightLeg,leftArm,rightArm;
 public float speed=.8f;
 Vector3 origin;
 bool returning;
 float phase,wait;
 void Start(){origin=transform.position;}
 void Update(){
  var cam=Camera.main;
  bool near=cam!=null&&Vector3.Distance(cam.transform.position,transform.position)<3;
  if(near||wait>0){wait=Mathf.Max(0,wait-Time.deltaTime);Pose(0);return;}
  Vector3 target=returning?origin:destination;
  Vector3 delta=target-transform.position;delta.y=0;
  if(delta.magnitude<.15f){returning=!returning;wait=4;Pose(0);return;}
  transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),Time.deltaTime*5);
  transform.position+=delta.normalized*Mathf.Min(delta.magnitude,speed*Time.deltaTime);
  phase+=Time.deltaTime*6;Pose(Mathf.Sin(phase)*22);
 }
 void Pose(float a){
  if(leftLeg)leftLeg.localRotation=Quaternion.Euler(a,0,0);
  if(rightLeg)rightLeg.localRotation=Quaternion.Euler(-a,0,0);
  if(leftArm)leftArm.localRotation=Quaternion.Euler(-a*.6f,0,0);
  if(rightArm)rightArm.localRotation=Quaternion.Euler(a*.6f,0,0);
 }
}
public sealed class VillageDialogue10 : MonoBehaviour {
 VillageResident10 active,nearest;
 float until;
 void Update(){
  var cam=Camera.main;nearest=null;if(cam==null)return;
  float best=3;
  foreach(var n in FindObjectsByType<VillageResident10>(FindObjectsSortMode.None)){
   float d=Vector3.Distance(cam.transform.position,n.transform.position+Vector3.up*1.4f);
   if(d<best&&Vector3.Dot(cam.transform.forward,(n.transform.position+Vector3.up*1.4f-cam.transform.position).normalized)>.55f){best=d;nearest=n;}
  }
  var k=Keyboard.current;
  if(k!=null&&k.fKey.wasPressedThisFrame){active=nearest;until=Time.unscaledTime+12;}
  if(Time.unscaledTime>until||active!=null&&Vector3.Distance(cam.transform.position,active.transform.position)>4)active=null;
 }
 void OnGUI(){
  if(active!=null){
   float w=Mathf.Min(Screen.width-40,700);
   GUILayout.BeginArea(new Rect((Screen.width-w)/2,Screen.height-145,w,125),GUI.skin.box);
   GUILayout.Label(active.residentName);GUILayout.Label(active.testimony);GUILayout.EndArea();
  }else if(nearest!=null)GUI.Label(new Rect(Screen.width/2-120,Screen.height*.65f,260,30),"F - Conversar com "+nearest.residentName);
 }
}
}
