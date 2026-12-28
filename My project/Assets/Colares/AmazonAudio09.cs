using UnityEngine;

namespace Colares {
public sealed class AmazonAudio09 : MonoBehaviour {
 public AudioClip forest,river,rain,step,thunder,signal;
 public float master=.65f;
 public AudioClip woodStep,soilStep,interiorStep;
 AtmosphericWeather26 climate;
 Phenomena12 phenomena; AudioSource insects,roofRain; AudioClip insectClip,roofClip; float tension; float wetBlend; bool audioPaused;
 AudioLowPassFilter forestFilter,rainFilter,riverFilter;
 float shelter,roofCheck,previousFlash,thunderDelay=-1;
 Vector3 thunderPosition;
 AudioSource ambience,water,weather,feet,leftSole,eventSource;
 Transform player;
 CharacterController controller;
 float nextEvent=28;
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
  float smooth=0,drop=0,pitch=0,age=0,rib=0,prior=0;
  // A lightly damped 118 Hz mode of the wooden roof. Excite it only on impact.
  float resonance=2*.995f*Mathf.Cos(2*Mathf.PI*118/rate);
  for(int i=0;i<length;i++){
   float t=i/(float)rate;
   float n=(float)random.NextDouble()*2-1;
   smooth=Mathf.Lerp(smooth,n,.15f);
   float envelope=Mathf.Clamp01(Mathf.Min(i,length-1-i)/1102f);
   if(roof){
    float strike=0;
    if(random.NextDouble()<.00169+.00074*Mathf.Sin(t*2.5f)){
     drop=.105f+(float)random.NextDouble()*.125f;
     pitch=1150+2600*(float)random.NextDouble();age=0;
     strike=drop*.019f;
    }
    float next=resonance*rib-.990025f*prior+strike;
    prior=rib;rib=next;
    samples[i]=envelope*(.64f*rib+smooth*.153f+drop*(Mathf.Sin(age*pitch)+.21f*n+.36f*Mathf.Sin(age*pitch*2.71f)));
    drop*=.987f;age+=1f/rate;
   }else{
    float near=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*9+.9f*Mathf.Sin(3*t))),10);
    float far=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*14+1)),5)*Mathf.Max(0,Mathf.Sin(2.4f*t));
    samples[i]=envelope*(near*.072f*Mathf.Sin(t*18000+Mathf.Sin(t*17)*2)+far*.045f*Mathf.Sin(t*13720+Mathf.Sin(t*28)));
   }
  }
  var clip=AudioClip.Create(name,length,1,rate,false);clip.SetData(samples,0);return clip;
 }
 enum MaterialUnderfoot { Earth, Timber, Mud, Grass, Wet }
 const int Variants=5;
 readonly AudioClip[] soles=new AudioClip[5*Variants];
 readonly int[] recent={-1,-1,-1,-1,-1},older={-1,-1,-1,-1,-1};
 readonly System.Random tread=new System.Random(197710);
 // Initial heel impact, pressure across the sole, then toe-off. Filter the
 // stochastic layer independently of the pitched resonances of the substrate.
 static AudioClip Sole(MaterialUnderfoot floor,int variant){
  const int rate=22050;
  var noise=new System.Random(10177+variant*731+(int)floor*31);
  float Rand()=>(float)noise.NextDouble();
  var pcm=new float[(int)(rate*(.29f+.06f*Rand()))];
  float bass=0,grain=0,last=0,crunch=0,peak=0;
  float heel=74+32*Rand(),toe=.063f+.043f*Rand(),res=155+54*Rand();
  for(int i=0;i<pcm.Length;i++){
   float t=i/(float)rate,w=2*Mathf.PI*t;
   float n=Rand()*2-1;
   grain+=(n-grain)*.34f;
   bass+=(grain-bass)*.08f;
   float fine=(n-last)*.43f;last=n;
   float knock=Mathf.Sin(w*(heel-39*t))*Mathf.Exp(-32*t);
   float pressure=Mathf.Exp(-22*Mathf.Abs(t-toe));
   if(Rand()<.004f)crunch=Rand();else crunch*=.962f;
   float roll=pressure*(.33f+crunch);
   float sample=.42f*knock+bass*(Mathf.Exp(-16*t)+pressure);
   switch(floor){
    case MaterialUnderfoot.Timber:
     sample+=Mathf.Sin(w*res)*.32f*Mathf.Exp(-18*t)+.24f*Mathf.Sin(w*res*2.49f)*Mathf.Exp(-33*t);
     sample+=grain*roll+.19f*Mathf.Sin(w*res*.68f)*pressure;break;
    case MaterialUnderfoot.Grass:
     sample+=.73f*(fine*.44f+grain)*(.16f+crunch)*Mathf.Exp(-11*t)+fine*roll*.81f;
     sample+=grain*Mathf.Exp(-21*Mathf.Abs(t-.172f))*.46f;break;
    case MaterialUnderfoot.Mud:
     sample+=bass*roll*2.7f+.19f*Mathf.Sin(w*(171+390*t))*Mathf.Exp(-43*Mathf.Abs(t-toe-.062f));
     sample+=grain*crunch*Mathf.Exp(-10*t);break;
    case MaterialUnderfoot.Wet:
     sample+=.52f*(n-grain)*Mathf.Exp(-17*t)+grain*roll;
     sample+=.42f*crunch*Mathf.Sin(w*(530+res+800*t))*Mathf.Exp(-12*t);break;
    default:
     sample+=grain*Mathf.Exp(-16*t)*.83f+(grain+.4f*fine)*roll*.91f;break;
   }
   pcm[i]=sample*Mathf.Min(1,Mathf.Min(t*710,(pcm.Length-i-1)/530f));
   peak=Mathf.Max(peak,Mathf.Abs(pcm[i]));
  }
  float gain=.76f/Mathf.Max(peak,.01f);
  for(int j=0;j<pcm.Length;j++)pcm[j]*=gain;
  var clip=AudioClip.Create("Passo "+floor+" "+(variant+1),pcm.Length,1,rate,false);
  clip.SetData(pcm,0);return clip;
 }
 static MaterialUnderfoot Ground(string name,Vector3 point,bool inside,float wet){
  string surface=name.ToLowerInvariant();
  if(surface.Contains("plank")||surface.Contains("wood")||surface.Contains("pier")||surface.Contains("porch")||
     surface.Contains("floor")||surface.Contains("assoalho")||surface.Contains("trapiche")||
     surface.Contains("passarela")||surface.Contains("stair")||inside)return MaterialUnderfoot.Timber;
  if(surface.Contains("puddle")||surface.Contains("poça")||surface.Contains("wet"))return MaterialUnderfoot.Wet;
  if(surface.Contains("lama")||surface.Contains("mud"))return MaterialUnderfoot.Mud;
  if(surface=="trilha de terra"||surface=="picada de terra"){
   float offset=surface=="trilha de terra"?Parish171.Trail(point.x,point.z):Mathf.Abs(point.z);
   if(offset>2.12f)return MaterialUnderfoot.Grass;
   if(wet>.56f&&offset>.21f)return MaterialUnderfoot.Mud;
   return wet>.38f?MaterialUnderfoot.Wet:MaterialUnderfoot.Earth;
  }
  bool path=Mathf.Abs(point.x)<2.61f||Mathf.Abs(point.z+32)<2.8f||
    Mathf.Abs(point.z)<1.96f||Mathf.Abs(point.z-8)<2.06f&&point.x>25||
    surface.Contains("road")||surface.Contains("street")||surface.Contains("trilha");
  if(wet>.56f)return path&&Mathf.PerlinNoise(point.x*.36f,point.z*.36f)>.49f?MaterialUnderfoot.Mud:MaterialUnderfoot.Wet;
  if(!path&&(surface.Contains("terrain")||surface.Contains("land")||surface.Contains("grass")||
     surface.Contains("grama")||surface.Contains("solo")||surface.Contains("mata")||point.x>24))return MaterialUnderfoot.Grass;
  return MaterialUnderfoot.Earth;
 }
 int contacts,lastVariant;
 MaterialUnderfoot lastFloor;
 internal void Contact(Transform actor,float pace,int side){
  if(!feet||Time.timeScale<=0)return;
  Vector3 at=actor.position+actor.right*(side*.102f);
  if(!InteractionFocus120.Sight(at+Vector3.up*.41f,Vector3.down,out var hit,1.38f))return;
  Strike(Ground(hit.collider.name,hit.point,climate&&climate.indoors,wetBlend),pace,side,hit.point);
 }
 void Strike(MaterialUnderfoot floor,float pace,int side,Vector3 at){
  int m=(int)floor,choice=tread.Next(Variants);
  // Uniform selection among the remaining takes, instead of favouring
  // the neighbour of either excluded sample.
  int free=Variants-(recent[m]>=0?1:0)-(older[m]>=0&&older[m]!=recent[m]?1:0);
  int rank=tread.Next(free);
  for(int take=0;take<Variants;take++){
   if(take==recent[m]||take==older[m])continue;
   if(rank--==0){choice=take;break;}
  }
  older[m]=recent[m];recent[m]=choice;
  int id=m*Variants+choice;
  // Alternate feet on separate voices. Changing pitch on one source
  // must not bend the tail of the last footfall while running.
  var feet=side<0?leftSole:this.feet;
  feet.reverbZoneMix=floor==MaterialUnderfoot.Timber?.49f:.22f;
  feet.panStereo=side*Mathf.Lerp(.088f,.05f,pace);
  feet.pitch=.935f+.093f*(float)tread.NextDouble()+.07f*pace;
  float weight=floor switch{
   MaterialUnderfoot.Timber=>Mathf.Lerp(.98f,.87f,shelter),
   MaterialUnderfoot.Grass=>.85f,MaterialUnderfoot.Mud=>1.05f,
   MaterialUnderfoot.Wet=>.94f,_=>1
  };
  // Compensate for the extra wet contact layer and leave space under thunder.
  float gain=master*Mathf.Lerp(.49f,.63f,pace)*weight*(.957f+.074f*(float)tread.NextDouble());
  // Make the displaced footfalls audible without losing the player's own cadence.
  gain*=Mathf.Lerp(1,.92f,wetBlend)*Mathf.Lerp(1,.78f,StoryEvents1211.FieldQuiet);
  feet.pitch+=side*.012f-(floor==MaterialUnderfoot.Mud?.046f:0);
  feet.PlayOneShot(soles[id],gain);
  AudioClip under=floor==MaterialUnderfoot.Timber?(shelter>.5f&&interiorStep?interiorStep:woodStep):
    floor==MaterialUnderfoot.Earth?soilStep?soilStep:step:null;
  if(under&&(choice==2||choice==4&&pace>.55f))feet.PlayOneShot(under,gain*(.14f+pace*.09f));
  if(floor==MaterialUnderfoot.Earth&&wetBlend>.21f)
   feet.PlayOneShot(soles[(int)MaterialUnderfoot.Mud*Variants+choice],gain*.28f*wetBlend);
  if(wetBlend>.42f&&floor==MaterialUnderfoot.Timber&&shelter<.18f)
   feet.PlayOneShot(soles[(int)MaterialUnderfoot.Wet*Variants+choice],gain*.33f*wetBlend);
  // A second resonator beneath the deck, only on selected contacts.
  if(floor==MaterialUnderfoot.Timber&&side>0&&choice==0){
   bool pier=at.x< -47&&Mathf.Abs(at.z+32)<5||VillageSet159.AtLanding(at);
   AmbientSound130.Play(pier?AmbientSound130.Cue.Costado:AmbientSound130.Cue.Creak,
    AmbientSound130.Bus.Efeitos,at-Vector3.up*.24f,master*(pier?.23f:.14f),true,1.06f-.22f*pace);
  }
  if((floor==MaterialUnderfoot.Mud||floor==MaterialUnderfoot.Wet)&&pace>.44f&&choice==2)
   AmbientSound130.Play(AmbientSound130.Cue.Drip,AmbientSound130.Bus.Efeitos,at,master*.17f,true,1.49f);
  if(floor==MaterialUnderfoot.Grass&&(choice==1||choice==3&&pace>.61f))
   AmbientSound130.Play(AmbientSound130.Cue.Leaves,AmbientSound130.Bus.Efeitos,at,.115f,true,1.26f);
  contacts++;lastFloor=floor;lastVariant=choice;
 }
 void Start(){
  var cam=Camera.main;if(cam!=null){controller=cam.GetComponentInParent<CharacterController>();player=controller!=null?controller.transform:cam.transform;}
  ambience=Source("Forest ambience",forest,true,0,Vector3.zero);
  water=Source("River ambience",river,true,1,new Vector3(-55,0,-32));water.minDistance=12;water.maxDistance=85;
  weather=Source("Rain ambience",rain,true,0,Vector3.zero);
  feet=Source("Footsteps",step,false,0,Vector3.zero);
  leftSole=Source("Footsteps",step,false,0,Vector3.zero);
  leftSole.name="Left foot";
  eventSource=Source("Distant events",thunder,false,1,Vector3.zero);eventSource.maxDistance=100;
 phenomena=FindFirstObjectByType<Phenomena12>();insectClip=Generate("Night insects",false);roofClip=Generate("Rain on roof",true);insects=Source("Night insects",insectClip,true,0,Vector3.zero);roofRain=Source("Roof rain",roofClip,true,0,Vector3.zero);
 for(int i=0;i<soles.Length;i++)soles[i]=Sole((MaterialUnderfoot)(i/Variants),i%Variants);
 climate=FindFirstObjectByType<AtmosphericWeather26>();forestFilter=ambience.gameObject.AddComponent<AudioLowPassFilter>();rainFilter=weather.gameObject.AddComponent<AudioLowPassFilter>();riverFilter=water.gameObject.AddComponent<AudioLowPassFilter>();
 }
 void Update(){

  if(Time.timeScale<=0){
   float fade=1-Mathf.Exp(-Time.unscaledDeltaTime*2.2f);
   ambience.volume=Mathf.Lerp(ambience.volume,.62f,fade);
   water.volume=Mathf.Lerp(water.volume,.28f,fade);insects.volume=Mathf.Lerp(insects.volume,.34f,fade);
   weather.volume=Mathf.Lerp(weather.volume,.1f,fade);roofRain.volume=Mathf.Lerp(roofRain.volume,0,fade);
   if(!audioPaused){feet.Pause();leftSole.Pause();eventSource.Pause();audioPaused=true;}
   return;
  }
  if(audioPaused){feet.UnPause();leftSole.UnPause();eventSource.UnPause();audioPaused=false;}
  roofCheck-=Time.deltaTime;if(roofCheck<=0){roofCheck=.25f;if(!climate)climate=FindFirstObjectByType<AtmosphericWeather26>();}
  shelter=Mathf.MoveTowards(shelter,climate&&climate.indoors?1:0,Time.deltaTime*2);
  tension=Mathf.MoveTowards(tension,StoryEvents1211.Active||phenomena&&phenomena.SignalActive?1:0,Time.deltaTime*.6f);ambience.volume=master*Mathf.Lerp(.9f,.36f,shelter)*(1-tension*.85f)*Phenomena12.Wildlife;water.volume=master*Mathf.Lerp(.88f,.32f,shelter);
  float wet=climate?climate.intensity:Mathf.InverseLerp(45,22,RenderSettings.fogStartDistance);wetBlend=Mathf.MoveTowards(wetBlend,wet,Time.deltaTime*.5f);wet=wetBlend;weather.volume=master*wet*Mathf.Lerp(.44f,.19f,shelter)*(1-.32f*tension);
  insects.volume=master*(1-wet*.8f)*(1-shelter*.85f)*(1-tension)*Phenomena12.Wildlife*.75f*(climate?1-.72f*climate.Daylight:1);roofRain.volume=master*wet*Mathf.SmoothStep(0,1,shelter)*.49f*(1-.28f*tension);
  roofRain.reverbZoneMix=.32f;
  ambience.reverbZoneMix=water.reverbZoneMix=weather.reverbZoneMix=0;
  forestFilter.cutoffFrequency=Mathf.Lerp(22000,1800,shelter);rainFilter.cutoffFrequency=Mathf.Lerp(22000,1100,shelter);riverFilter.cutoffFrequency=Mathf.Lerp(22000,1400,shelter);
  if(player==null)return;
  // Rain takes on a low wooden resonance under the pier shelter and a
  // shorter metallic decay in the radio room. Keep the loop phase continuous.
  var pos=player.position;
  bool byPier=pos.x< -44&&Mathf.Abs(pos.z+32)<6;
  bool byRadio=Mathf.Abs(pos.x-13)<5&&Mathf.Abs(pos.z+66)<5;
  bool byBell=pos.z>176&&pos.z<191&&Mathf.Abs(pos.x)<5;
  float hush=Mathf.Max(StoryEvents1211.FieldQuiet,AnomalyDirector.Hush);
  roofRain.volume*=1-.42f*hush;
  weather.volume*=1-.27f*hush;
  water.volume*=1-.35f*hush;
  roofRain.pitch=Mathf.MoveTowards(roofRain.pitch,byBell?.62f:byPier?.72f:byRadio?1.32f:1,Time.deltaTime*.72f);
  roofRain.panStereo=Mathf.Lerp(roofRain.panStereo,(Mathf.Sin(pos.z*.73f)*.14f+.19f*Mathf.Sin(Time.time*1.1f)*wet)*shelter,Time.deltaTime*3);
  // Keep the sound beside the listener as Miguel follows the riverbank.
  var wp=player.position;
  float south=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-63,-82,wp.z))*Mathf.SmoothStep(0,1,Mathf.InverseLerp(36,13,Mathf.Abs(wp.x)));
  water.transform.position=Vector3.Lerp(new Vector3(-55,0,Mathf.Clamp(wp.z,-88,276)),new Vector3(wp.x,0,-93),south);
  if(climate&&climate.lightning){float flash=climate.lightning.intensity;if(flash>.1f&&previousFlash<=.1f){thunderDelay=Random.Range(1.2f,3.5f);thunderPosition=player.position+new Vector3(-30,12,25);}previousFlash=flash;}
 if(thunderDelay>=0){thunderDelay-=Time.deltaTime;if(thunderDelay<0&&thunder){eventSource.transform.position=thunderPosition;eventSource.PlayOneShot(thunder,master*.7f);}}
 nextEvent-=Time.deltaTime;
  if(nextEvent<=0&&!StoryEvents1211.Active&&!VillageDialogue10.Speaking&&tension<.1f&&Phenomena12.Wildlife>.95f){nextEvent=35+(float)rng.NextDouble()*55;float a=(float)rng.NextDouble()*Mathf.PI*2;eventSource.transform.position=player.position+new Vector3(Mathf.Cos(a)*28,5,Mathf.Sin(a)*28);if(wet>.6f&&!climate&&thunder)eventSource.PlayOneShot(thunder,master*.65f);}
 }
 void OnDestroy(){if(insectClip)Destroy(insectClip);if(roofClip)Destroy(roofClip);foreach(var variant in soles)if(variant)Destroy(variant);}
}
}
