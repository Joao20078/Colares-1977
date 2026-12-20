using UnityEngine;

namespace Colares {
public sealed class AmazonAudio09 : MonoBehaviour {
 public AudioClip forest,river,rain,step,thunder,signal;
 public float master=.65f;
 public AudioClip woodStep,soilStep,interiorStep;
 AtmosphericWeather26 climate;
 Phenomena12 phenomena; AudioSource insects,roofRain; AudioClip insectClip,roofClip; float tension; float wetBlend; bool audioPaused; AudioClip generatedWood,generatedSoil,generatedMud;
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
  AmbientSound130.Route(s,name=="Footsteps"?AmbientSound130.Bus.Efeitos:AmbientSound130.Bus.Natureza);
  if(clip&&clip.loadState==AudioDataLoadState.Unloaded)clip.LoadAudioData();
  s.volume=loop?0:1;
  if(loop&&clip!=null)s.Play();return s;
 }
 AudioClip Generate(string name,bool roof){
  const int rate=22050,length=rate*8;
  var samples=new float[length];var random=new System.Random(1977);
  float smooth=0,drop=0,pitch=0,age=0;
  for(int i=0;i<length;i++){
   float t=i/(float)rate;
   float n=(float)random.NextDouble()*2-1;
   smooth=Mathf.Lerp(smooth,n,.15f);
   float envelope=Mathf.Clamp01(Mathf.Min(i,length-1-i)/1102f);
   if(roof){
    if(random.NextDouble()<.0017){
     drop=.12f+(float)random.NextDouble()*.11f;
     pitch=1150+2600*(float)random.NextDouble();age=0;
    }
    samples[i]=envelope*(smooth*.24f+drop*(Mathf.Sin(age*pitch)+.28f*n));
    drop*=.987f;age+=1f/rate;
   }else{
    float near=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*9+.9f*Mathf.Sin(3*t))),10);
    float far=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*14+1)),5)*Mathf.Max(0,Mathf.Sin(2.4f*t));
    samples[i]=envelope*(near*.072f*Mathf.Sin(t*18000+Mathf.Sin(t*17)*2)+far*.045f*Mathf.Sin(t*13720+Mathf.Sin(t*28)));
   }
  }
  var clip=AudioClip.Create(name,length,1,rate,false);clip.SetData(samples,0);return clip;
 }
 AudioClip Footstep(string name,int type){int rate=22050,n=rate/3;var data=new float[n];var random=new System.Random(1977+type);float low=0;for(int i=0;i<n;i++){float t=i/(float)rate;float noise=(float)random.NextDouble()*2-1;low=Mathf.Lerp(low,noise,type==2?.08f:.25f);float env=Mathf.Exp(-t*(type==2?13:24))*Mathf.Min(1,t*250);data[i]=env*(low*.35f+(type==0?.14f*Mathf.Sin(t*2*Mathf.PI*95):noise*.07f));}var clip=AudioClip.Create(name,n,1,rate,false);clip.SetData(data,0);return clip;}
 void Start(){
  var cam=Camera.main;if(cam!=null){controller=cam.GetComponentInParent<CharacterController>();player=controller!=null?controller.transform:cam.transform;previous=player.position;}
  ambience=Source("Forest ambience",forest,true,0,Vector3.zero);
  water=Source("River ambience",river,true,1,new Vector3(-55,0,-32));water.minDistance=12;water.maxDistance=85;
  weather=Source("Rain ambience",rain,true,0,Vector3.zero);
  feet=Source("Footsteps",step,false,0,Vector3.zero);
  eventSource=Source("Distant events",thunder,false,1,Vector3.zero);eventSource.maxDistance=100;
 phenomena=FindFirstObjectByType<Phenomena12>();insectClip=Generate("Night insects",false);roofClip=Generate("Rain on roof",true);insects=Source("Night insects",insectClip,true,0,Vector3.zero);roofRain=Source("Roof rain",roofClip,true,0,Vector3.zero);
 generatedWood=Footstep("Wood footstep",0);generatedSoil=Footstep("Soil footstep",1);generatedMud=Footstep("Wet mud footstep",2);
 if(!woodStep)woodStep=generatedWood;if(!soilStep)soilStep=generatedSoil;if(!interiorStep)interiorStep=generatedWood;climate=FindFirstObjectByType<AtmosphericWeather26>();forestFilter=ambience.gameObject.AddComponent<AudioLowPassFilter>();rainFilter=weather.gameObject.AddComponent<AudioLowPassFilter>();riverFilter=water.gameObject.AddComponent<AudioLowPassFilter>();
 }
 void Update(){

  if(Time.timeScale<=0){
   float fade=1-Mathf.Exp(-Time.unscaledDeltaTime*2.2f);
   ambience.volume=Mathf.Lerp(ambience.volume,.62f,fade);
   water.volume=Mathf.Lerp(water.volume,.28f,fade);insects.volume=Mathf.Lerp(insects.volume,.34f,fade);
   weather.volume=Mathf.Lerp(weather.volume,.1f,fade);roofRain.volume=0;
   if(!audioPaused){feet.Pause();eventSource.Pause();audioPaused=true;}
   return;
  }
  if(audioPaused){feet.UnPause();eventSource.UnPause();audioPaused=false;if(player)previous=player.position;}
  roofCheck-=Time.deltaTime;if(roofCheck<=0){roofCheck=.25f;if(!climate)climate=FindFirstObjectByType<AtmosphericWeather26>();}
  shelter=Mathf.MoveTowards(shelter,climate&&climate.indoors?1:0,Time.deltaTime*2);
  tension=Mathf.MoveTowards(tension,StoryEvents1211.Active||phenomena&&phenomena.SignalActive?1:0,Time.deltaTime*.6f);ambience.volume=master*Mathf.Lerp(.9f,.36f,shelter)*(1-tension*.85f)*Phenomena12.Wildlife;water.volume=master*Mathf.Lerp(.88f,.32f,shelter);
  float wet=climate?climate.intensity:Mathf.InverseLerp(45,22,RenderSettings.fogStartDistance);wetBlend=Mathf.MoveTowards(wetBlend,wet,Time.deltaTime*.5f);wet=wetBlend;weather.volume=master*wet*Mathf.Lerp(.5f,.23f,shelter);
  insects.volume=master*(1-wet*.8f)*(1-shelter*.85f)*(1-tension)*Phenomena12.Wildlife*.75f*(climate?1-.72f*climate.Daylight:1);roofRain.volume=master*wet*shelter*.65f;
  forestFilter.cutoffFrequency=Mathf.Lerp(22000,1800,shelter);rainFilter.cutoffFrequency=Mathf.Lerp(22000,1100,shelter);riverFilter.cutoffFrequency=Mathf.Lerp(22000,1400,shelter);
  if(player==null)return;
  Vector3 delta=player.position-previous;previous=player.position;delta.y=0;
  // Keep the sound beside the listener as Miguel follows the riverbank.
  water.transform.position=new Vector3(-55,0,Mathf.Clamp(player.position.z,-88,276));
  if(controller!=null&&controller.isGrounded&&delta.magnitude<2){
   stride+=delta.magnitude;
   float pace=Mathf.InverseLerp(1.5f,5,delta.magnitude/Mathf.Max(Time.deltaTime,.001f));
   float stepLength=Mathf.Lerp(.68f,1.15f,pace);
   if(stride>=stepLength){
    stride%=stepLength;
    feet.pitch=.88f+(float)rng.NextDouble()*.18f+pace*.08f;
    AudioClip clip=step?step:generatedSoil;
    if(Physics.Raycast(player.position+Vector3.up*.3f,Vector3.down,out var ground,3,~0,QueryTriggerInteraction.Ignore)){
     string surface=ground.collider.name.ToLowerInvariant();
     if(surface.Contains("plank")||surface.Contains("wood")||surface.Contains("pier")||surface.Contains("porch"))clip=woodStep?woodStep:generatedWood;
     else if(shelter>.5f)clip=interiorStep?interiorStep:generatedWood;
     else if(wet>.55f||surface.Contains("mud"))clip=generatedMud;
     else if(surface.Contains("terrain")||surface=="land"){
      AmbientSound130.Play(AmbientSound130.Cue.Grass,AmbientSound130.Bus.Efeitos,default,.22f);
      clip=soilStep;
     }else clip=soilStep;
     if(ground.point.x>24&&Mathf.Abs(ground.point.z)>1.6f&&clip==soilStep)
      AmbientSound130.Play(AmbientSound130.Cue.Leaves,AmbientSound130.Bus.Efeitos,ground.point,.13f,true,1.43f);
    }
    if(clip==woodStep||clip==interiorStep)
     AmbientSound130.Play(AmbientSound130.Cue.Step,AmbientSound130.Bus.Efeitos,player.position,.13f+pace*.08f,true);
    if(clip)feet.PlayOneShot(clip,master*Mathf.Lerp(.32f,.54f,pace));
   }
  }
  if(climate&&climate.lightning){float flash=climate.lightning.intensity;if(flash>.1f&&previousFlash<=.1f){thunderDelay=Random.Range(1.2f,3.5f);thunderPosition=player.position+new Vector3(-30,12,25);}previousFlash=flash;}
 if(thunderDelay>=0){thunderDelay-=Time.deltaTime;if(thunderDelay<0&&thunder){eventSource.transform.position=thunderPosition;eventSource.PlayOneShot(thunder,master*.7f);}}
 nextEvent-=Time.deltaTime;
  if(nextEvent<=0&&!StoryEvents1211.Active&&!VillageDialogue10.Speaking&&tension<.1f&&Phenomena12.Wildlife>.95f){nextEvent=35+(float)rng.NextDouble()*55;float a=(float)rng.NextDouble()*Mathf.PI*2;eventSource.transform.position=player.position+new Vector3(Mathf.Cos(a)*28,5,Mathf.Sin(a)*28);if(wet>.6f&&!climate&&thunder)eventSource.PlayOneShot(thunder,master*.65f);}
 }
 void OnDestroy(){if(insectClip)Destroy(insectClip);if(roofClip)Destroy(roofClip);if(generatedWood)Destroy(generatedWood);if(generatedSoil)Destroy(generatedSoil);if(generatedMud)Destroy(generatedMud);}
}
}
