using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Colares {
 // Preferences still own controls, display, language and audio. Narrative writes are
 // staged here until the player and the world are both in a recoverable state.
 public static class Campaign163 {
  public const int Version=2, Slots=3;
  [Serializable] public sealed class Entry {
   public string key;
   public int value;
  }
  [Serializable] public sealed class Item {
   public string id;
   public int state;
   public Vector3 position;
   public Quaternion rotation;
  }
  [Serializable] public sealed class Record {
   public int version=Version,slot,chapter,nextFilm;
   public string id,utc,scene,location,objective,checksum="";
   public double seconds;
   public Vector3 position;
   public float yaw,pitch,clock;
   // Additive v2 field. Old lit saves imply equipped, old dark saves imply stowed.
   public bool flashlight,flashlightEquipped,exploration,completed;
   public string[] evidence,documents,inventory,photos;
   public Entry[] journal;
   public Item[] objects;
  }
  // These IDs are permanent. The mask is only a runtime adapter to RC150.
  public static readonly string[] Evidence={
   "arrival.letter","fisher.note","radio.log","chapel.note","forest.map","horizon.print","pier.account","article.initial",
   "clinic.register","shop.letter","chapel.book","family.note","trail.east","clearing.log","witness.letter","article.draft"
  };
  static readonly string[] Archive={"watch","accounts","route","salt","scale","negative","switch","copy","batteries","parcel","cups"};
  static readonly string[] Field={"bank","path","north","chapel","wake","echo","wire","shutters"};
  static readonly string[] Forest={"cabin.book","stream.entry","unsigned.letter"};
  static readonly string[] Ruins={"ruins.diary","ruins.chapel","ruins.post"};
  static readonly string[] Residents={"Seu Bento","Dona Celina","Raimundo","Luzia","Antônio","Francisca","Joana Sales","Nilo Pires"};
  static readonly string[] LegacyKeys={"Colares.Arrival","Colares.Interviews1201","Colares.Margens157",
   "Colares.Locations1213","Colares.StoryEvents1211",AnomalyDirector.Key,Phenomena12.SeenKey,"Colares.Mare160"};
  static readonly (string key,string[] ids)[] Groups={
   ("Colares.Archive68",Archive),("colares.fieldarchive134",Field),("Colares.Forest1174",Forest),("Colares.Abandoned1192",Ruins)
  };
  static readonly Dictionary<string,int> flags=new();
  static readonly List<string> photos=new();
  static readonly Record[] slots=new Record[Slots];
  static readonly bool[] recovered=new bool[Slots],damaged=new bool[Slots],future=new bool[Slots];
  static string campaign;
  internal static int Session {get;private set;}
  internal static int ExposureCount=>photos.Count;
  public static int Active {get;private set;}=-1;
  static Task<Record> writing;
  static bool dirty;
  internal static bool Writing=>writing!=null;
  public static bool Pending=>dirty||Writing;
  public static double Seconds;
  public static bool Migrated {get;private set;}
  public static bool NeedsImport=>Active==0&&Migrated;
  // Unity derives persistentDataPath from the studio and product strings.
  // Pick a single established profile for both JSON and photographs. Never
  // merge slots from separate campaigns or read a player's files in Play Mode.
  static string profile;
  static string ResolveProfile(string current,string legacy){
   bool HasCampaign(string directory){
    if(string.IsNullOrEmpty(directory))return false;
    for(int i=1;i<=Slots;i++){
     var file=Path.Combine(directory,"Campaigns","campaign-"+i+".json");
     if(File.Exists(file)||File.Exists(file+".bak")||File.Exists(file+".tmp")||File.Exists(file+".empty"))return true;
    }
    return false;
   }
   return !HasCampaign(current)&&HasCampaign(legacy)?legacy:current;
  }
  static string Profile{
   get{
    if(profile!=null)return profile;
    string current=Application.persistentDataPath,old=null;
#if UNITY_EDITOR
    if(Application.productName=="ControlsQA159")return profile=current;
#endif
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
    if(Application.companyName=="Sombra Games"&&Application.productName=="Colares — 1977"){
     var studio=Directory.GetParent(current);
#if UNITY_EDITOR
     if(studio?.Parent!=null)old=Path.Combine(studio.Parent.FullName,"DefaultCompany","My project");
     current=Path.Combine(current,"Editor");
#else
     if(studio!=null)old=Path.Combine(studio.FullName,"Colares 1977 Beta");
#endif
    }
#endif
    return profile=ResolveProfile(current,old);
   }
  }
#if UNITY_EDITOR
  public static string TestRoot {private get;set;}
  public static string Root=>Application.productName=="ControlsQA159"&&TestRoot!=null?TestRoot:Path.Combine(Profile,"Campaigns");
#else
  public static string Root=>Path.Combine(Profile,"Campaigns");
#endif
  public static string Album=>Path.Combine(Profile,"Photographs");
  public static string FileFor(int slot){
   if(slot<0||slot>=Slots)throw new ArgumentOutOfRangeException(nameof(slot));
   return Path.Combine(Root,"campaign-"+(slot+1)+".json");
  }
  public static Record Slot(int index)=>slots[index];
  public static bool Recovered(int index)=>recovered[index];
  public static bool Damaged(int index)=>damaged[index];
  public static bool Protected(int index)=>future[index];
  public static int Latest {
   get{
    int best=-1;
    for(int i=0;i<Slots;i++)if(slots[i]!=null&&(best<0||string.CompareOrdinal(slots[i].utc,slots[best].utc)>0))best=i;
    return best;
   }
  }
  public static int GetInt(string key,int fallback=0)=>Active<0?PlayerPrefs.GetInt(key,fallback):
   flags.TryGetValue(key,out int value)?value:fallback;
  public static void SetInt(string key,int value){
   if(Active<0){PlayerPrefs.SetInt(key,value);return;}
   if(!flags.TryGetValue(key,out int before)||before!=value){flags[key]=value;Request();}
  }
  // Autonomous household work belongs in the next world snapshot. It must
  // never rotate the recovery file or move the player's spawn on its own.
  internal static void MarkAtNextCheckpoint(string key){
   if(Active>=0)flags[key]=1;
  }
  public static void DeleteKey(string key){
   if(Active<0)PlayerPrefs.DeleteKey(key);
   else if(flags.Remove(key))Request();
  }
  public static void Request(){if(Active>=0)dirty=true;}
  public static void AddPhoto(string file){
   if(Active<0)return;
   string name=Path.GetFileName(file);
   if(!SafeName(name)||photos.Contains(name))return;
   photos.Add(name);Request();
  }
  public static IEnumerable<string> Photos(){
   if(!Directory.Exists(Album))return Array.Empty<string>();
   if(Active<0)return LegacyPhotos();
   return photos.Select(n=>Path.Combine(Album,n)).Where(p=>File.Exists(p)||File.Exists(p+".bak"));
  }
  static string[] LegacyPhotos()=>Directory.GetFiles(Album,"*.png").Where(p=>!Path.GetFileName(p).StartsWith("c-",StringComparison.Ordinal)).ToArray();
  public static string PhotoName=>Active>=0?"c-"+campaign+"-"+DateTime.UtcNow.ToString("yyyyMMdd_HHmmss_fffffff"):DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
  static bool SafeName(string name)=>!string.IsNullOrEmpty(name)&&name.Length<192&&
   name.IndexOfAny(Path.GetInvalidFileNameChars())<0&&name==Path.GetFileName(name)&&name.EndsWith(".png",StringComparison.OrdinalIgnoreCase);
  static string[] Expand(string[] ids,int bits)=>ids.Where((id,i)=>(bits&(1<<i))!=0).ToArray();
  static int Mask(string[] ids,string[] owned){
   int bits=0;
   foreach(string id in owned){int i=Array.IndexOf(ids,id);if(i>=0)bits|=1<<i;}
   return bits;
  }
  public static int EvidenceMask(Record data)=>Mask(Evidence,data.evidence);
  static int Goal(int mask){
   for(int i=0;i<16;i++)if((mask&(1<<i))==0)return i;
   return -1;
  }
  static Record Snapshot(int slot,int mask,int lead){
   AnomalyDirector.CaptureRhythm(flags);
   var found=Expand(Evidence,mask);
   int count=found.Length;
   return new Record{
    slot=slot+1,id=campaign,seconds=Seconds,utc=DateTime.UtcNow.ToString("O"),
    chapter=Narrative121.Chapter(count,0)+1,completed=count==16,
    objective=lead>=0&&lead<Evidence.Length?Evidence[lead]:"article.delivered",
    inventory=new[]{"flashlight","camera","field-notebook"},
    evidence=found,documents=Groups.SelectMany(g=>Expand(g.ids,GetInt(g.key))).ToArray(),
    photos=photos.ToArray(),objects=Array.Empty<Item>(),
    journal=flags.Where(p=>!Groups.Any(g=>g.key==p.Key)).OrderBy(p=>p.Key,StringComparer.Ordinal)
     .Select(p=>new Entry{key=p.Key,value=p.Value}).ToArray()
   };
  }
  // Capture the old, global profile once. Never clear it, including photographs.
  static Record Legacy(){
   int a=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Progress"),0,8);
   int b=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Expansion19"),0,8);
   int mask=PlayerPrefs.GetInt("Colares.Documents150",((1<<a)-1)|(((1<<b)-1)<<8))&0xffff;
   campaign=Guid.NewGuid().ToString("N");
   foreach(string k in LegacyKeys)flags[k]=PlayerPrefs.GetInt(k);
   foreach(string name in Residents){
    string key="Colares.Dialogue1212."+name;
    flags[key]=PlayerPrefs.GetInt(key,name=="Antônio"?PlayerPrefs.GetInt("Colares.Dialogue1212.Antonio"):0);
    if(name=="Antônio")flags["Colares.Dialogue1212.Antonio"]=flags[key];
   }
   const string prefix="Colares.Checkpoint";
   if(Directory.Exists(Album))photos.AddRange(LegacyPhotos().Select(Path.GetFileName).Where(SafeName));
   var d=Snapshot(0,mask,Goal(mask));
   d.utc="";d.scene=PlayerPrefs.GetString(prefix+"Scene","");
   d.position=new Vector3(PlayerPrefs.GetFloat(prefix+"X"),PlayerPrefs.GetFloat(prefix+"Y"),PlayerPrefs.GetFloat(prefix+"Z"));
   d.yaw=PlayerPrefs.GetFloat(prefix+"Yaw");d.pitch=PlayerPrefs.GetFloat(prefix+"Pitch");
   d.flashlight=PlayerPrefs.GetInt(prefix+"Torch",0)>0;
   d.flashlightEquipped=d.flashlight||PlayerPrefs.GetInt(prefix+"TorchHeld",0)>0;d.exploration=Menu16.FreeExploration;
   d.location=Region(d.position);d.nextFilm=Mathf.Min(9,d.evidence.Length/2+1);
   return d;
  }
  public static void Close(){
   FinishWrite();
   Session++;Active=-1;dirty=false;flags.Clear();photos.Clear();Seconds=0;campaign=null;
  }
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  static void Reset(){
   Close();profile=null;
#if UNITY_EDITOR
   // The Play Mode tests use a different company, product and storage root.
   TestRoot=Application.productName=="ControlsQA159"?Path.GetFullPath("QA/SessionSaves"):null;
#endif
  }
  public static void Scan(){
   Close();Migrated=false;
   for(int i=0;i<Slots;i++){
    var file=FileFor(i);
    recovered[i]=damaged[i]=future[i]=false;
    slots[i]=Read(file,i);
    if(future[i])continue;
    string tmp=file+".tmp";
    var primary=slots[i];
    var previous=primary??Read(file+".bak",i);
    if(future[i])continue;
    // A crash can occur after Flush(true) but before Replace. Only finish a
    // verified write from the same campaign, never a stale cross-slot overwrite.
    var next=Read(tmp,i);
    if(!future[i]&&next!=null&&(previous==null||
       next.id==previous.id&&string.CompareOrdinal(next.utc,previous.utc)>0)){
     try{
      if(File.Exists(file))File.Replace(tmp,file,primary!=null?file+".bak":null);
      else File.Move(tmp,file);
      recovered[i]=true;slots[i]=next;continue;
     }catch(Exception e)when(e is IOException||e is UnauthorizedAccessException){
      Debug.LogWarning("Colares / recovery "+e.GetType().Name);
      if(previous==null){slots[i]=next;recovered[i]=true;continue;}
     }
    }
    if(primary!=null)continue;
    bool exists=File.Exists(file)||File.Exists(file+".bak")||File.Exists(tmp);
    slots[i]=previous;
    if(slots[i]!=null)recovered[i]=true;
    else if(exists)damaged[i]=true;
    else if(i==0&&!File.Exists(file+".empty")&&(PlayerPrefs.HasKey("Colares.Progress")||PlayerPrefs.HasKey("Colares.Documents150")||PlayerPrefs.HasKey("Colares.Expansion19"))){
     try{slots[i]=Legacy();Migrated=true;}catch(Exception e){Debug.LogWarning(e.Message);damaged[i]=true;}
     finally{Close();}
    }
   }
  }
  internal static bool CanErase(int index)=>index>=0&&index<Slots&&index!=Active&&!Writing&&
   !future[index]&&(slots[index]!=null||damaged[index]);

  // Keep the shared album. Manual saves in two slots can refer to the same photo.
  // Stage just the known files for one slot. Never rescan the entire profile here:
  // Scan would close a different campaign while the player is in the pause menu.
  internal static bool Erase(int index,Record expected){
   if(!CanErase(index)||slots[index]!=expected)return false;
   string file=FileFor(index),marker=file+".empty";
   string suffix=".removed-"+Guid.NewGuid().ToString("N");
   var moved=new List<string>(5);
   bool created=false;
   try{
    Directory.CreateDirectory(Root);
    // A last-slot deletion must not reactivate legacy PlayerPrefs or a previous
    // product directory on restart. Real saves always take priority over this flag.
    if(!File.Exists(marker)){
     using(File.Open(marker,FileMode.CreateNew,FileAccess.Write,FileShare.None)){}
     created=true;
    }
    foreach(string ext in new[]{".preview.tmp",".preview",".tmp",".bak",""}){
     string path=file+ext;
     if(!File.Exists(path))continue;
     File.Move(path,path+suffix);
     moved.Add(path);
    }
   }catch(Exception e){
    for(int i=moved.Count-1;i>=0;i--){
     try{File.Move(moved[i]+suffix,moved[i]);}
     catch(IOException rollback){Debug.LogWarning(rollback.Message);}
     catch(UnauthorizedAccessException rollback){Debug.LogWarning(rollback.Message);}
    }
    if(created)RemoveResidue(marker);
    Debug.LogWarning("Colares / "+e.GetType().Name);
    return false;
   }
   slots[index]=null;recovered[index]=damaged[index]=false;
   if(index==0)Migrated=false;
   foreach(string path in moved)RemoveResidue(path+suffix);
   return true;
  }
  static void RemoveResidue(string file){
   try{File.Delete(file);}
   catch(IOException e){Debug.LogWarning(e.Message);}
   catch(UnauthorizedAccessException e){Debug.LogWarning(e.Message);}
  }
  public static void Open(int index,bool fresh){
   FinishWrite();
   var d=fresh?null:slots[index];
   if(future[index]||(!fresh&&d==null))throw new InvalidOperationException("Campaign unavailable");
   Close();Active=index;
   campaign=d?.id??Guid.NewGuid().ToString("N");
   if(d==null){if(index==0)Migrated=false;return;}
   Seconds=d.seconds;photos.AddRange(d.photos);
   foreach(var pair in d.journal)flags[pair.key]=pair.value;
   foreach(var group in Groups)flags[group.key]=Mask(group.ids,d.documents);
   dirty=NeedsImport||recovered[index];
  }
  public static string Region(Vector3 p){
   if(VillageSet159.AtLanding(p))return "Locations.16";
   // Classify the northern lots before the eastern forest and the waterfront.
   if(p.z>=89&&Mathf.Abs(p.x)<=55.5f){
    if(p.z>189)return "Locations.18";
    if(p.z>163&&Mathf.Abs(p.x)<10)return "FieldArchive.3";
    if(Mathf.Abs(p.z-115)<7&&Mathf.Abs(Mathf.Abs(p.x)-12)<7)return p.x<0?"Desk.clinic":"Desk.store";
    return "FieldArchive.2";
   }
   if(p.x< -39&&p.z> -42&&p.z< -6)return "Locations.16";
   if(p.x< -53)return "FieldArchive.0";
   if(Mathf.Abs(p.x-238)<11&&Mathf.Abs(p.z-35)<10)return "Locations.3";
   if(p.x>34)return "FieldArchive.1";
   if(p.z>65)return "FieldArchive.2";
   if(p.x>1&&p.x<14&&Mathf.Abs(p.z+32)<5)return "Desk.store";
   if(p.z< -66)return "Save.port";
   return "Locations.15";
  }
  // Hash the bytes we actually wrote. JsonUtility can round a double differently
  // when parsing and serializing the same play-time value a second time.
  const string Placeholder="00000000000000000000000000000000000000000000";
  // The checksum is a fixed-width ASCII field in a UTF-8 document.
  // Only the isolated, freshly encoded buffer is changed. No second copy of
  // the entire JSON string is needed for verification or publication.
  static string Digest(byte[] bytes){
   using var hash=SHA256.Create();
   return Convert.ToBase64String(hash.ComputeHash(bytes));
  }
  static bool Intact(string json,string checksum){
   if(checksum==null||checksum.Length!=Placeholder.Length)return false;
   int at=json.IndexOf(checksum,StringComparison.Ordinal);
   if(at<0||!checksum.All(c=>c<128))return false;
   var bytes=Encoding.UTF8.GetBytes(json);
   Encoding.ASCII.GetBytes(Placeholder,0,Placeholder.Length,bytes,Encoding.UTF8.GetByteCount(json,0,at));
   return string.Equals(Digest(bytes),checksum,StringComparison.Ordinal);
  }
  // Keep pre-181 saves, which used only the evidence count, including the
  // RC179 exception for the room. A newer checkpoint can precede a pending reel.
  static bool ValidChapter(Record d){
   int Value(string key)=>d.journal.FirstOrDefault(e=>e.key==key)?.value??0;
   int signed=Value(CampaignDirector174.FieldRoute);
   if(signed!=0){
    if(d.exploration||d.nextFilm<2||signed<0||signed>=(1<<(d.nextFilm-1))||
       d.chapter!=Mathf.Min(8,d.nextFilm)||d.completed!=(d.nextFilm==9))return false;
    // Validate the saved slot against its own entries, never the live slot.
    int evidence=EvidenceMask(d);
    for(int c=1;c<d.nextFilm;c++){
     if((evidence&(1<<CampaignDirector174.Anchor(c)))==0)return false;
     if((signed&(1<<(c-1)))==0){
      if((evidence&(1<<CampaignDirector174.Supplement(c)))==0)return false;
     }else if(!CampaignDirector174.FieldSource(c,Value("Colares.Field173"),Value("Colares.Replies179"),
       Value(VillageDialogue10.PrivateKey),Value("Colares.FieldWitness173")))return false;
    }
    return true;
   }
   int count=d.evidence.Length;
   if(d.chapter==Narrative121.Chapter(count,0)+1&&d.completed==(count==16))return true;
   return !d.exploration&&!d.completed&&d.nextFilm>=1&&d.nextFilm<=8&&
     d.nextFilm<=count/2&&d.chapter==d.nextFilm;
  }
  static void Validate(Record d,int index){
    if(d==null||d.version!=Version||d.slot!=index+1||!Guid.TryParseExact(d.id,"N",out _)||
       d.evidence==null||d.documents==null||d.journal==null||d.photos==null||d.objects==null||d.inventory==null||
       !float.IsFinite(d.position.sqrMagnitude)||!float.IsFinite(d.yaw)||!float.IsFinite(d.pitch)||!float.IsFinite(d.clock)||
       d.chapter<1||d.chapter>8||d.nextFilm<0||d.nextFilm>9||d.seconds<0||!double.IsFinite(d.seconds)||
       !DateTime.TryParse(d.utc,out _)||d.photos.Any(n=>!SafeName(n))||d.journal.Any(e=>e==null||string.IsNullOrEmpty(e.key))||
       d.evidence.Distinct().Count()!=d.evidence.Length||d.evidence.Except(Evidence).Any()||
       d.documents.Except(Groups.SelectMany(g=>g.ids)).Any()||d.objects.Any(o=>o==null||string.IsNullOrEmpty(o.id))||
       !ValidChapter(d))throw new InvalidDataException();
  }
  // Single writer. Only cache the last promoted buffer, never a live Record.
  // A changed primary must still pass the legacy version and checksum reader.
  static byte[] lastPublished;
  static string lastFile;
  static bool MatchesFile(string path,byte[] expected){
   using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,4096);
   if(stream.Length!=expected.Length)return false;
   var scratch=System.Buffers.ArrayPool<byte>.Shared.Rent(8192);
   try{
    int pos=0;
    while(pos<expected.Length){
     int n=stream.Read(scratch,0,Math.Min(scratch.Length,expected.Length-pos));
     if(n<=0||!new ReadOnlySpan<byte>(scratch,0,n).SequenceEqual(new ReadOnlySpan<byte>(expected,pos,n)))return false;
     pos+=n;
    }
    return true;
   }finally{System.Buffers.ArrayPool<byte>.Shared.Return(scratch,true);}
  }
  static Record Read(string path,int index){
   if(!File.Exists(path))return null;
   try{
    if(new FileInfo(path).Length>8*1024*1024)throw new InvalidDataException();
    var json=File.ReadAllText(path,Encoding.UTF8);
    var d=JsonUtility.FromJson<Record>(json);
    if(d!=null&&d.version>Version){future[index]=true;return null;}
    Validate(d,index);
    if(!Intact(json,d.checksum))throw new InvalidDataException();
    return d;
   }catch(Exception e){Debug.LogWarning($"Colares {Path.GetFileName(path)} / {e.GetType().Name}");return null;}
  }
  // One writer. Only the main thread touches the live world or publishes a slot.
  // An interaction during a write sets dirty again, so completion cannot consume it.
  internal static bool FinishWrite(){
   if(!Writing)return true;
   var job=writing;
   try{
    Publish(job.GetAwaiter().GetResult());
    return true;
   }catch(Exception e){
    dirty=true;Debug.LogWarning("Colares / "+e.Message);return false;
   }finally{writing=null;}
  }
  internal static bool Ready=>Writing&&writing.IsCompleted;
  static void Publish(Record data){
   int index=data.slot-1;
   slots[index]=data;recovered[index]=damaged[index]=false;
   Active=index;if(index==0)Migrated=false;
  }
  public static bool Store(int index,Investigation11 book,Action<Record> capture,bool automatic=false){

#if UNITY_EDITOR
   using var probeStore=new Unity.Profiling.ProfilerMarker("Door179.Store").Auto();
#endif
   FinishWrite();
   if(Active<0||future[index]||book.Length!=Evidence.Length)return false;
   try{
    int mask=0;
    for(int i=0;i<Evidence.Length;i++)if(book.Has(i))mask|=1<<i;
    var data=Snapshot(index,mask,book.Destination());
    capture(data);
    string file=FileFor(index);
    if(automatic&&index==Active&&!NeedsImport){
     writing=Task.Run(()=>Commit(index,file,data));
    }else Publish(Commit(index,file,data));
    dirty=false;
    return true;
   }catch(Exception e){
    Debug.LogWarning("Colares / "+e.GetType().Name+" / "+e.Message);return false;
   }
  }
  // Only detached serializable data and resolved paths cross the thread boundary.
  static Record Commit(int index,string file,Record data){
    Validate(data,index);
    data.checksum=Placeholder;
    // Keep the exact-byte checksum and reader for both legacy indented and compact files.
    string json=JsonUtility.ToJson(data);
    int start=json.IndexOf(Placeholder,StringComparison.Ordinal);
    if(start<0)throw new InvalidDataException();
    var bytes=Encoding.UTF8.GetBytes(json);
    if(bytes.Length>8*1024*1024)throw new InvalidDataException();
    data.checksum=Digest(bytes);
    if(data.checksum.Length!=Placeholder.Length)throw new InvalidDataException();
    Encoding.ASCII.GetBytes(data.checksum,0,data.checksum.Length,bytes,Encoding.UTF8.GetByteCount(json,0,start));
    Directory.CreateDirectory(Path.GetDirectoryName(file));
    string tmp=file+".tmp",backup=file+".bak";
    // Preserve the only surviving checkpoint if promotion failed on startup.
    if(recovered[index]&&File.Exists(tmp)&&Read(file,index)==null&&Read(backup,index)==null&&Read(tmp,index)!=null){
     if(future[index])throw new IOException("Save from a newer version");
     File.Copy(tmp,backup,true);
    }
    using(var stream=new FileStream(tmp,FileMode.Create,FileAccess.Write,FileShare.None)){
     stream.Write(bytes,0,bytes.Length);stream.Flush(true);
    }
    // Validate the complete flushed payload against the signed bytes, including
    // any multibyte text. Avoid allocating two extra deserialized object graphs.
    if(!MatchesFile(tmp,bytes))throw new InvalidDataException();
    // Never rotate a corrupt primary over a known-good backup.
    if(File.Exists(file)){
     bool healthy=lastFile==file&&lastPublished!=null&&MatchesFile(file,lastPublished);
     if(!healthy)healthy=Read(file,index)!=null;
     if(future[index])throw new IOException("Save from a newer version");
     File.Replace(tmp,file,healthy?backup:null);
    }else File.Move(tmp,file);
    lastFile=file;lastPublished=bytes.Length<=512*1024?bytes:null;
    if(!File.Exists(backup))File.Copy(file,backup);
    return data;
  }
 }
}
