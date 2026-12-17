using UnityEngine;
namespace Colares {
public sealed class AtmosphericWeather26:MonoBehaviour {
 public ParticleSystem rain; public Light moon; public Light lightning;
 public float cycleSeconds=240; public float intensity; public bool indoors;
 public LayerMask roofMask=~0;
 float elapsed,nextFlash,flashEnd,nextRoof; Camera cam;
 ParticleSystem.Particle[] drops;
 void Update(){
 float dt=Time.deltaTime;if(dt<=0)return;elapsed+=dt;
 float phase=Mathf.Repeat(elapsed/Mathf.Max(60,cycleSeconds),1);
 float target=Mathf.SmoothStep(0,1,Mathf.Sin(phase*Mathf.PI*2-Mathf.PI*.5f)*.5f+.5f);
 intensity=Mathf.MoveTowards(intensity,target,dt*.12f);
 cam=Camera.main;
 if(cam&&elapsed>=nextRoof){nextRoof=elapsed+.2f;indoors=Physics.Raycast(cam.transform.position+Vector3.up*.15f,Vector3.up,12,roofMask,QueryTriggerInteraction.Ignore);}
 if(rain){if(cam)rain.transform.position=cam.transform.position+Vector3.up*9;var em=rain.emission;em.rateOverTime=indoors?0:intensity*850;if(indoors&&rain.particleCount>0)rain.Clear();}
 if(moon)moon.intensity=Mathf.Lerp(.7f,.25f,intensity);
 RenderSettings.fogStartDistance=Mathf.Lerp(42,17,intensity);RenderSettings.fogEndDistance=Mathf.Lerp(155,75,intensity);
 if(lightning){if(intensity>.78f&&elapsed>=nextFlash){flashEnd=elapsed+.22f;nextFlash=elapsed+Random.Range(12f,28f);}lightning.intensity=elapsed<flashEnd?Mathf.Sin(Mathf.Clamp01((flashEnd-elapsed)/.22f)*Mathf.PI)*1.8f:0;}
 }
 void OnDisable(){if(lightning)lightning.intensity=0;}
}
}