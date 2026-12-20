using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class HouseDoor91:MonoBehaviour {
 bool open;
 float amount, velocity;
 Quaternion rest;
 BoxCollider panel;
 float swing=90f;
 Collider blocker;
 readonly Collider[] overlaps=new Collider[16];

 void Start(){
  rest=transform.localRotation;
  var leaf=transform.Find("Door");
  if(leaf) panel=leaf.GetComponent<BoxCollider>();
  if(panel){
   float outward=ClearArc();
   if(outward<1f){
    swing=-90f;
    if(ClearArc()<=outward)swing=90f;
   }
  }
 }

 float ClearArc(){
  for(int i=1;i<=30;i++)
   if(Obstructed(i/30f))return (i-1)/30f;
  return 1f;
 }

 bool Obstructed(float next){
  if(!panel) return false;
  // Start a little inside the timber so touching the sill does not jam it.
  Vector3 half=Vector3.Scale(panel.size,panel.transform.lossyScale)*.5f;
  half=new Vector3(Mathf.Max(.01f,Mathf.Abs(half.x)-.045f),
                   Mathf.Max(.01f,Mathf.Abs(half.y)-.06f),
                   Mathf.Max(.01f,Mathf.Abs(half.z)-.015f));
  var turn=Quaternion.AngleAxis((next-amount)*swing,transform.up);
  var offset=panel.transform.TransformPoint(panel.center)-transform.position;
  int count=Physics.OverlapBoxNonAlloc(transform.position+turn*offset,half,overlaps,
      turn*panel.transform.rotation,~0,QueryTriggerInteraction.Ignore);
  blocker=null;
  for(int i=0;i<count;i++)
   if(!overlaps[i].transform.IsChildOf(transform)){blocker=overlaps[i];return true;}
  return count==overlaps.Length;
 }

 void Update(){
  if(Time.timeScale<=0)return;
  var k=Keyboard.current;
  if(k!=null&&(k.hKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame)&&InteractionFocus120.Target()==this){
   open=!open;
   InteractionFeedback1203.Play(transform.position,0);
   AmbientSound130.Play(AmbientSound130.Cue.Creak,AmbientSound130.Bus.Efeitos,transform.position,.26f,true,.87f);
  }
  float target=open?1f:0f;
  if(amount==target)return;
  float next=Mathf.SmoothDamp(amount,target,ref velocity,.22f,3f);
  if(Mathf.Abs(next-target)<.001f)next=target;
  // Sample the arc even on a long frame. Keep the last clear angle.
  while(amount!=next){
   float step=Mathf.MoveTowards(amount,next,.03f);
   if(Obstructed(step)){velocity=0;break;}
   amount=step;
   transform.localRotation=rest*Quaternion.Euler(0,swing*amount,0);
  }
  if(!open&&amount==0){
   InteractionFeedback1203.Play(transform.position,2);
   AmbientSound130.Play(AmbientSound130.Cue.Wood,AmbientSound130.Bus.Efeitos,transform.position,.42f,true);
  }
 }
 void OnGUI(){if(InteractionFocus120.Target()!=this||VillageDialogue10.Speaking)return;RetroPrompt143.Draw("E",open?"Fechar porta":"Abrir porta");}
}
}
