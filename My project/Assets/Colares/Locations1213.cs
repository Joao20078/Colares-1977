using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public sealed class Locations1213:MonoBehaviour {
 public static bool IsOpen {get;private set;}
 public static int ClosedFrame {get;private set;}=-1;
 static readonly string[] Names={Lex.Key("Locations.0"),Lex.Key("Locations.1"),Lex.Key("Locations.2"),Lex.Key("Locations.3")};
 static readonly string[] Tasks={Lex.Key("Locations.4"),Lex.Key("Locations.5"),Lex.Key("Locations.6"),Lex.Key("Locations.7")};
 static readonly string[] Findings={Lex.Key("Locations.8"),Lex.Key("Locations.9"),Lex.Key("Locations.10"),Lex.Key("Locations.11")};
 static readonly Vector3[] Centers={new Vector3(-37,0,112),new Vector3(36,0,145),new Vector3(-36,0,178),new Vector3(238,0,35)};
 Investigation11 story;
 FoundationPlayer player;AbandonedInvestigation1192 abandoned;ForestSecrets1174 forest;int seen,previous;float until;string notice;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){IsOpen=false;ClosedFrame=-1;if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Locations1213>())new GameObject("RC1213 Location investigation").AddComponent<Locations1213>();}
 void Start(){story=FindFirstObjectByType<Investigation11>();player=FindFirstObjectByType<FoundationPlayer>();abandoned=FindFirstObjectByType<AbandonedInvestigation1192>();forest=FindFirstObjectByType<ForestSecrets1174>();seen=Campaign163.GetInt("Colares.Locations1213",0);previous=Completed();}
 bool Available(int i)=>i<3?abandoned&&abandoned.documents!=null&&i<abandoned.documents.Length&&abandoned.documents[i]:forest&&forest.clues!=null&&forest.clues.Length>0&&forest.clues[0];
 int Completed()=> (Campaign163.GetInt("Colares.Abandoned1192",0)&7)|((Campaign163.GetInt("Colares.Forest1174",0)&1)<<3);
 void Close(){IsOpen=false;ClosedFrame=Time.frameCount;}
 void OnDisable(){if(IsOpen)Close();}
 void Update(){if(!player)return;if(IsOpen){NavigateChart();if(Time.timeScale<=0||(Tap(Cmd.Map)||Tap(Cmd.Close)))Close();return;}if(InteractionFocus120.Blocked()||VillageDialogue10.Speaking||!InteractionFocus120.View())return;if(Tap(Cmd.Map)){ResetChart();IsOpen=true;return;}int complete=Completed();for(int i=0;i<4;i++){if(!Available(i))continue;if((complete&(1<<i))!=0&&(previous&(1<<i))==0){notice=Names[i]+Lex.Key("Locations.12");until=Time.unscaledTime+3;}if(Vector3.Distance(player.transform.position,Centers[i])<12&&(seen&(1<<i))==0){seen|=1<<i;Campaign163.SetInt("Colares.Locations1213",seen);PlayerPrefs.Save();notice=Names[i]+Lex.Key("Locations.13");until=Time.unscaledTime+3;}}previous=complete;}
 internal void RestoreVisits(){ResetVisits();seen=Campaign163.GetInt("Colares.Locations1213");previous=Completed();}
 internal void ResetVisits(){seen=previous=0;until=0;}
 void OnGUI(){
  if(Time.timeScale<=0)return;
  if(!IsOpen){
   if(Time.unscaledTime<until&&!StoryEvents1211.Active&&InteractionFocus120.View()&&!InteractionFocus120.Blocked()&&!VillageDialogue10.Speaking){
    var style=RetroPrompt143.Style(TextPt(15),Color.white);style.alignment=TextAnchor.MiddleCenter;
    var r=new Rect(Screen.width*.2f,Screen.height*.66f,Screen.width*.6f,38);
    RetroPrompt143.Ink(r,new Color(.02f,.05f,.042f,.87f));
    Lex.Label(r,notice+"   ["+Label(Cmd.Map)+"]",style);
   }
   return;
  }
  DrawMap();
 }
 internal static string District(Vector3 p){
  return Lex.Key(Campaign163.Region(p));
 }
 float enlargement=1;
 Vector2 pan;
 static Vector2 Grid(Vector3 world)=>new(539+world.x*(world.x<0?4.5f:3.8f),664-world.z*2.15f);
 internal void ResetChart(){pan=Vector2.zero;enlargement=1;entries=false;}
 void Magnify(float next,Vector2 pivot){
  var center=new Vector2(800,460);
  next=Mathf.Clamp(next,1,3);
  pan=pivot-center-(pivot-center-pan)*(next/enlargement);
  enlargement=next;LimitPan();
 }
 void LimitPan(){
  pan.x=Mathf.Clamp(pan.x,-800*(enlargement-1),800*(enlargement-1));
  pan.y=Mathf.Clamp(pan.y,-460*(enlargement-1),460*(enlargement-1));
 }
 internal void NavigateChart(){
  if(Tap(Cmd.Tune))entries=!entries;
  if(Tap(Cmd.Use)){
   if(enlargement>2.5f)ResetChart();
   else{
    enlargement+=1;
    pan=(new Vector2(800,460)-Grid(player.transform.position))*enlargement;LimitPan();
   }
  }
  Vector2 axis=Movement;
  if(axis.sqrMagnitude<.01f)axis=new Vector2((Held(Cmd.Next)?1:0)-(Held(Cmd.Previous)?1:0),(Held(Cmd.Up)?1:0)-(Held(Cmd.Down)?1:0));
  pan+=new Vector2(-axis.x,axis.y)*Time.unscaledDeltaTime*653;
  LimitPan();
 }
 internal void DrawMap(){
  int depth=GUI.depth;GUI.depth=-8100;
  float scale=Mathf.Min((Screen.width-30)/1600f,(Screen.height-32)/920f);
  Rect paper=new((Screen.width-1600*scale)/2,(Screen.height-920*scale)/2,1600*scale,920*scale);
  var ink=Folio176.Coal;var rust=new Color(.51f,.13f,.071f);
  Rect R(float x,float y,float w,float h)=>new(x*scale,y*scale,w*scale,h*scale);
  void Box(float x,float y,float w,float h,Color c)=>RetroPrompt143.Ink(R(x,y,w,h),c);
  void Text(float x,float y,float w,float h,string label,int size,bool middle=false){
   var pen=new GUIStyle(GUI.skin.label){alignment=middle?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,
    font=Folio176.Type,fontSize=Mathf.Max(12,TextPt(Mathf.RoundToInt(size*scale))),fontStyle=FontStyle.Bold,wordWrap=true};
   pen.normal.textColor=pen.hover.textColor=ink;
   var content=Lex.Content(label);
   while(pen.fontSize>11&&pen.CalcHeight(content,w*scale)>h*scale)pen.fontSize--;
   GUI.Label(R(x,y,w,h),content,pen);
  }
  void Paper(float x,float y,float w,float h){
   Box(x+3,y+4,w,h,new Color(.068f,.043f,.017f,.59f));
   Folio176.Paper(R(x,y,w,h));
  }
  RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new(.023f,.018f,.013f,.86f));
  GUI.BeginGroup(paper);
  var e=Event.current;
  if(e.type==EventType.ScrollWheel){Magnify(enlargement-e.delta.y*.14f,e.mousePosition/scale);e.Use();}
  if(e.type==EventType.MouseDrag&&e.button==0){pan+=e.delta/scale;LimitPan();e.Use();}
  Vector2 P(Vector3 p)=>(Grid(p)-new Vector2(800,460))*enlargement+new Vector2(800,460)+pan;
  Vector2 top=P(Vector3.zero)-new Vector2(539,664)*enlargement;
  if(Folio176.Map)GUI.DrawTexture(R(top.x,top.y,1600*enlargement,920*enlargement),Folio176.Map);
  void Tag(Vector3 world,string label,float dx,float dy,float w=170){
   Vector2 p=P(world);if(p.x<0||p.x>1600||p.y<0||p.y>920)return;
   float x=Mathf.Clamp(p.x+dx,12,1584-w),y=Mathf.Clamp(p.y+dy,10,855);
   Paper(x,y,w,47);Text(x+6,y,w-12,46,label,25,true);
  }
  Tag(new(-60,0,-32),Lex.Key("Chart.west"),-189,-42,166);
  // Leave room for Miguel on the southern fold, even at the end of the pier.
  var landing=P(VillageSet159.FerryStep);
  for(int plank=0;plank<7;plank++)
   Box(landing.x-10*enlargement,landing.y-(plank*6-4)*enlargement,20*enlargement,5*enlargement,Folio176.Wood);
  Tag(VillageSet159.FerryStep,Lex.Key("Chart.landing"),43,-37,167);
  Tag(new(0,0,-47),Lex.T("Chart.village"),79,0,129);
  Tag(new(0,0,183),Lex.Key("Locations.1"),-222,-66,196);
  Tag(new(0,0,112),Lex.T("Desk.store"),94,-32,243);
  Tag(new(154,0,0),Lex.T("Chart.woods"),-105,-97,203);
  Tag(new(24,0,265),Lex.Key("Locations.18"),44,-6,261);
  int done=Completed();
  for(int i=0;i<4;i++)if(Available(i)&&((done|seen)&(1<<i))!=0){
   var p=P(Centers[i]);
   Box(p.x-8,p.y-8,16,16,(done&(1<<i))!=0?Folio176.Olive:rust);
  }
  if(story)for(int i=0;i<story.Length;i++)if(story.Has(i)&&story.Item(i)){
   var p=P(story.Item(i).position);Box(p.x-7,p.y-7,14,14,ink);Box(p.x-4,p.y-4,8,8,Folio176.Tea);
  }
  Vector3 destination=default;
  string caption=null;
  bool lead=Notebook107.FollowMap(out destination,out caption)||
   story&&(View176.Active.goals||Objectives1201.Pinned)&&story.ChartLead(out destination,out caption);
  if(lead){
   var p=P(destination);
   for(int i=0;i<53;i++){
    float a=i*.12f;Box(p.x+24*Mathf.Cos(a)-2,p.y+19*Mathf.Sin(a)-2,5,5,rust);
   }
  }
  void Arrow(Vector2 p,float yaw,Color c){
   var saved=GUI.matrix;GUIUtility.RotateAroundPivot(yaw,p*scale);
   for(int k=-1;k<=1;k+=2)for(int j=0;j<14;j++)
    Box(p.x+j*k-2,p.y-17+j*2,5,23-j*1.25f,c);
   GUI.matrix=saved;
  }
  Paper(24,25,453,117);
  Text(50,30,408,54,Lex.T("Chart.title"),39);Box(50,87,389,2,ink);
  Text(51,88,401,44,"Colares, Pará  —  1977",24);
  Paper(1494,27,77,125);Text(1494,29,77,49,"N",34,true);Arrow(new(1532,101),0,ink);
  Paper(1238,501,330,376);Text(1260,516,286,46,Lex.T("Chart.legend"),29);Box(1258,566,286,2,ink);
  for(int i=0;i<6;i++){
   float y=595+i*46;
   Text(1314,y-21,231,44,Lex.T("Chart."+(i switch{0=>"you",1=>"trail",2=>"house",3=>"river",4=>"target",_=>"found"})),22);
   if(i==0)Arrow(new(1282,y),0,rust);
   if(i==1)for(int k=0;k<4;k++)Box(1265+10*k,y,6,3,ink);
   if(i==2){Box(1265,y-11,35,21,Folio176.Wood);Box(1277,y-5,10,16,Folio176.Tea);}
   if(i==3)for(int k=0;k<16;k++)Box(1264+2*k,y+4*Mathf.Cos(k*.62f),4,4,new(.19f,.32f,.33f));
   if(i==4)for(int k=0;k<25;k++)Box(1281+15*Mathf.Cos(k*.26f),y+11*Mathf.Sin(k*.26f),4,4,rust);
   if(i==5){Box(1275,y-6,14,14,ink);Box(1278,y-3,8,8,Folio176.Tea);}
  }
  Paper(28,838,432,71);
  Text(43,838,402,70,Label(Cmd.Map)+"  /  "+Label(Cmd.Close)+"    ·    "+Label(Cmd.Use)+"   "+Lex.T("Chart.zoom")+"  "+Mathf.RoundToInt(enlargement*100)+"%    ·    "+Label(Cmd.Forward)+" "+Label(Cmd.Left)+" "+Label(Cmd.Back)+" "+Label(Cmd.Right),22);
  if(lead){Paper(935,27,503,70);Text(950,31,470,61,Lex.T("Chart.target")+"   ·   "+caption,22);}
  // Keep the original findings and tasks available beneath the key on demand.
  if((done|seen)!=0){
   Paper(923,856,292,53);Text(936,856,267,51,Label(Cmd.Tune)+"   "+Lex.Key("Notebook.18"),21);
   if(entries){
    Paper(623,161,575,654);int row=0;
    for(int i=0;i<4;i++)if(Available(i)&&((done|seen)&(1<<i))!=0){
     bool found=(done&(1<<i))!=0;float y=184+row++*149;
     Text(653,y,516,46,Names[i],25);
     Text(653,y+47,516,97,Lex.Key(found?"Locations.20":"Locations.21")+"   ·   "+(found?Findings[i]:Tasks[i]),20);
    }
   }
  }
  var at=P(player.transform.position);var f=player.transform.forward;
  Arrow(at,Mathf.Atan2(f.x*(player.transform.position.x<0?4.5f:3.8f),f.z*2.15f)*Mathf.Rad2Deg,rust);
  GUI.EndGroup();GUI.depth=depth;
 }
 bool entries;
}
}
