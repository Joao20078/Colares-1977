using UnityEngine;
namespace Colares {
public sealed class Atmosphere56 : MonoBehaviour {
 FoundationPlayer player; Phenomena12 phenomena; AudioSource source; AudioClip rustle;
 float nextEvent,remaining; Light affected; float originalIntensity; bool flickering;
 Investigation11 investigation; Cinematic15 cinematic; StoryExpansion19 expansion; PhotoArchive45 photo; AudioClip distant, knock; float quietUntil; AtmosphericWeather26 weather; int lastEvent=-1;
 void Start(){player=FindAnyObjectByType<FoundationPlayer>();phenomena=FindAnyObjectByType<Phenomena12>();investigation=FindAnyObjectByType<Investigation11>();cinematic=FindAnyObjectByType<Cinematic15>();expansion=FindAnyObjectByType<StoryExpansion19>();source=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(source,AmbientSound130.Bus.Ambiente);source.spatialBlend=1;source.minDistance=3;source.maxDistance=35;source.rolloffMode=AudioRolloffMode.Linear;source.playOnAwake=false;source.dopplerLevel=0;source.priority=180;rustle=AudioClip.Create("Distant forest rustle",44100*3,1,44100,false);var samples=new float[44100*3];var rng=new System.Random(1977);float filtered=0;for(int i=0;i<samples.Length;i++){float t=i/44100f;filtered=.94f*filtered+.06f*((float)rng.NextDouble()*2-1);samples[i]=filtered*Mathf.Sin(Mathf.PI*t/3)*(.35f+.25f*Mathf.Sin(t*19));}rustle.SetData(samples,0);distant=AudioClip.Create("Distant wooden creak",44100*2,1,44100,false);var creak=new float[88200];for(int i=0;i<creak.Length;i++){float t=i/44100f;float env=Mathf.Sin(Mathf.PI*t/2);creak[i]=env*env*(.08f*Mathf.Sin(2*Mathf.PI*(83*t+9*Mathf.Sin(t*2)))+.035f*Mathf.Sin(2*Mathf.PI*171*t));}distant.SetData(creak,0);weather=FindAnyObjectByType<AtmosphericWeather26>();knock=AudioClip.Create("Distant hollow knocks",44100*3,1,44100,false);var taps=new float[132300];
 // Only synthesize the three audible windows. Leave the gaps at zero.
 foreach(float onset in new[]{.3f,1.05f,2.1f}){
  int first=Mathf.FloorToInt(onset*44100)-1;
  int end=Mathf.CeilToInt((onset+.22f)*44100)+1;
  for(int i=first;i<end;i++){
   float d=i/44100f-onset;
   if(d>=0&&d<.22f)taps[i]=Mathf.Exp(-d*24)*(.12f*Mathf.Sin(d*2*Mathf.PI*112)+.06f*Mathf.Sin(d*2*Mathf.PI*237));
  }
 }
 knock.SetData(taps,0);nextEvent=Time.time+35;}
 void Update(){
  if(!player)return;
  if(Time.timeScale<=0){if(source.isPlaying)source.Pause();return;}
  source.UnPause();
  if(!photo)photo=player.GetComponent<PhotoArchive45>();
  bool busy=AnomalyDirector.Active||StoryEvents1211.InField||Locations1213.IsOpen||
   Time.time<Phenomena12.RestUntil||CinematicAtmosphere133.Visible||StoryEvents1211.Active||
   Inventory1202.IsOpen||(cinematic&&cinematic.Playing)||VillageDialogue10.Speaking||
   (investigation&&investigation.JournalOpen)||(expansion&&expansion.JournalOpen)||
   OptionalArchive68.IsOpen||Notebook107.IsOpen||FieldArchive134.IsOpen||
   (photo&&(photo.AlbumOpen||photo.Aiming))||(phenomena&&phenomena.SignalActive);
  if(busy){Restore();if(source.isPlaying)source.Stop();quietUntil=Time.time+12;return;}
  if(Time.time<quietUntil)return;
  if(flickering){
   remaining-=Time.deltaTime;
   if(!affected||remaining<=0||AmbientSound130.ReduceFlashes){Restore();return;}
   affected.intensity=originalIntensity*Mathf.Lerp(1-.28f*AnomalyDirector.Accent,1,Mathf.PerlinNoise(Time.time*2,0));
   return;
  }
  if(Time.time<nextEvent||!AnomalyDirector.AmbientAllowed(InteractionFocus120.View()))return;
  float tension=AnomalyDirector.Pressure;
  nextEvent=Time.time+Random.Range(Mathf.Lerp(45,30,tension),Mathf.Lerp(90,65,tension));
  int choices=AmbientSound130.ReduceFlashes?3:4;
  int kind=Random.Range(0,choices);
  if(kind==lastEvent)kind=(kind+1)%choices;
  lastEvent=kind;
  if(kind!=3){
   Vector2 offset=Random.insideUnitCircle.normalized*Random.Range(12f,22f);
   transform.position=player.transform.position+new Vector3(offset.x,1.5f,offset.y);
   float rain=weather?weather.intensity:0;
   source.PlayOneShot(kind==0?rustle:kind==1?distant:knock,
    (.45f+tension*.15f)*Mathf.Lerp(1,.65f,rain)*AnomalyDirector.Accent);
  }else{
   float nearest=18;
   foreach(var light in FindObjectsByType<Light>()){
    if(light.type!=LightType.Point||!light.enabled||light.intensity<=0||light.transform.IsChildOf(player.transform))continue;
    float distance=Vector3.Distance(player.transform.position,light.transform.position);
    if(distance<nearest){nearest=distance;affected=light;}
   }
   if(!affected)return;
   originalIntensity=affected.intensity;remaining=Random.Range(1.5f,3f);flickering=true;
  }
  AnomalyDirector.Rustle();
 }
 void Restore(){if(flickering&&affected)affected.intensity=originalIntensity;affected=null;flickering=false;}
 void OnDisable(){Restore();if(source)source.Stop();}
 void OnDestroy(){if(rustle)Destroy(rustle);if(distant)Destroy(distant);if(knock)Destroy(knock);}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(FindAnyObjectByType<FoundationPlayer>()&&!FindAnyObjectByType<Atmosphere56>())new GameObject("RC56 Atmospheric events").AddComponent<Atmosphere56>();}
}
}