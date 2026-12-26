
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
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
