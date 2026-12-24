using UnityEngine;
namespace Colares {
public sealed class AmazonWind46 : MonoBehaviour {
 Transform[] foliage;Quaternion[] rest;AtmosphericWeather26 weather;Transform observer;
 // Interleave the wind update to avoid touching the whole forest on one frame.
 readonly float[] nextTick=new float[4];
 bool[] swaying;
 int batch;
 void Start(){var player=FindAnyObjectByType<FoundationPlayer>();if(player)observer=player.transform;weather=FindAnyObjectByType<AtmosphericWeather26>();var list=new System.Collections.Generic.List<Transform>();foreach(var t in FindObjectsByType<Transform>()){string n=t.name.ToLowerInvariant();if((n=="canopy"||n=="detailed leaves"||n=="distant leaves"||n=="leaves")&&t.GetComponent<MeshRenderer>())list.Add(t);}foliage=list.ToArray();rest=new Quaternion[foliage.Length];swaying=new bool[foliage.Length];for(int i=0;i<foliage.Length;i++)rest[i]=foliage[i].localRotation;}
 void LateUpdate(){
  if(foliage==null||Time.timeScale<=0)return;
  float time=Time.time;
  if(time<nextTick[batch])return;
  int group=batch;
  batch=(batch+1)%4;
  nextTick[group]=time+1f/15;
  float strength=weather?Mathf.Lerp(.7f,3f,weather.intensity):.7f;
  bool limited=observer;
  var eye=limited?observer.position:Vector3.zero;
  for(int i=group;i<foliage.Length;i+=4){
   var t=foliage[i];if(!t)continue;
   var point=t.position;
   if(limited&&(point-eye).sqrMagnitude>6400){
    if(swaying[i]){t.localRotation=rest[i];swaying[i]=false;}
    continue;
   }
   swaying[i]=true;
   float phase=point.x*.13f+point.z*.09f;
   t.localRotation=rest[i]*Quaternion.Euler(Mathf.Sin(time*1.1f+phase)*strength,0,Mathf.Cos(time*.8f+phase)*strength*.6f);
  }
 }
 void OnDisable(){if(foliage!=null)for(int i=0;i<foliage.Length;i++)if(foliage[i])foliage[i].localRotation=rest[i];}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindAnyObjectByType<FoundationPlayer>()&&!FindAnyObjectByType<AmazonWind46>())new GameObject("RC46 Amazon Wind").AddComponent<AmazonWind46>();}
}
}