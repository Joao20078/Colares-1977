using System.Collections;
using System.Linq;
using UnityEngine;
using Object=UnityEngine.Object;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static System.Action restoreGameView;
  // Only in the disposable QA project. Select an existing fixed Unity Game
  // View preset, never change Windows display settings or add a custom size.
  static void FullHd178(){
   if(!ControlsSession||!Arg("-route178"))return;
   try{
    const System.Reflection.BindingFlags any=System.Reflection.BindingFlags.Instance|
      System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
    var type=typeof(UnityEditor.EditorWindow).Assembly.GetType("UnityEditor.GameView");
    var view=Resources.FindObjectsOfTypeAll(type).FirstOrDefault();
    var size=type.GetProperty("selectedSizeIndex",any);
    if(!view||size==null)return;
    int old=(int)size.GetValue(view);
    var all=type.Assembly.GetType("UnityEditor.GameViewSizes");
    var sizes=all.BaseType.GetProperty("instance",System.Reflection.BindingFlags.Public|
      System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).GetValue(null);
    var group=all.GetProperty("currentGroup",any).GetValue(sizes);
    var get=group.GetType().GetMethod("GetGameViewSize",any);
    int count=(int)group.GetType().GetMethod("GetTotalCount",any).Invoke(group,null);
    for(int i=0;i<count;i++){
     var item=get.Invoke(group,new object[]{i});
     int Dim(string name)=>(int)item.GetType().GetProperty(name,any).GetValue(item);
     if(Dim("width")!=1920||Dim("height")!=1080)continue;
     restoreGameView=()=>{if(view)size.SetValue(view,old);};
     size.SetValue(view,i);break;
    }
   }catch(System.Exception e){Debug.LogWarning("RC178 manter resolução do Editor: "+e.Message);}
  }
  static IEnumerator Landing178(){
   var display=Object.FindAnyObjectByType<RetroDisplay36>();
   var motor=visitor.GetComponent<CharacterController>();
   var at=visitor.transform.position;
   var villagers=Object.FindObjectsByType<VillageResident10>();
   Debug.Log($"RC178 chegada {at} frente={eye.transform.forward} objetivo={inv.Destination()}");
   foreach(var r in villagers) Debug.Log($"RC178 {r.residentName} {r.transform.position}");
   var target=eye.targetTexture;
   void Filter(string name){
    var tex=eye.targetTexture;
    Debug.Log($"RC178 {name} filtro={display.retro} alvo={tex?.width}x{tex?.height} escala={Time.timeScale}");
    if(!Arg("-before178"))Verify(tex&&tex==target&&tex.IsCreated()&&tex.filterMode==FilterMode.Point,"Mesma textura PSX em "+name);
    Frame(name);
   }
   Filter("01-primeiro-passo");yield return 5;
   if(Arg("-before178")){
    for(int z=-64;z>=-105;z-=2){
     var s="";
     for(int x=-16;x<=16;x+=4){
      var hits=Physics.RaycastAll(new Vector3(x,8,z),Vector3.down,13,~0,QueryTriggerInteraction.Ignore);
      s+=" "+x+"="+string.Join(",",hits.OrderBy(h=>h.point.y).Select(h=>h.transform.name+":"+h.point.y.ToString("F2")));
     }
     Debug.Log("RC178 chão z="+z+s);
    }
    foreach(var m in Object.FindObjectsByType<MeshRenderer>().Where(r=>r.bounds.SqrDistance(new(0,0,-84))<110&&r.bounds.size.magnitude>3))
     Debug.Log($"RC178 malha {m.name} {m.bounds.center} {m.bounds.size}");
   }
   if(!Arg("-before178")){
    for(int i=0;i<100&&Campaign163.Pending;i++)yield return 1;
    Campaign163.Scan();
    var save=Campaign163.Slot(0);
    Assert(save!=null&&save.nextFilm==1&&Vector3.Distance(save.position,at)<.15f,"Gravar a posição inicial no disco");
    var menu=Object.FindAnyObjectByType<Menu16>();
    KeyPress(K.W);yield return 18;KeyPress();yield return 2;
    Assert(Vector3.Distance(visitor.transform.position,at)>.48f,"Sair da posição inicial");
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 28;
    Verify(!film.Playing&&motor.isGrounded&&Vector3.Distance(visitor.transform.position,at)<.15f&&
     visitor.enabled&&inv.Total==0&&inv.Destination()==0,"Restaurar o checkpoint do trapiche sem repetir o prólogo");
    Filter("26-retomada");yield return 5;
    yield return K.M;yield return 12;Filter("27-mapa-no-porto");yield return 5;yield return K.Escape;yield return 6;
   }
   KeyPress(K.W);yield return 38;KeyPress();yield return 10;
   Verify(motor.isGrounded&&visitor.transform.position.z>at.z+2,"Caminhar desde a chegada");
   if(Arg("-finish18"))Listen18("trilha");
   Filter("02-caminho");yield return 6;
   if(!Arg("-before178")){
    KeyPress(K.W);
    for(int i=0;i<380&&visitor.transform.position.z< -74;i++)yield return 1;
    KeyPress();yield return 12;
    Debug.Log($"RC178 fim da caminhada {visitor.transform.position}");
    Verify(motor.isGrounded&&visitor.transform.position.z>= -74,"Caminhar do cais à venda sem reposicionar");
   }
   yield return K.Tab;yield return 16;Verify(Notebook107.IsOpen,"Abrir caderno");Filter("03-caderno");yield return 5;
   yield return K.M;yield return 14;Filter("04-mapa");yield return 6;
   yield return K.Escape;yield return 5;yield return K.Escape;yield return 12;
   yield return K.P;yield return 18;Verify(PhotoArchive45.UsingCamera,"Abrir visor");Filter("05-visor");yield return 4;
   if(PhotoArchive45.UsingCamera)yield return K.P;
   yield return 16;
   var actor=villagers.OrderBy(a=>(a.transform.position-at).sqrMagnitude).First();
   var t=actor.transform;
   // Steering is prescribed. Walking, acceleration, stairs, door swing, picking
   // and the resulting journal update all use the regular player components.
   void AimAt(Vector3 point){
    var foot=visitor.transform.position;
    visitor.transform.LookAt(new Vector3(point.x,foot.y,point.z));
    eye.transform.LookAt(point);
    typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x));
   }
   IEnumerator WalkTo(float x,float z){
    var point=new Vector3(x,eye.transform.position.y,z);
    AimAt(point);
    KeyPress(K.W);
    float Brake()=>Mathf.Max(.25f,.5f*visitor.walkSpeed*visitor.walkSpeed/visitor.acceleration);
    for(int j=0;j<220;j++){
     var delta=point-visitor.transform.position;delta.y=0;
     if(delta.magnitude<Brake()||Vector3.Dot(visitor.transform.forward,delta)<0)break;
     yield return 0;
    }
    KeyPress();yield return 11;
    Debug.Log($"RC178 a pé até {x:F2} {z:F2} obtido {visitor.transform.position} chão={motor.isGrounded}");
   }
   if(Arg("-walk178")){
    var approach=WalkTo(.56f,-69.91f);while(approach.MoveNext())yield return approach.Current;
    // Cross on the line of the steps, not through the mooring post.
    // Raimundo can be at the shop or on his way back to the road.
    if(Arg("-finish18")){
     for(int pass=0;pass<3;pass++){
      float gap=Vector3.Distance(visitor.transform.position,t.position);
      if(gap<2.25f)break;
      var near=Vector3.MoveTowards(visitor.transform.position,t.position,gap-1.86f);
      if(pass==0&&gap>4)near=new Vector3(.97f,0,t.position.z);
      var steps18=WalkTo(near.x,near.z);
      while(steps18.MoveNext())yield return steps18.Current;
     }
    }
    AimAt(t.position+Vector3.up*1.38f);
   }else{
    Position(t.position+t.forward*1.78f+Vector3.up*.08f,t.position+Vector3.up*1.43f);
    motor.enabled=true;Physics.SyncTransforms();
   }
   yield return 8;
   Filter("06-antes");yield return 4;
   var track=Object.FindAnyObjectByType<DynamicMusic>();
   var heard=track.Current;
   yield return K.E;yield return 14;
   if(!Arg("-before178"))Verify(VillageDialogue10.Speaking==actor,"Conversar com E");
   if(Arg("-before178")&&!VillageDialogue10.Speaking)Object.FindAnyObjectByType<VillageDialogue10>().SendMessage("Open",actor);
   yield return 100;if(Arg("-finish18"))Listen18("conversa");Filter("07-conversa");yield return 5;
   yield return K.Escape;yield return 12;Verify(!VillageDialogue10.Speaking,"Sair da conversa");Filter("08-depois");yield return 6;
   if(!Arg("-before178")){
    if(Arg("-door179"))Verify(track.Current==heard&&!StoryEvents1211.Active&&!AnomalyDirector.Active&&!CinematicAtmosphere133.Visible,
     "Entrevista sem troca de faixa nem aparição");
    Verify(InteractionFocus120.Target()==actor,"Foco mantido depois de Esc");
    foreach(int mode in new[]{1,2,0}){
     if(Arg("-finish18"))AimAt(t.position+Vector3.up*1.36f);
     display.SetFilter(mode);yield return 4;
     var prior=eye.targetTexture;
     if(Arg("-finish18"))Debug.Log($"RC18 modo={mode} alvo={InteractionFocus120.Target()} pessoa={actor.name} distância={Vector3.Distance(visitor.transform.position,t.position)} hora={Time.time} pausa={Time.timeScale}");
     yield return K.E;yield return 10;
     if(Arg("-finish18"))Debug.Log($"RC18 conversa={VillageDialogue10.Speaking} modo={mode} alvoMantido={eye.targetTexture==prior} retro={display.retro} analógico={display.analog} relógio={Time.timeScale}");
     Verify(VillageDialogue10.Speaking==actor&&eye.targetTexture==prior&&display.retro==(mode!=2)&&
      display.analog==(mode==0)&&display.dithering==(mode==0),"Conversa no modo "+mode);
     yield return K.Escape;yield return 8;
     Verify(!VillageDialogue10.Speaking&&eye.targetTexture==prior,"Voltar ao modo "+mode);
    }
    target=eye.targetTexture;
   }
   if(Arg("-walk178")){
    var across=WalkTo(0,-64.98f);
    while(across.MoveNext())yield return across.Current;
    var door=Object.FindObjectsByType<HouseDoor91>().Where(d=>d.transform.Find("Door"))
     .OrderBy(d=>(d.transform.position-inv.Item(0).position).sqrMagnitude).First();
    var handle=door.transform.Find("Door").GetComponent<BoxCollider>().bounds.center;
    AimAt(handle);yield return 6;Filter("28-pouso");yield return 4;
    var steps=WalkTo(handle.x+1.81f,handle.z);
    while(steps.MoveNext())yield return steps.Current;
    AimAt(handle);yield return 6;
    Filter("29-porta");yield return 5;
    Verify(InteractionFocus120.Target()==door,"Foco na porta do quarto");
    if(Arg("-door179")){
     var test=Profile179(door);while(test.MoveNext())yield return test.Current;
     AimAt(handle);
    }else{yield return K.E;yield return 34;}
    Verify(Read<float>(door,"amount")>.78f,"Abrir a porta do quarto");
    var entry=WalkTo(handle.x-1.48f,handle.z);
    while(entry.MoveNext())yield return entry.Current;
    var letter=inv.Item(0).position;
    AimAt(letter);yield return 7;
    var dresser=WalkTo(letter.x,letter.z+1.31f);
    while(dresser.MoveNext())yield return dresser.Current;
    AimAt(letter);yield return 6;
    if(Arg("-finish18"))Listen18("casa");
    Filter("30-carta");yield return 4;
    if(Arg("-finish18")){
     var trays=Object.FindObjectsByType<MeshFilter>().Where(f=>f.name=="Café da casa").ToArray();
     Debug.Log("RC18 cômodas com conjunto de mesa "+trays.Length);
     foreach(var station in Object.FindObjectsByType<Transform>().Where(t=>t.name=="Wooden dresser"&&Vector3.Distance(t.position,letter)<2))
      Debug.Log($"RC18 carta local {station.InverseTransformPoint(letter)} tampo={station.Find("Top")?.GetComponent<MeshRenderer>()?.enabled} louça={station.Find("Café da casa")?.position}");
     Verify(trays.Select(f=>f.sharedMesh.name).Distinct().Count()==2,"Duas variações de louça");
     Verify(trays.Any(f=>Vector3.Distance(f.transform.position,letter)<.96f),"Louça junto à carta");
     foreach(var f in trays){
      var wood=f.transform.parent.Find("Top");
      Assert(Mathf.Abs(f.transform.localPosition.y-wood.localPosition.y-wood.localScale.y*.5f)<.001f,"Contato com a cômoda");
     }
    }
    Verify(InteractionFocus120.Target()==inv&&inv.Aim(eye)==0,"Foco no bilhete da cômoda");
    yield return K.E;yield return 18;
    Verify(inv.Has(0)&&inv.Destination()==7,"Coleta e próximo endereço sem teleporte");
    Filter("31-descoberta");yield return 18;
    Filter("32-pista");yield return 5;
    if(!Arg("-archive178"))yield break;

    // The unassisted route ends at the dresser. Test the separate reading
    // overlay from a prepared viewpoint, then follow the paper into the book.
    var papers=OptionalArchive68.Current;
    Verify(papers!=null,"Arquivo opcional ativo");
    foreach(var paper in papers.documents){
     if(!paper||!Inspect(paper,papers))continue;
     motor.enabled=true;yield return 4;
     if(InteractionFocus120.Target()!=papers)continue;
     yield return K.E;yield return 10;
     Verify(OptionalArchive68.IsOpen,"Ler documento opcional");
     Filter("33-leitura");yield return 6;
     yield return K.Enter;yield return 15;
     Verify(Notebook107.IsOpen&&!OptionalArchive68.IsOpen,"Abrir documento no caderno");
     Filter("34-arquivo");yield return 6;
     yield return K.Escape;yield return 8;
     Verify(!Notebook107.IsOpen&&!OptionalArchive68.IsOpen,"Retomar após a leitura");
     Filter("35-retorno");yield return 5;
     if(Arg("-plates179")){
      if(Arg("-polish182")){
       var ask=Favours179(true,6);while(ask.MoveNext())yield return ask.Current;
       yield return K.Tab;yield return 7;yield return K.RightArrow;yield return 12;
       yield return K.F7;yield return 8;Frame("joana-em-aberto");yield return 4;
       Verify(Campaign163.GetInt("Colares.Follow182")==7,"Fixar Joana");
       yield return K.Escape;yield return 10;yield return K.F7;yield return 21;
       Frame("objetivo");yield return 4;yield return K.F7;yield return 9;
      }
      var photos=Plates169();while(photos.MoveNext())yield return photos.Current;
      // End the fixed-view photography sweep on the walkable village path.
      Position(new Vector3(0,.14f,-73.5f),new Vector3(0,1.4f,-65));
      visitor.enabled=true;motor.enabled=true;Physics.SyncTransforms();yield return 20;
      if(Arg("-proof179")){
       var favour=Favours179(true);while(favour.MoveNext())yield return favour.Current;
       Position(new Vector3(0,.14f,-73.5f),new Vector3(0,1.4f,-65));
       motor.enabled=true;Physics.SyncTransforms();yield return 30;
       for(int n=0;n<350&&Campaign163.Pending;n++)yield return 2;
       Verify(!Campaign163.Pending&&Campaign163.Slot(0)?.photos.Length==6,"Salvar seis fotografias");
       Campaign163.Scan();
       var resume=Object.FindAnyObjectByType<Menu16>();
       typeof(Menu16).GetField("chosen",Hidden).SetValue(resume,0);
       resume.SendMessage("Load");yield return 30;
       Verify(Campaign163.Photos().Count()==6&&Campaign163.GetInt("Colares.Plates169")==15&&
        !Campaign163.Recovered(0)&&!film.Playing&&motor.enabled&&inv.Total==1,"Negativos após recarregar o disco");
       Verify(Campaign163.GetInt("Colares.Requests179")==(Arg("-polish182")?66:2)&&Campaign163.GetInt("Colares.Replies179")==0,
        "Pedido de Celina em aberto sem resposta prematura");
       yield return K.Tab;yield return 6;
       Object.FindAnyObjectByType<Notebook107>().SendMessage("Section",3);yield return 10;
       Frame("entrevistas-pendentes");yield return 5;yield return K.Escape;yield return 6;
       if(Arg("-polish182")){
        Verify(Campaign163.GetInt("Colares.Follow182")==7&&Campaign163.GetInt("Colares.Market182")==1,"Pedido e comparação no disco");
        var cancelled=Favours179(false,6,true);while(cancelled.MoveNext())yield return cancelled.Current;
        var joana=Favours179(false,6);while(joana.MoveNext())yield return joana.Current;
        var nilo=Favours179(false,7);while(nilo.MoveNext())yield return nilo.Current;
        Verify(Campaign163.GetInt("Colares.Replies179")==192&&Campaign163.GetInt("Colares.Follow182")==0&&inv.Total==1,"Conferir duas ajudas opcionais");
        yield return K.Tab;yield return 8;yield return K.RightArrow;yield return 8;
        yield return K.DownArrow;yield return 9;Frame("joana");yield return 7;
        yield return K.DownArrow;yield return 9;Frame("nilo");yield return 7;
        yield return K.P;yield return 10;
        var lens=Object.FindAnyObjectByType<PhotoArchive45>();
        var roll=Campaign163.Photos().OrderByDescending(x=>x).ToArray();
        int cursor=Read<int>(lens,"selected");
        Verify(lens.AlbumOpen&&roll[cursor].EndsWith("-field0.png"),"Atalho de Nilo após seis fotos");
        Debug.Log("RC182 atalho Nilo → negativo "+cursor);
        Frame("atalho");yield return 5;
        yield return K.Escape;yield return 10;
        Position(new Vector3(0,.14f,-73.5f),new Vector3(0,1.4f,-65));
        motor.enabled=true;yield return 30;
        for(int n=0;n<350&&Campaign163.Pending;n++)yield return 2;
        Verify(!Campaign163.Pending,"Salvar pedidos concluídos");
        Campaign163.Scan();resume.SendMessage("Load");yield return 30;
        Verify(Campaign163.GetInt("Colares.Replies179")==192&&Campaign163.GetInt("Colares.Follow182")==0&&inv.Total==1,"Persistência sem promover capítulo");
        Debug.Log("RC182 Joana e Nilo no disco, Celina em aberto, 1 documento, 6 imagens");
       }
      }
     }
     yield break;
    }
    Verify(false,"Encontrar um documento opcional para inspecionar");yield break;
   }
   foreach(var view in new (string,Vector3,Vector3)[]{
    ("09-porto",new(0,.2f,-70),new(0,1,-83)),("10-barranco",new(-10,.1f,-74),new(3,.3f,-84)),
    ("11-rua",new(0,.15f,-78),new(0,1.28f,-68)),("12-venda",new(1,.1f,-74),new(-6,1,-71)),
    ("13-pesca",new(-1,.1f,-74),new(6,1,-71)),("14-recado",new(0,.1f,-70),new(-6,1,-65)),
    ("15-rio",new(8,.1f,-77),new(-1,.6f,-81)),("16-curva",new(0,.1f,-63),new(1,1,-76))}){
    Position(view.Item2,view.Item3);motor.enabled=true;yield return 15;Filter(view.Item1);yield return 6;
   }
   if(!Arg("-before178")){
    var quay=GameObject.Find("Campos e margens/Desembarque sul");
    Verify(quay&&at.z< -96&&motor.isGrounded,"Novo ponto de entrega");
    Verify(Shader.GetGlobalFloat("_CanoeCutCount")>=5,"Recortes de água nos dois cascos novos");

    var creaks=Object.FindObjectsByType<CanoeMotion25>().Where(c=>c.name.StartsWith("Fishing canoe Sul")).Select(c=>c.GetComponent<AudioSource>()).ToArray();
    Verify(creaks.Length==2&&creaks.All(s=>s&&s.isPlaying&&s.timeSamples>0&&s.spatialBlend==1),"Amarras com reprodução espacial");
    foreach(var v in new (string,Vector3,Vector3)[]{
     ("17-amarra",new(0,.36f,-96),new(-2.79f,-.05f,-95)),
     ("18-cascos",new(0,.36f,-92),new(2,.25f,-95)),
     ("19-trapiche",new(0,.1f,-81),new(0,1,-94)),
     ("20-margem",new(-.12f,.35f,-92.8f),new(-10,.26f,-90)),
     ("21-vila",new(0,.36f,-89),new(.2f,1.49f,-74)),
     ("22-tabua",new(0,.28f,-86.5f),new(-2.9f,1.39f,-83.26f)),
     ("23-rede",new(-.41f,.35f,-92.7f),new(1.39f,1.72f,-90.9f))}){
      Position(v.Item2,v.Item3);motor.enabled=true;yield return 10;Filter(v.Item1);yield return 4;
    }
    // Approach both sides of the jetty for real and walk down the slope to the edge.
    foreach(int side in new[]{-1,1}){
     Position(new(0,.37f,-94),new(5*side,1,-94));motor.enabled=true;yield return 6;
     KeyPress(K.W,K.LeftShift);yield return 40;KeyPress();yield return 5;
     var end=visitor.transform.position;
     Verify(motor.isGrounded&&side*end.x>.6f&&side*end.x<1.45f&&end.y>.3f,"Proteção lateral "+side);
    }
    var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
    typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(sky,0f);
    Position(new(0,.36f,-96),new(0,1,-84));motor.enabled=true;yield return 10;Filter("24-noite");yield return 6;
    yield return K.F;yield return 14;Filter("25-lanterna");yield return 5;
    Position(new(0,.36f,-96),new(0,1,-109));motor.enabled=true;yield return 6;
    KeyPress(K.W);yield return 47;KeyPress();yield return 8;
    Verify(motor.isGrounded&&visitor.transform.position.z> -98&&visitor.transform.position.z< -96,"Extremidade do trapiche");
   }
  }
 }
}
