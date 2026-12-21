using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class VillageResident10 : MonoBehaviour {
 public string residentName;
 internal bool Recounting;
 internal float Glance;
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
 bool wasNight,market,meeting;
 internal bool OnAlert {get;private set;}
 internal Vector3 AlertPoint {get;private set;}
 internal bool SocialTurn=>partner&&((Mathf.FloorToInt(Time.time*.53f)&1)==0)==(personality<partner.personality);
 float takeNotice,holdBreath;
 // A fisherman watches the river, a radio operator follows static, and a neighbour can
 // notice the other people looking up. Stagger both the interruption and the return.
 void Listen(){
  bool campaign=CinematicAtmosphere133.Visible||phenomena&&phenomena.SignalActive&&phenomena.apparition;
  bool nearby=AnomalyDirector.Active&&(AnomalyDirector.Point-transform.position).sqrMagnitude<36*36;
  bool hears=nearby&&(
   (personality==2||personality==6)&&AnomalyDirector.Noise>.15f||
   (personality==0||personality==4)&&AnomalyDirector.Current==3||
   AnomalyDirector.Hush>(personality==1||personality==5?.55f:.88f));
  bool stimulus=campaign||nearby&&AnomalyDirector.Witness||hears;
  if(stimulus){
   if(!wasSignal)takeNotice=Time.time+.14f+Mathf.Repeat(personality*.58f,1.26f);
   if(Time.time>=takeNotice){
    AlertPoint=campaign?(CinematicAtmosphere133.Visible?CinematicAtmosphere133.Position:phenomena.apparition.position):AnomalyDirector.Point;
    holdBreath=Time.time+.32f+.18f*personality;
   }
  }
  wasSignal=stimulus;
  bool alert=Time.time<holdBreath;
  if(alert&&!OnAlert){wait=Mathf.Max(wait,Random.Range(2f,5f));avoidanceTime=0;}
  OnAlert=alert;
 }
 Transform porch;
 // Keep the doorstep clear. These three residents live along the east side of the street.
 void LocatePorch(){
  if(personality>=6&&residence){porch=residence;return;}
  string lot=personality==1?"Casa 3":personality==2?"Casa 1":personality==4?"Casa 9":null;
  if(lot==null)return;
  var homes=GameObject.Find("Village homes");
  if(homes)porch=homes.transform.Find(lot);
 }
 void ChooseRoutine(bool night){
  var axis=destination-origin;axis.y=0;
  market=!night&&personality==5&&visits%4==0;
  meeting=!night&&(personality==1||personality==2)&&visits%4==0;
  Vector3 candidate=destination;
  if(market)candidate=new Vector3(10.6f,origin.y,108.4f);
  else if(meeting)candidate=new Vector3(2.65f,origin.y,personality==1?-55.2f:-57.15f);
  else if(night&&porch&&personality==6)candidate=porch.TransformPoint(0,0,-5.96f);
  else if(night&&porch)candidate=porch.TransformPoint(personality==2?.72f:-.72f,0,-6.28f);
  else if(night)candidate=origin+Vector3.ClampMagnitude(axis,personality==0?3.2f:2.8f);
  else if(personality>=6)candidate=destination;
  else if(personality!=0)candidate=origin+axis*Random.Range(.65f,1f)+Vector3.Cross(Vector3.up,axis.normalized)*Random.Range(-.68f,.68f);
  if(!Grounded(candidate,out var ground)){
   candidate=destination;meeting=market=false;
  }else candidate=ground.point+Vector3.up*groundOffset;
  routineTarget=candidate;hasRoutineTarget=true;
 }
 internal static readonly System.Collections.Generic.List<VillageResident10> ActiveResidents = new System.Collections.Generic.List<VillageResident10>();
 void OnEnable(){ActiveResidents.Add(this);}
 void OnDisable(){ActiveResidents.Remove(this);}
 void Start(){animated=GetComponent<ResidentAnimation14>()!=null;origin=transform.position;lastPosition=origin;neighbors=FindObjectsByType<VillageResident10>();switch(residentName){case "Seu Bento":personality=0;break;case "Dona Celina":personality=1;break;case "Raimundo":personality=2;break;case "Luzia":personality=3;break;case "Antonio":case "Antônio":personality=4;break;case "Joana Sales":personality=6;break;case "Nilo Pires":personality=7;break;default:personality=5;break;}LocatePorch();socialCooldown=Random.Range(12f,30f);phenomena=FindFirstObjectByType<Phenomena12>();weather=FindFirstObjectByType<AtmosphericWeather26>();wait=Random.Range(1f,8f);
 // Let the first visit read like a workday, including the wait before the first route.
 if(personality>=1&&personality<=4&&(!weather||weather.Daylight>=.26f))activity=Jobs[personality];
 if(personality==5){activity="Sentada";wait=14;}
 if(personality==0){activity="Pescando";wait=19;}routineSpeed=new[]{.78f,.85f,.96f,.80f,1.10f,.92f,.93f,1.04f}[personality]*Random.Range(.94f,1.06f);if(Physics.Raycast(origin+Vector3.up*2,Vector3.down,out RaycastHit hit,4f,~0,QueryTriggerInteraction.Ignore))groundOffset=Mathf.Clamp(origin.y-hit.point.y,0,.2f);}
 public bool AtSeat=>personality==5&&Vector3.ProjectOnPlane(transform.position-origin,Vector3.up).sqrMagnitude<.0324f;
 void SelectActivity(bool night){
  activityClock=0;
  if(personality==5&&AtSeat)activity="Sentada";
  else if(night&&porch&&returning)activity=personality==2?"Escutando o sinal":"À porta de casa";
  else if(night)activity=personality==2?"Escutando o sinal":personality==0?"Observando o rio":"Conferindo o caminho";
  else if(personality>=6)activity=returning?Jobs[personality]:"Descansando";
  else if(market&&returning)activity="Buscando mantimentos";
  else if(meeting&&returning)activity="Aguardando na rua";
  else activity=personality==5?"Descansando":returning||personality==0?Jobs[personality]:"Descansando";
 }
 void Update(){
  if(Time.timeScale<=0)return;
  if(Recounting){Pose(0);return;}
  var cam=InteractionFocus120.View();
  bool speaking=VillageDialogue10.Speaking==this;float distance=cam?Vector3.Distance(cam.transform.position,transform.position):float.PositiveInfinity;bool near=speaking||distance<1.5f;if(!attentive&&distance<3.2f&&cam){var direction=cam.transform.position-transform.position;direction.y=0;if(direction.sqrMagnitude>.01f&&Clear(direction.normalized,Mathf.Max(.1f,distance-.65f))){attentive=true;attentionUntil=Time.time+2.5f+personality*.25f;}}if(distance>4.2f)attentive=false;bool noticing=attentive&&Time.time<attentionUntil;
  Listen();
  bool signal=OnAlert;
  bool night=weather&&weather.Daylight<.26f;
  bool rain=weather&&weather.intensity>.7f;
  if(wasNight!=night){
   wasNight=night;returning=true;hasRoutineTarget=false;wait=Mathf.Min(wait,2);
   market=meeting=false;socialTime=0;avoidanceTime=0;
  }
  socialCooldown=Mathf.Max(0,socialCooldown-Time.deltaTime);
  if(near||noticing||signal||rain||StoryEvents1211.Active){if(partner&&partner.partner==this){partner.partner=null;partner.socialTime=0;}partner=null;socialTime=0;}
  if(StoryEvents1211.Active&&!near&&!signal){RoutineState="Atento ao ambiente";Pose(0);return;}
  if(!near&&!noticing&&!signal&&!rain){if(partner&&socialTime>0&&Vector3.Distance(transform.position,partner.transform.position)<3){socialTime-=Time.deltaTime;RoutineState="Conversando com "+partner.residentName;var face=partner.transform.position-transform.position;face.y=0;if(face.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(face),Time.deltaTime*3);Pose(0);return;}partner=null;if(socialCooldown<=0||meeting&&returning&&wait>0){socialCooldown=Random.Range(25f,50f);foreach(var other in neighbors){if(!other||other==this||other.partner||other.socialCooldown>0&&!other.meeting||VillageDialogue10.Speaking==other)continue;var d=other.transform.position-transform.position;d.y=0;if(d.magnitude<1.2f||d.magnitude>2.6f||!Clear(d.normalized,Mathf.Max(.1f,d.magnitude-.5f)))continue;meeting=other.meeting=false;partner=other;other.partner=this;socialTime=other.socialTime=Random.Range(4f,8f);other.socialCooldown=40;break;}}}
  if(signal&&!speaking){
   RoutineState=Reactions[personality];
   var look=AlertPoint-transform.position;look.y=0;
   if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*2);
   Pose(0);return;
  }
  // Resume the interrupted routine after looking away.
  if(near||noticing||wait>0||speed<=.05f){RoutineState=speaking?"Conversando":near||noticing?"Observando o visitante":rain?"Aguardando a chuva":activity;activityClock+=Time.deltaTime;if(!near&&!noticing&&wait>0&&(activity=="Pescando"||activity=="Sentada")){
   transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(personality==0?Vector3.forward:Vector3.back),Time.deltaTime*3);
  }else if(!near&&!noticing&&wait>0){idleLook+=Time.deltaTime;transform.Rotate(0,Mathf.Sin(idleLook*.7f)*Time.deltaTime*(activityClock<3?9:2),0);}if((near||noticing)&&cam){var facing=cam.transform.position-transform.position;facing.y=0;if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),Time.deltaTime*4);}wait=Mathf.Max(0,wait-Time.deltaTime);Pose(0);return;}
  RoutineState=rain?"Retornando ao ponto inicial":returning?"Voltando":night?(porch?"Voltando para casa":"Ronda noturna"):market?"Indo à venda":"Caminhando";
  if(!returning&&!rain&&!hasRoutineTarget)ChooseRoutine(night);
  Vector3 target=returning||rain?origin:routineTarget;
  Vector3 delta=target-transform.position;delta.y=0;
  if(delta.magnitude<(personality==5?.055f:.15f)){
   if(rain)returning=false;
   else {if(returning&&!night)visits++;returning=!returning;}
   hasRoutineTarget=false;SelectActivity(night);
   wait=rain?Random.Range(8f,18f):night?(porch&&returning?Random.Range(17f,24f):Random.Range(8f,16f)):meeting&&returning?18:market&&returning?12:Random.Range(6f,14f)+personality*.6f;
   if(meeting&&returning)socialCooldown=0;
   Pose(0);return;
  }
  float paceTarget=speed*routineSpeed*(rain?1.2f:night?.68f:1f);paceNow=Mathf.SmoothDamp(paceNow,paceTarget,ref paceVelocity,.35f);float pace=paceNow;
  Vector3 dir=delta.normalized;avoidanceTime=Mathf.Max(0,avoidanceTime-Time.deltaTime);
  if(avoidanceTime>0&&Clear(avoidance,.65f))dir=avoidance;
  else if(!Clear(dir,.65f)){bool found=false;foreach(float angle in DetourAngles){var alternative=Quaternion.Euler(0,angle,0)*dir;if(Clear(alternative,.8f)&&Grounded(transform.position+alternative*.5f,out _)){avoidance=dir=alternative;avoidanceTime=1.2f;found=true;break;}}if(!found){hasRoutineTarget=false;returning=!returning;wait=Random.Range(2f,5f);Pose(0);return;}}
  transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*5);
  Vector3 step=dir*Mathf.Min(delta.magnitude,pace*Time.deltaTime);
  Vector3 next=transform.position+step;
  if(Physics.Raycast(next+Vector3.up*.65f,Vector3.down,out RaycastHit ground,1.4f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f){next.y=ground.point.y+groundOffset;transform.position=next;}else{hasRoutineTarget=false;wait=2;returning=!returning;Pose(0);return;}
  if(Vector3.Distance(lastPosition,transform.position)<.075f*Time.deltaTime)stuckTime+=Time.deltaTime;else stuckTime=0;lastPosition=transform.position;if(stuckTime>2){hasRoutineTarget=false;returning=!returning;wait=2;stuckTime=0;}phase+=Time.deltaTime*6*pace;Pose(Mathf.Sin(phase)*22);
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
