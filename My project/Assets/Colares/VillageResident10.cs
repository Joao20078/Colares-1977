using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class VillageResident10 : MonoBehaviour {
 public string residentName;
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
 void ChooseRoutine(){hasRoutineTarget=false;var axis=destination-origin;axis.y=0;if(axis.sqrMagnitude<1)return;for(int i=0;i<6;i++){var candidate=origin+axis*Random.Range(.35f,1.05f)+Vector3.Cross(Vector3.up,axis.normalized)*Random.Range(-1.1f,1.1f);if(Grounded(candidate,out var hit)){routineTarget=hit.point+Vector3.up*groundOffset;hasRoutineTarget=true;return;}}}
 internal static readonly System.Collections.Generic.List<VillageResident10> ActiveResidents = new System.Collections.Generic.List<VillageResident10>();
 void OnEnable(){ActiveResidents.Add(this);}
 void OnDisable(){ActiveResidents.Remove(this);}
 void Start(){animated=GetComponent<ResidentAnimation14>()!=null;origin=transform.position;lastPosition=origin;neighbors=FindObjectsByType<VillageResident10>(FindObjectsSortMode.None);switch(residentName){case "Seu Bento":personality=0;break;case "Dona Celina":personality=1;break;case "Raimundo":personality=2;break;case "Luzia":personality=3;break;case "Antonio":case "Antônio":personality=4;break;default:personality=5;break;}socialCooldown=Random.Range(12f,30f);phenomena=FindFirstObjectByType<Phenomena12>();weather=FindFirstObjectByType<AtmosphericWeather26>();wait=Random.Range(1f,8f);
 if(personality==5){activity="Sentada";wait=14;}
 if(personality==0){activity="Pescando";wait=19;}routineSpeed=new[]{.78f,.85f,.96f,.80f,1.10f,.92f}[personality]*Random.Range(.94f,1.06f);if(Physics.Raycast(origin+Vector3.up*2,Vector3.down,out RaycastHit hit,4f,~0,QueryTriggerInteraction.Ignore))groundOffset=Mathf.Clamp(origin.y-hit.point.y,0,.2f);}
 public bool AtSeat=>personality==5&&Vector3.Distance(transform.position,origin)<.18f;
 void SelectActivity(){
  activity=personality==0&&returning?"Pescando":personality==5&&!returning?"Sentada":!returning?"Descansando":new[]{"Observando o rio","Cuidando da varanda","Verificando o rádio","Observando a rua","Conferindo o caminho","Descansando"}[personality];activityClock=0;}
 void Update(){
  if(Time.timeScale<=0)return;
  var cam=InteractionFocus120.View();
  bool speaking=VillageDialogue10.Speaking==this;float distance=cam?Vector3.Distance(cam.transform.position,transform.position):float.PositiveInfinity;bool near=speaking||distance<1.5f;if(!attentive&&distance<3.2f&&cam){var direction=cam.transform.position-transform.position;direction.y=0;if(direction.sqrMagnitude>.01f&&Clear(direction.normalized,Mathf.Max(.1f,distance-.65f))){attentive=true;attentionUntil=Time.time+2.5f+personality*.25f;}}if(distance>4.2f)attentive=false;bool noticing=attentive&&Time.time<attentionUntil;
  bool signal=phenomena&&phenomena.SignalActive;
  bool night=weather&&weather.Daylight<.26f;
  bool rain=weather&&weather.intensity>.7f;
  socialCooldown=Mathf.Max(0,socialCooldown-Time.deltaTime);
  if(near||noticing||signal||rain||StoryEvents1211.Active){if(partner&&partner.partner==this){partner.partner=null;partner.socialTime=0;}partner=null;socialTime=0;}
  if(StoryEvents1211.Active&&!near&&!signal){RoutineState="Atento ao ambiente";Pose(0);return;}
  if(!near&&!noticing&&!signal&&!rain){if(partner&&socialTime>0&&Vector3.Distance(transform.position,partner.transform.position)<3){socialTime-=Time.deltaTime;RoutineState="Conversando com "+partner.residentName;var face=partner.transform.position-transform.position;face.y=0;if(face.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(face),Time.deltaTime*3);Pose(0);return;}partner=null;if(socialCooldown<=0){socialCooldown=Random.Range(25f,50f);foreach(var other in neighbors){if(!other||other==this||other.partner||VillageDialogue10.Speaking==other)continue;var d=other.transform.position-transform.position;d.y=0;if(d.magnitude<1.2f||d.magnitude>2.6f||!Clear(d.normalized,Mathf.Max(.1f,d.magnitude-.5f)))continue;partner=other;other.partner=this;socialTime=other.socialTime=Random.Range(4f,8f);other.socialCooldown=40;break;}}}
  if(signal&&!wasSignal){wait=Mathf.Max(wait,Random.Range(2f,5f));avoidanceTime=0;}wasSignal=signal;
  if(signal&&!near){RoutineState="Observando a luz";if(phenomena.apparition){var look=phenomena.apparition.position-transform.position;look.y=0;if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*2);}Pose(0);return;}
  if(near||noticing||wait>0||speed<=.05f){RoutineState=speaking?"Conversando":near||noticing?"Observando o visitante":rain?"Aguardando a chuva":activity;activityClock+=Time.deltaTime;if(!near&&!noticing&&wait>0&&(activity=="Pescando"||activity=="Sentada")){
   transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(personality==0?Vector3.forward:Vector3.back),Time.deltaTime*3);
  }else if(!near&&!noticing&&wait>0){idleLook+=Time.deltaTime;transform.Rotate(0,Mathf.Sin(idleLook*.7f)*Time.deltaTime*(activityClock<3?9:2),0);}if((near||noticing)&&cam){var facing=cam.transform.position-transform.position;facing.y=0;if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),Time.deltaTime*4);}wait=Mathf.Max(0,wait-Time.deltaTime);Pose(0);return;}
  RoutineState=rain?"Retornando ao ponto inicial":returning?"Voltando":"Caminhando";if(!returning&&!rain&&!night&&!hasRoutineTarget&&personality!=0)ChooseRoutine();Vector3 target=returning||rain||night?origin:hasRoutineTarget?routineTarget:destination;
  Vector3 delta=target-transform.position;delta.y=0;
  if(delta.magnitude<(personality==5?.055f:.15f)){if(rain||night){returning=false;hasRoutineTarget=false;}else{visits++;returning=!returning;hasRoutineTarget=false;}SelectActivity();wait=night?Random.Range(22f,46f):rain?Random.Range(8f,18f):visits%3==0?Random.Range(18f,35f):Random.Range(6f,14f)+personality*.6f;Pose(0);return;}
  float paceTarget=speed*routineSpeed*(rain?1.2f:night?.68f:1f);paceNow=Mathf.SmoothDamp(paceNow,paceTarget,ref paceVelocity,.35f);float pace=paceNow;
  Vector3 dir=delta.normalized;avoidanceTime=Mathf.Max(0,avoidanceTime-Time.deltaTime);
  if(avoidanceTime>0&&Clear(avoidance,.65f))dir=avoidance;
  else if(!Clear(dir,.65f)){bool found=false;foreach(float angle in DetourAngles){var alternative=Quaternion.Euler(0,angle,0)*dir;if(Clear(alternative,.8f)&&Grounded(transform.position+alternative*.5f,out _)){avoidance=dir=alternative;avoidanceTime=1.2f;found=true;break;}}if(!found){returning=!returning;wait=Random.Range(2f,5f);Pose(0);return;}}
  transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*5);
  Vector3 step=dir*Mathf.Min(delta.magnitude,pace*Time.deltaTime);
  Vector3 next=transform.position+step;
  if(Physics.Raycast(next+Vector3.up*.65f,Vector3.down,out RaycastHit ground,1.4f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f){next.y=ground.point.y+groundOffset;transform.position=next;}else{wait=2;returning=!returning;Pose(0);return;}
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
