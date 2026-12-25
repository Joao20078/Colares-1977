using UnityEngine;
namespace Colares {
public sealed class Phenomena12 : MonoBehaviour {
 public Investigation11 investigation;
 public Transform apparition;
 public Light glow;
 public AudioSource tone;
 public Light[] villageLights;
 public VillageResident10[] residents;
 public bool SignalActive=>running;
 float[] intensities,speeds;
 int stage;
 float elapsed,delay=-1,thoughtUntil;
 float seed; public float SignalStrength {get;private set;}
 bool running;
 public static float Disturbance=>Mathf.Max(AnomalyDirector.Noise,Mathf.Max(Interference,CinematicAtmosphere133.Strength));
 public static float Wildlife=>(1-Mathf.Max(AnomalyDirector.Hush,StoryEvents1211.Stillness))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.06f,.5f,Disturbance)));
 public const string SeenKey="Colares.Luzes151";
 public static float RestUntil {get;private set;}
 public static void Rest(float delay){RestUntil=Mathf.Max(RestUntil,Time.time+delay);}
 public static readonly string[] Notes={
  Lex.Key("Phenomena.0"),
  Lex.Key("Phenomena.1"),
  Lex.Key("Phenomena.2"),
  Lex.Key("Phenomena.3"),
  Lex.Key("Phenomena.4")};
 AtmosphericWeather26 weather;
 int seen;
 
 Vector3 origin,baseScale;
 Color baseColor; Renderer signalRenderer; MaterialPropertyBlock signalBlock; Light spill;
 StoryExpansion19 expansion; Cinematic15 cinematic; Light reflection; public static float Interference {get;private set;}
 readonly int[] thresholds={2,5,8,11,14};
 readonly float[] durations={22,26,30,24,32};
 readonly Vector3[] origins={new Vector3(-85,11,-32),new Vector3(35,3.7f,30),new Vector3(-80,12,-32),new Vector3(105,6,22),new Vector3(-20,23,170)};
 readonly string[] thoughts={Lex.Key("Phenomena.5"),Lex.Key("Phenomena.6"),Lex.Key("Phenomena.7"),Lex.Key("Phenomena.8"),Lex.Key("Phenomena.9")};
 Material halo;
 void OnDestroy(){if(halo)Destroy(halo);}
 void Start(){
 if(!GetComponent<AnomalyDirector>())gameObject.AddComponent<AnomalyDirector>();
 RestUntil=0;weather=FindAnyObjectByType<AtmosphericWeather26>();seen=Campaign163.GetInt(SeenKey,0);
 while(stage<thresholds.Length&&(seen&(1<<stage))!=0)stage++;
 AmbientSound130.Route(tone,AmbientSound130.Bus.Fenomenos);Interference=0;cinematic=FindFirstObjectByType<Cinematic15>();expansion=FindFirstObjectByType<StoryExpansion19>();if(apparition){baseScale=apparition.localScale;apparition.gameObject.SetActive(false);}if(glow)baseColor=glow.color;if(apparition){signalRenderer=apparition.GetComponentInChildren<Renderer>(true);signalBlock=new MaterialPropertyBlock();
 var shader=Resources.Load<Shader>("ColaresHalo");
 if(shader&&shader.isSupported&&signalRenderer){
  var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
  quad.name="Clarão difuso";quad.transform.SetParent(apparition,false);
  quad.GetComponent<Collider>().enabled=false;Destroy(quad.GetComponent<Collider>());
  signalRenderer.enabled=false;signalRenderer=quad.GetComponent<Renderer>();
  signalRenderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  halo=new Material(shader);signalRenderer.sharedMaterial=halo;
 }
 var o=new GameObject("RC103 Green atmospheric spill");o.transform.SetParent(transform,false);spill=o.AddComponent<Light>();spill.type=LightType.Point;spill.color=new Color(.42f,1f,.58f);spill.range=22;spill.intensity=0;spill.shadows=LightShadows.None;var ro=new GameObject("RC123 River glow");ro.transform.SetParent(transform,false);reflection=ro.AddComponent<Light>();reflection.type=LightType.Point;reflection.range=14;reflection.intensity=0;reflection.shadows=LightShadows.None;}}
 void Capture(){intensities=new float[villageLights==null?0:villageLights.Length];for(int i=0;i<intensities.Length;i++)if(villageLights[i])intensities[i]=villageLights[i].intensity;speeds=new float[residents==null?0:residents.Length];for(int i=0;i<speeds.Length;i++)if(residents[i])speeds[i]=residents[i].speed;}
 void BeginSignal(Camera cam){
 Capture();seed=Random.Range(0f,100f);running=true;AmbientSound130.Play(AmbientSound130.Cue.Signal,AmbientSound130.Bus.Fenomenos);elapsed=0;origin=origins[stage];
 // Keep the river sightings on the water and the forest sightings near the current trail.
 var eye=cam.transform.position;
 if(stage==0||stage==2)origin.z=Mathf.Clamp(eye.z+18,-74,252);
 if(stage==1||stage==3)origin=new Vector3(Mathf.Clamp(eye.x+37,27,138),origin.y,Mathf.Clamp(eye.z+20,-75,193));
 apparition.position=origin;apparition.gameObject.SetActive(true);if(tone&&tone.clip)tone.Play();thoughtUntil=Time.time+5;
 }
 void Update(){
 if(!investigation||!apparition||Time.timeScale<=0)return;
 if(!running){
 if(stage>=thresholds.Length)return;
 int progress=investigation.collected+(expansion?expansion.progress:0);
 if(progress<thresholds[stage]||Time.time<RestUntil||CinematicAtmosphere133.Visible||AnomalyDirector.Active||(!Menu16.FreeExploration&&(investigation.Total>=16||investigation.LeavingRoom)))return;
 if(weather&&weather.Daylight>.65f)return;
 if(delay<0)delay=Random.Range(Mathf.Lerp(12,5,progress/16f),Mathf.Lerp(24,12,progress/16f));
 if((cinematic&&cinematic.Playing)||Cinematic15.ClosedFrame==Time.frameCount||StoryEvents1211.Active||StoryEvents1211.InField||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||OptionalArchive68.IsOpen)return;var cam=InteractionFocus120.View();if(!cam)return;
 delay-=Time.deltaTime;if(delay>0)return;
 BeginSignal(cam);
 }
 if((cinematic&&cinematic.Playing)||VillageDialogue10.Speaking||Locations1213.IsOpen||Inventory1202.IsOpen||Notebook107.IsOpen||OptionalArchive68.IsOpen){Restore();running=false;delay=8;return;}
 elapsed+=Time.deltaTime;float f=Mathf.Clamp01(elapsed/durations[stage]);float envelope=Mathf.Sin(f*Mathf.PI);
 float travel=stage==1||stage==3?8:18;
 float drift=Mathf.PerlinNoise(seed,elapsed*.24f)*2-1;float lift=Mathf.PerlinNoise(seed+17,elapsed*.38f)*2-1;float pulse=.78f+.22f*Mathf.PerlinNoise(seed+42,elapsed*.8f);SignalStrength=envelope*pulse;Interference=SignalStrength;Color hue=stage==0?new Color(.72f,.94f,1f):stage==2?new Color(.85f,1f,.76f):stage==4?new Color(.85f,.94f,1f):new Color(.42f,1f,.58f);
 apparition.position=origin+new Vector3(Mathf.Sin(f*Mathf.PI)*travel+drift*3*envelope,Mathf.Sin(f*Mathf.PI*2)*2+lift*1.8f*envelope,f*(stage==4?-18:12));
 if(stage==1)apparition.position=origin+new Vector3(drift*5,Mathf.Sin(f*6.28f)*1.5f,f*9);if(stage==2)apparition.position=origin+new Vector3(Mathf.Sin(f*3.14f)*14,-5*envelope,f*12);if(stage==4)apparition.position=origin+new Vector3(drift*2,4*envelope,-18*f);Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(apparition.position.x,apparition.position.y,apparition.position.z,SignalStrength*(AmbientSound130.ReduceFlashes?.4f:1)));if(reflection){reflection.transform.position=new Vector3(apparition.position.x,.1f,apparition.position.z);reflection.color=hue;reflection.intensity=(stage==0||stage==2)?SignalStrength*3:0;}
 apparition.localScale=baseScale*(.45f+envelope*.8f)*Mathf.Lerp(.85f,1.15f,pulse);
 if(glow){glow.intensity=SignalStrength*(AmbientSound130.ReduceFlashes?3:9);glow.color=Color.Lerp(baseColor,hue,envelope);}if(spill){spill.transform.position=apparition.position;spill.intensity=SignalStrength*(AmbientSound130.ReduceFlashes?1:5);spill.color=hue;}if(signalRenderer){signalRenderer.GetPropertyBlock(signalBlock);hue.a=Mathf.SmoothStep(0,1,SignalStrength*3)*(AmbientSound130.ReduceFlashes?.64f:1);signalBlock.SetColor("_BaseColor",hue);signalBlock.SetColor("_EmissionColor",hue*(1+SignalStrength*(AmbientSound130.ReduceFlashes?1:4)));signalRenderer.SetPropertyBlock(signalBlock);}
 for(int i=0;i<intensities.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i]*(1-SignalStrength*(AmbientSound130.ReduceFlashes?.12f:.55f));
 for(int i=0;i<speeds.Length;i++)if(residents[i])residents[i].speed=speeds[i]*(1-envelope);
 if(f>=1){
  seen|=1<<stage;
  Campaign163.SetInt(SeenKey,seen);PlayerPrefs.Save();
  Restore();stage++;running=false;delay=-1;Rest(24);
 }
 }
 void OnGUI(){if(!running||Time.timeScale<=0||Time.time>thoughtUntil||VillageDialogue10.Speaking)return;var style=new GUIStyle(Lex.Style(GUI.skin.label)){alignment=TextAnchor.MiddleCenter,wordWrap=true,fontSize=Mathf.Clamp(Screen.height/42,14,24)};style.normal.textColor=new Color(.9f,.87f,.76f);Lex.Label(new Rect(20,Screen.height*.76f,Screen.width-40,60),thoughts[stage],style);}
 void Restore(){Shader.SetGlobalVector("_ColaresGlimmer",Vector4.zero);SignalStrength=0;Interference=0;if(reflection)reflection.intensity=0;if(spill)spill.intensity=0;if(signalRenderer)signalRenderer.SetPropertyBlock(null);if(apparition){apparition.localScale=baseScale;apparition.gameObject.SetActive(false);}if(glow){glow.intensity=0;glow.color=baseColor;}if(tone)tone.Stop();if(intensities!=null)for(int i=0;i<intensities.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i];if(speeds!=null)for(int i=0;i<speeds.Length;i++)if(residents[i])residents[i].speed=speeds[i];}
 public void RecordWindow()=>RecordObservation(32);
 public void RecordObservation(int bit){
  seen|=bit;Campaign163.SetInt(SeenKey,seen);PlayerPrefs.Save();
 }
 internal void RestoreEvents(){
  GetComponent<AnomalyDirector>()?.ResetSession(false);
  if(running)Restore();
  running=false;delay=-1;stage=0;thoughtUntil=0;RestUntil=Time.time+5;
  seen=Campaign163.GetInt(SeenKey);
  while(stage<thresholds.Length&&(seen&(1<<stage))!=0)stage++;
 }
 public void ResetStory(){GetComponent<AnomalyDirector>()?.ResetSession(true);if(running)Restore();running=false;delay=-1;stage=0;thoughtUntil=0;seen=0;RestUntil=0;Campaign163.DeleteKey(SeenKey);}
 void OnDisable(){if(running){Restore();running=false;delay=-1;}}
}
}