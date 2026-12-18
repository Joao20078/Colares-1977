using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Inventory1202:MonoBehaviour {
 public static bool IsOpen {get;private set;}
 public static int ClosedFrame {get;private set;}=-1;
 Investigation11 main;StoryExpansion19 extra;int tab,selected;Vector2 scroll;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){IsOpen=false;ClosedFrame=-1;if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Inventory1202>())new GameObject("RC1202 Field bag").AddComponent<Inventory1202>();}
 void Start(){main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();}
 void Close(){IsOpen=false;ClosedFrame=Time.frameCount;}
 void OnDisable(){if(IsOpen)Close();}
 void Update(){var k=Keyboard.current;if(k==null)return;if(IsOpen){if(Time.timeScale<=0||k.escapeKey.wasPressedThisFrame||k.vKey.wasPressedThisFrame){Close();return;}if(k.leftArrowKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame){tab=(tab+(k.rightArrowKey.wasPressedThisFrame?1:2))%3;selected=0;scroll=Vector2.zero;}int count=tab==1?DocumentCount():tab==0?3:6;if(count>0){if(k.upArrowKey.wasPressedThisFrame)selected=(selected+count-1)%count;if(k.downArrowKey.wasPressedThisFrame)selected=(selected+1)%count;}return;}if(k.vKey.wasPressedThisFrame&&!InteractionFocus120.Blocked()&&!VillageDialogue10.Speaking&&InteractionFocus120.View()){IsOpen=true;tab=0;selected=0;scroll=Vector2.zero;}}
 int MainCount()=>main&&main.evidence!=null?Mathf.Clamp(main.collected,0,main.evidence.Length):0;
 int ExtraCount()=>extra&&extra.clues!=null?Mathf.Clamp(extra.progress,0,extra.clues.Length):0;
 int DocumentCount()=>MainCount()+ExtraCount();
 static string Read(string[] a,int i,string fallback)=>a!=null&&i>=0&&i<a.Length&&!string.IsNullOrEmpty(a[i])?a[i]:fallback;
 static readonly string[] Gear={"Lanterna","Câmera fotográfica","Caderno de campo"};
 static readonly string[] GearInfo={"Ilumine ambientes escuros. L: ligar ou desligar.","P: preparar câmera. Botão esquerdo: fotografar. O: álbum.","TAB: pistas iniciais. N: investigação ampliada. U: notas de campo."};
 static readonly string[] Names={"Seu Bento","Dona Celina","Raimundo","Luzia","Antônio","Francisca"};
 string DocTitle(int i)=>i<MainCount()?Read(main.titles,i,"Documento"):Read(extra.titles,i-MainCount(),"Documento");
 string DocBody(int i)=>i<MainCount()?Read(main.descriptions,i,"Sem descrição"):Read(extra.notes,i-MainCount(),"Sem descrição");
 void Ink(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void OnGUI(){if(!IsOpen)return;float w=Mathf.Min(900,Screen.width-24),h=Mathf.Min(540,Screen.height-24);if(w<240||h<180)return;var r=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);var old=GUI.color;GUI.color=new Color(.035f,.055f,.045f,.98f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;Ink(new Rect(r.x,r.y,w,2),new Color(.75f,.68f,.49f));var title=new GUIStyle(GUI.skin.label){fontSize=22,fontStyle=FontStyle.Bold};title.normal.textColor=new Color(.88f,.76f,.52f);var body=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};body.normal.textColor=new Color(.92f,.88f,.77f);GUILayout.BeginArea(new Rect(r.x+16,r.y+12,w-32,h-24));GUILayout.Label("BOLSA DE CAMPO  |  COLARES 1977",title);GUILayout.BeginHorizontal();for(int t=0;t<3;t++){var ts=new GUIStyle(body){alignment=TextAnchor.MiddleCenter,fontStyle=t==tab?FontStyle.Bold:FontStyle.Normal};ts.normal.textColor=t==tab?new Color(.95f,.82f,.56f):new Color(.65f,.68f,.60f);GUILayout.Label(new[]{"[01] EQUIPAMENTOS","[02] DOCUMENTOS","[03] ENTREVISTAS"}[t],ts,GUILayout.ExpandWidth(true));}GUILayout.EndHorizontal();GUILayout.Label("Seção: "+new[]{"EQUIPAMENTOS","DOCUMENTOS","ENTREVISTAS"}[tab],title);scroll=GUILayout.BeginScrollView(scroll,GUILayout.ExpandHeight(true));int count=tab==0?3:tab==1?DocumentCount():6;int mask=PlayerPrefs.GetInt("Colares.Interviews1201",0);if(count==0)GUILayout.Label("Nenhum documento coletado.",body);for(int i=0;i<count;i++){string label=tab==0?Gear[i]:tab==1?DocTitle(i):Names[i]+((mask&(1<<i))!=0?" • Registrado":" • Pendente");var item=GUILayoutUtility.GetRect(new GUIContent(label),body,GUILayout.Height(34),GUILayout.ExpandWidth(true));if(i==selected){Ink(item,new Color(.35f,.36f,.25f,.48f));Ink(new Rect(item.x,item.y,2,item.height),new Color(.85f,.72f,.43f));}GUI.Label(item,(i==selected?"  >  ":"     ")+label,body);if(i==selected&&tab!=2)GUILayout.Label(tab==0?GearInfo[i]:DocBody(i),body);}GUILayout.EndScrollView();GUILayout.Label("← → Seções   |   ↑ ↓ Selecionar   |   V / ESC Fechar",body);GUILayout.EndArea();}
}
}