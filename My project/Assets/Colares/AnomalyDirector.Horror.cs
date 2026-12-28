using System.Collections.Generic;
using UnityEngine;
using Random=UnityEngine.Random;

namespace Colares {
 // One clock for optional disturbances, including the older lights over the water.
 // Story actions never have to acquire the clock or wait for it.
 public sealed partial class AnomalyDirector {
  public enum PressureBand { Calm, Unease, Suspense, Danger, Climax }
  public static PressureBand Intensity=>instance?instance.band:PressureBand.Calm;
  public static float Pressure=>instance?instance.tension:0;
  const string ComfortKey="Colares.Surpresas";
  internal static int Surprises {get;private set;}=2;
  internal static void SetSurprises(int value){
   Surprises=Mathf.Clamp(value,0,2);
   PlayerPrefs.SetInt(ComfortKey,Surprises);
  }
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  static void ReadIntensity()=>Surprises=Mathf.Clamp(PlayerPrefs.GetInt(ComfortKey,2),0,2);
  internal static float Accent=>Surprises switch{0=>.46f,1=>.68f,_=>1};
  static bool Sudden(int n)=>n is 9 or 29 or 35 or 42 or 45 or 50 or 53 or 54 or 55 or 57 or 58 or 59;
  static bool QuietOnly(int n)=>Surprises==0&&Sudden(n);
  static float Rate(int n)=>Surprises==1&&Sudden(n)?.72f:1;
  const string Prefix="Colares.Pulso.";
  readonly string[] cooldownKeys=new string[Catalog.Length];
  PressureBand band;
  float reprieve,shockAfter,motifAfter,skyAfter;
  int lastMotif=-1;
  bool suspended;
  Light clearingLight;
  public static float Anticipation=>!instance||Active||instance.suspended||instance.wait<=0||Time.time<instance.calmUntil||
   Time.time<Phenomena12.RestUntil||instance.story&&instance.story.SignalActive||
   instance.band<PressureBand.Suspense||VillageDialogue10.Speaking||PhotoArchive45.UsingCamera||
   Time.timeScale<=0||instance.movie&&instance.movie.Playing||StoryEvents1211.InField?0:
   Mathf.SmoothStep(0,.28f,Mathf.InverseLerp(9,2,instance.wait))*Accent;
  static float RecoveryFor(int n)=>n switch{
   12 or 18 or 19 or 6=>125, 14 or 16 or 21=>215,
   >=Regional=>225,>=NightStart=>260,_=>170
  };
  static float Retry(int n)=>Sudden(n)?112:65;
  static PressureBand Minimum(int n)=>n switch{
   // The footprints only exist in chapter two (cap .36); the receiver
   // needs to work even in a quiet room during the third chapter.
   49 or 51 or 52=>PressureBand.Unease,
   56 or 57 or 59=>PressureBand.Danger,
   >=40=>PressureBand.Suspense,
   _=>PressureBand.Unease
  };
  // A single eligibility check is shared by the broad draw and the short
  // location window. A regional hint must never bypass the surprise budget.
  bool Available(int n){
   if(QuietOnly(n)||n==previous||Time.time-last[n]<RecoveryFor(n))return false;
   if(n>=24&&Known(n))return false;
   if(Sudden(n)&&Time.time<shockAfter)return false;
   return Time.time>=motifAfter||Family(n)!=lastMotif;
  }
  bool CanOffer(int n)=>Available(n)&&band>=Minimum(n);
  static float Exposure(Vector3 pos,bool inside){
   if(inside)return .09f;
   if(Mathf.Abs(pos.x)<12&&pos.z>145&&pos.z<191)return .13f;
   if(pos.z>=191||pos.x>24)return .16f;
   if(pos.x< -50)return Mathf.Abs(pos.z+32)<4?.12f:.075f;
   return -.035f;
  }
  static PressureBand At(float value)=>value<.17f?PressureBand.Calm:
   value<.37f?PressureBand.Unease:value<.60f?PressureBand.Suspense:
   value<.84f?PressureBand.Danger:PressureBand.Climax;
  void SetPressure(float value){
   tension=Mathf.Clamp01(value);
   var next=At(tension);
   // A small dead zone avoids oscillation when crossing a porch threshold.
   if(next>=band||At(tension+.026f)<band)band=next;
  }
  void Ease(float seconds){
   calmUntil=Mathf.Max(calmUntil,Time.time+seconds);
   reprieve=Mathf.Max(reprieve,Time.time+seconds+12);
   SetPressure(Mathf.Min(tension,.11f));
  }
  float Buildup(Vector3 pos,int pace,float dark,float rain){
   float chapter=CampaignDirector174.Pressure(pace);
   float baseLine=Menu16.FreeExploration?.25f+.29f*dark+.14f*(pace/16f):
    .06f+chapter*.73f;
   float recent=Mathf.Clamp01((reprieve-Time.time)/18);
   float drift=Mathf.Clamp01(stride/11)*.063f+rain*.047f;
   float aim=baseLine+Exposure(pos,weather&&weather.indoors)+drift-.31f*recent;
   if(!Menu16.FreeExploration)aim=Mathf.Min(aim,pace<4?.36f:pace<8?.57f:pace<12?.82f:1);
   if(Time.time<calmUntil)aim=.07f;
   SetPressure(Mathf.MoveTowards(tension,aim,Time.deltaTime*(aim<tension?.085f:.024f+.012f*chapter)));
   return Mathf.Lerp(chapter,tension,.64f);
  }
  void Aftermath(int n,bool witnessedEvent){
   lastMotif=Family(n);
   motifAfter=Time.time+(witnessedEvent?85:42);
   if(Sudden(n))shockAfter=Time.time+(Surprises==1?205:119);
   skyAfter=Time.time+Random.Range(38f,57f);
   Ease(witnessedEvent?Random.Range(18f,29f):14);
  }
  static bool FocusLocked(Camera cam,bool viewfinder,bool ownGlow=false){
   if(!cam||VillageDialogue10.Speaking||VillageDialogue10.ClosedFrame==Time.frameCount||
      Cinematic15.ClosedFrame==Time.frameCount||(!ownGlow&&CinematicAtmosphere133.Visible)||
      StoryEvents1211.Active||StoryEvents1211.InField||StoryEvents1211.FieldReading||
      FoundationPlayer.Reaching||InteractionFocus120.Blocked(viewfinder))return true;
   return !viewfinder&&(PhotoArchive45.UsingCamera||Controls159.Tap(Cmd.Camera));
  }
  // Legacy authors retain their scene bindings. Only the director can admit
  // optional movement, sounds or light. Required field actions bypass this gate.
  internal static bool AmbientAllowed(Camera cam,bool sky=false){
   var a=instance;
   if(!a||!a.isActiveAndEnabled||!a.evidence||a.suspended||Active||
      a.band<PressureBand.Unease||Time.time<a.calmUntil||Time.time<Phenomena12.RestUntil||
      (sky&&Time.time<a.skyAfter)||a.story&&a.story.SignalActive||
      a.movie&&(a.movie.Playing||a.movie.ReviewReady)||FocusLocked(cam,false))return false;
   if(!Menu16.FreeExploration&&(a.evidence.Pace<2||a.evidence.Pace>=16||a.evidence.LeavingRoom))return false;
   return !StoryEvents1211.ClearApproach(a.evidence,cam.transform.position)&&
    Investigation11.LastCollectionFrame<Time.frameCount-1&&
    !Controls159.Tap(Cmd.Use)&&!Controls159.Tap(Cmd.Tune);
  }
  // A running light may be photographed. A newly raised camera cannot summon one.
  internal static bool SkyAllowed(Camera cam,bool underway,bool windowLight=false){
   var a=instance;
   if(!underway)return AmbientAllowed(cam,true)&&(windowLight||!a.weather||!a.weather.indoors);
   return a&&a.isActiveAndEnabled&&!Active&&a.evidence&&(!a.movie||!a.movie.Playing)&&
    !FocusLocked(cam,true,windowLight)&&!StoryEvents1211.ClearApproach(a.evidence,cam.transform.position);
  }
  internal static void Rustle(){
   if(instance)instance.calmUntil=Mathf.Max(instance.calmUntil,Time.time+12);
  }
  internal static bool DistrictAllowed(int region,Camera cam){
   if(!AmbientAllowed(cam)||region<0)return false;
   if(region==0)return true;
   int motif=region==1?2:1;
   if(instance.band<PressureBand.Suspense||instance.lastMotif==motif&&Time.time<instance.motifAfter)return false;
   return region!=2||Surprises!=0&&Time.time>=instance.shockAfter;
  }
  internal static void DistrictBegan(int region){
   if(!instance)return;
   instance.lastMotif=region==1?2:1;
   instance.motifAfter=Time.time+85;
   if(region==2)instance.shockAfter=Time.time+(Surprises==1?205:119);
   instance.Ease(23);
  }
  internal static void SkyEnded(){
   if(!instance)return;
   instance.Ease(22);
   instance.wait=Mathf.Max(25,instance.wait);
   instance.skyAfter=Time.time+74;
  }

