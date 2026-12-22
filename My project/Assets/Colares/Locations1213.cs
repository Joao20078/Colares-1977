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
 void Update(){if(!player)return;if(IsOpen){if(Time.timeScale<=0||(Tap(Cmd.Map)||Tap(Cmd.Close)))Close();return;}if(InteractionFocus120.Blocked()||VillageDialogue10.Speaking||!InteractionFocus120.View())return;if(Tap(Cmd.Map)){IsOpen=true;return;}int complete=Completed();for(int i=0;i<4;i++){if(!Available(i))continue;if((complete&(1<<i))!=0&&(previous&(1<<i))==0){notice=Names[i]+Lex.Key("Locations.12");until=Time.unscaledTime+3;}if(Vector3.Distance(player.transform.position,Centers[i])<12&&(seen&(1<<i))==0){seen|=1<<i;Campaign163.SetInt("Colares.Locations1213",seen);PlayerPrefs.Save();notice=Names[i]+Lex.Key("Locations.13");until=Time.unscaledTime+3;}}previous=complete;}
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
  var matrix=GUI.matrix;
  int depth=GUI.depth;GUI.depth=-8100;
  float k=Mathf.Min(Screen.width/1120f,Screen.height/640f);
  GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1120*k)/2,(Screen.height-640*k)/2,0),Quaternion.identity,Vector3.one*k);
  Color ink=new(.135f,.16f,.117f),rust=new(.44f,.186f,.087f),water=new(.24f,.397f,.399f);
  var type=RetroPrompt143.Style(TextPt(15),ink);
  var accent=RetroPrompt143.Style(TextPt(16),rust);
  RetroPrompt143.Ink(new Rect(20,20,1080,600),new Color(.15f,.101f,.065f));
  RetroPrompt143.Ink(new Rect(26,26,1068,588),new Color(.85f,.775f,.59f));
  Lex.Label(new Rect(60,46,995,43),Lex.Key("Locations.14"),RetroPrompt143.Style(TextPt(24),ink));
  RetroPrompt143.Ink(new Rect(60,95,997,2),rust);
  for(int j=0;j<18;j++)RetroPrompt143.Ink(new Rect(59,117+24*j,481,1),new Color(.2f,.22f,.17f,.14f));
  Vector2 Point(Vector3 p)=>new(185+p.x*1.35f,415-p.z*1.46f);
  void Stroke(Vector2 a,Vector2 b,float size,Color color){
   var m=GUI.matrix;
   GUI.matrix=m*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg),Vector3.one);
   RetroPrompt143.Ink(new Rect(0,-size/2,(b-a).magnitude,size),color);GUI.matrix=m;
  }
  Stroke(new(70,548),new(91,402),29,water);Stroke(new(91,410),new(63,269),29,water);
  Stroke(new(94,462),new(185,462),4,ink);Stroke(new(185,493),new(185,150),3,ink);
  Stroke(new(185,416),new(367,389),3,ink);Stroke(new(367,389),new(507,364),3,ink);
  Lex.Label(new Rect(204,474,326,42),Lex.Key("Locations.15"),type);
  Lex.Label(new Rect(106,402,84,36),Lex.Key("Locations.16"),type);
  Lex.Label(new Rect(271,309,253,44),Lex.Key("FieldArchive.1"),type);
  Lex.Label(new Rect(290,198,241,57),Lex.Key("Locations.18"),type);
  Lex.Label(new Rect(61,122,65,48),Lex.Key("Locations.19"),type);
  // Symbols on the sketch are landmarks, never a live player tracker.
  for(int i=0;i<4;i++){
   float x=158+i%2*44,y=427+i/2*21;
   Stroke(new(x,y),new(x+8,y-6),2,rust);
   Stroke(new(x+8,y-6),new(x+16,y),2,rust);
   RetroPrompt143.Ink(new Rect(x+2,y,12,8),rust);
  }
  for(int i=0;i<10;i++){
   float x=245+i*26,y=355-i*2.2f+Mathf.Sin(i*4.3f)*7;
   Stroke(new(x+3,y),new(x,y+21),2,ink);
   for(int side=-1;side<=1;side+=2){
    Stroke(new(x+3,y),new(x+3+side*6,y-4),2,ink);
    Stroke(new(x+3+side*6,y-4),new(x+3+side*11,y-1),2,ink);
    Stroke(new(x+3,y),new(x+3+side*9,y+6),2,ink);
   }
  }
  // Pencil circle on the paper map only when Miguel has pinned a lead. No live player marker.
  int lead=story&&Objectives1201.Pinned?story.Suggestion():-1;
  if(lead>=0&&story.Item(lead)){
   var dest=story.Item(lead).position;
   // The two blocks and the wharf are drawn as symbols, not to scale.
   Vector2 pos=dest.z>=0?Point(dest):dest.x<-30?new(122,dest.z<-24?462:445):
       new(dest.x<0?166:210,dest.z<-40?452:431);
   Vector2 Ring(int i){
    float a=i*.282f;
    return pos+new Vector2(Mathf.Cos(a)*22,Mathf.Sin(a)*15)*(1+.074f*Mathf.Cos(a*3));
   }
   for(int i=0;i<24;i++)Stroke(Ring(i),Ring(i+1),1.8f,rust);
   var pen=RetroPrompt143.Style(TextPt(15),rust);
   pen.wordWrap=true;
   Lex.Label(new Rect(240,506,306,55),story.Title(lead),pen);
  }
  int done=Completed(),line=0;
  StepTo(0,185,249);StepTo(1,185,220);StepTo(2,185,182);
  void StepTo(int i,int x,int y){if(Available(i))Stroke(new(x,y),Point(Centers[i]),2,ink);}
  for(int i=0;i<4;i++){
   if(!Available(i))continue;
   var pos=Point(Centers[i]);
   bool collected=(done&(1<<i))!=0;
   string id=(i+1).ToString("00");
   RetroPrompt143.Ink(new Rect(pos.x-17,pos.y-14,36,29),collected?water:rust);
   Lex.Label(new Rect(pos.x-12,pos.y-14,37,36),id,RetroPrompt143.Style(18,Color.white));
   float y=115+line++*109;
   Lex.Label(new Rect(564,y,512,34),id+"  "+Names[i],accent);
   string state=collected?Lex.Key("Locations.20"):(seen&(1<<i))!=0?Lex.Key("Locations.21"):Lex.Key("Locations.22");
   Lex.Label(new Rect(564,y+30,494,78),state+" • "+(collected?Findings[i]:Tasks[i]),type);
  }
  Lex.Label(new Rect(60,563,995,42),Label(Cmd.Map)+Lex.Key("Locations.23"),accent);
  GUI.matrix=matrix;GUI.depth=depth;
 }
}
}