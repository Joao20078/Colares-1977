using UnityEngine;
using static Colares.Controls159;
using System.Collections.Generic;
namespace Colares {
public sealed class Notebook107:MonoBehaviour {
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
   for(int i=0;i<investigation.Length;i++)if(investigation.Has(i))rows.Add(i);
   var archive=OptionalArchive68.Current;
   if(archive)for(int i=0;i<archive.documents.Length;i++)if(archive.Has(i))rows.Add(investigation.Length+i);
  }
  if(tab==0&&Narrative121.Filed)rows.Add(8);
  if(tab<2)for(int i=0;i<8;i++)if((mask&(1<<i))!=0)rows.Add(i);
 }
 void Choose(int id){
  cursor=rows.IndexOf(id);
  selected=selected==id?-1:id;
  scroll.y=Mathf.Max(0,cursor*38-40);
 }
 void Row(int id,string text){
  bool current=cursor>=0&&cursor<rows.Count&&rows[cursor]==id;
  var style=new GUIStyle(GUI.skin.button){wordWrap=true,fontSize=TextPt(15),alignment=TextAnchor.MiddleLeft,padding=new RectOffset(14,6,3,3)};
  var tint=GUI.backgroundColor;
  GUI.backgroundColor=current?new Color(.53f,.28f,.105f):new Color(.38f,.35f,.26f);
  if(Lex.Button((current?"›   ":"    ")+text,style,GUILayout.MinHeight(36)))Choose(id);
  GUI.backgroundColor=tint;
 }
 public static bool FieldPage=>instance&&instance.tab==Field;
 void Start(){
  instance=this;
  cinematic=FindAnyObjectByType<Cinematic15>();investigation=FindAnyObjectByType<Investigation11>();
  photos=FindAnyObjectByType<PhotoArchive45>();
  field=FindAnyObjectByType<FieldArchive134>();forest=FindAnyObjectByType<ForestSecrets1174>();
  abandoned=FindAnyObjectByType<AbandonedInvestigation1192>();
  if(investigation&&!GetComponent<Arrival159>())gameObject.AddComponent<Arrival159>();
 }
 void Update(){
  if(!investigation||Time.timeScale<=0||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||(cinematic&&cinematic.Playing)||Inventory1202.IsOpen||Locations1213.IsOpen){Close();return;}
  if(!open){
   if(Tap(Cmd.Book)&&!InteractionFocus120.Blocked()&&InteractionFocus120.View())Open(Narrative121.Filed?0:2);
   return;
  }
  if(Tap(Cmd.Book)||Tap(Cmd.Close)){Close();return;}
  int dir=Tap(Cmd.Next)?1:Tap(Cmd.Previous)?-1:0;
  if(dir!=0)Section((tab+dir+tabsText.Length)%tabsText.Length);
  int step=Tap(Cmd.Down)?1:Tap(Cmd.Up)?-1:0;
  if(tab==4&&TideCase160.CanCompare&&(Tap(Cmd.Use)||Tap(Cmd.Confirm))){
   TideCase160.Compare();scroll.y=0;return;
  }
  if(tab==Photos&&photos&&step!=0)photos.Flip(step);
  else if(tab==0&&selected==8&&((step>0&&scroll.y+.5f<copyOverflow)||(step<0&&scroll.y>0))){
   // Finish reading the long edition with the same keys used for the list.
   scroll.y=Mathf.Clamp(scroll.y+step*94,0,copyOverflow);
  }
  else if(rows.Count>0){
   if(step!=0){
    cursor=(cursor+step+rows.Count)%rows.Count;
    selected=-1;scroll.y=Mathf.Max(0,cursor*38-110);
   }
   if(Tap(Cmd.Confirm)||Tap(Cmd.Use))Choose(rows[cursor]);
  }
  else if(step!=0)scroll.y=Mathf.Max(0,scroll.y+step*80);
 }
 void Section(int index){
  if(photos&&(tab==Photos||index==Photos))photos.Album(index==Photos);
  tab=index;copyOverflow=0;selected=tab==0&&Narrative121.Filed?8:-1;scroll=Vector2.zero;IndexRows();
 }
 void Open(int section){
  if(!open){previousLock=Cursor.lockState;previousVisible=Cursor.visible;}
  open=IsOpen=true;
  mask=0;for(int i=0;i<8;i++)if(investigation.Total>=i*2)mask|=1<<i;
  Section(section);
  AmbientSound130.Play(AmbientSound130.Cue.Paper,AmbientSound130.Bus.Interface);
  Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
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
  open=IsOpen=false;ClosedFrame=Time.frameCount;
  if(Time.timeScale>0){Cursor.lockState=previousLock;Cursor.visible=previousVisible;}
 }
 void OnDisable(){Close();}
 void OnGUI(){
  if(!open||!investigation)return;
  float w=Mathf.Min(1030,Screen.width-32),h=Mathf.Min(572,Screen.height-32);
  var rect=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);
  var old=GUI.color;int depth=GUI.depth;GUI.depth=-8000;
  void Sheet(Rect r,Color color){GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);}
  Sheet(new Rect(0,0,Screen.width,Screen.height),new Color(.015f,.024f,.023f,.55f));
  Sheet(new Rect(rect.x-10,rect.y-7,w+18,h+17),new Color(.21f,.115f,.077f));
  Sheet(new Rect(rect.x-4,rect.y-2,w+7,h+6),new Color(.55f,.41f,.233f));
  GUI.color=new Color(.856f,.78f,.591f,1);
  GUI.DrawTexture(rect,Texture2D.whiteTexture);
  Sheet(new Rect(rect.x+33,rect.y,1,h),new Color(.57f,.24f,.15f,.68f));
  for(int y=22;y<h;y+=34)Sheet(new Rect(rect.x+8,rect.y+y,12,5),new Color(.22f,.16f,.108f));
  for(int y=119;y<h-34;y+=25)Sheet(new Rect(rect.x+35,rect.y+y,w-46,1),new Color(.29f,.3f,.225f,.15f));
  GUI.color=old;
  var ink=new GUIStyle(Lex.Style(GUI.skin.label)){fontSize=TextPt(16),wordWrap=true};
  ink.normal.textColor=ink.hover.textColor=ink.active.textColor=new Color(.12f,.119f,.084f);
  var heading=new GUIStyle(ink){fontSize=TextPt(21),fontStyle=FontStyle.Bold};
  var small=new GUIStyle(ink){fontSize=TextPt(14)};
  small.normal.textColor=small.hover.textColor=small.active.textColor=new Color(.39f,.15f,.074f);
  GUILayout.BeginArea(new Rect(rect.x+46,rect.y+14,w-63,h-26));
  Lex.Line(Lex.T("Notebook.22")+"    /    "+investigation.Total+" / "+investigation.Length,heading);
  Lex.Line(Lex.Key("Notebook.23"),small);
  GUILayout.Space(5);
  var tabs=new GUIStyle(GUI.skin.button){fontSize=Mathf.Min(TextPt(15),Mathf.Max(10,(int)(w/51))),fontStyle=FontStyle.Bold};
  tabs.normal.textColor=tabs.active.textColor=Color.white;
  tabs.onNormal.textColor=tabs.onHover.textColor=new Color(1,.84f,.43f);
  var tint=GUI.backgroundColor;
  GUI.backgroundColor=new Color(.48f,.38f,.27f);
  int section=tab;
  if(w>=800)section=Lex.Tabs(tab,tabsText,tabs,GUILayout.Height(33));
  else{
   int row=Lex.Tabs(tab<4?tab:-1,new[]{Lex.Key("Notebook.14"),Lex.Key("Notebook.15"),Lex.Key("Notebook.16"),Lex.Key("Notebook.17")},tabs,GUILayout.Height(26));
   int other=Lex.Tabs(tab>=4?tab-4:-1,new[]{Lex.Key("Notebook.18"),Lex.Key("Notebook.19"),Lex.Key("Notebook.20")},tabs,GUILayout.Height(26));
   if(row>=0&&row!=tab)section=row;else if(other>=0)section=other+4;
  }
  GUI.backgroundColor=tint;
  if(section!=tab)Section(section);
  GUILayout.Space(9);
  float copyEnd=0;
  scroll=GUILayout.BeginScrollView(scroll);
  if(tab==Photos){
   if(photos)photos.DrawAlbum(ink,h-245-(TextPt(16)-16)*6);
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
   TideCase160.Draw(heading,ink,small);
   Lex.Line(Lex.Key("Notebook.28"),ink);
   int seen=Campaign163.GetInt(Phenomena12.SeenKey,0);
   int entries=Campaign163.GetInt(AnomalyDirector.Key,0);
   int second=Campaign163.GetInt(AnomalyDirector.SecondPage);
    if(field)field.Leads(entries,small);
   for(int i=0;i<AnomalyDirector.Catalog.Length;i++)
    if(AnomalyDirector.Recorded(i,entries,second))Lex.Line("— "+AnomalyDirector.Catalog[i].note,ink);
   if(entries==0&&second==0&&seen==0)Lex.Line(Lex.Key("Notebook.29"),ink);
   for(int i=0;i<Phenomena12.Notes.Length;i++)
    if((seen&(1<<i))!=0)Lex.Line(Phenomena12.Notes[i],ink);
   if((seen&32)!=0)Lex.Line(Lex.Key("Notebook.30"),ink);
   else if((Campaign163.GetInt("Colares.Interviews1201",0)&2)!=0)
    Lex.Line(Lex.Key("Notebook.31"),ink);
   GUILayout.Space(14);
   if((seen&64)!=0)Lex.Line(Lex.Key("Notebook.32"),ink);
   else if(investigation.Has(1)||(Campaign163.GetInt("Colares.Interviews1201",0)&1)!=0)
    Lex.Line(Lex.Key("Notebook.33")+Label(Cmd.Use)+"]",ink);
   Lex.Line(Lex.Key("Investigation.10")+investigation.Lead(),ink);
   GUILayout.Space(14);
   Lex.Line(Lex.Key("Notebook.35"),ink);
   for(int pair=0;pair<Investigation11.CrossChecks.Length;pair++){
    int a=investigation.PairMember(pair,0),b=investigation.PairMember(pair,1);
    if(!investigation.Has(a)&&!investigation.Has(b))continue;
    if(investigation.Has(a)&&investigation.Has(b)){
     Lex.Line(investigation.Title(a)+"  /  "+investigation.Title(b),ink);
     Lex.Line(Investigation11.CrossChecks[pair],ink);
    }else Lex.Line(Lex.Key("Notebook.36")+investigation.Place(investigation.Has(a)?b:a),ink);
    GUILayout.Space(10);
   }
  }else if(tab==2){
   if(TideCase160.Started)
    Lex.Line(Lex.Key("Notebook.37")+Label(Cmd.Next)+" "+Label(Cmd.Next),small);
   int missing=investigation.Suggestion();
   for(int pair=0;pair<Narrative121.Tasks.Length&&missing>=0;pair++){
    if(investigation.PairMember(pair,0)!=missing&&investigation.PairMember(pair,1)!=missing)continue;
    Lex.Line(Narrative121.Questions[pair],ink);
    break;
   }
   Lex.Line(Lex.Key("Notebook.38")+investigation.Lead(),ink);
   if(investigation.Total==0)Lex.Line(Lex.Key("Notebook.39"),ink);
   for(int id=0;id<investigation.Length;id++){
    if(!investigation.Has(id))continue;
    Row(id,investigation.Title(id));
    if(selected!=id)continue;
    if(id==5&&investigation.horizonPrint)GUILayout.Label(investigation.horizonPrint,GUILayout.Width(288),GUILayout.Height(180));
    Lex.Line(Lex.Key("Notebook.40")+investigation.Place(id),ink);
    Lex.Document(investigation.Text(id),ink);
    GUILayout.Space(12);
   }
   var archive=OptionalArchive68.Current;
   if(archive)for(int i=0;i<archive.documents.Length;i++){
    if(!archive.Has(i))continue;
    int entry=investigation.Length+i;
    Row(entry,Lex.Scene(archive.titles[i]));
    if(selected==entry)Lex.Document(archive.notes[i],ink);
   }
  }else if(tab==3){
   int interviews=Campaign163.GetInt("Colares.Interviews1201",0);
   if(interviews==0)Lex.Line(Lex.Key("Notebook.41"),ink);
   foreach(var person in VillageResident10.ActiveResidents){
    int id=Objectives1201.ResidentIndex(person.residentName);
    if(id<0||(interviews&(1<<id))==0)continue;
    Lex.Line(person.residentName+"   /   "+Lex.Scene(person.trade),heading);
    Lex.Line(person.address,small);
    Lex.Line(person.testimony,ink);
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
  }else{
   if(tab==0&&Narrative121.Filed){
    Row(8,Lex.Key("Narrative.56"));
    if(selected==8)Narrative121.ReadCopy(heading,ink,small);
   }
   for(int i=0;i<8;i++){
    if((mask&(1<<i))==0)continue;
    Row(i,categories[i]+"  /  "+Narrative121.Chapters[i]);
    if(i==0&&selected==8&&Event.current.type==EventType.Repaint)copyEnd=GUILayoutUtility.GetLastRect().y;
    if(selected!=i)continue;
    Lex.Line(tab==1?alternatives[i]:Narrative121.Reflections[i],ink);
    Lex.Line(Narrative121.Questions[i],ink);
   }
  }
  GUILayout.EndScrollView();
  if(Event.current.type==EventType.Repaint)
   copyOverflow=Mathf.Max(0,copyEnd-GUILayoutUtility.GetLastRect().height);
  Lex.Line(Label(Cmd.Book)+" / "+Label(Cmd.Close)+Lex.Key("Notebook.46")+Label(Cmd.Previous)+" "+Label(Cmd.Next)+Lex.Key("Notebook.47")+Label(Cmd.Up)+" "+Label(Cmd.Down)+"   "+(tab==Photos?Lex.Key("Notebook.48"):rows.Count>0?Lex.Key("Notebook.49")+Label(Cmd.Use)+Lex.Key("Notebook.50"):Lex.Key("Notebook.51")),small);
  GUILayout.EndArea();GUI.depth=depth;
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install(){if(FindAnyObjectByType<FoundationPlayer>()&&!FindAnyObjectByType<Notebook107>())new GameObject("RC107 Field notebook").AddComponent<Notebook107>();}
}
}
