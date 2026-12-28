using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public sealed class RadioInteraction29:MonoBehaviour {
 RadioBroadcast29 nearby;
 internal bool CanTune=>nearby&&nearby.Powered;
 bool Investigating=>nearby&&StoryEvents1211.RadioLead;
 internal bool Aim(Camera cam){
  nearby=null;
  if(radios==null)return false;
  float best=2.65f;
  foreach(var radio in radios){
   if(!radio||!radio.isActiveAndEnabled)continue;
   var d=radio.transform.position+Vector3.up*.1f-cam.transform.position;
   float distance=d.magnitude;
   if(distance>=best||Vector3.Dot(cam.transform.forward,d.normalized)<.96f)continue;
   if(InteractionFocus120.Sight(cam.transform.position,d.normalized,out var hit,distance-.15f)&&!hit.transform.IsChildOf(radio.transform))continue;
   best=distance;nearby=radio;
  }
  return nearby;
 }
 void Update(){
  if(InteractionFocus120.Target()!=this||!nearby)return;
  if(Tap(Cmd.Use)){
   // Resolve the same input even if the dial is updated before the director.
   if(AnomalyDirector.Active&&!Menu16.FreeExploration)AnomalyDirector.YieldToStory();
   if(Investigating){
    if(!nearby.Powered)nearby.Toggle();
    nearby.Next();StoryEvents1211.Tuned(nearby);
   }else nearby.Toggle();
   Arrival159.Done(Lesson.Use);
  }
  else if(Tap(Cmd.Tune)&&nearby.Powered){nearby.Next();StoryEvents1211.Tuned(nearby);}
 }
 RadioBroadcast29[] radios;
 void Start(){radios=FindObjectsByType<RadioBroadcast29>(FindObjectsSortMode.None);}
 void OnGUI(){if(InteractionFocus120.Target()==this&&nearby)RetroPrompt143.Draw(Label(Cmd.Use),Investigating?Lex.Key("Flow.tune"):nearby.Powered?Lex.Key("RadioInteraction.0")+Label(Cmd.Tune)+Lex.Key("RadioInteraction.1"):Lex.Key("RadioInteraction.2"));}
}
}