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
  [Range(.03f,.4f)] public float sensitivity=.12f;
  public float walkSpeed=3,runSpeed=5,acceleration=12;
  [Range(0,1)] public float cameraMotion=.35f;
  Vector3 velocity,viewRest;float gait;
  Transform heldVisual;Light torch;
 Investigation11 investigation; StoryExpansion19 expansion; Menu16 menu; PhotoArchive45 photoArchive; Phenomena12 phenomena;
  void BuildView(){if(!view)return;viewRest=view.transform.localPosition;heldVisual=new GameObject("RC42 Flashlight model").transform;heldVisual.SetParent(view.transform,false);heldVisual.localPosition=new Vector3(.23f,-.23f,.48f);var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");if(!shader)return;var body=new Material(shader){color=new Color(.12f,.13f,.12f)};var skin=new Material(shader){color=new Color(.52f,.36f,.24f)};Part("Sleeve",new Vector3(.05f,-.12f,-.12f),new Vector3(.13f,.15f,.34f),body);Part("Hand",new Vector3(0,-.025f,0),new Vector3(.10f,.09f,.15f),skin);Part("Torch body",new Vector3(0,.035f,.05f),new Vector3(.075f,.075f,.22f),body);Part("Torch head",new Vector3(0,.035f,.17f),new Vector3(.11f,.11f,.065f),body);}
  void Part(string n,Vector3 p,Vector3 s,Material m){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(heldVisual,false);o.transform.localPosition=p;o.transform.localScale=s;var col=o.GetComponent<Collider>();col.enabled=false;Destroy(col);var rr=o.GetComponent<Renderer>();rr.sharedMaterial=m;rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
  void OnDisable(){if(view)view.transform.localPosition=viewRest;if(heldVisual)heldVisual.gameObject.SetActive(false);}
  void Start(){
   controller=GetComponent<CharacterController>();view=GetComponentInChildren<Camera>();
   BuildView();
   investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();menu=FindFirstObjectByType<Menu16>();phenomena=FindFirstObjectByType<Phenomena12>();
   if(view){var sys=FindFirstObjectByType<Interaction17>();if(sys)torch=sys.flashlight;if(!torch){var existing=view.transform.Find("RC17 Flashlight");if(existing)torch=existing.GetComponent<Light>();}if(!torch){var lamp=new GameObject("RC45 Flashlight");lamp.transform.SetParent(view.transform,false);lamp.transform.localPosition=new Vector3(.12f,-.08f,.15f);torch=lamp.AddComponent<Light>();torch.type=LightType.Spot;torch.range=28;torch.spotAngle=58;torch.intensity=4;torch.color=new Color(1,.92f,.76f);}if(sys)sys.flashlight=torch;torch.enabled=true;}
   if(view){var photos=GetComponent<PhotoArchive45>();if(!photos)photos=gameObject.AddComponent<PhotoArchive45>();photos.view=view;photoArchive=photos;}
   Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
   signal=GameObject.CreatePrimitive(PrimitiveType.Sphere);signal.name="Unexplained light";
   Destroy(signal.GetComponent<Collider>());signal.transform.localScale=Vector3.one*.7f;
   var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
   if(shader!=null){var m=new Material(shader);m.color=AmazonPalette.Signal;
   m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",AmazonPalette.SignalEmission*3);signal.GetComponent<Renderer>().material=m;}
   signal.SetActive(false);
  }
  void Update(){
   var k=Keyboard.current; var mouse=Mouse.current; if(k==null||Time.timeScale<=0)return;
   if(VillageDialogue10.Speaking||(investigation&&investigation.JournalOpen)||(expansion&&expansion.JournalOpen)||(photoArchive&&photoArchive.AlbumOpen)){velocity=Vector3.zero;return;}
   if(torch&&k.lKey.wasPressedThisFrame)torch.enabled=!torch.enabled;
   if(heldVisual)heldVisual.gameObject.SetActive(torch&&torch.enabled);
   bool externalMenu=menu!=null;
   if(!externalMenu&&k.escapeKey.wasPressedThisFrame){paused=!paused;Cursor.lockState=paused?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=paused;}
   if(paused)return;
   if(k.jKey.wasPressedThisFrame)diary=!diary;
   Vector2 d=(mouse!=null?mouse.delta.ReadValue():Vector2.zero)*sensitivity;
   transform.Rotate(0,d.x,0);
   pitch=Mathf.Clamp(pitch-d.y,-85,85);
   if(view!=null)view.transform.localRotation=Quaternion.Euler(pitch,0,0);
   Vector2 input=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
   Vector3 move=(transform.right*input.x+transform.forward*input.y).normalized*(k.leftShiftKey.isPressed?runSpeed:walkSpeed);
   velocity=Vector3.MoveTowards(velocity,move,acceleration*Time.deltaTime);
   float motion=controller.isGrounded?Mathf.Clamp01(velocity.magnitude/Mathf.Max(.1f,walkSpeed)):0;
   gait+=Time.deltaTime*velocity.magnitude*3;
   if(view)view.transform.localPosition=Vector3.Lerp(view.transform.localPosition,viewRest+new Vector3(Mathf.Sin(gait)*.018f,Mathf.Sin(gait*2)*.025f,0)*motion*cameraMotion,Time.deltaTime*12);
   if(heldVisual)heldVisual.localPosition=new Vector3(.23f+Mathf.Sin(gait)*.012f*motion,-.23f+Mathf.Cos(gait*2)*.014f*motion,.48f);
   if(controller.isGrounded && vertical<0)vertical=-2;
   vertical+=Physics.gravity.y*Time.deltaTime;
   controller.Move((velocity+Vector3.up*vertical)*Time.deltaTime);
   elapsed+=Time.deltaTime;
   if(!phenomena&&elapsed>20){signal.SetActive(true);signal.transform.position=new Vector3(-43+Mathf.Sin(elapsed*.25f)*8,12+Mathf.Sin(elapsed*.6f)*2,18);}
   if(k.eKey.wasPressedThisFrame && Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7)found=true;
  }
  void OnGUI(){
   if(Time.timeScale<=0||!view||!view.enabled||(investigation&&investigation.JournalOpen)||(expansion&&expansion.JournalOpen)||(photoArchive&&photoArchive.AlbumOpen))return;
   if(!VillageDialogue10.Speaking&&!diary){var old=GUI.color;GUI.color=new Color(.9f,.88f,.78f,.8f);GUI.DrawTexture(new Rect(Screen.width*.5f-1,Screen.height*.5f-1,2,2),Texture2D.whiteTexture);GUI.color=old;}
   GUI.Label(new Rect(20,Screen.height-34,600,28),"L: Lanterna | P: Fotografar | O: Álbum");
   if(!investigation)GUI.Label(new Rect(20,48,700,28),found?"Registro coletado. Observe o céu.":"Objetivo: investigue o cais. J: diário");
   if(Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7&&!found)GUI.Label(new Rect(20,76,500,30),"E: registrar relato do cais");
   if(diary){GUI.Box(new Rect(20,110,400,150),"Diário de Miguel");GUI.Label(new Rect(35,145,370,90),found?"Moradores relatam luzes incomuns sobre o rio.\nPreciso observar e documentar.":"Cheguei à vila. Vou começar pelo cais.");}
   if(paused){GUI.Box(new Rect(Screen.width/2-120,Screen.height/2-55,240,110),"Pausado");if(GUI.Button(new Rect(Screen.width/2-90,Screen.height/2,180,35),"Continuar")){paused=false;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}}
  }
 }
}