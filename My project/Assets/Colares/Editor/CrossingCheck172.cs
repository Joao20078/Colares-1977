using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Object=UnityEngine.Object;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static string Name172(Transform t)=>t.parent?Name172(t.parent)+"/"+t.name:t.name;
  static void Survey172(bool old){
   var data=new List<string>();
   var solids=Object.FindObjectsByType<Collider>();
   foreach(var hit in solids){
    if(!hit.enabled||hit.isTrigger)continue;
    var b=hit.bounds;
    if(b.max.y< -1||b.min.y>3.1f)continue;
    data.Add($"{Name172(hit.transform)}|{b.center.ToString("F3")}|{b.size.ToString("F3")}|{hit.GetType().Name}");
   }
   File.WriteAllLines("QA/collision172-"+old+".txt",data);
   if(!old){
    int intruders=0;
    foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
     if(!r.enabled||r.name is not ("Near foliage" or "Village tropical trunk" or "Village fern" or "Bananeira" or "Açaizeiro" or "Folhagem de margem"))continue;
     Vector3 pos=r.transform.position;
     if(pos.y>4.5f)continue;
     foreach(var lot in District172.Sites)
      if(Mathf.Abs(lot.x-pos.x)<3.6f&&Mathf.Abs(lot.z-pos.z)<4.34f){
       Debug.Log($"RC172 intrusão {Name172(r.transform)} {pos}");intruders++;
      }
    }
    Verify(intruders==0,"Sem plantas nos três interiores da mata");
   }
   if(Arg("-views172")){
    var oldRoads=GameObject.Find("Caminhos 157").GetComponentsInChildren<MeshRenderer>()
     .Count(r=>r.enabled&&r.name.StartsWith("Lote")&&r.name.EndsWith("-157-Barro155"));
    Verify(oldRoads==0,"Trilhas de acesso desenhadas no solo sem faixas suspensas");
    var bounds=new Bounds(new Vector3(-5.93f,1,176),new Vector3(2.7f,1.8f,8.7f));
    File.WriteAllLines("QA/verge172.txt",Object.FindObjectsByType<MeshRenderer>().Where(r=>r.enabled&&bounds.Intersects(r.bounds))
     .Select(r=>$"{Name172(r.transform)} {r.transform.position} {r.bounds}"));
   }
   foreach(var group in new[]{"RC03 Amazon village","RC18 World Expansion","RC57 Northern trails","RC119 Abandoned locations"}){
    var root=GameObject.Find(group);
    if(!root)continue;
    var roots=root.transform.Cast<Transform>().Where(t=>t.gameObject.activeInHierarchy).GroupBy(t=>t.name);
    Debug.Log($"RC172 {group} "+string.Join("; ",roots.Select(g=>g.Key+" "+g.Count())));
   }
   foreach(var p in new Vector3[]{new(0,1,89),new(-6,1,89),new(0,1,92),new(-5.71f,1,183),new(-5.6f,1,190),
     new(-2,1,194),new(0,1,199),new(0,1,200),new(0,1,201),new(0,1,208)}){
    var hits=Physics.RaycastAll(p,Vector3.down,3,~0,QueryTriggerInteraction.Ignore);
    Debug.Log("RC172 chão "+p+" "+string.Join(" | ",hits.Select(h=>h.collider.name+" "+h.point.y.ToString("F3"))));
   }
  }
  static void Floors172(VillageResident10 npc){
   var supported=typeof(VillageResident10).GetMethod("Grounded",Hidden);
   int count=0,miss=0,unsupported=0,overlap=0;float maxDelta=0;
   bool Ground(string name)=>name is "Trilha de terra" or "Picada de terra" or "RC081 Natural terrain" or
    "Northern district terrain" or "North trail" or "Northern extension terrain" or "East trail" or
    "Eastern forest terrain" or "Western sculpted terrain";
   var probes=new RaycastHit[20];
   void Trace(Vector2 a,Vector2 b){
    float last=0;int n=Mathf.CeilToInt(Vector2.Distance(a,b)*8);
    for(int i=0;i<n;i++){
     var at=Vector2.Lerp(a,b,(i+.37f)/n);
     var p=new Vector3(at.x,2,at.y);
     int hits=Physics.RaycastNonAlloc(p,Vector3.down,probes,3,~0,QueryTriggerInteraction.Ignore);
     int found=0;float y=0;
     for(int j=0;j<hits;j++){
      if(!Ground(probes[j].collider.name))continue;
      found++;y=probes[j].point.y;
     }
     if(found==0){miss++;continue;}
     if(found>1)overlap++;
     if(i>0)maxDelta=Mathf.Max(maxDelta,Mathf.Abs(y-last));last=y;
     p.y=y;
     object[] args={p,null};
     if(!(bool)supported.Invoke(npc,args))unsupported++;
     count++;
    }
   }
   foreach(int side in new[]{-1,1}){
    foreach(float x in new[]{.06f,3.55f,6,16,29,48,53})Trace(new(x*side,87),new(x*side,99));
    foreach(float x in new[]{.13f,1.1f,2,4,5.78f,6.5f,9.4f,19,37,52})Trace(new(x*side,174),new(x*side,210));
    Trace(new(48,side*.13f),new(148,side*.13f));
   }
   Debug.Log($"RC172 amostras={count} falhas={miss} duplicações={overlap} sem apoio NPC={unsupported} maior delta por 12,5 cm={maxDelta:F4}");
   Verify(miss==0&&overlap==0&&maxDelta<.094f,"Junções sem degrau e uma superfície por amostra");
   Verify(unsupported==0,"Sondagem de solo dos moradores");
  }
  static IEnumerator Doors172(){
   var active=GameObject.Find("RC18 World Expansion").transform;
   var hits=new Collider[16];
   for(int i=0;i<11;i++){
    var site=active.Find(i<8?"Residencia norte "+i:new[]{"Posto de investigacao","Comercio local","Capela secundaria"}[i-8]);
    var hinge=site.GetComponentInChildren<HouseDoor91>();
    Assert(hinge,"Porta "+site.name);
    var leaf=hinge.transform.Find("Door").GetComponent<BoxCollider>();
    var from=leaf.bounds.center-site.forward*1.52f;
    Position(new Vector3(from.x,.26f,from.z),leaf.bounds.center);
    yield return 6;
    bool aimed=InteractionFocus120.Target()==hinge;
    if(aimed)yield return K.E;
    yield return 39;
    bool opened=Read<float>(hinge,"amount")>.97f;
    int total=Physics.OverlapCapsuleNonAlloc(from+site.forward*1.51f-Vector3.up*.65f,from+site.forward*1.51f+Vector3.up*.304f,.314f,
     hits,~0,QueryTriggerInteraction.Ignore);
    if(!aimed||!opened||total!=0)Debug.Log($"RC172 porta {i} foco={aimed} alvo={InteractionFocus120.Target()} aberta={opened} colisões="+string.Join("/",hits.Take(total).Select(h=>h.name)));
    Verify(aimed&&opened&&total==0,"Vão de entrada "+site.name);
   }
  }
  static IEnumerator Resident172(VillageResident10 actor,CharacterController motor){
   // A guided navigation test. Change destinations, never the resident's position,
   // walking speed, collision queries, floor solver, attention or stepping code.
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   typeof(AtmosphericWeather26).GetField("nextWeather",Hidden).SetValue(sky,10000f);
   typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden).SetValue(sky,.1f);
   sky.intensity=.1f;
   Phenomena12.Rest(540);
   typeof(Cinematic15).GetField("next",Hidden).SetValue(film,9);
   visitor.enabled=false;motor.enabled=false;
   Position(new(7,.01f,191),new(-5.6f,1.36f,189));
   void Set(string key,object value)=>typeof(VillageResident10).GetField(key,Hidden).SetValue(actor,value);
   var round=new Vector2[]{new(0,166),new(-2.39f,169.33f),new(-6.24f,171.61f),new(-5.76f,183),new(-5.65f,189.7f),
    new(-2,194.1f),new(.2f,200),new(-.8f,206.1f),new(0,211.3f),new(.2f,200),new(2,194.1f),new(5.65f,189.7f),
    new(5.76f,183),new(6.24f,171.61f),new(2.39f,169.33f),new(0,166),new(.29f,174)};
   int reached=0;
   float metres=0,step=0;
   var t=actor.transform;
   if(!Arg("-streets172"))foreach(var target in round){
    Set("routineTarget",new Vector3(target.x,t.position.y,target.y));
    Set("returning",false);Set("wait",0f);Set("hasRoutineTarget",true);
    Set("routeDeadline",0f);Set("lostTurns",0);
    float start=Time.time;
    Vector2 Here()=>new(t.position.x,t.position.z);
    while(Vector2.Distance(target,Here())>.22f&&Time.time-start<42){
     var was=t.position;
     yield return 0;
     metres+=Vector3.Distance(t.position,was);
     step=Mathf.Max(step,Mathf.Abs(t.position.y-was.y));
     if(t.position.y<-.45f||Read<bool>(actor,"returning"))break;
    }
    if(Vector2.Distance(Here(),target)>.22f){Debug.Log($"RC172 moradora em {t.position}, destino {target}, {actor.RoutineState}");break;}
    reached++;
    if(reached==5||reached==12){Frame("luzia-"+reached);yield return 3;}
    if(reached==8)Position(new(2,.04f,217),new(0,1,210));
    if(reached==10)Position(new(-6,.04f,191),new(5.6f,1.36f,189));
   }
   if(!Arg("-streets172")){
    Debug.Log($"RC172 navegação {actor.residentName} pontos={reached}/{round.Length} m={metres:F2} maior variação Y={step:F3}");
    Verify(reached==round.Length&&step<.27f,"Ida e retorno de Luzia pelas duas passagens");
   }
   if(Arg("-streets172")){
    var room=GameObject.Find("Village homes/Casa 0/RC06 Interior").transform;
    int HiddenCount()=>room.GetComponentsInChildren<MeshRenderer>().Count(r=>r.forceRenderingOff);
    Position(new(0,.02f,72),room.position);
    yield return 24;int distant=HiddenCount();
    Position(room.TransformPoint(0,.3f,0),room.TransformPoint(0,1,2));
    yield return 24;int close=HiddenCount();
    Debug.Log($"RC172 Casa 0 fora de vista={distant} ocultos após retorno={close}");
    Verify(distant>0&&close==0,"Restaurar objetos ao entrar na Casa 0");
   }
   if(!Arg("-fullhd172"))yield break;
   foreach(int z in new[]{-57,144}){
    var track=z<0?new Vector2[]{new(0,z),new(0,-43),new(0,-32),new(0,-19)}:
     new Vector2[]{new(0,z),new(0,166),new(-2.39f,169.33f),new(-6.24f,171.61f),new(-5.76f,183)};
    Debug.Log("RC172 perfil "+(z<0?"rua principal":"largo até a lateral da capela"));
    var bench=FullHd171(motor,sky,track);while(bench.MoveNext())yield return bench.Current;
   }
  }
  static IEnumerator Rooms183(AtmosphericWeather26 sky){
   var daylight=typeof(AtmosphericWeather26).GetProperty("Daylight");
   var target=typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden);
   var renderers=Object.FindObjectsByType<MeshRenderer>();
   var records=new List<string>();
   foreach(var r in renderers){
    if(!r.enabled)continue;
    var mesh=r.GetComponent<MeshFilter>();
    var m=r.sharedMaterial;
    records.Add($"{Name172(r.transform)}|{r.bounds.center:F3}|{r.bounds.size:F3}|{(mesh&&mesh.sharedMesh?mesh.sharedMesh.vertexCount:0)}|{(m?m.name:"-")}|{(m&&m.shader?m.shader.name:"-")}");
   }
   File.WriteAllLines("QA/World183-"+Arg("-prior183")+".txt",records);
   if(!Arg("-prior183")){
    var active=renderers.Where(r=>r.enabled).ToArray();
    int Count(string prefix)=>active.Count(r=>r.name.StartsWith(prefix,StringComparison.Ordinal));
    int crafts=Count("Oficios183")+Count("Ofícios • "),sills=Count("Floreira • "),rails=Count("Palha • ");
    int trees=active.Count(r=>(r.name is "Deep forest trunk" or "Village tropical trunk")&&
     r.GetComponent<MeshFilter>().sharedMesh.name.StartsWith("Sapopema • ",StringComparison.Ordinal));
    var creek=GameObject.Find("RC117 Deep Amazon/Creek surface").GetComponent<MeshRenderer>();
    int duplicate=active.Count(r=>r.transform.parent&&r.transform.parent.name=="RC1194 Interior"&&
     r.name is ("Pillow" or "Folded blanket" or "Pew backrest" or "Pew support" or "Wall cross arm" or "Wall cross upright"));
    if(Arg("-release185")){
     int traps=active.Count(r=>r.name=="Matapi");
     Debug.Log($"RC185 xícaras={Count("Café na louça")} matapis={traps} peixaria={Count("Ribeira185")}");
     Assert(Count("Café na louça")==13&&traps==2&&Count("Matapis da chegada")==1&&Count("Ribeira185")==1,"Objetos de época da RC185");
     Assert(Count("Pescado156")+Count("Nadadeiras156")+Count("Escamas156")==0,"Bancada sem malhas sobrepostas");
     Debug.Log("RC185 balcão sem duplicatas, dois matapis, 13 armários com louça");
    }
    Debug.Log($"RC183 lotes={crafts} casas={rails} floreiras={sills} cabana={Count("Cabana da mata")} estiva={Count("Longarinas")} árvores={trees} ilhas={Count("Mururé")} sobreposições={duplicate} água={creek.sharedMaterial.shader.name}");
    Verify(crafts==3&&sills==8&&rails==13&&Count("Cabana da mata")==1&&Count("Longarinas")==1,"Conjuntos artesanais");
    Verify(duplicate==0&&trees==308&&Count("Mururé")==30,"Peças substituídas e vegetação");
    Verify(creek.sharedMaterial.shader.name=="Colares/River25","Material compartilhado no igarapé");
    foreach(var bank in new[]{"Western sculpted terrain","Eastern sculpted terrain"}){
     var ground=GameObject.Find("RC117 Deep Amazon/RC1172 Natural terrain/"+bank);
     var model=ground.GetComponent<MeshFilter>().sharedMesh;
     var height=ground.GetComponent<Renderer>().bounds.min.y;
     Debug.Log($"RC183 solo {bank} min={height:F4} vértices={model.vertexCount}");
     Verify(ground.GetComponent<MeshCollider>().sharedMesh==model&&height>-.121f,bank+" fora da maré");
    }
    var deck=GameObject.Find("Ribeira 156/Estiva156").GetComponent<MeshFilter>();
    var slope=GameObject.Find("Ribeira 156/Passagem de madeira").GetComponent<Collider>();
    float error=0;int samples=0;
    foreach(var p in deck.sharedMesh.vertices){
     if(Mathf.Abs(p.x+42.48f)>.001f||p.z< -30.62f||p.z> -25.9f)continue;
     var at=deck.transform.TransformPoint(p);
     if(!slope.Raycast(new Ray(new(-43.5f,2,at.z),Vector3.down),out var h,3)||at.y<h.point.y-.04f)continue;
     error=Mathf.Max(error,Mathf.Abs(at.y-h.point.y));samples++;
    }
    Debug.Log($"RC183 passarela amostras={samples} erro={error:F4}");
    Verify(samples>=90&&error<.022f,"Pranchas alinhadas à colisão");
    foreach(string shader in new[]{"Colares/River25","Colares/Mata171","Colares/Elenco158"}){
     var effect=Shader.Find(shader);
     Verify(effect&&effect.isSupported&&!UnityEditor.ShaderUtil.ShaderHasError(effect),shader);
    }
   }
   float rain=.72f;
   target.SetValue(sky,rain);sky.intensity=rain;
   foreach(var v in new (string,Vector3,Vector3,float)[]{
    ("40-porto",new(-51,1.77f,-32),new(-68,.25f,-29),.56f),
    ("41-igarape",new(194,1.93f,8),new(191,.25f,0),.63f),
    ("42-chuva",new(0,1.67f,-86),new(2,1.74f,-63),.44f),
    ("43-noite",new(-49,1.94f,-31),new(-64,.35f,-34),.01f),
    ("44-mata",new(145,1.69f,.7f),new(157,1.05f,2),.58f),
    ("45-ponte",new(181,1.8f,8),new(201,1.26f,8),1f),
    ("46-varzea",new(-60,2.02f,-31),new(-60,.25f,-41),1f)
   }){
    Position(v.Item2-Vector3.up*1.65f,v.Item3);
    daylight.SetValue(sky,v.Item4);
    yield return 38; Frame(v.Item1);yield return 5;
    Debug.Log($"RC183 tempo {v.Item1} interior={sky.indoors} gotas={sky.rain.particleCount} luz={sky.Daylight:F2}");
   }
   int dry=0;
   var homes=GameObject.Find("Village homes").transform.Cast<Transform>()
    .Where(t=>t.name.StartsWith("Casa ")&&t.Find("RC06 Interior")).OrderBy(t=>t.name).ToArray();
   Assert(homes.Length==13,"Inventário dos interiores principais");
   foreach(var home in homes){
    int id=int.Parse(home.name.Substring(5));
    var r=home.Find("RC06 Interior");
    Position(r.TransformPoint(.36f,-.03f,-.88f),r.TransformPoint(-2.49f,1.03f,1.06f));
    daylight.SetValue(sky,id%3==0?.03f:1f);
    yield return 14;Frame("casa-"+id);yield return 4;
    if(sky.indoors&&sky.rain.particleCount==0)dry++;
    Debug.Log($"RC183 interior {id} seco={sky.indoors} gotas={sky.rain.particleCount} câmera={eye.transform.position}");
    if(id==1||id==0||id==9){
     Position(r.TransformPoint(-.85f,-.018f,.33f),r.TransformPoint(2.4f,.97f,-.22f));
     yield return 13;Frame("sala-"+id);yield return 5;
    }
   }
   Debug.Log($"RC183 casas secas {dry}/13, renderizadores={records.Count}");
   Verify(dry==13,"Chuva fora das residências");
   if(!Arg("-prior183")){
    foreach(var view in new (string,Vector3,Vector3,bool)[]{
     ("47-caderno",new(-36,1.83f,178.61f),new(-36,1.559f,180.167f),true),
     ("48-estiva",new(-43.45f,1.76f,-31.8f),new(-43.63f,.49f,-25.83f),false),
     ("49-mercado",new(-57.49f,2.391f,-23.65f),new(-57.55f,1.992f,-20.31f),true),
     ("50-baixada",new(194.55f,1.89f,7.2f),new(194.35f,-.08f,2.31f),false),
     ("51-cabana",new(238,1.821f,33.91f),new(238,2.19f,37.06f),true)
    }){
     Position(view.Item2-Vector3.up*1.65f,view.Item3);
     daylight.SetValue(sky,1f);yield return 24;Frame(view.Item1);yield return 5;
     Debug.Log($"RC183 abrigo {view.Item1} interior={sky.indoors} gotas={sky.rain.particleCount}");
     if(view.Item1=="50-baixada")Verify(!sky.indoors&&sky.rain.particleCount==0,"Ponte seca com som externo");
     if(view.Item1=="48-estiva")Verify(!sky.indoors&&sky.rain.particleCount>0,"Chuva de volta na passarela");
     if(view.Item4)Verify(sky.indoors&&sky.rain.particleCount==0,"Abrigo "+view.Item1);
    }
   }
   target.SetValue(sky,.06f);sky.intensity=.06f;daylight.SetValue(sky,1f);
  }
  static IEnumerator Crossing172(Menu16 menu){
   Assert(ControlsSession,"Perfil QA de Colares");
   bool old=Arg("-old172");
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
   Campaign163.Scan();Lex.Select(0,true);
   Time.captureDeltaTime=1f/30;
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 16;yield return K.Enter;yield return K.Enter;
   for(int i=0;i<130&&!film.Playing;i++)yield return 1;
   Assert(film.Playing,"Prólogo");
   yield return K.Space;
   for(int i=0;i<460&&film.Playing;i++)yield return 1;
   yield return 24;
   eye=InteractionFocus120.View();
   var motor=visitor.GetComponent<CharacterController>();
   var body=visitor.transform;
   Assert(eye&&visitor.enabled&&motor.enabled&&!film.Playing&&Campaign163.Active>=0,"Partida nova");
   Debug.Log($"RC172 partida {body.position} câmera={eye.pixelWidth}x{eye.pixelHeight} step={motor.stepOffset} slope={motor.slopeLimit} raio={motor.radius}");
   Survey172(old);
   var people=Object.FindObjectsByType<VillageResident10>();
   if(!old)Floors172(people[0]);
   if(Arg("-resident172")){
    var npc=Resident172(people.Single(p=>p.residentName=="Luzia"),motor);
    while(npc.MoveNext())yield return npc.Current;
    if(!Arg("-views172"))yield break;
   }
   var initial=people.Select(x=>x.transform.position).ToArray();
   var prior=(Vector3[])initial.Clone();var travel=new float[people.Length];
   var route=new List<Vector2>{
    new(0,-57),new(0,-35),new(0,3),new(0,45),new(0,73),new(0,87),new(0,92),new(0,114),
    new(0,141),new(0,161),new(0,166),new(-2.39f,169.33f),new(-6.24f,171.61f),new(-6.24f,176),
    new(-5.76f,183),new(-5.65f,189.7f),new(-2,194.1f),new(.2f,200),new(-.8f,206.1f),new(0,211.3f),
    new(7.4f,209.1f),new(14,211.6f),new(19.4f,211.5f),new(22,212.5f),new(22,215.43f)
   };
   Vector2 Point()=>new(body.position.x,body.position.z);
   bool blocked=false;
   var observed=new HashSet<string>();
   IEnumerator Walk(IEnumerable<Vector2> line,bool run,string label){
    Vector3 previous=body.position;
    float walked=0,rest=0,air=0,free=0,running=0,top=0;
    int jump=0;
    KeyPress();
    foreach(Vector2 dest in line){
     float best=(dest-Point()).magnitude;
     int ticks=0;
     while((dest-Point()).magnitude>.297f){
      if(!visitor.enabled||!motor.enabled||Time.timeScale<=0)break;
      var gap=dest-Point();
      body.rotation=Quaternion.LookRotation(new Vector3(gap.x,0,gap.y));
      if(run)KeyPress(K.W,K.LeftShift);else KeyPress(K.W);
      yield return 0;
      var p=body.position;
      float step=Vector3.Distance(p,previous);
      if(step>.53f||Read<float>(visitor,"islandRecoveryUntil")>Time.unscaledTime)jump++;
      if(Read<bool>(visitor,"sprinting"))running+=step;
      air=motor.isGrounded?0:air+Time.deltaTime;free=Mathf.Max(air,free);
      walked+=step;top=Mathf.Max(top,Mathf.Abs(p.y-previous.y));previous=p;
      for(int i=0;i<people.Length;i++){
       var at=people[i].transform.position;travel[i]+=Vector3.Distance(at,prior[i]);prior[i]=at;
       if(people[i].RoutineState=="Arrumando as fitas"||people[i].residentName=="Francisca"&&people[i].RoutineState=="Verificando o rádio")
        if(observed.Add(people[i].residentName))Debug.Log($"RC172 atividade {people[i].residentName}: {people[i].RoutineState} {at}");
      }
      float distance=(dest-Point()).magnitude;
      if(distance<best-.036f){best=distance;rest=0;}else rest+=Time.deltaTime;
      if(++ticks>920||rest>1.34f||p.y<-.88f||jump>0)break;
     }
     if((dest-Point()).magnitude>.33f){
      blocked=true;
      var where=body.position;
      var hits=Physics.OverlapSphere(where+Vector3.up*.67f,1.26f,~0,QueryTriggerInteraction.Ignore);
      Debug.Log($"RC172 parada {label} em {where} rumo a {dest} v={Read<Vector3>(visitor,"velocity")} solo={motor.isGrounded} colisões="+
       string.Join(", ",hits.Take(13).Select(h=>Name172(h.transform))));
      Frame("parada-"+label);break;
     }
    }
    KeyPress();yield return 12;
    Debug.Log($"RC172 viagem {label} fim={body.position} m={walked:F2} corrida={running:F2} salto={jump} ar={free:F3} desnível={top:F3}");
    Verify(!blocked&&jump==0&&free<.42f&&(!run||running>8),"Percurso "+label);
   }
   if(Arg("-lanes172")){
    // A second new game, without warping to the secondary sites or ghosting through their fences.
    var stops=new (string label,Vector2[] line)[]{
     ("cais",new Vector2[]{new(0,-57),new(0,-32),new(-36,-32),new(-46,-32),new(-58,-32)}),
     ("margem",new Vector2[]{new(-49,-32),new(-41,-32),new(0,-32),new(0,2),new(0,73),new(0,102)}),
     ("moradia",new Vector2[]{new(-9,101),new(-17,103),new(-26,101),new(-36.6f,104),new(-37,108.4f),new(-37,112.3f)}),
     ("oratorio",new Vector2[]{new(10,125.9f),new(21,125.6f),new(28,130),new(35.7f,135.6f),new(36,141.48f),new(36,146)}),
     ("vigia",new Vector2[]{new(-12,174.1f),new(-22,174.8f),new(-30,170),new(-36,171),new(-36,174.48f),new(-36,179)})
    };
    for(int i=0;i<stops.Length&&!blocked;i++){
     var site=stops[i];
     var leg=Walk(site.line,i==1||i==3,site.label);
     while(leg.MoveNext())yield return leg.Current;
     if(blocked)break;
     Frame("caminho-"+site.label);yield return 6;
     if(i<2)continue;
     Vector2[] join=i==2?new Vector2[]{new(0,102),new(0,126)}:
      i==3?new Vector2[]{new(0,126),new(0,166),new(-2.39f,169.33f),new(-6.24f,171.61f)}:
      new Vector2[]{new(-6.24f,171.61f),new(-5.76f,183),new(-5.65f,189.7f),new(-2,194.1f),new(.2f,200),new(-.8f,206.1f)};
     var back=Walk(site.line.Reverse().Skip(1).Concat(join),i!=3,"saída-"+site.label);
     while(back.MoveNext())yield return back.Current;
    }
    Debug.Log("RC172 fim dos caminhos secundários");yield break;
   }
   if(!Arg("-views172")){
    var one=Walk(route,false,"ida");while(one.MoveNext())yield return one.Current;
    if(!blocked){
     var two=Walk(route.AsEnumerable().Reverse().Skip(1),true,"volta");while(two.MoveNext())yield return two.Current;
    }
    for(int i=0;i<people.Length;i++)
     Debug.Log($"RC172 morador {people[i].residentName} {initial[i]} até {people[i].transform.position} m={travel[i]:F1}");
    if(!blocked&&!old){
     for(int i=0;i<people.Length;i++)
      Verify(travel[i]>.42f&&people[i].transform.position.y>-.79f,"Rotina "+people[i].residentName);
     var again=route.ToList();
     // Approach from the east, cross the former Z=89 wall off centre.
     again.Insert(5,new(6,83));again.Insert(6,new(6,94));again.RemoveRange(7,2);
     for(int i=0;i<again.Count;i++)if(again[i].y>167&&again[i].y<195)again[i]=new(-again[i].x,again[i].y);
     var three=Walk(again.Skip(1),true,"ida-leste");while(three.MoveNext())yield return three.Current;
     if(!blocked){
      int slot=Campaign163.Active;
      bool saved=(bool)typeof(Menu16).GetMethod("WriteSlot",Hidden).Invoke(menu,new object[]{slot,false});
      Campaign163.Scan();
      var data=Campaign163.Slot(slot);
      Verify(saved&&data!=null&&Vector3.Distance(data.position,body.position)<.12f,"Checkpoint na varanda");
      if(saved&&data!=null){
       typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,slot);
       typeof(Menu16).GetMethod("RestoreSlot",Hidden).Invoke(menu,new object[]{false});
       yield return 12;
       Verify(visitor.enabled&&motor.enabled&&motor.isGrounded&&Vector3.Distance(data.position,body.position)<.21f,"Restaurar varanda do arquivo");
      }
      var four=Walk(again.AsEnumerable().Reverse().Skip(1),false,"volta-leste");while(four.MoveNext())yield return four.Current;
     }
    }
    if(!blocked&&!old){
     var trail=new Vector2[]{new(0,-4),new(0,.77f),new(6,.77f),new(22,0),new(49,0),new(55,0),new(62,0),new(108,0),new(145,0),
      new(158,0),new(170,12),new(181,8),new(189,8),new(201,8),new(211,8),new(224,20),new(234,29)};
     var east=Walk(trail,true,"igarape");while(east.MoveNext())yield return east.Current;
    }
   }
   // The fixed camera probes are independent from the live input traversal above.
   Phenomena12.Rest(600);
   typeof(Cinematic15).GetField("next",Hidden).SetValue(film,9);
   motor.enabled=false;visitor.enabled=false;
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   typeof(AtmosphericWeather26).GetField("nextWeather",Hidden).SetValue(sky,10000f);
   typeof(AtmosphericWeather26).GetField("weatherTarget",Hidden).SetValue(sky,.06f);
   sky.intensity=.06f;
   var frames=new (string,Vector3,Vector3)[]{
    ("01-vila",new(0,1.65f,-56),new(2,1.82f,-23)),
    ("02-cais",new(-39,1.68f,-32),new(-61,1.24f,-29)),
    ("03-pouso",new(.5f,1.63f,68),new(-1,1.5f,100)),
    ("04-limite",new(.2f,1.62f,84),new(0,.41f,92)),
    ("05-lateral",new(-6,1.66f,85),new(-6,.51f,93)),
    ("06-posto",new(-5,1.64f,106),new(-12,1.4f,115)),
    ("07-venda",new(6,1.64f,106),new(12,1.59f,115)),
    ("08-casas",new(.1f,1.64f,121),new(-16,1.44f,134)),
    ("09-casa",new(-18,1.64f,123),new(-18,1.7f,132)),
    ("10-quintal",new(10,1.64f,138),new(18,1.62f,144)),
    ("11-rua",new(0,1.68f,145),new(0,1.66f,180)),
    ("12-largo",new(0,1.63f,165),new(0,1.8f,183)),
    ("13-passagem",new(-5.7f,1.64f,172),new(-5.7f,1.25f,189)),
    ("14-capela",new(-5.6f,1.64f,184),new(-2,1.3f,205)),
    ("15-emenda",new(-5.61f,1.63f,188.2f),new(-1,.27f,195)),
    ("16-norte",new(-1.42f,1.68f,195),new(.2f,1.04f,206)),
    ("17-retorno",new(.07f,1.72f,202.46f),new(-4,.38f,188)),
    ("18-ramal",new(0,1.7f,211),new(19,1.7f,212)),
    ("19-rio",new(-50,1.68f,-12),new(-61,1.62f,-23)),
    ("20-leste",new(56,1.64f,.5f),new(104,1.62f,0)),
    ("21-mata",new(114,1.63f,-1),new(157,1.32f,4)),
    ("22-igarape",new(188,1.69f,9),new(203,1.27f,6)),
    ("23-clareira",new(231,1.66f,33),new(239,1.27f,36)),
    ("24-moradia",new(-36,1.61f,103),new(-37,1.87f,113)),
    ("25-oratorio",new(35,1.65f,135),new(36,1.72f,145)),
    ("26-vigia",new(-34,1.61f,169),new(-36,1.64f,178)),
    ("27-lado",new(6,1.66f,174),new(6,.91f,190)),
    ("28-largo-volta",new(2,1.72f,176),new(0,1.12f,147)),
    ("29-travessia",new(-2,1.66f,113),new(1,.95f,82)),
    ("30-rua-noite",new(.22f,1.63f,142),new(-4,1.72f,169)),
    ("31-largo-noite",new(-6.14f,1.66f,171),new(-5,1.26f,189))
   };
   var lamps=Object.FindObjectsByType<Light>().Where(l=>l.name=="Lampião do esteio").ToArray();
   foreach(var shot in frames){
    Position(shot.Item2-Vector3.up*1.65f,shot.Item3);
    typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(sky,shot.Item1.Contains("noite")?.014f:1);
    yield return 14;Frame(shot.Item1);yield return 5;
    if(!old&&(shot.Item1=="11-rua"||shot.Item1=="30-rua-noite")){
     Debug.Log("RC172 luz "+shot.Item1+" "+string.Join("/",lamps.Select(l=>l.intensity.ToString("F3"))));
     Verify(lamps.Length==2&&lamps.All(l=>l.enabled&&(shot.Item1=="11-rua"?l.intensity<.02f:l.intensity>.15f)),"Lampião ao longo do dia "+shot.Item1);
    }
   }
   if(!old){
    typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(sky,1f);
    Position(new(-5.06f,.03f,169.36f),new(-2.39f,1.65f,169.33f));
    yield return 95;
    yield return 10;Frame("parada-volta");yield return 4;
    Position(new(4.25f,.03f,100.94f),new(0,1.68f,114));
    yield return 9;Frame("parada-ida-leste");yield return 4;
    typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(sky,1f);
    yield return K.M;yield return 10;Frame("32-croqui");yield return 5;
    if(Locations1213.IsOpen)yield return K.Escape;
    foreach(var extra in new (string,Vector3,Vector3)[]{
     ("33-sino",new(34.4f,1.69f,133.8f),new(36,3.37f,144)),
     ("34-estacao",new(-31,1.69f,165),new(-36,3.12f,177)),
     ("35-trama",new(-36.51f,1.79f,109.52f),new(-38.51f,1.39f,113)),
     ("36-nave",new(36,1.79f,142.21f),new(36,1.66f,147.45f)),
     ("37-luneta",new(-36.31f,1.79f,175.37f),new(-33.81f,1.42f,176.81f)),
     ("38-varanda",new(-6,1.62f,140.66f),new(-18,1.68f,144)),
     ("39-esteio-noite",new(-6,1.62f,140.66f),new(-18,1.68f,144))
    }){
     Position(extra.Item2-Vector3.up*1.65f,extra.Item3);
     typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(sky,extra.Item1.Contains("noite")?.014f:1);
     yield return 18;Frame(extra.Item1);yield return 4;
    }
    if(Arg("-world183")){
     var tour=Rooms183(sky);while(tour.MoveNext())yield return tour.Current;
    }
    var doors=Doors172();while(doors.MoveNext())yield return doors.Current;
    if(Arg("-fullhd172")&&!Arg("-resident172")){
     var bench=FullHd171(motor,sky);while(bench.MoveNext())yield return bench.Current;
    }
   }
   Debug.Log("RC172 fim");
  }
 }
}
