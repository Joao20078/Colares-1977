using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class OptionalArchive68:MonoBehaviour {
 public Transform[] documents; public string[] titles,notes;
 public static int ClosedFrame {get;private set;}=-1;
 public static bool IsOpen {get;private set;}
 int mask,selected=-1; bool open; Vector2 scroll; Camera view; Investigation11 main; StoryExpansion19 extra;
 public static OptionalArchive68 Current {get;private set;}
 void OnEnable(){Current=this;}
 public bool Has(int id)=>id>=0&&id<documents.Length&&(mask&(1<<id))!=0;
 public int Index(Transform hit){
  for(int i=0;i<documents.Length;i++)
   if(documents[i] && (hit==documents[i] || hit.IsChildOf(documents[i])))return i;
  return -1;
 }
 void Start(){mask=PlayerPrefs.GetInt("Colares.Archive68",0);view=Camera.main;main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();}
 void Update(){
  if(Time.timeScale<=0||!view||!view.enabled||VillageDialogue10.Speaking||
     VillageDialogue10.ClosedFrame==Time.frameCount||(main&&main.JournalOpen)||(extra&&extra.JournalOpen))return;
  var k=Keyboard.current;
  if(k==null||(!open&&InteractionFocus120.Blocked()))return;
  if(open){
   if(k.escapeKey.wasPressedThisFrame||k.jKey.wasPressedThisFrame){
    ClosedFrame=Time.frameCount;
    IsOpen=open=false;
   }
   return;
  }
  if(k.jKey.wasPressedThisFrame){IsOpen=open=true;selected=-1;scroll=Vector2.zero;return;}
  if(!(k.eKey.wasPressedThisFrame||k.kKey.wasPressedThisFrame)||InteractionFocus120.Target()!=this)return;
  if(!Physics.Raycast(view.transform.position,view.transform.forward,out var hit,3,~0,QueryTriggerInteraction.Ignore))return;
  int id=Index(hit.transform);
  if(id<0)return;
  mask|=1<<id;
  PlayerPrefs.SetInt("Colares.Archive68",mask);
  PlayerPrefs.Save();
  selected=id;
  scroll=Vector2.zero;
  IsOpen=open=true;
 }
 void OnDisable(){if(Current==this)Current=null;IsOpen=false;open=false;}
 public void ResetArchive(){mask=0;open=false;IsOpen=false;}
 void OnGUI(){
  if(Time.timeScale<=0||!view||!view.enabled)return;
  if(!open){
   if(InteractionFocus120.Target()==this)RetroPrompt143.Draw("E","Ler documento");
   return;
  }
  var rect=new Rect(Screen.width*.15f,Screen.height*.12f,Screen.width*.7f,Screen.height*.76f);GUILayout.BeginArea(rect,GUI.skin.box);GUILayout.Label("ARQUIVO PARALELO | Registros fictícios");scroll=GUILayout.BeginScrollView(scroll);for(int i=0;i<titles.Length;i++)if((mask&(1<<i))!=0){GUILayout.Label(titles[i]);if(selected==i||selected<0)GUILayout.Label(notes[i],new GUIStyle(GUI.skin.label){wordWrap=true});}if(mask==0)GUILayout.Label("Nenhum documento encontrado.");GUILayout.EndScrollView();GUILayout.Label("J ou Esc  •  Fechar arquivo");GUILayout.EndArea();}
}
}