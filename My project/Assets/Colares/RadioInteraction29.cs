using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class RadioInteraction29:MonoBehaviour {
 RadioBroadcast29 nearby;
 void Update(){nearby=null;if(Time.timeScale<=0)return;var cam=Camera.main;if(!cam)return;float best=3;
 foreach(var radio in FindObjectsByType<RadioBroadcast29>(FindObjectsSortMode.None)){Vector3 d=radio.transform.position-cam.transform.position;if(d.magnitude<best&&Vector3.Dot(cam.transform.forward,d.normalized)>.65f){best=d.magnitude;nearby=radio;}}
 var k=Keyboard.current;if(k==null||!nearby)return;if(k.rKey.wasPressedThisFrame)nearby.Toggle();if(k.tKey.wasPressedThisFrame)nearby.Next();}
 void OnGUI(){if(nearby&&Time.timeScale>0)GUI.Label(new Rect(Screen.width/2-170,Screen.height*.72f,340,30),nearby.Powered?"R - Desligar radio | T - Sintonizar":"R - Ligar radio");}
}
}