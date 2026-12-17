using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
namespace Colares {
public sealed class RetroDisplay36 : MonoBehaviour {
 public Shader retroShader;
 public int verticalResolution=240;
 public bool retro=true;
 public bool dithering=true;
 public int colorLevels=31;
 public bool analog=true;
 [Range(0,1)] public float analogStrength=.65f;
 Phenomena12 phenomena;
 float signal;
 Camera current,presenter, normalCamera; bool savedPost, savedHDR;
 void RestoreNormal(){if(normalCamera){normalCamera.GetUniversalAdditionalCameraData().renderPostProcessing=savedPost;normalCamera.allowHDR=savedHDR;}normalCamera=null;}
 void NormalMode(){var cam=InteractionFocus120.View();if(normalCamera!=cam){RestoreNormal();if(cam){normalCamera=cam;savedPost=cam.GetUniversalAdditionalCameraData().renderPostProcessing;savedHDR=cam.allowHDR;}}if(normalCamera){normalCamera.GetUniversalAdditionalCameraData().renderPostProcessing=false;normalCamera.allowHDR=false;}}
 void EnsurePresenter(){if(presenter)return;var o=new GameObject("RC44.1 Display Output");o.transform.SetParent(transform,false);presenter=o.AddComponent<Camera>();presenter.cullingMask=0;presenter.clearFlags=CameraClearFlags.SolidColor;presenter.backgroundColor=Color.black;presenter.depth=100;presenter.targetDisplay=0;presenter.allowHDR=false;presenter.allowMSAA=false;presenter.enabled=false;}
 RenderTexture target;
 Material material;
 int width,height;
 void Start(){retro=PlayerPrefs.GetInt("Colares.Retro36",1)!=0;analog=PlayerPrefs.GetInt("Colares.Analog38",1)!=0;dithering=PlayerPrefs.GetInt("Colares.Dither",1)!=0;verticalResolution=PlayerPrefs.GetInt("Colares.RetroHeight",240);colorLevels=PlayerPrefs.GetInt("Colares.ColorLevels",31);analogStrength=PlayerPrefs.GetFloat("Colares.AnalogStrength",.65f);phenomena=FindFirstObjectByType<Phenomena12>();if(retroShader)material=new Material(retroShader);}
 void Update(){var k=Keyboard.current;if(k!=null&&k.f8Key.wasPressedThisFrame){retro=!retro;PlayerPrefs.SetInt("Colares.Retro36",retro?1:0);PlayerPrefs.Save();}
 if(k!=null&&k.f9Key.wasPressedThisFrame){analog=!analog;PlayerPrefs.SetInt("Colares.Analog38",analog?1:0);PlayerPrefs.Save();}
 float desired=analog&&phenomena?Mathf.Clamp01(phenomena.SignalStrength):0;signal=Mathf.MoveTowards(signal,desired,Time.deltaTime*1.2f);
 if(!retro||!material){ReleaseCamera();NormalMode();return;}
 RestoreNormal();
 EnsurePresenter();
 var cam=Camera.main;if(!cam||!cam.isActiveAndEnabled){if(current&&current.isActiveAndEnabled)cam=current;else {ReleaseCamera();foreach(var c in Camera.allCameras)if(c!=presenter&&c.isActiveAndEnabled&&c.cameraType==CameraType.Game&&c.targetTexture==null){cam=c;break;}}}
 if(!cam||!cam.isActiveAndEnabled){ReleaseCamera();return;}
 int h=Mathf.Clamp(verticalResolution,120,720),w=Mathf.Max(1,Mathf.RoundToInt(h*Screen.width/(float)Mathf.Max(1,Screen.height)));
 if(current!=cam||!target||!target.IsCreated()||w!=width||h!=height){ReleaseCamera();if(cam.targetTexture)return;target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);target.filterMode=FilterMode.Point;if(!target.Create()){Destroy(target);target=null;return;}current=cam;current.targetTexture=target;width=w;height=h;}
 if(presenter)presenter.enabled=target!=null;
 }
 void ReleaseCamera(){if(presenter)presenter.enabled=false;if(current&&current.targetTexture==target)current.targetTexture=null;current=null;if(target){target.Release();Destroy(target);target=null;}}
 void OnGUI(){if(!retro||!target||Event.current.type!=EventType.Repaint)return;int depth=GUI.depth;GUI.depth=10000;var rect=new Rect(0,0,Screen.width,Screen.height);if(material){material.SetFloat("_Levels",Mathf.Clamp(colorLevels,2,255));material.SetFloat("_Dither",dithering?1:0);material.SetFloat("_Analog",analog?analogStrength:0);material.SetFloat("_Signal",analog?signal:0);material.SetFloat("_Clock",Time.time);Graphics.DrawTexture(rect,target,material);}else GUI.DrawTexture(rect,target,ScaleMode.StretchToFill);GUI.depth=depth;}
 void OnDisable(){ReleaseCamera();RestoreNormal();}
 void OnDestroy(){if(presenter)Destroy(presenter.gameObject);if(material)Destroy(material);}
}
}