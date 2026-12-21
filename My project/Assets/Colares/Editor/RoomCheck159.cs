using UnityEngine;
using System.IO;
using UnityEngine.InputSystem;
using Kind=Colares.InteractiveProp17.Kind;
using System.Linq;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static Transform Room(int number)=>homes.Find("Casa "+number+"/RC06 Interior");
  static void IndoorShot(int house,string name,Vector3 pos,Vector3 dest,float angle=67){
   var room=Room(house);
   Assert(room,"Interior "+house);
   Shot(name,room.TransformPoint(pos),room.TransformPoint(dest),angle);
  }
  static float originalMix;
  static Transform[] residences;
  static InteractiveProp17[] usable;
  static InteractiveProp17 chosen;
  static bool wasOpen;
  static int tested,failures;
  static Transform currentRoom;
  static string ReportKey(InteractiveProp17 prop)=>(string)typeof(InteractiveProp17).GetField("stateKey",Hidden).GetValue(prop);
  static void BeginUse(){
   Assert(Application.productName=="ControlsQA159","Somente no projeto isolado de QA");
   var config=Object.Instantiate(InputSystem.settings);
   config.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
   config.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
   InputSystem.settings=config;
   keyboard=InputSystem.AddDevice<Keyboard>();keyboard.MakeCurrent();
   var parts=Object.FindObjectsByType<InteractiveProp17>();
   usable=parts.Where(p=>p.kind==Kind.Lid).OrderBy(p=>p.label).ToArray();
   Assert(usable.Length==13&&usable.Select(ReportKey).Distinct().Count()==13,"Arcas e chaves por casa");
   Assert(usable.Select(p=>p.label).Distinct().Count()==4,"Ofícios");
   int total=0;
   foreach(var r in residences){
    var furnishings=r.Find("Enxoval da casa");
    Assert(furnishings,"Montagem em "+r.parent.name);
    var meshes=furnishings.GetComponentsInChildren<MeshFilter>();
    Assert(meshes.Length==8&&meshes.All(m=>m.sharedMesh&&m.sharedMesh.vertexCount>0&&
     m.GetComponent<Renderer>().sharedMaterial.shader.isSupported),"Malha ou material em "+r.parent.name);
    total+=meshes.Length;
    var marker=r.TransformPoint(-.53f,.015f,2.48f);
    var station=parts.FirstOrDefault(p=>p.kind==Kind.Drawer&&(p.transform.parent.position-marker).sqrMagnitude<.01f);
    Assert(station&&station.transform.Find("Gaveta de talheres"),"Balcão em "+r.parent.name);
   }
   Debug.Log($"RC159 {total} detalhes de sala e cozinha, {usable.Length} chaves, {residences.Length} balcões");
   var other=parts.Where(p=>p.kind!=Kind.Lid&&p.transform.parent.name=="RC17 interactive cabinet").OrderBy(p=>p.kind);
   usable=usable.Concat(other).ToArray();
   Assert(usable.Length==65&&usable.GroupBy(p=>p.kind).All(g=>g.Count()==13),"Posto incompleto");
   foreach(var u in usable)if(u.IsOpen)u.Toggle();
   Time.timeScale=3;
  }
  static void Exercise(int frame){
   int index=frame/24,tick=frame%24;
   if(index==usable.Length){
    Debug.Log($"RC159 pares por {Controls159.Label(Cmd.Use)}={tested} falhas={failures} investigação={inv.Total}");
    Assert(failures==0&&tested==65&&inv.Total==0,"Interações domésticas");
    End(0);return;
   }
   if(tick==0||tick==12){
    chosen=usable[index];wasOpen=chosen.IsOpen;
    var target=chosen.GetComponentInChildren<BoxCollider>().bounds.center;
    currentRoom=residences.OrderBy(room=>(room.position-target).sqrMagnitude).First();
    var foot=chosen.kind==Kind.Lid?currentRoom.TransformPoint(1.36f,.04f,1.808f)
     :currentRoom.TransformPoint(-.736f,.04f,.94f);
    if(chosen.kind!=Kind.Pickup||tick==0)Position(foot,target);
   }
   int offset=tick%12;
   if(offset==2){
    if((chosen.kind!=Kind.Pickup||tick==2)&&InteractionFocus120.Target()!=chosen){
     Physics.Raycast(eye.transform.position,eye.transform.forward,out var hit,3.5f,~0,QueryTriggerInteraction.Ignore);
     Debug.Log($"RC159 obstrução {index} {chosen.label} por {hit.collider} alvo {InteractionFocus120.Target()}");
     failures++;return;
    }
    KeyPress(Controls159.Binding(Cmd.Use));
   }
   if(offset==4)KeyPress();
   if(chosen.kind==Kind.Pickup){
    if(offset==5){
     var held=(Rigidbody)typeof(Interaction17).GetField("held",Hidden).GetValue(Object.FindAnyObjectByType<Interaction17>());
     if(tick==5?held!=chosen.GetComponent<Rigidbody>():held!=null){Debug.Log("RC159 caixa "+index+" passo "+tick);failures++;}
     if(tick==17)tested++;
    }
    return;
   }
   if(offset!=11)return;
   bool ok=chosen.IsOpen!=wasOpen&&PlayerPrefs.GetInt(ReportKey(chosen),-1)==(chosen.IsOpen?1:0);
   if(chosen.IsOpen){
    if(chosen.kind==Kind.Lid)ok&=chosen.transform.TransformDirection(Vector3.back).y>.95f;
    if(chosen.kind==Kind.Door)ok&=(chosen.transform.localRotation*Vector3.right).z>.94f;
    if(chosen.kind==Kind.Drawer)ok&=chosen.transform.localPosition.z>.52f;
    if(chosen.kind==Kind.Lid&&index==0)
     Shot("guardados",eye.transform.position+Vector3.up*.035f,chosen.transform.parent.TransformPoint(0,.734f,0),65);
    if(chosen.kind==Kind.Door&&currentRoom==Room(2))IndoorShot(2,"louca",new(-1.148f,1.053f,1.185f),new(-.56f,.634f,2.46f),59);
   }
   if(chosen.kind==Kind.Switch)ok&=chosen.targetLight.enabled==chosen.IsOpen;
   if(!ok){failures++;Debug.Log($"RC159 falha em {index} {chosen.kind} passo={tick} estado={chosen.IsOpen}");}
   if(tick==23&&!chosen.IsOpen)tested++;
  }
  static void Rooms(){
   if(step==1){
    visitor=Object.FindAnyObjectByType<FoundationPlayer>();
    visitor.enabled=false;
    visitor.GetComponent<CharacterController>().enabled=false;
    eye=InteractionFocus120.View();
    visitor.transform.position=Room(1).TransformPoint(0,.05f,0);
    var rooms=residences=homes.Cast<Transform>().Select(h=>h.Find("RC06 Interior")).Where(r=>r).ToArray();
    File.WriteAllLines("QA/houses.tmp",rooms.SelectMany((r,i)=>r.GetComponentsInChildren<Transform>(false)
     .Where(t=>i==0||t==r||t.parent==r||t.name=="Period enamel stove")
     .Select(t=>$"{r.parent.name} {t.parent.name}/{t.name} {r.InverseTransformPoint(t.position):F2} {t.localScale:F2} {(t.TryGetComponent<Renderer>(out var rr)?rr.sharedMaterial?.name:"")}")));
    Debug.Log("RC159 casas "+string.Join(" ",rooms.Select(r=>r.parent.name)));
   }
   if(step<70)originalMix=Mathf.Max(originalMix,Maximum());
   if(step==65){
    var active=Object.FindObjectsByType<AudioListener>().Count(a=>a.isActiveAndEnabled);
    var sources=Object.FindObjectsByType<AudioSource>();
    Debug.Log($"RC159 ouvinte={active} fontes={sources.Length} tocando={sources.Count(a=>a.isPlaying)} pico={originalMix:F6}");
    IndoorShot(1,"sala",new(.27f,1.58f,-2.39f),new(0,.94f,1.1f));
   }
   if(step==70)IndoorShot(1,"mesa",new(.45f,1.44f,-.92f),new(1.68f,.83f,1.16f),58);
   if(step==75)IndoorShot(2,"cozinha",new(.68f,1.48f,.48f),new(.23f,.82f,2.5f),63);
   if(step==80)IndoorShot(3,"quarto",new(-.36f,1.58f,-1.46f),new(-2.21f,.78f,1.36f));
   if(step==85)IndoorShot(8,"rede",new(-.8f,1.48f,1.69f),new(.32f,1,-1.84f));
   if(step==90)IndoorShot(5,"oficio",new(1.5f,1.64f,-1.35f),new(1.42f,.82f,1.15f));
   if(step==95)IndoorShot(6,"janela",new(-1.85f,1.54f,.16f),new(.82f,.85f,2.25f));
   if(step==97&&!Arg("-oldRooms"))IndoorShot(1,"gravura",new(-1.21f,1.69f,.82f),new(-3.18f,1.43f,1.13f),59);
   if(!Arg("-exercise")){if(step==100)End(0);return;}
   if(step==100)BeginUse();
   if(step>=111)Exercise(step-111);
  }
 }
}
