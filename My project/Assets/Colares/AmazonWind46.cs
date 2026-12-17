using UnityEngine;
namespace Colares {
public sealed class AmazonWind46 : MonoBehaviour {
 Transform[] foliage;Quaternion[] rest;AtmosphericWeather26 weather;Transform observer;float nextTick;
 void Start(){var player=FindFirstObjectByType<FoundationPlayer>();if(player)observer=player.transform;weather=FindFirstObjectByType<AtmosphericWeather26>();var list=new System.Collections.Generic.List<Transform>();foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None)){string n=t.name.ToLowerInvariant();if((n=="canopy"||n=="detailed leaves"||n=="distant leaves"||n=="leaves")&&t.GetComponent<MeshRenderer>())list.Add(t);}foliage=list.ToArray();rest=new Quaternion[foliage.Length];for(int i=0;i<foliage.Length;i++)rest[i]=foliage[i].localRotation;}
 void LateUpdate(){if(foliage==null||Time.timeScale<=0)return;if(Time.time<nextTick)return;nextTick=Time.time+.067f;float strength=weather?Mathf.Lerp(.7f,3f,weather.intensity):.7f;float time=Time.time;for(int i=0;i<foliage.Length;i++){var t=foliage[i];if(!t)continue;if(observer&&(t.position-observer.position).sqrMagnitude>6400){if(t.localRotation!=rest[i])t.localRotation=rest[i];continue;}float phase=t.position.x*.13f+t.position.z*.09f;t.localRotation=rest[i]*Quaternion.Euler(Mathf.Sin(time*1.1f+phase)*strength,0,Mathf.Cos(time*.8f+phase)*strength*.6f);}}
 void OnDisable(){if(foliage!=null)for(int i=0;i<foliage.Length;i++)if(foliage[i])foliage[i].localRotation=rest[i];}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<AmazonWind46>())new GameObject("RC46 Amazon Wind").AddComponent<AmazonWind46>();}
}
}