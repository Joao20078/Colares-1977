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
 bool returning;
 float phase,wait,groundOffset;
 AtmosphericWeather26 weather;
 float routineSpeed=1;
 Phenomena12 phenomena; float avoidanceTime; Vector3 avoidance; bool wasSignal;
 bool Clear(Vector3 dir,float distance){foreach(var hit in Physics.SphereCastAll(transform.position+Vector3.up*.65f,.18f,dir,distance,~0,QueryTriggerInteraction.Ignore))if(hit.transform!=transform&&!hit.transform.IsChildOf(transform))return false;return true;}
 bool Grounded(Vector3 pos,out RaycastHit ground){return Physics.Raycast(pos+Vector3.up*.65f,Vector3.down,out ground,1.4f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f;}
 void ChooseRoutine(){hasRoutineTarget=false;var axis=destination-origin;axis.y=0;if(axis.sqrMagnitude<1)return;for(int i=0;i<6;i++){var candidate=origin+axis*Random.Range(.35f,1.05f)+Vector3.Cross(Vector3.up,axis.normalized)*Random.Range(-1.1f,1.1f);if(Grounded(candidate,out var hit)){routineTarget=hit.point+Vector3.up*groundOffset;hasRoutineTarget=true;return;}}}
 void Start(){origin=transform.position;phenomena=FindFirstObjectByType<Phenomena12>();weather=FindFirstObjectByType<AtmosphericWeather26>();wait=Random.Range(1f,8f);routineSpeed=Random.Range(.75f,1.15f);if(Physics.Raycast(origin+Vector3.up*2,Vector3.down,out RaycastHit hit,4f,~0,QueryTriggerInteraction.Ignore))groundOffset=Mathf.Clamp(origin.y-hit.point.y,0,.2f);}
 void Update(){
  if(Time.timeScale<=0)return;
  var cam=Camera.main;
  bool near=VillageDialogue10.Speaking==this||cam!=null&&Vector3.Distance(cam.transform.position,transform.position)<3;
  bool signal=phenomena&&phenomena.SignalActive;
  if(signal&&!wasSignal){wait=Mathf.Max(wait,Random.Range(2f,5f));avoidanceTime=0;}wasSignal=signal;
  if(signal&&!near){RoutineState="Observando a luz";if(phenomena.apparition){var look=phenomena.apparition.position-transform.position;look.y=0;if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*2);}Pose(0);return;}
  if(near||wait>0||speed<=.05f){RoutineState=near?"Conversando":"Descansando";if(!near&&wait>0){idleLook+=Time.deltaTime;transform.Rotate(0,Mathf.Sin(idleLook*.7f)*Time.deltaTime*5,0);}if(near&&cam){var facing=cam.transform.position-transform.position;facing.y=0;if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),Time.deltaTime*4);}wait=Mathf.Max(0,wait-Time.deltaTime);Pose(0);return;}
  bool rain=weather&&weather.intensity>.7f;
  RoutineState=rain?"Retornando ao ponto inicial":returning?"Voltando":"Caminhando";if(!returning&&!rain&&!hasRoutineTarget)ChooseRoutine();Vector3 target=returning||rain?origin:hasRoutineTarget?routineTarget:destination;
  Vector3 delta=target-transform.position;delta.y=0;
  if(delta.magnitude<.15f){if(rain){returning=false;hasRoutineTarget=false;}else{visits++;returning=!returning;hasRoutineTarget=false;}wait=rain?Random.Range(8f,18f):visits%3==0?Random.Range(12f,25f):Random.Range(3f,9f);Pose(0);return;}
  float pace=speed*routineSpeed*(rain?1.2f:1f);
  Vector3 dir=delta.normalized;avoidanceTime=Mathf.Max(0,avoidanceTime-Time.deltaTime);
  if(avoidanceTime>0&&Clear(avoidance,.65f))dir=avoidance;
  else if(!Clear(dir,.65f)){bool found=false;foreach(float angle in DetourAngles){var alternative=Quaternion.Euler(0,angle,0)*dir;if(Clear(alternative,.8f)&&Grounded(transform.position+alternative*.5f,out _)){avoidance=dir=alternative;avoidanceTime=1.2f;found=true;break;}}if(!found){returning=!returning;wait=Random.Range(2f,5f);Pose(0);return;}}
  transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*5);
  Vector3 step=dir*Mathf.Min(delta.magnitude,pace*Time.deltaTime);
  Vector3 next=transform.position+step;
  if(Physics.Raycast(next+Vector3.up*.65f,Vector3.down,out RaycastHit ground,1.4f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f){next.y=ground.point.y+groundOffset;transform.position=next;}else{wait=2;returning=!returning;Pose(0);return;}
  phase+=Time.deltaTime*6*pace;Pose(Mathf.Sin(phase)*22);
 }
 void Pose(float a){
  if(leftLeg)leftLeg.localRotation=Quaternion.Euler(a,0,0);
  if(rightLeg)rightLeg.localRotation=Quaternion.Euler(-a,0,0);
  if(leftArm)leftArm.localRotation=Quaternion.Euler(-a*.6f,0,0);
  if(rightArm)rightArm.localRotation=Quaternion.Euler(a*.6f,0,0);
 }
}

}
