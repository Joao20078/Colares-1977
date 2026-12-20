using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Objectives1201:MonoBehaviour {
 const string Key="Colares.Interviews1201";
 static readonly string[] Names={"Seu Bento","Dona Celina","Raimundo","Luzia","Antonio","Francisca","Joana Sales","Nilo Pires"};
 static Objectives1201 instance;
 Investigation11 main;int mask;float noticeUntil;string notice;bool visible;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Objectives1201>())new GameObject("RC1201 Objectives").AddComponent<Objectives1201>();}
 void Awake(){instance=this;mask=PlayerPrefs.GetInt(Key,0);}
 void Start(){main=FindFirstObjectByType<Investigation11>();}
 void OnDestroy(){if(instance==this)instance=null;}
 public static void ResetLog(){PlayerPrefs.DeleteKey(Key);if(instance){instance.mask=0;instance.noticeUntil=0;}}
 public static int ResidentIndex(string name)=>System.Array.IndexOf(Names,name=="Antônio"?"Antonio":name);
 public static void Record(string name){int i=ResidentIndex(name);if(i<0)return;int old=PlayerPrefs.GetInt(Key,0),next=old|(1<<i);if(next==old)return;PlayerPrefs.SetInt(Key,next);PlayerPrefs.Save();if(instance){instance.mask=next;instance.Notify("Depoimento registrado: "+name);}}
 void Notify(string s){notice=s;noticeUntil=Time.unscaledTime+4;}
 int Count(){int n=0;for(int i=0;i<Names.Length;i++)if((mask&(1<<i))!=0)n++;return n;}
 void Update(){
  var k=Keyboard.current;
  if(k!=null&&k.f7Key.wasPressedThisFrame&&!InteractionFocus120.Blocked())visible=!visible;
 }
 string Goal(){
  if(!main)return "Converse com os moradores.";
  return main.Lead();
 }

 void InkRect(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void OnGUI(){if((!visible&&Time.unscaledTime>=noticeUntil)||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||!InteractionFocus120.View())return;float w=Mathf.Min(380,Screen.width-24);float x=Screen.width-w-12;var r=new Rect(x,16,w,112);var style=new GUIStyle(GUI.skin.label){wordWrap=true,fontSize=15};style.normal.textColor=new Color(.9f,.86f,.73f);if(visible){InkRect(r,new Color(.025f,.045f,.035f,.86f));InkRect(new Rect(x,16,w,2),new Color(.65f,.59f,.43f));GUI.Label(new Rect(x+10,20,w-20,24),main?"CADERNO   •   "+main.Total+"/"+main.Length+"   /   "+Narrative121.Chapters[Narrative121.Chapter(main.Total,0)]:"POR ONDE SEGUIR",style);GUI.Label(new Rect(x+10,46,w-20,42),Goal(),style);GUI.Label(new Rect(x+10,88,w-20,34),"Opcional: entrevistar moradores "+Count()+"/8  |  F7 ocultar",style);}if(Time.unscaledTime<noticeUntil){var n=new Rect((Screen.width-w)/2,Screen.height*.18f,w,42);InkRect(n,new Color(.025f,.045f,.035f,.94f));GUI.Label(n,notice,new GUIStyle(style){alignment=TextAnchor.MiddleCenter});}}
}
}