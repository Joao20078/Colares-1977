using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using K=UnityEngine.InputSystem.Key;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static string FilmFolder=>"QA/Screenshots/FinalImmersion/"+(Arg("-before161")?"Before/":"After/");
  static IEnumerator Immersion(){
   Time.captureDeltaTime=1f/24;
   yield return 76;Frame("abertura");yield return 5;
   yield return K.Space;yield return 66;Frame("desembarque");yield return 6;
   yield return K.Escape;yield return 33;
   eye=InteractionFocus120.View();
   Assert(eye&&!film.Playing&&visitor.enabled&&inv.Total==0,"Controle da câmera na chegada");
   Frame("chegada");yield return 5;
   var panel=Object.FindAnyObjectByType<Objectives1201>();
   yield return K.F7;yield return 9;
   Verify(Read<bool>(panel,"visible"),"Destino aberto com F7");
   Frame("destino");yield return 4;yield return K.F7;
   Verify(!Read<bool>(panel,"visible"),"Destino fechado com F7");
   var from=visitor.transform.position;
   KeyPress(K.W);yield return 27;KeyPress();yield return 7;
   Verify((visitor.transform.position-from).magnitude>.65f,"Caminhada após o capítulo");
   yield return K.Tab;yield return 6;
   Verify(Notebook107.IsOpen,"Tab após o objetivo");
   yield return K.Escape;
   Controls159.Accessibility(1.4f,true);
   PlayerPrefs.SetInt("Colares.Binding.Goal",(int)K.Q);
   Controls159.Reload();yield return 5;
   yield return K.F7;Verify(!Read<bool>(panel,"visible"),"Atalho antigo inativo");
   yield return K.Q;yield return 10;
   Verify(Read<bool>(panel,"visible"),"Destino com Q");
   Frame("ampliado");yield return 4;
   yield return K.Q;Controls159.Reset();Controls159.Accessibility(1,false);
   yield return 5;
   inv.RestoreMask(1);yield return 18;Frame("registro");yield return 5;
   for(int c=1;c<=8;c++){
    inv.RestoreMask((1<<(2*c))-1);
    // The director can own the camera between two chapters. Wait for it to release naturally.
    for(int f=0;f<600&&!film.Playing;f++)yield return 0;
    yield return 5;
    Assert(film.ActiveSequence==c,"Cena "+c+" atual="+film.ActiveSequence+" total="+inv.Total);
    Time.timeScale=4;
    yield return 36;Frame("cena"+c);yield return 9;
    if(c==3){
     yield return 18;Frame("rastro");yield return 4;
    }
    if(c==3||c==8){
     if(c==8){
      for(int f=0;f<100&&film.Playing&&Read<int>(film,"beat")<26;f++)yield return 0;
      yield return 5;
      Assert(film.Playing&&Read<int>(film,"beat")==26,"Créditos de ficção");
      Frame("ficcao");
     }
     for(int f=0;f<140&&film.Playing;f++)yield return 0;
     Assert(!film.Playing,"Conclusão sem pular "+c);
     Debug.Log("RC159 fim natural da cena "+c);
     Time.timeScale=1;
    }else{
     Time.timeScale=1;
     yield return K.Escape;
    }
    yield return 21;
    Verify(Shader.GetGlobalVector("_Batel").w==0&&Shader.GetGlobalVector("_NightShaft").w==0,"Limpeza após cena "+c);
    Assert(!film.Playing&&visitor.enabled&&eye.enabled,"Devolver controle "+c);
    Frame("folha"+c);yield return 3;
   }
   Debug.Log("RC159 oito capítulos e epílogo, controles e saída das cenas OK");
  }
  // Only the departure point is staged. Aim at the next landmark, feed W through Input
  // System and let the real controller, acceleration and collision handle every step.
  static readonly Vector2[] waypoints={new(-46,-32),new(.2f,-32),new(.23f,66),new(.15f,136),new(.22f,174)};
  static int leg,lastLeg;
  static float best=999;
  static Vector3 previousFoot;
  static float covered,previousZ;
  static void Hike(){
   if(step==1){
    NightSetup();inv.RestoreMask(0);PointNight(3);
    Time.timeScale=2;
    typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,1f);
    typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,0f);
   }
   var foot=visitor.transform.position;
   var delta=new Vector3(waypoints[leg].x-foot.x,0,waypoints[leg].y-foot.z);
   if(step>1){
    float travel=Vector3.Distance(foot,previousFoot);
    Assert(travel<1.25f&&foot.y>-.45f,"Descontinuidade em "+foot);
    covered+=travel;
   }
   previousFoot=foot;
   if(step==9)KeyPress(Controls159.Binding(Cmd.Forward));
   if(leg==3&&foot.z>=68&&previousZ<68)Shot("pouso",eye.transform.position,new(-6.5f,1.39f,72),64);
   previousZ=foot.z;
   if(delta.magnitude<best-.15f){best=delta.magnitude;lastLeg=step;}
   if(delta.magnitude<.91f){
    Debug.Log($"RC159 caminhada {leg} posição={foot} percurso={covered:F1}");
    Shot("percurso"+leg,eye.transform.position,eye.transform.position+eye.transform.forward,64);
    if(++leg==waypoints.Length){KeyPress();End(0);return;}
    best=999;return;
   }
   if(step-lastLeg>75){
    Shot("interrupcao",eye.transform.position,eye.transform.position+eye.transform.forward,64);
    var hits=Physics.OverlapSphere(foot+Vector3.up*.75f,1.1f,~0,QueryTriggerInteraction.Ignore);
    throw new System.IO.InvalidDataException("Passagem "+foot+" objetos="+string.Join(",",System.Array.ConvertAll(hits,h=>h.name)));
   }
   visitor.transform.rotation=Quaternion.LookRotation(delta);
  }
  static StoryEvents1211 incident;
  static Light wick;
  static float standard,minWick=1000,quietest=1,knock;
  static bool alerted;
  static int began;
  static float gentleMin=100;
  static bool gentle;
  static void VigilTest(){
   if(step==1){
    Assert(Application.productName=="ControlsQA159","Somente no perfil de teste");
    NightSetup();
    // Simulate the save immediately before the last incident. Let normal Update
    // choose and run it, with the first three incidents already seen.
    inv.RestoreMask(4095);
    typeof(Phenomena12).GetField("stage",Hidden).SetValue(Object.FindAnyObjectByType<Phenomena12>(),4);
    typeof(Phenomena12).GetProperty("RestUntil").SetValue(null,0f);
    typeof(AmbientSound130).GetProperty("ReduceFlashes").SetValue(null,false);
    Time.timeScale=1;
    PointNight(0);
    incident=Object.FindAnyObjectByType<StoryEvents1211>();
    typeof(StoryEvents1211).GetField("mask",Hidden).SetValue(incident,7);
    wick=Object.FindObjectsByType<Light>().Where(l=>l.name=="Warm lantern").OrderBy(l=>(l.transform.position-new Vector3(3.17f,3.37f,-60)).sqrMagnitude).First();
    sounds=Object.FindObjectsByType<AudioSource>();
   }
   void Photo(string name)=>Shot(name,new Vector3(-.41f,1.71f,-66.6f),new Vector3(2,2,-42),58);
   if(step==28){
    Photo("antes-do-silencio");
    standard=wick.intensity;
    Debug.Log($"RC159 luz inicial {wick.name} {wick.transform.position} {standard:F2}");
    Assert(standard>.01f,"Pavio inicial");
    Assert(!StoryEvents1211.Active&&inv.Total==12,"Antes da vigília");
    inv.RestoreMask(8191);
    Assert(inv.Total==13,"Limiar de treze registros");
   }
   if(!StoryEvents1211.Active&&began==0&&step>(gentle?390:240))Assert(false,"O diretor não iniciou a vigília");
   if(StoryEvents1211.Active&&began==0){
    Assert(Read<int>(incident,"stage")==3,"O diretor escolheu outro evento");
    began=step;
   }
   if(began==0)return;
   if(gentle){
    gentleMin=Mathf.Min(gentleMin,wick.intensity);
    if(step-began==161){
     Debug.Log($"RC159 luz com redução {gentleMin:F4}");
     Assert(!StoryEvents1211.Active&&gentleMin>standard*.65f&&gentleMin<standard*.89f&&
       Shader.GetGlobalVector("_ColaresVigil")==Vector4.zero,"Oscilação reduzida");
     End(0);
    }
    return;
   }
   if(step-began==76)Photo("vigilia");
   if(step>28&&StoryEvents1211.Active){
    minWick=Mathf.Min(minWick,wick.intensity);quietest=Mathf.Min(quietest,Phenomena12.Wildlife);
    foreach(var actor in actors)if(actor.Unease>.05f)alerted=true;
    foreach(var source in sounds)if(source&&source.clip&&source.clip.name=="Wood"&&source.isPlaying&&source.timeSamples>0&&source.spatialBlend>.95f&&source.outputAudioMixerGroup.name=="Fenomenos")
     knock=Mathf.Max(knock,Maximum(source));
   }
   if(step-began==161){
    Debug.Log($"RC159 vigília luz={standard:F4}/{minWick:F4}/{wick.intensity:F4} fauna={quietest:F3} reação={alerted} batida={knock:F6}");
    Assert(!StoryEvents1211.Active&&quietest<.1f&&minWick<standard*.4f&&wick.intensity>standard*.88f&&
     Shader.GetGlobalVector("_ColaresVigil")==Vector4.zero&&knock>0&&alerted,"Retorno do silêncio");
    Assert(Read<int>(incident,"mask")==15,"Marcar uma única vez");
    gentle=true;began=0;
    typeof(AmbientSound130).GetProperty("ReduceFlashes").SetValue(null,true);
    typeof(Phenomena12).GetProperty("RestUntil").SetValue(null,0f);
    typeof(StoryEvents1211).GetField("mask",Hidden).SetValue(incident,7);
    typeof(StoryEvents1211).GetField("wait",Hidden).SetValue(incident,0f);
   }
  }
  static void DockCheck(){
   if(step==1){
    NightSetup();inv.RestoreMask(0);Time.timeScale=1;
    typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,1f);
    visitor.ReturnToArrival();
    typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,0f);
    actors[2].SendMessage("OpeningErrand");
    sounds=Object.FindObjectsByType<AudioSource>();
    Physics.SyncTransforms();
   }
   foreach(var a in sounds)if(a&&a.clip&&a.timeSamples>0&&a.isPlaying&&a.spatialBlend>.95f&&Mathf.Abs(a.transform.position.z+71)<.01f)
    knock=Mathf.Max(knock,Maximum(a));
   if(step==38){
    var front=GameObject.Find("Campos e margens");
    Assert(front&&front.transform.Find("Venda da chegada")&&front.transform.Find("Abrigo da pesca/Rede")&&front.transform.Find("Chuva"),"Conjunto da venda");
    Shot("arrival162",eye.transform.position,eye.transform.position+Vector3.forward,65);
    var shed=GameObject.Find("Abrigo da pesca");
    Assert(shed&&shed.transform.Find("Rede")&&GameObject.Find("Venda da chegada"),"Estruturas de chegada");
    Assert(!GameObject.Find("Picada0-157-Dossel156-1"),"Bananeira no abrigo");
    Shot("shop162",new(-1.05f,1.65f,-74.83f),new(-5.38f,1.36f,-71.19f),54);
    Shot("shed162",new(-.1f,1.61f,-74.31f),new(5.38f,1.36f,-71.19f),51);
    Debug.Log($"RC162 chegada {visitor.transform.position} Raimundo {actors[2].transform.position} {actors[2].RoutineState} áudio {knock:F6}");
    KeyPress(Controls159.Binding(Cmd.Forward));
   }
   if(step==159){
    KeyPress();
    Debug.Log($"RC162 rua {visitor.transform.position} som local {knock:F6}");
    Assert(visitor.transform.position.z> -64.8f&&knock>0,"Andar até a vila e ouvir a venda");
    End(0);
   }
  }
  static void Valley(){
   if(Arg("-dock162")){DockCheck();return;}
   if(Arg("-vigilia")){VigilTest();return;}
   if(Arg("-walk161")){Hike();return;}
   if(step==1)NightSetup();
   if(step==5&&!Arg("-before161")){
    var block=GameObject.Find("RC03 Amazon village/Chapel").transform;
    Assert(!block.Find("Chapel body").gameObject.activeInHierarchy&&
     block.Find("Warm lantern").GetComponent<Light>(),"Acesso norte e luz original");
    var set=GameObject.Find("Campos e margens");
    Assert(set&&set.transform.Find("Ramal")&&set.transform.childCount>100&&set.transform.Find("Cipó")&&set.transform.Find("Promessa")&&
      set.transform.Find("Várzea")&&set.transform.Find("Poste com braço"),"Modelos do cenário em Play Mode");
   }
   int station=(step-1)/28,age=(step-1)%28;
   int[] points={0,2,4,5,7,0,4,7};
   if(station>=points.Length){End(0);return;}
   int place=points[station];
   if(age==0){
    bool night=station>=5;
    inv.RestoreMask(night?15:0);
    typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,night?0f:1f);
    PointNight(place);
   }
   if(age==26)NightPhoto(place,(station<5?"dia-":"noite-")+stops[place].name);
  }
 }
}
