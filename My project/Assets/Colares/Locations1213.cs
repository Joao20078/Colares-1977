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
  DrawMap();
 }
 internal static string District(Vector3 p){
  return Lex.Key(Campaign163.Region(p));
 }
 internal void DrawMap(){
  int depth=GUI.depth;GUI.depth=-8100;
  var matrix=GUI.matrix;
  float scale=Mathf.Min(1.35f,Mathf.Min(Screen.width/1120f,Screen.height/602f));
  GUI.matrix=Matrix4x4.Translate(new Vector3(Mathf.Floor((Screen.width-1120*scale)/2),Mathf.Floor((Screen.height-602*scale)/2),0));
  Color ink=new(.125f,.145f,.092f),rust=new(.476f,.168f,.084f),water=new(.209f,.397f,.408f);
  void Box(float x,float y,float w,float h,Color color)=>RetroPrompt143.Ink(new Rect(Mathf.Round(x*scale),Mathf.Round(y*scale),Mathf.Max(1,w*scale),Mathf.Max(1,h*scale)),color);
  void Text(float x,float y,float w,float h,string name,int pt,Color color,bool bold=false){
   var type=new GUIStyle(Lex.Style(GUI.skin.label)){alignment=TextAnchor.MiddleLeft,wordWrap=true,
    fontSize=Mathf.Max(11,Mathf.RoundToInt(scale*TextPt(pt))),fontStyle=bold?FontStyle.Bold:FontStyle.Normal};
   type.normal.textColor=type.hover.textColor=color;
   while(type.fontSize>11&&type.CalcHeight(Lex.Content(name),w*scale)>h*scale)type.fontSize--;
   Lex.Label(new(Mathf.Round(x*scale),Mathf.Round(y*scale),w*scale,h*scale),name,type);
  }
  void Stroke(Vector2 a,Vector2 b,float size,Color color){
   var m=GUI.matrix;
   GUI.matrix=m*Matrix4x4.TRS(a*scale,Quaternion.Euler(0,0,Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg),Vector3.one);
   Box(0,-size*.5f,(b-a).magnitude+.66f,size,color);GUI.matrix=m;
  }
  Box(-400,-400,2000,1400,new Color(.014f,.025f,.021f,.73f));
  Box(13,12,1094,578,new Color(.079f,.162f,.139f));
  Box(21,21,1078,560,new Color(.885f,.815f,.669f));
  if(Press170.Library)for(int i=0;i<2;i++)GUI.DrawTexture(new Rect((22+i*538)*scale,21*scale,538*scale,558*scale),Press170.Library.page);
  Box(558,21,4,558,new Color(.371f,.236f,.139f,.51f));
  Text(45,31,487,51,Lex.Key("Locations.14"),20,ink,true);Box(48,86,487,2,rust);
  for(int j=0;j<17;j++)Box(46,111+24*j,490,1,new Color(.2f,.22f,.17f,.124f));
  // Compress the upper road so the three lots past the chapel stay inside the paper.
  Vector2 Point(Vector3 p)=>new(204+p.x*1.3f,p.z<=70?398-p.z*1.45f:296.5f-(p.z-70)*.884f);
  Vector2 River(int j)=>new(83+11*Mathf.Sin(j*.391f)+.056f*j,98+10*j);
  for(int j=0;j<42;j++){
   Stroke(River(j),River(j+1),27,water);
   if(j%3==0)Stroke(River(j)+Vector2.right*5,River(j+1)+Vector2.right*5,1,new Color(.686f,.759f,.712f));
  }
  void Trail(Vector2 a,Vector2 b){
   Stroke(a,b,6,new Color(.545f,.313f,.171f,.55f));Stroke(a,b,2,ink);
  }
  Trail(new(84,447),new(203,447));Trail(new(204,500),new(204,211));
  foreach(int side in new[]{-1,1}){
   Vector2 bend=new(204+side*17,200);
   Trail(new(204,211),bend);Trail(bend,new(204,184));
   for(int row=0;row<4;row++){
    float y=216+9*row,x=204+side*18;
    Stroke(new(204,y),new(x,y),1,ink);
    Box(x-3,y-1,6,4,ink);
    Stroke(new(x-4,y),new(x,y-4),1,ink);Stroke(new(x,y-4),new(x+4,y),1,ink);
   }
  }
  Trail(new(204,184),new(204,116));
  Trail(new(204,398),new(391,398));Trail(new(391,398),new(457,386));Trail(new(457,386),new(513,353));
  void House(float x,float y,bool shop=false){
   var color=shop?rust:ink;
   Box(x-6,y-2,12,8,color);
   Stroke(new(x-8,y-1),new(x,y-8),2,color);Stroke(new(x,y-8),new(x+8,y-1),2,color);
   Box(x-1,y+1,3,5,new Color(.87f,.789f,.616f));
  }
  for(int i=0;i<7;i++){
   House(185,494-15*i);
   if(i!=2)House(222,494-15*i);
  }
  House(223,465,true);House(221,256,true);
  Box(183,248,5,17,rust);Box(177,254,17,5,rust);
  House(204,198,true);Box(202,177,4,13,rust);Box(198,181,12,3,rust);
  foreach(var house in Parish171.Centers){
   var p=Point(house);
   Trail(new(204,p.y+6),p);House(p.x,p.y);
  }
  Text(273,116,244,40,Lex.Key("Locations.18"),16,ink,true);
  Text(273,169,244,40,Lex.Key("FieldArchive.3"),15,rust,true);
  Text(273,231,251,48,Lex.Key("Desk.clinic")+"   /   "+Lex.Key("Desk.store"),16,rust);
  Text(273,284,243,39,Lex.Key("FieldArchive.1"),15,ink,true);
  Text(239,453,259,33,Lex.Key("Desk.store"),16,rust);
  Text(240,483,276,42,Lex.Key("Locations.15"),16,ink,true);
  Text(102,409,77,33,Lex.Key("Locations.16"),16,rust,true);
  Text(115,107,67,42,Lex.Key("Locations.19"),18,ink,true);
  for(int i=0;i<10;i++){
   float x=241+i*26,y=337-i*1.86f+Mathf.Sin(i*4.3f)*7;
   Stroke(new(x+3,y),new(x,y+21),2,ink);
   for(int side=-1;side<=1;side+=2){
    Stroke(new(x+3,y),new(x+3+side*6,y-4),2,ink);
    Stroke(new(x+3+side*6,y-4),new(x+3+side*11,y-1),2,ink);
    Stroke(new(x+3,y),new(x+3+side*9,y+6),2,ink);
   }
  }
  int done=Completed(),line=0;
  int lead=story&&Objectives1201.Pinned?story.Destination():-1;
  Text(588,31,472,49,Lex.Key("Notebook.22"),20,ink,true);Box(589,86,477,2,rust);
  if(lead>=0&&story.Item(lead)){
   var pos=Point(story.Item(lead).position);
   Vector2 Ring(int i){
    float a=i*.282f;
    return pos+new Vector2(Mathf.Cos(a)*21,Mathf.Sin(a)*14)*(1+.074f*Mathf.Cos(a*3));
   }
   for(int i=0;i<24;i++)Stroke(Ring(i),Ring(i+1),2,rust);
   Text(588,91,471,44,story.Title(lead),16,rust,true);
  }
  for(int i=0;i<4;i++){
   if(!Available(i)||((done|seen)&(1<<i))==0)continue;
   var pos=Point(Centers[i]);
   bool collected=(done&(1<<i))!=0;
   string id=(i+1).ToString("00");
   if(i<3)Stroke(new(204,pos.y),pos,1,ink);
   Box(pos.x-12,pos.y-12,26,24,collected?water:rust);
   Text(pos.x-9,pos.y-12,23,24,id,13,Color.white,true);
   float y=139+line++*96;
   Text(588,y,469,31,id+"   "+Names[i],16,rust,true);
   string state=Lex.Key(collected?"Locations.20":"Locations.21");
   Text(588,y+28,472,66,state+"   •   "+(collected?Findings[i]:Tasks[i]),15,ink);
  }
  if(line==0){
   Text(588,149,458,82,Lex.T("Desk.sketch"),18,ink);
   if(story)Text(588,246,458,130,story.Reflection(),16,rust);
  }
  Text(45,528,478,48,Label(Cmd.Map)+Lex.Key("Locations.23"),14,ink);
  GUI.matrix=matrix;GUI.depth=depth;
 }
}
}
