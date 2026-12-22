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
 public void SetFilter(int mode){
  Shader.SetGlobalFloat("_ColaresSnap",mode==0&&PlayerPrefs.GetInt("Colares.Snap",1)>0?1:0);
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
 if(Notebook107.IsOpen||OptionalArchive68.IsOpen||VillageDialogue10.Speaking){ReleaseCamera();NormalMode();return;}if(!retro||!material){ReleaseCamera();NormalMode();return;}
 RestoreNormal();
 EnsurePresenter();
 var cam=Camera.main;if(!cam||!cam.isActiveAndEnabled){if(current&&current.isActiveAndEnabled)cam=current;else {ReleaseCamera();foreach(var c in Camera.allCameras)if(c!=presenter&&c.isActiveAndEnabled&&c.cameraType==CameraType.Game&&c.targetTexture==null){cam=c;break;}}}
 if(!cam||!cam.isActiveAndEnabled){ReleaseCamera();return;}
 int h=Mathf.Clamp(verticalResolution,120,720),w=Mathf.Max(1,Mathf.RoundToInt(h*Screen.width/(float)Mathf.Max(1,Screen.height)));
 if(current!=cam||!target||!target.IsCreated()||w!=width||h!=height){ReleaseCamera();if(cam.targetTexture)return;target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);target.filterMode=FilterMode.Point;if(!target.Create()){Destroy(target);target=null;return;}current=cam;current.targetTexture=target;width=w;height=h;}
 if(presenter)presenter.enabled=target!=null;
 }
 void ReleaseCamera(){if(presenter)presenter.enabled=false;if(current&&current.targetTexture==target)current.targetTexture=null;current=null;if(target){target.Release();Destroy(target);target=null;}}
 // Unity sorts IMGUI behaviours by their retained depth. The PSX pass must
 // stay behind the HUD even on events where it does not draw anything.
 void OnGUI(){
 GUI.depth=10000;
 if(!retro||!target||menu&&menu.EndingRoll||Event.current.type!=EventType.Repaint)return;var rect=new Rect(0,0,Screen.width,Screen.height);if(material){material.SetFloat("_Levels",Mathf.Clamp(colorLevels,2,255));material.SetFloat("_Dither",dithering?1:0);material.SetFloat("_Analog",analog?analogStrength:0);material.SetFloat("_Signal",analog?signal:0);material.SetFloat("_Clock",Time.time);Graphics.DrawTexture(rect,target,material);}else GUI.DrawTexture(rect,target,ScaleMode.StretchToFill);}
 void OnDisable(){Shader.SetGlobalFloat("_ColaresSnap",0);ReleaseCamera();RestoreNormal();}
 void OnDestroy(){if(presenter)Destroy(presenter.gameObject);if(material)Destroy(material);}
}
}