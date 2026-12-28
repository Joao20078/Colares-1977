using UnityEngine;
using UnityEngine.Audio;
namespace Colares {
[DisallowMultipleComponent]
public sealed class AmbientSound130 : MonoBehaviour {
 public enum Bus { Master, Musica, Ambiente, Natureza, Efeitos, Fenomenos, Interface }
 public enum Cue { Confirm, Paper, Switch, Frog, Bird, Bark, Engine, Pot, Chatter, Splash, Creak, Grass, Step, Pause, Signal, Wake, Wire, Bell, Wood, Leaves, Wick, Static, Cricket, Drip, Paddle, Tuning, CanopyReply, Undertow, AnsweringSteps, Filament, Shutters, Assobio, Resposta, Brejo, Palha, Costado, Corrente, Copa, Fio, Veneziana, Carretilha, Costura, Moinho, Ralador, Batel, Breath, Knuckle, Obturador }
 static AmbientSound130 current;
 static AudioMixer mixer;
 static readonly AudioMixerGroup[] groups=new AudioMixerGroup[7];
 static readonly string[] labels={Lex.Key("AmbientSound.0"),Lex.Key("AmbientSound.1"),Lex.Key("AmbientSound.2"),Lex.Key("AmbientSound.3"),Lex.Key("AmbientSound.4"),Lex.Key("AmbientSound.5"),Lex.Key("AmbientSound.6")};
 static readonly float[] gains=new float[7];
 static readonly float[] defaults={.85f,.6f,.85f,.9f,.8f,.75f,.8f};
 static bool gentle;
 public static bool ReduceFlashes {get;private set;}
 // Reserve one source for the tool in Miguel's hands. A burst of wind,
 // birds or radio static must not exhaust the player's mechanical feedback.
 const int sharedVoices=8, breathChannel=sharedVoices+3;
 readonly AudioSource[] voices=new AudioSource[breathChannel+1];
 readonly AudioClip[] library=new AudioClip[System.Enum.GetValues(typeof(Cue)).Length];
 readonly AudioLowPassFilter[] obstructions=new AudioLowPassFilter[breathChannel+1];
 readonly float[] meter=new float[512];
 float nextMeter,trim=1;
 // Short bursts share headroom. Never lift a quiet passage or rewrite a slider.
 void Headroom(){
  if(!mixer||Time.unscaledTime<nextMeter)return;
  nextMeter=Time.unscaledTime+.05f;
  float peak=0;
  for(int ch=0;ch<2;ch++){
   AudioListener.GetOutputData(meter,ch);
   for(int i=0;i<meter.Length;i++)peak=Mathf.Max(peak,Mathf.Abs(meter[i]));
   if(AudioSettings.speakerMode==AudioSpeakerMode.Mono)break;
  }
  float desired=peak>.78f?Mathf.Max(.48f,trim*.76f/peak):peak<.61f?1:trim;
  float amount=Mathf.MoveTowards(trim,desired,desired<trim?.23f:.012f);
  if(Mathf.Abs(trim-amount)<.0001f)return;
  trim=amount;
  mixer.SetFloat("Master",gains[0]>.0001f?20*Mathf.Log10(gains[0]*trim):-80);
 }
 float nextOcclusion,roomBlend,storm,withdraw;

