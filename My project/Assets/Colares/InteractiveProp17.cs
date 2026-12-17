using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class InteractiveProp17 : MonoBehaviour {
 public enum Kind { Door, Drawer, Switch, Pickup }
 public Kind kind;
 public Light targetLight;
 public string label="Interagir";
 public Vector3 travel=new Vector3(0,0,.35f);
 Vector3 rest;Quaternion rotation;bool open;float amount,velocity;
 void Awake(){rest=transform.localPosition;rotation=transform.localRotation;if(kind==Kind.Switch&&targetLight)open=targetLight.enabled;}
 public void Toggle(){open=!open;InteractionFeedback1203.Play(transform.position,kind==Kind.Door?0:kind==Kind.Drawer?1:2);if(kind==Kind.Switch&&targetLight)targetLight.enabled=open;}
 void Update(){amount=Mathf.SmoothDamp(amount,open?1f:0f,ref velocity,.18f,4f);float t=amount;if(kind==Kind.Door)transform.localRotation=rotation*Quaternion.Euler(0,85*t,0);if(kind==Kind.Drawer)transform.localPosition=rest+travel*t;}
}
}
