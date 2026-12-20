using UnityEngine;
namespace Colares {
public sealed class ResidentAnimation14 : MonoBehaviour {
 public Transform head,torso,leftKnee,rightKnee,leftElbow,rightElbow;
 public VillageResident10 resident;
 Vector3 previous,torsoPosition;
 float stepDistance,castBlend,seatBlend,blinkTime;
 Transform skirt;
 Mesh cloth;
 Vector3[] hanging,seated,folds;
 float lastSeat;
 LineRenderer fishingLine;
 void OnDestroy(){if(cloth)Destroy(cloth);}
 void Drape(float sit){
  if(!skirt||Mathf.Abs(lastSeat-sit)<.001f)return;
  if(!cloth){
   cloth=skirt.GetComponent<MeshFilter>().mesh;
   cloth.MarkDynamic();
   hanging=cloth.vertices;
   folds=new Vector3[hanging.Length];
   seated=new Vector3[hanging.Length];
   // Lay the upper fabric across the thighs and let the lower hem fall past the knees.
   for(int i=0;i<hanging.Length;i++){
    var q=hanging[i];
    float a=Mathf.Atan2(q.x,q.z);
    float x=Mathf.Sin(a),z=Mathf.Cos(a);
    if(q.y>0)seated[i]=q;
    else if(q.y>-.2f)seated[i]=new Vector3(x*.238f,.036f+.014f*z,.205f+z*.348f);
    else{
     float drop=Mathf.InverseLerp(-.414f,-.47f,q.y);
     seated[i]=new Vector3(x*(.251f+drop*.022f),-.085f-drop*.19f,.218f+z*.365f);
    }
   }
  }
  lastSeat=sit;
  for(int i=0;i<folds.Length;i++)folds[i]=Vector3.Lerp(hanging[i],seated[i],sit);
  cloth.vertices=folds;cloth.RecalculateBounds();cloth.RecalculateNormals();
 }
 Transform pole;Vector3 hipsLeft,hipsRight;
 Transform[] lids;
 float phase,blend,filteredSpeed,poseClock,talkBlend;
 float startStopLean,previousFilteredSpeed,settle,attention;
 float gesturePhase,turnBlend,alertBlend,idlePhase,individual; Phenomena12 phenomena; Quaternion previousFacing;
 public float animationRate=15f;
 float stride=1, cadence=1, gestureGain=1, posture, dominant=1, turnSigned;
 Quaternion headRest,torsoRest;
 Quaternion ll,rl,la,ra,lk,rk,le,re;
 static Quaternion Rest(Transform t){return t?t.localRotation:Quaternion.identity;}
 void Start(){
 previous=transform.position;previousFacing=transform.rotation;if(!resident)resident=GetComponent<VillageResident10>();
 if(torso)skirt=torso.Find("Saia de algodão");
 if(head)lids=System.Array.FindAll(head.GetComponentsInChildren<Transform>(),t=>t.name=="Upper eyelid");
 if(resident&&resident.leftLeg&&resident.rightLeg){
  hipsLeft=resident.leftLeg.localPosition;hipsRight=resident.rightLeg.localPosition;
 }
 if(rightElbow)pole=rightElbow.Find("Vara de pesca");
 headRest=Rest(head);torsoRest=Rest(torso);if(torso)torsoPosition=torso.localPosition;
 if(resident){ll=Rest(resident.leftLeg);rl=Rest(resident.rightLeg);la=Rest(resident.leftArm);ra=Rest(resident.rightArm);}
 lk=Rest(leftKnee);rk=Rest(rightKnee);le=Rest(leftElbow);re=Rest(rightElbow);
 phase=Mathf.Repeat(transform.position.z*.37f,Mathf.PI*2);individual=Mathf.Repeat(transform.position.z*.137f+transform.position.x*.31f,1f);phenomena=FindFirstObjectByType<Phenomena12>();
 string key=resident?(resident.residentName??"").ToLowerInvariant():"";if(key.Contains("bento")){stride=.77f;cadence=.85f;posture=5;gestureGain=.7f;}else if(key.Contains("celina")){stride=.83f;cadence=.92f;posture=3;dominant=-1;}else if(key.Contains("raimundo")){stride=1.08f;gestureGain=1.2f;}else if(key.Contains("luzia")){cadence=1.12f;stride=.9f;dominant=-1;}else if(key.Contains("antonio")||key.Contains("antônio")){cadence=.93f;stride=1.12f;gestureGain=.82f;dominant=-1;}else if(key.Contains("francisca")){stride=.8f;posture=4;gestureGain=.8f;}
 }
 static void Pose(Transform t,Quaternion rest,float x,float y=0,float z=0){if(t)t.localRotation=rest*Quaternion.Euler(x,y,z);}
 void LateUpdate(){
 float dt=Time.deltaTime;if(dt<=0){previous=transform.position;previousFacing=transform.rotation;return;}
 Vector3 displacement=transform.position-previous;previous=transform.position;displacement.y=0;
 if(displacement.sqrMagnitude<1)stepDistance+=displacement.magnitude;
 if(stepDistance>.71f){
  stepDistance=0;
  var eye=InteractionFocus120.View();
  if(eye&&(eye.transform.position-transform.position).sqrMagnitude<196)
   AmbientSound130.Play(AmbientSound130.Cue.Step,AmbientSound130.Bus.Efeitos,transform.position,.32f,true);
 }
 float speed=displacement.magnitude/dt;if(speed>8)speed=0;
 float poseDt=dt;poseClock+=dt;
 float turn=Quaternion.Angle(previousFacing,transform.rotation)/dt;float signed=Vector3.SignedAngle(previousFacing*Vector3.forward,transform.forward,Vector3.up)/dt;turnSigned=Mathf.Lerp(turnSigned,Mathf.Clamp(signed/120,-1,1),1-Mathf.Exp(-dt*7));previousFacing=transform.rotation;turnBlend=Mathf.Lerp(turnBlend,Mathf.Clamp01(turn/120),1-Mathf.Exp(-dt*7));bool social=resident&&(resident.RoutineState??"").StartsWith("Conversando com ");bool talking=resident&&(VillageDialogue10.Speaking==resident||social);gesturePhase+=dt*(1.2f+talkBlend+individual*.35f);talkBlend=Mathf.MoveTowards(talkBlend,talking?1:0,poseDt*3);alertBlend=Mathf.MoveTowards(alertBlend,(phenomena&&phenomena.SignalActive)||CinematicAtmosphere133.Visible||AnomalyDirector.Witness&&Vector3.Distance(AnomalyDirector.Point,transform.position)<36||StoryEvents1211.Active?1:0,dt*2);idlePhase+=dt*(.65f+individual*.4f);
 filteredSpeed=Mathf.Lerp(filteredSpeed,speed,1-Mathf.Exp(-poseDt*9));
 blend=Mathf.MoveTowards(blend,Mathf.Clamp01(filteredSpeed/.75f),poseDt*(filteredSpeed>.12f?3.2f:4.5f));
 float accel=Mathf.Clamp((filteredSpeed-previousFilteredSpeed)/Mathf.Max(.001f,dt),-4,4);previousFilteredSpeed=filteredSpeed;startStopLean=Mathf.Lerp(startStopLean,accel*.8f,1-Mathf.Exp(-dt*5));settle=Mathf.Lerp(settle,(1-blend)*(1-talkBlend),1-Mathf.Exp(-dt*2));attention=Mathf.MoveTowards(attention,talking?1:0,dt*2.5f);
 phase=Mathf.Repeat(phase+poseDt*filteredSpeed*8*cadence,Mathf.PI*2);
 float tick=Mathf.Max(1,animationRate);float sample=Mathf.Floor(poseClock*tick)/tick;float wave=Mathf.Sin(phase-(poseClock-sample)*filteredSpeed*8*cadence),opposite=-wave;
 string activity=resident?resident.RoutineState:"";float work=(1-blend)*(1-talkBlend)*(activity=="Verificando o rádio"||activity=="Cuidando da varanda"?1:0);float idle=(1-blend)*(1-talkBlend);float weight=Mathf.Sin(idlePhase*.65f)*settle;float gesture=Mathf.Sin(gesturePhase)*Mathf.Sin(gesturePhase*.41f)*gestureGain;float lift=alertBlend*(1-blend)*(1-talkBlend);
 if(resident){
 Pose(resident.leftLeg,ll,wave*30*stride*blend+weight*2);Pose(resident.rightLeg,rl,opposite*30*stride*blend-weight*2);
 Pose(resident.leftArm,la,opposite*19*blend-work*18-(12+12*gesture)*talkBlend*(dominant>0?1:.55f)-8*lift,0,2+5*talkBlend+3*weight);Pose(resident.rightArm,ra,wave*19*blend-work*23-(7+9*Mathf.Sin(gesturePhase*.73f)*gestureGain)*talkBlend*(dominant<0?1.5f:1)-5*lift,0,-2-3*weight);
 }
 Pose(leftKnee,lk,Mathf.Pow(Mathf.Max(0,-wave),1.4f)*44*stride*blend);Pose(rightKnee,rk,Mathf.Pow(Mathf.Max(0,wave),1.4f)*44*stride*blend);
 Pose(leftElbow,le,-8-work*(18+8*Mathf.Sin(idlePhase*3))-wave*11*blend-20*talkBlend*(.5f+.5f*Mathf.Sin(Time.time*3)));Pose(rightElbow,re,-8-work*(25+10*Mathf.Sin(idlePhase*2.3f))+wave*11*blend-15*talkBlend*(.5f+.5f*Mathf.Sin(gesturePhase*.8f))-12*lift);
 if(resident&&!talking){
  float workCycle=Mathf.SmoothStep(0,1,.5f+.5f*Mathf.Sin(idlePhase*2.3f));
  if(activity=="Observando o rio"||activity=="Conferindo o caminho"){
   Pose(resident.rightArm,ra,-64f-22f*workCycle,12,-8);
   Pose(rightElbow,re,-55f-8f*workCycle);
  }
  if(activity=="Cuidando da varanda"){
   Pose(resident.leftArm,la,-38,14,11);
   Pose(leftElbow,le,-62);
   Pose(resident.rightArm,ra,-46+workCycle*24,-23+51*workCycle,-7);
   Pose(rightElbow,re,-51+workCycle*17);
  }
  if(activity=="Verificando o rádio"){
   Pose(resident.rightArm,ra,-28,12,-12);
   Pose(rightElbow,re,-89+workCycle*15);
   Pose(resident.leftArm,la,-33,17,7);
   Pose(leftElbow,le,-75);
  }
  if(activity=="Separando encomendas"||activity=="Protegendo a mercadoria"){
   Pose(resident.leftArm,la,-28-workCycle*24,22,5);
   Pose(leftElbow,le,-36-workCycle*30);
   Pose(resident.rightArm,ra,-57+workCycle*26,-22,-9);
   Pose(rightElbow,re,-51+workCycle*24);
  }
  if(activity=="Conferindo a bússola"||activity=="Marcando a direção"){
   Pose(resident.leftArm,la,-48,19,8);
   Pose(leftElbow,le,-64);
   Pose(resident.rightArm,ra,-55+workCycle*19,-17,-6);
   Pose(rightElbow,re,-44);
  }
  if(activity=="Buscando mantimentos"){
   Pose(resident.rightArm,ra,-42-23*workCycle,8,-11);
   Pose(rightElbow,re,-52+24*workCycle);
   Pose(resident.leftArm,la,-23,24,10);
   Pose(leftElbow,le,-72);
  }
  if(activity=="Escutando o sinal"){
   Pose(resident.leftArm,la,-57,8,18);
   Pose(leftElbow,le,-104);
  }
  if(activity=="Aguardando a chuva"){
   Pose(resident.leftArm,la,-28,15,-8);
   Pose(leftElbow,le,-58);
  }
 }
 if(resident&&resident.rightArm&&rightElbow&&lift>.01f){
  // Some shield their eyes while others point beyond the trees.
  float reach=activity=="Apontando para a mata"?95:activity=="Recolhendo a linha"?24:individual>.46f?82:46;
  float angle=activity=="Apontando para a mata"?9:activity=="Protegendo os olhos"?94:individual>.46f?17:83;
  float ease=lift*(.93f+.07f*Mathf.Sin(idlePhase*2));
  resident.rightArm.localRotation=Quaternion.Slerp(resident.rightArm.localRotation,ra*Quaternion.Euler(-reach,-9,-14),ease);
  rightElbow.localRotation=Quaternion.Slerp(rightElbow.localRotation,re*Quaternion.Euler(-angle,0,0),ease);
 }
 if(resident&&talkBlend>.01f&&lift<.1f){
  float emphasis=Mathf.Pow(Mathf.Max(0,Mathf.Sin(gesturePhase*.73f+individual*4-.35f)),3)*talkBlend;
  var elbow=dominant>0?rightElbow:leftElbow;
  if(elbow)elbow.localRotation*=Quaternion.Euler(-23*emphasis,dominant*11*emphasis,0);
 }
 if(lids!=null){
  blinkTime+=dt;
  float blink=Mathf.Clamp01(1-Mathf.Abs(Mathf.Repeat(blinkTime,3.4f+individual*2)-.11f)/.09f);
  foreach(var lid in lids){
   var p=lid.localPosition;p.y=.031f-.008f*blink;lid.localPosition=p;
   lid.localScale=new Vector3(.042f,.008f+.014f*blink,.014f);
  }
 }
 if(pole){
  if(!fishingLine){
   fishingLine=pole.gameObject.AddComponent<LineRenderer>();
   fishingLine.sharedMaterial=pole.GetComponent<MeshRenderer>().sharedMaterial;
   fishingLine.widthMultiplier=.006f;fishingLine.positionCount=3;
   fishingLine.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  }
  castBlend=Mathf.MoveTowards(castBlend,activity=="Pescando"&&!talking&&alertBlend<.05f?1:0,dt*2);
  float pull=Mathf.Pow(Mathf.Max(0,Mathf.Sin(idlePhase*1.28f)),5);
  pole.gameObject.SetActive(castBlend>.04f);
  pole.localScale=new Vector3(1,Mathf.SmoothStep(0,1,castBlend),1);
  resident.rightArm.localRotation=Quaternion.Slerp(resident.rightArm.localRotation,ra*Quaternion.Euler(-41-8*pull,-12,-4),castBlend);
  rightElbow.localRotation=Quaternion.Slerp(rightElbow.localRotation,re*Quaternion.Euler(-46-14*pull,0,0),castBlend);
  resident.leftArm.localRotation=Quaternion.Slerp(resident.leftArm.localRotation,la*Quaternion.Euler(-46,32,10),castBlend);
  leftElbow.localRotation=Quaternion.Slerp(leftElbow.localRotation,le*Quaternion.Euler(-38,0,0),castBlend);
  fishingLine.enabled=castBlend>.97f;
  if(fishingLine.enabled){
   var tip=pole.TransformPoint(new Vector3(0,-2.5f,.13f));
   var surface=tip+transform.forward*.75f;
   surface.y=-.23f;
   fishingLine.SetPosition(0,tip);fishingLine.SetPosition(1,(tip+surface)*.5f-Vector3.up*.12f);
   fishingLine.SetPosition(2,surface);
  }
 }
 if(resident&&resident.leftLeg&&resident.rightLeg&&leftKnee&&rightKnee){
  seatBlend=Mathf.MoveTowards(seatBlend,resident.AtSeat&&activity=="Sentada"&&!talking&&alertBlend<.1f?1:0,dt*1.55f);
  float seat=Mathf.SmoothStep(0,1,seatBlend);
  Drape(seat);
  Vector3 sit=Vector3.down*.412f*seat;
  resident.leftLeg.localPosition=hipsLeft+sit;resident.rightLeg.localPosition=hipsRight+sit;
  if(seat>0){
   Pose(resident.leftLeg,ll,-88*seat);Pose(resident.rightLeg,rl,-86*seat);
   Pose(leftKnee,lk,92*seat);Pose(rightKnee,rk,96*seat);
   Pose(leftElbow,le,-65*seat);Pose(rightElbow,re,-64*seat);
  }
 }
 float breath=Mathf.Sin(Time.time*(1.5f+individual*.4f)+individual*6);
 if(torso){Pose(torso,torsoRest,posture+breath*1.1f+blend*2+startStopLean+talkBlend*Mathf.Sin(gesturePhase)*1.8f-2*lift,wave*4.6f*stride*blend,wave*2.1f*blend+turnSigned*3+weight*1.8f);torso.localPosition=torsoPosition+Vector3.down*.412f*Mathf.SmoothStep(0,1,seatBlend)+Vector3.up*(breath*.003f+Mathf.Abs(wave)*.012f*stride*blend);}
 if(head){var cam=InteractionFocus120.View();Quaternion target=headRest*Quaternion.Euler(-5*lift+Mathf.Sin(idlePhase*.7f)*2*idle+Mathf.Sin(gesturePhase*.65f)*2.5f*talkBlend,Mathf.Sin(idlePhase*.5f)*9*idle,weight*2);
 if(cam){Vector3 delta=cam.transform.position-head.position;if(delta.sqrMagnitude<(talkBlend>.1f?25:16)){Vector3 d=transform.InverseTransformDirection(delta);float yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;if(Mathf.Abs(yaw)<100){float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;target=headRest*Quaternion.Euler(Mathf.Clamp(pitch,-18,18),Mathf.Clamp(yaw,-55,55),0);target=Quaternion.Slerp(headRest,target,Mathf.Lerp(.65f,1f,attention));}}}
 if((AnomalyDirector.Witness&&Vector3.Distance(AnomalyDirector.Point,transform.position)<36||CinematicAtmosphere133.Visible||phenomena&&phenomena.SignalActive&&phenomena.apparition)&&!talking){var d=transform.InverseTransformDirection((AnomalyDirector.Witness?AnomalyDirector.Point:CinematicAtmosphere133.Visible?CinematicAtmosphere133.Position:phenomena.apparition.position)-head.position);float yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;target=headRest*Quaternion.Euler(Mathf.Clamp(pitch,-25,20),Mathf.Clamp(yaw,-55,55),0);}
 if(talking){float nod=Mathf.Max(0,Mathf.Sin(gesturePhase*.73f+individual*4));target*=Quaternion.Euler(5f*nod*nod*nod*talkBlend,0,dominant*1.8f*talkBlend);}
 head.localRotation=Quaternion.Slerp(head.localRotation,target,1-Mathf.Exp(-poseDt*5));}
 }
}
}
