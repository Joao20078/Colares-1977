using UnityEngine;
using Cue=Colares.AmbientSound130.Cue;

namespace Colares {
 public sealed partial class AnomalyDirector {
  const int MysteryStart=40;
  const string LastEncounter="Colares.UltimoSinal180";
  const string Negatives="Colares.Negativos180";
  internal static bool Mystery=>Current>=MysteryStart;
  internal static bool MysteryScore=>Mystery&&instance.id>=43&&instance.id<Regional&&instance.observed&&
      instance.elapsed>Catalog[instance.id].seconds*.53f&&instance.elapsed<Catalog[instance.id].seconds*.84f;
  internal static float Undertone=>Mystery?instance.undertone:1;
  Vector3 timing,trail;
  float stride,stillTime,undertone,handedness,gaze,breakAt;
  bool deferred,answerStep;
  // Recorded as one integer per slot. A midpoint reload never reconstructs a light or a sound.
  void ResetRhythm(bool clear){
   if(clear){Campaign163.DeleteKey(LastEncounter);Campaign163.DeleteKey(Negatives);}
   previous=Campaign163.GetInt(LastEncounter)-1;
   if(previous<0||previous>=Catalog.Length)previous=-1;
   wait=previous<0?Random.Range(33f,57f):Random.Range(46f,74f);
   deferred=false;stride=stillTime=0;trail=reporter?reporter.transform.position:default;
  }
  static int Family(int n)=>n switch{
   48 or 49 or 59=>0,47 or 54 or 57=>1,50 or 51 or 53 or 55 or 58=>2,52 or 60=>3,46 or 56=>4,
   0 or 1 or 4 or 5 or 26 or 28 or 32 or 33 or 40 or 44=>0,
   6 or 8 or 9 or 10 or 24 or 29 or 35 or 41=>1,
   12 or 14 or 19 or 23 or 30 or 31 or 36 or 38 or 42 or 43=>2,
   16 or 20 or 27 or 39=>3,
   _=>4
  };
  // A partial glimpse is not a conclusion. Allow the film to exist independently
  // of the notebook: Miguel cannot describe the bell before it rings.
  bool Understood=>observed&&(id switch{
   40=>elapsed>=timing.y&&elapsed>=Catalog[id].seconds*.32f,
   41=>answerStep,
   42=>elapsed>=timing.y,
   43=>elapsed>=timing.z,
   44=>reflectionSeen,
   45=>elapsed>=timing.y,
   >=Regional=>witnessed,
   _=>true
  });
  bool reflectionSeen;
  internal static string SignalNote(int n){
   if(n<MysteryStart||n>=Catalog.Length||!Recorded(n,0,Campaign163.GetInt(SecondPage)))return null;
   return Lex.Show(Catalog[n].note);
  }
  void EndEncounter(bool interrupted){
   SaveSighting();
   int ended=id;
   last[ended]=Time.time;
   if(Understood&&Campaign163.Active>=0)Campaign163.SetInt(LastEncounter,ended+1);
   // A missed regional cue can be offered again after a full quiet interval.
   bool missed=ended>=Regional&&!Understood;
   previous=missed?-1:ended;
   if(missed)last[ended]=Time.time-RecoveryFor(ended)+Retry(ended);
   Aftermath(ended,Understood);
   placeAfter=Time.time+Random.Range(56f,88f);
   Cancel();
   float relief=ended>=MysteryStart?Random.Range(28f,45f):Random.Range(17f,29f);
   Phenomena12.Rest(interrupted?18:relief);
   wait=interrupted?Random.Range(26f,43f):Random.Range(40f,77f)+Mathf.Min(19,Catalog[ended].seconds)-tension*15;
   deferred=false;stride=0;
  }
  void TrackWalk(Vector3 position){
   var delta=position-trail;delta.y=0;
   if(delta.sqrMagnitude>.0196f){
    if(delta.sqrMagnitude<4)stride=Mathf.Min(18,stride+delta.magnitude);
    else stride=0;
    trail=position;stillTime=0;
   }else stillTime+=Time.deltaTime;
  }
  bool CanStage(int n,float dark){
   if(!eye||dark<.8f)return false;
   Vector3 pos=eye.transform.position;
   if(n==40||n==44)return pos.x<=-51&&eye.transform.forward.x<-.46f&&Mathf.Abs(pos.z+32)<26;
   if(n==42)return weather&&weather.indoors;
   if(n==45)return pos.z>190||pos.x>28;
   return true;
  }
  float Affinity(int n){
   // A memory changes the odds. No document or interview is a trigger.
   int memory=n switch{40=>0,41=>6,42=>2,43=>5,44=>3,_=>4};
   float score=StoryEvents1211.Found(memory)?.44f:.05f;
   if(n==41&&stride>4)score+=.33f;
   if(n==44&&stillTime>1.8f)score+=.31f;
   if(n==42&&reporter&&reporter.LampLit)score+=.16f;
   if(n==45)score+=tension*.51f;
   return score;
  }
  bool DelayForSilence(float pressure){
   // Some approaches lead only to ordinary sounds. Never postpone two in succession.
   if(deferred||Random.value>=Mathf.Lerp(.31f,.11f,pressure))return false;
   deferred=true;wait=Random.Range(10f,23f);placeAfter=Time.time+wait;
   if(stillTime<2.4f){
    var location=weather&&weather.indoors?Cue.Creak:eye.transform.position.x<-51?Cue.Splash:Cue.Leaves;
    var p=eye.transform.position-eye.transform.forward*4+eye.transform.right*(Random.value>.5f?3:-3);
    AmbientSound130.Play(location,AmbientSound130.Bus.Natureza,p,.21f,true,Random.Range(.83f,1.09f));
   }
   Phenomena12.Rest(8);return true;
  }

