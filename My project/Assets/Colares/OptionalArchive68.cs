using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class OptionalArchive68:MonoBehaviour {
 public Transform[] documents; public string[] titles,notes;
 public static int ClosedFrame {get;private set;}=-1;
 public static bool IsOpen {get;private set;}
 int mask,selected=-1; bool open; Vector2 scroll; Camera view; Investigation11 main; StoryExpansion19 extra;
 void Start(){mask=PlayerPrefs.GetInt("Colares.Archive68",0);view=Camera.main;main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();}
 void Update(){if(Time.timeScale<=0||!view||!view.enabled||VillageDialogue10.Speaking||(main&&main.JournalOpen)||(extra&&extra.JournalOpen))return;var k=Keyboard.current;if(k==null)return;if(!open&&InteractionFocus120.Blocked())return;if(k.jKey.wasPressedThisFrame){open=!open;if(!open)ClosedFrame=Time.frameCount;IsOpen=open;selected=-1;}if(open){if(k.escapeKey.wasPressedThisFrame){ClosedFrame=Time.frameCount;open=false;IsOpen=false;}return;}if(k.kKey.wasPressedThisFrame&&Physics.Raycast(view.transform.position,view.transform.forward,out RaycastHit hit,3,~0,QueryTriggerInteraction.Ignore)){for(int i=0;i<documents.Length;i++)if(documents[i]&&(hit.transform==documents[i]||hit.transform.IsChildOf(documents[i]))){mask|=1<<i;PlayerPrefs.SetInt("Colares.Archive68",mask);PlayerPrefs.Save();selected=i;open=true;IsOpen=true;break;}}}
 void OnDisable(){IsOpen=false;open=false;}
 public void ResetArchive(){mask=0;open=false;IsOpen=false;}
 void OnGUI(){if(Time.timeScale<=0||!view||!view.enabled)return;if(!open){if(Physics.Raycast(view.transform.position,view.transform.forward,out RaycastHit hit,3,~0,QueryTriggerInteraction.Ignore))foreach(var d in documents)if(d&&(hit.transform==d||hit.transform.IsChildOf(d))){GUI.Label(new Rect(Screen.width/2-100,Screen.height*.7f,240,30),"K - Examinar documento");break;}return;}var rect=new Rect(Screen.width*.15f,Screen.height*.12f,Screen.width*.7f,Screen.height*.76f);GUILayout.BeginArea(rect,GUI.skin.box);GUILayout.Label("ARQUIVO PARALELO | Registros fictícios");scroll=GUILayout.BeginScrollView(scroll);for(int i=0;i<titles.Length;i++)if((mask&(1<<i))!=0){GUILayout.Label(titles[i]);if(selected==i||selected<0)GUILayout.Label(notes[i],new GUIStyle(GUI.skin.label){wordWrap=true});}if(mask==0)GUILayout.Label("Nenhum documento encontrado.");GUILayout.EndScrollView();GUILayout.Label("J - Fechar arquivo");GUILayout.EndArea();}
}
}