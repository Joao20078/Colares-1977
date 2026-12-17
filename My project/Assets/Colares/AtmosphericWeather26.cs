using UnityEngine;
namespace Colares {
public sealed class AtmosphericWeather26:MonoBehaviour {
 public ParticleSystem rain; public Light moon; public Light lightning;
 public float cycleSeconds=240; public float intensity; public bool indoors;
 public LayerMask roofMask=~0;
 float elapsed,nextFlash,flashEnd,nextRoof; Camera cam;
 public float windStrength; float weatherTarget,nextWeather; bool initialized; float originalMoon,originalFogStart,originalFogEnd;
 void Start(){originalMoon=moon?moon.intensity:0;originalFogStart=RenderSettings.fogStartDistance;originalFogEnd=RenderSettings.fogEndDistance;initialized=true;weatherTarget=.15f;nextWeather=25;}
 bool Sheltered(Vector3 pos){foreach(var hit in Physics.RaycastAll(pos,Vector3.up,12,roofMask,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(n.Contains("roof")||n.Contains("telhado")||n.Contains("ceiling")||n.Contains("canopy")&&hit.collider.transform.parent&&hit.collider.transform.parent.name.StartsWith("Casa ")||n.Contains("awning")||n.Contains("porch canopy"))return true;}return false;}
 ParticleSystem.Particle[] drops;
 void Update(){
 float dt=Time.deltaTime;if(dt<=0)return;elapsed+=dt;
 if(elapsed>=nextWeather){weatherTarget=Random.value<.35f?Random.Range(0f,.2f):Random.Range(.35f,1f);nextWeather=elapsed+Random.Range(45f,Mathf.Max(46,cycleSeconds*.5f));}
 intensity=Mathf.MoveTowards(intensity,weatherTarget,dt*.025f);windStrength=Mathf.Lerp(.15f,1f,intensity)*(.8f+.2f*Mathf.PerlinNoise(elapsed*.3f,0));
 cam=InteractionFocus120.View();if(!cam)cam=Camera.main;
 if(cam&&elapsed>=nextRoof){nextRoof=elapsed+.2f;indoors=Sheltered(cam.transform.position+Vector3.up*.15f);}
 if(rain){var main=rain.main;main.maxParticles=3500;if(cam)rain.transform.position=cam.transform.position+Vector3.up*9;var em=rain.emission;em.rateOverTime=indoors?0:intensity*1100;var velocity=rain.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;velocity.x=new ParticleSystem.MinMaxCurve(windStrength*3.1f);velocity.z=new ParticleSystem.MinMaxCurve(windStrength*.7f);if(indoors&&rain.particleCount>0)rain.Clear();}
 if(moon)moon.intensity=Mathf.Lerp(originalMoon,originalMoon*.45f,intensity);
 RenderSettings.fogStartDistance=Mathf.Lerp(originalFogStart,Mathf.Max(2,originalFogStart*.55f),intensity);RenderSettings.fogEndDistance=Mathf.Lerp(originalFogEnd,Mathf.Max(18,originalFogEnd*.65f),intensity);
 if(lightning){if(intensity>.78f&&elapsed>=nextFlash){flashEnd=elapsed+.22f;nextFlash=elapsed+Random.Range(12f,28f);}lightning.intensity=elapsed<flashEnd?Mathf.Sin(Mathf.Clamp01((flashEnd-elapsed)/.22f)*Mathf.PI)*1.8f:0;}
 }
 void OnDisable(){if(lightning)lightning.intensity=0;if(initialized){if(moon)moon.intensity=originalMoon;RenderSettings.fogStartDistance=originalFogStart;RenderSettings.fogEndDistance=originalFogEnd;}}
}
}