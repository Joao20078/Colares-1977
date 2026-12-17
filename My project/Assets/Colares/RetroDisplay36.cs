using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class RetroDisplay36 : MonoBehaviour {
 public Shader retroShader;
 public int verticalResolution=240;
 public bool retro=true;
 public bool dithering=true;
 public int colorLevels=31;
 Camera current;
 RenderTexture target;
 Material material;
 int width,height;
 void Start(){retro=PlayerPrefs.GetInt("Colares.Retro36",1)!=0;if(retroShader)material=new Material(retroShader);}
 void Update(){var k=Keyboard.current;if(k!=null&&k.f8Key.wasPressedThisFrame){retro=!retro;PlayerPrefs.SetInt("Colares.Retro36",retro?1:0);PlayerPrefs.Save();}
 if(!retro){ReleaseCamera();return;}
 var cam=Camera.main;if(!cam||!cam.isActiveAndEnabled){ReleaseCamera();foreach(var c in Camera.allCameras)if(c.isActiveAndEnabled&&c.cameraType==CameraType.Game&&c.targetTexture==null){cam=c;break;}}
 if(!cam||!cam.isActiveAndEnabled){ReleaseCamera();return;}
 int h=Mathf.Clamp(verticalResolution,120,720),w=Mathf.Max(1,Mathf.RoundToInt(h*Screen.width/(float)Mathf.Max(1,Screen.height)));
 if(current!=cam||w!=width||h!=height){ReleaseCamera();if(cam.targetTexture)return;target=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);target.filterMode=FilterMode.Point;target.Create();current=cam;current.targetTexture=target;width=w;height=h;}
 }
 void ReleaseCamera(){if(current&&current.targetTexture==target)current.targetTexture=null;current=null;if(target){target.Release();Destroy(target);target=null;}}
 void OnGUI(){if(!retro||!target||Event.current.type!=EventType.Repaint)return;int depth=GUI.depth;GUI.depth=10000;var rect=new Rect(0,0,Screen.width,Screen.height);if(material){material.SetFloat("_Levels",Mathf.Clamp(colorLevels,2,255));material.SetFloat("_Dither",dithering?1:0);Graphics.DrawTexture(rect,target,material);}else GUI.DrawTexture(rect,target,ScaleMode.StretchToFill);GUI.depth=depth;}
 void OnDisable(){ReleaseCamera();}
 void OnDestroy(){if(material)Destroy(material);}
}
}