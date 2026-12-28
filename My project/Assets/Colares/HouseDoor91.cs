using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public sealed class HouseDoor91:MonoBehaviour {
 void OnEnable()=>Menu16.InvalidateSaveObjects();
 void OnDisable()=>Menu16.InvalidateSaveObjects();
 void OnDestroy()=>Menu16.InvalidateSaveObjects();
#if UNITY_EDITOR
 static readonly Unity.Profiling.ProfilerMarker ArcSample=new("Door179.Arc"),UseSample=new("Door179.Use");
#endif
 bool open;
 bool swinging;
 float amount, velocity;
 Quaternion rest;
 BoxCollider panel;
 float swing=90f;
 Collider blocker;
 readonly Collider[] overlaps=new Collider[16];

 // Use the frame, not the moving leaf, to locate the threshold.
 internal Vector3 Threshold=>transform.position+transform.parent.TransformVector(rest*Vector3.right*.76f);
 internal Vector3 IntoRoom=>transform.parent.TransformDirection(rest*Vector3.forward);
 internal int SavedState=>(open?1001:0)+Mathf.RoundToInt(amount*1000);
 internal void RestoreDoor(int code){
  swinging=false;open=code>=1001;amount=Mathf.Clamp01((code%1001)*.001f);velocity=0;blocker=null;
  transform.localRotation=rest*Quaternion.Euler(0,swing*amount,0);
 }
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

#if UNITY_EDITOR
   using var probeArc=ArcSample.Auto();
#endif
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

 // The same arc and collision checks as a manual opening. No forced teleport,
 // no change to a closed door or one in the player's path.
 internal bool PullTo(Vector3 observer){
  if(!isActiveAndEnabled||!panel||!open||amount<.97f||swinging||
     (observer-Threshold).sqrMagnitude<10f)return false;
  // Walk the swept volume backwards first, then use the usual continuous
  // checks in Update. A blocked leaf is always left under player control.
  for(int i=1;i<=24;i++)if(Obstructed(amount*(1-i/24f)))return false;
  // Only the autonomous shutter routine calls PullTo. Include the angle
  // with the resident flag in the next checkpoint, not on a distant sound.
  open=false;
  AmbientSound130.Play(AmbientSound130.Cue.Creak,AmbientSound130.Bus.Ambiente,Threshold,.169f,true,.78f);
  return true;
 }
 internal bool Drift(){
  if(!isActiveAndEnabled||!panel||open||amount>.001f||ClearArc()<.92f)return false;
  open=true;Campaign163.Request();return true;
 }
 void Update(){
  if(Time.timeScale<=0)return;

  if(Tap(Cmd.Use)&&InteractionFocus120.Target()==this){

#if UNITY_EDITOR
   using var probeUse=UseSample.Auto();
#endif
   open=!open;swinging=true;Campaign163.Request();Arrival159.Done(Lesson.Use);
   InteractionFeedback1203.Play(transform.position,0);
   float grain=Mathf.Sin(transform.position.z*.62f+transform.position.x*1.32f);
   AmbientSound130.Play(AmbientSound130.Cue.Creak,AmbientSound130.Bus.Efeitos,transform.position,
    open?.225f:.192f,true,(open?.84f:.96f)+.108f*grain);
  }
  float target=open?1f:0f;
  if(amount==target)return;
  float next=Mathf.SmoothDamp(amount,target,ref velocity,.22f,3f);
  if(Mathf.Abs(next-target)<.001f)next=target;
  // Sample the arc even on a long frame. Keep the last clear angle.
  // Obstructed projects from the current pose. Commit only the last clear
  // sample so the physics scene sees one transform change per moving frame.
  float clear=amount;
  while(clear!=next){
   float step=Mathf.MoveTowards(clear,next,.03f);
   if(Obstructed(step)){velocity=0;break;}
   clear=step;
  }
  if(clear==amount)return;
  amount=clear;
  transform.localRotation=rest*Quaternion.Euler(0,swing*amount,0);
  if(swinging&&open&&amount==1){
   // A soft wooden stop only on an actual player-operated swing.
   AmbientSound130.Play(AmbientSound130.Cue.Wood,AmbientSound130.Bus.Efeitos,
    panel?panel.bounds.center:transform.position,.108f,true,.74f);
  }
  if(amount==target)swinging=false;
  if(!open&&amount==0){
   InteractionFeedback1203.Play(transform.position,2);
   AmbientSound130.Play(AmbientSound130.Cue.Wood,AmbientSound130.Bus.Efeitos,transform.position,.338f,true,.86f+.096f*Mathf.Cos(transform.position.x));
  }
 }
 internal void DrawPrompt()=>RetroPrompt143.Draw(Label(Cmd.Use),open?Lex.Key("HouseDoor.1"):Lex.Key("HouseDoor.2"));
}
}
