using UnityEngine;
using static Colares.Controls159;
using UnityEngine.SceneManagement;
namespace Colares {
[DefaultExecutionOrder(-100)]
public sealed partial class Menu16 : MonoBehaviour {
 public Investigation11 investigation;
 public Camera gameplay;
 int page=1,returnPage=1;
 float scale=1,grain;
 bool snap;
 int filter;
 RetroDisplay36 display;
 public static bool FreeExploration {get;private set;}
 bool free;
 float oldTime=1;
 CursorLockMode oldLock;
 bool oldVisible;
 bool paused;
 public bool InTitle=>paused&&(page==1||page==6||((page==3||page==4||page==5||page==7)&&returnPage==1));
 float sensitivity=.12f,motion=.35f;
 int tab,selection;
 AudioSource menuAudio; AudioClip tick;
 int audibleSelection=-1,audiblePage=-1;
 float transition=1;
 int confirmation,pending;
 float startAt,saveUntil;
 Cinematic15 cinema;
 Material nightPrint;
 Camera backdrop; RenderTexture backdropTexture; float menuClock;
 void OnDestroy(){DropAlbum();Campaign163.Close();ReleaseBackdrop();if(tick)Destroy(tick);if(screen)Destroy(screen.gameObject);
  if(nightPrint)Destroy(nightPrint);
  if(shade)Destroy(shade);if(serif)Destroy(serif);}
 void Awake(){
 cinema=FindAnyObjectByType<Cinematic15>();
 free=FreeExploration=PlayerPrefs.GetInt("Colares.FreeExploration",0)!=0;
 menuAudio=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(menuAudio,AmbientSound130.Bus.Interface);menuAudio.playOnAwake=false;menuAudio.spatialBlend=0;menuAudio.ignoreListenerPause=true;menuAudio.volume=.18f;tick=AudioClip.Create("Archive navigation",1323,1,22050,false);var samples=new float[1323];for(int i=0;i<samples.Length;i++){float t=i/22050f;samples[i]=Mathf.Sin(t*680*2*Mathf.PI)*Mathf.Exp(-t*95)*.35f;}tick.SetData(samples,0);
 InitScreen();Campaign163.Scan();
 sensitivity=PlayerPrefs.GetFloat("Colares.Sensitivity",.12f);motion=PlayerPrefs.GetFloat("Colares.CameraMotion",.35f);
 snap=PlayerPrefs.GetInt("Colares.Snap",1)>0;grain=PlayerPrefs.GetFloat("Colares.Grain",.15f);
 scale=PlayerPrefs.GetFloat("Colares.Scale",1);
 filter=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Filter",0),0,2);
 display=FindFirstObjectByType<RetroDisplay36>();
 AudioListener.volume=1;QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt("Colares.Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1),true);StartVideo();
 if(gameplay){gameplay.fieldOfView=View176.Active.fov;gameplay.farClipPlane=View176.Active.distance;}
 Pause();
 }
 void ReleaseBackdrop(){if(backdrop){backdrop.enabled=false;backdrop.targetTexture=null;Destroy(backdrop.gameObject);backdrop=null;}if(backdropTexture){backdropTexture.Release();Destroy(backdropTexture);backdropTexture=null;}}
 void UpdateBackdrop(){bool main=InTitle||ShowingCredits||pending!=0;if(!main){ReleaseBackdrop();return;}if(!backdrop){var obj=new GameObject("RC55 Menu camera");backdrop=obj.AddComponent<Camera>();backdrop.enabled=false;backdrop.cullingMask=gameplay?gameplay.cullingMask:~0;backdrop.clearFlags=CameraClearFlags.Skybox;backdrop.backgroundColor=new Color(.025f,.04f,.06f);backdrop.fieldOfView=52;backdrop.farClipPlane=180;backdrop.allowMSAA=false;backdrop.allowHDR=false;}
 // The PSX village is the only low-resolution layer. Keep a 16:9 negative for the title crop.
 int h=Mathf.Clamp(Mathf.RoundToInt(Mathf.Max(Screen.height,Screen.width*9f/16)*.75f),540,900);
 if(!backdropTexture||backdropTexture.height!=h){
  backdrop.targetTexture=null;
  if(backdropTexture){backdropTexture.Release();Destroy(backdropTexture);}
  backdropTexture=new RenderTexture(Mathf.RoundToInt(h*16f/9),h,24){filterMode=FilterMode.Point};
  backdrop.targetTexture=backdropTexture;backdrop.enabled=true;
 }
 menuClock+=Time.unscaledDeltaTime;
 if(ShowingCredits||pending!=0){ReelCamera();return;}
 float t=Reduced?0:menuClock*.105f;
 backdrop.transform.position=new Vector3(-68.3f+.31f*Mathf.Sin(t),1.87f+.042f*Mathf.Cos(t),-39+.48f*Mathf.Sin(t*.72f));
 backdrop.transform.LookAt(new Vector3(-59.4f,1.56f,-26.5f+.32f*Mathf.Sin(t*.83f)));
 }
 void Pause(){if(paused)return;AmbientSound130.Play(AmbientSound130.Cue.Pause,AmbientSound130.Bus.Interface);paused=true;oldTime=Time.timeScale;oldLock=Cursor.lockState;oldVisible=Cursor.visible;Time.timeScale=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Resume(){if(!paused)return;var player=FindFirstObjectByType<FoundationPlayer>();if(player){player.sensitivity=sensitivity;player.cameraMotion=Reduced?0:motion;}paused=false;page=0;splash=false;if(screen)screen.enabled=false;Time.timeScale=oldTime;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){
  if(page==8){
   if(!Notebook107.IsOpen){Desk=false;Go(2,editedBack);Consume();}
   return;
  }
  if(page!=0){Navigate();return;}
  if(Tap(Cmd.Close)){
   if(PhotoArchive45.UsingCamera||PhotoArchive45.ClosedFrame==Time.frameCount||(cinema&&cinema.Playing)||Cinematic15.ClosedFrame==Time.frameCount||OptionalArchive68.ClosedFrame==Time.frameCount||FieldArchive134.IsOpen||FieldArchive134.ClosedFrame==Time.frameCount||Inventory1202.IsOpen||Inventory1202.ClosedFrame==Time.frameCount||Locations1213.IsOpen||Locations1213.ClosedFrame==Time.frameCount||VillageDialogue10.ClosedFrame==Time.frameCount|| (investigation&&investigation.JournalOpen)||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount)return;
   hasPrint=PrintView();Go(2);Pause();
  }
 }
 void LateUpdate(){CheckpointTick();if(page!=audiblePage){transition=1;audiblePage=page;audibleSelection=selection;}else if(page!=0&&selection!=audibleSelection){audibleSelection=selection;if(menuAudio&&tick)menuAudio.PlayOneShot(tick);}transition=Mathf.MoveTowards(transition,0,Time.unscaledDeltaTime*3);UpdateBackdrop();if(EndingRoll)Present();else if(paused&&page!=8){Present();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
 void Begin(int action){pending=action;travelDuration=Reduced?.14f:.44f;startAt=Time.unscaledTime+travelDuration;confirmation=0;}
 internal static bool Desk {get;private set;}
 void OpenDesk(bool sketch){
  if(!Notebook107.FromPause(sketch))return;
  editedBack=selection;Desk=true;Go(8);screen.enabled=false;Consume();
 }
 void Save(){if(Campaign163.Active>=0)WriteSlot(Campaign163.Active,false);}
 void NewGame()=>RestoreSlot(true);
 void Load()=>RestoreSlot(false);
 void Apply(){
 FreeExploration=free;
 PlayerPrefs.SetInt("Colares.FreeExploration",free?1:0);
  PlayerPrefs.SetFloat("Colares.Grain",grain);PlayerPrefs.SetInt("Colares.Snap",snap?1:0);
  StoreVideo();if(display)display.SetFilter(filter);
  PlayerPrefs.SetInt("Colares.Filter",filter);
  PlayerPrefs.SetFloat("Colares.Sensitivity",sensitivity);PlayerPrefs.SetFloat("Colares.CameraMotion",motion);var player=FindFirstObjectByType<FoundationPlayer>();if(player){player.sensitivity=sensitivity;player.cameraMotion=Reduced?0:motion;}AmbientSound130.Store();PlayerPrefs.SetInt("Colares.Quality",QualitySettings.GetQualityLevel());PlayerPrefs.SetFloat("Colares.Scale",scale);PlayerPrefs.Save();}
 void OnDisable(){Desk=false;RevertDisplay();if(editing)Discard();Cancel();ReleaseBackdrop();Resume();}
}
}
