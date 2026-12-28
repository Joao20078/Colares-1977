using UnityEngine;
using static Colares.Controls159;

namespace Colares {
public sealed partial class VillageDialogue10 : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Ensure(){if(FindFirstObjectByType<VillageResident10>()&&!FindFirstObjectByType<VillageDialogue10>())new GameObject("RC125 Dialogue manager").AddComponent<VillageDialogue10>();}
 public static VillageResident10 Speaking {get;private set;}
 VillageResident10 nearest;
 string[] lines, mainLines;
 int page;
 int residentId;
 Investigation11 book;
 bool recordMargin,recordTide;
 int marginIndex,tradeIndex,questionIndex,followupIndex,contextIndex;
 int tideIndex=-1,proofIndex=-1,deskIndex=-1,pendingDesk=-1;
 bool recordProof;
 string[] topics;
 static readonly string[] morning={
  Lex.Key("VillageDialogue.0"),
  Lex.Key("VillageDialogue.1"),
  Lex.Key("VillageDialogue.2"),
  Lex.Key("VillageDialogue.3"),
  Lex.Key("VillageDialogue.4"),
  Lex.Key("VillageDialogue.5"),
  Lex.Key("VillageDialogue.6"),
  Lex.Key("VillageDialogue.7")
 };
 static readonly string[] dusk={
  Lex.Key("VillageDialogue.8"),
  Lex.Key("VillageDialogue.9"),
  Lex.Key("VillageDialogue.10"),
  Lex.Key("VillageDialogue.11"),
  Lex.Key("VillageDialogue.12"),
  Lex.Key("VillageDialogue.13"),
  Lex.Key("VillageDialogue.14"),
  Lex.Key("VillageDialogue.15")
 };
 static readonly string[] night={
  Lex.Key("VillageDialogue.16"),
  Lex.Key("VillageDialogue.17"),
  Lex.Key("VillageDialogue.18"),
  Lex.Key("VillageDialogue.19"),
  Lex.Key("VillageDialogue.20"),
  Lex.Key("VillageDialogue.21"),
  Lex.Key("VillageDialogue.22"),
  Lex.Key("VillageDialogue.23")
 };
 static readonly string[] shaken={
  Lex.Key("VillageDialogue.24"),
  Lex.Key("VillageDialogue.25"),
  Lex.Key("VillageDialogue.26"),
  Lex.Key("VillageDialogue.27"),
  Lex.Key("VillageDialogue.28"),
  Lex.Key("VillageDialogue.29"),
  Lex.Key("VillageDialogue.30"),
  Lex.Key("VillageDialogue.31")
 };
 static string LastSound(VillageResident10 actor,int id){
  // First impressions, not proof or an extra step in the investigation.
  int heard=actor.RecentSignal;
  if(heard<0&&actor.Remembered>=46)heard=actor.Remembered;
  return (heard,id) switch{
   (46 or 56,3)=>Lex.Key("Afraid.bell"),
   (48 or 49 or 59,0)=>Lex.Key("Afraid.rope"),
   (48 or 49 or 59,_)=>Lex.Key("Afraid.oar"),
   (50 or 51 or 53 or 55,1)=>Lex.Key("Afraid.coffee"),
   (50 or 51 or 53 or 55,2)=>Lex.Key("Afraid.unseen"),
   (50 or 51 or 53 or 55 or 58,_)=>Lex.Key("Afraid.key"),
   (52,_)=>Lex.Key("Afraid.dial"),
   (47 or 54 or 57 or 60,_)=>Lex.Key("Afraid.leaf"),
   (40,_)=>Lex.Key("Vigia.knock"),
   (41,_)=>Lex.Key("Vigia.foot"),
   (42,_)=>Lex.Key("Vigia.wall"),
   (43,_)=>Lex.Key("Vigia.bell"),
   (44,_)=>Lex.Key("Vigia.water"),
   (45,_)=>Lex.Key("Vigia.paddle"),
   (28,0)=>Lex.Key("VillageDialogue.32"),
   (28,_)=>Lex.Key("VillageDialogue.33"),
   (29,4)=>Lex.Key("VillageDialogue.34"),
   (29,7)=>Lex.Key("VillageDialogue.35"),
   (29,_)=>Lex.Key("VillageDialogue.36"),
   (30,1)=>Lex.Key("VillageDialogue.37"),
   (30,2)=>Lex.Key("VillageDialogue.38"),
   (30,3)=>Lex.Key("VillageDialogue.39"),
   (30,6)=>Lex.Key("VillageDialogue.40"),
   (30,_)=>Lex.Key("VillageDialogue.41"),
   (31,1)=>Lex.Key("VillageDialogue.42"),
   (31,2)=>Lex.Key("VillageDialogue.43"),
   (31,_)=>Lex.Key("VillageDialogue.44"),
   _=>null
  };
 }
 static string DayAnswer(VillageResident10 actor,int id){
  if(id<0||id>=morning.Length)return Lex.Key("VillageDialogue.45");
  if(actor.Unease<=.22f){
   if(actor.Raining&&id<6)return Lex.Key("Life16.rain"+id);
  }
  if(actor.Remembered>=AnomalyDirector.NightStart)return LastSound(actor,id)??Lex.Key("Vigia."+id);
  if(actor.Unease>.22f)return shaken[id];
  var archive=OptionalArchive68.Current;
  if(archive&&id==2&&archive.Has(8))return Lex.Key("VillageDialogue.46");
  if(archive&&id==0&&archive.Has(9))return Lex.Key("VillageDialogue.47");
  if(archive&&id==1&&archive.Has(10))return Lex.Key("VillageDialogue.48");
  if(id<6&&actor.ShortRound&&!actor.AfterDark)return Lex.Key("Life16.change"+id);
  return (actor.AfterDark?night:actor.AtDusk?dusk:morning)[id];
 }
 // Small, optional exchanges. Neither a choice nor a replay records an interview.
 readonly struct TaskTalk {
  public readonly string ask,offer,a,b,first,second,again;
  public readonly AmbientSound130.Cue sound;
  public TaskTalk(string ask,string offer,string a,string b,string first,string second,string again,AmbientSound130.Cue sound){
   this.ask=ask;this.offer=offer;this.a=a;this.b=b;this.first=first;this.second=second;this.again=again;this.sound=sound;
  }
 }
 static readonly TaskTalk[] trade={
  new(Lex.Key("VillageDialogue.49"), Lex.Key("VillageDialogue.50"),
   Lex.Key("VillageDialogue.51"),Lex.Key("VillageDialogue.52"),
   Lex.Key("VillageDialogue.53"),
   Lex.Key("VillageDialogue.54"),
   Lex.Key("VillageDialogue.55"),AmbientSound130.Cue.Splash),
  new(Lex.Key("VillageDialogue.56"), Lex.Key("VillageDialogue.57"),
   Lex.Key("VillageDialogue.58"),Lex.Key("VillageDialogue.59"),
   Lex.Key("VillageDialogue.60"),
   Lex.Key("VillageDialogue.61"),
   Lex.Key("VillageDialogue.62"),AmbientSound130.Cue.Leaves),
  new(Lex.Key("VillageDialogue.63"), Lex.Key("VillageDialogue.64"),
   Lex.Key("VillageDialogue.65"),Lex.Key("VillageDialogue.66"),
   Lex.Key("VillageDialogue.67"),
   Lex.Key("VillageDialogue.68"),
   Lex.Key("VillageDialogue.69"),AmbientSound130.Cue.Tuning),
  new(Lex.Key("VillageDialogue.70"), Lex.Key("VillageDialogue.71"),
   Lex.Key("VillageDialogue.72"),Lex.Key("VillageDialogue.73"),
   Lex.Key("VillageDialogue.74"),
   Lex.Key("VillageDialogue.75"),
   Lex.Key("VillageDialogue.76"),AmbientSound130.Cue.Wood),
  new(Lex.Key("VillageDialogue.77"), Lex.Key("VillageDialogue.78"),
   Lex.Key("VillageDialogue.79"),Lex.Key("VillageDialogue.80"),
   Lex.Key("VillageDialogue.81"),
   Lex.Key("VillageDialogue.82"),
   Lex.Key("VillageDialogue.83"),AmbientSound130.Cue.Leaves),
  new(Lex.Key("VillageDialogue.84"), Lex.Key("VillageDialogue.85"),
   Lex.Key("VillageDialogue.86"),Lex.Key("VillageDialogue.87"),
   Lex.Key("VillageDialogue.88"),
   Lex.Key("VillageDialogue.89"),
   Lex.Key("VillageDialogue.90"),AmbientSound130.Cue.Paper),
  new(Lex.Key("VillageDialogue.91"), Lex.Key("VillageDialogue.92"),
   Lex.Key("VillageDialogue.93"),Lex.Key("VillageDialogue.94"),
   Lex.Key("VillageDialogue.95"),
   Lex.Key("VillageDialogue.96"),
   Lex.Key("VillageDialogue.97"),AmbientSound130.Cue.Paper),
  new(Lex.Key("VillageDialogue.98"), Lex.Key("VillageDialogue.99"),
   Lex.Key("VillageDialogue.100"),Lex.Key("VillageDialogue.101"),
   Lex.Key("VillageDialogue.102"),
   Lex.Key("VillageDialogue.103"),
   Lex.Key("VillageDialogue.104"),AmbientSound130.Cue.Switch)
 };
 static bool showing;
 public static bool Showing(VillageResident10 actor)=>showing&&actor&&Speaking==actor;
 bool trying;
 string offer;
 float soundAt;
 int normalVisits;
 void Demonstrate(){
  var job=trade[residentId];
  showing=trying=true;
  normalVisits=visitedTopics;
  offer=Speaking.SharedWork?job.again:job.offer;
  topics=new[]{job.a,job.b,Lex.Key("VillageDialogue.105")};
  choice=0;choosing=true;visitedTopics=0;
  soundAt=Time.time+.54f;
 }
 void Reply(int index){
  trying=false;visitedTopics=normalVisits;
  if(index==2){Questions();return;}
  var job=trade[residentId];
  Speaking.SharedWork=true;
  if(Campaign163.Active>=0)Campaign163.SetInt("Colares.Oficio165."+residentId,1);
  string answer=index==0?job.first:job.second;
  int pair=Link(residentId);
  if(pair>=0&&residentId==starts[pair]&&State(pair)==0&&Campaign163.Active>=0){
   offerPair=pair;
   lines=new[]{answer,Story(pair,"start")};
  }else lines=new[]{answer};
  page=0;choosing=false;secondTopic=true;recordMargin=false;
 }
 // This exchange is not one of the numbered interview topics. Defer
 // leaves both the testimony and the old topic bit positions untouched.
 bool askedHull,askingHull;
 float reactionAt;
 float intonationAt=-10;
 internal static float Utterance(VillageResident10 actor){
  if(!actor||actor!=Speaking||!instance)return 0;
  float t=Time.time-instance.intonationAt;
  return Mathf.SmoothStep(0,1,t*13)*Mathf.SmoothStep(0,1,(.52f-t)*4.5f);
 }
 // Keep the expression envelope independent from the soundscape.
 void ReactToLine(){
  if(Speaking&&!choosing&&!showing)intonationAt=Time.time;
 }
 internal static float Recollection(VillageResident10 actor){
  if(!actor||Speaking!=actor||!instance||instance.reactionAt<0)return 0;
  float t=Time.time-instance.reactionAt;
  return Mathf.SmoothStep(0,1,t/.53f)*Mathf.SmoothStep(0,1,(3.2f-t)/1.26f);
 }
 static VillageDialogue10 instance;
 void HullReply(int index){
  askingHull=false;
  if(index==2){Questions();return;}
  CampaignDirector174.Remember(index+1);
  reactionAt=Time.time;
  choosing=false;secondTopic=true;page=0;
  lines=new[]{CampaignDirector174.Line("bento")};
 }
 void Questions(){
  visitedTopics&=7; // Optional prompts move when a new lead becomes available.
  if(!askedHull&&Speaking&&Speaking.residentName=="Seu Bento"&&CampaignDirector174.CanAsk){
   askedHull=askingHull=choosing=true;
   topics=new[]{Lex.Key("Hull.say1"),Lex.Key("Hull.say2"),Lex.Key("Hull.later")};
   choice=0;
   return;
  }
  showing=trying=false;
  var notes=Objectives1201.Margins;
  // Indices change as the interview develops. Only the three historical
  // topic bits are persisted. Never remap one of them to a transient question.
  var prompts=new System.Collections.Generic.List<string>(10);
  int Add(string text){prompts.Add(text);return prompts.Count-1;}
  bool known=residentId>=0&&residentId<notes.Length;
  bool interviewed=known&&(Campaign163.GetInt("Colares.Interviews1201")&(1<<residentId))!=0;
  int desk=Notebook107.NewQuestion(residentId);
  deskIndex=desk<0?-1:Add(Lex.Key("Desk15.q"+desk));
  termsIndex=Narrative121.CanAgree(residentId)?Add(Narrative121.Word("topic")):-1;
  AddNeighborTopic(prompts);
  bool offered=CampaignDirector174.Offered(residentId,book)&&!CampaignDirector174.Returned(residentId);
  bool ready=offered&&CampaignDirector174.Ready(residentId,book);
  favourIndex=ready?Add(CampaignDirector174.Topic(residentId,book)):-1;
  bool confidenceOpen=known&&residentId<6&&book&&book.StoryChapter>=OpensAt[residentId]&&
   Campaign163.Active>=0&&!Menu16.FreeExploration&&!Narrative121.Filed&&!InConfidence(residentId);
  confidenceIndex=confidenceOpen&&CampaignDirector174.Returned(residentId)?Add(Lex.Key("Thread.ask")):-1;
  questionIndex=(visitedTopics&1)==0?Add(question):-1;
  // Let the answer introduce its follow-up. The first list stays focused
  // on what was just learned, the resident's account and an offer of help.
  followupIndex=(visitedTopics&3)==1?Add(followup):-1;
  if(offered&&!ready)favourIndex=Add(CampaignDirector174.Topic(residentId,book));
  marginIndex=interviewed&&!Objectives1201.Annotated(residentId)&&
   notes[residentId].Available(book,Campaign163.GetInt(AnomalyDirector.Key,0))?Add(notes[residentId].prompt):-1;
  bankIndex=!Narrative121.Filed&&Speaking.residentName=="Dona Celina"&&CampaignDirector174.Reply!=0&&
   Campaign163.GetInt("Colares.Bank174")==0?Add(Lex.Key("Hull.follow")):-1;
  string tide=TideCase160.Question(residentId);
  tideIndex=tide!=null&&!TideCase160.Heard(residentId)?Add(tide):-1;
  if(confidenceOpen&&confidenceIndex<0)confidenceIndex=Add(Lex.Key("Thread.ask"));
  privateIndex=CampaignDirector174.CanListen(residentId,book)&&!CampaignDirector174.Listened(residentId)?
   Add(Lex.Key("Via.ask")):-1;
  proofIndex=interviewed&&book&&book.Pace>=8&&book.Pace<book.Length&&!Narrative121.Filed&&
   !Narrative121.Corrected(residentId)?Add(Lex.Key("Copy.ask")):-1;
  // A changed opinion is worth asking about again. The greeting already
  // gives the time-of-day reply, so it no longer needs a separate menu item.
  contextIndex=known&&(visitedTopics&3)==3?
   Add(Lex.Key(residentId<6?"Life16.listen"+residentId:"VillageDialogue.110")):-1;
  tradeIndex=residentId>=0&&residentId<trade.Length?Add(trade[residentId].ask):-1;
  Add(Lex.Key("VillageDialogue.108"));
  topics=prompts.ToArray();
  choosing=true;
  choice=0;
  if(deskIndex<0&&termsIndex<0&&neighborIndex<0&&!ready&&confidenceIndex<0&&
     questionIndex<0&&followupIndex<0&&marginIndex<0&&bankIndex<0&&tideIndex<0&&
     privateIndex<0&&proofIndex<0&&(visitedTopics&4)!=0)choice=topics.Length-1;
 }
 void SelectTopic(int index){
  if(askingHull){HullReply(index);return;}
  if(trying){Reply(index);return;}
  if(suggesting){PickPlan(index);return;}
  if(discussing){ChooseTerms(index);return;}
  if(index==termsIndex&&index>=0){Discuss();return;}
  if(index==neighborIndex&&index>=0){SuggestPlan();return;}
  if(index==topics.Length-1){Close();return;}
  if(index==tradeIndex){
   Demonstrate();return;
  }
  pendingTopic=index==questionIndex?1:index==followupIndex?2:index==contextIndex?4:0;
  choosing=false;
  secondTopic=index!=questionIndex;recordMargin=index==marginIndex;
  if(index==deskIndex){
   pendingDesk=Notebook107.NewQuestion(residentId);
   if(pendingDesk>=0){lines=new[]{Lex.Key("Desk15.a"+pendingDesk)};page=0;return;}
  }
  confidence=index==confidenceIndex;
  if(confidence){
   lines=new[]{Lex.Key("Thread.trust"+residentId)};page=0;return;
  }
  recordProof=index==proofIndex;
  if(recordProof){
   lines=new[]{Narrative121.Correction(residentId)};page=0;return;
  }
  if(index==privateIndex){
   recordPrivate=true;
   lines=new[]{Lex.Key("Via.voice"+residentId)};
   page=0;return;
  }
  if(index==favourIndex){
   lines=CampaignDirector174.Exchange(residentId,book);
   recordFavour=CampaignDirector174.Ready(residentId,book);
   page=0;return;
  }
  if(index==tideIndex){
   recordTide=true;lines=new[]{TideCase160.Reply(residentId)};page=0;return;
  }
  if(index==bankIndex){
   reactionAt=Time.time;
   pendingBank=!Narrative121.Filed;
   lines=new[]{CampaignDirector174.Line("celina")};page=0;return;
  }
  lines=secondTopic?new[]{recordMargin?Objectives1201.Margins[residentId].answer:index==followupIndex?followupAnswer:contextAnswer}:mainLines;
  page=secondTopic?0:1;
 }
 int pendingTopic,callbackId,confidenceIndex=-1;
 bool confidence;
 internal const string PrivateKey="Colares.OffRecord12";
 static readonly int[] OpensAt={2,2,3,6,7,5};
 internal static bool InConfidence(int id)=>id>=0&&id<6&&(Campaign163.GetInt(PrivateKey)&(1<<id))!=0;
 // Follow up once, after the second question was actually answered.
 // A more urgent greeting (a witness, an anomaly, publication) always wins.
 string FollowUp(string line){
  if(residentId<0||residentId>=8||Narrative121.Filed||(visitedTopics&2)==0||
     (Campaign163.GetInt("Colares.Return11")&(1<<residentId))!=0||
     line!=Objectives1201.Margins[residentId].greeting)return line;
  callbackId=residentId;
  return Lex.Key("Retorno11."+residentId);
 }
 bool choosing;
 int returnMessage;
 bool pendingBank;
 int choice,bankIndex=-1,favourIndex=-1;
 int privateIndex=-1;
 bool recordFavour,recordPrivate;
 public static int ClosedFrame {get;private set;}=-1;
 void Close(){pendingBank=false;pendingTerms=0;discussing=false;offerPair=resolvePair=-1;suggesting=false;if(Speaking){ClosedFrame=Time.frameCount;Phenomena12.Rest(16);}Speaking=null;lines=null;choosing=showing=trying=askingHull=false;
  if(instance==this)instance=null;}
 void OnDisable(){Close();}
 string question=Lex.Key("VillageDialogue.109"),followup,followupAnswer;
 bool secondTopic; string contextAnswer; bool returningVisit; int visitedTopics;
 void Open(VillageResident10 n){
  Phenomena12.Rest(16);
 instance=this;pendingBank=false;pendingTerms=0;discussing=false;returnMessage=0;reactionAt=-1;intonationAt=-10;askedHull=askingHull=false;
 heard=null;showing=trying=recordTide=recordProof=recordFavour=recordPrivate=false;
 suggesting=false;offerPair=resolvePair=-1;pendingDesk=-1;callbackId=-1; confidence=false;pendingTopic=0;page=0;choosing=false;choice=0;secondTopic=false;recordMargin=false;
 residentId=Objectives1201.ResidentIndex(n.residentName);
 followup=Lex.Key("VillageDialogue.110");followupAnswer=Lex.Key("VillageDialogue.111");
 var inv=FindAnyObjectByType<Investigation11>();int progress=inv?inv.Pace:0;string key="Colares.Dialogue1212."+n.residentName;returningVisit=Campaign163.GetInt(key,0)>0;visitedTopics=Campaign163.GetInt("Topics."+residentId,0)&7;
 string intro=Lex.Key("VillageDialogue.112"),detail=Lex.Key("VillageDialogue.113"),later=Lex.Key("VillageDialogue.114");
 question=Lex.Key("VillageDialogue.109");
 switch(n.residentName){
 case "Joana Sales":
  intro=Lex.Key("VillageDialogue.116");
  question=Lex.Key("VillageDialogue.117");
  detail=Lex.Key("VillageDialogue.118");
  followup=Lex.Key("VillageDialogue.119");
  followupAnswer=Lex.Key("VillageDialogue.120");
  later=Lex.Key("VillageDialogue.121");break;
 case "Nilo Pires":
  intro=Lex.Key("VillageDialogue.123");
  question=Lex.Key("VillageDialogue.124");
  detail=Lex.Key("VillageDialogue.125");
  followup=Lex.Key("VillageDialogue.126");
  followupAnswer=Lex.Key("VillageDialogue.127");
  later=Lex.Key("VillageDialogue.128");break;
 case "Seu Bento":intro=Lex.Key("VillageDialogue.130");question=Lex.Key("VillageDialogue.131");followup=Lex.Key("VillageDialogue.132");followupAnswer=Lex.Key("VillageDialogue.133");detail=Lex.Key("VillageDialogue.134");later=Lex.Key("VillageDialogue.135");break;
 case "Dona Celina":intro=Lex.Key("VillageDialogue.137");question=Lex.Key("VillageDialogue.138");followup=Lex.Key("VillageDialogue.139");followupAnswer=Lex.Key("VillageDialogue.140");detail=Lex.Key("VillageDialogue.193");later=Lex.Key("VillageDialogue.142");break;
 case "Raimundo":intro=Lex.Key("VillageDialogue.144");question=Lex.Key("VillageDialogue.145");followup=Lex.Key("VillageDialogue.146");followupAnswer=Lex.Key("VillageDialogue.147");detail=Lex.Key("VillageDialogue.148");later=Lex.Key("VillageDialogue.149");break;
 case "Luzia":intro=Lex.Key("VillageDialogue.151");question=Lex.Key("VillageDialogue.152");followup=Lex.Key("VillageDialogue.153");followupAnswer=Lex.Key("VillageDialogue.154");detail=Lex.Key("VillageDialogue.155");later=Lex.Key("VillageDialogue.156");break;
 case "Antonio":case "Antônio":intro=Lex.Key("VillageDialogue.159");question=Lex.Key("VillageDialogue.160");followup=Lex.Key("VillageDialogue.161");followupAnswer=Lex.Key("VillageDialogue.162");detail=Lex.Key("VillageDialogue.163");later=Lex.Key("VillageDialogue.164");break;
 case "Francisca":intro=Lex.Key("VillageDialogue.166");question=Lex.Key("VillageDialogue.167");followup=Lex.Key("VillageDialogue.168");followupAnswer=Lex.Key("VillageDialogue.169");detail=Lex.Key("VillageDialogue.170");later=Lex.Key("VillageDialogue.171");break;
 }
 if(progress>=8){
  int id=Objectives1201.ResidentIndex(n.residentName);
  string[] after={Lex.Key("VillageDialogue.172"),
   Lex.Key("VillageDialogue.173"),
   Lex.Key("VillageDialogue.174"),
   Lex.Key("VillageDialogue.175"),
   Lex.Key("VillageDialogue.176"),
   Lex.Key("VillageDialogue.177")};
  if(id>=0&&id<after.Length)later=after[id];
 }
 contextAnswer=later;
 switch(n.residentName){
 case "Seu Bento":contextAnswer=progress>=8?Lex.Key("VillageDialogue.178"):Lex.Key("VillageDialogue.179");break;
 case "Dona Celina":contextAnswer=progress>=8?Lex.Key("VillageDialogue.180"):Lex.Key("VillageDialogue.181");break;
 case "Raimundo":contextAnswer=(Campaign163.GetInt("Colares.Follow15")&2)==0?Lex.Key("VillageDialogue.182"):Lex.Key("VillageDialogue.183");break;
 case "Luzia":contextAnswer=progress>=8?Lex.Key("VillageDialogue.184"):Lex.Key("VillageDialogue.185");break;
 case "Antonio":case "Antônio":contextAnswer=progress>=8?Lex.Key("VillageDialogue.186"):Lex.Key("VillageDialogue.187");break;
 case "Francisca":contextAnswer=progress>=8?Lex.Key("VillageDialogue.188"):Lex.Key("VillageDialogue.189");break;
 }
 if(progress<2&&n.residentName=="Dona Celina")intro=Lex.Key("VillageDialogue.190");
 if(progress>3&&Objectives1201.ResidentIndex(n.residentName)==4)intro=Lex.Key("VillageDialogue.191");
 book=inv;
 if((returningVisit||(visitedTopics&2)!=0)&&residentId>=0&&residentId<Objectives1201.Margins.Length)
  intro=Objectives1201.Margins[residentId].greeting;
 if(n.residentName=="Dona Celina"){
  bool window=(Campaign163.GetInt(Phenomena12.SeenKey,0)&32)!=0;
  detail=window?Lex.Key("VillageDialogue.192"):Lex.Key("VillageDialogue.193");
 }else if(n.residentName=="Seu Bento"&&(Campaign163.GetInt(Phenomena12.SeenKey,0)&1)!=0)
  detail=Lex.Key("VillageDialogue.194");
 if(residentId>=0&&residentId<6&&!Narrative121.Filed&&n.Unease<.22f&&
    (returningVisit||n.SharedWork)&&!AnomalyDirector.Active&&Familiar(residentId) is string familiar&&
    (Campaign163.GetInt("Colares.Recado16")&(1<<residentId))==0)
  intro=familiar;
 int witnessed=Campaign163.GetInt(Phenomena12.SeenKey,0);
 if(n.residentName=="Seu Bento")
  contextAnswer=(witnessed&64)!=0?Lex.Key("VillageDialogue.195"):Lex.Key("VillageDialogue.196");
 if(n.residentName=="Raimundo"&&(witnessed&32)!=0)
  contextAnswer=Lex.Key("VillageDialogue.197");
 if(n.residentName=="Luzia"&&(witnessed&10)!=0)
  contextAnswer=Lex.Key("VillageDialogue.198");
 if(Narrative121.Filed&&residentId==5)intro=Lex.Key("Copy.return");
 if(n.Remembered>=AnomalyDirector.NightStart&&residentId>=0&&residentId<8&&
     !Narrative121.Filed&&(returningVisit||n.Unease>.42f)){
   intro=LastSound(n,residentId)??Lex.Key("Vigia."+residentId);
  }else if(n.Unease>.42f)intro=LastSound(n,residentId)??shaken[Mathf.Clamp(residentId,0,shaken.Length-1)];
 else if(AnomalyDirector.Active&&AnomalyDirector.Witness)intro=n.residentName=="Nilo Pires"?
  Lex.Key("VillageDialogue.199"):
  Lex.Key("VillageDialogue.200");
 if(!Narrative121.Filed&&residentId>=0&&residentId<6){
  if(residentId==0)StoryEvents1211.HearBento(n);
  if(StoryEvents1211.Found(StoryEvents1211.Link(residentId))&&!StoryEvents1211.Heard(residentId)){
   intro=Lex.Key("Trail.voice"+residentId);
   StoryEvents1211.HeardLine(residentId);
  }
 }
 if(CampaignDirector174.Reply!=0){
  // Preserve first-time testimony and the special post-publication greeting.
  if(n.residentName=="Seu Bento"&&Narrative121.Corroborated)
   contextAnswer=Lex.Key("Night.bento"+CampaignDirector174.Reply);
 }
 // Directions are offered once, only while Raimundo and Miguel are still at the landing.
 if(n.residentName=="Raimundo"&&!returningVisit&&(visitedTopics&2)==0&&inv&&inv.Total==0&&!Menu16.FreeExploration&&
    !AnomalyDirector.Active&&n.Unease<=.42f&&(n.transform.position-new Vector3(3,0,-70)).sqrMagnitude<42)
  intro=Lex.Key("Arrival.guide");
 if(residentId>=0&&residentId<6&&intro==Familiar(residentId))
  returnMessage=1<<residentId;
 intro=FollowUp(intro);
 if(returningVisit&&residentId>=0&&residentId<8&&intro==Objectives1201.Margins[residentId].greeting&&
   !Narrative121.Filed)intro=DayAnswer(n,residentId);
 if(returningVisit&&residentId>=0&&residentId<5&&Narrative121.Filed&&
    CampaignDirector174.Listened(residentId)&&intro==Objectives1201.Margins[residentId].greeting)
  intro=Lex.Key("Via.back"+residentId);
 if(Narrative121.Filed&&!AnomalyDirector.Active&&n.Unease<.22f&&Narrative121.AfterPress(residentId) is string reaction)
  intro=reaction;
 // Keep the detail with the testimony. Save later observations for
 // a separate question, including Joana and Nilo's last remarks.
 mainLines=string.IsNullOrEmpty(n.testimony)?new[]{intro,detail}:new[]{intro,n.testimony,detail};
 lines=mainLines;Speaking=n;
 }

