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
 string Folder=>Path.Combine(Application.persistentDataPath,"Photographs");
 void Refresh(){files.Clear();if(Directory.Exists(Folder)){files.AddRange(Directory.GetFiles(Folder,"*.png"));files.Sort();files.Reverse();}selected=0;LoadPreview();}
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
  if(files.Count==0){GUILayout.Label("Nenhuma fotografia arquivada. Prepare a câmera com "+Label(Cmd.Camera)+".",ink);return;}
  GUILayout.BeginHorizontal();
  if(GUILayout.Button("‹  Anterior",GUILayout.Width(110)))Flip(-1);
  GUILayout.FlexibleSpace();
  GUILayout.Label((selected+1)+" / "+files.Count+"   •   "+Path.GetFileNameWithoutExtension(files[selected]),ink);
  GUILayout.FlexibleSpace();
  if(GUILayout.Button("Seguinte  ›",GUILayout.Width(110)))Flip(1);
  GUILayout.EndHorizontal();
  if(preview)GUI.DrawTexture(GUILayoutUtility.GetRect(100,Mathf.Max(130,height),GUILayout.ExpandWidth(true)),preview,ScaleMode.ScaleToFit);
  else GUILayout.Label("Não foi possível ler esta fotografia.",ink);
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
 IEnumerator Capture(){busy=true;yield return new WaitForEndOfFrame();Texture2D image=null;var previous=RenderTexture.active;try{Directory.CreateDirectory(Folder);var target=view.targetTexture;if(target){RenderTexture.active=target;image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();}else{image=ScreenCapture.CaptureScreenshotAsTexture();}string file=Path.Combine(Folder,System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".png");File.WriteAllBytes(file,image.EncodeToPNG());message="Fotografia arquivada • "+Label(Cmd.Book)+" / Fotos";Arrival159.Done(Lesson.Photo);}catch(System.Exception e){message="Falha ao fotografar.";Debug.LogWarning(e.Message);}finally{RenderTexture.active=previous;if(image)Destroy(image);busy=false;}notice=Time.time+3;}
 void OnGUI(){if(Time.timeScale<=0||!view||!view.enabled)return;int depth=GUI.depth;GUI.depth=-200;
 if(aiming&&!busy){float w=Screen.width*.65f,h=Screen.height*.65f,x=(Screen.width-w)/2,y=(Screen.height-h)/2;var old=GUI.color;GUI.color=new Color(.85f,.85f,.75f,.8f);GUI.DrawTexture(new Rect(x,y,w,1),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x,y+h,w,1),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x,y,1,h),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x+w,y,1,h),Texture2D.whiteTexture);GUI.color=old;GUI.Label(new Rect(x+12,y+12,w-24,30),Label(Cmd.Shutter)+" • fotografar     "+Label(Cmd.Camera)+" • guardar",RetroPrompt143.Style(TextPt(14),Color.white));GUI.Label(new Rect(Screen.width/2-8,Screen.height/2-12,30,30),"+");}
 if(!InteractionFocus120.Blocked()&&!VillageDialogue10.Speaking&&Time.time<notice)GUI.Label(new Rect(20,Screen.height-80,Screen.width-40,30),message);GUI.depth=depth;}
 void OnDisable(){StopAllCoroutines();aiming=UsingCamera=false;album=false;busy=false;if(preview)Destroy(preview);preview=null;}
 void OnDestroy(){if(preview)Destroy(preview);}
}
}