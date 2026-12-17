using UnityEngine;
namespace Colares {
public sealed class ResidentAnimator31:MonoBehaviour {
 public Animator animator;
 Vector3 previous;
 bool speedParameter;
 void Start(){previous=transform.position;if(animator&&animator.runtimeAnimatorController)foreach(var p in animator.parameters)if(p.name=="Speed"&&p.type==AnimatorControllerParameterType.Float)speedParameter=true;}
 void Update(){float dt=Time.deltaTime;if(dt<=0)return;Vector3 delta=transform.position-previous;previous=transform.position;delta.y=0;if(animator&&speedParameter)animator.SetFloat("Speed",delta.magnitude/dt,.15f,dt);}
}
}