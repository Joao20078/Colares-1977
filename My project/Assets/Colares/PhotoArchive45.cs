using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;
namespace Colares {
public sealed class PhotoArchive45 : MonoBehaviour {
 public Camera view;
 float notice;
 string message;
 int count;
 void Update(){if(Time.timeScale<=0||!view||!view.enabled||VillageDialogue10.Speaking)return;var k=Keyboard.current;if(k==null||!k.pKey.wasPressedThisFrame)return;var inv=FindFirstObjectByType<Investigation11>();if(inv&&inv.JournalOpen)return;try{string folder=Path.Combine(Application.persistentDataPath,"Photographs");Directory.CreateDirectory(folder);string file=Path.Combine(folder,System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".png");ScreenCapture.CaptureScreenshot(file);count++;message="Fotografia solicitada | "+count;}catch(System.Exception e){message="Não foi possível fotografar.";Debug.LogWarning(e.Message);}notice=Time.time+3;}
 void OnGUI(){if(Time.timeScale<=0||!view||!view.enabled)return;if(Time.time<notice)GUI.Label(new Rect(20,Screen.height-80,Screen.width-40,30),message);}
}
}