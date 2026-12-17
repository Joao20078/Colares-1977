using UnityEngine;
namespace Colares {
public sealed class ResidentAnimation14 : MonoBehaviour {
 public Transform head,torso,leftKnee,rightKnee,leftElbow,rightElbow;
 public VillageResident10 resident;
 Vector3 previous,torsoPosition;
 float phase,blend,filteredSpeed;
 Quaternion headRest,torsoRest;
 Quaternion ll,rl,la,ra,lk,rk,le,re;
 static Quaternion Rest(Transform t){return t?t.localRotation:Quaternion.identity;}
 void Start(){
 previous=transform.position;if(!resident)resident=GetComponent<VillageResident10>();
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
 filteredSpeed=Mathf.Lerp(filteredSpeed,speed,1-Mathf.Exp(-dt*9));
 blend=Mathf.MoveTowards(blend,Mathf.Clamp01(filteredSpeed/.75f),dt*3.5f);
 phase=Mathf.Repeat(phase+dt*filteredSpeed*8,Mathf.PI*2);
 float wave=Mathf.Sin(phase),opposite=-wave;
 if(resident){
 Pose(resident.leftLeg,ll,wave*26*blend);Pose(resident.rightLeg,rl,opposite*26*blend);
 Pose(resident.leftArm,la,opposite*19*blend,0,2);Pose(resident.rightArm,ra,wave*19*blend,0,-2);
 }
 Pose(leftKnee,lk,Mathf.Max(0,-wave)*38*blend);Pose(rightKnee,rk,Mathf.Max(0,wave)*38*blend);
 Pose(leftElbow,le,-8-wave*11*blend);Pose(rightElbow,re,-8+wave*11*blend);
 float breath=Mathf.Sin(Time.time*1.8f+transform.position.x*.13f);
 if(torso){Pose(torso,torsoRest,breath*.65f+blend*2,wave*2*blend,wave*1.4f*blend);torso.localPosition=torsoPosition+Vector3.up*(breath*.003f+Mathf.Abs(wave)*.014f*blend);}
 if(head){var cam=Camera.main;Quaternion target=headRest;
 if(cam){Vector3 delta=cam.transform.position-head.position;if(delta.sqrMagnitude<16){Vector3 d=transform.InverseTransformDirection(delta);float yaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;if(Mathf.Abs(yaw)<100){float pitch=-Mathf.Atan2(d.y,new Vector2(d.x,d.z).magnitude)*Mathf.Rad2Deg;target=headRest*Quaternion.Euler(Mathf.Clamp(pitch,-18,18),Mathf.Clamp(yaw,-55,55),0);}}}
 head.localRotation=Quaternion.Slerp(head.localRotation,target,1-Mathf.Exp(-dt*5));}
 }
}
}
