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
  // Use an existing resolution preset on the isolated QA Editor only. Always restore its view.
  static IEnumerator FullHd171(CharacterController motor,AtmosphericWeather26 sky,Vector2[] testPath=null){
   Assert(ControlsSession&&Application.productName=="ControlsQA159","Editor de QA");
   const BindingFlags props=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
   Type Internal(string typeName)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor."+typeName)).FirstOrDefault(t=>t!=null);
   var kind=Internal("GameView");
   var view=kind==null?null:Resources.FindObjectsOfTypeAll(kind).FirstOrDefault();
   var sizes=Internal("GameViewSizes");
   var singleton=sizes?.GetProperty("instance",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.FlattenHierarchy)?.GetValue(null);
   var group=sizes?.GetProperty("currentGroup",props)?.GetValue(singleton);
   var index=kind?.GetProperty("selectedSizeIndex",props);
   if(!view||index==null||group==null){
    Debug.Log("RC171 perfil 1080p sem seletor no Editor");yield break;
   }
   int total=(int)group.GetType().GetMethod("GetTotalCount",props).Invoke(group,null);
   int hd=-1,original=(int)index.GetValue(view);
   for(int i=0;i<total;i++){
    var size=group.GetType().GetMethod("GetGameViewSize",props).Invoke(group,new object[]{i});
    int Dimension(string key)=>(int)size.GetType().GetProperty(key,props).GetValue(size);
    if(Dimension("width")==1920&&Dimension("height")==1080){hd=i;break;}
   }
   if(hd<0){Debug.Log("RC171 sem configuração existente de 1920x1080");yield break;}
   var originalQuality=QualitySettings.GetQualityLevel();
   try{
    if(Arg("-profile177")){
     int pc=Array.IndexOf(QualitySettings.names,"PC");
     Assert(pc>=0,"Qualidade PC");
     QualitySettings.SetQualityLevel(pc,true);
     Debug.Log($"RC177 qualidade inicial={QualitySettings.names[originalQuality]} medida={QualitySettings.names[QualitySettings.GetQualityLevel()]}");
    }
    index.SetValue(view,hd);
    yield return 36;
    Debug.Log($"RC171 medição {Screen.width}x{Screen.height} com câmera {eye.pixelWidth}x{eye.pixelHeight}");
    if(Screen.width!=1920||Screen.height!=1080)yield break;
    var day=typeof(AtmosphericWeather26).GetProperty("Daylight");
    var route=testPath??Parish171.Paths[0];
    int start=testPath==null?4:0;
    int end=testPath==null?10:route.Length;
    foreach(bool dark in new[]{false,true}){
     sky.intensity=dark?.78f:.15f;
     typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden).SetValue(sky,sky.intensity);
     day.SetValue(sky,dark?.016f:.98f);
     var from=route[start];
     Position(new(from.x,.16f,from.y),testPath==null?new(1,1.34f,218):new(from.x,1.59f,from.y+12));
     motor.enabled=true;motor.Move(Vector3.down*.24f);
     yield return 30;
     if(Arg("-profile177")){
      Frame(dark?"1080-chuva":"1080-dia");
      yield return 18;
     }
     Time.captureDeltaTime=0;
     var timings=new List<double>(2500);
     var slow=new List<(int frame,double ms,Vector3 where,int collections)>(64);
     int previousGC=GC.CollectionCount(0);
     int collections=previousGC;
     int waypoint=start+1;
     var watch=System.Diagnostics.Stopwatch.StartNew();
     double last=0;int first=Time.frameCount;
     while(waypoint<end&&watch.Elapsed.TotalSeconds<19&&Time.frameCount-first<3000){
      Vector3 foot=visitor.transform.position;
      Vector2 gap=route[waypoint]-new Vector2(foot.x,foot.z);
      if(gap.magnitude<.034f){waypoint++;continue;}
      Vector2 step=Vector2.ClampMagnitude(gap,Mathf.Min(.146f,Time.deltaTime*3.65f));
      motor.Move(new Vector3(step.x,-.056f,step.y));
      eye.transform.rotation=Quaternion.Slerp(eye.transform.rotation,
       Quaternion.LookRotation(new Vector3(gap.x,-.05f*gap.magnitude,gap.y)),Time.deltaTime*3);
      if(dark)day.SetValue(sky,.016f);
      yield return 0;
      double stamp=watch.Elapsed.TotalMilliseconds;
      int gc=GC.CollectionCount(0);
      if(stamp-last>=25)slow.Add((Time.frameCount-first,stamp-last,foot,gc-previousGC));
      previousGC=gc;
      timings.Add(stamp-last);last=stamp;
     }
     motor.enabled=false;
     timings.Sort();
     if(Arg("-profile177")){
      Debug.Log($"RC177 duração noite={dark} acima25ms={slow.Count} coletas={previousGC-collections}");
      // Do not log within the timed loop. A slow frame can coincide with a GC
      // without proving that the collector caused it.
      foreach(var sample in slow.OrderByDescending(x=>x.ms).Take(8))
       Debug.Log(FormattableString.Invariant($"RC177 quadro {sample.frame} ms={sample.ms:F2} noite={dark} pos={sample.where} gc={sample.collections}"));
     }
     if(Arg("-beta177"))Debug.Log($"RC177 recursos noite={dark} alocadoMiB={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} monoMiB={UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()/1048576} texturasMiB={Texture.currentTextureMemory/1048576}");
     int count=timings.Count;
     Verify(waypoint==end&&count>=120,"Travessia a 1080p "+(dark?"chuva noturna":"dia"));
     if(count>0)Debug.Log(FormattableString.Invariant($"RC171 FullHD noite={dark} frames={Time.frameCount-first} t={last/1000:F2}s FPS={1000*(Time.frameCount-first)/last:F2} mediana={timings[count/2]:F2} p95={timings[(int)(count*.95f)]:F2} p99={timings[(int)(count*.99f)]:F2} máx={timings[count-1]:F2} ms acima16.67={timings.Count(t=>t>16.667)}"));
    }
   }finally{
    Time.captureDeltaTime=1f/30;
    index.SetValue(view,original);
    if(Arg("-profile177"))QualitySettings.SetQualityLevel(originalQuality,true);
   }
  }
  static IEnumerator Chapel171(Menu16 menu){
   Assert(ControlsSession,"Perfil QA de Colares");
   bool prior=Arg("-old171");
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
   Debug.Log($"RC171 {Application.unityVersion} {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} CPU {SystemInfo.processorType} VSync {QualitySettings.vSyncCount} limite {Application.targetFrameRate}");
   // Keep the route clear of mid-chapter films and random interruptions.
   typeof(Cinematic15).GetField("next",Hidden).SetValue(film,9);
   Phenomena12.Rest(600);
   var sites=new[]{"Residencia isolada A","Armazem abandonado","Residencia isolada B"}.Select(n=>GameObject.Find(n).transform).ToArray();
   var archive=OptionalArchive68.Current;
   motor.enabled=false;visitor.enabled=false;
   var all=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()
    .SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
   var report=new List<string>();
   string PathOf(Transform t)=>t.parent?PathOf(t.parent)+"/"+t.name:t.name;
   foreach(var t in all){
    var pos=t.position;
    if(pos.z<188||pos.z>380||Mathf.Abs(pos.x)>86)continue;
    var r=t.GetComponent<Renderer>();var solid=t.GetComponent<Collider>();
    string mesh=r&&r.sharedMaterial?r.sharedMaterial.name:"-";
    string details=solid&&solid.enabled?solid.GetType().Name+" "+solid.bounds.size.ToString("F2"):"-";
    report.Add($"{PathOf(t)}|{pos.x:F2} {pos.y:F2} {pos.z:F2}|{t.eulerAngles.y:F1}|{mesh}|{details}|{(t.gameObject.activeInHierarchy?"ativo":"off")}");
   }
   File.WriteAllLines("QA/norte171-"+prior+".txt",report);
   Debug.Log($"RC171 local {report.Count} objetos, {sites.Length} prédios");
   var views=new List<(string,Vector3,Vector3)>{
    ("01-capela",new(-5.6f,1.64f,184),new(-2,1.3f,205)),
    ("02-entrada",new(.3f,1.65f,195),new(0,1.54f,217)),
    ("03-ramal",new(1,1.65f,206),new(12,1.42f,214)),
    ("04-cruzamento",new(0,1.65f,229),new(-9,1.6f,239)),
    ("05-caminho",new(-10,1.67f,237),new(-26,1.44f,241)),
    ("06-copas",new(-3,1.67f,248),new(9,6.32f,262)),
    ("07-curva",new(5,1.67f,252),new(23,1.84f,261)),
    ("08-fim",new(0,1.64f,270),new(1,1.06f,288)),
    ("09-oeste",new(-32,1.68f,220),new(-52,1.5f,228)),
    ("10-vista",new(7,18.5f,190),new(2,.5f,231))
   };
   for(int i=0;i<3;i++){
    string place=new[]{"11-casa","12-armazem","13-pesca"}[i];
    var c=sites[i].position;float depth=i==1?4.5f:3;
    views.Add((place+"-frente",c+new Vector3(.5f,1.64f,-depth-9.25f),c+new Vector3(0,1.91f,-depth)));
    views.Add((place+"-lateral",c+new Vector3(-8,1.66f,-depth-4.3f),c+new Vector3(0,1.9f,-1)));
    views.Add((place+"-varanda",c+new Vector3(-.91f,1.69f,-depth-3.6f),c+new Vector3(.4f,1.36f,-depth)));
    views.Add((place+"-dentro",c+new Vector3(.16f,2.03f,-depth+.64f),c+new Vector3(.26f,1.43f,1.37f)));
    views.Add((place+"-bancada",c+new Vector3(.63f,2.035f,-.74f),c+new Vector3(1,1.37f,1.05f)));
   }
   foreach(var shot in views){
    Position(shot.Item2-Vector3.up*1.65f,shot.Item3);
    yield return 13;
    Frame(shot.Item1);yield return 4;
    if(shot.Item1=="02-entrada"||shot.Item1=="04-cruzamento"||shot.Item1=="11-casa-dentro"){
     var sample=Sample170(shot.Item1);while(sample.MoveNext())yield return sample.Current;
    }
   }
   if(!prior){
    var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
    var bank=Resources.Load<Parish171>("Colares/Ramal171");
    Assert(sky&&bank&&archive&&bank.lots.Length==3&&sites.All(t=>t.Find("Morada")),"Ramal na cena");
    var shaders=bank.lots.SelectMany(lot=>lot.finishes).Concat(new[]{bank.soil,bank.canopy,bank.leaf,bank.joinery});
    Verify(shaders.All(m=>m&&m.shader&&m.shader.isSupported&&!UnityEditor.ShaderUtil.ShaderHasError(m.shader)),
     "Materiais e shaders do ramal no dispositivo ativo");
    Debug.Log($"RC171 controlador raio={motor.radius:F2} degrau={motor.stepOffset:F2} centro={motor.center} altura={motor.height}");
    var terrain=GameObject.Find("RC57 Northern trails/Ramal do norte/Trilha de terra").GetComponent<MeshCollider>();
    int samples=0,holes=0;
    // The old side barriers are at ±55 and the far boundary is at 280.
    for(int ix=-54;ix<=54;ix++)for(int iz=193;iz<=279;iz++){
     var origin=new Vector3(ix,5,iz);
     if(!terrain.Raycast(new Ray(origin,Vector3.down),out var hit,6)||hit.point.y<-.2f||hit.normal.y<.69f)holes++;
     samples++;
    }
    Verify(holes==0,$"Relevo em {samples} pontos, falhas {holes}");
    for(int i=0;i<3;i++){
     var c=sites[i].position;
     var house=bank.lots[i];
     var leaf=sites[i].Find("Morada/Dobradiças/Door");
     var from=c+new Vector3(.34f,1.61f,-house.depth-9.25f);
     var to=c+new Vector3(0,house.floor+1.172f,-house.depth-.061f);
     Verify(Physics.Raycast(from,to-from,out var doorHit,10,~0,QueryTriggerInteraction.Ignore)&&
      doorHit.transform==leaf,"Visada frontal "+sites[i].name);
     var item=archive.documents[new[]{1,0,2}[i]];
     var tables=sites[i].GetComponentsInChildren<BoxCollider>().Where(box=>box.name=="Wood table");
     Verify(tables.Any(box=>box.Raycast(new Ray(item.position+Vector3.up*.031f,Vector3.down),out var baseHit,.083f)&&
       Mathf.Abs(item.position.y-baseHit.point.y)<.04f),"Apoio do arquivo "+i);
     Position(c+new Vector3(.01f,house.floor+.035f,-.285f),c+new Vector3(-2.14f,house.floor+1.04f,-1.269f));
     yield return 8;Frame("16-oficio-"+i);yield return 4;
    }
    float sole=motor.height*.5f-motor.center.y;
    float walked=0;
    var player=visitor.transform;
    Vector2 Point()=>new(player.position.x,player.position.z);
    // No teleports within a trial. Start one capsule sweep at each fork, follow it
    // from ground level up the stairs, wait for the real door, walk into the room.
    IEnumerator Reach(Vector2 goal,string label){
     float start=(Point()-goal).magnitude;
     int limit=12+Mathf.CeilToInt(start/.104f);
     int count=0;float maxRise=0;
     while(count<limit){
      var gap=goal-Point();if(gap.magnitude<.034f)break;
      var step=Vector2.ClampMagnitude(gap,.118f);
      float before=player.position.y;
      motor.Move(new Vector3(step.x,-.079f,step.y));
      walked+=Vector2.Distance(gap,goal-Point());
      maxRise=Mathf.Max(maxRise,player.position.y-before);
      if(++count%3==0)yield return 0;
      if(player.position.y<-.5f)break;
     }
     bool ok=(goal-Point()).magnitude<.065f&&player.position.y>=-.268f&&maxRise<motor.stepOffset+.118f;
     if(!ok)Debug.Log($"RC171 bloqueio {label} em {player.position} destino {goal} subida {maxRise}");
     Verify(ok,"Percurso "+label);
     if(!ok)yield break;
    }
    for(int k=0;k<Parish171.Paths.Length;k++){
     var route=Parish171.Paths[k];
     var begin=new Vector3(route[0].x,0,route[0].y);
     Assert(Physics.Raycast(begin+Vector3.up*1.71f,Vector3.down,out var ground,3,~0,QueryTriggerInteraction.Ignore),"Origem do ramal "+k);
     Position(ground.point+Vector3.up*(sole+.051f),begin+Vector3.forward*6);
     motor.enabled=true;
     motor.Move(Vector3.down*.14f);
     for(int j=1;j<route.Length;j++){
      var goal=route[j];
      if(k>0&&j==route.Length-1)goal.y-=1.526f;
      var march=Reach(goal,$"{k}.{j}");
      while(march.MoveNext())yield return march.Current;
      if(Vector2.Distance(Point(),goal)>.09f)break;
     }
     if(k==0)continue;
     var t=sites[k-1];var c=t.position;
     var lot=bank.lots[k-1];
     Verify(Mathf.Abs(player.position.y-sole-lot.floor)<.12f,"Alpendre "+t.name);
     var hinge=t.GetComponentInChildren<HouseDoor91>();
     Position(player.position,c+new Vector3(0,lot.floor+1.12f,-lot.depth));
     motor.enabled=true;
     yield return 5;
     Verify(hinge&&InteractionFocus120.Target()==hinge,"Foco da porta "+t.name);
     yield return K.E;yield return 42;
     Verify(Read<float>(hinge,"amount")>.98f,"Abrir com E "+t.name);
     var inside=Reach(new(c.x,c.z-.489f),"Entrada "+t.name);
     while(inside.MoveNext())yield return inside.Current;
     int id=new[]{1,0,2}[k-1];
     var file=archive.documents[id];
     Position(player.position,file.position);
     yield return 10;
     Verify(sky.indoors,"Abrigo de chuva "+t.name);
     Verify(InteractionFocus120.Target()==archive,"Foco "+archive.titles[id]);
     yield return K.E;yield return 7;
     Verify(OptionalArchive68.IsOpen&&archive.Has(id),"Ler "+archive.titles[id]);
     Frame("14-arquivo-"+id);yield return 5;
     if(Arg("-horror173")){
      yield return K.T;yield return 7;
      Assert((Campaign163.GetInt("Colares.Ramal173")&(1<<id))!=0,"Verso do registro "+id);
      Frame("verso-"+id);yield return 5;
     }
     if(OptionalArchive68.IsOpen)yield return K.Escape;
     yield return 6;
     Verify(!OptionalArchive68.IsOpen,"Fechar documento "+id);
     Position(player.position,c+new Vector3(0,lot.floor+1.066f,-lot.depth-6));
     motor.enabled=true;
     var leave=Reach(new(c.x,c.z-lot.depth-3.94f),"Retorno "+t.name);
     while(leave.MoveNext())yield return leave.Current;
     yield return 7;
     Verify(!sky.indoors&&player.position.y-sole<.225f,"Saída para a trilha "+t.name);
     motor.enabled=false;
    }
    Debug.Log($"RC171 percurso de cápsula {walked:F1} m");
    Verify((Campaign163.GetInt("Colares.Archive68")&7)==7,"IDs 0–2 no slot de QA");
    typeof(AtmosphericWeather26).GetField("nextWeather",Hidden).SetValue(sky,10000f);
    typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden).SetValue(sky,.81f);
    sky.intensity=.81f;
    var sound=Object.FindAnyObjectByType<AmbientSound130>();
    var level=new float[1024];
    var dusk=typeof(AtmosphericWeather26).GetProperty("Daylight");
    for(int i=0;i<4;i++){
     var shot=views[new[]{3,10,15,20}[i]];
     Position(shot.Item2-Vector3.up*1.65f,shot.Item3);
     for(int j=0;j<12;j++){dusk.SetValue(sky,.013f);yield return 1;}
     Frame("15-chuva-"+shot.Item1);yield return 5;
     if(i==0){
      foreach(string layer in new[]{"wind","canopy","forest","rainLayer"}){
       var source=Read<AudioSource>(sound,layer);
       float peak=0;
       // The canopy loop contains rests of several seconds. Measure across a whole
       // call cycle in DSP time instead of mistaking a rest for a muted source.
       double until=AudioSettings.dspTime+5.65;
       Time.captureDeltaTime=0;
       for(int j=0;j<1000&&AudioSettings.dspTime<until;j++){
        dusk.SetValue(sky,.013f);
        source.GetOutputData(level,0);foreach(float value in level)peak=Mathf.Max(peak,Mathf.Abs(value));
        if(j>=6&&peak>.00001f)break;
        yield return 1;
       }
       Time.captureDeltaTime=1f/30;
       Debug.Log($"RC171 áudio {layer} pico={peak:F6} espacial={source.spatialBlend:F2} volume={source.volume:F4}");
       Verify(source.isPlaying&&source.spatialBlend>.2f&&peak>.000001f,"Saída espacial de "+layer);
      }
     }
    }
    if(Arg("-fullhd171")){
     var bench=FullHd171(motor,sky);
     while(bench.MoveNext())yield return bench.Current;
    }
   }
   Debug.Log("RC171 fim");
  }
 }
}
