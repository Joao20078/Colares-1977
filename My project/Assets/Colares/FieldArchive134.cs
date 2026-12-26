using UnityEngine;
using static Colares.Controls159;
namespace Colares {
[DisallowMultipleComponent]
public sealed class FieldArchive134 : MonoBehaviour {
 static readonly string[] titles={Lex.Key("FieldArchive.0"),Lex.Key("FieldArchive.1"),Lex.Key("FieldArchive.2"),Lex.Key("FieldArchive.3"),
  Lex.Key("FieldArchive.4"),Lex.Key("FieldArchive.5"),Lex.Key("FieldArchive.6"),Lex.Key("FieldArchive.7")};
 static readonly string[] notes={Lex.Key("FieldArchive.8"),Lex.Key("FieldArchive.9"),Lex.Key("FieldArchive.10"),Lex.Key("FieldArchive.11"),
  Lex.Key("FieldArchive.12"),
  Lex.Key("FieldArchive.13"),
  Lex.Key("FieldArchive.14"),
  Lex.Key("FieldArchive.15")};
 static readonly string[] leads={
  Lex.Key("FieldArchive.16"),Lex.Key("FieldArchive.17"),
  Lex.Key("FieldArchive.18"),Lex.Key("FieldArchive.19")
 };
 static readonly int[] witnesses={0,3,2,1};
 readonly Vector3[] sites={new Vector3(-48,0,-25),new Vector3(150,0,18),new Vector3(2.62f,0,144.7f),new Vector3(-2.78f,0,174.9f),
  new(-65,0,-32),new(31,0,0),new(2.45f,0,-58.6f),Vector3.zero};
 Transform player,home;
 int mask;
 public static bool IsOpen=>Notebook107.IsOpen&&Notebook107.FieldPage;
 public static int ClosedFrame=>Notebook107.ClosedFrame;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<FieldArchive134>())new GameObject("RC134 Field Archive").AddComponent<FieldArchive134>();}
 void Start(){
  var p=FindAnyObjectByType<FoundationPlayer>();if(p)player=p.transform;
  home=GameObject.Find("Village homes/Casa 1")?.transform;
  if(home)sites[7]=home.TransformPoint(.05f,.79f,-1.65f);
  Restore();
 }
 static bool Seen(int index,int signs)=>(signs&(1<<(AnomalyDirector.NightStart+index)))!=0;
 internal void Leads(int signs,GUIStyle style){
  for(int i=0;i<leads.Length;i++){
   if(!Seen(i,signs)||i==3&&!home)continue;
   bool done=(mask&(1<<(4+i)))!=0;
   Lex.Line(done?Lex.Key("FieldArchive.21")+titles[4+i]:leads[i],style);
  }
 }
 internal void Restore()=>mask=Campaign163.GetInt("colares.fieldarchive134",0);
 internal int Nearby(){
  if(!player)return -1;
  int near=-1;float best=5;
  int signs=Campaign163.GetInt(AnomalyDirector.Key,0);
  for(int i=0;i<sites.Length;i++){
   if((mask&(1<<i))!=0)continue;
   if(i>=4&&(AnomalyDirector.Active||!Seen(i-4,signs)))continue;
   if(i==7&&(!home||Vector3.Distance(player.position,sites[i])>1.35f))continue;
   var d=player.position-sites[i];
   if(Mathf.Abs(d.y)>4)continue;
   d.y=0;if(d.magnitude<Mathf.Min(best,i>=4?2.9f:5)){best=d.magnitude;near=i;}
  }
  return near;
 }
 internal void RecordSite(int site){
  if(site<0||site>=4||(mask&(1<<site))!=0)return;
  mask|=1<<site;
  Campaign163.SetInt("colares.fieldarchive134",mask);
 }
 void Update(){
  if(!Tap(Cmd.Use)||InteractionFocus120.Target()!=this)return;
  int i=Nearby();if(i<0)return;
  mask|=1<<i;Campaign163.SetInt("colares.fieldarchive134",mask);PlayerPrefs.Save();
  Notebook107.ReadField(titles[i]);
 }
 internal void DrawNotes(GUIStyle title,GUIStyle ink){
  int interviews=Campaign163.GetInt("Colares.Interviews1201",0);
  for(int pass=0;pass<2;pass++)for(int i=0;i<sites.Length;i++){
   if((mask&(1<<i))==0||Notebook107.Latest(titles[i])!=(pass==0))continue;
   Notebook107.FieldEntry(titles[i],notes[i],title,ink);
   if(i<4){
    var caption=PhotoArchive45.Caption(i);
    if(caption!=null)Lex.Line(caption,ink);
    continue;
   }
   int person=witnesses[i-4];
   if((interviews&(1<<person))==0)continue;
   foreach(var actor in VillageResident10.ActiveResidents)
    if(Objectives1201.ResidentIndex(actor.residentName)==person)
     Lex.Line(actor.residentName+"  /  “"+actor.testimony+"”",ink);
  }
 }
 void OnGUI(){
  if(InteractionFocus120.Target()!=this||Notebook107.IsOpen)return;
  int i=Nearby();if(i>=0)RetroPrompt143.Draw(Label(Cmd.Use),Lex.Key("FieldArchive.22")+titles[i]);
 }
}
}