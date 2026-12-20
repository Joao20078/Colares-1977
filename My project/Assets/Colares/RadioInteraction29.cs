using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class RadioInteraction29:MonoBehaviour {
 RadioBroadcast29 nearby;
 void Update(){
  nearby=null;
  if(Time.timeScale<=0||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||OptionalArchive68.IsOpen)return;
  var cam=InteractionFocus120.View();if(!cam)return;
  float best=2.65f;
  foreach(var radio in radios){
   if(!radio||!radio.isActiveAndEnabled)continue;
   var d=radio.transform.position+Vector3.up*.1f-cam.transform.position;
   float distance=d.magnitude;
   if(distance>=best||Vector3.Dot(cam.transform.forward,d.normalized)<.96f)continue;
   if(Physics.Raycast(cam.transform.position,d.normalized,out var hit,distance-.15f,~0,QueryTriggerInteraction.Ignore)&&!hit.transform.IsChildOf(radio.transform))continue;
   best=distance;nearby=radio;
  }
  var k=Keyboard.current;if(k==null||!nearby)return;
  if(k.rKey.wasPressedThisFrame)nearby.Toggle();
  else if(k.tKey.wasPressedThisFrame)nearby.Next();
 }
 RadioBroadcast29[] radios;
 void Start(){radios=FindObjectsByType<RadioBroadcast29>(FindObjectsSortMode.None);}
 void OnGUI(){if(nearby&&Time.timeScale>0)RetroPrompt143.Draw("R",nearby.Powered?"Desligar rádio   [T] Sintonizar":"Ligar rádio");}
}
}