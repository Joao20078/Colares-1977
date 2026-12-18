using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Objectives1201:MonoBehaviour {
 const string Key="Colares.Interviews1201";
 static readonly string[] Names={"Seu Bento","Dona Celina","Raimundo","Luzia","Antonio","Francisca"};
 static Objectives1201 instance;
 Investigation11 main;StoryExpansion19 extra;int mask,lastMain,lastExtra;float noticeUntil;string notice;bool visible=true;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Objectives1201>())new GameObject("RC1201 Objectives").AddComponent<Objectives1201>();}
 void Awake(){instance=this;mask=PlayerPrefs.GetInt(Key,0);}
 void Start(){main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();lastMain=main?main.collected:0;lastExtra=extra?extra.progress:0;}
 void OnDestroy(){if(instance==this)instance=null;}
 public static void ResetLog(){PlayerPrefs.DeleteKey(Key);if(instance){instance.mask=0;instance.noticeUntil=0;instance.lastMain=0;instance.lastExtra=0;}}
 public static void Record(string name){if(name=="Antônio")name="Antonio";int i=System.Array.IndexOf(Names,name);if(i<0)return;int old=PlayerPrefs.GetInt(Key,0),next=old|(1<<i);if(next==old)return;PlayerPrefs.SetInt(Key,next);PlayerPrefs.Save();if(instance){instance.mask=next;instance.Notify("Depoimento registrado: "+name);}}
 void Notify(string s){notice=s;noticeUntil=Time.unscaledTime+4;}
 int Count(){int n=0;for(int i=0;i<Names.Length;i++)if((mask&(1<<i))!=0)n++;return n;}
 void Update(){if(!main)main=FindFirstObjectByType<Investigation11>();if(!extra)extra=FindFirstObjectByType<StoryExpansion19>();int a=main?main.collected:0,b=extra?extra.progress:0;if(a>lastMain||b>lastExtra)Notify("Objetivo concluído: pista registrada");lastMain=a;lastExtra=b;var k=Keyboard.current;if(k!=null&&k.f7Key.wasPressedThisFrame&&!InteractionFocus120.Blocked())visible=!visible;}
 string Goal(){if(!main||main.evidence==null)return "Explore a vila e converse com os moradores.";int a=main.collected;if(a>=0&&a<main.evidence.Length)return "Investigue: "+Title(main.titles,a);if(extra&&extra.clues!=null&&extra.progress>=0&&extra.progress<extra.clues.Length)return "Investigue: "+Title(extra.titles,extra.progress);return "Revise as descobertas e consulte o diário.";}
 static string Title(string[] a,int i)=>a!=null&&i<a.Length&&!string.IsNullOrEmpty(a[i])?a[i]:"próxima pista";
 void InkRect(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void OnGUI(){if(!visible||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||!InteractionFocus120.View())return;float w=Mathf.Min(380,Screen.width-24);float x=Screen.width-w-12;var r=new Rect(x,16,w,112);var style=new GUIStyle(GUI.skin.label){wordWrap=true,fontSize=15};style.normal.textColor=new Color(.9f,.86f,.73f);InkRect(r,new Color(.025f,.045f,.035f,.86f));InkRect(new Rect(x,16,w,2),new Color(.65f,.59f,.43f));GUI.Label(new Rect(x+10,20,w-20,24),"ARQUIVO DE CAMPO / OBJETIVO",style);GUI.Label(new Rect(x+10,46,w-20,42),Goal(),style);GUI.Label(new Rect(x+10,88,w-20,34),"Opcional: entrevistar moradores "+Count()+"/6  |  F7 ocultar",style);if(Time.unscaledTime<noticeUntil){var n=new Rect((Screen.width-w)/2,Screen.height*.18f,w,42);InkRect(n,new Color(.025f,.045f,.035f,.94f));GUI.Label(n,notice,new GUIStyle(style){alignment=TextAnchor.MiddleCenter});}}
}
}