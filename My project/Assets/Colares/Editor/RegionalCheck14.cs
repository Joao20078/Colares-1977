using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using Object=UnityEngine.Object;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  // QA-only isolated campaign. Exercise address selection before deterministic
  // playback, then leave the scheduler untouched in a separate editor session.
  static IEnumerator Regional14(Menu16 menu,bool again){
   Assert(ControlsSession&&Campaign163.Root.Contains("SlotTests"),"Perfil da ilha");
   const int all=32767<<14;
   anomalies=Object.FindAnyObjectByType<AnomalyDirector>();
   weather=Object.FindAnyObjectByType<AtmosphericWeather26>();
   var clock=typeof(AtmosphericWeather26).GetMethod("RestoreClock",Hidden);
   var negative=Director.GetMethod("Negative",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
   var chapter=Director.GetMethod("InChapter",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
   var pool=Read<AudioSource[]>(Object.FindAnyObjectByType<AmbientSound130>(),"voices");
   int Page()=>Campaign163.GetInt(AnomalyDirector.SecondPage);
   int Pick(int n,int progress,float dark)=>(int)Director.GetMethod("Choose",Hidden).Invoke(anomalies,
     new object[]{AnomalyDirector.Catalog[n].place,progress,dark,.28f});
   void StartAt(int n)=>Director.GetMethod("Begin",Hidden).Invoke(anomalies,new object[]{n,eye});
   if(again){
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 26;
    eye=InteractionFocus120.View();torch=Read<Light>(visitor,"torch");
    Assert(Campaign163.Active==0&&Menu16.FreeExploration&&!Campaign163.Recovered(0)&&!AnomalyDirector.Active,"Retomar sem resposta pendente");
    Debug.Log($"RC14 reabertura página={Page():X} retrato={Campaign163.GetInt("Colares.Retrato14")} foto={Campaign163.Photos().Count()}");
    Assert((Page()&all)==all&&Campaign163.Photos().Count(p=>p.EndsWith("-signal48.png"))==1&&Campaign163.GetInt("Colares.Retrato14")>0,"Anotações depois de encerrar o Editor");
    var lamp=Read<Light>(anomalies,"spill");
    Assert(!lamp.enabled&&AnomalyDirector.Noise==0,"Sem resíduo do diretor");
    if(Arg("-dynamic")){
     int remaining=Campaign163.GetInt("Colares.Pulso.60");
     float blocked=Read<float>(anomalies,"shockAfter")-Time.time;
     Debug.Log($"DH reabertura máscara={Page():X} último={Campaign163.GetInt("Colares.UltimoSinal180")-1} intervalo60={remaining} sustos={blocked:F1}");
     Assert(remaining>0&&blocked>0,"Cadência retomada por slot");
     for(int n=46;n<=60;n++)
      Assert(!(bool)Director.GetMethod("Available",Hidden).Invoke(anomalies,new object[]{n}),"Não retomar "+n);
    }
    Time.captureDeltaTime=.15f;
    yield return K.Tab;yield return 7;
    var diary=Object.FindAnyObjectByType<Notebook107>();
    diary.SendMessage("Section",6);yield return 12;Frame("retorno-foto");yield return 4;
    yield return K.Escape;yield return 8;
    if(Arg("-dynamic"))yield break;
    var destinations=new[]{3,4,7,1};
    PointNight(destinations[0]);yield return 8;
    int active=0,finished=0;
    float started=Time.time,lastEnd=started;
    int previous=-1;
    for(int i=0;i<3000&&finished<4;i++){
     int current=AnomalyDirector.Current;
     if(current>=0&&previous<0){
      float gap=Time.time-lastEnd;
      Debug.Log(FormattableString.Invariant($"RC14 livre sinal={current} início={Time.time-started:F2} intervalo={gap:F2}"));
      Assert(current<46&&gap>10,"Sem repetição dos sinais completos");
      active++;
     }
     if(current<0&&previous>=0){
      lastEnd=Time.time;finished++;
      if(finished<4)PointNight(destinations[finished]);
     }
     previous=current;yield return 1;
    }
    Debug.Log(FormattableString.Invariant($"RC14 livre total={active} concluídos={finished} janela={Time.time-started:F2}"));
    Assert(finished>=2,"Diretor espontâneo");
    yield break;
   }
   typeof(Menu16).GetProperty("FreeExploration").SetValue(null,true);
   typeof(Menu16).GetField("free",Hidden).SetValue(menu,true);
   if(Arg("-pulse14")){
    // A fresh slot. No Begin, Choose, saved mask, rest timer or cooldown override.
    // Fix the time of entry into each area so an early sunrise cannot mask every address.
    Arrival159.Skip();
    Time.captureDeltaTime=.15f;
    var stops14=new (Vector3 point,Vector3 toward)[]{
     (new(-60.7f,2.04f,-31.36f),new(-66,.51f,-32)),
     (new(32,1.7f,0),new(48,1.6f,0)),
     (new(0,1.65f,164),new(0,1.84f,176.5f)),
     (new(-64,2.1f,-32),new(-86,1.35f,-32)),
     (new(-5.90f,1.7f,145.65f),new(-14,1.78f,145.65f))
    };
    float first=Time.time,ended=first;
    double wall=Time.realtimeSinceStartupAsDouble;
    int unique=0,offers=0;
    for(int station=0;station<stops14.Length;station++){
     var loc=stops14[station];
     stops[8]=("amostra",loc.point,loc.toward);
     PointNight(8);
     clock.Invoke(weather,new object[]{station==0&&!Arg("-dynamic")?.27f:.42f});
     var previousBand=AnomalyDirector.Intensity;
     for(int i=0;i<1100&&!AnomalyDirector.Active;i++){
      if(AnomalyDirector.Intensity!=previousBand){
       previousBand=AnomalyDirector.Intensity;
       Debug.Log(FormattableString.Invariant($"DH pulso local={station} tempo={Time.time-first:F2} nível={previousBand} tensão={AnomalyDirector.Pressure:F3}"));
      }
      yield return 1;
     }
     if(!AnomalyDirector.Active){Debug.Log("RC14 trecho tranquilo "+station);continue;}
     int signal=AnomalyDirector.Current;
     float start=Time.time;
     Debug.Log(FormattableString.Invariant($"RC14 sorteio local={station} sinal={signal} início={start-first:F2} intervalo={start-ended:F2}"));
     Assert(start-ended>10,"Pausa entre aparições");
     Debug.Log(FormattableString.Invariant($"DH livre local={station} tempo={start-first:F2} nível={AnomalyDirector.Intensity} tensão={AnomalyDirector.Pressure:F3} sinal={signal}"));
     offers++;
     if(signal>=46){
      int bit=1<<(signal-46);
      Assert((unique&bit)==0,"Repetição regional");
      unique|=bit;
     }
     bool shot=false;
     for(int i=0;i<180&&AnomalyDirector.Active;i++){
      if(!shot&&Time.time-start>AnomalyDirector.Catalog[signal].seconds*.49f){
       Frame("livre-"+station);shot=true;
      }
      yield return 1;
     }
     Assert(!AnomalyDirector.Active,"Encerrar a ocorrência");
     ended=Time.time;
     Debug.Log(FormattableString.Invariant($"RC14 fim local={station} duração={ended-start:F2} página={Page():X}"));
    }
    Debug.Log(FormattableString.Invariant($"RC14 espontâneos={offers} regionais={unique:X} janela={Time.time-first:F2} parede={Time.realtimeSinceStartupAsDouble-wall:F2}"));
    Assert(unique!=0,"Sorteio de pelo menos uma manifestação nova");
    yield break;
   }
   Arrival159.Skip();Time.captureDeltaTime=.085f;
   clock.Invoke(weather,new object[]{.5f});
   Phenomena12.Rest(480);
   homes=GameObject.Find("Village homes").transform;
   var house=homes.Find("Casa 1");
   var houses=Object.FindAnyObjectByType<Interaction17>();
   var street=GameObject.Find("RC18 World Expansion").transform;
   var radios=Object.FindObjectsByType<RadioBroadcast29>();
   var opening=street.Find("Residencia norte 2");
   var cards=new[]{6,5,4,2,5,3,3,4,3,3,5,5,4,5,6};
   void Pose(Vector3 p,Vector3 look){
    stops[8]=("visita",p,look);PointNight(8);
   }
   Debug.Log($"RC14 referências interiores={houses} norte={opening} rádios={radios.Length} casa={house}");
   Assert(eye&&house&&houses&&opening,"Lugares");
   for(int j=0;j<cards.Length;j++){
    int id=j+46;
    for(int k=1;k<=8;k++){
     bool granted=(bool)chapter.Invoke(null,new object[]{id,k});
     Assert(granted==(id is 46 or 49 or 52?k==cards[j]:k>=cards[j]),"Capítulo "+id+"/"+k);
    }
   }
   Debug.Log($"RC14 condições de capítulo {cards.Length*8}/{cards.Length*8}");
   Pose(house.TransformPoint(.05f,2.31f,-1.65f),house.TransformPoint(1.5f,1.81f,.98f));
   yield return 18;
   var frame=Read<Transform>(anomalies,"portrait");
   Debug.Log($"RC14 primeira visita={Read<int>(anomalies,"house")} dentro={weather.indoors} quadro={frame} endereço={eye.transform.position}");
   Assert(frame&&!Read<bool>(anomalies,"returning"),"Primeira visita");
   PointNight(7);yield return 15;
   StartAt(46);yield return 24;
   yield return K.Tab;yield return 6;
   Assert(!AnomalyDirector.Active&&Notebook107.IsOpen&&(Page()&all)==0,"Não registrar ao perder o toque");
   yield return K.Escape;yield return 7;
   Debug.Log("RC14 interrupção antes do sino sem anotação");
   anomalies.ResetSession(false);yield return 15;
   int successes=0;HouseDoor91 moved=null;Quaternion opened=default;
   foreach(int n in new[]{46,47,48,49,50,51,52,53,54,55,56,57,58,59,60}){
    clock.Invoke(weather,new object[]{n==49&&!Arg("-dynamic")?.25f:.5f});
    if(n is 46 or 56)Pose(new(0,1.65f,164),new(0,1.84f,176.5f));
    if(n==47)Pose(new(32,1.7f,0),new(48,1.6f,0));
    if(n==48)Pose(new(-64,2.1f,-32),new(-86,1.35f,-32));
    if(n==49)Pose(new(-60.7f,2.04f,-31.36f),new(-66,.51f,-32));
    if(n==50)Pose(opening.TransformPoint(1.65f,1.65f,-12.1f),opening.TransformPoint(1.65f,1.75f,-4));
    if(n==57)Pose(new(44,1.73f,.21f),new(52,1.59f,0));
    if(n==58){
     var door=house.GetComponentInChildren<HouseDoor91>();
     typeof(HouseDoor91).GetMethod("RestoreDoor",Hidden).Invoke(door,new object[]{0});
    }
    if(n==59)Pose(new(-58.4f,2.04f,-32),new(-66,1.67f,-32));
    if(n==60){
     var beacon=Read<Light>(anomalies,"clearingLight");
     Assert(beacon,"Luz da clareira na cena");
     var start=new Vector3(243,2.1f,37.42f);
     Assert(Physics.Raycast(start,Vector3.down,out var floor,3,~0,QueryTriggerInteraction.Ignore),"Piso da clareira");
     var at=floor.point+Vector3.up*1.65f;
     Pose(at,beacon.transform.position-Vector3.up*.75f);
     Debug.Log($"DH clareira piso={floor.point} base={floor.collider.name} luz={beacon.transform.position}");
    }
    if(n is 53 or 58)Pose(house.TransformPoint(.14f,2.35f,.87f),house.TransformPoint(.04f,2.11f,-2.46f));
    if(n==55){
     var empty=homes.Find("Casa 6");
     Pose(empty.TransformPoint(1.64f,1.72f,-10.4f),empty.TransformPoint(2.1f,2.25f,-3));
    }
    if(n==54)Pose(new(41,1.70f,-.12f),new(53,1.56f,0));
    if(n==51){
     var room=house.Find("RC06 Interior");
     var lens=frame.TransformPoint(.15f,0,0);
     var motor=visitor.GetComponent<CharacterController>();
     // Try standing places using the same wall, bed and cabinet tests as the document walk.
     var behind=room.TransformPoint(-1.7f,1.67f,-.5f);
     Assert(!(bool)Director.GetMethod("SeePrint",Hidden).Invoke(anomalies,new object[]{behind}),"Cortina bloqueia o retrato");
     for(int attempt=0;attempt<27;attempt++){
      var test=frame.position+frame.right*(1.45f+.36f*(attempt/9))+frame.forward*(attempt%9==0?0:((attempt%9+1)/2)*.2f*(attempt%2==0?-1:1));
      if(!Physics.Raycast(test,Vector3.down,out var floor,3.2f,~0,QueryTriggerInteraction.Ignore)||
       floor.point.y>room.position.y+.27f||
       Physics.CheckCapsule(floor.point+Vector3.up*.32f,floor.point+Vector3.up*1.41f,.29f,~0,QueryTriggerInteraction.Ignore))continue;
      var ray=lens-(floor.point+Vector3.up*1.6f);
      if(Physics.Raycast(lens-ray,ray.normalized,ray.magnitude,~0,QueryTriggerInteraction.Ignore))continue;
      Position(floor.point,lens);motor.enabled=true;yield return 5;
      if((bool)Director.GetMethod("SeePrint",Hidden).Invoke(anomalies,new object[]{eye.transform.position}))break;
     }
     Debug.Log($"RC14 visita quadro={frame.position} piso={room.position} olho={eye.transform.position} visível={Director.GetMethod("InSight",Hidden).Invoke(anomalies,new object[]{lens})}");
    }
    if(n==52){
     var radio=radios.OrderBy(r=>(r.transform.position-house.position).sqrMagnitude).First();
     if(!radio.Powered)radio.Toggle();
     var to=radio.transform.position;
     Vector3 near=house.position;near.y=to.y;
     Pose(Vector3.MoveTowards(to,near,1.64f)+Vector3.up*.71f,to+Vector3.up*.12f);
    }
    yield return 18;
    Director.GetField("eye",Hidden).SetValue(anomalies,eye);
    // Isolate eligibility and staging from pacing. The independent pulse
    // pass above leaves pressure, timers and the scheduler untouched.
    Director.GetMethod("SetPressure",Hidden).Invoke(anomalies,new object[]{1f});
    Director.GetField("motifAfter",Hidden).SetValue(anomalies,0f);
    // The cabin light is not sudden. Let the last pier cooldown elapse
    // naturally through this final visit, checkpoint and Editor restart.
    if(n!=60)Director.GetField("shockAfter",Hidden).SetValue(anomalies,0f);
    int selected=0;
    var entry=AnomalyDirector.Catalog[n];
    var sample=UnityEngine.Random.state;
    UnityEngine.Random.InitState(197714+n);
    float dark=1-weather.Daylight;
    for(int k=0;k<96;k++){
     Assert(Pick(n,entry.threshold-1,dark)!=n&&Pick(n,16,.1f)!=n,"Bloquear de dia e antes da hora "+n);
     if(Pick(n,16,dark)==n)selected++;
    }
    UnityEngine.Random.state=sample;
    Debug.Log($"RC14 local={n} candidatos={selected}/96 escuro={dark:F2} interior={weather.indoors} ponto={eye.transform.position} casa={Read<int>(anomalies,"house")} retorno={Read<bool>(anomalies,"returning")}");
    Frame("antes-"+n);yield return 5;
    if(selected==0){Debug.Log("RC14 indisponível "+n);continue;}
    var doors=Object.FindObjectsByType<HouseDoor91>();
    var old=doors.Select(d=>d.transform.localRotation).ToArray();
    StartAt(n);
    float quiet=0,noise=0,peak=0,output=0,airLevel=0,tap=0,minWick=1,maxLeaf=0;
    var leaf=n==55?homes.Find("Casa 6").Cast<Transform>().First(t=>t.name=="Veneziana de cedro"&&t.localPosition.x>0):house.Find("Veneziana de cedro");var rest=leaf?leaf.localRotation:Quaternion.identity;
    bool shot=false,second=false,stored=false;float maxBeacon=0;
    for(int i=0;i<410&&AnomalyDirector.Current==n;i++){
     float u=Read<float>(anomalies,"elapsed")/entry.seconds;
     if(i%2==0){
      foreach(var voice in pool)if(voice.isPlaying&&voice.outputAudioMixerGroup&&voice.outputAudioMixerGroup.name=="Fenomenos")
       peak=Mathf.Max(peak,Maximum(voice));
      output=Mathf.Max(output,Maximum());
      if(Arg("-closed")){
       foreach(var v in pool)if(v&&v.isPlaying&&v.clip){
        if(v.clip.name=="Breath")airLevel=Mathf.Max(airLevel,Maximum(v));
        if(v.clip.name=="Knuckle")tap=Mathf.Max(tap,Maximum(v));
        Assert(v.clip.name!="Chatter","Sem vozes artificiais");
       }
       if(n is 53 or 55){
        minWick=Mathf.Min(minWick,AnomalyDirector.Lamp(Read<Vector3>(anomalies,"center")));
        if(leaf)maxLeaf=Mathf.Max(maxLeaf,Quaternion.Angle(rest,leaf.localRotation));
       }
      }
      quiet=Mathf.Max(quiet,AnomalyDirector.Hush);noise=Mathf.Max(noise,AnomalyDirector.Noise);
     }
     if(n==60){
      var beacon=Read<Light>(anomalies,"clearingLight");
      if(beacon&&beacon.enabled)maxBeacon=Mathf.Max(maxBeacon,beacon.intensity);
     }
     if(!shot&&u>(n==51?.61f:n==47?.395f:n is 53 or 54?.442f:n==58?.532f:n==60?.634f:.49f)){shot=true;Frame("sinal-"+n);}
     if(!second&&u>(n==50?.61f:.72f)){second=true;Frame("depois-"+n);}
     if(n==48&&!stored&&u>.51f){
      stored=true;
      yield return K.P;yield return 4;
      Frame("visor");yield return 3;
      int framed=(int)negative.Invoke(null,new object[]{eye});
      Debug.Log($"RC14 visor={framed} ativo={PhotoArchive45.UsingCamera}");
      InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
      InputSystem.QueueStateEvent(mouse,new MouseState());yield return 5;
      yield return K.P;yield return 4;
     }
     yield return 1;
    }
    if(n==51){
     int changed=doors.Where((d,i)=>Quaternion.Angle(old[i],d.transform.localRotation)>12).Count();
     if(changed>0){
      moved=doors.Where((d,i)=>Quaternion.Angle(old[i],d.transform.localRotation)>12).First();
      opened=moved.transform.localRotation;
     }
     Debug.Log($"RC14 portas deslocadas={changed} inclinação={Mathf.DeltaAngle(0,frame.localEulerAngles.x):F1}");
    }
    if(n==58){
     var leaf58=house.GetComponentInChildren<HouseDoor91>();
     int i=Array.IndexOf(doors,leaf58);
     float rotation=Quaternion.Angle(old[i],leaf58.transform.localRotation);
     Debug.Log($"DH porta do corredor Δ={rotation:F2}");
     if(rotation>12){moved=leaf58;opened=leaf58.transform.localRotation;}
     Assert(rotation>12,"Abertura no corredor");
    }
    if(n==60){
     var beacon=Read<Light>(anomalies,"clearingLight");
     Debug.Log($"DH luz da clareira pico={maxBeacon:F2} ligada={beacon&&beacon.enabled}");
     Assert(maxBeacon>.1f&&!beacon.enabled,"Luz ancorada desligada após efeito");
    }
    bool recorded=AnomalyDirector.Recorded(n,0,Page());
    if(recorded){
     Assert(Pick(n,16,dark)!=n,"Não repetir "+n);
     Assert(AnomalyDirector.Lamp(eye.transform.position)>.99f,"Restaurar lamparina "+n);
    }
    Debug.Log(FormattableString.Invariant($"RC14 sinal={n} duração={entry.seconds:F1} anotado={recorded} silêncio={quiet:F2} interferência={noise:F2} efeito={peak:F6} saída={output:F6} retrato={Campaign163.GetInt("Colares.Retrato14")}"));
    if(Arg("-closed"))Debug.Log(FormattableString.Invariant($"CB sinal {n} ar={airLevel:F5} batida={tap:F5} pavio={minWick:F2} janela={maxLeaf:F1}"));
    if(recorded&&shot&&peak>0&&output>0&&output<1)successes++;
    Assert(!Read<Light>(anomalies,"spill").enabled&&Shader.GetGlobalVector("_ColaresShadow")==Vector4.zero&&
      Shader.GetGlobalVector("_ColaresWake")==Vector4.zero&&AnomalyDirector.Noise==0,"Limpeza "+n);
    yield return 6;
   }
   PointNight(0);yield return 20;
   for(int i=0;i<360&&Campaign163.Pending;i++)yield return 1;
   int photos=Campaign163.Photos().Count(p=>p.EndsWith("-signal48.png"));
   Debug.Log($"RC14 controles completos={successes} página={Page():X} fotos={photos} pendente={Campaign163.Pending}");
   Assert(successes==cards.Length&&photos==1&&!Campaign163.Pending&&(Page()&all)==all,"Quinze sinais regionais");
   Campaign163.Scan();
   typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);menu.SendMessage("Load");yield return 25;
   Assert(!Campaign163.Recovered(0)&&(Page()&all)==all,"Ler página");
   if(Arg("-dynamic")){
    Debug.Log($"DH reserva após a clareira={Campaign163.GetInt("Colares.Pulso.shock")}s");
    Assert(Campaign163.GetInt("Colares.Pulso.shock")>0,"A clareira mantém a pausa do trapiche");
   }
   Debug.Log($"RC14 disco página={Page():X} foto={Campaign163.Photos().Count()} ângulo={Mathf.DeltaAngle(0,frame.localEulerAngles.x):F1}");
   Assert(Mathf.Abs(Mathf.DeltaAngle(-26,frame.localEulerAngles.x))<.5f,"Inclinação persistente");
   if(moved){
    Assert(Quaternion.Angle(opened,moved.transform.localRotation)<1,"Ângulo da porta carregada");
    Debug.Log("RC14 porta preservada pelo checkpoint");
   }
   yield return K.Tab;yield return 6;
   var journal=Object.FindAnyObjectByType<Notebook107>();
   journal.SendMessage("Section",4);yield return 14;Frame("sinais");yield return 6;
   journal.SendMessage("Section",6);yield return 14;Frame("negativo");yield return 6;
   yield return K.Escape;yield return 6;
  }
 }
}
