using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 // Isolated Editor only. Never author a pose or a save in the player's live game.
 public static class CastCheck158 {
  const string Key="Colares.Cast158";
  static bool Arg(string arg)=>Array.IndexOf(Environment.GetCommandLineArgs(),arg)>=0;
  static bool Old=>Arg("-original158");
  static string Folder=>"QA/Screenshots/Moradores158/"+(Old?"Before/":"After/");
  static readonly string[] names={"bento","celina","raimundo","luzia","antonio","francisca"};
  static void Check(bool pass,string msg){if(!pass)throw new InvalidDataException(msg);}
  public static void Run(){
   Check(Application.isBatchMode,"Use uma sessão de validação");
   if(Arg("-assemble158"))Village151.Cast158();
   Reconstruction150.Audit();
   Directory.CreateDirectory(Folder);
   if(Arg("-reel158"))Directory.CreateDirectory("QA/Recovery/Ensaio158");
   SessionState.SetBool(Key,true);
   EditorApplication.EnterPlaymode();
  }
  static Camera cam;
  static Light key,rim;
  static VillageResident10[] people;
  static Vector3[] origins;
  static Quaternion[] rotations;
  static int stage,frame;
  static double then;
  static bool fog;
  static Cinematic15 movie;
  static VillageDialogue10 dialogue;
  [InitializeOnLoadMethod] static void Load(){
   if(!Application.isBatchMode||!SessionState.GetBool(Key,false))return;
   then=EditorApplication.timeSinceStartup;
   EditorApplication.update+=Tick;
  }
  static Light Lamp(Color tint,float power){
   var l=new GameObject("Luz de ensaio").AddComponent<Light>();
   l.type=LightType.Point;l.range=5;l.intensity=power;l.color=tint;l.shadows=LightShadows.None;return l;
  }
  static void Setup(){
   movie=Object.FindAnyObjectByType<Cinematic15>();
   dialogue=Object.FindAnyObjectByType<VillageDialogue10>();
   Object.FindAnyObjectByType<Menu16>().SendMessage("Resume");movie.SendMessage("Finish");
   typeof(Cinematic15).GetField("next",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(movie,9);
   Phenomena12.Rest(360);
   var actors=Object.FindObjectsByType<VillageResident10>().OrderBy(a=>Objectives1201.ResidentIndex(a.residentName)).ToArray();
   Check(actors.Length==8,"Elenco");
   people=actors.Take(6).ToArray();
   origins=people.Select(a=>a.transform.position).ToArray();
   rotations=people.Select(a=>a.transform.rotation).ToArray();
   fog=RenderSettings.fog;RenderSettings.fog=false;
   cam=new GameObject("Ensaio de elenco").AddComponent<Camera>();
   cam.enabled=false;cam.nearClipPlane=.035f;cam.farClipPlane=9;
   cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.165f,.229f,.236f);
   key=Lamp(new Color(1,.866f,.723f),3.55f);
   rim=Lamp(new Color(.63f,.831f,1),3.25f);
   int count=0;
   foreach(var actor in people){
    var rig=actor.GetComponent<ResidentAnimation14>();var root=actor.transform;
    int i=Objectives1201.ResidentIndex(actor.residentName);
    Check(i==count++&&rig&&rig.enabled&&rig.leftKnee&&rig.rightKnee&&rig.leftElbow&&rig.rightElbow&&rig.head&&rig.torso,actor.name);
    bool current=rig.head.Find("Rosto158-"+i)!=null;
    Check(current!=Old,"Versão divergente "+actor.name);
    var renderers=actor.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled&&r.gameObject.activeInHierarchy&&r is not LineRenderer).ToArray();
    Check(renderers.All(r=>r.sharedMaterial&&r.sharedMaterial.shader.isSupported),"Materiais "+actor.name);
    Debug.Log($"RC158 {actor.residentName} renderizadores={renderers.Length} escala={root.localScale:F3}");
    if(!Old){
     var skin=actor.GetComponentInChildren<SkinnedMeshRenderer>();
     int triangles=skin.sharedMesh.triangles.Length/3;
     foreach(var part in root.GetComponentsInChildren<MeshFilter>(true))
      if(part.sharedMesh&&part.sharedMesh.name.Contains("158-")){
       Check(part.sharedMesh.GetIndexCount(0)==part.sharedMesh.vertexCount,"Índices "+part.name);
       triangles+=part.sharedMesh.triangles.Length/3;
      }
     Debug.Log($"RC158 {actor.residentName} malhas novas com acessórios={triangles} triângulos");
    }
    actor.enabled=false;
    if(!Old)typeof(VillageResident10).GetProperty("RoutineState").SetValue(actor,"Descansando");
    root.SetPositionAndRotation(new Vector3(8*i,350,0),Quaternion.identity);
   }
   Time.timeScale=1;
   if(!Old)Time.captureDeltaTime=1f/30;
  }
  static void Reel(int time){
   if(time%2==0||!Arg("-reel158"))return;
   var positions=people.Select(a=>a.transform.position).ToArray();
   try{
    for(int i=0;i<people.Length;i++)people[i].transform.position=positions[0]+Vector3.right*(i*1.31f);
    var point=positions[0]+new Vector3(3.275f,.927f,0);
    cam.orthographic=true;cam.orthographicSize=1.123f;
    Snap(-1,(time/2).ToString("000"),1296,396,point,new Vector3(2.68f,.21f,5.13f),35);
   }finally{
    cam.orthographic=false;
    for(int i=0;i<people.Length;i++)people[i].transform.position=positions[i];
   }
  }
  static void Snap(int i,string tag,int w,int h,Vector3 point,Vector3 offset,float field){
   cam.fieldOfView=field;cam.transform.position=point+offset;cam.transform.LookAt(point);
   key.transform.position=point+new Vector3(-.76f,.75f,1.12f);
   rim.transform.position=point+new Vector3(.88f,.81f,-.758f);
   var t=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32);
   var photo=new Texture2D(w,h,TextureFormat.RGB24,false);
   var old=RenderTexture.active;
   try{
    cam.targetTexture=t;cam.aspect=(float)w/h;cam.Render();cam.Render();
    RenderTexture.active=t;photo.ReadPixels(new Rect(0,0,w,h),0,0);photo.Apply();
    string path=i<0?"QA/Recovery/Ensaio158/"+tag+".png":Folder+names[i]+"-"+tag+".png";
    File.WriteAllBytes(path,photo.EncodeToPNG());
   }finally{
    cam.targetTexture=null;RenderTexture.active=old;
    RenderTexture.ReleaseTemporary(t);Object.Destroy(photo);
   }
  }
  static readonly float[] ankleArc=new float[6],speech=new float[6],reach=new float[6],kneeArc=new float[6];
  static readonly string[] tasks={"Pescando","Cuidando da varanda","Verificando o rádio","Observando a rua","Conferindo o caminho","Sentada"};
  const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
  static void CheckMesh(VillageResident10 actor){
   var body=actor.GetComponentInChildren<SkinnedMeshRenderer>();
   var bones=body.bones;
   Check(bones.Length==12&&bones.All(x=>x)&&body.sharedMesh.bindposes.Length==12,"Ossos "+actor.name);
   Check(body.sharedMesh.GetIndexCount(0)==body.sharedMesh.vertexCount,"Índices do corpo "+actor.name);
   Check(bones[10].name=="Tornozelo"&&bones[11].name=="Tornozelo","Tornozelos "+actor.name);
   var weights=body.sharedMesh.boneWeights;
   bool DrivesFoot(int foot)=>weights.Any(w=>w.boneIndex1==foot&&w.weight1>.96f||w.boneIndex0==foot&&w.weight0>.96f);
   Check(DrivesFoot(10)&&DrivesFoot(11),"Influência dos pés "+actor.name);
   Check(weights.Length==body.sharedMesh.vertexCount&&weights.All(w=>Mathf.Abs(w.weight0+w.weight1-1)<.001f&&
     w.boneIndex0<12&&w.boneIndex1<12),"Pesos "+actor.name);
   var baked=new Mesh();
   try{
    body.BakeMesh(baked);
    Check(baked.vertices.All(v=>v.sqrMagnitude<5&&v.y>-.18f),"Deformação "+actor.name);
   }finally{Object.Destroy(baked);}
  }
  static void Sequence(int time){
   for(int i=0;i<6;i++){
    var actor=people[i];
    var rig=actor.GetComponent<ResidentAnimation14>();
    var root=actor.transform;
    if(time==0){
     Check((bool)typeof(ResidentAnimation14).GetField("fitted",Hidden).GetValue(rig),"Adaptação "+actor.name);
     typeof(VillageResident10).GetProperty("RoutineState").SetValue(actor,tasks[i]);
     if(i==5){
      var anchor=(Vector3)typeof(VillageResident10).GetField("origin",Hidden).GetValue(actor);
      root.position=new Vector3(anchor.x,350,anchor.z);
     }
    }
    if(time==44)typeof(VillageResident10).GetProperty("RoutineState").SetValue(actor,"Caminhando");
    if(time>=63&&time<111)root.position+=Vector3.forward*.031f;
    if(time==111){
     typeof(VillageResident10).GetField("Recounting",Hidden).SetValue(actor,true);
     typeof(VillageResident10).GetProperty("RoutineState").SetValue(actor,"Conversando");
    }
    if(time>15&&time<44)reach[i]=Mathf.Max(reach[i],Quaternion.Angle(Quaternion.identity,rig.rightElbow.localRotation));
    var prop=rig.torso.Find("Oficio158-"+i);
    if(time==41&&i!=0&&i!=4)Check(prop&&prop.gameObject.activeSelf&&prop.localScale.x>.9f,"Ofício "+actor.name);
    if(time==93&&prop)Check(!prop.gameObject.activeSelf,"Soltar "+actor.name);
    if(time==41&&i==0)Check(rig.rightElbow.Find("Vara de pesca").gameObject.activeSelf,"Pesca");
    if(time==41&&i==5)Check(actor.AtSeat&&rig.torso.localPosition.y<.6f,"Sentada");
    if(time>=80&&time<111){
     kneeArc[i]=Mathf.Max(kneeArc[i],Quaternion.Angle(Quaternion.identity,rig.leftKnee.localRotation));
     ankleArc[i]=Mathf.Max(ankleArc[i],Quaternion.Angle(Quaternion.identity,rig.leftKnee.Find("Tornozelo").localRotation));
    }
    if(time>111)speech[i]=Mathf.Max(speech[i],-rig.head.Find("Labio158-"+i).localPosition.y);
    if(time==41||time==93||time==145){
     CheckMesh(actor);
     string tag=time==41?"servico":time==93?"passo":"conversa";
     var point=root.position+Vector3.up*(time==145?1.344f:i==5&&time==41?.79f:.93f);
     var offset=time==41?new Vector3(2.34f,.32f,2.5f):time==93?new Vector3(-2.96f,.24f,1.76f):new Vector3(-.2f,.074f,2f);
     Snap(i,tag,480,720,point,offset,35);
    }
    if(time==187){
     typeof(VillageResident10).GetField("Recounting",Hidden).SetValue(actor,false);
     Debug.Log($"RC158 {actor.residentName} cotovelo={reach[i]:F1} joelho={kneeArc[i]:F1} tornozelo={ankleArc[i]:F1} lábio={1000*speech[i]:F1}mm");
     Check(reach[i]>24&&kneeArc[i]>31&&ankleArc[i]>10&&speech[i]>.001f,"Movimento "+actor.name);
    }
   }
  }
  static readonly float[] distance=new float[6];
  static void Village(int n){
   // Run the actual village AI again. No studio lights or forced job states.
   for(int i=0;i<people.Length;i++){
    var actor=people[i];
    var root=actor.transform;
    distance[i]=Mathf.Max(distance[i],Vector3.Distance(root.position,origins[i]));
    Check(actor.isActiveAndEnabled&&root.position.y>-4,"Rotina "+actor.name);
    if(n==39){
     var rig=actor.GetComponent<ResidentAnimation14>();
     var point=rig.head.position-Vector3.up*.255f;
     Vector3 offset=root.rotation*new Vector3(-.52f,.325f,1.87f);
     foreach(float yaw in new[]{-25f,25f,0,43,-43,63,-63}){
      var dir=Quaternion.Euler(0,yaw,0)*root.forward;
      var eye=point+dir*2.1f+Vector3.up*.297f;
      var aim=rig.head.position-eye;
      if(!Physics.Raycast(eye,aim.normalized,out var hit,aim.magnitude,~0,QueryTriggerInteraction.Ignore)||hit.transform.IsChildOf(root)){
       offset=eye-point;break;
      }
     }
     Snap(i,"vila",768,808,point,offset,40);
    }
    if(n==240)Debug.Log($"RC158 vila {actor.residentName} posição relativa máxima={distance[i]:F2}m, {actor.RoutineState}");
   }
   if(n==39)Time.timeScale=3;
   if(n==240){
    Check(distance.Count(d=>d>.35f)>=3,"Deslocamento na vila");
    End(0);
   }
  }
  static void Tick(){
   try{
    if(EditorApplication.timeSinceStartup-then>215)throw new TimeoutException("Sessão");
    if(!EditorApplication.isPlaying||Time.frameCount<7||frame==Time.frameCount)return;
    frame=Time.frameCount;
    if(people==null){Setup();return;}
    if(stage<14){stage++;return;}
    int i=stage++-14;
    if(i<6){
     var root=people[i].transform;
     var focus=root.Find("Spine/Head joint").position;
     Snap(i,"rosto",640,704,focus-Vector3.up*.038f,new(-.273f,.029f,.891f),34);
     Snap(i,"perfil",512,576,focus-Vector3.up*.038f,new(.84f,.025f,.425f),34);
     Snap(i,"corpo",576,960,root.position+Vector3.up*.937f,new(-.81f,.19f,3.35f),35);
     return;
    }
    if(!Old&&i<194){Sequence(i-6);Reel(i-6);return;}
    if(i==(Old?6:194)){
     if(!Old)Time.captureDeltaTime=0;
     for(int j=0;j<6;j++){
      var actor=people[j];actor.transform.SetPositionAndRotation(origins[j],rotations[j]);actor.enabled=true;
      dialogue.SendMessage("Open",actor);Check(VillageDialogue10.Speaking==actor,"Conversa");
      dialogue.SendMessage("Close");Check(!VillageDialogue10.Speaking,"Retorno");
     }
     RenderSettings.fog=fog;
     Debug.Log("RC158 seis retratos, perfis e corpos, seis conversas");
     if(Old||!Arg("-village158")){End(0);return;}
     key.enabled=false;rim.enabled=false;cam.farClipPlane=145;
     cam.clearFlags=CameraClearFlags.Skybox;
     Time.captureDeltaTime=1f/24;
    }else if(!Old&&i>194)Village(i-194);
   }catch(Exception e){Debug.LogException(e);End(1);}
  }
  static void End(int result){
   Time.captureDeltaTime=0;Time.timeScale=1;
   SessionState.EraseBool(Key);EditorApplication.update-=Tick;
   Debug.Log("RC158 saída "+result);
   EditorApplication.Exit(result);
  }
 }
}
