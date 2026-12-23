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
 float signal;
 Camera current,presenter, normalCamera; bool savedPost, savedHDR;
 void RestoreNormal(){if(normalCamera){normalCamera.GetUniversalAdditionalCameraData().renderPostProcessing=savedPost;normalCamera.allowHDR=savedHDR;}normalCamera=null;}
 void NormalMode(){var cam=InteractionFocus120.View();if(normalCamera!=cam){RestoreNormal();if(cam){normalCamera=cam;savedPost=cam.GetUniversalAdditionalCameraData().renderPostProcessing;savedHDR=cam.allowHDR;}}if(normalCamera){normalCamera.GetUniversalAdditionalCameraData().renderPostProcessing=false;normalCamera.allowHDR=false;}}
 void EnsurePresenter(){if(presenter)return;var o=new GameObject("RC44.1 Display Output");o.transform.SetParent(transform,false);presenter=o.AddComponent<Camera>();presenter.cullingMask=0;presenter.clearFlags=CameraClearFlags.SolidColor;presenter.backgroundColor=Color.black;presenter.depth=100;presenter.targetDisplay=0;presenter.allowHDR=false;presenter.allowMSAA=false;presenter.enabled=false;}
 RenderTexture target;
 Material material;
 int width,height;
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
 void Start(){menu=FindFirstObjectByType<Menu16>();SetFilter(PlayerPrefs.GetInt("Colares.Filter",0));phenomena=FindFirstObjectByType<Phenomena12>();if(retroShader)material=new Material(retroShader);}
 void Update(){
 float desired=analog&&phenomena?Mathf.Clamp01(Phenomena12.Disturbance):0;signal=Mathf.MoveTowards(signal,desired,Time.deltaTime*1.2f);
 // The epilogue keeps the cinematic clock running. IMGUI must not cover the credit canvas.
 if(Time.timeScale<=0||menu&&menu.EndingRoll){ReleaseCamera();NormalMode();return;}
 if(Notebook107.IsOpen||OptionalArchive68.IsOpen||VillageDialogue10.Speaking){ReleaseCamera();NormalMode();return;}if((!retro&&Mathf.Approximately(renderFactor,1)&&Mathf.Approximately(View176.Active.brightness,1))||!material){ReleaseCamera();NormalMode();return;}
 RestoreNormal();
 EnsurePresenter();
 var cam=Camera.main;if(!cam||!cam.isActiveAndEnabled){if(current&&current.isActiveAndEnabled)cam=current;else {ReleaseCamera();foreach(var c in Camera.allCameras)if(c!=presenter&&c.isActiveAndEnabled&&c.cameraType==CameraType.Game&&c.targetTexture==null){cam=c;break;}}}
 if(!cam||!cam.isActiveAndEnabled){ReleaseCamera();return;}
 int native=Mathf.Max(1,Screen.height);
 int source=retro?Mathf.RoundToInt(Mathf.Lerp(native,Mathf.Min(native,verticalResolution),intensity)):native;
 int h=Mathf.Clamp(Mathf.RoundToInt(source*renderFactor),1,Mathf.Max(1,Mathf.RoundToInt(SystemInfo.maxTextureSize*Mathf.Min(1f,native/(float)Mathf.Max(1,Screen.width))))),w=Mathf.Max(1,Mathf.RoundToInt(h*Screen.width/(float)Mathf.Max(1,Screen.height)));
 if(current!=cam||!target||!target.IsCreated()||w!=width||h!=height){ReleaseCamera();if(cam.targetTexture)return;target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);target.filterMode=retro&&intensity>0?FilterMode.Point:FilterMode.Bilinear;if(!target.Create()){Destroy(target);target=null;return;}current=cam;current.targetTexture=target;width=w;height=h;}
 if(presenter)presenter.enabled=target!=null;
 }
 void ReleaseCamera(){if(presenter)presenter.enabled=false;if(current&&current.targetTexture==target)current.targetTexture=null;current=null;if(target){target.Release();Destroy(target);target=null;}}
 // Unity sorts IMGUI behaviours by their retained depth. The PSX pass must
 // stay behind the HUD even on events where it does not draw anything.
 void OnGUI(){
 GUI.depth=10000;
 if(!target||menu&&menu.EndingRoll||Event.current.type!=EventType.Repaint)return;var rect=new Rect(0,0,Screen.width,Screen.height);if(material){material.SetFloat("_Exposure176",View176.Active.brightness);material.SetFloat("_Warp176",analog?View176.Active.warp*intensity:0);material.SetFloat("_Strength",retro?intensity:0);material.SetFloat("_Levels",Mathf.Clamp(colorLevels,2,255));material.SetFloat("_Dither",dithering?1:0);material.SetFloat("_Analog",analog?analogStrength*intensity:0);material.SetFloat("_Signal",analog?signal*intensity:0);material.SetFloat("_Clock",Time.time);Graphics.DrawTexture(rect,target,material);}else GUI.DrawTexture(rect,target,ScaleMode.StretchToFill);}
 void OnDisable(){Shader.SetGlobalFloat("_ColaresSnap",0);ReleaseCamera();RestoreNormal();}
 void OnDestroy(){if(presenter)Destroy(presenter.gameObject);if(material)Destroy(material);}
}
}