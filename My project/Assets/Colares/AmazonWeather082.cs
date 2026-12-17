using UnityEngine;
using UnityEngine.Rendering;
namespace Colares {
public sealed class AmazonWeather082 : MonoBehaviour {
 public ParticleSystem rain;
 public Light moon;
 public float cycleSeconds=180;
 public bool dynamicWeather=true;
 public float rainAmount=.25f;
 float elapsed;
 void Update(){
  elapsed+=Time.deltaTime;
  float target=dynamicWeather?Mathf.SmoothStep(0,1,Mathf.Sin(elapsed*Mathf.PI*2/Mathf.Max(30,cycleSeconds))*.5f+.5f):rainAmount;
  if(rain!=null){
   var emission=rain.emission;emission.rateOverTime=target*650;
   var cam=Camera.main;if(cam!=null)rain.transform.position=cam.transform.position+Vector3.up*9;
  }
  if(moon!=null)moon.intensity=Mathf.Lerp(.7f,.35f,target);
  RenderSettings.fogStartDistance=Mathf.Lerp(45,22,target);
  RenderSettings.fogEndDistance=Mathf.Lerp(175,95,target);
 }
}
}
