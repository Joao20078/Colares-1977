using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class AmazonAudio09 : MonoBehaviour {
 public AudioClip forest,river,rain,step,thunder,signal;
 public float master=.65f;
 public AudioClip woodStep,soilStep,interiorStep;
 AtmosphericWeather26 climate;
 Phenomena12 phenomena; AudioSource insects,roofRain; AudioClip insectClip,roofClip; float tension;
 AudioLowPassFilter forestFilter,rainFilter,riverFilter;
 float shelter,roofCheck,previousFlash,thunderDelay=-1;
 Vector3 thunderPosition;
 AudioSource ambience,water,weather,feet,eventSource;
 Transform player;
 CharacterController controller;
 float stride,nextEvent=28;
 Vector3 previous;
 System.Random rng=new System.Random(197709);
 AudioSource Source(string name,AudioClip clip,bool loop,float spatial,Vector3 pos){
  var o=new GameObject(name);o.transform.SetParent(transform,false);o.transform.position=pos;
  var s=o.AddComponent<AudioSource>();s.clip=clip;s.loop=loop;s.spatialBlend=spatial;s.playOnAwake=false;s.minDistance=4;s.maxDistance=65;s.rolloffMode=AudioRolloffMode.Linear;
  if(loop&&clip!=null)s.Play();return s;
 }
 AudioClip Generate(string name,bool roof){int rate=22050,length=rate*8;var samples=new float[length];var random=new System.Random(1977);float smooth=0;for(int i=0;i<length;i++){float t=i/(float)rate;float n=(float)random.NextDouble()*2-1;smooth=Mathf.Lerp(smooth,n,.15f);float envelope=Mathf.Clamp01(Mathf.Min(i,length-1-i)/2205f);float chirp=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*9)),12)*Mathf.Sin(t*18000+Mathf.Sin(t*17)*2);samples[i]=envelope*(roof?(smooth*.22f+(random.NextDouble()<.008?n*.35f:0)):chirp*.09f);}var clip=AudioClip.Create(name,length,1,rate,false);clip.SetData(samples,0);return clip;}
 void Start(){
  var cam=Camera.main;if(cam!=null){controller=cam.GetComponentInParent<CharacterController>();player=controller!=null?controller.transform:cam.transform;previous=player.position;}
  ambience=Source("Forest ambience",forest,true,0,Vector3.zero);
  water=Source("River ambience",river,true,1,new Vector3(-55,0,-32));water.minDistance=12;water.maxDistance=85;
  weather=Source("Rain ambience",rain,true,0,Vector3.zero);
  feet=Source("Footsteps",step,false,0,Vector3.zero);
  eventSource=Source("Distant events",null,false,1,Vector3.zero);eventSource.maxDistance=100;
 phenomena=FindFirstObjectByType<Phenomena12>();insectClip=Generate("Night insects",false);roofClip=Generate("Rain on roof",true);insects=Source("Night insects",insectClip,true,0,Vector3.zero);roofRain=Source("Roof rain",roofClip,true,0,Vector3.zero);
 climate=FindFirstObjectByType<AtmosphericWeather26>();forestFilter=ambience.gameObject.AddComponent<AudioLowPassFilter>();rainFilter=weather.gameObject.AddComponent<AudioLowPassFilter>();riverFilter=water.gameObject.AddComponent<AudioLowPassFilter>();
 }
 void Update(){
  var k=Keyboard.current;if(k!=null){if(k.minusKey.wasPressedThisFrame)master=Mathf.Max(0,master-.1f);if(k.equalsKey.wasPressedThisFrame)master=Mathf.Min(1,master+.1f);}
  if(Time.timeScale<=0){ambience.volume=water.volume=weather.volume=insects.volume=roofRain.volume=0;return;}
  roofCheck-=Time.deltaTime;if(roofCheck<=0){roofCheck=.25f;if(!climate)climate=FindFirstObjectByType<AtmosphericWeather26>();}
  shelter=Mathf.MoveTowards(shelter,climate&&climate.indoors?1:0,Time.deltaTime*2);
  tension=Mathf.MoveTowards(tension,phenomena&&phenomena.SignalActive?1:0,Time.deltaTime*.6f);ambience.volume=master*Mathf.Lerp(.45f,.16f,shelter)*(1-tension*.85f);water.volume=master*Mathf.Lerp(.55f,.18f,shelter);
  float wet=climate?climate.intensity:Mathf.InverseLerp(45,22,RenderSettings.fogStartDistance);weather.volume=master*wet*Mathf.Lerp(.5f,.23f,shelter);
  insects.volume=master*(1-wet*.8f)*(1-shelter*.85f)*(1-tension)*.45f;roofRain.volume=master*wet*shelter*.65f;
  forestFilter.cutoffFrequency=Mathf.Lerp(22000,1800,shelter);rainFilter.cutoffFrequency=Mathf.Lerp(22000,1100,shelter);riverFilter.cutoffFrequency=Mathf.Lerp(22000,1400,shelter);
  if(player==null)return;
  Vector3 delta=player.position-previous;previous=player.position;delta.y=0;
  if(controller!=null&&controller.isGrounded&&delta.magnitude<2){
   stride+=delta.magnitude;if(stride>.85f){stride=0;feet.pitch=.85f+(float)rng.NextDouble()*.3f;AudioClip clip=step; if(Physics.Raycast(player.position+Vector3.up*.3f,Vector3.down,out RaycastHit hit,3f,~0,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if((n.Contains("plank")||n.Contains("wood"))&&woodStep)clip=woodStep;else if(shelter>.5f&&interiorStep)clip=interiorStep;else if(soilStep)clip=soilStep;}if(clip)feet.PlayOneShot(clip,master*.45f);}
  }
  if(climate&&climate.lightning){float flash=climate.lightning.intensity;if(flash>.1f&&previousFlash<=.1f){thunderDelay=Random.Range(1.2f,3.5f);thunderPosition=player.position+new Vector3(-30,12,25);}previousFlash=flash;}
 if(thunderDelay>=0){thunderDelay-=Time.deltaTime;if(thunderDelay<0&&thunder){eventSource.transform.position=thunderPosition;eventSource.PlayOneShot(thunder,master*.7f);}}
 nextEvent-=Time.deltaTime;
  if(nextEvent<=0){nextEvent=35+(float)rng.NextDouble()*55;float a=(float)rng.NextDouble()*Mathf.PI*2;eventSource.transform.position=player.position+new Vector3(Mathf.Cos(a)*28,5,Mathf.Sin(a)*28);var clip=wet>.6f?(climate?null:thunder):signal;if(clip!=null&&tension<.2f)eventSource.PlayOneShot(clip,master*.65f);}
 }
 void OnDestroy(){if(insectClip)Destroy(insectClip);if(roofClip)Destroy(roofClip);}
}
}
