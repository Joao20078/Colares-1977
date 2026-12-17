using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Investigation11 : MonoBehaviour {
 public Transform[] evidence;
 public string[] titles, descriptions;
 public int collected;
 bool journal;
 Vector2 scroll;
 int inspected=-1;
 public bool JournalOpen=>journal;
 int selected=-1;
 float noticeUntil;
 readonly string[] chapters={"Capitulo 1 - A chegada","Capitulo 2 - Vozes da vila","Capitulo 3 - O sinal","Capitulo 4 - A luz sobre o rio"};
 void Start(){collected=0;}
 void Update(){
 if(Inventory1202.IsOpen||Time.timeScale<=0||VillageDialogue10.Speaking)return;
 var cam=InteractionFocus120.View();selected=-1;
 if(cam!=null&&evidence!=null&&collected<evidence.Length&&evidence[collected]!=null){
 var delta=evidence[collected].position-cam.transform.position;
 if(delta.magnitude<3.5f&&Vector3.Dot(cam.transform.forward,delta.normalized)>.55f)selected=collected;
 }
 var k=Keyboard.current;if(k==null)return;
 if(k.tabKey.wasPressedThisFrame){journal=!journal;inspected=-1;Cursor.lockState=journal?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=journal;}
 if(!journal&&selected>=0&&k.gKey.wasPressedThisFrame){InteractionFeedback1203.Evidence(evidence[selected].position);evidence[selected].gameObject.SetActive(false);collected++;PlayerPrefs.SetInt("Colares.Progress",collected);PlayerPrefs.Save();selected=-1;noticeUntil=Time.unscaledTime+4;}
 }
 void OnGUI(){
 if(Inventory1202.IsOpen||Time.timeScale<=0)return;
 if(evidence==null||titles==null||descriptions==null)return;
 int total=Mathf.Min(evidence.Length,Mathf.Min(titles.Length,descriptions.Length));
 int chapter=Mathf.Min(collected/2,chapters.Length-1);
 if(!journal&&!VillageDialogue10.Speaking&&collected<total){
 GUILayout.BeginArea(new Rect(12,12,Mathf.Min(500,Screen.width-24),85));
 GUILayout.Label(chapters[chapter]);GUILayout.Label(collected<total?"Investigue: "+titles[collected]:"Investigacao inicial concluida.");GUILayout.Label("Evidencias: "+collected+"/"+total+" | TAB: caderno");GUILayout.EndArea();}
 if(selected>=0&&!journal)GUI.Label(new Rect(Screen.width/2-130,Screen.height*.65f,300,30),"G - Recolher evidencia");
 if(Time.unscaledTime<noticeUntil)GUI.Label(new Rect(Screen.width/2-130,Screen.height*.25f,300,30),"Nova evidencia registrada.");
 if(journal){
 float w=Mathf.Min(720,Screen.width-40),h=Mathf.Min(500,Screen.height-40);
 GUILayout.BeginArea(new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h),GUI.skin.box);
 GUILayout.Label("CADERNO DE MIGUEL ALMEIDA | COLARES, 1977");
 scroll=GUILayout.BeginScrollView(scroll);
 for(int i=0;i<Mathf.Min(collected,total);i++){if(GUILayout.Button((i+1).ToString("00")+" | "+titles[i],GUILayout.Height(34)))inspected=inspected==i?-1:i;if(inspected==i){GUILayout.Label(descriptions[i],new GUIStyle(GUI.skin.label){wordWrap=true});GUILayout.Space(12);}}
 GUILayout.EndScrollView();
 if(collected==0)GUILayout.Label("Nenhuma evidencia recolhida.");
 GUILayout.Label("Selecione um documento para examinar | TAB - Fechar");GUILayout.EndArea();
 }
 }
}
}
