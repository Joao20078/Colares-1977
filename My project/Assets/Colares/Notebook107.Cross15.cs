using UnityEngine;
using static Colares.Controls159;
using Cue=Colares.AmbientSound130.Cue;

namespace Colares {
public sealed partial class Notebook107 {
 // Notebook rows 0..7 remain the chapter notes and 8 is the final copy.
 const int FirstCross=9;
 const string Findings="Colares.Cross15", Replies="Colares.Follow15";
 static readonly int[] papers={6,4,10}, witnesses={0,2,3}, scenes={1,2,5};
 int Case=>tab==1&&entry>=FirstCross?entry-FirstCross:-1;
 static bool Mark(string key,int n)=>(Campaign163.GetInt(key)&(1<<n))!=0;
 // Primary observations unlock a conversation even if Miguel never opens this page.
 // Manual comparisons can still use an interview or an alternate print.
 internal static void Observe(Investigation11 book){
  if(!book||Campaign163.Active<0||Menu16.FreeExploration)return;
  for(int n=0;n<papers.Length;n++)
   if(book.Has(papers[n])&&StoryEvents1211.Found(scenes[n])&&!Mark(Findings,n))MarkOnce(Findings,n);
 }
 static void MarkOnce(string key,int n)=>Campaign163.SetInt(key,Campaign163.GetInt(key)|(1<<n));
 static int ForWitness(int id)=>System.Array.IndexOf(witnesses,id);
 internal static int NewQuestion(int id){
  int n=ForWitness(id);
  return n>=0&&Mark(Findings,n)&&!Mark(Replies,n)?n:-1;
 }
 internal static void ConfirmAnswer(int n){
  if(n>=0&&n<witnesses.Length&&Mark(Findings,n))MarkOnce(Replies,n);
 }
 static string Who(int n)=>Objectives1201.ResidentName(witnesses[n]);
 static string TapeKey(int n)=>"Colares.Tape15."+scenes[n];
 bool Print(int n)=>n==0?StoryEvents1211.Found(3)&&Campaign163.GetInt("Colares.Afterimage12")!=0:
  n==2&&PhotoArchive45.Printed(3);
 static bool Interview(int n)=>StoryEvents1211.Heard(witnesses[n])||Mark("Colares.Private181",witnesses[n]);
 // The chapel inference explicitly refers to the echo heard outside.
 bool CanCross(int n)=>investigation.Has(papers[n])&&(StoryEvents1211.Found(scenes[n])||n!=2&&(Print(n)||Interview(n)));
 // Only the contact print belongs to the notebook. The paper texture
 // belongs to Press170. Do not decode PNGs during IMGUI Layout or Repaint.
 Texture2D pinned;
 int pinnedCase=-1;
 void ClearExhibit(){
  if(pinned)Destroy(pinned);
  pinned=null;pinnedCase=-1;
 }
 void MountExhibit(){
  int n=Case;
  if(pinnedCase==n)return;
  ClearExhibit();
  if(n<0)return;
  pinnedCase=n;
  if(Print(n))pinned=PhotoArchive45.Exhibit(n==0?4:3);
 }
 void Exhibits(Rect r,GUIStyle small){
  int n=Case;
  var paper=investigation.Has(papers[n])?Picture(papers[n]):null;
  var photo=pinned;
  bool stock=!photo&&n==2&&investigation.Has(5);
  if(stock)photo=Picture(5);
  if(!paper&&!photo)return;
  Fill(new(r.x,r.y,r.width,1),umber);
  void Mount(Texture2D tex,float center,float width,float tilt,string title,bool print){
   float h=r.height-55;
   float scale=Mathf.Min(width/tex.width,h/tex.height);
   float w=tex.width*scale;h=tex.height*scale;
   var img=new Rect(center-w*.5f,r.center.y-h*.5f-13,w,h);
   var old=GUI.matrix;
   GUIUtility.RotateAroundPivot(tilt,img.center);
   Fill(new(img.x-2,img.y+1,w+10,h+13),new Color(.12f,.064f,.022f,.38f));
   Fill(new(img.x-5,img.y-5,w+10,h+12),print?tea:Folio176.Tea);
   GUI.DrawTexture(img,tex);
   Folio176.Pin(img);GUI.matrix=old;
   Lex.Label(new(center-width*.52f,r.yMax-36,width*1.04f,36),title,
    Pen(small.fontSize,soot,TextAnchor.MiddleCenter,true));
  }
  bool pair=paper&&photo;
  if(paper)Mount(paper,r.x+r.width*(pair?.24f:.5f),r.width*(pair?.435f:.78f),-3,investigation.Title(papers[n]),false);
  if(photo)Mount(photo,r.x+r.width*(pair?.75f:.5f),r.width*(pair?.45f:.8f),2,
   stock?investigation.Title(5):n==0?Lex.Key("Dir.river"):Lex.Key("Photo.3"),true);
 }
 void CrossRows(){
  for(int n=0;n<papers.Length;n++)
   if(investigation.Has(papers[n])||StoryEvents1211.Found(scenes[n])||Print(n)||Mark(Findings,n))
    rows.Add(FirstCross+n);
 }
 string CaseStatus(int n)=>Lex.Key(Mark(Replies,n)?"Desk15.said":Mark(Findings,n)?"Desk15.ask":
   CanCross(n)?"Trail.compare":"Trail.lead");
 void Cross(int n){
  if(!CanCross(n)||Mark(Findings,n))return;
  MarkOnce(Findings,n);selected=entry;reveal=true;Turn();
 }
 internal static bool FollowMap(out Vector3 at,out string name){
  at=default;name=null;
  if(!instance||!instance.open||!instance.sketch||instance.Case<0)return false;
  int n=instance.Case;
  if(!Mark(Findings,n)||Mark(Replies,n))return false;
  foreach(var person in VillageResident10.ActiveResidents){
   if(!person||!person.isActiveAndEnabled||Objectives1201.ResidentIndex(person.residentName)!=witnesses[n])continue;
   at=person.transform.position;name=Who(n);return true;
  }
  return false;
 }

