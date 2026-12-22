using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using Object=UnityEngine.Object;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Colares.Controls159;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static IEnumerator Horizon165(Menu16 menu){
   Assert(Application.productName=="ControlsQA159","Somente dados de QA");
   Time.captureDeltaTime=1f/30;
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
   string series=Path.GetFullPath("QA/SlotTests/editions165.txt");
   bool reopening=Arg("-return165");
   if(reopening&&Arg("-prefs166")){
    string prefs=File.ReadAllText("QA/SlotTests/pad166.txt");
    Assert(prefs==PadSpeed+" "+Inverted,"Preferências após reabertura");
    Debug.Log("RC166 preferências restauradas "+prefs);
   }
   if(Arg("-tour165")){
    Directory.CreateDirectory(Path.GetDirectoryName(series));
    if(reopening)Campaign163.TestRoot=Path.Combine(Path.GetDirectoryName(series),Guid.ParseExact(File.ReadAllText(series),"N").ToString("N"));
    else File.WriteAllText(series,Path.GetFileName(Campaign163.Root));
   }
   string root=Campaign163.Root;
   Campaign163.Scan();
   Lex.Select(0,true);
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 28;
   if(Arg("-tour165")){
    var run=Editions165(menu,root,reopening);
    while(run.MoveNext())yield return run.Current;
    if(reopening&&Arg("-survey165")){
     var survey=Survey165();
     while(survey.MoveNext())yield return survey.Current;
    }
    yield break;
   }
   yield return K.Enter;yield return K.Enter;
   for(int i=0;i<70&&!film.Playing;i++)yield return 1;
   Assert(film.Playing&&film.ActiveSequence==0,"Chegada");
   yield return K.Escape;yield return 24;
   eye=InteractionFocus120.View();torch=Read<Light>(visitor,"torch");
   weather=Object.FindAnyObjectByType<AtmosphericWeather26>();
   anomalies=Object.FindAnyObjectByType<AnomalyDirector>();
   homes=GameObject.Find("Village homes").transform;
   if(Arg("-prior165")){
    foreach(var c in Object.FindObjectsByType<Collider>().Where(c=>c.bounds.size.x>65||c.bounds.size.z>65).Take(28))
     Debug.Log($"RC165 limite {c.name} {c.bounds.min} {c.bounds.max}");
    for(int z=-190;z<=300;z+=30){
     string cuts="";string last="";
     for(int x=-112;x<=382;x+=3){
      string name=Physics.Raycast(new Vector3(x,3,z),Vector3.down,out var hit,7,~0,QueryTriggerInteraction.Ignore)?(hit.collider.bounds.size.magnitude<27?"":hit.collider.name+" "+Mathf.Round(hit.point.y*10)):"vazio";
      if(name!=last&&name!=""){cuts+=" "+x+"="+name;last=name;}
     }
     Debug.Log("RC165 z="+z+" "+cuts);
    }
   }
   PointNight(0);yield return 18;yield return K.F;yield return 25;
   Frame("lanterna");yield return 4;
   yield return K.P;yield return 32;
   Frame("visor");yield return 4;
   if(!Arg("-prior165")){
    Verify(PhotoArchive45.UsingCamera,"Visor com P");
    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
    InputSystem.QueueStateEvent(mouse,new MouseState());yield return 10;
    var file=Campaign163.Photos().FirstOrDefault();
    Verify(file!=null&&File.Exists(file),"Negativo salvo");
    if(file!=null)File.Copy(file,"QA/Screenshots/Diretor/After/negativo.png",true);
   }
   yield return K.Escape;yield return Arg("-prior165")?18:114;
   InteractionFeedback1203.Play(visitor.transform.position,1);yield return 5;
   Frame("alcance");yield return 5;
   Debug.Log("RC165 equip "+visitor.transform.position);
   {
    visitor.enabled=false;
    foreach(var l in new[]{("norte",new Vector3(.2f,.17f,267),new Vector3(1,2,281)),("igarape",new Vector3(183,.16f,6),new Vector3(195,1,0)),("barranco",new Vector3(-47,.14f,181),new Vector3(-60,1,169))}){
     Position(l.Item2,l.Item3);yield return 8;Frame(l.Item1);yield return 5;
    }
   }
   if(Arg("-prior165"))yield break;
   var body=visitor.GetComponent<CharacterController>();
   Position(new Vector3(0,.12f,271),new Vector3(0,1.61f,279));
   body.enabled=true;visitor.enabled=true;
   yield return 10;
   KeyPress(K.W);yield return 84;KeyPress();yield return 9;
   float end=visitor.transform.position.z;
   Verify(body.isGrounded&&end>274&&end<277,"Barreira na ponta norte "+visitor.transform.position);
   var anchor=visitor.transform.position;
   body.enabled=false;visitor.transform.position=anchor+Vector3.down*5;
   body.enabled=true;yield return 24;
   Verify(body.isGrounded&&(visitor.transform.position-anchor).magnitude<1.8f,"Queda e recuperação "+visitor.transform.position);
   Position(new Vector3(-53,.34f,52),new Vector3(-63,1.71f,52));
   body.enabled=true;yield return 10;
   KeyPress(K.W);yield return 89;KeyPress();yield return 6;
   Verify(body.isGrounded&&visitor.transform.position.x> -60&&visitor.transform.position.y>-.2f,"Margem do rio "+visitor.transform.position);
   Position(new Vector3(0,.15f,-72),new Vector3(0,1.61f,-68));body.enabled=true;yield return 10;
   yield return K.Escape;yield return 7;
   yield return K.UpArrow;yield return K.UpArrow;yield return K.UpArrow;yield return K.Enter;yield return 6;
   Assert(Read<int>(menu,"page")==5,"Página de comandos");
   yield return K.Enter;yield return K.Q;
   Verify(Binding(Cmd.Forward)==K.Q,"Trocar tecla individual");
   yield return K.Delete;
   Verify(Binding(Cmd.Forward)==K.W,"Restaurar só o comando destacado");
   yield return K.Escape;yield return K.Tab;yield return K.Tab;
   for(int i=0;i<5;i++)yield return K.DownArrow;
   bool beforeRun=ToggleRun,beforeContrast=Contrast;
   if(!beforeRun)yield return K.Enter;
   yield return K.DownArrow;
   if(!beforeContrast)yield return K.Enter;
   yield return 5;Frame("conforto");yield return 4;
   yield return K.DownArrow;yield return K.Enter;
   Controls159.Reload();
   Verify(ToggleRun&&Contrast,"Conforto aplicado e recarregado");
   yield return K.Escape;yield return 4;
   yield return K.LeftShift;
   KeyPress(K.W);yield return 19;
   Verify(Read<bool>(visitor,"runLatched")&&visitor.Stamina<1,"Corrida com um toque");
   KeyPress();yield return K.LeftShift;yield return 8;
   Verify(!Read<bool>(visitor,"runLatched"),"Corrida desativada");
   PlayerPrefs.SetInt("Colares.ToggleRun",beforeRun?1:0);
   PlayerPrefs.SetInt("Colares.Contrast",beforeContrast?1:0);
   Controls159.Reload();PlayerPrefs.Save();
   var night=Signals165(menu);
   while(night.MoveNext())yield return night.Current;
  }
  static IEnumerator Signals165(Menu16 menu){
   Time.captureDeltaTime=.10f;
   typeof(Menu16).GetProperty("FreeExploration").SetValue(null,true);
   typeof(AtmosphericWeather26).GetMethod("RestoreClock",Hidden).Invoke(weather,new object[]{.5f});
   var house=homes.Find("Casa 1");
   stops[8]=("casa",house.TransformPoint(.05f,2.31f,-1.65f),house.TransformPoint(1.5f,1.81f,.98f));
   var residents=Object.FindObjectsByType<VillageResident10>();
   var sound=Object.FindAnyObjectByType<AmbientSound130>();
   var signature=Read<AudioSource>(sound,"signature");
   var voices=Read<AudioSource[]>(sound,"voices");
   var music=Object.FindObjectsByType<AudioSource>().Where(s=>s.outputAudioMixerGroup&&s.outputAudioMixerGroup.name=="Musica").ToArray();
   var start=Director.GetMethod("Begin",Hidden);
   var pick=Director.GetMethod("Choose",Hidden);
   var cancel=Director.GetMethod("Cancel",Hidden);
   int legacy=Campaign163.GetInt(AnomalyDirector.Key);
   Verify(AnomalyDirector.Recorded(31,1<<31,0)&&!AnomalyDirector.Recorded(32,1,0)&&
    !AnomalyDirector.Recorded(0,0,1)&&AnomalyDirector.Recorded(32,0,1),"Independência dos bits 0, 31 e 32");
   float mixed=0,fx=0,song=0;
   int audible=0;
   for(int id=32;id<40;id++){
    int station=places[(id-32)/2];
    PointNight(station);yield return 14;
    var entry=AnomalyDirector.Catalog[id];
    Director.GetField("eye",Hidden).SetValue(anomalies,eye);
    int Select(int total,float darkness)=>(int)pick.Invoke(anomalies,new object[]{entry.place,total,darkness,.25f});
    bool offered=false;
    var seed=UnityEngine.Random.state;
    for(int j=0;j<128;j++){
     Assert(Select(15,0)<28&&Select(3,1)<28,"Dia e início da investigação");
     if(Select(15,1)==id)offered=true;
    }
    UnityEngine.Random.state=seed;
    Verify(offered,"Elegibilidade "+id+" interior="+weather.indoors+" olho="+eye.transform.position);
    start.Invoke(anomalies,new object[]{id,eye});
    float signal=0,spot=0;int people=0;
    bool shot=false;
    for(int i=0;i<220&&AnomalyDirector.Current==id;i++){
     if(i%3==0){
      mixed=Mathf.Max(mixed,Maximum());
      if(signature.isPlaying)signal=Mathf.Max(signal,Maximum(signature));
      foreach(var v in voices)if(v.isPlaying&&v.outputAudioMixerGroup&&v.outputAudioMixerGroup.name=="Fenomenos")
       fx=Mathf.Max(fx,Maximum(v));
      foreach(var s in music)if(s.isPlaying)song=Mathf.Max(song,Maximum(s));
      spot=Mathf.Max(spot,Read<Light>(anomalies,"spill").intensity);
      people=Mathf.Max(people,residents.Count(a=>a.Remembered==id));
     }
     if(!shot&&Read<float>(anomalies,"elapsed")>entry.seconds*(id==37?.42f:id==32?.62f:.5f)){
      Frame("sinal-"+id);shot=true;
      var dest=AnomalyDirector.Point;
      if(id<34)Debug.Log("RC165 visada "+id+" "+string.Join(",",
       Physics.RaycastAll(eye.transform.position,(dest-eye.transform.position).normalized,Vector3.Distance(eye.transform.position,dest),~0,QueryTriggerInteraction.Ignore)
       .Select(r=>r.collider.name+" renderer="+r.collider.TryGetComponent<Renderer>(out _))));
     }
     yield return 1;
    }
    if(signal>1e-6f)audible++;
    int flags=Campaign163.GetInt(AnomalyDirector.SecondPage);
    Debug.Log($"RC165 evento {id} visto={AnomalyDirector.Recorded(id,0,flags)} pico={signal:F6} luz={spot:F3} memórias={people}");
    Verify(shot&&spot>.1f&&!AnomalyDirector.Active&&AnomalyDirector.Recorded(id,0,flags),"Sinal registrado "+id);
    Verify(Shader.GetGlobalVector("_NightShaft")==Vector4.zero&&Shader.GetGlobalVector("_ColaresShadow")==Vector4.zero&&
     !Read<Light>(anomalies,"spill").enabled,"Encerramento "+id);
   }
   Debug.Log($"RC165 amostras música={song:F6} efeitos={fx:F6} saída={mixed:F6} sinais={audible}/8");
   Verify(audible==8&&fx>.00001f&&mixed>.00001f&&mixed<1&&Object.FindObjectsByType<AudioListener>().Count(a=>a.enabled)==1,"Sinal efetivo e ouvinte");
   Verify(legacy==Campaign163.GetInt(AnomalyDirector.Key),"Página anterior intacta");
   PointNight(0);yield return 15;
   start.Invoke(anomalies,new object[]{36,eye});yield return 15;
   cancel.Invoke(anomalies,null);
   Verify(!Read<MeshRenderer>(anomalies,"tracing").enabled,"Interrupção limpa");
   var recalled=residents.ToDictionary(a=>a,a=>a.Remembered);
   Verify(recalled.Any(m=>m.Value>=32),"Pelo menos uma testemunha próxima");
   int page=Campaign163.GetInt(AnomalyDirector.SecondPage);
   Campaign163.Request();
   for(int f=0;f<150&&Campaign163.Pending;f++)yield return 1;
   Verify(!Campaign163.Pending,"Gravar memórias fora do fenômeno");
   menu.SendMessage("Pause");menu.SendMessage("Load");yield return 9;
   Verify(recalled.All(m=>m.Key.Remembered==m.Value)&&Campaign163.GetInt(AnomalyDirector.SecondPage)==page,"Memórias e caderno recarregados");
   Debug.Log($"RC165 caderno {page:X2} para {Campaign163.GetInt(AnomalyDirector.SecondPage):X2} lembranças {string.Join(",",recalled.Select(m=>m.Value+"/"+m.Key.Remembered))}");
   var days=typeof(VillageDialogue10).GetMethod("DayAnswer",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
   foreach(var pair in recalled){
    int actor=Objectives1201.ResidentIndex(pair.Key.residentName);
    if(pair.Value>=32)Assert((string)days.Invoke(null,new object[]{pair.Key,actor})==Lex.Key("Vigia."+actor),"Testemunho "+actor);
   }
   var person=recalled.Keys.First(a=>a.Remembered>=32);
   visitor.enabled=false;
   Position(person.transform.position+person.transform.forward*1.6f,person.transform.position+Vector3.up*1.4f);
   yield return 5;
   if(InteractionFocus120.Target()==person){
    yield return K.E;yield return 4;
    Verify(VillageDialogue10.Speaking==person,"Conversa após recordar");
    yield return K.E;
    var dialogue=Object.FindAnyObjectByType<VillageDialogue10>();
    int last=Read<string[]>(dialogue,"topics").Length-2;
    for(int j=0;j<12&&Read<int>(dialogue,"choice")!=last;j++)yield return K.UpArrow;
    yield return K.E;
    Verify(Read<string[]>(dialogue,"lines")[0]==Lex.Key("Vigia."+Objectives1201.ResidentIndex(person.residentName)),"Lembrança individual na conversa");
    Frame("lembranca");yield return 4;yield return K.Escape;
   }
   visitor.GetComponent<CharacterController>().enabled=true;visitor.enabled=true;
   menu.SendMessage("Pause");
   typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,1);
   menu.SendMessage("NewGame");yield return 9;
   Verify(residents.All(a=>a.Remembered<0)&&Campaign163.GetInt(AnomalyDirector.SecondPage)==0,"Novo slot sem lembranças");
  }
  static IEnumerator Survey165(){
   eye=InteractionFocus120.View();
   var body=visitor.GetComponent<CharacterController>();
   Time.captureDeltaTime=1f/30;
   foreach(var mark in new[]{
    ("sul",new Vector3(1,.25f,-85),Vector3.back,89f),
    ("leste",new Vector3(248,.6f,-12),Vector3.right,253f),
    ("igarapé",new Vector3(188,.5f,-18),Vector3.right,191.3f),
    ("margem norte",new Vector3(-51,.19f,214),Vector3.left,55.5f)
   }){
    Position(mark.Item2,mark.Item2+Vector3.up*1.55f+mark.Item3*6);
    body.enabled=true;yield return 17;
    var start=visitor.transform.position;
    KeyPress(K.W,K.LeftShift);yield return 64;KeyPress();yield return 14;
    var end=visitor.transform.position;
    Debug.Log("RC165 perímetro "+mark.Item1+" "+start+" > "+end);
    Verify(body.isGrounded&&end.y> -1.2f&&Vector3.Dot(end,mark.Item3)<mark.Item4&&
      (end-mark.Item2).magnitude<10&&Vector3.Dot(end-start,mark.Item3)>.08f,"Limite "+mark.Item1);
   }
   Position(new Vector3(0,.12f,-75),new Vector3(0,1.6f,-66));body.enabled=true;yield return 11;
   var emitter=Object.FindAnyObjectByType<AmbientSound130>();
   var voices=Read<AudioSource[]>(emitter,"voices");
   var library=Read<AudioClip[]>(emitter,"library");
   Verify(library.All(c=>c&&c.samples>0),"Biblioteca sonora "+library.Length);
   float peak=0,bed=0,buttons=0;
   for(int k=0;k<10;k++)AmbientSound130.Play(k%2==0?AmbientSound130.Cue.Wood:AmbientSound130.Cue.Static,AmbientSound130.Bus.Fenomenos,default,.71f);
   AmbientSound130.Play(AmbientSound130.Cue.Confirm,AmbientSound130.Bus.Interface);
   for(int i=0;i<42;i++){
    peak=Mathf.Max(peak,Maximum());
    buttons=Mathf.Max(buttons,Maximum(voices[voices.Length-1]));
    foreach(var track in Read<AudioSource[]>(emitter,"beds"))if(track&&track.isPlaying)bed=Mathf.Max(bed,Maximum(track));
    yield return 1;
   }
   Debug.Log($"RC165 mix sob carga saída={peak:F6} ambiente={bed:F6} interface={buttons:F6}");
   Verify(peak>.00001f&&peak<1&&bed>0&&buttons>0,"Leitura simultânea de ambiente e interface sob carga");
  }
  static IEnumerator Editions165(Menu16 menu,string root,bool reopening){
   Time.captureDeltaTime=.1f;
   int[] order={7,0,6,1,9,2,4,5,15,8,10,3,12,11,14,13};
   for(int edition=1;edition<=6;edition++){
    int slot=(edition-1)%3;
    if(edition>1)menu.SendMessage("Pause");
    if(slot==0){Campaign163.TestRoot=Path.Combine(root,edition==1?"groupA":"groupB");Campaign163.Scan();}
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,slot);
    if(reopening){
     menu.SendMessage("Load");yield return 8;
     Assert(Campaign163.GetInt("Colares.Edition164")==edition&&inv.Total==16&&!film.Playing&&visitor.enabled,"Reabrir "+edition);
     Debug.Log($"RC165 reabertura {edition} OK");continue;
    }
    menu.SendMessage("NewGame");yield return 10;
    Assert(film.Playing&&film.ActiveSequence==0&&inv.Total==0&&Campaign163.Active==slot,"Partida "+edition);
    yield return K.Escape;yield return 12;
    eye=InteractionFocus120.View();
    int mask=0;
    for(int chapter=1;chapter<=8;chapter++){
     if(chapter==5&&edition>=3){
      if(edition==3||edition==5){
       Time.captureDeltaTime=1f/30;
       var local=Object.FindObjectsByType<VillageResident10>().First(r=>Objectives1201.ResidentIndex(r.residentName)==0);
       visitor.enabled=false;
       var p=local.transform.position;
       Position(p+sides[0].normalized*1.54f,p+Vector3.up*1.36f);yield return 5;
       Assert(InteractionFocus120.Target()==local,"Foco no depoimento");
       yield return K.E;yield return K.E;yield return K.E;yield return K.E;
       yield return K.Escape;yield return 4;
       Assert(Campaign163.GetInt("Colares.Interviews1201")!=0&&!VillageDialogue10.Speaking,"Ouvir Bento");
       Position(new Vector3(0,.12f,-75),new Vector3(0,1.6f,-66));
       visitor.GetComponent<CharacterController>().enabled=true;visitor.enabled=true;
       Time.captureDeltaTime=.1f;yield return 10;
       Debug.Log($"RC165 rota {edition} depoimento com E");
      }else Objectives1201.Record("Seu Bento");
      if(edition>=5){
       // Seed the four optional sources, then actually compare them.
       Campaign163.SetInt("Colares.Mare160",27);
       Assert(TideCase160.CanCompare,"Fontes da maré");
       typeof(TideCase160).GetMethod("Compare",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,null);
       Assert(TideCase160.ComparedNotes,"Cruzar os relatos da maré");
      }
     }
     for(int j=chapter*2-2;j<chapter*2;j++){
      int clue=edition%2==1?j:order[j];
      if(edition==1){
       Time.captureDeltaTime=1f/30;
       visitor.enabled=false;
       var item=inv.Item(clue);
       Assert(Inspect(item,inv)&&inv.Aim(eye)==clue,"Visada da pista "+clue+" "+item.position);
       yield return 3;
       Assert(InteractionFocus120.Target()==inv,"Foco "+clue+" "+InteractionFocus120.Target()+" "+Cursor.lockState);
       yield return K.E;
       Assert(inv.Has(clue),"Coleta com E "+clue+" "+InteractionFocus120.Target());
       Position(new Vector3(0,.12f,-75),new Vector3(0,1.6f,-66));
       visitor.GetComponent<CharacterController>().enabled=true;
       if(!film.Playing)visitor.enabled=true;
       Time.captureDeltaTime=.1f;yield return 3;
      }else Assert(inv.Register(clue),"Registrar "+clue);
      mask|=1<<clue;
     }
     for(int i=0;i<180&&!film.Playing;i++)yield return 1;
     Assert(film.Playing&&film.ActiveSequence==chapter,"Cena "+chapter);
     if(chapter==8){
      for(int t=0;t<110&&!Read<bool>(film,"editingCopy");t++)yield return 1;
      Assert(Read<bool>(film,"editingCopy")&&Campaign163.Slot(slot).nextFilm==8,"Escolha "+edition);
      if(edition%2==0)yield return K.DownArrow;
      yield return K.E;
      Assert(Read<int>(film,"lead")== (edition+1)%2&&!Read<bool>(film,"editingCopy"),"Manchete "+edition);
      for(int t=0;t<160&&Read<float>(film,"elapsed")<Read<float>(film,"duration")*.32f;t++)yield return 1;
      Assert(film.Playing,"Prova da edição");Frame("final-"+edition);yield return 3;
      var song=Object.FindAnyObjectByType<DynamicMusic>();
      bool heard=false,photographed=false;float last=0;
      for(int t=0;t<1500&&film.Playing;t++){
       if(song&&song.Current==DynamicMusic.Track.Credits){
        if(!heard)Assert(!Campaign163.Slot(slot).completed,"Checkpoint antecipado");
        heard=true;last=Mathf.Max(last,Read<float>(menu,"creditTime"));
        if(edition==1&&last>29&&!photographed){photographed=true;Frame("epilogo");}
        if(edition==6&&last>2){yield return K.Space;break;}
       }
       yield return 1;
      }
      Assert(heard&&last>(edition==6?1:33)&&!film.Playing,"Créditos após epílogo "+edition+" "+last);
      Debug.Log($"RC166 epílogo {edition} cartelas {last:F2}s");
     }else if(edition==1){
      for(int t=0;t<410&&film.Playing;t++)yield return 1;
     }else yield return K.Escape;
     // The camera was locked for targeting. Release the test fixture after the shot.
     if(edition==1&&!film.Playing)visitor.enabled=true;
     yield return 4;
     for(int t=0;t<135&&Campaign163.Pending;t++)yield return 1;
     var d=Campaign163.Slot(slot);
     Assert(!film.Playing&&!Campaign163.Pending&&visitor.enabled&&d!=null&&d.nextFilm==chapter+1&&
      d.completed==(chapter==8)&&Campaign163.EvidenceMask(d)==mask&&d.chapter==Math.Min(8,chapter+1),"Progresso "+chapter+ $" pendente={Campaign163.Pending} controle={visitor.enabled} filme={d?.nextFilm} ponto={visitor.transform.position}");
     Debug.Log($"RC165 rota {edition} passagem {chapter} OK {mask:X4}");
    }
    Assert(Campaign163.Slot(slot).journal.Any(s=>s.key=="Colares.Edition164"&&s.value==edition),"Edição "+edition);
    Debug.Log($"RC165 edição {edition} OK");
   }
  }
 }
}
