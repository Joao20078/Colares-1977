using UnityEngine;
using static Colares.Controls159;
using Cue=Colares.AmbientSound130.Cue;
namespace Colares {
public sealed class Cinematic15 : MonoBehaviour {
 public Investigation11 investigation;
 public Camera gameplay;
 public Vector3 villageCenter;
 internal Transform FieldPrint=>hangingPrint;
 [SerializeField] Transform bellPull,dialIndex,hangingPrint,carriage;
 Camera cinematic;
 Light bounce;
 StoryExpansion19 expansion;
 AudioListener cinematicListener;
 AudioListener listener;
 Behaviour[] suspended;
 bool[] states;
 bool playing,originalCamera,originalListener;
 float clearAt;
 int next,sequence;
 float elapsed;
 internal Camera Lens=>playing?cinematic:gameplay;
 public Transform Ears=>cinematic?cinematic.transform:gameplay.transform;
 CanoeMotion25 boat;
 Phenomena12 signals;
 CinematicAtmosphere133 atmosphere;
 FoundationPlayer reporter;
 bool canBoard;
 internal bool CanBoard=>!playing&&boat&&gameplay&&Time.time>=nextTrip&&AtPier(gameplay.transform.position)
  &&!StoryEvents1211.Active&&!CinematicAtmosphere133.Visible&&(!signals||!signals.SignalActive);
 float nextTrip;
 public bool AtPier(Vector3 eye)=>eye.x< -62.4f&&eye.x> -70.1f&&Mathf.Abs(eye.z+32)<2.05f&&eye.y>.45f&&eye.y<3.5f;
 void Crossing(float u){
  boat.Sail(u,cinematic,reporter?reporter.cameraMotion:0);
  if(atmosphere)atmosphere.RiverPass(u);
 }
 void DrawCrossing(){
  float u=elapsed/duration;
  float fade=1-Mathf.Clamp01(Mathf.Min(u,1-u)*24);
  RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,fade));
  string caption=Caption();
  var style=CaptionStyle(Mathf.Clamp(Screen.height/38,15,28),Screen.width*.9f,Screen.height*.24f,caption,new Color(.95f,.9f,.78f));
  if(caption.Length>0&&View176.Active.subtitles){
   float h=style.CalcHeight(Lex.Content(caption),Screen.width*.9f)+18;
   RetroPrompt143.Ink(new Rect(0,Screen.height-h,Screen.width,h),new Color(.02f,.03f,.02f,.89f));
   Lex.Label(new Rect(Screen.width*.05f,Screen.height-h,Screen.width*.9f,h),caption,style);
  }
  style.fontSize=Mathf.Clamp(Screen.height/52,12,23);
  Lex.Label(new Rect(Screen.width*.65f,0,Screen.width*.34f,64),Lex.Key("Cinematic.4"),style);
  DrawReader(Screen.width,64,style);
 }
 public bool Playing=>playing;
 public int ActiveSequence=>playing?sequence:-1;
 public static int ClosedFrame {get;private set;}=-1;
 // The same glimmer is heard on the receiver, seen on the river, then lost
 // in the windows. Do not keep the village dimmed when skipping the reel.
 internal static float StreetCut {get;private set;}
 float duration=14; bool prologue; float prologueTime;
 readonly string[] chapterNames={Lex.Key("Cinematic.5"),Lex.Key("Cinematic.6"),Lex.Key("Cinematic.7"),Lex.Key("Cinematic.8"),Lex.Key("Cinematic.9"),Lex.Key("Cinematic.10"),Lex.Key("Cinematic.11"),Lex.Key("Cinematic.12"),Lex.Key("Cinematic.13")};
 readonly int[] thresholds={0,2,4,6,8,10,12,14,16};
 Menu16 titles;
 void Start(){
 titles=FindAnyObjectByType<Menu16>();
 if(!gameplay){var player=FindAnyObjectByType<FoundationPlayer>();if(player)gameplay=player.GetComponentInChildren<Camera>();}
 if(!gameplay){enabled=false;return;}
 reporter=gameplay.GetComponentInParent<FoundationPlayer>();
 var craft=GameObject.Find("RC07 Waterfront/Fishing canoe 2");
 if(craft)boat=craft.GetComponent<CanoeMotion25>();
 signals=FindAnyObjectByType<Phenomena12>();atmosphere=FindAnyObjectByType<CinematicAtmosphere133>();
 var o=new GameObject("Cinematic camera");o.transform.SetParent(transform,false);cinematic=o.AddComponent<Camera>();cinematic.CopyFrom(gameplay);cinematic.targetTexture=null;cinematic.enabled=false;
 listener=gameplay.GetComponent<AudioListener>(); expansion=FindAnyObjectByType<StoryExpansion19>(); cinematicListener=o.AddComponent<AudioListener>();cinematicListener.enabled=false;

 }
 internal int NextFilm=>next;
 float settle,breathingRoom;
 int reviewLanguage;
 // Let the player put the page down before starting a new shot. A page
 // found while reviewing another lead must never inherit its outgoing iris.
 internal void PickedUpPage(){
  settle=0;
  breathingRoom=Time.time+1.65f;
 }
 // The chapter number changes on projection. Collecting a page alone does not
 // announce the next chapter or the epilogue. Keep the room's exit hint available.
 internal bool WaitingForCut=>!playing&&settle>0;
 internal bool ReviewReady=>!playing&&!Menu16.FreeExploration&&
    CampaignDirector174.ReadyToWrite(next,investigation)&&!AtFirstRoom;
 // A on a controller also opens doors. Reserve left on the D-pad for the diary.
 internal static Cmd ReviewButton=>Pad?Cmd.Previous:Cmd.Confirm;
 bool WalkOn=>next is 2 or 4 or 6 && CampaignDirector174.ByField(next,investigation);
 bool watchScene;
 float settleLength;
 string Deduction=>CampaignDirector174.ByField(next,investigation)?Lex.Key("Pace.note"+next):CampaignDirector174.Note(next);
 internal string ReviewHint{
  get{
   string text=Deduction;
   if(View176.Active.holdLine&&settle<=0)return text+"\n"+Label(ReviewButton)+"  "+Lex.Key("Thread.write");
   if(WalkOn&&(settle<=0||!watchScene))return text+"\n"+Label(Cmd.Next)+"  "+Lex.Key("Pace.scene");
   return text;
  }
 }
 float ClosingIris=>settle>0&&settleLength>0&&(!WalkOn||watchScene)?
    Mathf.SmoothStep(0,1,Mathf.InverseLerp(settleLength-.55f,settleLength,settle)):0;
 internal bool AtFirstRoom=>next==1&&!Menu16.FreeExploration&&investigation&&gameplay&&
    CampaignDirector174.ReadyToWrite(1,investigation)&&CampaignDirector174.InLodging(gameplay.transform.position,investigation);
 internal void RestoreFilms(int cursor){Finish();settle=0;breathingRoom=Time.time+.95f;next=Mathf.Clamp(cursor,0,thresholds.Length);nextTrip=0;}
 public void ResetStory(){Finish();settle=breathingRoom=0;next=0;}
 bool readingPaused;
 int language=-1;
 float readingTime,windowStart=-1,windowRate=1;
 bool heldWindow;
 static int SubtitlePt(int baseSize)=>Mathf.Clamp(Mathf.RoundToInt(TextPt(baseSize)*View176.Active.captionScale),14,62);
 static GUIStyle CaptionStyle(int baseSize,float width,float maxHeight,string line,Color color){
  var style=Lex.Style(RetroPrompt143.Style(SubtitlePt(baseSize),color));
  style.wordWrap=true;style.alignment=TextAnchor.MiddleCenter;
  if(!string.IsNullOrEmpty(line)){
   var words=Lex.Content(line);
   while(style.fontSize>14&&style.CalcHeight(words,width)>maxHeight)style.fontSize--;
  }
  return style;
 }
 // Work in shot time, never changing the game clock or the audio listener.
 // A long translation slows the dolly and its synchronized effects together.
 string Caption(){
  if(sequence==9){
   float u=elapsed/duration;
   return u<.23f?Lex.Key("Cinematic.0"):u<.38f?Lex.Key("Cinematic.1"):u<.65f?"":u<.82f?Lex.Key("Cinematic.2"):Lex.Key("Cinematic.3");
  }
  if(!prologue&&sequence==8&&beat==24&&elapsed>=DeskAt&&!ReadingBack)return "";
  string subtitle=prologue?Lex.Key("Cinematic.42"):beat>=0?reel[beat].text:"";
  if(beat==19&&StoryEvents1211.Found(6))subtitle=Lex.Key("Trail.result6");
  if(beat==23&&StoryEvents1211.Found(7))subtitle=Lex.Key("Trail.result7");
  int memory=CampaignDirector174.Reply;
  if(beat==8&&memory!=0)subtitle=CampaignDirector174.Line("dial");
  if(beat==12&&Narrative121.RiverImage)subtitle=Lex.Key("Night.frame");
  if(beat==13)subtitle=Lex.Key(Narrative121.RiverImage?"Night.print":"West.sheet");
  if(beat==21&&memory!=0)subtitle=Narrative121.CrossingNote;
  if(beat==20&&StoryEvents1211.Found(5)&&StoryEvents1211.Found(6))subtitle=Lex.Key("Night.trail");
  if(beat==14)subtitle=Narrative121.Word("carbon");
  if(beat==22&&Campaign163.GetInt("Colares.OffRecord12")!=0)subtitle=Narrative121.Word("promiseNote");
  if(beat==23&&(VillageDialogue10.AnyHelp||Campaign163.GetInt("Colares.Replies179")!=0)&&!StoryEvents1211.Found(7))subtitle=Narrative121.Word("community");
  if(ReadingBack)subtitle=Narrative121.Return17;
  if(sequence==8&&beat==25)subtitle=localTime<.33f?Lex.Key("Via.last"+lead):localTime<AnswerAt(memory)+.015f?"":
   Narrative121.CrossingLine;
  return subtitle;
 }
 static float SecondsFor(string text,bool asian,float speed){
  if(string.IsNullOrEmpty(text))return 0;
  float units=0,pauses=0;
  bool punctuation=false;
  foreach(char c in text){
   if(char.IsLowSurrogate(c))continue;
   if(c=='\n'){pauses+=.28f;continue;}
   if(char.IsWhiteSpace(c)||char.IsControl(c)){units+=.4f;continue;}
   // Count a cluster ("?!", "...") as a single pause. Apostrophes and
   // quotation marks inside the translated line are not sentence breaks.
   float stop=c switch{
    '.' or '…' or '?' or '!' or '。' or '？' or '！'=>.29f,
    ',' or '、' or '，' or '—' or ':' or ';'=>.13f,_=>0
   };
   if(!punctuation)pauses+=stop;
   punctuation=stop>0;
   units+=char.IsPunctuation(c)?.35f:1;
  }
  return Mathf.Max(2.1f,.78f+(pauses+units/(asian?7.4f:15.2f))/Mathf.Clamp(speed,.5f,1.5f));
 }
 void ReadingWindow(out float start,out float end){
  if(prologue){start=0;end=IntroSeconds;return;}
  if(sequence==9){
   float u=elapsed/duration;
   start=duration*(u<.23f?0:u<.38f?.23f:u<.65f?.38f:u<.82f?.65f:.82f);
   end=duration*(u<.23f?.23f:u<.38f?.38f:u<.65f?.65f:u<.82f?.82f:1);
   return;
  }
  if(sequence==8){
   float cut=duration*PressCut,span=duration*(LastCut-PressCut);
   float carbon=duration*LastCut;
   if(elapsed>=carbon){
    float card=Mathf.Lerp(carbon,duration,.52f);
    start=elapsed<card?carbon:card;
    end=elapsed<card?card:duration;
    return;
   }
   float first=cut+span*.33f,last=cut+span*(AnswerAt(CampaignDirector174.Reply)+.015f);
   start=elapsed<DeskAt?0:elapsed<ReturnAt?DeskAt:elapsed<cut?ReturnAt:elapsed<first?cut:elapsed<last?first:last;
   end=elapsed<DeskAt?DeskAt:elapsed<ReturnAt?ReturnAt:elapsed<cut?cut:elapsed<first?first:elapsed<last?last:carbon;
   return;
  }
  float a=duration*CampaignDirector174.Cut(sequence,false),b=duration*CampaignDirector174.Cut(sequence,true);
  start=elapsed<a?0:elapsed<b?a:b;
  end=elapsed<a?a:elapsed<b?b:duration;
 }
 float ReadStep(){
  if(editingCopy)return 0;
  if(Tap(Cmd.Use))readingPaused=!readingPaused;
  ReadingWindow(out float from,out float until);
  float now=prologue?prologueTime:elapsed;
  if(Tap(Cmd.Next)){
   readingPaused=false;
   return Mathf.Max(0,until-now)+.001f;
  }
  if(readingPaused)return 0;
  var prefs=View176.Active;
  bool carbon=sequence==8&&beat==26;
  bool proof=sequence==8&&beat==24&&elapsed>=DeskAt&&!ReadingBack;
  // Time the actual printed lines, including the two separate final cards.
  // Recompute once per shot or language change, not on every repaint.
  if(from!=windowStart||language!=Lex.Language){
   windowStart=from;language=Lex.Language;heldWindow=false;
   string line=carbon?(localTime<.52f?Narrative121.LastLine:Lex.Key("Cinematic.51")):Caption();
   float Budget(string text)=>SecondsFor(Lex.Show(text),Lex.Asian,prefs.readingSpeed);
   readingTime=prefs.subtitles?Budget(line):0;
   if(prologue)readingTime+=Budget(Lex.Key("Menu.inspired"));
   if(proof)readingTime=Budget(Narrative121.Lead(lead))+Budget(Narrative121.Account())+Budget(Lex.Key("Press.close"));
   if(carbon&&localTime>=.52f)readingTime=Budget(line);
   float visible=carbon?(localTime<.52f?.68f:.66f):prologue?.82f:sequence==0&&beat==2?.79f:.96f;
   float available=Mathf.Max(.01f,(until-now)*visible);
   windowRate=readingTime>0?Mathf.Min(1,available/(readingTime+.25f)):1;
  }
  if(prefs.holdLine&&readingTime>0&&!heldWindow&&now>=Mathf.Lerp(from,until,carbon?.61f:.72f)){
   heldWindow=readingPaused=true;return 0;
  }
  return Mathf.Min(Time.deltaTime*windowRate,Mathf.Max(0,until-now)+.0001f);
 }
 void DrawReader(float width,float bar,GUIStyle style){
  if(editingCopy||!readingPaused&&!View176.Active.holdLine&&(!View176.Active.subtitles||!prologue&&elapsed>4.2f))return;
  style.alignment=TextAnchor.MiddleLeft;
  var text=Label(Cmd.Use)+"  "+Lex.Key(readingPaused?"Thread.resume":"Thread.pause")+"    "+Label(Cmd.Next)+Lex.Key("Cinematic.52");
  Lex.Label(new Rect(width*.04f,0,width*.61f,bar),text,style);
 }
 void Update(){
 if(!cinematic)return;
 if(Time.timeScale<=0){if(!playing)settle=0;return;}
 if(playing&&titles&&titles.EndingRoll){if(titles.AdvanceRoll())Finish();return;}
 canBoard=!playing&&InteractionFocus120.Target()==this;
 if(canBoard&&Tap(Cmd.Use)){Arrival159.Done(Lesson.Use);Begin(9);return;}
 if(!playing){
  if(Menu16.FreeExploration||(!CinematicAtmosphere133.Visible&&(!signals||!signals.SignalActive)&&
     !InteractionFocus120.Blocked()&&!StoryEvents1211.Active&&!VillageDialogue10.Speaking&&
     !OptionalArchive68.IsOpen&&!Notebook107.IsOpen&&(!expansion||!expansion.JournalOpen)))AdvanceChapter();
  else settle=0;
  return;
 }
 if(prologue){
  prologueTime+=ReadStep();Opening();

  if(Tap(Cmd.Close)){Finish();return;}
  if(prologueTime>=IntroSeconds||prologueTime>.5f&&Tap(Cmd.Skip)){
   // Both the prologue and the first shot start at zero on separate clocks.
   prologue=false;elapsed=0;windowStart=-1;readingPaused=heldWindow=false;EditShot();
  }
  return;
 }
 if(Tap(Cmd.Close)){Finish();return;}
 float step=ReadStep();
 if(sequence==8){
  if(Tap(Cmd.Skip)){Finish();return;}
  if(editingCopy){
   if(Tap(Cmd.Up)||Tap(Cmd.Down)){
    lead=1-lead;
    AmbientSound130.Play(Cue.Switch,AmbientSound130.Bus.Interface,default,.18f);
   }
   if(Tap(Cmd.Previous)||Tap(Cmd.Next)){
    community=!community;
    AmbientSound130.Play(Cue.Paper,AmbientSound130.Bus.Interface,default,.21f);
   }
   if(Tap(Cmd.Confirm)||Tap(Cmd.Use)){
    editingCopy=false;
    Narrative121.FileCopy(lead,community);
    AmbientSound130.Play(Cue.Paper,AmbientSound130.Bus.Efeitos,default,.38f);
   }
   return;
  }
  if(elapsed<DeskAt&&elapsed+step>=DeskAt){
   elapsed=DeskAt;editingCopy=true;EditShot();return;
  }
 }
 elapsed+=step;
 if(sequence==9){
  if(!boat||elapsed>=duration){
   if(boat&&signals&&!Menu16.FreeExploration)signals.RecordObservation(64);
   Finish();return;
  }
  Crossing(elapsed/duration);return;
 }
 if(sequence==8&&elapsed>=duration&&titles&&titles.isActiveAndEnabled){titles.OpenRoll();return;}
 if(elapsed>=duration||Tap(Cmd.Skip)){Finish();return;}
 EditShot();
 }
 // The cut, its sound and the physical action all use the same local clock.
 readonly struct Beat {
  public readonly string text;
  public readonly AmbientSound130.Cue cue;
  public Beat(string line,AmbientSound130.Cue sound){text=line;cue=sound;}
 }
 static readonly Beat[] reel={
  new(Lex.Key("Cinematic.15"),Cue.Engine),
  new(Lex.Key("Cinematic.16"),Cue.Batel),
  new(Lex.Key("Cinematic.17"),Cue.Paper),

  new(Lex.Key("Cinematic.18"),Cue.Creak),
  new(Lex.Key("Cinematic.19"),Cue.Wake),
  new(Lex.Key("Cinematic.20"),Cue.Leaves),

  new(Lex.Key("Cinematic.21"),Cue.Switch),
  new(Lex.Key("Cinematic.22"),Cue.Static),
  new(Lex.Key("Cinematic.23"),Cue.Wire),

  new(Lex.Key("Cinematic.24"),Cue.Wake),
  new("",Cue.Signal),
  new(Lex.Key("Cinematic.25"),Cue.Creak),

  new(Lex.Key("West.turn"),Cue.Leaves),
  new(Lex.Key("Cinematic.27"),Cue.Wood),
  new(Lex.Key("Cinematic.28"),Cue.Paper),

  new(Lex.Key("Cinematic.29"),Cue.Wick),
  new("",Cue.Bell),
  new(Lex.Key("Cinematic.30"),Cue.Wire),

  new(Lex.Key("Cinematic.31"),Cue.Creak),
  new(Lex.Key("Cinematic.32"),Cue.Wood),
  new(Lex.Key("Cinematic.33"),Cue.Leaves),

  new(Lex.Key("Cinematic.34"),Cue.Paper),
  new(Lex.Key("Cinematic.35"),Cue.Switch),
  new(Lex.Key("Cinematic.36"),Cue.Wood),

  new(Lex.Key("Cinematic.37"),Cue.Paper),
  new(Lex.Key("Cinematic.38"),Cue.Wake),
  new("",Cue.Leaves)
 };
 const float IntroSeconds=6.3f;
 int beat=-1;
 float localTime;
 // Duck the score before a diegetic answer, without restarting the deck.
 internal float ScoreRoom {
  get {
   if(playing&&readingPaused)return .14f;
   if(editingCopy)return .28f;
   if(!playing||prologue)return 1;
   float t=localTime;
   if(ReadingBack||beat==26)return .18f;
   if(beat==25)return Mathf.Lerp(1,.11f,Mathf.SmoothStep(0,1,(t-.13f)*6));
   if(beat==16||beat==19||beat==10)
    return Mathf.Lerp(1,.055f,ListeningGap);
   if(beat==8||beat==17||beat==12)
    return 1-.79f*Mathf.SmoothStep(0,1,t*5)*Mathf.SmoothStep(0,1,(1-t)*5);
   return 1;
  }
 }
 // These intervals follow shot time, so a paused reader never triggers an echo.
 internal float ListeningGap {
  get {
   if(!playing||prologue||sequence==9||beat is not (10 or 16 or 19))return 0;
   float t=localTime;
   return Mathf.SmoothStep(0,1,(t-.11f)*4)*Mathf.SmoothStep(0,1,(.96f-t)*6);
  }
 }
 Vector3 indexRest,carriageRest;
 Quaternion pullRest,printRest;
 float playerFov;
 VillageResident10 witness;
 Vector3 witnessForward,witnessRight;
 int phase;
 Vector3 portraitOrigin,portraitAxis;
 void ReleaseWitness(){
  if(witness){witness.Recounting=false;witness.Glance=0;witness.Reach=0;}
  witness=null;
 }
 // Sample the resident where they actually are. Only hold the pose during the
 // insert. A blocked sightline falls back to the original establishing shot.
 void FindWitness(int who){
  if(who<0)return;
  foreach(var actor in VillageResident10.ActiveResidents){
   if(!actor||!actor.isActiveAndEnabled||Objectives1201.ResidentIndex(actor.residentName)!=who)continue;
   var root=actor.transform;
   Vector3 face=root.position+Vector3.up*1.55f;
   if(actor.TryGetComponent<ResidentAnimation14>(out var rig)&&rig.head){
    float height=Mathf.Clamp(rig.head.position.y-root.position.y+.025f,1.38f,1.78f);
    face.y=root.position.y+height;
   }
   var forward=root.forward;
   // Raimundo's porch has broad leaves on the right of the approach.
   var side=root.right*(who==2||who==3||who==5?-1:1);
   for(int a=0;a<5;a++){
    var along=(forward+side*(a==0?.56f:a==1?-.45f:a==2?0:a==3?.85f:-.8f)).normalized;
    var length=a>2?.89f:who==2?1.12f:1.39f;
    if(Physics.SphereCast(face+along*.22f,.085f,along,out var hit,length-.22f,~0,QueryTriggerInteraction.Ignore)
       &&!hit.transform.IsChildOf(root))continue;
    witness=actor;witnessForward=forward;witnessRight=root.right;
    portraitAxis=along*length;portraitOrigin=face;
    witness.Recounting=true;
    return;
   }
   break;
  }
 }
 void FaceWitness(float t){
  var up=Vector3.up;
  float sign=Vector3.Dot(portraitAxis,witnessRight)>0?1:-1;
  float breathe=Reduced?0:Mathf.SmoothStep(0,1,Mathf.InverseLerp(.09f,.91f,t));
  bool copy=sequence==8;
  float glance=sequence==2?.28f:sequence==5?.82f:sequence==6?.55f:.16f;
  witness.Glance=copy?Mathf.Lerp(.37f,0,Mathf.SmoothStep(0,1,t*1.6f)):
       glance*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.4f,.85f,t));
  witness.Reach=copy?.22f*(1-breathe):.12f+glance*.47f*breathe;
  float glanceBack=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.52f,.93f,t));
  if(copy&&!Reduced)witness.Reach+=.09f*Mathf.Sin(breathe*Mathf.PI);
  Vector3 at=portraitOrigin+portraitAxis*(1-.095f*breathe)+up*(copy?-.032f:sequence==2?.085f:.045f);
  Vector3 aim=portraitOrigin-up*(copy?Mathf.Lerp(.165f,.055f,Reduced?1:glanceBack):.105f)
    -witnessRight*sign*(copy?.094f:.19f);
  cinematic.transform.SetPositionAndRotation(at,Quaternion.LookRotation(aim-at));
  cinematic.fieldOfView=(portraitAxis.sqrMagnitude<1?57:44)-breathe*2.5f;
 }
 void SetStage(){
  beat=-1;localTime=0;phase=0;
  if(dialIndex)indexRest=dialIndex.localPosition;
  if(carriage)carriageRest=carriage.localPosition;
  if(bellPull)pullRest=bellPull.localRotation;
  if(hangingPrint)printRest=hangingPrint.localRotation;
  readerShot=false;
  int subject=sequence switch{1=>0,2=>2,5=>3,6=>4,_=>-1};
  if(subject>=0)FindWitness(subject);
  if((witness||sequence==2||sequence==8)&&!bounce){
   var fill=new GameObject("Luz refletida do cais");
   fill.transform.SetParent(cinematic.transform,false);
   bounce=fill.AddComponent<Light>();
   bounce.range=2.48f;bounce.color=new Color(1,.782f,.554f);
   bounce.shadows=LightShadows.None;bounce.enabled=false;
  }
  playerFov=gameplay.fieldOfView;
  cinematic.fieldOfView=playerFov;
  if(sequence<9){
   if(prologue)Opening();else EditShot();
  }
 }
 void ClearStage(){
  StreetCut=0;
  if(bounce)bounce.enabled=false;
  ReleaseWitness();
  if(dialIndex)dialIndex.localPosition=indexRest;
  if(carriage)carriage.localPosition=carriageRest;
  if(bellPull)bellPull.localRotation=pullRest;
  if(hangingPrint)hangingPrint.localRotation=printRest;
  if(atmosphere)atmosphere.EndReel();
  if(cinematic)cinematic.fieldOfView=playerFov;
 }
 void Frame(Vector3 from,Vector3 end,Vector3 aim,Vector3 then,float angle,float shift=0,float tilt=0){
  float u=Mathf.SmoothStep(0,1,localTime);
  // Hold the subject briefly before the cut, especially at the bell and the forest print.
  if(beat==4||beat==16||beat==20)u=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.04f,.88f,localTime));
  float motion=Reduced?0:reporter?reporter.cameraMotion:0;
  Vector3 p=Vector3.Lerp(from,end,u);
  var target=Vector3.Lerp(aim,then,u);
  // A shallow arc around close details keeps the focal point registered.
  if(!Reduced&&beat is 7 or 13 or 16 or 20 or 22){
   var tangent=Vector3.Cross(Vector3.up,target-p).normalized;
   p+=tangent*(.036f*4*u*(1-u));
  }
  var r=Quaternion.LookRotation(target-p,Vector3.up);
  if(tilt!=0&&motion>0){
   p.y+=.053f*motion*tilt*Mathf.Sin(elapsed*1.72f+prologueTime);
   r*=Quaternion.Euler(0,0,.9f*motion*tilt*Mathf.Sin(elapsed*1.2f+prologueTime));
  }
  cinematic.transform.SetPositionAndRotation(p,r);
  cinematic.fieldOfView=angle+shift*u;
 }
 void Opening(){
  localTime=Mathf.Clamp01(prologueTime/IntroSeconds);
  Frame(new(-105,.51f,-22),new(-91,1.13f,-26),new(-64,.77f,-24),new(-61,1.55f,-30),42,-4,.86f);
 }
 void EditShot(){
  float time=Mathf.Clamp01(elapsed/duration);
  float cut=sequence==8?PressCut:CampaignDirector174.Cut(sequence,false);
  float last=sequence==8?LastCut:CampaignDirector174.Cut(sequence,true);
  int part=time<cut?0:time<last?1:2;
  localTime=Mathf.InverseLerp(part==0?0:part==1?cut:last,part==0?cut:part==1?last:1,time);
  int id=sequence*3+part;
  float t=localTime;
  float pulse=Mathf.Pow(Mathf.Sin(t*Mathf.PI),2);
  bool changed=beat!=id;
  if(changed){StreetCut=0;beat=id;phase=0;if(atmosphere)atmosphere.EndReel();}
  if(changed&&witness&&part>0&&id!=4)ReleaseWitness();
  if(ReadingBack&&!readerShot){
   readerShot=true;
   FindWitness(Narrative121.Reader17);
   AmbientSound130.Play(Cue.Paper,AmbientSound130.Bus.Efeitos,default,.25f);
  }
  if(bounce){
   bool portrait=witness;
   bool receiver=id==7||id==8;
   bounce.enabled=portrait||receiver;
   if(receiver){
    bounce.transform.localPosition=new Vector3(-.34f,.33f,-.042f);
    bounce.intensity=id==7?.69f:.68f;
   }
   if(portrait){
    bounce.transform.localPosition=new Vector3(.39f,.073f,.015f);
    bounce.intensity=id==3?.76f:id==4?.36f:.53f;
   }
  }
  Vector3 point=default;
  bool closeUp=witness&&(id==6||id==15||id==18||ReadingBack);
  if(closeUp){
   float u=ReadingBack?Mathf.InverseLerp(ReturnAt,duration*PressCut,elapsed):t;
   FaceWitness(u);
  }else switch(id){
   case 0:{
    // Below the gunwale at first. Lift from the reflected lamp to the pier.
    Frame(new(-84,.52f,-38),new(-71,1.32f,-34.7f),new(-68,.11f,-32),new(-59.5f,1.94f,-31.7f),49,-3,.46f);
    if(phase==0&&t>.54f){phase=1;SoundAtHull(cinematic.transform,false);}
    if(phase==1&&t>.69f){phase=2;SoundAtHull(cinematic.transform,false);}
    break;
   }
   case 1:
    if(VillageSet159.AtLanding(gameplay.transform.position))
     Frame(new(-5.12f,.79f,-96.36f),new(-3.93f,1.12f,-93.86f),new(-2.6f,.47f,-93.22f),new(-2.87f,1.9f,-82.38f),53,1,.19f);
    else Frame(new(-63.9f,1.22f,-32),new(-59.87f,1.86f,-32),new(-54.5f,1.4f,-31),new(-53,2.05f,-25.2f),58,2,.34f);break;
   case 2:{
   // From the room to the street. The last frame shares Miguel's real lens and pose.
   float u=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.09f,.96f,t));
   var eye=gameplay.transform;
   var start=eye.position+new Vector3(-.62f,.18f,1.18f);
    bool south=VillageSet159.AtLanding(eye.position);
   var aim=Quaternion.LookRotation((south?new Vector3(-2.46f,.13f,-92.72f):new Vector3(-9.9f,1.95f,-65))-start);
   float pass=Reduced?1:u;
   var at=Vector3.Lerp(start,eye.position,pass);
   // The mooring gives way to the sale on the left, then the player's axis.
   // End on the actual gameplay pose, even at an accessibility-adjusted FOV.
   var direction=Quaternion.Slerp(aim,eye.rotation,pass);
   if(south&&!Reduced){
    var sale=Quaternion.LookRotation(new Vector3(-5.38f,1.64f,-71.19f)-at);
    float glance=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.57f,t))*
     (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.61f,.96f,t)));
    direction=Quaternion.Slerp(direction,sale,glance*.84f);
   }
   cinematic.transform.SetPositionAndRotation(at,direction);
   cinematic.fieldOfView=Mathf.Lerp(49,playerFov,pass);
   if(phase==0&&t>.34f){
    phase=1;
    AmbientSound130.Play(Cue.Creak,AmbientSound130.Bus.Ambiente,south?new Vector3(-1.41f,.65f,-92.59f):new Vector3(-6.2f,1.1f,-65),.36f,true,.86f);
   }
   break;
  }
   case 3:case 4:{
    if(!witness){Frame(new(-55,1.85f,-32),new(-57,1.92f,-32),new(-62,1.5f,-31),new(-64,1.6f,-31),44);break;}
    Vector3 face=witness.transform.position+Vector3.up*1.52f;
    witness.Glance=part==0?.15f*(1-t):Mathf.SmoothStep(0,1,Mathf.InverseLerp(.23f,.77f,t));
    witness.Reach=part==0?Mathf.SmoothStep(0,.57f,t):Mathf.Lerp(.57f,1,Mathf.SmoothStep(0,1,t));
    var offset=witnessForward*(part==0?1.24f:.98f)+witnessRight*(part==0?1.13f:-.32f);
    if(Physics.SphereCast(face,.09f,offset.normalized,out var obstruction,offset.magnitude,~0,QueryTriggerInteraction.Ignore)
      &&!obstruction.transform.IsChildOf(witness.transform))offset=offset.normalized*Mathf.Max(.75f,obstruction.distance-.17f);
    var focus=face-Vector3.up*(part==0?.129f:.009f)+witnessRight*(part==0?-.21f:.12f);
    Frame(face+offset,face+offset*.942f,focus,focus+witnessRight*.077f,part==0?47:38,-2);
    break;
   }
   case 5:if(witness)witness.Reach=1-Mathf.SmoothStep(0,1,t*3);Frame(new(-50,1.24f,-32),new(-48,1.86f,-32),new(-28,1.44f,-31),new(-14,4.6f,-35),37,7);break;
   case 6:Frame(new(-2.05f,1.79f,109),new(-3.54f,1.69f,110.87f),new(-7,4.79f,114),new(-6.13f,1.284f,114),41,4);break;
   case 7:case 8:{
    var panel=new Vector3(-6.152f,1.121f,113.746f);
    point=panel;
    if(dialIndex)dialIndex.localPosition=indexRest+Vector3.right*(part==1?
     Mathf.SmoothStep(0,.143f,t):Mathf.SmoothStep(.143f,0,t)+.007f*pulse*Mathf.Sin(t*85));
    if(part==1)Frame(panel+new Vector3(.23f,.083f,-.55f),panel+new Vector3(.046f,.019f,-.459f),panel,panel+Vector3.right*.052f,32,-5);
    else{
     Frame(new(-6.86f,1.377f,112.87f),new(-7.01f,1.406f,112.66f),panel,new(-6.11f,1.068f,113.9f),36,6);
     // The back of the dial lights up before the room does.
     if(atmosphere)atmosphere.ReelLight(panel+new Vector3(.24f-.58f*t,.08f,-.21f),pulse*.155f,false,false);
     // Two pulses, a gap, then an answer in the radio or behind the lens.
     if(phase==0&&t>.17f){phase=1;SoundAtHull(cinematic.transform,false);}
     if(phase==1&&t>.265f){phase=2;SoundAtHull(cinematic.transform,false);}
     if(phase==2&&t>.73f){
      phase=3;
      if(CampaignDirector174.Reply==2)SoundAtHull(cinematic.transform,true);
      else AmbientSound130.Play(Cue.Wood,AmbientSound130.Bus.Efeitos,point,.43f,true,.71f);
     }
    }
    break;
   }
   case 9:case 10:{
    float u=(part+t)*.5f;
    float dip=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.68f,.95f,u));
    // Its image runs towards shore while the source retreats upstream.
    point=new(-83+4*u,1.9f+3.6f*Mathf.Sin(u*Mathf.PI)-1.56f*dip,-26+17*u);
    if(part==1){
     point.x-=6*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.48f,.75f,t));
     if(phase==0&&t>.54f){phase=1;SoundAtHull(cinematic.transform,true);}
    }
    if(atmosphere)atmosphere.ReelLight(point,Mathf.Clamp01(5*Mathf.Min(u,1-u)),part==1,true);
    if(part==0)Frame(new(-65,1.16f,-32),new(-66,1.09f,-31.85f),new(-70,-.35f,-29.6f),new(-77,.42f,-22),47,-3,.25f);
    if(part==1&&atmosphere){
     atmosphere.Countercurrent(new Vector3(-76+5*t,-.19f,-16-9*t),pulse);
    }
    if(part==1)Frame(new(-66.41f,1.66f,-32),new(-66.41f,1.79f,-32),point-Vector3.up*2,point+Vector3.up*.2f,40,-9,.12f);
    break;
   }
   case 11:{
    var trail=Vector3.Lerp(new Vector3(-79,-.19f,-9),new(-71,-.19f,-28),Mathf.SmoothStep(0,1,t));
    if(atmosphere)atmosphere.Afterglow(trail,t);
    Frame(new(-65.8f,1.98f,-31.98f),new(-66.54f,1.89f,-32),new(-76,.44f,-16),new(-71,.04f,-28),45,1);
    break;
   }
   case 12:{
    // The same bend is reachable on foot from the clinic. The light stops
    // just before the cut to the registration sheet.
    point=new(-24.6f-4*t,1.62f-.59f*t,101.6f-.61f*t);
    Frame(new(-14.8f,1.41f,102.55f),new(-18.6f,1.59f,102.75f),
     new(-23,.48f,101.4f),new(-29,1.5f,101.1f),54,-9,.21f);
    if(atmosphere)atmosphere.ReelLight(point,pulse*.87f,true,false);
    if(t>.43f&&phase==0){
     phase=1;AmbientSound130.Play(Cue.CanopyReply,AmbientSound130.Bus.Fenomenos,point+Vector3.up*3,.51f,true,.87f);
    }
    break;
   }
   case 13:Frame(new(-12.41f,1.58f,116.57f),new(-12.63f,1.47f,116.78f),new(-12.664f,1.153f,117.51f),new(-13.09f,1.228f,117.56f),38,0);break;
   case 14:{
    // One interrupted street, from the clinic to the shop. The shutters
    // answer across the road a moment after the lights go down.
    float fade=Mathf.SmoothStep(0,1,t*3.8f)*Mathf.SmoothStep(0,1,(1-t)*3.4f);
    StreetCut=fade*(AmbientSound130.ReduceFlashes?.24f:.94f);
    point=new(9-18*t,2.37f,115.5f);
    Frame(new(2.94f,1.67f,103),new(.71f,1.56f,104.17f),new(7.8f,1.77f,113),new(-7.32f,1.97f,112),60,-3);
    if(atmosphere)atmosphere.ReelLight(point,pulse*.92f,true,false);
    if(t>.22f&&phase==0){phase=1;AmbientSound130.Play(Cue.Veneziana,AmbientSound130.Bus.Efeitos,new(9,2,112),.49f,true);}
    if(t>.53f&&phase==1){phase=2;AmbientSound130.Play(Cue.Shutters,AmbientSound130.Bus.Efeitos,new(-7,2,111),.42f,true);}
    break;
   }
   case 15:Frame(new(.18f,1.564f,180.54f),new(.023f,1.393f,182.39f),new(-.43f,1.55f,187),new(-2.5f,1.22f,186.8f),44,-5);break;
   case 16:{
    point=new(-1.21f,1.42f,179.274f);
    // The shadow travels on, though the rope has come to rest.
    float tension=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.26f,.53f,t));
    if(bellPull)bellPull.localRotation=pullRest*Quaternion.Euler(0,0,(Reduced?6:18)*Mathf.Sin(13*t)*tension);
    if(phase==0&&t>.62f){
     phase=1;
     AmbientSound130.Play(Cue.Wood,AmbientSound130.Bus.Fenomenos,new(-2.3f,1.7f,185.6f),.32f,true,.71f);
    }
    Frame(new(-.155f,1.574f,180.54f),new(-.47f,1.536f,180.379f),point-Vector3.up*.08f,point+Vector3.up*.07f,40,1);
    float sweep=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.24f,.94f,t));
    if(atmosphere)atmosphere.ReelLight(new(-2.51f+1.85f*sweep,1.05f+1.25f*sweep,179.98f),
      pulse*(AmbientSound130.ReduceFlashes?.32f:.76f),false,false);
    break;
   }
   case 17:{
    point=new(-1.38f+1.15f*t,1.62f+.45f*t,200+6*t);
    Frame(new(-2.08f,1.62f,193.91f),new(-.34f,1.47f,196.14f),new(-1,1.47f,202.5f),new(-.1f,1.89f,211),48,-8);
    if(atmosphere)atmosphere.ReelLight(point,pulse,true,false);
    Knock(t,new(-5.21f,1.1f,190),Cue.Wood,2);
    if(CampaignDirector174.Reply==1&&phase==2&&t>.79f){
     phase=3;SoundAtHull(cinematic.transform,true);
    }
    break;
   }
   case 18:Frame(new(189.07f,.769f,7.8f),new(192.28f,1.12f,8),new(192.3f,.23f,8.2f),new(199,.93f,8),56,-5,.36f);break;
   case 19:{
    // Stop at the bank. The second step sounds on dry land behind the lens.
    float halt=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.34f,t));
    float turnBack=Reduced?0:Mathf.SmoothStep(0,1,Mathf.InverseLerp(.73f,.98f,t));
    point=new(197.5f-1.86f*Mathf.Sin(t*3.14f),1.36f,16+t*6);
    if(phase==0&&t>.32f){
     phase=1;AmbientSound130.Play(Cue.AnsweringSteps,AmbientSound130.Bus.Fenomenos,new(197,1,14),.5f,true,.83f);
    }
    if(phase==1&&t>.76f){
     phase=2;
     AmbientSound130.Play(Cue.Grass,AmbientSound130.Bus.Fenomenos,new(193.43f,.19f,6.33f),.24f,true,.76f);
    }
    Vector3 bank=new(194.2f+.66f*halt,1.57f+.09f*halt,8);
    var stare=new Vector3(197-1.46f*turnBack,.64f+.56f*halt,17+2*halt);
    Frame(bank,bank,stare,stare,47,-4);
    if(atmosphere)atmosphere.ReelLight(point,pulse*Mathf.SmoothStep(0,1,(.71f-t)*8),true,false);
    break;
   }
   case 20:{
    if(hangingPrint){
     float pendulum=(Reduced?.25f:1)*Mathf.Exp(-2.1f*t)*Mathf.SmoothStep(0,1,t*9)*(1-Mathf.SmoothStep(0,1,(t-.75f)*4));
     hangingPrint.localRotation=printRest*Quaternion.Euler(14*Mathf.Sin(t*9)*pendulum,19*Mathf.Sin(12*t)*pendulum,0);
    }
    Frame(new(237.24f,1.81f,35.32f),new(237.98f,1.94f,36.26f),new(238.13f,1.891f,37),new(238,1.92f,37),38,-5);break;
   }
   case 21:Frame(new(238.1f,1.464f,35.17f),new(237.78f,1.34f,34.86f),new(238,1.33f,32.33f),new(238,1.44f,30),49,-4);break;
   case 22:case 23:case 24:{
    point=new(-13.18f,1.31f,117.56f);
    if(carriage){
     float step=Mathf.Floor(t*13)/13;
     float shift=id==22?.068f-.123f*step:id==23?Mathf.SmoothStep(-.055f,0,t):0;
     if(id==24&&elapsed>DeskAt&&!ReadingBack){
      var typing=Mathf.Clamp01((elapsed-DeskAt)/2.6f);
      shift=.06f-.12f*Mathf.Floor(typing*12)/12;
      Knock(typing,point,Cue.Switch,12);
     }
     carriage.localPosition=carriageRest+new Vector3(shift,id==23?.011f*pulse:0,0);
     if(id==22)Knock(t,point,Cue.Switch,13);
    }
    if(id==23&&StoryEvents1211.Found(7)&&atmosphere){
     // The unassigned sound of the filament follows the last print home.
     atmosphere.ReelLight(point+new Vector3(.07f,.46f,-.39f),pulse*.43f,false,false);
     if(phase==0&&t>.25f){phase=1;AmbientSound130.Play(Cue.Filament,AmbientSound130.Bus.Fenomenos,point,.16f,true,.87f);}
    }
    if(ReadingBack){
     float save=localTime;
     localTime=Mathf.InverseLerp(ReturnAt,duration*PressCut,elapsed);
     Frame(new(-12.41f,1.58f,116.57f),new(-12.53f,1.52f,116.68f),new(-12.664f,1.153f,117.51f),point,45,-4);
     localTime=save;
    }
    else if(id==22)Frame(new(-13.62f,1.456f,117.025f),new(-13.463f,1.406f,117.19f),point,point+Vector3.up*.04f,36,-5);
    else if(id==23)Frame(new(-12.62f,1.69f,116.92f),new(-13.01f,1.71f,116.76f),point,point,43,-8);
    else Frame(new(-13.212f,1.474f,117.074f),new(-13.196f,1.456f,117.207f),point+new Vector3(0,.052f,.14f),point+new Vector3(0,.087f,.14f),34,-5);
    break;
   }
   case 25:case 26:{
    // One continuous departure, even as the final card comes up.
    localTime=Mathf.InverseLerp(PressCut,1,time);
    if(!Reduced)localTime=Mathf.SmoothStep(0,1,localTime);
    int memory=CampaignDirector174.Reply;
    // No cut between the wake and the final card. Let the boat drift,
    // looking for the source on shore or lowering the lens to the water.
    Vector3 lastLook=memory==1?new(-67,.31f,-30):memory==2?new(-53,2.1f,-25):new(-58,2.71f,-32);
    Frame(new(-74,1.36f,-31),new(-99,1.63f,-26),new(-58,1.45f,-32),lastLook,
     48,memory==0?6:-7,Reduced?0:.54f);
    localTime=t;
    if(id==25){
     var lens=cinematic.transform;
     // Celina heard the answer before Miguel moved. On that route,
     // let it arrive from the departing boat BEFORE the two shore knocks.
     bool reversed=memory==1&&Narrative121.Corroborated;
     if(phase<1&&t>(reversed?.29f:.315f)){phase=1;SoundAtHull(lens,reversed);}
     if(phase<2&&t>(reversed?.47f:.361f)){phase=2;SoundAtHull(lens,false);}
     if(phase<3&&t>AnswerAt(memory)){
      phase=3;
      if(reversed)SoundAtHull(lens,false);
      else if(memory==1){
       var answer=lens.position+lens.forward*5+Vector3.down;
       AmbientSound130.Play(Cue.Wood,AmbientSound130.Bus.Fenomenos,answer,.6f,true,.73f);
      }else if(memory==2&&Narrative121.Corroborated){
       AmbientSound130.Play(Cue.Wood,AmbientSound130.Bus.Fenomenos,lens.position+Vector3.down*1.2f,.46f,true,.69f);
      }else SoundAtHull(lens,true);
     }
     float wake=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,.53f,t))*
        Mathf.SmoothStep(0,1,Mathf.InverseLerp(.76f,.62f,t));
     if(AmbientSound130.ReduceFlashes)wake*=.22f;
     if(atmosphere&&wake>0){
      if(memory==1)atmosphere.Countercurrent(new Vector3(-70-12*t,-.19f,-31+5*t),wake);
      else atmosphere.ReelLight(new(-69-7*t,.51f,-30+4*t),wake*.83f,memory==0,true);
     }
     else if(atmosphere&&t>=.76f)atmosphere.EndReel();
    }
    break;
   }
  }
  if(id==26&&phase==0&&t>.21f){
   phase=1;
   AmbientSound130.Play(Cue.Paper,AmbientSound130.Bus.Efeitos,cinematic.transform.position+cinematic.transform.forward*.42f,.28f,true,.76f);
  }
  // Let the chapel and creek start in silence. No stock sting on the cut.
  if(changed&&id!=19&&id!=17&&id!=10){
   var sound=reel[id].cue;
   AmbientSound130.Play(sound,AmbientSound130.Bus.Efeitos,point==default?cinematic.transform.position+cinematic.transform.forward*2:point,
    id==26?.09f:.34f,true,sequence==5?.69f:1);
  }
 }
 // The unanswered crossing has a longer silence. The subtitle must not
 // reveal the reply before Miguel hears it.
 static float AnswerAt(int memory)=>memory==2?.735f:memory==1&&Narrative121.Corroborated?.545f:.612f;
 const float DeskAt=4.4f,ReturnAt=15.8f,PressCut=.535f,LastCut=.766f;
 bool ReadingBack=>sequence==8&&beat==24&&elapsed>=ReturnAt;
 bool readerShot;
 bool editingCopy;
 int lead;
 bool community;
 static void SoundAtHull(Transform lens,bool answer){
  var where=lens.position+ (answer?-lens.forward*.52f-lens.right*.46f:lens.right*.89f+ lens.forward*.73f)-Vector3.up*.37f;
  AmbientSound130.Play(answer?Cue.Wood:Cue.Costado,AmbientSound130.Bus.Efeitos,where,answer?.49f:.32f,true,answer?.72f:.96f);
 }
 void Knock(float t,Vector3 place,Cue cue,int count=3){
  int n=Mathf.FloorToInt(t*count+.72f);
  if(n<=phase)return;
  phase=n;
  AmbientSound130.Play(cue,AmbientSound130.Bus.Efeitos,place,.286f,true,.805f+n%3*.097f);
 }
 void AdvanceChapter(){
  if(playing)return;
  int total=investigation?investigation.Total:0;
  if(Menu16.FreeExploration){
   while(next<thresholds.Length&&total>=thresholds[next])next++;
   if(next==thresholds.Length&&!Narrative121.Filed)Narrative121.FileCopy(0);
   return;
  }
  // Loaded slots restore the projection cursor explicitly. Never infer a film from a count.
  if(next>=thresholds.Length){settle=0;return;}
  if(next>0){
   if(!ReviewReady){settle=0;return;}
   if(StoryEvents1211.InField||AnomalyDirector.Active||FoundationPlayer.Reaching||
      VillageDialogue10.ClosedFrame==Time.frameCount||PhotoArchive45.UsingCamera){settle=0;return;}
   // The observations themselves advance the report. Never consume the
   // action that just dismissed a line, picked up a page or closed the finder.
   if(Investigation11.LastCollectionFrame==Time.frameCount||ClosedFrame==Time.frameCount||
      PhotoArchive45.ClosedFrame==Time.frameCount)return;
   bool confirm=Tap(ReviewButton);
   bool requestScene=WalkOn&&Tap(Cmd.Next);
   if(settle>0&&reviewLanguage!=Lex.Language)settle=0;
   if(settle<=0){
    watchScene=false;
    if(View176.Active.holdLine&&!confirm&&!requestScene)return;
    reviewLanguage=Lex.Language;
    // Reserve a full reading window plus the outgoing iris. Do not drop
    // a manual request for a scene made during the pickup animation.
    settleLength=Mathf.Max(CampaignDirector174.PauseBefore(next),
      SecondsFor(Lex.Show(Deduction),Lex.Asian,View176.Active.readingSpeed))+.66f;
    Phenomena12.Rest(8);
   }
   if(requestScene)watchScene=true;
   if(confirm||requestScene)settleLength=Mathf.Min(settleLength,settle+.72f);
   if(Time.time<breathingRoom){
    // Review requests are latched even at the end of a pickup.
    settle=Mathf.Max(settle,.001f);return;
   }
   settle+=Mathf.Min(.1f,Time.deltaTime);
   if(settle<settleLength)return;
   if(WalkOn&&!watchScene){
    CampaignDirector174.Sign(next,investigation);
    Phenomena12.Rest(CampaignDirector174.Recovery(next*2));
    next++;settle=0;ClosedFrame=Time.frameCount;Campaign163.Request();
    return;
   }
  }
  if(next>0)CampaignDirector174.Sign(next,investigation);
  settle=0;Begin(next++);
 }
 void Begin(int index){
 settle=0;sequence=index;elapsed=0;prologue=index==0;prologueTime=0;playing=true;
 editingCopy=false;lead=0;community=false;readingPaused=false;language=-1;windowStart=-1;heldWindow=false;
 duration=index switch{9=>28,0=>15,8=>42,7=>17,6=>16.8f,5=>16.2f,4=>15.1f,3=>15.9f,2=>15.8f,_=>16};
 if(index==9){boat.CastOff();canBoard=false;Phenomena12.Rest(duration+10);}
 originalCamera=gameplay.enabled;originalListener=listener&&listener.enabled;
 var player=gameplay.GetComponentInParent<CharacterController>();
 var root=player?player.gameObject:gameplay.gameObject;
 var list=new System.Collections.Generic.List<Behaviour>();
 foreach(var m in root.GetComponentsInChildren<MonoBehaviour>())if(m!=this&&(m is FoundationPlayer||m is PhotoArchive45))list.Add(m);
 suspended=list.ToArray();states=new bool[suspended.Length];
 for(int i=0;i<suspended.Length;i++){states[i]=suspended[i].enabled;suspended[i].enabled=false;}
 cinematic.transform.SetPositionAndRotation(gameplay.transform.position,gameplay.transform.rotation);
 gameplay.enabled=false;cinematic.enabled=true;if(listener)listener.enabled=false;if(cinematicListener)cinematicListener.enabled=true;
 SetStage();
 }
 void Finish(){
 if(!playing)return;
 clearAt=sequence>0&&sequence<9&&elapsed>=duration-.35f?Time.unscaledTime+.43f:0;
 if(titles)titles.EndRoll();
 // Skipping the proof never grants permission to publish the preview.
 if(sequence==8&&investigation&&next>=9)Narrative121.FileCopy(lead);
 editingCopy=false;
 if(sequence>=0&&sequence<8&&!Menu16.FreeExploration)
  Phenomena12.Rest(CampaignDirector174.Recovery(sequence*2));
 Campaign163.Request();ClosedFrame=Time.frameCount;playing=false;prologue=false;ClearStage();
 if(sequence==9){
  if(boat)boat.Dock();
  if(atmosphere)atmosphere.RiverPass(1);
  nextTrip=Time.time+6;Phenomena12.Rest(20);
 }
 if(cinematic)cinematic.enabled=false;if(cinematicListener)cinematicListener.enabled=false;if(gameplay)gameplay.enabled=originalCamera;if(listener)listener.enabled=originalListener;
 if(suspended!=null)for(int i=0;i<suspended.Length;i++)if(suspended[i])suspended[i].enabled=states[i];
 }
 // Paper and carbon sit above the PSX pass, just like the field notebook.
 void PrintProof(float w,float h,float bar,GUIStyle face,GUIStyle detail,Color brass,Color cream){
  float width=Mathf.Min(w*.8f,h*1.29f),pad=width*.059f;
  float inner=width-2*pad;
  float unit=Mathf.Min(h/700f,w/1250f);
  var ink=new Color(.106f,.083f,.066f);
  var oxide=new Color(.43f,.133f,.07f);
  var body=Lex.Style(RetroPrompt143.Style(face.fontSize,ink));
  body.wordWrap=true;
  var title=RetroPrompt143.Style(Mathf.RoundToInt(face.fontSize*1.46f),ink);
  if(!masthead)masthead=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},70);
  if(!Lex.Asian)title.font=masthead;
  var byline=RetroPrompt143.Style(detail.fontSize,oxide);
  string a=editingCopy?Lex.Key("Press.people"):Narrative121.Lead(lead);
  string b=editingCopy?Lex.Key("Press.radio"):Narrative121.Account();
  string headline=editingCopy?Lex.Key("Press.question"):Narrative121.Heading(lead);
  var margin=new GUIStyle(body){alignment=TextAnchor.MiddleCenter};
  margin.normal.textColor=oxide;
  string guide=editingCopy?Label(Cmd.Previous)+"  "+Narrative121.Word(community?"neighbors":"check")+"  "+Label(Cmd.Next):"";
  string lower=editingCopy?Narrative121.Preview(community):Lex.Key("Press.close");
  float ht=0,ha=0,hb=0,hc=0,height=0,hg=0,space=12*unit;
  float column=inner-2*space;
  for(int i=0;i<20;i++){
   ht=title.CalcHeight(Lex.Content(headline),inner)+space;
   ha=body.CalcHeight(Lex.Content(a),column)+2*space;
   hb=body.CalcHeight(Lex.Content(b),column)+2*space;
   margin.fontSize=Mathf.Max(12,body.fontSize-2);
   hg=editingCopy?margin.CalcHeight(Lex.Content(guide),column)+space*2:0;
   hc=body.CalcHeight(Lex.Content(lower),column)+2*space;
   height=ht+ha+hb+hg+hc+byline.lineHeight+space*8;
   if(height<=h-2*bar||body.fontSize<=12)break;
   title.fontSize--;body.fontSize--;
  }
  float x=(w-width)*.5f,y=(h-height)*.5f;
  var old=GUI.color;
  float reveal=editingCopy?1:Mathf.Clamp01((ReturnAt-elapsed)*1.75f);
  if(!Reduced)y+=Mathf.Pow(1-reveal,2)*h*.23f;
  void Fill(float l,float top,float wide,float tall,Color c){
   c.a*=reveal;RetroPrompt143.Ink(new(l,top,wide,tall),c);
  }
  Fill(x+space*1.8f,y+space*1.5f,width,height,new(.021f,.031f,.035f,.91f));
  Fill(x-space*.6f,y+space*.7f,width,height,new(.34f,.284f,.21f));
  GUI.color=new(1,1,1,reveal);
  Folio176.Paper(new(x,y,width,height),true);
  GUI.color=old;
  Fill(x,y,width,height,new(.961f,.855f,.69f,.36f));
  Fill(x+width*.485f,y,1,height,new(.39f,.22f,.14f,.12f));
  Fill(x+width*.485f+1,y,2,height,new(1,1,.88f,.18f));
  x+=pad;y+=space*2.5f;
  GUI.color=new(1,1,1,reveal);
  Lex.Label(new(x,y,inner,byline.lineHeight+space),"COLARES     /     "+Lex.Key("Cinematic.47"),byline);
  byline.alignment=TextAnchor.UpperRight;
  Lex.Label(new(x+inner*.66f,y,inner*.34f,byline.lineHeight+space),"Miguel Almeida",byline);
  y+=byline.lineHeight+space;
  Fill(x,y,inner,2,oxide);y+=space;
  Lex.Label(new(x,y,inner,ht),headline,title);y+=ht;
  Fill(x,y,inner,1,ink);y+=space*.8f;
  void Line(int row,string text,float size){
   bool hot=editingCopy&&row==lead;
   if(hot)Fill(x,y,inner,size,ink);
   body.normal.textColor=body.hover.textColor=hot?cream:ink;
   Lex.Label(new(x+space,y+space,column,size-space),text,body);y+=size;
  }
  Line(0,a,ha);Line(1,b,hb);
  if(editingCopy){
   Fill(x,y+space*.45f,inner,1,oxide);
   Lex.Label(new(x+space,y+space,column,hg-space),guide,margin);
   y+=hg;
   Fill(x,y,space*.27f,hc,oxide);
  }
  Line(2,lower,hc);
  if(editingCopy){
   detail.alignment=TextAnchor.MiddleCenter;detail.normal.textColor=brass;
   Lex.Label(new(w*.035f,h-bar,w*.93f,bar),Label(Cmd.Up)+" "+Label(Cmd.Down)+Lex.Key("VillageDialogue.202")+
    Label(Cmd.Use)+Lex.Key("VillageDialogue.203")+Label(Cmd.Close)+Lex.Key("Cinematic.53"),detail);
  }
  GUI.color=old;
 }
 // The pressure mark is on the reverse of Miguel's page. Leave the caption
 // upright in the native UI, outside the transform of the two sheets.
 void CarbonCopy(float w,float h,float t,GUIStyle face,GUIStyle detail){
  float width=Mathf.Min(w*.74f,h*1.34f),height=width*.403f;
  float alpha=Mathf.SmoothStep(0,1,t*6);
  float slide=Reduced?0:1-alpha;
  Vector2 pivot=new(w*.5f,h*(.477f+.06f*slide));
  float x=pivot.x-width/2,y=pivot.y-height/2;
  var old=GUI.color;var matrix=GUI.matrix;
  try{
   GUI.color=new(1,1,1,alpha);
   GUIUtility.RotateAroundPivot(-2.4f-3*slide,pivot);
   void Paper(float a,float b,float tw,float th,Color c){
    c.a*=alpha;
    RetroPrompt143.Ink(new(x+a*width,y+b*height,width*tw,Mathf.Max(1,height*th)),c);
   }
   Paper(.013f,.04f,1.01f,1.02f,new(.02f,.012f,.01f,.78f));
   Paper(-.021f,.022f,1,1,new(.21f,.195f,.184f));
   Folio176.Paper(new(x,y,width,height),true);
   Paper(0,0,1,1,new(.38f,.269f,.14f,.12f));
   for(int i=0;i<10;i++)Paper(.035f,.235f+.074f*i,.93f,.0025f,new(.22f,.203f,.16f,.23f));
   Paper(.108f,.04f,.001f,.92f,new(.54f,.14f,.073f,.36f));
   Paper(.495f,0,.002f,1,new(.29f,.236f,.142f,.13f));
   Paper(.497f,0,.002f,1,new(.98f,.885f,.744f,.34f));
   var label=new GUIStyle(detail);
   label.normal.textColor=new(.22f,.14f,.09f);
   Lex.Label(new(x+.14f*width,y+.048f*height,.58f*width,height*.14f),Lex.Key("Via.copy"),label);
   label.alignment=TextAnchor.MiddleRight;
   Lex.Label(new(x+.68f*width,y+.048f*height,.27f*width,height*.14f),"COLARES   /   1977",label);
   // A sheet folded into thirds and the two staple holes from the copy.
   for(int fold=1;fold<=2;fold++){
    float at=.34f*fold;
    Paper(.005f,at,.99f,.004f,new(.28f,.184f,.11f,.21f));
    Paper(.005f,at+.004f,.99f,.003f,new(1,.95f,.82f,.45f));
   }
   Paper(.041f,.092f,.007f,.013f,new(.17f,.11f,.074f,.82f));
   Paper(.041f,.158f,.007f,.013f,new(.17f,.11f,.074f,.82f));
   float glow=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.17f,.49f,t));
   // Reflect along the page's own fold, after camera rotation.
   GUI.matrix*=Matrix4x4.TRS(new Vector3(2*pivot.x,0,0),Quaternion.identity,new Vector3(-1,1,1));
   var trace=new GUIStyle(label){alignment=TextAnchor.MiddleLeft,wordWrap=true,font=Folio176.Type};
   trace.normal.textColor=new(.167f,.119f,.106f,.27f);
   Lex.Label(new(x+width*.074f,y+height*.246f,width*.78f,height*.136f),Narrative121.Heading(lead),trace);
   trace.fontSize=Mathf.RoundToInt(width*.014f);
   Lex.Label(new(x+width*.074f,y+height*.688f,width*.78f,height*.25f),Narrative121.Lead(lead),trace);
   var type=new GUIStyle(face){font=Folio176.Type,fontSize=Mathf.RoundToInt(width*.058f),wordWrap=false,alignment=TextAnchor.MiddleCenter};
   Rect line=new(x,pivot.y-height*.11f,width,height*.31f);
   type.normal.textColor=new(.99f,.935f,.78f,.78f*glow);
   GUI.Label(line,"MIGUEL ALMEIDA",type);
   line.y-=height*.006f;line.x+=width*.001f;
   type.normal.textColor=new(.235f,.152f,.106f,.87f*glow);
   GUI.Label(line,"MIGUEL ALMEIDA",type);
  }finally{GUI.matrix=matrix;GUI.color=old;}
  if(View176.Active.subtitles&&t>.18f){
   float line=Mathf.Max(h*.09f,face.CalcHeight(Lex.Content(Narrative121.LastLine),w*.88f)+10);
   RetroPrompt143.Ink(new(0,h-line,w,line),new(.012f,.013f,.008f,.89f));
   Lex.Label(new(w*.06f,h-line,w*.88f,line),Narrative121.LastLine,face);
  }
 }
 Font masthead;
 void OnDestroy(){if(masthead)Destroy(masthead);}
 void OnDisable(){Finish();}
 void OnGUI(){
 if(titles&&titles.EndingRoll)return;
  if(Time.timeScale<=0)return;
  if(!playing&&Time.unscaledTime<clearAt){
   float opacity=Mathf.SmoothStep(0,1,(clearAt-Time.unscaledTime)/.43f);
   RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new Color(.007f,.012f,.01f,opacity));return;
  }
  if(!playing&&ClosingIris>0){
   int originalDepth=GUI.depth;GUI.depth=-29000;
   RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new Color(.007f,.012f,.01f,ClosingIris));
   GUI.depth=originalDepth;return;
  }
  if(!playing){if(canBoard&&!VillageDialogue10.Speaking)RetroPrompt143.Draw(Label(Cmd.Use),Lex.Key("Cinematic.41"));return;}
  int depth=GUI.depth;GUI.depth=-9000;
  if(sequence==9){DrawCrossing();GUI.depth=depth;return;}
  float w=Screen.width,h=Screen.height;
  float bar=Mathf.Clamp(h*.091f,43,102);
  var paper=new Color(.955f,.895f,.74f);
  var brass=new Color(.91f,.637f,.301f);
  var black=new Color(.013f,.019f,.017f,.986f);
  string subtitle=Caption();
  string fit=beat==26?(localTime<.52f?Narrative121.LastLine:Lex.Key("Cinematic.51")):subtitle;
  float lineWidth=Mathf.Min(w*.906f,h*1.57f);
  var face=CaptionStyle(Mathf.Clamp(Mathf.RoundToInt(h/39),15,34),beat==26?w*.8f:lineWidth,
   h*(beat==26?.265f:prologue?.197f:.225f),fit,paper);
  var detail=RetroPrompt143.Style(Mathf.Clamp(Mathf.RoundToInt(h/52),12,23),brass);
  detail.alignment=TextAnchor.MiddleLeft;
  void Ink(float x,float y,float width,float height,Color tone)=>RetroPrompt143.Ink(new Rect(x,y,width,height),tone);
  void Matte(float alpha)=>Ink(0,0,w,h,new Color(.007f,.012f,.01f,Mathf.Clamp01(alpha)));
  bar=Mathf.Max(bar,face.CalcHeight(Lex.Content(subtitle),lineWidth)+14);
  bool arriving=sequence==0&&!prologue&&beat==2;
  float handoff=arriving?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.79f,.99f,localTime)):0;
  float bars=bar*(1-handoff);
  Ink(0,0,w,bars,black);if(string.IsNullOrEmpty(subtitle)||!View176.Active.subtitles)Ink(0,h-bars,w,bars,new Color(0,0,0,View176.Active.subtitleBg));
  var old=GUI.color;
  if(prologue){
   float u=Mathf.Clamp01(prologueTime/IntroSeconds);
   Matte(.28f);
   GUI.color=new Color(1,1,1,Mathf.Min(1,prologueTime*1.5f));
   var logo=RetroPrompt143.Style(Mathf.Clamp(Mathf.RoundToInt(h/8.3f),33,113),paper);
   if(!masthead)masthead=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},70);
   logo.font=masthead;logo.wordWrap=false;
   logo.alignment=TextAnchor.MiddleLeft;
   Lex.Label(new Rect(.08f*w,.472f*h,.87f*w,.16f*h),"Colares",logo);
   Lex.Label(new Rect(.083f*w,.436f*h,.7f*w,.056f*h),Lex.Key("Cinematic.47")+"     /     "+AtmosphericWeather26.Hour(0),detail);
   Ink(.082f*w,.64f*h,.232f*w,2,brass);
   var notice=RetroPrompt143.Style(TextPt(Mathf.Clamp(Mathf.RoundToInt(h/43),15,28)),paper);
 notice.alignment=TextAnchor.MiddleLeft;notice.wordWrap=true;
   var fiction=Lex.Content(Lex.Key("Menu.inspired"));
   float available=Mathf.Max(h*.105f,h*.328f-bar);
   while(notice.fontSize>12&&notice.CalcHeight(fiction,w*.82f)>available-14)notice.fontSize--;
   float noticeHeight=Mathf.Min(available,notice.CalcHeight(fiction,w*.82f)+14);
   Ink(.067f*w,.663f*h,.86f*w,noticeHeight,new Color(.01f,.019f,.016f,.84f));
   GUI.Label(new Rect(.082f*w,.663f*h+5,.82f*w,noticeHeight-9),fiction,notice);
   Matte(Mathf.Max(1-prologueTime*1.5f,(u-.93f)/.07f));
  }else if(ReadingBack){
   float u=Mathf.InverseLerp(ReturnAt,duration*PressCut,elapsed);
   float fade=Mathf.SmoothStep(0,1,Mathf.Min(u,1-u)*10);
   if(View176.Active.subtitles){
    if(witness){
     detail.alignment=TextAnchor.MiddleCenter;
     Lex.Label(new(0,0,w,bar),witness.residentName,detail);
    }
   }
   Matte(1-fade);
  }else if(sequence==8&&beat==24&&elapsed>=DeskAt){
   Matte(.62f);
   PrintProof(w,h,bar,face,detail,brass,paper);
  }else if(sequence==8&&beat==26&&localTime<.52f){
   float u=localTime/.52f;
   Matte(.57f);
   CarbonCopy(w,h,u,face,detail);
   Matte(Mathf.Clamp01((u-.84f)*6.25f));
  }else if(sequence==8&&beat==26){
   float u=Mathf.InverseLerp(.52f,1,localTime);
   Matte(Mathf.Lerp(.45f,.86f,Mathf.SmoothStep(0,1,u*3)));
   var title=RetroPrompt143.Style(Mathf.Clamp(Mathf.RoundToInt(h/12),28,96),paper);
   if(!masthead)masthead=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},70);
   if(!Lex.Asian)title.font=masthead;
   title.alignment=TextAnchor.MiddleCenter;
   detail.alignment=TextAnchor.MiddleCenter;
   GUI.color=new(1,1,1,Mathf.Clamp01(u*7));
   Lex.Label(new(w*.06f,h*.184f,w*.88f,h*.076f),"S O M B R A    G A M E S",detail);
   Lex.Label(new(0,.244f*h,w,.15f*h),"COLARES",title);
   Lex.Label(new(0,.391f*h,w,.065f*h),"1 9 7 7",detail);
   Lex.Label(new(w*.1f,h*.488f,w*.8f,h*.295f),Lex.Key("Cinematic.51"),face);
   GUI.color=old;
   Matte(Mathf.Max(Mathf.Clamp01(1-u*8),Mathf.Clamp01((u-.78f)*4.55f)));
  }else{
 if(elapsed<3.56f){
  float opacity=Mathf.SmoothStep(0,1,(3.56f-elapsed)*1.6f);
  GUI.color=new Color(1,1,1,opacity);
  var title=sequence==8?Lex.Key("Cinematic.13"):chapterNames[sequence];
  float x=w*.059f,y=Mathf.Min(h*.62f,h-bar-h*.222f);
  float reveal=Reduced?1:Mathf.SmoothStep(0,1,elapsed/1.22f);
  var heading=RetroPrompt143.Style(Mathf.Clamp(Mathf.RoundToInt(h/21),22,74),paper);
  if(!masthead)masthead=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},70);
  if(!Lex.Asian)heading.font=masthead;
  heading.alignment=TextAnchor.MiddleLeft;
  while(heading.fontSize>16&&heading.CalcSize(Lex.Content(title)).x>w*.735f)heading.fontSize--;
  float labelWidth=Mathf.Min(.745f*w,heading.CalcSize(Lex.Content(title)).x);
  float cardWidth=Mathf.Clamp(labelWidth+2*x,.35f*w,.86f*w);
  Ink(0,y-.018f*h,cardWidth,.215f*h,new Color(.009f,.019f,.016f,.83f));
  Lex.Label(new Rect(x,y,w*.7f,.062f*h),AtmosphericWeather26.Hour(sequence)+"    /    "+Lex.Key("Cinematic.48"),detail);
  Ink(x,y+h*.068f,w*.22f*reveal,2,brass);
  Lex.Label(new Rect(x,y+.073f*h,w*.745f,h*.117f),title,heading);
 }
   GUI.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Min(localTime*16,(1-localTime)*12))*(1-handoff));
   if(!arriving)Matte(Mathf.Max(1-elapsed*1.65f,1-(duration-elapsed)*1.75f));
   if(beat==25)Matte(Mathf.Clamp01(1-localTime*12));
   // Fade the picture only. A held caption remains at full contrast.
   GUI.color=old;
   if(!Reduced&&!arriving&&sequence<8&&elapsed>.5f&&duration-elapsed>.45f){
    float edge=Mathf.Min(localTime,1-localTime);
    Matte(.54f*(1-Mathf.SmoothStep(0,1,edge/.037f)));
   }
  }
  GUI.color=old;
  // Composite legible type after the matte and PSX pass, including paused frames.
  if(View176.Active.subtitles&&!string.IsNullOrEmpty(subtitle)){
   float opacity=readingPaused?1:prologue||ReadingBack?1:1-handoff;
   Ink(0,h-bar,w,bar,new Color(.016f,.015f,.012f,opacity*Mathf.Max(.66f,View176.Active.subtitleBg)));
   GUI.color=new Color(1,1,1,opacity);
   Lex.Label(new Rect((w-lineWidth)*.5f,h-bar,lineWidth,bar),subtitle,face);
   GUI.color=old;
  }
  DrawReader(w,bar,detail);
  if(!prologue&&elapsed<2.65f){
   detail.alignment=TextAnchor.MiddleRight;
   Lex.Label(new Rect(w*.663f,0,w*.297f,bar),Label(Cmd.Close)+Lex.Key("Cinematic.53"),detail);
  }
  GUI.depth=depth;
 }
}
}
