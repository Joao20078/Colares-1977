using UnityEngine;
using static Colares.Controls159;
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
 int focused=-1;
 internal int Focus(Camera camera,ref float best){
  return focused=InteractionFocus120.Paper(camera,documents,documents.Length,null,null,ref best);
 }
 void Start(){mask=Campaign163.GetInt("Colares.Archive68",0);view=Camera.main;main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();}
 void Update(){
  if(Time.timeScale<=0||!view||!view.enabled||VillageDialogue10.Speaking||
     VillageDialogue10.ClosedFrame==Time.frameCount||(main&&main.JournalOpen)||(extra&&extra.JournalOpen))return;

  if((!open&&InteractionFocus120.Blocked()))return;
  if(open){
   if(Tap(Cmd.Confirm)&&selected>=0&&Notebook107.InspectArchive(selected)){
    IsOpen=open=false;ClosedFrame=Time.frameCount;return;
   }
   if(Tap(Cmd.Close)||Tap(Cmd.Book)){
    ClosedFrame=Time.frameCount;
    IsOpen=open=false;
   }
   return;
  }

  if(!(Tap(Cmd.Use))||InteractionFocus120.Target()!=this)return;
  int id=focused;
  if(id<0)return;
  if(!Has(id))AmbientSound130.Play(id==6?AmbientSound130.Cue.Switch:AmbientSound130.Cue.Paper,
   AmbientSound130.Bus.Efeitos,documents[id].position,.42f,true,1);
  mask|=1<<id;
  Campaign163.SetInt("Colares.Archive68",mask);
  PlayerPrefs.Save();
  Arrival159.Done(Lesson.Record);
 ShowRecord(id);
 }
 void ShowRecord(int id){
  selected=id;
  scroll=Vector2.zero;
  IsOpen=open=true;
 }
 void OnDisable(){if(Current==this)Current=null;IsOpen=false;open=false;}
 internal void RestoreArchive(){ResetArchive();selected=-1;mask=Campaign163.GetInt("Colares.Archive68");}
 public void ResetArchive(){mask=0;open=false;IsOpen=false;}
 void OnGUI(){
  if(Time.timeScale<=0||!view||!view.enabled)return;
  if(!open){
   if(InteractionFocus120.Target()==this)RetroPrompt143.Draw(Label(Cmd.Use),Lex.Key("OptionalArchive.0"));
   return;
  }
  int depth=GUI.depth;GUI.depth=-7800;
  float width=Mathf.Min(760,Screen.width*.84f),height=Mathf.Min(648,Screen.height*.78f);
  var rect=new Rect((Screen.width-width)*.5f,(Screen.height-height)*.5f,width,height);
  var paper=new Color(.926f,.883f,.751f);
  var warm=new Color(1,.728f,.384f);
  int pt=TextPt(Mathf.Clamp(Screen.height/44,15,22));
  var title=RetroPrompt143.Style(pt+2,warm);title.wordWrap=true;
  var ink=RetroPrompt143.Style(pt,paper);ink.wordWrap=true;
  var tag=RetroPrompt143.Style(Mathf.Max(13,pt-3),warm);
  RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,.42f));
  RetroPrompt143.Ink(rect,new Color(.043f,.078f,.071f,.976f));
  RetroPrompt143.Ink(new Rect(rect.x,rect.y,5,height),warm);
  GUILayout.BeginArea(new Rect(rect.x+25,rect.y+19,width-50,height-38));
  Lex.Line(Lex.Key("OptionalArchive.1"),tag);
  GUILayout.Space(16);
  scroll=GUILayout.BeginScrollView(scroll);
  for(int i=0;i<titles.Length;i++){
   if(!Has(i)||selected>=0&&selected!=i)continue;
   Lex.Line(titles[i],title);GUILayout.Space(7);
   Lex.Document(notes[i],ink);GUILayout.Space(22);
  }
  if(Has(8)&&Has(9)&&Has(10)){
   Lex.Line(Lex.Key("OptionalArchive.2"),title);
   Lex.Line(Lex.Key("OptionalArchive.3"),ink);
  }
  if(mask==0)Lex.Line(Lex.Key("OptionalArchive.4"),ink);
  if(Has(5)&&Has(6)&&Has(7)){
   Lex.Line(Lex.Key("OptionalArchive.5"),title);
   Lex.Line(Lex.Key("OptionalArchive.6"),ink);
  }
  GUILayout.EndScrollView();
  GUILayout.Space(12);
  Lex.Line(Label(Cmd.Book)+Lex.Key("OptionalArchive.7")+"     "+Label(Cmd.Confirm)+"   "+Lex.Key("Notebook.16"),tag);
  GUILayout.EndArea();GUI.depth=depth;
 }
}
}