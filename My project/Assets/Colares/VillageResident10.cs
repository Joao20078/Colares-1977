using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class VillageResident10 : MonoBehaviour {
 public string residentName;
 internal bool Recounting;
 public bool SharedWork {get;internal set;}
 internal float Glance,Reach;
 public Transform residence;
 public string trade;
 public string address;
 public AudioClip testimonyVoice;
 [TextArea] public string testimony;
 public Vector3 destination;
 public Transform leftLeg,rightLeg,leftArm,rightArm;
 public float speed=.8f;
 Vector3 origin, routineTarget; bool hasRoutineTarget; int visits; float idleLook; static readonly float[] DetourAngles={35f,-35f,70f,-70f,100f,-100f}; public string RoutineState {get;private set;}="Descansando";
 bool returning; string activity="Descansando"; float activityClock; bool animated;
 float phase,wait,groundOffset;
 AtmosphericWeather26 weather;
 float routineSpeed=1, stride, strideVelocity, paceNow, paceVelocity, stuckTime, socialCooldown, socialTime; Vector3 lastPosition; VillageResident10 partner; VillageResident10[] neighbors; int personality;
 Phenomena12 phenomena; float avoidanceTime; Vector3 avoidance; bool wasSignal; bool attentive; float attentionUntil; readonly RaycastHit[] obstacleHits=new RaycastHit[24];
 bool Clear(Vector3 dir,float distance){int count=Physics.SphereCastNonAlloc(transform.position+Vector3.up*.65f,.18f,dir,obstacleHits,distance,~0,QueryTriggerInteraction.Ignore);for(int i=0;i<count;i++){var hit=obstacleHits[i];if(hit.transform!=transform&&!hit.transform.IsChildOf(transform))return false;}return count<obstacleHits.Length;}
 bool Grounded(Vector3 pos,out RaycastHit ground){return Physics.Raycast(pos+Vector3.up*.65f,Vector3.down,out ground,1.4f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f;}
 static readonly string[] Jobs={"Pescando","Cuidando da varanda","Verificando o rádio","Observando a rua","Conferindo o caminho","Buscando mantimentos","Separando encomendas","Conferindo a bússola"};
 static readonly string[] Reactions={"Recolhendo a linha","Protegendo os olhos","Escutando o sinal","Procurando a origem","Apontando para a mata","Chamando os vizinhos","Protegendo a mercadoria","Marcando a direção"};
 internal bool Raining=>weather&&weather.intensity>(wasRain?.59f:.7f);
 bool wasRain,wasNight,wasEvening,market,meeting,hasReachedDoor;
 internal bool OnAlert {get;private set;}
 internal Vector3 AlertPoint {get;private set;}
 float exchangeStart;
 int previousPartner=-1,meetings;
 string streetLine;
 public string StreetLine=>InCompany&&SocialTurn&&!OnAlert?streetLine:null;
 internal bool SocialTurn=>partner&&((Mathf.FloorToInt((Time.time-exchangeStart)/3.25f)&1)==0)==(personality<partner.personality);
 public bool Demonstrating=>VillageDialogue10.Showing(this);
 // Partners share one turn clock. A short exchange lasts long enough to hear both sides.
 void BeginExchange(VillageResident10 other){
  var first=personality<other.personality?this:other;
  var next=first==this?other:this;
  bool again=first.previousPartner==next.personality&&first.meetings%2==1;
  (first.streetLine,next.streetLine)=(first.personality,next.personality,again) switch{
   (1,2,false)=>(Lex.Key("VillageResident.17"),Lex.Key("VillageResident.18")),
   (1,2,true)=>(Lex.Key("VillageResident.19"),Lex.Key("VillageResident.20")),
   (4,7,false)=>(Lex.Key("VillageResident.21"),Lex.Key("VillageResident.22")),
   (4,7,true)=>(Lex.Key("VillageResident.23"),Lex.Key("VillageResident.24")),
   (1,6,_)=>(Lex.Key("VillageResident.25"),Lex.Key("VillageResident.26")),
   (2,6,_)=>(Lex.Key("VillageResident.27"),Lex.Key("VillageResident.28")),
   _ when AtDusk=>(Lex.Key("VillageResident.29"),Lex.Key("VillageResident.30")),
   _ when again=>(Lex.Key("VillageResident.31"),Lex.Key("VillageResident.32")),
   _=>(Lex.Key("VillageResident.33"),Lex.Key("VillageResident.34"))
  };
  first.previousPartner=next.personality;first.meetings++;
  meeting=other.meeting=false;
  partner=other;other.partner=this;
  exchangeStart=other.exchangeStart=Time.time;
  socialTime=other.socialTime=6.5f;
  socialCooldown=other.socialCooldown=36;
 }
 float unease,stillUntil,routeDeadline;
 int lostTurns;
 public float Unease=>unease;
 int heardAtNight=-1;
 public int RecentSignal=>unease>.17f?heardAtNight:-1;
 public bool InCompany=>partner&&partner.partner==this&&socialTime>0;
 public bool AfterDark=>weather&&weather.Night;
 public bool AtDusk=>weather&&weather.Evening&&!weather.Night;
 void LeaveConversation(){
  if(partner&&partner.partner==this){
   partner.partner=null;partner.socialTime=0;partner.socialCooldown=24;
  }
  partner=null;socialTime=0;
 }
 bool TalkToNeighbor(){
  if(InCompany&&(transform.position-partner.transform.position).sqrMagnitude<9){
   socialTime=6.5f-(Time.time-exchangeStart);
   if(socialTime<=0){LeaveConversation();return false;}
   RoutineState="Conversando com "+partner.residentName;
   Vector3 face=partner.transform.position-transform.position;face.y=0;
   if(face.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(face),1-Mathf.Exp(-Time.deltaTime*3));
   Pose(0);return true;
  }
  if(partner)LeaveConversation();
  if(socialCooldown>0)return false;
  // Retry a missed rendezvous during the actual stop. A failed search
  // must not count as a completed conversation for either participant.
  socialCooldown=meeting?.42f:1.7f+.08f*personality;
  foreach(var other in neighbors){
   if(!other||other==this||!other.isActiveAndEnabled||other.partner||other.OnAlert||other.Recounting||
     other.Raining||other.AfterDark||StoryEvents1211.Guiding(other)||
     other.unease>.42f||other.socialCooldown>2.4f||VillageDialogue10.Speaking==other)continue;
   var d=other.transform.position-transform.position;d.y=0;
   float distance=d.magnitude;
   if(distance<1.16f||distance>2.75f||Mathf.Abs(other.transform.position.y-transform.position.y)>.56f)continue;
   var chest=Vector3.up*1.25f;
   if(Physics.Linecast(transform.position+chest,other.transform.position+chest,out var hit,~0,QueryTriggerInteraction.Ignore)
     &&!hit.transform.IsChildOf(other.transform))continue;
   BeginExchange(other);Pose(0);return true;
  }
  return false;
 }
 Vector3 GiveWay(Vector3 dir){
  // Keep to the right on an approaching path. Yield briefly to a person crossing.
  foreach(var other in neighbors){
   if(!other||other==this||!other.isActiveAndEnabled)continue;
   Vector3 diff=other.transform.position-transform.position;
   if(Mathf.Abs(diff.y)>.6f)continue;
   diff.y=0;
   float ahead=Vector3.Dot(diff,dir);
   if(ahead<.01f||ahead>1.48f)continue;
   var right=Vector3.Cross(Vector3.up,dir);
   float lateral=Vector3.Dot(diff,right);
   if(Mathf.Abs(lateral)>.64f)continue;
   float side=lateral>.12f?-1:1;
   dir=(dir+side*right*((1.54f-ahead)*1.33f)).normalized;
  }
  return dir;
 }
 void StartReturn(){
  returning=true;market=meeting=false;hasRoutineTarget=false;
  wait=Mathf.Min(wait,.55f+.185f*personality);
  avoidanceTime=0;lostTurns=0;routeDeadline=0;hasReachedDoor=false;
  LeaveConversation();
 }

 float takeNotice,holdBreath;
 // Local recollection is independent of Miguel's field notes and the interview bit.
 static readonly float[] noticeDelay={.22f,.64f,.18f,1.14f,.39f,.86f,.34f,1.56f};
 static readonly float[] listenFor={1.7f,2.4f,.9f,3.6f,1.5f,2.8f,1.1f,1.9f};
 string memoryKey;
 public int Remembered=>memoryKey==null?-1:Campaign163.GetInt(memoryKey)-1;
 internal void ResetAttention(){
  memoryKey="Colares.Vigia165."+Objectives1201.ResidentIndex(residentName);
  latchKey="Colares.Portada."+Objectives1201.ResidentIndex(residentName);
  latched=!Menu16.FreeExploration&&Campaign163.Active>=0&&Campaign163.GetInt(latchKey)!=0;
  sawDay=false;fastening=0;
  heardAtNight=-1;wasSignal=OnAlert=false;takeNotice=holdBreath=stillUntil=unease=0;
  SharedWork=Campaign163.GetInt("Colares.Oficio165."+Objectives1201.ResidentIndex(residentName))>0;
 }
 // A fisherman watches the river, a radio operator follows static, and a neighbour can
 // notice the other people looking up. Stagger both the interruption and the return.
 void Listen(){
  bool campaign=CinematicAtmosphere133.Visible||phenomena&&phenomena.SignalActive&&phenomena.apparition;
  bool nearby=AnomalyDirector.Active&&(AnomalyDirector.Point-transform.position).sqrMagnitude<36*36;
  bool hears=nearby&&(
   (personality==2||personality==6)&&AnomalyDirector.Noise>.15f||
   (personality==0||personality==4)&&AnomalyDirector.Current==3||
   AnomalyDirector.Hush>(personality==1||personality==5?.55f:.88f));
  bool passing=nearby&&AnomalyDirector.Current==14&&AnomalyDirector.Hush>.1f;
  bool vigil=StoryEvents1211.Vigil&&StoryEvents1211.Stillness>.4f&&(StoryEvents1211.Attention-transform.position).sqrMagnitude<33*33;
  bool startled=StoryEvents1211.Alarm(transform.position);
  bool paper=StoryEvents1211.HeardPaper(transform.position,personality);
  bool stimulus=paper||startled||vigil||campaign||nearby&&AnomalyDirector.Witness||hears||passing;
  if(stimulus){
   if(!wasSignal){
    bool familiar=AnomalyDirector.Active&&Remembered==AnomalyDirector.Current;
    bool local=nearby&&((personality==0&&AnomalyDirector.Catalog[AnomalyDirector.Current].place==AnomalyDirector.Area.Bank)||
     (personality==2&&AnomalyDirector.Noise>.15f)||personality==4&&AnomalyDirector.Catalog[AnomalyDirector.Current].place==AnomalyDirector.Area.Forest);
    takeNotice=Time.time+noticeDelay[personality]*(familiar?.46f:local?.66f:1);
   }
   if(Time.time>=takeNotice){
    if(!campaign&&!vigil&&nearby&&AnomalyDirector.Current>=AnomalyDirector.NightStart){
     int signal=AnomalyDirector.Current;
     if(heardAtNight!=signal&&Campaign163.Active>=0)Campaign163.SetInt(memoryKey,signal+1);
     heardAtNight=signal;
    }
    AlertPoint=paper?StoryEvents1211.PaperSound:startled?StoryEvents1211.FieldPoint:vigil?StoryEvents1211.Attention:campaign?(CinematicAtmosphere133.Visible?CinematicAtmosphere133.Position:phenomena.apparition.position):AnomalyDirector.Point;
    holdBreath=Time.time+listenFor[personality];
   }
  }
  wasSignal=stimulus;
  bool alert=Time.time<holdBreath;
  if(alert&&!OnAlert){wait=Mathf.Max(wait,Random.Range(2f,5f));avoidanceTime=0;}
  if(OnAlert&&!alert){
   stillUntil=Time.time+2.3f+.43f*personality;
   StartReturn();
  }
  unease=Mathf.MoveTowards(unease,alert?1:0,Time.deltaTime*(alert?.48f:1f/(43+3*personality)));
  OnAlert=alert;
 }
 Transform porch;
 HouseDoor91 doorAtHome;
 string latchKey;
 bool latched,sawDay;
 float fastening;
 internal float LatchGesture=>Mathf.Sin(Mathf.PI*fastening);
 internal bool ClosingAt(Transform home)=>home==porch&&latched;
 void DuskChore(Camera lens,bool busy){
  if(!doorAtHome||!weather||!lens)return;
  if(!weather.Evening){sawDay=true;latched=false;fastening=0;return;}
  if(fastening>0){
   fastening=Mathf.Max(0,fastening-Time.deltaTime*.61f);
   if(busy){fastening=0;return;}
   var facing=doorAtHome.Threshold-transform.position;facing.y=0;
   if(facing.sqrMagnitude>.05f)
    transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(facing),Time.deltaTime*155);
  }
  if(latched||busy||Campaign163.Active<0)return;
  if(Menu16.FreeExploration){
   if(!sawDay||weather.Daylight>.55f-.034f*(personality%3))return;
  }else if(Evidence<(personality==1?1:personality==2?2:3))return;
  var p=transform.position;
  var distance=p-doorAtHome.Threshold;distance.y=0;
  if(distance.sqrMagnitude>16.25f||Vector3.Dot(distance,doorAtHome.IntoRoom)>0)return;
  var eye=lens.transform.position;
  var local=porch.InverseTransformPoint(eye);
  // Never close a player in a room, retry a blocked door or undo an intentional reopening.
  if(Mathf.Abs(local.x)<3.6f&&local.z> -5.4f&&local.z<3.5f)return;
  latched=true;fastening=1;wait=Mathf.Max(wait,2.1f);
  if(!Menu16.FreeExploration)Campaign163.MarkAtNextCheckpoint(latchKey);
  doorAtHome.PullTo(eye);
  AmbientSound130.Play(AmbientSound130.Cue.Veneziana,AmbientSound130.Bus.Ambiente,
   doorAtHome.Threshold+Vector3.up*1.58f,.115f,true,.88f+.042f*(personality%4));
 }
 // Keep the doorstep clear. These three residents live along the east side of the street.
 void LocatePorch(){
  if(personality>=6&&residence){porch=residence;return;}
  string lot=personality==1?"Casa 3":personality==2?"Casa 1":personality==4?"Casa 9":null;
  if(lot==null)return;
  var homes=GameObject.Find("Village homes");
  if(homes)porch=homes.transform.Find(lot);
 }
 Investigation11 dossier;
 int Evidence=>dossier&&!Menu16.FreeExploration?dossier.Pace:0;
 internal bool ShortRound=>dossier&&!Menu16.FreeExploration&&dossier.StoryChapter>=5;
 Vector3 RainStop(){
  if(porch&&personality<6)return porch.TransformPoint(personality==2?.91f:-.91f,0,-6.91f);
  return personality switch{
   0=>new Vector3(-54.875f,origin.y,-32),
   3=>new Vector3(-1.36f,origin.y,176.75f),
   6=>destination,
   7 when porch=>porch.TransformPoint(-.82f,0,-6.28f),
   _=>origin
  };
 }
 void ChooseRoutine(bool night){
  var axis=destination-origin;axis.y=0;
  market=!night&&personality==5&&visits%4==0;
  bool atTrail=personality==4||personality==7;
  bool atCounter=personality==1&&visits%4==2;
  meeting=!night&&(atCounter||(atTrail||personality==1||personality==2)&&visits%4==0);
  Vector3 candidate=destination;
  // A radio visit after the signal, then shorter, less social rounds.
  // Reuse the existing footing and obstacle tests for every destination.
  if(!night&&Evidence>=4&&!ShortRound&&personality==5&&visits%2==1&&origin.z>98){
   meeting=market=false;candidate=new Vector3(-5.12f,origin.y,113.01f);
  }else if(!night&&ShortRound&&personality!=3){
   meeting=market=false;candidate=origin+Vector3.ClampMagnitude(axis,personality==4||personality==7?4.1f:1.98f);
  }else if(!night&&weather&&weather.Evening){
   // Short errands near the doorway instead of a long outing at sundown.
   market=meeting=false;
   candidate=origin+Vector3.ClampMagnitude(axis,personality==5?1.7f:3.65f);
  }else if(!night&&personality==3&&visits%2==0&&origin.z>162){
   // Work from the inside edge of the square, clear of both through routes.
   candidate=new Vector3(-2.51f,origin.y,174.28f);
  }else if(!night&&personality==5&&visits%4==1&&origin.z>98){
   candidate=new Vector3(-5.12f,origin.y,113.01f);
  }else if(market)candidate=new Vector3(10.6f,origin.y,108.4f);
  else if(atCounter)candidate=new Vector3(3.15f,origin.y,-34.76f);
  else if(meeting&&atTrail)candidate=new Vector3(personality==4?14.17f:16.1f,origin.y,.12f);
  else if(meeting)candidate=new Vector3(2.65f,origin.y,personality==1?-55.2f:-57.15f);
  else if(night&&porch&&personality==6)candidate=porch.TransformPoint(0,0,-5.96f);
  else if(night&&porch)candidate=porch.TransformPoint(personality==2?.72f:-.72f,0,-6.28f);
  else if(night)candidate=origin+Vector3.ClampMagnitude(axis,personality==0?3.2f:2.8f);
  else if(personality>=6)candidate=destination;
  else if(personality!=0)candidate=origin+axis*Random.Range(.65f,1f)+Vector3.Cross(Vector3.up,axis.normalized)*Random.Range(-.68f,.68f);
  if(night&&!porch&&personality<6&&StoryEvents1211.Found(StoryEvents1211.Link(personality))){
   // After the visit, leave the middle of the street to listen from shelter.
   candidate=origin+Vector3.ClampMagnitude(axis,personality==0?1.62f:1.15f);
  }
  if(!Grounded(candidate,out var ground)){
   candidate=destination;meeting=market=false;
  }else candidate=ground.point+Vector3.up*groundOffset;
  routineTarget=candidate;hasRoutineTarget=true;lostTurns=0;
 }
 internal static readonly System.Collections.Generic.List<VillageResident10> ActiveResidents = new System.Collections.Generic.List<VillageResident10>();
 void OnEnable(){ActiveResidents.Add(this);}
 void OnDisable(){LeaveConversation();ActiveResidents.Remove(this);}
 void Start(){dossier=FindAnyObjectByType<Investigation11>();ResetAttention();animated=GetComponent<ResidentAnimation14>()!=null;origin=transform.position;lastPosition=origin;neighbors=FindObjectsByType<VillageResident10>();switch(residentName){case "Seu Bento":personality=0;break;case "Dona Celina":personality=1;break;case "Raimundo":personality=2;break;case "Luzia":personality=3;break;case "Antonio":case "Antônio":personality=4;break;case "Joana Sales":personality=6;break;case "Nilo Pires":personality=7;break;default:personality=5;break;}LocatePorch();if(porch)doorAtHome=porch.GetComponentInChildren<HouseDoor91>();socialCooldown=Random.Range(12f,30f);phenomena=FindAnyObjectByType<Phenomena12>();weather=FindAnyObjectByType<AtmosphericWeather26>();wait=Random.Range(1f,8f);
 // The last shift is still bringing in nets while the launch ties up.
 if(personality>0&&(!weather||!weather.Night||!Menu16.FreeExploration&&Evidence<2)){
  activity=Jobs[personality];wait=Random.Range(4f,8f);
 }
 if(personality==5){activity="Sentada";wait=14;}
 if(personality==0){activity="Pescando";wait=19;}routineSpeed=new[]{.78f,.85f,.96f,.80f,1.10f,.92f,.93f,1.04f}[personality]*Random.Range(.94f,1.06f);if(Physics.Raycast(origin+Vector3.up*2,Vector3.down,out RaycastHit hit,4f,~0,QueryTriggerInteraction.Ignore))groundOffset=Mathf.Clamp(origin.y-hit.point.y,0,.2f);}
 // A short stop at the fish stand. His usual route still starts at the radio house.
 internal void OpeningErrand(){
  if(personality!=2||!GameObject.Find("Campos e margens/Abrigo da pesca"))return;
  Vector3 p=new(2.37f,.86f,-68.21f);
  if(!Physics.Raycast(p,Vector3.down,out var floor,1.3f,~0,QueryTriggerInteraction.Ignore)||floor.normal.y<.85f)return;
  p.y=floor.point.y+groundOffset;
  if(Physics.CheckCapsule(p+Vector3.up*.32f,p+Vector3.up*1.49f,.28f,~0,QueryTriggerInteraction.Ignore))return;
  transform.SetPositionAndRotation(p,Quaternion.Euler(0,151,0));
  lastPosition=p;hasRoutineTarget=false;
  wait=42;activityClock=0;activity=Jobs[2];
 }
 public bool AtSeat=>personality==5&&Vector3.ProjectOnPlane(transform.position-origin,Vector3.up).sqrMagnitude<.0324f;
 void SelectActivity(bool night){
  activityClock=0;
  if(personality==5&&AtSeat)activity="Sentada";
  else if(night&&porch&&returning)activity=personality==2?"Escutando o sinal":"À porta de casa";
  else if(night)activity=personality==2?"Escutando o sinal":personality==0?"Observando o rio":"Conferindo o caminho";
  else if(returning&&personality==3&&Vector2.Distance(new(transform.position.x,transform.position.z),new(-2.51f,174.28f))<.27f)
   activity="Arrumando as fitas";
  else if(returning&&personality==5&&Vector2.Distance(new(transform.position.x,transform.position.z),new(-5.12f,113.01f))<.27f)
   activity="Verificando o rádio";
  else if(meeting&&returning)activity="Aguardando na rua";
  else if(personality>=6)activity=returning?Jobs[personality]:"Descansando";
  else if(market&&returning)activity="Buscando mantimentos";
  else activity=personality==5?"Descansando":returning||personality==0?Jobs[personality]:"Descansando";
 }
 public float ListeningAtDusk {get;private set;}
 float tideBreak;
 // Brief stops within the normal rest at the dock or porch, never during navigation.
 bool WatchRiver(){
  if(activityClock<1.2f||Time.time<tideBreak||wait<2.2f||!TideCase160.Started)return false;
  ListeningAtDusk=Time.time;
  tideBreak=Time.time+42+personality*11;
  return true;
 }
 void Update(){
  if(Time.timeScale<=0)return;
  if(Recounting){Pose(0);return;}
  var cam=InteractionFocus120.View();
  bool speaking=VillageDialogue10.Speaking==this;float distance=cam?Vector3.Distance(cam.transform.position,transform.position):float.PositiveInfinity;bool near=speaking||distance<1.5f;if(!attentive&&distance<3.2f&&cam){var direction=cam.transform.position-transform.position;direction.y=0;if(direction.sqrMagnitude>.01f&&Clear(direction.normalized,Mathf.Max(.1f,distance-.65f))){attentive=true;attentionUntil=Time.time+2.5f+personality*.25f;}}if(distance>4.2f)attentive=false;bool noticing=attentive&&Time.time<attentionUntil;
  Listen();
  bool signal=OnAlert;
  bool leading=StoryEvents1211.Guiding(this);
  // A night arrival must not send every witness home before Miguel steps off the boat.
  // Only free exploration uses the solar cycle to end a work shift.
  bool night=AfterDark&&(Menu16.FreeExploration||Evidence>=(personality==0?4:personality==2?2:personality==1?1:3));
  bool rain=Raining;
  bool evening=weather&&weather.Evening;
  if(wasNight!=night||wasEvening!=evening||wasRain!=rain){
   wasRain=rain;
   wasNight=night;wasEvening=evening;StartReturn();
   activity=night?"Recolhendo as coisas":evening?"Arrumando a varanda":"Começando o dia";
  }
  socialCooldown=Mathf.Max(0,socialCooldown-Time.deltaTime);
  DuskChore(cam,near||noticing||signal||StoryEvents1211.Active||leading||InCompany||AnomalyDirector.Active);
  // Passers-by can overhear a pair. Talking directly always takes precedence.
  if(InCompany)noticing=false;
  // Only people who could hear the document react. Distant pairs
  // can keep working or chatting while a clue is being examined.
  bool streetEvent=StoryEvents1211.Active&&StoryEvents1211.Passage<0;
  bool busy=near||noticing||signal||rain||streetEvent||unease>.4f||night;
  if(busy||leading)LeaveConversation();
  if(leading&&!speaking&&!signal){
   // Let Bento choose his way along the pier with the ordinary avoidance and footing tests.
   var goal=StoryEvents1211.PierGoal;
   if(Vector3.ProjectOnPlane(goal-transform.position,Vector3.up).sqrMagnitude<.16f){
    RoutineState="Esperando Miguel";Pose(0);return;
   }
   rain=returning=noticing=near=false;busy=true;wait=0;
   hasRoutineTarget=true;routineTarget=goal;routineSpeed=1;
  }
  if(streetEvent&&!near&&!signal){RoutineState="Atento ao ambiente";Pose(0);return;}
  if(!busy&&TalkToNeighbor())return;
  if(!leading&&!signal&&!near&&!noticing&&Time.time<stillUntil){
   RoutineState="Escutando a rua";Pose(0);return;
  }
  if(signal&&!speaking){
   RoutineState=Reactions[personality];
   var look=AlertPoint-transform.position;look.y=0;
   if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*2);
   Pose(0);return;
  }
  if(speaking){
   RoutineState=Demonstrating?Jobs[personality]:"Conversando";
   var facing=cam.transform.position-transform.position;facing.y=0;
   if(facing.sqrMagnitude>.01f){
    // Turn with the shoulders. Let the neck finish the last few degrees.
    var body=Quaternion.LookRotation(facing)*Quaternion.Euler(0,personality%2==0?8:-7,0);
    float angle=Quaternion.Angle(transform.rotation,body);
    transform.rotation=Quaternion.RotateTowards(transform.rotation,body,Mathf.Min(138,angle*5)*Time.deltaTime);
   }
   routeDeadline=0;Pose(0);return;
  }
  // The two witnesses pause differently and can still be approached mid-gesture.
  if(!near&&!noticing&&wait>0&&evening&&!rain&&personality<=1&&!InCompany&&
     ((ListeningAtDusk>0&&Time.time-ListeningAtDusk<3.6f)||WatchRiver())){
   RoutineState=personality==0?"Escutando a correnteza":"De ouvido na janela";
   var toward=new Vector3(-1,0,personality==0?.16f:.46f);
   transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(toward),Time.deltaTime*72);
   wait=Mathf.Max(0,wait-Time.deltaTime);routeDeadline=0;Pose(0);return;
  }
  // Resume the interrupted routine after looking away.
  if(near||noticing||wait>0||speed<=.05f){routeDeadline=0;RoutineState=near||noticing?"Observando o visitante":rain?"Aguardando a chuva":activity;activityClock+=Time.deltaTime;if(!near&&!noticing&&wait>0&&rain){
   var facing=porch?-porch.forward:personality==0?Vector3.forward:Vector3.back;
   transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(facing),Time.deltaTime*71);
  }else if(!near&&!noticing&&wait>0&&(activity=="Pescando"||activity=="Sentada")){
   transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(personality==0?Vector3.forward:Vector3.back),Time.deltaTime*3);
  }else if(!near&&!noticing&&wait>0&&(activity=="Arrumando as fitas"||activity=="Verificando o rádio"&&personality==5)){
   var point=personality==3?new Vector3(-3.33f,transform.position.y,174.54f):new Vector3(-6.22f,transform.position.y,113.74f);
   var toWork=point-transform.position;
   if(toWork.sqrMagnitude>.02f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(toWork),Time.deltaTime*4);
  }else if(!near&&!noticing&&wait>0){idleLook+=Time.deltaTime;transform.Rotate(0,Mathf.Sin(idleLook*.7f)*Time.deltaTime*(activityClock<3?9:2),0);}if((near||noticing)&&cam){var facing=cam.transform.position-transform.position;facing.y=0;if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),Time.deltaTime*4);}wait=Mathf.Max(0,wait-Time.deltaTime);Pose(0);return;}
  RoutineState=leading?"Mostrando o cais":rain?"Procurando abrigo":returning?"Voltando":night?(porch?"Voltando para casa":"Ronda noturna"):market?"Indo à venda":"Caminhando";
  // A long pause at the door is followed by a short return, including on long campaign nights.
  if(night&&returning&&hasReachedDoor)RoutineState="Olhando a rua";
  if(!returning&&!rain&&!hasRoutineTarget)ChooseRoutine(night);
  Vector3 target=rain?RainStop():returning?origin:routineTarget;
  if(!rain&&night&&returning&&porch&&personality<6&&(!latched||hasReachedDoor))
   target=porch.TransformPoint(personality==2?-.94f:.94f,0,-6.85f);
  Vector3 delta=target-transform.position;delta.y=0;
  if(delta.magnitude<(personality==5?.055f:.15f)){
   if(rain)returning=false;
   else {if(returning&&!night)visits++;returning=!returning;}
   hasReachedDoor=night&&porch&&returning&&!rain;
   routeDeadline=0;lostTurns=0;hasRoutineTarget=false;SelectActivity(night);
   wait=rain?Random.Range(8f,18f):night?(porch&&returning?Random.Range(24f,39f)+personality:Random.Range(8f,16f)):meeting&&returning?18:market&&returning?12:Random.Range(6f,14f)+personality*.6f;
   if(Evidence>=6&&night&&porch&&returning)wait+=7+personality*1.3f;
   if(Evidence>=12&&night&&!porch&&personality!=0)wait*=.75f;
   if(meeting&&returning)socialCooldown=0;
   Pose(0);return;
  }
  if(routeDeadline<=0)routeDeadline=Time.time+13+delta.magnitude*3.9f;
  if(Time.time>routeDeadline||lostTurns>8){
   routeDeadline=0;lostTurns=0;hasRoutineTarget=false;returning=!returning;
   avoidanceTime=0;wait=3.4f;Pose(0);return;
  }
  float braking=Mathf.Lerp(.38f,1,Mathf.InverseLerp(.08f,.87f,delta.magnitude));
  float paceTarget=speed*routineSpeed*(rain?1.2f:night?.73f:1f)*braking*(1-.24f*unease);paceNow=Mathf.SmoothDamp(paceNow,paceTarget,ref paceVelocity,.35f);float pace=paceNow;
  Vector3 dir=GiveWay(delta.normalized);avoidanceTime=Mathf.Max(0,avoidanceTime-Time.deltaTime);
  if(avoidanceTime>0&&Clear(avoidance,.65f))dir=avoidance;
  else if(!Clear(dir,.65f)){bool found=false;foreach(float angle in DetourAngles){var alternative=Quaternion.Euler(0,angle,0)*dir;if(Clear(alternative,.8f)&&Grounded(transform.position+alternative*.5f,out _)){avoidance=dir=alternative;avoidanceTime=.82f;lostTurns++;found=true;break;}}if(!found){routeDeadline=0;hasRoutineTarget=false;returning=!returning;wait=Random.Range(2f,5f);Pose(0);return;}}
  transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*174);
  pace*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.18f,.89f,Vector3.Dot(transform.forward,dir)));
  Vector3 step=dir*Mathf.Min(delta.magnitude,pace*Time.deltaTime);
  Vector3 next=transform.position+step;
  if(Grounded(next,out var ground)&&Mathf.Abs(ground.point.y+groundOffset-transform.position.y)<.31f){next.y=ground.point.y+groundOffset;transform.position=next;}else{hasRoutineTarget=false;wait=2;returning=!returning;Pose(0);return;}
  if(pace>.16f&&Vector3.Distance(lastPosition,transform.position)<.075f*Time.deltaTime)stuckTime+=Time.deltaTime;else stuckTime=0;lastPosition=transform.position;if(stuckTime>2){hasRoutineTarget=false;returning=!returning;wait=2;stuckTime=0;}phase+=Time.deltaTime*6*pace;Pose(Mathf.Sin(phase)*22);
 }
 void Pose(float a){
  if(Mathf.Abs(a)<.001f){paceNow=Mathf.MoveTowards(paceNow,0,Time.deltaTime*3);}
  if(animated)return;
  stride=Mathf.SmoothDamp(stride,a,ref strideVelocity,.09f);a=stride;
  if(leftLeg)leftLeg.localRotation=Quaternion.Euler(a,0,0);
  if(rightLeg)rightLeg.localRotation=Quaternion.Euler(-a,0,0);
  if(leftArm)leftArm.localRotation=Quaternion.Euler(-a*.6f,0,0);
  if(rightArm)rightArm.localRotation=Quaternion.Euler(a*.6f,0,0);
 }
}

}
