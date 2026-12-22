using UnityEngine;
using UnityEngine.SceneManagement;
using static Colares.Controls159;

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
  Vector3 islandSafePosition; bool islandSafeValid; float islandSafeAt; float islandRecoveryUntil;
  CharacterController controller; Camera view; float pitch, vertical; bool paused, diary, found; float elapsed; GameObject signal;
  [Range(.03f,.4f)] public float sensitivity=.12f;
  public float walkSpeed=3,runSpeed=5,acceleration=12;
  [Range(0,1)] public float cameraMotion=.35f;
  Vector3 velocity,viewRest;float gait; float stamina=1,recoveryDelay; bool exhausted; public float Stamina=>stamina;
  [SerializeField] Transform fieldLamp,lampSlider,lampLoop;
  float clearance,loopPhase,loopVelocity,wallDistance=4;
  Transform heldVisual,cameraVisual;Light torch;
  internal Light HandLight=>torch;
 float equip,photoEquip;Vector2 sway; float reach;int actionFrame=-1; Transform reachVisual; float equipVelocity,photoVelocity;
 bool runLatched;
  float sprintBlend,landingDip,shutterKick; float strideBlend,breathPhase,torchProbeTime; readonly RaycastHit[] torchHits=new RaycastHit[24]; float torchTarget=18; bool previousGrounded=true; Vector3 torchRest;
 readonly System.Collections.Generic.List<Material> equipmentMaterials=new System.Collections.Generic.List<Material>();
 Investigation11 investigation; StoryExpansion19 expansion; Menu16 menu; PhotoArchive45 photoArchive; Phenomena12 phenomena;
  Material EquipmentMaterial(Shader shader,Color color){var m=new Material(shader){color=color};equipmentMaterials.Add(m);return m;}
  void BuildView(){if(!view)return;viewRest=view.transform.localPosition;var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");if(!shader)return;
  var body=EquipmentMaterial(shader,new Color(.12f,.13f,.12f));var skin=EquipmentMaterial(shader,new Color(.52f,.36f,.24f));var metal=EquipmentMaterial(shader,new Color(.36f,.37f,.34f));var glass=EquipmentMaterial(shader,new Color(.12f,.22f,.25f));var sleeve=EquipmentMaterial(shader,new Color(.31f,.27f,.19f));
  if(fieldLamp){heldVisual=fieldLamp;view.nearClipPlane=Mathf.Min(view.nearClipPlane,.068f);}
  else{
   // Scenes saved before the new model still work with the original equipment.
  heldVisual=new GameObject("RC53 Flashlight").transform;heldVisual.SetParent(view.transform,false);heldVisual.localPosition=new Vector3(.23f,-.65f,.48f);
  Part(heldVisual,"Sleeve",PrimitiveType.Capsule,new Vector3(.05f,-.12f,-.12f),new Vector3(.12f,.17f,.12f),sleeve,90);BuildHand(heldVisual,new Vector3(0,-.025f,0),1,skin);
  Part(heldVisual,"Torch barrel",PrimitiveType.Cylinder,new Vector3(0,.035f,.05f),new Vector3(.075f,.11f,.075f),body,90);Part(heldVisual,"Torch bezel",PrimitiveType.Cylinder,new Vector3(0,.035f,.17f),new Vector3(.115f,.035f,.115f),metal,90);Part(heldVisual,"Lens",PrimitiveType.Cylinder,new Vector3(0,.035f,.208f),new Vector3(.09f,.006f,.09f),glass,90);
  }
  BuildReporterKit();
  }
  Transform advanceLever,fingers,etching;
  internal static bool Reaching {get;private set;}
  void BuildReporterKit(){
   var models=Resources.LoadAll<Mesh>("Reportagem165");
   var field=Shader.Find("Colares/Equipamento157");
   if(!field||models.Length!=7){Debug.LogError("Colares / Reportagem165");return;}
   var material=EquipmentMaterial(field,Color.white);
   material.SetFloat("_VertexPaint",1);material.SetFloat("_Polish",.042f);
   Transform Mount(string label,Transform parent,Vector3 at=default){
    var mesh=System.Array.Find(models,m=>m.name==label);
    var go=new GameObject(label);
    go.transform.SetParent(parent,false);go.transform.localPosition=at;
    go.AddComponent<MeshFilter>().sharedMesh=mesh;
    var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
    renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    return go.transform;
   }
   cameraVisual=Mount("Reportagem165",view.transform);
   advanceLever=Mount("Avanço",cameraVisual,new(.076f,.084f,.003f));
   reachVisual=Mount("Pulso",view.transform);
   fingers=Mount("Falanges",reachVisual,new(0,.004f,.058f));
   if(fieldLamp)etching=Mount("Gravação",fieldLamp);
   reachVisual.gameObject.SetActive(false);cameraVisual.gameObject.SetActive(false);
  }
  void BuildHand(Transform root,Vector3 p,int side,Material skin){Part(root,"Palm",PrimitiveType.Sphere,p,new Vector3(.085f,.065f,.115f),skin);for(int i=0;i<4;i++){var q=p+new Vector3((i-1.5f)*.019f,-.008f,.055f);Part(root,"Finger "+i,PrimitiveType.Capsule,q,new Vector3(.018f,.035f-(i==3?.006f:0),.018f),skin,75);Part(root,"Finger tip "+i,PrimitiveType.Sphere,q+new Vector3(0,.013f,.025f),new Vector3(.018f,.022f,.025f),skin);}Part(root,"Thumb",PrimitiveType.Capsule,p+new Vector3(side*.043f,.018f,.008f),new Vector3(.026f,.042f,.026f),skin,35);}
  void Part(Transform root,string n,PrimitiveType type,Vector3 p,Vector3 s,Material m,float angle=0){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(root,false);o.transform.localPosition=p;o.transform.localScale=s;o.transform.localRotation=Quaternion.Euler(angle,0,0);var col=o.GetComponent<Collider>();col.enabled=false;Destroy(col);var rr=o.GetComponent<Renderer>();rr.sharedMaterial=m;rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
  Texture2D reflector;
  static readonly int Beam=Shader.PropertyToID("_ColaresBeam");
  static readonly int BeamTarget=Shader.PropertyToID("_BeamTarget");
  void LateUpdate(){
   // Capture runs at end of frame, after both Update methods regardless of script order.
   if(photoArchive&&photoArchive.Capturing){
    if(cameraVisual)cameraVisual.gameObject.SetActive(false);
    if(heldVisual)heldVisual.gameObject.SetActive(false);
    if(reachVisual)reachVisual.gameObject.SetActive(false);
   }
   if(!torch||!torch.isActiveAndEnabled||!heldVisual||!heldVisual.gameObject.activeInHierarchy||!view||!view.isActiveAndEnabled){
    Shader.SetGlobalVector(Beam,Vector4.zero);return;
   }
   var lens=heldVisual.position+heldVisual.forward*.176f;
   var to=view.transform.position+torch.transform.forward*Mathf.Min(wallDistance,3.5f);
   float energy=Mathf.Clamp01(torch.intensity/51)*Mathf.Clamp01(equip);
   Shader.SetGlobalVector(Beam,new Vector4(lens.x,lens.y,lens.z,energy));
   Shader.SetGlobalVector(BeamTarget,new Vector4(to.x,to.y,to.z,wallDistance));
  }
  // Point-sampled lens pattern with a softened central spot and worn outer reflector.
  static Texture2D Lens(){
   const int n=96;
   var lens=new Texture2D(n,n,TextureFormat.RGBA32,false,true){
    name="Refletor de pilha",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
   var pixels=new Color32[n*n];
   for(int y=0;y<n;y++)for(int x=0;x<n;x++){
    float dx=(x+.5f)*2/n-1,dy=(y+.5f)*2/n-1;
    float angle=Mathf.Atan2(dy,dx);
    float r=Mathf.Sqrt(dx*dx+dy*dy)+.009f*Mathf.Sin(angle*7);
    float rim=Mathf.Exp(-Mathf.Pow((r-.53f)*21,2));
    float hot=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.17f,.51f,r));
    float k=(.36f+.64f*hot+.19f*rim)*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.72f,1,r)));
    pixels[y*n+x]=new Color(k,k,k,1);
   }
   lens.SetPixels32(pixels);lens.Apply(false,false);
   return lens;
  }
  void OnDestroy(){if(etching)Destroy(etching.gameObject);if(reflector)Destroy(reflector);foreach(var m in equipmentMaterials)if(m)Destroy(m);if(heldVisual&&!fieldLamp)Destroy(heldVisual.gameObject);if(cameraVisual)Destroy(cameraVisual.gameObject);if(reachVisual)Destroy(reachVisual.gameObject);}
  void OnDisable(){Reaching=false;runLatched=false;Shader.SetGlobalVector(Beam,Vector4.zero);if(view)view.transform.localPosition=viewRest;if(heldVisual)heldVisual.gameObject.SetActive(false);if(cameraVisual)cameraVisual.gameObject.SetActive(false);if(reachVisual)reachVisual.gameObject.SetActive(false);}
  Vector3 arrival;
  Quaternion arrivalRotation;
  public void ReturnToArrival(){
   if(!controller)return;
   bool wasEnabled=controller.enabled;
   controller.enabled=false;
   transform.SetPositionAndRotation(arrival,arrivalRotation);
   velocity=Vector3.zero;
   vertical=pitch=0;
   if(view)view.transform.localRotation=Quaternion.identity;
   if(torch)torch.enabled=true;
   controller.enabled=wasEnabled;
  }
  void Start(){
   arrival=transform.position;
   arrivalRotation=transform.rotation;
   controller=GetComponent<CharacterController>();view=GetComponentInChildren<Camera>();
   BuildView();
   investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();menu=FindFirstObjectByType<Menu16>();phenomena=FindFirstObjectByType<Phenomena12>();
   if(view){var sys=FindFirstObjectByType<Interaction17>();if(sys)torch=sys.flashlight;if(!torch){var existing=view.transform.Find("RC17 Flashlight");if(existing)torch=existing.GetComponent<Light>();}if(!torch){var lamp=new GameObject("RC45 Flashlight");lamp.transform.SetParent(view.transform,false);lamp.transform.localPosition=new Vector3(.12f,-.08f,.15f);torch=lamp.AddComponent<Light>();torch.type=LightType.Spot;torch.range=28;torch.spotAngle=58;torch.intensity=4;torch.color=new Color(1,.92f,.76f);}if(sys)sys.flashlight=torch;torch.transform.SetParent(view.transform,false);torch.transform.localPosition=new Vector3(0,0,.08f);torch.transform.localRotation=Quaternion.identity;torch.type=LightType.Spot;torch.range=39;if(!torch.cookie){reflector=Lens();torch.cookie=reflector;}torch.spotAngle=55;torch.innerSpotAngle=25;torch.intensity=15;torch.useColorTemperature=false;torch.color=new Color(1,.86f,.68f);torch.shadows=LightShadows.Soft;torch.shadowStrength=.74f;torch.shadowNormalBias=.26f;torch.shadowBias=.035f;torch.cullingMask=~0;torch.renderingLayerMask=-1;torch.renderMode=LightRenderMode.ForcePixel;torch.enabled=true;torchRest=torch.transform.localPosition;}
   if(view){var photos=GetComponent<PhotoArchive45>();if(!photos)photos=gameObject.AddComponent<PhotoArchive45>();photos.view=view;photoArchive=photos;}
   Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
   signal=GameObject.CreatePrimitive(PrimitiveType.Sphere);signal.name="Unexplained light";
   Destroy(signal.GetComponent<Collider>());signal.transform.localScale=Vector3.one*.7f;
   var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
   if(shader!=null){var m=new Material(shader);m.color=AmazonPalette.Signal;
   m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",AmazonPalette.SignalEmission*3);signal.GetComponent<Renderer>().material=m;}
   signal.SetActive(false);
  }
  public void SaveCheckpoint(){
   if(Campaign163.Active>=0)Campaign163.Request();else WriteCheckpoint("Colares.Checkpoint");
  }
  internal bool CanCheckpoint=>isActiveAndEnabled&&controller&&controller.enabled&&controller.isGrounded&&
   view&&view.enabled&&transform.position.y> -1.5f&&float.IsFinite(transform.position.sqrMagnitude)&&Time.unscaledTime>=islandRecoveryUntil;
  internal void CaptureLocation(Campaign163.Record save){
   save.scene=gameObject.scene.name;save.position=transform.position;save.location=Campaign163.Region(save.position);
   save.yaw=transform.eulerAngles.y;save.pitch=pitch;save.flashlight=torch&&torch.enabled;
  }
  bool TryFoot(Vector3 point,Quaternion facing){
    if(!float.IsFinite(point.sqrMagnitude)||point.y< -2||point.y>10||Mathf.Abs(point.x)>340||Mathf.Abs(point.z)>320)return false;
    if(!Physics.Raycast(point+Vector3.up*.36f,Vector3.down,out var ground,.96f,~0,QueryTriggerInteraction.Ignore)||
       Submerged(ground)||ground.normal.y<.67f||ground.rigidbody||ground.collider.GetComponentInParent<VillageResident10>())return false;
    // A saved foot can sit slightly below a newly imported floor. Never jump to a roof.
    point.y=ground.point.y+controller.height*.5f-controller.center.y+.038f;
    var center=point+facing*controller.center;
    float radius=controller.radius;
    float half=Mathf.Max(0,controller.height*.5f-radius);
    if(Physics.CheckCapsule(center-Vector3.up*half,center+Vector3.up*half,radius,~0,QueryTriggerInteraction.Ignore))return false;
    transform.SetPositionAndRotation(point,facing);
    islandSafePosition=point;islandSafeValid=true;
    return true;
   }
  static bool Submerged(RaycastHit hit){
   if(!hit.collider||hit.point.y>-.12f)return false;
   return hit.collider.name is "River" or "Creek bed" or "Horizon ground";
  }
  bool Footing(Vector3 point){
   if(!Physics.Raycast(point+Vector3.up*.31f,Vector3.down,out var hit,1.32f,~0,QueryTriggerInteraction.Ignore))return false;
   return !Submerged(hit);
  }
  void GuardShore(){
   if(!controller.isGrounded||velocity.sqrMagnitude<.001f)return;
   var foot=controller.bounds.center-Vector3.up*controller.bounds.extents.y;
   // Stay clear of unsupported edges. Slide along the bank instead of stopping on a diagonal.
   float reach=controller.radius*.58f+velocity.magnitude*Time.deltaTime;
   if(Footing(foot+velocity.normalized*reach))return;
   bool alongX=Mathf.Abs(velocity.x)>.001f&&Footing(foot+Vector3.right*(Mathf.Sign(velocity.x)*reach));
   bool alongZ=Mathf.Abs(velocity.z)>.001f&&Footing(foot+Vector3.forward*(Mathf.Sign(velocity.z)*reach));
   if(alongX&&(!alongZ||Mathf.Abs(velocity.x)>Mathf.Abs(velocity.z)))velocity.z=0;
   else if(alongZ)velocity.x=0;
   else velocity=Vector3.zero;
  }
  void KeepAnchor(){
   bool drowning=false;
   if(controller.isGrounded&&Time.time>=islandSafeAt){
    islandSafeAt=Time.time+.24f;
    Vector3 foot=controller.bounds.center-Vector3.up*controller.bounds.extents.y;
    if(Physics.Raycast(foot+Vector3.up*.15f,Vector3.down,out var hit,.65f,~0,QueryTriggerInteraction.Ignore)){
     drowning=Submerged(hit);
     if(!drowning&&hit.normal.y>.69f&&!hit.rigidbody&&!hit.collider.GetComponentInParent<VillageResident10>()){
      islandSafePosition=transform.position;islandSafeValid=true;
     }
    }
   }
   if(!drowning&&transform.position.y>=-1.82f)return;
   controller.enabled=false;
   try{
    Quaternion facing=transform.rotation;
    bool placed=islandSafeValid&&TryFoot(islandSafePosition,facing);
    for(int i=0;!placed&&i<8&&islandSafeValid;i++)
     placed=TryFoot(islandSafePosition+Quaternion.Euler(0,45*i,0)*Vector3.forward*.88f,facing);
    for(int i=0;!placed&&i<18;i++)placed=TryFoot(arrival+Vector3.forward*(i*.71f),arrivalRotation);
    if(!placed)transform.SetPositionAndRotation(arrival+Vector3.up*.12f,arrivalRotation);
    vertical=0;velocity=Vector3.zero;runLatched=false;
    islandSafeAt=0;islandRecoveryUntil=Time.unscaledTime+1.7f;
   }finally{controller.enabled=true;}
  }
  internal bool RestoreLocation(Campaign163.Record save){
   bool legacy=save!=null&&gameObject.scene.name=="Colares_RC149"&&
    save.scene is "Colares_RC1472" or "Colares_RC148" or "Colares_RC1481" or "Colares_RC1482" or "Colares_RC1483";
   bool same=save!=null&&(save.scene==gameObject.scene.name||legacy);
   float yaw=same&&float.IsFinite(save.yaw)?save.yaw:arrivalRotation.eulerAngles.y;
   var facing=Quaternion.Euler(0,yaw,0);
   bool Place(Vector3 point)=>TryFoot(point,facing);
   bool enabledBefore=controller.enabled;
   controller.enabled=false;Physics.SyncTransforms();
   try{
    bool ok=same&&Place(save.position);
    for(int i=0;same&&!ok&&i<16;i++){
     var delta=Quaternion.Euler(0,i*45,0)*Vector3.forward*(i<8?.63f:1.28f);
     ok=Place(save.position+delta);
    }
    if(!ok){
     facing=arrivalRotation;
     for(int i=0;i<18&&!ok;i++)ok=Place(arrival+Vector3.forward*(i*.71f));
    }
    if(!ok)return false;
    vertical=0;velocity=Vector3.zero;islandRecoveryUntil=0;
    pitch=same&&float.IsFinite(save.pitch)?Mathf.Clamp(save.pitch,-85,85):0;
    if(view)view.transform.localRotation=Quaternion.Euler(pitch,0,0);
    if(torch)torch.enabled=save==null||save.flashlight;
    return true;
   }finally{controller.enabled=enabledBefore;}
  }
  void WriteCheckpoint(string prefix){if(!controller||!controller.isGrounded||!view)return;var p=transform.position;PlayerPrefs.SetString(prefix+"Scene",SceneManager.GetActiveScene().name);PlayerPrefs.SetFloat(prefix+"X",p.x);PlayerPrefs.SetFloat(prefix+"Y",p.y);PlayerPrefs.SetFloat(prefix+"Z",p.z);PlayerPrefs.SetFloat(prefix+"Yaw",transform.eulerAngles.y);PlayerPrefs.SetFloat(prefix+"Pitch",pitch);PlayerPrefs.SetInt(prefix+"Torch",torch&&torch.enabled?1:0);PlayerPrefs.Save();}
  public void RestoreCheckpoint()=>ReadCheckpoint("Colares.Checkpoint");
  void ReadCheckpoint(string prefix){
   if(!controller)return;
   string scene=SceneManager.GetActiveScene().name;
   string saved=PlayerPrefs.GetString(prefix+"Scene","");
   bool previousVillage=scene=="Colares_RC149" &&
    (saved=="Colares_RC1472"||saved=="Colares_RC148"||saved=="Colares_RC1481"||
     saved=="Colares_RC1482"||saved=="Colares_RC1483");
   if(scene!=saved&&!previousVillage)return;
   var p=new Vector3(PlayerPrefs.GetFloat(prefix+"X"),PlayerPrefs.GetFloat(prefix+"Y"),PlayerPrefs.GetFloat(prefix+"Z"));
   if(float.IsNaN(p.sqrMagnitude)||float.IsInfinity(p.sqrMagnitude))return;
   float yaw=PlayerPrefs.GetFloat(prefix+"Yaw");
   var rotation=Quaternion.Euler(0,yaw,0);
   controller.enabled=false;
   try{
    if(!Physics.Raycast(p+Vector3.up*.45f,Vector3.down,out var ground,1.1f,~0,QueryTriggerInteraction.Ignore)||ground.normal.y<.6f)return;
    var center=p+rotation*controller.center;
    float radius=Mathf.Max(.05f,controller.radius-.04f);
    float offset=Mathf.Max(0,controller.height*.5f-controller.radius-.03f);
    if(Physics.CheckCapsule(center-Vector3.up*offset,center+Vector3.up*offset,radius,~0,QueryTriggerInteraction.Ignore))return;
    transform.SetPositionAndRotation(p,rotation);
    pitch=Mathf.Clamp(PlayerPrefs.GetFloat(prefix+"Pitch"),-85,85);
    if(view)view.transform.localRotation=Quaternion.Euler(pitch,0,0);
    if(torch)torch.enabled=PlayerPrefs.GetInt(prefix+"Torch",1)!=0;
    velocity=Vector3.zero;vertical=0;
   }finally{controller.enabled=true;}
  }
  void Update(){
   if(Time.timeScale<=0){runLatched=false;return;}
   if(VillageDialogue10.Speaking&&torch)torch.intensity=Mathf.Min(torch.intensity,1.5f);
   if(FieldArchive134.IsOpen||FieldArchive134.ClosedFrame==Time.frameCount||Locations1213.IsOpen||Locations1213.ClosedFrame==Time.frameCount||Inventory1202.IsOpen||Inventory1202.ClosedFrame==Time.frameCount||VillageDialogue10.Speaking||(investigation&&investigation.JournalOpen)||(expansion&&expansion.JournalOpen)||(photoArchive&&photoArchive.AlbumOpen)||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount){velocity=Vector3.zero;runLatched=false;return;}
   if(torch&&Tap(Cmd.Torch)){
    torch.enabled=!torch.enabled;Arrival159.Done(Lesson.Light);
    AmbientSound130.Play(AmbientSound130.Cue.Switch,AmbientSound130.Bus.Efeitos);
   }

   bool externalMenu=menu!=null;
   if(!externalMenu&&Tap(Cmd.Close)){paused=!paused;Cursor.lockState=paused?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=paused;}
   if(paused)return;
   if(!investigation&&Tap(Cmd.Book))diary=!diary;
   Vector2 d=Controls159.Look*sensitivity;
   transform.Rotate(0,d.x,0);
   pitch=Mathf.Clamp(pitch-d.y,-85,85);
   if(view!=null)view.transform.localRotation=Quaternion.Euler(pitch,0,0);
   Vector2 input=new Vector2((Held(Cmd.Right)?1:0)-(Held(Cmd.Left)?1:0),(Held(Cmd.Forward)?1:0)-(Held(Cmd.Back)?1:0));
   bool aiming=photoArchive&&photoArchive.Aiming;if(!ToggleRun||aiming||exhausted)runLatched=false;
   else if(Tap(Cmd.Run))runLatched=!runLatched;
   bool wantsRun=(ToggleRun?runLatched:Held(Cmd.Run))&&input.y>0&&!aiming;bool running=wantsRun&&!exhausted&&stamina>0&&controller.isGrounded;float frame=Time.deltaTime;if(running){stamina=Mathf.Max(0,stamina-frame/12f);recoveryDelay=1.2f;if(stamina<=0)exhausted=true;}else{recoveryDelay=Mathf.Max(0,recoveryDelay-frame);if(recoveryDelay<=0)stamina=Mathf.Min(1,stamina+frame/9f);if(exhausted&&stamina>=.35f)exhausted=false;}float pace=running?runSpeed:walkSpeed;if(aiming)pace*=.55f;Vector3 move=(transform.right*input.x+transform.forward*input.y).normalized*pace;
   velocity=Vector3.MoveTowards(velocity,move,acceleration*Time.deltaTime);
   float motion=controller.isGrounded?Mathf.Clamp01(velocity.magnitude/Mathf.Max(.1f,walkSpeed)):0;
   strideBlend=Mathf.MoveTowards(strideBlend,motion,Time.deltaTime*5);gait=Mathf.Repeat(gait+Time.deltaTime*velocity.magnitude*3,Mathf.PI*2);breathPhase=Mathf.Repeat(breathPhase+Time.deltaTime*Mathf.Lerp(1.5f,2.8f,sprintBlend),Mathf.PI*2);
   float dt=Time.deltaTime;bool grounded=controller.isGrounded;
   if(Reduced)landingDip=0;
   else if(grounded&&!previousGrounded)landingDip=Mathf.Clamp(-vertical*.009f,0,.075f);
   previousGrounded=grounded;landingDip=Mathf.MoveTowards(landingDip,0,dt*.24f);
   sprintBlend=Mathf.MoveTowards(sprintBlend,running&&!Reduced?1:0,dt*4);
   float shot=photoArchive?Time.time-photoArchive.LastShutter:10;
   shutterKick=Reduced?0:.019f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(shot/.21f));
   if(advanceLever){
    float wind=Mathf.SmoothStep(0,1,(shot-.12f)/.18f)-Mathf.SmoothStep(0,1,(shot-.35f)/.22f);
    advanceLever.localRotation=Quaternion.Euler(0,-71*wind,0);
   }
   if(view){var offset=new Vector3(Mathf.Sin(gait)*.018f*strideBlend,Mathf.Sin(gait*2)*.025f*strideBlend+Mathf.Sin(breathPhase)*.004f,0);view.transform.localPosition=Vector3.Lerp(view.transform.localPosition,viewRest+(offset-Vector3.up*landingDip)*cameraMotion,1-Mathf.Exp(-dt*12));}
   bool takingPhoto=photoArchive&&photoArchive.Aiming;
   equip=Mathf.SmoothDamp(equip,torch&&torch.enabled&&!takingPhoto?1:0,ref equipVelocity,.15f);
   photoEquip=Mathf.SmoothDamp(photoEquip,takingPhoto?1:0,ref photoVelocity,.18f);
   int activeFrame=InteractionFeedback1203.LastActionFrame;
   if(!takingPhoto&&activeFrame!=actionFrame&&activeFrame>=Time.frameCount-1){
    actionFrame=activeFrame;reach=1;
   }
   reach=Mathf.MoveTowards(reach,0,dt*1.72f);
   float gesture=Mathf.SmoothStep(0,1,(1-reach)*2.7f)*Mathf.SmoothStep(0,1,reach*2.45f);
   if(reachVisual){
    Reaching=gesture>.025f&&!takingPhoto;
    reachVisual.gameObject.SetActive(Reaching);
    float room=Mathf.InverseLerp(.35f,.91f,wallDistance);
    reachVisual.localPosition=new Vector3(-.195f+.086f*gesture,-.39f+.251f*gesture,.305f+.115f*gesture)*Mathf.Lerp(.69f,1,room);
    reachVisual.localRotation=Quaternion.Euler(-22-gesture*19,26-12*gesture,8-gesture*17);
    float grip=Mathf.SmoothStep(0,1,(.55f-reach)*5);
    fingers.localRotation=Quaternion.Euler(18*(1-gesture)+grip*38,0,0);
   }
   if(Reduced)motion=0;
   sway=Reduced?Vector2.zero:Vector2.Lerp(sway,Vector2.ClampMagnitude(d*.012f,.035f),1-Mathf.Exp(-dt*9));
   float raise=Mathf.SmoothStep(0,1,equip),photoRaise=Mathf.SmoothStep(0,1,photoEquip);float bob=Mathf.Cos(gait*2)*.014f*strideBlend*(1+sprintBlend*.6f)*cameraMotion;float breath=Mathf.Sin(breathPhase)*.006f*cameraMotion;
   if(fieldLamp){
    fieldLamp.gameObject.SetActive(equip>.01f);
    if(equip>.01f){
     // Keep the reflector inside the player capsule when inspecting a door or a note.
     float retreat=1-Mathf.InverseLerp(.38f,.96f,wallDistance);
     clearance=Mathf.MoveTowards(clearance,retreat,dt*7);
     float low=1-raise;
     var grip=new Vector3(.208f+Mathf.Sin(gait)*.009f*motion-sway.x*.44f,
       -.136f+breath+bob-sway.y*.52f-landingDip-sprintBlend*.047f-gesture*.057f-low*.51f,.437f);
     grip+=new Vector3(-.024f,.011f,-.099f)*clearance;
     fieldLamp.localPosition=grip;
     fieldLamp.localRotation=Quaternion.Euler(-8+sway.y*58+sprintBlend*13+low*22-clearance*11,
      -14+sway.x*77-clearance*19,-9+Mathf.Sin(gait)*2.3f*motion-clearance*8);
     if(lampSlider)lampSlider.localPosition=Vector3.MoveTowards(lampSlider.localPosition,
       torch&&torch.enabled?Vector3.forward*.019f:Vector3.zero,dt*.24f);
     float target=(Mathf.Sin(gait)*14*strideBlend-sway.x*700)*cameraMotion;
     loopPhase=Mathf.SmoothDamp(loopPhase,target,ref loopVelocity,.14f);
     if(lampLoop)lampLoop.localRotation=Quaternion.Euler(-12,7,-16+loopPhase);
    }
   }else if(heldVisual){heldVisual.gameObject.SetActive(equip>.01f);heldVisual.localPosition=new Vector3(.23f+Mathf.Sin(gait)*.012f*motion-sway.x,Mathf.Lerp(-.65f,-.23f,raise)+bob+breath-sway.y-landingDip-sprintBlend*.055f-gesture*.12f,.48f);heldVisual.localRotation=Quaternion.Euler(sway.y*100+sprintBlend*9+(1-raise)*18,sway.x*100,Mathf.Sin(gait)*2*motion);}
   if(cameraVisual){
    cameraVisual.gameObject.SetActive(photoEquip>.01f);
    cameraVisual.localPosition=new Vector3(.025f-sway.x*.4f,Mathf.Lerp(-.62f,-.19f,photoRaise)-sway.y*.4f+bob*.22f-landingDip*.4f,.475f-shutterKick);
    cameraVisual.localRotation=Quaternion.Euler(7-shutterKick*124,-6+sway.x*25,(1-photoRaise)*9-2);
   }
   if(torch && view && torch.enabled){
    if(Time.time >= torchProbeTime){
     torchProbeTime = Time.time + .05f;
     torchTarget = 62;wallDistance=4;
     int hits = Physics.RaycastNonAlloc(view.transform.position, view.transform.forward, torchHits, 4, ~0, QueryTriggerInteraction.Ignore);
     for(int i = 0; i < hits; i++){
      var hit = torchHits[i];
      if(hit.transform.IsChildOf(transform)) continue;
      wallDistance=Mathf.Min(wallDistance,hit.distance);
      float distance = Mathf.InverseLerp(.45f, 4, hit.distance);
      torchTarget = Mathf.Min(torchTarget, Mathf.Lerp(.46f,62,distance*distance*distance*distance));
     }
    }
    float signal = Phenomena12.Disturbance;
    float dropout = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.56f,.85f,signal));
    float pulse = Mathf.Pow(Mathf.Max(0,Mathf.Sin(Time.time*5.4f)),6);
    float beam = torchTarget*(1-(AmbientSound130.ReduceFlashes?.12f:.58f)*pulse*dropout);
    torch.intensity = Mathf.MoveTowards(torch.intensity, beam, dt * (beam<torch.intensity?47:23));
    if(torch.type==LightType.Spot){
     float nearWall=1-Mathf.InverseLerp(.5f,14f,torchTarget);
     torch.spotAngle=Mathf.Lerp(torch.spotAngle,49+nearWall*19,1-Mathf.Exp(-8*dt));
     torch.innerSpotAngle=torch.spotAngle*Mathf.Lerp(.56f,.32f,nearWall);
    }
   }
   if(torch&&view&&torch.transform.parent==view.transform){torch.transform.localPosition=torchRest+new Vector3(.032f,-.026f,0);
    float sway=cameraMotion*Mathf.Min(1,velocity.magnitude)*1.8f;
    torch.transform.localRotation=Quaternion.Slerp(torch.transform.localRotation,Quaternion.Euler(1+sway*Mathf.Sin(Time.time*9),sway*Mathf.Sin(Time.time*4.5f),0),1-Mathf.Exp(-Time.deltaTime*12));}
   if(controller.isGrounded && vertical<0)vertical=-2;
   vertical+=Physics.gravity.y*Time.deltaTime;
   var previousPosition=transform.position;
   GuardShore();
   controller.Move((velocity+Vector3.up*vertical)*Time.deltaTime);
   var walked=transform.position-previousPosition;walked.y=0;
   Arrival159.Motion(input.sqrMagnitude>0?walked.magnitude:0,d.magnitude);
   KeepAnchor();
   elapsed+=Time.deltaTime;
   if(!phenomena&&elapsed>20){signal.SetActive(true);signal.transform.position=new Vector3(-43+Mathf.Sin(elapsed*.25f)*8,12+Mathf.Sin(elapsed*.6f)*2,18);}
   if(!investigation && Tap(Cmd.Use) && Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7)found=true;
  }
  void OnGUI(){
   if(Time.unscaledTime<islandRecoveryUntil&&!VillageDialogue10.Speaking)RetroPrompt143.Draw("!",Lex.Key("FoundationPlayer.46"));
   if(Locations1213.IsOpen||FieldArchive134.IsOpen||Inventory1202.IsOpen||Time.timeScale<=0||!view||!view.enabled||(investigation&&investigation.JournalOpen)||(expansion&&expansion.JournalOpen)||(photoArchive&&photoArchive.AlbumOpen)||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount)return;
   if(!VillageDialogue10.Speaking&&!PhotoArchive45.UsingCamera&&!diary){var old=GUI.color;GUI.color=new Color(.9f,.88f,.78f,.8f);GUI.DrawTexture(new Rect(Screen.width*.5f-1,Screen.height*.5f-1,2,2),Texture2D.whiteTexture);GUI.color=old;}
   if(stamina<.99f){var oldColor=GUI.color;GUI.color=new Color(.1f,.12f,.1f,.8f);GUI.DrawTexture(new Rect(20,Screen.height-51,120,5),Texture2D.whiteTexture);GUI.color=exhausted?new Color(.75f,.48f,.22f):new Color(.75f,.79f,.65f);GUI.DrawTexture(new Rect(20,Screen.height-51,120*stamina,5),Texture2D.whiteTexture);GUI.color=oldColor;}
   if(!investigation)Lex.Label(new Rect(20,48,700,28),found?Lex.Key("FoundationPlayer.47"):Lex.Key("FoundationPlayer.48")+Label(Cmd.Book)+Lex.Key("FoundationPlayer.49"));
   if(!investigation && Vector3.Distance(transform.position,new Vector3(-48,0,-32))<7&&!found)Lex.Label(new Rect(20,76,500,30),Label(Cmd.Use)+Lex.Key("FoundationPlayer.50"));
   if(diary){Lex.Box(new Rect(20,110,400,150),Lex.Key("FoundationPlayer.51"));Lex.Label(new Rect(35,145,370,90),found?Lex.Key("FoundationPlayer.52"):Lex.Key("FoundationPlayer.53"));}
   if(paused){Lex.Box(new Rect(Screen.width/2-120,Screen.height/2-55,240,110),Lex.Key("FoundationPlayer.54"));if(Lex.Click(new Rect(Screen.width/2-90,Screen.height/2,180,35),Lex.Key("FoundationPlayer.55"))){paused=false;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}}
  }
 }
}
