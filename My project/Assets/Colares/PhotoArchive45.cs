using UnityEngine;
using UnityEngine.InputSystem;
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
 Investigation11 investigation;
 string Folder=>Path.Combine(Application.persistentDataPath,"Photographs");
 void Start(){investigation=FindFirstObjectByType<Investigation11>();}
 void Refresh(){files.Clear();if(Directory.Exists(Folder)){files.AddRange(Directory.GetFiles(Folder,"*.png"));files.Sort();files.Reverse();}selected=0;LoadPreview();}
 void LoadPreview(){if(preview)Destroy(preview);preview=null;if(files.Count==0)return;try{preview=new Texture2D(2,2);if(!preview.LoadImage(File.ReadAllBytes(files[selected]))) {Destroy(preview);preview=null;}}catch(System.Exception e){Debug.LogWarning(e.Message);}}
 void Update(){if(Inventory1202.IsOpen)return;if(Time.timeScale<=0||!view||!view.enabled||VillageDialogue10.Speaking){aiming=false;album=false;return;}var k=Keyboard.current;if(k==null)return;if(investigation&&investigation.JournalOpen){aiming=false;album=false;return;}
 if(k.oKey.wasPressedThisFrame){album=!album;aiming=false;if(album)Refresh();}
 if(album){if(k.escapeKey.wasPressedThisFrame){album=false;return;}if(files.Count>0&&(k.leftArrowKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame)){selected=(selected+(k.rightArrowKey.wasPressedThisFrame?1:files.Count-1))%files.Count;LoadPreview();}return;}
 if(k.pKey.wasPressedThisFrame)aiming=!aiming;
 var mouse=Mouse.current;if(aiming&&!busy&&mouse!=null&&mouse.leftButton.wasPressedThisFrame)StartCoroutine(Capture());
 }
 IEnumerator Capture(){busy=true;yield return new WaitForEndOfFrame();Texture2D image=null;var previous=RenderTexture.active;try{Directory.CreateDirectory(Folder);var target=view.targetTexture;if(target){RenderTexture.active=target;image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();}else{image=ScreenCapture.CaptureScreenshotAsTexture();}string file=Path.Combine(Folder,System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".png");File.WriteAllBytes(file,image.EncodeToPNG());message="Fotografia arquivada.";}catch(System.Exception e){message="Falha ao fotografar.";Debug.LogWarning(e.Message);}finally{RenderTexture.active=previous;if(image)Destroy(image);busy=false;}notice=Time.time+3;}
 void Ink(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void OnGUI(){if(Time.timeScale<=0||!view||!view.enabled)return;int depth=GUI.depth;GUI.depth=-200;
 if(album){Ink(new Rect(15,15,Screen.width-30,Screen.height-30),new Color(.025f,.04f,.035f,.98f));Ink(new Rect(15,15,Screen.width-30,2),new Color(.75f,.68f,.49f));var heading=new GUIStyle(GUI.skin.label){fontSize=20,fontStyle=FontStyle.Bold};heading.normal.textColor=new Color(.9f,.84f,.68f);GUI.Label(new Rect(40,25,Screen.width-80,32),"ARQUIVO FOTOGRÁFICO / COLARES 1977",heading);if(preview){Ink(new Rect(40,65,Screen.width-80,Screen.height-155),new Color(.09f,.11f,.085f));GUI.DrawTexture(new Rect(50,75,Screen.width-100,Screen.height-175),preview,ScaleMode.ScaleToFit);GUI.Label(new Rect(40,Screen.height-65,Screen.width-80,30),(selected+1)+" / "+files.Count+" | Setas: navegar | O / ESC: fechar");}else GUI.Label(new Rect(40,65,400,30),"Nenhuma fotografia arquivada.");}
 else if(aiming){float w=Screen.width*.65f,h=Screen.height*.65f,x=(Screen.width-w)/2,y=(Screen.height-h)/2;var old=GUI.color;GUI.color=new Color(.85f,.85f,.75f,.8f);GUI.DrawTexture(new Rect(x,y,w,1),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x,y+h,w,1),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x,y,1,h),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x+w,y,1,h),Texture2D.whiteTexture);GUI.color=old;GUI.Label(new Rect(x+12,y+12,w-24,30),"VISOR | Clique esquerdo: fotografar | P: guardar");GUI.Label(new Rect(Screen.width/2-8,Screen.height/2-12,30,30),"+");}
 if(Time.time<notice)GUI.Label(new Rect(20,Screen.height-80,Screen.width-40,30),message);GUI.depth=depth;}
 void OnDisable(){StopAllCoroutines();aiming=false;album=false;busy=false;if(preview)Destroy(preview);preview=null;}
 void OnDestroy(){if(preview)Destroy(preview);}
}
}