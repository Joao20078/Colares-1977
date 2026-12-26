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
   Campaign163.SetInt(Article,Passage(community));
   if(VillageDialogue10.AnyHelp||Campaign163.GetInt("Colares.Replies179")!=0)Campaign163.SetInt("Colares.Help17",1);
  }
  Campaign163.SetInt(Edition,1+Mathf.Clamp(opening,0,1)+2*Source);
  if(!Menu16.FreeExploration)Campaign163.SetInt("Colares.Copy181",1);
 }
 internal static string Heading(int opening)=>Lex.Key("Press.head"+opening);
 internal static string Lead(int opening)=>NewCopy&&opening==1?Word("radio"):Lex.Key("Press.lead"+opening);
 internal static string CrossingLine=>CampaignDirector174.Reply==0?Lex.Key("Press.knock"):CampaignDirector174.Line("end");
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
 int chapter=-1,count=-1;
 bool complete,note,pinned;
 float remaining,lifetime;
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
 bool ClearView()=>main&&Time.timeScale>0&&!(cinematic&&(cinematic.Playing||cinematic.WaitingForCut))&&!StoryEvents1211.Active&&
  !VillageDialogue10.Speaking&&!PhotoArchive45.UsingCamera&&!FoundationPlayer.Reaching&&!InteractionFocus120.Blocked()&&InteractionFocus120.View();
 internal void RestorePage(){chapter=count=-1;pinned=false;note=false;remaining=0;}
 void LateUpdate(){
  // The same card is temporarily shown on arrival and pinned by the objective action.
  // Time spent in a dialogue, letter, pause or cinematic never eats the reading time.
  if(!ClearView())return;
  int total=main.Total,next=cinematic&&!Menu16.FreeExploration?Mathf.Clamp(cinematic.NextFilm-1,0,7):Chapter(total,0);
  bool end=cinematic&&!Menu16.FreeExploration?cinematic.NextFilm>=9:main.Length>0&&total==main.Length;
  if(next!=chapter||end!=complete||total!=count){
   note=chapter==next&&count>=0&&total>count&&!end&&!main.LeavingRoom;
   lifetime=end?10:note?6:total==0?8:6.3f;
   remaining=Menu16.FreeExploration?0:lifetime;
   complete=end;chapter=next;count=total;
  }
  if(pinned!=Objectives1201.Pinned){
   pinned=Objectives1201.Pinned;
   remaining=0;
  }
  if(!pinned&&(!StoryEvents1211.FieldReading||main.LeavingRoom)&&!StoryEvents1211.InField)remaining=Mathf.Max(0,remaining-Time.unscaledDeltaTime);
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
  bool ready=cinematic&&cinematic.ReviewReady;
  if(ready&&ClearView()&&!StoryEvents1211.InField&&Event.current.type==EventType.Repaint){
   float width12=Mathf.Min(Screen.width*.53f,620*TextScale),x12=Screen.width*.034f,y12=Screen.height*.052f;
   var pen=Type(TextPt(Mathf.Clamp(Screen.height/53,15,23)),Ivory);
   pen.wordWrap=true;
   var prompt=Lex.Content(cinematic.ReviewHint);
   float height=pen.CalcHeight(prompt,width12-28)+18;
   RetroPrompt143.Ink(new Rect(x12,y12,width12,height),new Color(.046f,.04f,.024f,.92f));
   RetroPrompt143.Ink(new Rect(x12,y12,3,height),Gold);
   GUI.Label(new Rect(x12+14,y12+8,width12-28,height-14),prompt,pen);
   return;
  }
  if(!pinned&&!View176.Active.goals)return;
  // Once the larger card fades, retain just the next action. It yields to
  // local prompts, the lens, dialogue and the user's HUD preference.
  if(!pinned&&!complete&&remaining<=0&&!Menu16.FreeExploration&&chapter>=0&&
     Event.current.type==EventType.Repaint&&ClearView()&&!StoryEvents1211.InField){
   var line=Type(TextPt(Mathf.Clamp(Screen.height/58,14,21)),Ivory);
   line.wordWrap=true;
   var content=Lex.Content(main.NextStep());
   float limit=Mathf.Min(Screen.width*.46f,546*TextScale);
   float span=Mathf.Min(limit,line.CalcSize(content).x+26);
   float tall=line.CalcHeight(content,span-24)+14;
   float x0=Screen.width*.034f,y0=Screen.height*.052f;
   RetroPrompt143.Ink(new Rect(x0,y0,span,tall),new Color(.037f,.033f,.019f,.82f));
   RetroPrompt143.Ink(new Rect(x0,y0,2,tall),Gold);
   GUI.Label(new Rect(x0+12,y0+7,span-24,tall-12),content,line);
   return;
  }
  if(Event.current.type!=EventType.Repaint||chapter<0||(!pinned&&(remaining<=0||StoryEvents1211.FieldReading&&!main.LeavingRoom||StoryEvents1211.InField))||!ClearView())return;
  float fade=pinned?1:Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min((lifetime-remaining)/.34f,remaining/.56f)));
  float scale=Mathf.Clamp(Screen.height/960f,.83f,1.25f)*TextScale;
  float left=Mathf.Round(Screen.width*.035f);
  bool entry=note&&!pinned;
  string cap=complete?Lex.Key("Cinematic.13"):entry?Lex.Key("Narrative.54"):Lex.Key("Narrative.55")+(chapter+1).ToString("00");
  string title=complete?Lex.Key("Narrative.56"):entry?Lex.Key("Narrative.57")+count.ToString("00"):Chapters[chapter];
  string body=complete?Lex.Key("Narrative.58"):main.NextStep();
  // Keep the main investigation visible when consulting a pinned favour.
  int who=pinned&&!complete?CampaignDirector174.Following:-1;
  string request=who<0?null:CampaignDirector174.Clue(who,main);
  if(who>=0&&!CampaignDirector174.Ready(who,main))
   request=Objectives1201.ResidentName(who)+"  ·  "+request;
  string key=Label(complete?Cmd.Book:Cmd.Goal);
  string action=complete?Lex.Key("Narrative.59"):pinned?Lex.Key("Narrative.61"):Lex.Key("Narrative.62");
  if(complete&&pinned){key=Label(Cmd.Goal);action=Lex.Key("Narrative.61");}
  var small=Type(Mathf.Max(13,Mathf.RoundToInt(15*scale)),Gold);
  var display=Type(Mathf.RoundToInt((entry?26:34)*scale),Ivory,headline);
  var copy=Type(Mathf.RoundToInt(18*scale),new(.916f,.897f,.791f));
  float max=Mathf.Min(Screen.width-left*2,444*scale);
  float width=Mathf.Min(max,Mathf.Max(315*scale,Mathf.Max(display.CalcSize(Lex.Content(title)).x,copy.CalcSize(Lex.Content(body)).x)+6));
  copy.wordWrap=true;display.wordWrap=true;
  bool expanded=pinned||complete;
  float header=small.lineHeight+3,th=expanded?display.CalcHeight(Lex.Content(title),width)+5:0;
  float bh=copy.CalcHeight(Lex.Content(body),width)+4;
  float badge=header+5,kw=Mathf.Max(38*scale,small.CalcSize(Lex.Content(key)).x+16);
  float info=pinned&&!complete?header+5:0;
  var pencil=who<0?null:Type(copy.fontSize,new Color(.98f,.80f,.53f));
  if(pencil!=null)pencil.wordWrap=true;
  float extra=who<0?0:pencil.CalcHeight(Lex.Content(request),width)+10*scale;
  float h=header+th+bh+extra+info+badge+18*scale;
  float y=Mathf.Round(Screen.height*.055f+(Reduced?0:6*(1-fade)));
  var old=GUI.color;
  GUI.color=new Color(.068f,.052f,.032f,fade);
  GUI.DrawTexture(new Rect(0,y-h*.19f,(left+width)*1.18f,h*1.31f),Wash());
  GUI.color=Color.white;
  void Mark(float x,float top,float w,float height,Color color){
   color.a*=fade;
   RetroPrompt143.Ink(new Rect(Mathf.Round(x),Mathf.Round(top),Mathf.Ceil(w),Mathf.Ceil(height)),color);
  }
  void Text(float x,float top,float w,float height,string value,GUIStyle style){
   GUI.color=new Color(1,1,1,fade);
   Lex.Label(new Rect(Mathf.Round(x),Mathf.Round(top),w,height),value,style);
   GUI.color=Color.white;
  }
  // Chapter marks resemble the short graduation lines on Miguel's radio dial.
  if(!expanded)cap=Chapters[chapter];
  Text(left,y,width,header,cap,small);
  float start=left+small.CalcSize(Lex.Content(cap)).x+15;
  for(int i=0;expanded&&i<8;i++){
   bool reached=i<=chapter;
   float mark=i==chapter?header*.67f:header*.33f;
   Mark(start+i*7*scale,y+(header-mark)*.5f,2*scale,mark,reached?Gold:new Color(.76f,.78f,.67f,.45f));
  }
  y+=header+3*scale;
  if(expanded){Text(left,y,width,th,title,display);y+=th+3*scale;}
  Text(left,y,width,bh,body,copy);y+=bh;
  if(who>=0){
   Text(left,y+4*scale,width,extra-6*scale,request,pencil);
   y+=extra;
  }
  if(info>0){
   Text(left,y,width,info,count+Lex.Key("Narrative.63")+main.Length+Lex.Key("Narrative.64")+Objectives1201.Interviews+Lex.Key("Narrative.65"),small);
   y+=info;
  }
  y+=10*scale;
  Mark(left,y,kw,badge,Gold);
  small.alignment=TextAnchor.MiddleCenter;
  small.normal.textColor=small.hover.textColor=new Color(.048f,.077f,.056f);
  Text(left,y,kw,badge,key,small);
  small.alignment=TextAnchor.MiddleLeft;small.normal.textColor=small.hover.textColor=Ivory;
  Text(left+kw+10,y,width-kw-10,badge,action,small);
  GUI.color=old;
 }
}
}
