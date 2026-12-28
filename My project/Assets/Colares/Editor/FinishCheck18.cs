using System.Collections;
using System.Linq;
using UnityEngine;
using K=UnityEngine.InputSystem.Key;
using System.Reflection;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static void Listen18(string where){
   var active=Object.FindObjectsByType<AudioSource>();
   var mix=Maximum();
   var audible=active.Where(s=>s.isPlaying&&s.volume>.0001f).Select(s=>(s.name,level:Maximum(s))).Where(p=>p.level>.00001f).ToArray();
   Debug.Log(System.FormattableString.Invariant($"RC18 som {where} ouvinte={mix:F5} fontes={audible.Length} ")+string.Join(" ",audible.Select(s=>s.name+"="+s.level.ToString("F4",System.Globalization.CultureInfo.InvariantCulture))));
  }
  // Fixed weather inputs, first-person lens, actual Game View. Only in ControlsQA159.
  static IEnumerator DeltaViews(){
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   var motor=visitor.GetComponent<CharacterController>();
   var sun=sky.GetType().GetProperty("Daylight");
   void Set(string member,float value)=>sky.GetType().GetField(member,Hidden).SetValue(sky,value);
   Set("nextWeather",9999);Set("nextFlash",9999);Set("nextQuiet",9999);
   IEnumerator Stop(string label,Vector3 foot,Vector3 look,float light,float rain,bool measure=false){
    if(Arg("-vigiliaCB")){
     int page=label switch{"manha" or "varanda"=>0,"tarde"=>1,"poente" or "cais"=>3,
       "noite" or "recolher" or "igarape"=>7,"quarto" or "chuva"=>2,"capela"=>5,_=>6};
     light=AtmosphericWeather26.Period(page*2);
    }
    Position(foot,look);motor.enabled=true;
    sky.intensity=rain;Set("weatherTarget",rain);
    void Light(){sun.SetValue(sky,light);sky.ApplyPeriod(light);}
    for(int i=0;i<46;i++){Light();yield return 1;}
    Frame(label);yield return 6;
    Debug.Log($"CB vista {label} olho={eye.transform.position} luz={sky.Daylight:F2} abrigo={sky.indoors} chuva={sky.rain?.particleCount} névoa={RenderSettings.fogEndDistance:F1}");
    Listen18(label);
    if(Arg("-vigiliaCB")){
     Assert(sky.Night&&Shader.GetGlobalFloat("_ColaresDay")==0&&Shader.GetGlobalVector("_ColaresNight").x==1,"Vigília "+label);
     if(label=="quarto")Assert(sky.indoors&&sky.rain.particleCount==0,"Chuva dentro do quarto");
     if(label=="mata"){
      yield return K.F;yield return 4;
      Debug.Log($"CB interruptor F luz={torch.enabled} sombra={torch.shadows} alcance={torch.range}");
      Assert(torch.enabled&&torch.shadows!=LightShadows.None,"Sombras ao acender");
      yield return 29;
      Assert(torch.enabled&&torch.range>=44&&torch.shadows!=LightShadows.None,"Lanterna sob as copas");
      Frame("facho");yield return 5;
      Debug.Log($"CB facho alcance={torch.range} potência={torch.intensity:F2} cone={torch.spotAngle:F1} sombras={torch.shadows}");
      yield return K.F;yield return 14;
     }
    }
    if(!measure)yield break;
    Time.captureDeltaTime=0;
    var ms=new double[160];
    Light();yield return 12;
    var initial=System.GC.CollectionCount(0);
    var then=Time.realtimeSinceStartupAsDouble;
    for(int i=0;i<ms.Length;i++){
     yield return 1;
     double now=Time.realtimeSinceStartupAsDouble;
     ms[i]=(now-then)*1000;then=now;
    }
    System.Array.Sort(ms);
    Debug.Log(System.FormattableString.Invariant($"CB amostra {label} n={ms.Length} fps={1000/ms.Average():F2} mediana={ms[80]:F2} p95={ms[151]:F2} pico={ms[159]:F2} acima50={ms.Count(d=>d>50)} GC0={System.GC.CollectionCount(0)-initial} alocadaMiB={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576}"));
    Time.captureDeltaTime=1f/30;
   }
   Vector3 village=new(-.4f,.18f,-78.5f),street=new(-4.8f,1.77f,-57);
   var stops=new[]{
    Stop("manha",village,street,1,.08f,true),
    Stop("tarde",village,street,.79f,.08f),
    Stop("poente",village,street,.52f,.2f),
    Stop("noite",village,street,.02f,.2f),
    Stop("chuva",new(-3,.24f,-58),new(-10,1.82f,-47),.74f,.98f,true),
    Stop("quarto",new(-11.79f,.84f,-66.53f),inv.Item(0).position+Vector3.up*.49f,.025f,.96f),
    Stop("capela",new(-.25f,.2f,158),new(0,3,182),.52f,.48f),
    Stop("ramal",new(.18f,.1f,196.4f),new(0,1.8f,209),.038f,.48f,true),
    Stop("mata",new(66,.32f,0),new(103,2,0),.85f,.26f),
    Stop("igarape",new(183,.4f,6),new(199,1.71f,9),.035f,.56f),
    Stop("cais",new(-63.2f,.68f,-32),new(-80,2.7f,-24),.055f,.28f)
   };
   foreach(var step in stops)while(step.MoveNext())yield return step.Current;
   Assert(!film.Playing&&visitor.enabled&&motor.enabled&&inv.Total==0,"Vistas sem avançar campanha");
   if(!Arg("-viewsCB"))yield break;
   var home=GameObject.Find("Village homes").transform.Find("Casa 1");
   var door=home.GetComponentInChildren<HouseDoor91>();
   var guest=Object.FindObjectsByType<VillageResident10>().First(v=>v.residentName=="Raimundo");
   var panes=home.Cast<Transform>().Where(c=>c.name=="Veneziana de cedro").ToArray();
   Assert(door&&panes.Length==4,"Venezianas da primeira porta");
   var front=home.TransformPoint(.26f,.19f,-10.6f);
   var target=home.TransformPoint(.2f,2,-3);
   var open=Stop("varanda",front,target,1,.01f);
   while(open.MoveNext())yield return open.Current;
   var angle=panes[0].localRotation;
   bool drift=(bool)typeof(HouseDoor91).GetMethod("Drift",Hidden).Invoke(door,null);
   for(int j=0;j<36;j++){sun.SetValue(sky,AtmosphericWeather26.Period(0));yield return 1;}
   var position=door.transform.position;
   var pull=typeof(HouseDoor91).GetMethod("PullTo",Hidden);
   Assert(!(bool)pull.Invoke(door,new object[]{position+Vector3.up}),"Não fechar sobre o jogador");
   var dusk=Stop("recolher",front,target,.21f,.1f);
   while(dusk.MoveNext())yield return dusk.Current;
   float turn=Quaternion.Angle(angle,panes[0].localRotation);
   bool resident=Read<bool>(guest,"latched");
   bool pulled=(bool)pull.Invoke(door,new object[]{eye.transform.position});
   yield return 40;
   Debug.Log($"CB casa folhas={panes.Length} rotação={turn:F1} Raimundo={guest.transform.position} batente={position} morador={resident} abriu={drift} testeManual={pulled} estado={Read<float>(door,"amount"):F2}");
   Assert(turn>95,"Venezianas ao anoitecer");
   if(drift)Assert(Read<float>(door,"amount")<.02f,"Recolhimento da porta");
   Frame("batente");yield return 6;
  }
  static IEnumerator Atlas18(){
   var display=typeof(Menu16).Assembly.GetType("Colares.View176");
   var active=display.GetProperty("Active");
   var original=active.GetValue(null);
   var draft=active.GetValue(null);
   var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
   var type=typeof(UnityEditor.EditorWindow).Assembly.GetType("UnityEditor.GameView");
   var view=Resources.FindObjectsOfTypeAll(type).First();
   var size=type.GetProperty("selectedSizeIndex",flags);
   var all=type.Assembly.GetType("UnityEditor.GameViewSizes");
   var sizes=all.BaseType.GetProperty("instance",BindingFlags.Public|BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
   var group=all.GetProperty("currentGroup",flags).GetValue(sizes);
   int count=(int)group.GetType().GetMethod("GetTotalCount",flags).Invoke(group,null);
   var get=group.GetType().GetMethod("GetGameViewSize",flags);
   var old=size.GetValue(view);
   var scene=typeof(Cinematic15);
   try{
    display.GetField("captionScale").SetValue(draft,1.6f);
    display.GetField("readingSpeed").SetValue(draft,.5f);
    display.GetField("holdLine").SetValue(draft,true);
    active.SetValue(null,draft);
    Time.captureDeltaTime=.1f;
    for(int i=0;i<410&&!Read<bool>(film,"readingPaused");i++)yield return 1;
    Assert(Read<bool>(film,"readingPaused")&&Read<bool>(film,"prologue"),"Espera de leitura");
    float when=Read<float>(film,"prologueTime");
    var lens=Read<Camera>(film,"cinematic");
    var at=lens.transform.position;
    int seen=0;
    for(int i=0;i<count;i++){
     var item=get.Invoke(group,new object[]{i});
     int Dim(string n)=>(int)item.GetType().GetProperty(n,flags).GetValue(item);
     int w=Dim("width"),h=Dim("height");
     Debug.Log($"RC18 preset {i} {w}x{h}");
     if(!(w==16&&h==10)&&!((w==1280&&h==720)||(w==1920&&h==1080)||(w==2560&&h==1440)||
          (w==1024&&h==768)||(w==1366&&h==768)||(w==2560&&h==1080)||(w==1280&&h==800)||(w==1920&&h==1200)))continue;
     size.SetValue(view,i);yield return 14;
     if(w==16){w=Screen.width;h=Screen.height;Assert(Mathf.Abs((float)w/h-1.6f)<.02f,"Aspecto 16:10");}
     Assert(Screen.width==w&&Screen.height==h,"Dimensão real do Game View");
     for(int lang=0;lang<Lex.Codes.Length;lang++){
      Lex.Select(lang);yield return 4;
      Assert(Read<float>(film,"prologueTime")==when&&at==lens.transform.position,"Manter o plano");
      var line=(string)scene.GetMethod("Caption",flags).Invoke(film,null);
      Assert(!string.IsNullOrWhiteSpace(Lex.Show(line)),"Legenda localizada");
      Frame($"inicio-{w}x{h}-{Lex.Codes[lang]}");yield return 4;
      seen++;
     }
    }
    Lex.Select(0);size.SetValue(view,old);yield return 6;
    Assert(seen>=10,"Conjunto de legendas");
    yield return K.RightArrow;yield return 5;
    Assert(!Read<bool>(film,"prologue")&&!Read<bool>(film,"readingPaused"),"Avanço manual");
    yield return K.E;yield return 4;
    float start=Read<float>(film,"elapsed");
    yield return 12;
    Assert(Read<bool>(film,"readingPaused")&&Read<float>(film,"elapsed")==start,"Pausa explícita");
    yield return K.E;yield return 5;Assert(Read<float>(film,"elapsed")>start,"Retomar");
    for(int i=0;i<460&&!Read<bool>(film,"readingPaused");i++)yield return 1;
    Assert(Read<bool>(film,"readingPaused")&&Read<int>(film,"beat")==0,"Primeira fala com relógio próprio");
    Frame("pausa-chegada");yield return 5;
    Debug.Log($"RC18 legendas={seen} pausa automática, manual, avanço e retorno OK");
   }finally{
    active.SetValue(null,original);size.SetValue(view,old);Time.captureDeltaTime=1f/30;Lex.Select(0);
   }
   yield return K.Escape;yield return 14;
   Assert(!film.Playing&&visitor.enabled,"Controle após pular");
  }
 }
}
