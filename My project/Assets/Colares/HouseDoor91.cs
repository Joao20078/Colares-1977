using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class HouseDoor91:MonoBehaviour {
 bool open; float amount,velocity; Quaternion rest; Camera cam;
 void Start(){rest=transform.localRotation;}
 void Update(){if(Time.timeScale<=0)return;cam=InteractionFocus120.View();var k=Keyboard.current;
 if(cam&&k!=null&&(k.hKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame)&&InteractionFocus120.Target()==this){open=!open;InteractionFeedback1203.Play(transform.position,0);}
 amount=Mathf.SmoothDamp(amount,open?1f:0f,ref velocity,.22f,3f);transform.localRotation=rest*Quaternion.Euler(0,95f*amount,0);}
 void OnGUI(){if(InteractionFocus120.Target()!=this||VillageDialogue10.Speaking)return;GUI.Label(new Rect(Screen.width/2-110,Screen.height*.65f,260,30),open?"[E / H] Fechar porta":"[E / H] Abrir porta");}
}
}