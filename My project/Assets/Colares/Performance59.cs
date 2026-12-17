using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Performance59 : MonoBehaviour {
 Camera observer; Light[] lights; bool[] originalShadows; LightShadows[] shadowModes; float next,seconds; int frames; float fps,ms; bool visible;
 void Start(){observer=Camera.main;lights=FindObjectsByType<Light>(FindObjectsSortMode.None);originalShadows=new bool[lights.Length];shadowModes=new LightShadows[lights.Length];for(int i=0;i<lights.Length;i++){shadowModes[i]=lights[i].shadows;originalShadows[i]=shadowModes[i]!=LightShadows.None;}}
 void Update(){float dt=Time.unscaledDeltaTime;seconds+=dt;frames++;if(seconds>=1){fps=frames/seconds;ms=1000/fps;seconds=0;frames=0;}var k=Keyboard.current;if(k!=null&&k.f10Key.wasPressedThisFrame)visible=!visible;if(Time.unscaledTime<next)return;next=Time.unscaledTime+.5f;if(!observer||!observer.enabled)observer=Camera.main;if(!observer)return;float range=QualitySettings.GetQualityLevel()==0?18:32;for(int i=0;i<lights.Length;i++){var l=lights[i];if(!l||!originalShadows[i]||l.type==LightType.Directional)continue;float distance=(l.transform.position-observer.transform.position).sqrMagnitude;if(distance>range*range)l.shadows=LightShadows.None;else if(distance<(range-3)*(range-3))l.shadows=shadowModes[i];}}
 void OnGUI(){if(!visible)return;int depth=GUI.depth;GUI.depth=-300;GUI.Box(new Rect(Screen.width-235,12,223,90),"RC59 | PERFORMANCE");GUI.Label(new Rect(Screen.width-225,36,205,24),fps.ToString("F1")+" FPS | "+ms.ToString("F1")+" ms");GUI.Label(new Rect(Screen.width-225,60,205,24),Screen.width+" x "+Screen.height+" | F10");GUI.depth=depth;}
 void OnDisable(){if(lights==null)return;for(int i=0;i<lights.Length;i++)if(lights[i]&&originalShadows[i])lights[i].shadows=shadowModes[i];}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Performance59>())new GameObject("RC59 Performance").AddComponent<Performance59>();}
}
}