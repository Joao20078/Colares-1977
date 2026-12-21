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
  if(!Has(id))AmbientSound130.Play(id==6?AmbientSound130.Cue.Switch:AmbientSound130.Cue.Paper,
   AmbientSound130.Bus.Efeitos,hit.point,.42f,true,1);
  mask|=1<<id;
  PlayerPrefs.SetInt("Colares.Archive68",mask);
  PlayerPrefs.Save();
  ShowRecord(id);
 }
 void ShowRecord(int id){
  selected=id;
  scroll=Vector2.zero;
  IsOpen=open=true;
 }
 void OnDisable(){if(Current==this)Current=null;IsOpen=false;open=false;}
 public void ResetArchive(){mask=0;open=false;IsOpen=false;}
 void OnGUI(){
  if(Time.timeScale<=0||!view||!view.enabled)return;
  if(!open){
   if(InteractionFocus120.Target()==this)RetroPrompt143.Draw("E","Examinar registro");
   return;
  }
  int depth=GUI.depth;GUI.depth=-7800;
  float width=Mathf.Min(760,Screen.width*.84f),height=Mathf.Min(648,Screen.height*.78f);
  var rect=new Rect((Screen.width-width)*.5f,(Screen.height-height)*.5f,width,height);
  var paper=new Color(.926f,.883f,.751f);
  var warm=new Color(1,.728f,.384f);
  int pt=Mathf.Clamp(Screen.height/44,15,22);
  var title=RetroPrompt143.Style(pt+2,warm);title.wordWrap=true;
  var ink=RetroPrompt143.Style(pt,paper);ink.wordWrap=true;
  var tag=RetroPrompt143.Style(Mathf.Max(13,pt-3),warm);
  RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,.42f));
  RetroPrompt143.Ink(rect,new Color(.043f,.078f,.071f,.976f));
  RetroPrompt143.Ink(new Rect(rect.x,rect.y,5,height),warm);
  GUILayout.BeginArea(new Rect(rect.x+25,rect.y+19,width-50,height-38));
  GUILayout.Label("ARQUIVO DE MIGUEL    /    REGISTROS FICCIONAIS",tag);
  GUILayout.Space(16);
  scroll=GUILayout.BeginScrollView(scroll);
  for(int i=0;i<titles.Length;i++){
   if(!Has(i)||selected>=0&&selected!=i)continue;
   GUILayout.Label(titles[i],title);GUILayout.Space(7);
   GUILayout.Label(notes[i],ink);GUILayout.Space(22);
  }
  if(Has(8)&&Has(9)&&Has(10)){
   GUILayout.Label("À margem da caderneta",title);
   GUILayout.Label("Pilha nova, café frio, maré cheia. Os três lembram o que faziam, mas nenhum dos papéis fixa uma hora. Não posso juntar as três noites numa só.",ink);
  }
  if(mask==0)GUILayout.Label("Ainda não guardei nenhum registro.",ink);
  if(Has(5)&&Has(6)&&Has(7)){
   GUILayout.Label("À margem do relato",title);
   GUILayout.Label("No rádio, uma batida a mais. No filme, um risco entre dois quadros. E eu querendo pôr os dois na mesma hora, sem ter hora nenhuma.",ink);
  }
  GUILayout.EndScrollView();
  GUILayout.Space(12);GUILayout.Label("J ou Esc    /    Voltar à investigação",tag);
  GUILayout.EndArea();GUI.depth=depth;
 }
}
}