using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 // Use a separate Editor session with -reels157. This runner exits that session.
 public static class Reels157 {
  const string Key="Colares.Reels157";
  static bool Flag(string name)=>Array.IndexOf(Environment.GetCommandLineArgs(),name)>=0;
  static bool before=>Flag("-previous157")||SessionState.GetBool(Key+"Before",false);
  static string folder=>"QA/Screenshots/UltimateAmazon/"+(before?"Before/":"After/");
  static readonly (string file,Vector3 eye,Vector3 aim)[] sites={
   ("vila",new(5,5,-73),new(-4,1,-47)),
   ("fachada",new(-2,1.7f,-65),new(-11,2.1f,-65)),
   ("sala",default,default),
   ("cozinha",default,default),
   ("canoa",new(-66.7f,2.8f,-34.8f),new(-65.96f,-.08f,-37.81f)),
   ("rio",new(-72,2,-41),new(-61,.5f,-34)),
   ("cais",new(-52,2.12f,-32),new(-65,1.15f,-34)),
   ("mata",new(31,1.72f,0),new(47,2.45f,0)),
   ("trilha",new(64,1.75f,0),new(83,2.32f,0)),
   ("rua",new(-1,1.83f,-72),new(1,1.9f,-48)),
   ("largo",new(2.4f,1.64f,166.5f),new(0,2.7f,181)),
   ("capela",new(0,1.88f,179.4f),new(0,1.49f,186.4f)),
   ("posto",new(-1,1.64f,105),new(-9.4f,2,114)),
   ("radio",new(-6.94f,1.55f,112.47f),new(-6.1f,1.06f,114)),
   ("feira",new(1,1.65f,100),new(11,1.87f,112)),
   ("travessa",new(1.1f,1.65f,128),new(-9.5f,2.14f,148)),
   ("ponte",new(183.5f,1.68f,7.5f),new(195,1.42f,8)),
   ("igarape",new(194.32f,1.83f,7.7f),new(195,.5f,18)),
   ("cabana",new(234.83f,1.68f,25.9f),new(238,1.98f,34)),
   ("interior",new(238,1.88f,33.23f),new(237.93f,1.28f,36.55f)),
   ("lanterna",new(188.5f,1.68f,8),new(200,1.17f,8)),
   ("vigilia",new(0,1.65f,165),new(0,2.3f,180)),
   ("escuro",new(237.9f,1.82f,33.52f),new(239.5f,1.25f,36.4f))
  };
  static readonly (int index,float time)[] scenes={
   (0,-1),(0,.18f),(0,.51f),(0,.84f),(1,.17f),(1,.81f),
   (1,.5f),(2,.16f),(2,.51f),(2,.82f),(3,.17f),(3,.51f),(3,.83f),(4,.18f),(4,.83f),
   (5,.17f),(5,.51f),(5,.83f),(6,.18f),(6,.51f),(6,.82f),(7,.16f),(7,.5f),(7,.82f),
   (8,.14f),(8,.36f),(8,.82f)
  };
  static int stage=-1,frames,previous;
  static double started;
  static Cinematic15 cine;
  static FoundationPlayer player;
  static AtmosphericWeather26 weather;
  static Light torch;
  static Camera eye;
  static CharacterController controller;
  static FieldInfo Field(string name)=>typeof(Cinematic15).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic);
  static void Set(string name,object value)=>Field(name).SetValue(cine,value);
  static void Require(bool ok,string message){if(!ok)throw new InvalidDataException(message);}
  public static void CaptureOpenScene(bool reference){
   var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
   Require(!EditorApplication.isPlayingOrWillChangePlaymode&&!scene.isDirty&&scene.path==Immersion149.Destination&&
     UnityEngine.SceneManagement.SceneManager.sceneCount==1,"A cena deve estar salva e aberta sozinha");
   Require(reference==(GameObject.Find("Caminhos 157")==null),"Versão da cena incorreta");
   SessionState.SetBool(Key+"Before",reference);
   Directory.CreateDirectory(folder);
   SessionState.SetBool(Key,true);EditorApplication.EnterPlaymode();
  }
  public static void VerifyDistrict(){
   Require(Application.isBatchMode,"Sessão isolada");
   Village151.District157();
   Immersion149.Smoke();
  }
  public static void Run(){
   Require(Flag("-reels157"),"Rodar em sessão de captura isolada");
   try{
    if(Flag("-trim157"))Village151.Trim157();
    if(Flag("-district157"))Village151.District157();
    else Reconstruction150.Audit();
    Require(before==(GameObject.Find("Caminhos 157")==null),"Pasta de comparação incompatível");
    Directory.CreateDirectory(folder);
    SessionState.SetBool(Key,true);EditorApplication.EnterPlaymode();
   }catch(Exception e){Debug.LogException(e);End(1);}
  }
  [InitializeOnLoadMethod]static void Start(){
   if(!SessionState.GetBool(Key,false))return;
   started=EditorApplication.timeSinceStartup;
   EditorApplication.update+=Tick;
  }
  static void End(int result){
   SessionState.EraseBool(Key);EditorApplication.update-=Tick;
   SessionState.EraseBool(Key+"Before");
   Debug.Log("RC157 saída "+result);
   if(Flag("-reels157"))EditorApplication.Exit(result);
   else EditorApplication.ExitPlaymode();
  }
  static void Tick(){
   try{
    if(EditorApplication.timeSinceStartup-started>410)throw new TimeoutException();
    if(!EditorApplication.isPlaying)return;
    Application.runInBackground=true;
    if(Time.frameCount==previous||Time.frameCount<5)return;
    previous=Time.frameCount;
    if(stage<0){
     cine=Object.FindAnyObjectByType<Cinematic15>();
     var menu=Object.FindAnyObjectByType<Menu16>();
     if(!menu||!cine)return;
     if(frames++==24)ScreenCapture.CaptureScreenshot(folder+"menu.png");
     if(frames<31)return;
     frames=0;
     var home=GameObject.Find("Casa 0/RC06 Interior").transform;
     sites[2]=("sala",home.TransformPoint(-.45f,1.58f,2.47f),home.TransformPoint(0,.96f,-.9f));
     sites[3]=("cozinha",home.TransformPoint(.04f,1.54f,-2.55f),home.TransformPoint(0,.91f,1.87f));
     menu.SendMessage("Resume");cine.SendMessage("Finish");
     Set("next",9);Phenomena12.Rest(350);
     eye=cine.gameplay;player=eye.GetComponentInParent<FoundationPlayer>();controller=player.GetComponent<CharacterController>();
     torch=Object.FindAnyObjectByType<Interaction17>().flashlight;
     weather=Object.FindAnyObjectByType<AtmosphericWeather26>();
     Debug.Log($"RC157 Game View {Screen.width}x{Screen.height} perto={eye.nearClipPlane} FOV={eye.fieldOfView}");
     for(int i=0;i<16;i++)Debug.Log($"RC157 pista {i} {cine.investigation.Item(i).position:F2} {cine.investigation.Title(i)}");
     stage++;return;
    }
    int reel=stage-sites.Length;
    if(reel>=scenes.Length){
     if(leg==4){Survey();return;}
     if(frames==0)cine.SendMessage("Finish");
     if(++frames<30)return;
     if(frames>30&&Flag("-survey157")){Survey();return;}
     Require(!cine.Playing&&player.enabled&&eye.enabled,"Retorno da câmera");
     Require(Object.FindObjectsByType<AudioListener>().Count(a=>a.isActiveAndEnabled)==1,"Ouvintes após encerrar");
     Require(Directory.GetFiles(folder,"*.png").Length>=sites.Length+scenes.Length+1,"Capturas pendentes");
     if(!before){
      Require(torch&&torch.enabled,"Retorno da lanterna");
      foreach(string key in new[]{"dialIndex","carriage","bellPull","hangingPrint"}){
       var pivot=(Transform)Field(key).GetValue(cine);
       Require(pivot,"Pivô ausente "+key);
       if(key=="dialIndex"||key=="carriage")
        Require(pivot.localPosition==(Vector3)Field(key=="carriage"?"carriageRest":"indexRest").GetValue(cine),key);
       else Require(Quaternion.Angle(pivot.localRotation,(Quaternion)Field(key=="bellPull"?"pullRest":"printRest").GetValue(cine))<.1f,key);
      }
      Debug.Log("RC157 retorno de luz, câmera, ouvinte e quatro objetos OK");
     }
     if(!before&&Flag("-survey157")){
      int layer=LayerMask.NameToLayer("Detalhes da vila");
      Require(layer>=0&&eye.layerCullDistances[layer]>0,"Distância da decoração");
      return;
     }
     End(0);return;
    }
    string file;
    if(reel<0){
     var site=sites[stage];file=site.file;
     bool dark=stage>=20;
     torch.enabled=dark;
     if(frames==0){
      var rotation=Quaternion.LookRotation(site.aim-site.eye);
      controller.enabled=false;
      player.transform.SetPositionAndRotation(site.eye-Vector3.up*eye.transform.localPosition.y,Quaternion.Euler(0,rotation.eulerAngles.y,0));
      typeof(FoundationPlayer).GetField("pitch",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(player,Mathf.DeltaAngle(0,rotation.eulerAngles.x));
      if(stage<10){
       player.enabled=false;
       player.transform.SetPositionAndRotation(site.eye-Vector3.up*eye.transform.localPosition.y,Quaternion.Euler(0,rotation.eulerAngles.y,0));
       eye.transform.rotation=rotation;
      }else{controller.enabled=true;player.enabled=true;}
     }
     SetPeriod(dark?0:1);
     if(!before&&stage==20&&frames==39){
      var model=(Transform)typeof(FoundationPlayer).GetField("fieldLamp",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(player);
      Require(model&&model.gameObject.activeInHierarchy&&model.GetComponentsInChildren<MeshFilter>().Length>=6&&
        model.GetComponentsInChildren<Collider>().Length==0&&torch.enabled&&torch.intensity>0,"Lanterna de mão");
     }
     if(stage==20&&frames==39)Debug.Log($"RC157 lanterna {torch.enabled} {torch.intensity} {eye.transform.position:F2} {eye.fieldOfView:F1}");
    }else{
     var take=scenes[reel];
     file="cena-"+take.index+"-"+(take.time<0?"abertura":Mathf.RoundToInt(take.time*100).ToString());
     if(frames==0){
      if(cine.ActiveSequence!=take.index){
       cine.SendMessage("Finish");cine.SendMessage("Begin",take.index);
      }
      Time.timeScale=.12f;
     }
     SetPeriod(AtmosphericWeather26.Period(take.index*2));
     if(take.time<0)Set("prologueTime",5.5f);
     else{
      Set("prologue",false);
      Set("elapsed",(float)Field("duration").GetValue(cine)*take.time);
     }
     if(!before)Require(!torch.enabled,"Luz em cena "+file);
     Require(cine.ActiveSequence==take.index&&!eye.enabled&&!player.enabled,"Controle de cena "+file);
    }
    int shutter=reel>=0?10:stage==20||stage==0?42:16;
    if(++frames==shutter){
     Require(Object.FindObjectsByType<AudioListener>().Count(a=>a.isActiveAndEnabled)==1,"Ouvinte "+file);
     ScreenCapture.CaptureScreenshot(folder+file+".png");
     var lens=reel<0?eye.transform:cine.Ears;
     Debug.Log($"RC157 {file} {lens.position:F2} {lens.forward:F2}");
    }
    if(frames>shutter+4){stage++;frames=0;}
   }catch(Exception e){Debug.LogException(e);End(1);}
  }
  // Called by the campaign smoke test on reaching each chapter, including the epilogue.
  internal static void CheckSequence(Cinematic15 film,int chapter){
   var lamp=Object.FindAnyObjectByType<Interaction17>().flashlight;
   var lens=film.Ears.GetComponent<Camera>();
   Require(!lamp.enabled&&lens.enabled&&!film.gameplay.enabled,"Entrada na cena "+chapter);
   Field("prologue").SetValue(film,false);
   float seconds=(float)Field("duration").GetValue(film);
   Vector3 last=default;
   for(int part=0;part<3;part++){
    float time=part==0?.14f:part==1?.47f:.84f;
    Field("elapsed").SetValue(film,time*seconds);
    film.SendMessage("EditShot");
    Require((int)Field("beat").GetValue(film)==chapter*3+part&&lens.fieldOfView>20&&lens.fieldOfView<80&&
       Vector3.Distance(last,film.Ears.position)>.02f,"Câmera "+chapter+" / "+part);
    last=film.Ears.position;
    Transform Pivot(string name)=>(Transform)Field(name).GetValue(film);
    bool Shift(string key,string rest)=>Vector3.Distance(Pivot(key).localPosition,(Vector3)Field(rest).GetValue(film))>.001f;
    bool Swing(string key,string rest)=>Quaternion.Angle(Pivot(key).localRotation,(Quaternion)Field(rest).GetValue(film))>.1f;
    switch(chapter*3+part){
     case 4:Require((VillageResident10)Field("witness").GetValue(film),"Depoimento");break;
     case 7:Require(Shift("dialIndex","indexRest"),"Ponteiro");break;
     case 10:Require(CinematicAtmosphere133.Visible&&Shader.GetGlobalVector("_ColaresGlimmer").w>0,"Reflexo");break;
     case 16:Require(Swing("bellPull","pullRest"),"Sino");break;
     case 19:Require(CinematicAtmosphere133.Visible,"Igarapé");break;
     case 20:Require(Swing("hangingPrint","printRest"),"Fotografia");break;
     case 22:Require(Shift("carriage","carriageRest"),"Máquina");break;
    }
   }
   film.SendMessage("Finish");
   Require(!film.Playing&&lamp.enabled&&film.gameplay.enabled&&!lens.enabled&&
      !CinematicAtmosphere133.Visible&&Shader.GetGlobalVector("_ColaresGlimmer").w==0,"Retorno "+chapter);
   if(chapter==8){
    lamp.enabled=false;film.SendMessage("Begin",3);film.SendMessage("Finish");
    Require(!lamp.enabled,"Lanterna desligada antes da sequência");
    lamp.enabled=true;
    Debug.Log("RC157 verificados 27 planos, 4 objetos em movimento, Bento, luzes, saída e estados da lanterna");
   }
  }
  static readonly System.Collections.Generic.List<float> milliseconds=new();
  static double since,tick;
  static int leg;
  static void Survey(){
   double now=EditorApplication.timeSinceStartup;
   if(leg<3){
    if(since==0){
     since=tick=now;Time.timeScale=1;torch.enabled=false;
     Phenomena12.Rest(350);
    }
    float elapsed=(float)(now-since);
    float t=Mathf.Clamp01((elapsed-2)/10);
    SetPeriod(leg==2?0:1);
    Vector3 origin=leg==0?new(0,1.68f,-72):leg==1?new(42,1.68f,0):new(184,1.68f,8);
    var axis=leg==0?Vector3.forward:Vector3.right;
    player.transform.SetPositionAndRotation(origin+axis*(leg==2?19:31)*t-Vector3.up*eye.transform.localPosition.y,
     Quaternion.LookRotation(axis));
    eye.transform.localRotation=Quaternion.Euler(3,7*Mathf.Sin(t*6),0);
    torch.enabled=leg==2;
    if(elapsed>=2)milliseconds.Add((float)(now-tick)*1000);
    tick=now;
    if(elapsed<12)return;
    milliseconds.Sort();int n=milliseconds.Count;
    var segment=leg==0?"rua":leg==1?"mata":"ponte à noite";
    Debug.Log($"RC157 percurso {segment} {Screen.width}x{Screen.height}, {n} quadros, {1000/milliseconds.Average():F1} FPS, p95={milliseconds[(n-1)*95/100]:F1} ms, {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB, foco={Application.isFocused} {SystemInfo.processorType} {SystemInfo.graphicsDeviceName}");
    milliseconds.Clear();leg++;since=0;
    return;
   }
   if(leg==3){
    var dialogue=Object.FindAnyObjectByType<VillageDialogue10>();
    var residents=Object.FindObjectsByType<VillageResident10>();
    const string key="Colares.Interviews1201";
    bool existed=PlayerPrefs.HasKey(key);int mask=PlayerPrefs.GetInt(key,0);
    const BindingFlags hidden=BindingFlags.Instance|BindingFlags.NonPublic;
    try{
     cine.investigation.RestoreMask(65535);
     PlayerPrefs.SetInt(key,255);
     foreach(var person in residents){
      dialogue.SendMessage("Open",person);dialogue.SendMessage("Questions");
      var topics=(string[])typeof(VillageDialogue10).GetField("topics",hidden).GetValue(dialogue);
      Require(topics.Length==5,"Pergunta extra "+person.residentName);
      dialogue.SendMessage("SelectTopic",3);
      Require((bool)typeof(VillageDialogue10).GetField("recordMargin",hidden).GetValue(dialogue),"Resposta");
      dialogue.SendMessage("Close");
     }
     Require(residents.Length==8,"Elenco");
     Debug.Log("RC157 oito perguntas e respostas extras OK");
    }finally{
     if(existed)PlayerPrefs.SetInt(key,mask);else PlayerPrefs.DeleteKey(key);
     cine.investigation.RestoreMask(0);
    }
    leg++;
    torch.enabled=false;player.enabled=false;controller.enabled=false;
    var photo=OptionalArchive68.Current.documents[5];
    var from=photo.position+new Vector3(-.35f,-.15f,-1.5f);
    player.transform.position+=from-eye.transform.position;eye.transform.LookAt(photo);
    frames=0;
   }
   if(leg==4){
    var file=OptionalArchive68.Current;
    if(++frames<5)return;
    if(frames==5){
     Require(Physics.Raycast(eye.transform.position,eye.transform.forward,out var hit,3,~0,QueryTriggerInteraction.Ignore)
      &&file.Index(hit.transform)==5&&cine.investigation.Aim(eye)<0,"Alvo da fotografia");
     // In-memory preview only. No writes to the save or archive.
     typeof(OptionalArchive68).GetField("mask",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(file,224);
     file.SendMessage("ShowRecord",5);
    }
    if(frames==12){
     Require(OptionalArchive68.IsOpen,"Leitura da prova");
     Directory.CreateDirectory("QA/Screenshots/UltimateAmazon/Field/After");
     ScreenCapture.CaptureScreenshot("QA/Screenshots/UltimateAmazon/Field/After/arquivo.png");
    }
    if(frames<34)return;
    file.ResetArchive();
   }
   End(0);
  }
  static void SetPeriod(float day){
   weather.intensity=0;
   typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,day);
   weather.ApplyPeriod(day);
  }
 }
}
