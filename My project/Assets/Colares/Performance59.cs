using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
namespace Colares {
public sealed class Performance59 : MonoBehaviour {
 Camera observer; readonly Dictionary<Light,LightShadows> originals=new Dictionary<Light,LightShadows>(); readonly List<Light> candidates=new List<Light>(); readonly List<Light> dead=new List<Light>();
 float next,refresh,seconds,fps,ms; int lastQuality=-1; float originalLod,originalDistance; int originalLodLevel; int frames,activeShadows; bool visible;
 Vector3 eye;
 void Start(){originalLod=QualitySettings.lodBias;originalDistance=QualitySettings.shadowDistance;originalLodLevel=QualitySettings.maximumLODLevel;observer=Camera.main;Refresh();}
 void Refresh(){dead.Clear();foreach(var pair in originals)if(!pair.Key)dead.Add(pair.Key);foreach(var l in dead)originals.Remove(l);foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None))if(l.type!=LightType.Directional&&!originals.ContainsKey(l)&&l.shadows!=LightShadows.None)originals.Add(l,l.shadows);}
 int CompareDistance(Light a,Light b){return (a.transform.position-eye).sqrMagnitude.CompareTo((b.transform.position-eye).sqrMagnitude);}
 void Update(){float dt=Time.unscaledDeltaTime;seconds+=dt;frames++;if(seconds>=1){fps=frames/seconds;ms=1000/Mathf.Max(fps,.01f);seconds=0;frames=0;}var k=Keyboard.current;if(k!=null&&k.f10Key.wasPressedThisFrame)visible=!visible;
 if(Time.unscaledTime<next)return;next=Time.unscaledTime+.5f;
 if(Time.unscaledTime>=refresh){Refresh();refresh=Time.unscaledTime+5;}
 if(!observer||!observer.isActiveAndEnabled)observer=Camera.main;
 if(!observer||!observer.isActiveAndEnabled)return;
 eye=observer.transform.position;int quality=QualitySettings.GetQualityLevel();float tier=quality/(float)Mathf.Max(1,QualitySettings.names.Length-1);float range=Mathf.Lerp(18,38,tier);int budget=Mathf.RoundToInt(Mathf.Lerp(2,8,tier));if(lastQuality!=quality){lastQuality=quality;QualitySettings.lodBias=Mathf.Lerp(.7f,1.5f,tier);QualitySettings.shadowDistance=Mathf.Lerp(25,60,tier);QualitySettings.maximumLODLevel=0;}
 candidates.Clear();foreach(var pair in originals){var l=pair.Key;if(!l)continue;if(l.isActiveAndEnabled&&(l.transform.position-eye).sqrMagnitude<=range*range)candidates.Add(l);}
 candidates.Sort(CompareDistance);activeShadows=0;
 foreach(var pair in originals){var l=pair.Key;if(!l)continue;int rank=candidates.IndexOf(l);bool allow=rank>=0&&rank<budget;var desired=allow?pair.Value:LightShadows.None;if(l.shadows!=desired)l.shadows=desired;if(allow)activeShadows++;}
 }
 void OnGUI(){if(!visible)return;int depth=GUI.depth;GUI.depth=-300;GUI.Box(new Rect(Screen.width-255,12,243,144),"RC104 | PERFORMANCE");GUI.Label(new Rect(Screen.width-245,36,225,24),fps.ToString("F1")+" FPS | "+ms.ToString("F1")+" ms");GUI.Label(new Rect(Screen.width-245,60,225,24),"Sombras locais: "+activeShadows+" / "+originals.Count);GUI.Label(new Rect(Screen.width-245,84,225,24),Screen.width+" x "+Screen.height+" | F10");GUI.Label(new Rect(Screen.width-245,108,225,24),"LOD: "+QualitySettings.lodBias.ToString("F2")+" | sombras: "+QualitySettings.shadowDistance.ToString("F0")+"m");GUI.depth=depth;}
 void OnDisable(){if(lastQuality>=0){QualitySettings.lodBias=originalLod;QualitySettings.shadowDistance=originalDistance;QualitySettings.maximumLODLevel=originalLodLevel;}foreach(var pair in originals)if(pair.Key)pair.Key.shadows=pair.Value;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Performance59>())new GameObject("RC79 Performance").AddComponent<Performance59>();}
}
}