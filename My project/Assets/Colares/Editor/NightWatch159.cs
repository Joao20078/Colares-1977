using UnityEngine.InputSystem;
using System.Reflection;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static readonly (string name,Vector3 at,Vector3 look)[] stops={
   ("rua",new(2.45f,1.67f,-58.6f),new(8,1.89f,-48)),
   ("varanda",new(3.3f,1.65f,-57),new(8,3.25f,-49)),
   ("cais",new(-52,2.12f,-32),new(-65,1.15f,-34)),
   ("rio",new(-64,2.06f,-32),new(-91,6,-16)),
   ("mata",new(31,1.72f,0),new(47,2.45f,0)),
   ("ponte",new(183.5f,1.68f,7.5f),new(195,1.42f,8)),
   ("lanterna",new(31,1.72f,0),new(47,1.09f,0)),
   ("capela",new(0,1.65f,158),new(.3f,3.8f,183)),
   ("casa",Vector3.zero,Vector3.zero)
  };
  static Light torch;
  static Camera eye;
  static AnomalyDirector anomalies;
  static void NightSetup(){
   var settings=Object.Instantiate(InputSystem.settings);
   settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
   settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
   InputSystem.settings=settings;
   keyboard=InputSystem.AddDevice<Keyboard>();keyboard.MakeCurrent();
   inv.RestoreMask(15);
   typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,0f);
   typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden).SetValue(weather,.12f);
   weather.intensity=.12f;
   var house=homes.Find("Casa 1");
   stops[8]=("casa",house.TransformPoint(.05f,2.31f,-1.65f),house.TransformPoint(1.5f,1.81f,.98f));
   visitor=Object.FindAnyObjectByType<FoundationPlayer>();
   eye=InteractionFocus120.View();
   torch=(Light)typeof(FoundationPlayer).GetField("torch",Hidden).GetValue(visitor);
   anomalies=Object.FindAnyObjectByType<AnomalyDirector>();
   typeof(AnomalyDirector).GetField("seen",Hidden).SetValue(anomalies,-1);
   Assert(eye&&torch&&weather&&anomalies,"Cena de teste da noite");
   Debug.Log($"RC159 Nightfall céu={RenderSettings.skybox?.shader.name} luz={weather.moon?.name} neblina={RenderSettings.fog}");
   Time.timeScale=3;
  }
  static void PointNight(int index){
   var shot=stops[index];
   var body=visitor.GetComponent<CharacterController>();
   body.enabled=false;
   visitor.transform.position=shot.at-Vector3.up*1.52f;
   var rot=Quaternion.LookRotation(shot.look-shot.at);
   visitor.transform.rotation=Quaternion.Euler(0,rot.eulerAngles.y,0);
   typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,rot.eulerAngles.x));
   typeof(FoundationPlayer).GetField("vertical",Hidden).SetValue(visitor,0f);
   body.enabled=true;
   torch.enabled=false;
   Physics.SyncTransforms();
  }
  static void NightPhoto(int index,string label=null){
   var shot=stops[index];
   if(index==6)Shot("lanterna",eye.transform.position,eye.transform.position+eye.transform.forward,57);
   else Shot(label??shot.name,shot.at,shot.look,57);
   Debug.Log($"RC159 {label??shot.name} interior={weather.indoors} luz={torch.enabled} potência={torch.intensity:F2} olho={eye.transform.position}");
  }
  static readonly int[] places={3,4,0,8};
  static readonly string[] stories={"mare","passos","fio","frestas"};
  static int played,visible,offered,stopped;
  static int memories;
  static float retreatMax;
  static void CheckMemory(int id){
   var reply=typeof(VillageDialogue10).GetMethod("LastSound",BindingFlags.Static|BindingFlags.NonPublic);
   var lines=new System.Collections.Generic.HashSet<string>();
   for(int i=0;i<actors.Length;i++){
    if(actors[i].RecentSignal!=id)continue;
    var text=(string)reply.Invoke(null,new object[]{actors[i],i});
    if(!string.IsNullOrWhiteSpace(text))lines.Add(text);
   }
   if(lines.Count>0)memories|=1<<(id-28);
   Debug.Log($"RC159 comentários locais {id} distintos={lines.Count}");
  }
  static void CheckAccessibility(){
   var flag=typeof(AmbientSound130).GetProperty("ReduceFlashes");
   var paint=Director.GetMethod("Paint",Hidden);
   bool prior=AmbientSound130.ReduceFlashes;
   try{
    float Power(bool reduce){
     flag.SetValue(null,reduce);paint.Invoke(anomalies,new object[]{.5f});
     return Shader.GetGlobalVector("_NightShaft").w;
    }
    float full=Power(false),soft=Power(true);
    Debug.Log($"RC159 intensidade do facho normal={full:F3} reduzido={soft:F3}");
    Assert(soft>0&&soft<.4f*full,"Redução de clarões");
   }finally{flag.SetValue(null,prior);paint.Invoke(anomalies,new object[]{.5f});}
  }
  static AudioSource[] sounds;
  static float highest,lowest=1,signaturePeak;
  static int resonances;
  static readonly string[] timbres={"Corrente","Copa","Fio","Veneziana"};
  static readonly System.Type Director=typeof(AnomalyDirector);
  static void Probe(int id){
   var locate=Director.GetMethod("Locate",BindingFlags.Static|BindingFlags.NonPublic);
   var place=(AnomalyDirector.Area)locate.Invoke(null,new object[]{eye.transform.position});
   var choose=Director.GetMethod("Choose",Hidden);
   Director.GetField("eye",Hidden).SetValue(anomalies,eye);
   int Pick(int count,float darkness)=>(int)choose.Invoke(anomalies,new object[]{place,count,darkness,.12f});
   var saved=Random.state;
   for(int n=0;n<64;n++){
    Assert(Pick(16,0)<28&&Pick(3,1)<28,"Evento antes do anoitecer ou sem progresso");
    if(Pick(4,1)==id)offered|=1<<(id-28);
   }
   Random.state=saved;
   Debug.Log($"RC159 sorteio {id} setor={place} elegíveis={offered:X}");
   Director.GetMethod("Begin",Hidden).Invoke(anomalies,new object[]{id,eye});
  }
  static void Encounter(int segment,int tick){
   int id=28+segment,station=places[segment];
   var entry=AnomalyDirector.Catalog[id];
   if(tick==0){
    PointNight(station);
    Time.timeScale=3;
    if(segment==0)sounds=Object.FindObjectsByType<AudioSource>();
   }
   if(tick<16)return;
   if(tick==16){Probe(id);signaturePeak=highest=0;lowest=1;}
   int age=tick-16;
   if(age<38){
    foreach(var s in sounds){
     if(s&&s.name=="Ressonância do sinal"&&s.isPlaying&&s.clip&&s.clip.name==timbres[segment]&&
        s.spatialBlend==1&&s.outputAudioMixerGroup.name=="Fenomenos"&&s.timeSamples>0){
      signaturePeak=Mathf.Max(signaturePeak,Maximum(s));
      if(signaturePeak>.00001f)resonances|=1<<segment;
     }
     if(s&&s.isPlaying&&s.spatialBlend>.9f&&s.clip&&s.clip.name==entry.sound.ToString()&&s.timeSamples>0){
      highest=Mathf.Max(highest,Maximum(s));if(highest>0)played|=1<<segment;
     }
    }
   }
   if(AnomalyDirector.Active)lowest=Mathf.Min(lowest,Phenomena12.Wildlife);
   if(age==Mathf.RoundToInt(entry.seconds*4)){
    Assert(AnomalyDirector.Current==id&&AnomalyDirector.Hush>.7f,"Envolvente "+id);
    var spill=(Light)Director.GetField("spill",Hidden).GetValue(anomalies);
    Assert(spill.enabled&&spill.intensity>.1f,"Iluminação do cenário");
    if(id==31)Assert(spill.type==LightType.Spot&&spill.cookie,"Projeção da janela");
    else Assert(Shader.GetGlobalVector("_NightShaft").w>0,"Facho "+id);
    NightPhoto(station,stories[segment]);
    if(id==28)CheckAccessibility();
   }
   if(id==29){
    if(tick==73||tick==93)KeyPress(Controls159.Binding(Cmd.Torch));
    if(tick==75||tick==95)KeyPress();
    retreatMax=Mathf.Max(retreatMax,AnomalyDirector.Avoidance);
    if(tick==84)NightPhoto(4,"recuo");
   }
   if(AnomalyDirector.Current==id&&(bool)Director.GetField("observed",Hidden).GetValue(anomalies))visible|=1<<segment;
   if(tick==178){
    Assert(!AnomalyDirector.Active&&Shader.GetGlobalVector("_NightShaft").w==0&&Shader.GetGlobalVector("_ColaresWake").w==0&&
      Shader.GetGlobalVector("_ColaresGlimmer").w==0&&AnomalyDirector.Hush==0,"Limpeza de efeito");
    Assert(lowest<.15f,"Silêncio da mata");
    CheckMemory(id);
    stopped|=1<<segment;
    Debug.Log($"RC159 evento={id} sinal={highest:F6} {timbres[segment]}={signaturePeak:F6} fauna={lowest:F2} sons={played:X} observado={visible:X} fim={stopped:X}");
    if(segment==3){
     Debug.Log($"RC159 recuo={retreatMax:F2} lembranças={memories:X}");
     Assert(retreatMax>.45f&&AnomalyDirector.Avoidance==0,"Resposta à lanterna");
     Assert(memories==15,"Reações próximas");
     Assert(resonances==15,"Ressonância posicional");
     Assert(played==15&&offered==15&&visible==15&&stopped==15,"Noite incompleta");
     Assert(inv.Total==4,"Investigação alterada");
     // Leave the room mid-event and check for lingering slats, noise and light.
     Director.GetMethod("Begin",Hidden).Invoke(anomalies,new object[]{31,eye});
     PointNight(0);
    }
   }
  }
  static void NightWatch(){
   if(step==1){
    NightSetup();
    if(Arg("-tideStates"))CheckTideStates();
   }
   const int frames=32;
   if(Arg("-squall")){
    if(step==1){
     weather.intensity=.76f;
     typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden).SetValue(weather,.76f);
     PointNight(3);
    }
    if(step==40){
     float rain=Shader.GetGlobalVector("_ColaresNight").y;
     Assert(!weather.indoors&&rain>.65f&&Shader.GetGlobalFloat("_ColaresWind")>.4f,"Chuva no cais");
     NightPhoto(3,"aguaceiro");
     PointNight(4);
    }
    if(step==76){NightPhoto(4,"vento");PointNight(8);}
    if(step==118){
     Assert(weather.indoors&&weather.rain&&weather.rain.particleCount==0,"Chuva dentro da sala");
     Debug.Log("RC159 chuva fora e abrigo dentro da casa OK");
     End(0);
    }
    return;
   }
   int index=(step-1)/frames;
   if(index<stops.Length){
    if((step-1)%frames==0)PointNight(index);
    if(index==6&&(step-1)%frames==3)KeyPress(Controls159.Binding(Cmd.Torch));
    if(index==6&&(step-1)%frames==5)KeyPress();
    if(step%frames==0){
     NightPhoto(index);
     if(index==6)Assert(torch.enabled&&torch.intensity>1,"Lanterna pela tecla "+Controls159.Label(Cmd.Torch));
    }
    return;
   }
   if(Arg("-priorNight")){End(0);return;}
   int t=step-1-frames*stops.Length;
   if(t<4*179)Encounter(t/179,t%179);
   if(t==4*179+20){
    var spill=(Light)Director.GetField("spill",Hidden).GetValue(anomalies);
    Assert(!weather.indoors&&!AnomalyDirector.Active&&!spill.enabled&&!spill.cookie&&AnomalyDirector.Noise==0,"Saída da casa");
    Debug.Log("RC159 saída da casa interrompeu a projeção");
    End(0);
   }
  }
 }
}
