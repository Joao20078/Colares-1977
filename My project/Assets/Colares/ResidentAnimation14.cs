using UnityEngine;
namespace Colares {
public sealed class ResidentAnimation14 : MonoBehaviour {
 public Transform head,torso,leftKnee,rightKnee,leftElbow,rightElbow;
 public VillageResident10 resident;
 Vector3 previous,torsoPosition;
 float tideBlend;
 float stepDistance,castBlend,seatBlend,blinkTime;
 Transform skirt;
 Mesh cloth;
 Vector3[] hanging,seated,folds;
 float lastSeat;
 LineRenderer fishingLine;
 void OnDestroy(){if(cloth)Destroy(cloth);}
 // The fitted bodies have an ankle axis and skin weights across each elbow and knee.
 // Historical meshes in previous scenes continue to use the original rig.
 Transform eyelight,brows,lowerLip,ankleL,ankleR,tool;
 float toolBlend;
 Quaternion savedL,savedR,savedElbowL,savedElbowR;
 float gait,stepLength,voice,focusShift,walkingHem,previousHem;
 int localId;
 bool fitted;
 void Fit(){
  if(!head||!resident||!leftKnee||!rightKnee)return;
  localId=Objectives1201.ResidentIndex(resident.residentName);
  if((localId==4||localId==6||localId==7)&&torso&&leftElbow&&rightElbow){
   var kit=Resources.Load<VillageSet159>("Colares/Quintais159");
   if(kit){
    var shape=localId==4?kit.sprig:localId==6?kit.package:kit.compass;
    if(shape){
     tool=new GameObject(shape.name).transform;
     tool.SetParent(torso,false);
     tool.gameObject.AddComponent<MeshFilter>().sharedMesh=shape;
     tool.gameObject.AddComponent<MeshRenderer>().sharedMaterial=kit.paint;
     tool.gameObject.SetActive(false);
    }
   }
  }
  if(localId<0||localId>=8)return;
  eyelight=head.Find("Olhar158-"+localId);
  brows=head.Find("Expressao158-"+localId);
  lowerLip=head.Find("Labio158-"+localId);
  ankleL=leftKnee.Find("Tornozelo");ankleR=rightKnee.Find("Tornozelo");
  fitted=eyelight&&brows&&lowerLip&&ankleL&&ankleR&&leftElbow&&rightElbow&&resident.leftArm&&resident.rightArm;
  if(!fitted)return;
  if(!tool)tool=torso.Find("Oficio158-"+localId);
  stepLength=localId switch{0=>.396f,1=>.367f,2=>.471f,3=>.427f,4=>.511f,6=>.406f,7=>.465f,_=>.395f};
  savedL=la;savedR=ra;savedElbowL=le;savedElbowR=re;
  blinkTime=.7f+localId*.37f;
 }
 Vector2 eyeOffset;
 float glanceAt,breathPose,readingNotes;
 void Speak(float dt){
  float beat=gesturePhase*(localId==1?5.4f:localId==4?7.5f:6.4f);
  float sentence=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.67f,.2f,Mathf.Sin(beat*.23f+individual)));
  float syllable=.5f+.33f*Mathf.Sin(beat)+.17f*Mathf.Sin(beat*1.83f+.12f);
  voice=Mathf.Lerp(voice,talkBlend*syllable*sentence*(resident&&resident.Recounting?1-resident.Glance:1),1-Mathf.Exp(-dt*17));
  float murmur=VillageDialogue10.Utterance(resident);
  breathPose=Mathf.MoveTowards(breathPose,murmur,dt*7);
  if(VillageDialogue10.Speaking==resident)
   voice=Mathf.Lerp(voice,.53f+.21f*Mathf.Sin(beat*1.9f),breathPose);
  lowerLip.localPosition=new(.001f*voice,-.0062f*voice,.0006f*voice);
  float emphasis=.58f*breathPose+gestureGain*voice+.3f*alertBlend;
  brows.localPosition=new Vector3(0,.00265f*emphasis,.00023f*emphasis);
  brows.localRotation=Quaternion.Euler(0,0,dominant*.82f*emphasis);
  float cycle=Mathf.Repeat(blinkTime+individual,3.07f+individual*1.94f);
  float blink=Mathf.SmoothStep(1,.045f,Mathf.Clamp01(1-Mathf.Abs(cycle-.13f)/.102f));
  eyelight.localScale=new Vector3(1,blink*(1+.17f*alertBlend-.09f*voice),1);
  focusShift=Mathf.Lerp(focusShift,Mathf.Sin(idlePhase*1.39f)*.0012f*(1-talkBlend),1-Mathf.Exp(-dt*7));
  Vector2 look=default;
  float notes=0;
  if(VillageDialogue10.Speaking==resident&&InteractionFocus120.View() is Camera lens&&lens){
   // The gaze settles before the head, briefly dropping towards the notes.
   var gaze=head.InverseTransformDirection((lens.transform.position-head.position).normalized);
   if(Time.time>=glanceAt)glanceAt=Time.time+3.2f+.31f*localId+.6f*Mathf.Sin(gesturePhase);
   float read=Mathf.SmoothStep(0,1,1-Mathf.Abs(glanceAt-Time.time-.32f)/.25f);
   notes=read;
   look=new Vector2(Mathf.Clamp(gaze.x*3,-1,1)*.0023f,
    Mathf.Clamp(gaze.y*2-read,-1,1)*.0018f);
  }
  if(resident&&resident.OnAlert&&VillageDialogue10.Speaking!=resident){
   var search=head.InverseTransformDirection((resident.AlertPoint-head.position).normalized);
   look=new Vector2(Mathf.Clamp(search.x*3,-1,1)*.0027f,Mathf.Clamp(search.y*2,-1,1)*.0019f);
  }
  if(resident&&resident.Unease>.17f&&!resident.OnAlert){
   float worry=resident.Unease*(.65f+.35f*Mathf.Sin(idlePhase*2.6f+localId));
   brows.localRotation*=Quaternion.Euler(0,0,worry*dominant*3.4f);
   lowerLip.localPosition+=new Vector3(0,.0017f*worry,.001f*worry);
  }
  // Eyes lead the inclined head, then release before the next sentence.
  readingNotes=Mathf.Lerp(readingNotes,notes,1-Mathf.Exp(-dt*(notes>readingNotes?8:5)));
  eyeOffset=Vector2.Lerp(eyeOffset,look,1-Mathf.Exp(-dt*16));
  eyelight.localPosition=new(focusShift+eyeOffset.x,.016f+eyeOffset.y,0);
 }
 // A foot travels backwards at the speed of the body during contact and swings forward
 // during recovery. Solve the two-link chain rather than rotating thigh and shin separately.
 void Step158(Transform hip,Transform knee,Transform ankle,Quaternion hipRest,Quaternion kneeRest,
              Vector3 socket,float t,float side,float drop,float seat){
  const float upper=.43f,lower=.352f;
  float swing=Mathf.Clamp01((t-.58f)/.42f);
  float lift=Mathf.Sin(Mathf.PI*swing);
  float reach=.58f*stepLength;
  float z=reach*(t<.58f?1-2*t/.58f:Mathf.SmoothStep(-1,1,swing));
  float h=upper+lower-drop-(stepLength*.228f)*lift;
  float distance=Mathf.Clamp(Mathf.Sqrt(z*z+h*h),.39f,upper+lower-.0001f);
  float bend=180-Mathf.Acos(Mathf.Clamp((upper*upper+lower*lower-distance*distance)/(2*upper*lower),-1,1))*Mathf.Rad2Deg;
  float ahead=Mathf.Atan2(z,h)*Mathf.Rad2Deg+
     Mathf.Acos(Mathf.Clamp((upper*upper+distance*distance-lower*lower)/(2*upper*distance),-1,1))*Mathf.Rad2Deg;
  float rock=lift*(27-34*swing);
  float f=blend*(1-seat);
  hip.localPosition=socket+Vector3.down*(drop*f+.412f*seat)+Vector3.right*.016f*f*Mathf.Sin(gait*2*Mathf.PI);
  hip.localRotation=Quaternion.Slerp(hipRest,hipRest*Quaternion.Euler(-ahead,side*3,0),f);
  knee.localRotation=Quaternion.Slerp(kneeRest,kneeRest*Quaternion.Euler(bend,0,0),f);
  ankle.localRotation=Quaternion.Euler((ahead-bend+rock)*f,0,0);
 }
 void Hands(float dt,string job,float idle){
  if(!tool)return;
  bool held=localId switch{
   1=>job=="Cuidando da varanda",2=>job=="Verificando o rádio",
   3=>job=="Observando a rua",4=>job=="Conferindo o caminho",
   5=>job=="Sentada"&&seatBlend>.65f||job=="Buscando mantimentos",
   6=>job=="Separando encomendas",7=>job=="Conferindo a bússola",_=>false
  };
  toolBlend=Mathf.MoveTowards(toolBlend,held&&alertBlend<.1f&&idle>.78f?1:0,dt*5f);
  if(tool.gameObject.activeSelf!=(toolBlend>0))tool.gameObject.SetActive(toolBlend>0);
  if(toolBlend<=0)return;
  var grasp=Vector3.down*.29f;
  var left=torso.InverseTransformPoint(leftElbow.TransformPoint(grasp));
  var right=torso.InverseTransformPoint(rightElbow.TransformPoint(grasp));
  var center=(left+right)*.5f;
  if(localId==4)center=left;
  if(localId==6)center+=new Vector3(0,.035f,.015f);
  if(localId==7)center=left+new Vector3(.036f,.028f,.021f);
  float sway=Mathf.Sin(idlePhase*1.58f);
  if(localId==2)center=left+new Vector3(.103f,.041f,.013f);
  if(localId==3)center.z+=.018f;
  tool.localPosition=center;
  tool.localRotation=Quaternion.Euler(localId==5?20:localId==2?-5:4*sway,localId==1?12*sway:0,localId==1?9*sway:3*sway);
  // Follow the line between the wrists when stretching cloth or wrapping a parcel.
  if(localId==1||localId==6){
   var span=right-left;
   if(span.x<0)span=-span;
   var grip=Quaternion.FromToRotation(Vector3.right,span);
   tool.localRotation=Quaternion.RotateTowards(Quaternion.identity,grip,28)*Quaternion.Euler(localId==6?5:7*sway,0,0);
  }
  if(localId==7)tool.localRotation=Quaternion.Euler(23+4*sway,18*sway,-4);
  if(localId==4)tool.localRotation=Quaternion.Euler(-8,18*sway,-6);
  tool.localScale=Vector3.one*Mathf.SmoothStep(0,1,toolBlend);
 }
 void Converse(){
  if(talkBlend<.001f)return;
  float stress=Mathf.Pow(Mathf.Max(0,Mathf.Cos(gesturePhase*1.71f+individual)),2);
  float beat=Mathf.Sin(gesturePhase*1.47f);
  void Accent(Transform elbow,float fold,float sweep,float roll){
   elbow.localRotation*=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(-fold,sweep,roll),talkBlend);
  }
  switch(localId){
   case 0:Accent(leftElbow,18+41*stress,21,6);break;
   case 1:Accent(rightElbow,36+7*beat,-28,17);Accent(leftElbow,27+18*stress,32,-5);break;
   case 2:Accent(rightElbow,40+21*beat,-19+10*beat,7*beat);break;
   case 3:Accent(leftElbow,43+8*beat,35,-5);Accent(rightElbow,27+14*stress,-33,0);break;
   case 4:Accent(leftElbow,18+35*stress,6+18*beat,-8);break;
   case 5:Accent(rightElbow,41+29*stress,-21,18);break;
  }
 }
 void SettleArms(float dt,string job,float idle){
  if(idle>.04f&&!resident.OnAlert){
   float u=Mathf.Sin(idlePhase*(localId==1?1.57f:1.23f));
   float v=Mathf.Cos(idlePhase*1.71f);
   void Blend(Transform bone,Quaternion basis,float x,float y,float z,float amount){
    bone.localRotation=Quaternion.Slerp(bone.localRotation,basis*Quaternion.Euler(x,y,z),amount);
   }
   // Small, asymmetrical work cycles. The far hand steadies the radio, cloth or parcel.
   switch(localId){
    case 1 when job=="Cuidando da varanda":
     Blend(resident.leftArm,la,-23,21,-4,idle);
     Blend(leftElbow,le,-69-6*v,15,0,idle);
     Blend(resident.rightArm,ra,-32-6*u,-21+5*v,3,idle);
     Blend(rightElbow,re,-51-9*v,-9,0,idle);break;
    case 2 when job=="Verificando o rádio":
     Blend(resident.leftArm,la,-34,9,-4,idle);
     Blend(leftElbow,le,-59,10+u,0,idle);
     Blend(resident.rightArm,ra,-37-2*v,-16,5,idle);
     Blend(rightElbow,re,-65+4*u,-8,11*Mathf.Sin(idlePhase*6),idle);break;
    case 3 when job=="Observando a rua":
     Blend(resident.leftArm,la,-12,14,-2,idle);
     Blend(leftElbow,le,-62,28,0,idle);
     Blend(resident.rightArm,ra,-16,-18,3,idle);
     Blend(rightElbow,re,-53+5*u,-27,0,idle);break;
    case 4 when job=="Conferindo o caminho":
     Blend(resident.leftArm,la,-29,9,-4,idle);
     Blend(leftElbow,le,-68-5*u,4,0,idle);
     Blend(resident.rightArm,ra,-44-5*v,-21,6,idle);
     Blend(rightElbow,re,-72+14*u,-20,7,idle);break;
    case 5 when job=="Buscando mantimentos":
     Blend(resident.leftArm,la,-26,12,-3,idle);
     Blend(resident.rightArm,ra,-31-4*v,-13,4,idle);
     Blend(leftElbow,le,-58,8,0,idle);
     Blend(rightElbow,re,-58+6*u,-9,0,idle);break;
    case 5 when job=="Sentada":
     Blend(resident.leftArm,la,-22,19,-3,idle);
     Blend(resident.rightArm,ra,-22,-18,3,idle);
     Blend(rightElbow,re,-64-5*u,0,0,idle);break;
   }
  }
  Converse();
  float k=1-Mathf.Exp(-dt*(9+3*blend));
  void Follow(Transform t,ref Quaternion last){
   last=Quaternion.Slerp(last,t.localRotation,k);t.localRotation=last;
  }
  Follow(resident.leftArm,ref savedL);Follow(resident.rightArm,ref savedR);
  Follow(leftElbow,ref savedElbowL);Follow(rightElbow,ref savedElbowR);
  Hands(dt,job,idle);
 }

 void Drape(float sit){
  if(!skirt||Mathf.Abs(lastSeat-sit)<.001f&&Mathf.Abs(walkingHem-previousHem)<.003f)return;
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
     float hem=fitted?cloth.bounds.min.y:-.47f;
     float drop=Mathf.InverseLerp(fitted?hem+.1f:-.414f,hem,q.y);
     seated[i]=new Vector3(x*(.251f+drop*.022f),-.085f-drop*.19f,.218f+z*.365f);
    }
   }
  }
  lastSeat=sit;previousHem=walkingHem;
  Vector3 kneeA=skirt.InverseTransformPoint(leftKnee.position);
  Vector3 kneeB=skirt.InverseTransformPoint(rightKnee.position);
  for(int i=0;i<folds.Length;i++){
   var p=hanging[i];
   if(fitted){
    float bend=Mathf.InverseLerp(-.12f,-.47f,p.y);
    // The pleats follow the real knee positions even on a short, bent stride.
    float support=Mathf.Lerp(kneeA.z,kneeB.z,Mathf.InverseLerp(-.083f,.083f,p.x));
    float side=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.23f,Mathf.Abs(p.x)));
    float lift=Mathf.Clamp01(Mathf.Abs(support)*6);
    p.z+=support*bend*side*.84f;
    p.z*=1+lift*bend*.23f;
   }
   folds[i]=Vector3.Lerp(p,seated[i],sit);
  }
  cloth.vertices=folds;cloth.RecalculateBounds();cloth.RecalculateNormals();
 }
 Transform pole;Vector3 hipsLeft,hipsRight;
 Transform[] lids;
 float phase,blend,filteredSpeed,poseClock,talkBlend;
 float startStopLean,previousFilteredSpeed,settle,attention;
 float gesturePhase,turnBlend,alertBlend,idlePhase,individual; Quaternion previousFacing;
 public float animationRate=15f;
 float stride=1, cadence=1, gestureGain=1, posture, dominant=1, turnSigned;
 Quaternion headRest,torsoRest;
 Quaternion ll,rl,la,ra,lk,rk,le,re;
 static Quaternion Rest(Transform t){return t?t.localRotation:Quaternion.identity;}
 void Start(){
 previous=transform.position;previousFacing=transform.rotation;if(!resident)resident=GetComponent<VillageResident10>();
 if(resident)Tailor169.Fit(this,Objectives1201.ResidentIndex(resident.residentName));
 if(torso)skirt=torso.Find("Saia de algodão");
 if(head)lids=System.Array.FindAll(head.GetComponentsInChildren<Transform>(),t=>t.name=="Upper eyelid");
 if(resident&&resident.leftLeg&&resident.rightLeg){
  hipsLeft=resident.leftLeg.localPosition;hipsRight=resident.rightLeg.localPosition;
 }
 if(rightElbow)pole=rightElbow.Find("Vara de pesca");
 headRest=Rest(head);torsoRest=Rest(torso);if(torso)torsoPosition=torso.localPosition;
 if(resident){ll=Rest(resident.leftLeg);rl=Rest(resident.rightLeg);la=Rest(resident.leftArm);ra=Rest(resident.rightArm);}
 lk=Rest(leftKnee);rk=Rest(rightKnee);le=Rest(leftElbow);re=Rest(rightElbow);
 phase=Mathf.Repeat(transform.position.z*.37f,Mathf.PI*2);individual=Mathf.Repeat(transform.position.z*.137f+transform.position.x*.31f,1f);
 string key=resident?(resident.residentName??"").ToLowerInvariant():"";if(key.Contains("bento")){stride=.77f;cadence=.85f;posture=5;gestureGain=.7f;}else if(key.Contains("celina")){stride=.83f;cadence=.92f;posture=3;dominant=-1;}else if(key.Contains("raimundo")){stride=1.08f;gestureGain=1.2f;}else if(key.Contains("luzia")){cadence=1.12f;stride=.9f;dominant=-1;}else if(key.Contains("antonio")||key.Contains("antônio")){cadence=.93f;stride=1.12f;gestureGain=.82f;dominant=-1;}else if(key.Contains("francisca")){stride=.8f;posture=4;gestureGain=.8f;}
 Fit();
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
 if(fitted)gait=Mathf.Repeat(gait+speed*dt/(2*stepLength*transform.localScale.z),1);
 float poseDt=dt;poseClock+=dt;
 float turn=Quaternion.Angle(previousFacing,transform.rotation)/dt;float signed=Vector3.SignedAngle(previousFacing*Vector3.forward,transform.forward,Vector3.up)/dt;turnSigned=Mathf.Lerp(turnSigned,Mathf.Clamp(signed/120,-1,1),1-Mathf.Exp(-dt*7));previousFacing=transform.rotation;turnBlend=Mathf.Lerp(turnBlend,Mathf.Clamp01(turn/120),1-Mathf.Exp(-dt*7));bool social=resident&&resident.InCompany;
 bool showing=resident&&resident.Demonstrating;
 bool talking=resident&&(VillageDialogue10.Speaking==resident&&!showing||social&&resident.SocialTurn||resident.Recounting);gesturePhase+=dt*(1.2f+talkBlend+individual*.35f);talkBlend=Mathf.MoveTowards(talkBlend,talking?1:0,poseDt*3);alertBlend=Mathf.MoveTowards(alertBlend,resident&&resident.OnAlert||StoryEvents1211.Active?1:0,dt*2);idlePhase+=dt*(.65f+individual*.4f);
 filteredSpeed=Mathf.Lerp(filteredSpeed,speed,1-Mathf.Exp(-poseDt*9));
 blend=Mathf.MoveTowards(blend,Mathf.Clamp01(filteredSpeed/.75f),poseDt*(filteredSpeed>.12f?3.2f:4.5f));
 float accel=Mathf.Clamp((filteredSpeed-previousFilteredSpeed)/Mathf.Max(.001f,dt),-4,4);previousFilteredSpeed=filteredSpeed;startStopLean=Mathf.Lerp(startStopLean,accel*.8f,1-Mathf.Exp(-dt*5));settle=Mathf.Lerp(settle,(1-blend)*(1-talkBlend),1-Mathf.Exp(-dt*2));attention=Mathf.MoveTowards(attention,talking?1:0,dt*2.5f);
 phase=Mathf.Repeat(phase+poseDt*filteredSpeed*8*cadence,Mathf.PI*2);
 float tick=Mathf.Max(1,animationRate);float sample=Mathf.Floor(poseClock*tick)/tick;float wave=Mathf.Sin(phase-(poseClock-sample)*filteredSpeed*8*cadence),opposite=-wave;
 if(fitted){wave=-Mathf.Cos((gait-.036f)*Mathf.PI*2);opposite=-wave;}
 string activity=resident?resident.RoutineState:"";float work=(1-blend)*(1-talkBlend)*(activity=="Verificando o rádio"||activity=="Cuidando da varanda"?1:0);float idle=(1-blend)*(1-talkBlend);float weight=Mathf.Sin(idlePhase*.65f)*settle;float gesture=Mathf.Sin(gesturePhase)*Mathf.Sin(gesturePhase*.41f)*gestureGain;float lift=alertBlend*(1-blend)*(1-talkBlend);
 if(resident){
 Pose(resident.leftLeg,ll,wave*30*stride*blend+weight*2);Pose(resident.rightLeg,rl,opposite*30*stride*blend-weight*2);
 Pose(resident.leftArm,la,opposite*19*blend-work*18-(12+12*gesture)*talkBlend*(dominant>0?1:.55f)-8*lift,0,fitted?-4-5*talkBlend+1.3f*weight:2+5*talkBlend+3*weight);Pose(resident.rightArm,ra,wave*19*blend-work*23-(7+9*Mathf.Sin(gesturePhase*.73f)*gestureGain)*talkBlend*(dominant<0?1.5f:1)-5*lift,0,fitted?4+3*talkBlend-1.3f*weight:-2-3*weight);
 }
 Pose(leftKnee,lk,Mathf.Pow(Mathf.Max(0,-wave),1.4f)*44*stride*blend);Pose(rightKnee,rk,Mathf.Pow(Mathf.Max(0,wave),1.4f)*44*stride*blend);
 Pose(leftElbow,le,-8-work*(18+8*Mathf.Sin(idlePhase*3))-wave*11*blend-20*talkBlend*(.5f+.5f*Mathf.Sin(Time.time*3)));Pose(rightElbow,re,-8-work*(25+10*Mathf.Sin(idlePhase*2.3f))+wave*11*blend-15*talkBlend*(.5f+.5f*Mathf.Sin(gesturePhase*.8f))-12*lift);
 if(resident&&!talking){
  float workCycle=Mathf.SmoothStep(0,1,.5f+.5f*Mathf.Sin(idlePhase*2.3f));
  if(activity=="Observando o rio"||activity=="Conferindo o caminho"){
   Pose(resident.rightArm,ra,-64f-22f*workCycle,12,-8);
   Pose(rightElbow,re,-55f-8f*workCycle);
  }
  if(activity=="Arrumando as fitas"){
   float ribbonReach=Mathf.SmoothStep(0,1,workCycle);
   Pose(resident.leftArm,la,-56f+ribbonReach*14,17,8);
   Pose(leftElbow,le,-44f-ribbonReach*17);
   Pose(resident.rightArm,ra,-39f-ribbonReach*36,-16+ribbonReach*11,-8);
   Pose(rightElbow,re,-31f-ribbonReach*21);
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
   Pose(resident.leftArm,la,-24-workCycle*9,8,0);
   Pose(leftElbow,le,-62,6);
   Pose(resident.rightArm,ra,-27-workCycle*8,-8,0);
   Pose(rightElbow,re,-61+workCycle*6,-6);
  }
  if(activity=="Conferindo a bússola"||activity=="Marcando a direção"){
   Pose(resident.leftArm,la,-30,19,1);
   Pose(leftElbow,le,-65,6);
   Pose(resident.rightArm,ra,-34+workCycle*8,-23,-4);
   Pose(rightElbow,re,-70-7*workCycle,-11);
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
   float tuck=Mathf.Sin(idlePhase*.89f)*4;
   Pose(resident.leftArm,la,-25+tuck,27,6);
   Pose(leftElbow,le,-62-tuck);
   if(resident.rightArm&&rightElbow){
    Pose(resident.rightArm,ra,-18-tuck,-34,-9);
    Pose(rightElbow,re,-72+tuck);
   }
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
 if(fitted){blinkTime+=dt;Speak(dt);}else if(lids!=null){
  blinkTime+=dt;
  float blink=Mathf.Clamp01(1-Mathf.Abs(Mathf.Repeat(blinkTime,3.4f+individual*2)-.11f)/.09f);
  foreach(var lid in lids){
   var p=lid.localPosition;p.y=.031f-.008f*blink;lid.localPosition=p;
   lid.localScale=new Vector3(.042f,.008f+.014f*blink,.014f);
  }
 }
 bool listening=activity=="Escutando a correnteza"||activity=="De ouvido na janela";
 tideBlend=Mathf.MoveTowards(tideBlend,listening&&!talking&&alertBlend<.05f?1:0,dt*2.6f);
 if(tideBlend>0&&rightElbow&&resident&&resident.rightArm){
  float raiseArm=Mathf.SmoothStep(0,1,tideBlend);
  float beat=Time.time-resident.ListeningAtDusk;
  float test=localId==0?Mathf.Pow(Mathf.Max(0,Mathf.Cos((beat-.89f)*16.98f)),3)*Mathf.Clamp01((1.57f-beat)*6):0;
  resident.rightArm.localRotation=Quaternion.Slerp(resident.rightArm.localRotation,ra*Quaternion.Euler(localId==0?-47+test*13:-64,-7,localId==0?2:18),raiseArm);
  rightElbow.localRotation=Quaternion.Slerp(rightElbow.localRotation,re*Quaternion.Euler(localId==0?-31+test*9:-108,0,0),raiseArm);
 }
 if(resident&&resident.Recounting&&rightElbow&&resident.rightArm){
  // Bento stops talking before his gaze reaches the distant bank.
  float hold=Mathf.SmoothStep(0,1,resident.Reach*1.8f);
  float point=resident.Glance;
  resident.rightArm.localRotation=Quaternion.Slerp(resident.rightArm.localRotation,ra*Quaternion.Euler(-42-41*point,-12,12+point*11),hold);
  rightElbow.localRotation=Quaternion.Slerp(rightElbow.localRotation,re*Quaternion.Euler(-63+55*point,0,-7),hold);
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
  if(showing)pull=.42f+.17f*Mathf.Sin(Time.time*8);
  pole.gameObject.SetActive(castBlend>.04f);
  pole.localScale=new Vector3(1,Mathf.SmoothStep(0,1,castBlend),1);
  resident.rightArm.localRotation=Quaternion.Slerp(resident.rightArm.localRotation,ra*Quaternion.Euler(-41-8*pull,-12,-4),castBlend);
  rightElbow.localRotation=Quaternion.Slerp(rightElbow.localRotation,re*Quaternion.Euler(-46-14*pull,0,0),castBlend);
  resident.leftArm.localRotation=Quaternion.Slerp(resident.leftArm.localRotation,la*Quaternion.Euler(-46-5*pull,32-6*pull,10),castBlend);
  leftElbow.localRotation=Quaternion.Slerp(leftElbow.localRotation,le*Quaternion.Euler(-38-16*pull,0,0),castBlend);
  fishingLine.enabled=castBlend>.97f&&!showing;
  if(showing)resident.rightArm.localRotation*=Quaternion.Euler(-23,27,0);
  if(fishingLine.enabled){
   var tip=pole.TransformPoint(new Vector3(0,-2.5f,.13f));
   var surface=tip+transform.forward*(.75f-.23f*pull)+transform.right*(Mathf.Sin(idlePhase*.71f)*.12f);
   surface.y=-.23f;
   fishingLine.SetPosition(0,tip);fishingLine.SetPosition(1,(tip+surface)*.5f-Vector3.up*Mathf.Lerp(.17f,.026f,pull));
   fishingLine.SetPosition(2,surface);
  }
 }
 if(resident&&resident.leftLeg&&resident.rightLeg&&leftKnee&&rightKnee){
  // Sitting is a posture. A greeting or sheltering from rain must not
  // stand Francisca up through the fixed stool in front of the clinic.
  bool seated=resident.AtSeat&&(activity is "Sentada" or "Aguardando a chuva" or "Observando o visitante"||talking||showing);
  seatBlend=Mathf.MoveTowards(seatBlend,seated&&alertBlend<.1f?1:0,dt*1.55f);
  float seat=Mathf.SmoothStep(0,1,seatBlend);
  walkingHem=fitted?wave*blend:0;
  if(fitted){
   float drop=.012f+.037f*wave*wave;
   Step158(resident.leftLeg,leftKnee,ankleL,ll,lk,hipsLeft,gait,-1,drop,seat);
   Step158(resident.rightLeg,rightKnee,ankleR,rl,rk,hipsRight,Mathf.Repeat(gait+.5f,1),1,drop,seat);
  }else{
   Vector3 sit=Vector3.down*.412f*seat;
   resident.leftLeg.localPosition=hipsLeft+sit;resident.rightLeg.localPosition=hipsRight+sit;
  }
  if(seat>0){
   Pose(resident.leftLeg,ll,-88*seat);Pose(resident.rightLeg,rl,-86*seat);
   Pose(leftKnee,lk,92*seat);Pose(rightKnee,rk,96*seat);
   Pose(leftElbow,le,-65*seat);Pose(rightElbow,re,-64*seat);
  }
 }
 if(fitted){
  SettleArms(dt,activity,idle);
  if(showing){
   // Keep speaking while both hands work instead of switching to the interview pose.
   float vowel=.5f+.5f*Mathf.Sin(gesturePhase*7);
   lowerLip.localPosition=Vector3.down*(.0044f*Mathf.Lerp(vowel,voice,breathPose));
  }
 }else if(tool)Hands(dt,activity,idle);
 float breath=Mathf.Sin(Time.time*(1.5f+individual*.4f)+individual*6);
 if(torso){Pose(torso,torsoRest,posture+breath*1.1f+blend*2+startStopLean+talkBlend*Mathf.Sin(gesturePhase)*1.8f-2*lift,wave*4.6f*stride*blend,wave*2.1f*blend+turnSigned*3+weight*1.8f);torso.localPosition=torsoPosition+Vector3.down*.412f*Mathf.SmoothStep(0,1,seatBlend)+Vector3.up*(breath*.003f+(fitted?-(.012f+.037f*wave*wave)*blend:Mathf.Abs(wave)*.012f*stride*blend));}
 if(resident&&lift>.001f&&leftElbow&&rightElbow){
  // Shield eyes, draw the cloth in, listen at one ear, or point along the river.
  var (arm,elbow,bend,roll)=localId switch{
   0=>(75f,22f,8f,-10f),1=>(16f,78f,32f,8f),2=>(54f,94f,4f,16f),
   3=>(27f,81f,24f,-7f),4=>(79f,47f,-7f,-12f),5=>(14f,59f,16f,3f),
   6=>(39f,76f,8f,12f),_=>(64f,24f,6f,-3f)
  };
  bool leftSide=localId is 0 or 1 or 4 or 7;
  int sign=leftSide?1:-1;
  float pause=Mathf.SmoothStep(0,1,lift);
  var hand=leftSide?resident.leftArm:resident.rightArm;
  if(hand)hand.localRotation*=Quaternion.Euler(-arm*pause,0,roll*sign*pause);
  (leftSide?leftElbow:rightElbow).localRotation*=Quaternion.Euler(-elbow*pause,bend*sign*pause,0);
 }
 if(skirt&&leftKnee&&rightKnee)Drape(Mathf.SmoothStep(0,1,seatBlend));
 // A beat of recognition. Bento looks down at his knuckles, then
 // upstream. Celina turns the other way. All offsets decay in the base pose.
 float memory=VillageDialogue10.Recollection(resident);
 bool quietAnswer=memory>0&&CampaignDirector174.Reply==2;
 if(breathPose>.001f&&resident&&VillageDialogue10.Speaking==resident){
  float beat=breathPose*(1-.48f*memory);
  if(torso)torso.localRotation*=Quaternion.Euler(beat*3,beat*dominant*4,0);
  if(leftElbow)leftElbow.localRotation*=Quaternion.Euler(-beat*17,-beat*7,beat*4);
  if(rightElbow)rightElbow.localRotation*=Quaternion.Euler(-beat*12,beat*6,-beat*4);
 }
 if(resident&&!talking&&resident.LatchGesture>0){
  float reach=resident.LatchGesture;
  if(resident.rightArm)resident.rightArm.localRotation*=Quaternion.Euler(-58*reach,0,-11*reach);
  if(rightElbow)rightElbow.localRotation*=Quaternion.Euler(-28*reach,17*reach,0);
 }
 if(memory>0){
  float sideOfRiver=localId==0?-1:1;
  if(torso)torso.localRotation*=Quaternion.Euler(memory*3,sideOfRiver*memory*9,0);
  if(resident.rightArm)resident.rightArm.localRotation*=Quaternion.Euler(-memory*(quietAnswer?8:24),0,9*memory);
  if(rightElbow)rightElbow.localRotation*=Quaternion.Euler(-memory*(quietAnswer?14:31),memory*13,0);
 }
 if(torso&&resident&&resident.Recounting)torso.localRotation*=Quaternion.Euler(0,10*resident.Glance*resident.Reach,0);
 if(head){var cam=InteractionFocus120.View();Quaternion target=headRest*Quaternion.Euler(-5*lift+Mathf.Sin(idlePhase*.7f)*2*idle+Mathf.Sin(gesturePhase*.65f)*2.5f*talkBlend,Mathf.Sin(idlePhase*.5f)*9*idle,weight*2);
 if(cam){Vector3 delta=cam.transform.position-head.position;if(delta.sqrMagnitude<(talkBlend>.1f?25:16)){Vector3 d=transform.InverseTransformDirection(delta);float yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;if(Mathf.Abs(yaw)<100){float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;target=headRest*Quaternion.Euler(Mathf.Clamp(pitch,-18,18),Mathf.Clamp(yaw,-55,55),0);target=Quaternion.Slerp(headRest,target,Mathf.Lerp(.65f,1f,attention));}}}
 if(resident&&resident.OnAlert&&!talking){var d=transform.InverseTransformDirection(resident.AlertPoint-head.position);float yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;target=headRest*Quaternion.Euler(Mathf.Clamp(pitch,-25,20),Mathf.Clamp(yaw,-55,55),0);}
 if(toolBlend>0&&!talking&&alertBlend<.1f){
  float glance=localId==2||localId==7?23:localId==5||localId==6?19:localId==1||localId==4?12:3;
  target*=Quaternion.Euler(toolBlend*(glance+Mathf.Sin(idlePhase*2.1f)*4),0,-3*toolBlend);
 }
 if(social&&!talking)target*=Quaternion.Euler(3+4*Mathf.Sin(gesturePhase*3.4f),2,dominant*4);
 if(resident&&!talking&&activity=="Marcando a direção")target*=Quaternion.Euler(6+10*Mathf.Sin(idlePhase*3),0,-5);
 if(talking){
   float rhythm=gesturePhase*.73f+individual*4;
   float nod=Mathf.Pow(Mathf.Max(0,Mathf.Sin(rhythm)),3);
   float aside=Mathf.Pow(Mathf.Max(0,Mathf.Cos(rhythm*.43f+individual)),6);
   target*=Quaternion.Euler((3.6f*nod+1.8f*aside)*talkBlend,dominant*6*aside*talkBlend,dominant*1.6f*nod*talkBlend);
  }
 if(breathPose>0&&talking)target*=Quaternion.Euler(5*breathPose,0,dominant*3*breathPose);
 if(memory>0)target=Quaternion.Slerp(target,headRest*Quaternion.Euler(quietAnswer?-8:17,localId==0?-35:29,quietAnswer?-7:4),memory);
 if(readingNotes>0&&talking)target*=Quaternion.Euler(readingNotes*7,dominant*readingNotes*3,0);
 if(resident&&resident.Recounting){
  float glance=Mathf.SmoothStep(0,1,resident.Glance);
  var recall=headRest*Quaternion.Euler(5-glance*19,4+glance*38,-3);
  target=Quaternion.Slerp(target,recall,Mathf.Clamp01(.28f+glance));
 }
   if(tideBlend>0)target*=Quaternion.Euler(tideBlend*(localId==0?15:-8),tideBlend*17,tideBlend*(localId==0?5:-13));
   head.localRotation=Quaternion.Slerp(head.localRotation,target,1-Mathf.Exp(-poseDt*5));}
 }
}
}
