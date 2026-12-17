using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace Colares {
 public static class AmazonPalette {
  public static readonly Color Soil=Hex("#353C2C"),Path=Hex("#706047"),Wood=Hex("#58412D"),WoodLight=Hex("#8A6A46"),WoodDark=Hex("#2E261F");
  public static readonly Color Roof=Hex("#4E5A5C"),Wall=Hex("#B5AA8D"),LeafDark=Hex("#153B2A"),Leaf=Hex("#2F6540"),LeafLight=Hex("#5D8247");
  public static readonly Color River=Hex("#173B3C"),Fog=Hex("#243D43"),Moon=Hex("#AFC5D8"),Lamp=Hex("#FFB45C"),Shadow=Hex("#111E25");
  public static readonly Color Sky=Hex("#101D29"),Equator=Hex("#34464B"),Ground=Hex("#171D16"),Signal=Hex("#43C5D4"),SignalEmission=Hex("#5FF4F2");
  static Color Hex(string value){ColorUtility.TryParseHtmlString(value,out var color);return color;}
 }

 [RequireComponent(typeof(CharacterController))]
 public sealed class FoundationPlayer : MonoBehaviour {
  CharacterController controller; Camera view; float pitch, vertical; bool paused, diary, found; float elapsed; GameObject signal;
  void Start(){
   controller=GetComponent<CharacterController>();view=GetComponentInChildren<Camera>();
   Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
   signal=GameObject.CreatePrimitive(PrimitiveType.Sphere);signal.name="Unexplained light";
   Destroy(signal.GetComponent<Collider>());signal.transform.localScale=Vector3.one*.7f;
   var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
   if(shader!=null){var m=new Material(shader);m.color=AmazonPalette.Signal;
   m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",AmazonPalette.SignalEmission*3);signal.GetComponent<Renderer>().material=m;}
   signal.SetActive(false);
  }
  void Update(){
   var k=Keyboard.current; var mouse=Mouse.current; if(k==null)return;
   if(k.escapeKey.wasPressedThisFrame){paused=!paused;Cursor.lockState=paused?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=paused;}
   if(paused)return;
   if(k.jKey.wasPressedThisFrame)diary=!diary;
   Vector2 d=(mouse!=null?mouse.delta.ReadValue():Vector2.zero)*0.12f;
   transform.Rotate(0,d.x,0);
   pitch=Mathf.Clamp(pitch-d.y,-85,85);
   if(view!=null)view.transform.localRotation=Quaternion.Euler(pitch,0,0);
   Vector2 input=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
   Vector3 move=(transform.right*input.x+transform.forward*input.y).normalized*(k.leftShiftKey.isPressed?5:3);
   if(controller.isGrounded && vertical<0)vertical=-2;
   vertical+=Physics.gravity.y*Time.deltaTime;
   controller.Move((move+Vector3.up*vertical)*Time.deltaTime);
   elapsed+=Time.deltaTime;
   if(elapsed>20){signal.SetActive(true);signal.transform.position=new Vector3(-43+Mathf.Sin(elapsed*.25f)*8,12+Mathf.Sin(elapsed*.6f)*2,18);}
   if(k.eKey.wasPressedThisFrame && Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7)found=true;
  }
  void OnGUI(){
   GUI.Label(new Rect(20,20,600,28),"COLARES | 1977   •   RC02.1");
   GUI.Label(new Rect(20,48,700,28),found?"Registro coletado. Observe o céu.":"Objetivo: investigue o cais. J: diário");
   if(Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7&&!found)GUI.Label(new Rect(20,76,500,30),"E: registrar relato do cais");
   if(diary){GUI.Box(new Rect(20,110,400,150),"Diário de Miguel");GUI.Label(new Rect(35,145,370,90),found?"Moradores relatam luzes incomuns sobre o rio.\nPreciso observar e documentar.":"Cheguei à vila. Vou começar pelo cais.");}
   if(paused){GUI.Box(new Rect(Screen.width/2-120,Screen.height/2-55,240,110),"Pausado");if(GUI.Button(new Rect(Screen.width/2-90,Screen.height/2,180,35),"Continuar")){paused=false;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}}
  }
 }
}