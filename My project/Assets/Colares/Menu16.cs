using UnityEngine;
using static Colares.Controls159;
using UnityEngine.SceneManagement;
namespace Colares {
[DefaultExecutionOrder(-100)]
public sealed class Menu16 : MonoBehaviour {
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
 public bool InTitle=>paused&&(page==1||((page==3||page==4||page==5)&&returnPage==1));
 float sensitivity=.12f,motion=.35f;
 Texture2D normal,hover,active,gradient; Font heading,body; int tab; int selection,previousPage=-1; bool keyboardSubmit; AudioSource menuAudio; AudioClip tick; int audibleSelection=-1,audiblePage=-1; float transition=1; int confirmation; int pending; float startAt,saveUntil;
 Vector2 scroll;
 Cinematic15 cinema;
 Camera backdrop; RenderTexture backdropTexture; float menuClock;
 Texture2D Pixel(Color color){var t=new Texture2D(1,1);t.SetPixel(0,0,color);t.Apply();return t;}
 void OnDestroy(){ReleaseBackdrop();foreach(var t in new[]{normal,hover,active,gradient})if(t)Destroy(t);if(heading)Destroy(heading);if(body)Destroy(body);if(tick)Destroy(tick);}
 void Awake(){
 cinema=FindAnyObjectByType<Cinematic15>();
 free=FreeExploration=PlayerPrefs.GetInt("Colares.FreeExploration",0)!=0;
 menuAudio=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(menuAudio,AmbientSound130.Bus.Interface);menuAudio.playOnAwake=false;menuAudio.spatialBlend=0;menuAudio.ignoreListenerPause=true;menuAudio.volume=.18f;tick=AudioClip.Create("Archive navigation",1323,1,22050,false);var samples=new float[1323];for(int i=0;i<samples.Length;i++){float t=i/22050f;samples[i]=Mathf.Sin(t*680*2*Mathf.PI)*Mathf.Exp(-t*95)*.35f;}tick.SetData(samples,0);
 heading=Font.CreateDynamicFontFromOSFont(new[]{"Impact","Arial Black","Arial"},64);body=Font.CreateDynamicFontFromOSFont(new[]{"Courier New","Consolas","Arial"},24);gradient=new Texture2D(128,1);for(int i=0;i<128;i++)gradient.SetPixel(i,0,new Color(.015f,.025f,.025f,.94f*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.18f,.97f,i/127f)))));gradient.Apply();normal=Pixel(Color.clear);hover=Pixel(new Color(.33f,.27f,.19f,.26f));active=Pixel(new Color(.35f,.30f,.19f));
 sensitivity=PlayerPrefs.GetFloat("Colares.Sensitivity",.12f);motion=PlayerPrefs.GetFloat("Colares.CameraMotion",.35f);
 snap=PlayerPrefs.GetInt("Colares.Snap",1)>0;grain=PlayerPrefs.GetFloat("Colares.Grain",.15f);
 scale=PlayerPrefs.GetFloat("Colares.Scale",1);
 filter=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Filter",0),0,2);
 display=FindFirstObjectByType<RetroDisplay36>();
 fullscreen=PlayerPrefs.GetInt("Colares.Fullscreen",Screen.fullScreen?1:0)!=0;
 AudioListener.volume=1;QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt("Colares.Quality",QualitySettings.GetQualityLevel()),0,QualitySettings.names.Length-1),true);Pause();
 }
 void ReleaseBackdrop(){if(backdrop){backdrop.enabled=false;backdrop.targetTexture=null;Destroy(backdrop.gameObject);backdrop=null;}if(backdropTexture){backdropTexture.Release();Destroy(backdropTexture);backdropTexture=null;}}
 void UpdateBackdrop(){bool main=InTitle;if(!main){ReleaseBackdrop();return;}if(!backdrop){var obj=new GameObject("RC55 Menu camera");backdrop=obj.AddComponent<Camera>();backdrop.enabled=false;backdrop.cullingMask=gameplay?gameplay.cullingMask:~0;backdrop.clearFlags=CameraClearFlags.Skybox;backdrop.backgroundColor=new Color(.025f,.04f,.06f);backdrop.fieldOfView=52;backdrop.farClipPlane=180;backdropTexture=new RenderTexture(640,360,24);backdropTexture.filterMode=FilterMode.Point;backdrop.targetTexture=backdropTexture;backdrop.enabled=true;}
 menuClock+=Time.unscaledDeltaTime;float t=menuClock*.12f;backdrop.transform.position=new Vector3(1.2f+Mathf.Sin(t)*.62f,1.81f+.08f*Mathf.Cos(t),-71.5f+Mathf.Cos(t)*1.6f);backdrop.transform.LookAt(new Vector3(-12,2.59f,-60+Mathf.Sin(t*.8f)));}
 void Pause(){if(paused)return;AmbientSound130.Play(AmbientSound130.Cue.Pause,AmbientSound130.Bus.Interface);paused=true;oldTime=Time.timeScale;oldLock=Cursor.lockState;oldVisible=Cursor.visible;Time.timeScale=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Resume(){if(!paused)return;var player=FindFirstObjectByType<FoundationPlayer>();if(player){player.sensitivity=sensitivity;player.cameraMotion=Reduced?0:motion;}paused=false;page=0;Time.timeScale=oldTime;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){if(page==5){ControlInput();return;}if(pending!=0){if(Time.unscaledTime>=startAt){int action=pending;pending=0;if(action==1)NewGame();else Load();}return;}if(confirmation!=0){if(Tap(Cmd.Close))confirmation=0;keyboardSubmit=false;return;}if(previousPage!=page){selection=0;previousPage=page;}if((page==1||page==2)){int count=page==1?5:7;if(Tap(Cmd.Up))selection=(selection+count-1)%count;if(Tap(Cmd.Down))selection=(selection+1)%count;if(Tap(Cmd.Confirm))keyboardSubmit=true;}else keyboardSubmit=false;if(Tap(Cmd.Close)){if(page==0){if(PhotoArchive45.UsingCamera||PhotoArchive45.ClosedFrame==Time.frameCount||(cinema&&cinema.Playing)||Cinematic15.ClosedFrame==Time.frameCount||OptionalArchive68.ClosedFrame==Time.frameCount||FieldArchive134.IsOpen||FieldArchive134.ClosedFrame==Time.frameCount||Inventory1202.IsOpen||Inventory1202.ClosedFrame==Time.frameCount||Locations1213.IsOpen||Locations1213.ClosedFrame==Time.frameCount||VillageDialogue10.ClosedFrame==Time.frameCount|| (investigation&&investigation.JournalOpen)||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||Notebook107.IsOpen||Notebook107.ClosedFrame==Time.frameCount)return;page=2;Pause();}else if(page==2)Resume();else if(page==3||page==4)page=returnPage;}}
 void LateUpdate(){if(page!=audiblePage){transition=1;audiblePage=page;audibleSelection=selection;}else if(page!=0&&selection!=audibleSelection){audibleSelection=selection;if(menuAudio&&tick)menuAudio.PlayOneShot(tick);}transition=Mathf.MoveTowards(transition,0,Time.unscaledDeltaTime*3);UpdateBackdrop();if(paused){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
 void Begin(int action){pending=action;startAt=Time.unscaledTime+.65f;confirmation=0;keyboardSubmit=false;}
 void Save(){
  saveUntil=Time.unscaledTime+2.5f;
  var player=FindFirstObjectByType<FoundationPlayer>();
  if(player)player.SaveCheckpoint();
  if(investigation)investigation.SaveDocuments();
  PlayerPrefs.Save();
 }
 void NewGame(){
 Arrival159.Restart(false);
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
 void OnDisable(){Cancel();ReleaseBackdrop();Resume();}
 void Line(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 bool MenuButton(string caption,GUIStyle style,int index){var rect=GUILayoutUtility.GetRect(new GUIContent(caption),style,GUILayout.Height(50),GUILayout.ExpandWidth(true));bool selected=selection==index;var ink=new Color(.88f,.85f,.73f);if(Event.current.type==EventType.MouseMove&&rect.Contains(Event.current.mousePosition))selection=index;if(selected&&Event.current.type==EventType.Repaint){Line(rect,new Color(.60f,.32f,.115f,.34f));
   Line(new Rect(rect.x,rect.y+3,4,rect.height-6),new Color(1,.68f,.32f));}var number=new GUIStyle(style){fontSize=15,fontStyle=FontStyle.Normal,alignment=TextAnchor.MiddleCenter,padding=new RectOffset()};
  number.normal.textColor=selected?new Color(1,.77f,.46f):new Color(.78f,.71f,.56f);
  GUI.Label(new Rect(rect.x+6,rect.y,49,rect.height),(index+1).ToString("00"),number);
  var text=new GUIStyle(style){padding=new RectOffset(61,5,0,0)};
  bool clicked=GUI.Button(rect,caption,text);if(selected&&keyboardSubmit&&GUI.enabled&&Event.current.type==EventType.Repaint){keyboardSubmit=false;clicked=true;}if(clicked)AmbientSound130.Play(AmbientSound130.Cue.Confirm,AmbientSound130.Bus.Interface);return clicked;}
  int commandReturn,commandRow;
 void OpenCommands(){
  Cancel();commandReturn=page;commandRow=0;keyboardSubmit=false;
  if(page==2)returnPage=2;
  page=5;
 }
 void Back(){
  Cancel();page=commandReturn;keyboardSubmit=false;previousPage=-1;
 }
 void ControlInput(){
  if(Listening>=0){Listen();return;}
  if(Tap(Cmd.Close)){Back();return;}
  // The keyboard follows the two columns, then the two rows of accessibility options.
  if(Tap(Cmd.Up)){
   commandRow=commandRow switch{
    0=>19,8=>21,16=>7,17 or 18=>15,>=19=>commandRow-3,_=>commandRow-1
   };
  }
  if(Tap(Cmd.Down)){
   commandRow=commandRow switch{
    7=>16,15=>18,>=19=>commandRow==19?0:8,>=16=>commandRow+3,_=>commandRow+1
   };
  }
  int delta=Tap(Cmd.Next)?1:Tap(Cmd.Previous)?-1:0;
  if(delta!=0){
   if(commandRow<16)commandRow=(commandRow+8)%16;
   else commandRow=(commandRow<19?16:19)+(commandRow-16+delta+3)%3;
  }
  if(Tap(Cmd.Confirm))SelectControl(commandRow);
 }
 void SelectControl(int index){
  commandRow=index;
  switch(index){
   case 15:Controls159.Reset();break;
   case 16:Accessibility(TextScale>=1.39f?1:TextScale+.2f,Reduced);PlayerPrefs.Save();break;
   case 17:Accessibility(TextScale,!Reduced);PlayerPrefs.Save();break;
   case 18:Arrival159.EnableHints(!Arrival159.Hints);break;
   case 19:Arrival159.Skip();break;
   case 20:Arrival159.Restart();break;
   case 21:Back();break;
   default:Controls159.Begin((Cmd)index);break;
  }
 }
 void Commands(GUIStyle button,GUIStyle label,Color accent,Color ink){
  Line(new Rect(49,42,1182,636),new Color(.021f,.048f,.045f,.965f));
  var header=new GUIStyle(label){fontSize=27,fontStyle=FontStyle.Bold};
  header.normal.textColor=ink;
  var tag=new GUIStyle(label){fontSize=TextPt(15),fontStyle=FontStyle.Bold};
  tag.normal.textColor=accent;
  var option=new GUIStyle(button){fontSize=TextPt(16),alignment=TextAnchor.MiddleCenter};
  GUI.Label(new Rect(78,58,820,48),"COMANDOS   /   CADERNO DE CAMPO",header);
  GUI.Label(new Rect(920,63,290,37),"COLARES  •  OUT. 1977",tag);
  Line(new Rect(80,104,1120,1),accent);
  for(int i=0;i<Editable;i++){
   Cmd id=(Cmd)i;
   float x=i<8?80:653,y=116+(i%8)*40;
   Rect row=new Rect(x,y,546,37);
   bool focus=commandRow==i;
   Line(row,focus?new Color(.32f,.21f,.11f):new Color(.054f,.086f,.077f));
   if(focus)Line(new Rect(x,y,3,37),accent);
   GUI.Label(new Rect(x+15,y+5,348,32),Title(id),focus?tag:label);
   Line(new Rect(x+369,y+4,1,29),new Color(.39f,.34f,.23f));
   GUI.Label(new Rect(x+394,y+5,145,33),Listening==i?"...":Label(id),tag);
   if(Listening<0&&GUI.Button(row,"",button))SelectControl(i);
  }
  void Tool(int index,float x,float y,float w,string caption){
   Rect r=new Rect(x,y,w,39);
   Line(r,index==commandRow?new Color(.32f,.21f,.11f):new Color(.127f,.177f,.143f));
   if(index==commandRow)Line(new Rect(x,y,3,39),accent);
   if(GUI.Button(r,caption,option))SelectControl(index);
  }
  GUI.enabled=Listening<0;
  Tool(15,653,396,546,"Restaurar teclas padrão");
  GUI.enabled=true;
  string note=Listening>=0?"Nova tecla para "+Title((Cmd)Listening)+"   /   Esc cancela":"Clique ou use as setas e Enter para trocar uma tecla.";
  GUI.Label(new Rect(80,443,1130,38),note+(Feedback.Length==0?"":"    •    "+Feedback),tag);
  GUI.Label(new Rect(80,479,1120,35),"Mouse   Olhar     Clique esquerdo   Fotografar     Setas   Navegar     Enter   Confirmar",label);
  GUI.Label(new Rect(80,508,1120,34),Label(Cmd.Use)+"   Portas, objetos, pistas, canoa e diálogos      Esc   Fechar, sair de cena ou pausar",label);
  GUI.enabled=Listening<0;
  Tool(16,80,550,302,"Texto   "+Mathf.RoundToInt(TextScale*100)+"%");
  Tool(17,396,550,412,Reduced?"Balanço da câmera   Não":"Balanço da câmera   Sim");
  Tool(18,822,550,377,Arrival159.Hints?"Dicas   Ativas":"Dicas   Desativadas");
  Tool(19,80,605,302,Arrival159.Skipped?"Tutorial pulado":"Pular tutorial");
  Tool(20,396,605,412,"Reiniciar tutorial");
  Tool(21,822,605,377,"Esc    Voltar");
  GUI.enabled=true;
 }
 void OnGUI(){
 if(page==0)return;
 int depth=GUI.depth;GUI.depth=-10000;var matrix=GUI.matrix;var previous=GUI.color;
 GUI.matrix=Matrix4x4.identity;GUI.color=Color.white;
 if(backdropTexture)GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),backdropTexture,ScaleMode.ScaleAndCrop);else Line(new Rect(0,0,Screen.width,Screen.height),new Color(.01f,.02f,.02f,.68f));
 if(pending!=0||confirmation!=0)Line(new Rect(0,0,Screen.width,Screen.height),new Color(.015f,.025f,.025f,pending!=0?1f:.7f));
 float factor=Mathf.Min(Screen.width/1280f,Screen.height/720f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*factor)/2,(Screen.height-720*factor)/2,0),Quaternion.identity,Vector3.one*factor);
 var ink=new Color(.88f,.85f,.73f);var muted=new Color(.78f,.77f,.65f);
 GUI.color=Color.white;
 GUI.DrawTexture(new Rect(0,0,1040,720),gradient);Line(new Rect(0,0,1280,720),new Color(.01f,.02f,.02f,.15f));
 foreach(float x in new[]{30f,1250f})foreach(float y in new[]{30f,690f}){Line(new Rect(x==30?x:x-28,y,28,1),muted);Line(new Rect(x,y==30?y:y-28,1,28),muted);}
 var label=new GUIStyle(GUI.skin.label){font=body,fontSize=TextPt(15),wordWrap=true};label.normal.textColor=muted;
 var title=new GUIStyle(label){font=heading,fontSize=page==1?86:43,fontStyle=FontStyle.Bold};title.normal.textColor=ink;
 var year=new GUIStyle(label){fontSize=34,fontStyle=FontStyle.Bold};year.normal.textColor=ink;
 var button=new GUIStyle(GUI.skin.button){font=body,fontSize=Mathf.Min(26,TextPt(22)),fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(12,8,4,4),border=new RectOffset(0,0,0,0)};
 button.normal.background=normal;button.hover.background=hover;button.active.background=active;button.normal.textColor=ink;button.hover.textColor=Color.white;button.active.textColor=Color.white;
 var accent=new Color(.978f,.704f,.391f);
 var small=new GUIStyle(label){fontStyle=FontStyle.Bold,fontSize=17};
 small.normal.textColor=accent;
 if(page==5){
  Commands(button,label,accent,ink);
  GUI.color=previous;GUI.matrix=matrix;GUI.depth=depth;
  return;
 }
 GUI.Label(new Rect(70,55,655,26),page==1?"CADERNO DE MIGUEL ALMEIDA":"COLARES   /   PARÁ",small);
 GUI.Label(new Rect(70,80,650,110),"COLARES",title);
 if(page==1){
  Line(new Rect(75,207,118,2),accent);
  GUI.Label(new Rect(205,180,190,49),"1977",year);
  Line(new Rect(316,207,93,2),accent);
 }else GUI.Label(new Rect(72,134,250,44),"1977",year);
 if(page==1){
  Line(new Rect(925,51,298,39),new Color(.026f,.063f,.064f,.84f));
  GUI.Label(new Rect(940,56,278,30),"PARÁ  /  OUT. 1977",small);
 }
 float y0=page==1?267:233;
 if(page==1){
  Line(new Rect(75,548,369,1),muted);
  GUI.Label(new Rect(72,559,530,57),free?"EXPLORAÇÃO LIVRE   /   Sem cenas automáticas":"CAMPANHA   /   Oito capítulos e um epílogo",label);
 }
 if(page!=1){var sub=new GUIStyle(year){fontSize=28};GUI.Label(new Rect(70,180,900,48),page==2?"INVESTIGAÇÃO SUSPENSA":page==3?"CONFIGURAÇÕES DO SISTEMA":"CRÉDITOS",sub);}
 GUI.enabled=confirmation==0&&pending==0;GUILayout.BeginArea(new Rect(70,y0,page==3?740:page==1?429:594,390));scroll=GUILayout.BeginScrollView(scroll);
 if(page==1||page==2){
 if(MenuButton(page==1?"NOVA INVESTIGAÇÃO":"RETOMAR INVESTIGAÇÃO",button,0)){if(page==1){if(PlayerPrefs.HasKey("Colares.Progress"))confirmation=1;else Begin(1);}else Resume();}
 GUI.enabled=confirmation==0&&pending==0&&PlayerPrefs.HasKey("Colares.Progress");if(MenuButton(page==1?"CONTINUAR":"CARREGAR CHECKPOINT",button,1))Begin(2);GUI.enabled=confirmation==0&&pending==0;
 if(page==2&&MenuButton("SALVAR PROGRESSO",button,2))Save();
 if(MenuButton(page==1?"CONFIGURAÇÕES":"CONFIGURAÇÕES",button,page==1?2:3)){returnPage=page;page=3;scroll=Vector2.zero;}
 if(page==1&&MenuButton("CRÉDITOS",button,3)){returnPage=page;page=4;}
 if(page==2&&MenuButton("COMANDOS E ACESSIBILIDADE",button,4))OpenCommands();
 if(page==2&&MenuButton("MENU PRINCIPAL",button,5)){Save();page=1;}
 if(MenuButton(page==1?"SAIR":"SAIR DO JOGO",button,page==1?4:6)){confirmation=2;}
 }else if(page==3){
 GUILayout.BeginHorizontal();foreach(var name in new[]{"VÍDEO","ÁUDIO","CONTROLES","JOGO"}){int index=name=="VÍDEO"?0:name=="ÁUDIO"?1:name=="CONTROLES"?2:3;if(GUILayout.Button((tab==index?"> ":"")+name,button,GUILayout.Height(40)))tab=index;}GUILayout.EndHorizontal();
 GUILayout.Space(12);
 if(tab==0){
 GUILayout.Label("Tratamento de imagem",label);
 filter=GUILayout.Toolbar(filter,new[]{"PSX Original 1977","Pixel limpo","Nativo"},GUILayout.Height(34));
 if(filter==0){
  GUILayout.Label("Granulação analógica   "+Mathf.RoundToInt(grain*100)+"%",label);
  grain=GUILayout.HorizontalSlider(grain,0,1);
  snap=GUILayout.Toggle(snap,"Encaixe dos vértices na grade PSX");
 }
 fullscreen=GUILayout.Toggle(fullscreen,"Tela cheia");GUILayout.Label("Qualidade: "+QualitySettings.names[QualitySettings.GetQualityLevel()],label);if(GUILayout.Button("Alternar qualidade",button))QualitySettings.SetQualityLevel((QualitySettings.GetQualityLevel()+1)%QualitySettings.names.Length,true);}
 if(tab==1)AmbientSound130.Controls(label);
 if(tab==2){if(GUILayout.Button("COMANDOS E ACESSIBILIDADE   >",button,GUILayout.Height(46)))OpenCommands();GUILayout.Space(8);GUILayout.Label("Sensibilidade: "+sensitivity.ToString("F2"),label);sensitivity=GUILayout.HorizontalSlider(sensitivity,.03f,.4f);GUILayout.Label("Movimento da câmera: "+Mathf.RoundToInt(motion*100)+"%",label);motion=GUILayout.HorizontalSlider(motion,0,1);}
 if(tab==3){
 free=GUILayout.Toggle(free,"Exploração livre");
 GUILayout.Label("Pule as cenas automáticas e investigue no seu ritmo.",label);
 GUILayout.Label("Escala da interface: "+Mathf.RoundToInt(scale*100)+"%",label);scale=GUILayout.HorizontalSlider(scale,.8f,1.3f);}
 GUILayout.Space(20);if(GUILayout.Button("[ APLICAR E VOLTAR ]",button,GUILayout.Height(44))){Apply();page=returnPage;scroll=Vector2.zero;}
 }else if(page==4){GUILayout.Label("Ficção investigativa inspirada no contexto histórico da Operação Prato.",label);if(GUILayout.Button("VOLTAR",button))page=returnPage;}
 GUILayout.EndScrollView();GUILayout.EndArea();GUI.enabled=true;
 Line(new Rect(30,649,1220,42),new Color(.014f,.033f,.035f,.82f));GUI.Label(new Rect(70,656,730,30),"COLARES  •  PARÁ, BRASIL    /    NARRATIVA FICCIONAL",label);
 if(page==2){
 GUI.Label(new Rect(910,408,310,30),Label(Cmd.Book)+"  Caderno    "+Label(Cmd.Bag)+"  Inventário",label);
 GUI.Label(new Rect(910,444,310,30),Label(Cmd.Goal)+"   Mostrar objetivo",label);
 var extra=FindFirstObjectByType<StoryExpansion19>();int total=(investigation?investigation.collected:0)+(extra?extra.progress:0);Line(new Rect(900,245,290,145),new Color(.025f,.04f,.035f,.85f));GUI.Label(new Rect(915,260,260,30),"ARQUIVO DE CAMPO / 1977",label);GUI.Label(new Rect(915,300,260,30),"EVIDÊNCIAS: "+total+" / 16",label);Line(new Rect(915,345,250,3),new Color(.25f,.29f,.24f));Line(new Rect(915,345,250*Mathf.Clamp01(total/16f),3),ink);}if(Event.current.type==EventType.Repaint){float scan=Mathf.Repeat(Time.unscaledTime*35,720);Line(new Rect(30,scan,1220,1),new Color(.8f,.85f,.7f,.045f));if(transition>0)Line(new Rect(0,0,1280,720),new Color(.01f,.02f,.02f,transition*.65f));}if(page==1||page==2)GUI.Label(new Rect(850,656,370,29),"SETAS  /  ENTER CONFIRMA",label);if(saveUntil>Time.unscaledTime)GUI.Label(new Rect(900,610,350,30),"REGISTRO SALVO",label);
 if(pending!=0){
  Line(new Rect(0,0,1280,720),new Color(.012f,.024f,.022f,.94f));
  float boarding=Mathf.SmoothStep(0,1,1-(startAt-Time.unscaledTime)/.65f);
  Line(new Rect(450,384,370,2),new Color(.34f,.3f,.22f));
  Line(new Rect(450,384,370*boarding,2),new Color(.83f,.7f,.45f));
  GUI.Label(new Rect(450,330,560,40),pending==1?"Travessia para Colares…":"Abrindo o caderno de Miguel…",label);
  GUI.Label(new Rect(450,288,436,33),"ILHA DE COLARES   /   PARÁ",small);
 }
 if(confirmation!=0){Line(new Rect(0,0,1280,720),new Color(0,0,0,.7f));Line(new Rect(340,240,600,230),new Color(.06f,.09f,.07f,1));GUI.Label(new Rect(370,265,540,65),confirmation==1?"INICIAR NOVA INVESTIGAÇÃO?\nO progresso anterior será substituído.":"ENCERRAR INVESTIGAÇÃO?",label);if(GUI.Button(new Rect(370,370,250,50),"CONFIRMAR",button)){int action=confirmation;confirmation=0;if(action==1)Begin(1);else{if(page==2)Save();Application.Quit();}}if(GUI.Button(new Rect(640,370,250,50),"CANCELAR",button))confirmation=0;}

 GUI.color=previous;GUI.matrix=matrix;GUI.depth=depth;
 }
}
}
