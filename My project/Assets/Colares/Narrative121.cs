using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public sealed partial class Narrative121:MonoBehaviour {
 public static readonly string[] Chapters={Lex.Key("Narrative.0"),Lex.Key("Narrative.1"),Lex.Key("Narrative.2"),Lex.Key("Narrative.3"),Lex.Key("Narrative.4"),Lex.Key("Narrative.5"),Lex.Key("Narrative.6"),Lex.Key("Narrative.7")};
 public static readonly string[] Reflections={
  Lex.Key("Narrative.8"),
  Lex.Key("Narrative.9"),
  Lex.Key("Narrative.10"),
  Lex.Key("Narrative.11"),
  Lex.Key("Narrative.12"),
  Lex.Key("Narrative.13"),
  Lex.Key("Narrative.14"),
  Lex.Key("Narrative.15")
 };
 public static readonly string[] Questions={Lex.Key("Narrative.16"),Lex.Key("Narrative.17"),Lex.Key("Narrative.18"),Lex.Key("Narrative.19"),Lex.Key("Narrative.20"),Lex.Key("Narrative.21"),Lex.Key("Narrative.22"),Lex.Key("Narrative.23")};
 public static readonly string[] Tasks={
  Lex.Key("Narrative.24"),
  Lex.Key("Narrative.25"),
  Lex.Key("Narrative.26"),
  Lex.Key("Narrative.27"),
  Lex.Key("Narrative.28"),
  Lex.Key("Narrative.29"),
  Lex.Key("Narrative.30"),
  Lex.Key("Narrative.31")
 };
 public static readonly string[] Notes={Lex.Key("Narrative.32"),Lex.Key("Narrative.33"),Lex.Key("Narrative.34"),Lex.Key("Narrative.35"),Lex.Key("Narrative.36"),Lex.Key("Narrative.37"),Lex.Key("Narrative.38"),Lex.Key("Narrative.39"),Lex.Key("Narrative.40"),Lex.Key("Narrative.41"),Lex.Key("Narrative.42"),Lex.Key("Narrative.43"),Lex.Key("Narrative.44"),Lex.Key("Narrative.45"),Lex.Key("Narrative.46"),Lex.Key("Narrative.47"),Lex.Key("Narrative.48")};
 // The submitted copy is immutable. New conversations after the credits
 // may add to the notebook, but cannot rewrite the article sent to Belém.
 const string Edition="Colares.Edition164",Corrections="Colares.Proofs164";
 internal static bool Filed=>Campaign163.GetInt(Edition)>0;
 internal static int Opening=>Filed?(Campaign163.GetInt(Edition)-1)%2:0;
 internal static string Correction(int id)=>Lex.Key("Copy."+id);
 internal static bool Corrected(int id)=>id>=0&&id<8&&(Campaign163.GetInt(Corrections)&(1<<id))!=0;
 internal static void Correct(int id){
  if(id<0||id>=8||Filed)return;
  Campaign163.SetInt(Corrections,Campaign163.GetInt(Corrections)|(1<<id));
  Campaign163.SetInt("Colares.LastProof164",id+1);
 }
 internal static int Source=>Filed?Mathf.Clamp((Campaign163.GetInt(Edition)-1)/2,0,2):
  TideCase160.ComparedNotes?2:Campaign163.GetInt("Colares.Interviews1201")!=0?1:0;
 internal static void FileCopy(int opening,bool community=false){
  if(Filed||Campaign163.Active<0)return;
  if(!Menu16.FreeExploration){
   // Freeze what Miguel could substantiate at press time, even if he
   // later talks to more people or completes the album after the credits.
   Campaign163.SetInt(NightEdition,Observations());
   Campaign163.SetInt(Article,Passage(community));
   if(VillageDialogue10.AnyHelp||Campaign163.GetInt("Colares.Replies179")!=0)Campaign163.SetInt("Colares.Help17",1);
  }
  Campaign163.SetInt(Edition,1+Mathf.Clamp(opening,0,1)+2*Source);
  if(!Menu16.FreeExploration)Campaign163.SetInt("Colares.Copy181",1);
 }
 internal static string Heading(int opening)=>Lex.Key("Press.head"+opening);
 internal static string Lead(int opening)=>NewCopy&&opening==1?Word("radio"):Lex.Key("Press.lead"+opening);
 internal static string CrossingLine=>CampaignDirector174.Reply==0?Lex.Key("Press.knock"):
  Corroborated?Lex.Key("Night.wake"+CampaignDirector174.Reply):CampaignDirector174.Line("end");
 internal static string Account(){
  if(NewCopy)return Paragraph(Published);
  int id=Campaign163.GetInt("Colares.LastProof164")-1;
  if(Corrected(id)){
   var corrected=Lex.Key("Press.fact"+id);
   return Source==2?corrected+"  "+Lex.Key("Press.tide"):corrected;
  }
  return Lex.Key(Source==2?"Press.tide":Source==1?"Press.heard":"Press.files");
 }
 internal static void ReadCopy(GUIStyle heading,GUIStyle ink,GUIStyle small){
  Lex.Line(Heading(Opening),heading);
  Lex.Line("Miguel Almeida    /    "+Lex.Key("Cinematic.47"),small);
  Lex.Line(Lead(Opening),ink);
  Lex.Line(Account()+"  "+Lex.Key("Press.close"),ink);
  GUILayout.Space(10);
  Lex.Line(Lex.Key("Press.private"),small);
  if(Campaign163.GetInt(VillageDialogue10.PrivateKey)!=0){
   Lex.Line(Lex.Key("Thread.safe"),ink);
   for(int i=0;i<6;i++)if(VillageDialogue10.InConfidence(i))Lex.Line(Objectives1201.ResidentName(i),small);
  }
  if(Campaign163.GetInt("Colares.Copy181")!=0){
   if(NewCopy){
    Lex.Line(Reading,ink);
    if(Campaign163.GetInt("Colares.Help17")!=0)Lex.Line(Word("community"),ink);
   }
   int reader=Reader17;
   if(reader>=0)Lex.Line(Objectives1201.ResidentName(reader),small);
   Lex.Line(Return17,ink);
   Lex.Line(Lex.Key("Via.last"+Opening),ink);
   Lex.Line(CrossingLine,ink);
   Lex.Line(LastLine,ink);
   GUILayout.Space(10);
  }
  int witness=Campaign163.GetInt("Colares.Confidant179")-1;
  if(CampaignDirector174.Returned(witness)){
   Lex.Line(Objectives1201.ResidentName(witness),small);
   Lex.Line("“"+Lex.Key("Dir.reply"+witness)+"”",ink);
  }
  int id=Campaign163.GetInt("Colares.LastProof164")-1;
  if(Corrected(id)){
   Lex.Line(Lex.Key("Press.corrected"),ink);
   Lex.Line("“"+Correction(id)+"”",ink);
  }
  if(CampaignDirector174.Reply!=0){
   Lex.Line(CampaignDirector174.Line("note"),ink);
   if(Campaign163.GetInt("Colares.Bank174")!=0)Lex.Line("Dona Celina   /   "+CampaignDirector174.Line("celina"),ink);
   if(Campaign163.GetInt("Colares.Copy181")==0)Lex.Line(CampaignDirector174.Line("end"),ink);
  }else if(Campaign163.GetInt("Colares.Copy181")==0)Lex.Line(Lex.Key("Press.knock"),ink);
  GUILayout.Space(16);
 }
 Investigation11 main;
 Cinematic15 cinematic;
 int chapter=-1;
 bool complete;
 float changedAt;
 Texture2D wash;
 Font headline;
 static readonly Color Gold=new(.99f,.716f,.332f),Ivory=new(1,.947f,.795f);
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){
  if(Object.FindAnyObjectByType<FoundationPlayer>()&&!Object.FindAnyObjectByType<Narrative121>())
   new GameObject("Caderno de Miguel").AddComponent<Narrative121>();
 }
 public static int Chapter(int a,int b)=>Mathf.Clamp((a+b)/2,0,7);
 void Start(){
  main=FindAnyObjectByType<Investigation11>();
  cinematic=FindAnyObjectByType<Cinematic15>();
  headline=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},40);
 }
 void OnDestroy(){
  if(wash)Destroy(wash);
  if(headline)Destroy(headline);
 }
 bool ClearView()=>main&&Time.timeScale>0&&!(cinematic&&cinematic.Playing)&&
  !VillageDialogue10.Speaking&&!PhotoArchive45.UsingCamera&&!InteractionFocus120.Blocked()&&InteractionFocus120.View();
 internal void RestorePage(){chapter=-1;complete=false;}
 void LateUpdate(){
  if(!ClearView())return;
  int next=main.StoryChapter-1;
  bool end=cinematic&&!Menu16.FreeExploration?cinematic.NextFilm>=9:main.Length>0&&main.Total==main.Length;
  if(next==chapter&&end==complete)return;
  complete=end;chapter=next;changedAt=Time.unscaledTime;
 }

 // A low-resolution ink wash with frayed edges. One texture for every size and chapter.
 Texture2D Wash(){
  if(wash)return wash;
  const int w=224,h=88;
  wash=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  var pixels=new Color32[w*h];
  var noise=new System.Random(1977);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   float u=x/(float)w,v=Mathf.Min(y,h-1-y)/(float)h;
   float grain=(float)noise.NextDouble();
   float edge=Mathf.SmoothStep(0,1,Mathf.Clamp01((v+.017f*grain)/.114f));
   float tail=Mathf.SmoothStep(0,1,Mathf.Clamp01((1-u+.024f*grain)/.25f));
   pixels[y*w+x]=new Color32(255,255,255,(byte)((238-10*grain)*tail*edge));
  }
  wash.SetPixels32(pixels);wash.Apply(false,true);
  return wash;
 }
 static GUIStyle Type(int size,Color ink,Font face=null){
  var style=RetroPrompt143.Style(size,ink);
  if(face&&!Lex.Asian){style.font=face;style.fontStyle=FontStyle.Bold;}
  style.padding=new RectOffset(0,0,0,0);
  style.normal.textColor=style.hover.textColor=style.active.textColor=ink;
  style.alignment=TextAnchor.MiddleLeft;
  return style;
 }
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||chapter<0||!ClearView())return;
  bool pinned=Objectives1201.Pinned;
  bool manual=cinematic&&cinematic.ReviewReady&&View176.Active.holdLine;
  if(!pinned&&!manual&&(!View176.Active.goals||Menu16.FreeExploration||complete&&Time.unscaledTime-changedAt>7))return;
  // Only the explicit objective command expands the card. The main line
  // never competes with a document counter or a second route.
  float scale=Mathf.Clamp(Screen.height/960f,.81f,1.25f)*TextScale;
  float left=Mathf.Round(Screen.width*.034f),top=Mathf.Round(Screen.height*.052f);
  var title=Type(Mathf.Max(13,Mathf.RoundToInt((pinned?22:15)*scale)),Gold,pinned?headline:null);
  var copy=Type(Mathf.Max(15,Mathf.RoundToInt(18*scale)),Ivory);
  title.wordWrap=copy.wordWrap=true;
  var subject=complete?Lex.Key("Narrative.56"):Chapters[chapter];
  var name=Lex.Content(Menu16.FreeExploration?subject:AtmosphericWeather26.Hour(complete?8:chapter)+"   /   "+subject);
  var body=Lex.Content(complete?Lex.Key("Narrative.58"):main.NextStep());
  float limit=Mathf.Min(Screen.width*(pinned?.65f:.5f),(pinned?606:492)*scale);
  float width=pinned?limit:Mathf.Min(limit,Mathf.Max(title.CalcSize(name).x,copy.CalcSize(body).x)+6);
  float heading=title.CalcHeight(name,width)+4,lines=copy.CalcHeight(body,width)+4;
  int who=pinned&&!complete?CampaignDirector174.Following:-1;
  var extra=who<0?null:Lex.Content(Objectives1201.ResidentName(who)+"   ·   "+CampaignDirector174.Clue(who,main));
  float more=extra==null?0:copy.CalcHeight(extra,width)+12;
  float height=heading+lines+more+18;
  var old=GUI.color;
  GUI.color=Contrast?Color.black:new Color(.042f,.039f,.024f,.96f);
  GUI.DrawTexture(new Rect(0,top-4,(left+width+18)*1.33f,height+8),Wash());
  GUI.color=Color.white;
  RetroPrompt143.Ink(new Rect(left-11,top+9,2,height-19),Gold);
  GUI.Label(new Rect(left,top+8,width,heading),name,title);
  GUI.Label(new Rect(left,top+8+heading,width,lines),body,copy);
  if(extra!=null){
   copy.normal.textColor=Gold;
   GUI.Label(new Rect(left,top+16+heading+lines,width,more),extra,copy);
  }
  GUI.color=old;
 }
}
}
