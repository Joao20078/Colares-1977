using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Colares.Controls159;
using Object=UnityEngine.Object;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static IEnumerator Video169(Menu16 menu){
   Atlas162.Check();
   var dimensions=Screen.resolutions.Select(r=>new Vector2Int(r.width,r.height)).Distinct().ToArray();
   var pending=new HashSet<Vector2Int>(dimensions);
   int apply=(int)typeof(Menu16).GetProperty("Rows",Hidden).GetValue(menu);
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,0);
   foreach(var step in dimensions){
    var choice=Read<object>(menu,"proposed");
    int Field(string field)=>(int)choice.GetType().GetField(field).GetValue(choice);
    var r=new Vector2Int(Field("w"),Field("h"));
    Assert(pending.Remove(r),"Resolução inesperada "+r);
    PanelSize(menu,r.x,r.y,"video-");
    yield return K.RightArrow;
   }
   Assert(pending.Count==0,"Lista incompleta de resoluções");
   for(int i=0;i<Lex.Codes.Length;i++){
    Lex.Select(i);PanelSize(menu,1280,720,"lang-"+Lex.Codes[i]+"-");
   }
   Lex.Select(0);yield return 5;
   Debug.Log($"RC169 vídeo {dimensions.Length} resoluções e dez idiomas");
   // Use the real menu, navigation and timeout while timeScale is zero.
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,1);
   yield return K.RightArrow;
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,apply);
   yield return K.Enter;
   Assert(Read<bool>(menu,"preview"),"Teste de modo");
   var until=Read<double>(menu,"revertAt");
   Frame("confirmar");yield return 4;
   while(Read<bool>(menu,"preview")&&Time.realtimeSinceStartupAsDouble<until+2)yield return 1;
   Assert(!Read<bool>(menu,"preview")&&Read<int>(menu,"page")==3,"Reversão");
   Debug.Log($"RC169 reversão em {15+Time.realtimeSinceStartupAsDouble-until:F2} segundos");
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,0);
   yield return K.RightArrow;
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,apply);
   yield return K.Enter;yield return K.Escape;
   Assert(!Read<bool>(menu,"preview")&&Read<int>(menu,"page")==3,"Cancelar troca de resolução");
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,1);
   yield return K.RightArrow;
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,apply);
   yield return K.Enter;yield return K.LeftArrow;yield return K.Enter;
   Assert(!Read<bool>(menu,"preview")&&Read<int>(menu,"page")==1&&PlayerPrefs.HasKey("Colares.Window"),"Confirmar troca");
   Debug.Log("RC169 manter e cancelar por teclado");
   void Row(int index)=>typeof(Menu16).GetField("selection",Hidden).SetValue(menu,index);
   var display=Object.FindAnyObjectByType<RetroDisplay36>();
   menu.SendMessage("OpenOptions",false);yield return 4;
   int oldQuality=QualitySettings.GetQualityLevel();
   int oldFps=Read<int>(menu,"fps");
   float oldScale=Read<float>(menu,"worldScale"),oldStrength=Read<float>(menu,"strength");
   Row(3);yield return K.RightArrow;
   int newCap=Read<int>(menu,"fps");
   Row(5);yield return K.RightArrow;
   Row(7);yield return K.LeftArrow;
   Row(8);yield return K.RightArrow;
   Row(apply);yield return K.Enter;yield return 8;
   Verify(Application.targetFrameRate==newCap&&newCap!=oldFps&&QualitySettings.vSyncCount==0,"Limite de quadros");
   Verify(QualitySettings.GetQualityLevel()==(oldQuality+1)%QualitySettings.names.Length,QualitySettings.names.Length==1?"Perfil único preservado":"Troca de qualidade");
   Verify(Mathf.Abs(Read<float>(display,"intensity")-oldStrength+.05f)<.001f&&
    Mathf.Abs(Read<float>(display,"renderFactor")-oldScale-.05f)<.001f,"Escala e intensidade");
   menu.SendMessage("OpenOptions",false);yield return 4;
   Row(3);yield return K.LeftArrow;
   Row(4);yield return K.Enter;
   Row(5);yield return K.LeftArrow;
   Row(7);yield return K.RightArrow;
   Row(8);yield return K.LeftArrow;
   menu.SendMessage("SwitchTab",3);yield return 4;
   Row(5);yield return K.Enter;yield return 5;
   Frame("assistencia");yield return 4;
   Row(6);yield return K.Enter;yield return 8;
   Verify(!PhotoArchive45.Guides&&Application.targetFrameRate==-1&&QualitySettings.vSyncCount==1,"VSync e assistência desativada");
   menu.SendMessage("OpenOptions",false);yield return 4;
   Row(4);yield return K.Enter;
   menu.SendMessage("SwitchTab",3);yield return 4;
   Row(5);yield return K.Enter;
   Row(6);yield return K.Enter;yield return 5;
   Verify(PhotoArchive45.Guides&&QualitySettings.vSyncCount==0&&QualitySettings.GetQualityLevel()==oldQuality&&
    PlayerPrefs.GetInt("Colares.Fps")==oldFps&&Mathf.Approximately(PlayerPrefs.GetFloat("Colares.WorldScale"),oldScale),"Reler preferências");
   menu.SendMessage("OpenOptions",false);yield return 4;
  }
  static IEnumerator Plates169(){
   var archive=Object.FindAnyObjectByType<PhotoArchive45>();
   var book=Object.FindAnyObjectByType<Notebook107>();
   var sites=new[]{"Salga","Taquaras","Balança","Pedidos"};
   var spots=Visits168();
   visitor.enabled=false;
   var saved=Campaign163.GetInt("Colares.Plates169");
   for(int i=0;i<sites.Length;i++){
    var dir=i==0?Vector3.forward:Vector3.back;
    var target=GameObject.Find("Campos e margens/"+sites[i]);
    Assert(target,"Ponto fotográfico "+i);
    var point=target.transform.TransformPoint(i switch{0=>new Vector3(-.133f,1.4f,.092f),1=>new Vector3(.17f,1.035f,.013f),2=>new Vector3(.8f,1.29f,.24f),_=>new Vector3(-.146f,.876f,.234f)});
    Position(spots[i]+dir*3.36f,point);yield return 8;
    if(Arg("-beta177")){
     var chosen=InteractionFocus120.Target();
     Debug.Log($"RC177 campo {i} posição={eye.transform.position} ponto={point} foco={chosen} conversa={VillageDialogue10.Speaking} máscara={Campaign163.GetInt("colares.fieldarchive134")}");
     Frame("aproximacao-"+i);yield return 4;
     if(i==3){
      var luzia=Object.FindObjectsByType<VillageResident10>().FirstOrDefault(n=>n.residentName=="Luzia");
      if(luzia&&Vector3.Distance(luzia.transform.position,eye.transform.position)<3.9f){
       var head=luzia.transform.position+Vector3.up*1.35f;
       eye.transform.LookAt(head);yield return 3;
       Debug.Log($"RC177 conversa junto ao suporte {InteractionFocus120.Target()} pessoa={head}");
       eye.transform.LookAt(point);yield return 3;
      }
     }
    }
    Assert(Read<int>(archive,"subject")==-1,"Indicador antecipado "+i);
    if(!Arg("-polish182")||i!=2){
    yield return K.E;yield return 6;
    Assert(FieldArchive134.IsOpen,"Registro de campo "+i);
    if(i==0)Frame("campo");
    yield return 4;yield return K.Escape;yield return 9;
    }
    yield return K.P;yield return 8;
    string State()=>Read<object>(archive,"framing").ToString();
    Debug.Log($"RC169 foto {i} em {eye.transform.position} alvo={point} estado={State()}");
    if(i==0){
     Position(spots[i]+dir*8.6f,point);yield return 5;
     Verify(State()=="None","Indicador através do barracão");
     for(int angle=0;angle<12&&State()!="Far";angle++){
      Position(spots[i]+Quaternion.Euler(0,angle*30,0)*dir*7.6f,point);yield return 5;
     }
     Frame("distancia");yield return 4;
     Verify(State()=="Far","Distância do registro");
     Position(spots[i]+dir*3.36f,point+Vector3.right*1.7f);yield return 5;
     Frame("enquadramento");yield return 4;
     Verify(State()=="Adjust","Desvio de enquadramento");
     InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
     InputSystem.QueueStateEvent(mouse,new MouseState());yield return 9;
     Verify(Campaign163.GetInt("Colares.Plates169")==saved,"Foto livre não resolve uma tarefa");
     if(Arg("-plates179")){Frame("tentativa");yield return 4;}
     Position(spots[i]+dir*3.36f,point);yield return 5;
    }
    if(i==0){
     PlayerPrefs.SetInt("Colares.PhotoHelp",0);yield return 4;
     Frame("sem-guia");yield return 4;PlayerPrefs.SetInt("Colares.PhotoHelp",1);
    }
    Frame("foto-"+i);yield return 5;
    Verify(State()=="Ready"&&Read<int>(archive,"subject")==i,"Em foco "+i);
    if(i==0&&Arg("-plates179"))Verify(Read<float>(archive,"notice")<=Time.time,"Limpar aviso do disparo anterior");
    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
    InputSystem.QueueStateEvent(mouse,new MouseState());yield return 10;
    if(i==0){
     Frame("registrada");yield return 4;
     if(Arg("-plates179")){
      Verify(Read<int>(archive,"subject")==-1,"Não remarcar foto resolvida");
      InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
      InputSystem.QueueStateEvent(mouse,new MouseState());yield return 9;
      Verify(Campaign163.Photos().Count(f=>f.Contains("-field0"))==1,"Não duplicar evidência");
     }
    }
    yield return K.Escape;yield return 10;
    if(Arg("-polish182")){
     Verify((Campaign163.GetInt("colares.fieldarchive134")&(1<<i))!=0,"Anotação vinculada "+i);
     var file=Campaign163.Photos().Single(x=>x.EndsWith("-field"+i+".png"));
     var img=new Texture2D(2,2);
     Verify(img.LoadImage(System.IO.File.ReadAllBytes(file))&&Mathf.Abs(img.width-1.5f*img.height)<=2,"Recorte de 35 mm");
     Debug.Log($"RC182 negativo {i} {img.width}x{img.height} anotação direta={i==2}");
     Object.Destroy(img);
    }
    Verify((Campaign163.GetInt("Colares.Plates169")&(1<<i))!=0&&Read<int>(archive,"subject")==-1,"Registro e remoção "+i);
   }
   Debug.Log($"RC169 negativos {Campaign163.Photos().Count()} máscara {saved} → {Campaign163.GetInt("Colares.Plates169")}");
   yield return K.Tab;yield return 5;book.SendMessage("Section",6);yield return 8;
   Frame("album");yield return 4;
   Verify(archive.AlbumOpen&&Read<Texture2D>(archive,"preview"),"Caderno fotográfico");
   if(Arg("-plates179")){
    yield return K.P;yield return 8;
    if(Arg("-polish182")){
     Frame("feira");yield return 6;
     Verify(Campaign163.GetInt("Colares.Market182")==1,"Uma mesma rua");
    }
    int right=Read<int>(archive,"partner");
    yield return K.T;yield return 8;
    Verify(Read<bool>(archive,"comparing")&&Read<int>(archive,"partner")!=right,"Trocar foto ao lado");
    Frame("dupla");yield return 6;
    Verify(Campaign163.Photos().Count(f=>f.Contains("-field"))==4,"Quatro negativos investigativos");
   }
   yield return K.Escape;yield return 8;
  }
  static IEnumerator Check169(Menu16 menu){
   bool prior=Arg("-prior169");
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
   Campaign163.Scan();Lex.Select(0,true);
   Time.captureDeltaTime=1f/30;
   Debug.Log($"RC169 GameView={Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}, monitor {Screen.currentResolution}, modos="+string.Join(" / ",Screen.resolutions.Select(r=>r.ToString())));
   if(Read<bool>(menu,"splash")){
    typeof(Menu16).GetField("elapsed",Hidden).SetValue(menu,1.21f);
    yield return 3;Frame("estudio");yield return 4;yield return K.Space;
   }
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 20;
   Frame("menu");yield return 5;
   yield return K.DownArrow;yield return K.DownArrow;yield return K.Enter;yield return 14;
   Frame("video");yield return 5;
   if(Arg("-video169")){
    var video=Video169(menu);while(video.MoveNext())yield return video.Current;
   }
   Debug.Log($"RC169 tela {Read<Canvas>(menu,"screen").scaleFactor} fundo {Read<RenderTexture>(menu,"backdropTexture")?.width} logo {Read<Texture2D>(menu,"mark")?.width} qualidade {QualitySettings.GetQualityLevel()}");
   yield return K.Escape;yield return 10;
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,0);
   yield return K.Enter;yield return K.Enter;
   for(int i=0;i<130&&!film.Playing;i++)yield return 1;
   Assert(film.Playing,"Abertura");
   yield return K.Space;yield return 12;
   if(film.Playing)film.SendMessage("Finish");
   yield return 20;
   eye=InteractionFocus120.View();var motor=visitor.GetComponent<CharacterController>();
   Assert(eye&&visitor.enabled,"Controle na chegada");
   homes=GameObject.Find("Village homes").transform;
   var rooms=homes.Cast<Transform>().Select(h=>h.Find("RC06 Interior")).Where(r=>r).OrderBy(r=>r.parent.name).ToArray();
   actors=Object.FindObjectsByType<VillageResident10>().OrderBy(a=>a.residentName).ToArray();
   var turns=actors.Select(a=>a.leftArm.localRotation).ToArray();
   var initial=actors.Select(a=>a.transform.position).ToArray();
   var meshes=Object.FindObjectsByType<MeshRenderer>().Where(x=>x.enabled).ToArray();
   var names=new List<string>();
   foreach(var room in rooms){
    var c=room.TransformPoint(0,.92f,-5.79f);
    names.Add(room.parent.name+" piso="+room.position+" rumo="+room.eulerAngles.y);
    var v=new Bounds(c,new Vector3(5.45f,2.25f,1.78f));
    foreach(var m in meshes.Where(m=>m.bounds.Intersects(v)&&m.bounds.size.magnitude<50)){
     var t=m.transform;
     names.Add($"{t.root.name}/{t.parent?.name}/{t.name} {room.InverseTransformPoint(m.bounds.center):F2} {m.bounds.size:F2} mesh={m.GetComponent<MeshFilter>()?.sharedMesh?.name} col={m.GetComponent<Collider>()?.GetType().Name}");
    }
   }
   File.WriteAllLines("QA/access169"+(prior?"Prior":"Final")+".tmp",names);
   File.WriteAllLines("QA/npc169.tmp",actors.SelectMany(a=>a.GetComponentsInChildren<Transform>().Select(t=>$"{a.residentName} {t.parent?.name}/{t.name} {t.localPosition:F2} {t.localScale:F2} {(t.TryGetComponent<MeshFilter>(out var filter)?filter.sharedMesh?.name:"-")}")));
   yield return K.P;yield return 10;Frame("visor");yield return 4;
   yield return K.P;yield return 6;
   int entered=0;
   int leafCount=0,roots=0,wood=0;
   foreach(var render in meshes){
    var t=render.transform;
    if(t.name.StartsWith("Folha-")&&t.parent.GetComponent<HouseDoor91>())wood++;
    if(t.name is "Açaizeiro" or "Weathered roadside post" or "Folhagem de margem"&&t.position.y<2.1f&&
       rooms.Any(r=>Doorstep169.Reserved(r.parent,t.position,.15f)))roots++;
    if(!t.name.Contains("Dossel")||t.parent?.name!="Picada da rua")continue;
    var mesh=t.GetComponent<MeshFilter>().sharedMesh;
    if(!mesh||!mesh.isReadable)continue;
    foreach(var vertex in mesh.vertices){
     var v=t.TransformPoint(vertex);
     if(v.y>.11f&&v.y<2.45f&&rooms.Any(r=>Doorstep169.Reserved(r.parent,v,0)))leafCount++;
    }
   }
   Debug.Log($"RC169 faixas de acesso com vértices de folhas={leafCount}, bases={roots}, portas trabalhadas={wood}");
   if(!prior)Verify(wood==rooms.Length&&roots==0&&leafCount==0,"Faixas das casas");

   foreach(var room in rooms){
    string id=room.parent.name.Replace(" ","-");
    var hinge=room.parent.GetComponentsInChildren<HouseDoor91>().First(d=>d.transform.Find("Door"));
    var panel=hinge.transform.Find("Door").GetComponent<BoxCollider>();
    var focus=panel.bounds.center;
    Position(room.TransformPoint(.19f,1.16f,-8.25f),room.TransformPoint(0,1.03f,-3.25f));
    visitor.enabled=false;yield return 5;Frame(id);yield return 3;
    Position(room.TransformPoint(.19f,.15f,prior?-7.8f:-10.9f),focus);
    visitor.transform.rotation=room.rotation;
    typeof(FoundationPlayer).GetField("velocity",Hidden).SetValue(visitor,Vector3.zero);
    typeof(FoundationPlayer).GetField("vertical",Hidden).SetValue(visitor,0f);
    motor.enabled=true;visitor.enabled=true;
    yield return 8;
    KeyPress(K.W);
    for(int j=0;j<100&&room.InverseTransformPoint(visitor.transform.position).z< -4.66f;j++)yield return 0;
    KeyPress();yield return 6;
    var porch=room.InverseTransformPoint(visitor.transform.position);
    if(id=="Casa-0"||id=="Casa-1"||id=="Casa-2"){Frame("entrada-"+id);yield return 4;}
    var target=InteractionFocus120.Target();
    yield return K.E;yield return 22;
    KeyPress(K.W);
    for(int j=0;j<60&&room.InverseTransformPoint(visitor.transform.position).z<-.94f;j++)yield return 0;
    KeyPress();yield return 6;
    var end=room.InverseTransformPoint(visitor.transform.position);
    bool pass=target==hinge&&Read<float>(hinge,"amount")>.78f&&end.z> -1.2f&&Mathf.Abs(end.x)<.8f&&Mathf.Abs(end.y)<.27f;
    if(pass)entered++;
    if(pass&&id=="Casa-1"){
     var table=room.Find("Dining table");
     var pose=eye.transform.rotation;
     visitor.enabled=false;eye.transform.LookAt(table.position+Vector3.up*.64f);
     yield return 4;Frame("mesa");yield return 4;eye.transform.rotation=pose;
    }
    Debug.Log($"RC169 {id} escada={porch:F2} alvo={target?.name} interior={end:F2} giro={Read<float>(hinge,"amount"):F2} entrou={pass}");
    if(!pass){Frame("bloqueio-"+id);yield return 4;}
   }
   Debug.Log($"RC169 travessias={entered}/{rooms.Length}");
   visitor.enabled=false;motor.enabled=false;
   for(int i=0;i<actors.Length;i++){
    var a=actors[i];var t=a.transform;
    Debug.Log($"RC169 NPC {a.residentName} atividade={a.RoutineState} deslocamento={Vector3.Distance(initial[i],t.position):F2}");
    float arm=Quaternion.Angle(turns[i],a.leftArm.localRotation);
    Debug.Log($"RC169 braço {a.residentName} delta={arm:F2}");
    a.enabled=false;
    Position(t.position+t.forward*1.54f+Vector3.up*1.47f,t.position+Vector3.up*1.31f);
    yield return 6;Frame("morador-"+i);yield return 4;
    var rig=a.GetComponent<ResidentAnimation14>();
    if(!prior)Verify(Read<bool>(rig,"fitted"),"Pivôs de "+a.residentName);
    var head=rig.head;
    var previous=eye.transform.localPosition;var facing=eye.transform.localRotation;
    eye.transform.position=head.position+head.forward*.88f;
    eye.transform.LookAt(head.position-Vector3.up*.16f);
    yield return 3;Frame("rosto-"+i);yield return 3;
    eye.transform.localPosition=previous;eye.transform.localRotation=facing;
    a.enabled=true;
   }
   if(Arg("-photos169")){
    var photos=Plates169();while(photos.MoveNext())yield return photos.Current;
   }
   Assert(prior||entered==rooms.Length,"Travessias incompletas");
   Debug.Log("RC169 fim");
  }
 }
}
