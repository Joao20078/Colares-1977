using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace Colares {
[DefaultExecutionOrder(-100)]
public sealed class Menu16 : MonoBehaviour {
 public Investigation11 investigation;
 public Camera gameplay;
 int page=1,returnPage=1;
 float volume=1,scale=1;
 bool fullscreen;
 float oldTime=1;
 CursorLockMode oldLock;
 bool oldVisible;
 bool paused;
 float sensitivity=.12f,motion=.35f;
 Texture2D normal,hover,active;
 Vector2 scroll;
 Camera backdrop; RenderTexture backdropTexture; float menuClock;
 Texture2D Pixel(Color color){var t=new Texture2D(1,1);t.SetPixel(0,0,color);t.Apply();return t;}
 void OnDestroy(){ReleaseBackdrop();foreach(var t in new[]{normal,hover,active})if(t)Destroy(t);}
 void Awake(){
 normal=Pixel(new Color(.09f,.12f,.11f));hover=Pixel(new Color(.23f,.25f,.19f));active=Pixel(new Color(.35f,.30f,.19f));
 sensitivity=PlayerPrefs.GetFloat("Colares.Sensitivity",.12f);motion=PlayerPrefs.GetFloat("Colares.CameraMotion",.35f);
 volume=PlayerPrefs.GetFloat("Colares.Volume",.8f);scale=PlayerPrefs.GetFloat("Colares.Scale",1);
 fullscreen=PlayerPrefs.GetInt("Colares.Fullscreen",Screen.fullScreen?1:0)!=0;
 AudioListener.volume=volume;QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt("Colares.Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1),true);Pause();
 }
 void ReleaseBackdrop(){if(backdrop){backdrop.enabled=false;backdrop.targetTexture=null;Destroy(backdrop.gameObject);backdrop=null;}if(backdropTexture){backdropTexture.Release();Destroy(backdropTexture);backdropTexture=null;}}
 void UpdateBackdrop(){bool main=paused&&(page==1||((page==3||page==4)&&returnPage==1));if(!main){ReleaseBackdrop();return;}if(!backdrop){var obj=new GameObject("RC55 Menu camera");backdrop=obj.AddComponent<Camera>();backdrop.enabled=false;backdrop.cullingMask=gameplay?gameplay.cullingMask:~0;backdrop.clearFlags=CameraClearFlags.SolidColor;backdrop.backgroundColor=new Color(.025f,.04f,.06f);backdrop.fieldOfView=52;backdrop.farClipPlane=180;backdropTexture=new RenderTexture(640,360,24);backdropTexture.filterMode=FilterMode.Point;backdrop.targetTexture=backdropTexture;backdrop.enabled=true;}
 menuClock+=Time.unscaledDeltaTime;float t=menuClock*.12f;backdrop.transform.position=new Vector3(8+Mathf.Sin(t)*3,3.5f,-22+Mathf.Cos(t)*2);backdrop.transform.LookAt(new Vector3(-8,2,12));}
 void Pause(){if(paused)return;paused=true;oldTime=Time.timeScale;oldLock=Cursor.lockState;oldVisible=Cursor.visible;Time.timeScale=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Resume(){if(!paused)return;var player=FindFirstObjectByType<FoundationPlayer>();if(player){player.sensitivity=sensitivity;player.cameraMotion=motion;}paused=false;page=0;Time.timeScale=oldTime;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){var k=Keyboard.current;if(k!=null&&k.escapeKey.wasPressedThisFrame){if(page==0){if(Inventory1202.IsOpen||Locations1213.IsOpen|| (investigation&&investigation.JournalOpen)||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount)return;page=2;Pause();}else if(page==2)Resume();else if(page==3||page==4)page=returnPage;}}
 void LateUpdate(){UpdateBackdrop();if(paused){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
 void Save(){var player=FindFirstObjectByType<FoundationPlayer>();if(player)player.SaveCheckpoint();var extra=FindFirstObjectByType<StoryExpansion19>();if(extra)PlayerPrefs.SetInt("Colares.Expansion19",extra.progress);if(investigation)PlayerPrefs.SetInt("Colares.Progress",investigation.collected);PlayerPrefs.Save();}
 void NewGame(){PlayerPrefs.DeleteKey("Colares.CheckpointScene");Objectives1201.ResetLog();PlayerPrefs.DeleteKey("Colares.Locations1213");PlayerPrefs.DeleteKey("Colares.Abandoned1192");PlayerPrefs.DeleteKey("Colares.Forest1174");foreach(string n in new[]{"Seu Bento","Dona Celina","Raimundo","Luzia","Antonio","Antônio","Francisca"})PlayerPrefs.DeleteKey("Colares.Dialogue1212."+n);PlayerPrefs.DeleteKey("Colares.StoryEvents1211");PlayerPrefs.DeleteKey("Colares.Archive68");var archive=FindFirstObjectByType<OptionalArchive68>();if(archive)archive.ResetArchive();PlayerPrefs.SetInt("Colares.Progress",0);PlayerPrefs.SetInt("Colares.Expansion19",0);PlayerPrefs.Save();Load();}
 void Load(){if(!investigation)investigation=FindFirstObjectByType<Investigation11>();if(investigation)investigation.Restore(PlayerPrefs.GetInt("Colares.Progress",0));var extra=FindFirstObjectByType<StoryExpansion19>();if(extra)extra.Restore(investigation&&investigation.collected>=8?PlayerPrefs.GetInt("Colares.Expansion19",0):0);var player=FindFirstObjectByType<FoundationPlayer>();if(player)player.RestoreCheckpoint();Resume();}
 void Apply(){PlayerPrefs.SetFloat("Colares.Sensitivity",sensitivity);PlayerPrefs.SetFloat("Colares.CameraMotion",motion);var player=FindFirstObjectByType<FoundationPlayer>();if(player){player.sensitivity=sensitivity;player.cameraMotion=motion;}AudioListener.volume=volume;Screen.fullScreen=fullscreen;PlayerPrefs.SetInt("Colares.Quality",QualitySettings.GetQualityLevel());PlayerPrefs.SetFloat("Colares.Volume",volume);PlayerPrefs.SetFloat("Colares.Scale",scale);PlayerPrefs.SetInt("Colares.Fullscreen",fullscreen?1:0);PlayerPrefs.Save();}
 void OnDisable(){ReleaseBackdrop();Resume();}
 void OnGUI(){
 if(page==0)return;
 int depth=GUI.depth;GUI.depth=-10000;
 var previous=GUI.color;GUI.color=new Color(.025f,.04f,.045f,1);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
 if(backdropTexture){GUI.color=Color.white;GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),backdropTexture,ScaleMode.ScaleAndCrop);GUI.color=new Color(.015f,.025f,.025f,.94f);GUI.DrawTexture(new Rect(0,0,Mathf.Min(560*scale,Screen.width),Screen.height),Texture2D.whiteTexture);GUI.color=new Color(.02f,.03f,.03f,.25f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);}
 GUI.color=new Color(.62f,.53f,.32f);GUI.DrawTexture(new Rect(0,0,Screen.width,3),Texture2D.whiteTexture);GUI.color=previous;
 float w=Mathf.Min(520*scale,Screen.width-32),h=Screen.height-40;
 var title=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp((int)(42*scale),22,52),fontStyle=FontStyle.Bold};title.normal.textColor=new Color(.84f,.77f,.59f);
 var button=new GUIStyle(GUI.skin.button){fontSize=Mathf.Clamp((int)(17*scale),12,24),alignment=TextAnchor.MiddleLeft,padding=new RectOffset(15,10,5,5),border=new RectOffset(0,0,0,0)};
 button.normal.background=normal;button.hover.background=hover;button.active.background=active;button.normal.textColor=new Color(.88f,.86f,.76f);button.hover.textColor=Color.white;button.active.textColor=Color.white;
 var label=new GUIStyle(GUI.skin.label){wordWrap=true,fontSize=Mathf.Clamp((int)(14*scale),11,20)};
 GUILayout.BeginArea(new Rect(16,20,w,h));GUILayout.Label("COLARES 1977",title);GUILayout.Label("PARÁ, BRASIL  |  OUTUBRO DE 1977",label);GUILayout.Label("Uma investigação sobre o desconhecido.",label);GUILayout.Space(12);
 scroll=GUILayout.BeginScrollView(scroll);
 if(page==1||page==2){
 GUILayout.Label(page==1?"DOSSIÊ 01 / MENU PRINCIPAL":"INVESTIGAÇÃO INTERROMPIDA",label);
 if(GUILayout.Button(page==1?"01   Nova investigação":"01   Retomar investigação",button,GUILayout.Height(44))){if(page==1)NewGame();else Resume();}
 if(PlayerPrefs.HasKey("Colares.Progress")&&GUILayout.Button("02   Carregar progresso",button,GUILayout.Height(44)))Load();
 if(page==2&&GUILayout.Button("Salvar progresso",button,GUILayout.Height(44)))Save();
 if(GUILayout.Button("03   Configurações",button,GUILayout.Height(44))){returnPage=page;page=3;scroll=Vector2.zero;}
 if(GUILayout.Button("04   Créditos",button,GUILayout.Height(44))){returnPage=page;page=4;scroll=Vector2.zero;}
 if(GUILayout.Button("05   Sair",button,GUILayout.Height(44))){if(page==2)Save();Application.Quit();}
 }else if(page==3){
 GUILayout.Label("ÁUDIO",label);GUILayout.Label("Volume geral: "+Mathf.RoundToInt(volume*100)+"%",label);volume=GUILayout.HorizontalSlider(volume,0,1);
 GUILayout.Space(8);GUILayout.Label("CONTROLES",label);GUILayout.Label("Sensibilidade: "+sensitivity.ToString("F2"),label);sensitivity=GUILayout.HorizontalSlider(sensitivity,.03f,.4f);
 GUILayout.Label("Movimento da câmera: "+Mathf.RoundToInt(motion*100)+"%",label);motion=GUILayout.HorizontalSlider(motion,0,1);
 GUILayout.Space(8);GUILayout.Label("VÍDEO E INTERFACE",label);GUILayout.Label("Escala: "+Mathf.RoundToInt(scale*100)+"%",label);scale=GUILayout.HorizontalSlider(scale,.8f,1.3f);
 fullscreen=GUILayout.Toggle(fullscreen,"Tela cheia");
 GUILayout.Label("Qualidade: "+QualitySettings.names[QualitySettings.GetQualityLevel()],label);
 if(GUILayout.Button("Alternar qualidade",button,GUILayout.Height(36)))QualitySettings.SetQualityLevel((QualitySettings.GetQualityLevel()+1)%QualitySettings.names.Length,true);

 if(GUILayout.Button("Aplicar e voltar",button,GUILayout.Height(44))){Apply();page=returnPage;scroll=Vector2.zero;}
 }else if(page==4){GUILayout.Label("Ficção investigativa inspirada no contexto histórico da Operação Prato.",label);if(GUILayout.Button("Voltar",button,GUILayout.Height(44)))page=returnPage;}
 GUILayout.EndScrollView();GUILayout.Label("COLARES / RC125.1   •   ARQUIVO FICCIONAL",label);GUILayout.EndArea();GUI.depth=depth;
 }
}
}
