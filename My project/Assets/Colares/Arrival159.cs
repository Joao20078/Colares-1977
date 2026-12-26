using UnityEngine;
using static Colares.Controls159;

namespace Colares {
 internal enum Lesson { Walk, Look, Talk, Use, Record, Book, Photo, Light }

 // Lessons observe successful actions. They never consume input, suspend time or gate a chapter.
 public sealed class Arrival159:MonoBehaviour {
  const string Progress="Colares.Arrival",Enabled="Colares.Hints";
  const int All=(1<<8)-1;
  static int learned;
  static float distance,turn;
  static int revision;
  static bool practice;
  public static bool Hints {get;private set;}
  public static bool Skipped=>learned==All;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  static void Init(){
   distance=turn=0;practice=false;
   learned=Campaign163.GetInt(Progress,0);
   Hints=PlayerPrefs.GetInt(Enabled,1)!=0;
  }
  internal static void ReloadProgress(){Init();revision++;}
  public static void EnableHints(bool on){
   Hints=on;PlayerPrefs.SetInt(Enabled,on?1:0);PlayerPrefs.Save();revision++;
  }
  public static void Restart(bool replay=true){
   practice=replay&&Narrative121.Filed;
   distance=turn=0;learned=0;revision++;Campaign163.SetInt(Progress,0);
   if(replay)EnableHints(true);
  }
  public static void Skip(){learned=All;Campaign163.SetInt(Progress,All);PlayerPrefs.Save();revision++;}
  static bool Needs(Lesson id)=>(learned&(1<<(int)id))==0;
  internal static void Done(Lesson id){
   if(!Hints||!Needs(id))return;
   learned|=1<<(int)id;
   Campaign163.SetInt(Progress,learned);
   if(Campaign163.Active<0)PlayerPrefs.Save();
  }
  internal static void Motion(float meters,float degrees){
   if(!Hints||Skipped)return;
   if(Needs(Lesson.Walk)&&(distance+=meters)>.68f)Done(Lesson.Walk);
   if(Needs(Lesson.Look)&&(turn+=degrees)>9)Done(Lesson.Look);
  }

