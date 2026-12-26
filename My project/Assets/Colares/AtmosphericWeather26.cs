using UnityEngine;
namespace Colares {
public sealed class AtmosphericWeather26:MonoBehaviour {
 public ParticleSystem rain; public Light moon; public Light lightning;
 public float Daylight {get;private set;}=1;
 public float cycleSeconds=240; public float intensity; public bool indoors;
 public LayerMask roofMask=~0;
 float elapsed,nextFlash,flashEnd,nextRoof; Camera cam;
 float forestMist;
 public float windStrength; float weatherTarget,nextWeather; bool initialized; float originalMoon,originalFogStart,originalFogEnd; UnityEngine.Rendering.AmbientMode oldAmbientMode; Color oldSky,oldEquator,oldGround; float oldAmbientIntensity; FogMode oldFogMode; Color oldFogColor; float oldFogDensity; float riverMist,quiet,quietUntil,nextQuiet=35; Phenomena12 signal; Investigation11 investigation; StoryExpansion19 expansion;
 Color nightLight;
 internal float Clock=>localTime;
 internal void RestoreClock(float time){
  localTime=Mathf.Clamp01(time);periodSet=Menu16.FreeExploration;
  if(periodSet)Daylight=Sun(localTime);
 }
 bool periodSet;
 Cinematic15 cinema;
 Light[] entries;
 float[] lampSeed;
 float localTime,entryCheck;
 Quaternion initialDirection;
 VillageSet159.Houses village;
 Parish171.Grove parish;
 NightAir159 air;
 float shelter,night;
 static readonly Vector3 MoonBearing=new Vector3(-.9f,.266f,.48f).normalized;
 static readonly int NightShader=Shader.PropertyToID("_ColaresNight");
 static readonly int MoonShader=Shader.PropertyToID("_ColaresMoon");
 public bool Evening=>Daylight<.67f;
 public bool Night=>Daylight<.26f;
 // Campaign beats still own the sky. Exploration instead follows a continuous day.
 public static float Sun(float t){
  float wave=.5f+.5f*Mathf.Cos(t*2*Mathf.PI);
  return Mathf.SmoothStep(0,1,Mathf.InverseLerp(.17f,.85f,wave));
 }
 internal static bool Controlled(string name){
  return name.Contains("porch")||name.Contains("interior")||name.Contains("varanda")||
   name.Contains("lantern")||name.Contains("lamp")||name=="luz da entrada"||name=="luz de leitura";
 }
 float[] entryPower;
 Renderer bridgeRoof;
 bool UnderBridgeRoof(Vector3 eye){
  if(!bridgeRoof||!bridgeRoof.enabled||!bridgeRoof.gameObject.activeInHierarchy)return false;
  var roof=bridgeRoof.bounds;
  return eye.y<roof.max.y&&eye.y>roof.min.y-3&&
   Mathf.Abs(eye.x-roof.center.x)<roof.extents.x-.17f&&Mathf.Abs(eye.z-roof.center.z)<roof.extents.z-.14f;
 }
 public static float Period(int documents)=>documents<2?1:documents<4?.52f:0;
 void Start(){
 // The covered bridge has no roof collider. Block rain without making
 // its open sides count as a room for the story, exposure or ambience.
 bridgeRoof=GameObject.Find("Caminhos 157/Ponte do igarapé/Ponte157-Telha155")?.GetComponent<Renderer>();
 cinema=FindAnyObjectByType<Cinematic15>();
 var prior=FindFirstObjectByType<AmazonWeather082>();
 if(prior&&prior.rain==rain&&prior.moon==moon)prior.enabled=false;
 oldFogMode=RenderSettings.fogMode;oldFogColor=RenderSettings.fogColor;oldFogDensity=RenderSettings.fogDensity;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=new Color(.095f,.145f,.165f);
 if(rain){
  var m=rain.main;
  m.simulationSpace=ParticleSystemSimulationSpace.World;
  m.startSize3D=true;
  m.startSizeX=new ParticleSystem.MinMaxCurve(.0065f,.014f);
  m.startSizeY=new ParticleSystem.MinMaxCurve(.071f,.164f);
  m.startSizeZ=.012f;
  var pr=rain.GetComponent<ParticleSystemRenderer>();
  if(pr){
   pr.renderMode=ParticleSystemRenderMode.Stretch;pr.lengthScale=1.09f;
   pr.velocityScale=.011f;pr.maxParticleSize=.046f;
  }
  var fade=rain.colorOverLifetime;
  var mist=new Gradient();
  mist.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
   new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.14f),new GradientAlphaKey(.82f,.76f),new GradientAlphaKey(0,1)});
  fade.enabled=true;fade.color=mist;
 }
 oldAmbientMode=RenderSettings.ambientMode;oldSky=RenderSettings.ambientSkyColor;oldEquator=RenderSettings.ambientEquatorColor;oldGround=RenderSettings.ambientGroundColor;oldAmbientIntensity=RenderSettings.ambientIntensity;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.264f,.341f,.418f);RenderSettings.ambientEquatorColor=new Color(.153f,.198f,.214f);RenderSettings.ambientGroundColor=new Color(.09f,.10f,.09f);RenderSettings.ambientIntensity=1;originalMoon=moon?moon.intensity:0;
 if(moon){nightLight=moon.color;initialDirection=moon.transform.rotation;}
 var street=GameObject.Find("Village homes");
 if(street&&street.transform.Find("Casa 3/RC06 Interior")){
  var model=Resources.Load<VillageSet159>("Colares/Quintais159");
  if(model)village=new VillageSet159.Houses(model,street.transform,FindAnyObjectByType<OptionalArchive68>());
  else Debug.LogError("Modelos de vila ausentes.");
  var kit=Resources.Load<Parish171>("Colares/Ramal171");
  if(kit)parish=kit.Install(model);
 }
 var lights=new System.Collections.Generic.List<Light>();
 foreach(var lamp in FindObjectsByType<Light>()){
  if(lamp.type!=LightType.Point||lamp==lightning||lamp.GetComponentInParent<FoundationPlayer>())continue;
  if(Controlled(lamp.name.ToLowerInvariant()))lights.Add(lamp);
 }
 lampSeed=lights.ConvertAll(l=>VillageSet159.Houses.WindowSeed(l.transform.position)).ToArray();
 entries=lights.ToArray();entryPower=lights.ConvertAll(l=>l.intensity).ToArray();
 if(street)air=new NightAir159(transform,entries);
 originalFogStart=RenderSettings.fogStartDistance;originalFogEnd=RenderSettings.fogEndDistance;signal=FindFirstObjectByType<Phenomena12>();investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();initialized=true;weatherTarget=.15f;nextWeather=25;}
 readonly RaycastHit[] roofHits=new RaycastHit[24];
 static bool Cover(Collider hit){
  string label=hit.name;
  bool Contains(string part)=>label.IndexOf(part,System.StringComparison.OrdinalIgnoreCase)>=0;
  return label=="Cobertura da peixaria"||Contains("roof")||Contains("telhado")||Contains("ceiling")||Contains("awning")||Contains("porch canopy")||
   Contains("canopy")&&hit.transform.parent&&hit.transform.parent.name.StartsWith("Casa ",System.StringComparison.Ordinal);
 }
 bool Sheltered(Vector3 pos){
  int count=Physics.RaycastNonAlloc(pos,Vector3.up,roofHits,12,roofMask,QueryTriggerInteraction.Ignore);
  for(int i=0;i<count;i++)if(Cover(roofHits[i].collider))return true;
  if(count==roofHits.Length)
   foreach(var hit in Physics.RaycastAll(pos,Vector3.up,12,roofMask,QueryTriggerInteraction.Ignore))
    if(Cover(hit.collider))return true;
  return false;
 }
  float nextRainSettings; bool wasCovered;
 void Update(){
 float dt=Time.deltaTime;if(dt<=0)return;elapsed+=dt;
 if(elapsed>=nextWeather){weatherTarget=Random.value<.35f?Random.Range(0f,.2f):Random.Range(.35f,1f);nextWeather=elapsed+Random.Range(45f,Mathf.Max(46,cycleSeconds*.5f));}
 intensity=Mathf.MoveTowards(intensity,weatherTarget,dt*.025f);windStrength=Mathf.Lerp(.15f,1f,intensity)*(.8f+.2f*Mathf.PerlinNoise(elapsed*.3f,0));
 cam=cinema&&cinema.Playing?cinema.Lens:InteractionFocus120.View();if(!cam)cam=Camera.main;
 int count=investigation?investigation.Pace:0;
 bool free=Menu16.FreeExploration;
 if(!periodSet){Daylight=free?1:Period(count);periodSet=true;}
 // Advance the campaign clock across a cut too. A river scene must not inherit daylight
 // just because the previous document was opened and the player is watching the film.
 if(!free&&cinema&&cinema.Playing&&cinema.ActiveSequence<9)
  Daylight=Mathf.MoveTowards(Daylight,Period(count),dt/5.5f);
 else if((!cinema||!cinema.Playing)&&!StoryEvents1211.Active&&(!signal||!signal.SignalActive)&&!VillageDialogue10.Speaking){
  if(free&&AnomalyDirector.Current<AnomalyDirector.NightStart)localTime=Mathf.Repeat(localTime+dt/Mathf.Max(120,cycleSeconds),1);
  Daylight=Mathf.MoveTowards(Daylight,free?Sun(localTime):Period(count),dt/22);
 }
 shelter=Mathf.MoveTowards(shelter,indoors?1:0,dt*1.6f);
 ApplyPeriod(Daylight);
 village?.Tick(Daylight,windStrength,cam);
 float progress=Mathf.Clamp01(((investigation?investigation.collected:0)+(expansion?expansion.progress:0))/16f);if(elapsed>=nextQuiet){quietUntil=elapsed+Random.Range(5f,12f);nextQuiet=quietUntil+Random.Range(35f,85f);}quiet=Mathf.MoveTowards(quiet,elapsed<quietUntil?1:0,dt*.25f);riverMist=Mathf.MoveTowards(riverMist,cam&&!indoors?Mathf.Clamp01((-cam.transform.position.x-30)/25f):0,dt*.35f);
 if(cam&&elapsed>=nextRoof){nextRoof=elapsed+.09f;indoors=Sheltered(cam.transform.position+Vector3.up*.15f);}
 if(rain){
  if(cam)rain.transform.position=cam.transform.position+Vector3.up*9;
  bool covered=indoors||(cam&&(UnderBridgeRoof(cam.transform.position)||village!=null&&village.UnderCover(cam.transform.position)));
  if(covered!=wasCovered){
   nextRainSettings=0;
   if(covered)rain.Clear();
   wasCovered=covered;
  }
  if(elapsed>=nextRainSettings){
   nextRainSettings=elapsed+.15f;
   float quality=QualitySettings.GetQualityLevel()/(float)Mathf.Max(1,QualitySettings.count-1);
   var main=rain.main;
   main.maxParticles=Mathf.RoundToInt(Mathf.Lerp(1000,2200,quality));
   Color tint=Color.Lerp(new Color(.345f,.451f,.542f),new Color(.598f,.664f,.683f),Daylight);
   tint.a=Mathf.Lerp(.126f,.237f,intensity);
   main.startColor=tint;
   var em=rain.emission;
   em.rateOverTime=covered?0:intensity*Mathf.Lerp(350,650,quality)*(1-quiet*.65f);
   var velocity=rain.velocityOverLifetime;
   velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;
   velocity.x=new ParticleSystem.MinMaxCurve(windStrength*3.1f);
   velocity.z=new ParticleSystem.MinMaxCurve(windStrength*(.7f+.41f*Mathf.Sin(elapsed*.71f)));
  }
 }

 // Denser humid air underneath the canopy. Smooth transitions at the edge of the clearing.
 float canopy=cam&&!indoors?Mathf.SmoothStep(0,1,Mathf.InverseLerp(23,70,cam.transform.position.x)):0;
 float north=cam&&parish!=null?Parish171.Influence(cam.transform.position):0;
 canopy=Mathf.Max(canopy,north*(1-shelter*.8f));
 forestMist=Mathf.MoveTowards(forestMist,canopy,dt*.3f);
 float mist=Mathf.Clamp01(intensity*.65f+riverMist*.34f+progress*.10f+forestMist*.42f+
     (signal?signal.SignalStrength*.12f:0));
 RenderSettings.fogStartDistance=Mathf.Lerp(34,11,mist)+Daylight*10;
 RenderSettings.fogEndDistance=Mathf.Lerp(151,69,mist)+Daylight*22;
 float bank=night*(1-shelter);
 RenderSettings.fogStartDistance=Mathf.Lerp(RenderSettings.fogStartDistance,Mathf.Lerp(22,7,mist),bank);
 RenderSettings.fogEndDistance=Mathf.Lerp(RenderSettings.fogEndDistance,Mathf.Lerp(114,54,mist),bank);
 var humid=Color.Lerp(new Color(.069f,.15f,.163f),new Color(.482f,.612f,.519f),Daylight);
 RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,humid,forestMist*.66f);
 RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,new(.102f,.188f,.229f),bank*riverMist*.6f);
 if(north>0){
  float air=north*(1-shelter*.81f);
  RenderSettings.fogStartDistance=Mathf.Lerp(RenderSettings.fogStartDistance,Mathf.Lerp(5,14,Daylight),air);
  RenderSettings.fogEndDistance=Mathf.Lerp(RenderSettings.fogEndDistance,Mathf.Lerp(46,78,Daylight)-intensity*11,air);
  RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,Color.Lerp(new Color(.054f,.106f,.135f),new Color(.38f,.55f,.472f),Daylight),air*.65f);
  if(moon)moon.intensity*=1-air*.165f;
 }
 if(lightning){if(intensity>.78f&&!AnomalyDirector.Active&&!StoryEvents1211.Active&&elapsed>=nextFlash){flashEnd=elapsed+.22f;nextFlash=elapsed+Random.Range(12f,28f);}lightning.intensity=elapsed<flashEnd?Mathf.Sin(Mathf.Clamp01((flashEnd-elapsed)/.22f)*Mathf.PI)*(AmbientSound130.ReduceFlashes?.18f:1.8f):0;}
 }
 public void ApplyPeriod(float day){
  float amber=Mathf.Max(0,1-Mathf.Abs(day-.52f)*2.1f);
  Shader.SetGlobalFloat("_ColaresDay",day);
  night=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.015f,.54f,day));
  float airStill=Mathf.Max(AnomalyDirector.Hush,StoryEvents1211.Stillness);
  float reduced=AmbientSound130.ReduceFlashes?.28f:1;
  float veil=night*(1-.4f*intensity-.21f*airStill*reduced);
  var bearing=Quaternion.AngleAxis(Menu16.FreeExploration?Mathf.Sin(localTime*2*Mathf.PI)*14:0,Vector3.up)*MoonBearing;
  Shader.SetGlobalVector(NightShader,new Vector4(night,intensity,airStill,shelter));
  Shader.SetGlobalVector(MoonShader,new Vector4(bearing.x,bearing.y,bearing.z,veil));
  air?.Show(night>.001f);
  float disturbance=Phenomena12.Disturbance*(AmbientSound130.ReduceFlashes?.28f:1);
  Shader.SetGlobalFloat("_ColaresWind",windStrength*(1-.86f*Mathf.Max(disturbance,airStill)));
  if(moon){
   float orbit=Menu16.FreeExploration?Mathf.Sin(localTime*2*Mathf.PI):1-day;
   var sun=Quaternion.AngleAxis(orbit*39f,Vector3.up)*initialDirection;
   moon.transform.rotation=Quaternion.Slerp(sun,Quaternion.LookRotation(-bearing),night);
   moon.color=Color.Lerp(Color.Lerp(nightLight,new Color(1,.93f,.76f),day),new Color(1,.57f,.32f),amber*.82f);
   moon.color=Color.Lerp(moon.color,new(.59f,.77f,1f),night);
   moon.intensity=Mathf.Lerp(Mathf.Max(.76f,originalMoon),2.15f,day)*(1-.32f*intensity);
   moon.intensity=Mathf.Lerp(moon.intensity,1.04f*veil,night);
  }
  RenderSettings.fogColor=Color.Lerp(Color.Lerp(new Color(.081f,.129f,.161f),new Color(.594f,.685f,.682f),day),new Color(.62f,.35f,.25f),amber*.78f);
  RenderSettings.ambientSkyColor=Color.Lerp(new Color(.264f,.341f,.418f),new Color(.78f,.84f,.91f),day);
  RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.153f,.198f,.214f),new Color(.607f,.586f,.468f),day);
  RenderSettings.ambientGroundColor=Color.Lerp(new Color(.09f,.10f,.09f),new Color(.43f,.38f,.29f),day);
  float room=night*shelter;
  RenderSettings.ambientSkyColor=Color.Lerp(RenderSettings.ambientSkyColor,new(.176f,.276f,.412f),night);
  RenderSettings.ambientEquatorColor=Color.Lerp(RenderSettings.ambientEquatorColor,new(.113f+.035f*room,.161f,.219f),night);
  RenderSettings.ambientGroundColor=Color.Lerp(RenderSettings.ambientGroundColor,new(.078f+.046f*room,.081f+.016f*room,.094f),night);
  // Diffuse light from the yard, with a warmer bounce under the eaves.
  // Do not change the wattage or switch state of any household lamp.
  var reflected=Color.Lerp(new Color(.033f,.027f,.021f),new Color(.075f,.062f,.047f),day);
  RenderSettings.ambientEquatorColor+=reflected*shelter;
  RenderSettings.ambientGroundColor+=reflected*(shelter*.82f);
  RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,new Color(.25f,.367f,.388f),
   riverMist*(.116f+.21f*intensity)*(1-.78f*night));
  if(disturbance>0){
   RenderSettings.ambientEquatorColor=Color.Lerp(RenderSettings.ambientEquatorColor,new Color(.37f,.58f,.54f),disturbance*.45f);
   RenderSettings.fogColor=Color.Lerp(RenderSettings.fogColor,new Color(.19f,.34f,.37f),disturbance*.36f);
  }
  if(entries!=null&&Time.time>=entryCheck&&(!StoryEvents1211.Active||StoryEvents1211.Vigil)&&(!signal||!signal.SignalActive)){
   entryCheck=Time.time+.068f;
   for(int i=0;i<entries.Length;i++){
    var entry=entries[i];if(!entry)continue;
    var p=entry.transform.position;
    float distance=cam?Vector3.Distance(cam.transform.position,p)-entry.range:0;
    float fade=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(45,70,distance));
    entry.intensity=entryPower[i]*fade*VillageSet159.Houses.Power(day,lampSeed[i],p);
   }
  }
 }
 void LateUpdate(){parish?.Draw(cam);}
 void OnDestroy(){air?.Dispose();village?.Dispose();parish?.Dispose();}
 void OnDisable(){
 air?.Show(false);
 Shader.SetGlobalVector(NightShader,Vector4.zero);
 Shader.SetGlobalVector(MoonShader,Vector4.zero);
 Shader.SetGlobalFloat("_ColaresDay",0);
 if(entries!=null)for(int i=0;i<entries.Length;i++)if(entries[i])entries[i].intensity=entryPower[i];
 if(moon&&initialized){moon.color=nightLight;moon.transform.rotation=initialDirection;}
 if(lightning)lightning.intensity=0;if(initialized){RenderSettings.fogMode=oldFogMode;RenderSettings.fogColor=oldFogColor;RenderSettings.fogDensity=oldFogDensity;RenderSettings.ambientMode=oldAmbientMode;RenderSettings.ambientSkyColor=oldSky;RenderSettings.ambientEquatorColor=oldEquator;RenderSettings.ambientGroundColor=oldGround;RenderSettings.ambientIntensity=oldAmbientIntensity;if(moon)moon.intensity=originalMoon;RenderSettings.fogStartDistance=originalFogStart;RenderSettings.fogEndDistance=originalFogEnd;}}
}
}