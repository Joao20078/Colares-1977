using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  const string Key="Colares.DayCheck159";
  const BindingFlags Hidden=BindingFlags.NonPublic|BindingFlags.Instance;
  // Optional photographic regression suite in the disposable controls project.
  // Start a new Play Mode domain for each branch, without importing the project again.
  static readonly string[] Arguments=Environment.GetCommandLineArgs();
  static readonly string[] FilmRuns={"-reload168","-negativo","-alternativa21","-cais35"};
  static bool RollSuite=>Array.IndexOf(Arguments,"-serie35")>=0&&Application.productName=="ControlsQA159";
  static int RollIndex=>SessionState.GetInt(Key+".roll",0);
  static bool Arg(string a)=>Array.IndexOf(Arguments,a)>=0||
   (Array.IndexOf(FilmRuns,a)>=0&&RollSuite&&a==FilmRuns[RollIndex]);
  static void ResumeRoll(PlayModeStateChange state){
   if(state!=PlayModeStateChange.EnteredEditMode||!SessionState.GetBool(Key+".next",false))return;
   SessionState.EraseBool(Key+".next");
   EditorApplication.delayCall+=()=>{
    SessionState.SetBool(Key,true);
    EditorApplication.EnterPlaymode();
   };
  }
  static bool baseline=>Arg("-base159");
  static string Folder=>Arg("-immersion")?FilmFolder:Arg("-plans")?"QA/Screenshots/Moradias/"+(Arg("-oldPlans")?"Before/":"After/"):Arg("-rooms")?"QA/Screenshots/Interiores/"+(Arg("-oldRooms")?"Before/":"After/"):Arg("-nightfall")?"QA/Screenshots/Nightfall/"+(Arg("-priorNight")?"Before/":"After/"):Arg("-chores")?"QA/Screenshots/Oficios/"+(Arg("-prior1591")?"Before/":"After/"):"QA/Screenshots/LivingVillage/"+(baseline?"Before/":"After/");
  static void Assert(bool ok,string why){if(!ok)throw new InvalidDataException(why);}
  static bool ControlsSession=>(Arg("-controls")||Arg("-controlsBefore"))&&Application.productName=="ControlsQA159";
  public static void Run(){
   Assert(Application.isBatchMode||ControlsSession,"Validação em lote");
   if(ControlsSession&&Arg("-bake18")){
    try{Village151.BakePouso18();}
    catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);return;}
   }
   if(ControlsSession&&Arg("-release185")&&Arg("-bake185")){
    try{Village151.Bake185();}
    catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);return;}
   }
   if(ControlsSession&&Arg("-world172")&&Arg("-bake183")){
    try{Village151.Bake183();}
    catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);return;}
   }
   if(ControlsSession&&Arg("-bake178"))Village151.BakeLanding178();
   if(Arg("-icons166"))Icon166();
   if(ControlsSession&&Arg("-graphics11")){
    const BuildTarget windows=BuildTarget.StandaloneWindows64;
    Assert(!PlayerSettings.GetUseDefaultGraphicsAPIs(windows)&&PlayerSettings.GetGraphicsAPIs(windows).SequenceEqual(
     new[]{UnityEngine.Rendering.GraphicsDeviceType.Direct3D11,UnityEngine.Rendering.GraphicsDeviceType.Direct3D12}),"Ordem das APIs Windows");
    Debug.Log("RC11 Windows "+string.Join(",",PlayerSettings.GetGraphicsAPIs(windows)));
   }
   if(Arg("-import162"))Atlas162.Import();
   if(ControlsSession&&Arg("-bake16")){
    Village151.Bake16();
    Village151.ReplantLanding16();
   }
   else if(ControlsSession&&Arg("-beira16"))Village151.ReplantLanding16();
   if(Arg("-mesh165"))Village151.Bake165();
   if(Arg("-bake168"))Village151.Bake168();
   if(Arg("-bakePort"))Village151.BakeLanding();
   if(Arg("-bakeEstuary"))Village151.BakeEstuary();
   if(Arg("-bakeRooms"))Village151.BakeRooms159();
   try{Reconstruction150.Audit();}
   catch(System.Exception e) when(ControlsSession&&(Arg("-horror173")||Arg("-world172")||Arg("-polish170")||Arg("-chapel171"))){
    Debug.LogException(e);EditorApplication.Exit(1);return;
   }
   if(ControlsSession&&(Arg("-horror173")||Arg("-world172")||Arg("-chapel171")||Arg("-correct169")||Arg("-polish170")))Application.runInBackground=true;
   if(Arg("-bake172")&&Arg("-world172")&&ControlsSession){
    try{Village151.Bake172();}
    catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);return;}
   }
   if(Arg("-bake171")&&Arg("-chapel171")&&ControlsSession){
    try{Village151.Bake171();}
    catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);return;}
   }
   if((Arg("-acervo170")||Arg("-marcenaria170"))&&ControlsSession){
    try{
     if(Arg("-marcenaria170"))Village151.ReviewJoinery170();else Village151.Bake170();
    }
    catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);return;}
   }
   if(Arg("-atelier169")&&ControlsSession){
    try{Village151.Bake169();}
    catch(System.Exception e){Debug.LogException(e);EditorApplication.Exit(1);return;}
   }
   Directory.CreateDirectory(Folder);
   SessionState.SetBool(Key,true);
   EditorApplication.EnterPlaymode();
  }
  static int last,step;
  static double start;
  static Camera camera;
  static AtmosphericWeather26 weather;
  static Investigation11 inv;
  static VillageResident10[] actors;
  static Transform homes;
  static Cinematic15 film;
  [InitializeOnLoadMethod] static void Launch(){
   if(RollSuite){
    EditorApplication.playModeStateChanged-=ResumeRoll;
    EditorApplication.playModeStateChanged+=ResumeRoll;
   }
   if((!Application.isBatchMode&&!ControlsSession)||!SessionState.GetBool(Key,false))return;
   start=EditorApplication.timeSinceStartup;
   if(RollSuite)Debug.Log("NEG sessão "+FilmRuns[RollIndex]);
   EditorApplication.update+=Tick;
  }
  static void Setup(){
   film=Object.FindAnyObjectByType<Cinematic15>();
   Object.FindAnyObjectByType<Menu16>().SendMessage("Resume");
   film.SendMessage("Finish");
   typeof(Cinematic15).GetField("next",Hidden).SetValue(film,9);
   inv=Object.FindAnyObjectByType<Investigation11>();
   typeof(Menu16).GetProperty("FreeExploration").SetValue(null,false);
   inv.RestoreMask(0);
   Phenomena12.Rest(600);
   actors=Object.FindObjectsByType<VillageResident10>().OrderBy(r=>Objectives1201.ResidentIndex(r.residentName)).ToArray();
   Assert(actors.Length==8,"Elenco");
   homes=GameObject.Find("Village homes").transform;
   weather=Object.FindAnyObjectByType<AtmosphericWeather26>();
   camera=new GameObject("Câmera de ensaio").AddComponent<Camera>();
   camera.enabled=false;camera.nearClipPlane=.045f;camera.farClipPlane=172;
   var visitor=Object.FindAnyObjectByType<FoundationPlayer>();
   var body=visitor.GetComponent<CharacterController>();
   if(body)body.enabled=false;
   visitor.transform.position=new Vector3(-1.86f,.33f,-60.5f);
   if(body)body.enabled=true;
   typeof(AtmosphericWeather26).GetField("nextWeather",Hidden).SetValue(weather,600f);
   Time.timeScale=1;Time.captureDeltaTime=1f/24;
  }
  static void Shot(string label,Vector3 eye,Vector3 look,float angle=52){
   camera.transform.position=eye;camera.transform.LookAt(look);
   camera.fieldOfView=angle;camera.aspect=16f/9;
   var rt=RenderTexture.GetTemporary(1152,648,24,RenderTextureFormat.ARGB32);
   var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
   var old=RenderTexture.active;
   try{
    camera.targetTexture=rt;camera.Render();camera.Render();
    RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
    File.WriteAllBytes(Folder+label+".png",tex.EncodeToPNG());
   }finally{
    camera.targetTexture=null;RenderTexture.active=old;
    RenderTexture.ReleaseTemporary(rt);Object.Destroy(tex);
   }
  }
  static void Album(){
   var home=homes.Find("Casa 3");
   var radio=homes.Find("Casa 1");
   if(step==29){
    var yard=GameObject.Find("Household detail Casa 3").transform;
    var line=GameObject.Find("Household detail Casa 5").transform;
    Shot("varal",line.TransformPoint(.46f,1.57f,-2.18f),line.TransformPoint(0,1.37f,0),43);
    Shot("rede",yard.TransformPoint(.46f,1.57f,-2.18f),yard.TransformPoint(0,1.37f,0),43);
    Shot("varanda",home.TransformPoint(-.27f,2.13f,-6.62f),home.TransformPoint(-1.35f,1.65f,-3.8f));
    Shot("cafe",home.TransformPoint(-.562f,1.93f,-4.52f),home.TransformPoint(-1.99f,1.397f,-4.106f),48);
    Shot("pesca",homes.Find("Casa 2").TransformPoint(-.693f,1.93f,-3.473f),homes.Find("Casa 2").TransformPoint(-1.933f,1.27f,-4.37f),62);
    Shot("cozinha",radio.TransformPoint(.08f,2.26f,-.72f),radio.TransformPoint(1.51f,1.61f,.91f),57);
    Shot("rua",new(2.45f,1.67f,-58.6f),new(8,1.89f,-48));
   }
   if(step==31)Time.timeScale=5;
   if(step==215){inv.RestoreMask(3);Time.timeScale=4;}
   if(step==294){Shot("poente",new(2.45f,1.67f,-58.6f),new(8,1.89f,-48));inv.RestoreMask(15);}
   if(step==379){
    Shot("noite",new(2.45f,1.67f,-58.6f),new(8,1.89f,-48));
    Shot("lampiao",home.TransformPoint(1.36f,1.94f,-7.65f),home.TransformPoint(.6f,1.83f,-3.46f));
    Time.timeScale=1;
    if(baseline)End(0);
   }
  }
  static Vector3[] origins;
  static float[] ranges;
  static float peak,nightLevel,dusk,windAngle,alarm,calm;
  static Transform[] cloth;
  static Quaternion[] before;
  static int work,chat,alerts,meetingFrames,staticSides,linesHeard,patrol;
  static readonly string[] lastWords=new string[8];
  static bool trailShot;
  static Vector3[] rested;
  static void StreetActivity(){
   for(int i=0;i<actors.Length;i++){
    var actor=actors[i];
    if(!string.IsNullOrEmpty(actor.StreetLine)){
     linesHeard|=1<<i;
     lastWords[i]=actor.StreetLine;
    }
    if(actor.RoutineState=="Olhando a rua"){
     if(rested[i]==Vector3.zero)rested[i]=actor.transform.position;
     if(Vector3.Distance(rested[i],actor.transform.position)>.35f)patrol|=1<<i;
    }else rested[i]=Vector3.zero;
   }
   if(!trailShot&&actors[4].InCompany&&actors[7].InCompany&&lastWords[7]!=null){
    var mid=(actors[4].transform.position+actors[7].transform.position)*.5f;
    Shot("trilha",mid+new Vector3(.25f,1.55f,-3.34f),mid+Vector3.up*1.08f,42);
    trailShot=true;
   }
   if(step==214){
    Debug.Log($"RC159 falas na rua={linesHeard:X} trilha={trailShot} guia={lastWords[4]} resposta={lastWords[7]}");
    Assert((linesHeard&6)==6,"Falas de Celina e Raimundo");
   }
  }
  static AudioSource[] channels;
  static float radioX,staticPeak;
  static void Interference(){
   if(step==873){
    var director=Object.FindAnyObjectByType<AnomalyDirector>();
    channels=Object.FindObjectsByType<AudioSource>().Where(s=>s.name.StartsWith("Voz ambiental ")).ToArray();
    var eye=InteractionFocus120.View();
    radioX=eye.transform.position.x;
    typeof(AnomalyDirector).GetMethod("Begin",Hidden).Invoke(director,new object[]{16,eye});
    Time.timeScale=2;
   }
   foreach(var s in channels){
    if(!s||!s.isPlaying||!s.clip||s.clip.name!="Static"||s.spatialBlend<.99f)continue;
    float offset=s.transform.position.x-radioX;
    if(Mathf.Abs(Mathf.Abs(offset)-7f)>.2f)continue;
    staticPeak=Mathf.Max(staticPeak,Maximum(s));
    if(s.timeSamples>0)staticSides|=offset>0?1:2;
   }
   if(step==1003){
    Debug.Log($"RC159 estática lados={staticSides} pico={staticPeak:F6}");
    Assert(staticSides==3&&staticPeak>0&&!AnomalyDirector.Active,"Rádio nas duas margens da rua");
    // Keep a long campaign night to verify that pauses at the door end.
    typeof(Menu16).GetProperty("FreeExploration").SetValue(null,false);
    Time.timeScale=6;Phenomena12.Rest(180);
   }
  }
  static AudioSource insects,tuning;
  static int radioStart;
  static bool radioAdvanced,seenPair;
  static float lowestWick=1;
  static readonly float[] output=new float[1024];
  static float Maximum(AudioSource source=null){
   if(source)source.GetOutputData(output,0);else AudioListener.GetOutputData(output,0);
   float max=0;foreach(float sample in output)max=Mathf.Max(max,Mathf.Abs(sample));return max;
  }
  static readonly HouseDoor91[] doors=new HouseDoor91[3];
  static void CheckRecords(){
   var book=OptionalArchive68.Current;
   Assert(book&&book.documents.Length==11&&book.notes.Length==11&&book.titles.Length==11,"Registros das casas");
   for(int id=8;id<11;id++){
    Transform page=book.documents[id];
    var home=page.parent;
    bool clear=false;
    for(int i=0;i<6;i++){
     Vector3 eye=home.TransformPoint(.29f,.0f+1.57f,.28f+i*.286f);
     var d=page.position-eye;
     if(Physics.Raycast(eye,d.normalized,out var hit,3,~0,QueryTriggerInteraction.Ignore)&&book.Index(hit.transform)==id){
      clear=true;break;
     }
    }
    Assert(clear,"Registro encoberto "+id);
    // A letter may be on a dining table or directly under the room.
    // The entrance is a sibling of the interior, not part of the furniture.
    var house=home;
    while(house&&house.parent!=homes)house=house.parent;
    Assert(house&&house.Find("RC06 Interior"),"Casa do bilhete "+id);
    var hinge=house.GetComponentsInChildren<HouseDoor91>().FirstOrDefault(d=>d.transform.Find("Door"));
    doors[id-8]=hinge;
    Assert(hinge&&hinge.enabled&&hinge.transform.Find("Door").GetComponent<Collider>(),"Porta de "+house.name);
   }
   Debug.Log("RC159 três documentos com visada a menos de 3 m e portas articuladas");
  }
  static void TestNotes(){
   var archive=OptionalArchive68.Current;
   var field=typeof(OptionalArchive68).GetField("mask",Hidden);
   var answer=typeof(VillageDialogue10).GetMethod("DayAnswer",BindingFlags.Static|BindingFlags.NonPublic);
   int saved=(int)field.GetValue(archive), documents=inv.Total;
   string Answer(int id)=>(string)answer.Invoke(null,new object[]{actors[id],id});
   try{
    field.SetValue(archive,0);
    var normal=Enumerable.Range(0,8).Select(Answer).ToArray();
    int[] owners={2,0,1};
    for(int card=0;card<3;card++){
     field.SetValue(archive,1<<(8+card));
     for(int id=0;id<actors.Length;id++)
      Assert((Answer(id)!=normal[id])==(id==owners[card]),"Vínculo do bilhete "+card);
    }
    Assert(inv.Total==documents,"Registro opcional alterou a campanha");
    Debug.Log("RC159 três bilhetes, 24 vínculos de diálogo verificados em memória");
   }finally{field.SetValue(archive,saved);}
  }
  static void Talk(){
   var ui=Object.FindAnyObjectByType<VillageDialogue10>();
   var answers=new System.Collections.Generic.HashSet<string>();
   for(int i=0;i<actors.Length;i++){
    ui.SendMessage("Open",actors[i]);
    ui.SendMessage("Questions");
    var topics=(string[])typeof(VillageDialogue10).GetField("topics",Hidden).GetValue(ui);
    Assert(Lex.Show(topics[^2]).Contains("movimento"),"Opção de conversa");
    ui.SendMessage("SelectTopic",topics.Length-2);
    var lines=(string[])typeof(VillageDialogue10).GetField("lines",Hidden).GetValue(ui);
    answers.Add(lines[0]);
    ui.SendMessage("Close");
    Assert(!VillageDialogue10.Speaking,"Saída");
   }
   Assert(answers.Count==8,"Falas duplicadas");
   Debug.Log("RC159 oito respostas individuais, oito conversas encerradas");
  }
  static void Validate(){
   if(step==1){
    origins=actors.Select(a=>a.transform.position).ToArray();ranges=new float[actors.Length];rested=new Vector3[actors.Length];
    var audio=Object.FindObjectsByType<AudioSource>();
    insects=audio.FirstOrDefault(a=>a.name=="Grilos da rua");
    Debug.Log($"RC159 ouvintes={Object.FindObjectsByType<AudioListener>().Count(l=>l.isActiveAndEnabled)} fontes={audio.Length} canais={AudioSettings.speakerMode}");
    cloth=Object.FindObjectsByType<MeshFilter>().Where(p=>p.name=="Roupa ao vento").Select(p=>p.transform).ToArray();
    before=cloth.Select(t=>t.localRotation).ToArray();
    CheckRecords();
   }
   if(step==27){
    for(int i=0;i<cloth.Length;i++)windAngle=Mathf.Max(windAngle,Quaternion.Angle(before[i],cloth[i].localRotation));
    var props=Object.FindObjectsByType<MeshFilter>();
    int pieces=props.Count(p=>p.name=="Roupa ao vento");
    int lamps=props.Count(p=>p.name=="Pavio");
    int trays=props.Count(p=>p.name=="Varanda em uso");
    Debug.Log($"RC159 roupas={pieces} lampiões={lamps} conjuntos de varanda={trays} vento={windAngle:F3}");
    Assert(pieces==60&&lamps==13&&trays==13&&windAngle>.005f,"Conjuntos");
    Assert(weather.Daylight>.93f,"Dia");
    Assert(homes.Find("Casa 3/Warm lantern").GetComponent<Light>().intensity<.02f,"Lampião de dia");
    Talk();TestNotes();
   }
   for(int i=0;i<actors.Length;i++){
    var who=actors[i];
    ranges[i]=Mathf.Max(ranges[i],Vector3.Distance(who.transform.position,origins[i]));
    if(who.InCompany)chat|=1<<i;
    if(who.Unease>.14f)alerts|=1<<i;
    if(who.RoutineState is "Pescando" or "Cuidando da varanda" or "Verificando o rádio" or "Sentada" or "Conferindo o caminho" or "Observando a rua" or "Separando encomendas" or "Conferindo a bússola")work|=1<<i;
    if(i==1||i==2)alarm=Mathf.Max(alarm,who.Unease);
   }
   if(!seenPair&&actors[1].InCompany&&actors[2].InCompany&&++meetingFrames>=7){
    var midpoint=(actors[1].transform.position+actors[2].transform.position)*.5f;
    Shot("encontro",midpoint+new Vector3(-3.49f,1.52f,.16f),midpoint+Vector3.up*1.02f,41);
    seenPair=true;
   }
   StreetActivity();
   peak=Mathf.Max(peak,Maximum());
   if(step==42||step==67)
    foreach(var door in doors)typeof(HouseDoor91).GetField("open",Hidden).SetValue(door,step==42);
   if(step==64||step==91){
    foreach(var door in doors){
     float open=(float)typeof(HouseDoor91).GetField("amount",Hidden).GetValue(door);
     Assert(step==64?open>.97f:open<.03f,"Giro de "+door.name+" "+open);
    }
    Debug.Log(step==64?"RC159 três portas abertas":"RC159 três portas fechadas");
   }
   if(step==294){
    dusk=weather.Daylight;Debug.Log($"RC159 poente={dusk:F3}");
    Assert(dusk>.43f&&dusk<.63f,"Poente");
   }
   if(step==379){
    Assert(weather.Daylight<.05f,"Noite");
    float power=homes.Find("Casa 3/Warm lantern").GetComponent<Light>().intensity;
    Debug.Log($"RC159 lampião à noite={power:F2}");Assert(power>1,"Lampião");
    Debug.Log($"RC159 noite={weather.Daylight:F3} rotinas={work:X} encontros={chat:X} alcances={string.Join(", ",ranges.Select(x=>x.ToString("F1")))}");
    Assert(ranges.All(x=>x>.38f),"Deslocamentos");
    Assert(seenPair&&work==255,"Rotinas e encontro");
    var listener=InteractionFocus120.View();
    Assert(listener,"Câmera");
    AmbientSound130.Play(AmbientSound130.Cue.Tuning,AmbientSound130.Bus.Ambiente,listener.transform.position+listener.transform.forward,.56f,true);
    tuning=Object.FindObjectsByType<AudioSource>().FirstOrDefault(a=>a.isPlaying&&a.clip&&a.clip.name=="Tuning");
    if(tuning)radioStart=tuning.timeSamples;
   }
   if(step>=379&&step<399){
    if(tuning&&tuning.isPlaying&&tuning.timeSamples>radioStart)radioAdvanced=true;
    if(insects)nightLevel=Mathf.Max(nightLevel,Maximum(insects));
   }
   if(step==398){
    Debug.Log($"RC159 saída de áudio pico={peak:F6}, sintonia avançou={radioAdvanced}, insetos tocando={insects&&insects.isPlaying}, amostra={nightLevel:F6}");
    var director=Object.FindAnyObjectByType<AnomalyDirector>();
    Debug.Log($"RC159 foco={Cursor.lockState} bloqueio={InteractionFocus120.Blocked()} filme={film.Playing} cena={CinematicAtmosphere133.Visible} roteiro={StoryEvents1211.Active} sinal={Object.FindAnyObjectByType<Phenomena12>().SignalActive}");
    Assert(director,"Diretor de anomalias");
    typeof(AnomalyDirector).GetField("seen",Hidden).SetValue(director,-1); // rehearsal never records a sighting
    camera.transform.position=new Vector3(3.3f,1.65f,-57);
    camera.transform.LookAt(new Vector3(8,2.79f,-49));
    typeof(AnomalyDirector).GetMethod("Begin",Hidden).Invoke(director,new object[]{14,camera});
    Time.timeScale=2;
   }
   if(step>398&&step<=560){
    float k=AnomalyDirector.Lamp(homes.Find("Casa 3/Warm lantern").position);
    lowestWick=Mathf.Min(lowestWick,k);
   }
   if(step==437)Shot("sinal",new(3.3f,1.65f,-57),new(8,3.25f,-49));
   if(step==568){
    Debug.Log($"RC159 susto={alarm:F2} testemunhas={alerts:X} pavio={lowestWick:F2} anomalia={AnomalyDirector.Current}");
    Assert(lowestWick<.98f&&alarm>.2f&&!AnomalyDirector.Active,"Interrupção e retomada");
    calm=Mathf.Max(actors[1].Unease,actors[2].Unease);
    Time.timeScale=4;
    typeof(Menu16).GetProperty("FreeExploration").SetValue(null,true);
   }
   if(step==717){
    float recovery=Mathf.Max(actors[1].Unease,actors[2].Unease);
    Debug.Log($"RC159 recuperação={recovery:F2}, exploração={weather.Daylight:F2}");
    Assert(recovery<calm&&weather.Daylight>.75f,"Transição de volta ao dia");
    Assert(insects&&insects.isPlaying&&nightLevel>0&&peak>.00001f&&radioAdvanced,"Reprodução de áudio");
    var clock=typeof(AtmosphericWeather26).GetField("localTime",Hidden);
    clock.SetValue(weather,.45f);
   }
   if(step==873){
    Debug.Log($"RC159 exploração à noite={weather.Daylight:F3}");
    Assert(weather.Night,"Ciclo livre");
   }
   if(step>=873&&step<=1003)Interference();
   if(step==1420){
    Debug.Log($"RC159 saídas depois da pausa na porta={patrol:X}");
    Assert(patrol!=0,"Retorno à rua");
    End(0);
   }
  }
  static readonly string[] labels={"bento","celina","raimundo","luzia","antonio","francisca","joana","nilo"};
  static Vector3[] starts;
  static FoundationPlayer visitor;
  static VillageDialogue10 ui;
  static readonly Vector3[] sides={new(.4f,0,1),new(-1,0,.2f),new(-1,0,.3f),new(1,0,-.2f),
    new(-.7f,0,-1),new(1,0,-.6f),new(-1,0,.16f),new(-.3f,0,-1)};
  static UnityEngine.InputSystem.Keyboard keyboard;
  static readonly System.Collections.Generic.HashSet<string> replies=new();
  static int visitsBefore,storyBefore,ready,exits;
  static void KeyPress(params UnityEngine.InputSystem.Key[] keys){
   UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(keys));
  }
  static void CheckWork(VillageResident10 actor,int id,ResidentAnimation14 rig){
   var field=typeof(VillageDialogue10);
   string[] Read(string name)=>(string[])field.GetField(name,Hidden).GetValue(ui);
   void Ask(){ui.SendMessage("Questions");ui.SendMessage("SelectTopic",Read("topics").Length-3);}
   Assert(actor.Demonstrating&&Read("topics").Length==3,"Escolha de ofício "+actor.name);
   var prop=(Transform)typeof(ResidentAnimation14).GetField(id==0?"pole":"tool",Hidden).GetValue(rig);
   Assert(prop&&prop.gameObject.activeInHierarchy&&prop.localScale.sqrMagnitude>.75f,"Objeto de ofício "+actor.name);
   string first=(string)field.GetField("offer",Hidden).GetValue(ui);
   ui.SendMessage("SelectTopic",2);
   Assert(!actor.SharedWork&&!actor.Demonstrating,"Desistência alterou memória");
   Ask();
   ui.SendMessage("SelectTopic",(object)0);replies.Add(Read("lines")[0]);
   Assert(actor.SharedWork,"Resposta descartada");
   Ask();
   Assert((string)field.GetField("offer",Hidden).GetValue(ui)!=first,"Repetição "+actor.name);
   ui.SendMessage("SelectTopic",1);replies.Add(Read("lines")[0]);
  }
  static void Workday(){
   if(step==1){
    visitor=Object.FindAnyObjectByType<FoundationPlayer>();
    visitor.GetComponent<CharacterController>().enabled=false;
    visitor.enabled=false;
    starts=actors.Select(a=>a.transform.position).ToArray();
    ui=Object.FindAnyObjectByType<VillageDialogue10>();
    foreach(var a in actors)a.speed=0;
    // Batch mode has no focused Game view. Use isolated settings and a virtual keyboard.
    var settings=Object.Instantiate(InputSystem.settings);
    settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
    settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    InputSystem.settings=settings;
    keyboard=InputSystem.AddDevice<Keyboard>();
    keyboard.MakeCurrent();
    visitsBefore=PlayerPrefs.GetInt("Colares.Interviews1201",0);storyBefore=inv.Total;
   }
   int id=(step-1)/53, frame=(step-1)%53;
   var a1=actors[id];
   var pos=starts[id];
   var fwd=sides[id].normalized;
   if(frame==0){
    visitor.transform.position=pos+fwd*2.42f;
    visitor.transform.LookAt(pos);
    var eye=InteractionFocus120.View();
    eye.transform.LookAt(pos+Vector3.up*1.3f);
    Physics.SyncTransforms();
   }
   if(frame==3){
    Debug.Log($"RC159 mira {a1.name} foco={InteractionFocus120.Target()} teclado={keyboard.enabled}");
   }
   if(frame==3&&InteractionFocus120.Target()==a1){
    KeyPress(Controls159.Binding(Cmd.Use));
   }
   if(frame==5)KeyPress();
   if(frame==6){
    Debug.Log($"RC159 abertura por E {id} {VillageDialogue10.Speaking==a1}");
    if(VillageDialogue10.Speaking==a1)ready|=1<<id;
    else ui.SendMessage("Open",a1);
   }
   if(frame==9){
    Assert(VillageDialogue10.Speaking==a1,"Conversa "+a1.name);
    ui.SendMessage("Questions");
    var topics=(string[])typeof(VillageDialogue10).GetField("topics",Hidden).GetValue(ui);
    ui.SendMessage("SelectTopic",topics.Length-(Arg("-prior1591")?2:3));
   }
   if(frame==43){
    Assert(VillageDialogue10.Speaking==a1,"Conversa ativa "+a1.name);
    var rig=a1.GetComponent<ResidentAnimation14>();
    Debug.Log($"RC159 ofício {id} {a1.residentName} rig={rig!=null} braços={rig&&rig.leftElbow&&rig.rightElbow} ação={a1.RoutineState}");
    var angle=Quaternion.Euler(0,-24,0)*fwd;
    Shot(labels[id],pos+angle*2.13f+Vector3.up*1.51f,pos+Vector3.up*1.13f,43);
    if(!Arg("-prior1591"))CheckWork(a1,id,rig);
   }
   if(frame==46)KeyPress(UnityEngine.InputSystem.Key.Escape);
   if(frame==48)KeyPress();
   if(frame==50){
    Debug.Log($"RC159 saída por Esc {id} {!VillageDialogue10.Speaking}");
    if(!VillageDialogue10.Speaking)exits|=1<<id;
    else ui.SendMessage("Close");
   }
   if(frame==52){
    Assert(!VillageDialogue10.Speaking&&!a1.Demonstrating&&Time.timeScale>0,"Saída com Esc "+a1.name);
    if(id==7){
     Debug.Log($"RC159 respostas={replies.Count} alvos E={ready:X} saídas com Esc={exits:X}");
     Assert(Arg("-prior1591")||replies.Count==16,"Respostas");
     Assert(ready==255&&exits==255,"Entrada E e saída Esc");
     Assert(inv.Total==storyBefore&&PlayerPrefs.GetInt("Colares.Interviews1201",0)==visitsBefore,"Progresso indevido");
     End(0);
    }
   }
  }
  static void Tick(){
   try{
    if(EditorApplication.timeSinceStartup-start>(Arg("-thresholds")?540:260))throw new TimeoutException("Ensaio da vila");
    if(!EditorApplication.isPlaying||Time.frameCount<9||last==Time.frameCount)return;
    last=Time.frameCount;
    if(Arg("-controls")||Arg("-controlsBefore")){ControlsCheck();return;}
    if(!camera){Setup();return;}
    step++;
    if(Arg("-immersion")){Valley();return;}
    if(Arg("-rooms")){Rooms();return;}
    if(Arg("-nightfall")){NightWatch();return;}
    if(Arg("-chores")){Workday();return;}
    Album();
    if(!baseline)Validate();
   }catch(Exception e){Debug.LogException(e);End(1);}
  }
  static void End(int result){
   Time.captureDeltaTime=0;Time.timeScale=1;
   EditorApplication.update-=Tick;
   SessionState.EraseBool(Key);
   RestoreWalkInput();
   try{restoreGameView?.Invoke();}catch(Exception e){Debug.LogWarning(e.Message);}
   if(result==0&&RollSuite&&RollIndex+1<(Arg("-reentrada35")?2:FilmRuns.Length)){
    Debug.Log("NEG fim "+FilmRuns[RollIndex]);
    SessionState.SetInt(Key+".roll",RollIndex+1);
    SessionState.SetBool(Key+".next",true);
    EditorApplication.ExitPlaymode();
    return;
   }
   Debug.Log("RC159 saída "+result);
   EditorApplication.Exit(result);
  }
 }
}
