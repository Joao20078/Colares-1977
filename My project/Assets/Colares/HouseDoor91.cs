using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class HouseDoor91:MonoBehaviour {
 bool open; Quaternion rest; Camera cam;
 void Start(){rest=transform.localRotation;}
 void Update(){if(Time.timeScale<=0)return;cam=InteractionFocus120.View();var k=Keyboard.current;
 if(cam&&k!=null&&(k.hKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame)&&InteractionFocus120.Target()==this)open=!open;
 transform.localRotation=Quaternion.RotateTowards(transform.localRotation,rest*Quaternion.Euler(0,open?95:0,0),Time.deltaTime*130);}
 void OnGUI(){if(InteractionFocus120.Target()!=this||VillageDialogue10.Speaking)return;GUI.Label(new Rect(Screen.width/2-110,Screen.height*.65f,260,30),open?"[E / H] Fechar porta":"[E / H] Abrir porta");}
}
}