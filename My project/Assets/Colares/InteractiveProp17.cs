using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class InteractiveProp17 : MonoBehaviour {
 public enum Kind { Door, Drawer, Switch, Pickup }
 public Kind kind;
 public Light targetLight;
 public string label="Interagir";
 public Vector3 travel=new Vector3(0,0,.35f);
 Vector3 rest;Quaternion rotation;bool open;float amount;
 void Awake(){rest=transform.localPosition;rotation=transform.localRotation;if(kind==Kind.Switch&&targetLight)open=targetLight.enabled;}
 public void Toggle(){open=!open;if(kind==Kind.Switch&&targetLight)targetLight.enabled=open;}
 void Update(){amount=Mathf.MoveTowards(amount,open?1:0,Time.deltaTime*2.5f);float t=Mathf.SmoothStep(0,1,amount);if(kind==Kind.Door)transform.localRotation=rotation*Quaternion.Euler(0,85*t,0);if(kind==Kind.Drawer)transform.localPosition=rest+travel*t;}
}
}
