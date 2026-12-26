using System.Collections;
using System.Linq;
using UnityEngine;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static IEnumerator Neighbors16(Menu16 menu,bool again){
   const string key="Colares.Vizinhos16";
   if(again){
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 26;
    Debug.Log("RC16 reabertura "+Campaign163.GetInt(key));
    Assert(Campaign163.GetInt(key)==(Arg("-alt16")?59:46),"Reabrir decisões");
    yield return K.Tab;yield return 9;
    var journal=Object.FindAnyObjectByType<Notebook107>();
    journal.SendMessage("Section",3);yield return 15;
    Assert(Notebook107.IsOpen&&Read<int>(journal,"tab")==3,"Entrevistas");
    Frame("caderno");yield return 6;
    for(int i=1;i<=5;i++){
     yield return K.DownArrow;yield return 8;
     Frame("caderno-"+i);yield return 3;
    }
    yield return K.Escape;yield return 9;
    if(Arg("-passo16")){
     var path=new Bounds(new Vector3(4.41f,1.37f,-65.14f),new Vector3(2.46f,.92f,1.72f));
     foreach(var piece in Object.FindObjectsByType<MeshRenderer>()){
      if(!piece.enabled||!piece.bounds.Intersects(path)||!piece.TryGetComponent<MeshFilter>(out var part)||!part.sharedMesh)continue;
      var mesh=part.sharedMesh;
      int n=mesh.isReadable?mesh.vertices.Count(v=>path.Contains(part.transform.TransformPoint(v))):-1;
      if(Arg("-limpo16")&&mesh.name=="Beira")Assert(n==0,"Folhas no acesso");
      Debug.Log($"RC16 faixa {piece.transform.root.name}/{piece.name} {mesh.name} vértices={n} centro={piece.bounds.center} tamanho={piece.bounds.size}");
     }
     var witness=Object.FindObjectsByType<VillageResident10>().Single(n=>n.residentName=="Raimundo");
     var weather=Object.FindAnyObjectByType<AtmosphericWeather26>();
     typeof(AtmosphericWeather26).GetMethod("RestoreClock",Hidden).Invoke(weather,new object[]{.5f});
     weather.cycleSeconds=60000;weather.intensity=.05f;
     eye=InteractionFocus120.View();Assert(eye,"Câmera após o caderno");
     var step=visitor.GetComponent<CharacterController>();
     Time.captureDeltaTime=.1f;
     Position(new(0,.1f,-73),new(6.68f,1.35f,-65.6f));step.enabled=true;
     var threshold=new Vector3(6.72f,0,-65.72f);
     for(int j=0;j<580&&Vector3.Distance(witness.transform.position,threshold)>.29f;j++)yield return 1;
     Assert(Vector3.Distance(witness.transform.position,threshold)<.3f,"Chegar à varanda");
     yield return 4;
     Debug.Log($"RC16 porta {witness.transform.position} {witness.RoutineState}");
     Position(new(4.26f,.09f,-64.78f),new(6.68f,1.11f,-65.6f));step.enabled=true;
     yield return 10;Frame("caminho");yield return 3;
     Position(new(4.87f,.09f,-64.79f),new(6.68f,1.34f,-65.6f));step.enabled=true;
     yield return 8;yield return K.E;yield return 55;
     Debug.Log("RC16 encontro "+VillageDialogue10.Speaking);
     if(Arg("-limpo16"))Assert(VillageDialogue10.Speaking==witness,"E na entrada de casa");
     Frame("revisita");yield return 4;
     if(VillageDialogue10.Speaking)yield return K.Escape;
    }
    yield break;
   }
   bool sandbox=!Arg("-alt16");
   typeof(Menu16).GetProperty("FreeExploration").SetValue(null,sandbox);
   typeof(Menu16).GetField("free",Hidden).SetValue(menu,sandbox);
   Debug.Log("RC16 exploração livre "+Menu16.FreeExploration);
   Arrival159.Skip();Phenomena12.Rest(3000);
   var director=Object.FindAnyObjectByType<AnomalyDirector>();
   if(director)director.enabled=false;
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   var motor=visitor.GetComponent<CharacterController>();
   var crowd=Object.FindObjectsByType<VillageResident10>().OrderBy(p=>Objectives1201.ResidentIndex(p.residentName)).ToArray();
   var talk=Object.FindAnyObjectByType<VillageDialogue10>();
   Assert(crowd.Length==8,"Elenco");
   void Pose(Vector3 p,Vector3 look){
    Position(p,look);motor.enabled=true;Physics.SyncTransforms();
   }
   void Climate(float hour,float shower){
    typeof(AtmosphericWeather26).GetMethod("RestoreClock",Hidden).Invoke(sky,new object[]{hour});
    sky.cycleSeconds=60000;
    sky.intensity=shower;
    typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden).SetValue(sky,shower);
    typeof(AtmosphericWeather26).GetField("nextWeather",Hidden).SetValue(sky,10000f);
   }
   bool alt=Arg("-alt16");
   IEnumerator Visit(int i,string moment,bool starter,bool rain=false){
    var actor=crowd[i];
    for(int turn=0;turn<8;turn++){
     var at=actor.transform.position;
     var offset=Quaternion.Euler(0,45*turn+(i==2?24:i==3?-45:0),0)*(i==0?Vector3.right:Vector3.left);
     Pose(at+offset*1.98f+Vector3.up*.08f,at+Vector3.up*(actor.AtSeat?1.06f:1.37f));
     yield return 4;
     if(InteractionFocus120.Target()==actor)break;
    }
    Debug.Log($"RC16 foco {moment} {actor.residentName} {InteractionFocus120.Target()}");
    Assert(InteractionFocus120.Target()==actor,"Foco "+actor.residentName);
    yield return K.E;yield return 15;
    Assert(VillageDialogue10.Speaking==actor,"Abrir conversa "+i);
    if(rain){
     float end=Time.unscaledTime+1.24f;
     while(Time.unscaledTime<end)yield return 2;
     var greeting=Read<string[]>(talk,"lines")[0];
     Debug.Log("RC16 lembrança "+Lex.Show(greeting));
     Assert(greeting==Lex.Key(alt?"Life16.other0":"Life16.later0"),"Reconhecer ajuda ao neto");
     Frame("lembranca");yield return 4;
    }
    IEnumerator Topics(){
     for(int j=0;j<8&&!Read<bool>(talk,"choosing");j++){yield return K.E;yield return 6;}
     Assert(Read<bool>(talk,"choosing"),"Assuntos "+i);
    }
    IEnumerator Pick(int index){
     for(int j=0;j<17&&Read<int>(talk,"choice")!=index;j++){yield return K.DownArrow;yield return 3;}
     Assert(index>=0&&Read<int>(talk,"choice")==index,"Assunto "+index);
     yield return K.E;yield return 6;
    }
    var sequence=Topics();while(sequence.MoveNext())yield return sequence.Current;
    if(Read<bool>(talk,"askingHull")){
     sequence=Pick(2);while(sequence.MoveNext())yield return sequence.Current;
    }
    int index=rain?Read<string[]>(talk,"topics").Length-2:starter?Read<string[]>(talk,"topics").Length-3:Read<int>(talk,"neighborIndex");
    sequence=Pick(index);while(sequence.MoveNext())yield return sequence.Current;
    if(!rain){
     Assert(Read<bool>(talk,starter?"trying":"suggesting"),"Escolhas "+i);
     int before=Campaign163.GetInt(key);
     if(i==1){
      sequence=Pick(2);while(sequence.MoveNext())yield return sequence.Current;
      Assert(before==Campaign163.GetInt(key)&&Read<int>(talk,"neighborIndex")==index,"Adiar");
      sequence=Pick(index);while(sequence.MoveNext())yield return sequence.Current;
     }
     yield return 9;
     Frame("escolha-"+i);yield return 4;
     sequence=Pick((i==2||i==0)^alt?1:0);while(sequence.MoveNext())yield return sequence.Current;
     Assert(before==Campaign163.GetInt(key),"Conclusão antecipada "+i);
     if(starter){
      for(int j=0;j<2&&Read<int>(talk,"page")==0;j++){yield return K.E;yield return 5;}
      Assert(Read<int>(talk,"page")==1,"Segunda fala "+i);
     }
    }
    float reveal=Time.unscaledTime+1.22f;
    while(Time.unscaledTime<reveal)yield return 2;
    var line=Read<string[]>(talk,"lines")[Read<int>(talk,"page")];
    Debug.Log($"RC16 fala {moment} {i} {Lex.Show(line)}");
    Assert(!Lex.Show(line).Contains("Life16."),"Localização");
    if(rain)Assert(line==Lex.Key("Life16.rain"+i),"Fala da chuva");
    if(!starter&&!rain)Assert(Read<int>(talk,"resolvePair")>=0,"Resposta do vizinho");
    Frame((rain?"chuva-fala-":"conversa-")+i);yield return 4;
    sequence=Topics();while(sequence.MoveNext())yield return sequence.Current;
    yield return K.Escape;yield return 11;
    Assert(!VillageDialogue10.Speaking,"Sair "+i);
    Debug.Log($"RC16 decisão {moment} id={i} estado={Campaign163.GetInt(key)}");
   }
   var street=GameObject.Find("Village homes").transform;
   foreach(Transform t in street)if(t.name.StartsWith("Casa "))
    Debug.Log($"RC16 casa {t.name} centro={t.position} acesso={t.TransformPoint(0,0,-6.28f)}");
   foreach(var person in crowd)
    Debug.Log($"RC16 pessoa {person.residentName} início={Read<Vector3>(person,"origin")} rumo={person.destination}");
   Time.captureDeltaTime=.1f;Climate(0,.06f);
   yield return 5;
   foreach(int id in new[]{1,3,9,2,6,12}){
    var t=street.Find("Casa "+id);
    Pose(t.TransformPoint(0,.12f,-10),t.TransformPoint(0,1.52f,-3.3f));
    yield return 9;Frame("casa-"+id);yield return 4;
   }
   int social=0,walked=0;
   bool pair=false;
   foreach(string period in new[]{"dia","tarde","noite","chuva"}){
    Climate(period=="noite"?.5f:period=="tarde"?.25f:0,period=="chuva"?.94f:.05f);
    Pose(new(0,.16f,-75),new(0,1.3f,-57));yield return 7;
    social=walked=0;
    var last=crowd.Select(x=>x.transform.position).ToArray();
    var distance=new float[8];var worst=new float[8];var stationary=new int[8];
    var activity=new System.Collections.Generic.HashSet<string>[8];
    for(int i=0;i<8;i++)activity[i]=new();
    for(int tick=0;tick<(period=="dia"?830:520);tick++){
     for(int i=0;i<crowd.Length;i++){
      var person=crowd[i];
      Vector3 here=person.transform.position;
      float move=Vector3.Distance(last[i],here);
      if(move>.003f)walked|=1<<i;
      worst[i]=Mathf.Max(worst[i],move);
      distance[i]+=move;last[i]=here;
      if(person.StreetLine!=null)social|=1<<i;
      activity[i].Add(person.RoutineState);
      if(!pair&&person.StreetLine!=null){
       var mate=Read<VillageResident10>(person,"partner");
       var center=(here+mate.transform.position)*.5f;
       var axis=Vector3.Cross(Vector3.up,(here-center).normalized);
       Pose(center+axis*3.43f+Vector3.up*.13f,center+Vector3.up*1.22f);
       yield return 6;Frame("vizinhos");yield return 3;pair=true;
       last=crowd.Select(x=>x.transform.position).ToArray();
      }
     }
     yield return 1;
    }
    for(int i=0;i<8;i++)
     Debug.Log($"RC16 {period} id={i} posição={last[i]} percurso={distance[i]:F1} salto={worst[i]:F2} ações={string.Join("/",activity[i])}");
    Debug.Log($"RC16 clima {period} sol={sky.Daylight:F2} chuva={sky.intensity:F2} contatos={social:X} movimento={walked:X}");
    if(period=="dia")Assert(walked==255&&social!=0,"Movimento e encontros");
    if(period=="chuva"){
     var houses=typeof(AtmosphericWeather26).GetField("village",Hidden).GetValue(sky);
     foreach(int m in new[]{0,1,2,4,5}){
      bool covered=(bool)houses.GetType().GetMethod("UnderCover").Invoke(houses,new object[]{last[m]+Vector3.up*1.57f});
      Debug.Log($"RC16 cobertura {m} {covered}");
      Assert(covered,"Abrigo "+m);
     }
    }
    foreach(int i in period switch{"dia"=>new[]{0,1,6},"tarde"=>new[]{3,5},"noite"=>new[]{2,4},_=>new[]{0,1,5}}){
     var t=crowd[i].transform;
     Pose(t.position+(i==0?new Vector3(3.1f,.12f,.37f):i==2?new Vector3(-2.42f,.12f,.82f):new Vector3(-3.25f,.12f,-.55f)),t.position+Vector3.up*1.14f);
     yield return 11;Frame(period+"-"+i);yield return 3;
    }
    foreach(int i in period switch{"dia"=>new[]{0,3},"tarde"=>new[]{5,1},"noite"=>new[]{2},_=>new[]{4,0}}){
     bool rain=period=="chuva"&&i==0;
     var visit=Visit(i,period,i is 0 or 3 or 5,rain);
     while(visit.MoveNext())yield return visit.Current;
    }
   }
   Assert(Campaign163.GetInt(key)==(alt?59:46),"Combinação");
   Pose(new(0,.16f,-75),new(0,1.3f,-57));yield return 30;
   for(int k=0;k<360&&Campaign163.Pending;k++)yield return 1;
   Debug.Log($"RC16 fim salvo={!Campaign163.Pending} slot={Campaign163.Active}");
   Assert(!Campaign163.Pending,"Autosave");

  }
 }
}