  // A fleeting signal is still there through the viewfinder. Sample only a visible light
  // in the bright frame at shutter time, independent of the normal four field subjects.
  internal static int Negative(Camera lens){
   if(!Mystery||instance.eye!=lens||!instance.visibleNow)return -1;
   if(Current>=Regional&&Current!=48&&!instance.witnessed)return -1;
   if((Campaign163.GetInt(Negatives)&(1<<(Current-MysteryStart)))!=0)return -1;
   foreach(var spark in instance.sparks){
    if(!spark.enabled)continue;
    if(Current==48&&(spark!=instance.sparks[2]||instance.elapsed<Catalog[48].seconds*.42f))continue;
    var at=spark.transform.position;
    var v=lens.WorldToViewportPoint(at);
    if(v.z>0&&Mathf.Abs(v.x-.5f)*lens.aspect<.49f&&Mathf.Abs(v.y-.5f)<.32f&&instance.ClearSight(at))
     return Current;
   }
   return -1;
  }
  internal static void Developed(int n){
   if(n<MysteryStart||n>=Catalog.Length)return;
   Campaign163.SetInt(Negatives,Campaign163.GetInt(Negatives)|(1<<(n-MysteryStart)));
   if(n==Current){
    instance.observed=true;
    if(n==48)instance.witnessed=true;
    instance.SaveSighting();
   }
  }
  static readonly Vector3[] entrances={
   new(1.15f,1.53f,9.6f),new(2.1f,5.2f,11.9f),new(1.2f,4.6f,10.65f),
   new(2.4f,6.3f,12.4f),new(3.36f,9.1f,14.8f),new(4.2f,10.7f,17.6f)
  };
  void PrepareMystery(){
   handedness=Random.value<.5f?-1:1;gaze=undertone=0;answerStep=reflectionSeen=false;
   breakAt=Random.Range(.39f,.57f);
   timing=entrances[id-MysteryStart]+Vector3.one*Random.Range(-.28f,.58f);
   if(id!=40)timing.y+=Random.Range(-.47f,.57f);
   watcher=from;still=0;
   float range=id switch{40=>16,41=>8,42=>1.5f,43=>12,44=>24,_=>14};
   center=from+forward*range;
   if(id==40||id==44){center.x=Mathf.Min(-74,center.x);center.y=-.17f;}
  }
  void PlayMystery(float old){
   for(int k=0;k<3;k++){
    if(old>=timing[k]||elapsed<timing[k])continue;
    var side=right*handedness;
    var p=k==2?from-forward*3+side*2:Vector3.Lerp(from,focus,.45f);
    Cue sound=Catalog[id].sound;
    switch(id){
     case 40:
      p=k<2?from-Vector3.up*1.6f+side*(k-.5f):center+side*2;
      if(k==2)sound=Cue.Wake;
      break;
     case 41:
      if(k==1)continue; // the missing footfall is answered only after Miguel stops
      p=from+side*(k==0?3:-4)-forward*2;
      sound=k==0?Cue.Grass:Cue.Leaves;break;
     case 42:
      p=from+(k==1?forward:-forward)*1.7f+side*(1-k);
      sound=k==0?Cue.Wick:k==1?Cue.Shutters:Cue.Creak;
      if(k==2&&Campaign163.Active>=0&&!Menu16.FreeExploration&&Campaign163.GetInt("Colares.Drift12")==0){
       foreach(var door in doors){
        if(!door)continue;
        Vector3 offset=door.transform.position-from;
        if(offset.sqrMagnitude<9||offset.sqrMagnitude>39||Vector3.Dot(offset,forward)>-.4f)continue;
        if(!door.Drift())continue;
        p=door.transform.position;
        Campaign163.SetInt("Colares.Drift12",1);break;
       }
      }
      break;
     case 43:
      if(k==2){sound=Cue.Bell;p=from-Vector3.up*1.3f;}
      break;
     case 44:
      p=k==2?from+side*2:center+side*(8-5*k);
      if(k==2)sound=Cue.Drip;break;
     case 45:
      if(k==1)sound=Cue.Paddle;
      if(k==2)sound=Cue.Costado;
      break;
    }
    AmbientSound130.Play(sound,AmbientSound130.Bus.Fenomenos,p,k==2?.29f:.39f,true,.88f+.065f*k);
   }
  }

