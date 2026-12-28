using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K=UnityEngine.InputSystem.Key;
using static Colares.Controls159;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static string BetaFolder=>"QA/Screenshots/Beta177/"+(Arg("-retake177")?"Retomada":Arg("-profile177")?"Perfil":Arg("-reload168")?"Reabertura":Arg("-backup168")?"Backup":Arg("-detour168")?"Desvio":Arg("-final177")?"Verificacao":Arg("-campaign168")?"Campanha":Arg("-ui176")?"Interface":Arg("-lanes172")?"Atalhos":Arg("-world172")?"Caminhos":Arg("-chapel171")?"Capela":Arg("-polish170")?"Pistas":"Revisao")+"/";
  static void Frame(string id){
   string path="QA/Screenshots/Controls/"+(Arg("-controlsBefore")?"Before/":"After/");
   if(Arg("-immersion"))path=FilmFolder;
   if(Arg("-slots163")||Arg("-open163"))path="QA/Screenshots/Checkpoints/";
   if(Arg("-coast165")||Arg("-tour165"))path="QA/Screenshots/Diretor/"+(Arg("-prior165")?"Before/":"After/");
   if(Arg("-campaign168"))path="QA/Screenshots/Experiencia/"+(Arg("-prior168")?"Before/":Arg("-detour168")?"Desvio/":"After/");
   if(Arg("-field167"))path="QA/Screenshots/PrimeiraPessoa/"+(Arg("-prior167")?"Before/":"After/");
   if(Arg("-finish166")||id=="epilogo"&&!Arg("-campaign168"))path="QA/Screenshots/Acabamento/"+(Arg("-prior166")?"Before/":"After/");
   if(Arg("-story164"))path="QA/Screenshots/Relato/"+(Arg("-houses164")?"Casas/":Arg("-tide164")?"Mare/":"After/");
   if(Arg("-atlas"))path="QA/Screenshots/Global/After/";
   if(Arg("-tide"))path="QA/Screenshots/TerceiroToque/After/";
   if(Arg("-correct169"))path="QA/Screenshots/Corretiva169/"+(Arg("-prior169")?"Before/":"After/");
   if(Arg("-world172"))path="QA/Screenshots/WorldConsistency/"+(Arg("-old172")?"Before/":"After/");
   if(Arg("-chapel171"))path="QA/Screenshots/BeyondTheChapel/"+(Arg("-old171")?"Before/":"After/");
   if(Arg("-polish170"))path="QA/Screenshots/BetaPolish02/"+(Arg("-old170")?"Before/":"After/");
   if(Arg("-verify172"))path="QA/Screenshots/WorldConsistency/Records/";
   if(Arg("-horror173"))path="QA/Screenshots/GameplayHorror/"+(Arg("-before173")?"Before/":Arg("-reload168")?"Reload/":Arg("-world172")?"Map/":Arg("-chapel171")?"Chapel/":Arg("-detour168")?"Detour/":"After/");
   if(Arg("-director174"))path="QA/Screenshots/CampaignDirector/"+(Arg("-before174")?"Before/":Arg("-reload168")?"Reload/":Arg("-legacy174")?"Legacy/":Arg("-backup168")?"Backup/":Arg("-detour168")?"Detour/":"After/");
   if(Arg("-living175"))path="QA/Screenshots/LivingWorld/"+(Arg("-linen175")?"Linen/":Arg("-field167")?"Equipment/":Arg("-studies175")?"Studies/":Arg("-before175")?"Before/":Arg("-reload168")?"Reload/":Arg("-campaign168")?"Campaign/":Arg("-chapel171")?"North/":Arg("-world172")?"Map/":Arg("-probe175")?"Probe/":"After/");
   if(Arg("-ui176"))path=InterfaceFolder;
   if(Arg("-uiCampaign176"))path="QA/Screenshots/Remastered/Story/";
   if(Arg("-beta177"))path=BetaFolder;
   if(Arg("-route178"))path="QA/Screenshots/FirstImpression/Campaign/";
   if(Arg("-first178"))path="QA/Screenshots/FirstImpression/"+(Arg("-before178")?"Before/":"After/");
   if(Arg("-walk178"))path="QA/Screenshots/FirstImpression/Walk/";
   if(Arg("-story181"))path="QA/Screenshots/Story181/"+(Arg("-detour168")?"Desvio/":"Campanha/");
   if(Arg("-polish182"))path="QA/Screenshots/Polish182/"+(Arg("-first178")?"Fotos/":"Campanha/");
   if(Arg("-mystery180"))path="QA/Screenshots/Mystery180/";
   if(Arg("-world183"))path="QA/Screenshots/World183/"+(Arg("-prior183")?"Antes/":Arg("-walk183")?"Caminhos/":"Depois/");
   if(Arg("-stability184"))path="QA/Screenshots/Stability184/"+(Arg("-door179")?(Arg("-base184")?"Antes":"Depois"):
    Arg("-reload168")?"Retomada":Arg("-backup168")?"Backup":Arg("-campaign168")?"Campanha":Arg("-atlas")?"Idiomas":Arg("-ui176")?"Opcoes":"Slots")+"/";
   if(Arg("-release185"))path="QA/Screenshots/Release185/"+(Arg("-world183")?"Mundo":Arg("-ui176")?"Menus":
    Arg("-slots163")||Arg("-open163")?"Slots":Arg("-first178")?"Chegada":Arg("-reload168")?"Retorno":"Campanha")+"/";
   if(Arg("-desk15"))path="QA/Screenshots/Desk15/"+(Arg("-reload168")?"Retorno/":Arg("-variety13")?"Campo/":"Acervo/");
   if(Arg("-lang15"))path="QA/Screenshots/Desk15/Idiomas/";
   if(Arg("-regional14"))path="QA/Screenshots/Regional14/";
   if(Arg("-dynamic"))path="QA/Screenshots/HorrorDirector/"+(Arg("-pulse14")?"Pulso":Arg("-regional14")?(Arg("-reload168")?"Reinicio":"Sinais"):Arg("-comfortDH")?"Opcoes":Arg("-alternativa21")?"Desvio":Arg("-reload168")?"Volta":"Historia")+"/";
   else if(Arg("-closed"))path="QA/Screenshots/ClosedBeta/"+(Arg("-baselineCB")?"Antes":Arg("-viewsCB")?"Depois":Arg("-ghostCB")?"Sinais":Arg("-reload168")?"Volta":Arg("-alternativa21")?"Desvio":"Historia")+"/";
   else if(Arg("-flow21"))path="QA/Screenshots/RC21/"+(Arg("-fala21")?"Conversa":Arg("-door179")?"Cais":Arg("-ui176")?"Interface":Arg("-atlas18")?"Idiomas":Arg("-anterior21")?"Anterior":Arg("-backup168")?"Reserva":Arg("-reload168")?"Volta":Arg("-alternativa21")?"Alternativa":"Rota")+"/";
   else if(Arg("-rc2"))path="QA/Screenshots/RC2/"+(Arg("-door179")?"Acesso":Arg("-ui176")?"Opcoes":Arg("-atlas18")?"Idiomas":Arg("-backup168")?"Reserva":Arg("-reload168")?"Retorno":Arg("-regional14")?"Sinais":Arg("-vila16")?"Vila":Arg("-variety13")?"Campo":"Historia")+"/";
   else if(Arg("-finish18"))path="QA/Screenshots/RC18/"+(Arg("-door179")?(Arg("-prior18")?"Antes":"Depois"):Arg("-ui176")?"Opcoes":Arg("-backup168")?"Reserva":Arg("-legacy18")?"Anterior":Arg("-reload168")?"Retorno":Arg("-atlas18")?"Legendas":"Campanha")+"/";
   else if(Arg("-print17"))path="QA/Screenshots/RC17/"+(Arg("-backup168")?(Arg("-renew17")?"Retomada":Arg("-skip17")?"Pulo":Arg("-old17")?"SemAcordo":"Revisao"):Arg("-old17")?"Anterior":Arg("-variety13")?"Reserva":"Comunidade")+(Arg("-reload168")?"Salvo/":"/");
   if(Arg("-vila16"))path="QA/Screenshots/Vila16/"+(Arg("-passo16")?(Arg("-limpo16")?"Acesso":"Folhas"):Arg("-antes16")?"Antes":Arg("-alt16")?"Outras":Arg("-reload168")?"Retorno":"Depois")+"/";
   if(Arg("-noite"))path="QA/Screenshots/Narrativa/"+(Arg("-alternativa21")?"Desvio":Arg("-reload168")?"Volta":"Historia")+"/";
   if(Arg("-depoimentos"))path="QA/Screenshots/Narrativa/Relatos/";
   if(Arg("-filme35"))path="QA/Screenshots/Negativos/"+(Arg("-antes35")?"Antes":Arg("-negativo")?"Estudo":Arg("-alternativa21")?"Papel":Arg("-reload168")?"Retorno":"Cais")+"/";
   if(Arg("-reentrada35"))path="QA/Screenshots/Negativos/Reentrada/";
   Directory.CreateDirectory(path);
   Debug.Log($"RC159 captura {id} {Screen.width}x{Screen.height}");
   ScreenCapture.CaptureScreenshot(path+id+".png");
  }
  static void ControlsCheck(){
   Assert(Application.productName=="ControlsQA159","Somente em projeto de teste com preferências separadas");
   Application.runInBackground=true;
   if(Arg("-controls")){RunKeys();return;}
   var menu=Object.FindAnyObjectByType<Menu16>();
   step++;
   if(step==20)Frame("01-menu");
   if(step==30){typeof(Menu16).GetField("page",Hidden).SetValue(menu,3);typeof(Menu16).GetField("tab",Hidden).SetValue(menu,2);}
   if(step==60)Frame("02-ajustes");
   if(step==74)Setup();
   if(step==95)Frame("03-cais");
   if(step==110)End(0);
  }
  static IEnumerator route;
  static int wait,release,fails;
  static Mouse mouse;
  static void RunKeys(){
   if(monitorHorror)WatchHorror();
   if(wait>0){
    if(--release==0)KeyPress();
    wait--;return;
   }
   route??=Arg("-tide")?TideWalk():Walkthrough();
   if(!route.MoveNext()){if(monitorHorror)ReportHorror();End(fails>0?1:0);return;}
   if(route.Current is K key){
    KeyPress(key);release=2;wait=4;
   }else wait=(int)route.Current;
  }
  static T Read<T>(object obj,string member)=>(T)obj.GetType().GetField(member,Hidden).GetValue(obj);
  static void Verify(bool ok,string text){
   if(!ok)fails++;
   Debug.Log("RC159 "+(ok?"OK ":"FALHOU ")+text);
  }
  static void Position(Vector3 foot,Vector3 point){
   var c=visitor.GetComponent<CharacterController>();c.enabled=false;
   visitor.transform.position=foot;
   visitor.transform.LookAt(new Vector3(point.x,foot.y,point.z));
   eye.transform.LookAt(point);
   typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x));
   Physics.SyncTransforms();
  }
  static bool Inspect(Transform item,Component expected){
   var p=item.position;
   for(int i=0;i<24;i++){
    var at=p+Quaternion.Euler(0,i*15,0)*Vector3.forward*1.12f;
    if(!Physics.Raycast(at+Vector3.up*.2f,Vector3.down,out var hit,2.8f,~0,QueryTriggerInteraction.Ignore))continue;
    if(hit.point.y>p.y-.04f||hit.normal.y<.75f)continue;
    Position(hit.point,p);
    if(expected==inv&&inv.Aim(eye)>=0)return true;
    if(Physics.Raycast(eye.transform.position,eye.transform.forward,out var h,3,~0,QueryTriggerInteraction.Ignore)&&h.transform.IsChildOf(item))return true;
   }
   return false;
  }
  static InputSettings settingsBeforeWalk;
  static InputSettings.BackgroundBehavior previousBackground;
  static InputSettings.EditorInputBehaviorInPlayMode previousRouting;
  static void RestoreWalkInput(){
   if(!settingsBeforeWalk)return;
   settingsBeforeWalk.backgroundBehavior=previousBackground;
   settingsBeforeWalk.editorInputBehaviorInPlayMode=previousRouting;
   settingsBeforeWalk=null;
  }
  static IEnumerator Walkthrough(){
   Application.runInBackground=true;
   var menu=Object.FindAnyObjectByType<Menu16>();
   // Replacing the package's temporary settings destroys the instance the
   // editor restores between rounds. Override only the two routing options.
   var settings=settingsBeforeWalk=InputSystem.settings;
   previousBackground=settings.backgroundBehavior;
   previousRouting=settings.editorInputBehaviorInPlayMode;
   settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
   settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
   keyboard=InputSystem.AddDevice<Keyboard>();keyboard.MakeCurrent();
   mouse=InputSystem.AddDevice<Mouse>();mouse.MakeCurrent();
   PlayerPrefs.DeleteKey("Colares.Progress");
   Controls159.Reset();Arrival159.Restart();Accessibility(1,false);
   typeof(Menu16).GetProperty("FreeExploration").SetValue(null,false);
   film=Object.FindAnyObjectByType<Cinematic15>();
   inv=Object.FindAnyObjectByType<Investigation11>();
   visitor=Object.FindAnyObjectByType<FoundationPlayer>();
   int pairs=0;
   for(int i=0;i<Editable;i++)for(int j=0;j<(int)Cmd.Shutter;j++){
    Assert(Available((Cmd)i,Binding((Cmd)j))==(i==j),"Conflito "+i+"/"+j);
    if(i!=j)pairs++;
   }
   Debug.Log("RC159 conflitos rejeitados "+pairs);
   if(Arg("-world172")){
    var crossing=Crossing172(menu);while(crossing.MoveNext())yield return crossing.Current;
    yield break;
   }
   if(Arg("-chapel171")){
    var north=Chapel171(menu);while(north.MoveNext())yield return north.Current;
    yield break;
   }
   if(Arg("-polish170")){
    var polish=Polish170(menu);while(polish.MoveNext())yield return polish.Current;
    yield break;
   }
   if(Arg("-correct169")){
    var checks=Check169(menu);while(checks.MoveNext())yield return checks.Current;
    yield break;
   }
   if(Arg("-campaign168")){
    FullHd178();
    if(Arg("-route178"))yield return 12;
    var run=Report168(menu);
    while(run.MoveNext())yield return run.Current;
    yield break;
   }
   if(Arg("-coast165")||Arg("-tour165")){
    var trial=Horizon165(menu);
    while(trial.MoveNext())yield return trial.Current;
    yield break;
   }
   if(Arg("-field167")){
    var fieldRun=Field167(menu);
    while(fieldRun.MoveNext())yield return fieldRun.Current;
    yield break;
   }
   if(Arg("-finish166")){
    var reel=Finish166(menu);
    while(reel.MoveNext())yield return reel.Current;
    yield break;
   }
   if(Arg("-story164")){
    var story=Story164(menu);
    while(story.MoveNext())yield return story.Current;
    yield break;
   }
   if(Arg("-slots163")||Arg("-open163")){
    var check=Slots163(menu,Arg("-open163"));
    while(check.MoveNext())yield return check.Current;
    yield break;
   }
   if(Arg("-ui176")){
    var ui=Interface176(menu);while(ui.MoveNext())yield return ui.Current;
    yield break;
   }
   if(Arg("-atlas")){
    var trial=International(menu);
    while(trial.MoveNext())yield return trial.Current;
    yield break;
   }
   // Skip studio card in legacy test routes.
   Lex.Select(0,true);
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 21;Frame("01-menu");
   yield return K.DownArrow;yield return K.DownArrow;yield return K.Enter;yield return 15;
   Verify(Read<int>(menu,"page")==3,"Configurações por setas e Enter");
   typeof(Menu16).GetField("tab",Hidden).SetValue(menu,2);
   yield return 8;Frame("02-ajustes");yield return 4;
   yield return K.Escape;yield return 3;
   yield return K.UpArrow;yield return K.UpArrow;yield return K.Enter;
   yield return K.Enter;
   if(Read<int>(menu,"confirmation")!=0){yield return K.LeftArrow;yield return K.Enter;}
   for(int i=0;i<60&&!film.Playing;i++)yield return 3;
   Assert(film.Playing&&inv.Total==0,"Nova investigação e introdução");
   if(Arg("-immersion")){
    var tour=Immersion();
    while(tour.MoveNext())yield return tour.Current;
    yield break;
   }
   yield return 25;yield return K.Space;yield return 6;
   Verify(!Read<bool>(film,"prologue"),"Avançar introdução");
   yield return K.Escape;yield return 13;
   eye=InteractionFocus120.View();
   torch=Read<Light>(visitor,"torch");
   Assert(eye&&torch&&Time.timeScale>0&&!film.Playing,"Chegada");
   Debug.Log($"RC159 Chegada olho={eye.transform.position} cursor={Cursor.lockState} bloqueio={InteractionFocus120.Blocked()}");
   Frame("03-chegada");yield return 4;
   var startPos=visitor.transform.position;
   KeyPress(K.W,K.LeftShift);yield return 22;KeyPress();yield return 34;
   Verify((visitor.transform.position-startPos).magnitude>.68f&&Read<float>(visitor,"stamina")<1,"Andar e correr");
   Frame("04-olhar");yield return 4;
   InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(124,0));yield return 4;
   Verify((Campaign163.GetInt("Colares.Arrival")&3)==3,"Movimento e mouse");
   foreach(var k in new[]{K.A,K.S,K.D}){
    Vector3 origin=visitor.transform.position;
    yield return k;yield return 6;
    Verify((origin-visitor.transform.position).sqrMagnitude>.0001f,"Movimento "+k);
   }
   yield return K.Escape;yield return 16;
   Frame("05-pausa");yield return 4;
   yield return K.UpArrow;yield return K.UpArrow;yield return K.UpArrow;yield return K.Enter;yield return 8;
   Assert(Read<int>(menu,"page")==5,"Página de comandos a partir da pausa");
   Frame("06-comandos");yield return 4;
   for(int i=0;i<Editable;i++){
    var cmd=(Cmd)i;
    K test=i%2==0?K.Digit1:K.Q;
    Controls159.Begin(cmd);yield return 2;yield return test;
    Assert(Listening<0&&Binding(cmd)==test,"Remapear "+cmd);
    Controls159.Reset();yield return 2;
   }
   Debug.Log("RC159 remapeamentos aceitos e restaurados "+Editable);
   for(int i=0;i<5;i++)yield return K.DownArrow;
   yield return K.Enter;yield return K.F;
   Verify(Listening==(int)Cmd.Use&&Binding(Cmd.Use)==K.E&&Feedback.Contains("uso"),"Recusar F em Interagir");
   Frame("07-conflito");yield return 4;
   yield return K.Q;
   Verify(Listening<0&&Binding(Cmd.Use)==K.Q&&Label(Cmd.Use)=="Q","Vincular Q");
   yield return K.Enter;yield return K.Escape;
   Verify(Listening<0&&Read<int>(menu,"page")==5,"Cancelar captura sem sair da página");
   yield return K.Escape; // back to Controls, third row
   yield return K.Tab;yield return K.Tab; // Accessibility
   yield return K.DownArrow;yield return K.RightArrow;yield return K.RightArrow;
   yield return K.DownArrow;yield return K.Enter;
   yield return K.Tab;yield return K.Tab;yield return K.Tab;yield return K.Tab;yield return K.Tab;
   for(int i=0;i<3;i++)yield return K.DownArrow;
   yield return K.Enter;
   for(int i=0;i<3;i++)yield return K.DownArrow;
   yield return K.Enter;
   Verify(!Arrival159.Hints,"Desativar dicas pelo menu");
   for(int action=3;action<=4;action++){
    if(action==3)yield return K.UpArrow;
    yield return K.Enter;
    for(int i=0;i<3;i++)yield return K.Tab;
    for(int i=0;i<=action;i++)yield return K.DownArrow;
    yield return K.Enter;
    for(int i=action;i<5;i++)yield return K.DownArrow;
    yield return K.Enter;
    if(action==3)Verify(Arrival159.Skipped,"Pular pelo menu");
    else Verify(Arrival159.Hints&&!Arrival159.Skipped,"Reiniciar pelo menu");
   }
   yield return K.Enter;
   for(int i=0;i<4;i++)yield return K.Tab;
   Controls159.Reload();yield return 4;
   Verify(Binding(Cmd.Use)==K.Q&&Reduced&&TextPt(20)==24,"Persistência de tecla e acessibilidade");
   Frame("08-leitura");yield return 4;
   Accessibility(1.4f,true);yield return 5;Frame("25-ampliado");yield return 3;Accessibility(1.2f,true);
   yield return K.Escape;yield return K.Escape;
   Verify(Time.timeScale>0&&visitor.cameraMotion==0,"Voltar com balanço desativado");
   bool was=torch.enabled;
   yield return K.F;
   Verify(torch.enabled!=was,"Lanterna F");
   var goals=Object.FindAnyObjectByType<Objectives1201>();
   var stats=Object.FindAnyObjectByType<Performance59>();
   yield return K.F7;Verify(Read<bool>(goals,"visible"),"Objetivo F7");yield return K.F7;
   yield return K.F10;Verify(Read<bool>(stats,"visible"),"Desempenho F10");yield return K.F10;
   yield return K.I;Verify(Inventory1202.IsOpen,"Inventário I");
   Frame("09-inventario");yield return 4;
   yield return K.Tab;yield return K.M;yield return K.P;yield return K.Q;
   Verify(Inventory1202.IsOpen&&!Notebook107.IsOpen&&!Locations1213.IsOpen&&!PhotoArchive45.UsingCamera,"Exclusão de painéis");
   yield return K.Escape;yield return K.M;Verify(Locations1213.IsOpen,"Mapa M");
   Frame("10-mapa");yield return 4;yield return K.M;
   visitor.enabled=false;
   var actor=Object.FindObjectsByType<VillageResident10>().First(r=>Objectives1201.ResidentIndex(r.residentName)==0);
   actor.speed=0;var place=actor.transform.position;
   Position(place+sides[0].normalized*1.54f,place+Vector3.up*1.36f);
   yield return 5;
   Verify(InteractionFocus120.Target()==actor,"Foco de conversa "+InteractionFocus120.Target());
   Frame("11-morador");yield return 4;yield return K.E;
   Verify(!VillageDialogue10.Speaking,"Tecla anterior livre");
   yield return K.Q;Verify(VillageDialogue10.Speaking==actor,"Conversa remapeada");
   yield return K.Q;Frame("12-perguntas");yield return 5;
   yield return K.DownArrow;yield return K.UpArrow;yield return K.Q;yield return K.Q;
   Verify((Campaign163.GetInt("Colares.Interviews1201",0)&1)!=0,"Depoimento anotado");
   yield return K.Escape;
   Controls159.Reset();
   // Inspection freezes both locomotion and the capsule to line up the shot.
   // No save is legal there. Return to live movement before checking the queue.
   Assert(Campaign163.Pending,"Salvar só após devolver o controle");
   var motor=visitor.GetComponent<CharacterController>();
   motor.enabled=true;visitor.enabled=true;
   for(int i=0;i<120&&Campaign163.Pending;i++)yield return 1;
   Verify(Campaign163.Slot(Campaign163.Active)?.journal.Any(e=>e.key=="Colares.Interviews1201"&&(e.value&1)!=0)==true,"Checkpoint de conversa em jogo");
   Verify(Binding(Cmd.Use)==K.E,"Restaurar E");
   visitor.enabled=false;
   var first=inv.Item(0);
   Verify(Inspect(first,inv),"Visada do documento");
   yield return 14;Frame("13-pista");yield return 4;
   yield return K.E;Verify(inv.Total==1&&inv.Has(0),"Registro com E");
   Assert(Campaign163.Pending,"Aguardar apoio na carta");
   motor.enabled=true;visitor.enabled=true;
   yield return 38;
   for(int i=0;i<90&&Campaign163.Pending;i++)yield return 1;
   visitor.enabled=false;motor.enabled=false;
   Verify(Campaign163.Slot(Campaign163.Active)?.evidence.Contains("arrival.letter")==true,"Checkpoint da carta por identificador");
   Frame("14-caderno");yield return 4;
   yield return K.Tab;Verify(Notebook107.IsOpen,"Caderno Tab");
   yield return K.E;
   Verify(Read<int>(Object.FindAnyObjectByType<Notebook107>(),"selected")==0,"Ler com E no caderno");
   Frame("15-documentos");yield return 4;
   yield return K.RightArrow;Frame("16-relato");yield return 5;
   yield return K.Escape;yield return 44;
   Frame("17-camera");yield return 4;
   yield return K.P;Verify(PhotoArchive45.UsingCamera,"Visor P");
   Frame("18-visor");yield return 4;
   InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
   InputSystem.QueueStateEvent(mouse,new MouseState());yield return 9;
   Verify((Campaign163.GetInt("Colares.Arrival")&64)!=0,"Fotografia gravada");
   yield return K.Escape;Verify(!PhotoArchive45.UsingCamera&&Time.timeScale>0,"Esc do visor sem pausa");
   yield return K.Tab;yield return K.LeftArrow;yield return K.LeftArrow;yield return K.LeftArrow;
   var album=Object.FindAnyObjectByType<PhotoArchive45>();
   Verify(album.AlbumOpen&&Read<Texture2D>(album,"preview"),"Prévia do arquivo PNG");
   Frame("19-album");yield return 5;
   yield return K.Tab;
   // Wait for the collection and photo messages to fade before checking the next focus.
   float until=Time.time+3.5f;
   while(Time.time<until)yield return 2;
   var door=Object.FindObjectsByType<HouseDoor91>().First(d=>d.transform.Find("Door"));
   var panel=door.transform.Find("Door").GetComponent<BoxCollider>();
   var center=panel.bounds.center;
   for(int i=0;i<4;i++){
    Position(center+Quaternion.Euler(0,i*90,0)*panel.transform.forward*1.45f-Vector3.up*.97f,center);
    yield return 3;
    if(InteractionFocus120.Target()==door)break;
   }
   yield return K.E;yield return 10;
   Verify(Read<bool>(door,"open")&&Read<float>(door,"amount")>.01f,"Porta com E");
   var location=new Vector3(-48,0,-25);
   Position(location,location+Vector3.up*4+Vector3.forward*8);
   yield return 4;yield return K.E;
   Verify(FieldArchive134.IsOpen&&(Campaign163.GetInt("colares.fieldarchive134")&1)!=0,"Anotação de campo");
   Frame("20-campo");yield return 5;yield return K.Escape;
   var props=Object.FindObjectsByType<InteractiveProp17>();
   foreach(var kind in new[]{InteractiveProp17.Kind.Drawer, InteractiveProp17.Kind.Pickup, InteractiveProp17.Kind.Switch}){
    var candidates=props.Where(p=>p.kind==kind&&p.GetComponent<Collider>()).ToArray();
    int reached=0;
    foreach(var prop in candidates){
     var pos=prop.GetComponent<Collider>().bounds.center;
     for(int i=0;i<12;i++){
      float angle=i==0?0:((i+1)/2)*30*(i%2==0?1:-1);
      Position(pos+Quaternion.Euler(0,angle,0)*prop.transform.forward*(i<7?1.15f:.68f)-Vector3.up*.67f,pos);
      yield return 2;
      if(InteractionFocus120.Target()==prop)break;
      if(i==0||i==11){
       Physics.Raycast(eye.transform.position,eye.transform.forward,out var obstruction,3.5f,~0,QueryTriggerInteraction.Ignore);
       Debug.Log($"RC159 visada {prop.name} {pos} origem {eye.transform.position} colisão {obstruction.collider} alvo {InteractionFocus120.Target()}");
      }
     }
     if(InteractionFocus120.Target()!=prop)continue;
     reached++;
    var hands=Object.FindAnyObjectByType<Interaction17>();
    if(kind==InteractiveProp17.Kind.Drawer&&reached==1){Frame("26-gaveta");yield return 4;}
    bool wasOpen=prop.IsOpen;
    yield return K.E;
    if(kind==InteractiveProp17.Kind.Pickup){
     Verify(Read<Rigidbody>(hands,"held")&&Read<Rigidbody>(hands,"held")==prop.GetComponent<Rigidbody>(),"Pegar objeto");
     yield return K.E;
     Verify(!Read<Rigidbody>(hands,"held"),"Soltar objeto");
    }else Verify(prop.IsOpen!=wasOpen,"Ação em "+kind);
    if(kind!=InteractiveProp17.Kind.Drawer)break;
    }
    Verify(reached>0&&(kind!=InteractiveProp17.Kind.Drawer||reached==candidates.Length),"Alcance "+kind+" "+reached+"/"+candidates.Length);
   }
   var radio=Object.FindAnyObjectByType<RadioBroadcast29>();
   if(radio){
    var pos=radio.transform.position;
    for(int i=0;i<8;i++){
     Position(pos+Quaternion.Euler(0,45*i,0)*Vector3.forward*1.3f-Vector3.up, pos+Vector3.up*.1f);
     yield return 2;
     if(InteractionFocus120.Target() is RadioInteraction29)break;
    }
    bool powered=radio.Powered;
    yield return K.E;
    Verify(radio.Powered!=powered,"Rádio com E");
    if(!radio.Powered)yield return K.E;
    int station=Read<int>(radio,"station");
    yield return K.T;
    Verify(Read<int>(radio,"station")!=station||Read<float>(radio,"interference")>0,"Sintonia com T");
   }
   var tv=GameObject.Find("Vintage CRT television");
   if(tv){
    var pos=tv.transform.Find("Rounded screen").GetComponent<Renderer>().bounds.center;
    for(int i=0;i<8;i++){
     Position(pos+Quaternion.Euler(0,45*i,0)*Vector3.forward*1.25f-Vector3.up,pos);
     yield return 3;
     if(InteractionFocus120.Target() is Television106)break;
    }
    var crt=InteractionFocus120.Target() as Television106;
    if(crt){
     var set=Read<object>(crt,"target");
     var on=set.GetType().GetField("on");
     bool before=(bool)on.GetValue(set);
     yield return K.E;
     Verify((bool)on.GetValue(set)!=before,"Televisão com E");
    }else Verify(false,"Sem foco na televisão");
   }
   var paper=OptionalArchive68.Current;
   if(paper){
    bool foundPaper=false;
    foreach(var target in paper.documents){
     if(!target||!Inspect(target,paper))continue;
     yield return 4;
     if(InteractionFocus120.Target()!=paper)continue;
     yield return K.E;
     foundPaper=OptionalArchive68.IsOpen;
     if(foundPaper){Frame("21-bilhete");yield return 4;yield return K.Escape;}
     break;
    }
    Verify(foundPaper,"Papel opcional com E");
   }
   var woods=Object.FindAnyObjectByType<ForestSecrets1174>();
   var ruins=Object.FindAnyObjectByType<AbandonedInvestigation1192>();
   foreach(var docs in new[]{woods?woods.clues:null,ruins?ruins.documents:null}){
    if(docs==null||docs.Length==0||!docs[0])continue;
    for(int i=0;i<8;i++){
     var pos=docs[0].position;
     Position(pos+Quaternion.Euler(0,45*i,0)*Vector3.forward*1.2f-Vector3.up*.75f,pos);
     yield return 2;
     if(InteractionFocus120.Target() is ForestSecrets1174||InteractionFocus120.Target() is AbandonedInvestigation1192)break;
    }
    yield return K.E;
    Verify(!docs[0].gameObject.activeSelf&&FieldArchive134.IsOpen,"Documento "+docs[0].name);
    if(FieldArchive134.IsOpen)yield return K.Escape;
   }
   Position(new Vector3(-65,.2f,-32),new Vector3(-83,4,-32));
   yield return 5;yield return K.E;
   Verify(film.Playing&&Read<int>(film,"sequence")==9,"Travessia de canoa com E");
   if(film.Playing)yield return K.Escape;
   var field=Object.FindAnyObjectByType<FieldArchive134>();
   var facade=GameObject.Find("Village homes/Casa 1").transform;
   var returns=new Vector3[]{new(-65,.2f,-32),new(31,0,0),new(2.45f,0,-58.6f),facade.TransformPoint(.05f,.79f,-1.65f)};
   var prev=Campaign163.GetInt(AnomalyDirector.Key,0);
   for(int i=0;i<4;i++){
    var pos=returns[i];
    Position(pos,pos+Vector3.up*8+Vector3.forward);
    yield return 4;
    Verify(InteractionFocus120.Target()!=field,"Sem retorno antecipado "+i);
    // Seed only the sighting mask. These checks exercise the return, not the original phenomenon.
    Campaign163.SetInt(AnomalyDirector.Key,prev|(1<<(28+i)));
    yield return 4;
    if(i==0){yield return K.Tab;yield return K.RightArrow;yield return K.RightArrow;
     Frame("22-sinais");yield return 4;yield return K.Escape;yield return 4;}
    yield return K.E;
    Verify(FieldArchive134.IsOpen&&(Campaign163.GetInt("colares.fieldarchive134")&(1<<(4+i)))!=0,"Retorno "+i+" pelo caderno");
    if(i==0){Frame("23-retorno");yield return 4;}
    if(FieldArchive134.IsOpen)yield return K.Escape;
    Campaign163.SetInt(AnomalyDirector.Key,prev);
   }
   Arrival159.Restart();
   KeyPress(K.W);yield return 2;KeyPress();
   visitor.enabled=true;
   visitor.GetComponent<CharacterController>().enabled=true;
   visitor.ReturnToArrival();
   weather=Object.FindAnyObjectByType<AtmosphericWeather26>();
   typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,0f);
   KeyPress(K.W);yield return 15;KeyPress();
   InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(120,0));yield return 43;
   Frame("24-lanterna");yield return 5;
   yield return K.F;
   Verify((Campaign163.GetInt("Colares.Arrival")&128)!=0,"Lição da lanterna");
   Arrival159.Skip();Verify(Arrival159.Skipped,"Pular tutorial");
   Arrival159.EnableHints(false);Controls159.Reload();Verify(!Arrival159.Hints,"Desativar");
   Arrival159.Restart();Verify(Arrival159.Hints&&!Arrival159.Skipped,"Revisitar");
   Accessibility(1,false);PlayerPrefs.Save();
   if(Arg("-equipment167")){
    var test=Pads167();
    while(test.MoveNext())yield return test.Current;
   }
   Debug.Log("RC159 fim do percurso, falhas="+fails);
  }
 }
}
