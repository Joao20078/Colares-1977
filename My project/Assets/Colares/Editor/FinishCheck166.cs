using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K=UnityEngine.InputSystem.Key;
using Object=UnityEngine.Object;
using static Colares.Controls159;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  const string IconPath="Assets/Colares/Art/SombraIcon166.png";
  static void Icon166(){
   Assert(ControlsSession,"Ícone somente na sessão isolada");
   // Use the doorway from the official master, pixel for pixel. No text or invented mark.
   var logo=new Texture2D(2,2,TextureFormat.RGBA32,false);
   var badge=new Texture2D(512,512,TextureFormat.RGBA32,false);
   try{
    Assert(logo.LoadImage(File.ReadAllBytes("Assets/Resources/Colares/SombraGames.png"))&&
     logo.width==1672&&logo.height==941,"Logo original");
    badge.SetPixels(logo.GetPixels(578,941-540,512,512));badge.Apply();
    File.WriteAllBytes(IconPath,badge.EncodeToPNG());
   }finally{Object.DestroyImmediate(logo);Object.DestroyImmediate(badge);}
   AssetDatabase.ImportAsset(IconPath,ImportAssetOptions.ForceSynchronousImport);
   var importer=(TextureImporter)AssetImporter.GetAtPath(IconPath);
   importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
   importer.isReadable=true;importer.SaveAndReimport();
   var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
   Assert(icon&&icon.width==512,"Ícone do Windows");
   foreach(var build in new[]{NamedBuildTarget.Unknown,NamedBuildTarget.Standalone}){
    var sizes=PlayerSettings.GetIconSizes(build,IconKind.Any);
    if(sizes.Length>0)PlayerSettings.SetIcons(build,Enumerable.Repeat(icon,sizes.Length).ToArray(),IconKind.Any);
    Debug.Log("RC166 ícone "+build.TargetName+" "+string.Join(",",sizes));
   }
   AssetDatabase.SaveAssets();
  }
  static IEnumerator Finish166(Menu16 menu){
   Assert(ControlsSession,"Apenas no projeto de QA");
   var icons=PlayerSettings.GetIcons(NamedBuildTarget.Standalone,IconKind.Any);
   Assert(icons.Length==8&&icons.All(i=>i&&AssetDatabase.GetAssetPath(i)==IconPath),"Ícones ao reabrir");
   Debug.Log("RC166 ícones restaurados "+icons.Length);
   Atlas162.Check();
   Time.captureDeltaTime=1f/30;
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
   Campaign163.Scan();Lex.Select(0,true);
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 20;
   if(!Arg("-prior166")){
    var test=Controller166(menu);
    while(test.MoveNext())yield return test.Current;
   }
   for(int n=0;n<3;n++)yield return K.DownArrow;
   yield return K.Enter;yield return 18;
   Assert(Read<int>(menu,"page")==4,"Créditos do título");
   Frame("equipe");yield return 4;
   if(!Arg("-prior166")){
    var music=Object.FindAnyObjectByType<DynamicMusic>();
    Assert(music&&music.Current==DynamicMusic.Track.Credits,"Tema dos créditos");
    var source=Read<AudioSource[]>(music,"decks").First(a=>a.clip&&a.clip.name=="15");
    float peak=0,mix=0;
    for(int i=0;i<24;i++){peak=Mathf.Max(peak,Maximum(source));mix=Mathf.Max(mix,Maximum());yield return 1;}
    Debug.Log($"RC166 tema {source.clip.length:F2}s posição {source.time:F2}s pico {peak:F6} saída {mix:F6} loop={source.loop}");
    Assert(!source.loop&&source.isPlaying&&peak>.00001f&&mix>.00001f,"Sinal dos créditos");
    yield return K.Tab;yield return 12;
    Assert(Read<int>(menu,"noticePage")==0,"Abrir atribuições");
    var pages=Read<System.Collections.Generic.List<string>>(menu,"noticePages");
    Assert(pages.Count>20&&pages.Any(s=>s.Contains("Tiedemann"))&&pages.Any(s=>s.Contains("Newtonsoft")),"Pacotes e tradução");
    float time=Read<float>(menu,"creditTime");
    InspectType(menu,"licenças");Frame("licencas");yield return 4;
    yield return K.RightArrow;
    Assert(Read<int>(menu,"noticePage")==1&&Read<float>(menu,"creditTime")==time,"Pausa para leitura");
    yield return K.Escape;yield return 16;
    Assert(Read<int>(menu,"noticePage")==-1&&Read<float>(menu,"creditTime")>time&&source.isPlaying,"Retomar créditos");
    Debug.Log($"RC166 leitor com {pages.Count} páginas, ida e volta");
    Directory.CreateDirectory("QA/Screenshots/Global/After");
    foreach(var res in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3440,1440)})
     PanelSize(menu,res.x,res.y,"equipe166-");
    Debug.Log("RC166 telas 1280 1920 2560 3440");
    for(int i=0;i<10;i++){
     Lex.Select(i);
     for(int k=0;k<5;k++){
      typeof(Menu16).GetField("creditTime",Hidden).SetValue(menu,6.8f*k+2f);
      yield return 2;InspectType(menu,"créditos "+i+" "+k);
      if(k==4||i==0&&k>0){
       Frame(k==4?"encerramento-"+Lex.Codes[i]:"ficha-"+k);yield return 3;
      }
     }
    }
    Lex.Select(0,true);
    Debug.Log("RC166 50 cartelas verificadas");
   }
   yield return K.Escape;yield return 8;
   for(int n=0;n<3;n++)yield return K.UpArrow;
   yield return K.Enter;yield return K.Enter;yield return 3;
   Assert(Read<int>(menu,"pending")==1,"Travessia");
   Frame("travessia");yield return 4;
   for(int i=0;i<200&&!film.Playing;i++)yield return 1;
   Assert(film.Playing,"Introdução");yield return 37;
   Frame("aviso");yield return 6;yield return K.Escape;yield return 21;
   Assert(inv.Register(0)&&inv.Register(8),"Duas pistas");
   for(int i=0;i<110&&!film.Playing;i++)yield return 1;
   Assert(film.ActiveSequence==1,"Capítulo 2");
   yield return 30;Frame("capitulo");yield return 6;
   yield return K.Escape;yield return 18;
   Debug.Log("RC166 apresentação e transição");
   if(Arg("-prior166"))yield break;
   foreach(var layout in new[]{"XInputController","DualShockGamepad"}){
    var device=(Gamepad)InputSystem.AddDevice(layout);
    void Send(GamepadState state)=>InputSystem.QueueStateEvent(device,state);
    void Press(GamepadButton button)=>Send(new GamepadState().WithButton(button));
    try{
     var light=Read<Light>(visitor,"torch");
     bool before=light.enabled;
     Press(GamepadButton.West);yield return 2;Send(default);yield return 3;
     Assert(light.enabled!=before,"Lanterna "+layout);
     Send(default);yield return 2;
     var pos=visitor.transform.position;
     float yaw=visitor.transform.eulerAngles.y;
     Send(new GamepadState{leftStick=new Vector2(0,.83f),rightStick=new Vector2(.53f,0)});
     yield return 12;Send(default);yield return 3;
     Assert((visitor.transform.position-pos).magnitude>.08f&&Mathf.Abs(Mathf.DeltaAngle(yaw,visitor.transform.eulerAngles.y))>1,"Deslocamento e olhar "+layout);
     Press(GamepadButton.RightShoulder);yield return 2;
     Assert(PhotoArchive45.UsingCamera,"Câmera "+layout);
     Press(GamepadButton.East);yield return 2;
     Assert(!PhotoArchive45.UsingCamera&&Time.timeScale>0,"Fechar visor "+layout);
     Press(GamepadButton.Start);yield return 2;
     Assert(Read<int>(menu,"page")==2,"Pausa "+layout);
     Press(GamepadButton.South);yield return 2;Send(default);yield return 2;
     Assert(Time.timeScale>0&&Read<int>(menu,"page")==0,"Continuar "+layout);
     Debug.Log("RC166 movimento, olhar, luz, visor, pausa e retorno "+layout);
    }finally{InputSystem.RemoveDevice(device);}
   }
   File.WriteAllText("QA/SlotTests/pad166.txt",PadSpeed+" "+Inverted);
   Debug.Log("RC166 preferências gravadas "+PadSpeed+" "+Inverted);
   // Complete the remaining evidence pairs in this isolated save. Check the actual
   // display path, including the old IMGUI presenter that draws over overlay canvases.
   Time.captureDeltaTime=.1f;
   for(int chapter=2;chapter<=8;chapter++){
    Assert(inv.Register(chapter-1)&&inv.Register(chapter+7),"Pistas "+chapter);
    for(int t=0;t<180&&!film.Playing;t++)yield return 1;
    Assert(film.ActiveSequence==chapter,"Passagem de capítulo "+chapter);
    if(chapter!=8){yield return K.Escape;yield return 5;}
   }
   for(int t=0;t<110&&!Read<bool>(film,"editingCopy");t++)yield return 1;
   Assert(Read<bool>(film,"editingCopy"),"Revisão da matéria");
   yield return K.E;
   var score=Object.FindAnyObjectByType<DynamicMusic>();
   for(int i=0;i<460&&score.Current!=DynamicMusic.Track.Credits;i++)yield return 1;
   var display=Object.FindAnyObjectByType<RetroDisplay36>();
   for(int k=0;k<5;k++){
    for(int i=0;i<160&&film.Playing&&Read<float>(menu,"creditTime")<k*6.8f+1.8f;i++)yield return 1;
    Assert(film.Playing&&score.Current==DynamicMusic.Track.Credits&&Read<Canvas>(menu,"screen").enabled&&!Read<RenderTexture>(display,"target"),"Camada de créditos "+k);
    InspectType(menu,"epílogo "+k);
    Frame(k==4?"epilogo":"filme-"+k);yield return 3;
   }
   for(int i=0;i<210&&film.Playing;i++)yield return 1;
   for(int i=0;i<150&&Campaign163.Pending;i++)yield return 1;
   Assert(!film.Playing&&visitor.enabled&&Campaign163.Slot(Campaign163.Active).completed&&
    (!display.retro||Read<RenderTexture>(display,"target")),"Voltar à ilha depois dos créditos");
   Debug.Log("RC166 epílogo, 5 cartelas sem sobreposição, checkpoint e retorno PSX");
  }
  static IEnumerator Controller166(Menu16 menu){
   foreach(string layout in new[]{"XInputController","DualShockGamepad"}){
    var pad=InputSystem.AddDevice(layout) as Gamepad;
    Assert(pad!=null,"Dispositivo "+layout);
    bool ps=layout=="DualShockGamepad";
    string key=ps?"×":"A";
    int Page()=>Read<int>(menu,"page");
    int Row()=>Read<int>(menu,"selection");
    void Send(GamepadState state)=>InputSystem.QueueStateEvent(pad,state);
    void Press(GamepadButton button)=>Send(new GamepadState().WithButton(button));
    try{
     Press(GamepadButton.DpadDown);yield return 2;
     Assert(Row()==1&&Pad&&Label(Cmd.Use)==key&&Lex.T("Inventory.27").Contains(Label(Cmd.Close)),"Layout "+layout+" "+Row()+" "+Label(Cmd.Use));
     Send(default);yield return 1;
     Press(GamepadButton.DpadDown);yield return 2;
     Press(GamepadButton.South);yield return 2;
     Assert(Page()==3,"Ajustes "+layout);
     Press(GamepadButton.DpadRight);yield return 1;Send(default);yield return 1;
     Press(GamepadButton.DpadRight);yield return 1;Send(default);yield return 1;
     Assert(Read<int>(menu,"tab")==2,"Controles");
     for(int j=0;j<4;j++){Press(GamepadButton.DpadDown);yield return 1;Send(default);yield return 1;}
     Assert(Row()==3,"Sensibilidade");
     float old=PadSpeed;bool previous=Inverted;
     Press(old<270?GamepadButton.DpadRight:GamepadButton.DpadLeft);yield return 2;
     Press(GamepadButton.DpadDown);yield return 1;Press(GamepadButton.South);yield return 2;
     Press(GamepadButton.DpadDown);yield return 1;Press(GamepadButton.South);yield return 2;
     Send(default);yield return 1;
     Assert(Page()==1&&old!=PadSpeed&&previous!=Inverted,"Aplicar "+layout);
     float speed=PadSpeed;Reload();yield return 1;
     Assert(speed==PadSpeed&&Inverted!=previous,"Persistência "+layout);
     Press(GamepadButton.South);yield return 2;
     Press(GamepadButton.DpadRight);yield return 1;Send(default);yield return 1;
     Press(GamepadButton.DpadRight);yield return 1;Send(default);yield return 1;
     for(int j=0;j<3;j++){Press(GamepadButton.DpadDown);yield return 1;Send(default);yield return 1;}
     Press(GamepadButton.South);yield return 3;
     Assert(Page()==5,"Guia de controle "+layout);
     InspectType(menu,layout);Frame("teclas-"+layout);yield return 4;
     Press(GamepadButton.East);yield return 1;Send(default);yield return 1;
     Press(GamepadButton.East);yield return 1;Send(default);yield return 1;
     Assert(Page()==1&&Row()==2,"Cancelar "+layout);
     Vector2 move=default,look=default;
     Cmd[] held={Cmd.Bag,Cmd.Torch,Cmd.Map,Cmd.Camera,Cmd.Book,Cmd.Run,Cmd.Shutter,Cmd.Skip,Cmd.Stats};
     Cmd[] missing=held;
     void Sample(){
      if(InputState.currentUpdateType!=InputUpdateType.Dynamic)return;
      move=Movement;look=pad.rightStick.ReadValue();
      missing=held.Where(c=>!Held(c)).ToArray();
     }
     InputSystem.onAfterUpdate+=Sample;
     try{
     Send(new GamepadState{leftStick=new Vector2(.32f,.35f),rightStick=new Vector2(.61f,.55f),rightTrigger=1,leftTrigger=1}
      .WithButton(GamepadButton.North).WithButton(GamepadButton.West).WithButton(GamepadButton.RightShoulder)
      .WithButton(GamepadButton.LeftShoulder).WithButton(GamepadButton.LeftStick).WithButton(GamepadButton.RightStick).WithButton(GamepadButton.Select));
     yield return 2;
     }finally{InputSystem.onAfterUpdate-=Sample;}
     Debug.Log($"RC166 analógicos {layout} movimento {move} câmera {look} ausentes {string.Join(",",missing)}");
     Assert(move.magnitude>.15f&&move.magnitude<.7f&&look.x>.25f&&missing.Length==0,"Analógicos e botões "+layout);
     Send(default);yield return 1;
     Press(GamepadButton.RightStick);yield return 1;Send(default);yield return 1;
     Debug.Log("RC166 controle virtual, persistência e comandos "+layout+" "+key);
    }finally{InputSystem.RemoveDevice(pad);}
    Assert(!Pad,"Controle desconectado");
    yield return K.UpArrow;yield return K.UpArrow;
    Assert(Row()==0&&Label(Cmd.Close)=="Esc","Retomar teclado");
   }
  }
 }
}
