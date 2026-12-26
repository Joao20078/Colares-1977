using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static string InterfaceFolder=>"QA/Screenshots/Remastered/"+(Arg("-scout176")?"Scout/":Arg("-old176")?"Before/":Arg("-draft176")?"Draft/":Arg("-proof176")?"Proof/":"After/");
  // Work on the real draft in the isolated profile. Read every edited field
  // before discarding, so a visible but unbound control fails the test.
  static void Display184(Menu16 menu){
   var sizes=Read<System.Collections.Generic.List<Vector2Int>>(menu,"sizes");
   var resolutions=Read<Resolution[]>(menu,"supported");
   var cycle=typeof(Menu16).GetMethod("CycleOutput",Hidden);
   void Next(int row)=>cycle.Invoke(menu,new object[]{row,1});
   T Current<T>(string name){
    var output=Read<object>(menu,"proposed");
    return (T)output.GetType().GetField(name).GetValue(output);
   }
   var visited=new System.Collections.Generic.HashSet<Vector2Int>();
   int tested=0;
   for(int i=0;i<sizes.Count;i++){
    Next(0);
    int w=Current<int>("w"),h=Current<int>("h");
    Assert(visited.Add(new(w,h))&&sizes.Contains(new(w,h)),"Resolução repetida ou inválida");
    var modes=new System.Collections.Generic.HashSet<FullScreenMode>();
    for(int j=0;j<3;j++){
     Next(1);
     var mode=Current<FullScreenMode>("mode");
     Assert(modes.Add(mode),"Janela repetida");
     var rates=resolutions.Where(r=>r.width==w&&r.height==h&&r.refreshRateRatio.denominator>0)
       .Select(r=>r.refreshRateRatio).Distinct().ToArray();
     var initial=Current<RefreshRate>("hz");
     if(mode!=FullScreenMode.ExclusiveFullScreen){
      Next(2);Assert(Current<RefreshRate>("hz").Equals(initial),"Hz da área de trabalho");continue;
     }
     var seen=new System.Collections.Generic.HashSet<RefreshRate>();
     foreach(var rate in rates){
      Next(2);var value=Current<RefreshRate>("hz");
      Assert(rates.Contains(value)&&seen.Add(value),"Frequência inválida ou repetida");
      tested++;
     }
    }
   }
   menu.SendMessage("ReadOptions",false);
   Debug.Log($"RC184 vídeo {visited.Count} tamanhos, 3 modos, {tested} combinações com Hz no seletor");
  }
  static IEnumerator Options177(Menu16 menu){
   var method=typeof(Menu16).GetMethod("Adjust",Hidden);
   object Value(string field){
    if(field.StartsWith("mix"))return Read<float[]>(menu,"mix")[int.Parse(field.Substring(3))];
    if(field.StartsWith("draft.")){
     var v=Read<object>(menu,"draft");return v.GetType().GetField(field.Substring(6)).GetValue(v);
    }
    return Read<object>(menu,field);
   }
   string[][] fields={
    new[]{"","","","fps","sync","quality","filter","strength","worldScale","grain","snap","draft.fov","draft.brightness","draft.shadows","draft.distance","draft.warp"},
    new[]{"mix0","mix1","mix2","mix3","mix4","mix5","mix6","soft"},
    new[]{"sensitivity","motion","","padSpeed","invertPad","draft.invert"},
    new[]{"free","scale","hints","lesson","lesson","assist"},
    new[]{"size","reduced","soft","flash","toggleRun","contrast","draft.subtitles","draft.subtitleBg","draft.goals","draft.readingSpeed","draft.captionScale","draft.holdLine"}
   };
   if(Arg("-stability184"))Display184(menu);
   int count=0;
   for(int group=0;group<fields.Length;group++){
    menu.SendMessage("SwitchTab",group);
    for(int row=0;row<fields[group].Length;row++){
     var key=fields[group][row];if(key.Length==0)continue;
     if(key=="quality"&&QualitySettings.names.Length<2){
      Debug.Log("RC177 qualidade limitada ao perfil único");continue;
     }
     var before=Value(key);
     method.Invoke(menu,new object[]{row,1,.31f});
     if(before.Equals(Value(key)))method.Invoke(menu,new object[]{row,-1,.79f});
     Assert(!before.Equals(Value(key)),"Ajuste sem efeito no rascunho "+key);
     count++;
    }
    yield return 3;
    menu.SendMessage("ReadOptions",false);
   }
   menu.SendMessage("SwitchTab",5);
   for(int i=0;i<Lex.Codes.Length;i++){
    method.Invoke(menu,new object[]{i,1,-1f});yield return 2;
    Assert(Lex.Language==i,"Troca de idioma "+i);
   }
   Lex.Select(0);
   menu.SendMessage("SwitchTab",0);
   yield return K.UpArrow;yield return 2;yield return K.Enter;yield return 5;
   Assert(Mathf.Abs(Read<float>(menu,"grain")-.15f)<.001f&&Read<bool>(menu,"assist")&&
    !Read<bool>(menu,"soft")&&Read<int>(menu,"filter")==0,"Restaurar padrões");
   yield return K.Escape;yield return 5;
   Assert(Read<int>(menu,"page")==1&&Lex.Language==0,"Descartar sem gravar");
   Debug.Log($"RC177 opções {count} ajustes no rascunho, dez idiomas, padrões e cancelamento");
   yield return K.Enter;yield return 8;
  }
  static IEnumerator Interface176(Menu16 menu){
   Assert(ControlsSession&&Application.productName=="ControlsQA159","Perfil isolado");
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+System.Guid.NewGuid().ToString("N"));
   Campaign163.Scan();Lex.Select(0,true);
   Time.captureDeltaTime=1f/30;
   if(Arg("-release185")){
    var pieces=Resources.LoadAll<Mesh>("Colares/Ribeira185");
    var all=Object.FindObjectsByType<MeshRenderer>();
    Debug.Log($"RC185 biblioteca={pieces.Length} xícaras={all.Count(o=>o.name=="Café na louça")} matapis={all.Count(o=>o.name=="Matapi")} mercado={all.Count(o=>o.name=="Ribeira185")}");
    var mark=Read<Texture2D>(menu,"mark");
    Assert(mark&&mark==Resources.Load<Texture2D>("Colares/SombraGames")&&mark.width>=1024,"Logo original");
    var icon=UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/SombraIcon166.png");
    Assert(icon&&icon.width==512&&icon.height==512,"Ícone oficial 512");
    typeof(Menu16).GetField("splash",Hidden).SetValue(menu,true);
    typeof(Menu16).GetField("elapsed",Hidden).SetValue(menu,0f);
    yield return 36;Frame("sombra");yield return 4;
    Assert(Read<bool>(menu,"splash"),"Abertura em curso");
    yield return K.Space;yield return 4;
    Assert(!Read<bool>(menu,"splash"),"Pular abertura");
    Debug.Log($"RC185 logo {mark.width}x{mark.height}, ícone {icon.width}, abertura pulável");
   }else if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   if(Arg("-scout176")){
    yield return 23;
    var camera=Read<Camera>(menu,"backdrop");
    var options=new (Vector3 at,Vector3 point)[]{
     (new(-77,2.6f,-40),new(-57,2,-30)),(new(-74,2.2f,-23),new(-60,1.8f,-34)),
     (new(-69,1.7f,-41),new(-55,1.5f,-30)),(new(-67,1.6f,-39),new(-55,1.6f,-29)),
     (new(-62,1.78f,-32),new(-43,1.84f,-31)),(new(-55,1.83f,-33),new(-47,1.75f,-20)),
     (new(-52,1.57f,-44),new(-51,2,-21)),(new(-50,1.76f,-17),new(-52,1.8f,-34)),
     (new(-45,1.65f,-36),new(-54,1.46f,-30)),(new(-48,1.9f,-33),new(-43,1.6f,-16)),
     (new(-63,4.7f,-53),new(-47,1.3f,-19)),(new(-52,1.93f,-27),new(-65,1.39f,-31))};
    int ix=0;
    foreach(var item in options){
     void Pose(Camera c){if(c==camera){c.transform.position=item.at;c.transform.LookAt(item.point);}}
     void Bind(UnityEngine.Rendering.ScriptableRenderContext context,Camera c)=>Pose(c);
     UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering+=Bind;
     try{yield return 8;Frame("porto-"+ix++);yield return 4;}
     finally{UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering-=Bind;}
    }
    foreach(Transform home in GameObject.Find("Village homes").transform)Debug.Log($"RC176 casa {home.name} {home.position:F2}");
    foreach(var c in Parish171.Centers)Debug.Log($"RC176 ramal {c:F2}");
    yield break;
   }
   yield return 65;Frame("inicio");yield return 5;
   if(!Arg("-old176")){
    if(Arg("-stability184"))Atlas162.Check();
    for(int lang=Arg("-stability184")?0:1;lang<10;lang++){
     Lex.Select(lang);yield return 3;InspectType(menu,Lex.Codes[lang]);
     if(Arg("-stability184")||lang==4||lang>=7){Frame("inicio-"+Lex.Codes[lang]);yield return 4;}
    }
    Lex.Select(0,true);
   }
   yield return K.DownArrow;yield return K.DownArrow;yield return K.Enter;yield return 16;
   Assert(Read<int>(menu,"page")==3,"Configurações");
   for(int i=0;i<6;i++){
    Assert(Read<int>(menu,"tab")==i,"Categoria "+i);
    Frame(category[i]);yield return 5;
    if(!Arg("-old176")){
     for(int j=0;j<10;j++){
      Lex.Select(j);Controls159.Accessibility(1.4f,false);yield return 3;
      InspectType(menu,category[i]+"/"+Lex.Codes[j]);
     }
     Controls159.Accessibility(1,false);Lex.Select(0);yield return 4;
    }
    if(i<5)yield return K.RightArrow;
   }
   yield return K.RightArrow;yield return 7;
   if(!Arg("-old176"))foreach(var res in new[]{new Vector2Int(1280,720),new(1920,1080),new(2560,1440),new(3840,2160),new(3440,1440)}){
    PanelSize(menu,res.x,res.y,"config-");yield return 2;
   }
   if(!Arg("-old176")){
    if(Arg("-beta177")){
     var options=Options177(menu);while(options.MoveNext())yield return options.Current;
    }
    menu.SendMessage("VideoLeaf",1);yield return 6;Frame("video-2");yield return 5;
    var slider=Read<System.Collections.Generic.List<(Rect,int,int)>>(menu,"targets").Single(x=>x.Item2==9&&x.Item3==2).Item1;
    var pos=new Vector2(slider.x+slider.width*.72f,slider.center.y)*Read<float>(menu,"unit");
    pos.y=Screen.height-pos.y;
    float prior=Read<float>(menu,"grain");
    for(int attempt=0;attempt<3;attempt++){
     mouse.MakeCurrent();
     InputSystem.QueueStateEvent(mouse,new MouseState{position=pos});yield return 2;
     InputSystem.QueueStateEvent(mouse,new MouseState{position=pos}.WithButton(MouseButton.Left));yield return 2;
     InputSystem.QueueStateEvent(mouse,new MouseState{position=pos});yield return 3;
     Debug.Log($"RC176 mouse esperado={pos} obtido={Mouse.current.position.ReadValue()} grão={Read<float>(menu,"grain")}");
     if(Mathf.Abs(Read<float>(menu,"grain")-.72f)<.03f)break;
    }
    Assert(Mathf.Abs(Read<float>(menu,"grain")-.72f)<.03f,"Grão por mouse");
    yield return K.Escape;yield return 3;
    Assert(Mathf.Abs(Read<float>(menu,"grain")-prior)<.001f,"Cancelar ajuste");
    yield return K.Enter;yield return 9;
    var original=Read<object>(menu,"draft");
    yield return K.DownArrow;yield return K.DownArrow;yield return K.RightArrow;
    typeof(Menu16).GetField("selection",Hidden).SetValue(menu,16);
    yield return K.Enter;yield return 4;
    Assert(Read<bool>(menu,"preview"),"Confirmação de vídeo");
    double deadline=Read<double>(menu,"revertAt");
    Assert(deadline-Time.realtimeSinceStartupAsDouble>11&&deadline-Time.realtimeSinceStartupAsDouble<=15,"Janela de 15 segundos");
    Frame("reverter");yield return 5;
    while(Time.realtimeSinceStartupAsDouble<deadline)yield return 1;
    yield return 4;Assert(!Read<bool>(menu,"preview")&&Read<int>(menu,"confirmation")==0,"Reversão automática");
    Debug.Log("RC176 confirmação de vídeo revertida pelo relógio");
    var change=typeof(Menu16).GetMethod("Adjust",Hidden);
    var eyeCamera=menu.gameplay;
    change.Invoke(menu,new object[]{11,0,.4f});
    change.Invoke(menu,new object[]{14,0,.75f});
    if(Arg("-finish18")){
     menu.SendMessage("SwitchTab",4);
     change.Invoke(menu,new object[]{9,0,0f});
     change.Invoke(menu,new object[]{10,0,1f});
     change.Invoke(menu,new object[]{11,1,-1f});
     yield return 5;Frame("ler");yield return 4;
     menu.SendMessage("SwitchTab",0);
    }
    menu.SendMessage("Accept");
    if(Arg("-finish18")){
     var view=original.GetType();
     var disk=JsonUtility.FromJson(PlayerPrefs.GetString("Colares.Print176"),view);
     Assert(Mathf.Abs((float)view.GetField("readingSpeed").GetValue(disk)-.5f)<.01f&&
      Mathf.Abs((float)view.GetField("captionScale").GetValue(disk)-1.6f)<.01f&&
      !view.GetField("holdLine").GetValue(disk).Equals(view.GetField("holdLine").GetValue(original)),"Preferências de legenda");
     Debug.Log("RC18 opções de leitura gravadas");
    }
    Assert(eyeCamera,"Câmera de exploração");
    Assert(Mathf.Abs(eyeCamera.fieldOfView-68)<.1f&&Mathf.Abs(eyeCamera.farClipPlane-235)<.1f&&PlayerPrefs.HasKey("Colares.Print176"),"Campo visual, horizonte e preferências");
    Debug.Log("RC176 aplicação de FOV e distância");yield return 6;
    yield return K.Enter;yield return 5;
    typeof(Menu16).GetField("draft",Hidden).SetValue(menu,original);menu.SendMessage("Accept");yield return 4;
    yield return K.Enter;yield return 6;
    yield return K.RightArrow;yield return K.RightArrow;yield return K.DownArrow;yield return K.DownArrow;yield return K.DownArrow;
    yield return K.Enter;yield return 15;
    Assert(Read<int>(menu,"page")==5,"Página de teclas");Frame("teclas");yield return 5;
    if(Arg("-release185")){
     for(int c=0;c<Controls159.Editable;c++){
      var cmd=(Cmd)c;
      var key=c%2==0?K.Digit1:K.Q;
      Controls159.Begin(cmd);yield return 2;yield return key;
      Assert(Controls159.Listening<0&&Controls159.Binding(cmd)==key,"Remapeamento "+cmd);
      Controls159.Reset();yield return 2;
     }
     Debug.Log($"RC185 remapeamento e restauração de {Controls159.Editable} comandos");
    }
    yield return K.Escape;
   }
   yield return K.Escape;yield return K.DownArrow;yield return K.Enter;yield return 65;
   Frame("creditos");yield return 4;
   if(Arg("-release185")){
    Assert(Read<int>(menu,"page")==4,"Créditos no menu");
    yield return K.Tab;yield return 5;
    Assert(Read<int>(menu,"noticePage")==0,"Avisos externos");
    Frame("licencas");yield return 5;yield return K.Escape;yield return 4;
    for(int card=0;card<5;card++){
     for(int lang=0;lang<Lex.Codes.Length;lang++){
      Lex.Select(lang);
      typeof(Menu16).GetField("creditTime",Hidden).SetValue(menu,card*6.8f+2);
      yield return 3;
      InspectType(menu,"cartela-"+card+"/"+Lex.Codes[lang]);
      if(lang==0){Frame("ficha-"+card);yield return 4;}
     }
    }
    Lex.Select(0,true);
    Debug.Log("RC185 cinco cartelas em dez idiomas e avisos de terceiros");
   }
   yield return K.Escape;yield return 6;
   yield return K.DownArrow;yield return K.Enter;yield return 12;Frame("confirmar");yield return 4;yield return K.Escape;
   yield return K.DownArrow;yield return K.Enter;yield return 16;
   Frame("vazios");yield return 4;yield return K.Enter;yield return 3;Frame("carregamento");yield return 5;
   for(int i=0;i<130&&!film.Playing;i++)yield return 1;
   Assert(film.Playing,"Nova partida");yield return K.Space;yield return 12;
   if(film.Playing)film.SendMessage("Finish");
   yield return 46;eye=InteractionFocus120.View();
   Assert(!film.Playing&&visitor.enabled&&eye,"Retorno ao jogo");
   typeof(Cinematic15).GetField("next",Hidden).SetValue(film,9);Phenomena12.Rest(600);
   Frame("chegada");yield return 8;yield return K.Escape;yield return 15;Frame("pausa");yield return 4;
   yield return K.DownArrow;yield return K.Enter;yield return 14;Frame("slots");yield return 4;
   if(!Arg("-old176")){
    yield return K.Tab;yield return 4;yield return K.DownArrow;yield return 5;
    Assert(Read<int>(menu,"recap")==0,"Capítulos não alcançados indisponíveis");
    Frame("capitulos");yield return 4;yield return K.Escape;yield return 5;
    Assert(Read<int>(menu,"page")==7&&Read<int>(menu,"recap")==-1,"Voltar ao slot");
   }
   yield return K.Escape;yield return 4;
   if(!Arg("-old176")){
    var print=Read<Texture2D[]>(menu,"negatives")[0];
    Assert(print&&print.width==288&&print.height==162,"Miniatura carregada");
    using(var reader=new BinaryReader(File.OpenRead(Campaign163.FileFor(0)+".preview"))){
     reader.ReadString();
     var sample=new Texture2D(2,2);
     Assert(sample.LoadImage(reader.ReadBytes(524288)),"Miniatura decodificada");
     int colors=sample.GetPixels32().Select(c=>c.g).Distinct().Count();
     Object.Destroy(sample);
     Debug.Log("RC176 miniatura níveis de verde "+colors);
     Assert(colors>8,"Imagem do cenário sem variação");
    }
    for(int i=0;i<3;i++)yield return K.UpArrow;
    yield return K.Enter;yield return 16;
    Assert(Notebook107.IsOpen&&Time.timeScale==0,"Caderno durante pausa");Frame("caderno-pausa");yield return 5;
    yield return K.Escape;yield return 5;
    Assert(Read<int>(menu,"page")==2&&Time.timeScale==0,"Fechar caderno na pausa");
    yield return K.DownArrow;yield return K.Enter;yield return 10;
    Assert(Notebook107.IsOpen&&Time.timeScale==0,"Mapa durante pausa");Frame("mapa-pausa");yield return 5;
    yield return K.Escape;yield return K.Escape;yield return 6;
   }
   yield return K.Escape;yield return 12;
   Assert(Time.timeScale>0,"Retomar sem travar");
   yield return K.P;yield return 24;Frame("visor");yield return 5;
   InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
   InputSystem.QueueStateEvent(mouse,new MouseState());yield return 16;
   if(PhotoArchive45.UsingCamera)yield return K.P;yield return 18;
   var book=Object.FindAnyObjectByType<Notebook107>();
   var story=Object.FindAnyObjectByType<Investigation11>();
   story.RestoreMask(91);yield return 5;yield return K.Tab;yield return 15;
   Assert(Notebook107.IsOpen,"Caderno");
   for(int i=0;i<7;i++){
    book.SendMessage("Section",i);yield return 13;
    Frame("aba-"+i);yield return 5;
    if(i==2){
     book.SendMessage("Choose",(object)0);yield return 14;Frame("carta");yield return 5;
     yield return K.E;yield return 7;Frame("lupa");yield return 4;
     if(!Arg("-old176")){
      yield return K.P;yield return 6;Frame("leitura");yield return 4;
      Controls159.Accessibility(1.4f,false);Lex.Select(4);yield return 7;
      Frame("caderno-de");yield return 4;Lex.Select(0);Controls159.Accessibility(1,false);yield return K.P;
     }
    }
   }
   yield return K.M;yield return 10;Frame("mapa");yield return 5;
   if(!Arg("-old176")){
    yield return K.E;yield return 6;Frame("mapa-zoom");yield return 4;
    var chart=Object.FindAnyObjectByType<Locations1213>();
    var prior=Read<Vector2>(chart,"pan");
    KeyPress(K.D);yield return 12;KeyPress();yield return 4;
    Assert(Read<float>(chart,"enlargement")==2&&Vector2.Distance(prior,Read<Vector2>(chart,"pan"))>3,"Zoom e navegação no mapa");
   }
   yield return K.Escape;yield return 4;
   yield return K.Escape;yield return 12;
   Assert(!Notebook107.IsOpen&&Time.timeScale>0,"Sair do mapa e do caderno");
   var actor=Object.FindObjectsByType<VillageResident10>().First(p=>p.residentName=="Seu Bento");
   var talk=Object.FindAnyObjectByType<VillageDialogue10>();
   var t=actor.transform;
   Position(t.position+t.forward*1.79f+Vector3.up*.08f,t.position+Vector3.up*1.43f);
   visitor.GetComponent<CharacterController>().enabled=true;Physics.SyncTransforms();yield return 5;
   talk.SendMessage("Open",actor);
   yield return 4;Frame("fala");yield return 3;
   if(!Arg("-old176")){
    yield return K.E;yield return 3;Assert(Read<bool>(talk,"printed"),"Completar fala com E");
   }
   yield return 52;Frame("conversa");yield return 5;
   yield return K.E;yield return 38;Frame("escolha");yield return 6;yield return K.Escape;yield return 7;
   if(Arg("-dialogue11")){
    Assert(Application.productName=="ControlsQA159"&&Campaign163.Active>=0,"Perfil isolado");
    int checkedResidents=0;
    foreach(var person in Object.FindObjectsByType<VillageResident10>()){
     int id=Objectives1201.ResidentIndex(person.residentName);
     if(id<0||id>=8||(checkedResidents&(1<<id))!=0)continue;
     string key="Topics."+id;
     int before=Campaign163.GetInt(key);
     Campaign163.SetInt(key,0);
     talk.SendMessage("Open",person);
     talk.SendMessage("SelectTopic",1);
     talk.SendMessage("Close");
     Assert(Campaign163.GetInt(key)==0,"Resposta interrompida "+id);
     talk.SendMessage("Open",person);
     talk.SendMessage("SelectTopic",1);
     talk.SendMessage("AdvancePage");
     talk.SendMessage("Close");
     Assert(Campaign163.GetInt(key)==2,"Resposta lida "+id);
     talk.SendMessage("Open",person);
     int callback=Read<int>(talk,"callbackId");
     if(callback!=id)Debug.LogWarning($"RC11 saudação prioritária {id} {Lex.Show(Read<string[]>(talk,"mainLines")[0])}");
     if(callback==id){
      Assert(Read<string[]>(talk,"mainLines")[0]==Lex.Key("Retorno11."+id),"Retorno "+id);
      for(int lang=0;lang<10;lang++){
       Lex.Select(lang);
       Assert(!string.IsNullOrWhiteSpace(Lex.T("Retorno11."+id)),"Idioma "+lang);
      }
      Lex.Select(0);
      checkedResidents|=1<<id;
     }
     talk.SendMessage("Close");
     Campaign163.SetInt(key,before);
    }
    Debug.Log($"RC11 retornos verificados {checkedResidents:X2}");
    Assert(checkedResidents==255,"Oito retornos");
   }
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();sky.enabled=false;
   typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(sky,.01f);
   Position(new(0,.07f,-74),new(-7,1.65f,-62));
   var motor=visitor.GetComponent<CharacterController>();
   motor.enabled=true;Physics.SyncTransforms();yield return 4;
   yield return K.F;yield return 50;
   Assert(motor.isGrounded&&Read<Light>(visitor,"torch").enabled,"Lanterna no percurso noturno");
   Frame("noite");yield return 7;
   Debug.Log("RC176 fim de percurso");
  }
 }
}
