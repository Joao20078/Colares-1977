using UnityEngine;
namespace Colares {
[DisallowMultipleComponent]
public sealed class HumanoidResident129 : MonoBehaviour {
 public Animator animator;
 public GameObject importedVisual;
 public Renderer[] legacyRenderers;
 public string speedParameter="Speed",talkParameter="Talking",alertParameter="Alert";
 VillageResident10 resident; ResidentAnimation14 procedural;
 Vector3 previous; float speed; bool ready,hasSpeed,hasTalk,hasAlert,oldProcedural;
 bool[] oldVisibility;
 bool Has(string name,AnimatorControllerParameterType type){foreach(var p in animator.parameters)if(p.name==name&&p.type==type)return true;return false;}
 void OnEnable(){
 resident=GetComponent<VillageResident10>();procedural=GetComponent<ResidentAnimation14>();
 if(!resident||!animator||!importedVisual||!animator.transform.IsChildOf(importedVisual.transform)||!animator.avatar||!animator.avatar.isValid||!animator.avatar.isHuman||!animator.runtimeAnimatorController)return;
 if(importedVisual==gameObject||!importedVisual.transform.IsChildOf(transform))return;
 hasSpeed=Has(speedParameter,AnimatorControllerParameterType.Float);hasTalk=Has(talkParameter,AnimatorControllerParameterType.Bool);hasAlert=Has(alertParameter,AnimatorControllerParameterType.Bool);if(!hasSpeed)return;
 animator.applyRootMotion=false;previous=transform.position;speed=0;
 if(procedural){oldProcedural=procedural.enabled;procedural.enabled=false;}
 if(legacyRenderers!=null){oldVisibility=new bool[legacyRenderers.Length];for(int i=0;i<legacyRenderers.Length;i++){var rr=legacyRenderers[i];if(!rr||rr.transform.IsChildOf(importedVisual.transform))continue;oldVisibility[i]=rr.enabled;rr.enabled=false;}}
 importedVisual.SetActive(true);ready=true;
 }
 void LateUpdate(){if(!ready)return;float dt=Time.deltaTime;var d=transform.position-previous;previous=transform.position;if(dt<=0)return;d.y=0;float v=d.magnitude/dt;if(v>8)v=0;speed=Mathf.Lerp(speed,v,1-Mathf.Exp(-dt*8));animator.SetFloat(speedParameter,speed);if(hasTalk)animator.SetBool(talkParameter,VillageDialogue10.Speaking==resident||(resident.RoutineState??"").StartsWith("Conversando com "));if(hasAlert)animator.SetBool(alertParameter,resident.RoutineState=="Observando a luz"||StoryEvents1211.Active);}
 void OnDisable(){if(!ready)return;ready=false;if(procedural)procedural.enabled=oldProcedural;if(legacyRenderers!=null&&oldVisibility!=null)for(int i=0;i<Mathf.Min(legacyRenderers.Length,oldVisibility.Length);i++){var rr=legacyRenderers[i];if(rr&&!rr.transform.IsChildOf(importedVisual.transform))rr.enabled=oldVisibility[i];}if(importedVisual)importedVisual.SetActive(false);}
}
}