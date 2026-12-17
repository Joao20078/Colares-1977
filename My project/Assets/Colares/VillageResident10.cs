using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class VillageResident10 : MonoBehaviour {
 public string residentName;
 public AudioClip testimonyVoice;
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
 public static VillageResident10 Speaking {get;private set;}
 VillageResident10 nearest;
 string[] lines;
 int page;
 float reveal;
 bool choosing;
 int choice;
 void Close(){Speaking=null;lines=null;choosing=false;}
 void OnDisable(){Close();}
 void Open(VillageResident10 n){Speaking=n;page=0;reveal=0;choosing=false;choice=0;lines=new[]{"Boa noite. O que deseja saber?",n.testimony??"", "É tudo o que consigo lembrar."};}
 void Update(){
 if(Time.timeScale<=0)return;
 var cam=Camera.main;if(!cam||!cam.isActiveAndEnabled){Close();return;}
 var k=Keyboard.current;
 if(Speaking){
 if(Vector3.Distance(cam.transform.position,Speaking.transform.position)>4.5f||k!=null&&k.escapeKey.wasPressedThisFrame){Close();return;}
 if(choosing){if(k!=null){if(k.upArrowKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame)choice=1-choice;if(k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame){if(choice==1){Close();return;}choosing=false;page=1;reveal=0;}}return;}
 reveal+=Time.deltaTime*38;
 if(k!=null&&(k.eKey.wasPressedThisFrame||k.fKey.wasPressedThisFrame)){if(reveal<lines[page].Length)reveal=lines[page].Length;else if(page==0){choosing=true;}else if(++page>=lines.Length)Close();else reveal=0;}return;
 }
 nearest=null;float best=3;
 foreach(var n in FindObjectsByType<VillageResident10>(FindObjectsSortMode.None)){Vector3 delta=n.transform.position+Vector3.up*1.4f-cam.transform.position;float d=delta.magnitude;if(d<best&&Vector3.Dot(cam.transform.forward,delta.normalized)>.55f){best=d;nearest=n;}}
 if(nearest&&k!=null&&k.fKey.wasPressedThisFrame)Open(nearest);
 }
 void OnGUI(){
 if(Time.timeScale<=0)return;
 if(!Speaking){if(nearest)GUI.Label(new Rect(Screen.width/2-130,Screen.height*.65f,300,30),"F - Conversar com "+nearest.residentName);return;}
 float w=Mathf.Min(Screen.width-24,780),h=Mathf.Min(180,Screen.height*.4f);var rect=new Rect((Screen.width-w)/2,Screen.height-h-18,w,h);
 var old=GUI.color;GUI.color=new Color(.045f,.05f,.04f,.96f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=new Color(.65f,.57f,.38f);GUI.DrawTexture(new Rect(rect.x,rect.y,w,2),Texture2D.whiteTexture);GUI.color=old;
 var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/40,14,24),wordWrap=true};style.normal.textColor=new Color(.94f,.91f,.81f);
 var name=new GUIStyle(style){fontStyle=FontStyle.Bold};name.normal.textColor=new Color(.85f,.72f,.43f);
 GUI.Label(new Rect(rect.x+16,rect.y+8,w-32,32),Speaking.residentName.ToUpperInvariant(),name);
 string body=choosing?(choice==0?"> ":"  ")+"O que você viu?\n"+(choice==1?"> ":"  ")+"Até logo.":lines[page].Substring(0,Mathf.Min(lines[page].Length,(int)reveal));
 GUI.Label(new Rect(rect.x+16,rect.y+42,w-32,h-70),body,style);
 GUI.Label(new Rect(rect.x+16,rect.y+h-26,w-32,24),choosing?"Setas - Escolher | E - Confirmar":"E - Continuar | ESC - Sair");
 }
}
}
