using UnityEngine;
using static Colares.Controls159;
using System.Collections.Generic;
namespace Colares {
public sealed class Performance59 : MonoBehaviour {
 Camera observer; readonly Dictionary<Light,LightShadows> originals=new Dictionary<Light,LightShadows>(); readonly List<Light> candidates=new List<Light>(); readonly List<Light> dead=new List<Light>();
 float next,refresh,seconds,fps,ms; int lastQuality=-1; float originalLod,originalDistance; int originalLodLevel; int frames,activeShadows; readonly HashSet<Light> selected=new HashSet<Light>(); float smoothMs,peakMs,windowPeak; int adaptiveTier,slowWindows,fastWindows; bool visible;
 Vector3 eye;
 readonly Dictionary<Light,float> localIntensity=new Dictionary<Light,float>();
 int distantLights;
 // The tall canopy and all interactables stay on the original layer. Only decorative
 // ground cover and small timber details share the distance cutoff.
 int detailLayer=-1;
 Camera detailView;
 float previousCutoff,appliedCutoff,previousWorld,appliedWorld;
 void ReleaseCutoff(){
  if(detailView&&detailLayer>=0){
   var distances=detailView.layerCullDistances;
   distances[detailLayer]=previousCutoff;
   distances[0]=previousWorld;
   detailView.layerCullDistances=distances;
  }
  detailView=null;appliedCutoff=appliedWorld=0;
 }
 void SetCutoff(float range){
  if(detailLayer<0)return;
  if(detailView!=observer){
   ReleaseCutoff();detailView=observer;
   var saved=observer.layerCullDistances;
   previousCutoff=saved[detailLayer];previousWorld=saved[0];
  }
  // Retire whole renderers only after they disappear into the fog. Per-layer
  // culling leaves the projection and large water and shoreline meshes intact.
  float world=previousWorld;
  if(RenderSettings.fog&&RenderSettings.fogMode==FogMode.Linear&&observer.GetComponentInParent<FoundationPlayer>()){
   float edge=Mathf.Max(120,Mathf.Ceil(RenderSettings.fogEndDistance/8)*8+20);
   if(edge<observer.farClipPlane&&(world<=0||edge<world))world=edge;
  }
  if(Mathf.Approximately(appliedCutoff,range)&&Mathf.Approximately(appliedWorld,world))return;
  var distances=detailView.layerCullDistances;
  distances[detailLayer]=range;distances[0]=world;detailView.layerCullDistances=distances;
  appliedCutoff=range;appliedWorld=world;
 }
 void Start(){detailLayer=LayerMask.NameToLayer("Detalhes da vila");originalLod=QualitySettings.lodBias;originalDistance=QualitySettings.shadowDistance;originalLodLevel=QualitySettings.maximumLODLevel;observer=Camera.main;Refresh();
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-colaresBenchmark")>=0)
   StartCoroutine(BenchmarkArrival());
 }
 System.Collections.IEnumerator BenchmarkArrival(){
  yield return null;
  var menu=FindFirstObjectByType<Menu16>();
  if(!menu){Debug.LogError("RC149 benchmark: menu ausente");Application.Quit(1);yield break;}
  Application.runInBackground=true;
  menu.SendMessage("Resume");
  yield return new WaitForSecondsRealtime(25);
  var times=new List<float>(2400);
  double start=Time.realtimeSinceStartupAsDouble;
  while(Time.realtimeSinceStartupAsDouble-start<30){
   yield return null;
   times.Add(Time.unscaledDeltaTime*1000);
  }
  double elapsed=Time.realtimeSinceStartupAsDouble-start;
  times.Sort();
  Debug.Log($"RC149 benchmark: {Screen.width}x{Screen.height}, {times.Count} frames, {elapsed:F2} s, {times.Count/elapsed:F1} FPS, p95 {times[(times.Count-1)*95/100]:F1} ms, Unity {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB, {SystemInfo.processorType}, {SystemInfo.graphicsDeviceName}");
  Application.Quit();
 }
 void Refresh(){
  var weather=FindAnyObjectByType<AtmosphericWeather26>();
  dead.Clear();
  foreach(var pair in originals)if(!pair.Key)dead.Add(pair.Key);
  foreach(var l in dead)originals.Remove(l);
  dead.Clear();
  foreach(var pair in localIntensity)if(!pair.Key)dead.Add(pair.Key);
  foreach(var l in dead)localIntensity.Remove(l);
  foreach(var l in FindObjectsByType<Light>()){
   if(l.type!=LightType.Directional&&!originals.ContainsKey(l)&&l.shadows!=LightShadows.None)
    originals.Add(l,l.shadows);
   if(l.type!=LightType.Point||localIntensity.ContainsKey(l)||l.GetComponentInParent<FoundationPlayer>()||l.GetComponentInParent<VillageResident10>())continue;
   string name=l.name.ToLowerInvariant();
   if(weather&&weather.isActiveAndEnabled&&AtmosphericWeather26.Controlled(name))continue;
   if(name.Contains("porch")||name.Contains("interior")||name.Contains("varanda"))localIntensity.Add(l,l.intensity);
  }
 }
 int CompareDistance(Light a,Light b){return (a.transform.position-eye).sqrMagnitude.CompareTo((b.transform.position-eye).sqrMagnitude);}
 void Update(){float dt=Time.unscaledDeltaTime;seconds+=dt;frames++;smoothMs=Mathf.Lerp(smoothMs,dt*1000,1-Mathf.Exp(-dt*3));windowPeak=Mathf.Max(windowPeak,dt*1000);if(seconds>=1){fps=frames/seconds;ms=1000/Mathf.Max(fps,.01f);peakMs=windowPeak;windowPeak=0;seconds=0;frames=0;if(Time.timeScale>0){if(fps<48){slowWindows++;fastWindows=0;}else if(fps>58){fastWindows++;slowWindows=0;}else{slowWindows=fastWindows=0;}if(slowWindows>=4){adaptiveTier=Mathf.Min(2,adaptiveTier+1);slowWindows=0;}if(fastWindows>=12){adaptiveTier=Mathf.Max(0,adaptiveTier-1);fastWindows=0;}}}if(Tap(Cmd.Stats))visible=!visible;
 if(Time.unscaledTime<next)return;next=Time.unscaledTime+.5f;
 if(Time.unscaledTime>=refresh){Refresh();refresh=Time.unscaledTime+10;}
 if(!observer||!observer.isActiveAndEnabled)observer=Camera.main;
 if(!observer||!observer.isActiveAndEnabled)return;
 eye=observer.transform.position;
 distantLights=0;

 foreach(var pair in localIntensity){var l=pair.Key;if(!l)continue;float distance=Vector3.Distance(eye,l.transform.position)-l.range;float fade=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(45,70,distance));l.intensity=pair.Value*fade;if(fade<.01f)distantLights++;}int quality=QualitySettings.GetQualityLevel();float tier=quality/(float)Mathf.Max(1,QualitySettings.names.Length-1);float range=Mathf.Lerp(18,38,tier);int budget=Mathf.Max(1,Mathf.RoundToInt(Mathf.Lerp(2,8,tier))-adaptiveTier*2);range*=1-adaptiveTier*.12f;if(lastQuality!=quality){lastQuality=quality;QualitySettings.lodBias=Mathf.Lerp(.7f,1.5f,tier);QualitySettings.shadowDistance=Mathf.Lerp(24,46,tier);QualitySettings.maximumLODLevel=0;}
 SetCutoff(Mathf.Lerp(32f,48f,tier)-adaptiveTier*4f);
 candidates.Clear();foreach(var pair in originals){var l=pair.Key;if(!l)continue;if(l.isActiveAndEnabled&&(l.transform.position-eye).sqrMagnitude<=range*range)candidates.Add(l);}
 candidates.Sort(CompareDistance);selected.Clear();for(int i=0;i<Mathf.Min(budget,candidates.Count);i++)selected.Add(candidates[i]);activeShadows=0;
 foreach(var pair in originals){var l=pair.Key;if(!l)continue;bool allow=selected.Contains(l);var desired=allow?pair.Value:LightShadows.None;if(l.shadows!=desired)l.shadows=desired;if(allow)activeShadows++;}
 }
 void OnGUI(){if(!visible)return;int depth=GUI.depth;GUI.depth=-300;Lex.Box(new Rect(Screen.width-255,12,243,214),Lex.Key("Performance.6"));Lex.Label(new Rect(Screen.width-245,36,225,24),fps.ToString("F1")+" FPS | "+ms.ToString("F1")+" ms");Lex.Label(new Rect(Screen.width-245,60,225,24),Lex.Key("Performance.10")+activeShadows+" / "+originals.Count);Lex.Label(new Rect(Screen.width-245,84,225,24),Screen.width+" x "+Screen.height+" | "+Label(Cmd.Stats));Lex.Label(new Rect(Screen.width-245,108,225,24),"LOD: "+QualitySettings.lodBias.ToString("F2")+Lex.Key("Performance.13")+QualitySettings.shadowDistance.ToString("F0")+"m");Lex.Label(new Rect(Screen.width-245,132,225,24),Lex.Key("Performance.15")+peakMs.ToString("F1")+Lex.Key("Performance.16")+adaptiveTier);Lex.Label(new Rect(Screen.width-245,156,225,24),Lex.Key("Performance.17")+(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576L)+" MB");Lex.Label(new Rect(Screen.width-245,180,225,24),Lex.Key("Performance.19")+distantLights);GUI.depth=depth;}
 void OnDisable(){ReleaseCutoff();foreach(var pair in localIntensity)if(pair.Key)pair.Key.intensity=pair.Value;localIntensity.Clear();if(lastQuality>=0){QualitySettings.lodBias=originalLod;QualitySettings.shadowDistance=originalDistance;QualitySettings.maximumLODLevel=originalLodLevel;}foreach(var pair in originals)if(pair.Key)pair.Key.shadows=pair.Value;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Performance59>())new GameObject("RC79 Performance").AddComponent<Performance59>();}
}
}
