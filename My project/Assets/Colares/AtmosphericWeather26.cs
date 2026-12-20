using UnityEngine;
namespace Colares {
public sealed class AtmosphericWeather26:MonoBehaviour {
 public ParticleSystem rain; public Light moon; public Light lightning;
 public float Daylight {get;private set;}=1;
 public float cycleSeconds=240; public float intensity; public bool indoors;
 public LayerMask roofMask=~0;
 float elapsed,nextFlash,flashEnd,nextRoof; Camera cam;
 public float windStrength; float weatherTarget,nextWeather; bool initialized; float originalMoon,originalFogStart,originalFogEnd; UnityEngine.Rendering.AmbientMode oldAmbientMode; Color oldSky,oldEquator,oldGround; float oldAmbientIntensity; FogMode oldFogMode; Color oldFogColor; float oldFogDensity; float riverMist,quiet,quietUntil,nextQuiet=35; Phenomena12 signal; Investigation11 investigation; StoryExpansion19 expansion;
 void Start(){
 var prior=FindFirstObjectByType<AmazonWeather082>();
 if(prior&&prior.rain==rain&&prior.moon==moon)prior.enabled=false;
 oldFogMode=RenderSettings.fogMode;oldFogColor=RenderSettings.fogColor;oldFogDensity=RenderSettings.fogDensity;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=new Color(.095f,.145f,.165f);if(rain){var m=rain.main;m.startSize3D=true;m.startSizeX=new ParticleSystem.MinMaxCurve(.009f,.018f);m.startSizeY=new ParticleSystem.MinMaxCurve(.12f,.24f);m.startSizeZ=.012f;var pr=rain.GetComponent<ParticleSystemRenderer>();if(pr){pr.renderMode=ParticleSystemRenderMode.Stretch;pr.lengthScale=1.1f;pr.velocityScale=.025f;}}oldAmbientMode=RenderSettings.ambientMode;oldSky=RenderSettings.ambientSkyColor;oldEquator=RenderSettings.ambientEquatorColor;oldGround=RenderSettings.ambientGroundColor;oldAmbientIntensity=RenderSettings.ambientIntensity;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.24f,.29f,.34f);RenderSettings.ambientEquatorColor=new Color(.15f,.18f,.20f);RenderSettings.ambientGroundColor=new Color(.09f,.10f,.09f);RenderSettings.ambientIntensity=1;originalMoon=moon?moon.intensity:0;originalFogStart=RenderSettings.fogStartDistance;originalFogEnd=RenderSettings.fogEndDistance;signal=FindFirstObjectByType<Phenomena12>();investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();initialized=true;weatherTarget=.15f;nextWeather=25;}
 bool Sheltered(Vector3 pos){foreach(var hit in Physics.RaycastAll(pos,Vector3.up,12,roofMask,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(n.Contains("roof")||n.Contains("telhado")||n.Contains("ceiling")||n.Contains("canopy")&&hit.collider.transform.parent&&hit.collider.transform.parent.name.StartsWith("Casa ")||n.Contains("awning")||n.Contains("porch canopy"))return true;}return false;}
 float nextRainSettings; bool wasIndoors;
 void Update(){
 float dt=Time.deltaTime;if(dt<=0)return;elapsed+=dt;
 if(elapsed>=nextWeather){weatherTarget=Random.value<.35f?Random.Range(0f,.2f):Random.Range(.35f,1f);nextWeather=elapsed+Random.Range(45f,Mathf.Max(46,cycleSeconds*.5f));}
 intensity=Mathf.MoveTowards(intensity,weatherTarget,dt*.025f);windStrength=Mathf.Lerp(.15f,1f,intensity)*(.8f+.2f*Mathf.PerlinNoise(elapsed*.3f,0));
 cam=InteractionFocus120.View();if(!cam)cam=Camera.main;
 int count=investigation?investigation.Total:0;
 if(!StoryEvents1211.Active&&(!signal||!signal.SignalActive)&&!VillageDialogue10.Speaking)
  Daylight=Mathf.MoveTowards(Daylight,count<2?1:count<4?.52f:0,dt/22);
 float progress=Mathf.Clamp01(((investigation?investigation.collected:0)+(expansion?expansion.progress:0))/16f);if(elapsed>=nextQuiet){quietUntil=elapsed+Random.Range(5f,12f);nextQuiet=quietUntil+Random.Range(35f,85f);}quiet=Mathf.MoveTowards(quiet,elapsed<quietUntil?1:0,dt*.25f);riverMist=Mathf.MoveTowards(riverMist,cam&&!indoors?Mathf.Clamp01((-cam.transform.position.x-30)/25f):0,dt*.35f);
 if(cam&&elapsed>=nextRoof){nextRoof=elapsed+.09f;indoors=Sheltered(cam.transform.position+Vector3.up*.15f);}
 if(rain){if(cam)rain.transform.position=cam.transform.position+Vector3.up*9;if(indoors!=wasIndoors){nextRainSettings=0;if(indoors)rain.Clear();}wasIndoors=indoors;if(elapsed>=nextRainSettings){nextRainSettings=elapsed+.15f;float quality=QualitySettings.GetQualityLevel()/(float)Mathf.Max(1,QualitySettings.names.Length-1);var main=rain.main;main.maxParticles=Mathf.RoundToInt(Mathf.Lerp(1000,2200,quality));main.startColor=new Color(.46f,.56f,.63f,.22f);var em=rain.emission;em.rateOverTime=indoors?0:intensity*Mathf.Lerp(350,650,quality)*(1-quiet*.65f);var velocity=rain.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;velocity.x=new ParticleSystem.MinMaxCurve(windStrength*3.1f);velocity.z=new ParticleSystem.MinMaxCurve(windStrength*.7f);}}
 if(moon)moon.intensity=Mathf.Lerp(Mathf.Max(.8f,originalMoon),Mathf.Max(.48f,originalMoon*.75f),intensity)*(1-progress*.08f);
 float mist=Mathf.Clamp01(intensity*.65f+riverMist*.25f+progress*.10f+(signal?signal.SignalStrength*.12f:0));RenderSettings.fogStartDistance=Mathf.Lerp(35f,20f,mist);RenderSettings.fogEndDistance=Mathf.Lerp(150f,85f,mist);
 if(lightning){if(intensity>.78f&&elapsed>=nextFlash){flashEnd=elapsed+.22f;nextFlash=elapsed+Random.Range(12f,28f);}lightning.intensity=elapsed<flashEnd?Mathf.Sin(Mathf.Clamp01((flashEnd-elapsed)/.22f)*Mathf.PI)*(AmbientSound130.ReduceFlashes?.18f:1.8f):0;}
 }
 void OnDisable(){if(lightning)lightning.intensity=0;if(initialized){RenderSettings.fogMode=oldFogMode;RenderSettings.fogColor=oldFogColor;RenderSettings.fogDensity=oldFogDensity;RenderSettings.ambientMode=oldAmbientMode;RenderSettings.ambientSkyColor=oldSky;RenderSettings.ambientEquatorColor=oldEquator;RenderSettings.ambientGroundColor=oldGround;RenderSettings.ambientIntensity=oldAmbientIntensity;if(moon)moon.intensity=originalMoon;RenderSettings.fogStartDistance=originalFogStart;RenderSettings.fogEndDistance=originalFogEnd;}}
}
}