using UnityEngine;
namespace Colares {
public sealed class ResidentAnimation14 : MonoBehaviour {
 public Transform head,torso,leftKnee,rightKnee,leftElbow,rightElbow;
 public VillageResident10 resident;
 Vector3 previous;
 float phase,blend;
 Quaternion headRest;
 void Start(){previous=transform.position;if(head)headRest=head.localRotation;}
 void LateUpdate(){
 float dt=Time.deltaTime;if(dt<=0)return;
 float speed=(transform.position-previous).magnitude/dt;previous=transform.position;
 blend=Mathf.MoveTowards(blend,Mathf.Clamp01(speed/.8f),dt*5);phase+=dt*6;
 float wave=Mathf.Sin(phase);
 if(resident&&resident.leftLeg)resident.leftLeg.localRotation=Quaternion.Euler(wave*24*blend,0,0);
 if(resident&&resident.rightLeg)resident.rightLeg.localRotation=Quaternion.Euler(-wave*24*blend,0,0);
 if(leftKnee)leftKnee.localRotation=Quaternion.Euler(Mathf.Max(0,-wave)*35*blend,0,0);
 if(rightKnee)rightKnee.localRotation=Quaternion.Euler(Mathf.Max(0,wave)*35*blend,0,0);
 if(leftElbow)leftElbow.localRotation=Quaternion.Euler(-12-wave*9*blend,0,0);
 if(rightElbow)rightElbow.localRotation=Quaternion.Euler(-12+wave*9*blend,0,0);
 if(torso)torso.localRotation=Quaternion.Euler(Mathf.Sin(Time.time*1.8f)*.7f,0,wave*1.5f*blend);
 if(head){var cam=Camera.main;Quaternion target=headRest;
 if(cam&&Vector3.Distance(cam.transform.position,head.position)<4){Vector3 d=transform.InverseTransformDirection(cam.transform.position-head.position);float yaw=Mathf.Clamp(Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,-55,55);target=headRest*Quaternion.Euler(0,yaw,0);}
 head.localRotation=Quaternion.Slerp(head.localRotation,target,dt*5);}
 }
}
}