 AudioReverbZone room;
 Cinematic15 cinema;
 float delay=2f;
 int serial;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void LoadMix(){
  current=null;
  mixer=Resources.Load<AudioMixer>("Colares151");
  for(int i=0;i<groups.Length;i++){
   var key=((Bus)i).ToString();
   var matches=mixer?mixer.FindMatchingGroups(key):null;
   groups[i]=matches!=null&&matches.Length>0?matches[0]:null;
   if(!groups[i])Debug.LogError("Grupo de som ausente "+key);
  }
  ReadLevels("Colares.");
  gentle=PlayerPrefs.GetInt("Colares.Soft",0)==1;
  ReduceFlashes=PlayerPrefs.GetInt("Colares.NoFlash",0)==1;
 }
 public static void Route(AudioSource source,Bus bus){
  if(source)source.outputAudioMixerGroup=groups[(int)bus];
 }
 public static bool SetMix(){
  bool ok=mixer;
  if(!mixer)return false;
  for(int i=0;i<gains.Length;i++){
   float gain=gains[i]*(i==0&&current?current.trim:1);
   if(gentle&&(i==4||i==5))gain*=.48f;
   ok&=mixer.SetFloat(((Bus)i).ToString(),gain>.0001f?20*Mathf.Log10(gain):-80);
  }
  return ok;
 }
 internal static string Channel(int i)=>Lex.Show(labels[i]);
 internal static float Gain(int i,bool reset)=>reset?defaults[i]:gains[i];
 internal static bool Gentle=>gentle;
 internal static void Configure(float[] values,bool soft,bool reduce){
  values.CopyTo(gains,0);gentle=soft;ReduceFlashes=reduce;SetMix();
 }
 static string LevelKey(string prefix,int i)=>prefix+(i==0?"Volume":"Sound."+(Bus)i);
 static void ReadLevels(string prefix){
  for(int i=0;i<gains.Length;i++)gains[i]=Mathf.Clamp01(PlayerPrefs.GetFloat(LevelKey(prefix,i),defaults[i]));
 }
 static void WriteLevels(string prefix){
  for(int i=0;i<gains.Length;i++)PlayerPrefs.SetFloat(LevelKey(prefix,i),gains[i]);
 }
 public static void Store(){
  WriteLevels("Colares.");
  PlayerPrefs.SetInt("Colares.Soft",gentle?1:0);
  PlayerPrefs.SetInt("Colares.NoFlash",ReduceFlashes?1:0);
 }
 static AudioClip Synthesize(Cue cue){
  const int rate=22050;
  float[] lengths={.18f,.42f,.14f,1.6f,1.4f,1.25f,5,1.1f,3.4f,1.5f,1.35f,.38f,.29f,.32f,3.4f,2.4f,4.8f,5.3f,.58f,2.6f,1.8f,2.5f,3.9f,1.28f,2.15f,3.22f,2.46f,5.9f,2.7f,6.4f,3.7f};
  var data=new float[Mathf.RoundToInt(rate*(cue==Cue.Breath?.79f:cue==Cue.Knuckle?.76f:cue==Cue.Obturador?.59f:lengths[(int)cue]))];
  var rng=new System.Random(1977+(int)cue);
  float a=0,b=0;
  for(int i=0;i<data.Length;i++){
   float t=i/(float)rate, u=i/(float)data.Length;
   float n=(float)rng.NextDouble()*2-1;
   a+=.12f*(n-a);b+=.028f*(a-b);
   float w=t*Mathf.PI*2;
   float Pulse(float hz,float power)=>Mathf.Pow(Mathf.Max(0,Mathf.Sin(w*hz)),power);
   float Ring(float hz)=>Mathf.Sin(w*hz);
   float v=0;
   switch(cue){
    case Cue.Confirm:v=(Ring(440)+.6f*Ring(660))*Mathf.Exp(-22*t);break;
    case Cue.Paper:v=(n-a)*(.21f+.8f*Pulse(7,3))+a*(.48f+Pulse(3.2f,5))+.23f*b*Ring(63);break;
    case Cue.Switch:v=(.82f*n+.75f*Ring(1210))*Mathf.Exp(-96*t)+.65f*a*Pulse(14,8)+.27f*Ring(585)*Mathf.Exp(-94*Mathf.Abs(t-.039f));break;
    case Cue.Frog:v=Pulse(1.4f,3)*(.7f*Ring(188)+.3f*Ring(373))*(.7f+.3f*Ring(29));break;
    case Cue.Bird:v=Pulse(2.7f,3)*Mathf.Sin(w*1660+68*Ring(3)+4*Ring(11));break;
    case Cue.Bark:v=Pulse(1.85f,6)*(a*2+Mathf.Sin(w*245+18*Ring(4))*.58f+Ring(492)*.23f);break;
    case Cue.Engine:{
     float rev=w*61+4*Ring(.53f);
     v=(Mathf.Sin(rev)+.46f*Mathf.Sin(2*rev)+b*3)*(.52f+.22f*Ring(13))+a*Pulse(1.3f,2);
     break;
    }
    case Cue.Pot:v=(Ring(713)+.4f*Ring(1209)+n*.16f)*Mathf.Exp(-12*(t%.43f));break;
    // Slot retained for serialized IDs. No simulated village voices.
    case Cue.Chatter:break;
    case Cue.Undertow:{
     // The boat resonance runs backwards against a slower wash.
     float beat=Ring(.31f);
     v=.39f*Mathf.Sin(w*68+3*beat)+.21f*Ring(70.4f)+.23f*Mathf.Sin(w*139-17*u*u)
       +b*(2.1f+1.5f*beat)+.29f*a*Pulse(.7f,3);break;
    }
    case Cue.AnsweringSteps:{
     // Two contacts in damp litter followed by a shorter twig snap.
     float age=t<1.08f?t-.33f:t<1.82f?t-1.08f:t-1.82f;
     float weight=t<1.08f?.87f:t<1.82f?1:.38f;
     if(age>=0)v=weight*(Mathf.Exp(-age*15)*(Ring(103)+1.8f*a)+
       .49f*(n-b)*Mathf.Exp(-age*7)+.54f*a*Mathf.Exp(-Mathf.Abs(age-.16f)*17));
     break;
    }
    case Cue.Breath:{
     // Two bands of filtered air. No voiced oscillator or dialogue trigger.
     float intake=Mathf.Exp(-12*(u-.31f)*(u-.31f));
     v=((a-b)*2.8f+(n-a)*.28f)*intake;break;
    }
    // Two curtains, mirror return, then the thumb lever winding past its ratchet.
    case Cue.Obturador:{
     float Stroke(float start,float hz,float damping){
      float d=t-start;
      return d<0?0:Mathf.Exp(-d*damping)*(.54f*Ring(hz)+.21f*Ring(hz*2.37f)+1.28f*(n-a)+a);
     }
     float wind=Mathf.Clamp01((t-.19f)/.21f);
     float phase=wind*(13-3*wind);
     float tooth=Mathf.Exp(-12*(phase-Mathf.Floor(phase)))*Mathf.Sin(wind*Mathf.PI);
     v=Stroke(.004f,760,143)+.73f*Stroke(.023f,514,82)+Stroke(.093f,349,59)+
       .34f*Stroke(.137f,207,82)+.67f*tooth*(n+Ring(1420))+.48f*Stroke(.441f,582,76);
     break;
    }
    case Cue.Knuckle:{
     // A dull double knock on one face of a plank. The second is farther away.
     float age=t<.238f?t:t-.238f;
     float pressure=t<.238f?1:.62f;
     v=pressure*((Ring(146)+.49f*Ring(321)+.23f*Ring(477))*Mathf.Exp(-age*26)+
        (n+.35f*a)*.9f*Mathf.Exp(-age*118));break;
    }
    case Cue.Filament:{
     float bend=u*u*(3-2*u);
     float phase=w*156+230*bend;
     v=.45f*Mathf.Sin(phase)+.29f*Mathf.Sin(phase*1.019f+3*Ring(.31f))
      +.14f*Mathf.Sin(phase*3.02f+17*Ring(.84f))+.08f*a;break;
    }
    case Cue.Shutters:{
     float age=t<1.56f?t-.54f:t<1.87f?t-1.56f:t-1.87f;
     if(age>=0)v=(.8f*Ring(189)+.48f*Ring(473)+1.7f*a)*Mathf.Exp(-age*14);
     v+=.19f*Mathf.Sin(w*237+28*Ring(.37f))*Pulse(.41f,3)+b*.84f;break;
    }
    case Cue.Tuning:{
     float station=Mathf.Exp(-Mathf.Pow((t-1.64f)*2.9f,2));
     float carrier=Ring(196)+.61f*Ring(392)+.29f*Ring(588);
     v=(.33f*n+1.1f*b)*(.8f-.68f*station)+.21f*Mathf.Sin(w*(350+197*u)+9*Ring(1.2f))+
       station*carrier*(.41f+Pulse(4.6f,2));
     break;
    }
    case Cue.CanopyReply:{
     float whistle=Mathf.Exp(-Mathf.Pow((t-.58f)*6.1f,2))+.62f*Mathf.Exp(-Mathf.Pow((t-.958f)*10,2));
     float echo=Mathf.Exp(-Mathf.Pow((t-1.92f)*5.9f,2));
     v=whistle*Mathf.Sin(w*(1350-137*t)+4*Ring(13))+.54f*echo*Mathf.Sin(w*(852+61*t)+2*Ring(16));
     break;
    }
    case Cue.Splash:v=(a*2+b*3+n*.13f)*(.38f+.32f*Ring(1.4f)+.27f*Pulse(3,4))+
     .19f*Mathf.Sin(w*(330-180*u))*Pulse(4.3f,8)*Mathf.Exp(-2*t);break;
    case Cue.Creak:v=(.6f*Mathf.Sin(w*(154+26*t)+11*Ring(3)+.4f*a+.19f*Ring(38))+a)*(.55f+.3f*Ring(7));break;
    case Cue.Grass:v=(n-a+1.6f*b)*(.35f+Pulse(6,2));break;
    case Cue.Step:v=(a*2+Ring(93)*.64f)*Mathf.Exp(-15*t)+.26f*Ring(191)*Mathf.Exp(-33*Mathf.Abs(t-.076f));break;

    case Cue.Pause:v=Mathf.Sin(w*(360-430*t))*Mathf.Exp(-10*t);break;
    case Cue.Wire:v=.57f*Mathf.Sin(w*91+8*Ring(.41f))+.2f*Mathf.Sin(w*369+15*Ring(.36f))+.19f*Ring(93.68f);break;
    case Cue.Bell:v=(Ring(386)+.48f*Ring(811)+.29f*Ring(1023)+.24f*Ring(389))*Mathf.Exp(-.98f*t);break;
    case Cue.Wood:v=(Ring(143)+.61f*Ring(231)+.35f*Ring(527)+a*1.12f)*Mathf.Exp(-16*t)+.24f*Ring(105)*Mathf.Exp(-42*Mathf.Abs(t-.061f));break;
    case Cue.Leaves:v=(.32f*(n-a)+1.43f*a)*(.14f+Pulse(1.73f,3)+Pulse(4.9f,6)+.27f*Pulse(9.42f,9))*(.56f+.26f*Ring(11));break;
    case Cue.Wick:v=.19f*(n-a)*(.27f+Pulse(11,5))+.48f*Ring(1337)*Mathf.Exp(-22*Mathf.Abs(t-.55f))+.18f*Ring(714)*Pulse(2,21);break;
    case Cue.Static:v=(n-a+.18f*Ring(435)+.21f*Mathf.Sin(w*(1170-715*u)))*(.22f+.6f*Pulse(4.3f,5));break;
    case Cue.Cricket:v=(Ring(3460)+.57f*Ring(3550))*Pulse(15,2)*(.12f+Pulse(1.1f,2))+.11f*Ring(4140)*Pulse(3.4f,3);break;
    case Cue.Signal:v=(Mathf.Sin(w*106+5*Ring(.7f))+.38f*Ring(108)+.23f*Mathf.Sin(w*(317-27*u)))*(.38f+.16f*Ring(7))+a*Pulse(3,6);break;
    case Cue.Drip:{
     float drop=t<.46f?t:t-.46f;
     float pitch=t<.46f?575:814;
     v=(Mathf.Sin(2*Mathf.PI*drop*(pitch+920*drop))+.43f*a)*Mathf.Exp(-drop*20)+
       (b+.28f*a)*Mathf.Exp(-drop*6);
     break;
    }
    case Cue.Paddle:{
     // A short catch in the rowlock, the stroke and water draining off the blade.
     float catchTime=Mathf.Abs(t-.12f);
     float stroke=Mathf.Max(0,1-Mathf.Abs(t-.73f)*1.52f);
     v=(Ring(169)+.39f*Ring(417)+a)*Mathf.Exp(-catchTime*32)+
       (b*3.15f+a*.89f)*stroke+(.15f*n+a)*Pulse(5.72f,5)*Mathf.Exp(-Mathf.Abs(t-1.45f)*4);
     break;
    }
   }
   float env=cue==Cue.Obturador||cue==Cue.Knuckle||cue==Cue.Wood||cue==Cue.Bell||cue==Cue.Confirm||cue==Cue.Switch||cue==Cue.Step||cue==Cue.Pause||cue==Cue.Drip||cue==Cue.Paddle?Mathf.Clamp01(t*600)*Mathf.Clamp01((1-u)*15):Mathf.Sin(u*Mathf.PI);
   data[i]=Mathf.Clamp(v*.34f*env,-.82f,.82f);
  }
  var sound=AudioClip.Create(cue.ToString(),data.Length,1,rate,false);
  sound.SetData(data,0);return sound;
 }
 internal static void StopTape(Cue first,Cue second){
  if(!current)return;
  var s=current.voices[sharedVoices+2];
  if(s&&(s.clip==current.library[(int)first]||s.clip==current.library[(int)second]))s.Stop();
 }
 public static void Play(Cue cue,Bus bus,Vector3 position=default,float gain=.48f,bool spatial=false,float pitch=1){
  if(bus==Bus.Fenomenos)gain*=AnomalyDirector.Accent;
  if(!current||!current.isActiveAndEnabled)return;
  bool crank=cue is Cue.Carretilha or Cue.Costura or Cue.Moinho or Cue.Ralador;
  // Keep the delayed reply in sync with the second reflection, even during heavy rain.
  // Chapter six uses a sound behind the listener. It never belongs to an interview.
  bool throat=cue==Cue.Breath;
  if(cue==Cue.Chatter||throat&&VillageDialogue10.Speaking)return;
  int channel=throat?breathChannel:bus==Bus.Interface?sharedVoices+2:cue==Cue.Batel?sharedVoices+1:crank?sharedVoices:-1;
  int end=channel<0?sharedVoices:channel+1;
  for(int i=channel<0?0:channel;i<end;i++){
   var s=current.voices[i];
   if(!s||channel<0&&s.isPlaying)continue;
   if(channel>=0)s.Stop();
   int occupied=0;
   if(channel<0)for(int j=0;j<sharedVoices;j++)if(current.voices[j].isPlaying)occupied++;
   float layer=bus switch{
    Bus.Interface=>.8f,Bus.Fenomenos=>.92f,Bus.Natureza=>.84f,Bus.Ambiente=>.9f,_=>1
   };
   s.clip=current.library[(int)cue];
   s.volume=Mathf.Clamp01(gain*layer/Mathf.Sqrt(1+.23f*occupied));
   s.priority=bus==Bus.Interface?40:bus==Bus.Fenomenos?60:crank||throat?56:128;
   // Keep menu paper dry. A hidden signal should have a direction even in a house.
   s.spatialBlend=spatial?1:0;s.transform.position=position;
   s.reverbZoneMix=!spatial?0:bus==Bus.Fenomenos?.31f:.63f;
   s.spread=!spatial?0:bus==Bus.Fenomenos?8:cue is Cue.Wood or Cue.Creak?16:31;
   s.pitch=channel>=0?pitch:pitch*Random.Range(.94f,1.055f);
   var wall=current.obstructions[i];
   wall.cutoffFrequency=spatial&&Obstructed(current.listener,position)?1350:18700;s.ignoreListenerPause=bus==Bus.Interface;
   Route(s,bus);s.Play();return;
  }
 }
 void Prepare(){
  current=this;
  cinema=FindAnyObjectByType<Cinematic15>();
  if(!SetMix())Debug.LogError("Parâmetros do mixer indisponíveis");
  for(int i=0;i<library.Length;i++){
   if(i>=(int)Cue.Breath)library[i]=Synthesize((Cue)i);
   else if(i>=(int)Cue.Assobio){
    var clip=Resources.Load<AudioClip>("Estuario/"+(Cue)i);
    if(clip&&clip.loadState!=AudioDataLoadState.Failed)library[i]=clip;
    else {
     Debug.LogWarning("Som regional ausente "+(Cue)i);
     library[i]=library[(int)(i>=(int)Cue.Carretilha?Cue.Wood:i>=(int)Cue.Corrente?Cue.Signal:i==(int)Cue.Costado?Cue.Splash:Cue.Leaves)];
    }
   }else if(i==(int)Cue.Wake){
    library[i]=Resources.Load<AudioClip>("Banzeiro156");
    if(!library[i])library[i]=Synthesize(Cue.Splash);
   }else library[i]=Synthesize((Cue)i);
  }
  for(int i=0;i<voices.Length;i++){
   var g=new GameObject(i==breathChannel?"Respiração":i==sharedVoices+2?"Teclas":i>sharedVoices?"Resposta da margem":i==sharedVoices?"Mecanismo da bancada":"Ambiente espacial "+i);g.transform.SetParent(transform,false);
   var s=voices[i]=g.AddComponent<AudioSource>();
   if(i>=sharedVoices)s.priority=56;
   obstructions[i]=g.AddComponent<AudioLowPassFilter>();
   s.minDistance=3;s.maxDistance=33;s.dopplerLevel=0;s.rolloffMode=AudioRolloffMode.Linear;s.playOnAwake=false;
  }
  var emitter=new GameObject("Ressonância do sinal");
  emitter.transform.SetParent(transform,false);
  signature=emitter.AddComponent<AudioSource>();
  signature.playOnAwake=false;signature.spatialBlend=1;signature.dopplerLevel=0;
  signature.minDistance=4;signature.maxDistance=35;signature.spread=28;signature.priority=48;
  signature.rolloffMode=AudioRolloffMode.Linear;signature.volume=0;
  signalWall=emitter.AddComponent<AudioLowPassFilter>();
  Route(signature,Bus.Fenomenos);
  if(!GetComponent<DynamicMusic>())gameObject.AddComponent<DynamicMusic>();

  var roomRoot=new GameObject("Interior");roomRoot.transform.SetParent(transform,false);
  room=roomRoot.AddComponent<AudioReverbZone>();room.reverbPreset=AudioReverbPreset.Room;
  room.minDistance=.14f;room.maxDistance=2.65f;room.enabled=false;
 }
 static bool Obstructed(Transform ear,Vector3 origin){
  if(!ear)return false;
  Vector3 d=origin-ear.position;
  return d.sqrMagnitude>1&&Physics.Raycast(ear.position+d.normalized*.3f,d.normalized,d.magnitude-.65f,
   Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
 }
 float nextHuman;
 void HouseholdSounds(){
  if(Time.time<nextHuman)return;
  nextHuman=Time.time+1.2f;
  float best=26*26;
  VillageResident10 source=null;
  Cue sound=Cue.Wood;
  foreach(var actor in VillageResident10.ActiveResidents){
   if(!actor||actor.OnAlert||actor.Unease>.32f)continue;
   float d=(listener.position-actor.transform.position).sqrMagnitude;
   if(d>=best)continue;
   Cue cue;
   if(actor.InCompany&&d>3.2f*3.2f)cue=Cue.Creak;
   else if(actor.RoutineState=="Verificando o rádio")cue=Cue.Tuning;
   else if(actor.RoutineState=="Pescando")cue=Cue.Splash;
   else if(actor.RoutineState=="Separando encomendas"||actor.RoutineState=="Arrumando as fitas")cue=Cue.Paper;
   else if(actor.RoutineState=="Cuidando da varanda")cue=Cue.Leaves;
   else continue;
   source=actor;sound=cue;best=d;
  }
  if(!source)return;
  var point=source.transform.position+Vector3.up*(sound==Cue.Splash?.08f:1.22f);
  Play(sound,Bus.Ambiente,point,sound==Cue.Creak?.16f:.275f,true);
  nextHuman=Time.time+Random.Range(6.2f,12.5f);
 }
 AudioSource signature;
 AudioLowPassFilter signalWall;
 int previousSignal=-1;
 bool signaturePaused;
 float nextCall,answerAt;
 Vector3 answer;
 bool queuedAnswer;

 // The four auditory perspectives follow the source of the event. Its first
 // echo stays in the one-shot pool so it can finish after the light is gone.
 void FollowSignal(float dt){
  int id=AnomalyDirector.Current;
  if(Time.timeScale<=0){
   if(signature.isPlaying){signature.Pause();signaturePaused=true;}
   return;
  }
  if(signaturePaused){
   if(id==previousSignal&&id>=0)signature.UnPause();else signature.Stop();
   signaturePaused=false;
  }
  if(id!=previousSignal&&id>=0){
   var cue=AnomalyDirector.Catalog[id].place switch{
    AnomalyDirector.Area.Bank=>Cue.Corrente,
    AnomalyDirector.Area.Forest=>Cue.Copa,
    AnomalyDirector.Area.Home=>Cue.Veneziana,
    _=>Cue.Fio
   };
   signature.Stop();
   signature.clip=library[(int)cue];
   signature.pitch=.91f+(id%5)*.037f;
   signature.volume=0;
   signature.transform.position=AnomalyDirector.Point;
   signature.Play();
  }
  previousSignal=id;
  if(!signature.isPlaying)return;
  float target=0;
  if(id>=0){
   Vector3 origin=listener.position;
   Vector3 offset=Vector3.ClampMagnitude(AnomalyDirector.Point-origin,19);
   signature.transform.position=Vector3.Lerp(signature.transform.position,origin+offset,1-Mathf.Exp(-dt*10));
   target=(.23f+.11f*AnomalyDirector.Hush)*(VillageDialogue10.Speaking?.24f:1);
   if(AnomalyDirector.Mystery)target*=AnomalyDirector.Undertone;
   if(Time.unscaledTime>=nextOcclusion)
    signalWall.cutoffFrequency=Obstructed(listener,signature.transform.position)?1900:14000;
  }
  signature.volume=Mathf.MoveTowards(signature.volume,target,dt*.84f);
  if(id<0&&signature.volume<=0)signature.Stop();
 }
 void Wildlife(){
  var p=listener.position;
  bool evening=weather&&weather.Evening;
  if(queuedAnswer&&Time.time>=answerAt){
   queuedAnswer=false;
   if(!evening&&(p-answer).sqrMagnitude<27*27)Play(Cue.Resposta,Bus.Natureza,answer,.31f,true,.96f);
  }
  if(Time.time<nextCall)return;
  nextCall=Time.time+Random.Range(9.2f,16.3f);
  float side=Random.value<.5f?-1:1;
  bool water=p.x< -39||Mathf.Abs(p.x-194)<11;
  if(water){
   float x=p.x< -39?Mathf.Min(-56,p.x-2):194.5f;
   Play(evening&&side<0?Cue.Brejo:Cue.Costado,Bus.Natureza,new Vector3(x,.25f,p.z+5*side),.4f,true);
  }else if(weather&&(weather.windStrength>.63f||weather.intensity>.36f)){
   Play(Cue.Palha,Bus.Natureza,p+new Vector3(side*7,4,5),.26f,true);
  }else if(evening){
   Play(Cue.Brejo,Bus.Natureza,new Vector3(p.x+side*8,.25f,p.z-7),.26f,true);
  }else{
   // Leave the calls in the branches as Miguel walks away.
   var trees=new Vector3(p.x+side*11,6,p.z+6);
   Play(Cue.Assobio,Bus.Natureza,trees,.31f,true);
   answer=new Vector3(p.x-side*14,4.2f,p.z+12);
   answerAt=Time.time+Random.Range(2.4f,3.9f);queuedAnswer=true;
  }
 }
 void Soundscape(float dt,bool signal){
  FollowSignal(dt);
  if(signal||StoryEvents1211.InField||AnomalyDirector.Active||VillageDialogue10.Speaking||indoor||cinema&&cinema.Playing)
   queuedAnswer=false;
  else if(Time.timeScale>0&&Phenomena12.Wildlife>.6f)Wildlife();
  if(Time.unscaledTime>nextOcclusion){
   nextOcclusion=Time.unscaledTime+.18f;
   for(int i=0;i<voices.Length;i++){
    var a=voices[i];
    if(a.isPlaying&&a.spatialBlend>.5f)obstructions[i].cutoffFrequency=
     Mathf.Lerp(obstructions[i].cutoffFrequency,Obstructed(listener,a.transform.position)?1550:18700,.53f);
   }
  }
  bool menu=Time.timeScale==0;
  roomBlend=Mathf.MoveTowards(roomBlend,indoor&&!menu?1:0,Time.unscaledDeltaTime*1.9f);
  if(room.enabled!=(roomBlend>.005f))room.enabled=roomBlend>.005f;
  // Move the listener through the reverb zone's falloff while crossing a doorway.
  if(room.enabled)room.transform.position=listener.position+Vector3.up*(2.65f*(1-roomBlend));
  if(menu||signal||StoryEvents1211.InField||AnomalyDirector.Active||VillageDialogue10.Speaking||cinema&&cinema.Playing&&cinema.ActiveSequence!=9)return;
  if(!cinema||!cinema.Playing)HouseholdSounds();
  delay-=dt;
  if(delay>0)return;
  delay=Random.Range(3.8f,8.6f);
  var p=listener.position;
  float side=(serial++%2==0?1:-1);
  var pos=p+new Vector3(side*Random.Range(5,14),1,Random.Range(-10,10));
  if(cinema&&cinema.ActiveSequence==9){
   Play(Cue.Paddle,Bus.Ambiente,p+listener.right*side*1.4f-Vector3.up,.55f,true);
   delay=Random.Range(2.55f,3.75f);
   return;
  }
  if(Mathf.Abs(p.x-194.5f)<14&&Mathf.Abs(p.z-8)<36){
   Play(serial%2==0?Cue.Frog:Cue.Drip,Bus.Natureza,new Vector3(194.5f+side*2,.25f,p.z+side*5),.38f,true);
   return;
  }
  if(Mathf.Abs(p.x-238)<5&&Mathf.Abs(p.z-35)<5){
   Play(serial%2==0?Cue.Drip:Cue.Creak,Bus.Ambiente,new Vector3(238+side*1.8f,1.3f,36.8f),.32f,true);
   return;
  }
  if(indoor){
   bool chapel=p.z>178&&p.z<191&&Mathf.Abs(p.x)<5;
   bool clinic=p.z>109&&p.z<124&&p.x< -5&&p.x> -21;
   bool store=p.z>109&&p.z<124&&p.x>5&&p.x<21;
   bool desk=p.z> -72&&p.z< -59&&p.x< -6&&p.x> -18;
   // Keep the chapel wire, knocks and radio tuning exclusive to the investigation.
   // Different physical materials, with the source on a sill or high in the rafters.
   Cue tone=chapel?(serial%2==0?Cue.Creak:Cue.Wick):
    clinic?(serial%2==0?Cue.Drip:Cue.Paper):
    store?(serial%2==0?Cue.Ralador:Cue.Pot):
    desk&&serial%3==0?Cue.Paper:serial%3==0?Cue.Wick:serial%2==0?Cue.Creak:Cue.Pot;
   Vector3 here=p+new Vector3(1.78f*side,chapel?2.1f:-.53f,1.2f);
   Play(tone,Bus.Ambiente,here,chapel?.142f:.18f,true,.89f+(serial%5)*.045f);
   if(chapel)delay+=5.6f;
   return;
  }
  if(p.z>=94&&p.z<193&&Mathf.Abs(p.x)<53){
   bool night=weather&&weather.Evening;
   bool wet=weather&&weather.intensity>.44f;
   if(p.z>164&&Mathf.Abs(p.x)<13){
    // The suspended lights in the church square creak in the wind.
    var sound=wet?Cue.Drip:serial%3==0?Cue.Wick:night?Cue.Creak:Cue.Leaves;
    Play(sound,Bus.Ambiente,new Vector3(4.91f*side,2.48f,Mathf.Clamp(p.z+side*4,167,184)),.21f,true,.91f+.054f*(serial%4));
   }else if(Mathf.Abs(p.x)>23){
    Play(night?Cue.Frog:serial%2==0?Cue.Leaves:Cue.CanopyReply,Bus.Natureza,pos,.31f,true,.84f+.04f*(serial%5));
   }else{
    var cue=night?Cue.Cricket:wet?Cue.Drip:serial%3==0?Cue.Pot:serial%3==1?Cue.Wood:Cue.Bird;
    int row=Mathf.Clamp(Mathf.RoundToInt((p.z-132)/12),0,3);
    Play(cue,Bus.Ambiente,new Vector3(side*(p.z<124?9:14),1.18f,p.z<124?112:132+row*12),.24f,true);
   }
   return;
  }
  if(p.x<-34){
   float bank=Mathf.Min(-56,p.x-3);
   Play(serial%5==0?Cue.Paddle:serial%3==0?Cue.Engine:serial%2==0?Cue.Wake:Cue.Splash,Bus.Ambiente,new Vector3(bank,0,p.z+8*side),.47f,true);
   return;
  }
  if(Mathf.Abs(p.x)<20 && serial%2==0){
   pos.x=side*10;
   bool evening=weather&&weather.Evening;
   Play(evening?(serial%4==0?Cue.Cricket:Cue.Creak):serial%6==0?Cue.Bark:serial%6==2?Cue.CanopyReply:Cue.Pot,
    Bus.Ambiente,pos,.26f,true);
  }else Play(serial%4==0?Cue.Leaves:weather&&weather.Daylight>.48f?(serial%3==0?Cue.CanopyReply:Cue.Bird):serial%2==0?Cue.Frog:Cue.Cricket,Bus.Natureza,pos,.32f,true);
 }
 AudioSource river,forest,wind,rainLayer,tension,canopy,creek,insects;
 AudioSource[] beds;
 float drift; AtmosphericWeather26 weather; AudioLowPassFilter[] filters; Phenomena12 phenomena; Transform listener; float nextCheck; bool indoor; AudioClip[] clips;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<AmbientSound130>())new GameObject("RC130 Ambient Sound").AddComponent<AmbientSound130>();}
 void Start(){
 Prepare();
 InteractionFeedback1203.Prepare();
 phenomena=FindAnyObjectByType<Phenomena12>();weather=FindAnyObjectByType<AtmosphericWeather26>();clips=new[]{Make(0),Make(1),Make(2),Make(3),Make(4),Make(5),Make(6),Make(7)};
 river=Layer("River",clips[0],new Vector3(-65,1,-32),true,100);
 forest=Layer("Forest",clips[1],new Vector3(145,2,20),true,150);
 wind=Layer("Wind",clips[2],Vector3.zero,false,1);
 rainLayer=Layer("Rain texture",clips[3],Vector3.zero,false,1);tension=Layer("Atmospheric tone",clips[4],Vector3.zero,false,1);canopy=Layer("Canopy calls",clips[5],new Vector3(12,3,20),true,65);
 creek=Layer("Igarapé",clips[6],new Vector3(194.5f,0,8),true,26);
 creek.minDistance=3;Route(creek,Bus.Natureza);
 // Keep indoor EQ off the independent obstruction filters on the one-shot pool.
 insects=Layer("Grilos da rua",clips[7],new Vector3(-11,1,-48),true,46);
 insects.minDistance=4;Route(insects,Bus.Natureza);
 beds=new[]{river,forest,wind,rainLayer,tension,canopy,creek,insects};
 filters=System.Array.ConvertAll(beds,a=>a.GetComponent<AudioLowPassFilter>());
 Route(river,Bus.Natureza);Route(forest,Bus.Natureza);Route(wind,Bus.Natureza);
 Route(rainLayer,Bus.Natureza);Route(tension,Bus.Fenomenos);Route(canopy,Bus.Natureza);
  foreach(var bed in beds)bed.reverbZoneMix=0;
  river.spread=69;forest.spread=93;creek.spread=47;canopy.spread=27;
 }
 AudioSource Layer(string name,AudioClip clip,Vector3 pos,bool spatial,float range){
 var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.position=pos;var a=g.AddComponent<AudioSource>();a.clip=clip;a.loop=true;a.playOnAwake=false;a.spatialBlend=spatial?1:0;a.rolloffMode=AudioRolloffMode.Linear;a.minDistance=8;a.maxDistance=Mathf.Max(9,range);a.dopplerLevel=0;a.volume=0;g.AddComponent<AudioLowPassFilter>();a.Play();return a;
 }
 AudioClip Make(int kind){
 const int rate=22050,seconds=12;int count=rate*seconds;var data=new float[count];var random=new System.Random(130+kind);float slow=0,fast=0;
 for(int i=0;i<count;i++){float t=i/(float)rate;float n=(float)(random.NextDouble()*2-1);slow+=.018f*(n-slow);fast+=.13f*(n-fast);float wave=.65f+.25f*Mathf.Sin(2*Mathf.PI*t/3)+.1f*Mathf.Sin(2*Mathf.PI*t/2);
 if(kind==7){
  float choir=0;
  for(int j=0;j<3;j++){
   float gate=Mathf.Max(0,Mathf.Sin(6.283185f*t*(j+8.33f)+j));
   float group=Mathf.Max(0,Mathf.Sin(6.283185f*t*(j+2)/6+j*1.87f));
   choir+=Mathf.Sin(6.283185f*t*(2761+327*j)+.81f*Mathf.Sin(130*t))*gate*gate*group;
  }
  data[i]=choir*.096f+fast*.012f;
 }else if(kind==6){
  float current=.54f+.19f*Mathf.Sin(t*4.21f)+.17f*Mathf.Sin(t*1.84f+slow);
  float eddy=Mathf.Max(0,Mathf.Sin(t*11.51f+.87f*Mathf.Sin(3.7f*t)));
  data[i]=current*(fast*.44f+slow*.57f)+eddy*eddy*(fast-slow)*.095f;
 }else if(kind==0)data[i]=(fast*.65f+slow*.35f)*wave*.65f+(n-fast)*.034f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*3.14f+slow)),4);
 else if(kind==1){float pulse=Mathf.Pow(Mathf.Max(0,Mathf.Sin(2*Mathf.PI*t*3)),6);float chirp=Mathf.Sin(2*Mathf.PI*(2900*t+12*Mathf.Sin(2*Mathf.PI*t*3)));data[i]=chirp*pulse*(.035f+.035f*Mathf.Sin(2*Mathf.PI*t/4))+fast*.035f;}
 else if(kind==2)data[i]=(slow*.84f+fast*.055f)*wave*(.85f+.15f*Mathf.Sin(2*Mathf.PI*t/6));else if(kind==3)data[i]=(n-fast)*.11f+fast*.17f;else if(kind==5){float gate=Mathf.Pow(Mathf.Max(0,Mathf.Sin(2*Mathf.PI*t/4)),12);float call=Mathf.Sin(2*Mathf.PI*850*t+7*Mathf.Sin(2*Mathf.PI*2*t));data[i]=call*gate*.065f;}else data[i]=(Mathf.Sin(2*Mathf.PI*55*t)*.55f+Mathf.Sin(2*Mathf.PI*82.5f*t)*.22f)*(.6f+.4f*Mathf.Sin(2*Mathf.PI*t/6))*.12f;
 float edge=Mathf.Min(1,Mathf.Min(i,count-1-i)/441f);data[i]*=edge;}
 var clip=AudioClip.Create("RC130_"+kind,count,1,rate,false);clip.SetData(data,0);return clip;
 }
 float nextLanding;
 bool marketSide;
 void LandingSounds(bool busy){
  if(busy||Time.timeScale<=0||Time.time<nextLanding||indoor||!listener||AnomalyDirector.Hush>.2f)return;
  var p=listener.position;
  if(p.z> -58||p.z< -84||Mathf.Abs(p.x)>16)return;
  marketSide=!marketSide;
  var cue=marketSide?(weather&&weather.Night?Cue.Creak:Cue.Pot):Cue.Carretilha;
  Play(cue,Bus.Ambiente,new Vector3(marketSide?-4.35f:4.25f,1.21f,-71),marketSide?.25f:.19f,true,marketSide?.9f:.78f);
  nextLanding=Time.time+Random.Range(6.5f,11.5f);
 }
 float nextRustle,cover;
 int treetop;
 // Reuse the existing beds, bus levels, one-shot pool and indoor low-pass filters.
 void NorthBank(Vector3 ear,float gain,float evening,float gust,float rain,float fade){
  cover=Mathf.Lerp(cover,Parish171.Influence(ear),fade);
  if(cover<.001f&&wind.spatialBlend==0)return;
  if(cover<.001f)cover=0;
  wind.spatialBlend=.79f*cover;rainLayer.spatialBlend=.88f*cover;
  wind.maxDistance=40;rainLayer.maxDistance=29;
  float bend=8*Mathf.Sin(drift*.86f);
  wind.transform.position=ear+new Vector3(-9,7,bend);
  rainLayer.transform.position=ear+new Vector3(6,4,-3.8f-bend*.26f);
  forest.transform.position=Vector3.Lerp(forest.transform.position,ear+new Vector3(-13,1,-9),cover);
  canopy.transform.position=Vector3.Lerp(canopy.transform.position,ear+new Vector3(9,8,13),cover);
  insects.transform.position=Vector3.Lerp(insects.transform.position,ear+new Vector3(-5,-1,6),cover);
  if(gain<.027f||Time.timeScale<=0||indoor||cover<.33f||Time.time<nextRustle||
     AnomalyDirector.Hush>.14f||VillageDialogue10.Speaking||cinema&&cinema.Playing)return;
  float angle=treetop++*2.39996f;
  bool drops=rain>.24f&&treetop%3!=0;
  Vector3 p=ear+new Vector3(Mathf.Cos(angle)*8,drops?3:6,Mathf.Sin(angle)*8);
  var cue=drops?Cue.Drip:treetop%2==0?Cue.Leaves:evening>.59f?Cue.Frog:Cue.CanopyReply;
  Play(cue,Bus.Natureza,p,(drops?.31f:.38f*gust)*gain*cover*Phenomena12.Wildlife,true,.81f+.21f*Mathf.PerlinNoise(1,treetop*.6f));
  nextRustle=Time.time+(drops?1.1f:3.8f)+Mathf.Abs(Mathf.Cos(angle))*3.1f;
 }
 int lastPresence=-1;
 float nextTimber,nextBreath;
 void ListenForChange(float shelter,float gust){
  int currentID=AnomalyDirector.Current;
  var air=voices[breathChannel];
  if(Time.timeScale<=0||VillageDialogue10.Speaking||cinema&&cinema.Playing||currentID<0){
   if(air&&air.isPlaying)air.Stop();
   lastPresence=-1;
  }else if(currentID is 47 or 50 or 53 or 54&&currentID!=lastPresence&&AnomalyDirector.Hush>.74f){
   lastPresence=currentID;
   if(Time.time>=nextBreath){
    nextBreath=Time.time+67;
    Play(Cue.Breath,Bus.Efeitos,listener.position,.093f,false,currentID%2==0?.91f:.79f);
   }
  }
  if(!indoor||shelter<.65f||Time.time<nextTimber||currentID>=0||Time.timeScale<=0||
    StoryEvents1211.Active||VillageDialogue10.Speaking||cinema&&cinema.Playing)return;
  // One loose board above the listener, never a sound following the camera.
  nextTimber=Time.time+Random.Range(17f,33f);
  Vector3 p=listener.position+new Vector3(Random.Range(-2f,2f),1.6f,Random.Range(-2f,2f));
  Play(storm>.42f?Cue.Drip:Cue.Creak,Bus.Ambiente,p,.09f+.071f*gust,true,Random.Range(.62f,.86f));
 }
 void Update(){
  Headroom();
 if(!river||!forest||!wind)return;
 if(cinema&&cinema.Playing)listener=cinema.Ears;
 else if(!listener||!listener.gameObject.activeInHierarchy||!listener.TryGetComponent<Camera>(out var eye)||!eye.enabled){
  var cam=Camera.main;if(cam)listener=cam.transform;else return;
 }
 if(Time.unscaledTime>=nextCheck){
  nextCheck=Time.unscaledTime+.5f;
  indoor=weather&&(!cinema||!cinema.Playing)?weather.indoors:
   Physics.Raycast(listener.position,Vector3.up,4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
  if(!AudioListener.pause)foreach(var bed in beds)
   if(bed&&bed.isActiveAndEnabled&&bed.loop&&!bed.isPlaying&&bed.clip&&bed.clip.loadState==AudioDataLoadState.Loaded)bed.Play();
 }
 bool signal=CinematicAtmosphere133.Visible||(phenomena&&phenomena.SignalActive)||StoryEvents1211.Active;
 LandingSounds(signal);
 float dt=Time.unscaledDeltaTime;Soundscape(dt,signal);drift+=Time.deltaTime*.12f;float gust=.65f+.35f*Mathf.PerlinNoise(drift,7.1f);float k=1-Mathf.Exp(-dt*1.8f);float shade=Mathf.SmoothStep(0,1,roomBlend);
 ListenForChange(shade,gust);
 float absence=signal?1:AnomalyDirector.Hush;
 withdraw=Mathf.MoveTowards(withdraw,absence,dt*(absence>withdraw?4.13f:.51f));
 float wildlifeFade=absence>.2f?1-Mathf.Exp(-dt*9.5f):k;
 float quiet=1-.92f*withdraw;float inside=Mathf.Lerp(1,.36f,shade);float pause=Time.timeScale<=0 ? .8f : 1f;quiet*=pause;
 if(StoryEvents1211.Passage>=0)quiet*=Mathf.Lerp(1,.035f,StoryEvents1211.Stillness);
  if(cinema&&cinema.Playing)quiet*=Mathf.Lerp(1,.28f,cinema.ListeningGap);
  quiet*=Mathf.Lerp(1,.72f,AnomalyDirector.Noise);
  if(AnomalyDirector.Current==35)quiet*=1-Mathf.SmoothStep(0,.94f,AnomalyDirector.Hush);
 // Let the riverside follow the listener along the shore, not across the channel.
 var ear=listener.position;
 float evening=weather?Mathf.SmoothStep(0,1,1-weather.Daylight):.5f;
 insects.transform.position=new Vector3(-11,.8f,Mathf.Clamp(ear.z+4,-65,177));
 insects.volume=Mathf.Lerp(insects.volume,evening*.37f*quiet*inside*Phenomena12.Wildlife,wildlifeFade);
 river.transform.position=new Vector3(-63,1,Mathf.Clamp(ear.z,-82,83));
 // Two separate tree lines. Their anchors stay near the eastern path and the
 // northern parish even beyond the reach of the village sources.
 forest.transform.position=new Vector3(Mathf.Max(59,ear.x+15),2,Mathf.Clamp(ear.z,-23,187));
 canopy.transform.position=new Vector3(Mathf.Max(12,ear.x-11),4,Mathf.Clamp(ear.z+14,-51,191));
 creek.transform.position=new Vector3(194.5f+Mathf.Sin(ear.z*.13f),0,Mathf.Clamp(ear.z,-15,33));
 creek.volume=Mathf.Lerp(creek.volume,.4f*inside*quiet,k);
 float water=Mathf.InverseLerp(-24,-61,ear.x);
 float green=Mathf.InverseLerp(9,41,ear.x);
 // In the forest the road-side crickets fall out of range. Bring the night bed to the tree line.
 if(green>0)insects.transform.position=Vector3.Lerp(insects.transform.position,
    new Vector3(ear.x+6f+Mathf.Sin(drift*.5f)*3,.7f,ear.z+3.8f),green);
 river.volume=Mathf.Lerp(river.volume,(.21f+.088f*water+.044f*evening*water)*inside*quiet,k);
 forest.volume=Mathf.Lerp(forest.volume,(.134f+.082f*green)*(1-.29f*evening)*inside*quiet*Phenomena12.Wildlife,wildlifeFade);wind.volume=Mathf.Lerp(wind.volume,(.26f+.2f*(weather?weather.windStrength:.5f))*(1-.18f*evening)*inside*quiet*gust,k);
 storm=Mathf.MoveTowards(storm,weather?Mathf.Clamp01(weather.intensity):0,dt*.64f);
 float rain=storm;
 // Gusts move the rain across the roof while the low river bed stays in place.
 float sweep=Mathf.Sin(drift*2.17f+.48f*Mathf.Sin(drift*3.31f));
 wind.panStereo=(.14f+.23f*green)*(1-shade)*sweep;
 river.pitch=.96f+.04f*gust+.045f*water*sweep;
 river.spread=63+21*water;
 creek.pitch=.978f-.048f*sweep;
 wind.pitch=.87f+.15f*gust+.045f*green*sweep;
 rainLayer.panStereo=.095f*Mathf.Sin(drift*1.61f);
 rainLayer.pitch=.93f+.084f*rain+.043f*gust;
 NorthBank(ear,quiet*inside,evening,gust,rain,k);
 rainLayer.volume=Mathf.Lerp(rainLayer.volume,rain*(.136f-.042f*rain)*Mathf.Lerp(1,.35f,roomBlend)*quiet,k);tension.volume=Mathf.Lerp(tension.volume,signal ? (gentle?.094f:.142f)*pause : 0,k);if(canopy){canopy.volume=Mathf.Lerp(canopy.volume,.42f*inside*quiet*Phenomena12.Wildlife*(weather?weather.Daylight:1),wildlifeFade);canopy.pitch=Mathf.Lerp(canopy.pitch,.92f+.12f*Mathf.PerlinNoise(drift,3.2f),k);}for(int i=0;i<filters.Length;i++){
  // Interior timber damps foliage more strongly than rainfall or the low hum.
  float ceiling=i switch{0=>1730,2=>2100,3=>3600,4=>6800,_=>1170};
  filters[i].cutoffFrequency=Mathf.Lerp(17800,ceiling,Mathf.Sqrt(shade));
 }
 }
 void OnDisable(){
  if(trim<1&&current==this){trim=1;SetMix();}
  queuedAnswer=false;previousSignal=-1;signaturePaused=false;
  if(signature)signature.Stop();
  if(room)room.enabled=false;
  foreach(var voice in voices)if(voice)voice.Stop();
  if(beds!=null)foreach(var bed in beds)if(bed)bed.Stop();
 }
 void OnDestroy(){for(int i=(int)Cue.Breath;i<library.Length;i++)if(library[i])Destroy(library[i]);if(current==this)current=null;for(int i=0;i<(int)Cue.Assobio;i++)if(library[i]&&(i!=(int)Cue.Wake||library[i].name=="Splash"))Destroy(library[i]);if(clips!=null)foreach(var c in clips)if(c)Destroy(c);}
}
}
