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
  static InteractiveProp17[] cranks;
  static AudioSource[] spatial;
  static int runs,heard,moved;
  static string expectedEffect;
  static float workPeak;
  static bool ClearSpot(Transform room,Transform target,Component paper=null,int doc=-1){
   var player=visitor.GetComponent<CharacterController>();
   Vector3 point=target.position;
   for(int ring=0;ring<3;ring++)for(int k=0;k<24;k++){
    var foot=point+room.rotation*Quaternion.Euler(0,k*15-90,0)*Vector3.forward*(.86f+.36f*ring);
    foot.y=room.position.y+.036f;
    var local=room.InverseTransformPoint(foot);
    if(Mathf.Abs(local.x)>2.98f||Mathf.Abs(local.z)>2.58f)continue;
    float r=player.radius;
    if(Physics.CheckCapsule(foot+Vector3.up*r,foot+Vector3.up*(player.height-r),r,~0,QueryTriggerInteraction.Ignore))continue;
    Position(foot,point);
    if(paper==inv){if(inv.Aim(eye)==doc)return true;continue;}
    if(paper is RadioInteraction29 radio){if((bool)typeof(RadioInteraction29).GetMethod("Aim",Hidden).Invoke(radio,new object[]{eye})&&Read<RadioBroadcast29>(radio,"nearby").transform==target)return true;continue;}
    if(Physics.Raycast(eye.transform.position,eye.transform.forward,out var hit,2.8f,~0,QueryTriggerInteraction.Ignore)&&
       hit.transform.IsChildOf(target))return true;
   }
   return false;
  }
  static void CheckAnchors(){
   int papers=0,radios=0,sofas=0;
   var optional=OptionalArchive68.Current;
   var signals=Object.FindAnyObjectByType<RadioInteraction29>();
   Physics.SyncTransforms();
   foreach(var r in residences){
    var table=r.Find("Dining table");
    var chair=r.Find("Wooden chair");
    var seat=r.Find("RC83 Period interiors/Upholstered bench");
    var tv=r.Find("RC98 Period details/Vintage CRT television");
    Assert(Vector3.Dot((table.position-chair.position).normalized,-chair.forward)>.995f,"Cadeira "+r.parent.name);
    if(tv){
     Assert(Vector3.Dot(-tv.forward,(seat.position-tv.position).normalized)>.999f&&Vector3.Dot(seat.forward,tv.forward)<-.999f,"Sofá");
     sofas++;
    }
    if(ClearSpot(r,r.Find("Period radio"),signals))radios++;
    else Debug.Log("RC159 rádio sem acesso "+r.parent.name);
    foreach(var d in Enumerable.Range(0,inv.Length).Select(inv.Item).Concat(optional.documents)){
     var p=r.InverseTransformPoint(d.position);
     if(Mathf.Abs(p.x)>=3.36f||Mathf.Abs(p.z)>=3.1f)continue;
     if(p.x>0){
      var q=table.InverseTransformPoint(d.position);
      Assert(Mathf.Abs(q.y-.82f)<.025f&&Mathf.Abs(q.x)<.735f&&Mathf.Abs(q.z)<.432f,"Bilhete fora da mesa "+d);
     }
     int i=System.Array.IndexOf(optional.documents,d);
     if(ClearSpot(r,d,i>=0?(Component)optional:inv,i>=0?-1:Enumerable.Range(0,inv.Length).First(n=>inv.Item(n)==d)))papers++;
     else Debug.Log("RC159 sem alcance "+d.name+" "+r.parent.name);
    }
   }
   Debug.Log($"RC159 visadas de pé papéis={papers}/7 rádios={radios}/13 pares CRT={sofas}");
   if(papers!=7||radios!=13||sofas==0)failures++;
  }
  static int readBack;
  static void ReadNotes(int t){
   int id=t/16+1,age=t%16;
   var book=OptionalArchive68.Current;
   var doc=book.documents[7+id];
   if(age==0){
    Time.timeScale=1;
    if(!ClearSpot(Room(id),doc,book))Debug.Log($"RC159 bilhete sem posição {id}");
   }
   if(age==2&&InteractionFocus120.Target()==book)KeyPress(Controls159.Binding(Cmd.Use));
   if(age==4||age==11)KeyPress();
   if(age==7){
    if(OptionalArchive68.IsOpen&&Read<int>(book,"selected")==7+id&&book.Has(7+id))readBack|=1<<(id-1);
    if(id==2){
     var r=Room(id);
     var center=r.Find("Dining table").position;
     Shot("bilhete",r.TransformPoint(.845f,1.613f,-1.332f),center+Vector3.up*.891f,65);
    }
   }
   if(age==9&&OptionalArchive68.IsOpen)KeyPress(Controls159.Binding(Cmd.Close));
   if(age==15){
    if(OptionalArchive68.IsOpen||Time.timeScale==0){failures++;Debug.Log("RC159 saída do registro "+id);}
    if(id==3){
     Debug.Log($"RC159 registros opcionais lidos e fechados com E e Esc={readBack:X}");
     if(readBack!=7)failures++;
     Time.timeScale=3;
    }
   }
  }
  static void Mechanism(int t){
   if(t<48){ReadNotes(t);return;}
   t-=48;
   int index=t/36,age=t%36;
   if(index>=cranks.Length){Exercise(t-cranks.Length*36);return;}
   var device=cranks[index];
   if(age==0){
    currentRoom=residences.First(r=>device.transform.IsChildOf(r));
    workPeak=0;
    expectedEffect=Read<AmbientSound130.Cue>(device,"crankSound").ToString();
    if(!ClearSpot(currentRoom,device.transform))Debug.Log("RC159 sem posição para "+device.label+" "+currentRoom.parent.name);
   }
   if(age==2){
    if(index==0){
     var pool=spatial.Where(a=>a&&a.name.StartsWith("Voz ambiental ")).ToArray();
     for(int request=0;request<pool.Length;request++)
      AmbientSound130.Play(AmbientSound130.Cue.Brejo,AmbientSound130.Bus.Natureza,eye.transform.position+Vector3.forward,.02f,true);
     int busy=pool.Count(a=>a.isPlaying);
     Debug.Log($"RC159 fontes ambientais ocupadas ao girar o primeiro mecanismo {busy}/{pool.Length}");
     Assert(pool.Length==8&&busy==8,"Ensaio de concorrência de som");
    }
    if(InteractionFocus120.Target()!=device){
     Debug.Log($"RC159 manivela {index} alvo {InteractionFocus120.Target()}");failures++;
    }else KeyPress(Controls159.Binding(Cmd.Use));
   }
   if(age==4)KeyPress();
   if(age>3&&age<24){
    if(device.Turning&&Quaternion.Angle(device.transform.localRotation,Quaternion.identity)>4)moved|=1<<index;
    foreach(var a in spatial){
     if(!a||!a.isPlaying||!a.clip||a.spatialBlend!=1||!a.outputAudioMixerGroup||a.outputAudioMixerGroup.name!="Efeitos"||
        (a.transform.position-device.transform.position).sqrMagnitude>.001f)continue;
     if(a.name!="Mecanismo da bancada"||a.clip.name!=expectedEffect||a.timeSamples<=0)continue;
     workPeak=Mathf.Max(workPeak,Maximum(a));
    }
   }
   if(age==35){
    if(workPeak>.000001f)heard|=1<<index;
    if(!device.Turning&&device.transform.localRotation==Quaternion.identity)runs++;
    Debug.Log($"RC159 oficina {currentRoom.parent.name} {device.label} pico={workPeak:F6} giro={moved:X}");
    if(index==12){
     Debug.Log($"RC159 mecanismos={runs} movidos={moved:X} ouvidos={heard:X}");
     if(moved!=8191||heard!=8191||runs!=13)failures++;
    }
   }
  }
  static void BeginUse(){
   Assert(Application.productName=="ControlsQA159","Somente no projeto isolado de QA");
   var config=Object.Instantiate(InputSystem.settings);
   config.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
   config.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
   InputSystem.settings=config;
   keyboard=InputSystem.AddDevice<Keyboard>();keyboard.MakeCurrent();
   var parts=Object.FindObjectsByType<InteractiveProp17>();
   cranks=parts.Where(p=>p.kind==Kind.Crank).ToArray();
   Assert(cranks.Length==13,"Manivelas");
   spatial=Object.FindObjectsByType<AudioSource>();
   CheckAnchors();
   usable=parts.Where(p=>p.kind==Kind.Lid).OrderBy(p=>p.label).ToArray();
   Assert(usable.Length==13&&usable.Select(ReportKey).Distinct().Count()==13,"Arcas e chaves por casa");
   Assert(usable.Select(p=>p.label).Distinct().Count()==4,"Ofícios");
   int total=0;
   foreach(var r in residences){
    var furnishings=r.Find("Enxoval da casa");
    Assert(furnishings,"Montagem em "+r.parent.name);
    var meshes=furnishings.GetComponentsInChildren<MeshFilter>();
    Assert(meshes.Length==11&&meshes.All(m=>m.sharedMesh&&m.sharedMesh.vertexCount>0&&
     m.GetComponent<Renderer>().sharedMaterial.shader.isSupported),"Malha ou material em "+r.parent.name);
    total+=meshes.Length;
    var marker=r.TransformPoint(-.53f,.015f,2.48f);
    var station=parts.FirstOrDefault(p=>p.kind==Kind.Drawer&&(p.transform.parent.position-marker).sqrMagnitude<.01f);
    Assert(station&&station.transform.Find("Gaveta de talheres"),"Balcão em "+r.parent.name);
   }
   Debug.Log($"RC159 {total} detalhes de sala e cozinha, {usable.Length} chaves, {residences.Length} balcões");
   var other=parts.Where(p=>p.kind!=Kind.Lid&&p.kind!=Kind.Crank&&p.transform.parent.name=="RC17 interactive cabinet").OrderBy(p=>p.kind);
   usable=usable.Concat(other).ToArray();
   Assert(usable.Length==65&&usable.GroupBy(p=>p.kind).All(g=>g.Count()==13),"Posto incompleto");
   foreach(var u in usable)if(u.IsOpen)u.Toggle();
   Time.timeScale=3;
  }
  static void Exercise(int frame){
   int index=frame/24,tick=frame%24;
   if(index>=usable.Length){
    if(Arg("-thresholds")&&frame-usable.Length*24<residences.Length*64){
     WalkIn(frame-usable.Length*24);return;
    }
    Debug.Log($"RC159 pares por {Controls159.Label(Cmd.Use)}={tested} falhas={failures} investigação={inv.Total}");
    if(Arg("-seedLids")){
     foreach(var u in usable.Where(p=>p.kind==Kind.Lid&&(p.transform.IsChildOf(Room(2))||p.transform.IsChildOf(Room(7)))))
      if(!u.IsOpen)u.Toggle();
     Debug.Log("RC159 arcas 2 e 7 salvas abertas no QA");
    }
    if(Arg("-thresholds"))Debug.Log($"RC159 entradas a pé {walked}/{residences.Length}");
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
  static HouseDoor91 entry;
  static int walked;
  // Each run starts on the veranda. Only FoundationPlayer.Move can carry
  // Miguel over the sill. Never directly change the door angle or open state.
  static void WalkIn(int frame){
   int age=frame%64;
   var r=residences[frame/64];
   if(age==0){
    Time.timeScale=1;
    entry=r.parent.GetComponentsInChildren<HouseDoor91>().First(d=>d.transform.Find("Door"));
    var panel=entry.transform.Find("Door").GetComponent<Collider>();
    var spot=r.TransformPoint(.33f,.085f,-4.67f);
    Position(spot,panel.bounds.center);
    typeof(FoundationPlayer).GetField("vertical",Hidden).SetValue(visitor,0f);
    typeof(FoundationPlayer).GetField("velocity",Hidden).SetValue(visitor,Vector3.zero);
    visitor.GetComponent<CharacterController>().enabled=true;visitor.enabled=true;
   }
   if(age==3){
    if(InteractionFocus120.Target()==entry)KeyPress(Controls159.Binding(Cmd.Use));
    else Debug.Log($"RC159 {r.parent.name} na varanda encontrou {InteractionFocus120.Target()}");
   }
   if(age==5)KeyPress();
   if(age==24){
    visitor.transform.rotation=r.rotation;
    KeyPress(Controls159.Binding(Cmd.Forward));
   }
   if(age==55)KeyPress();
   if(age==63){
    var p=r.InverseTransformPoint(visitor.transform.position);
    float swing=Read<float>(entry,"amount");
    if(swing>.78f&&p.z>-.985f&&Mathf.Abs(p.x)<.72f&&Mathf.Abs(p.y)<.21f)walked++;
    else{
     failures++;
     Debug.Log($"RC159 soleira {r.parent.name} p={p:F2} giro={swing:F2} obstáculo={Read<Collider>(entry,"blocker")}");
    }
    visitor.GetComponent<CharacterController>().enabled=false;visitor.enabled=false;
   }
  }
  static void Survey(){
   var r=Room(1);
   var lines=new System.Collections.Generic.List<string>();
   foreach(var t in r.GetComponentsInChildren<Transform>()){
    if(t.TryGetComponent<Renderer>(out var m)&&m.enabled){
     var bounds=m.bounds;
     lines.Add($"{t.parent.name}/{t.name} {r.InverseTransformPoint(bounds.center):F3} {bounds.size.z:F3} {bounds.size.y:F3} {bounds.size.x:F3} {t.localEulerAngles.y:F1}");
    }
   }
   File.WriteAllLines("QA/shape.tmp",lines);
   lines.Clear();
   foreach(var box in Physics.OverlapBox(r.TransformPoint(0,1,0),new(3.35f,1.15f,3.1f),r.rotation)){
    var t=box.transform;
    lines.Add($"{t.parent?.name}/{t.name} {r.InverseTransformPoint(box.bounds.center):F2} {box.bounds.size.z:F2} {box.bounds.size.y:F2} {box.bounds.size.x:F2} {box.isTrigger}");
   }
   File.WriteAllLines("QA/collisions.tmp",lines);
   lines.Clear();
   foreach(var room in residences){
    var signals=Object.FindAnyObjectByType<OptionalArchive68>();
    foreach(var d in Enumerable.Range(0,16).Select(inv.Item).Concat(signals.documents)){
     var p=room.InverseTransformPoint(d.position);
     if(Mathf.Abs(p.x)<3.36f&&Mathf.Abs(p.z)<3.1f)
      lines.Add($"{room.parent.name} {d.parent?.name}/{d.name} {p:F2}");
    }
    lines.Add($"{room.parent.name} {room.position:F2} {room.eulerAngles.y:F0}");
   }
   File.WriteAllLines("QA/anchors.tmp",lines);
  }
  static void PlanAlbum(){
   if(step==3)Survey();
   if(Arg("-verifyLids")&&step==4&&Arg("-exercise")&&Application.productName=="ControlsQA159"){
    foreach(var u in Object.FindObjectsByType<InteractiveProp17>().Where(p=>p.kind==Kind.Lid)){
     bool expected=u.transform.IsChildOf(Room(2))||u.transform.IsChildOf(Room(7));
     float rise=u.transform.TransformDirection(Vector3.back).y;
     Assert(u.IsOpen==expected&&(expected?rise>.95f:Mathf.Abs(rise)<.01f),"Restauração "+u);
     if(u.IsOpen)u.Toggle();
    }
    Debug.Log("RC159 estados de 13 arcas restaurados após reinício");
   }

   if(step==45)IndoorShot(1,"costura",new(.18f,1.57f,-2.53f),new(.35f,.97f,1.38f),69);
   if(step==50)IndoorShot(2,"pesca",new(.06f,1.58f,-2.53f),new(-.36f,1.02f,1.05f),70);
   if(step==55)IndoorShot(3,"cafe",new(.09f,1.54f,-2.56f),new(.52f,1.05f,1.25f),70);
   if(step==60)IndoorShot(5,"farinha",new(.06f,1.58f,-2.53f),new(-.36f,1.02f,1.05f),70);
   if(step==65)IndoorShot(6,"varanda",new(0,1.59f,1.69f),new(-.35f,.91f,-1.62f),78);
   if(step==70)IndoorShot(7,"alcova",new(.19f,1.53f,-1.25f),new(-1.91f,1.03f,1.37f),76);
   if(step==75)IndoorShot(10,"mesa",new(-.21f,1.55f,-1.28f),new(1.72f,.97f,1.16f),67);
   if(step>=81&&step<=96&&step%4==1&&!Arg("-oldPlans")){
    int home=new[]{2,1,3,5}[(step-81)/4];
    var r=Room(home);
    var target=r.GetComponentsInChildren<InteractiveProp17>().First(p=>p.kind==Kind.Crank).transform;
    var point=target.parent.position+Vector3.up*1.24f;
    Shot("trabalho"+home,point+r.TransformVector(-1.55f,.198f,-.398f),point,66);
   }
   if(step==80)IndoorShot(13,"sala",new(-.06f,1.48f,1.36f),new(1.5f,.97f,-1.46f),70);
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
   if(Arg("-plans")&&step<100){
    PlanAlbum();
    return;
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
   if(step>=111)Mechanism(step-111);
  }
 }
}
