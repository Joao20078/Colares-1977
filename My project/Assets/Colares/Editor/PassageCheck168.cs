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
  static IEnumerator Survey168(){
   var motor=visitor.GetComponent<CharacterController>();visitor.enabled=false;motor.enabled=false;
   var paints=Object.FindObjectsByType<MeshRenderer>();
   if(Arg("-prior168")){
   var at=inv.Item(1).position;
   foreach(var part in paints.Where(r=>r.enabled&&r.bounds.SqrDistance(at)<2.2f&&r.bounds.size.y>.28f)){
    var t=part.transform;
    Debug.Log($"RC168 barracão {t.parent?.name}/{part.name} malha={t.GetComponent<MeshFilter>()?.sharedMesh?.name} centro={part.bounds.center} tam={part.bounds.size}");
   }
   foreach(var chunk in paints.Where(p=>p.enabled&&p.gameObject.layer==0).GroupBy(p=>p.transform.root.name+"/"+p.name).OrderByDescending(c=>c.Count()).Take(17))
    Debug.Log($"RC168 densidade {chunk.Key} n={chunk.Count()} tamanho={chunk.First().bounds.size}");
   foreach(var disk in paints.Where(r=>r.name.ToLowerInvariant().Contains("moon")||r.name.ToLowerInvariant().Contains("lua ")))
    Debug.Log($"RC168 céu {disk.name} centro={disk.bounds.center}");
   }
   int index=0;
   foreach(Vector3 p in Visits168()){
    Physics.Raycast(p+Vector3.up*3,Vector3.down,out var hit,6,~0,QueryTriggerInteraction.Ignore);
    Debug.Log($"RC168 visita {index} ponto={p} piso={hit.collider?.name} y={hit.point.y:F2} vizinhos="+string.Join("/",paints.Where(part=>part.enabled&&part.bounds.SqrDistance(p+Vector3.up*.95f)<1.9f&&part.bounds.size.y>.25f&&part.bounds.size.x<7).Take(9).Select(part=>part.name)));
    var dir=index==4?Vector3.right:index==0?Vector3.forward:index==1?Vector3.back:index==5?Vector3.left:Vector3.back;
    Position(p+dir*3.36f,p+Vector3.up*1.04f);
    yield return 10;Frame("local-"+index);yield return 4;
    if(index<4){
     Assert(InteractionFocus120.Target() is FieldArchive134,"Campo "+index);
     yield return K.E;yield return 7;
     Assert((Campaign163.GetInt("colares.fieldarchive134")&(1<<index))!=0&&FieldArchive134.IsOpen,"Observação "+index);
     Frame("nota-"+index);yield return 4;yield return K.Escape;yield return 14;
     Debug.Log("RC168 observação registrada "+index);
    }
    index++;
   }
   motor.enabled=true;visitor.enabled=true;
  }
  static Vector3[] Visits168()=>new Vector3[]{
   new(-48,0,-25),new(150,0,18),new(3.7f,0,145),new(-3.7f,0,174.7f),
   new(-6.05f,.1f,-66.75f),new(188,.12f,10.3f),new(72,.04f,-3.6f),new(3.75f,0,37),
   new(-47,0,-13.6f),new(231,.05f,35)
  };

  // Exhaustive hint coverage on a detached component. No scene object, save or
  // journal is mutated, and this probe never stands in for a played campaign.
  static void CheckRoutes168(){
   var lab=new GameObject("RC168 / combinações");
   lab.SetActive(false);
   try{
    var probe=lab.AddComponent<Investigation11>();
    probe.evidence=new Transform[16];
    var seen=typeof(Investigation11).GetField("found",Hidden);
    var last=typeof(Investigation11).GetProperty("Latest");
    int trials=0;
    for(int bits=0;bits<=65535;bits++){
     seen.SetValue(probe,bits);
     last.SetValue(probe,-1);
     int hint=probe.Suggestion();
     if(bits==65535?hint!=-1:hint<0||hint>=16||probe.Has(hint))throw new InvalidDataException("Orientação "+bits);
     for(int n=0;n<16;n++){
      int doc=probe.PairMember(n/2,n%2);
      int mate=probe.PairMember(n/2,1-n%2);
      if(!probe.Has(doc)||probe.Has(mate))continue;
      last.SetValue(probe,doc);trials++;
      if(probe.Suggestion()!=mate)throw new InvalidDataException("Dupla "+bits+"/"+doc);
     }
    }
    Debug.Log($"RC168 65536 máscaras de acervo, {trials} escolhas recentes com par aberto");
   }finally{Object.DestroyImmediate(lab);}
  }
  static IEnumerator Walk168(){
   void Turn(Vector3 to){
    var t=visitor.transform;
    t.LookAt(new Vector3(to.x,t.position.y,to.z));
    eye.transform.LookAt(to);
    typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x));
   }
   var door=Object.FindObjectsByType<HouseDoor91>().Where(d=>d.transform.Find("Door")).OrderBy(d=>(d.transform.position-inv.Item(0).position).sqrMagnitude).First();
   var center=door.transform.Find("Door").GetComponent<BoxCollider>().bounds.center;
   yield return K.F7;yield return 4;yield return K.M;yield return 6;
   Assert(Locations1213.IsOpen,"Mapa do primeiro endereço");
   Frame("mapa");yield return 4;yield return K.Escape;yield return 5;yield return K.F7;
   Turn(new(0,1.61f,center.z));yield return 2;
   KeyPress(K.W);
   for(int i=0;i<160&&visitor.transform.position.z<center.z-.36f;i++)yield return 0;
   KeyPress();yield return 12;
   Debug.Log("RC168 a pé / curva "+visitor.transform.position);
   Turn(center);yield return 3;
   KeyPress(K.W);
   for(int i=0;i<164&&visitor.transform.position.x>center.x+1.88f;i++)yield return 0;
   KeyPress();yield return 10;
   Turn(center);yield return 4;
   Debug.Log($"RC168 a pé / escada {visitor.transform.position} alvo {InteractionFocus120.Target()?.name}");
   Frame("batente");yield return 4;
   Assert(InteractionFocus120.Target()==door,"Porta do primeiro quarto");
   yield return K.E;yield return 42;
   Debug.Log($"RC168 dobradiça {Read<float>(door,"amount")} bloqueio={Read<Collider>(door,"blocker")?.name}");
   Frame("entrada");yield return 4;
   Assert(Read<float>(door,"amount")>.78f,"Giro da folha");
   KeyPress(K.W);
   for(int i=0;i<72&&visitor.transform.position.x>center.x-1.16f;i++)yield return 0;
   KeyPress();yield return 11;
   Turn(inv.Item(0).position);yield return 8;
   Debug.Log($"RC168 a pé / interior {visitor.transform.position} alvo={InteractionFocus120.Target()?.name}");
   Frame("quarto");yield return 5;
   Assert(visitor.transform.position.x<center.x-.44f,"Soleira");
  }
  static IEnumerator Report168(Menu16 menu){
   Assert(ControlsSession,"Perfil isolado");
   bool baseline=Arg("-prior168"),detour=Arg("-detour168");
   int[] order={1,11,0,8,5,9,4,3,2,6,10,7,15,12,13,14};
   int headline=detour?0:1;
   var folder=Path.GetFullPath("QA/SlotTests");
   Directory.CreateDirectory(folder);
   string marker=Path.Combine(folder,Arg("-horror173")?(Arg("-before173")?"before173.txt":detour?"detour173.txt":"story173.txt"):detour?"detour168.txt":"passage168.txt");
   bool again=Arg("-reload168");
   string id=again?Guid.ParseExact(File.ReadAllText(marker),"N").ToString("N"):Guid.NewGuid().ToString("N");
   Campaign163.TestRoot=Path.Combine(folder,id);
   bool backup=Arg("-backup168");
   if(backup){
    // Copy only a real 15-document recovery file into a fresh, disposable QA slot.
    Assert(!again&&!Directory.Exists(Campaign163.Root),"Perfil de recuperação exclusivo");
    Directory.CreateDirectory(Campaign163.Root);
    string source=Guid.ParseExact(File.ReadAllText(marker),"N").ToString("N");
    string target=Campaign163.FileFor(0);
    File.Copy(Path.Combine(folder,source,Path.GetFileName(target)+".bak"),target+".bak");
    using(var corrupt=new FileStream(target,FileMode.CreateNew,FileAccess.Write))corrupt.WriteByte(123);
   }
   Campaign163.Scan();Lex.Select(0,true);
   PlayerPrefs.SetInt("Colares.FreeExploration",0);
   PlayerPrefs.SetFloat("Colares.CameraMotion",.35f);
   Reload();
   Time.captureDeltaTime=1f/30;
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 14;
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   var motor=visitor.GetComponent<CharacterController>();
   var tune=Object.FindAnyObjectByType<DynamicMusic>();
   void Pose(Vector3 pos,Vector3 point){
    Position(pos,point);motor.enabled=true;Physics.SyncTransforms();
   }
   Debug.Log($"RC168 Editor {Application.unityVersion} {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} CPU {SystemInfo.processorType} RAM {SystemInfo.systemMemorySize}MB VSync {QualitySettings.vSyncCount} limite={Application.targetFrameRate}");
   if(backup){
    Assert(Campaign163.Recovered(0)&&Campaign163.Slot(0).evidence.Length==15,"Backup de 15 pistas");
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 28;
    eye=InteractionFocus120.View();
    Assert(eye&&visitor.enabled&&!film.Playing&&inv.Total==15&&inv.Latest==13&&inv.Suggestion()==14,"Retomar a última dupla");
    Assert(Campaign163.GetInt("Colares.Answers168")==255&&!StoryEvents1211.Active,"Não duplicar sinal da cabana");
    Debug.Log($"RC168 backup 15/16 última={inv.Latest} próximo={inv.Suggestion()} respostas={Campaign163.GetInt("Colares.Answers168")}");
    Frame("recuperado");yield return 4;
    Pose(new(19,.39f,144),inv.Item(14).position);yield return 8;
    Assert(InteractionFocus120.Target()==inv&&inv.Aim(eye)==14,"Última carta");
    yield return K.E;
    for(int i=0;i<150&&!film.Playing;i++)yield return 1;
    Assert(film.ActiveSequence==8&&inv.Total==16,"Retomar até a redação");
    Time.captureDeltaTime=.085f;
    yield return 21;
    Assert(!InteractionFocus120.View(),"Aviso de local durante o filme");
    Frame("epilogo");yield return 5;
    yield return K.Escape;yield return 28;
    for(int i=0;i<150&&Campaign163.Pending;i++)yield return 2;
    Assert(!film.Playing&&visitor.enabled&&Campaign163.Slot(0).completed&&Campaign163.Slot(0).nextFilm==9,"Sair do epílogo");
    Debug.Log("RC168 backup recuperado, E na última carta, Esc no epílogo, checkpoint final");
    yield break;
   }
   if(again){
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 30;
    Assert(!film.Playing&&visitor.enabled&&inv.Total==16&&Campaign163.Slot(0).completed,"Restaurar epílogo");
    Debug.Log($"RC168 reabertura 16/16 edição={Campaign163.GetInt("Colares.Edition164")}");
    eye=InteractionFocus120.View();
    Assert(eye&&inv.Latest==14&&inv.Suggestion()==-1&&Campaign163.GetInt("Colares.Answers168")==255,"Memória das oito respostas");
    Debug.Log($"RC168 última ficha={inv.Latest} próximo={inv.Suggestion()} respostas={Campaign163.GetInt("Colares.Answers168")}");
    Assert(string.IsNullOrEmpty(Read<string>(Object.FindAnyObjectByType<Arrival159>(),"hint")),"Tutorial após créditos");
    if(Arg("-horror173")&&!detour&&!Arg("-before173")){
     Debug.Log($"RC173 reabertura descobertas={StoryEvents1211.Recorded} acontecimentos={Campaign163.GetInt("Colares.Encounters173")} fotos={Campaign163.Photos().Count()}");
     Assert(StoryEvents1211.Recorded==255&&Campaign163.GetInt("Colares.Encounters173")==7&&Campaign163.Photos().Any(),"Fotos e notas na reabertura");
    }
    Frame("reabertura");yield return 4;
    yield return K.Tab;yield return 7;Assert(Notebook107.IsOpen,"Caderno final");
    Frame("acervo");yield return 5;yield return K.Escape;yield return 12;
    CheckRoutes168();
    Pose(new(-64,.62f,-32),new(-72,1.6f,-32));yield return 18;
    var before=visitor.transform.position;
    KeyPress(K.W);yield return 105;KeyPress();yield return 12;
    Debug.Log($"RC168 limite {before} até {visitor.transform.position} chão={motor.isGrounded}");
    Assert(visitor.transform.position.y>-.25f&&motor.isGrounded,"Ponta do cais");
    Frame("limite");yield return 4;
    var bank=visitor.transform.position;
    Pose(bank-Vector3.up*6,bank+Vector3.forward);yield return 18;
    Debug.Log($"RC168 recuperação da queda de {bank-Vector3.up*6} para {visitor.transform.position}");
    Assert(motor.isGrounded&&Vector3.Distance(visitor.transform.position,bank)<2,"Recuperação na margem");
    Assert(!film.Playing&&!StoryEvents1211.Active,"Não repetir após o fim");
    if(Arg("-horror173")){
     var visit=CheckVisit173();while(visit.MoveNext())yield return visit.Current;
    }
    yield break;
   }
   if(!baseline&&!Arg("-survey168")&&!Arg("-walk168"))File.WriteAllText(marker,id);
   Frame("menu");yield return 4;
   yield return K.Enter;yield return K.Enter;
   for(int i=0;i<110&&!film.Playing;i++)yield return 1;
   Assert(film.Playing&&film.ActiveSequence==0,"Prólogo");
   string[] chapters={"01","02","03","04","05","06","07","08","epilogo"};
   for(int i=0;i<inv.Length;i++)Debug.Log($"RC168 documento {i} {inv.Item(i).position} {inv.Item(i).name}");
   IEnumerator Film(int index){
    Time.captureDeltaTime=.112f;
    bool shot=false,late=false,desk=false,roll=false,main=false,finalCut=false;
    for(int a=0;a<3600&&film.Playing;a++){
     float t=Read<float>(film,"elapsed");
     if(t>1.68f&&!shot){shot=true;Frame(chapters[index]);if(index==8)yield return 4;}
     if(!main&&t>6.9f){main=true;Frame("plano-"+chapters[index]);}
     if(Arg("-horror173")&&!finalCut&&index>=2&&index<=7&&Read<int>(film,"beat")==index*3+2&&Read<float>(film,"localTime")>.49f){finalCut=true;Frame("corte-"+chapters[index]);}
     if(index==0&&t>13.94f&&!late){late=true;Frame("passagem");}
     if(index==8){
      if(!desk&&Read<bool>(film,"editingCopy")){
       yield return 2;Frame("manchete");yield return 4;if(headline==1)yield return K.DownArrow;
       yield return K.E;
       desk=true;Assert(!Read<bool>(film,"editingCopy")&&Read<int>(film,"lead")==headline,"Manchete");
      }
      if(!roll&&tune&&tune.Current==DynamicMusic.Track.Credits&&Read<float>(menu,"creditTime")>8){
       roll=true;Frame("creditos");
      }
     }
     yield return 1;
    }
    Time.captureDeltaTime=1f/30;
    Debug.Log($"RC168 filme {index} ativo={film.Playing} jogador={visitor.enabled} motor={motor.enabled} créditos={Read<float>(menu,"creditTime")}");
    Assert(shot&&!film.Playing&&visitor.enabled&&motor.enabled,"Filme "+index);
    if(index==8)Assert(desk&&roll,"Encerramento");
    yield return 14;
   }
   var intro=Film(0);while(intro.MoveNext())yield return intro.Current;
   eye=InteractionFocus120.View();torch=Read<Light>(visitor,"torch");
   Assert(!torch.enabled&&!Read<Transform>(visitor,"heldVisual").gameObject.activeSelf,"Chegada");
   Debug.Log($"RC168 entrega {visitor.transform.position} fov={eye.fieldOfView} mãos livres");
   Frame("chegada");yield return 5;
   if(Arg("-walk168")){
    var hike=Walk168();while(hike.MoveNext())yield return hike.Current;
    if(!Arg("-survey168"))yield break;
   }
   if(Arg("-survey168")){
    var scout=Survey168();while(scout.MoveNext())yield return scout.Current;yield break;
   }
   IEnumerator Sample(string name){
    // Disable the simulation step used by the test. The deltas below are actual
    // wall-clock measurements of the Game View, including Editor overhead.
    Time.captureDeltaTime=0;yield return 16;
    const int n=96;
    var values=new double[n];
    var meter=System.Diagnostics.Stopwatch.StartNew();
    int frame=Time.frameCount;
    double last=0;
    var pcm=new float[1024];
    float peak=0;
    for(int i=0;i<n;i++){
     yield return 0;
     double now=meter.Elapsed.TotalMilliseconds;
     values[i]=now-last;last=now;
     if(i%8==0){
      AudioListener.GetOutputData(pcm,0);
      for(int j=0;j<pcm.Length;j++)peak=Mathf.Max(peak,Mathf.Abs(pcm[j]));
     }
    }
    int actual=Time.frameCount-frame;
    Array.Sort(values);
    Debug.Log(FormattableString.Invariant($"RC168 amostra {name} frames={actual} ms={last:F1} fps={1000*actual/last:F2} mediana={values[47]:F2} p95={values[91]:F2} pico={peak:F6} luz={torch.enabled} dia={sky.Daylight:F2} corte={eye.layerCullDistances[0]} pos={visitor.transform.position}"));
    Time.captureDeltaTime=1f/30;
   }
   IEnumerator Measure(string name){
    var clock=Sample(name);
    while(clock.MoveNext())yield return clock.Current;
   }
   var village=Measure("cais");while(village.MoveNext())yield return village.Current;
   KeyPress(K.W);yield return 25;KeyPress();yield return 4;
   InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(-164,0));yield return 7;
   Frame("esquina");yield return 4;
   var firstDoor=Object.FindObjectsByType<HouseDoor91>().Where(d=>d.transform.Find("Door")).OrderBy(d=>(d.transform.position-inv.Item(0).position).sqrMagnitude).First();
   Vector3 center=firstDoor.transform.Find("Door").GetComponent<BoxCollider>().bounds.center;
   Debug.Log($"RC168 porta do quarto {center} eixo={firstDoor.transform.forward} altura={inv.Item(0).position.y}");
   Pose(new Vector3(-3,.14f,center.z-2),center);yield return 14;
   Frame("fachada");yield return 4;
   if(detour&&Arg("-horror173")){
    var visit=CheckVisit173();while(visit.MoveNext())yield return visit.Current;
   }
   int mask=0;
   for(int pair=0;pair<8;pair++){
    for(int side=0;side<2;side++){
     int item=detour?order[2*pair+side]:inv.PairMember(pair,side);
     var paper=inv.Item(item);int attempts=0;
     for(int angle=0;angle<48&&!inv.Has(item);angle++){
      var at=paper.position+Quaternion.Euler(0,30*angle,0)*Vector3.forward*(angle<12?1.12f:angle<24?1.64f:angle<36?.78f:2.14f);
      motor.enabled=false;
      if(!Physics.Raycast(at+Vector3.up*.2f,Vector3.down,out var hit,3.3f,~0,QueryTriggerInteraction.Ignore))continue;
      if(hit.point.y>paper.position.y-.035f||hit.normal.y<.75f)continue;
      Pose(hit.point,paper.position);yield return 6;
      attempts++;
      if(InteractionFocus120.Target()!=inv||inv.Aim(eye)!=item)continue;
      if(item==0){
       var room=Measure("quarto");while(room.MoveNext())yield return room.Current;
      }
      if(side==0){Frame("pista-"+chapters[pair]);yield return 4;}
      if(inv.Aim(eye)==item){yield return K.E;yield return 3;}
     }
     motor.enabled=true;
     Debug.Log($"RC168 E={inv.Has(item)} id={item} tentativas={attempts} ponto={visitor.transform.position}");
     Assert(inv.Has(item),"Alcançar o documento "+item);
     mask|=1<<item;
     int other=-1;
     for(int i=0;i<16;i++)if(inv.PairMember(i/2,i%2)==item)other=inv.PairMember(i/2,1-i%2);
     Assert(other>=0&&(inv.Has(other)||inv.Suggestion()==other),"Retomar a dupla "+item);
     if(side==0){
      if(!baseline){
       Time.captureDeltaTime=.08f;
       for(int j=0;j<480&&(StoryEvents1211.Passage!=pair||StoryEvents1211.Exposure<.70f);j++)yield return 1;
       var story=Object.FindAnyObjectByType<StoryEvents1211>();
       var trace=Read<GameObject>(story,"glint");
       Debug.Log($"RC168 resposta {pair+1} fase={StoryEvents1211.Passage} luz={StoryEvents1211.Exposure:F2} visível={trace&&trace.activeSelf} memória={Campaign163.GetInt("Colares.Answers168")}");
       Assert(StoryEvents1211.Passage==pair&&trace&&trace.activeSelf&&trace.GetComponent<MeshRenderer>().sharedMaterial.shader.isSupported,"Resposta "+pair);
       Frame("resposta-"+chapters[pair]);yield return 4;
       for(int n=0;n<80&&StoryEvents1211.Passage>=0;n++)yield return 1;
       Assert(!trace.activeSelf&&StoryEvents1211.Passage<0,"Retorno ao ambiente");
       Time.captureDeltaTime=1f/30;
      }else yield return 24;
      if(Arg("-horror173")&&!Arg("-before173")&&!detour){
       var experiment=Field173(pair);while(experiment.MoveNext())yield return experiment.Current;
      }
      if(pair==0){yield return K.Tab;yield return 7;Frame("caderno");yield return 4;yield return K.Escape;yield return 12;}
     }
    }
    for(int n=0;n<500&&!film.Playing;n++)yield return 2;
    Assert(film.ActiveSequence==pair+1,"Cena esperada "+(pair+1)+" real="+film.ActiveSequence);
    var roll=Film(pair+1);while(roll.MoveNext())yield return roll.Current;
    for(int n=0;n<420&&Campaign163.Pending;n++)yield return 2;
    var slot=Campaign163.Slot(0);
    Debug.Log($"RC168 passagem {pair+1} acervo={inv.Total} salvo={slot?.evidence.Length} filme={slot?.nextFilm} pendente={Campaign163.Pending} ponto={visitor.transform.position}");
    Assert(!Campaign163.Pending&&slot!=null&&Campaign163.EvidenceMask(slot)==mask&&slot.nextFilm==pair+2&&slot.completed==(pair==7),"Checkpoint "+pair);
    if(pair==1){
     Pose(new(0,.11f,-75),new(0,1.52f,-66));yield return 12;Frame("escuro");yield return 4;
     var night=Measure("noite");while(night.MoveNext())yield return night.Current;
     yield return K.F;yield return 32;Assert(torch.enabled,"Luz da noite");Frame("feixe");yield return 4;
     var beam=Measure("lanterna");while(beam.MoveNext())yield return beam.Current;
    }
    if(pair==5){
     Pose(new(190.5f,.6f,8),new(209,1.4f,8));yield return 18;Frame("ponte");yield return 4;
     var bridge=Measure("ponte");while(bridge.MoveNext())yield return bridge.Current;
    }
   }
   Assert(Campaign163.GetInt("Colares.Edition164")==headline+1&&inv.Total==16,"Matéria publicada");
   Debug.Log($"RC168 edição {headline+1} desvio={detour}");
   Frame("retorno");yield return 5;
   if(Arg("-horror173")&&!Arg("-before173")&&!detour)Assert(StoryEvents1211.Recorded==255,"Oito conclusões de campo");
   Debug.Log("RC168 campanha completa por E, 8 passagens e epílogo");
  }
 }
}
