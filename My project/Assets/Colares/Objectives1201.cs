using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public sealed class Objectives1201:MonoBehaviour {
 const string Key="Colares.Interviews1201";
 static readonly string[] Names={"Seu Bento","Dona Celina","Raimundo","Luzia","Antonio","Francisca","Joana Sales","Nilo Pires"};
 // The newspaper follow-ups are optional. Neither interview bits nor clue IDs change.
 const string FollowUpKey="Colares.Margens157";
 internal readonly struct Margin {
  public readonly int document,encounter;
  public readonly string greeting,prompt,answer;
  public Margin(int item,int signal,string hello,string question,string reply){
   document=item;encounter=signal;greeting=hello;prompt=question;answer=reply;
  }
  public bool Available(Investigation11 book,int events)=>
   (book&&book.Has(document))||(events&(1<<encounter))!=0;
 }
 // Indexed by ResidentIndex, including the shopkeeper and the visiting surveyor.
 internal static readonly Margin[] Margins={
  new(6,26,Lex.Key("Objectives.8"),
   Lex.Key("Objectives.9"),
   Lex.Key("Objectives.10")),
  new(11,21,Lex.Key("Objectives.11"),
   Lex.Key("Objectives.12"),
   Lex.Key("Objectives.13")),
  new(2,20,Lex.Key("Objectives.14"),
   Lex.Key("Objectives.15"),
   Lex.Key("Objectives.16")),
  new(10,25,Lex.Key("Objectives.17"),
   Lex.Key("Objectives.18"),
   Lex.Key("Objectives.19")),
  new(12,24,Lex.Key("Objectives.20"),
   Lex.Key("Objectives.21"),
   Lex.Key("Objectives.22")),
  new(14,15,Lex.Key("Objectives.23"),
   Lex.Key("Objectives.24"),
   Lex.Key("Objectives.25")),
  new(9,27,Lex.Key("Objectives.26"),
   Lex.Key("Objectives.27"),
   Lex.Key("Objectives.28")),
  new(5,17,Lex.Key("Objectives.29"),
   Lex.Key("Objectives.30"),
   Lex.Key("Objectives.31"))
 };
 internal static bool Annotated(int id)=>(Campaign163.GetInt(FollowUpKey,0)&(1<<id))!=0;
 internal static void Annotate(int id){
  if(id<0||id>=Margins.Length||Annotated(id))return;
  Campaign163.SetInt(FollowUpKey,Campaign163.GetInt(FollowUpKey,0)|(1<<id));
  PlayerPrefs.Save();
  if(instance)instance.Notify(Lex.Key("Objectives.32")+Names[id]);
 }
 static Objectives1201 instance;
 int mask;float noticeUntil;string notice;bool visible;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Objectives1201>())new GameObject("RC1201 Objectives").AddComponent<Objectives1201>();}
 void Awake(){instance=this;mask=Campaign163.GetInt(Key,0);}
 void OnDestroy(){if(instance==this)instance=null;}
 internal static void RestoreLog(){
  if(instance){instance.mask=Campaign163.GetInt(Key);instance.visible=false;instance.noticeUntil=0;}
 }
 public static void ResetLog(){
  foreach(var actor in VillageResident10.ActiveResidents)if(actor)actor.SharedWork=false;
  Campaign163.DeleteKey(Key);Campaign163.DeleteKey(FollowUpKey);if(instance){instance.mask=0;instance.visible=false;instance.noticeUntil=0;}}
 public static int ResidentIndex(string name)=>System.Array.IndexOf(Names,name=="Antônio"?"Antonio":name);
 public static void Record(string name){int i=ResidentIndex(name);if(i<0)return;int old=Campaign163.GetInt(Key,0),next=old|(1<<i);if(next==old)return;Campaign163.SetInt(Key,next);PlayerPrefs.Save();if(instance){instance.mask=next;instance.Notify(Lex.Key("Objectives.34")+name);}}
 internal static void DismissNotice(){if(instance)instance.noticeUntil=0;}
 void Notify(string s){notice=s;noticeUntil=Time.unscaledTime+4;}
 int Count(){int n=0;for(int i=0;i<Names.Length;i++)if((mask&(1<<i))!=0)n++;return n;}
 internal static bool Pinned=>instance&&instance.visible;
 internal static string ResidentName(int index)=>index==4?"Antônio":Names[index];
 internal static int Interviews=>instance?instance.Count():0;
 void Update(){
  if(!VillageDialogue10.Speaking&&!StoryEvents1211.Active&&Tap(Cmd.Goal)&&
     !InteractionFocus120.Blocked()&&InteractionFocus120.View())visible=!visible;
 }
 void OnGUI(){
  if(Time.unscaledTime>=noticeUntil||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||!InteractionFocus120.View())return;
  var style=RetroPrompt143.Style(TextPt(15),new Color(.97f,.89f,.71f));
  style.alignment=TextAnchor.MiddleCenter;
  float w=Mathf.Min(TextPt(374),Screen.width-24);
  float h=style.CalcHeight(Lex.Content(notice),w-20)+12;
  var r=new Rect(Screen.width-w-14,Screen.height*.052f,w,h);
  RetroPrompt143.Ink(r,new(.022f,.054f,.047f,.94f));
  Lex.Label(new Rect(r.x+10,r.y,w-20,h),notice,style);
 }
}
}
