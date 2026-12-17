using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Cinematic15 : MonoBehaviour {
 public Investigation11 investigation;
 public Camera gameplay;
 public Vector3 villageCenter;
 Camera cinematic;
 AudioListener listener;
 Behaviour[] suspended;
 bool[] states;
 bool playing,originalCamera,originalListener;
 int next,sequence;
 float elapsed;
 readonly int[] thresholds={0,2,5,8};
 readonly string[] captions={"COLARES, PARA | 1977\nMiguel Almeida chega para investigar relatos incomuns.","Os depoimentos apontam para algo sobre o rio.","As pistas conduzem Miguel para a floresta.","A noite termina. As perguntas permanecem."};
 void Start(){
 if(!gameplay)gameplay=Camera.main;
 if(!gameplay){enabled=false;return;}
 var o=new GameObject("Cinematic camera");o.transform.SetParent(transform,false);cinematic=o.AddComponent<Camera>();cinematic.CopyFrom(gameplay);cinematic.enabled=false;
 listener=gameplay.GetComponent<AudioListener>();
 }
 void Update(){
 if(!cinematic)return;
 if(!playing){if(next<thresholds.Length&&(next==0||investigation&&investigation.collected>=thresholds[next]))Begin(next++);return;}
 elapsed+=Time.unscaledDeltaTime;
 float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/12));
 Vector3 center=villageCenter+new Vector3(0,0,sequence*9-15);
 Vector3 from=center+new Vector3(-16,8,-18),to=center+new Vector3(-9,4,-8);
 if(sequence==1||sequence==3){from=center+new Vector3(-25,6,-12);to=center+new Vector3(-38,4,0);}
 if(sequence==2){from=center+new Vector3(12,7,-14);to=center+new Vector3(19,4,-5);}
 cinematic.transform.position=Vector3.Lerp(from,to,t);
 cinematic.transform.LookAt(center+new Vector3(sequence==1||sequence==3?-45:0,3,5));
 var k=Keyboard.current;if(elapsed>=12||k!=null&&k.spaceKey.wasPressedThisFrame)Finish();
 }
 void Begin(int index){
 sequence=index;elapsed=0;playing=true;
 originalCamera=gameplay.enabled;originalListener=listener&&listener.enabled;
 var player=gameplay.GetComponentInParent<CharacterController>();
 var root=player?player.gameObject:gameplay.gameObject;
 var list=new System.Collections.Generic.List<Behaviour>();
 foreach(var m in root.GetComponentsInChildren<MonoBehaviour>())if(m!=this&&m.GetType().Name.Contains("FoundationPlayer"))list.Add(m);
 suspended=list.ToArray();states=new bool[suspended.Length];
 for(int i=0;i<suspended.Length;i++){states[i]=suspended[i].enabled;suspended[i].enabled=false;}
 cinematic.transform.SetPositionAndRotation(gameplay.transform.position,gameplay.transform.rotation);
 gameplay.enabled=false;cinematic.enabled=true;
 }
 void Finish(){
 if(!playing)return;playing=false;
 if(cinematic)cinematic.enabled=false;if(gameplay)gameplay.enabled=originalCamera;if(listener)listener.enabled=originalListener;
 if(suspended!=null)for(int i=0;i<suspended.Length;i++)if(suspended[i])suspended[i].enabled=states[i];
 }
 void OnDisable(){Finish();}
 void OnGUI(){
 if(!playing)return;
 float h=Screen.height*.12f;var old=GUI.color;GUI.color=Color.black;
 GUI.DrawTexture(new Rect(0,0,Screen.width,h),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(0,Screen.height-h,Screen.width,h),Texture2D.whiteTexture);GUI.color=old;
 var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Clamp(Screen.height/35,14,28),wordWrap=true};style.normal.textColor=Color.white;
 GUI.Label(new Rect(20,Screen.height-h,Screen.width-40,h*.72f),captions[sequence],style);
 GUI.Label(new Rect(Screen.width-190,Screen.height-25,180,25),"ESPACO - Pular");
 float fade=Mathf.Clamp01(Mathf.Max(1-elapsed,elapsed-11));if(fade>0){GUI.color=new Color(0,0,0,fade);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;}
 }
}
}
