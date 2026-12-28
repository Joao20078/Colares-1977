using UnityEngine;
using static Colares.Controls159;
using System.IO;
using System.Collections;
using System.Collections.Generic;
namespace Colares {
public sealed class PhotoArchive45 : MonoBehaviour {
 public Camera view;
 float notice;string message="";
 bool aiming,album,busy;int selected;
 readonly List<string> files=new List<string>();
 Texture2D preview;
 public static bool Guides=>PlayerPrefs.GetInt("Colares.PhotoHelp",1)!=0;
 // Each field observation offers a companion photograph. The campaign still
 // advances through the original 16 documents, in any order.
 const string Plates="Colares.Plates169";
 static readonly Transform[] sites=new Transform[4];
 static readonly Vector3[] anchors=new Vector3[4];
 internal static void Subject(int index,Transform site,Vector3 anchor){
  sites[index]=site;anchors[index]=anchor;
 }
 internal static bool Printed(int i)=>i>=0&&i<4&&(Campaign163.GetInt(Plates)&(1<<i))!=0;
 static string SubjectName(int i)=>Lex.T("Photo."+i);
 internal static string Caption(int i){
  if((Campaign163.GetInt(Plates)&(1<<i))!=0)return Lex.T("Photo.stored")+"  ·  "+SubjectName(i);
  return Guides?Label(Cmd.Camera)+"   "+Lex.T("Photo.task")+"  ·  "+SubjectName(i):null;
 }
 int subject=-1;
 bool obstructed,missNotice;
 float match,focusDepth,detailDepth;
 int aimFrame=-1;
 Vector3 lastAxis;
 Vector3 focus;
 enum Exposure { None, Far, Near, Adjust, Ready }
 Exposure framing;
 // Use the same physical detail for the field note and the matching photograph.
 internal static bool VisibleSite(int i,Vector3 origin,float range,out Vector3 at){
  at=default;
  if((uint)i>=sites.Length||!sites[i]||!sites[i].gameObject.activeInHierarchy)return false;
  at=sites[i].TransformPoint(anchors[i]);
  var delta=at-origin;
  float distance=delta.magnitude;
  return distance<=range&&distance>.025f&&
    (!InteractionFocus120.Sight(origin,delta/distance,out var block,distance-.025f)||
     block.collider.transform.IsChildOf(sites[i]));
 }
 void Meter(){
  subject=-1;framing=Exposure.None;obstructed=false;
  if(!view||!view.isActiveAndEnabled||Time.timeScale<=0||Campaign163.Active<0||
     VillageDialogue10.Speaking||Notebook107.IsOpen||Inventory1202.IsOpen||Locations1213.IsOpen||FieldArchive134.IsOpen||OptionalArchive68.IsOpen)return;
  // A previously unseen subject can be discovered through the finder. Outside
  // the finder only show a hint for places already noted by Miguel.
  int open=(aiming?15:Campaign163.GetInt("colares.fieldarchive134"))&~Campaign163.GetInt(Plates)&15;
  var origin=view.transform.position;
  if(aiming){
   var axis=view.transform.forward;
   var distance=InteractionFocus120.Sight(origin,axis,out var hit,35)?hit.distance:35;
   focusDepth=Mathf.Lerp(focusDepth,distance,1-Mathf.Exp(-Time.deltaTime*14));
   bool steady=Vector3.Dot(lastAxis,axis)>.9994f;
   lastAxis=axis;
   match=Mathf.MoveTowards(match,steady?1:0,Time.deltaTime*(steady?6:12));
  }
  if(open==0||StoryEvents1211.RiverPlate)return;
  float best=float.MaxValue;
  for(int i=0;i<sites.Length;i++){
   if((open&(1<<i))==0||!sites[i]||!sites[i].gameObject.activeInHierarchy)continue;
   if(!VisibleSite(i,origin,16,out var at)){
    var ray=at-origin;
    if(aiming&&ray.sqrMagnitude<100&&Vector3.Dot(view.transform.forward,ray.normalized)>.984f)obstructed=true;
    continue;
   }
   float distance=Vector3.Distance(at,origin);
   var point=view.WorldToViewportPoint(at);
   if(point.z<=0||point.x<0||point.x>1||point.y<0||point.y>1)continue;
   float score=Mathf.Abs(point.x-.5f)*view.aspect+Mathf.Abs(point.y-.5f);
   if(score>=best)continue;
   best=score;subject=i;focus=point;detailDepth=distance;
   bool centered=point.z>0&&Mathf.Abs(point.x-.5f)*view.aspect<=.21f&&Mathf.Abs(point.y-.5f)<=.18f;
   framing=distance>6.4f?Exposure.Far:distance<1.35f?Exposure.Near:!centered?Exposure.Adjust:Exposure.Ready;
  }
 }
 string Adjustment()=>Lex.T(framing==Exposure.Far?"Photo.approach":framing==Exposure.Near?"Photo.back":"Photo.frame");
 void Guide(){
  if(!Guides||busy)return;
  if(aiming&&subject<0&&obstructed){
   RetroPrompt143.Draw(Label(Cmd.Camera),Lex.Key("Dir.obstacle"));
   return;
  }
  if(subject<0||framing==Exposure.None)return;
  float w=Screen.width,h=Screen.height;
  bool visible=focus.z>0&&focus.x>.03f&&focus.x<.97f&&focus.y>.08f&&focus.y<.91f;
  if(!aiming&&(!visible||framing==Exposure.Far||InteractionFocus120.Blocked()))return;
  bool ready=framing==Exposure.Ready&&aiming;
  var color=ready?new Color(.61f,1,.73f):new Color(1,.8f,.48f);
  var ink=new Color(.014f,.032f,.027f,.93f);
  if(visible){
   float x=focus.x*w,y=(1-focus.y)*h;
   float r=Mathf.Clamp(h/22,26,49);
   for(int sx=-1;sx<=1;sx+=2)for(int sy=-1;sy<=1;sy+=2){
    var p=new Vector2(x+r*sx,y+r*sy);
    void Stroke(Rect line){
     RetroPrompt143.Ink(new(line.x-1,line.y-1,line.width+2,line.height+2),ink);
     RetroPrompt143.Ink(line,color);
    }
    Stroke(new(p.x-(sx>0?9:0),p.y,10,2));
    Stroke(new(p.x,p.y-(sy>0?9:0),2,10));
   }
  }
  if(aiming&&framing==Exposure.Adjust){
   // Signed correction from the split image to the detail, including at the frame edge.
   float dx=(focus.x-.5f)*w,dy=(.5f-focus.y)*h;
   float travel=Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dy));
   for(int k=0;k<5;k++){
    float r=(h*.049f+k*h*.011f)/Mathf.Max(1,travel);
    if(r>.76f)break;
    RetroPrompt143.Ink(new(w*.5f+dx*r-2,h*.5f+dy*r-2,4,4),color);
   }
  }
  string cue=!aiming?Label(Cmd.Camera):ready?Label(Cmd.Shutter)+"  "+Lex.T("Photo.ready"):Adjustment();
  var style=RetroPrompt143.Style(TextPt(Mathf.Clamp(Mathf.RoundToInt(h/52),14,22)),color);
  style.alignment=TextAnchor.MiddleCenter;
  string label=SubjectName(subject)+"    /    "+cue;
  float length=Mathf.Min(w*.77f,style.CalcSize(Lex.Content(label)).x+28);
  float height=style.CalcHeight(Lex.Content(label),length-12)+9;
  var rect=new Rect((w-length)*.5f,h*.79f-height,length,height);
  if(aiming)RetroPrompt143.Ink(new(rect.x-2,rect.y-2,rect.width+4,rect.height+4),ready?new(.51f,.64f,.325f):Folio176.Amber);
  RetroPrompt143.Ink(rect,ink);Lex.Label(rect,label,style);
 }
 public bool AlbumOpen=>album;
 public bool Aiming=>aiming;
 public bool Capturing=>busy;
 // Keep hands and on-screen prompts out of the negative for the exposure
 // frame only. A slow disk must not make Miguel put down the camera.
 internal bool Exposing=>busy&&Time.frameCount==exposureFrame;
 int exposureFrame=-1;
 internal bool CanTeach=>Guides&&subject>=0&&framing!=Exposure.Far&&
    focus.x>.03f&&focus.x<.97f&&focus.y>.08f&&focus.y<.91f;
 internal float LastShutter {get;private set;}=-10;
 string Folder=>Campaign163.Album;
 Investigation11 story;
 bool Horizon=>story&&story.Has(5)&&story.horizonPrint;
 int Prints=>files.Count+(Horizon?1:0);
 void Refresh(){if(!story)story=FindAnyObjectByType<Investigation11>();files.Clear();if(Directory.Exists(Folder)){files.AddRange(Campaign163.Photos());files.Sort();files.Reverse();}selected=0;LoadPreview();}
 Texture2D other;
 bool comparing;
 int partner;
 Texture2D Develop(int i){
  if(i<0||i>=files.Count)return null;
  return Decode(files[i]);
 }
 internal static Texture2D Exhibit(int plate){
  string suffix=plate==4?"-river.png":"-field"+plate+".png";
  foreach(string path in Campaign163.Photos())
   if(path.EndsWith(suffix,System.StringComparison.Ordinal))return Decode(path);
  return null;
 }
 static Texture2D Decode(string file){
  Texture2D image=null;
  try{
   image=new Texture2D(2,2,TextureFormat.RGB24,false);
   if(image.LoadImage(File.ReadAllBytes(file),true))return image;
  }catch(System.Exception e){Debug.LogWarning(e.Message);}
  if(image)Destroy(image);
  return null;
 }
 void ClearPair(){if(other)Destroy(other);other=null;comparing=false;}
 void LoadPreview(){
  if(preview)Destroy(preview);
  preview=Develop(selected);
  if(comparing){ClearPair();Compare();}
 }
 internal void Compare(){
  if(!album||Prints<2)return;
  if(comparing){ClearPair();return;}
  // Prefer a related negative in a long roll. Swapping remains unrestricted.
  int preferred=Plate(selected) switch{2=>3,3=>2,4=>5,5=>4,_=>-1};
  partner=Horizon&&selected!=files.Count?files.Count:(selected+1)%Prints;
  if(preferred>=0)for(int i=0;i<Prints;i++)if(Plate(i)==preferred){partner=i;break;}
  ShowPair();
 }
 // A notebook link locates an existing exposure, even if newer free photos
 // have pushed it to the end of the roll. Opening the link alone is not proof.
 internal void SelectPlate(int plate){
  if(!album)return;
  for(int i=0;i<files.Count;i++){
   if(Plate(i)!=plate)continue;
   if(i!=selected){selected=i;LoadPreview();}
   return;
  }
 }
 internal bool CanSwap=>comparing&&Prints>2;
 internal bool Swap(){
  if(!CanSwap)return false;
  do partner=(partner+1)%Prints;while(partner==selected);
  ClearPair();ShowPair();return true;
 }
 void ShowPair(){
  if(partner<files.Count)other=Develop(partner);
  comparing=(selected==files.Count||preview)&&(partner==files.Count||other);
  if(!comparing){ClearPair();return;}
  if(Pair(2,3))CampaignDirector174.CompareMarket();
  if(RiverPair){
   Campaign163.SetInt("Colares.RiverPrint179",2);
   StoryEvents1211.Compared();
  }
 }
 // 0..3 are the existing field plates, 4 the river, 5 the archive print.
 // Never infer a match from title translations or the order of the filenames.
 int Plate(int i){
  if(i==files.Count&&Horizon)return 5;
  if(i<0||i>=files.Count)return -1;
  string path=files[i];
  if(path.EndsWith("-river.png",System.StringComparison.Ordinal))return 4;
  int tail=path.Length-11;
  if(tail>=0&&string.CompareOrdinal(path,tail,"-field",0,6)==0&&path[tail+6]>='0'&&path[tail+6]<='3')
   return path[tail+6]-'0';
  return -1;
 }
 bool Pair(int a,int b)=>comparing&&((Plate(selected)==a&&Plate(partner)==b)||(Plate(selected)==b&&Plate(partner)==a));
 bool RiverPair=>Pair(4,5)||(StoryEvents1211.Found(3)&&Campaign163.GetInt("Colares.RiverPrint179")==0&&Pair(-1,5));
 string Finding()=>Pair(2,3)?Lex.Key("Polish.sight"):
    RiverPair?Lex.Key(Campaign163.GetInt("Colares.Afterimage12")!=0?"Thread.double":"Trail.result4"):Lex.Key("Polish.unrelated");
 internal bool TwoPrints=>comparing;
 static Rect DevelopCard(Texture2D photo,Rect frame){
  var w=Mathf.Min(frame.width-18,(frame.height-18)*photo.width/photo.height);
  var h=w*photo.height/photo.width;
  var card=new Rect(frame.center.x-w*.5f,frame.center.y-h*.5f,w,h);
  RetroPrompt143.Ink(new Rect(card.x-4,card.y-4,w+10,h+11),new Color(.28f,.162f,.085f));
  RetroPrompt143.Ink(new Rect(card.x-5,card.y-5,w+10,h+10),new Color(.973f,.935f,.793f));
  GUI.DrawTexture(card,photo,ScaleMode.ScaleToFit);
  return card;
 }
 public static bool UsingCamera {get;private set;}
 public static int ClosedFrame {get;private set;}=-1;
 internal void Album(bool show){
  ClearPair();album=show;aiming=UsingCamera=false;
  if(show)Refresh();
  else if(preview){Destroy(preview);preview=null;}
 }
 internal void Flip(int direction){
  if(Prints==0)return;
  selected=(selected+Prints+direction)%Prints;LoadPreview();
 }
 static string Family(int id)=>Lex.T("Home.photo")+"  "+id.ToString("00");
 static string FamilyCaption(int id)=>Lex.T(id switch{
  0=>"Home.depart",1 or 7 or 9=>"Home.thread",2 or 6 or 12=>"Home.net",
  8 or 11=>"Home.empty",_=>"Home.table"
 });
 string PrintName(int indexOnRoll,out int house,out bool attached){
  attached=Horizon&&indexOnRoll==files.Count;
  string title=attached?story.Title(5):Path.GetFileNameWithoutExtension(files[indexOnRoll]).Split('-')[^1];
  if(title.StartsWith("field",System.StringComparison.Ordinal)&&int.TryParse(title.Substring(5),out int index)&&index>=0&&index<4)title=SubjectName(index);
  house=-1;
  if(!attached&&title.StartsWith("home",System.StringComparison.Ordinal)&&int.TryParse(title.Substring(4),out int n)&&n>=0&&n<14){
   house=n;title=Family(n);
  }
  if(title=="river")title=Lex.T("Dir.river");
  if(!attached&&title.StartsWith("signal",System.StringComparison.Ordinal)&&
     int.TryParse(title.Substring(6),out int eventId)&&eventId>=40&&eventId<AnomalyDirector.Catalog.Length)
   title=AnomalyDirector.SignalNote(eventId)??Lex.T("Photo.task");
  if(!attached&&title.Contains("_"))title=Lex.Key("Notebook.20");
  return title;
 }
 internal void LeftPrint(Rect area,GUIStyle heading,GUIStyle small,float zoom){
  var image=selected==files.Count?story.horizonPrint:preview;
  float top=Mathf.Min(54,area.height*.19f);
  Lex.Label(new(area.x,area.y,area.width,top),PrintName(selected,out _,out _),heading);
  Study(image,new(area.x,area.y+top,area.width,area.height-top-40),zoom);
  Lex.Label(new(area.x,area.yMax-36,area.width,36),Label(Cmd.Use)+"  ×"+zoom.ToString("0.0")+"    "+CaptionAt(selected),small);
 }
 internal void RightPrint(Rect area,GUIStyle heading,GUIStyle ink,float zoom){
  string title=PrintName(partner,out _,out _),note=Finding();
  if(CaptionAt(partner).Length>0)note=CaptionAt(partner)+"    "+note;
  float top=heading.CalcHeight(Lex.Content(title),area.width)+8;
  float bottom=Mathf.Max(46,ink.CalcHeight(Lex.Content(note),area.width)+12);
  float controls=Mathf.Min(40,area.height*.11f);
  float height=area.height-top-bottom-controls*2-12;
  Lex.Label(new(area.x,area.y,area.width,top),title,heading);
  Study(partner==files.Count?story.horizonPrint:other,new(area.x,area.y+top,area.width,Mathf.Max(42,height)),zoom);
  Lex.Label(new(area.x,area.yMax-bottom-2*controls-12,area.width,bottom),note,ink);
  float half=(area.width-8)*.5f,y=area.yMax-2*controls-7;
  bool prev=Notebook107.TabButton(new(area.x,y,half,controls),Lex.Key("PhotoArchive.3"));
  bool next=Notebook107.TabButton(new(area.x+half+8,y,half,controls),Lex.Key("PhotoArchive.4"));
  y+=controls+7;
  bool back=Notebook107.TabButton(new(area.x,y,CanSwap?half:area.width,controls),Label(Cmd.Camera)+"  "+Lex.Key("Trail.single"),false,true);
  bool swap=CanSwap&&Notebook107.TabButton(new(area.x+half+8,y,half,controls),Label(Cmd.Tune)+"  "+Lex.Key("Dir.swap"),false,true);
  if(prev||next)Flip(next?1:-1);
  else if(back)ClearPair();
  else if(swap)Swap();
  else return;
  GUIUtility.ExitGUI();
 }
 static void Study(Texture2D image,Rect r,float zoom){
  GUI.BeginGroup(r);
  float z=Mathf.Max(1,zoom);
  Rect card=DevelopCard(image,new Rect(r.width*(1-z)*.5f,r.height*(1-z)*.5f,r.width*z,r.height*z));
  if(z==1)Folio176.Pin(card);
  GUI.EndGroup();
 }
 internal void DrawAlbum(GUIStyle ink,float height,float zoom=1){
  if(Prints==0){Lex.Line(Lex.Key("PhotoArchive.2")+Label(Cmd.Camera)+".",ink);return;}
  GUILayout.BeginHorizontal();
  if(Notebook107.Stamp(Lex.Key("PhotoArchive.3"),101))Flip(-1);
  GUILayout.FlexibleSpace();
  string title=PrintName(selected,out int house,out bool attached);
  Lex.Line((selected+1)+" / "+Prints,ink);
  GUILayout.FlexibleSpace();
  if(Notebook107.Stamp(Lex.Key("PhotoArchive.4"),101))Flip(1);
  GUILayout.EndHorizontal();
  Lex.Line(title,ink);
  string origin=CaptionAt(selected);
  if(origin.Length!=0)Lex.Line(origin,ink);
  if(Prints>=2&&Notebook107.Stamp(Label(Cmd.Camera)+"  "+Lex.Key("Trail.compare"))){
   Compare();GUIUtility.ExitGUI();
  }
  if(attached)Lex.Line(story.Place(5),ink);
  bool echo=Plate(selected)==4&&Campaign163.GetInt("Colares.Afterimage12")!=0;
  if(echo)Lex.Line(Lex.Key((Campaign163.GetInt("Colares.Interviews1201")&1)!=0?"Thread.bento":"Thread.trace"),ink);
  if(house>=0)Lex.Line(FamilyCaption(house),ink);
  var print=attached?story.horizonPrint:preview;
  if(print){
   float controls=(origin.Length>0?ink.lineHeight+8:0)+(echo?ink.lineHeight*3:attached||house>=0?45:0)+(Prints>=2?56:0)+ink.lineHeight;
   var r=GUILayoutUtility.GetRect(100,Mathf.Max(100,height-controls),GUILayout.ExpandWidth(true));
   Study(print,r,zoom);
  }
  else Lex.Line(Lex.Key("PhotoArchive.5"),ink);
 }
 void Update(){
  Meter();
  if(missNotice&&(framing==Exposure.Ready||StoryEvents1211.Framed||!Guides))notice=0;
  if(album)return;
  if(Time.timeScale<=0||!view||!view.enabled||VillageDialogue10.Speaking){aiming=UsingCamera=false;return;}
  if(aiming&&(Tap(Cmd.Close)||Tap(Cmd.Camera))){
   ClosedFrame=Time.frameCount;aiming=UsingCamera=false;return;
  }
  if(!aiming&&Tap(Cmd.Camera)&&!InteractionFocus120.Blocked()){
   aiming=UsingCamera=true;match=0;lastAxis=view.transform.forward;aimFrame=Time.frameCount;
  }
  if(aiming&&!busy&&Time.frameCount!=aimFrame&&Tap(Cmd.Shutter))StartCoroutine(Capture(framing==Exposure.Ready?subject:-1));
 }
 // In this single fictional negative, a second exposure of the river
 // has left a broken streak and the outline of a hull in the emulsion.
 // Work inside the cropped RGB buffer. Free photos and existing files remain untouched.
 static void Afterimage(Texture2D negative,Vector2 aim){
  int w=negative.width,h=negative.height;
  if(w<64||h<40)return;
  var bytes=negative.GetRawTextureData<byte>();
  int col=Mathf.Clamp(Mathf.RoundToInt(w*(aim.x-.19f)),w/4,3*w/4);
  int y0=Mathf.Clamp(Mathf.RoundToInt(h*(aim.y-.17f)),h/5,h*2/5);
  int span=w/9;
  void Expose(int x,int y,float f){
   if((uint)x>=w||(uint)y>=h)return;
   int k=(x+y*w)*3;
   for(int c=0;c<3;c++){
    int v=bytes[k+c];
    bytes[k+c]=(byte)Mathf.Clamp(v*(1-Mathf.Abs(f))+Mathf.Max(0,f)*(c==2?175:c==1?210:226),0,255);
   }
  }
  for(int j=0;j<h/6;j++){
   float u=j/(h/6f),ripple=Mathf.Sin(j*1.91f)+Mathf.Sin(j*.183f);
   int r=Mathf.Max(1,(int)((1.85f+ripple*.8f+u)*w*.018f));
   int mid=col+(int)(ripple*w*.009f+u*span*.62f);
   for(int x=-r;x<=r;x++)
    Expose(mid+x,y0-j,(1-Mathf.Abs((float)x/r))*(1-u)*(.42f+.17f*ripple));
  }
  for(int x=-span;x<=span;x++){
   float a=(float)x/span;
   int lip=y0+Mathf.RoundToInt(h*(.011f+.032f*a*a+.008f*a));
   int depth=Mathf.RoundToInt(h*.031f*(1-a*a));
   for(int y=0;y<depth;y++)Expose(col+x,lip-y,-.76f);
   Expose(col+x,lip+1,.36f);
  }
  for(int j=0;j<h/9;j++){
   int dx=(int)(span*.12f+j*.51f);
   for(int k=0;k<Mathf.Max(1,w/238);k++)Expose(col+dx+k,y0+j,-.87f);
  }
 }
 // A third contact on the negative, exactly over the unpaired course in the water.
 // Work on the saved RGB crop, not the viewfinder, post-process or source frame.
 static void ThirdContact(Texture2D image,Vector2 aim){
  int w=image.width,h=image.height;
  int x=Mathf.RoundToInt(aim.x*w),y=Mathf.RoundToInt(aim.y*h);
  var pixels=image.GetRawTextureData<byte>();
  int height=Mathf.Max(12,h/6);
  for(int row=0;row<height;row++){
   float t=(float)row/height;
   float half=height*(t>.81f?.046f:t>.72f?.026f:.059f+.046f*(1-t));
   int bend=Mathf.RoundToInt(height*.046f*t*t);
   for(int j=-(int)half-2;j<=(int)half+2;j++){
    int px=x+j+bend,py=y+row;
    if((uint)px>=w||(uint)py>=h)continue;
    float density=Mathf.SmoothStep(0,1,(half-Mathf.Abs(j)+1)*.51f);
    float fog=Mathf.Sin(t*Mathf.PI)*.61f;
    int offset=3*(py*w+px);
    for(int c=0;c<3;c++){
     float exposed=Mathf.Lerp(pixels[offset+c],c==2?205:171,fog);
     pixels[offset+c]=(byte)Mathf.Lerp(exposed,14+c*4,density*.88f);
    }
   }
  }
 }
 // Tokens are language-independent. Old rolls with no journal entry keep their original captions.
 static readonly string[] regions={"Locations.16","Locations.18","FieldArchive.3","Desk.clinic","Desk.store",
  "FieldArchive.2","FieldArchive.0","Locations.3","FieldArchive.1","Save.port","Locations.15"};
 internal static int StampOf(string file)=>Campaign163.GetInt("Colares.Frame15."+Path.GetFileName(file));
 string CaptionAt(int index){
  if(index<0||index>=files.Count)return "";
  int stamp=StampOf(files[index]),place=(stamp&255)-1;
  if(place<0||place>=regions.Length)return "";
  return Lex.T("Narrative.55")+(stamp>>8).ToString("00")+"   /   "+Lex.T(regions[place]);
 }
 static void WriteFrame(string path,byte[] rgb,uint width,uint height){
  byte[] png=ImageConversion.EncodeArrayToPNG(rgb,UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8_UNorm,width,height);
  if(png==null||png.Length==0)throw new IOException("PNG");
  Directory.CreateDirectory(Path.GetDirectoryName(path));
  string pending=path+".part";
  try{
   File.WriteAllBytes(pending,png);
   File.Move(pending,path);
  }finally{if(File.Exists(pending))File.Delete(pending);}
 }
 void Failure(System.Exception error){
  missNotice=false;message=Lex.Key("PhotoArchive.10");Debug.LogWarning(error.Message);
  busy=false;notice=Time.time+3;
 }
 IEnumerator Capture(int plate){bool river=StoryEvents1211.Framed;
  if(river)plate=-1;
  var glimmer=river?view.WorldToViewportPoint(StoryEvents1211.FieldPoint):Vector3.zero;
  int signal=plate<0&&!river?AnomalyDirector.Negative(view):-1;
  if(signal==48)glimmer=view.WorldToViewportPoint(AnomalyDirector.Point);
  if(plate>=0&&(Campaign163.GetInt(Plates)&(1<<plate))!=0)yield break;
  string reason=StoryEvents1211.RiverPlate?Lex.Show(StoryEvents1211.RiverHint):
   subject>=0?Adjustment():obstructed?Lex.T("Dir.obstacle"):null;
  string missed=Guides&&signal<0&&!river&&plate<0&&!string.IsNullOrEmpty(reason)?Lex.T("Photo.miss")+"  ·  "+reason:null;
 var homes=signal<0&&plate<0&&!river?FindAnyObjectByType<Interaction17>():null;
 int portrait=homes?homes.Portrait(view):-1;
 missNotice=missed!=null;busy=true;exposureFrame=Time.frameCount;LastShutter=Time.time;
 int session=Campaign163.Session;
 int widthAtPress=Screen.width,heightAtPress=Screen.height;
 if(!story)story=FindAnyObjectByType<Investigation11>();
 int stamp=((story?story.StoryChapter:1)<<8)+(System.Array.IndexOf(regions,Campaign163.Region(view.transform.position))+1);
 string file=Path.Combine(Folder,Campaign163.PhotoName+(signal>=0?"-signal"+signal:river?"-river":portrait>=0?"-home"+portrait:plate<0?"":"-field"+plate)+".png");
 yield return new WaitForEndOfFrame();
 if(session!=Campaign163.Session){busy=false;yield break;}
 System.Threading.Tasks.Task job=null;
 Texture2D image=null;
 var previous=RenderTexture.active;
 try{
  if(!view||!view.isActiveAndEnabled||!RetroDisplay36.StableSurface||
     (!Application.isEditor&&!Application.isFocused)||Screen.width!=widthAtPress||Screen.height!=heightAtPress)
   throw new System.InvalidOperationException("Photo surface unavailable");
  var target=view.targetTexture;
  if(target&&!target.IsCreated())throw new System.InvalidOperationException("Photo surface lost");
  RenderTexture.active=target;
  int w=target?target.width:Screen.width,h=target?target.height:Screen.height;
  var frame=BrightFrame(Screen.width,Screen.height);
  int tw=Mathf.Clamp(Mathf.RoundToInt(frame.width*w/Screen.width),1,w);
  int th=Mathf.Clamp(Mathf.RoundToInt(frame.height*h/Screen.height),1,h);
  image=new Texture2D(tw,th,TextureFormat.RGB24,false);
  image.ReadPixels(new Rect((w-tw)/2,(h-th)/2,tw,th),0,0,false);
  if(river)Afterimage(image,new Vector2(.5f+(glimmer.x-.5f)*w/tw,.5f+(glimmer.y-.5f)*h/th));
  if(signal==48)ThirdContact(image,new Vector2(.5f+(glimmer.x-.5f)*w/tw,.5f+(glimmer.y-.5f)*h/th));
  // No Unity object crosses the thread boundary. Only one exposure can be in flight.
  byte[] pixels=image.GetRawTextureData<byte>().ToArray();
  job=System.Threading.Tasks.Task.Run(()=>WriteFrame(file,pixels,(uint)tw,(uint)th));
 }catch(System.Exception e){Failure(e);}
 finally{RenderTexture.active=previous;if(image)Destroy(image);}
 if(job==null)yield break;
 while(!job.IsCompleted)yield return null;
 busy=false;
 if(job.IsFaulted){Failure(job.Exception.GetBaseException());yield break;}
 if(session!=Campaign163.Session)yield break;
 Campaign163.SetInt("Colares.Frame15."+Path.GetFileName(file),stamp);
 Campaign163.AddPhoto(file);
 if(river){Campaign163.SetInt("Colares.Afterimage12",1);StoryEvents1211.Exposed();message=Lex.T("Photo.stored")+"  ·  "+Lex.T("Dir.river");}
 else if(signal>=0){
  AnomalyDirector.Developed(signal);
  var note=AnomalyDirector.SignalNote(signal);
  message=Lex.T("Photo.stored")+(note==null?"":"  ·  "+note);
 }else if(plate>=0){
  FindAnyObjectByType<FieldArchive134>()?.RecordSite(plate);
  Campaign163.SetInt(Plates,Campaign163.GetInt(Plates)|(1<<plate));
  message=Lex.T("Photo.stored")+"  ·  "+SubjectName(plate);subject=-1;
 }else if(portrait>=0){
  message=Family(portrait)+"  ·  "+FamilyCaption(portrait);
 }else message=missed??Lex.Key("PhotoArchive.8")+Label(Cmd.Book)+Lex.Key("PhotoArchive.9");
 Arrival159.Done(Lesson.Photo);
 if(album)Refresh();
 notice=Time.time+3;
 }
 void OnGUI(){if(Time.timeScale<=0||!view||!view.enabled)return;int depth=GUI.depth;GUI.depth=-200;
 if(aiming&&!Exposing)Viewfinder();
 Guide();
 if(!busy&&(aiming||!InteractionFocus120.Blocked())&&!VillageDialogue10.Speaking&&Time.time<notice){
  var style=RetroPrompt143.Style(TextPt(Mathf.Clamp(Screen.height/51,14,21)),new Color(.97f,.92f,.79f));
  style.wordWrap=true;style.alignment=TextAnchor.MiddleLeft;
  float width=Mathf.Min(Screen.width*.69f,style.CalcSize(Lex.Content(message)).x+25);
  float height=style.CalcHeight(Lex.Content(message),width-16)+10;
  // When the finder drops, the canoe and other contextual commands
  // reclaim the bottom row. Keep the receipt above it until it fades.
  float bottom=Screen.height*(aiming?.947f:.832f);
  var box=new Rect(aiming?18:Screen.width*.035f,bottom-height,width,height);
  RetroPrompt143.Ink(box,new Color(.023f,.034f,.026f,.91f));
  Lex.Label(new Rect(box.x+8,box.y,width-16,height),message,style);
 }
 GUI.depth=depth;}

 static Rect BrightFrame(float w,float h){
  float height=Mathf.Min(h*.72f,w*.56f),width=height*1.5f;
  return new((w-width)*.5f,(h-height)*.5f,width,height);
 }
 void Viewfinder(){
  float w=Screen.width,h=Screen.height;
  var ivory=new Color(.986f,.91f,.73f);
  float stroke=Contrast?3:2;float unit=Mathf.Max(1,h/780);
  var black=new Color(.01f,.014f,.013f,Contrast?1:.86f);
  void Rule(float x,float y,float length,float width){
   RetroPrompt143.Ink(new Rect(x-1,y-1,length+2,width+2),black);
   RetroPrompt143.Ink(new Rect(x,y,length,width),ivory);
  }
  // The optical frame confirms a field subject or a visible, still unrecorded light.
  bool locked=framing==Exposure.Ready||StoryEvents1211.Framed||Guides&&AnomalyDirector.Negative(view)>=0;
  if(Guides&&locked)ivory=new Color(.77f,.88f,.62f);
  // Split-image aid and a 35 mm bright frame. The two halves settle with
  // the optical axis, independently of whether the optional guide is enabled.
  float cx=w*.5f,cy=h*.5f,radius=24*unit;
  float split=Reduced||locked?0:Mathf.Round((1-match)*9*unit);
  Color glass=new Color(.026f,.021f,.014f,.32f);
  var frame=BrightFrame(w,h);
  float frameH=frame.height,frameW=frame.width,padX=frame.x,padY=frame.y;
  for(int side=0;side<2;side++){
   RetroPrompt143.Ink(new Rect(0,side==0?0:h-padY,w,padY),glass);
   RetroPrompt143.Ink(new Rect(side==0?0:w-padX,padY,padX,frameH),glass);
   float d=side==0?-1:1;
   Rule(cx+split*d,cy+(side==0?-radius:3),stroke,radius-3);
   Rule(cx+(side==0?-radius:4),cy,radius-4,stroke);
  }
  for(int i=0;i<32;i++){
   float angle=i*Mathf.PI/16;
   Rule(cx+Mathf.Cos(angle)*radius,cy+Mathf.Sin(angle)*radius,stroke,stroke);
  }
  float depth=framing==Exposure.Ready?detailDepth:focusDepth;
  int stop=Mathf.RoundToInt(12*Mathf.InverseLerp(0,Mathf.Log(36),Mathf.Log(1+depth)));
  for(int i=0;i<=12;i++){
   float len=unit*(stop==i?18:i%3==0?10:6);
   Rule(cx+(i-6)*unit*13,padY-len-5,stroke,len);
  }
  float half=frameW*.5f;
  for(int s=-1;s<=1;s+=2){
   float side=w/2+s*half;
   for(int k=0;k<2;k++){
    float edge=k==0?padY:h-padY;
    Rule(side-(s>0?32:0)*unit,edge,32*unit,stroke);
    Rule(side,edge-(k>0?22:0)*unit,stroke,22*unit);
   }

  }
  var style=RetroPrompt143.Style(TextPt(Mathf.RoundToInt(15*unit)),ivory);
  style.alignment=TextAnchor.MiddleCenter;
  string hint=Label(Cmd.Shutter)+Lex.Key("PhotoArchive.11")+Label(Cmd.Camera)+Lex.Key("PhotoArchive.12");
  float width=Mathf.Min(half*1.7f,style.CalcSize(Lex.Content(hint)).x+28);
  float height=style.CalcHeight(Lex.Content(hint),width-16)+12;
  if(Guides&&StoryEvents1211.RiverPlate){
   hint=StoryEvents1211.Framed?Label(Cmd.Shutter)+"   "+Lex.T("Photo.ready"):Lex.Show(StoryEvents1211.RiverHint??Lex.Key("Photo.frame"));
   width=Mathf.Min(w*.7f,style.CalcSize(Lex.Content(hint)).x+32);
   height=style.CalcHeight(Lex.Content(hint),width-16)+12;
  }else if(Guides&&subject>=0){
   hint=Lex.T("Photo.task");width=Mathf.Min(w*.61f,style.CalcSize(Lex.Content(hint)).x+36);
   height=style.CalcHeight(Lex.Content(hint),width-15)+12;
  }
  string range=depth>30?"∞":Mathf.Max(.1f,depth).ToString("0.0")+" m";
  Lex.Label(new Rect(w-177,h-52,160,36),"35 mm    "+range,style);
  var zone=new Rect(18,17,width,height);
  RetroPrompt143.Ink(zone,black);Lex.Label(zone,hint,style);
  // Mechanical counter and perforations are outside the exposed area.
  float advance=Reduced?0:1-Mathf.SmoothStep(0,1,(Time.time-LastShutter-.11f)/.29f);
  float strip=padY+frameH+12*unit;
  float baseX=padX+frameW*.76f;
  for(int i=0;i<9;i++){
   float px=baseX+(i-advance)*unit*12;
   Rule(px,strip,6*unit,4*unit);
  }
  Lex.Label(new Rect(baseX-24*unit,strip+5*unit,154*unit,31*unit),
   "ASA 400    "+(Campaign163.ExposureCount%36+1).ToString("00"),style);
  if(locked&&Guides){
   string evidence=StoryEvents1211.Framed?Lex.T("Dir.river"):subject>=0?SubjectName(subject):Lex.T("Photo.ready");
   Lex.Label(new Rect(padX+frameW*.21f,strip,frameW*.5f,36*unit),evidence,style);
  }
  float closing=1-Mathf.Clamp01((Time.time-LastShutter)/.16f);
  if(closing>0&&!Reduced&&!AmbientSound130.ReduceFlashes)
   RetroPrompt143.Ink(new Rect(0,0,w,h),new Color(0,0,0,.57f*closing));
 }
 void OnDisable(){ClearPair();StopAllCoroutines();aiming=UsingCamera=false;album=false;busy=false;if(preview)Destroy(preview);preview=null;}
 void OnDestroy(){if(preview)Destroy(preview);}
}
}