  // Store remaining durations on the main thread, only while an existing save
  // is being assembled. Never persist Unity time or a half-played apparition.
  static int Left(float until)=>Mathf.Clamp(Mathf.CeilToInt(until-Time.time),0,360);
  internal static void CaptureRhythm(Dictionary<string,int> journal){
   if(instance&&instance.spill&&Campaign163.Active>=0)instance.Pack(journal);
  }
  void Pack(Dictionary<string,int> journal){
   bool playing=id>=0;
   journal[Prefix+"t"]=playing?80:Mathf.RoundToInt(tension*1000);
   journal[Prefix+"next"]=Mathf.CeilToInt(Mathf.Max(playing?43:0,wait));
   journal[Prefix+"near"]=Mathf.Max(playing?58:0,Left(placeAfter));
   journal[Prefix+"rest"]=Mathf.Max(playing?25:0,Left(calmUntil),Left(Phenomena12.RestUntil));
   journal[Prefix+"release"]=Mathf.Max(playing?36:0,Left(reprieve));
   journal[Prefix+"sky"]=Mathf.Max(playing||story&&story.SignalActive?45:0,Left(skyAfter));
   journal[Prefix+"motif"]=1+(playing?Family(id):lastMotif);
   journal[Prefix+"same"]=Mathf.Max(playing?65:0,Left(motifAfter));
   journal[Prefix+"shock"]=Mathf.Max(playing&&Sudden(id)?(Surprises==1?205:119):0,Left(shockAfter));
   if(playing&&Understood)journal[LastEncounter]=id+1;
   for(int i=0;i<last.Length;i++){
    var key=cooldownKeys[i]??=Prefix+i;
    int remaining=Left(last[i]+RecoveryFor(i));
    if(i==id)remaining=Mathf.CeilToInt(Understood?RecoveryFor(i):Retry(i));
    if(remaining>0)journal[key]=remaining;
    else journal.Remove(key);
   }
  }
  void ResumeRhythm(bool clear){
   bool saved=!clear&&Campaign163.Active>=0&&Campaign163.GetInt(Prefix+"t",-1)>=0;
   int Read(string key,int cap=360)=>saved?Mathf.Clamp(Campaign163.GetInt(key),0,cap):0;
   band=PressureBand.Calm;
   SetPressure(Read(Prefix+"t",1000)/1000f);
   if(saved){
    wait=Mathf.Max(8,Read(Prefix+"next"));
    calmUntil=Mathf.Max(calmUntil,Time.time+Read(Prefix+"rest"));
    placeAfter=Mathf.Max(Time.time+12,Time.time+Read(Prefix+"near"));
   }
   reprieve=Time.time+Read(Prefix+"release");
   skyAfter=Time.time+Read(Prefix+"sky");
   shockAfter=Time.time+Read(Prefix+"shock");
   motifAfter=Time.time+Read(Prefix+"same");
   lastMotif=Read(Prefix+"motif",5)-1;
   lastQuietFrame=-2;suspended=false;
   for(int i=0;i<last.Length;i++){
    var key=cooldownKeys[i]??=Prefix+i;
    int left=Read(key);
    last[i]=left>0?Time.time+left-RecoveryFor(i):-999;
   }
  }
 }
}
