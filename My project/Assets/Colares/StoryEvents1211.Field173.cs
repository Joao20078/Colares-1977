
using UnityEngine;
using static Colares.Controls159;
using Cue=Colares.AmbientSound130.Cue;

namespace Colares {
// Each bit describes a conclusion Miguel can defend. Unfinished experiments are
// deliberately repeatable. Neither a timer nor a reference to a scene object is saved.
public sealed partial class StoryEvents1211 {
 const string Findings="Colares.Field173";
 const string Encounters="Colares.Encounters173";
 static StoryEvents1211 field;
 CinematicAtmosphere133 lights;
 AtmosphericWeather26 sky;
 VillageResident10 guide;
 RadioBroadcast29 receiver;
 Camera lens;
 int task=-1,notice=-1,encounter=-1;
 float clock,focus,noticeUntil,quiet,staticLevel,restAt,checkAt;
 Vector3 startAt,signalAt,meeting;
 bool painting,echo,shotReady;
 string prompt;
 float meter,nextPlate;
 public static int Recorded=>Campaign163.GetInt(Findings);
 internal static bool Found(int index)=>index>=0&&index<8&&(Recorded&(1<<index))!=0;
 internal static bool FieldReading=>field&&(field.prompt!=null||field.noticeUntil>Time.time);
 internal static bool InField=>field&&(field.task>=0||field.encounter>=0);
 internal static float FieldQuiet=>field?field.quiet:0;
 internal static float FieldNoise=>field?field.staticLevel:0;
 internal static Vector3 FieldPoint=>field?field.signalAt:default;
 internal static float FieldLamp(Vector3 p){
  if(Cinematic15.StreetCut>0)return 1-Cinematic15.StreetCut*(1-Mathf.InverseLerp(15,27,Mathf.Abs(p.z-114)));
  if(!field||field.encounter!=1)return 1;
  float d=Vector3.Distance(p,field.startAt);
  float delay=field.clock-d*.057f;
  return 1-(AmbientSound130.ReduceFlashes?.24f:.97f)*Mathf.SmoothStep(0,1,delay/.67f)
   *Mathf.SmoothStep(0,1,(4.9f-delay)/1.33f)*(1-Mathf.InverseLerp(19,33,d));
 }
 internal static bool Alarm(Vector3 p)=>field&&field.quiet>.48f&&
   (field.encounter>=0||field.task==5||field.task==2)&&(p-field.startAt).sqrMagnitude<690;
 internal static bool Guiding(VillageResident10 actor)=>field&&field.task==1&&field.guide==actor;
 internal static Vector3 PierGoal=>field.meeting;
 const string Witnesses="Colares.FieldWitness173";
 internal static int Link(int resident)=>resident switch{0=>1,1=>0,2=>2,3=>5,4=>6,5=>4,_=>-1};
 internal static bool Heard(int resident)=>resident>=0&&resident<6&&(Campaign163.GetInt(Witnesses)&(1<<resident))!=0;
 internal static void HeardLine(int resident){
  if(Campaign163.Active>=0&&resident>=0&&resident<6)Campaign163.SetInt(Witnesses,Campaign163.GetInt(Witnesses)|1<<resident);
 }
 internal static void FieldNotes(int index,GUIStyle ink,GUIStyle caption){
  if(index==1&&CampaignDirector174.Reply!=0){
   Lex.Line("Seu Bento",caption);
   Lex.Line(CampaignDirector174.Line("note"),ink);
   if(Campaign163.GetInt("Colares.Bank174")!=0)Lex.Line("Dona Celina   /   "+CampaignDirector174.Line("celina"),ink);
  }
  if(index==4){
   Lex.Line(Lex.Key(WestHeard?"Trail.result8":"Trail.where8"),ink);
  }
  bool done=Found(index);
  GUILayout.Space(8);
  Lex.Line(Lex.Key(done?"Trail.note":"Trail.lead"),caption);
  Lex.Line(Lex.Key((done?"Trail.result":"Trail.where")+index),ink);
  if(done){
   for(int i=0;i<6;i++){
    if(Link(i)!=index||!Heard(i))continue;
    foreach(var actor in VillageResident10.ActiveResidents){
     if(!actor||Objectives1201.ResidentIndex(actor.residentName)!=i)continue;
     Lex.Line(actor.residentName,caption);
     Lex.Line("“"+Lex.Key("Trail.voice"+i)+"”",ink);
     if(index==2||index==5)Lex.Line(Lex.Key("Copy.note"),caption);
     break;
    }
   }
  }
  GUILayout.Space(13);
 }
 void InitField(){
  field=this;lights=FindAnyObjectByType<CinematicAtmosphere133>();
  sky=FindAnyObjectByType<AtmosphericWeather26>();ResetField();
 }
 void ResetField(){
  StopField();nextPlate=0;notice=-1;noticeUntil=0;restAt=Time.time+29;checkAt=restAt;
 }
 void DisposeField(){
  if(field==this)field=null;
  if(outlineMesh)Destroy(outlineMesh);
  if(wings)Destroy(wings);
  if(feathers)Destroy(feathers);
 }
 void StopField(){
  if(encounter>=0&&clock<3.2f)restAt=Time.time+22;
  if(painting&&lights&&(!cinematic||!cinematic.Playing))lights.EndReel();
  if(flock)flock.enabled=false;
  if(outline)outline.enabled=false;
  if(aperture)aperture.enabled=false;
  painting=shotReady=echo=false;quiet=staticLevel=focus=clock=meter=0;
  task=encounter=-1;guide=null;receiver=null;prompt=null;
 }
 void BeginField(int index,Vector3 p){
  StopField();recordedGap=0;task=index;startAt=p;signalAt=p;
  if(index==0)signalAt=main.Item(7).position+Vector3.up*.41f;
 }
 // Start and end are in the scripted sound timeline, independent of pause time.
 float recordedGap;
 void Record(int index){
  if(Found(index)||Menu16.FreeExploration||Campaign163.Active<0)return;
  Campaign163.SetInt(Findings,Recorded|1<<index);
  if(task==index&&index is 1 or 2 or 5)
   Campaign163.SetInt("Colares.Tape15."+index,Mathf.Max(1,Mathf.RoundToInt((index==1?clock:recordedGap)*1000)));
  if(task==index)StopField();
  notice=index;noticeUntil=Time.time+4;
  Phenomena12.Rest(19);restAt=Time.time+19;
  AmbientSound130.Play(Cue.Paper,AmbientSound130.Bus.Interface,default,.22f);
 }
 internal static void Compared(){
  if(field&&field.main&&field.main.Has(5)&&Found(3))field.Record(4);
 }
 // The file has to reach disk before the river sighting counts.
 internal static bool RiverPlate=>field&&field.task==3&&!Found(3);
 internal static bool Framed=>RiverPlate&&field.shotReady;
 internal static string RiverHint=>field&&field.task==3?field.prompt:null;
 internal static void Exposed(){
  // Framing was checked on shutter press, not when the disk finished writing.
  if(!field||Found(3))return;
  Campaign163.SetInt("Colares.RiverPrint179",1);
  field.Record(3);
 }
 internal static void Tuned(RadioBroadcast29 radio){
  if(!field||!field.CanStart(2)||!radio||!radio.Powered)return;
  field.BeginField(2,field.player.transform.position);
  field.receiver=radio;field.signalAt=radio.transform.position;
  field.Chime(Cue.Tuning,field.signalAt,.32f,.74f);
 }
 bool CanStart(int n)=>main&&player&&Campaign163.Active>=0&&!Menu16.FreeExploration&&
  main.Pace>=n*2&&!Found(n)&&!InField&&!Active&&!Busy()&&!AnomalyDirector.Active&&!CinematicAtmosphere133.Visible;
 static float GroundDistance(Vector3 a,Vector3 b){
  float x=a.x-b.x,z=a.z-b.z;return Mathf.Sqrt(x*x+z*z);
 }
 void Suggest(int n,Cmd key=Cmd.Tune)=>prompt=Label(key)+"   "+Lex.Key("Trail.do"+n);
 // The western path forks at z=102, just before the clinic. The
 // experiment can be tried later. It never occupies a document or a door.
 const string West="Colares.West174";
 internal static bool WestHeard=>Campaign163.GetInt(West)!=0;
 Vector3 lastStep;
 float stepAge;
 void Seek(int count,Vector3 p){
  if((main.Has(0)||main.Has(7))&&!Found(0)&&CampaignDirector174.InLodging(p,main)){
   Suggest(0);if(Tap(Cmd.Tune)){BeginField(0,p);Chime(Cue.Wood,signalAt,.48f,.86f);}
  }else if(count>=6&&!Found(3)&&p.x< -61&&p.x> -69&&Mathf.Abs(p.z+32)<2.75f){
   Suggest(3,Cmd.Camera);
   if(PhotoArchive45.UsingCamera&&lights&&Time.time>=nextPlate)BeginField(3,p);
  }else if(count>=2&&!Found(1)&&p.x< -45&&Mathf.Abs(p.z+32)<10){
   foreach(var who in VillageResident10.ActiveResidents){
    if(!who||Objectives1201.ResidentIndex(who.residentName)!=0||GroundDistance(p,who.transform.position)>4.7f)continue;
    Suggest(1);
    if(Tap(Cmd.Tune)){
     BeginField(1,p);guide=who;signalAt=who.transform.position;
     meeting=new Vector3(signalAt.x< -59?-54.6f:-62,signalAt.y,-32);
     Chime(Cue.Paddle,meeting,.37f,.93f);
    }
    break;
   }
  }else if(count>=8&&count<16&&p.x< -5&&p.x> -29&&Mathf.Abs(p.z-102)<3.2f&&!WestHeard&&lights){
   Suggest(8);
   if(Tap(Cmd.Tune)){
    BeginField(8,p);lastStep=p;stepAge=0;
    Chime(Cue.Leaves,p+Vector3.left*5+Vector3.up*2,.41f,.8f);
   }
  }else if(count>=10&&!Found(5)&&Mathf.Abs(p.x)<4&&p.z>=169&&p.z<178.4f){
   Suggest(5);
   if(Tap(Cmd.Tune)){
    BeginField(5,p);signalAt=new(-.54f,5.34f,179.41f);Chime(Cue.Wire,signalAt,.51f,.74f);
   }
  }else if(count>=12&&!Found(6)&&p.z>=192&&p.z<201.5f&&Mathf.Abs(p.x)<5.7f){
   Suggest(6);
   if(Tap(Cmd.Tune)&&lights){BeginField(6,p);Chime(Cue.AnsweringSteps,new(1,1,205),.5f,1.07f);}
  }else if(count>=14&&!Found(7)&&cinematic&&cinematic.FieldPrint&&
    Vector3.Distance(lens.transform.position,cinematic.FieldPrint.position)<3.4f){
   Suggest(7,Cmd.Torch);
   if(player.HandLight&&player.HandLight.isActiveAndEnabled)BeginField(7,p);
  }
 }
 bool FieldUpdate(int count){
  prompt=null;meter=-1;shotReady=false;lens=InteractionFocus120.View();
  bool camera=PhotoArchive45.UsingCamera;
  if(!lens||Active||Campaign163.Active<0||Menu16.FreeExploration||VillageDialogue10.Speaking||
     (cinematic&&cinematic.Playing)||(phenomena&&phenomena.SignalActive)||AnomalyDirector.Active||
     (!painting&&CinematicAtmosphere133.Visible)||(!camera&&InteractionFocus120.Blocked())){
   if(InField)StopField();
   return false;
  }
  var p=player.transform.position;
  if(encounter>=0){AmbientBeat(p);return true;}
  // The original camera, doors and conversations retain their input priority.
  if(task>=0){
   if((task!=3&&(camera||clock>36))||GroundDistance(startAt,p)>24){StopField();return false;}
   clock+=Time.deltaTime;Experiment(p);return task>=0;
  }
  // Never defer the radio, camera or listening prompt to a pending echo.
  // A completed field action already supplies the beat for this location.
  if(!camera&&InteractionFocus120.Target() is RadioInteraction29 receiverInView&&receiverInView.CanTune)return false;
  if(!camera||p.x< -61)Seek(count,p);
  if(task<0&&prompt==null&&!camera&&Time.time>=checkAt&&Time.time>=restAt&&Time.time>=Phenomena12.RestUntil)
   ConsiderBeat(count,p);
  return InField;
 }
 bool Centered(Vector3 at,float radius){
  var point=lens.WorldToViewportPoint(at);
  return point.z>0&&new Vector2((point.x-.5f)*lens.aspect,point.y-.5f).sqrMagnitude<radius*radius;
 }
 void Accumulate(bool correct,float seconds){
  focus=Mathf.MoveTowards(focus,correct?1:0,Time.deltaTime/seconds*(correct?1:1.7f));
  meter=focus;if(focus>=1)Record(task);
 }
 // The pier ends in a collision barrier. A ray to the horizon can cross it
 // while the player cannot. Only an opaque, visible obstacle spoils a plate.
 readonly RaycastHit[] photoHits=new RaycastHit[16];
 bool ClearPlate(Vector3 line){
  int n=Physics.RaycastNonAlloc(lens.transform.position,line.normalized,photoHits,line.magnitude-.2f,
   lens.cullingMask,QueryTriggerInteraction.Ignore);
  if(n==photoHits.Length)return false;
  for(int i=0;i<n;i++){
   var hit=photoHits[i].collider;
   if(hit.transform.IsChildOf(player.transform))continue;
   if(hit is TerrainCollider||hit.TryGetComponent<Renderer>(out var visible)&&visible.enabled)return false;
  }
  return true;
 }
 void Glow(float strength,bool river){
  painting=true;lights.ReelLight(signalAt,strength,true,river);
 }
 void Experiment(Vector3 p){
  switch(task){
   case 0:{
    if(!CampaignDirector174.InLodging(p,main)){StopField();break;}
    float beat=clock%2.18f;
    if(beat<Time.deltaTime||beat>=.38f&&beat-Time.deltaTime<.38f)Chime(Cue.Wood,signalAt,.47f,.81f);
    quiet=.28f;
    var offset=signalAt-lens.transform.position;
    var facing=Vector3.ProjectOnPlane(lens.transform.forward,Vector3.up);
    var direction=Vector3.ProjectOnPlane(offset,Vector3.up);
    float angle=Vector3.SignedAngle(facing,direction,Vector3.up);
    bool aimed=Centered(signalAt,.21f)||direction.sqrMagnitude<.72f||Mathf.Abs(angle)<23f;
    prompt=aimed?Lex.Key("Trail.listen"):(angle<0?"<   ":"")+Lex.Key("Trail.listen")+(angle>=0?"   >":"");
    // A glance is enough. The knock can also be identified by ear.
    Accumulate(aimed||clock>.84f,.45f);break;
   }
   case 1:{
    if(!guide){StopField();break;}
    float walked=GroundDistance(signalAt,guide.transform.position);
    // Either traveller can get there first. No escort radius or walking speed check.
    float remaining=GroundDistance(p,meeting);
    prompt=Lex.Key(remaining<2.85f?"Thread.meet":meeting.x< -60?"Trail.follow":"Thread.land");
    if(walked>1&&remaining<2.85f&&GroundDistance(meeting,guide.transform.position)<1.55f){
     Chime(Cue.Costado,meeting+Vector3.forward*2,.53f,.74f);Record(1);
    }
    break;
   }
   case 2:{
    if(!receiver||!receiver.Powered||Vector3.Distance(lens.transform.position,signalAt)>3.5f){StopField();break;}
    quiet=.79f;staticLevel=.36f+.53f*Mathf.Sin(clock*2.8f)*Mathf.Sin(clock*2.8f);
    if(clock>1.07f&&!echo){echo=true;recordedGap=clock;Chime(Cue.Wire,signalAt,.36f,1.38f);}
    prompt=Lex.Key("Trail.listen");Accumulate(clock>1.12f,.49f);break;
   }
   case 3:{
    if(!PhotoArchive45.UsingCamera||p.x> -60.3f||Mathf.Abs(p.z+32)>3.1f){StopField();break;}
    float a=clock*.58f;
    signalAt=new(-80+1.6f*Mathf.Sin(a),2.85f+1.7f*Mathf.Cos(a),-27+4.4f*Mathf.Sin(a*.68f));
    if(clock<1.6f){quiet=.8f*clock/1.6f;if(PhotoArchive45.Guides)prompt=Lex.Key("Dir.wait");break;}
    if(!echo){echo=true;Chime(Cue.Undertow,new(-67,0,-31),.53f,.89f);}
    float intensity=Mathf.SmoothStep(0,1,(clock-1.6f)/1.1f)*Mathf.SmoothStep(0,1,(14-clock)/2);
    Glow(intensity,true);quiet=.86f*intensity;
    // The wake moves against the current and answers before the lamp does.
    var wake=new Vector3(-75.4f,-.17f,-27.6f-3.8f*Mathf.Sin(a*.68f+.6f));
    lights.Countercurrent(wake,intensity);
    if(clock>=3.6f&&clock-Time.deltaTime<3.6f)Chime(Cue.Costado,wake,.35f,.73f);
    var line=signalAt-lens.transform.position;
    bool centred=Centered(signalAt,.145f);
    bool visible=centred&&ClearPlate(line);
    shotReady=intensity>.47f&&visible;
    if(PhotoArchive45.Guides)prompt=Lex.Key(shotReady?"Photo.ready":intensity<=.47f?"Dir.wait":
     !centred?"Photo.frame":"Dir.obstacle");
    if(clock>14){StopField();nextPlate=Time.time+9;}
    break;
   }
   case 5:{
    if(GroundDistance(p,startAt)>5){StopField();break;}
    quiet=Mathf.SmoothStep(0,1,clock/1.45f);
    // A shape slips behind the porch before the sound arrives from the opposite direction.
    float across=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.72f,3.68f,clock));
    // In front of the closed leaves, behind the outer posts. Suppress the
    // silhouette if the player has already walked through its plane.
    if(clock>.72f&&clock<3.68f&&p.z<176.35f)
     Shade(new Vector3(Mathf.Lerp(-2.12f,2.15f,across),.31f,177.56f),clock,1.03f);
    else if(outline)outline.enabled=false;
    if(clock>=2&&!echo){echo=true;recordedGap=clock;Chime(Cue.Bell,p+Vector3.back*6,.39f,.82f);}
    if(echo){
     prompt=Label(Cmd.Tune)+"   "+Lex.Key("Trail.answer");meter=1-(clock-2)/2.7f;
     if(Tap(Cmd.Tune)){Chime(Cue.Bell,signalAt,.34f,1.12f);Record(5);}
     else if(clock>=4.7f)StopField();
    }else prompt=Lex.Key("Trail.listen");
    break;
   }
   case 6:{
    float z=p.z;
    if(Mathf.Abs(p.x)>7||z<189){StopField();break;}
    float along=Mathf.InverseLerp(199,208,z);
    signalAt=new(Mathf.Lerp(1.25f,-.65f,along),1.49f+.22f*Mathf.Sin(clock*2),205+8*along);
    // Count sight along the walk, not a single frame directly over the light.
    // Walking underneath it with a narrow FOV must not discard the sighting.
    if(along<.7f&&clock>.56f)
     Shade(new Vector3(1.84f-along*1.17f,.13f,206.3f+along*4),clock,1.06f);
    else if(outline)outline.enabled=false;
    quiet=.85f;Glow(Mathf.SmoothStep(0,.87f,clock/1.2f),false);prompt=Lex.Key("Trail.path");
    if(along>.39f&&!echo){echo=true;Chime(Cue.Grass,new(-3,1,207),.45f,.7f);}
    if(along>=1){Chime(Cue.AnsweringSteps,startAt,.49f,.76f);Record(6);}
    break;
   }
   case 8:{
    // The extra footstep only lands once Miguel has stopped. Moving
    // again breaks the silence and the light withdraws into the trees.
    if(Mathf.Abs(p.z-102)>5||p.x> -3||p.x< -34||clock>21){StopField();break;}
    if(GroundDistance(p,lastStep)>.055f){lastStep=p;stepAge=0;}
    stepAge+=Time.deltaTime;
    float fade=Mathf.SmoothStep(0,1,(stepAge-.29f)/.95f);
    quiet=Mathf.MoveTowards(quiet,.94f*fade,Time.deltaTime*.94f);
    prompt=Lex.Key("West.wait");
    signalAt=new Vector3(Mathf.Max(-36,p.x-8.3f),1.16f+quiet*.47f,102.2f-quiet);
    if(stepAge>.85f&&!echo){
     echo=true;Chime(Cue.AnsweringSteps,signalAt,.51f,.78f);
    }
    if(echo&&stepAge>1.9f&&staticLevel==0){
     staticLevel=.08f;Chime(Cue.Wood,p+Vector3.right*1.8f+Vector3.up,.42f,.69f);
    }
    float seen=Mathf.SmoothStep(0,1,(stepAge-1.04f)*1.52f);
    focus=Mathf.MoveTowards(focus,seen,Time.deltaTime*1.4f);
    Glow(focus*Mathf.SmoothStep(0,1,(3.65f-stepAge)/1.2f),false);
    if(stepAge>3.66f&&echo){
     StopField();Campaign163.SetInt(West,1);notice=8;noticeUntil=Time.time+5;
     Phenomena12.Rest(19);restAt=Time.time+19;
    }
    break;
   }
   case 7:{
    if(!cinematic.FieldPrint||!player.HandLight||!player.HandLight.isActiveAndEnabled){StopField();break;}
    var paper=cinematic.FieldPrint;
    signalAt=paper.position;
    var ray=signalAt-lens.transform.position;
    if(ray.magnitude>3.6f){StopField();break;}
    bool looking=Centered(signalAt,.17f)&&(!InteractionFocus120.Sight(lens.transform.position,ray.normalized,out var hit,ray.magnitude-.11f)
     ||hit.transform.IsChildOf(paper));
    prompt=Label(Cmd.Tune)+"   "+Lex.Key("Trail.inspect");
    staticLevel=focus*.46f;
    if(looking&&Tap(Cmd.Tune)){echo=true;Chime(Cue.Filament,signalAt,.27f,.81f);}
    // Only the shutter moment requires line of sight. No holding the key or the view.
    if(echo)Record(7);
    break;
   }
  }
 }
 void FieldHud(){
  if(!lens||Time.timeScale<=0||VillageDialogue10.Speaking||!PhotoArchive45.UsingCamera&&InteractionFocus120.Blocked()||
     PhotoArchive45.UsingCamera&&task!=3)return;
  bool note=notice>=0&&Time.time<noticeUntil&&task<0&&prompt==null;
  if(!note&&prompt==null)return;
  var text=note?Lex.T("Trail.note")+"   ·   "+Lex.T("Trail.result"+notice):Lex.Show(prompt);
  if(task is 1 or 2 or 5)text="REC   "+clock.ToString("00.0")+" s    /    "+text;
  if(note&&notice is 1 or 2 or 5)text+="   ·   "+Label(Cmd.Book)+"   /   "+Lex.T("Notebook.15");
  int pt=TextPt(Mathf.Clamp(Screen.height/49,14,21));
  float width=Mathf.Min(Screen.width*.62f,pt*37);
  var shade=shotReady?new Color(.7f,.94f,.78f):new Color(.95f,.87f,.67f);
  var style=RetroPrompt143.Style(pt,shade);
  style.alignment=TextAnchor.MiddleCenter;style.wordWrap=true;
  width=Mathf.Min(width,style.CalcSize(new GUIContent(text)).x+28);
  float h=style.CalcHeight(new GUIContent(text),width-24)+16;
  var rect=new Rect((Screen.width-width)*.5f,Screen.height*(main&&(main.LeavingRoom||cinematic&&cinematic.ReviewReady)?.7f:.185f),width,h);
  RetroPrompt143.Ink(rect,new Color(.042f,.055f,.05f,.89f));
  GUI.Label(new(rect.x+12,rect.y,rect.width-24,h),text,style);
  if(meter>=0&&!note)RetroPrompt143.Ink(new Rect(rect.x,rect.yMax-2,width*Mathf.Clamp01(meter),2),shade);
 }
}
}
