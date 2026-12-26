using UnityEngine;
using static Colares.Controls159;
using System.Collections.Generic;
namespace Colares {
public sealed class Performance59 : MonoBehaviour {
 Cinematic15 sequence;
 Camera observer; readonly Dictionary<Light,LightShadows> originals=new Dictionary<Light,LightShadows>(); readonly List<Light> candidates=new List<Light>(); readonly List<Light> dead=new List<Light>();
 float next,refresh,seconds,fps,ms; int lastQuality=-1; float originalLod,originalDistance; int originalLodLevel; int frames,activeShadows; readonly HashSet<Light> selected=new HashSet<Light>(); float smoothMs,peakMs,windowPeak; int adaptiveTier,slowWindows,fastWindows;
#if UNITY_EDITOR || COLARES_DIAGNOSTICS
 bool visible;
#endif
 Vector3 eye;
 readonly Dictionary<Light,float> localIntensity=new Dictionary<Light,float>();
 int distantLights;
 // The tall canopy and all interactables stay on the original layer. Only decorative
 // ground cover and small timber details share the distance cutoff.
 int detailLayer=-1;
 Camera detailView;
 float previousCutoff,appliedCutoff,previousWorld,appliedWorld;
 // A clear view down the main street used to submit the contents of every
 // house, even from the landing. Group by home rather than touching each prop
 // every frame. The roof, walls, panes, doors and silhouettes stay visible.
 sealed class RoomDetails {
  readonly Transform home;
  readonly MeshRenderer[] renderers;
  readonly float cutoff;
  bool hidden;
  public int Count=>renderers.Length;
  public RoomDetails(Transform house,Transform group,float metres,bool smallOnly=false){
   home=house;cutoff=metres;
   var parts=new List<MeshRenderer>();
   foreach(var r in group.GetComponentsInChildren<MeshRenderer>()){
    // A carried item can leave its room. Its visibility belongs to the player.
    if(smallOnly&&(r.bounds.size.sqrMagnitude>13||r.name=="Gable board"||r.name=="Door"||
       r.GetComponentInParent<HouseDoor91>()||
       r.GetComponentInParent<LODGroup>()||r.GetComponentInParent<InteractiveProp17>()))continue;
    if(!r.forceRenderingOff&&!r.GetComponentInParent<Rigidbody>())parts.Add(r);
   }
   renderers=parts.ToArray();
  }
  public void Visit(Vector3 at){
   if(!home)return;
   float distance=hidden?cutoff:cutoff+3;
   Hide((home.position-at).sqrMagnitude>distance*distance);
  }
  public void Hide(bool hide){
   if(hidden==hide)return;
   hidden=hide;
   foreach(var r in renderers)if(r&&(!hide||r.transform.IsChildOf(home)))r.forceRenderingOff=hide;
  }
 }
 readonly List<RoomDetails> rooms=new();
 bool roomsReady;
 // Refresh before the first rendered frame after a checkpoint or camera cut.
 void LateUpdate(){
  // The film camera deliberately has no MainCamera tag. LOD and
  // interior visibility must follow its cuts, even with Miguel far away.
  var current=sequence&&sequence.Playing?sequence.Lens:observer;
  if(!current||!current.isActiveAndEnabled)current=Camera.main;
  if(!current||!current.isActiveAndEnabled)return;
  bool changed=current!=observer;
  if(changed){observer=current;next=0;}
  if(!roomsReady)return;
  var where=observer.transform.position;
  if(!changed&&(where-eye).sqrMagnitude<=16)return;
  eye=where;
  UpdateRooms();
 }
 void UpdateRooms(){
  if(!roomsReady){
   roomsReady=true;
   var street=GameObject.Find("Village homes");
   if(!street)return;
   foreach(Transform home in street.transform){
    var inside=home.Find("RC06 Interior");
    if(!inside)continue;
    rooms.Add(new RoomDetails(home,inside,21));
    var trim=home.Find("RC1184 Details");
    if(trim)rooms.Add(new RoomDetails(home,trim,34));
    // Only small mouldings, hardware and props disappear before the fog.
    var joinery=home.Find("RC93 Joinery");
    if(joinery)rooms.Add(new RoomDetails(home,joinery,37,true));
   }
   var district=GameObject.Find("RC18 World Expansion");
   if(district)foreach(Transform house in district.transform){
    if(!house.name.StartsWith("Residencia norte ")&&house.name!="Comercio local"&&
       house.name!="Posto de investigacao"&&house.name!="Capela secundaria")continue;
    foreach(Transform group in house)
     if(group.name is "RC1184 Details" or "RC41 Details" or "RC1161 Details" or "RC73 Facade" or
        "RC1455 Interior" or "Vida doméstica" or "RC1243 Joinery" or "RC145 Joinery")
      rooms.Add(new RoomDetails(house,group,44,true));
   }
   #if UNITY_EDITOR
   int total=0;foreach(var group in rooms)total+=group.Count;
   Debug.Log($"RC172 distância de detalhe por residência: {rooms.Count} grupos, {total} peças");
   #endif
  }
  foreach(var room in rooms)room.Visit(eye);
 }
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
   float edge=Mathf.Max(88,Mathf.Ceil(RenderSettings.fogEndDistance/8)*8+16);
   if(edge<observer.farClipPlane&&(world<=0||edge<world))world=edge;
  }
  if(Mathf.Approximately(appliedCutoff,range)&&Mathf.Approximately(appliedWorld,world))return;
  var distances=detailView.layerCullDistances;
  distances[detailLayer]=range;distances[0]=world;detailView.layerCullDistances=distances;
  appliedCutoff=range;appliedWorld=world;
 }
 void Start(){sequence=FindAnyObjectByType<Cinematic15>();detailLayer=LayerMask.NameToLayer("Detalhes da vila");originalLod=QualitySettings.lodBias;originalDistance=QualitySettings.shadowDistance;originalLodLevel=QualitySettings.maximumLODLevel;observer=Camera.main;Refresh();
#if UNITY_EDITOR || COLARES_DIAGNOSTICS
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-colaresBenchmark")>=0)
   StartCoroutine(BenchmarkArrival());
#endif
 }
