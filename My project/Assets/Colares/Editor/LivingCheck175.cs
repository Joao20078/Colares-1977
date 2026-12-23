using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object=UnityEngine.Object;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  // Repeat the original camera positions in a dedicated QA slot. Check the top
  // surface, omitting the hem that hangs vertically over the footboard.
  static IEnumerator Linen175(){
   var motor=visitor.GetComponent<CharacterController>();
   var inv=Object.FindAnyObjectByType<Investigation11>();
   int prior=inv.collected;
   int next=Read<int>(film,"next");
   Assert(!film.Playing,"Visita sem filme ativo");
   typeof(Cinematic15).GetField("next",Hidden).SetValue(film,9);
   Phenomena12.Rest(600);
   visitor.enabled=false;motor.enabled=false;
   try{
    foreach(int id in new[]{11,1}){
     var room=GameObject.Find($"Village homes/Casa {id}/RC06 Interior").transform;
     var sheet=room.Find("Enxoval da casa/Lençol sobre a cama");
     inv.collected=id==11?0:12;
     Position(room.TransformPoint(-.45f,-.04f,-1.37f),room.TransformPoint(-2.48f,1.49f,1.09f));
     yield return 15;
     float height=sheet.GetComponent<MeshFilter>().sharedMesh.vertices.Where(v=>v.y>.4f)
       .Min(v=>room.InverseTransformPoint(sheet.TransformPoint(v)).y);
     Debug.Log($"RC175 casa {id} lençol ativo={sheet.gameObject.activeInHierarchy} altura mínima do tampo={height:F4} m");
     Assert(sheet.gameObject.activeInHierarchy&&height>.62f&&height<.63f,"Lençol apoiado acima da colcha");
     Assert(!film.Playing&&eye.isActiveAndEnabled,"Câmera de gameplay no quarto "+id);
     Frame(id==11?"quarto-11":"desocupada");yield return 6;
     Position(room.TransformPoint(-1.54f,.24f,-.48f),room.TransformPoint(-2.33f,.57f,.72f));
     yield return 8;Frame("tecido-"+id);yield return 5;
    }
   }finally{
    inv.collected=prior;
    typeof(Cinematic15).GetField("next",Hidden).SetValue(film,next);
    visitor.enabled=true;motor.enabled=true;
   }
  }
  static IEnumerator Studies175(Transform[] rooms){
   var motor=visitor.GetComponent<CharacterController>();
   var listener=Object.FindObjectsByType<AudioListener>().Count(a=>a.isActiveAndEnabled);
   var sources=Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include);
   Debug.Log("RC175 sem grupo "+string.Join(", ",sources.Where(a=>!a.outputAudioMixerGroup).Select(a=>a.name+"="+a.isPlaying)));
   Debug.Log($"RC175 áudio ouvintes={listener} fontes={sources.Length} em reprodução={sources.Count(a=>a.isPlaying)} roteadas={sources.Count(a=>a.outputAudioMixerGroup)} sem clip fixo={sources.Count(a=>!a.clip)} falhas={sources.Count(a=>a.clip&&a.clip.loadState==AudioDataLoadState.Failed)}");
   Assert(listener==1&&!sources.Any(a=>a.clip&&a.clip.loadState==AudioDataLoadState.Failed),"Fontes da vila");
   yield return K.F;yield return 31;Frame("lanterna");yield return 4;
   yield return K.F;yield return 12;
   yield return K.P;yield return 30;Frame("maquina");yield return 5;
   yield return K.P;yield return 20;
   visitor.enabled=false;motor.enabled=false;
   foreach(var r in rooms){
    Position(r.TransformPoint(-1.98f,-.084f,1.12f),r.TransformPoint(-3.05f,1.58f,1.12f));
    yield return 7;Frame("familia-"+r.parent.name.Split(' ')[1]);yield return 4;
    Position(r.TransformPoint(-.45f,-.04f,-1.37f),r.TransformPoint(-2.48f,1.49f,1.09f));
    yield return 7;Frame("quarto-"+r.parent.name.Split(' ')[1]);yield return 4;
   }
   if(!Arg("-studies175")){
    var kit=Resources.Load<Keepsakes175>("Colares/Memorias175");
    var manager=Object.FindAnyObjectByType<Interaction17>();
    var events=Object.FindAnyObjectByType<Investigation11>();
    var poses=rooms.Select(t=>t.Find("Enxoval da casa/Porta-retrato de cedro")).ToArray();
    Assert(kit&&poses.Length==13&&poses.All(t=>t)&&kit.paper.Where(t=>t).Distinct().Count()==13,"Retratos nas treze casas");
    var test=rooms.Single(r=>r.parent.name=="Casa 1");
    int before=events.collected;
    try{
     events.collected=12;
     Position(test.TransformPoint(-.45f,-.04f,-1.37f),test.TransformPoint(-2.48f,1.49f,1.09f));
     yield return 10;Frame("desocupada");yield return 4;
     int sheets=rooms.Count(r=>r.Find("Enxoval da casa/Lençol sobre a cama").gameObject.activeSelf);
     Debug.Log($"RC175 13 retratos, camas cobertas no capítulo 7={sheets}");
     Assert(sheets==8,"Mudanças por capítulo");
    }finally{events.collected=before;}
    yield return 5;
    Assert(rooms.Count(r=>r.Find("Enxoval da casa/Lençol sobre a cama").gameObject.activeSelf)==2,"Voltar ao início");
    Position(test.TransformPoint(-1.98f,-.084f,1.12f),test.TransformPoint(-3.05f,1.58f,1.12f));
    yield return 5;
    var select=typeof(Interaction17).GetMethod("Portrait",Hidden);
    int id=(int)select.Invoke(manager,new object[]{eye});
    Debug.Log($"RC175 enquadramento casa 1={id}");
    Assert(id==1,"Visada de família");
    yield return K.P;yield return 26;
    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 2;
    InputSystem.QueueStateEvent(mouse,new MouseState());yield return 15;
    Debug.Log($"RC175 fotografia={Campaign163.Photos().Count()} visor={PhotoArchive45.UsingCamera}");
    Frame("retrato");yield return 6;
    Assert(Campaign163.Photos().Any(x=>x.EndsWith("-home1.png")),"Negativo da família no slot");
    if(PhotoArchive45.UsingCamera)yield return K.P;
    yield return 8;
    yield return K.Tab;yield return 8;
    for(int i=0;i<4;i++){yield return K.RightArrow;yield return 5;}
    Frame("lembranca");yield return 6;
    if(Notebook107.IsOpen)yield return K.Escape;
    yield return 12;
   }
   visitor.enabled=true;motor.enabled=true;
  }
 }
}