  Investigation11 story;
  PhotoArchive45 photos;
  AtmosphericWeather26 sky;
  FoundationPlayer reporter;
  Cinematic15 film;
  float since,next,orientAfter;
  readonly float[] remindAt=new float[(int)Lesson.Light+1];
  bool offeredAtNight,offeredDirections;
  float directionUntil;
  VillageResident10 greeter;
  string hint;
  int generation;
  Lesson current;
  void Start(){
   photos=FindAnyObjectByType<PhotoArchive45>();
   sky=FindAnyObjectByType<AtmosphericWeather26>();
   reporter=FindAnyObjectByType<FoundationPlayer>();
   film=FindAnyObjectByType<Cinematic15>();
   story=FindAnyObjectByType<Investigation11>();
  }
  void LateUpdate(){
   hint=null;
   if(!Hints||Skipped||Time.timeScale<=0||!story)return;
   // The last page already tells the reader how to open the printed story.
   // Respect an explicit tutorial restart from the settings even after filing.
   if(!practice&&!Menu16.FreeExploration&&Narrative121.Filed&&story.Length>0&&story.Total==story.Length)return;
   if(VillageDialogue10.Speaking){Done(Lesson.Talk);return;}
   if(Notebook107.IsOpen){Done(Lesson.Book);return;}
   if(generation!=revision){
    generation=revision;next=since=directionUntil=orientAfter=0;
    System.Array.Clear(remindAt,0,remindAt.Length);
    offeredAtNight=offeredDirections=false;greeter=null;
   }
   // Give the player a moment to find the village before the first prompt.
   // Observe movement during the handoff so an experienced player sees no stale hint.
   if(story.Total==0&&!practice&&film&&film.Playing)orientAfter=Time.time+.95f;
   if(Time.time<orientAfter)return;
   if((film&&film.Playing)||StoryEvents1211.Active||InteractionFocus120.Blocked()||!InteractionFocus120.View())return;
   if(!Needs(current)&&since>0){next=Time.time+.25f;since=0;}
   var target=InteractionFocus120.Target();
   // A reminder from the afternoon must not postpone the first useful night prompt.
   // Respect contextual actions and restart an interrupted reminder when control returns.
   if((sky&&!sky.Night)||Cinematic15.ClosedFrame==Time.frameCount)offeredAtNight=false;
   bool dark=!target&&Needs(Lesson.Light)&&sky&&sky.Night&&reporter&&!reporter.LampLit;
   if(dark&&!offeredAtNight){offeredAtNight=true;since=next=0;remindAt[(int)Lesson.Light]=0;}
   if(Time.time<next)return;
   if(dark){Show(Lesson.Light,Label(Cmd.Torch)+Lex.Key("Arrival.11"));return;}
   // The key in the lower-left prompt already names the action and target.
   if(target){
    if(target is VillageResident10&&Needs(Lesson.Talk))Show(Lesson.Talk,Lex.Key("Arrival.0")+Label(Cmd.Up)+" "+Label(Cmd.Down)+Lex.Key("Arrival.1"));
    else if(target is InteractiveProp17 prop&&prop.kind==InteractiveProp17.Kind.Crank&&prop.crankSound==AmbientSound130.Cue.Carretilha&&!TideCase160.Recorded&&Needs(Lesson.Record))
     Show(Lesson.Record,Label(Cmd.Use)+Lex.Key("Arrival.2"));
    else if(target is RadioInteraction29&&Needs(Lesson.Use))
     Show(Lesson.Use,Label(Cmd.Use)+Lex.Key("Arrival.3")+Label(Cmd.Tune)+Lex.Key("Arrival.4"));
    else if((target is Investigation11||target is OptionalArchive68||target is FieldArchive134||target is ForestSecrets1174||target is AbandonedInvestigation1192)&&Needs(Lesson.Record))
     Show(Lesson.Record,Lex.Key("Arrival.5"));
    else if((target is HouseDoor91||target is RadioInteraction29||target is Television106||target is InteractiveProp17||target is Cinematic15)&&Needs(Lesson.Use))Show(Lesson.Use,Lex.Key("Arrival.6"));
   }
   if(hint!=null||target||PhotoArchive45.UsingCamera)return;
   if(Needs(Lesson.Book)&&TideCase160.Started)Show(Lesson.Book,Label(Cmd.Book)+Lex.Key("Arrival.7")+Label(Cmd.Next)+" "+Label(Cmd.Next)+Lex.Key("Arrival.8"));
   else if(Needs(Lesson.Walk)&&Time.time>=remindAt[(int)Lesson.Walk])Show(Lesson.Walk,Pad?Lex.Key("Menu.padWalk"):Lex.Key("Arrival.9")+Label(Cmd.Forward)+" "+Label(Cmd.Left)+" "+Label(Cmd.Back)+" "+Label(Cmd.Right)+".");
   else if(Needs(Lesson.Look)&&Time.time>=remindAt[(int)Lesson.Look])Show(Lesson.Look,Lex.Key(Pad?"Menu.padLook":"Arrival.10"));
   else if(Needs(Lesson.Talk)&&story.Total==0&&!Menu16.FreeExploration&&reporter&&
           (reporter.transform.position-new Vector3(0,0,-72)).sqrMagnitude<85&&NearNets()){
    Show(Lesson.Talk,Lex.Key("Arrival.fisher"));
   }
   else if(Needs(Lesson.Book)&&(!Needs(Lesson.Record)||story.Total>0||Campaign163.GetInt("Colares.Interviews1201",0)!=0))
    Show(Lesson.Book,FieldKeys());
   else if(Needs(Lesson.Photo)&&!story.LeavingRoom&&(practice||photos&&photos.CanTeach||Phenomena12.Disturbance>.1f))
    Show(Lesson.Photo,Label(Cmd.Camera)+Lex.Key("Arrival.13")+Label(Cmd.Shutter)+Lex.Key("Arrival.14"));
  }
  static string FieldKeys()=>Label(Cmd.Book)+"  "+Title(Cmd.Book)+"     "+Label(Cmd.Map)+"  "+Title(Cmd.Map);
  bool NearNets(){
   if(!offeredDirections){
    offeredDirections=true;
    directionUntil=Time.time+6;
    foreach(var r in VillageResident10.ActiveResidents)
     if(r&&r.residentName=="Raimundo"){greeter=r;break;}
   }
   return greeter&&Time.time<directionUntil&&(greeter.transform.position-new Vector3(3,0,-70)).sqrMagnitude<18;
  }
  void Show(Lesson lesson,string text){
   if(hint!=null||Time.time<remindAt[(int)lesson])return;
   if(current!=lesson||since==0){current=lesson;since=Time.time;}
   // A timed-out walking lesson should never suppress a letter, lamp or interview.
   if(Time.time-since>7){remindAt[(int)lesson]=Time.time+35;since=0;return;}
   hint=text;
  }
  void OnGUI(){
   if(StoryEvents1211.FieldReading||hint==null||Time.timeScale<=0||!Hints||!Needs(current))return;
   var style=RetroPrompt143.Style(TextPt(Mathf.Clamp(Screen.height/46,14,21)),new Color(.99f,.91f,.73f));
   style.alignment=TextAnchor.MiddleLeft;style.wordWrap=true;
   float w=Mathf.Min(Screen.width*.56f,style.CalcSize(Lex.Content(hint)).x+33);
   float h=style.CalcHeight(Lex.Content(hint),w-26)+12;
   var r=new Rect(Mathf.Round(Screen.width*.035f),Mathf.Round(Screen.height*.855f-h),Mathf.Ceil(w),Mathf.Ceil(h));
   RetroPrompt143.Ink(r,new Color(.024f,.053f,.048f,.93f));
   RetroPrompt143.Ink(new Rect(r.x,r.y,3,h),new Color(.96f,.62f,.26f));
   Lex.Label(new Rect(r.x+14,r.y+5,w-26,h-10),hint,style);
  }
 }
}
