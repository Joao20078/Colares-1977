using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
namespace Colares {
public sealed class RetroDisplay36 : MonoBehaviour {
 public Shader retroShader;
 public int verticalResolution=480;
 public bool retro=true;
 public bool dithering=true;
 public int colorLevels=64;
 public bool analog=true;
 [Range(0,1)] public float analogStrength=.15f;
 Phenomena12 phenomena;
 Menu16 menu;
 Cinematic15 film;
 float signal;
 Camera current,presenter, normalCamera; bool savedPost, savedHDR;
 void RestoreNormal(){if(normalCamera){normalCamera.GetUniversalAdditionalCameraData().renderPostProcessing=savedPost;normalCamera.allowHDR=savedHDR;}normalCamera=null;}
 void NormalMode(Camera cam){if(normalCamera!=cam){RestoreNormal();if(cam){normalCamera=cam;savedPost=cam.GetUniversalAdditionalCameraData().renderPostProcessing;savedHDR=cam.allowHDR;}}if(normalCamera){normalCamera.GetUniversalAdditionalCameraData().renderPostProcessing=false;normalCamera.allowHDR=false;}}
 void EnsurePresenter(){if(presenter)return;var o=new GameObject("RC44.1 Display Output");o.transform.SetParent(transform,false);presenter=o.AddComponent<Camera>();presenter.cullingMask=0;presenter.clearFlags=CameraClearFlags.SolidColor;presenter.backgroundColor=Color.black;presenter.depth=100;presenter.targetDisplay=0;presenter.allowHDR=false;presenter.allowMSAA=false;presenter.enabled=false;}
 RenderTexture target;
 Material material;
 int width,height;
 int observedWidth,observedHeight;
 int stableFrame;
 internal static bool StableSurface {get;private set;}
 void OnApplicationFocus(bool focused){
  stableFrame=Time.frameCount+2;
  StableSurface=false;
 }
 float intensity=1,renderFactor=1;
 public void SetFilter(int mode){
  intensity=Mathf.Clamp01(PlayerPrefs.GetFloat("Colares.PsxStrength",1));
  renderFactor=Mathf.Clamp(PlayerPrefs.GetFloat("Colares.WorldScale",1),.5f,1.5f);
  Shader.SetGlobalFloat("_ColaresSnap",intensity>0&&mode==0&&PlayerPrefs.GetInt("Colares.Snap",1)>0?1:0);
  retro=mode!=2;
  analog=mode==0;
  dithering=mode==0;
  verticalResolution=480;
  colorLevels=mode==0?64:128;
  analogStrength=Mathf.Clamp01(PlayerPrefs.GetFloat("Colares.Grain",.15f));
 }
 void Start(){
  film=FindAnyObjectByType<Cinematic15>();
  menu=FindAnyObjectByType<Menu16>();
  SetFilter(PlayerPrefs.GetInt("Colares.Filter",0));
  phenomena=FindAnyObjectByType<Phenomena12>();
  if(retroShader)material=new Material(retroShader);
 }
 void LateUpdate(){
 // A display transition can report a transient zero / tiny backbuffer.
 // Keep the previous image for resizing, never sample an unavailable one.
 int pixelWidth=Screen.width,pixelHeight=Screen.height;
 if(observedWidth!=pixelWidth||observedHeight!=pixelHeight){
  observedWidth=pixelWidth;observedHeight=pixelHeight;
  stableFrame=Time.frameCount+2;
 }
 StableSurface=pixelWidth>=64&&pixelHeight>=64&&Time.frameCount>=stableFrame&&
  (Application.isEditor||Application.isFocused);
 if(pixelWidth<64||pixelHeight<64)return;
 float desired=analog&&phenomena?Mathf.Clamp01(Phenomena12.Disturbance):0;signal=Mathf.MoveTowards(signal,desired,Time.deltaTime*1.2f);
 // Menus are drawn by the overlay Canvas. A conversation, a page or the
 // viewfinder is just ink over the same world, never a change of video mode.
 var cam=film&&film.Playing?film.Lens:InteractionFocus120.View();
 if(!cam||!cam.isActiveAndEnabled)cam=Camera.main;
 if((Time.timeScale<=0&&!Menu16.Desk)||(menu&&menu.EndingRoll)||
    // Keep the lens on a clean, HUD-free source for the whole time it is raised.
    (!retro&&!PhotoArchive45.UsingCamera&&Mathf.Approximately(renderFactor,1)&&Mathf.Approximately(View176.Active.brightness,1))||!material){
  ReleaseCamera();NormalMode(cam);return;
 }
 RestoreNormal();
 if(!cam||!cam.isActiveAndEnabled||cam==presenter||(cam.targetTexture&&cam.targetTexture!=target)){
  ReleaseCamera();return;
 }
 EnsurePresenter();
 int native=Mathf.Max(1,Screen.height);
 int source=retro?Mathf.RoundToInt(Mathf.Lerp(native,Mathf.Min(native,verticalResolution),intensity)):native;
 int h=Mathf.Clamp(Mathf.RoundToInt(source*renderFactor),1,Mathf.Max(1,Mathf.RoundToInt(SystemInfo.maxTextureSize*Mathf.Min(1f,native/(float)Mathf.Max(1,Screen.width))))),w=Mathf.Max(1,Mathf.RoundToInt(h*Screen.width/(float)Mathf.Max(1,Screen.height)));
 // The prologue can hand off its lens in Update. Transfer the target in
 // LateUpdate before either camera renders, including a skipped sequence.
 if(target&&target.IsCreated()&&Time.frameCount<stableFrame){w=width;h=height;}
 if(!target||!target.IsCreated()||w!=width||h!=height){
  ReleaseCamera();
  target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);
  if(!target.Create()){Destroy(target);target=null;return;}
  width=w;height=h;
 }
 if(current&&current!=cam&&current.targetTexture==target)current.targetTexture=null;
 current=cam;
 if(current.targetTexture!=target)current.targetTexture=target;
 var sampling=retro&&intensity>0?FilterMode.Point:FilterMode.Bilinear;
 if(target.filterMode!=sampling)target.filterMode=sampling;
 if(presenter)presenter.enabled=target!=null;
 }
 void ReleaseCamera(){if(presenter)presenter.enabled=false;if(current&&current.targetTexture==target)current.targetTexture=null;current=null;if(target){target.Release();Destroy(target);target=null;}}
 // Unity sorts IMGUI behaviours by their retained depth. The PSX pass must
 // stay behind the HUD even on events where it does not draw anything.
 void OnGUI(){
 GUI.depth=10000;
 if(!target||!target.IsCreated()||Screen.width<64||Screen.height<64||menu&&menu.EndingRoll||Event.current.type!=EventType.Repaint)return;var rect=new Rect(0,0,Screen.width,Screen.height);if(material){material.SetFloat("_Exposure176",View176.Active.brightness);material.SetFloat("_Warp176",analog?View176.Active.warp*intensity:0);material.SetFloat("_Strength",retro?intensity:0);material.SetFloat("_Levels",Mathf.Clamp(colorLevels,2,255));material.SetFloat("_Dither",dithering?1:0);material.SetFloat("_Analog",analog?analogStrength*intensity:0);material.SetFloat("_Signal",analog?signal*intensity:0);material.SetFloat("_Clock",Time.time);Graphics.DrawTexture(rect,target,material);}else GUI.DrawTexture(rect,target,ScaleMode.StretchToFill);}
 void OnDisable(){Shader.SetGlobalFloat("_ColaresSnap",0);ReleaseCamera();RestoreNormal();}
 void OnDestroy(){if(presenter)Destroy(presenter.gameObject);if(material)Destroy(material);}
}
}