#if UNITY_EDITOR || COLARES_DIAGNOSTICS
 System.Collections.IEnumerator BenchmarkArrival(){
  yield return null;
  var menu=FindAnyObjectByType<Menu16>();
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
#endif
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
 void Update(){float dt=Time.unscaledDeltaTime;seconds+=dt;frames++;smoothMs=Mathf.Lerp(smoothMs,dt*1000,1-Mathf.Exp(-dt*3));windowPeak=Mathf.Max(windowPeak,dt*1000);if(seconds>=1){fps=frames/seconds;ms=1000/Mathf.Max(fps,.01f);peakMs=windowPeak;windowPeak=0;seconds=0;frames=0;if(Time.timeScale>0){float threshold=Application.targetFrameRate>0?Mathf.Min(57,Application.targetFrameRate*.94f):57;
 if(fps<threshold){slowWindows++;fastWindows=0;}else if(fps>threshold+1){fastWindows++;slowWindows=0;}else{slowWindows=fastWindows=0;}if(slowWindows>=3){adaptiveTier=Mathf.Min(2,adaptiveTier+1);slowWindows=0;}if(fastWindows>=12){adaptiveTier=Mathf.Max(0,adaptiveTier-1);fastWindows=0;}}}
#if UNITY_EDITOR || COLARES_DIAGNOSTICS
 if(Tap(Cmd.Stats))visible=!visible;
#endif
 if(Time.unscaledTime<next)return;next=Time.unscaledTime+.5f;
 if(Time.unscaledTime>=refresh){Refresh();refresh=Time.unscaledTime+10;}
 if(sequence&&sequence.Playing)observer=sequence.Lens;
 else if(!observer||!observer.isActiveAndEnabled)observer=Camera.main;
 if(!observer||!observer.isActiveAndEnabled)return;
 eye=observer.transform.position;
 UpdateRooms();
 distantLights=0;

 foreach(var pair in localIntensity){var l=pair.Key;if(!l)continue;float distance=Vector3.Distance(eye,l.transform.position)-l.range;float fade=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(45,70,distance));float wanted=pair.Value*fade;if(!Mathf.Approximately(l.intensity,wanted))l.intensity=wanted;if(fade<.01f)distantLights++;}int quality=QualitySettings.GetQualityLevel();float tier=quality/(float)Mathf.Max(1,QualitySettings.names.Length-1);float range=Mathf.Lerp(18,38,tier);int budget=Mathf.Max(1,Mathf.RoundToInt(Mathf.Lerp(2,8,tier))-adaptiveTier*2);
 budget=View176.Active.shadows switch{0=>0,1=>Mathf.Min(budget,2),3=>Mathf.Min(9,budget+2),_=>budget};
 range*=1-adaptiveTier*.12f;if(lastQuality!=quality){lastQuality=quality;QualitySettings.lodBias=Mathf.Lerp(.7f,1.5f,tier);QualitySettings.shadowDistance=Mathf.Lerp(24,46,tier);QualitySettings.maximumLODLevel=0;}
 // Keep the player's chosen quality preset. Under sustained pressure shorten
 // the render distance of fine foliage and decorative timber, never the terrain.
 SetCutoff(Mathf.Max(23,(Mathf.Lerp(32f,48f,tier)-adaptiveTier*7f)*Mathf.Clamp(View176.Active.distance/180,.72f,1.25f)));
 candidates.Clear();foreach(var pair in originals){var l=pair.Key;if(!l)continue;if(l.isActiveAndEnabled&&(l.transform.position-eye).sqrMagnitude<=range*range)candidates.Add(l);}
 candidates.Sort(CompareDistance);selected.Clear();for(int i=0;i<Mathf.Min(budget,candidates.Count);i++)selected.Add(candidates[i]);activeShadows=0;
 foreach(var pair in originals){var l=pair.Key;if(!l)continue;bool allow=selected.Contains(l);var desired=allow?(View176.Active.shadows==1?LightShadows.Hard:pair.Value):LightShadows.None;if(l.shadows!=desired)l.shadows=desired;if(allow)activeShadows++;}
 }
