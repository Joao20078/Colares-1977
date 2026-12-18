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
 public static int LastCollectionFrame {get;private set;}=-1;
 public void Restore(int count){collected=Mathf.Clamp(count,0,evidence==null?0:evidence.Length);journal=false;selected=-1;inspected=-1;noticeUntil=0;if(evidence!=null)for(int i=0;i<evidence.Length;i++)if(evidence[i])evidence[i].gameObject.SetActive(i>=collected);}
 void Start(){Restore(0);}
 void Update(){
 selected=-1;if(Inventory1202.IsOpen||Locations1213.IsOpen||Notebook107.IsOpen||OptionalArchive68.IsOpen||Time.timeScale<=0||VillageDialogue10.Speaking)return;
 var extra=FindFirstObjectByType<StoryExpansion19>();if(extra&&extra.JournalOpen)return;var cinema=FindFirstObjectByType<Cinematic15>();if(cinema&&cinema.Playing)return;
 var cam=InteractionFocus120.View();selected=-1;
 if(cam!=null&&evidence!=null&&collected<evidence.Length&&evidence[collected]!=null){
 var delta=evidence[collected].position-cam.transform.position;
 if(delta.magnitude<3.5f&&Vector3.Dot(cam.transform.forward,delta.normalized)>.55f)selected=collected;
 }
 var k=Keyboard.current;if(k==null)return;
 if(journal&&k.escapeKey.wasPressedThisFrame){journal=false;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;return;}if(k.tabKey.wasPressedThisFrame){journal=!journal;inspected=-1;Cursor.lockState=journal?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=journal;}
 if(!journal&&!InteractionFocus120.Blocked()&&selected>=0&&k.gKey.wasPressedThisFrame){InteractionFeedback1203.Evidence(evidence[selected].position);evidence[selected].gameObject.SetActive(false);collected++;LastCollectionFrame=Time.frameCount;PlayerPrefs.SetInt("Colares.Progress",collected);var player=FindFirstObjectByType<FoundationPlayer>();if(player)player.SaveCheckpoint();PlayerPrefs.Save();selected=-1;noticeUntil=Time.unscaledTime+4;}
 }
 void Ink(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void OnGUI(){
 if(Inventory1202.IsOpen||Time.timeScale<=0)return;
 if(evidence==null||titles==null||descriptions==null)return;
 int total=Mathf.Min(evidence.Length,Mathf.Min(titles.Length,descriptions.Length));
 int chapter=Mathf.Min(collected/2,chapters.Length-1);
 if(!journal&&!VillageDialogue10.Speaking&&collected<total&&!FindFirstObjectByType<Objectives1201>()){
 GUILayout.BeginArea(new Rect(12,12,Mathf.Min(500,Screen.width-24),85));
 GUILayout.Label(chapters[chapter]);GUILayout.Label(collected<total?"Investigue: "+titles[collected]:"Investigacao inicial concluida.");GUILayout.Label("Evidencias: "+collected+"/"+total+" | TAB: caderno");GUILayout.EndArea();}
 if(selected>=0&&!journal)GUI.Label(new Rect(Screen.width/2-130,Screen.height*.65f,300,30),"G - Recolher evidencia");
 if(Time.unscaledTime<noticeUntil&&!FindFirstObjectByType<Objectives1201>())GUI.Label(new Rect(Screen.width/2-130,Screen.height*.25f,300,30),"Nova evidencia registrada.");
 if(journal){
 float w=Mathf.Min(720,Screen.width-40),h=Mathf.Min(500,Screen.height-40);
 var panel=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);Ink(panel,new Color(.035f,.055f,.045f,.98f));Ink(new Rect(panel.x,panel.y,w,2),new Color(.75f,.68f,.49f));GUILayout.BeginArea(new Rect(panel.x+16,panel.y+12,w-32,h-24));var heading=new GUIStyle(GUI.skin.label){fontSize=20,fontStyle=FontStyle.Bold};heading.normal.textColor=new Color(.9f,.84f,.68f);
 GUILayout.Label("CADERNO DE MIGUEL ALMEIDA | COLARES, 1977",heading);GUILayout.Label("DOCUMENTOS REGISTRADOS: "+collected+" / "+total);
 scroll=GUILayout.BeginScrollView(scroll);
 for(int i=0;i<Mathf.Min(collected,total);i++){if(GUILayout.Button((i+1).ToString("00")+" | "+titles[i],GUILayout.Height(34)))inspected=inspected==i?-1:i;if(inspected==i){GUILayout.Label(descriptions[i],new GUIStyle(GUI.skin.label){wordWrap=true});GUILayout.Space(12);}}
 GUILayout.EndScrollView();
 if(collected==0)GUILayout.Label("Nenhuma evidencia recolhida.");
 GUILayout.Label("Selecione um documento para examinar | TAB - Fechar");GUILayout.EndArea();
 }
 }
}
}
