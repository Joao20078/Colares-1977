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
 static string SubjectName(int i)=>Lex.T("Photo."+i);
 internal static string Caption(int i){
  if((Campaign163.GetInt(Plates)&(1<<i))!=0)return Lex.T("Photo.stored")+"  ·  "+SubjectName(i);
  return Guides?Label(Cmd.Camera)+"   "+Lex.T("Photo.task")+"  ·  "+SubjectName(i):null;
 }
 int subject=-1;
 bool obstructed,missNotice;
 float match,focusDepth;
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
  int open=Campaign163.GetInt("colares.fieldarchive134")&~Campaign163.GetInt(Plates)&15;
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
   if(point.z<=0)continue;
   float score=Mathf.Abs(point.x-.5f)*view.aspect+Mathf.Abs(point.y-.5f);
   if(score>=best)continue;
   best=score;subject=i;focus=point;
   bool centered=point.z>0&&Mathf.Abs(point.x-.5f)*view.aspect<=.16f&&Mathf.Abs(point.y-.5f)<=.14f;
   framing=distance>6.4f?Exposure.Far:distance<1.35f?Exposure.Near:!centered?Exposure.Adjust:Exposure.Ready;
  }
 }
 string Adjustment()=>Lex.T(framing==Exposure.Far?"Photo.approach":framing==Exposure.Near?"Photo.back":"Photo.frame");
 void Guide(){
  if(!Guides||subject<0||busy||framing==Exposure.None)return;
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
  Texture2D image=null;
  try{
   image=new Texture2D(2,2,TextureFormat.RGB24,false);
   if(image.LoadImage(File.ReadAllBytes(files[i]),true))return image;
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
  partner=Horizon&&selected!=files.Count?files.Count:(selected+1)%Prints;
  ShowPair();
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
  // Only this pair establishes the discrepancy in Francisca's time of arrival.
  // Any two photographs can still be studied in the original notebook.
  int negative=selected==files.Count?partner:partner==files.Count?selected:-1;
  if(negative>=0&&files[negative].EndsWith("-river.png",System.StringComparison.Ordinal))
   Campaign163.SetInt("Colares.RiverPrint179",2);
  StoryEvents1211.Compared();
 }
 static void DevelopCard(Texture2D photo,Rect frame){
  var w=Mathf.Min(frame.width-18,(frame.height-18)*photo.width/photo.height);
  var h=w*photo.height/photo.width;
  var card=new Rect(frame.center.x-w*.5f,frame.center.y-h*.5f,w,h);
  RetroPrompt143.Ink(new Rect(card.x-4,card.y-4,w+10,h+11),new Color(.28f,.162f,.085f));
  RetroPrompt143.Ink(new Rect(card.x-5,card.y-5,w+10,h+10),new Color(.973f,.935f,.793f));
  GUI.DrawTexture(card,photo,ScaleMode.ScaleToFit);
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
 internal void DrawAlbum(GUIStyle ink,float height,float zoom=1){
  if(Prints==0){Lex.Line(Lex.Key("PhotoArchive.2")+Label(Cmd.Camera)+".",ink);return;}
  GUILayout.BeginHorizontal();
  if(Notebook107.Stamp(Lex.Key("PhotoArchive.3"),101))Flip(-1);
  GUILayout.FlexibleSpace();
  bool attached=Horizon&&selected==files.Count;
  string title=attached?story.Title(5):Path.GetFileNameWithoutExtension(files[selected]).Split('-')[^1];
  if(title.StartsWith("field",System.StringComparison.Ordinal)&&int.TryParse(title.Substring(5),out int index)&&index>=0&&index<4)title=SubjectName(index);
  int house=-1;
  if(!attached&&title.StartsWith("home",System.StringComparison.Ordinal)&&int.TryParse(title.Substring(4),out int n)&&n>=0&&n<14){
   house=n;title=Family(n);
  }
  if(title=="river")title=Lex.T("Dir.river");
  if(!attached&&title.StartsWith("signal",System.StringComparison.Ordinal)&&
     int.TryParse(title.Substring(6),out int eventId)&&eventId>=40&&eventId<AnomalyDirector.Catalog.Length)
   title=AnomalyDirector.SignalNote(eventId)??Lex.T("Photo.task");
  if(!attached&&title.Contains("_"))title=Lex.Key("Notebook.20");
  Lex.Line((selected+1)+" / "+Prints,ink);
  GUILayout.FlexibleSpace();
  if(Notebook107.Stamp(Lex.Key("PhotoArchive.4"),101))Flip(1);
  GUILayout.EndHorizontal();
  Lex.Line(title,ink);
  if(Prints>=2&&Notebook107.Stamp(Label(Cmd.Camera)+"  "+Lex.Key(comparing?"Trail.single":"Trail.compare")))Compare();
  if(CanSwap&&Notebook107.Stamp(Label(Cmd.Tune)+"  "+Lex.Key("Dir.swap")))Swap();
  if(attached&&!comparing)Lex.Line(story.Place(5),ink);
  if(house>=0&&!comparing)Lex.Line(FamilyCaption(house),ink);
  // The campaign print is a shared asset. Never pass it to Destroy(preview).
  var print=attached?story.horizonPrint:preview;
  if(print){
   var r=GUILayoutUtility.GetRect(100,Mathf.Max(119,height-(attached||house>=0?45:0)-(Prints>=2?56:0)-(CanSwap?40:0)-ink.lineHeight),GUILayout.ExpandWidth(true));
   if(!comparing){
    GUI.BeginGroup(r);
    float z=Mathf.Max(1,zoom);
    var enlarged=new Rect(r.width*(1-z)*.5f,r.height*(1-z)*.5f,r.width*z,r.height*z);
    DevelopCard(print,enlarged);
    if(z==1)Folio176.Pin(new Rect(0,5,r.width-9,r.height));
    GUI.EndGroup();
   }
   else{
    r.width*=.5f;DevelopCard(print,r);r.x+=r.width;
    DevelopCard(partner==files.Count?story.horizonPrint:other,r);
    if(StoryEvents1211.Found(4))Lex.Line(Lex.Key("Trail.result4"),ink);
   }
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
 IEnumerator Capture(int plate){bool river=StoryEvents1211.Framed;
  if(river)plate=-1;
  int signal=plate<0&&!river?AnomalyDirector.Negative(view):-1;
  if(plate>=0&&(Campaign163.GetInt(Plates)&(1<<plate))!=0)yield break;
  string reason=StoryEvents1211.RiverPlate?Lex.Show(StoryEvents1211.RiverHint):
   subject>=0?Adjustment():obstructed?Lex.T("Dir.obstacle"):null;
  string missed=Guides&&signal<0&&!river&&plate<0&&!string.IsNullOrEmpty(reason)?Lex.T("Photo.miss")+"  ·  "+reason:null;
 var homes=signal<0&&plate<0&&!river?FindAnyObjectByType<Interaction17>():null;
 int portrait=homes?homes.Portrait(view):-1;
 missNotice=missed!=null;busy=true;LastShutter=Time.time;yield return new WaitForEndOfFrame();Texture2D image=null;var previous=RenderTexture.active;try{Directory.CreateDirectory(Folder);var target=view.targetTexture;if(target){RenderTexture.active=target;image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();}else{image=ScreenCapture.CaptureScreenshotAsTexture();}string file=Path.Combine(Folder,Campaign163.PhotoName+(signal>=0?"-signal"+signal:river?"-river":portrait>=0?"-home"+portrait:plate<0?"":"-field"+plate)+".png");
 File.WriteAllBytes(file,image.EncodeToPNG());
 Campaign163.AddPhoto(file);
 if(river){StoryEvents1211.Exposed();message=Lex.T("Photo.stored")+"  ·  "+Lex.T("Dir.river");}
 else if(signal>=0){
  AnomalyDirector.Developed(signal);
  var note=AnomalyDirector.SignalNote(signal);
  message=Lex.T("Photo.stored")+(note==null?"":"  ·  "+note);
 }else if(plate>=0){
  Campaign163.SetInt(Plates,Campaign163.GetInt(Plates)|(1<<plate));
  message=Lex.T("Photo.stored")+"  ·  "+SubjectName(plate);subject=-1;
 }else if(portrait>=0){
  message=Family(portrait)+"  ·  "+FamilyCaption(portrait);
 }else message=missed??Lex.Key("PhotoArchive.8")+Label(Cmd.Book)+Lex.Key("PhotoArchive.9");
 Arrival159.Done(Lesson.Photo);}catch(System.Exception e){missNotice=false;message=Lex.Key("PhotoArchive.10");Debug.LogWarning(e.Message);}finally{RenderTexture.active=previous;if(image)Destroy(image);busy=false;}notice=Time.time+3;}
 void OnGUI(){if(Time.timeScale<=0||!view||!view.enabled)return;int depth=GUI.depth;GUI.depth=-200;
 if(aiming&&!busy)Viewfinder();
 Guide();
 if(!busy&&(aiming||!InteractionFocus120.Blocked())&&!VillageDialogue10.Speaking&&Time.time<notice){
  var style=RetroPrompt143.Style(TextPt(Mathf.Clamp(Screen.height/51,14,21)),new Color(.97f,.92f,.79f));
  style.wordWrap=true;style.alignment=TextAnchor.MiddleLeft;
  float width=Mathf.Min(Screen.width*.69f,style.CalcSize(Lex.Content(message)).x+25);
  float height=style.CalcHeight(Lex.Content(message),width-16)+10;
  var box=new Rect(18,Screen.height*.947f-height,width,height);
  RetroPrompt143.Ink(box,new Color(.023f,.034f,.026f,.91f));
  Lex.Label(new Rect(box.x+8,box.y,width-16,height),message,style);
 }
 GUI.depth=depth;}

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
  float frameH=Mathf.Min(h*.72f,w*.56f),frameW=frameH*1.5f;
  float padX=(w-frameW)*.5f,padY=(h-frameH)*.5f;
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
  int stop=Mathf.RoundToInt(12*Mathf.InverseLerp(0,Mathf.Log(36),Mathf.Log(1+focusDepth)));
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
  if(Guides&&subject>=0){
   hint=Lex.T("Photo.task");width=Mathf.Min(w*.61f,style.CalcSize(Lex.Content(hint)).x+36);
   height=style.CalcHeight(Lex.Content(hint),width-15)+12;
  }
  string range=focusDepth>30?"∞":Mathf.Max(.1f,focusDepth).ToString("0.0")+" m";
  Lex.Label(new Rect(w-177,h-52,160,36),"35 mm    "+range,style);
  var zone=new Rect(18,17,width,height);
  RetroPrompt143.Ink(zone,black);Lex.Label(zone,hint,style);
  float closing=1-Mathf.Clamp01((Time.time-LastShutter)/.16f);
  if(closing>0&&!Reduced&&!AmbientSound130.ReduceFlashes)
   RetroPrompt143.Ink(new Rect(0,0,w,h),new Color(0,0,0,.57f*closing));
 }
 void OnDisable(){ClearPair();StopAllCoroutines();aiming=UsingCamera=false;album=false;busy=false;if(preview)Destroy(preview);preview=null;}
 void OnDestroy(){if(preview)Destroy(preview);}
}
}