 void Update(){
 if(Speaking&&Tap(Cmd.Close)){Close();return;}
 if(Time.timeScale<=0)return;
 var cam=InteractionFocus120.View();if(!cam||!cam.isActiveAndEnabled){Close();return;}

 if(Speaking){
 if(lines==null||lines.Length==0){Close();return;}page=Mathf.Clamp(page,0,lines.Length-1);
 if(Vector3.Distance(cam.transform.position,Speaking.transform.position)>4.5f||Tap(Cmd.Close)){Close();return;}
 if(showing&&soundAt>0&&Time.time>=soundAt){
  soundAt=0;
  AmbientSound130.Play(trade[residentId].sound,AmbientSound130.Bus.Ambiente,Speaking.transform.position+Vector3.up*1.12f,.29f,true);
 }
 if(choosing){

  if(Tap(Cmd.Up)||Tap(Cmd.Down))
   choice=(choice+(Tap(Cmd.Up)?topics.Length-1:1))%topics.Length;
  if(Tap(Cmd.Use)||Tap(Cmd.Confirm)){int chosen=choice;SelectTopic(chosen);ReactToLine();}
  return;
 }
 if(Tap(Cmd.Use)||Tap(Cmd.Confirm)){
  if(returnMessage!=0){
   Campaign163.SetInt("Colares.Recado16",Campaign163.GetInt("Colares.Recado16")|returnMessage);
   returnMessage=0;
  }
  if(callbackId>=0){
   Campaign163.SetInt("Colares.Return11",Campaign163.GetInt("Colares.Return11")|(1<<callbackId));
   callbackId=-1;
  }
  if(page==0&&!secondTopic||AdvancePage()){page=0;Questions();}
  else{ReactToLine();}
 }
 return;
 }
 nearest=InteractionFocus120.Target() as VillageResident10;
 if(Time.time>=listenAgain){
  listenAgain=Time.time+.16f;Overhear(cam);
 }

 if(nearest&&(Tap(Cmd.Use)))Open(nearest);
 }
 bool AdvancePage(){
  // Dismissing a question before its answer no longer counts as an interview.
  if(pendingTopic!=0&&residentId>=0&&page==lines.Length-1){
   visitedTopics|=pendingTopic;
   Campaign163.SetInt("Topics."+residentId,visitedTopics&7);
   pendingTopic=0;
  }
  if(!secondTopic&&page==lines.Length-1&&Speaking){
   Objectives1201.Record(Speaking.residentName);
   Campaign163.SetInt("Colares.Dialogue1212."+Speaking.residentName,1);
   if(Campaign163.Active<0)PlayerPrefs.Save();
  }
  if(confidence&&Speaking&&page==lines.Length-1){
   Campaign163.SetInt(PrivateKey,Campaign163.GetInt(PrivateKey)|(1<<residentId));
   confidence=false;
  }
  if(recordPrivate&&Speaking){
   CampaignDirector174.Listen(residentId,book);
   recordPrivate=false;
  }
  if(recordFavour&&Speaking&&page==lines.Length-1){
   CampaignDirector174.FinishExchange(residentId,book);
   recordFavour=false;
  }
  if(Speaking&&page==lines.Length-1){
   if(pendingBank){
    if(!Narrative121.Filed)Campaign163.SetInt("Colares.Bank174",1);
    pendingBank=false;
   }
   if(pendingTerms!=0){Narrative121.Agree(residentId,pendingTerms);pendingTerms=0;}
   FinishPlan();
  }
  if(pendingDesk>=0&&Speaking&&page==lines.Length-1){
   Notebook107.ConfirmAnswer(pendingDesk);pendingDesk=-1;
  }
  if(recordProof&&Speaking){Narrative121.Correct(residentId);recordProof=false;}
  if(recordTide&&Speaking){TideCase160.Interview(residentId);recordTide=false;}
  if(recordMargin&&Speaking){Objectives1201.Annotate(residentId);recordMargin=false;}
  return ++page>=lines.Length;
 }
 public static bool VisibleConversation=>Speaking!=null;
 string heard;
 float listenAgain;
 void Overhear(Camera eye){
  heard=null;
  if(InteractionFocus120.Blocked()||AnomalyDirector.Active||StoryEvents1211.Active)return;
  float best=8.6f*8.6f;
  foreach(var a in VillageResident10.ActiveResidents){
   if(!a||a.StreetLine==null)continue;
   var p=a.transform.position+Vector3.up*1.45f;
   var d=p-eye.transform.position;
   if(d.sqrMagnitude>=best||Vector3.Dot(eye.transform.forward,d.normalized)<.24f)continue;
   if(Physics.Linecast(eye.transform.position,p,out var hit,~0,QueryTriggerInteraction.Ignore)&&!hit.transform.IsChildOf(a.transform))continue;
   best=d.sqrMagnitude;
   heard=a.residentName+"   ·   "+a.StreetLine;
  }
 }
 void OnGUI(){
  if(Time.timeScale<=0)return;
  if(!Speaking){
   if(heard!=null&&!InteractionFocus120.Blocked()&&!AnomalyDirector.Active){
    var caption=Lex.Style(RetroPrompt143.Style(TextPt(Mathf.Clamp(Screen.height/45,14,22)),new Color(.96f,.89f,.71f)));
    caption.alignment=TextAnchor.MiddleCenter;caption.wordWrap=true;
    float w=Mathf.Min(650,Screen.width*.84f);
    float captionHeight=caption.CalcHeight(Lex.Content(heard),w-18)+12;
    var r=new Rect((Screen.width-w)*.5f,Screen.height*.77f-captionHeight,w,captionHeight);
    RetroPrompt143.Ink(r,Contrast?Color.black:new(.023f,.041f,.037f,.84f));Lex.Label(r,heard,caption);
   }
   if(nearest&&!InteractionFocus120.Blocked())RetroPrompt143.Draw(Label(Cmd.Use),Lex.Key("VillageDialogue.201")+nearest.residentName);
   return;
  }
  if(lines==null||lines.Length==0)return;
  int depth=GUI.depth;GUI.depth=-32000;
  int size=TextPt(Mathf.Clamp(Screen.height/40,16,29));
  Color paper=new(.96f,.92f,.81f),amber=new(1,.77f,.37f),faded=new(.78f,.77f,.68f);
  float width=Mathf.Min(Mathf.Max(710,size*39f),Screen.width*.86f),x=(Screen.width-width)*.5f;
  var st=Lex.Style(RetroPrompt143.Style(size,paper));st.wordWrap=true;st.alignment=TextAnchor.MiddleLeft;
  var small=RetroPrompt143.Style(Mathf.RoundToInt(size*.8f),amber);small.alignment=TextAnchor.MiddleLeft;
  string text=askingHull?Lex.Key("Hull.ask"):(trying||suggesting||discussing)?offer:mainLines[0];
  if(!choosing)text=lines[Mathf.Clamp(page,0,lines.Length-1)];
  float Measure(string body)=>Mathf.Max(size+9,st.CalcHeight(Lex.Content(body),width-48)+8);
  float h=Measure(text),rows=0;
  float header=size+12,foot=size+10;
  int top=0,end=choosing?topics.Length:0;
  if(choosing){
   // Keep the same controls and selection indices, including on a pad.
   // Scrolling brings optional subjects into view without a second menu.
   if(end>4){
    top=choice/3*3;
    if(top==end-1)top-=3;
    if(end-top>4)end=top+3;
   }
   // At large text sizes keep the answer and the exit keys within the frame.
   for(int i=top;i<end;i++)rows+=Measure(topics[i])+2;
   float limit=Mathf.Max(Measure(topics[choice])+2,Screen.height*.45f-header-foot-h-10);
   while(rows>limit&&end-top>1){
    if(choice-top>end-1-choice)rows-=Measure(topics[top++])+2;
    else rows-=Measure(topics[--end])+2;
   }
  }
  float height=header+h+rows+foot+8;
  float y=Mathf.Max(4,Screen.height*.93f-height);
  RetroPrompt143.Ink(new Rect(x,y,width,height),Contrast?Color.black:new(.082f,.064f,.049f,.95f));
  RetroPrompt143.Ink(new Rect(x,y,width,1),Folio176.Amber);
  RetroPrompt143.Ink(new Rect(x+14,y+header-2,width-28,1),new Color(.82f,.67f,.38f,.34f));
  small.font=Folio176.Type;small.fontSize=Mathf.Max(14,small.fontSize);
  Lex.Label(new Rect(x+16,y,width-32,header),Speaking.residentName.ToUpperInvariant(),small);
  if(choosing&&(top>0||end<topics.Length)){
   var info=(choice+1)+" / "+topics.Length;
   Lex.Label(new Rect(x+width-87,y,77,header),info,small);
  }
  y+=header;
  string line=Lex.Show(text);
  GUI.Label(new Rect(x+16,y,width-32,h),line,st);
  y+=h+4;
  if(choosing)for(int j=top;j<end;j++){
   bool current=j==choice,read=!askingHull&&!trying&&!suggesting&&!discussing&&j==contextIndex&&(visitedTopics&4)!=0;
   float rh=Measure(topics[j]);
   if(current){
    RetroPrompt143.Ink(new Rect(x+9,y,width-18,rh),new(.255f,.164f,.068f,.99f));
    RetroPrompt143.Ink(new Rect(x+9,y,4,rh),amber);
   }
   st.normal.textColor=current?amber:read?faded:paper;
   Lex.Label(new Rect(x+17,y,21,rh),current?">":read?"·":"",st);
   Lex.Label(new Rect(x+37,y,width-48,rh),topics[j],st);
   y+=rh+2;
  }
  Lex.Label(new Rect(x+16,y,width-32,foot),choosing?Label(Cmd.Up)+" "+Label(Cmd.Down)+Lex.Key("VillageDialogue.202")+Label(Cmd.Use)+Lex.Key("VillageDialogue.203")+Label(Cmd.Close)+Lex.Key("VillageDialogue.204"):Label(Cmd.Use)+Lex.Key("VillageDialogue.205")+Label(Cmd.Close)+Lex.Key("VillageDialogue.204"),small);
  GUI.depth=depth;
 }
}
}