#if UNITY_EDITOR || COLARES_DIAGNOSTICS
 void OnGUI(){if(!visible)return;int depth=GUI.depth;GUI.depth=-300;Lex.Box(new Rect(Screen.width-255,12,243,214),Lex.Key("Performance.6"));Lex.Label(new Rect(Screen.width-245,36,225,24),fps.ToString("F1")+" FPS | "+ms.ToString("F1")+" ms");Lex.Label(new Rect(Screen.width-245,60,225,24),Lex.Key("Performance.10")+activeShadows+" / "+originals.Count);Lex.Label(new Rect(Screen.width-245,84,225,24),Screen.width+" x "+Screen.height+" | "+Label(Cmd.Stats));Lex.Label(new Rect(Screen.width-245,108,225,24),"LOD: "+QualitySettings.lodBias.ToString("F2")+Lex.Key("Performance.13")+QualitySettings.shadowDistance.ToString("F0")+"m");Lex.Label(new Rect(Screen.width-245,132,225,24),Lex.Key("Performance.15")+peakMs.ToString("F1")+Lex.Key("Performance.16")+adaptiveTier);Lex.Label(new Rect(Screen.width-245,156,225,24),Lex.Key("Performance.17")+(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576L)+" MB");Lex.Label(new Rect(Screen.width-245,180,225,24),Lex.Key("Performance.19")+distantLights);GUI.depth=depth;}
#endif
 void OnDisable(){
  foreach(var room in rooms)room.Hide(false);
  rooms.Clear();roomsReady=false;
  ReleaseCutoff();foreach(var pair in localIntensity)if(pair.Key)pair.Key.intensity=pair.Value;localIntensity.Clear();if(lastQuality>=0){QualitySettings.lodBias=originalLod;QualitySettings.shadowDistance=originalDistance;QualitySettings.maximumLODLevel=originalLodLevel;}foreach(var pair in originals)if(pair.Key)pair.Key.shadows=pair.Value;}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindAnyObjectByType<FoundationPlayer>()&&!FindAnyObjectByType<Performance59>())new GameObject("RC79 Performance").AddComponent<Performance59>();}
}
}
