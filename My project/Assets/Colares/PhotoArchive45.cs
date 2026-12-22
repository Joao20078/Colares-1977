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
 public bool AlbumOpen=>album;
 public bool Aiming=>aiming;
 public bool Capturing=>busy;
 internal float LastShutter {get;private set;}=-10;
 string Folder=>Campaign163.Album;
 void Refresh(){files.Clear();if(Directory.Exists(Folder)){files.AddRange(Campaign163.Photos());files.Sort();files.Reverse();}selected=0;LoadPreview();}
 void LoadPreview(){if(preview)Destroy(preview);preview=null;if(files.Count==0)return;try{preview=new Texture2D(2,2);if(!preview.LoadImage(File.ReadAllBytes(files[selected]))) {Destroy(preview);preview=null;}}catch(System.Exception e){Debug.LogWarning(e.Message);}}
 public static bool UsingCamera {get;private set;}
 public static int ClosedFrame {get;private set;}=-1;
 internal void Album(bool show){
  album=show;aiming=UsingCamera=false;
  if(show)Refresh();
  else if(preview){Destroy(preview);preview=null;}
 }
 internal void Flip(int direction){
  if(files.Count==0)return;
  selected=(selected+files.Count+direction)%files.Count;LoadPreview();
 }
 internal void DrawAlbum(GUIStyle ink,float height){
  if(files.Count==0){Lex.Line(Lex.Key("PhotoArchive.2")+Label(Cmd.Camera)+".",ink);return;}
  GUILayout.BeginHorizontal();
  if(Lex.Button(Lex.Key("PhotoArchive.3"),GUILayout.Width(110)))Flip(-1);
  GUILayout.FlexibleSpace();
  Lex.Line((selected+1)+" / "+files.Count+"   •   "+Path.GetFileNameWithoutExtension(files[selected]).Split('-')[^1],ink);
  GUILayout.FlexibleSpace();
  if(Lex.Button(Lex.Key("PhotoArchive.4"),GUILayout.Width(110)))Flip(1);
  GUILayout.EndHorizontal();
  if(preview)GUI.DrawTexture(GUILayoutUtility.GetRect(100,Mathf.Max(130,height),GUILayout.ExpandWidth(true)),preview,ScaleMode.ScaleToFit);
  else Lex.Line(Lex.Key("PhotoArchive.5"),ink);
 }
 void Update(){
  if(album)return;
  if(Time.timeScale<=0||!view||!view.enabled||VillageDialogue10.Speaking){aiming=UsingCamera=false;return;}
  if(aiming&&(Tap(Cmd.Close)||Tap(Cmd.Camera))){
   ClosedFrame=Time.frameCount;aiming=UsingCamera=false;return;
  }
  if(!aiming&&Tap(Cmd.Camera)&&!InteractionFocus120.Blocked())aiming=UsingCamera=true;
  if(aiming&&!busy&&Tap(Cmd.Shutter))StartCoroutine(Capture());
 }
 IEnumerator Capture(){busy=true;LastShutter=Time.time;yield return new WaitForEndOfFrame();Texture2D image=null;var previous=RenderTexture.active;try{Directory.CreateDirectory(Folder);var target=view.targetTexture;if(target){RenderTexture.active=target;image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();}else{image=ScreenCapture.CaptureScreenshotAsTexture();}string file=Path.Combine(Folder,Campaign163.PhotoName+".png");File.WriteAllBytes(file,image.EncodeToPNG());Campaign163.AddPhoto(file);message=Lex.Key("PhotoArchive.8")+Label(Cmd.Book)+Lex.Key("PhotoArchive.9");Arrival159.Done(Lesson.Photo);}catch(System.Exception e){message=Lex.Key("PhotoArchive.10");Debug.LogWarning(e.Message);}finally{RenderTexture.active=previous;if(image)Destroy(image);busy=false;}notice=Time.time+3;}
 void OnGUI(){if(Time.timeScale<=0||!view||!view.enabled)return;int depth=GUI.depth;GUI.depth=-200;
 if(aiming&&!busy)Viewfinder();
 if(!InteractionFocus120.Blocked()&&!VillageDialogue10.Speaking&&Time.time<notice)Lex.Label(new Rect(20,Screen.height-80,Screen.width-40,30),message);GUI.depth=depth;}
 void Viewfinder(){
  float w=Screen.width,h=Screen.height;
  var ivory=new Color(.986f,.91f,.73f);
  float stroke=Contrast?3:2;float unit=Mathf.Max(1,h/780);
  var black=new Color(.01f,.014f,.013f,Contrast?1:.86f);
  void Rule(float x,float y,float length,float width){
   RetroPrompt143.Ink(new Rect(x-1,y-1,length+2,width+2),black);
   RetroPrompt143.Ink(new Rect(x,y,length,width),ivory);
  }
  float half=Mathf.Min(w*.38f,h*.695f);
  for(int s=-1;s<=1;s+=2){
   float side=w/2+s*half;
   for(int k=0;k<2;k++){
    float edge=h*(k==0?.14f:.815f);
    Rule(side-(s>0?32:0)*unit,edge,32*unit,stroke);
    Rule(side,edge-(k>0?22:0)*unit,stroke,22*unit);
   }
   Rule(w/2+s*20*unit,h/2-8*unit,stroke,16*unit);
   Rule(w/2+(s>0?4:-14)*unit,h/2,10*unit,stroke);
  }
  var style=RetroPrompt143.Style(TextPt(Mathf.RoundToInt(15*unit)),ivory);
  style.alignment=TextAnchor.MiddleCenter;
  string hint=Label(Cmd.Shutter)+Lex.Key("PhotoArchive.11")+Label(Cmd.Camera)+Lex.Key("PhotoArchive.12");
  float width=Mathf.Min(half*1.7f,style.CalcSize(Lex.Content(hint)).x+28);
  float height=style.CalcHeight(Lex.Content(hint),width-16)+12;
  var zone=new Rect((w-width)*.5f,h*.13f-height,width,height);
  RetroPrompt143.Ink(zone,black);Lex.Label(zone,hint,style);
  float closing=1-Mathf.Clamp01((Time.time-LastShutter)/.16f);
  if(closing>0&&!Reduced&&!AmbientSound130.ReduceFlashes)
   RetroPrompt143.Ink(new Rect(0,0,w,h),new Color(0,0,0,.57f*closing));
 }
 void OnDisable(){StopAllCoroutines();aiming=UsingCamera=false;album=false;busy=false;if(preview)Destroy(preview);preview=null;}
 void OnDestroy(){if(preview)Destroy(preview);}
}
}