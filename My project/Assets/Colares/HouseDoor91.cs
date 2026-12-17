using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class HouseDoor91:MonoBehaviour {
 bool open; Quaternion rest; Camera cam;
 void Start(){rest=transform.localRotation;}
 void Update(){if(Time.timeScale<=0)return;if(!cam||!cam.isActiveAndEnabled)cam=Camera.main;var k=Keyboard.current;
 if(cam&&k!=null&&k.hKey.wasPressedThisFrame&&!VillageDialogue10.Speaking&&Physics.Raycast(cam.transform.position,cam.transform.forward,out RaycastHit hit,3f)&&hit.transform.IsChildOf(transform))open=!open;
 transform.localRotation=Quaternion.RotateTowards(transform.localRotation,rest*Quaternion.Euler(0,open?95:0,0),Time.deltaTime*130);}
}
}