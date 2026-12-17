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
 void Awake(){
 volume=PlayerPrefs.GetFloat("Colares.Volume",.8f);scale=PlayerPrefs.GetFloat("Colares.Scale",1);
 fullscreen=PlayerPrefs.GetInt("Colares.Fullscreen",Screen.fullScreen?1:0)!=0;
 AudioListener.volume=volume;QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt("Colares.Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1),true);Pause();
 }
 void Pause(){if(paused)return;paused=true;oldTime=Time.timeScale;oldLock=Cursor.lockState;oldVisible=Cursor.visible;Time.timeScale=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Resume(){if(!paused)return;paused=false;page=0;Time.timeScale=oldTime;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){var k=Keyboard.current;if(k!=null&&k.escapeKey.wasPressedThisFrame){if(page==0){page=2;Pause();}else if(page==2)Resume();else if(page==3||page==4)page=returnPage;}}
 void LateUpdate(){if(paused){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
 void Save(){var extra=FindFirstObjectByType<StoryExpansion19>();if(extra)PlayerPrefs.SetInt("Colares.Expansion19",extra.progress);if(investigation)PlayerPrefs.SetInt("Colares.Progress",investigation.collected);PlayerPrefs.Save();}
 void Load(){if(investigation&&investigation.evidence!=null){int count=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Progress",0),0,investigation.evidence.Length);investigation.collected=count;for(int i=0;i<investigation.evidence.Length;i++)if(investigation.evidence[i])investigation.evidence[i].gameObject.SetActive(i>=count);}var extra=FindFirstObjectByType<StoryExpansion19>();if(extra&&extra.clues!=null){extra.progress=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Expansion19",0),0,extra.clues.Length);for(int i=0;i<extra.clues.Length;i++)if(extra.clues[i])extra.clues[i].gameObject.SetActive(i>=extra.progress);}Resume();}
 void Apply(){AudioListener.volume=volume;Screen.fullScreen=fullscreen;PlayerPrefs.SetInt("Colares.Quality",QualitySettings.GetQualityLevel());PlayerPrefs.SetFloat("Colares.Volume",volume);PlayerPrefs.SetFloat("Colares.Scale",scale);PlayerPrefs.SetInt("Colares.Fullscreen",fullscreen?1:0);PlayerPrefs.Save();}
 void OnDisable(){Resume();}
 void OnGUI(){
 if(page==0)return;
 GUI.depth=-10000;
 var previous=GUI.color;GUI.color=new Color(.025f,.04f,.045f,1f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=previous;
 float w=Mathf.Min(440*scale,Screen.width-40),h=Mathf.Min(550*scale,Screen.height-30);
 var title=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp((int)(36*scale),22,52),fontStyle=FontStyle.Bold};title.normal.textColor=new Color(.84f,.77f,.59f);
 var button=new GUIStyle(GUI.skin.button){fontSize=Mathf.Clamp((int)(17*scale),12,24),alignment=TextAnchor.MiddleLeft,padding=new RectOffset(15,10,5,5)};
 GUILayout.BeginArea(new Rect(25,(Screen.height-h)/2,w,h));
 GUILayout.Label("COLARES 1977",title);GUILayout.Label("ARQUIVO DE INVESTIGACAO | PARA");GUILayout.Space(22);
 if(page==1||page==2){
 if(GUILayout.Button(page==1?"Iniciar investigacao":"Retomar",button,GUILayout.Height(42)))Resume();
 if(PlayerPrefs.HasKey("Colares.Progress")&&GUILayout.Button("Carregar progresso",button,GUILayout.Height(42)))Load();
 if(page==2&&GUILayout.Button("Salvar progresso",button,GUILayout.Height(42)))Save();
 if(GUILayout.Button("Configuracoes",button,GUILayout.Height(42))){returnPage=page;page=3;}
 if(GUILayout.Button("Creditos",button,GUILayout.Height(42))){returnPage=page;page=4;}
 if(GUILayout.Button("Sair",button,GUILayout.Height(42))){Save();Application.Quit();}
 }else if(page==3){
 GUILayout.Label("Volume geral: "+Mathf.RoundToInt(volume*100)+"%");volume=GUILayout.HorizontalSlider(volume,0,1);
 GUILayout.Label("Escala da interface: "+Mathf.RoundToInt(scale*100)+"%");scale=GUILayout.HorizontalSlider(scale,.8f,1.3f);
 fullscreen=GUILayout.Toggle(fullscreen,"Tela cheia");
 GUILayout.Label("Qualidade grafica");
 foreach(var name in QualitySettings.names){int index=System.Array.IndexOf(QualitySettings.names,name);if(GUILayout.Button(name,button))QualitySettings.SetQualityLevel(index,true);}
 if(GUILayout.Button("Aplicar e voltar",button)){Apply();page=returnPage;}
 }else if(page==4){GUILayout.Label("COLARES 1977");GUILayout.Label("Ficcao investigativa inspirada no contexto historico da Operacao Prato.");if(GUILayout.Button("Voltar",button))page=returnPage;}
 GUILayout.EndArea();
 }
}
}