 // The cassette replays only cues from a completed fictional scene. Store
 // their interval, never samples from the microphone or the player's PC.
 float playAt,playGap;
 int track=-1;
 bool tail;
 static readonly Cue[] first={Cue.Paddle,Cue.Tuning,Cue.Wire},last={Cue.Costado,Cue.Wire,Cue.Bell};
 void Tape(int n){
  int ms=Campaign163.GetInt(TapeKey(n));
  if(ms<=0)return;
  if(track==n){StopTape();return;}
  track=n;playAt=Time.unscaledTime;playGap=ms*.001f;tail=false;
  Sound(first[n],n==0?.93f:.74f);
 }
 static void Sound(Cue cue,float pitch)=>AmbientSound130.Play(cue,AmbientSound130.Bus.Interface,default,.35f,false,pitch);
 void StopTape(){
  if(track>=0)AmbientSound130.StopTape(first[track],last[track]);
  track=-1;
 }
 void RunTape(){
  if(track<0)return;
  if(track!=Case||sketch){StopTape();return;}
  float elapsed=Time.unscaledTime-playAt;
  if(!tail&&elapsed>=playGap){
   tail=true;Sound(last[track],track switch{0=>.74f,1=>1.38f,_=>.82f});
  }
  if(elapsed>playGap+2.4f)StopTape();
 }
 void Cassette(int n){
  int interval=Campaign163.GetInt(TapeKey(n));
  if(interval<=0)return;
  var r=GUILayoutUtility.GetRect(40,TextPt(52),GUILayout.ExpandWidth(true));
  bool playing=track==n;
  float t=playing?Time.unscaledTime-playAt:0;
  float a=Mathf.Min(106,r.width*.33f);
  var shell=new Rect(r.x+2,r.y+4,a-4,r.height-10);
  Fill(shell,soot);
  Fill(new(shell.x+4,shell.y+5,shell.width-8,shell.height-12),Folio176.Tea);
  Fill(new(shell.x+4,shell.yMax-11,shell.width-8,4),umber);
  Fill(new(shell.x+10,shell.center.y-8,shell.width-20,12),Folio176.Wood);
  for(int side=0;side<2;side++){
   Vector2 c=new(shell.x+(side==0?.27f:.73f)*shell.width,shell.center.y-2);
   Fill(new(c.x-8,c.y-8,16,16),soot);
   var saved=GUI.matrix;
   for(int k=0;k<3;k++){
    GUI.matrix=saved;GUIUtility.RotateAroundPivot(k*60+(Reduced?0:t*144),c);
    Fill(new(c.x-1,c.y-6,2,12),Folio176.Tea);
   }
   GUI.matrix=saved;
  }
  string text=Label(Cmd.Tune)+"   "+Lex.T(playing?"Desk15.stop":"Desk15.play")+"   /   "+(interval*.001f).ToString("0.00")+" s";
  if(TabButton(new(r.x+a+6,r.y+4,r.width-a-7,r.height-11),text,playing)){Tape(n);GUIUtility.ExitGUI();}
  if(playing)Fill(new(r.x+a+7,r.yMax-6,(r.width-a-9)*Mathf.Clamp01(t/(playGap+2.4f)),2),umber);
 }
 void Times(GUIStyle small){
  var r=GUILayoutUtility.GetRect(50,TextPt(102),GUILayout.ExpandWidth(true));
  if(Event.current.type!=EventType.Repaint)return;
  bool known=Mark(Replies,1);
  for(int side=0;side<(known?2:1);side++){
   float cx=r.x+r.width*(known?(.25f+.5f*side):.5f);
   Vector2 center=new(cx,r.y+36);
   var saved=GUI.matrix;
   void Hand(float angle,float start,float len,float thick,Color c){
    GUI.matrix=saved;GUIUtility.RotateAroundPivot(angle,center);
    Fill(new(cx-thick*.5f,center.y-start-len,thick,len),c);
   }
   for(int i=0;i<60;i++)Hand(i*6,27,i%5==0?6:2,i%5==0?2:1,soot);
   int minute=side==0?12:5;
   Hand(270+minute*.5f,0,17,3,soot);Hand(minute*6,0,25,2,umber);
   GUI.matrix=saved;
   Lex.Label(new(cx-r.width*.24f,r.y+69,r.width*.48f,r.height-69),
    (side==0?investigation.Title(4)+"   21:12":"Raimundo   21:05"),Pen(small.fontSize,soot,TextAnchor.MiddleCenter,true));
  }
 }
 void Sources(int n,GUIStyle ink,GUIStyle heading,GUIStyle small){
  int doc=papers[n],id=witnesses[n],scene=scenes[n];
  void Source(string name,string note){
   GUILayout.Space(9);Lex.Line(name,small);Lex.Line(note,ink);
  }
  if(investigation.Has(doc)){
   Source(tabsText[2]+"    /    "+investigation.Title(doc),n==0?investigation.Text(doc):Lex.Key("Thread.margin"+doc));
   if(n==1)Times(small);
  }else Lex.Line(Lex.Key("Notebook.36")+investigation.Place(doc),ink);
  if(StoryEvents1211.Found(scene)){
   Source(Lex.Key("Trail.note"),Lex.Key("Trail.result"+scene));Cassette(n);
  }else if(!Mark(Findings,n))Lex.Line(Lex.Key("Trail.where"+scene),small);
  if(Print(n)){
   Source(tabsText[Photos],n==0?Lex.Key("Thread.trace"):PhotoArchive45.Caption(3));
   if(photos&&Stamp(Label(Cmd.Camera)+"   "+tabsText[Photos])){GoPrint(n);GUIUtility.ExitGUI();}
  }
  if(n==0&&CampaignDirector174.Reply!=0&&Campaign163.GetInt("Colares.Bank174")!=0)
   Source(tabsText[3]+"    /    "+Objectives1201.ResidentName(1),CampaignDirector174.Line("celina"));
  if(n==0&&StoryEvents1211.Found(7))Source(tabsText[Field]+"   /   "+Lex.Key("Locations.3"),Lex.Key("Trail.result7"));
  if(Interview(n))Source(tabsText[3]+"    /    "+Who(n),Lex.Key(StoryEvents1211.Heard(id)?"Trail.voice"+id:"Via.voice"+id));
  GUILayout.Space(12);
  if(!Mark(Findings,n)){
   if(CanCross(n)&&Stamp(Label(Cmd.Use)+Lex.Key("TideCase.23"))){Cross(n);GUIUtility.ExitGUI();}
   return;
  }
  Lex.Line(Lex.Key("Desk15.draft"),heading);
  Lex.Line(Lex.Key("Desk15.note"+n),ink);
  Source((Mark(Replies,n)?"":Label(Cmd.Map)+"   /   ")+Who(n),Lex.Key("Desk15.q"+n));
  if(Mark(Replies,n)){
   Lex.Line("“"+Lex.Key("Desk15.a"+n)+"”",ink);
   Lex.Line(Lex.Key("Desk15.end"+n),small);
  }
 }
 void GoPrint(int n){
  if(!photos||!Print(n))return;
  Section(Photos);photos.SelectPlate(n==0?4:3);
 }
}
}
