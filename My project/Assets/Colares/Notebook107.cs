using UnityEngine;
using static Colares.Controls159;
using System.Collections.Generic;
namespace Colares {
public sealed partial class Notebook107:MonoBehaviour {
 Investigation11 investigation;bool open;Vector2 scroll;int selected;int mask; int tab; readonly string[] categories={Lex.Key("Notebook.0"),Lex.Key("Notebook.1"),Lex.Key("Notebook.2"),Lex.Key("Notebook.3"),Lex.Key("Notebook.1"),Lex.Key("Notebook.4"),Lex.Key("Notebook.3"),Lex.Key("Notebook.5")}; readonly string[] alternatives={Lex.Key("Notebook.6"),Lex.Key("Notebook.7"),Lex.Key("Notebook.8"),Lex.Key("Notebook.9"),Lex.Key("Notebook.10"),Lex.Key("Notebook.11"),Lex.Key("Notebook.12"),Lex.Key("Notebook.13")};



 public static bool IsOpen {get;private set;} public static int ClosedFrame {get;private set;}=-1; CursorLockMode previousLock; bool previousVisible; Cinematic15 cinematic;
 const int Field=5,Photos=6;
 static Notebook107 instance;
 static readonly string[] tabsText={Lex.Key("Notebook.14"),Lex.Key("Notebook.15"),Lex.Key("Notebook.16"),Lex.Key("Notebook.17"),Lex.Key("Notebook.18"),Lex.Key("Notebook.19"),Lex.Key("Notebook.20")};
 FieldArchive134 field;ForestSecrets1174 forest;AbandonedInvestigation1192 abandoned;PhotoArchive45 photos;
 string latestField;
 readonly List<int> rows=new();
 int cursor;
 float copyOverflow;
 void IndexRows(){
  rows.Clear();cursor=0;
  if(tab==2){
   for(int chapter=0;chapter<8;chapter++)for(int side=0;side<2;side++){
    int id=CampaignDirector174.RouteItem(chapter*2+side);
    if(investigation.Has(id))rows.Add(id);
   }
   var archive=OptionalArchive68.Current;
   if(archive)for(int i=0;i<archive.documents.Length;i++)if(archive.Has(i))rows.Add(investigation.Length+i);
  }
  if(tab==3){
   int visits=VillageDialogue10.NeighborsVisited()|Campaign163.GetInt(VillageDialogue10.PrivateKey)|Campaign163.GetInt("Colares.Interviews1201")|Campaign163.GetInt("Colares.Requests179")|
              Campaign163.GetInt("Colares.Private181");
   // Open requests first, followed by completed ones and ordinary interviews.
   for(int n=0;n<witnesses.Length;n++)if(Mark(Replies,n))visits|=1<<witnesses[n];
   for(int group=0;group<3;group++)for(int i=0;i<8;i++){
    if((visits&(1<<i))==0)continue;
    int section=!CampaignDirector174.Asked(i)?2:CampaignDirector174.Returned(i)?1:0;
    if(group==section)rows.Add(i);
   }
   int tracked=rows.IndexOf(CampaignDirector174.Following);
   if(tracked>=0)cursor=tracked;
  }
  if(tab==1)CrossRows();
  if(tab==0&&Narrative121.Filed)rows.Add(8);
  if(tab<2)for(int i=0;i<8;i++)if((mask&(1<<i))!=0)rows.Add(i);
 }
 const string Marked="Colares.Read176";
 int Chapter(int id){
  for(int i=0;i<8;i++)if(CampaignDirector174.RouteItem(i*2)==id||CampaignDirector174.RouteItem(i*2+1)==id)return i+1;
  return 0;
 }
 bool reading;
 internal float PrintZoom=>zoom;
 void Choose(int id){
  if(tab==2&&id>=0&&id<16){
   int marked=Campaign163.GetInt(Marked);
   if((marked&(1<<id))==0){Campaign163.SetInt(Marked,marked|(1<<id));Campaign163.Request();}
  }
  cursor=rows.IndexOf(id);
  selected=selected==id?-1:id;
  reveal=true;Turn();
 }
 public static bool FieldPage=>instance&&instance.tab==Field;
 void Start(){
  instance=this;map=FindAnyObjectByType<Locations1213>();
  cinematic=FindAnyObjectByType<Cinematic15>();investigation=FindAnyObjectByType<Investigation11>();
  photos=FindAnyObjectByType<PhotoArchive45>();
  field=FindAnyObjectByType<FieldArchive134>();forest=FindAnyObjectByType<ForestSecrets1174>();
  abandoned=FindAnyObjectByType<AbandonedInvestigation1192>();
  if(investigation&&!GetComponent<Arrival159>())gameObject.AddComponent<Arrival159>();
 }
 void Update(){
  if(!investigation||Time.timeScale<=0&&!Menu16.Desk||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||(cinematic&&cinematic.Playing)||Inventory1202.IsOpen||Locations1213.IsOpen){Close();return;}
  if(!open){
   if(Tap(Cmd.Book)&&!InteractionFocus120.Blocked()&&InteractionFocus120.View())Open(Narrative121.Filed?0:2);
   return;
  }
  if(entered==Time.frameCount)return;
  RunTape();
  if(sketch){
   if(map)map.NavigateChart();
   if(Tap(Cmd.Book)||Tap(Cmd.Map)||Tap(Cmd.Close))sketch=false;
   return;
  }
  if(map&&Tap(Cmd.Map)){sketch=true;map.ResetChart();return;}
  if(Tap(Cmd.Book)||Tap(Cmd.Close)){Close();return;}
  if(Case>=0){
   if(Tap(Cmd.Use)){Cross(Case);return;}
   if(Tap(Cmd.Camera)){GoPrint(Case);return;}
   if(Tap(Cmd.Tune)){Tape(Case);return;}
  }
  if(tab==3&&Tap(Cmd.Camera)&&OpenCasePhoto())return;
  if(tab==3&&entry>=0&&Tap(Cmd.Goal)){CampaignDirector174.Toggle(entry);return;}
  if(tab==2&&entry>=0&&Tap(Cmd.Camera)){reading=!reading;scroll=Vector2.zero;return;}
  if(Tap(Cmd.Tune)){if(tab==Photos&&photos&&photos.Swap())return;Rotate();}
  if(tab==Field&&loose.Count>0&&Tap(Cmd.Confirm)){
   fieldIndex=(fieldIndex+1)%loose.Count;Turn();return;
  }
  if(Tap(Cmd.Use)&&(tab==2||rows.Count==0&&(tab!=4||!TideCase160.CanCompare))){Zoom();return;}
  int dir=Tap(Cmd.Next)?1:Tap(Cmd.Previous)?-1:0;
  if(dir!=0)Section((tab+dir+tabsText.Length)%tabsText.Length);
  int step=Tap(Cmd.Down)?1:Tap(Cmd.Up)?-1:0;
  if(tab==4&&TideCase160.CanCompare&&(Tap(Cmd.Use)||Tap(Cmd.Confirm))){
   TideCase160.Compare();scroll.y=0;return;
  }
  if(tab==Photos&&photos&&Tap(Cmd.Camera)){photos.Compare();return;}
  if(tab==Photos&&photos&&step!=0){photos.Flip(step);Turn();}
  else if((entry==8&&tab==0||selected==entry)&&((step>0&&scroll.y+.5f<copyOverflow)||(step<0&&scroll.y>0))){
   // Finish reading the long edition with the same keys used for the list.
   scroll.y=Mathf.Clamp(scroll.y+step*94,0,copyOverflow);
  }
  else if(rows.Count>0){
   if(step!=0){
    cursor=(cursor+step+rows.Count)%rows.Count;
    selected=-1;reveal=true;Turn();
   }
   if(Tap(Cmd.Confirm)||Tap(Cmd.Use))Choose(rows[cursor]);
  }
  else if(step!=0)scroll.y=Mathf.Max(0,scroll.y+step*80);
 }
 bool OpenCasePhoto(){
  int plate=CampaignDirector174.CasePhoto(entry);
  if(!photos||plate<0)return false;
  Section(Photos);
  photos.SelectPlate(plate);
  return true;
 }
 void Section(int index){
  if(photos&&(tab==Photos||index==Photos))photos.Album(index==Photos);
  tab=index;copyOverflow=0;selected=tab==0&&Narrative121.Filed?8:-1;browse=Vector2.zero;IndexRows();FieldIndex();reveal=true;
  if(tab==2&&rows.Contains(investigation.Latest))cursor=rows.IndexOf(investigation.Latest);
  if(tab==Field)for(int i=0;i<loose.Count;i++)if(FieldArt(loose[i])==latestField)fieldIndex=i;
  Turn();
 }
 void Open(int section){
  if(!open){previousLock=Cursor.lockState;previousVisible=Cursor.visible;}
  open=IsOpen=true;sketch=false;openAt=Time.unscaledTime;entered=Time.frameCount;
  mask=(1<<investigation.StoryChapter)-1;
  Section(section);
  Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
 }
 internal static bool FromPause(bool showMap){
  if(!instance||instance.open||!instance.investigation)return false;
  instance.Open(2);instance.sketch=showMap;
  if(showMap&&instance.map)instance.map.ResetChart();
  return true;
 }
 int entered=-1;
 internal static bool InspectArchive(int id){
  if(!instance||!instance.investigation||!OptionalArchive68.Current||!OptionalArchive68.Current.Has(id))return false;
  instance.Open(2);
  int doc=instance.investigation.Length+id;
  instance.cursor=instance.rows.IndexOf(doc);
  instance.selected=doc;
  return true;
 }
 internal static void ReadField(string title){
  Arrival159.Done(Lesson.Record);
  if(!instance)return;
  instance.latestField=title;
  instance.Open(Field);
 }
 internal static bool Latest(string title)=>instance&&instance.latestField==title;
 internal static void FieldEntry(string name,string body,GUIStyle title,GUIStyle ink){
  Lex.Line(name+(instance.latestField==name?Lex.Key("Notebook.21"):""),title);
  Lex.Line(body,ink);GUILayout.Space(12);
 }
 void Close(){
  if(!open)return;
  if(photos&&tab==Photos)photos.Album(false);
  StopTape();ClearExhibit();open=IsOpen=false;ClosedFrame=Time.frameCount;
  if(Time.timeScale>0){Cursor.lockState=previousLock;Cursor.visible=previousVisible;}
 }
 void OnDisable(){Close();}
 static readonly Color soot=new(.112f,.124f,.101f),umber=new(.432f,.143f,.081f),
  tea=new(.93f,.855f,.676f),pine=Folio176.Olive,straw=new(.798f,.642f,.368f);
 float turnAt,openAt,zoom=1,angle;
 Vector2 browse,pan;
 Locations1213 map;
 bool sketch;
 int entry=>rows.Count>0?rows[Mathf.Clamp(cursor,0,rows.Count-1)]:-1;
 int fieldIndex;
 readonly List<int> loose=new();
 void FieldIndex(){
  loose.Clear();fieldIndex=0;
  for(int i=0;i<6;i++){
   if((Campaign163.GetInt(i<3?"Colares.Abandoned1192":"Colares.Forest1174")&(1<<(i%3)))!=0)
    loose.Add(27+i);
  }
 }
 void Turn(){
  StopTape();MountExhibit();
  turnAt=Time.unscaledTime;
  reading=false;scroll=Vector2.zero;zoom=1;angle=0;pan=Vector2.zero;
  AmbientSound130.Play(AmbientSound130.Cue.Paper,AmbientSound130.Bus.Interface,default,.21f);
 }
 string NameOf(int index){
  if(tab==1&&index>=FirstCross)return Lex.Key("Desk15.title"+(index-FirstCross));
  if(tab==3)return Objectives1201.ResidentName(index);
  if(tab==2)return index<investigation.Length?investigation.Title(index):Lex.Scene(OptionalArchive68.Current.titles[index-investigation.Length]);
  return index==8?Lex.Key("Narrative.56"):Narrative121.Chapters[index];
 }
 static void Fill(Rect r,Color c){
  var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;
 }
 static GUIStyle Pen(int pt,Color c,TextAnchor anchor=TextAnchor.MiddleLeft,bool strong=false){
  var style=new GUIStyle(Lex.Style(GUI.skin.label)){font=Folio176.Type,
   fontSize=pt,alignment=anchor,fontStyle=strong?FontStyle.Bold:FontStyle.Normal,
   wordWrap=true,padding=new RectOffset(1,1,1,1),margin=new RectOffset(0,0,2,4)
  };
  style.normal.textColor=style.hover.textColor=style.active.textColor=style.focused.textColor=c;
  return style;
 }
 internal static bool TabButton(Rect r,string label,bool chosen=false,bool warm=false){
  bool hover=r.Contains(Event.current.mousePosition);
  var bg=chosen?Folio176.Tea:hover?new Color(.95f,.86f,.68f):warm?new Color(.72f,.583f,.389f):new Color(.76f,.639f,.433f);
  Fill(new Rect(r.x+1,r.y+3,r.width,r.height),new Color(.11f,.06f,.02f,.56f));
  Fill(new Rect(r.x+3,r.y,r.width-6,r.height),bg);
  Fill(new Rect(r.x,r.y+3,r.width,r.height-6),bg);
  if(chosen||hover)Fill(new Rect(r.x+10,r.yMax-4,r.width-20,chosen?3:1),umber);
  var style=Pen(TextPt(16),soot,TextAnchor.MiddleCenter,true);
  var text=Lex.Show(label);
  while(style.fontSize>11&&style.CalcHeight(new GUIContent(text),r.width-6)>r.height-4)style.fontSize--;
  GUI.Label(new Rect(r.x+3,r.y+1,r.width-6,r.height-3),text,style);
  return GUI.Button(r,GUIContent.none,GUIStyle.none);
 }
 internal static bool Stamp(string label,float width=0){
  var r=width>0?GUILayoutUtility.GetRect(width,TextPt(31),GUILayout.Width(width)):GUILayoutUtility.GetRect(20,TextPt(38),GUILayout.ExpandWidth(true));
  return TabButton(r,label,false,true);
 }
 static void Leaf(Rect r,bool left){
  for(int i=4;i>0;i--)Fill(new Rect(r.x+(left?-i:i),r.y+i*1.8f,r.width,r.height),i%2==0?Folio176.Wood:Folio176.Tea);
  Folio176.Paper(r,left);
  for(int j=0;j<12;j++)Fill(new(left?r.xMax-3*j-3:r.x+j*3,r.y+4,3,r.height-8),
   new Color(.18f,.071f,.036f,(12-j)*.016f));
 }
 static void Bind(float seam,float y,float h){
  Fill(new Rect(seam-2,y,4,h),new Color(.26f,.124f,.058f));
  for(float v=y+12;v<y+h-7;v+=27){
   Fill(new Rect(seam-3,v,6,4),soot);
   Fill(new Rect(seam-1,v+1,2,16),new Color(.67f,.48f,.25f));
  }
 }
 void Index(Rect r){
  GUI.BeginGroup(r);
  var clip=new Rect(0,0,r.width,r.height);
  var pen=Pen(TextPt(16),soot);
  float total=0;
  int readMask=Campaign163.GetInt(Marked);
  string Caption(int id){
   if(tab==1&&id>=FirstCross)return NameOf(id)+"   /   "+CaseStatus(id-FirstCross);
   if(tab!=3||!CampaignDirector174.Asked(id))return NameOf(id);
   string state=CampaignDirector174.Returned(id)?"Polish.closed":CampaignDirector174.Ready(id,investigation)?"Dir.tell":"Polish.open";
   return NameOf(id)+"  /  "+Lex.Key(state);
  }
  var spans=new float[rows.Count];
  for(int i=0;i<rows.Count;i++){
   spans[i]=Mathf.Max(37,Mathf.Ceil(pen.CalcHeight(Lex.Content(Caption(rows[i])),r.width-57)+9));
   if(reveal&&i==cursor){
    if(browse.y>total)browse.y=total;
    if(browse.y<total+spans[i]-r.height)browse.y=total+spans[i]-r.height;
   }
   total+=spans[i];
  }
  reveal=false;
  browse=GUI.BeginScrollView(clip,browse,new Rect(0,0,r.width-5,Mathf.Max(total,r.height)),false,false,GUIStyle.none,GUIStyle.none);
  float at=0;
  for(int i=0;i<rows.Count;i++){
   var row=new Rect(0,at,r.width-7,spans[i]-2);at+=spans[i];
   var hot=i==cursor;
   if(hot)Fill(row,new Color(.308f,.213f,.126f,.89f));
   if(tab==3&&rows[i]==CampaignDirector174.Following)
    Fill(new Rect(row.xMax-7,row.y+4,6,row.height-8),hot?straw:pine);
   else if(tab==2&&rows[i]<16&&(readMask&(1<<rows[i]))==0)
    Fill(new Rect(row.xMax-6,row.y+4,5,row.height-8),hot?straw:umber);
   else if(row.Contains(Event.current.mousePosition))Fill(row,new Color(.56f,.334f,.1f,.21f));
   Fill(new Rect(1,row.yMax,row.width-2,1),new Color(.254f,.142f,.053f,.22f));
   GUI.Label(new Rect(6,row.y,29,row.height),tab==1&&rows[i]>=FirstCross?"?":(tab==2&&rows[i]<16?Chapter(rows[i]):tab==1?rows[i]+1:i+1).ToString("00"),Pen(TextPt(13),hot?straw:umber,TextAnchor.MiddleCenter,true));
   Lex.Label(new Rect(43,row.y,row.width-51,row.height),Caption(rows[i]),hot?Pen(TextPt(16),tea):pen);
   if(GUI.Button(row,GUIContent.none,GUIStyle.none)){Choose(rows[i]);GUIUtility.ExitGUI();}
  }
  GUI.EndScrollView();
  if(total>r.height)Fill(new Rect(r.width-4,r.height*browse.y/total,3,r.height*r.height/total),umber);
  GUI.EndGroup();
 }
 bool reveal;
 void Rotate(){angle=Mathf.Repeat(angle+90,360);pan=Vector2.zero;}
 void Zoom(){
  zoom=zoom>=1.99f?1:zoom+.5f;if(zoom==1)pan=Vector2.zero;
  if(tab==Photos&&photos)photos.Examine(zoom);
 }
 void Inspect(Rect box,Texture2D art){
  if(!art)return;
  var pad=new Rect(box.x,box.y,box.width,box.height-37);
  Fill(pad,new Color(.228f,.152f,.095f,.15f));
  var ev=Event.current;
  if(pad.Contains(ev.mousePosition)){
   if(ev.type==EventType.ScrollWheel){zoom=Mathf.Clamp(zoom-ev.delta.y*.128f,.72f,2.5f);ev.Use();}
   if(ev.type==EventType.MouseDrag){
    if(ev.button==0&&zoom>1)pan+=ev.delta;
    else angle+=ev.delta.x*1.1f;
    ev.Use();
   }
  }
  GUI.BeginGroup(pad);
  Vector2 p=pad.size*.5f;
  var old=GUI.matrix;
  float ratio=(float)art.width/art.height;
  float rad=(angle-2)*Mathf.Deg2Rad;
  float c=Mathf.Abs(Mathf.Cos(rad)),s=Mathf.Abs(Mathf.Sin(rad));
  float height=Mathf.Min((pad.height-15)/(c+ratio*s),(pad.width-15)/(ratio*c+s))*zoom;
  float dx=Mathf.Max(0,(height*(ratio*c+s)-pad.width+12)*.5f);
  float dy=Mathf.Max(0,(height*(c+ratio*s)-pad.height+12)*.5f);
  pan.x=Mathf.Clamp(pan.x,-dx,dx);pan.y=Mathf.Clamp(pan.y,-dy,dy);
  p+=pan;
  GUIUtility.RotateAroundPivot(angle-2,p);
  var img=new Rect(p.x-height*ratio/2,p.y-height/2,height*ratio,height);
  Fill(new(img.x+3,img.y+5,img.width,img.height),new Color(.094f,.043f,.016f,.48f));
  GUI.DrawTexture(img,art);
  if(zoom<=1)Folio176.Pin(img);
  GUI.matrix=old;GUI.EndGroup();
  float w=(box.width-5)/2;
  if(TabButton(new(box.x,box.yMax-33,w,32),Label(Cmd.Use)+"  "+Lex.T("Desk.zoom")+"  "+Mathf.RoundToInt(100*zoom)+"%"))Zoom();
  string turn=tab==Photos&&photos&&photos.CanSwap?"":Label(Cmd.Tune)+"  ";
  if(TabButton(new(box.x+w+5,box.yMax-33,w,32),turn+Lex.T("Desk.turn")))Rotate();
 }
 // The clinic sketch is a clue, not a live game clock. Only the imprinted
 // hand runs backward. Keep the tick marks still and respect reduced motion.
 void DrawWatch(){
  var sheet=GUILayoutUtility.GetRect(94,100,GUILayout.ExpandWidth(true));
  if(Event.current.type!=EventType.Repaint)return;
  Vector2 center=sheet.center;
  var old=GUI.matrix;
  try{
   void Stroke(float angle,float start,float length,float width,Color tone){
    GUI.matrix=old;
    GUIUtility.RotateAroundPivot(angle,center);
    Fill(new(center.x-width*.5f,center.y-start-length,width,length),tone);
   }
   for(int n=0;n<60;n++)Stroke(n*6,36,n%5==0?8:3,n%5==0?2:1,umber);
   Stroke(30,0,20,3,soot);Stroke(270,0,30,2,soot);
   float beat=Reduced?0:Mathf.Min(5,Mathf.Floor(Mathf.Max(0,Time.unscaledTime-turnAt-1.7f)));
   Stroke(270-beat*6,0,35,1.6f,new(.48f,.08f,.025f,.78f));
   Stroke(270,34,12,2,new(.47f,.06f,.012f,.8f));
  }finally{GUI.matrix=old;}
 }
 void Notes(Rect r,GUIStyle ink,GUIStyle heading,GUIStyle small){
  GUILayout.BeginArea(r);
  scroll=GUILayout.BeginScrollView(scroll,false,false,GUIStyle.none,GUIStyle.none);
  GUILayout.BeginVertical(GUILayout.Width(r.width-10));
  float h=r.height;
  if(tab==Photos){
   if(photos){
    photos.DrawAlbum(ink,heading,small,r.width-10,h);
    if(photos.HasPrint){
     GUILayout.BeginHorizontal();
     bool magnify=Stamp(Label(Cmd.Use)+"  "+Lex.Key("Desk.zoom")+"   ×"+zoom.ToString("0.0"));
     if(photos.CanCompare)GUILayout.Space(9);
     bool compare=photos.CanCompare&&Stamp(Label(Cmd.Camera)+"  "+Lex.Key("Trail.compare"));
     GUILayout.EndHorizontal();
     if(magnify){Zoom();GUIUtility.ExitGUI();}
     if(compare){photos.Compare();GUIUtility.ExitGUI();}
    }
   }
  }else if(tab==Field){
   Lex.Line(Lex.Key("Notebook.24"),heading);
   if((Campaign163.GetInt("colares.fieldarchive134",0)|Campaign163.GetInt("Colares.Forest1174",0)|Campaign163.GetInt("Colares.Abandoned1192",0))==0)
    Lex.Line(Lex.Key("Notebook.25"),ink);
   if(field)field.DrawNotes(heading,ink);
   if(forest)forest.DrawNotes(heading,ink);
   if(abandoned)abandoned.DrawNotes(heading,ink);
   if((Campaign163.GetInt("colares.fieldarchive134",0)&1)!=0&&Objectives1201.Annotated(0))
    Lex.Line(Lex.Key("Notebook.26"),ink);
   if((Campaign163.GetInt("Colares.Forest1174",0)&1)!=0&&investigation.Has(1))
    Lex.Line(Lex.Key("Notebook.27"),ink);
  }else if(tab==4){
   if(!Menu16.FreeExploration){
    var sequence=cinematic;
    if(sequence){
     for(int i=Mathf.Min(8,sequence.NextFilm-1);i>0;i--){
      if(!CampaignDirector174.ReadyToWrite(i,investigation))continue;
      Lex.Line(Narrative121.Chapters[i-1],heading);
      Lex.Line(CampaignDirector174.Note(i),ink);
      if(StoryEvents1211.Found(i-1))Lex.Line(Lex.Key("Trail.result"+(i-1)),small);
      GUILayout.Space(9);
     }
    }
   }
   TideCase160.Draw(heading,ink,small);
   Lex.Line(Lex.Key("Notebook.28"),ink);
   int seen=Campaign163.GetInt(Phenomena12.SeenKey,0);
   int entries=Campaign163.GetInt(AnomalyDirector.Key,0);
   int second=Campaign163.GetInt(AnomalyDirector.SecondPage);
    if(field)field.Leads(entries,small);
   for(int i=0;i<AnomalyDirector.Catalog.Length;i++)
    if(AnomalyDirector.Recorded(i,entries,second))Lex.Line("— "+AnomalyDirector.Catalog[i].note,ink);
   if(entries==0&&second==0&&seen==0&&StoryEvents1211.Recorded==0)Lex.Line(Lex.Key("Notebook.29"),ink);
   for(int i=0;i<Phenomena12.Notes.Length;i++)
    if((seen&(1<<i))!=0)Lex.Line(Phenomena12.Notes[i],ink);
   if((seen&32)!=0)Lex.Line(Lex.Key("Notebook.30"),ink);
   else if((Campaign163.GetInt("Colares.Interviews1201",0)&2)!=0)
    Lex.Line(Lex.Key("Notebook.31"),ink);
   GUILayout.Space(14);
   if((seen&64)!=0)Lex.Line(Lex.Key("Notebook.32"),ink);
   else if(investigation.Has(1)||(Campaign163.GetInt("Colares.Interviews1201",0)&1)!=0)
    Lex.Line(Lex.Key("Notebook.33")+Label(Cmd.Use)+"]",ink);
   if(!Narrative121.Filed)Lex.Line(investigation.NextStep(),ink);
   GUILayout.Space(14);
   Lex.Line(Lex.Key("Flow.cross"),ink);
   for(int pair=0;pair<Investigation11.CrossChecks.Length;pair++){
    int a=investigation.PairMember(pair,0),b=investigation.PairMember(pair,1);
    if(!investigation.Has(a)&&!investigation.Has(b))continue;
    if(investigation.Has(a)&&investigation.Has(b)){
     Lex.Line(investigation.Title(a)+"  /  "+investigation.Title(b),ink);
     Lex.Line(Investigation11.CrossChecks[pair],ink);
    }else Lex.Line(investigation.Place(investigation.Has(a)?b:a),small);
    GUILayout.Space(10);
   }
  }else if(tab==2){
   int doc=entry;
   if(doc>=0&&doc<investigation.Length){
    Lex.Line(Lex.Key("Notebook.40")+investigation.Place(doc),small);
    Lex.Document(investigation.Text(doc),ink);
    if(doc==0||doc==4||doc==5||doc==10||doc==12)
     Lex.Document(Lex.Key("Thread.margin"+doc),small);
    if(doc==8){
     GUILayout.Space(12);
     Lex.Document(Lex.Key("Thread.old"),ink);
     DrawWatch();
    }
    if(doc==5&&Campaign163.GetInt("Colares.Afterimage12")!=0)
     Lex.Line(Lex.Key("Thread.trace"),small);
   }else if(doc>=investigation.Length){
    var archive=OptionalArchive68.Current;
    int id=doc-investigation.Length;
    var pos=archive.documents[id].position;
    Lex.Line(Lex.Key("Notebook.40")+Locations1213.District(pos),small);
    Lex.Document(archive.notes[id],ink);
    OptionalArchive68.Marginalia(id,small,ink);
   }
   GUILayout.Space(14);
   if(!Narrative121.Filed)Lex.Line(investigation.NextStep(),small);
   if(investigation.Total==0)Lex.Line(Lex.Key("Dir.motive"),ink);
  }else if(tab==3){
   int interviews=Campaign163.GetInt("Colares.Interviews1201",0);
   Narrative121.Margin(entry,small,ink);
   VillageDialogue10.PersonalNotes(entry,ink,small);
   CampaignDirector174.DrawCase(entry,investigation,small,ink);
   if(CampaignDirector174.CasePhoto(entry)>=0&&photos&&Stamp(Label(Cmd.Camera)+"  "+tabsText[Photos])){
    OpenCasePhoto();GUIUtility.ExitGUI();
   }
   CampaignDirector174.PrivateNotes(entry,small,ink);
   int follow=ForWitness(entry);
   if(follow>=0&&Mark(Findings,follow)){
    Lex.Line(Lex.Key("Desk15.q"+follow),small);
    if(Mark(Replies,follow))Lex.Line("“"+Lex.Key("Desk15.a"+follow)+"”",ink);
   }
   if(VillageDialogue10.InConfidence(entry)){
    Lex.Line(Lex.Key("Thread.safe"),small);
    Lex.Line(Lex.Key("Thread.trust"+entry),ink);
   }
   if(interviews==0&&(VillageDialogue10.NeighborsVisited()&(1<<entry))==0&&(follow<0||!Mark(Replies,follow))&&!VillageDialogue10.InConfidence(entry)&&Campaign163.GetInt("Colares.Requests179")==0)Lex.Line(Lex.Key("Notebook.41"),ink);
   foreach(var person in VillageResident10.ActiveResidents){
    int id=Objectives1201.ResidentIndex(person.residentName);
    if(id!=entry||id<0||(interviews&(1<<id))==0)continue;
    Lex.Line(person.residentName+"   /   "+Lex.Scene(person.trade),heading);
    Lex.Line(person.address,small);
    Lex.Line(person.testimony,ink);
    if(StoryEvents1211.Heard(id)){
     Lex.Line(Lex.Key("Trail.note"),small);
     Lex.Line("“"+Lex.Key("Trail.voice"+id)+"”",ink);
    }
    if(Narrative121.Corrected(id)){
     Lex.Line(Lex.Key("Copy.note"),small);
     Lex.Line("“"+Narrative121.Correction(id)+"”",ink);
    }
    if(id<Objectives1201.Margins.Length){
     var edge=Objectives1201.Margins[id];
     if(Objectives1201.Annotated(id)){
      Lex.Line(Lex.Key("Notebook.42")+edge.prompt,small);
      Lex.Line("“"+edge.answer+"”",ink);
     }else if(edge.Available(investigation,Campaign163.GetInt(AnomalyDirector.Key,0))){
      Lex.Line(Lex.Key("Notebook.43")+edge.prompt,small);
     }
    }
    if(id==0&&(Campaign163.GetInt(Phenomena12.SeenKey,0)&1)!=0)
     Lex.Line(Lex.Key("Notebook.44"),ink);
    if(id==1&&(Campaign163.GetInt(Phenomena12.SeenKey,0)&32)!=0)
     Lex.Line(Lex.Key("Notebook.45"),ink);
    GUILayout.Space(10);
   }
  }else if(Case>=0)Sources(Case,ink,heading,small);
  else if(entry==8)Narrative121.ReadCopy(heading,ink,small);
  else if(entry>=0){
   Lex.Line(categories[entry],small);
   if(tab==1)StoryEvents1211.FieldNotes(entry,ink,small);
   Lex.Line(tab==1?alternatives[entry]:Narrative121.Reflection17(entry),ink);
   GUILayout.Space(17);Lex.Line(Narrative121.Questions[entry],ink);
  }
  GUILayout.Space(8);GUILayout.EndVertical();
  float total=GUILayoutUtility.GetLastRect().height;
  GUILayout.EndScrollView();
  if(Event.current.type==EventType.Repaint){
   copyOverflow=Mathf.Max(0,total-r.height);
   if(total>r.height)Fill(new Rect(r.width-4,r.height*scroll.y/total,3,r.height*r.height/total),umber);
  }
  GUILayout.EndArea();
 }
 string FieldArt(int id)=>Lex.Key(id<30?"AbandonedInvestigation."+(id-27):"ForestSecrets."+(id-30));
 Texture2D Picture(int id)=>id==5?investigation.horizonPrint:Press170.Library?Press170.Library.Print(id):null;
 void OnGUI(){
  if(!open||!investigation)return;
  if(sketch&&map){map.DrawMap();return;}
  var depth=GUI.depth;GUI.depth=-8000;
  var saved=GUI.color;GUI.color=Color.white;
  float w=Mathf.Min(Mathf.Min(1550,Screen.height*1.59f),Screen.width-104),h=Mathf.Min(916,Screen.height-124);
  float x=Mathf.Floor((Screen.width-w)*.5f),y=Mathf.Floor((Screen.height-h)*.5f)+13;
  float show=Reduced?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-openAt)*5.3f);
  float flip=Reduced?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-turnAt)*5);
  y+=Mathf.Round((1-show)*17);
  bool split=w<875;
  if(split){h-=16;y+=16;}
  Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.016f,.024f,.021f,.69f));
  Fill(new(x-10,y-13,w+26,h+31),new Color(.024f,.015f,.013f,.78f));
  if(Folio176.Cover)GUI.DrawTexture(new Rect(x-41,y-54,w+82,h+98),Folio176.Cover);
  Fill(new(x+w+34,y+h*.44f,51,h*.119f),Folio176.Wood);
  Fill(new(x+w+39,y+h*.45f,42,2),new Color(.63f,.44f,.251f));
  Fill(new(x-8,y-5,w+16,h+15),new Color(.339f,.195f,.108f));
  float seam=x+Mathf.Round(w*.46f);
  Leaf(new(x,y,seam-x,h),true);Leaf(new(seam,y,x+w-seam,h),false);
  Bind(seam,y,h);
  for(int i=0;i<7;i++){
   int count=split?i<4?4:3:7;
   float a=Mathf.Floor(w/count);
   int row=split&&i<4?2:1;float ht=split?27:35;
   if(TabButton(new Rect(x+(split&&i>=4?i-4:i)*a+4,y-ht*row+(i==tab?0:4),a-7,ht+(i==tab?4:-4)),tabsText[i],i==tab)){
    Section(i);GUIUtility.ExitGUI();
   }
  }
  var ink=Pen(TextPt(17),soot);var small=Pen(TextPt(14),umber);
  var heading=Pen(TextPt(21),soot,TextAnchor.MiddleLeft,true);
  var script=Pen(TextPt(17),Folio176.Wood);script.font=Folio176.Script;
  var left=new Rect(x+32,y+12,seam-x-57,h-25);
  var right=new Rect(seam+36,y+12,w+x-seam-60,h-25);
  Lex.Label(new(left.x,left.y,left.width,34),Lex.Key("Notebook.22"),heading);
  Lex.Label(new(left.x,left.y+35,left.width,48),Lex.Key("Notebook.23"),small);
  Fill(new(left.x,left.y+87,left.width,2),umber);
  var area=new Rect(left.x,left.y+99,left.width,left.height-144);
  var body=new Rect(right.x,right.y+55,right.width,right.height-103);
  Lex.Label(new(right.x,right.y,right.width-108,49),entry>=0?NameOf(entry):tabsText[tab],heading);
  string leaf=rows.Count>0?(cursor+1).ToString("00")+" / "+rows.Count.ToString("00"):(tab+1).ToString("00")+" / 07";
  Lex.Label(new(right.xMax-106,right.y,106,47),leaf,Pen(TextPt(16),umber,TextAnchor.MiddleRight,true));
  Fill(new(right.x,right.y+50,right.width,2),pine);
  if(rows.Count>0){
   if(tab==2&&entry>=0){
    var ps=Pen(TextPt(14),umber,TextAnchor.MiddleLeft,true);
    string legend=(entry<16?Lex.Key("Narrative.55")+Chapter(entry).ToString("00")+"    ·    ":"")+Label(Cmd.Camera)+"  "+Lex.T("Chart.read");
    Lex.Label(new(area.x,area.y,area.width,33),legend,ps);
    area.y+=36;area.height-=36;
   }
   if(Case>=0&&area.height>348){
    float list=Mathf.Min(area.height*.63f,Mathf.Max(170,rows.Count*TextPt(39)));
    Index(new(area.x,area.y,area.width,list));
    Exhibits(new(area.x,area.y+list+12,area.width,area.height-list-12),small);
   }else Index(area);
  }
  else if(tab==Photos&&photos&&photos.HasPrint)photos.LeftPrint(area,heading,small,zoom);
  else if(tab==Field&&loose.Count>0){
   int id=loose[fieldIndex];
   if(TabButton(new(area.x,area.y,33,34),"<")){fieldIndex=(fieldIndex+loose.Count-1)%loose.Count;Turn();}
   if(TabButton(new(area.xMax-33,area.y,33,34),">")){fieldIndex=(fieldIndex+1)%loose.Count;Turn();}
   Lex.Label(new(area.x+36,area.y,area.width-72,46),FieldArt(id),small);
   Inspect(new(area.x,area.y+50,area.width,area.height-50),Picture(id));
  }else{
   var sheet=Picture(tab==Photos&&investigation.Has(5)?5:investigation.Latest);
   if(!sheet&&investigation.Has(5))sheet=Picture(5);
   if(sheet){
    Inspect(new(area.x,area.y,area.width,area.height*.62f),sheet);
    float used=area.height*.62f+8;area.y+=used;area.height-=used;
   }
   if(tab==Photos&&investigation.Has(5))Lex.Label(area,investigation.Text(5),ink);
   else Lex.Label(area,investigation.Reflection(),script);
  }
  if(TabButton(new(left.x,left.yMax-33,left.width,33),Label(Cmd.Map)+"   /   "+Lex.T("Controls.9"),false,true)&&map){map.ResetChart();sketch=true;}
  if(!reading&&tab==2&&entry>=0&&Picture(entry)){
   float art=Mathf.Clamp(body.height*(selected==entry?.61f:.49f),92,312);
   Inspect(new(body.x,body.y+3,body.width,art),Picture(entry));
   body.y+=art+8;body.height-=art+8;
  }
  if(reading)ink.fontSize=TextPt(21);
  if(tab==Photos&&photos&&photos.TwoPrints)photos.RightPrint(body,heading,ink,zoom);
  else Notes(body,ink,heading,small);
  Fill(new(right.x,right.yMax-44,right.width,1),umber);
  Lex.Label(new(right.x,right.yMax-42,right.width,43),Label(Cmd.Close)+Lex.Key("Notebook.46")+Label(Cmd.Previous)+" "+Label(Cmd.Next)+Lex.Key("Notebook.47")+
   Label(Cmd.Up)+" "+Label(Cmd.Down)+"   "+(tab==Photos?Lex.Key("Notebook.48"):rows.Count>0?Lex.Key("Notebook.49")+Label(Cmd.Confirm)+Lex.Key("Notebook.50"):Lex.Key("Notebook.51")),small);
  if(flip<1){
   float curl=Mathf.Sin(flip*Mathf.PI);
   float edge=seam+(1-flip)*(x+w-seam);
   Fill(new(edge-19*curl,y,31*curl,h),new Color(.23f,.122f,.057f,.18f*curl));
   Fill(new(edge-6*curl,y,8*curl,h),new Color(1,.905f,.685f,.74f*curl));
  }
  if(show<1&&Folio176.Cover)GUI.DrawTexture(new(x-25,y-9,(w+52)*(1-show),h+34),Folio176.Cover);
  GUI.color=saved;GUI.depth=depth;
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install(){if(FindAnyObjectByType<FoundationPlayer>()&&!FindAnyObjectByType<Notebook107>())new GameObject("RC107 Field notebook").AddComponent<Notebook107>();}
}
}
