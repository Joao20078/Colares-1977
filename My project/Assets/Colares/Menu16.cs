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
 bool fullscreen;
 int filter;
 RetroDisplay36 display;
 public static bool FreeExploration {get;private set;}
 bool free;
 float oldTime=1;
 CursorLockMode oldLock;
 bool oldVisible;
 bool paused;
 public bool InTitle=>paused&&(page==1||page==6||((page==3||page==4||page==5)&&returnPage==1));
 float sensitivity=.12f,motion=.35f;
 int tab,selection;
 AudioSource menuAudio; AudioClip tick;
 int audibleSelection=-1,audiblePage=-1;
 float transition=1;
 int confirmation,pending;
 float startAt,saveUntil;
 Cinematic15 cinema;
 Camera backdrop; RenderTexture backdropTexture; float menuClock;
 void OnDestroy(){ReleaseBackdrop();if(tick)Destroy(tick);if(screen)Destroy(screen.gameObject);
  if(shade)Destroy(shade);if(serif)Destroy(serif);}
 void Awake(){
 cinema=FindAnyObjectByType<Cinematic15>();
 free=FreeExploration=PlayerPrefs.GetInt("Colares.FreeExploration",0)!=0;
 menuAudio=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(menuAudio,AmbientSound130.Bus.Interface);menuAudio.playOnAwake=false;menuAudio.spatialBlend=0;menuAudio.ignoreListenerPause=true;menuAudio.volume=.18f;tick=AudioClip.Create("Archive navigation",1323,1,22050,false);var samples=new float[1323];for(int i=0;i<samples.Length;i++){float t=i/22050f;samples[i]=Mathf.Sin(t*680*2*Mathf.PI)*Mathf.Exp(-t*95)*.35f;}tick.SetData(samples,0);
 InitScreen();
 sensitivity=PlayerPrefs.GetFloat("Colares.Sensitivity",.12f);motion=PlayerPrefs.GetFloat("Colares.CameraMotion",.35f);
 snap=PlayerPrefs.GetInt("Colares.Snap",1)>0;grain=PlayerPrefs.GetFloat("Colares.Grain",.15f);
 scale=PlayerPrefs.GetFloat("Colares.Scale",1);
 filter=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Filter",0),0,2);
 display=FindFirstObjectByType<RetroDisplay36>();
 fullscreen=PlayerPrefs.GetInt("Colares.Fullscreen",Screen.fullScreen?1:0)!=0;
 AudioListener.volume=1;QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt("Colares.Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1),true);Pause();
 }
 void ReleaseBackdrop(){if(backdrop){backdrop.enabled=false;backdrop.targetTexture=null;Destroy(backdrop.gameObject);backdrop=null;}if(backdropTexture){backdropTexture.Release();Destroy(backdropTexture);backdropTexture=null;}}
 void UpdateBackdrop(){bool main=InTitle;if(!main){ReleaseBackdrop();return;}if(!backdrop){var obj=new GameObject("RC55 Menu camera");backdrop=obj.AddComponent<Camera>();backdrop.enabled=false;backdrop.cullingMask=gameplay?gameplay.cullingMask:~0;backdrop.clearFlags=CameraClearFlags.Skybox;backdrop.backgroundColor=new Color(.025f,.04f,.06f);backdrop.fieldOfView=52;backdrop.farClipPlane=180;backdropTexture=new RenderTexture(960,540,24);backdropTexture.filterMode=FilterMode.Point;backdrop.targetTexture=backdropTexture;backdrop.enabled=true;}
 menuClock+=Time.unscaledDeltaTime;
 float t=Reduced?0:menuClock*.105f;
 backdrop.transform.position=new Vector3(-1.52f+.45f*Mathf.Sin(t),1.69f+.045f*Mathf.Cos(t),-78.65f+.63f*Mathf.Sin(t*.72f));
 backdrop.transform.LookAt(new Vector3(-6.5f,2.14f,-63+Mathf.Sin(t*.83f)));
 }
 void Pause(){if(paused)return;AmbientSound130.Play(AmbientSound130.Cue.Pause,AmbientSound130.Bus.Interface);paused=true;oldTime=Time.timeScale;oldLock=Cursor.lockState;oldVisible=Cursor.visible;Time.timeScale=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Resume(){if(!paused)return;var player=FindFirstObjectByType<FoundationPlayer>();if(player){player.sensitivity=sensitivity;player.cameraMotion=Reduced?0:motion;}paused=false;page=0;splash=false;screen.enabled=false;Time.timeScale=oldTime;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){
  if(page!=0){Navigate();return;}
  if(Tap(Cmd.Close)){
   if(PhotoArchive45.UsingCamera||PhotoArchive45.ClosedFrame==Time.frameCount||(cinema&&cinema.Playing)||Cinematic15.ClosedFrame==Time.frameCount||OptionalArchive68.ClosedFrame==Time.frameCount||FieldArchive134.IsOpen||FieldArchive134.ClosedFrame==Time.frameCount||Inventory1202.IsOpen||Inventory1202.ClosedFrame==Time.frameCount||Locations1213.IsOpen||Locations1213.ClosedFrame==Time.frameCount||VillageDialogue10.ClosedFrame==Time.frameCount|| (investigation&&investigation.JournalOpen)||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount)return;
   Go(2);Pause();
  }
 }
 void LateUpdate(){if(page!=audiblePage){transition=1;audiblePage=page;audibleSelection=selection;}else if(page!=0&&selection!=audibleSelection){audibleSelection=selection;if(menuAudio&&tick)menuAudio.PlayOneShot(tick);}transition=Mathf.MoveTowards(transition,0,Time.unscaledDeltaTime*3);UpdateBackdrop();if(paused){Present();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
 void Begin(int action){pending=action;startAt=Time.unscaledTime+.65f;confirmation=0;}
 void Save(){
  saveUntil=Time.unscaledTime+2.5f;
  var player=FindFirstObjectByType<FoundationPlayer>();
  if(player)player.SaveCheckpoint();
  if(investigation)investigation.SaveDocuments();
  PlayerPrefs.Save();
 }
 void NewGame(){
 Arrival159.Restart(false);
 foreach(var actor in FindObjectsByType<VillageResident10>())if(actor.residentName=="Raimundo")actor.OpeningErrand();
  FindFirstObjectByType<Cinematic15>()?.ResetStory();
  FindFirstObjectByType<StoryEvents1211>()?.ResetStory();
  FindFirstObjectByType<Phenomena12>()?.ResetStory();
  FindFirstObjectByType<FoundationPlayer>()?.ReturnToArrival();
  TideCase160.Clear();
  PlayerPrefs.DeleteKey("Colares.Documents150");PlayerPrefs.DeleteKey("colares.fieldarchive134");PlayerPrefs.DeleteKey("Colares.CheckpointScene");Objectives1201.ResetLog();PlayerPrefs.DeleteKey("Colares.Locations1213");PlayerPrefs.DeleteKey("Colares.Abandoned1192");PlayerPrefs.DeleteKey("Colares.Forest1174");foreach(string n in new[]{"Seu Bento","Dona Celina","Raimundo","Luzia","Antonio","Antônio","Francisca","Joana Sales","Nilo Pires"})PlayerPrefs.DeleteKey("Colares.Dialogue1212."+n);PlayerPrefs.DeleteKey("Colares.StoryEvents1211");PlayerPrefs.DeleteKey("Colares.Archive68");var archive=FindFirstObjectByType<OptionalArchive68>();if(archive)archive.ResetArchive();FindAnyObjectByType<FieldArchive134>()?.Restore();
 FindAnyObjectByType<ForestSecrets1174>()?.Restore();
 FindAnyObjectByType<AbandonedInvestigation1192>()?.Restore();
 FindAnyObjectByType<Locations1213>()?.ResetVisits();
 PlayerPrefs.SetInt("Colares.Progress",0);PlayerPrefs.SetInt("Colares.Expansion19",0);PlayerPrefs.Save();Load();}
 void Load(){
  if(!investigation)investigation=FindFirstObjectByType<Investigation11>();
  if(investigation)investigation.LoadDocuments();
  var player=FindFirstObjectByType<FoundationPlayer>();
  if(player)player.RestoreCheckpoint();
  Resume();
 }
 void Apply(){
 FreeExploration=free;
 PlayerPrefs.SetInt("Colares.FreeExploration",free?1:0);
  PlayerPrefs.SetFloat("Colares.Grain",grain);PlayerPrefs.SetInt("Colares.Snap",snap?1:0);
  if(display)display.SetFilter(filter);
  PlayerPrefs.SetInt("Colares.Filter",filter);
  PlayerPrefs.SetFloat("Colares.Sensitivity",sensitivity);PlayerPrefs.SetFloat("Colares.CameraMotion",motion);var player=FindFirstObjectByType<FoundationPlayer>();if(player){player.sensitivity=sensitivity;player.cameraMotion=Reduced?0:motion;}AmbientSound130.Store();Screen.fullScreen=fullscreen;PlayerPrefs.SetInt("Colares.Quality",QualitySettings.GetQualityLevel());PlayerPrefs.SetFloat("Colares.Scale",scale);PlayerPrefs.SetInt("Colares.Fullscreen",fullscreen?1:0);PlayerPrefs.Save();}
 void OnDisable(){if(editing)Discard();Cancel();ReleaseBackdrop();Resume();}
}
}
