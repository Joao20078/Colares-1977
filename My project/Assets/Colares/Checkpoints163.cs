using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Data=Colares.Campaign163.Record;
using Item=Colares.Campaign163.Item;

namespace Colares {
 public sealed partial class Menu16 {
  int slotAction,chosen;
  float due,toastUntil;
  string toast;
  FoundationPlayer actor;
  Phenomena12 signals;
  Interaction17 hands;
  PhotoArchive45 album;
  AtmosphericWeather26 sky;
  readonly Dictionary<string,(Vector3,Quaternion)> defaults=new();
  static string S(string id)=>Lex.T("Save."+id);
  internal static string WorldId(string type,Transform t){
   var p=t.position;
   return type+"."+Mathf.RoundToInt(p.x*100)+"."+Mathf.RoundToInt(p.y*100)+"."+Mathf.RoundToInt(p.z*100);
  }
  void Resolve(){
   if(!actor)actor=FindAnyObjectByType<FoundationPlayer>();
   if(!investigation)investigation=FindAnyObjectByType<Investigation11>();
   if(!signals)signals=FindAnyObjectByType<Phenomena12>();
   if(!hands)hands=FindAnyObjectByType<Interaction17>();
   if(!album)album=FindAnyObjectByType<PhotoArchive45>();
   if(!sky)sky=FindAnyObjectByType<AtmosphericWeather26>();
  }
  void Capture(Data data){
   actor.CaptureLocation(data);
   data.nextFilm=cinema?cinema.NextFilm:Mathf.Min(9,investigation.Total/2+1);
   data.clock=sky?sky.Clock:0;data.exploration=FreeExploration;
   var items=new List<Item>();
   foreach(var door in FindObjectsByType<HouseDoor91>())
    items.Add(new Item{id=WorldId("door",door.transform),state=door.SavedState});
   foreach(var prop in FindObjectsByType<InteractiveProp17>()){
    if(prop.kind==InteractiveProp17.Kind.Crank)continue;
    var item=new Item{id=prop.PersistId,state=prop.IsOpen?1:0};
    if(prop.kind==InteractiveProp17.Kind.Pickup){
     item.position=prop.transform.position;item.rotation=prop.transform.rotation;
    }
    items.Add(item);
   }
   foreach(var radio in FindObjectsByType<RadioBroadcast29>())
    items.Add(new Item{id=WorldId("radio",radio.transform),state=radio.SavedStation});
   FindAnyObjectByType<Television106>()?.SaveSets(items);
   data.objects=items.ToArray();
  }
  void ApplyItems(Data data){
   var items=new Dictionary<string,Item>();
   if(data!=null)foreach(var state in data.objects)items[state.id]=state;
   int Value(string key,int fallback=0)=>items.TryGetValue(key,out var item)?item.state:fallback;
   foreach(var door in FindObjectsByType<HouseDoor91>())
    door.RestoreDoor(Value(WorldId("door",door.transform)));
   foreach(var prop in FindObjectsByType<InteractiveProp17>()){
    string key=prop.PersistId;
    if(prop.kind!=InteractiveProp17.Kind.Pickup){
     prop.RestoreState(Value(key,prop.Initial(Campaign163.NeedsImport)));continue;
    }
    if(!defaults.TryGetValue(key,out var rest))defaults[key]=rest=(prop.transform.position,prop.transform.rotation);
    var (p,q)=rest;
    if(items.TryGetValue(key,out var item)&&float.IsFinite(item.position.sqrMagnitude)&&
      item.position.y>-.5f&&item.position.y<8&&item.position.sqrMagnitude<150000&&Mathf.Abs(Quaternion.Dot(item.rotation,item.rotation)-1)<.025f){
     p=item.position;q=item.rotation;
    }
    prop.transform.SetPositionAndRotation(p,q);
    if(prop.TryGetComponent<Rigidbody>(out var rb)&&!rb.isKinematic){
     rb.linearVelocity=rb.angularVelocity=Vector3.zero;rb.Sleep();
    }
   }
   foreach(var radio in FindObjectsByType<RadioBroadcast29>())
    radio.RestoreStation(Value(WorldId("radio",radio.transform),-1));
   FindAnyObjectByType<Television106>()?.RestoreSets(items);
   Physics.SyncTransforms();
  }
  void RestoreSlot(bool fresh){
   Resolve();
   var data=fresh?null:Campaign163.Slot(chosen);
   if(!actor||!investigation||(!fresh&&data==null)){Notice("failed");return;}
   Campaign163.Open(chosen,fresh);
   free=FreeExploration=data?.exploration??(PlayerPrefs.GetInt("Colares.FreeExploration",0)!=0);
   investigation.RestoreMask(data==null?0:Campaign163.EvidenceMask(data));
   foreach(var resident in FindObjectsByType<VillageResident10>())resident.ResetAttention();
   if(fresh){
    Arrival159.Restart(false);
    foreach(var resident in FindObjectsByType<VillageResident10>())if(resident.residentName=="Raimundo")resident.OpeningErrand();
   }else Arrival159.ReloadProgress();
   Objectives1201.RestoreLog();
   FindAnyObjectByType<OptionalArchive68>()?.RestoreArchive();
   FindAnyObjectByType<FieldArchive134>()?.Restore();
   FindAnyObjectByType<ForestSecrets1174>()?.Restore();
   FindAnyObjectByType<AbandonedInvestigation1192>()?.Restore();
   FindAnyObjectByType<Locations1213>()?.RestoreVisits();
   FindAnyObjectByType<Narrative121>()?.RestorePage();
   FindAnyObjectByType<StoryEvents1211>()?.RestoreEvents();
   FindAnyObjectByType<CinematicAtmosphere133>()?.ResetForLoad();
   if(signals)signals.RestoreEvents();
   if(cinema)cinema.RestoreFilms(data?.nextFilm??0);
   // RC163 saves already past the epilogue did not record an editorial choice.
   if(data!=null&&data.completed&&data.nextFilm>=9)Narrative121.FileCopy(0);
   if(sky)sky.RestoreClock(data?.clock??0);
   ApplyItems(data);
   if(!actor.RestoreLocation(data)){
    Campaign163.Close();Go(1);Notice("failed");return;
   }
   due=0;toastUntil=saveUntil=0;
   if(fresh)Campaign163.Request();
   if(Campaign163.Recovered(chosen))Notice("recovered",4);
   if(Campaign163.NeedsImport)Notice("migrated",4);
   Resume();
  }
  bool Safe(){
   if(Campaign163.Active<0||pending!=0||splash||!actor||!investigation||!actor.CanCheckpoint)return false;
   if(cinema&&(cinema.Playing||cinema.NextFilm==0||Cinematic15.ClosedFrame==Time.frameCount))return false;
   return !VillageDialogue10.Speaking&&!StoryEvents1211.Active&&!AnomalyDirector.Active&&
    !CinematicAtmosphere133.Visible&&(!signals||!signals.SignalActive)&&(!hands||!hands.Carrying)&&
    !OptionalArchive68.IsOpen&&!Notebook107.IsOpen&&!FieldArchive134.IsOpen&&!Inventory1202.IsOpen&&
    !Locations1213.IsOpen&&!PhotoArchive45.UsingCamera&&(!album||!album.Capturing);
  }
  void Notice(string key,float seconds=2.5f){toast=key;toastUntil=Time.unscaledTime+seconds;}
  bool WriteSlot(int index,bool automatic){
   if(!Safe()){if(!automatic)Notice("unsafe");return false;}
   if(!Campaign163.Store(index,investigation,Capture)){Notice("failed");return false;}
   if(automatic){
    if(toastUntil<=Time.unscaledTime)Notice("auto",1.35f);
   }else{saveUntil=Time.unscaledTime+2.5f;toastUntil=0;}
   return true;
  }
  void CheckpointTick(){
   if(page!=0||paused||Campaign163.Active<0||Time.timeScale<=0)return;
   Campaign163.Seconds+=Time.unscaledDeltaTime;
   if(Campaign163.Pending){
    if(due==0)due=Time.unscaledTime+.22f;
    if(Time.unscaledTime>=due&&Safe())due=WriteSlot(Campaign163.Active,true)?0:Time.unscaledTime+5;
   }else due=0;
  }
  // RetroDisplay36 draws its final image in IMGUI. Render this notification in
  // the existing HUD pass, after the PSX effect and outside the menu canvas.
  void OnGUI(){
   if(page!=0||toastUntil<=Time.unscaledTime||PhotoArchive45.UsingCamera||FieldArchive134.IsOpen||cinema&&cinema.Playing||Event.current.type!=EventType.Repaint||
    Notebook107.IsOpen||Inventory1202.IsOpen||VillageDialogue10.Speaking||Locations1213.IsOpen||OptionalArchive68.IsOpen)return;
   int before=GUI.depth;GUI.depth=-980;
   float unit=Mathf.Min(Screen.width/1280f,Screen.height/720f);
   float left=Screen.width-unit*345;
   // Keep testimony notices, the tutorial and the field objective unobstructed.
   var box=new Rect(left,toast=="auto"?Screen.height*.055f:Screen.height-94*unit,315*unit,42*unit);
   RetroPrompt143.Ink(box,coal);
   RetroPrompt143.Ink(new Rect(left,box.y,4*unit,box.height),gold);
   var caption=RetroPrompt143.Style(Mathf.Max(14,Mathf.RoundToInt(unit*16)),cream);
   caption.alignment=TextAnchor.MiddleCenter;
   Lex.Label(box,S(toast),caption);
   GUI.depth=before;
  }
  void ChooseSlot(int action){
   if(page==2&&(action==3&&!Safe()||hands&&hands.Carrying||album&&album.Capturing)){Notice("unsafe");return;}
   toastUntil=0;slotAction=action;returnPage=page;editedBack=selection;
   int row=Campaign163.Latest;
   if(action==1){row=0;for(int i=0;i<3;i++)if(Campaign163.Slot(i)==null&&!Campaign163.Damaged(i)&&!Campaign163.Protected(i)){row=i;break;}}
   if(action==3)row=Campaign163.Active;
   Go(7,Mathf.Max(0,row));
  }
  void PickSlot(){
   if(selection==3){Go(returnPage,editedBack);return;}
   chosen=selection;
   if(Campaign163.Protected(chosen)){Notice("future");return;}
   bool occupied=Campaign163.Slot(chosen)!=null;
   if(slotAction==2){
    if(occupied)Begin(2);
    else Notice(Campaign163.Damaged(chosen)?"failed":"empty");
   }else if(occupied||Campaign163.Damaged(chosen))Ask(slotAction);
   else if(slotAction==3)ManualSave();
   else Begin(1);
  }
  void ManualSave(){if(WriteSlot(chosen,false))Go(2,2);}
  void SlotsPanel(){
   float w=Mathf.Min(1030,width*.86f),h=Mathf.Min(614,height*.91f),x=(width-w)/2,y=(height-h)/2;
   Paint(new(x,y,w,h),coal);
   Type(new(x+32,y+8,w*.59f,63),M(slotAction==1?"new":slotAction==2?"load":"save"),30,cream,Left,true);
   Type(new(x+w*.64f,y+8,w*.32f,63),S("campaigns"),18,gold,Right);
   float step=(h-157)/3;
   for(int i=0;i<3;i++){
    var d=Campaign163.Slot(i);
    var box=new Rect(x+29,y+73+i*step,w-58,step-9);
    bool hot=i==selection;
    Paint(box,hot?lit:dim);Hit(box,i);
    if(hot)Paint(new(box.x,box.y,4,box.height),gold);
    float col=box.x+100,line=box.height*.5f;
    Type(new(box.x+6,box.y,84,box.height),(i+1).ToString("00"),33,hot?gold:ash,Middle,true,0);
    if(d==null){
     Type(new(col,box.y,box.width-145,box.height),S(Campaign163.Protected(i)?"future":Campaign163.Damaged(i)?"damaged":"empty"),21,ash);
     continue;
    }
    string chapter=d.chapter+"    /    "+(d.completed?S("end"):Lex.Show(Narrative121.Chapters[d.chapter-1]));
    string place=Lex.T(d.location);
    string date=DateTime.TryParse(d.utc,CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind,out var time)?
     time.ToLocalTime().ToString("dd/MM/yyyy   HH:mm"):S("legacy");
    string duration=$"{(long)(d.seconds/3600):00}:{(int)(d.seconds/60%60):00}:{(int)(d.seconds%60):00}";
    if(Campaign163.Recovered(i))place+="   •   "+S("recovered");
    if(i==Campaign163.Active)chapter+="   •   "+S("active");
    float content=box.width-130;
    Type(new(col,box.y+7,content*.69f,line-6),chapter,23,hot?gold:cream,Left,true);
    Type(new(col,box.y+line,content*.69f,line-7),place,17,ash);
    Type(new(col+.69f*content,box.y+5,content*.31f,line-5),date,16,ash,Right);
    Type(new(col+.69f*content,box.y+line,content*.31f,line-6),duration+"     •     "+d.evidence.Length+" / 16",17,cream,Right);
    Paint(new(col,box.yMax-5,content,2),lit);
    Paint(new(col,box.yMax-5,content*d.evidence.Length/16f,2),gold);
   }
   Type(new(x+33,y+h-69,w*.635f,44),Time.unscaledTime<toastUntil?S(toast):S("legend"),16,ash);
   Action(new(x+w-240,y+h-69,209,44),M("back"),3);
  }
 }
}
