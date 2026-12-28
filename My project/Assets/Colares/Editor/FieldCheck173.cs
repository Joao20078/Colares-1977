
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static IEnumerator StudyRoll(Menu16 menu){
   var camera=Object.FindAnyObjectByType<PhotoArchive45>();
   var motor=visitor.GetComponent<CharacterController>();
   const System.Reflection.BindingFlags fields=System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
   var sites=(Transform[])typeof(PhotoArchive45).GetField("sites",fields).GetValue(null);
   var anchors=(Vector3[])typeof(PhotoArchive45).GetField("anchors",fields).GetValue(null);
   long Used()=>UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
   IEnumerator Click(string label){
    double now=Time.realtimeSinceStartupAsDouble;
    int before=Campaign163.Photos().Count();
    long heap=Used(),peak=heap;
    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
    if(label=="controle1"&&!Arg("-antes35")){
     var sound=Object.FindAnyObjectByType<AmbientSound130>();
     var source=Read<AudioSource[]>(sound,"voices").FirstOrDefault(a=>a&&a.clip&&a.clip.name=="Obturador");
     var bulb=Read<Light>(camera,"bulb");
     Debug.Log($"NEG obturador tocando={source&&source.isPlaying} amostra={source?.timeSamples} flash={bulb&&bulb.enabled} luz={bulb?.intensity:F2}");
    }
    InputSystem.QueueStateEvent(mouse,new MouseState());yield return 1;
    while(camera.Capturing&&Time.realtimeSinceStartupAsDouble-now<15){
     peak=System.Math.Max(peak,Used());yield return 1;
    }
    Debug.Log($"NEG chapa={label} ms={(Time.realtimeSinceStartupAsDouble-now)*1000:F1} início={heap} pico={System.Math.Max(peak,Used())} arquivos={Campaign163.Photos().Count()}");
    Assert(!camera.Capturing&&Campaign163.Photos().Count()==before+1,"Fim da gravação "+label);
   }
   yield return K.P;yield return 14;
   Assert(PhotoArchive45.UsingCamera,"Abrir a câmera");
   Frame("controle");yield return 6;
   if(!Arg("-antes35")){
    var inFrame=typeof(PhotoArchive45).GetMethod("InFrame",fields);
    bool Fits(float x,float y,float z)=>(bool)inFrame.Invoke(null,new object[]{new Vector3(x,y,z),.417f});
    Assert(Fits(.71f,.74f,8)&&!Fits(.85f,.5f,8)&&!Fits(.5f,.5f,-1),"Janela do negativo");
    int prior=Campaign163.Photos().Count();
    yield return K.PrintScreen;yield return 6;
    Assert(PhotoArchive45.UsingCamera&&Campaign163.Photos().Count()==prior,"PrintScreen não dispara o obturador");
    Debug.Log($"NEG GPU assíncrona={SystemInfo.supportsAsyncGPUReadback} dispositivo={SystemInfo.graphicsDeviceName} tecla externa isolada");
   }
   for(int n=0;n<5;n++){
    var shot=Click("controle"+n);while(shot.MoveNext())yield return shot.Current;
    yield return 18;
   }
   for(int i=0;i<4;i++){
    Assert(sites[i],"Sítio "+i);
    var point=sites[i].TransformPoint(anchors[i]);
    bool found=false;
    for(int a=0;a<60&&!found;a++){
     Vector3 offset=Quaternion.Euler(0,30*a,0)*Vector3.forward;
     Vector3 from=point+offset*(a<12?3.8f:a<24?2.6f:a<36?5.15f:a<48?1.65f:7.3f);
     motor.enabled=false;
     if(!Physics.Raycast(from+Vector3.up*1.2f,Vector3.down,out var ground,5f,~0,QueryTriggerInteraction.Ignore)||ground.normal.y<.72f)continue;
     if(Physics.CheckCapsule(ground.point+Vector3.up*.32f,ground.point+Vector3.up*1.41f,.29f,~0,QueryTriggerInteraction.Ignore))continue;
     Position(ground.point,point);motor.enabled=true;Physics.SyncTransforms();yield return 7;
     if(!PhotoArchive45.UsingCamera){yield return K.P;yield return 8;}
     found=Read<int>(camera,"subject")==i&&Read<object>(camera,"framing").ToString()=="Ready";
    }
    motor.enabled=true;
    Debug.Log($"NEG tema={i} alvo={point} origem={eye.transform.position} pronto={found}");
    if(!found&&Arg("-antes35"))continue;
    Assert(found,"Enquadrar tema "+i);
    Frame("tema-"+i);yield return 6;
    var shot=Click("campo"+i);while(shot.MoveNext())yield return shot.Current;
    yield return 16;
    Assert(Campaign163.Photos().Count(f=>f.EndsWith("-field"+i+".png"))==1,"Negativo único "+i);
   }
   if(!Arg("-antes35")){
    Assert(Campaign163.Photos().Count()==9,"Contagem do rolo");
    var roll=Campaign163.Photos().ToArray();
    foreach(var f in roll)Assert(System.IO.File.ReadAllBytes(f).SequenceEqual(System.IO.File.ReadAllBytes(f+".bak")),"Cópia íntegra");
    // Damaged and missing primaries only in disposable, unregistered test copies.
    var load=typeof(PhotoArchive45).GetMethod("Decode",fields);
    string sample=System.IO.Path.Combine("QA/SessionSaves","controle-"+System.Guid.NewGuid().ToString("N")+".png");
    byte[] png=System.IO.File.ReadAllBytes(roll[0]);
    System.IO.File.WriteAllBytes(sample+".bak",png);
    Texture2D Restore()=>(Texture2D)load.Invoke(null,new object[]{sample});
    var repaired=Restore();
    Assert(repaired&&System.IO.File.ReadAllBytes(sample).SequenceEqual(png),"Arquivo ausente restaurado");
    Object.Destroy(repaired);
    byte[] invalid=(byte[])png.Clone();invalid[png.Length/2]^=16;
    System.IO.File.WriteAllBytes(sample,invalid);
    repaired=Restore();
    Assert(repaired&&System.IO.File.ReadAllBytes(sample).SequenceEqual(png),"CRC danificado restaurado");
    Debug.Log($"NEG 9 cópias, 2 reparos, tamanho={repaired.width}x{repaired.height} PNG={png.Length}");
    Object.Destroy(repaired);
    System.IO.File.WriteAllBytes(sample,new byte[]{137,80,78});
    System.IO.File.WriteAllBytes(sample+".bak",invalid);
    Assert(!Restore(),"Recusar truncado e cópia corrompida");
    System.IO.File.Delete(sample);System.IO.File.Delete(sample+".bak");
   }
   if(PhotoArchive45.UsingCamera)yield return K.P;
   yield return 9;
   yield return K.Tab;yield return K.LeftArrow;yield return K.LeftArrow;yield return K.LeftArrow;yield return 18;
   Assert(camera.AlbumOpen&&Read<Texture2D>(camera,"preview"),"Abrir rolo");
   Frame("caderno");yield return 6;
   yield return K.E;yield return 16;Frame("lupa");yield return 6;
   yield return K.P;yield return 12;Frame("par");yield return 6;
   if(!Arg("-antes35")){
    Assert(Read<bool>(camera,"comparing"),"Comparação");
    yield return K.P;yield return 4;
    foreach(int plate in new[]{3,2,1,0}){
     if(plate!=3){yield return K.DownArrow;yield return 9;yield return K.E;}
     yield return 32;
     var f=Campaign163.Photos().Single(s=>s.EndsWith("-field"+plate+".png"));
     int marker=Campaign163.GetInt("Colares.Detail35."+System.IO.Path.GetFileName(f));
     Debug.Log($"NEG lupa={plate} marca={marker:X} índice={Read<int>(camera,"selected")}");
     Assert((marker&(1<<24))!=0,"Conferir detalhe "+plate);
     Frame("marca-"+plate);yield return 6;
    }
    yield return K.P;yield return 5;
    for(int step=0;step<8&&Read<int>(camera,"partner")!=0;step++){yield return K.T;yield return 3;}
    Assert(Read<int>(camera,"partner")==0&&Read<bool>(camera,"comparing"),"Segunda proa");
    Frame("proas");yield return 6;
    yield return K.P;yield return 5;
    for(int lang=0;lang<Lex.Codes.Length;lang++){
     Lex.Select(lang);yield return 4;
     foreach(string id in new[]{"Photo.4","Photo.5","Neg.clue","Neg.free","Neg.bento","Neg.radio","Neg.clock","Neg.retry","Neg.original","Neg.0","Neg.1","Neg.2","Neg.3","Neg.study","Neg.pair"})
      Assert(!string.IsNullOrWhiteSpace(Lex.T(id))&&Lex.T(id)!=id,"Localização "+Lex.Codes[lang]+" "+id);
     if(lang==4||lang==8){Frame("idioma-"+lang);yield return 6;}
    }
    Lex.Select(0);yield return 4;
    Debug.Log("NEG 15 textos consultados em 10 idiomas");
    yield return K.DownArrow;yield return 12;Frame("avulsa");yield return 5;
   }
   yield return K.Escape;yield return 10;
   if(!Arg("-antes35")){
    for(int i=0;i<360&&Campaign163.Pending;i++)yield return 2;
    Assert(!Campaign163.Pending&&Campaign163.Slot(0).photos.Length==9,"Álbum no checkpoint");
    Campaign163.Scan();
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 24;
    var saved=Campaign163.Photos().ToArray();
    Assert(saved.Length==9&&saved.Count(f=>(Campaign163.GetInt("Colares.Detail35."+System.IO.Path.GetFileName(f))&(1<<24))!=0)==4,"Retomar marcas");
    Debug.Log("NEG checkpoint 9 fotografias e 4 marcas restauradas");
    var residents=Object.FindObjectsByType<VillageResident10>();
    foreach(int index in new[]{0,1}){
     var actor=residents.Single(r=>r.residentName==(index==0?"Seu Bento":"Raimundo"));
     if(!PhotoArchive45.UsingCamera){yield return K.P;yield return 12;}
     for(int a=0;a<36;a++){
      var at=actor.transform.position;
      var ray=Quaternion.Euler(0,30*a,0)*actor.transform.forward;
      var from=at+ray*(a<12?1.95f:a<24?2.45f:3.6f);
      motor.enabled=false;
      if(!Physics.Raycast(from+Vector3.up*1.1f,Vector3.down,out var ground,4,~0,QueryTriggerInteraction.Ignore)||ground.normal.y<.72f)continue;
      if(Physics.CheckCapsule(ground.point+Vector3.up*.32f,ground.point+Vector3.up*1.41f,.29f,~0,QueryTriggerInteraction.Ignore))continue;
      Position(ground.point,at+Vector3.up*1.31f);motor.enabled=true;Physics.SyncTransforms();yield return 6;
      if(Read<int>(camera,"subject")==index+4)break;
     }
     motor.enabled=true;
     Debug.Log($"NEG retrato {actor.residentName} alvo={actor.transform.position} origem={eye.transform.position} tema={Read<int>(camera,"subject")}");
     Assert(Read<int>(camera,"subject")==index+4,"Rosto visível");
     yield return 16;
     if(Read<int>(camera,"subject")!=index+4){
      Position(visitor.transform.position,actor.transform.position+Vector3.up*1.35f);
      motor.enabled=true;yield return 6;
     }
     Frame("retrato-"+index);yield return 4;
     var portrait=Click("retrato"+index);while(portrait.MoveNext())yield return portrait.Current;
     yield return 20;
     Assert(Campaign163.Photos().Count(f=>f.EndsWith("-portrait"+index+".png"))==1,"Retrato único");
     Assert(Read<int>(camera,"subject")!=index+4,"Sem indicação repetida");
    }
    yield return K.P;yield return 10;yield return K.Tab;
    yield return K.LeftArrow;yield return K.LeftArrow;yield return K.LeftArrow;yield return 12;
    Frame("relogio");yield return 6;
    yield return K.P;yield return 12;
    Assert(Read<bool>(camera,"comparing")&&Read<int>(camera,"partner")==1,"O relógio da vila");
    Frame("relogio-par");yield return 6;yield return K.Escape;yield return 10;
    var display=Object.FindAnyObjectByType<RetroDisplay36>();
    display.SetFilter(2);
    int help=PlayerPrefs.GetInt("Colares.PhotoHelp",1);
    PlayerPrefs.SetInt("Colares.PhotoHelp",0);
    var reduced=typeof(AmbientSound130).GetProperty("ReduceFlashes");
    bool previous=AmbientSound130.ReduceFlashes;
    try{
     reduced.SetValue(null,true);
     yield return K.P;yield return 18;
     Frame("nativo");yield return 5;
     var free=Click("nativo");while(free.MoveNext())yield return free.Current;
     Assert(!PhotoArchive45.Guides&&(!Read<Light>(camera,"bulb")||!Read<Light>(camera,"bulb").enabled),"Sem flash nem guias");
     var file=Campaign163.Photos().Last();
     var texture=(Texture2D)typeof(PhotoArchive45).GetMethod("Decode",fields).Invoke(null,new object[]{file});
     Assert(texture&&texture.width<=1152&&texture.height<=768,"Recorte nativo limitado");
     Debug.Log($"NEG original sem filtros, auxílio e flash desligados {texture.width}x{texture.height}, total={Campaign163.Photos().Count()}");
     Object.Destroy(texture);
    }finally{
     reduced.SetValue(null,previous);PlayerPrefs.SetInt("Colares.PhotoHelp",help);
     display.SetFilter(PlayerPrefs.GetInt("Colares.Filter",0));
    }
    yield return K.P;yield return 9;
   }
   Debug.Log("NEG fim do ensaio");
  }
  // Start an ordinary campaign. Only the approaches between regions are
  // shortened. Focus, input, exposure, the story and disk I/O run in Play Mode.
  static IEnumerator Flow21(Menu16 menu,System.Func<int,IEnumerator> reel){
   var motor=visitor.GetComponent<CharacterController>();
   var story=Object.FindAnyObjectByType<StoryEvents1211>();
   int[] leads={0,6,4,5,8,10,3,14};
   bool other=Arg("-alternativa21"),visits=Arg("-depoimentos");
   int mask=0;
   void Face(Vector3 p,Vector3 look){
    Position(p,look);motor.enabled=true;Physics.SyncTransforms();
   }
   int Cursor()=>Read<int>(film,"next");
   void Note(int chapter,string step){
    string hint=Lex.Show(inv.NextStep());
    Debug.Log($"RC21 cap={chapter} {step} cursor={Cursor()} achados={StoryEvents1211.Recorded} tarefa={Read<int>(story,"task")} pista={hint.Replace('\n',' ')}");
    Assert(!Notebook107.IsOpen&&!string.IsNullOrWhiteSpace(hint),"Objetivo sem abrir o caderno "+chapter);
   }
   IEnumerator Paper(int item){
    var paper=inv.Item(item);
    for(int angle=0;angle<48&&!inv.Has(item);angle++){
     var at=paper.position+Quaternion.Euler(0,30*angle,0)*Vector3.forward*(angle<12?1.12f:angle<24?1.64f:angle<36?.78f:2.14f);
     motor.enabled=false;
     if(!Physics.Raycast(at+Vector3.up*.2f,Vector3.down,out var hit,3.3f,~0,QueryTriggerInteraction.Ignore))continue;
     if(hit.point.y>paper.position.y-.035f||hit.normal.y<.75f)continue;
     if(Physics.CheckCapsule(hit.point+Vector3.up*.32f,hit.point+Vector3.up*1.41f,.29f,~0,QueryTriggerInteraction.Ignore))continue;
     Face(hit.point,paper.position);yield return 6;
     if(InteractionFocus120.Target()!=inv||inv.Aim(eye)!=item)continue;
     Frame("papel-"+item);yield return 4;
     if(inv.Aim(eye)==item){yield return K.E;yield return 4;}
    }
    motor.enabled=true;
    Assert(inv.Has(item),"Coletar por E "+item);
    mask|=1<<item;
   }
   yield return 30;
   if(other){
    // The old paper route can take the place of a live exposure.
    // Visit the northern store first, before any objective leads there.
    var early=Paper(9);while(early.MoveNext())yield return early.Current;
    yield return 16;Note(1,"desvio");
    Assert(Cursor()==1&&!film.Playing&&Lex.Show(inv.NextStep())==Lex.T("Route.step0"),"Carta antecipada sem pular capítulo");
   }
   if(Arg("-noite")){
    Lex.Select(0);var originals=Enumerable.Range(0,16).Select(j=>Lex.Show(inv.Text(j))).ToArray();
    for(int lang=0;lang<Lex.Codes.Length;lang++){
     Lex.Select(lang);
     for(int j=0;j<16;j++){
      var value=Lex.Show(inv.Text(j));
      Assert(!string.IsNullOrWhiteSpace(value)&&!value.StartsWith("Night.")&&
        (lang==0||value!=originals[j]),"Documento localizado "+j);
     }
    }
    Lex.Select(0);
    Debug.Log("NOITE 16 documentos presentes nos dez idiomas");
   }
   for(int c=1;c<=8;c++){
    Assert(Cursor()==c&&!film.Playing,"Entrada "+c);
    if(visits){
     // Same investigation, all optional films. No follow-up on the
     // crossing with Celina on this run, so the original ending must play.
     int[] residents=c switch{
      3=>new[]{0,1},4=>new[]{2,6},5=>new[]{5},7=>new[]{3,4,7},_=>System.Array.Empty<int>()
     };
     foreach(int person in residents){
      var interview=NightVisit(person);
      while(interview.MoveNext())yield return interview.Current;
     }
     if(c==4)Assert(Lex.Show(EditionText("Preview",false))==Lex.T("Night.clocks"),"As duas horas no rascunho");
    }
    if(!visits&&c==3&&Arg("-noite")){
     var interview=ShoreInterview();while(interview.MoveNext())yield return interview.Current;
    }
    if(Arg("-vigiliaCB")){
     var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
     var locals=Object.FindObjectsByType<VillageResident10>();
     string closed=string.Join(", ",locals.Where(n=>Read<bool>(n,"latched")).Select(n=>n.residentName));
     Debug.Log($"CB capítulo {c} lunar={sky.Daylight:F3} sol={Shader.GetGlobalFloat("_ColaresDay")} moradores={locals.Length} recolhidos=[{closed}]");
     Assert(sky.Night&&Shader.GetGlobalFloat("_ColaresDay")==0&&Shader.GetGlobalVector("_ColaresNight").x==1,"Céu noturno após retomar "+c);
    }
    Note(c,"entrada");Frame("rumo-"+c);yield return 5;
    if(c==1&&Arg("-negativo")){
     var roll=StudyRoll(menu);while(roll.MoveNext())yield return roll.Current;
     yield break;
    }
    if(!other){
     for(int lang=0;lang<Lex.Codes.Length;lang++){
      Lex.Select(lang);yield return 2;
      var hint=Lex.Show(inv.NextStep());
      Assert(Lex.Language==lang&&!string.IsNullOrWhiteSpace(hint)&&!hint.Contains("Flow.")&&!hint.Contains("Route.step"),"Tradução "+Lex.Codes[lang]);
      if(c==1){Frame("objetivo-"+Lex.Codes[lang]);yield return 4;}
     }
     Lex.Select(0);yield return 3;
     Debug.Log($"RC21 objetivo {c} presente em {Lex.Codes.Length} idiomas");
    }
    if(c==2&&monitorHorror){
     yield return K.Tab;yield return 10;
     Assert(Notebook107.IsOpen&&!AnomalyDirector.Active,"Prioridade do caderno");
     Frame("caderno");yield return 4;
     yield return K.Escape;yield return 7;
     Assert(!Notebook107.IsOpen,"Retomar a investigação");
    }
    var read=Paper(leads[c-1]);while(read.MoveNext())yield return read.Current;
    yield return 23;Note(c,"leitura");Frame("pista-"+c);yield return 4;
    if(c==1){
     Assert(Cursor()==1&&!film.Playing&&(StoryEvents1211.Recorded&1)==1,"Batidas dentro do quarto");
     Face(new(-6.3f,.25f,-56),new(-50,.4f,-32));yield return 6;
    }else if(c==2){
     var bento=Object.FindObjectsByType<VillageResident10>().Single(r=>r.residentName=="Seu Bento");
     var at=bento.transform.position;
     float dir=at.x< -59?1:-1;
     Face(at+new Vector3(-2.25f*dir,.12f,.21f),at+Vector3.up*1.36f);yield return other?3:35;
     var there=bento.transform.position;
     Face(there-new Vector3(dir*1.92f,-.08f,0),there+Vector3.up*1.4f);yield return 5;
     Debug.Log($"RC21 Bento {there} alvo={InteractionFocus120.Target()} posição={visitor.transform.position}");
     Assert(InteractionFocus120.Target()==bento,"Bento ao alcance");
     var speech=Written177(bento);while(speech.MoveNext())yield return speech.Current;
     Frame("bento");yield return 5;yield return K.E;yield return 5;Frame("perguntas");yield return 5;
     Assert((Campaign163.GetInt("Colares.Tape15.1")>0)==!other,"Distinguir relato e som do cais");
     if(other)yield return K.DownArrow;
     if(VillageDialogue10.Speaking){yield return K.E;yield return 6;Frame("resposta");yield return 5;}
     Assert(VillageDialogue10.Speaking==bento,"Manter resposta até avançar");
     {
      Assert(Campaign163.GetInt("Colares.Hull174")== (other?2:1),"Guardar escolha de Bento");
      yield return K.E;yield return 6;
      var talk=Object.FindAnyObjectByType<VillageDialogue10>();
      Assert(Read<bool>(talk,"choosing")&&Read<int>(talk,"deskIndex")==0,"Pergunta nova no topo");
      Frame("entrevista");yield return 5;
      if(!other){
       for(int lang=1;lang<Lex.Codes.Length;lang++){
        Lex.Select(lang);yield return 4;
        Assert(Lex.Language==lang&&VillageDialogue10.Speaking==bento&&Read<bool>(talk,"choosing"),"Manter entrevista localizada");
        Frame("questao-"+Lex.Codes[lang]);yield return 4;
       }
       Lex.Select(0);yield return 2;
      }
      yield return K.E;yield return 4;Frame("testemunho");yield return 5;
      yield return K.E;yield return 5;
      Assert(Campaign163.GetInt("Colares.Follow15")==1&&Read<int>(talk,"deskIndex")==-1,"Pergunta respondida sai da lista");
      Frame("depois");yield return 4;
      if(Arg("-fala21")){
       Assert(Read<int>(talk,"questionIndex")==0&&Read<int>(talk,"followupIndex")==-1,"Aprofundar só após o relato");
       yield return K.E;yield return 5;Frame("relato");yield return 4;
       for(int i=0;i<5&&!Read<bool>(talk,"choosing");i++){yield return K.E;yield return 5;}
       Assert(Read<bool>(talk,"choosing")&&Read<int>(talk,"questionIndex")==-1&&Read<int>(talk,"followupIndex")>=0,"Resposta libera a próxima pergunta");
       Frame("seguimento");yield return 5;
       int count=Read<string[]>(talk,"topics").Length;
       yield return K.UpArrow;yield return 4;
       Assert(Read<int>(talk,"choice")==count-1,"Acesso ao fim da lista");
       Frame("outros");yield return 5;
       yield return K.DownArrow;yield return 4;
       Assert(Read<int>(talk,"choice")==0,"Voltar ao primeiro assunto");
       Debug.Log($"RC21 assuntos de Bento={count} pergunta posterior, saída e retorno OK");
      }
      yield return K.Escape;
     }
     yield return 6;
     Assert(!VillageDialogue10.Speaking&&Campaign163.GetInt("Colares.FieldWitness173")==1,"Reconhecer conversa no cais");
    }else if(c==3){
     Face(new(-10.87f,.84f,-46.35f),new(-10.87f,1.78f,-45.02f));yield return 6;
     Debug.Log("RC21 rádio "+InteractionFocus120.Target());
     Assert(InteractionFocus120.Target() is RadioInteraction29,"Rádio ao lado da oficina");
     Frame("radio");yield return 4;yield return K.E;yield return 28;
    }else if(c==4&&other){
     Assert(!Campaign163.Photos().Any()&&inv.Has(9),"Sem flash ou fotografia forçada");
    }else if(c==4){
     Face(new(-64,.69f,-32),new(-80,2.7f,-24));
     if(Arg("-vigiliaCB")){
      var director=Object.FindAnyObjectByType<AnomalyDirector>();
      Director.GetMethod("Begin",Hidden).Invoke(director,new object[]{48,eye});
     }
     yield return 10;
     if(Arg("-vigiliaCB")){
      Assert(!AnomalyDirector.Active&&!AnomalyDirector.Recorded(48,0,Campaign163.GetInt(AnomalyDirector.SecondPage)),"Prioridade da foto sobre o reflexo opcional");
      Debug.Log("CB prioridade da fotografia sem marcar o sinal opcional");
     }
     Frame("cais");yield return 4;
     yield return K.P;yield return 10;Note(c,"visor");
     Assert(PhotoArchive45.UsingCamera&&Read<bool>(story,"shotReady"),"Enquadrar o rio sem segurar");
     Frame("foco");yield return 5;
     InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
     InputSystem.QueueStateEvent(mouse,new MouseState());yield return 3;
     // A cold encoder or virus scanner may take longer than 25 simulated
     // frames. Wait for the async writer, without ever firing a second shot.
     var camera=Object.FindAnyObjectByType<PhotoArchive45>();
     double startPhoto=Time.realtimeSinceStartupAsDouble;
     int polls=0;
     while(camera.Capturing&&Time.realtimeSinceStartupAsDouble-startPhoto<15){polls++;yield return 1;}
     int saved=Campaign163.Photos().Count(f=>f.EndsWith("-river.png"));
     Debug.Log($"RC21 negativo cliques=1 esperas={polls} emCurso={camera.Capturing} arquivos={saved} gravado={Campaign163.GetInt("Colares.Afterimage12")}");
     Assert(!camera.Capturing&&saved==1&&Campaign163.GetInt("Colares.Afterimage12")==1,"Imagem única no disco");
     if(PhotoArchive45.UsingCamera)yield return K.P;
     yield return 8;
    }else if(c==5&&other){
     Assert(Lex.Show(inv.NextStep())==Lex.T("Flow.report"),"Relatório se ainda não há foto");
     var backup=Paper(15);while(backup.MoveNext())yield return backup.Current;
     yield return 14;
    }else if(c==5){
     Assert(Campaign163.GetInt("Colares.RiverPrint179")==2,"Cruzar a ficha sem abrir o álbum");
    }else if(c==6){
     yield return 20;Frame("sino");yield return 4;
    }else if(c==7){
     Face(new(.18f,.1f,196.4f),new(0,1.53f,209));yield return 9;Frame("trilha");yield return 5;
     KeyPress(K.W);
     for(int i=0;i<202&&(StoryEvents1211.Recorded&64)==0;i++)yield return 1;
     KeyPress();yield return 6;
     Debug.Log($"RC21 trilha a pé {visitor.transform.position}");
    }else{
     var last=Paper(13);while(last.MoveNext())yield return last.Current;
     yield return 16;
    }
    bool paperRoute=other&&(c is 4 or 5);
    if(c<=7&&!paperRoute){
     int bit=1<<(c-1);
     for(int i=0;i<110&&(StoryEvents1211.Recorded&bit)==0;i++)yield return 1;
     Note(c,"observação");
     Assert((StoryEvents1211.Recorded&bit)!=0,"Observação sem T "+c);
    }
    if(Arg("-noite")){
     Debug.Log($"NOITE conclusão {c} {Lex.Show(inv.NextStep()).Replace('\n',' ')}");
     if(c==8){
      Assert(Lex.Show(inv.NextStep()).Contains(Lex.T(other?"Night.still":"Thread.8")),"Memória do casco na cabana");
      Assert(Lex.Show(EditionText("Preview",false))==Lex.T(other?"Print17.records":"Night.negative"),"Separar relato e foto");
     }
    }
    Frame("nota-"+c);yield return 4;
    if(other&&c==2||visits&&(c is 2 or 4 or 6)){
     // Optional scene remains playable even when an observation is sufficient.
     yield return K.RightArrow;yield return 3;
    }
    for(int i=0;i<580&&!film.Playing&&Cursor()==c;i++)yield return 1;
    Assert(Cursor()==c+1,"Passagem sem confirmar "+c);
    if(!visits&&(c==6||!other&&(c is 2 or 4)))Assert(!film.Playing,"Continuar jogando "+c);
    else{var step=reel(c);while(step.MoveNext())yield return step.Current;}
    yield return 21;
    for(int n=0;n<420&&Campaign163.Pending;n++)yield return 2;
    var slot=Campaign163.Slot(0);
    Debug.Log($"RC21 passagem {c} papéis={inv.Total} disco={slot?.evidence.Length} filme={slot?.nextFilm} pendente={Campaign163.Pending}");
    Assert(!Campaign163.Pending&&slot!=null&&Campaign163.EvidenceMask(slot)==mask&&slot.nextFilm==c+1&&slot.completed==(c==8),"Checkpoint "+c);
    int observed=StoryEvents1211.Recorded;
    Campaign163.Scan();
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 21;eye=InteractionFocus120.View();
    Debug.Log($"CB recuperação {c} mesmoArquivo={Campaign163.Slot(0)?.utc==slot.utc} ativo={Campaign163.Active} filme={Cursor()} papéis={inv.Total} registros={StoryEvents1211.Recorded}");
    Assert(Campaign163.Active==0&&!Campaign163.Recovered(0)&&Campaign163.Slot(0).utc==slot.utc&&
     visitor.enabled&&motor.enabled&&!film.Playing&&Cursor()==c+1&&inv.Total==slot.evidence.Length&&
     StoryEvents1211.Recorded==observed&&leads.Take(c).All(inv.Has)&&
     (c<2||Campaign163.GetInt("Colares.Follow15")==(!visits||c<4?1:c<7?3:7)&&Campaign163.GetInt("Colares.Hull174")== (other?2:1)),"Recuperar "+c);
    if(Arg("-noite")&&c>=3){
     Assert(EditionValue<bool>("Corroborated")==!visits,"Celina após retomar "+c);
     if(c==8){
      string account=Lex.Show(EditionText("Account"));
      Assert(account==Lex.T(other?"Print17.records":"Night.negative"),"Artigo após retomar");
      Debug.Log($"NOITE edição={Campaign163.GetInt("Colares.NightEdition")} texto={account} eco={Lex.Show(EditionValue<string>("CrossingLine"))}");
     }
    }
    Debug.Log($"RC21 releitura {c} cursor={Cursor()} notas={observed} cruzamentos={Campaign163.GetInt("Colares.Cross15")}");
    if(Arg("-fala21")&&c==2){
     Assert((Campaign163.GetInt("Topics.0")&1)!=0,"Memória do assunto inicial");
     yield break;
    }
   }
   Assert(Campaign163.GetInt("Colares.Cross15")==7,"Três linhas de entrevista sem consultar hipóteses");
   if(Arg("-vigiliaCB")){
    Assert(Shader.GetGlobalFloat("_ColaresDay")==0&&Shader.GetGlobalVector("_ColaresNight").x==1,"Fim sem sol");
    Debug.Log("CB epílogo de madrugada, sol=0");
   }
   Frame("fim");yield return 5;
  }
  static T EditionValue<T>(string property)=>(T)typeof(Narrative121).GetProperty(property,BindingFlags17()).GetValue(null);
  static string EditionText(string method,params object[] args)=>(string)typeof(Narrative121).GetMethod(method,BindingFlags17()).Invoke(null,args);
  static IEnumerator StartInterview(VillageResident10 actor,VillageDialogue10 talk){
    for(int turn=0;turn<8;turn++){
     var at=actor.transform.position;
     Position(at+Quaternion.Euler(0,45*turn,0)*Vector3.right*1.85f+Vector3.up*.08f,at+Vector3.up*1.37f);
     visitor.GetComponent<CharacterController>().enabled=true;Physics.SyncTransforms();yield return 6;
     if(InteractionFocus120.Target()==actor)break;
    }
    Assert(InteractionFocus120.Target()==actor,"Alcançar "+actor.residentName);
    var open=Written177(actor);while(open.MoveNext())yield return open.Current;
    for(int j=0;j<4&&!Read<bool>(talk,"choosing");j++){yield return K.E;yield return 5;}
    Assert(Read<bool>(talk,"choosing"),"Perguntas "+actor.residentName);
  }
  // Ask a resident using the same dynamically sorted topics as the player.
  static IEnumerator NightVisit(int id){
   var actor=Object.FindObjectsByType<VillageResident10>().Single(a=>Objectives1201.ResidentIndex(a.residentName)==id);
   var talk=Object.FindAnyObjectByType<VillageDialogue10>();
   var start=StartInterview(actor,talk);while(start.MoveNext())yield return start.Current;
   IEnumerator Ask(string field){
    int index=Read<int>(talk,field);
    Assert(index>=0,"Pergunta "+field+" disponível para "+actor.residentName);
    for(int j=0;j<20&&Read<int>(talk,"choice")!=index;j++){yield return K.DownArrow;yield return 4;}
    Assert(Read<int>(talk,"choice")==index,"Selecionar "+field);
    yield return K.E;yield return 6;
    Assert(!Read<bool>(talk,"choosing")&&VillageDialogue10.Speaking==actor,"Resposta "+field);
    Frame("fonte-"+id+"-"+field);yield return 4;
    int pages=0;
    while(!Read<bool>(talk,"choosing")&&pages<4){
     if(field=="questionIndex"&&pages==0)
      Assert((Campaign163.GetInt("Topics."+id)&1)==0,"Não concluir um relato no começo");
     pages++;
     yield return K.E;yield return 5;
    }
    Assert(VillageDialogue10.Speaking==actor&&Read<bool>(talk,"choosing"),"Voltar às perguntas");
    if(field=="questionIndex")Assert(pages==2&&Read<int>(talk,"questionIndex")==-1,"Duas partes sem repetir o relato");
    Debug.Log($"NOITE entrevista={actor.residentName} assunto={field} páginas={pages}");
   }
   if(id is 2 or 3){
    var cross=Ask("deskIndex");while(cross.MoveNext())yield return cross.Current;
    Assert(Read<int>(talk,"deskIndex")==-1,"Cruzamento respondido");
   }
   foreach(string key in new[]{"questionIndex","followupIndex","contextIndex"}){
    var reply=Ask(key);while(reply.MoveNext())yield return reply.Current;
   }
   Assert((Campaign163.GetInt("Topics."+id)&7)==7,"Lembrar os três assuntos");
   yield return K.Escape;yield return 9;
   Assert(!VillageDialogue10.Speaking,"Terminar "+actor.residentName);
  }
  // Approach twice. Leaving before advancing the reply must allow the
  // follow-up again. The second visit commits it through ordinary input.
  static IEnumerator ShoreInterview(){
   var actor=Object.FindObjectsByType<VillageResident10>().Single(a=>a.residentName=="Dona Celina");
   var talk=Object.FindAnyObjectByType<VillageDialogue10>();
   for(int visit=0;visit<2;visit++){
    var start=StartInterview(actor,talk);while(start.MoveNext())yield return start.Current;
    int bank=Read<int>(talk,"bankIndex");
    Assert(bank>=0&&Read<bool>(talk,"choosing"),"Voltar à entrevista");
    for(int j=0;j<16&&Read<int>(talk,"choice")!=bank;j++){yield return K.DownArrow;yield return 4;}
    Assert(Read<int>(talk,"choice")==bank,"Escolher pergunta do casco");
    yield return K.E;yield return 7;
    Assert(!EditionValue<bool>("Corroborated")&&Read<bool>(talk,"pendingBank"),"Não assinar na abertura");
    if(visit>0){
     Frame("celina");yield return 6;
     yield return K.E;yield return 5;
     Assert(Read<int>(talk,"bankIndex")==-1,"Resposta sem repetição");
    }
    yield return K.Escape;yield return 8;
    Assert(!VillageDialogue10.Speaking&&EditionValue<bool>("Corroborated")==(visit>0),"Encerrar a entrevista");
   }
   Debug.Log($"NOITE Celina cancelada e retomada {Lex.Show(EditionValue<string>("CrossingNote"))}");
  }
  static IEnumerator Written177(VillageResident10 actor){
   KeyPress(K.E);yield return 1;KeyPress();
   var check=QuietInterview177(30);while(check.MoveNext())yield return check.Current;
   Assert(VillageDialogue10.Speaking==actor,"Conversa escrita");
   Debug.Log($"RC177 abertura escrita {actor.residentName}");
  }
  static IEnumerator QuietInterview177(int frames){
   var voices=Object.FindObjectsByType<AudioSource>();
   for(int frame=0;frame<frames;frame++){
    foreach(var source in voices){
     if(!source||!source.isPlaying||!source.clip)continue;
     string cue=source.clip.name;
     Assert(cue is not ("Assent" or "Hesitation" or "Breath" or "Chatter"),"Vocalização na conversa "+cue);
    }
    yield return 1;
   }
  }
  static IEnumerator Favours179(bool early=false,int contact=-1,bool interrupt=false){
   var talk=Object.FindAnyObjectByType<VillageDialogue10>();
   var motor=visitor.GetComponent<CharacterController>();
   int first=contact>=0?contact:early?1:0;
   for(int i=first;i<(contact>=0||early?first+1:6);i++){
    var actor=Object.FindObjectsByType<VillageResident10>().Single(n=>Objectives1201.ResidentIndex(n.residentName)==i);
    for(int turn=0;turn<8;turn++){
     var at=actor.transform.position;
     Position(at+Quaternion.Euler(0,45*turn,0)*Vector3.right*1.85f+Vector3.up*.08f,at+Vector3.up*1.37f);
     motor.enabled=true;Physics.SyncTransforms();yield return 4;
     if(InteractionFocus120.Target()!=actor)continue;
     if(Arg("-renew17")){
      // An offset landing on the market counter puts the actor below the text.
      // Try another approach at street level before starting the interview.
      yield return 10;
      if(Mathf.Abs(visitor.transform.position.y-at.y)>.42f)continue;
      eye.transform.LookAt(actor.transform.position+Vector3.up*1.1f);
      typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x));
      yield return 3;
      if(InteractionFocus120.Target()!=actor)continue;
     }
     break;
    }
    Debug.Log($"RC179Q aproximação {actor.residentName} {InteractionFocus120.Target()}");
    Assert(InteractionFocus120.Target()==actor,"Foco "+actor.residentName);
    yield return K.E;yield return 14;
    Assert(VillageDialogue10.Speaking==actor,"Abrir conversa "+i);
    IEnumerator Topics(){
     for(int j=0;j<4&&!Read<bool>(talk,"choosing");j++){yield return K.E;yield return 6;}
     Assert(Read<bool>(talk,"choosing"),"Assuntos "+i);
    }
    var topics=Topics();while(topics.MoveNext())yield return topics.Current;
    if(Arg("-renew17")){
     var revisit=Promise17(talk,i);while(revisit.MoveNext())yield return revisit.Current;
     yield return K.Escape;yield return 9;
     Assert(!VillageDialogue10.Speaking&&visitor.enabled&&motor.enabled,"Retomar a visita "+i);
     continue;
    }
    bool requested=(Campaign163.GetInt("Colares.Requests179")&(1<<i))!=0;
    int index=Read<int>(talk,"favourIndex");
    Assert(index>=0,"Pedido disponível "+i);
    for(int j=0;j<14&&Read<int>(talk,"choice")!=index;j++){yield return K.DownArrow;yield return 3;}
    Assert(Read<int>(talk,"choice")==index,"Selecionar pedido "+i);
    yield return K.E;yield return 7;
    int length=Read<string[]>(talk,"lines").Length;
    Assert(length==(early||requested?1:2),"Número de páginas "+i+" / "+length);
    for(int step=0;step<length;step++){
     float until=Time.unscaledTime+1.75f;
     while(Time.unscaledTime<until)yield return 2;
     Assert((Campaign163.GetInt("Colares.Requests179")&(1<<i))!=0,"Registrar pedido "+i);
     Assert((Campaign163.GetInt("Colares.Replies179")&(1<<i))==0,"Resposta só depois de ler "+i);
     Frame(early&&i==1?"pedido-inicial":(early||length==2&&step==0?"pedido-":"resposta-morador-")+i);yield return 5;
     if(interrupt&&step==length-1){
      yield return K.Escape;yield return 8;
      Assert(!VillageDialogue10.Speaking&&(Campaign163.GetInt("Colares.Replies179")&(1<<i))==0,"Cancelamento sem resposta");
      Debug.Log("RC182 saída da resposta sem confirmar "+actor.residentName);
      yield break;
     }
     for(int j=0;j<3&&!Read<bool>(talk,"choosing")&&Read<int>(talk,"page")==step;j++){yield return K.E;yield return 5;}
    }
    Assert(Read<bool>(talk,"choosing"),"Volta ao diálogo "+i);
    Assert(((Campaign163.GetInt("Colares.Replies179")&(1<<i))!=0)==!early,"Conclusão no momento correto "+i);
    Debug.Log($"RC182 pedido {actor.residentName} páginas={length} concluído={!early}");
    if(!early&&Arg("-story181")){
     index=Read<int>(talk,"privateIndex");
     Assert(index>=0,"Pergunta pessoal "+i);
     for(int j=0;j<14&&Read<int>(talk,"choice")!=index;j++){yield return K.DownArrow;yield return 3;}
     Assert(Read<int>(talk,"choice")==index,"Foco da pergunta "+i);
     if(i==0){Frame("pergunta-pessoal");yield return 4;}
     yield return K.E;yield return 7;
     float until=Time.unscaledTime+2f;
     while(Time.unscaledTime<until)yield return 2;
     Assert(Campaign163.GetInt("Colares.Private181")==((1<<i)-1),"Sem registro antes da leitura "+i);
     Frame("voz-"+i);yield return 4;
     for(int j=0;j<3&&!Read<bool>(talk,"choosing");j++){yield return K.E;yield return 6;}
     Assert(Campaign163.GetInt("Colares.Private181")==((2<<i)-1)&&Campaign163.GetInt("Colares.Reader181")==i+1,"Lembrança "+i);
     Debug.Log("RC181 relato "+i+" "+actor.residentName);
     if(Arg("-thread12")){
      index=Read<int>(talk,"confidenceIndex");
      Assert(index>=0,"Pedido de sigilo "+i);
      for(int j=0;j<16&&Read<int>(talk,"choice")!=index;j++){yield return K.DownArrow;yield return 2;}
      Assert(Read<int>(talk,"choice")==index,"Escolha de sigilo "+i);
      yield return K.E;yield return 3;
      Assert(Read<bool>(talk,"confidence"),"Assunto confidencial "+i);
      // Reveal uses unscaled seconds. A frame count depends on editor throughput.
      float readUntil=Time.unscaledTime+1.22f;
      while(Time.unscaledTime<readUntil)yield return 2;
      Frame("sigilo-"+i);yield return 4;
      Assert(Campaign163.GetInt("Colares.OffRecord12")==((1<<i)-1),"Não antecipar sigilo");
      yield return K.E;yield return 5;
      Assert(Campaign163.GetInt("Colares.OffRecord12")==((2<<i)-1),"Anotar confidência "+i);
      Debug.Log("RC12 sigilo "+actor.residentName);
      if(Arg("-desk15")&&i is 0 or 2 or 3){
       var interview=Ask15(talk,i);while(interview.MoveNext())yield return interview.Current;
      }
      if(Arg("-print17")){
       var pact=Promise17(talk,i);while(pact.MoveNext())yield return pact.Current;
      }
     }
    }
    yield return K.Escape;yield return 9;
    Assert(!VillageDialogue10.Speaking&&visitor.enabled&&motor.enabled,"Retomar "+i);
    if(early)yield break;
    Debug.Log($"RC179Q conclusão {actor.residentName} máscara={Campaign163.GetInt("Colares.Replies179")}");
   }
  }
  static IEnumerator CheckVisit173(){
   var bento=Object.FindObjectsByType<VillageResident10>().Single(r=>r.residentName=="Seu Bento");
   var motor=visitor.GetComponent<CharacterController>();
   for(int turn=0;turn<8;turn++){
    var at=bento.transform.position;
    Position(at+Quaternion.Euler(0,45*turn,0)*Vector3.right*1.91f+Vector3.up*.08f,at+Vector3.up*1.37f);
    motor.enabled=true;Physics.SyncTransforms();yield return 4;
    if(InteractionFocus120.Target()==bento)break;
   }
   Assert(InteractionFocus120.Target()==bento,"Visita a Bento");
   var greeting=Written177(bento);while(greeting.MoveNext())yield return greeting.Current;
   if(Arg("-print17"))yield return 48;
   yield return 6;Frame("bento");yield return 6;
   if(DirectorRun&&Arg("-detour168")&&!Arg("-reload168")){
    var response=Reply174(2);while(response.MoveNext())yield return response.Current;
   }
   yield return K.Escape;yield return 10;
   Assert(!VillageDialogue10.Speaking&&motor.enabled&&visitor.enabled,"Fechar conversa com Esc");
  }
  static IEnumerator Field173(int id){
   var story=Object.FindAnyObjectByType<StoryEvents1211>();
   var motor=visitor.GetComponent<CharacterController>();
   int Task()=>Read<int>(story,"task");
   bool Done()=>(StoryEvents1211.Recorded&(1<<id))!=0;
   void Face(Vector3 p,Vector3 look){
    Position(p,look);motor.enabled=true;Physics.SyncTransforms();
   }
   void Trace(string note)=>Debug.Log($"RC173 {id+1} {note} tarefa={Task()} foco={Read<float>(story,"focus")} pos={visitor.transform.position} sinal={Read<Vector3>(story,"signalAt")} film={film.Playing} active={StoryEvents1211.Active} anomalia={AnomalyDirector.Current} mira={PhotoArchive45.UsingCamera} notas={StoryEvents1211.Recorded}");
   IEnumerator District(int n,Vector3 p,Vector3 gaze){
    Face(p,gaze);yield return 8;
    Time.captureDeltaTime=.12f;
    for(int i=0;i<1600&&Read<int>(story,"encounter")!=n;i++){
     if(i%180==0){
      var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
      Debug.Log($"RC173 aguarda evento {n} interior={sky.indoors} noite={sky.Night} história={StoryEvents1211.Active} espera={Read<float>(story,"restAt")-Time.time:F1} câmera={CinematicAtmosphere133.Visible}");
     }
     yield return 1;
    }
    bool happened=Read<int>(story,"encounter")==n;
    for(int f=0;f<85&&Read<float>(story,"clock")<(n==2?2.68f:2.83f);f++)yield return 1;
    Debug.Log($"RC173 evento {n} ocorrido={happened} em={visitor.transform.position} silêncio={AnomalyDirector.Hush} memória={Campaign163.GetInt("Colares.Encounters173")}");
    Frame("distrito-"+n);yield return 3;
    if(n==1&&Arg("-thread12")){
     var home=Read<Transform>(story,"shutter");
     Debug.Log($"RC12 janela {home} luz={Read<Light>(story,"aperture")?.enabled}");
     if(home){
      Face(p,home.TransformPoint(1.6f,1.55f,-3.95f));yield return 3;
      Frame("janela");yield return 3;
     }
    }
    for(int i=0;i<60&&Read<int>(story,"encounter")>=0;i++)yield return 1;
    Assert(happened,"Evento regional "+n);
    Time.captureDeltaTime=1f/30;
   }
   yield return 5;Trace("início");
   if(id==0){
    yield return K.T;yield return 9;
    Face(visitor.transform.position,inv.Item(7).position+Vector3.up*.41f);
    yield return 17;Frame("escuta");yield return 38;Trace("escuta");
    yield return K.Tab;yield return 5;yield return K.LeftArrow;yield return 13;
    Frame("hipoteses");yield return 5;yield return K.Escape;yield return 8;
    var route=District(0,new(0,.12f,43),new(0,6,59));
    while(route.MoveNext())yield return route.Current;
   }else if(id==1){
    var bento=Object.FindObjectsByType<VillageResident10>().Single(r=>r.residentName=="Seu Bento");
    var at=bento.transform.position;Debug.Log("RC173 Bento "+at);
    float dir=at.x< -59?1:-1;
    Face(at+new Vector3(-2.25f*dir,.12f,.21f),at+Vector3.up*1.36f);
    yield return 7;yield return K.T;yield return 9;Trace("cais");
    Time.captureDeltaTime=1f/18;
    // Wait where the conversation took place. Bento must reach the agreed point alone.
    var rendezvous=Read<Vector3>(story,"meeting");
    for(int i=0;i<350&&Task()==1&&Vector3.Distance(rendezvous,bento.transform.position)>1.45f;i++)yield return 1;
    Assert(Task()==1&&Vector3.Distance(rendezvous,bento.transform.position)<1.6f,"Encontro independente");
    Frame("acompanhar");yield return 4;
    Face(rendezvous+Vector3.right*dir*1.86f,bento.transform.position+Vector3.up*1.48f);
    yield return 9;
    KeyPress();Time.captureDeltaTime=1f/30;yield return 6;
    Debug.Log($"RC173 guia até {bento.transform.position} atividade={bento.RoutineState}");Trace("fim do cais");
    Frame("passos");yield return 5;
    var there=bento.transform.position;
    Face(there-new Vector3(dir*1.92f,-.08f,0),there+Vector3.up*1.4f);
    yield return 5;
    Assert(InteractionFocus120.Target()==bento,"Bento está ao alcance no cais");
    {
     var greeting=Written177(bento);while(greeting.MoveNext())yield return greeting.Current;
     Debug.Log($"RC173 fala Bento={VillageDialogue10.Speaking==bento} nota={Campaign163.GetInt("Colares.FieldWitness173")}");
     Assert(VillageDialogue10.Speaking==bento&&Campaign163.GetInt("Colares.FieldWitness173")==1,"Bento reage à descoberta");
     Frame("testemunho");yield return 6;
     if(DirectorRun){
      var response=Reply174(1);while(response.MoveNext())yield return response.Current;
     }
     yield return K.Escape;yield return 8;
     Assert(!VillageDialogue10.Speaking&&motor.enabled&&visitor.enabled,"Retomar após ouvir Bento");
    }
   }else if(id==2){
    foreach(var radio in Object.FindObjectsByType<RadioBroadcast29>().OrderBy(x=>Vector3.Distance(x.transform.position,visitor.transform.position))){
     var point=radio.transform.position;
     for(int i=0;i<12;i++){
      var pose=point+Quaternion.Euler(0,30*i,0)*Vector3.forward*1.33f;
      if(!Physics.Raycast(pose+Vector3.up*.27f,Vector3.down,out var floor,2,~0,QueryTriggerInteraction.Ignore))continue;
      Face(floor.point,point+Vector3.up*.09f);yield return 4;
      if(InteractionFocus120.Target() is not RadioInteraction29)continue;
      if(!radio.Powered){yield return K.E;yield return 6;}
      if(!radio.Powered)continue;
      yield return K.T;yield return 10;
      if(Task()==2)break;
     }
     if(Task()==2)break;
    }
    yield return 26;Trace("estação");Frame("sintonia");yield return 61;
   }else if(id==3){
    Face(new(-64,.69f,-32),new(-80,2.7f,-24));yield return 10;yield return K.P;
    if(Arg("-desk15")){yield return 5;Frame("camera");yield return 18;}else yield return 23;
    Trace("visor");
    for(int i=0;i<156&&!Read<bool>(story,"shotReady");i++)yield return 1;
    var ray=Read<Vector3>(story,"signalAt")-eye.transform.position;
    foreach(var h in Physics.RaycastAll(eye.transform.position,ray.normalized,ray.magnitude,~0,QueryTriggerInteraction.Ignore)){
     var c=h.collider;var r=c.GetComponent<Renderer>();
     Debug.Log($"RC173 visada {c.name} distância={h.distance:F2} render={r&&r.enabled}");
    }
    Assert(Read<bool>(story,"shotReady"),"Luz visível na objetiva");
    Frame("luz-rio");yield return 7;Trace("disparo");
    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
    InputSystem.QueueStateEvent(mouse,new MouseState());yield return 16;
    if(Arg("-polish182")){
     // A second exposure after the glint has gone is just a free photograph.
     InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
     InputSystem.QueueStateEvent(mouse,new MouseState());yield return 12;
     Assert(Campaign163.Photos().Count()==2&&Campaign163.Photos().Count(f=>f.EndsWith("-river.png"))==1,"Só um clarão registrado");
    }
    if(PhotoArchive45.UsingCamera)yield return K.P;
    Assert(Campaign163.GetInt("Colares.Afterimage12")==1,"Negativo duplo gravado");
    yield return 12;Frame("filme-rio");yield return 5;
    var route=District(1,new(0,.14f,135),new(0,2,150));
    while(route.MoveNext())yield return route.Current;
   }else if(id==4){
    yield return K.Tab;yield return 8;
    for(int k=0;k<4;k++){yield return K.RightArrow;yield return 5;}
    yield return 8;Frame("album");yield return 5;yield return K.P;yield return 9;
    if(Arg("-polish182")){
     Assert(!Done()&&Campaign163.GetInt("Colares.RiverPrint179")==1,"Foto livre sem crédito de investigação");
     Frame("sem-vinculo");yield return 5;
     yield return K.DownArrow;yield return 10;
     Assert(Done()&&Campaign163.GetInt("Colares.RiverPrint179")==2,"Clarão e original reconhecidos");
     Debug.Log("RC182 foto livre rejeitada, negativo do cais aceito");
    }
    Frame("contato");yield return 5;
    if(Arg("-quests179"))Assert(Campaign163.GetInt("Colares.RiverPrint179")==2,"Comparar o clarão com o original");
    yield return K.Escape;yield return 9;
   }else if(id==5){
    Face(new(0,.15f,174),new(0,1.54f,179.41f));yield return 7;yield return K.T;
    yield return 73;Trace("eco");Frame("eco");yield return 4;
     if(Arg("-thread12")){
      Face(new(0,.15f,174),new(-.54f,5.34f,179.41f));yield return 5;Frame("sino");yield return 4;
     }yield return K.T;yield return 10;
   }else if(id==6){
    Face(new(.18f,.1f,196.4f),new(0,1.53f,209));yield return 9;yield return K.T;yield return 42;
    Trace("atalho");Frame("ramal");yield return 6;
    KeyPress(K.W);
    int releases=0;
    for(int i=0;i<202&&visitor.transform.position.z<212&&!Done();i++){
     // The Editor can reset devices during an asset refresh or a focus change.
     // Reassert only the held key. Do not move the player or bypass the controller.
     if(i>0&&!keyboard.wKey.isPressed){releases++;KeyPress(K.W);}
     if(i==76)Frame("seguir");
     if(i%40==0)Debug.Log($"RC182 ramal quadro={i} posição={visitor.transform.position} W={keyboard.wKey.isPressed} motor={motor.enabled} colisão={motor.collisionFlags} dt={Time.deltaTime}");
     yield return 1;
    }
    if(!Done()){
     foreach(var hit in Physics.SphereCastAll(visitor.transform.position+Vector3.up*.6f,.32f,Vector3.forward,1.5f,~0,QueryTriggerInteraction.Ignore))
      Debug.Log($"RC182 no caminho {hit.transform.name} distância={hit.distance} em {hit.point}");
    }
    Debug.Log($"RC182 fim do ramal W restaurado={releases} conclusão={Done()}");
    KeyPress();yield return 8;Trace("fim da trilha");
    var route=District(2,new(113,.15f,0),new(128,2,0));
    while(route.MoveNext())yield return route.Current;
   }else{
    var paper=Read<Transform>(film,"hangingPrint");
    Debug.Log("RC173 ampliação "+(paper?paper.position.ToString():"sem foto"));
    if(paper){
     Face(new(237.55f,.35f,35.4f),paper.position);yield return 11;
     if(!torch.enabled){yield return K.F;yield return 31;}
     KeyPress(K.T);yield return 31;Trace("foto com luz");Frame("ampliacao");yield return 30;KeyPress();yield return 11;
     Frame("negativo");yield return 6;
    }
   }
   Trace("fim");
   Assert(Done(),"Atividade do capítulo "+(id+1));
   yield return 8;
  }
 }
}
