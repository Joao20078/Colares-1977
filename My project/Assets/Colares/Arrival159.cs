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
  public static bool Hints {get;private set;}
  public static bool Skipped=>learned==All;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  static void Init(){
   distance=turn=0;
   learned=PlayerPrefs.GetInt(Progress,0);
   Hints=PlayerPrefs.GetInt(Enabled,1)!=0;
  }
  public static void EnableHints(bool on){
   Hints=on;PlayerPrefs.SetInt(Enabled,on?1:0);PlayerPrefs.Save();revision++;
  }
  public static void Restart(bool replay=true){
   distance=turn=0;learned=0;revision++;PlayerPrefs.SetInt(Progress,0);
   if(replay)EnableHints(true);
  }
  public static void Skip(){learned=All;PlayerPrefs.SetInt(Progress,All);PlayerPrefs.Save();revision++;}
  static bool Needs(Lesson id)=>(learned&(1<<(int)id))==0;
  internal static void Done(Lesson id){
   if(!Hints||!Needs(id))return;
   learned|=1<<(int)id;
   PlayerPrefs.SetInt(Progress,learned);PlayerPrefs.Save();
  }
  internal static void Motion(float meters,float degrees){
   if(!Hints||Skipped)return;
   if(Needs(Lesson.Walk)&&(distance+=meters)>.68f)Done(Lesson.Walk);
   if(Needs(Lesson.Look)&&(turn+=degrees)>9)Done(Lesson.Look);
  }

  Investigation11 story;
  AtmosphericWeather26 sky;
  Cinematic15 film;
  float since,next;
  string hint;
  int generation;
  Lesson current;
  void Start(){
   sky=FindAnyObjectByType<AtmosphericWeather26>();
   film=FindAnyObjectByType<Cinematic15>();
   story=FindAnyObjectByType<Investigation11>();
  }
  void LateUpdate(){
   hint=null;
   if(!Hints||Skipped||Time.timeScale<=0||!story)return;
   if(VillageDialogue10.Speaking){Done(Lesson.Talk);return;}
   if(Notebook107.IsOpen){Done(Lesson.Book);return;}
   if(generation!=revision){generation=revision;next=since=0;}
   if((film&&film.Playing)||StoryEvents1211.Active||InteractionFocus120.Blocked()||!InteractionFocus120.View())return;
   if(!Needs(current)&&since>0){next=Time.time+.25f;since=0;}
   var target=InteractionFocus120.Target();
   if(Time.time<next)return;
   // The key in the lower-left prompt already names the action and target.
   if(target){
    if(target is VillageResident10&&Needs(Lesson.Talk))Show(Lesson.Talk,"Converse com o morador. Use "+Label(Cmd.Up)+" "+Label(Cmd.Down)+" para escolher a pergunta.");
    else if(target is InteractiveProp17 prop&&prop.kind==InteractiveProp17.Kind.Crank&&prop.crankSound==AmbientSound130.Cue.Carretilha&&!TideCase160.Recorded&&Needs(Lesson.Record))
     Show(Lesson.Record,Label(Cmd.Use)+"   •   Gire a carretilha e ouça o intervalo dos estalos.");
    else if(target is RadioInteraction29&&Needs(Lesson.Use))
     Show(Lesson.Use,Label(Cmd.Use)+"   •   Ligue o rádio. "+Label(Cmd.Tune)+" muda a sintonia.");
    else if((target is Investigation11||target is OptionalArchive68||target is FieldArchive134||target is ForestSecrets1174||target is AbandonedInvestigation1192)&&Needs(Lesson.Record))
     Show(Lesson.Record,"Examine a pista. Miguel guarda a anotação no caderno.");
    else if((target is HouseDoor91||target is RadioInteraction29||target is Television106||target is InteractiveProp17||target is Cinematic15)&&Needs(Lesson.Use))Show(Lesson.Use,"Mire no objeto e use a tecla indicada no canto da tela.");
   }
   if(hint!=null||target)return;
   if(Needs(Lesson.Book)&&TideCase160.Started)Show(Lesson.Book,Label(Cmd.Book)+"   •   Abra o caderno. "+Label(Cmd.Next)+" "+Label(Cmd.Next)+" leva até Sinais.");
   else if(Needs(Lesson.Walk))Show(Lesson.Walk,"Siga pela rua com "+Label(Cmd.Forward)+" "+Label(Cmd.Left)+" "+Label(Cmd.Back)+" "+Label(Cmd.Right)+".");
   else if(Needs(Lesson.Look))Show(Lesson.Look,"Mova o mouse para olhar as casas dos dois lados.");
   else if(Needs(Lesson.Light)&&sky&&sky.Evening)Show(Lesson.Light,Label(Cmd.Torch)+"   •   Ligue ou apague a lanterna.");
   else if(Needs(Lesson.Book)&&(!Needs(Lesson.Record)||story.Total>0||PlayerPrefs.GetInt("Colares.Interviews1201",0)!=0))
    Show(Lesson.Book,Label(Cmd.Book)+"   •   Consulte as anotações de Miguel.");
   else if(Needs(Lesson.Photo)&&(story.Total>0||Phenomena12.Disturbance>.1f||!Needs(Lesson.Record)))
    Show(Lesson.Photo,Label(Cmd.Camera)+"   •   Enquadre o local. "+Label(Cmd.Shutter)+" para fotografar.");
  }
  void Show(Lesson lesson,string text){
   if(hint!=null)return;
   if(current!=lesson||since==0){current=lesson;since=Time.time;}
   if(Time.time-since>9){next=Time.time+35;since=0;return;}
   hint=text;
  }
  void OnGUI(){
   if(hint==null||Time.timeScale<=0||!Hints||!Needs(current))return;
   var style=RetroPrompt143.Style(TextPt(Mathf.Clamp(Screen.height/46,14,21)),new Color(.99f,.91f,.73f));
   style.alignment=TextAnchor.MiddleLeft;
   float w=Mathf.Min(Screen.width*.56f,style.CalcSize(new GUIContent(hint)).x+33);
   float h=style.CalcHeight(new GUIContent(hint),w-26)+12;
   var r=new Rect(Screen.width*.035f,Screen.height*.055f,w,h);
   RetroPrompt143.Ink(r,new Color(.024f,.053f,.048f,.93f));
   RetroPrompt143.Ink(new Rect(r.x,r.y,3,h),new Color(.96f,.62f,.26f));
   GUI.Label(new Rect(r.x+14,r.y+5,w-26,h-10),hint,style);
  }
 }
}