  void DrawMystery(float u,Color cold,Color amber,Color mint){
   Vector3 up=Vector3.up,side=right*handedness;
   float opening=Phase(u,.08f,.36f),release=1-Phase(u,.7f,.98f);
   float arc=opening*release,comfort=AmbientSound130.ReduceFlashes?.33f:1;
   float level=arc;
   hush=Phase(u,.015f,.22f)*release*.84f;noise=0;
   undertone=Phase(u,.18f,.38f)*release*.58f;
   Color tint=cold;
   switch(id){
    case 40:{ // The knock travels through the boards. The two halves of the wake separate.
     float drift=Phase(u,.22f,.82f);
     var p=center-forward*drift*4;
     float swell=Phase(u,.21f,.44f)*release;
     for(int k=0;k<3;k++){
      var at=p+up*(.28f+k*.13f)-forward*k*1.65f+side*((k-1)*drift*2.1f);
      Thread(k,at,side*(1.2f+4*drift),forward*(.82f+drift),.095f,.1f,2.95f,swell*.7f,cold);
      Flare(k,at+up*(.27f+k*.29f),.64f,swell, k==1?amber:cold);
     }
     Shader.SetGlobalVector(Wake,new Vector4(p.x,p.z,elapsed*2,swell*comfort));
     level=swell*5;break;
    }
    case 41:{ // A second walker passes the place where Miguel stopped.
     var motion=eye.transform.position-watcher;motion.y=0;
     if(motion.sqrMagnitude>.028f){watcher=eye.transform.position;still=0;}
     else still+=Time.deltaTime;
     if(!answerStep&&still>.75f&&elapsed>timing.y&&u<.76f){
      answerStep=true;
      AmbientSound130.Play(Cue.AnsweringSteps,AmbientSound130.Bus.Fenomenos,from-forward*1.55f-side,.41f,true,.81f);
     }
     var at=from+forward*(2+Phase(u,.12f,.76f)*9)+side*(3-6*Phase(u,.24f,.68f));
     float look=Vector3.Dot((at-eye.transform.position).normalized,eye.transform.forward);
     gaze=Mathf.MoveTowards(gaze,look>.975f?1:0,Time.deltaTime*2.2f);
     float light=arc*(1-.89f*gaze);
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(at.x,0,at.z,arc*comfort));
     for(int k=0;k<3;k++)Flare(k,at+up*(k*.26f-.62f)+side*(k*.24f),.53f,light*(1-.22f*k),amber);
     tint=mint;level=light*4;hush*=answerStep?.51f:1;break;
    }
    case 42:{ // Projection falls across actual surfaces, then an answering glint behind the slats.
     float turn=Phase(u,.31f,.72f);
     var axis=(forward+side*(.72f-1.3f*turn)-up*.27f).normalized;
     var lens=from+up*.22f-side*.26f;
     spill.transform.rotation=Quaternion.LookRotation(axis);
     var at=lens+axis*.93f;
     float gap=1-.82f*Phase(u,.39f,.475f)*(1-Phase(u,.5f,.63f));
     Flare(0,at,.17f,arc*gap*.62f,amber);
     Flare(1,at+side*.09f,.08f,arc*gap,cold);
     noise=arc*.16f;level=arc*gap*14;tint=Color.Lerp(amber,cold,turn);
     focus=lens;break;
    }
    case 43:{ // Lamps dim in the opposite order to the passing lights.
     float travel=Phase(u,.15f,.77f);
     var street=center+side*(8-16*travel);
     for(int k=0;k<3;k++){
      float pass=Phase(u,.14f+.074f*k,.34f+.074f*k)*(1-Phase(u,.55f+.074f*k,.74f+.074f*k));
      Flare(k,street+side*k*1.41f+up*(2.31f-k*.63f+Mathf.Sin(travel*3.14f)),.89f,pass, k==1?mint:amber);
     }
     focus=center-side*(8-16*travel)-forward*4;
     level=arc*3;tint=amber;break;
    }
    case 44:{ // The reflection survives its source and crosses against the current.
     var p=center+side*(5-Phase(u,.24f,.82f)*10);
     float source=arc*(1-Phase(u,breakAt,breakAt+.09f));
     float ghost=Phase(u,.25f,.44f)*(1-Phase(u,.77f,.94f));
     Flare(0,p+up*4.9f,1.48f,source,amber);
     var reflection=p+up*.48f;
     if(!reflectionSeen&&observed&&source<.01f&&ghost>.28f&&InSight(reflection))reflectionSeen=true;
     Flare(1,reflection,1.04f,ghost,cold);
     for(int k=0;k<3;k++)
      Thread(k,p+up*.29f-forward*k*1.26f,side*(1.3f+.35f*k),forward*.48f,.117f,.08f,3,ghost*.65f,cold);
     focus=p+up*.43f;
     Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(p.x,p.y+.52f,p.z,ghost*comfort));
     Shader.SetGlobalVector(Wake,new Vector4(p.x,p.z,35-24*u,ghost*comfort));
     level=ghost*7;hush=ghost;break;
    }
    case 45:{ // A hollow outline emerges between trunks. It contracts under sustained attention.
     var p=center+up*2.27f;
     float facing=Vector3.Dot((p-eye.transform.position).normalized,eye.transform.forward);
     gaze=Mathf.MoveTowards(gaze,facing>.955f&&u>.35f?1:0,Time.deltaTime*.53f);
     float span=Phase(u,.19f,.51f)*(1-Phase(u,.69f,.93f))*(1-.47f*gaze);
     for(int k=0;k<3;k++){
      float a=2.0944f*k+u*3.61f;
      var x=side*(1.21f+3*span+k*.08f);
      var y=up*(1.87f+1.15f*span)+forward*.53f;
      Thread(k,p,x,y,.125f,a,1.92f,span,k==1?amber:mint);
      Flare(k,p+x*Mathf.Cos(a)+y*Mathf.Sin(a),.74f,span,k==1?amber:cold);
     }
     focus=p;
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(p.x,0,p.z,arc*comfort));
     hush=arc;noise=.25f*span;level=span*9;tint=mint;break;
    }
   }
   spill.transform.position=focus;spill.color=tint;
   spill.intensity=level*comfort;spill.enabled=spill.intensity>.01f;
  }
 }
}
