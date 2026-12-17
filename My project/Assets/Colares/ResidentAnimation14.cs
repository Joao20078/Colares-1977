using UnityEngine;
namespace Colares {
public sealed class ResidentAnimation14 : MonoBehaviour {
 public Transform head,torso,leftKnee,rightKnee,leftElbow,rightElbow;
 public VillageResident10 resident;
 Vector3 previous,torsoPosition;
 float phase,blend,filteredSpeed,poseClock,talkBlend;
 float gesturePhase,turnBlend; Quaternion previousFacing;
 public float animationRate=15f;
 Quaternion headRest,torsoRest;
 Quaternion ll,rl,la,ra,lk,rk,le,re;
 static Quaternion Rest(Transform t){return t?t.localRotation:Quaternion.identity;}
 void Start(){
 previous=transform.position;previousFacing=transform.rotation;if(!resident)resident=GetComponent<VillageResident10>();
 headRest=Rest(head);torsoRest=Rest(torso);if(torso)torsoPosition=torso.localPosition;
 if(resident){ll=Rest(resident.leftLeg);rl=Rest(resident.rightLeg);la=Rest(resident.leftArm);ra=Rest(resident.rightArm);}
 lk=Rest(leftKnee);rk=Rest(rightKnee);le=Rest(leftElbow);re=Rest(rightElbow);
 phase=Mathf.Repeat(transform.position.z*.37f,Mathf.PI*2);
 }
 static void Pose(Transform t,Quaternion rest,float x,float y=0,float z=0){if(t)t.localRotation=rest*Quaternion.Euler(x,y,z);}
 void LateUpdate(){
 float dt=Time.deltaTime;if(dt<=0){previous=transform.position;return;}
 Vector3 displacement=transform.position-previous;previous=transform.position;displacement.y=0;
 float speed=displacement.magnitude/dt;if(speed>8)speed=0;
 float poseDt=dt;poseClock+=dt;
 float turn=Quaternion.Angle(previousFacing,transform.rotation)/dt;previousFacing=transform.rotation;turnBlend=Mathf.Lerp(turnBlend,Mathf.Clamp01(turn/120),1-Mathf.Exp(-dt*7));gesturePhase+=dt*(1.2f+talkBlend);talkBlend=Mathf.MoveTowards(talkBlend,VillageDialogue10.Speaking==resident?1:0,poseDt*3);
 filteredSpeed=Mathf.Lerp(filteredSpeed,speed,1-Mathf.Exp(-poseDt*9));
 blend=Mathf.MoveTowards(blend,Mathf.Clamp01(filteredSpeed/.75f),poseDt*3.5f);
 phase=Mathf.Repeat(phase+poseDt*filteredSpeed*8,Mathf.PI*2);
 float tick=Mathf.Max(1,animationRate);float sample=Mathf.Floor(poseClock*tick)/tick;float wave=Mathf.Sin(phase-(poseClock-sample)*filteredSpeed*8),opposite=-wave;
 if(resident){
 Pose(resident.leftLeg,ll,wave*30*blend);Pose(resident.rightLeg,rl,opposite*30*blend);
 Pose(resident.leftArm,la,opposite*19*blend-(12+8*Mathf.Sin(gesturePhase))*talkBlend,0,2+5*talkBlend);Pose(resident.rightArm,ra,wave*19*blend-(7+5*Mathf.Sin(gesturePhase*.73f))*talkBlend,0,-2);
 }
 Pose(leftKnee,lk,Mathf.Pow(Mathf.Max(0,-wave),1.4f)*44*blend);Pose(rightKnee,rk,Mathf.Pow(Mathf.Max(0,wave),1.4f)*44*blend);
 Pose(leftElbow,le,-8-wave*11*blend-20*talkBlend*(.5f+.5f*Mathf.Sin(Time.time*3)));Pose(rightElbow,re,-8+wave*11*blend);
 float breath=Mathf.Sin(Time.time*1.8f+transform.position.x*.13f);
 if(torso){Pose(torso,torsoRest,breath*.65f+blend*2+talkBlend*Mathf.Sin(Time.time*2.5f)*1.8f,wave*2*blend,wave*1.4f*blend+turnBlend*2);torso.localPosition=torsoPosition+Vector3.up*(breath*.003f+Mathf.Abs(wave)*.019f*blend);}
 if(head){var cam=Camera.main;Quaternion target=headRest;
 if(cam){Vector3 delta=cam.transform.position-head.position;if(delta.sqrMagnitude<(talkBlend>.1f?25:16)){Vector3 d=transform.InverseTransformDirection(delta);float yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;if(Mathf.Abs(yaw)<100){float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;target=headRest*Quaternion.Euler(Mathf.Clamp(pitch,-18,18),Mathf.Clamp(yaw,-55,55),0);}}}
 head.localRotation=Quaternion.Slerp(head.localRotation,target,1-Mathf.Exp(-poseDt*5));}
 }
}
}
