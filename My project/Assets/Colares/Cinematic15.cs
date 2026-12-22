using UnityEngine;
using static Colares.Controls159;
using Cue=Colares.AmbientSound130.Cue;
namespace Colares {
public sealed class Cinematic15 : MonoBehaviour {
 public Investigation11 investigation;
 public Camera gameplay;
 public Vector3 villageCenter;
 [SerializeField] Transform bellPull,dialIndex,hangingPrint,carriage;
 Camera cinematic;
 Light bounce;
 StoryExpansion19 expansion;
 AudioListener cinematicListener;
 AudioListener listener;
 Behaviour[] suspended;
 bool[] states;
 bool playing,originalCamera,originalListener;
 int next,sequence;
 float elapsed;
 internal Camera Lens=>playing?cinematic:gameplay;
 public Transform Ears=>cinematic?cinematic.transform:gameplay.transform;
 bool initialized;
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
  var style=RetroPrompt143.Style(Mathf.Clamp(Screen.height/38,15,24),new Color(.95f,.9f,.78f));
  style.alignment=TextAnchor.MiddleCenter;
  string caption=u<.23f?"Daqui, as casas já se confundem com a margem.":u<.38f?"O som da mata sumiu.":u<.65f?"":u<.82f?"Foi a luz que virou, ou foi a canoa?":"Vou anotar a posição das árvores antes que eu esqueça.";
  if(caption.Length>0){
   RetroPrompt143.Ink(new Rect(0,Screen.height*.8f,Screen.width,Screen.height*.1f),new Color(.02f,.03f,.02f,.8f));
   GUI.Label(new Rect(8,Screen.height*.8f,Screen.width-16,Screen.height*.1f),caption,style);
  }
  GUI.Label(new Rect(15,12,180,28),"[Esc] Voltar ao cais",style);
  float fade=1-Mathf.Clamp01(Mathf.Min(u,1-u)*24);
  RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,fade));
 }
 public bool Playing=>playing;
 public int ActiveSequence=>playing?sequence:-1;
 public static int ClosedFrame {get;private set;}=-1;
 float duration=14; bool prologue; float prologueTime;
 readonly string[] chapterNames={"A CHEGADA","VOZES DA VILA","O SINAL","A LUZ SOBRE O RIO","ARQUIVOS ESQUECIDOS","O SILÊNCIO DA CAPELA","ALÉM DA VILA","O RELATO FINAL","EPÍLOGO"};
 readonly int[] thresholds={0,2,4,6,8,10,12,14,16};
 void Start(){
 if(!gameplay){var player=FindFirstObjectByType<FoundationPlayer>();if(player)gameplay=player.GetComponentInChildren<Camera>();}
 if(!gameplay){enabled=false;return;}
 reporter=gameplay.GetComponentInParent<FoundationPlayer>();
 var craft=GameObject.Find("RC07 Waterfront/Fishing canoe 2");
 if(craft)boat=craft.GetComponent<CanoeMotion25>();
 signals=FindAnyObjectByType<Phenomena12>();atmosphere=FindAnyObjectByType<CinematicAtmosphere133>();
 var o=new GameObject("Cinematic camera");o.transform.SetParent(transform,false);cinematic=o.AddComponent<Camera>();cinematic.CopyFrom(gameplay);cinematic.targetTexture=null;cinematic.enabled=false;
 listener=gameplay.GetComponent<AudioListener>(); expansion=FindFirstObjectByType<StoryExpansion19>(); cinematicListener=o.AddComponent<AudioListener>();cinematicListener.enabled=false;

 }
 public void ResetStory(){Finish();next=0;initialized=false;}
 void Update(){
 if(!cinematic)return;
 if(Time.timeScale<=0)return;
 canBoard=!playing&&InteractionFocus120.Target()==this;
 if(canBoard&&Tap(Cmd.Use)){Arrival159.Done(Lesson.Use);Begin(9);return;}
 if(!playing){
  if(Menu16.FreeExploration||(!CinematicAtmosphere133.Visible&&(!signals||!signals.SignalActive)&&
     !InteractionFocus120.Blocked()&&!StoryEvents1211.Active&&!VillageDialogue10.Speaking&&
     !OptionalArchive68.IsOpen&&!Notebook107.IsOpen&&(!expansion||!expansion.JournalOpen)))AdvanceChapter();
  return;
 }
 if(prologue){
  prologueTime+=Time.deltaTime;Opening();

  if(Tap(Cmd.Close)){Finish();return;}
  if(prologueTime>=IntroSeconds||prologueTime>.5f&&Tap(Cmd.Skip)){
   prologue=false;elapsed=0;EditShot();
  }
  return;
 }
 if(Tap(Cmd.Close)){Finish();return;}
 elapsed+=Time.deltaTime;
 if(sequence==9){
  if(!boat||elapsed>=duration){
   if(boat&&signals&&!Menu16.FreeExploration)signals.RecordObservation(64);
   Finish();return;
  }
  Crossing(elapsed/duration);return;
 }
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
  new("O motor parou antes de a gente encostar.",Cue.Engine),
  new("Dois toques no casco. Esperei o homem do cais responder.",Cue.Batel),
  new("Na primeira casa à esquerda, tinham deixado recado pra mim.",Cue.Paper),

  new("Bento puxou a rede e ficou com a mão no ar.",Cue.Creak),
  new("“O senhor quer saber a cor. Eu lembro é do silêncio.”",Cue.Wake),
  new("Quando perguntei de que lado vinha a luz, ele apontou para terra.",Cue.Leaves),

  new("Raimundo tirou a mão do botão.",Cue.Switch),
  new("O ponteiro correu sozinho até o fim da escala.",Cue.Static),
  new("Na volta, ouvi três pancadas no meio do chiado.",Cue.Wire),

  new("O clarão apareceu primeiro na água.",Cue.Wake),
  new("",Cue.Signal),
  new("A luz já tinha sumido. O reflexo continuou vindo.",Cue.Creak),

  new("No posto, duas iniciais iguais em folhas diferentes.",Cue.Paper),
  new("Anotei a data errada. Aquela era a manhã em que vieram pedir ajuda.",Cue.Wood),
  new("A noite que me contaram ainda não tinha data.",Cue.Paper),

  new("Luzia jurou que tinha prendido a corda.",Cue.Wick),
  new("",Cue.Bell),
  new("Lá fora, as bandeirinhas estavam paradas.",Cue.Wire),

  new("Uma tábua cedeu um pouco debaixo do meu pé.",Cue.Creak),
  new("O segundo passo veio da outra margem.",Cue.Wood),
  new("Na cabana, só uma fotografia balançava.",Cue.Leaves),

  new("“O senhor pode escrever. Só não põe meu nome.”",Cue.Paper),
  new("Voltei o carro da máquina. Cobri as letras uma por uma.",Cue.Switch),
  new("Na última linha, deixei a pergunta que trouxe de Belém.",Cue.Wood),

  new("O que vimos naquela noite?",Cue.Paper),
  new("Entreguei a matéria. Guardei o negativo.",Cue.Wake),
  new("",Cue.Leaves)
 };
 const float IntroSeconds=6.3f;
 int beat=-1;
 float localTime;
 Vector3 indexRest,carriageRest;
 Quaternion pullRest,printRest;
 bool lampWasOn;
 float playerFov;
 VillageResident10 witness;
 Vector3 witnessForward,witnessRight;
 int phase;
 void SetStage(){
  beat=-1;localTime=0;phase=0;
  if(dialIndex)indexRest=dialIndex.localPosition;
  if(carriage)carriageRest=carriage.localPosition;
  if(bellPull)pullRest=bellPull.localRotation;
  if(hangingPrint)printRest=hangingPrint.localRotation;
  if(sequence==1){
   foreach(var resident in VillageResident10.ActiveResidents){
    if(!resident||resident.residentName!="Seu Bento")continue;
    witness=resident;
    witnessForward=resident.transform.forward;witnessRight=resident.transform.right;
    witness.Recounting=true;break;
   }
  }
  if((sequence==1&&witness||sequence==2)&&!bounce){
   var fill=new GameObject("Luz refletida do cais");
   fill.transform.SetParent(cinematic.transform,false);
   bounce=fill.AddComponent<Light>();
   bounce.range=2.48f;bounce.color=new Color(1,.782f,.554f);
   bounce.shadows=LightShadows.None;bounce.enabled=false;
  }
  lampWasOn=reporter&&reporter.HandLight&&reporter.HandLight.enabled;
  if(lampWasOn)reporter.HandLight.enabled=false;
  playerFov=gameplay.fieldOfView;
  cinematic.fieldOfView=playerFov;
  if(sequence<9){
   if(prologue)Opening();else EditShot();
  }
 }
 void ClearStage(){
  if(bounce)bounce.enabled=false;
  if(witness){witness.Recounting=false;witness.Glance=0;witness.Reach=0;witness=null;}
  if(dialIndex)dialIndex.localPosition=indexRest;
  if(carriage)carriage.localPosition=carriageRest;
  if(bellPull)bellPull.localRotation=pullRest;
  if(hangingPrint)hangingPrint.localRotation=printRest;
  if(lampWasOn&&reporter&&reporter.HandLight)reporter.HandLight.enabled=true;
  if(atmosphere)atmosphere.EndReel();
  if(cinematic)cinematic.fieldOfView=playerFov;
 }
 void Frame(Vector3 from,Vector3 end,Vector3 aim,Vector3 then,float angle,float shift=0,float tilt=0){
  float u=Mathf.SmoothStep(0,1,localTime);
  float motion=reporter?reporter.cameraMotion:0;
  Vector3 p=Vector3.Lerp(from,end,u);
  var target=Vector3.Lerp(aim,then,u);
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
  float cut=sequence==8?.245f:.335f;
  float last=sequence==8?.616f:.665f;
  int part=time<cut?0:time<last?1:2;
  localTime=Mathf.InverseLerp(part==0?0:part==1?cut:last,part==0?cut:part==1?last:1,time);
  int id=sequence*3+part;
  float t=localTime;
  float pulse=Mathf.Pow(Mathf.Sin(t*Mathf.PI),2);
  bool changed=beat!=id;
  if(changed){beat=id;phase=0;if(atmosphere)atmosphere.EndReel();}
  if(bounce){
   bool portrait=(id==3||id==4)&&witness;
   bool receiver=id==7||id==8;
   bounce.enabled=portrait||receiver;
   if(receiver){
    bounce.transform.localPosition=new Vector3(-.34f,.33f,-.042f);
    bounce.intensity=id==7?.73f:1.23f;
   }
   if(portrait){
    bounce.transform.localPosition=new Vector3(.39f,.073f,.015f);
    bounce.intensity=id==3?.87f:.36f;
   }
  }
  Vector3 point=default;
  switch(id){
   case 0:Frame(new(-86,1.41f,-38),new(-72,1.27f,-35),new(-61,1.81f,-32),new(-60,1.41f,-32),55,-4,1);break;
   case 1:Frame(new(-63.9f,1.22f,-32),new(-59.87f,1.86f,-32),new(-54.5f,1.4f,-31),new(-53,2.05f,-25.2f),58,2,.34f);break;
   case 2:Frame(new(-1,1.79f,-72),new(-2.52f,1.66f,-68),new(-10,2.55f,-65),new(-10,1.75f,-65),54,-6);break;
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
     Knock(t,point,Cue.Wood);
    }
    break;
   }
   case 9:case 10:{
    float u=(part+t)*.5f;
    float dip=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.68f,.95f,u));
    point=new(-83+4*u,1.9f+3.6f*Mathf.Sin(u*Mathf.PI)-1.56f*dip,-26+17*u);
    if(atmosphere)atmosphere.ReelLight(point,Mathf.Clamp01(5*Mathf.Min(u,1-u)),part==1,true);
    if(part==0)Frame(new(-65,1.16f,-32),new(-66,1.09f,-31.85f),new(-70,-.35f,-29.6f),new(-77,.42f,-22),47,-3,.25f);
    else Frame(new(-66.41f,1.66f,-32),new(-66.41f,1.79f,-32),point-Vector3.up*2,point+Vector3.up*.2f,40,-9,.12f);
    break;
   }
   case 11:{
    var trail=Vector3.Lerp(new Vector3(-79,-.19f,-9),new(-71,-.19f,-28),Mathf.SmoothStep(0,1,t));
    if(atmosphere)atmosphere.Afterglow(trail,t);
    Frame(new(-65.8f,1.98f,-31.98f),new(-66.54f,1.89f,-32),new(-76,.44f,-16),new(-71,.04f,-28),45,1);
    break;
   }
   case 12:Frame(new(-6.71f,1.649f,106.64f),new(-8.43f,1.66f,106.91f),new(-12.02f,2.1f,111.55f),new(-12,1.98f,111.34f),49,-4);break;
   case 13:Frame(new(-12.41f,1.58f,116.57f),new(-12.63f,1.47f,116.78f),new(-12.664f,1.153f,117.51f),new(-13.09f,1.228f,117.56f),38,0);break;
   case 14:Frame(new(5.92f,1.545f,102.6f),new(7.36f,1.62f,103.02f),new(10.82f,1.26f,102.82f),new(12,1.98f,111),51,-6);break;
   case 15:Frame(new(.18f,1.564f,180.54f),new(.023f,1.393f,182.39f),new(-.43f,1.55f,187),new(-2.5f,1.22f,186.8f),44,-5);break;
   case 16:{
    point=new(-1.21f,1.42f,179.274f);
    if(bellPull)bellPull.localRotation=pullRest*Quaternion.Euler(0,0,19*Mathf.Sin(11*t)*Mathf.Exp(-2.2f*t));
    Frame(new(-.155f,1.574f,180.54f),new(-.47f,1.536f,180.379f),point-Vector3.up*.08f,point+Vector3.up*.07f,40,1);
    if(atmosphere)atmosphere.ReelLight(new(-2.38f+1.38f*t,1.13f+1.12f*t,179.98f),pulse,false,false);
    break;
   }
   case 17:Frame(new(.71f,1.28f,167.52f),new(-.52f,1.226f,168.52f),new(.33f,4.24f,179.83f),new(-.539f,5.34f,179.412f),43,-6);break;
   case 18:Frame(new(189.07f,.769f,7.8f),new(192.28f,1.12f,8),new(192.3f,.23f,8.2f),new(199,.93f,8),56,-5,.36f);break;
   case 19:{
    point=new(197.5f,1.36f,16+t*6);
    Frame(new(194.2f,1.57f,8),new(194.94f,1.66f,8),new(197,.6f,17),new(197,1.316f,20),47,-6);
    if(atmosphere)atmosphere.ReelLight(point,pulse,true,false);
    break;
   }
   case 20:{
    if(hangingPrint)hangingPrint.localRotation=printRest*Quaternion.Euler(17*Mathf.Sin(t*9)*pulse,18*Mathf.Sin(13*t)*pulse,0);
    Frame(new(237.24f,1.81f,35.32f),new(237.98f,1.94f,36.26f),new(238.13f,1.891f,37),new(238,1.92f,37),38,-5);break;
   }
   case 21:Frame(new(238.1f,1.464f,35.17f),new(237.78f,1.34f,34.86f),new(238,1.33f,32.33f),new(238,1.44f,30),49,-4);break;
   case 22:case 23:case 24:{
    point=new(-13.18f,1.31f,117.56f);
    if(carriage){
     float step=Mathf.Floor(t*13)/13;
     float shift=id==22?.068f-.123f*step:id==23?Mathf.SmoothStep(-.055f,0,t):0;
     carriage.localPosition=carriageRest+new Vector3(shift,id==23?.011f*pulse:0,0);
     if(id==22)Knock(t,point,Cue.Switch,13);
    }
    if(id==22)Frame(new(-13.62f,1.456f,117.025f),new(-13.463f,1.406f,117.19f),point,point+Vector3.up*.04f,36,-5);
    else if(id==23)Frame(new(-12.62f,1.69f,116.92f),new(-13.01f,1.71f,116.76f),point,point,43,-8);
    else Frame(new(-13.212f,1.474f,117.074f),new(-13.196f,1.456f,117.207f),point+new Vector3(0,.052f,.14f),point+new Vector3(0,.087f,.14f),34,-5);
    break;
   }
   case 25:case 26:Frame(new(-74,1.36f,-31),new(-91,1.63f,-26),new(-58,1.45f,-32),new(-58,2.71f,-32),48,6,.54f);break;
  }
  if(changed){
   var sound=reel[id].cue;
   AmbientSound130.Play(sound,AmbientSound130.Bus.Efeitos,point==default?cinematic.transform.position+cinematic.transform.forward*2:point,
    id==26?.09f:.34f,true,sequence==5?.69f:1);
  }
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
   initialized=true;
   return;
  }
  if(!initialized){
   initialized=true;
   while(next+1<thresholds.Length&&total>=thresholds[next+1])next++;
  }
  if(next<thresholds.Length&&total>=thresholds[next])Begin(next++);
 }
 void Begin(int index){
 sequence=index;elapsed=0;prologue=index==0;prologueTime=0;playing=true;
 duration=index==9?28:index==0?15:index==8?18:index==7?16:13.8f;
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
 if(!playing)return;ClosedFrame=Time.frameCount;playing=false;prologue=false;ClearStage();
 if(sequence==9){
  if(boat)boat.Dock();
  if(atmosphere)atmosphere.RiverPass(1);
  nextTrip=Time.time+6;Phenomena12.Rest(20);
 }
 if(cinematic)cinematic.enabled=false;if(cinematicListener)cinematicListener.enabled=false;if(gameplay)gameplay.enabled=originalCamera;if(listener)listener.enabled=originalListener;
 if(suspended!=null)for(int i=0;i<suspended.Length;i++)if(suspended[i])suspended[i].enabled=states[i];
 }
 Font masthead;
 void OnDestroy(){if(masthead)Destroy(masthead);}
 void OnDisable(){Finish();}
 void OnGUI(){
  if(Time.timeScale<=0)return;
  if(!playing){if(canBoard&&!VillageDialogue10.Speaking)RetroPrompt143.Draw(Label(Cmd.Use),"Sair de canoa e voltar ao trapiche");return;}
  int depth=GUI.depth;GUI.depth=-9000;
  if(sequence==9){DrawCrossing();GUI.depth=depth;return;}
  float w=Screen.width,h=Screen.height;
  float bar=Mathf.Clamp(h*.091f,43,102);
  var paper=new Color(.955f,.895f,.74f);
  var brass=new Color(.91f,.637f,.301f);
  var black=new Color(.013f,.019f,.017f,.986f);
  var face=RetroPrompt143.Style(TextPt(Mathf.Clamp(Mathf.RoundToInt(h/39),15,30)),paper);
  face.alignment=TextAnchor.MiddleCenter;face.wordWrap=true;
  var detail=RetroPrompt143.Style(Mathf.Clamp(Mathf.RoundToInt(h/52),12,23),brass);
  detail.alignment=TextAnchor.MiddleLeft;
  void Ink(float x,float y,float width,float height,Color tone)=>RetroPrompt143.Ink(new Rect(x,y,width,height),tone);
  void Matte(float alpha)=>Ink(0,0,w,h,new Color(.007f,.012f,.01f,Mathf.Clamp01(alpha)));
  string subtitle=prologue?"Sou jornalista. Vim de Belém para ouvir quem viu a luz.":beat>=0?reel[beat].text:"";
  bar=Mathf.Max(bar,face.CalcHeight(new GUIContent(subtitle),w*.906f)+12);
  Ink(0,0,w,bar,black);Ink(0,h-bar,w,bar,black);
  var old=GUI.color;
  if(prologue){
   float u=Mathf.Clamp01(prologueTime/IntroSeconds);
   Matte(.28f);
   GUI.color=new Color(1,1,1,Mathf.Min(1,prologueTime*1.5f));
   var logo=RetroPrompt143.Style(Mathf.Clamp(Mathf.RoundToInt(h/8.3f),33,113),paper);
   if(!masthead)masthead=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},70);
   logo.font=masthead;logo.wordWrap=false;
   logo.alignment=TextAnchor.MiddleLeft;
   GUI.Label(new Rect(.08f*w,.472f*h,.87f*w,.16f*h),"Colares",logo);
   GUI.Label(new Rect(.083f*w,.436f*h,.7f*w,.056f*h),"PARÁ    /    OUTUBRO DE 1977",detail);
   Ink(.082f*w,.64f*h,.232f*w,2,brass);
   GUI.Label(new Rect(.08f*w,.646f*h,.86f*w,bar),"CADERNO DE MIGUEL ALMEIDA",detail);
   GUI.Label(new Rect(.047f*w,h-bar,.906f*w,bar),subtitle,face);
   GUI.Label(new Rect(.042f*w,0,.71f*w,bar),"NARRATIVA FICCIONAL",detail);
   Matte(Mathf.Max(1-prologueTime*1.5f,(u-.93f)/.07f));
  }else if(sequence==8&&beat==26){
   Matte(.88f);
   var title=RetroPrompt143.Style(Mathf.Clamp(Mathf.RoundToInt(h/19),26,55),paper);
   title.alignment=TextAnchor.MiddleCenter;
   GUI.Label(new Rect(0,.252f*h,w,.146f*h),"COLARES   1977",title);
   Ink(.424f*w,.413f*h,.152f*w,2,brass);
   GUI.Label(new Rect(w*.1f,h*.435f,w*.8f,h*.27f),"Fim da investigação\n\nUma ficção inspirada em relatos de Colares, Pará.\nOs personagens, documentos e diálogos do jogo são inventados.",face);
   Matte(Mathf.Clamp01((localTime-.78f)*4.55f));
  }else{
   if(elapsed<3.56f){
    GUI.color=new Color(1,1,1,Mathf.Clamp01((3.56f-elapsed)*2));
    var title=sequence==8?"EPÍLOGO":(sequence+1).ToString("00")+"    /    "+chapterNames[sequence];
    GUI.Label(new Rect(w*.042f,0,w*.84f,bar),title,detail);
   }
   GUI.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Min(localTime*16,(1-localTime)*12)));
   if(beat>=0)GUI.Label(new Rect(w*.047f,h-bar,.906f*w,bar),reel[beat].text,face);
   Matte(Mathf.Max(1-elapsed*1.65f,1-(duration-elapsed)*1.75f));
  }
  GUI.color=old;
  if(prologue||elapsed<2.65f){
   detail.alignment=TextAnchor.MiddleRight;
   GUI.Label(new Rect(w*.663f,0,w*.297f,bar),prologue?Label(Cmd.Skip)+"  Avançar":Label(Cmd.Close)+"  Pular",detail);
  }
  GUI.depth=depth;
 }
}
}
