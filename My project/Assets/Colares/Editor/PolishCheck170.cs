using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Colares.Controls159;
using Object=UnityEngine.Object;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static IEnumerator Sample170(string label){
   Time.captureDeltaTime=0;yield return 10;
   double[] ms=new double[72];float[] sound=new float[512];
   float peak=0;int first=Time.frameCount;
   var watch=System.Diagnostics.Stopwatch.StartNew();double lastStamp=0;
   for(int i=0;i<ms.Length;i++){
    yield return 0;
    double t=watch.Elapsed.TotalMilliseconds;
    ms[i]=t-lastStamp;lastStamp=t;
    if(i%6==0){
     AudioListener.GetOutputData(sound,0);
     foreach(float level in sound)peak=Mathf.Max(peak,Mathf.Abs(level));
    }
   }
   Array.Sort(ms);
   Debug.Log(FormattableString.Invariant($"RC170 perfil {label} frames={Time.frameCount-first} FPS={1000*(Time.frameCount-first)/lastStamp:F2} mediana={ms[35]:F2} p95={ms[68]:F2} ms pico={peak:F6}"));
   Time.captureDeltaTime=1f/30;
  }

  static IEnumerator Sound170(){
   var audio=Object.FindAnyObjectByType<AmazonAudio09>();
   var source=Read<AudioSource>(audio,"feet");
   var samples=new float[1024];
   float Peak(){
    source.GetOutputData(samples,0);
    float high=0;
    for(int i=0;i<samples.Length;i++)high=Mathf.Max(high,Mathf.Abs(samples[i]));
    return high;
   }
   int Contacts()=>Read<int>(audio,"contacts");
   var strike=typeof(AmazonAudio09).GetMethod("Strike",Hidden);
   var floor=strike.GetParameters()[0].ParameterType;
   var start=visitor.transform.position;
   foreach(bool running in new[]{false,true}){
    Position(new Vector3(0,.15f,-60),new Vector3(0,1.66f,-40));
    visitor.enabled=true;visitor.GetComponent<CharacterController>().enabled=true;
    yield return 9;
    if(running)KeyPress(K.W,K.LeftShift);else KeyPress(K.W);
    int old=Contacts();float peak=0;var foot=visitor.transform.position;
    for(int f=0;f<65;f++){yield return 0;peak=Mathf.Max(peak,Peak());}
    KeyPress();yield return 10;
    float travel=(visitor.transform.position-foot).magnitude;
    Debug.Log($"RC170 marcha correr={running} metros={travel:F2} passos={Contacts()-old} piso={Read<object>(audio,"lastFloor")} pico={peak:F6}");
    Verify(travel>3&&Contacts()>old+1&&peak>1e-6f,"Marcha audível "+running);
   }
   int stopped=Contacts();yield return 16;Verify(Contacts()==stopped,"Sem passos em repouso");
   foreach(object ground in Enum.GetValues(floor)){
    float peak=0;int a=-1,b=-1;bool repeat=false;
    var choices=new HashSet<int>();
    for(int i=0;i<5;i++){
     strike.Invoke(audio,new object[]{ground,i%2==0?0f:1f,i%2==0?1:-1,visitor.transform.position});
     int chosen=Read<int>(audio,"lastVariant");choices.Add(chosen);
     repeat|=a==chosen||b==chosen;b=a;a=chosen;
     for(int j=0;j<9;j++){yield return 0;peak=Mathf.Max(peak,Peak());}
    }
    Debug.Log($"RC170 som {ground} distintos={choices.Count} repetição={repeat} pico={peak:F6}");
    Verify(!repeat&&peak>1e-6f&&choices.Count>=3,"Fonte de passos "+ground);
   }
  }

  static IEnumerator Field170(){
   var shots=Plates169();while(shots.MoveNext())yield return shots.Current;
   var field=Object.FindAnyObjectByType<FieldArchive134>();
   var sites=Read<Vector3[]>(field,"sites");
   Verify(Campaign163.GetInt("colares.fieldarchive134")==15,"Quatro locais iniciais");
   // Set only the four night prerequisites, not the discoveries themselves.
   // This route checks the physical actions and the save, not anomaly scheduling.
   var bit=typeof(AnomalyDirector).GetField("NightStart",BindingFlags.Static|BindingFlags.NonPublic);
   int night=(int)bit.GetRawConstantValue();
   Campaign163.SetInt(AnomalyDirector.Key,Campaign163.GetInt(AnomalyDirector.Key)|(15<<night));
   for(int i=4;i<8;i++){
    var foot=sites[i]+Vector3.up*.05f;
    if(i==4)foot.y=.36f;
    Position(foot,foot+Vector3.up*2.7f+Vector3.forward*2);
    yield return 5;yield return K.E;yield return 7;
    bool ok=FieldArchive134.IsOpen&&(Campaign163.GetInt("colares.fieldarchive134")&(1<<i))!=0;
    Verify(ok,"Inspeção posterior ao fenômeno "+i);
    if(Notebook107.IsOpen){Frame("vestigio-"+i);yield return 5;yield return K.Escape;yield return 8;}
   }
  }
  static IEnumerator Polish170(Menu16 menu){
   Assert(ControlsSession,"Perfil QA de Colares");
   bool prior=Arg("-old170");
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
   Campaign163.Scan();Lex.Select(0,true);
   Time.captureDeltaTime=1f/30;
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 16;
   yield return K.Enter;yield return K.Enter;
   for(int i=0;i<130&&!film.Playing;i++)yield return 1;
   Assert(film.Playing,"Prólogo");
   yield return K.Space;yield return 12;
   if(film.Playing)film.SendMessage("Finish");
   yield return 20;
   eye=InteractionFocus120.View();
   var motor=visitor.GetComponent<CharacterController>();
   Assert(eye&&visitor.enabled&&Campaign163.Active>=0,"Chegada");
   Debug.Log($"RC170 {Application.unityVersion} {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} CPU {SystemInfo.processorType} VSync {QualitySettings.vSyncCount} limite {Application.targetFrameRate}");
   // Survey the four sets separately from chapter films and bystander cutaways.
   typeof(Cinematic15).GetField("next",Hidden).SetValue(film,9);
   Phenomena12.Rest(600);
   homes=GameObject.Find("Village homes").transform;
   var rooms=homes.Cast<Transform>().Select(t=>t.Find("RC06 Interior")).Where(r=>r).OrderBy(r=>r.parent.name).ToArray();
   var archive=OptionalArchive68.Current;
   var cabin=Object.FindAnyObjectByType<AbandonedInvestigation1192>();
   var forest=Object.FindAnyObjectByType<ForestSecrets1174>();
   var book=Object.FindAnyObjectByType<Notebook107>();
   if(Arg("-living175")&&!Arg("-before175")||Arg("-studies175")){
    var study=Studies175(rooms);while(study.MoveNext())yield return study.Current;
    if(Arg("-studies175"))yield break;
   }
   if(Arg("-sound170")){
    var sound=Sound170();while(sound.MoveNext())yield return sound.Current;
   }
   visitor.enabled=false;motor.enabled=false;
   var notes=new List<string>();
   var details=new List<string>();
   void ViewAt(Vector3 at,Vector3 point){Position(at-Vector3.up*1.65f,point);}
   foreach(var room in rooms){
    var table=room.Find("Dining table");
    string name=room.parent.name.Replace(" ","-");
    ViewAt(room.TransformPoint(.09f,1.55f,-2.29f),room.TransformPoint(0,1.16f,.49f));
    yield return 5;Frame(name);yield return 3;
    if(Arg("-living175")){
     ViewAt(room.TransformPoint(-.99f,1.52f,-.19f),room.TransformPoint(-1.57f,1.43f,2.94f));
     yield return 6;Frame("leito-"+name);yield return 3;
     ViewAt(room.TransformPoint(.18f,1.46f,1.05f),room.TransformPoint(1.41f,1.31f,2.93f));
     yield return 6;Frame("parede-"+name);yield return 3;
    }
    foreach(var t in room.GetComponentsInChildren<Transform>()){
     if(t==room)continue;
     var mesh=t.GetComponent<MeshRenderer>();
     if(mesh&&!mesh.enabled)continue;
     details.Add($"{name} {t.parent.name}/{t.name} {room.InverseTransformPoint(t.position):F3} yaw={t.localEulerAngles.y:F0} scale={t.localScale:F2} {(mesh?$"size={mesh.bounds.size:F3} center={room.InverseTransformPoint(mesh.bounds.center):F3}":"")}");
    }
    if(name=="Casa-1"||name=="Casa-2"||name=="Casa-6"){
     ViewAt(table.TransformPoint(.04f,1.51f,-1.21f),table.TransformPoint(0,.864f,.01f));
     yield return 4;Frame("mesa-"+name);yield return 4;
    }
    if(name=="Casa-0"){
     var sample=Sample170("sala");while(sample.MoveNext())yield return sample.Current;
    }
   }
   if(Arg("-living175")){
    File.WriteAllLines("QA/rooms175-"+(Arg("-before175")?"before":"after")+".txt",details);
    for(int i=0;i<3;i++){
     var start=new Vector3(0,1.57f,197+12*i);
     ViewAt(start,start+new Vector3(i==0?0:i==1?-8:8,-.13f,12));
     yield return 9;Frame("ramal-"+i);yield return 5;
    }
    Debug.Log($"RC175 residências={rooms.Length} inventário={details.Count}");
    if(Arg("-before175")||Arg("-probe175"))yield break;
   }else File.WriteAllLines("QA/survey170-"+prior+".txt",details);
   if(!prior){
    var stops=GameObject.Find("Campos e margens").transform.Cast<Transform>().Where(t=>t.name is "CAIS 0" or "POSTO 1" or "CAPELA 2" or "VILA 3").ToArray();
    foreach(var stop in stops)Debug.Log($"RC170 parada {stop.name} {stop.position:F2}");
    Verify(stops.Length==4,"Paradas e sinalização");
    Verify(rooms.All(t=>t.Find("Wooden chair").Cast<Transform>().Any(s=>s.name.StartsWith("Cadeira de palhinha"))),"Cadeiras nas 13 casas");
   }
   var waypoints=new[]{new Vector3(0,1.66f,-61),new(-33,1.63f,-32),new(0,1.6f,58),new(0,1.6f,130),new(6,1.6f,8),new(18,1.6f,8),new(0,1.63f,-41),new(0,1.61f,62),new(0,1.62f,127)};
   for(int i=0;i<waypoints.Length;i++){
    var p=waypoints[i];ViewAt(p,p+(i==1?Vector3.left:i==4||i==5?Vector3.right:i==6?new Vector3(-.58f,0,1):i==7?new Vector3(.74f,0,1):i==8?new Vector3(-.77f,0,1):Vector3.forward)*16);
    yield return 6;Frame("via-"+i);yield return 4;
    if(i==0){var sample=Sample170("rua");while(sample.MoveNext())yield return sample.Current;}
   }
   yield return K.M;yield return 10;Frame("mapa");yield return 4;
   if(Locations1213.IsOpen)yield return K.Escape;
   yield return 5;
   var groups=new[]{Enumerable.Range(0,inv.Length).Select(inv.Item).ToArray(),archive.documents,cabin.documents,forest.clues};
   var types=new Component[]{inv,archive,cabin,forest};
   bool Focused(int group,int index){
    if(InteractionFocus120.Target()!=types[group])return false;
    if(group==0)return Read<int>(inv,"focus")==index;
    if(group==1)return Read<int>(archive,"focused")==index;
    var selected=types[group];
    return (int)selected.GetType().GetMethod("Nearby",Hidden,null,Type.EmptyTypes,null).Invoke(selected,null)==index;
   }
   int read=0,count=0,blocked=0,loose=0;
   var wall=new GameObject("Biombo de ensaio").AddComponent<BoxCollider>();
   wall.size=new Vector3(1.05f,1.24f,.068f);wall.enabled=false;
   for(int g=0;g<groups.Length;g++)for(int i=0;i<groups[g].Length;i++){
    var item=groups[g][i];string key=g+"-"+i;
    Assert(item,"Referência "+key);count++;
    var point=item.position;
    var bounds=item.GetComponentsInChildren<Renderer>().Where(r=>r.enabled).ToArray();
    var colliders=item.GetComponentsInChildren<Collider>();
    var label=g==0?inv.Title(i):g==1?Lex.Show(archive.titles[i]):item.name;
    var support=Physics.RaycastAll(point+Vector3.up*.055f,Vector3.down,1.65f,~0,QueryTriggerInteraction.Ignore)
      .OrderBy(h=>h.distance).FirstOrDefault(h=>!h.transform.IsChildOf(item));
    var stand=support.collider?$"{support.transform.name} {point.y-support.point.y:F3}":"-";
    notes.Add($"{key} {label} {item.parent?.name}/{item.name} {point:F3} rot={item.eulerAngles:F0} scale={item.lossyScale:F3} apoio={stand} col={colliders.Length} render={bounds.Length}");
    foreach(var r in bounds.Take(12))notes.Add($"  {r.name} {r.bounds.center-point:F3} {r.bounds.size:F3}");
    int free=0,clear=0;float score=-999;Vector3 selected=point+Vector3.back*1.3f-Vector3.up*.82f;
    for(int k=0;k<48;k++){
     var origin=point+Quaternion.Euler(0,15*(k%24),0)*Vector3.forward*(k<24?1.29f:1.79f);
     if(!Physics.Raycast(origin+Vector3.up*.34f,Vector3.down,out var ground,2.48f,~0,QueryTriggerInteraction.Ignore)||
        ground.normal.y<.81f||ground.point.y>point.y+.12f)continue;
     if((g==0&&i==6&&ground.point.y<.26f)||(g==3&&i==1&&ground.point.y<.14f))continue;
     var foot=ground.point+Vector3.up*.053f;
     if(Physics.CheckCapsule(foot+Vector3.up*.32f,foot+Vector3.up*1.41f,.29f,~0,QueryTriggerInteraction.Ignore))continue;
     free++;
     var start=foot+Vector3.up*1.65f;var v=point-start;
     bool visible=!Physics.Raycast(start,v.normalized,out var h,v.magnitude-.018f,~0,QueryTriggerInteraction.Ignore)||h.transform.IsChildOf(item);
     if(visible)clear++;
     float weight=(visible?50:0)-v.magnitude-Mathf.Abs(point.y-foot.y-.81f)*2+Vector3.Dot(v.normalized,item.forward)*.086f;
     if(weight>score){score=weight;selected=foot;}
    }
    if(!prior){
     Verify(clear>0,"Visada a pé "+key);
     var far=point+(selected+Vector3.up*1.65f-point).normalized*3.45f;
     Position(far-Vector3.up*1.65f,point);yield return 2;
     Verify(!Focused(g,i),"Fora do alcance "+key);
     Position(selected,point);yield return 1;
     var dir=eye.transform.forward;
     wall.transform.position=(eye.transform.position+point)*.5f;
     wall.transform.rotation=Quaternion.LookRotation(dir);
     wall.enabled=true;Physics.SyncTransforms();yield return 2;
     if(!Focused(g,i))blocked++;
     else Debug.LogWarning("RC170 parede "+key);
     wall.enabled=false;Physics.SyncTransforms();
     var near=point+eye.transform.right*.165f;
     Position(selected,near);yield return 2;
     if(Focused(g,i))loose++;
     else Debug.LogWarning("RC170 margem "+key);
    }
    Position(selected,point);
    yield return 4;
    bool focus=Focused(g,i);
    Frame("papel-"+key);yield return 3;
    if(focus)yield return K.E;
    yield return 4;
    bool taken=g==0?inv.Has(i):g==1?archive.Has(i):!item.gameObject.activeSelf;
    if(taken)read++;
    if(!prior&&g==1&&i==1){
     yield return K.Enter;yield return 10;
     Verify(Notebook107.IsOpen&&Read<int>(book,"selected")==17,"Abrir o anexo na ficha correta");
     Frame("anexo");yield return 4;
    }
    Debug.Log($"RC170 coleta {key} {label} apoio={stand} vistas={clear}/{free} pé={selected:F2} foco={focus} ok={taken}");
    if(OptionalArchive68.IsOpen||Notebook107.IsOpen){yield return K.Escape;yield return 3;}
   }
   Object.Destroy(wall.gameObject);
   Debug.Log($"RC170 oclusão={blocked}/{count} margem={loose}/{count}");
   File.WriteAllLines("QA/papers170-"+prior+".txt",notes);
   Debug.Log($"RC170 coleta total={read}/{count}");
   if(!prior){
    ViewAt(new(0,1.6f,-61),new(0,1.6f,-43));
    yield return 5;yield return K.P;yield return 8;
    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
    InputSystem.QueueStateEvent(mouse,new MouseState());yield return 15;
    yield return K.Escape;yield return 10;
    Verify(Campaign163.Photos().Any(),"Foto de Miguel adicionada ao álbum");
   }
   yield return K.Tab;yield return 12;
   for(int i=0;i<7;i++){
    book.SendMessage("Section",i);yield return 10;Frame("aba-"+i);yield return 3;
    if(i==2){
     book.SendMessage("Choose",(object)0);yield return 9;Frame("leitura");yield return 4;
     if(!prior){
      Verify(Read<int>(book,"cursor")==0&&Read<int>(book,"selected")==0,"Leitura da carta");
      yield return K.E;yield return K.T;yield return 8;Frame("lupa");yield return 3;
      Verify(Read<float>(book,"zoom")>1&&Read<float>(book,"angle")==90,"Ampliar e girar");
      yield return K.M;yield return 9;Frame("croqui");yield return 3;
      Verify(Read<bool>(book,"sketch"),"Croqui no caderno");
      yield return K.Escape;yield return 6;
      Verify(Notebook107.IsOpen&&!Read<bool>(book,"sketch"),"Voltar sem fechar o caderno");
      if(Arg("-idiomas170")){
       book.SendMessage("Section",2);book.SendMessage("Choose",(object)0);
       for(int lang=0;lang<10;lang++){
        Lex.Select(lang,false);yield return 13;Frame("idioma-"+lang);yield return 4;
       }
       Lex.Select(0,false);
      }
     }
    }
   }
   if(!prior){
    yield return K.DownArrow;yield return 10;Frame("fotografia");yield return 4;
    var album=Object.FindAnyObjectByType<PhotoArchive45>();
    Verify(Read<int>(album,"selected")==1,"Fotografia da campanha");
   }
   yield return K.Escape;yield return 8;
   if(!prior){
    if(Arg("-field170")){
     var stops=Field170();while(stops.MoveNext())yield return stops.Current;
    }
    Verify(read==count&&count==33,"Leitura dos 33 registros");
    Verify(blocked==count,"Parede impede interação");
    Verify(loose==count,"Tolerância de 16,5 cm");
    Position(new Vector3(0,.18f,-54),new Vector3(0,1.6f,-42));
    motor.enabled=true;visitor.enabled=true;Physics.SyncTransforms();
    Campaign163.Request();yield return 30;
    int slot=Campaign163.Active;
    var file=Campaign163.FileFor(slot);
    Debug.Log($"RC170 save pendente={Campaign163.Pending} arquivo={File.Exists(file)} evidências={Campaign163.Slot(slot)?.evidence?.Length} documentos={Campaign163.Slot(slot)?.documents?.Length}");
    Campaign163.Scan();var saved=Campaign163.Slot(slot);
    Verify(saved!=null&&Campaign163.EvidenceMask(saved)==65535&&saved.documents.Length>=17,"Dados relidos do disco");
    if(saved!=null&&saved.evidence.Length==16){
     var previous=saved.documents.ToArray();
     Campaign163.Open(slot,false);inv.LoadDocuments();
     Verify(inv.Total==16&&inv.Latest==15&&Campaign163.GetInt("Colares.Archive68")==2047&&
         Campaign163.GetInt("Colares.Forest1174")==7&&Campaign163.GetInt("Colares.Abandoned1192")==7,"Reabrir por ID");
     if(Arg("-field170")){
      Verify(saved.documents.Length==25&&Campaign163.GetInt("colares.fieldarchive134")==255,"Oito locais recuperados");
      Verify(Campaign163.Photos().Count()>=5&&Campaign163.GetInt("Colares.Plates169")==15,"Fotos e legendas recuperadas");
     }
     Verify(File.Exists(file+".bak"),"Cópia de segurança gerada");
     if(File.Exists(file+".bak")){
      string folder=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
      Directory.CreateDirectory(folder);
      Campaign163.TestRoot=folder;
      string broken=Campaign163.FileFor(slot);
      File.Copy(file,broken+".bak");File.WriteAllText(broken,"{");
      Campaign163.Scan();
      Verify(Campaign163.Recovered(slot)&&Campaign163.Slot(slot).documents.SequenceEqual(previous),"Recuperar uma cópia íntegra");
     }
    }
   }
   Debug.Log("RC170 fim");
  }
 }
}
