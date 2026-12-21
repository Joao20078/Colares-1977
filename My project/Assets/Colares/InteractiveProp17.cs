using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class InteractiveProp17 : MonoBehaviour {
 public enum Kind { Door, Drawer, Switch, Pickup }
 public Kind kind;
 public Light targetLight;
 public string label="Interagir";
 public Vector3 travel=new Vector3(0,0,.35f);
 Vector3 rest;Quaternion rotation;bool open;float amount,velocity; string stateKey; public bool IsOpen=>open; public string ActionLabel=>kind switch{
  Kind.Drawer=>open?"Fechar gaveta":"Abrir gaveta",
  Kind.Door=>open?"Fechar armário":"Abrir armário",
  Kind.Switch=>(open?"Desligar • ":"Ligar • ")+label,
  _=>label
 };
 void Awake(){rest=transform.localPosition;rotation=transform.localRotation;if(kind==Kind.Switch&&targetLight)open=targetLight.enabled;stateKey=BuildKey();if(kind!=Kind.Pickup&&PlayerPrefs.HasKey(stateKey))open=PlayerPrefs.GetInt(stateKey)!=0;amount=open?1:0;Apply();} string BuildKey(){string path="";for(Transform t=transform;t;t=t.parent)path="/"+t.name+"["+t.GetSiblingIndex()+"]"+path;return "Colares.Prop139."+gameObject.scene.name+path;} void Apply(){if(kind==Kind.Door)transform.localRotation=rotation*Quaternion.Euler(0,85*amount,0);if(kind==Kind.Drawer)transform.localPosition=rest+travel*amount;if(kind==Kind.Switch&&targetLight)targetLight.enabled=open;}
 public void Toggle(){if(kind==Kind.Pickup)return;open=!open;PlayerPrefs.SetInt(stateKey,open?1:0);PlayerPrefs.Save();InteractionFeedback1203.Play(transform.position,kind==Kind.Door?0:kind==Kind.Drawer?1:2);if(kind==Kind.Switch&&targetLight)targetLight.enabled=open;}
 void Update(){amount=Mathf.SmoothDamp(amount,open?1f:0f,ref velocity,.18f,4f);if(kind==Kind.Door||kind==Kind.Drawer)Apply();}
}
}
