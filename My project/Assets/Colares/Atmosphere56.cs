using UnityEngine;
namespace Colares {
public sealed class Atmosphere56 : MonoBehaviour {
 FoundationPlayer player; Phenomena12 phenomena; AudioSource source; AudioClip rustle;
 float nextEvent,remaining; Light affected; float originalIntensity; bool flickering;
 void Start(){player=FindFirstObjectByType<FoundationPlayer>();phenomena=FindFirstObjectByType<Phenomena12>();source=gameObject.AddComponent<AudioSource>();source.spatialBlend=1;source.minDistance=3;source.maxDistance=35;source.rolloffMode=AudioRolloffMode.Linear;source.playOnAwake=false;rustle=AudioClip.Create("Distant forest rustle",44100*3,1,44100,false);var samples=new float[44100*3];var rng=new System.Random(1977);float filtered=0;for(int i=0;i<samples.Length;i++){float t=i/44100f;filtered=.94f*filtered+.06f*((float)rng.NextDouble()*2-1);samples[i]=filtered*Mathf.Sin(Mathf.PI*t/3)*(.35f+.25f*Mathf.Sin(t*19));}rustle.SetData(samples,0);nextEvent=Time.time+35;}
 void Update(){if(!player||Time.timeScale<=0)return;if(phenomena&&phenomena.SignalActive){Restore();nextEvent=Time.time+25;return;}if(flickering){remaining-=Time.deltaTime;if(!affected||remaining<=0){Restore();return;}affected.intensity=originalIntensity*Mathf.Lerp(.45f,1,Mathf.PerlinNoise(Time.time*12,0));return;}if(Time.time<nextEvent||VillageDialogue10.Speaking)return;nextEvent=Time.time+Random.Range(35f,80f);if(Random.value<.55f){Vector2 offset=Random.insideUnitCircle.normalized*Random.Range(12f,22f);transform.position=player.transform.position+new Vector3(offset.x,1.5f,offset.y);source.PlayOneShot(rustle,.65f);}else{float nearest=18;foreach(var light in FindObjectsByType<Light>(FindObjectsSortMode.None)){if(light.type!=LightType.Point||!light.enabled||light.intensity<=0)continue;float distance=Vector3.Distance(player.transform.position,light.transform.position);if(distance<nearest){nearest=distance;affected=light;}}if(affected){originalIntensity=affected.intensity;remaining=Random.Range(1.5f,3f);flickering=true;}}}
 void Restore(){if(flickering&&affected)affected.intensity=originalIntensity;affected=null;flickering=false;}
 void OnDisable(){Restore();if(source)source.Stop();}
 void OnDestroy(){if(rustle)Destroy(rustle);}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Atmosphere56>())new GameObject("RC56 Atmospheric events").AddComponent<Atmosphere56>();}
}
}