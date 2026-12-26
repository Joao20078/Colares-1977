using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class InteractiveProp17 : MonoBehaviour {
 void OnEnable()=>Menu16.InvalidateSaveObjects();
 void OnDisable()=>Menu16.InvalidateSaveObjects();
 void OnDestroy()=>Menu16.InvalidateSaveObjects();
 public enum Kind { Door, Drawer, Switch, Pickup, Lid, Crank }
 internal AmbientSound130.Cue crankSound;
 float remaining;
 public bool Turning=>remaining>0;
 internal GameObject Indicator;
 internal string houseId;
 // Some RC17 components were serialized with the default door kind.
 // Recover the intended role before applying any saved rotation or slide.
 public void BindCabinet(){
  var station=transform.parent;
  if(!station||station.name!="RC17 interactive cabinet")return;
  switch(name){
   case "Drawer":kind=Kind.Drawer;break;
   case "Switch":
    kind=Kind.Switch;label=Lex.Key("InteractiveProp.2");
    if(!targetLight)targetLight=station.Find("Cabinet lamp")?.GetComponent<Light>();
    break;
   case "Movable wooden box":kind=Kind.Pickup;label=Lex.Key("InteractiveProp.5");break;
   case "Cabinet hinge":kind=Kind.Door;break;
  }
 }
 public Kind kind;
 public Light targetLight;
 public string label=Lex.Key("InteractiveProp.7");
 public Vector3 travel=new Vector3(0,0,.35f);
 Vector3 rest;Quaternion rotation;bool open;float amount,velocity; string stateKey; public bool IsOpen=>open; public string ActionLabel=>kind switch{
  Kind.Lid=>(open?Lex.Key("InteractiveProp.8"):Lex.Key("InteractiveProp.9"))+label,
  Kind.Drawer=>open?Lex.Key("InteractiveProp.10"):Lex.Key("InteractiveProp.11"),
  Kind.Door=>open?Lex.Key("InteractiveProp.12"):Lex.Key("InteractiveProp.13"),
  Kind.Switch=>(open?Lex.Key("InteractiveProp.14"):Lex.Key("InteractiveProp.15"))+label,
  _=>label
 };
 // The RC17 furniture layout has one of each control per cabinet. Keep its
 // original path only for importing PlayerPrefs, independent of sibling order now.
 internal string PersistId=>kind==Kind.Lid?"chest."+houseId:
  transform.parent&&transform.parent.name=="RC17 interactive cabinet"?
   Menu16.WorldId("cabinet."+kind,transform.parent):stateKey;
 bool initial;
 internal int Initial(bool legacy)=>legacy?PlayerPrefs.GetInt(stateKey,initial?1:0):initial?1:0;
 internal void RestoreState(int code){
  open=code!=0;amount=open?1:0;velocity=remaining=0;
  if(kind==Kind.Crank)transform.localRotation=rotation;
  Apply();
 }
 void Awake(){BindCabinet();rest=transform.localPosition;rotation=transform.localRotation;if(kind==Kind.Switch&&targetLight)open=targetLight.enabled;stateKey=BuildKey();initial=open;if(kind!=Kind.Pickup&&kind!=Kind.Crank&&PlayerPrefs.HasKey(stateKey))open=PlayerPrefs.GetInt(stateKey)!=0;amount=open?1:0;Apply();}
 string BuildKey(){
  if(kind==Kind.Lid&&houseId!=null)return "Colares.Arca."+gameObject.scene.name+"."+houseId;
  string path="";for(Transform t=transform;t;t=t.parent)path="/"+t.name+"["+t.GetSiblingIndex()+"]"+path;return "Colares.Prop139."+gameObject.scene.name+path;}
 void Apply(){
  // Positive yaw on a left-hand hinge swung the leaf through the shelves.
  if(kind==Kind.Door)transform.localRotation=rotation*Quaternion.Euler(0,-85*amount,0);
  if(kind==Kind.Lid)transform.localRotation=rotation*Quaternion.Euler(88*amount,0,0);
  if(kind==Kind.Drawer)transform.localPosition=rest+travel*amount;
  if(kind==Kind.Switch&&targetLight)targetLight.enabled=open;
  if(Indicator)Indicator.SetActive(open);
 }
 public void Toggle(){
  if(kind==Kind.Pickup)return;
  if(kind==Kind.Crank){
   if(Turning)return;
   remaining=1.85f;
   if(crankSound==AmbientSound130.Cue.Carretilha)TideCase160.Wind();
   AmbientSound130.Play(crankSound,AmbientSound130.Bus.Efeitos,transform.position,.56f,true);
   return;
  }
  open=!open;if(Campaign163.Active>=0)Campaign163.Request();else{PlayerPrefs.SetInt(stateKey,open?1:0);PlayerPrefs.Save();}
  if(kind==Kind.Lid){
   AmbientSound130.Play(open?AmbientSound130.Cue.Creak:AmbientSound130.Cue.Wood,AmbientSound130.Bus.Efeitos,transform.position,.385f,true,open?.91f:.79f);
   return;
  }
  InteractionFeedback1203.Play(transform.position,kind==Kind.Door?0:kind==Kind.Drawer?1:2);if(kind==Kind.Switch)Apply();}
 void Update(){
  if(kind==Kind.Crank){
   if(!Turning)return;
   remaining=Mathf.Max(0,remaining-Time.deltaTime);
   float cycles=crankSound==AmbientSound130.Cue.Costura?7:3;
   float spin=Mathf.SmoothStep(0,1,1-remaining/1.85f)*cycles;
   transform.localRotation=Turning?rotation*Quaternion.AngleAxis(-360*spin,Vector3.forward):rotation;
   return;
  }
  if(kind==Kind.Switch||kind==Kind.Pickup||amount==(open?1:0))return;
  amount=Mathf.SmoothDamp(amount,open?1f:0f,ref velocity,.18f,4f);
  if(Mathf.Abs((open?1:0)-amount)<.001f){amount=open?1:0;velocity=0;}
  Apply();}
}
}
