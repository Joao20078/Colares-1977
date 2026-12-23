using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K=UnityEngine.InputSystem.Key;
using Object=UnityEngine.Object;
using static Colares.Controls159;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static bool Flag(FoundationPlayer actor,string key)=>(bool)typeof(FoundationPlayer).GetProperty(key,Hidden).GetValue(actor);
  static string Mode167()=>Read<object>(visitor,"lamp").ToString();
  static IEnumerator Pads167(){
   Time.captureDeltaTime=1f/30;
   var torch=Read<Light>(visitor,"torch");
   var camera=visitor.GetComponentInChildren<Camera>();
   var rest=Read<Vector3>(visitor,"viewRest");
   Accessibility(1,true);
   visitor.ReturnToArrival();yield return 8;
   foreach(var layout in new[]{"XInputController","DualShockGamepad"}){
    var device=(Gamepad)InputSystem.AddDevice(layout);
    void Send(GamepadState state)=>InputSystem.QueueStateEvent(device,state);
    void West()=>Send(new GamepadState().WithButton(GamepadButton.West));
    try{
     West();yield return 18;
     Verify(Mode167()=="Ready"&&!torch.enabled,"Equipar sem acender em "+layout);
     Send(default);yield return 6;
     West();yield return 2;Send(default);yield return 12;
     Verify(Mode167()=="Lit"&&torch.enabled,"Ligar em "+layout);
     Send(new GamepadState{leftStick=new Vector2(0,.83f)});yield return 12;
     Verify((camera.transform.localPosition-rest).sqrMagnitude<.000001f,"Movimento reduzido em "+layout);
     Send(default);yield return 3;
     West();yield return 18;Send(default);yield return 18;
     Verify(Mode167()=="Stored"&&!torch.enabled&&!Read<Transform>(visitor,"heldVisual").gameObject.activeSelf,"Guardar em "+layout);
    }finally{InputSystem.RemoveDevice(device);}
   }
   Accessibility(1,false);
  }

  static IEnumerator Restore167(Menu16 menu,string marker){
   string folder=Path.Combine(Path.GetDirectoryName(marker),Guid.ParseExact(File.ReadAllText(marker),"N").ToString("N"));
   Campaign163.TestRoot=folder;Campaign163.Scan();
   for(int slot=0;slot<3;slot++){
    if(slot>0)menu.SendMessage("Pause");
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,slot);
    menu.SendMessage("Load");yield return 28;
    string command=new[]{"Stored","Ready","Lit"}[slot];
    var held=Read<Transform>(visitor,"heldVisual");
    var light=Read<Light>(visitor,"torch");
    Debug.Log($"RC167 reaberto slot={slot+1} estado={Mode167()} luz={light.enabled} mão={held.gameObject.activeSelf}");
    Assert(!film.Playing&&Campaign163.Active==slot&&Mode167()==command&&light.enabled==(slot==2)&&held.gameObject.activeSelf==(slot!=0),"Restaurar "+command);
    Frame("slot-"+slot);yield return 4;
   }
   // Read a v2 save authored before the equipment extension if one exists in QA.
   string old=Path.Combine(Path.GetDirectoryName(marker),"editions165.txt");
   if(File.Exists(old)){
    string prior=Path.Combine(Path.GetDirectoryName(marker),Guid.ParseExact(File.ReadAllText(old),"N").ToString("N"),"groupA");
    string file=Path.Combine(prior,"campaign-1.json");
    if(File.Exists(file)&&!File.ReadAllText(file).Contains("flashlightEquipped")){
     menu.SendMessage("Pause");Campaign163.TestRoot=prior;Campaign163.Scan();
     typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
     var data=Campaign163.Slot(0);Assert(data!=null,"Arquivo da RC166");
     menu.SendMessage("Load");yield return 20;
     Assert(!film.Playing&&data.completed&&inv.Total==16&&Mode167()==(data.flashlight?"Lit":"Stored"),"Compatibilidade JSON antigo");
     Debug.Log("RC167 JSON anterior, 16 provas e estado "+Mode167());
    }
   }
  }
  static IEnumerator Slots167(Menu16 menu,string marker){
   Assert(Mode167()=="Stored"&&!torch.enabled,"Início limpo");
   for(int i=0;i<80&&Campaign163.Pending;i++)yield return 1;
   var first=Campaign163.Slot(0);
   Assert(first!=null&&!first.flashlight&&!first.flashlightEquipped&&first.nextFilm==1,"Checkpoint da chegada");
   string id=Path.GetFileName(Campaign163.Root);
   File.WriteAllText(marker,id);
   bool Safe()=>(bool)typeof(Menu16).GetMethod("Safe",Hidden).Invoke(menu,null);
   bool Write(int slot)=>(bool)typeof(Menu16).GetMethod("WriteSlot",Hidden).Invoke(menu,new object[]{slot,false});
   KeyPress(K.F);yield return 18;KeyPress();yield return 12;
   Assert(Mode167()=="Ready"&&!torch.enabled&&Safe(),"Equipar sem acender");
   // On first use the tutorial requests an autosave on the active slot.
   // Activate the light fixture before that checkpoint, then save Ready last.
   Assert(Write(2),"Reservar slot da lanterna");
   yield return K.F;yield return 10;
   Assert(Mode167()=="Lit"&&torch.enabled&&Write(2),"Acender em mão");
   yield return K.P;yield return 25;
   Assert(PhotoArchive45.UsingCamera&&Mode167()=="Lit"&&!torch.enabled&&!Safe(),"Fotografia sem lanterna flutuante");
   yield return K.Escape;yield return 24;
   Assert(torch.enabled,"Retomar após visor");
   yield return K.F;yield return 16;
   Assert(!torch.enabled&&Mode167()=="Ready"&&Read<Transform>(visitor,"heldVisual").gameObject.activeSelf,"Apagar sem guardar");
   if(Arg("-living175")){
    var mixer=Resources.Load<UnityEngine.Audio.AudioMixer>("Colares151");
    Assert(mixer,"Mixer Colares151");
    foreach(string bus in Enum.GetNames(typeof(AmbientSound130.Bus))){
     bool exposed=mixer.GetFloat(bus,out float level);
     Debug.Log($"RC175 mixer {bus} {level:F2} dB");
     Assert(exposed&&float.IsFinite(level)&&mixer.FindMatchingGroups(bus).Length>0,"Parâmetro de áudio "+bus);
    }
    Frame("em-maos");yield return 4;
    double start=Time.timeAsDouble;
    while(Time.timeAsDouble-start<10.2)yield return 4;
    bool lowered=!Read<Transform>(visitor,"heldVisual").gameObject.activeSelf;
    Debug.Log($"RC175 repouso={lowered} estado={Mode167()} luz={torch.enabled} espera={Time.timeAsDouble-start:F2}");
    Assert(lowered&&Mode167()=="Ready"&&!torch.enabled&&Safe(),"Repouso sem alterar o equipamento salvo");
    Frame("repouso");yield return 5;
   }
   Assert(Write(1),"Salvar apagada na mão");
   KeyPress(K.F);yield return 19;KeyPress();yield return 20;
   Assert(Mode167()=="Stored"&&!torch.enabled&&!Read<Transform>(visitor,"heldVisual").gameObject.activeSelf,"Guardar");
   Debug.Log("RC167 três estados de lanterna, troca de equipamento e bloqueio no visor");
   // New game must use a fresh root so it cannot overwrite the three fixtures.
   menu.SendMessage("Pause");Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));Campaign163.Scan();
   typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
   menu.SendMessage("NewGame");yield return 10;yield return K.Escape;yield return 28;
   Assert(!film.Playing&&Mode167()=="Stored"&&!torch.enabled,"Pular chegada sem herdar lanterna");
   Debug.Log("RC167 intro pulada, mãos livres");
  }

  static IEnumerator Walk167(Menu16 menu,Vector3 origin){
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   var help=Object.FindAnyObjectByType<Arrival159>();
   var c=visitor.GetComponent<CharacterController>();
   var lamp=Read<Transform>(visitor,"heldVisual");
   var box=Read<Transform>(visitor,"cameraVisual");
   double start=Time.timeAsDouble;
   void Pose(Vector3 p,Vector3 look){
    Position(p,look);c.enabled=true;Physics.SyncTransforms();
   }
   void Home()=>Pose(origin,origin+Vector3.up*1.54f+Vector3.forward*9);
   bool LessonVisible()=>Read<string>(help,"hint")?.Contains("Arrival.11")==true;
   void Stamp(string where)=>Debug.Log($"RC167 minutos {(Time.timeAsDouble-start)/60:F2} {where} posição={visitor.transform.position} dia={sky.Daylight:F2} provas={inv.Total}");
   Stamp("início");
   Assert(sky.Daylight>.96f&&!torch.enabled&&!LessonVisible(),"Abertura de dia");
   KeyPress(K.W);yield return 33;KeyPress();yield return 5;
   InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(146,0));yield return 4;
   Assert((Campaign163.GetInt("Colares.Arrival")&3)==3&&!LessonVisible(),"Movimento sem antecipar lanterna");
   Frame("rua");yield return 4;
   // Exercise the camera without the lamp, against a real closed panel.
   var door=Object.FindObjectsByType<HouseDoor91>().Where(d=>d.transform.Find("Door")).OrderBy(d=>(d.transform.position-new Vector3(-11,.8f,-47)).sqrMagnitude).First();
   var panel=door.transform.Find("Door").GetComponent<BoxCollider>();
   var center=panel.bounds.center;
   var delta=panel.transform.forward;
   for(int s=1;s>=-1;s-=2){
    Pose(center+delta*(.47f*s)-Vector3.up*.97f,center+Vector3.up*.63f);
    yield return 5;
    if(InteractionFocus120.Target()==door)break;
   }
   Assert(InteractionFocus120.Target()==door,"Visada junto à porta");
   float Gap(Transform root){
    var pos=panel.ClosestPoint(eye.transform.position);
    var normal=(eye.transform.position-pos).normalized;
    float nearest=float.PositiveInfinity;
    foreach(var mesh in root.GetComponentsInChildren<MeshFilter>()){
     if(!mesh.GetComponent<Renderer>().enabled)continue;
     foreach(var v in mesh.sharedMesh.vertices)nearest=Mathf.Min(nearest,Vector3.Dot(normal,mesh.transform.TransformPoint(v)-pos));
    }
    return nearest;
   }
   yield return K.P;yield return 23;
   float cameraGap=Gap(box);
   Debug.Log($"RC167 câmera na porta, folga={cameraGap:F3}m");
   Assert(float.IsFinite(cameraGap)&&cameraGap>=0,"Câmera na parede");
   Frame("camera-porta");yield return 4;
   yield return K.P;yield return 24;
   KeyPress(K.F);yield return 18;KeyPress();yield return 13;
   float clearance=Gap(lamp);
   Debug.Log($"RC167 lanterna apagada na porta, folga={clearance:F3}m");
   Assert(float.IsFinite(clearance)&&clearance>=0&&Mode167()=="Ready"&&!torch.enabled,"Lanterna na parede");
   Frame("lanterna-porta");yield return 4;
   KeyPress(K.F);yield return 16;KeyPress();yield return 18;
   yield return K.E;yield return 14;
   Assert(Read<bool>(door,"open"),"Abrir porta");
   // Inspect a pickup with the production movement controller and release it again.
   var hands=Object.FindAnyObjectByType<Interaction17>();
   bool picked=false;
   foreach(var p in Object.FindObjectsByType<InteractiveProp17>().Where(p=>p.kind==InteractiveProp17.Kind.Pickup&&p.GetComponent<Rigidbody>()).OrderBy(p=>(p.transform.position-origin).sqrMagnitude)){
    var col=p.GetComponent<Collider>();if(!col)continue;
    var pos=col.bounds.center;
    for(int j=0;j<12;j++){
     Pose(pos+Quaternion.Euler(0,30*j,0)*p.transform.forward*1.15f-Vector3.up*.67f,pos);
     yield return 3;
     if(InteractionFocus120.Target()!=p)continue;
     yield return K.E;yield return 1;
     if(Read<Rigidbody>(hands,"held")==null)continue;
     var palm=Read<Transform>(visitor,"reachVisual");
     var tip=palm.TransformPoint(Vector3.forward*.147f);
     float distance=Vector3.Distance(eye.transform.position,tip);
     Debug.Log($"RC167 alcance ao levantar {distance:F3}m, alvo {p.name}");
     Assert(palm.gameObject.activeInHierarchy&&distance<=.161f,"Profundidade do pulso");
     Frame("levantar");yield return 5;
     yield return K.E;yield return 3;
     picked=Read<Rigidbody>(hands,"held")==null;break;
    }
    if(picked)break;
   }
   Assert(picked,"Levantar e soltar caixa");
   Stamp("porta e caixa");
   if(Arg("-pickup167"))yield break;
   Home();yield return 8;
   // Keep the controller active. Move along the street with real input between
   // authored observation points. Input-sensitive sections run at normal frame steps.
   IEnumerator Observe(float until,int phase){
    Time.captureDeltaTime=.28f;
    int block=0;
    while(Time.timeAsDouble-start<until){
     if(film.Playing){yield return 2;continue;}
     float t=block++*.98f;
     if(block%4==1){
      InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(98*Mathf.Cos(t),4));yield return 1;
      if(!VillageDialogue10.Speaking){KeyPress(block%8==1?K.W:K.S);yield return 6;KeyPress();}
     }
     yield return 16;
     Assert(float.IsFinite(visitor.transform.position.sqrMagnitude)&&visitor.transform.position.y>-1.82f,"Piso na exploração");
     Assert(!torch.enabled||phase>=3,"Luz espontânea");
     if(phase<2)Assert(!LessonVisible(),"Tutorial antecipado");
    }
    Time.captureDeltaTime=1f/30;
   }
   var day=Observe(185,0);while(day.MoveNext())yield return day.Current;
   Stamp("vila");
   for(int pair=0;pair<2;pair++){
    for(int j=0;j<2;j++){
     int id=pair*2+j;
     var item=inv.Item(id);
     // A point visible from a disabled capsule can be inside a chair or a wall.
     // Try other approaches with the motor enabled. Only real interaction counts.
     int attempts=0;
     for(int angle=0;angle<36&&!inv.Has(id);angle++){
      var at=item.position+Quaternion.Euler(0,30*angle,0)*Vector3.forward*(angle<12?1.12f:angle<24?1.64f:.76f);
      c.enabled=false;
      if(!Physics.Raycast(at+Vector3.up*.2f,Vector3.down,out var hit,2.8f,~0,QueryTriggerInteraction.Ignore))continue;
      if(hit.point.y>item.position.y-.04f||hit.normal.y<.75f)continue;
      Pose(hit.point,item.position);yield return 8;
      attempts++;
      if(InteractionFocus120.Target()!=inv||inv.Aim(eye)!=id)continue;
      yield return K.E;yield return 5;
     }
     Debug.Log($"RC167 pista {id} por E={inv.Has(id)} posições={attempts} local={visitor.transform.position}");
     Assert(inv.Has(id),"Ler com E "+id);
    }
    for(int i=0;i<180&&!film.Playing;i++)yield return 1;
    Assert(film.ActiveSequence==pair+1,"Transição da tarde "+pair);
    Time.captureDeltaTime=.15f;
    for(int j=0;j<145&&film.Playing;j++)yield return 1;
    Home();Time.captureDeltaTime=1f/30;yield return 20;
    Assert(!film.Playing&&!torch.enabled&&Mode167()=="Stored","Filme não equipa a lanterna");
    if(pair==0){
     Stamp("tarde");
     Assert(sky.Evening&&!sky.Night&&!LessonVisible(),"Anoitecer sem dica precoce");
     Frame("tarde");yield return 4;
     var dusk=Observe(415,1);while(dusk.MoveNext())yield return dusk.Current;
    }
   }
   Stamp("noite");
   double nightStart=Time.timeAsDouble;
   void TraceNight(){
    Debug.Log($"RC167 luz alvo={InteractionFocus120.Target()} ocupado={InteractionFocus120.Blocked()} evento={StoryEvents1211.Active} oferecida={Read<bool>(help,"offeredAtNight")} dica={Read<object>(help,"current")} espera={Read<float>(help,"next")-Time.time:F1} lições={Campaign163.GetInt("Colares.Arrival")}");
   }
   TraceNight();
   for(int f=0;f<240&&!LessonVisible();f++){
    if(f==22){KeyPress(K.W);}
    if(f==46){KeyPress();TraceNight();}
    if(f%60==59)TraceNight();
    yield return 1;
   }
   KeyPress();
   Debug.Log($"RC167 espera pela dica após retorno à rua={(Time.timeAsDouble-nightStart):F2}s");
   Debug.Log($"RC167 dica à noite={LessonVisible()} noite={sky.Night} tempo={Time.timeAsDouble-start:F1}");
   Assert(sky.Night&&LessonVisible()&&!torch.enabled,"Tutorial de iluminação");
   Frame("dica");yield return 4;
   yield return K.F;yield return 28;
   Assert(torch.enabled&&!LessonVisible()&&torch.intensity>1,"Feixe e conclusão da dica");
   Frame("noite");yield return 4;
   var night=Observe(655,3);while(night.MoveNext())yield return night.Current;
   Stamp("rua à noite");
   yield return K.Tab;yield return 15;
   Assert(Notebook107.IsOpen,"Caderno na rua");yield return K.Escape;yield return 18;
   Assert(torch.enabled,"Retomar a lanterna ao fechar");
   var walk=Observe(900,3);while(walk.MoveNext())yield return walk.Current;
   Stamp("fim");
   Assert(Time.timeAsDouble-start>=900&&visitor.enabled&&inv.Total==4&&Mode167()=="Lit","15 minutos");
   Frame("quinze");yield return 4;
  }

  static IEnumerator Field167(Menu16 menu){
   Assert(ControlsSession,"Perfil de teste obrigatório");
   bool prior=Arg("-prior167");
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
   Campaign163.Scan();Lex.Select(0,true);
   PlayerPrefs.SetInt("Colares.FreeExploration",0);
   PlayerPrefs.SetFloat("Colares.CameraMotion",.35f);
   PlayerPrefs.SetInt("Colares.ToggleRun",0);
   Reload();
   Time.captureDeltaTime=1f/30;
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 14;
   string marker=Path.GetFullPath(Arg("-living175")?"QA/SlotTests/kit175.txt":"QA/SlotTests/kit167.txt");
   if(Arg("-resume167")){
    var restore=Restore167(menu,marker);
    while(restore.MoveNext())yield return restore.Current;
    yield break;
   }
   yield return K.Enter;yield return K.Enter;
   for(int i=0;i<90&&!film.Playing;i++)yield return 1;
   Assert(film.Playing&&film.ActiveSequence==0,"Introdução");
   Time.captureDeltaTime=.1f;
   for(int i=0;i<230&&film.Playing;i++)yield return 1;
   Assert(!film.Playing,"Fim da introdução");
   Time.captureDeltaTime=1f/30;yield return 28;
   eye=InteractionFocus120.View();torch=Read<Light>(visitor,"torch");
   var lamp=Read<Transform>(visitor,"heldVisual");
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   var motor=visitor.GetComponent<CharacterController>();
   var start=visitor.transform.position;var ahead=eye.transform.forward;
   void Pose(Vector3 pos,Vector3 point){
    Position(pos,point);motor.enabled=true;Physics.SyncTransforms();
   }
   void Dock()=>Pose(start,start+Vector3.up*1.6f+ahead*8);
   Debug.Log($"RC167 chegada posição={start} dia={sky.Daylight:F2} luz={torch.enabled} mão={lamp.gameObject.activeSelf} energia={visitor.Stamina}");
   if(Arg("-minutes167")||Arg("-pickup167")){var trial=Walk167(menu,start);while(trial.MoveNext())yield return trial.Current;yield break;}
   if(Arg("-linen175")){
    var linen=Linen175();while(linen.MoveNext())yield return linen.Current;
    yield break;
   }
   if(Arg("-kit167")){
    var test=Slots167(menu,marker);
    while(test.MoveNext())yield return test.Current;
    yield break;
   }
   if(!prior){
    var pools=GameObject.Find("RC101 Muddy roads/Rain puddles");
    var road=pools?pools.GetComponent<Renderer>().sharedMaterial:null;
    Debug.Log("RC167 reflexo da rua "+(road?road.shader.name:"ausente"));
    Assert(road&&road.shader.isSupported&&road.shader.name=="Colares/Varzea","Material da rua");
   }
   if(!prior)Assert(!torch.enabled&&!lamp.gameObject.activeSelf&&Mode167()=="Stored"&&!Flag(visitor,"StaminaVisible"),"Chegada livre");
   Frame("chegada");yield return 5;
   KeyPress(K.W);yield return 14;if(!prior)Assert(!Flag(visitor,"StaminaVisible"),"Sem barra ao andar");Frame("passos");yield return 4;
   KeyPress(K.W,K.LeftShift);yield return 20;if(!prior)Assert(Flag(visitor,"StaminaVisible"),"Barra ao correr");Frame("corrida");yield return 4;
   Debug.Log($"RC167 corrida posição={visitor.transform.position} energia={visitor.Stamina:F2}");
   KeyPress();yield return 39;if(!prior)Assert(Flag(visitor,"StaminaVisible"),"Barra na recuperação");Frame("folego");yield return 4;
   Dock();yield return 45;
   if(!prior)Assert(!Flag(visitor,"StaminaVisible")&&visitor.Stamina==1,"Recuperação completa");
   if(!torch.enabled)yield return K.F;
   yield return 25;Frame("lanterna");yield return 4;
   yield return K.P;yield return 25;Frame("camera");yield return 4;
   yield return K.Escape;yield return 23;
   var actor=Object.FindObjectsByType<VillageResident10>().First(r=>Objectives1201.ResidentIndex(r.residentName)==0);
   float speed=actor.speed;actor.speed=0;var place=actor.transform.position;
   Pose(place+sides[0].normalized*1.54f,place+Vector3.up*1.36f);
   yield return 5;yield return K.E;yield return 20;
   Debug.Log($"RC167 conversa={VillageDialogue10.Speaking==actor} luz={torch.enabled} mão={lamp.gameObject.activeSelf}");
   if(!prior)Assert(VillageDialogue10.Speaking==actor&&!lamp.gameObject.activeSelf&&!torch.enabled&&Mode167()=="Lit","Baixar em conversa");
   Frame("conversa");yield return 4;yield return K.Escape;actor.speed=speed;
   yield return 18;
   var reference=new Vector3(-11.42f,.84f,-46.97f);
   var door=Object.FindObjectsByType<HouseDoor91>().Where(d=>d.transform.Find("Door")).OrderBy(d=>(d.transform.Find("Door").GetComponent<BoxCollider>().bounds.center-reference).sqrMagnitude).First();
   var panel=door.transform.Find("Door").GetComponent<BoxCollider>();
   var center=panel.bounds.center;
   for(int i=0;i<4;i++){
    Pose(center+Quaternion.Euler(0,i*90,0)*panel.transform.forward*1.45f-Vector3.up*.97f,center);
    yield return 4;
    if(InteractionFocus120.Target()==door)break;
   }
   Debug.Log($"RC167 porta={InteractionFocus120.Target()==door} posição={visitor.transform.position}");
   yield return 18;Frame("soleira");yield return 4;
   yield return K.E;yield return 1;Frame("porta");yield return 16;
   Debug.Log($"RC167 aberta={Read<bool>(door,"open")}");
   var first=inv.Item(0);
   Assert(Inspect(first,inv),"Localizar o documento");motor.enabled=true;
   yield return 10;
   var delta=first.position-eye.transform.position;
   Physics.Raycast(eye.transform.position,delta.normalized,out var cover,delta.magnitude-.025f,~0,QueryTriggerInteraction.Ignore);
   Debug.Log($"RC167 foco carta={InteractionFocus120.Target()} id={inv.Aim(eye)} ponto={first.position} olho={eye.transform.position} mira={Vector3.Dot(eye.transform.forward,delta.normalized)} obstáculo={cover.collider} dist={delta.magnitude}");
   Frame("carta");yield return 3;
   yield return K.E;yield return 1;Frame("coleta");yield return 24;
   if(!prior)Assert(inv.Has(0),"Carta com o controlador ligado");
   Debug.Log($"RC167 carta={inv.Has(0)} posição={visitor.transform.position}");
   Dock();yield return 10;
   Debug.Log("RC167 percurso da chegada");
  }
 }
}
