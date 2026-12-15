using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
[RequireComponent(typeof(CharacterController))]
public sealed class FoundationPlayer : MonoBehaviour {
 CharacterController controller; Camera view; float pitch, vertical; bool paused, diary, found; float elapsed; GameObject signal;
 void Start(){
 controller=GetComponent<CharacterController>();view=GetComponentInChildren<Camera>();
 Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
 signal=GameObject.CreatePrimitive(PrimitiveType.Sphere);signal.name="Unexplained light";
 Destroy(signal.GetComponent<Collider>());signal.transform.localScale=Vector3.one*.7f;
 var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=new Color(.2f,.8f,1);
 m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",new Color(.3f,1,1)*3);signal.GetComponent<Renderer>().material=m;
 signal.SetActive(false);
 }
 void Update(){
 var k=Keyboard.current;var mouse=Mouse.current;if(k==null)return;
 if(k.escapeKey.wasPressedThisFrame){paused=!paused;Cursor.lockState=paused?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=paused;}
 if(paused)return;
 if(k.jKey.wasPressedThisFrame)diary=!diary;
 if(mouse!=null){Vector2 d=mouse.delta.ReadValue()*.12f;transform.Rotate(0,d.x,0);pitch=Mathf.Clamp(pitch-d.y,-85,85);view.transform.localRotation=Quaternion.Euler(pitch,0,0);}
 Vector2 input=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
 Vector3 move=(transform.right*input.x+transform.forward*input.y).normalized*(k.leftShiftKey.isPressed?5:3);
 if(controller.isGrounded && vertical<0)vertical=-2;vertical+=Physics.gravity.y*Time.deltaTime;
 controller.Move((move+Vector3.up*vertical)*Time.deltaTime);
 elapsed+=Time.deltaTime;
 if(elapsed>20){signal.SetActive(true);signal.transform.position=new Vector3(-43+Mathf.Sin(elapsed*.25f)*8,12+Mathf.Sin(elapsed*.6f)*2,18);}
 if(k.eKey.wasPressedThisFrame && Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7)found=true;
 }
 void OnGUI(){
 GUI.Label(new Rect(20,20,600,28),"COLARES | 1977   •   RC01.0");
 GUI.Label(new Rect(20,48,700,28),found?"Registro coletado. Observe o céu.":"Objetivo: investigue o cais. J: diário");
 if(Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7&&!found)GUI.Label(new Rect(20,76,500,30),"E: registrar relato do cais");
 if(diary){GUI.Box(new Rect(20,110,400,150),"Diário de Miguel");GUI.Label(new Rect(35,145,370,90),found?"Moradores relatam luzes incomuns sobre o rio.\nPreciso observar e documentar.":"Cheguei à vila. Vou começar pelo cais.");}
 if(paused){GUI.Box(new Rect(Screen.width/2-120,Screen.height/2-55,240,110),"Pausado");if(GUI.Button(new Rect(Screen.width/2-90,Screen.height/2,180,35),"Continuar")){paused=false;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}}
 }
}
}
