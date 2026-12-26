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
  // Reuse the scene lookup, never the record handed to the disk worker.
  // Activation changes and late procedural spawns invalidate membership.
  static int sceneRevision;
  internal static void InvalidateSaveObjects()=>sceneRevision++;
  int capturedRevision=-1;
  HouseDoor91[] savedDoors;
  string[] hingeIds,stationIds;
  InteractiveProp17[] savedProps;
  RadioBroadcast29[] savedRadios;
  Television106 television;
  readonly List<Item> stagedItems=new(128);
  void RefreshSaveObjects(){
   if(capturedRevision==sceneRevision&&savedDoors!=null)return;
   savedDoors=FindObjectsByType<HouseDoor91>();
   savedProps=FindObjectsByType<InteractiveProp17>();
   savedRadios=FindObjectsByType<RadioBroadcast29>();
   // Fixed pivots and radio stands. Rebuild alongside membership on load.
   hingeIds=System.Array.ConvertAll(savedDoors,door=>WorldId("door",door.transform));
   stationIds=System.Array.ConvertAll(savedRadios,radio=>WorldId("radio",radio.transform));
   capturedRevision=sceneRevision;
  }
  void Capture(Data data){

#if UNITY_EDITOR
   using var probeCapture=new Unity.Profiling.ProfilerMarker("Door179.Capture").Auto();
#endif
   actor.CaptureLocation(data);
   data.nextFilm=cinema?cinema.NextFilm:Mathf.Min(9,investigation.Total/2+1);
   // A player can save between closing a document and seeing the new chapter.
   if(cinema&&!FreeExploration){
    data.chapter=Mathf.Clamp(data.nextFilm,1,8);
    data.completed=data.nextFilm>=9&&Narrative121.Filed;
   }
   data.clock=sky?sky.Clock:0;data.exploration=FreeExploration;
   RefreshSaveObjects();
   var items=stagedItems;
   items.Clear();
   for(int i=0;i<savedDoors.Length;i++)
    items.Add(new Item{id=hingeIds[i],state=savedDoors[i].SavedState});
   foreach(var prop in savedProps){
    if(prop.kind==InteractiveProp17.Kind.Crank)continue;
    var item=new Item{id=prop.PersistId,state=prop.IsOpen?1:0};
    if(prop.kind==InteractiveProp17.Kind.Pickup){
     item.position=prop.transform.position;item.rotation=prop.transform.rotation;
    }
    items.Add(item);
   }
   for(int i=0;i<savedRadios.Length;i++)
    items.Add(new Item{id=stationIds[i],state=savedRadios[i].SavedStation});
   if(!television)television=FindAnyObjectByType<Television106>();
   if(television&&television.gameObject.activeInHierarchy)television.SaveSets(items);
   data.objects=items.ToArray();
   items.Clear();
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
  // Save artwork is optional and completely separate from the JSON and backup.
  // A slot id and exact timestamp prevent a recovered save showing a later image.
  readonly Texture2D[] negatives=new Texture2D[3];
  readonly string[] stamps=new string[3];
  Texture2D pausedScene;
  static string Stamp(Data data)=>data.id+"|"+data.utc;
  static string Contact(int i)=>Campaign163.FileFor(i)+".preview";
  void DropAlbum(){
   foreach(var pendingContact in contacts)pendingContact?.GetAwaiter().GetResult();
   if(pausedScene)Destroy(pausedScene);
   foreach(var t in negatives)if(t)Destroy(t);
  }
  void ReadContacts(){
   for(int i=0;i<3;i++){
    var data=Campaign163.Slot(i);
    string stamp=data==null?null:Stamp(data);
    if(stamps[i]==stamp)continue;
    stamps[i]=stamp;
    if(negatives[i])Destroy(negatives[i]);
    negatives[i]=null;
    if(stamp==null||!System.IO.File.Exists(Contact(i)))continue;
    try{
     using var input=new System.IO.BinaryReader(System.IO.File.Open(Contact(i),System.IO.FileMode.Open,System.IO.FileAccess.Read,System.IO.FileShare.Read|System.IO.FileShare.Delete));
     if(input.BaseStream.Length>524288||input.ReadString()!=stamp)continue;
     var image=new Texture2D(2,2,TextureFormat.RGB24,false);
     negatives[i]=image;
     if(!image.LoadImage(input.ReadBytes((int)(input.BaseStream.Length-input.BaseStream.Position)),true)){
      Destroy(image);negatives[i]=null;
     }
    }catch(System.Exception ex){Debug.LogWarning("Miniatura indisponível. "+ex.Message);}
   }
  }
  bool PrintView(bool atFrameEnd=false){
   if(!gameplay||!gameplay.isActiveAndEnabled||!RetroDisplay36.StableSurface)return false;
   var frame=gameplay.targetTexture;
   if(frame&&!frame.IsCreated())return false;
   if(!frame&&paused)return false;
   var saved=RenderTexture.active;
   var small=RenderTexture.GetTemporary(288,162,0);
   try{
    if(!frame&&!atFrameEnd)return false;
    BlitContact(frame,small);
    RenderTexture.active=small;
    if(!pausedScene)pausedScene=new Texture2D(288,162,TextureFormat.RGB24,false);
    pausedScene.ReadPixels(new Rect(0,0,288,162),0,0,false);pausedScene.Apply(false);return true;
   }finally{RenderTexture.active=saved;RenderTexture.ReleaseTemporary(small);}
  }
  bool hasPrint;
  byte[] previewPixels;
  static void BlitContact(RenderTexture frame,RenderTexture target){
   if(frame){Graphics.Blit(frame,target);return;}
   var display=RenderTexture.GetTemporary(Screen.width,Screen.height,0);
   try{ScreenCapture.CaptureScreenshotIntoRenderTexture(display);Graphics.Blit(display,target);}
   finally{RenderTexture.ReleaseTemporary(display);}
  }
  System.Collections.IEnumerator ExposeContact(int index,string expected){
   // The first valid checkpoint can precede the first rendered gameplay frame.
   yield return new WaitForEndOfFrame();
   var record=Campaign163.Slot(index);
   if(!RetroDisplay36.StableSurface||!Application.isEditor&&!Application.isFocused)yield break;
   if(paused||record==null||Stamp(record)!=expected||!Safe())yield break;
   var frame=gameplay?gameplay.targetTexture:null;
   if(!gameplay||!gameplay.isActiveAndEnabled||frame&&!frame.IsCreated())yield break;
   if(!SystemInfo.supportsAsyncGPUReadback){
    SaveContact(index);yield break;
   }
   var small=RenderTexture.GetTemporary(288,162,0,RenderTextureFormat.ARGB32);
   var previous=RenderTexture.active;
   bool queued=false;
   try{
    BlitContact(frame,small);
    UnityEngine.Rendering.AsyncGPUReadback.Request(small,0,TextureFormat.RGBA32,async request=>{
     RenderTexture.ReleaseTemporary(small);
     if(!this||request.hasError||Campaign163.Slot(index)!=record)return;
     // The request expires at the end of this frame. Lease a buffer until the
     // worker returns, even if a second slot is saved before encoding ends.
     var pixels=previewPixels??new byte[288*162*4];
     previewPixels=null;
     try{
      request.GetData<byte>().CopyTo(pixels);
      var image=await System.Threading.Tasks.Task.Run(()=>ImageConversion.EncodeArrayToJPG(pixels,
       UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm,288,162,0,87));
      if(this&&Campaign163.Slot(index)==record)WriteContact(index,record,image);
     }catch(Exception ex){Debug.LogWarning("Miniatura indisponível. "+ex.Message);}
     finally{if(this)previewPixels=pixels;}
    });
    queued=true;
   }finally{
    RenderTexture.active=previous;
    if(!queued)RenderTexture.ReleaseTemporary(small);
   }
  }
  void SaveContact(int index){
   try{
    var record=Campaign163.Slot(index);
    if(record==null||!(paused?hasPrint:PrintView(true)))return;
    WriteContact(index,record,pausedScene.EncodeToJPG(87));
   }catch(System.Exception ex){Debug.LogWarning("Miniatura indisponível. "+ex.Message);}
  }
  readonly System.Threading.Tasks.Task[] contacts=new System.Threading.Tasks.Task[Campaign163.Slots];
  async void WriteContact(int index,Data record,byte[] bytes){
   if(bytes==null||bytes.Length==0)return;
   string file=Contact(index);
   string stamp=Stamp(record);
   // A slow disk must not put a new preview behind an older one. The worker
   // never touches a texture, the save slot, or Unity's synchronization context.
   var prior=contacts[index];
   System.Threading.Tasks.Task job;
   {
#if UNITY_EDITOR
    using var probe=new Unity.Profiling.ProfilerMarker("Door179.Develop").Auto();
#endif
    contacts[index]=job=System.Threading.Tasks.Task.Run(async ()=>{
     if(prior!=null)await prior.ConfigureAwait(false);
     try{
      using(var output=new System.IO.BinaryWriter(System.IO.File.Create(file+".tmp"))){
       output.Write(stamp);output.Write(bytes);
      }
      if(System.IO.File.Exists(file))System.IO.File.Replace(file+".tmp",file,null);
      else System.IO.File.Move(file+".tmp",file);
     }catch(System.Exception e){Debug.LogWarning("Miniatura indisponível. "+e.Message);}
    });
   }
   await job;
   if(this&&contacts[index]==job){contacts[index]=null;stamps[index]=null;}
  }
  void RestoreSlot(bool fresh){
   Campaign163.FinishWrite();
   Resolve();
   var data=fresh?null:Campaign163.Slot(chosen);
   if(!actor||!investigation||(!fresh&&data==null)){Notice("failed");return;}
   Campaign163.Open(chosen,fresh);
   capturedRevision=-1;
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
   if(!Campaign163.Store(index,investigation,Capture,automatic)){Notice("failed");return false;}
   if(!Campaign163.Writing)Saved(index,automatic);
   return true;
  }
  void Saved(int index,bool automatic){
   if(paused)SaveContact(index);
   else if(Application.isEditor||Application.isFocused)StartCoroutine(ExposeContact(index,Stamp(Campaign163.Slot(index))));
   if(automatic){
    if(toastUntil<=Time.unscaledTime)Notice("auto",1.35f);
   }else{saveUntil=Time.unscaledTime+2.5f;toastUntil=0;}
  }
  void OnApplicationFocus(bool focused){
   if(focused||Application.isEditor||page!=0||paused||!Campaign163.Pending||Campaign163.Writing||!Safe())return;
   Campaign163.Store(Campaign163.Active,investigation,Capture,true);
  }
  void OnApplicationQuit(){Campaign163.FinishWrite();}
  void CheckpointTick(){
   if(Campaign163.Ready){
    if(Campaign163.FinishWrite()){
     if(page==0&&!paused)Saved(Campaign163.Active,true);
    }else{Notice("failed");due=Time.unscaledTime+5;}
   }
   if(page!=0||paused||Campaign163.Active<0||Time.timeScale<=0)return;
   Campaign163.Seconds+=Time.unscaledDeltaTime;
   if(Campaign163.Pending&&!Campaign163.Writing){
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
   ReadContacts();
   if(page==2&&(action==3&&!Safe()||hands&&hands.Carrying||album&&album.Capturing)){Notice("unsafe");return;}
   toastUntil=0;slotAction=action;returnPage=page;editedBack=selection;
   int row=Campaign163.Latest;
   if(action==1){row=0;for(int i=0;i<3;i++)if(Campaign163.Slot(i)==null&&!Campaign163.Damaged(i)&&!Campaign163.Protected(i)){row=i;break;}}
   if(action==3)row=Campaign163.Active;
   Go(7,Mathf.Max(0,row));
  }
  const int EraseSlot=185;
  bool eraseFocus;
  Data eraseRecord;
  bool CanEraseSlot(int row)=>Campaign163.CanErase(row)&&contacts[row]==null;
  void AskErase(int row){
   if(page!=7||confirmation!=0||recap>=0||pending!=0||!CanEraseSlot(row))return;
   chosen=selection=row;eraseRecord=Campaign163.Slot(row);eraseFocus=false;
   Ask(EraseSlot);
  }
  void ConfirmErase(){
   if(page!=7||selection!=chosen||!CanEraseSlot(chosen)||!Campaign163.Erase(chosen,eraseRecord)){
    Notice("failed");return;
   }
   eraseRecord=null;
   if(negatives[chosen])Destroy(negatives[chosen]);
   negatives[chosen]=null;stamps[chosen]=null;
   Notice("erased");
  }
  void PickSlot(){
   if(eraseFocus){AskErase(selection);return;}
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
  // Browsing past chapters never changes the save or seeks the campaign clock.
  int recap=-1;
  int Reached=>selection>=0&&selection<3?Campaign163.Slot(selection)?.chapter??0:0;
  void Review(int chapter){
   if(chapter>=Reached)return;
   recap=chapter;
   AmbientSound130.Play(AmbientSound130.Cue.Paper,AmbientSound130.Bus.Interface,default,.21f);
  }
  void RecapPanel(float x,float y,float w,float h){
   Paint(new(x,y,w,h),coal);Edge(new(x+7,y+7,w-14,h-14),Folio176.Amber);
   Type(new(x+34,y+16,w-72,53),M("journal"),30,cream,Left,true);
   float line=(h-144)/8,left=w*.405f;
   for(int i=0;i<8;i++){
    var r=new Rect(x+33,y+76+i*line,left-36,line-3);
    bool open=i<Reached;
    Paint(r,i==recap?lit:dim);
    Type(new(r.x+11,r.y,35,r.height),(i+1).ToString("00"),17,i==recap?gold:ash);
    Type(new(r.x+52,r.y,r.width-61,r.height),open?Narrative121.Chapters[i]:"—",19,open?cream:ash);
    if(open)Hit(r,i,7);
   }
   var paper=new Rect(x+left+23,y+74,w-left-57,h-143);
   Paint(paper,Color.white,Folio176.Page);
   Type(new(paper.x+25,paper.y+18,paper.width-55,51),Lex.T("Narrative.55")+(recap+1).ToString("00"),23,Folio176.Wood,Left,true);
   Paint(new(paper.x+25,paper.y+75,paper.width-50,2),Folio176.Olive);
   Type(new(paper.x+25,paper.y+86,paper.width-50,paper.height-106),Lex.Show(Narrative121.Reflections[recap])+"\n\n"+Lex.Show(Narrative121.Questions[recap]),21,Folio176.Coal,TextAnchor.UpperLeft);
   var back=new Rect(x+w-211,y+h-58,178,39);
   Edge(back,ash);Type(back,M("back"),19,cream,Middle);Hit(back,-1,7);
  }
  void SlotsPanel(){
   float w=Mathf.Min(1030,width*.86f),h=Mathf.Min(614,height*.91f),x=(width-w)/2,y=(height-h)/2;
   if(recap>=0&&recap<Reached){RecapPanel(x,y,w,h);return;}
   Paint(new(x,y,w,h),coal);Edge(new(x+7,y+7,w-14,h-14),Folio176.Amber);
   Paint(new(x+30,y+64,w-60,1),Folio176.Tea);
   Type(new(x+32,y+8,w*.59f,63),M(slotAction==1?"new":slotAction==2?"load":"save"),30,cream,Left,true);
   Type(new(x+w*.64f,y+8,w*.32f,63),S("campaigns"),18,gold,Right);
   float step=(h-157)/3;
   for(int i=0;i<3;i++){
    var d=Campaign163.Slot(i);
    var box=new Rect(x+29,y+73+i*step,w-58,step-9);
    bool hot=i==selection;
    Paint(box,hot?new Color(.247f,.18f,.109f,.97f):dim);Hit(box,i);
    if(hot)Paint(new(box.x,box.y,4,box.height),gold);
    float col=box.x+100,line=box.height*.5f;
    Type(new(box.x+6,box.y,84,box.height),(i+1).ToString("00"),33,hot?gold:ash,Middle,true,0);
    float right=box.xMax-25;
    if(CanEraseSlot(i)){
     var button=new Rect(box.xMax-145,box.center.y-22,126,44);
     bool focus=hot&&eraseFocus;
     var accent=focus?new Color(1,.84f,.64f):new Color(.91f,.68f,.52f);
     Paint(button,focus?new Color(.47f,.15f,.086f):new Color(.16f,.087f,.058f));
     Edge(button,accent,focus?2:1);
     Type(new(button.x+5,button.y,button.width-10,button.height),S("erase"),17,accent,Middle);
     Hit(button,i,8);
     right=button.x-17;
    }
    if(d==null){
     Type(new(col,box.y,right-col,box.height),S(Campaign163.Protected(i)?"future":Campaign163.Damaged(i)?"damaged":"empty"),21,ash);
     continue;
    }
    if(negatives[i]){
     float thumb=Mathf.Min(box.width*.195f,(box.height-24)*16/9);
     float ht=thumb*9/16;
     var frame=new Rect(col,box.center.y-ht/2,thumb,ht);
     Paint(new(frame.x-4,frame.y-4,frame.width+8,frame.height+8),Folio176.Tea);
     Paint(frame,Color.white,negatives[i]);col+=thumb+22;
    }
    string chapter=d.chapter+"    /    "+(d.completed?S("end"):Lex.Show(Narrative121.Chapters[d.chapter-1]));
    string place=Lex.T(d.location);
    string date=DateTime.TryParse(d.utc,CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind,out var time)?
     time.ToLocalTime().ToString("dd/MM/yyyy   HH:mm"):S("legacy");
    string duration=$"{(long)(d.seconds/3600):00}:{(int)(d.seconds/60%60):00}:{(int)(d.seconds%60):00}";
    if(Campaign163.Recovered(i))place+="   •   "+S("recovered");
    if(i==Campaign163.Active)chapter+="   •   "+S("active");
    float content=right-col;
    float meta=Mathf.Min(content*.49f,190*Mathf.Clamp(Controls159.TextScale,1,1.35f));
    Type(new(col,box.y+7,content-meta-10,line-6),chapter,23,hot?gold:cream,Left,true);
    Type(new(col,box.y+line,content-meta-10,line-7),place,17,ash);
    Type(new(right-meta,box.y+5,meta,line-5),date,16,ash,Right);
    Type(new(right-meta,box.y+line,meta,line-6),duration+"  •  "+d.evidence.Length+"/16",17,cream,Right);
    Paint(new(col,box.yMax-5,content,2),lit);
    Paint(new(col,box.yMax-5,content*d.evidence.Length/16f,2),gold);
   }
   Type(new(x+33,y+h-69,w*.32f,44),Time.unscaledTime<toastUntil?S(toast):S("legend"),16,ash);
   if(Reached>0){
    var read=new Rect(x+w*.365f,y+h-69,w*.335f,44);
    Edge(read,ash);Type(read,Controls159.Label(Cmd.Book)+"    "+M("journal"),18,cream,Middle);
    Hit(read,Reached-1,7);
   }
   Action(new(x+w-240,y+h-69,209,44),M("back"),3);
  }
 }
}
