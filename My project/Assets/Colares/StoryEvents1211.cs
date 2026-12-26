using UnityEngine;
using Cue=Colares.AmbientSound130.Cue;
namespace Colares {
public sealed partial class StoryEvents1211:MonoBehaviour {
 public static bool Active {get;private set;}
 // The last disturbance approaches in depth. It never turns off Miguel's flashlight.
 static Vector3 origin;
 static float age;
 internal static float Stillness {get;private set;}
 internal static bool Vigil {get;private set;}
 internal static Vector3 Attention=>origin+Vector3.up*2.1f+Vector3.forward*(19-5*age);
 internal static float Flame(Vector3 p){
  if(!Vigil)return 1;
  float radius=Vector3.Distance(origin,p);
  float t=age-2.47f*(1-Mathf.Clamp01(radius/35));
  float dip=Mathf.SmoothStep(0,1,t/.67f)*Mathf.SmoothStep(0,1,(3.44f-t)/1.36f);
  return 1-(AmbientSound130.ReduceFlashes?.23f:.946f)*dip*(1-Mathf.InverseLerp(34,47,radius));
 }
 void Pulse(float before){
  age=elapsed;
  Stillness=Mathf.SmoothStep(0,1,age/1.73f)*Mathf.SmoothStep(0,1,(5.98f-age)/1.08f);
  Shader.SetGlobalVector("_ColaresVigil",new Vector4(origin.x,origin.z,age,AmbientSound130.ReduceFlashes?.23f:.946f));
  if(before<1.34f&&age>=1.34f)AmbientSound130.Play(AmbientSound130.Cue.Wick,AmbientSound130.Bus.Fenomenos,origin+Vector3.right*5,.42f,true);
  if(before<3.48f&&age>=3.48f)AmbientSound130.Play(AmbientSound130.Cue.Wood,AmbientSound130.Bus.Fenomenos,origin-player.transform.forward*2.3f,.38f,true,.72f);
 }
 const string Key="Colares.StoryEvents1211";
 readonly int[] thresholds={3,7,9,13};
 readonly string[] lines={Lex.Key("StoryEvents.0"),Lex.Key("StoryEvents.1"),Lex.Key("StoryEvents.2"),Lex.Key("StoryEvents.3")};
 Investigation11 main;StoryExpansion19 extra;Phenomena12 phenomena;Cinematic15 cinematic;FoundationPlayer player;
 Light lamp;float baseline,elapsed,wait=5;int stage=-1,mask;AudioSource source;AudioClip clip;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){Active=false;Passage=-1;Exposure=0;Stillness=0;if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<StoryEvents1211>())new GameObject("RC1211 Story events").AddComponent<StoryEvents1211>();}
 void Start(){InitField();main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();phenomena=FindFirstObjectByType<Phenomena12>();cinematic=FindFirstObjectByType<Cinematic15>();player=FindFirstObjectByType<FoundationPlayer>();mask=Campaign163.GetInt(Key,0);source=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(source,AmbientSound130.Bus.Fenomenos);source.playOnAwake=false;source.volume=.12f;source.spatialBlend=0;var samples=new float[22050*2];var rng=new System.Random(1977);for(int i=0;i<samples.Length;i++){float t=i/22050f;samples[i]=((float)rng.NextDouble()*2-1)*Mathf.Sin(t*Mathf.PI/2)*(.2f+.15f*Mathf.Sin(t*37));}clip=AudioClip.Create("Brief interference",samples.Length,1,22050,false);clip.SetData(samples,0);}
 bool Busy()=>Time.timeScale<=0||!InteractionFocus120.View()||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||(cinematic&&cinematic.Playing)||(phenomena&&phenomena.SignalActive);
 // Selected papers can leave a brief impression where they were lying.
 // Read from the evidence mask, so loose routes and mid-chapter reloads also work.
 const string AnswerKey="Colares.Answers168";
 static readonly Cue[] call={Cue.Wood,Cue.Paddle,Cue.Switch,Cue.Drip,Cue.Paper,Cue.Wire,Cue.Grass,Cue.Switch};
 static readonly Cue[] answer={Cue.Costado,Cue.Undertow,Cue.Tuning,Cue.Wake,Cue.Paper,Cue.Bell,Cue.AnsweringSteps,Cue.Filament};
 static readonly float[] interval={1.36f,2.02f,.97f,2.4f,1.84f,2.26f,1.41f,2.78f};
 static readonly int Trace=Shader.PropertyToID("_Trace");
 static readonly int Hue=Shader.PropertyToID("_Hue");
 GameObject glint;
 Light returnLight;
 Material reflection;
 int waitingFor=-1;
 float delay;
 public static int Passage {get;private set;}=-1;
 public static float Exposure {get;private set;}
 internal static Vector3 PaperSound=>origin+Vector3.up*.35f;
 internal static bool HeardPaper(Vector3 position,int character){
  if(Passage<0||Stillness<.22f)return false;
  float reach=8+14*CampaignDirector174.Pressure(Passage*2);
  if((Passage==1&&character==0)||(Passage==2&&character==2)||(Passage==5&&character==3))reach+=6;
  return (origin-position).sqrMagnitude<=reach*reach;
 }
 bool InPassage=>Passage>=0&&stage==4;
 void Shape(){
  if(glint)return;
  var shader=Resources.Load<Shader>("Vestigio168");
  if(!shader||!shader.isSupported)return;
  glint=GameObject.CreatePrimitive(PrimitiveType.Quad);
  glint.name="Reflexo no lugar da folha";
  glint.transform.SetParent(transform,false);
  var c=glint.GetComponent<Collider>();c.enabled=false;Destroy(c);
  var r=glint.GetComponent<MeshRenderer>();
  r.sharedMaterial=reflection=new Material(shader);
  r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  glint.transform.localScale=new Vector3(.52f,.39f,1);
  var pivot=new GameObject("Luz da folha").transform;
  pivot.SetParent(glint.transform,false);
  returnLight=pivot.gameObject.AddComponent<Light>();
  returnLight.shadows=LightShadows.None;returnLight.range=2.55f;
 }
 void EndPassage(){
  if(glint)glint.SetActive(false);
  if(InPassage){Passage=-1;Exposure=Stillness=0;Active=false;stage=-1;}
 }
 void Chime(Cue cue,Vector3 p,float gain,float pitch)=>
  AmbientSound130.Play(cue,AmbientSound130.Bus.Fenomenos,p,gain,true,pitch);
 bool Answer(int count){
  if(Menu16.FreeExploration||count<1||count>=16||(count&1)==0||!main.Has(main.Latest)||!main.Item(main.Latest))return false;
  int chapter=count/2;
  if(!CampaignDirector174.EchoChapter(chapter)||StoryEvents1211.Found(chapter))return false;
  if(cinematic&&cinematic.NextFilm!=chapter+1)return false;
  if(main.Latest!=CampaignDirector174.RouteItem(2*chapter)&&main.Latest!=CampaignDirector174.RouteItem(2*chapter+1))return false;
  if((Campaign163.GetInt(AnswerKey)&(1<<chapter))!=0)return false;
  // The memory belongs to this paper. Never replay a delayed reply behind
  // a visitor at the next address, including after loading an old save.
  if((main.Item(main.Latest).position-player.transform.position).sqrMagnitude>49){
   Campaign163.SetInt(AnswerKey,Campaign163.GetInt(AnswerKey)|(1<<chapter));
   return false;
  }
  if(waitingFor!=count){waitingFor=count;delay=CampaignDirector174.ResponseDelay(count)+Random.Range(.15f,1.55f);}
  if(CinematicAtmosphere133.Visible||AnomalyDirector.Active )return true;
  if((delay-=Time.deltaTime)>0)return true;
  Shape();
  stage=4;Passage=chapter;elapsed=0;Active=true;
  origin=main.Item(main.Latest).position;
  // An optional reply cannot bind the player to a room. If they have walked
  // away, the answering sound instead comes from just beyond their shoulder.
  bool nearby=(origin-player.transform.position).sqrMagnitude<=35;
  if(!nearby)
   origin=player.transform.position-player.transform.forward*2+Vector3.up*.68f;
  if(glint){
   glint.SetActive(nearby);
   var v=origin-player.transform.position;
   glint.transform.SetPositionAndRotation(origin+Vector3.up*.012f,
    Quaternion.Euler(90,Mathf.Atan2(v.x,v.z)*Mathf.Rad2Deg,0));
  }
  Campaign163.SetInt(AnswerKey,Campaign163.GetInt(AnswerKey)|(1<<chapter));
  Chime(call[chapter],origin,.36f,.82f+chapter*.032f);
  PaintAnswer(0);
  return true;
 }
 void PaintAnswer(float dt){
  int i=Passage;
  float t=elapsed;
  float u=Mathf.Clamp01(t/4.85f);
  float w=Mathf.SmoothStep(0,1,Mathf.Min(1,u*3.2f))*Mathf.SmoothStep(0,1,(1-u)*2.65f);
  Stillness=w*(i==0?.43f:i==5||i==6?1:.8f);
  float power=w*(AmbientSound130.ReduceFlashes?.19f:1);
  Exposure=power;
  Vector3 right=player.transform.right;
  if(t-dt<interval[i]&&t>=interval[i]){
   var beyond=player.transform.position+right*(i%2==0?-2.8f:2.8f)+Vector3.up*1.3f;
   Chime(answer[i],beyond,.48f,i==5?.57f:.85f+.021f*i);
  }
  if(i==0||i==6||i==7){
   float extra=i==0?.37f:i==6?.54f:1.27f;
   if(t-dt<extra&&t>=extra)Chime(call[i],origin+right*.34f,.31f,.7f);
  }
  // Widely separated sources let the player localise the answer.
  // No timer or temporary emitter survives leaving the page.
  var behind=player.transform.position-player.transform.forward*2.6f+Vector3.up*1.11f;
  void At(float when,Cue sound,Vector3 where,float volume,float pitch){
   if(t-dt<when&&t>=when)Chime(sound,where,volume,pitch);
  }
  switch(i){
   case 0: At(3.81f,Cue.Paper,behind,.24f,.82f);break;
   case 1: At(3.23f,Cue.Paddle,behind-right*4,.39f,.76f);break;
   case 2: At(2.98f,Cue.Switch,origin,.28f,1.24f);break;
   case 3: At(3.61f,Cue.Shutters,behind+right*6,.41f,.73f);break;
   case 4: At(3.07f,Cue.CanopyReply,origin+Vector3.left*6+Vector3.up*3,.42f,.89f);break;
   case 5: At(3.89f,Cue.Wire,behind,.21f,.62f);break;
   case 6: At(3.61f,Cue.AnsweringSteps,behind-right*3,.42f,.88f);break;
   case 7:
    if(CampaignDirector174.Reply==1)At(3.12f,Cue.Costado,origin,.44f,.82f);
    if(CampaignDirector174.Reply==2)At(4.18f,Cue.Wood,behind,.43f,.7f);
    break;
  }
  if(!glint||!glint.activeSelf)return;
  Color hue=i==0||i==5?new(1,.53f,.16f):i==3||i==6?new(.38f,.91f,.74f):new(.44f,.68f,1);
  // Early impressions could still be the paper curling in a draught.
  float weight=i==0?.14f:i==1?.31f:i==4?.44f:.78f;
  reflection.SetVector(Trace,new Vector4(i,u,power*weight,AmbientSound130.ReduceFlashes?0:1));
  reflection.SetColor(Hue,hue);
  var march=Mathf.Lerp(-.53f,.53f,Mathf.SmoothStep(0,1,u));
  returnLight.transform.position=origin+Vector3.up*(.31f+.26f*w)+right*(i==4?-march:march);
  returnLight.color=hue;returnLight.intensity=power*weight*1.14f;
 }
 void Update(){
  if(!main||!player||Time.timeScale<=0)return;
  int count=main.Pace;
  if(FieldUpdate(count))return;
  // Do not release a suspended paper impression on the first frame
  // after a conversation. A later paper still gets its own delay.
  if(VillageDialogue10.Speaking&&count>0&&(count&1)!=0){
   waitingFor=count;delay=6;
  }
  if(InPassage){
   if(Busy()||count!=Passage*2+1||Menu16.FreeExploration){Finish(false);return;}
   elapsed+=Time.deltaTime;PaintAnswer(Time.deltaTime);
   if(elapsed>=4.85f){Phenomena12.Rest(CampaignDirector174.Recovery(count));Finish(false);}
   return;
  }
  if(main.Length>0&&count>=main.Length||Busy()){if(Active)Finish(false);return;}
  if(Active){
   float old=elapsed;elapsed+=Time.deltaTime;
   if(Vigil)Pulse(old);
   if(lamp)lamp.intensity=baseline*Mathf.Lerp(AmbientSound130.ReduceFlashes?.86f:.35f,1,Mathf.PerlinNoise(elapsed*7,stage));
   if(elapsed>=6)Finish(true);
   return;
  }
  if(Answer(count)||Time.time<Phenomena12.RestUntil||CinematicAtmosphere133.Visible||AnomalyDirector.Active)return;
  // A delayed answer belongs to its own place, even on an abbreviated
  // route. Never let a queued dock sound occupy the chapel or the north path.
  if(cinematic&&cinematic.ReviewReady||FieldReading||FoundationPlayer.Reaching)return;
  var point=player.transform.position;
  for(int i=0;i<thresholds.Length;i++){
   if(count<thresholds[i]||(mask&(1<<i))!=0)continue;
   if(i==0&&!main.Has(1)||i==1&&!main.Has(2)||i==2&&!main.Has(6)||i==3&&!main.Has(12))continue;
   bool local=i switch{
    0=>point.x< -32&&point.z<0,
    1=>point.z< -34&&Mathf.Abs(point.x)<26,
    2=>point.x< -39&&Mathf.Abs(point.z+32)<25,
    _=>point.x>40&&Mathf.Abs(point.z)<38
   };
   if(!local)continue;
   if((wait-=Time.deltaTime)<=0)Begin(i);
   break;
  }
 }
 void Begin(int candidate){
 stage=candidate;elapsed=0;Active=true;
 if(stage==3){
  origin=player.transform.position;
  Vigil=true;Pulse(0);
 }
 if(stage==0){float best=15;foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None)){if(l.type!=LightType.Point||!l.enabled||l.intensity<=0||l.transform.IsChildOf(player.transform))continue;float d=Vector3.Distance(l.transform.position,player.transform.position);if(d<best){best=d;lamp=l;}}if(lamp)baseline=lamp.intensity;}if(stage==1)source.PlayOneShot(clip);
 if(stage==2)AmbientSound130.Play(AmbientSound130.Cue.Splash,AmbientSound130.Bus.Ambiente,player.transform.position+Vector3.left*7,.37f,true);
 if(stage==3)AmbientSound130.Play(AmbientSound130.Cue.Grass,AmbientSound130.Bus.Natureza,player.transform.position+player.transform.right*5,.34f,true);
 }
 internal void RestoreEvents(){ResetStory();mask=Campaign163.GetInt(Key);}
 public void ResetStory(){ResetField();Finish(false);waitingFor=-1;mask=0;wait=5;}
 void Finish(bool complete){
  EndPassage();
  if(Vigil){Vigil=false;Stillness=0;Shader.SetGlobalVector("_ColaresVigil",Vector4.zero);}
  if(lamp)lamp.intensity=baseline;lamp=null;if(source){source.Stop();source.volume=.12f;}if(complete&&stage>=0){Phenomena12.Rest(18);mask|=1<<stage;Campaign163.SetInt(Key,mask);PlayerPrefs.Save();}Active=false;stage=-1;wait=12;}
 void OnDisable(){ResetField();Finish(false);}
 void OnDestroy(){DisposeField();if(reflection)Destroy(reflection);if(clip)Destroy(clip);}
 string Observation(){
  int heard=Campaign163.GetInt("Colares.Interviews1201",0);
  if(stage==0&&main.Has(1))return Lex.Key("StoryEvents.5");
  if(stage==1&&main.Has(2))return (heard&4)!=0?Lex.Key("StoryEvents.6"):Lex.Key("StoryEvents.7");
  if(stage==2&&main.Has(6))return Lex.Key("StoryEvents.8");
  if(stage==3)return Lex.Key("StoryEvents.9");
  return lines[stage];
 }
 void OnGUI(){
  FieldHud();
  if(!Active||InPassage||stage<0||Busy()||Vigil&&elapsed<3.57f)return;
  var style=RetroPrompt143.Style(Controls159.TextPt(Mathf.Clamp(Screen.height/42,15,22)),new Color(.97f,.9f,.75f));
  style.alignment=TextAnchor.MiddleCenter;
  string line=Observation();
  float w=Mathf.Min(Screen.width*.88f,style.CalcSize(Lex.Content(line)).x+36);
  float h=style.CalcHeight(Lex.Content(line),w-26)+15;
  var rect=new Rect((Screen.width-w)/2,Screen.height*.826f-h,w,h);
  RetroPrompt143.Ink(rect,new(.027f,.055f,.047f,.9f));
  Lex.Label(new Rect(rect.x+13,rect.y,w-26,h),line,style);
 }
}
}
