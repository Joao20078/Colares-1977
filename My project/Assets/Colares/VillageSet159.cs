using System;
using System.Collections.Generic;
using UnityEngine;

namespace Colares {
 public sealed partial class VillageSet159:ScriptableObject {
  internal static Vector3 ShopLamp {get;private set;}
  public Mesh[] clothes,tables;
  public Mesh frame,glass,record;
  public Mesh sprig,package,compass;
  public Material paint,glow;

  // The resource holds only shared meshes. Transforms and timers belong to the current scene.
  internal sealed class Houses {
   readonly List<Transform> linen=new();
   readonly List<Transform> shades=new();
   Transform jetty,clinicShade;
   public bool UnderCover(Vector3 eye){
    if(clinicShade){
     var pos=eye-clinicShade.position;
     if(Mathf.Abs(pos.x)<1.43f&&pos.z>-.98f&&pos.z<1.48f&&pos.y<2.45f)return true;
    }
    if(jetty){
     var at=jetty.InverseTransformPoint(eye);
     if(Mathf.Abs(at.x)<1.52f&&Mathf.Abs(at.z)<1.57f&&at.y<2.65f)return true;
    }
    foreach(var home in shades){
     var local=home.InverseTransformPoint(eye);
     if(local.y<2.91f&&Mathf.Abs(local.x)<1.7f&&local.z>=-7.43f&&local.z<=-3.1f)return true;
    }
    return false;
   }
   readonly List<Quaternion> bindings=new();
   readonly List<MeshRenderer> fires=new();
   readonly List<float> seeds=new();
   readonly MaterialPropertyBlock flame=new();
   static readonly int Tint=Shader.PropertyToID("_BaseColor");
   static readonly string[] headlines={Lex.Key("VillageSet.0"),Lex.Key("VillageSet.1"),Lex.Key("VillageSet.2")};
   static readonly string[] entries={
    Lex.Key("VillageSet.3"),
    Lex.Key("VillageSet.4"),
    Lex.Key("VillageSet.5")
   };
   float next;
   Transform net;
   Quaternion hung;
   Material flood;
   public void Dispose(){if(boards)UnityEngine.Object.Destroy(boards);if(windowFill)UnityEngine.Object.Destroy(windowFill.gameObject);if(clinicShade)UnityEngine.Object.Destroy(clinicShade.gameObject);if(jetty)UnityEngine.Object.Destroy(jetty.gameObject);if(flood)UnityEngine.Object.Destroy(flood);}
   Transform ribbon;
   float nextTap,replyTap;
   void Clappers(float gust,Camera eye){
    if(!ribbon)return;
    bool listening=eye&&(eye.transform.position-ribbon.position).sqrMagnitude<11*11&&
     !StoryEvents1211.Active&&!AnomalyDirector.Active&&!VillageDialogue10.Speaking;
    float catchWind=listening?Mathf.Clamp01((Time.time-nextTap+1)*3):0;
    float tick=Time.time;
    ribbon.localRotation=Quaternion.Euler(6+gust*.86f*Mathf.Sin(tick*1.63f),0,
     gust*.53f*Mathf.Sin(tick*2.25f)+13*catchWind);
    if(!listening){replyTap=0;return;}
    if(replyTap>0&&tick>=replyTap){
     AmbientSound130.Play(AmbientSound130.Cue.Wood,AmbientSound130.Bus.Ambiente,ribbon.position,.33f,true,1.28f);
     replyTap=0;
    }
    if(tick<nextTap)return;
    nextTap=tick+Mathf.Lerp(14,6,Mathf.Clamp01(gust/17));
    replyTap=tick+.58f;
    AmbientSound130.Play(AmbientSound130.Cue.Wood,AmbientSound130.Bus.Ambiente,ribbon.position,.41f,true,1.51f);
   }
   void Stops(Transform region,VillageSet159 set,System.Action<Vector3,float,bool> lamp){
    var figures=new Dictionary<string,Mesh>();
    foreach(var m in Resources.LoadAll<Mesh>("Ramos168"))figures.Add(m.name,m);
    if(!figures.ContainsKey("Ramos168")||!figures.ContainsKey("Pedidos")||!figures.ContainsKey("Revelação")||
       !figures.ContainsKey("Taquaras")||!figures.ContainsKey("Fita de vento")||!figures.ContainsKey("Cheia")||!figures.ContainsKey("Balança")){Debug.LogError("Colares / Ramos168");return;}
    Transform Site(string name,Vector3 point,float yaw,Vector3 center,Vector3 size){
     var obj=new GameObject(name);
     var t=obj.transform;t.SetParent(region,false);t.SetPositionAndRotation(point,Quaternion.Euler(0,yaw,0));
     obj.AddComponent<MeshFilter>().sharedMesh=figures[name=="Salga"?"Ramos168":name];
     obj.AddComponent<MeshRenderer>().sharedMaterial=set.paint;
     Solid(t,center,size);
     return t;
    }
    void Solid(Transform t,Vector3 center,Vector3 size){
     var box=t.gameObject.AddComponent<BoxCollider>();
     box.center=center;box.size=size;
    }
    // The four observation spots already have archive IDs. Leave the street,
    // both end doors and the edge of the crossing open in either direction.
    var fish=Site("Salga",new(-48.08f,.66f,-24.46f),-14,new(0,.326f,.056f),new(2.2f,.69f,.584f));
    foreach(int sign in new[]{-1,1})Solid(fish,new(1.06f*sign,1.23f,0),new(.144f,1.39f,.152f));
    var wind=Site("Taquaras",new(150.17f,.15f,17.67f),198,new(-.53f,1,0),new(.202f,2.43f,.19f));
    var tie=new GameObject("Fita de vento");
    tie.transform.SetParent(wind,false);ribbon=tie.transform;ribbon.localPosition=new(.15f,2.018f,.116f);
    tie.AddComponent<MeshFilter>().sharedMesh=figures[tie.name];
    tie.AddComponent<MeshRenderer>().sharedMaterial=set.paint;
    var market=Site("Balança",new(3.86f,-.05f,145.1f),217,new(0,.422f,.09f),new(2.984f,.94f,1.17f));
    foreach(int side in new[]{-1,1})Solid(market,new(1.27f*side,1.54f,0),new(.13f,1.38f,1.28f));
    Solid(market,new(0,2.29f,0),new(2.98f,.346f,1.51f));
    lamp(market.TransformPoint(-1.045f,1.74f,.46f),.59f,true);
    var chapel=Site("Pedidos",new(-3.35f,-.05f,174.58f),159,new(0,.81f,.045f),new(.94f,1.74f,.58f));
    PhotoArchive45.Subject(0,fish,new(-.133f,1.4f,.092f));
    PhotoArchive45.Subject(1,ribbon,Vector3.down*.98f);
    PhotoArchive45.Subject(2,market,new(.8f,1.29f,.24f));
    PhotoArchive45.Subject(3,chapel,new(-.146f,.876f,.234f));
    lamp(chapel.TransformPoint(.006f,1.314f,.312f),.46f,true);
    Site("Cheia",new(188.52f,-.05f,10.61f),251,new(-.186f,.96f,.02f),new(.895f,2.07f,.481f));
    var cabin=Site("Revelação",new(231,.012f,35.35f),173,new(0,.393f,.079f),new(1.65f,.91f,.72f));
    foreach(int sign in new[]{-1,1})Solid(cabin,new(1.233f*sign,1,0),new(.124f,2.09f,.124f));

    // Restrict pruning to the low understory. Check both LODs and their swept
    // footprint, otherwise the foliage can reappear over the fishing ledger.
    int layer=LayerMask.NameToLayer("Detalhes da vila");
    bool Clear(Vector3 p){
     bool Rect(float x,float z,float w,float h)=>Mathf.Abs(p.x-x)<w&&Mathf.Abs(p.z-z)<h;
     return Rect(-46,-15,3.62f,3.15f)||Rect(-48,-24,1.95f,2.62f)||
      Rect(-5.62f,-65.82f,3.39f,2.89f)||Rect(150,16.9f,1.3f,1.44f)||
      Rect(3.65f,144.5f,1.98f,1.96f)||Rect(-3.8f,174.1f,1.21f,1.47f)||
      Rect(187.26f,9.85f,3.06f,1.8f)||Rect(231,33.74f,1.93f,2.31f)||
      Rect(72,-4.68f,1.97f,3.37f);
    }
    foreach(string root in new[]{"RC97 Tropical understory","RC1163 Northern understory","Mata e rio 155","RC149 Margens e sub-bosque","Encomendas 156","Sub-bosque 155","Ribeira 156",region.name}){
     var group=GameObject.Find(root);if(!group)continue;
     foreach(var plant in group.GetComponentsInChildren<MeshRenderer>()){
      switch(plant.name){
       case "Near foliage": case "Far foliage": case "Folhagem de margem": case "Pacova":
       case "Samambaia": case "Helicônia": case "Várzea": case "Capoeira": break;
       default:continue;
      }
      if(Clear(plant.bounds.center)||Clear(plant.transform.position))plant.enabled=false;
      else if(plant.name!="Várzea"&&layer>=0&&plant.gameObject.layer==0&&!plant.TryGetComponent<Collider>(out _))plant.gameObject.layer=layer;
     }
    }
   }
   void Landing(Transform region,VillageSet159 set,System.Action<Vector3,float,bool> lamp){
    var models=new Dictionary<string,Mesh>();
    foreach(var m in Resources.LoadAll<Mesh>("Colares/Porto162"))models.Add(m.name,m);
    if(models.Count!=5){Debug.LogError("Colares / Porto162");return;}
    Transform Make(string id,Transform parent,Vector3 at,float yaw=0,Material material=null){
     var obj=new GameObject(id);
     obj.transform.SetParent(parent,false);obj.transform.localPosition=at;
     obj.transform.localRotation=Quaternion.Euler(0,yaw,0);
     obj.AddComponent<MeshFilter>().sharedMesh=models[id];
     obj.AddComponent<MeshRenderer>().sharedMaterial=material?material:set.paint;
     return obj.transform;
    }
    var bank=GameObject.Find("Mata e rio 155");
    for(int side=-1;side<2;side+=2){
     bool shop=side<0;
     var stall=Make(shop?"Porto162":"Pesca",region,new Vector3(side*5.38f,0,-71.19f),side*52);
     stall.name=shop?"Venda da chegada":"Abrigo da pesca";
     void Hull(Vector3 center,Vector3 size){
      var c=stall.gameObject.AddComponent<BoxCollider>();c.center=center;c.size=size;
     }
     if(shop)Hull(new(0,1.25f,0),new(4.15f,2.68f,2.72f));
     else{
      foreach(int s in new[]{-1,1})foreach(int z in new[]{-1,1})Hull(new(1.81f*s,1.17f,.987f*z),new(.18f,2.4f,.18f));
      Hull(new(0,.44f,.65f),new(3.65f,.92f,.72f));
      Hull(new(-1.45f,.9f,-1.12f),new(.69f,1.9f,.38f));
      net=Make("Rede",stall,new(0,.91f,.42f));hung=net.localRotation;
     }
     Hull(new(shop?-1.31f:1.11f,.27f,-1.72f),new(.932f,.55f,.67f));
     var roof=new GameObject("Roof").transform;
     roof.SetParent(stall,false);roof.localPosition=Vector3.up*2.53f;
     roof.gameObject.AddComponent<BoxCollider>().size=shop?new(4.76f,.32f,3.92f):new(4.43f,.29f,2.72f);
     var hook=stall.TransformPoint(shop?1.65f:-1.48f,1.80f,shop?-1.75f:-.94f);
     if(shop)ShopLamp=hook;
     lamp(hook,.79f,true);
     if(bank)foreach(Transform herb in bank.transform){
      if(herb.name!="Folhagem de margem")continue;
      var point=stall.InverseTransformPoint(herb.position);
      if(Mathf.Abs(point.x)<2.34f&&Mathf.Abs(point.z)<1.77f)herb.gameObject.SetActive(false);
     }
    }
    // Only replace the baked verge at the landing, leaving every other path intact.
    var roads=GameObject.Find("Caminhos 157");
    if(roads)foreach(Transform first in roads.transform){
     if(first.name!="Picada da rua"||(first.position-new Vector3(0,0,-78)).sqrMagnitude>.01f)continue;
     foreach(Transform part in first)
      if(part.name.StartsWith("Picada0-157-",System.StringComparison.Ordinal))part.gameObject.SetActive(false);
     break;
    }
    Make("Beira",region,Vector3.zero);
    var puddle=GameObject.Find("RC1162 Mud roads/Road puddle 1");
    var shader=Resources.Load<Shader>("Varzea167");
    if(shader&&shader.isSupported){
     flood=new Material(shader){name="Barro da várzea"};
     var track=GameObject.Find("RC101 Muddy roads/Rain puddles");
     if(track&&track.TryGetComponent<Renderer>(out var wet))wet.sharedMaterial=flood;
     if(puddle)foreach(Transform pool in puddle.transform.parent)
      if(pool.name.StartsWith("Road puddle ",StringComparison.Ordinal)&&pool.TryGetComponent<Renderer>(out var patch))
       patch.sharedMaterial=flood;
     var edge=Make("Chuva",region,Vector3.zero,0,flood).GetComponent<Renderer>();
     var block=new MaterialPropertyBlock();
     block.SetFloat("_Radial",0);
     edge.SetPropertyBlock(block);
    }else if(puddle&&puddle.TryGetComponent<Renderer>(out var sheen)){
     Make("Chuva",region,Vector3.zero,0,sheen.sharedMaterial);
    }
   }
   // One reusable mesh. Its origin is the hinge, the inner edges meet over
   // the existing 1.15 m panes. No rigidbodies in the path to the front door.
   Mesh boards;
   static Mesh Joinery(){
    var v=new List<Vector3>();var t=new List<int>();var paint=new List<Color>();
    void Piece(Vector3 at,Vector3 size,float pitch,Color wood){
     var rotation=Quaternion.Euler(pitch,0,0);
     Vector3 Point(int i)=>at+rotation*Vector3.Scale(new Vector3((i&1)-.5f,((i>>1)&1)-.5f,((i>>2)&1)-.5f),size);
     void Face(int a,int b,int c,int d,float light){
      int s=v.Count;
      v.Add(Point(a));v.Add(Point(b));v.Add(Point(c));v.Add(Point(d));
      Color ink=wood*light;ink.a=1;
      for(int i=0;i<4;i++)paint.Add(ink);
      t.Add(s);t.Add(s+1);t.Add(s+2);t.Add(s);t.Add(s+2);t.Add(s+3);
     }
     Face(0,2,3,1,1);Face(4,5,7,6,.88f);Face(0,4,6,2,.73f);
     Face(1,3,7,5,.8f);Face(0,1,5,4,.65f);Face(2,6,7,3,1.18f);
    }
    var rim=new Color(.216f,.115f,.067f);
    foreach(float x in new[]{.032f,.54f})Piece(new(x,0,0),new(.062f,1.184f,.056f),0,rim);
    foreach(float y in new[]{-.55f,0,.55f})Piece(new(.286f,y,0),new(.45f,.078f,.058f),0,rim);
    for(int i=0;i<12;i++){
     float y=i<6?-.467f+i*.078f:.077f+(i-6)*.078f;
     Piece(new(.286f,y,0),new(.45f,.088f,.024f),-27,new Color(.266f,.149f,.082f)*(1-.049f*(i%4)));
    }
    foreach(float y in new[]{-.466f,.466f})Piece(new(.088f,y,-.035f),new(.17f,.036f,.019f),0,new(.067f,.053f,.038f));
    var m=new Mesh{name="Veneziana de cedro"};
    m.SetVertices(v);m.SetTriangles(t,0);m.SetColors(paint);m.RecalculateNormals();m.RecalculateBounds();m.UploadMeshData(true);return m;
   }
   sealed class Leaf {
    internal Transform pivot,house;
    internal float phase,sign,angle;
    internal bool visible,abandoned;
   }
   readonly List<Leaf> windows=new();
   Light windowFill;
   Transform clearing;
   internal static bool ShutHouse(Transform house)=>house.name is "Casa 6" or "Casa 12";
   void MoveLeaves(float day,Camera eye){
    if(!eye)return;
    var viewer=eye.transform.position;
    float shortest=36;
    Transform nearest=null;
    foreach(var leaf in windows){
     var pivot=leaf.pivot;
     if(!pivot)continue;
     float distance=(pivot.position-viewer).sqrMagnitude;
     bool visible=distance<38*38;
     if(visible!=leaf.visible){pivot.gameObject.SetActive(visible);leaf.visible=visible;}
     if(!visible)continue;
     if(distance<shortest){shortest=distance;nearest=leaf.house;}
     float shut=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.29f+.185f*leaf.phase,.40f+.185f*leaf.phase,day));
     if(leaf.abandoned)shut=1;
     else if(!Menu16.FreeExploration){
      // A few kitchens stay open through the last shift. The two closed,
      // unlit fronts keep the road passable and the objects inside reachable.
      shut=Mathf.SmoothStep(.07f,1,Mathf.InverseLerp(.145f-.018f*leaf.phase,.111f,day));
     }
     foreach(var villager in VillageResident10.ActiveResidents)
      if(villager&&villager.ClosingAt(leaf.house)){shut=1;break;}
     float knock=AnomalyDirector.Draught(pivot.position);
     float opening=Mathf.Max(1-shut,knock);
     float next=Mathf.MoveTowards(leaf.angle,opening,knock>0?.42f:.094f);
     if(leaf.angle==next)continue;
     leaf.angle=next;
     pivot.localRotation=Quaternion.Euler(0,leaf.sign*(144+12*leaf.phase)*Mathf.SmoothStep(0,1,next),0);
    }
    // Spill through the entrance. Only one local, shadowless bounce light even at night.
    if(!windowFill)return;
    bool inside=false;
    if(nearest){
     var local=nearest.InverseTransformPoint(viewer);
     inside=Mathf.Abs(local.x)<3.38f&&local.z> -3.3f&&local.z<3.31f;
    }
    // The pad near the back wall of the abandoned cabin gets no entrance
    // light. Reuse the same bounce within its walls, without relighting a wick.
    bool desk=false;
    float spill=0;
    if(clearing&&(viewer-clearing.position).sqrMagnitude<49){
     var room=clearing.parent.InverseTransformPoint(viewer);
     desk=Mathf.Abs(room.x)<3&&room.z> -2.52f&&room.z<2.5f&&room.y<3.45f;
     spill=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-2.52f,-1.32f,room.z));
    }
    if(desk){
     var source=clearing.position+new Vector3(-.47f,1.51f,-.39f);
     windowFill.transform.position=source;
     windowFill.range=3.68f;
     windowFill.color=new(.637f,.786f,.861f);
     float bounce=spill*(1.13f+1.76f*Power(day,.63f,source));
     windowFill.intensity=Mathf.MoveTowards(windowFill.intensity,bounce,.53f);
    }else if(inside){
     windowFill.range=5.28f;
     var source=nearest.TransformPoint(0,2.55f,-1.46f);
     windowFill.transform.position=source;
     float warm=Power(day,WindowSeed(nearest.position),source);
     windowFill.color=Color.Lerp(new(.818f,.844f,.792f),new(1,.626f,.324f),1-day);
     windowFill.intensity=Mathf.MoveTowards(windowFill.intensity,1.42f*warm+.81f*day,.16f);
    }else windowFill.intensity=Mathf.MoveTowards(windowFill.intensity,0,.24f);
    windowFill.enabled=windowFill.intensity>.01f;
   }
   readonly List<Transform> palms=new();
   readonly List<Quaternion> leaning=new();
   public Houses(VillageSet159 set,Transform street,OptionalArchive68 book){
    var accesses=Doorstep169.Gardens(street);
    int layer=LayerMask.NameToLayer("Detalhes da vila");
    MeshRenderer Place(Transform parent,string label,Mesh shape,Vector3 p,Material mat){
     var obj=new GameObject(label);
     if(layer>=0)obj.layer=layer;
     obj.transform.SetParent(parent,false);obj.transform.localPosition=p;
     obj.AddComponent<MeshFilter>().sharedMesh=shape;
     var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;
     return renderer;
    }
    var parts=new Dictionary<string,Mesh>();
    foreach(var piece in Resources.LoadAll<Mesh>("Colares/Estuario161"))parts.Add(piece.name,piece);
    if(parts.Count==12&&parts.ContainsKey("Ramal")&&parts.ContainsKey("Sulcos")&&parts.ContainsKey("Estuario161")&&parts.ContainsKey("Pouso")){
     var region=new GameObject("Campos e margens").transform;
     Transform Plant(string shape,Vector3 pos,float yaw=0,float scale=1){
      var obj=Place(region,shape,parts[shape],pos,set.paint);
      obj.transform.localRotation=Quaternion.Euler(0,yaw,0);
      obj.transform.localScale=Vector3.one*scale;
      if(shape=="Várzea"){
       palms.Add(obj.transform);leaning.Add(obj.transform.localRotation);
      }
      return obj.transform;
     }
     void Lamp(Vector3 p,float size,bool illuminate)=>LightFixture(p,size,illuminate,false);
     void LightFixture(Vector3 p,float size,bool illuminate,bool porch){
      var hook=Place(region,"Lampião",set.frame,p,set.paint);
      var fire=Place(region,"Chama",set.glass,p,set.glow);
      hook.transform.localScale=fire.transform.localScale=Vector3.one*size;
      fires.Add(fire);seeds.Add(WindowSeed(p));
      if(!illuminate)return;
      var obj=new GameObject("Lampião do largo");
      obj.transform.SetParent(region,false);obj.transform.position=p+Vector3.back*.19f;
      var light=obj.AddComponent<Light>();
      if(porch)obj.name="Lampião do esteio";
      light.type=LightType.Point;light.range=porch?4.48f:5.4f;light.intensity=porch?1.51f:2.85f;
      light.color=new Color(1,.56f,.217f);light.shadows=LightShadows.None;
     }
     Landing(region,set,Lamp);
     // The trail used to run off a perfectly straight, empty plane at Z 280.
     var north=GameObject.Find("Northern extension terrain");
     if(north){
      foreach(var piece in Resources.LoadAll<Mesh>("Reportagem165"))
       if(piece.name=="Mangue"||piece.name=="Taboa")parts[piece.name]=piece;
      if(parts.ContainsKey("Mangue")&&parts.ContainsKey("Taboa")){
       SouthLanding(region,set,flood,Plant,Lamp);
       var marsh=new System.Random(19771209);
       float Jitter()=>2*(float)marsh.NextDouble()-1;
       void Habitat(Vector3 p,bool tree,float size,bool barrier=false){
        var obj=Plant(tree?"Mangue":"Taboa",p,158*Jitter(),size);
        if(tree&&barrier){
         obj.gameObject.layer=0;
         var trunk=obj.gameObject.AddComponent<CapsuleCollider>();
         trunk.center=new(.084f,1,0);trunk.radius=.41f;trunk.height=2.55f;
        }
       }
       for(int i=-16;i<=16;i++){
        float x=i*3.24f;
        float z=278.33f+1.2f*Mathf.Sin(i*.72f)+.71f*Jitter();
        bool tree=i!=0&&i%4!=0;
        if(tree)Habitat(new(x,-.095f,z),true,1.04f+.35f*Jitter(),true);
        Habitat(new(x+Jitter(),-.08f,z-1),false,1.12f+.32f*Jitter());
        Habitat(new(x+1.41f,-.11f,z+1),false,1.36f+.52f*Jitter());
        if(i%5==1||i%5==-1)Plant("Várzea",new Vector3(x,-.11f,z-.8f),x*21,1.35f);
       }
       // Old net racks and bait baskets flank the last open stretch of path.
       for(int side=-1;side<=1;side+=2){
        for(int i=0;i<10;i++){
         float z=250+i*2.73f;
         float x=side*(4.94f+1.95f*Jitter());
         if(i%3==0)Plant("Várzea",new Vector3(x,-.105f,z),z*13,1.1f+.25f*Jitter());
         Habitat(new(side*(2.33f+.48f*Jitter()),-.086f,z),false,.96f+.31f*Jitter());
         Plant("Samambaia",new Vector3(x*.69f,-.08f,z+1),x*35,.83f);
        }
       }
       Plant("Pescaria",new Vector3(-1.81f,.067f,274.46f),-32,.94f);
       for(int i=-2;i<2;i++){
        var rack=Plant("Cordame",new Vector3(i*2.75f,0,276.95f),0);
        rack.gameObject.layer=0;
        var fence=rack.gameObject.AddComponent<BoxCollider>();fence.center=new(1.375f,.54f,0);fence.size=new(2.75f,1.29f,.19f);
       }
       for(int i=0;i<23;i++){
        float z=100+i*7.45f;
        float x=-54+.49f*Jitter();
        if(i%4!=1)Habitat(new(x,-.16f,z),true,1.02f+.32f*Jitter(),true);
        Habitat(new(x+.84f,-.09f,z+1.3f),false,1.28f);
        Habitat(new(x-.16f,-.14f,z-1.61f),false,1.15f);
       }
      }
     }
     var road=GameObject.Find("RC03 Amazon village");
     if(road){
      var block=road.transform.Find("Chapel");
      // Only retire the closed RC03 placeholder when the north square is present.
      // Its referenced warm light remains alive for Phenomena12.
      if(block&&block.Find("Chapel body")&&block.Find("Door")&&
         (block.position-new Vector3(0,0,72)).sqrMagnitude<.04f&&GameObject.Find("Largo das promessas")){
       foreach(Transform child in block){
        if(child.name=="Tower"||child.name=="Cross horizontal"||child.name=="Cross vertical"||
           child.name=="Door"||child.name=="Roof"||child.name=="Chapel body"||child.name=="Lantern glass")
         child.gameObject.SetActive(false);
       }
       void ContinueRoad(string shape,GameObject surface){
        if(!surface||!surface.TryGetComponent<Renderer>(out var original)||!original.sharedMaterial)return;
        Place(region,shape,parts[shape],new Vector3(0,0,73),original.sharedMaterial);
       }
       ContinueRoad("Ramal",GameObject.Find("Main street"));
       ContinueRoad("Sulcos",GameObject.Find("Mud tracks"));
       var rest=Plant("Pouso",new Vector3(-6.53f,0,72),-90);
       rest.gameObject.layer=0;
       void Hull(Vector3 at,Vector3 size){
        var box=rest.gameObject.AddComponent<BoxCollider>();box.center=at;box.size=size;
       }
       Hull(new Vector3(0,.397f,.681f),new Vector3(3.65f,.87f,.659f));
       foreach(int side in new[]{-1,1})foreach(int z in new[]{-1,1})
        Hull(new Vector3(1.81f*side,1.18f,z*.987f),new Vector3(.19f,2.4f,.19f));
       var roof=new GameObject("Roof de palha").transform;
       roof.SetParent(rest,false);roof.localPosition=Vector3.up*2.5f;
       roof.gameObject.AddComponent<BoxCollider>().size=new Vector3(4.45f,.24f,2.81f);
       var hook=rest.TransformPoint(0,1.773f,-.984f);
       Lamp(hook,.68f,false);
       var kept=block.Find("Warm lantern");
       if(kept)kept.position=hook;
       // Keep the old perimeter except where a continuous road now leads north.
       foreach(Transform edge in road.transform){
        if(edge.name!="Map boundary"||Mathf.Abs(edge.position.z-89)>.01f||
           !edge.TryGetComponent<BoxCollider>(out var barrier)||!barrier.enabled||
           Mathf.Abs(barrier.bounds.size.x-110)>.1f)continue;
        if(!Physics.Raycast(new Vector3(0,1,90),Vector3.down,1.45f,~0,QueryTriggerInteraction.Ignore))continue;
        var dim=barrier.bounds.size;
        barrier.enabled=false;
        foreach(int side in new[]{-1,1}){
         var wing=new GameObject("Limite lateral da rua");
         wing.transform.SetParent(region,false);
         wing.transform.position=edge.position+Vector3.right*(side*29.25f);
         wing.AddComponent<BoxCollider>().size=new Vector3(51.5f,dim.y,dim.z);
        }
       }
      }
      foreach(Transform post in road.transform){
       if(!post.gameObject.activeInHierarchy||post.name!="Street pole")continue;
       Vector3 bottom=post.position;bottom.y=0;
       Plant("Estuario161",bottom).name="Poste com braço";
       if(bottom.z<59)Plant("Fiação",bottom);
       var socket=bottom+new Vector3(-.83f,3.37f,0);
       Lamp(socket,1,false);
       foreach(Transform light in road.transform){
        if(Mathf.Abs(light.position.z-bottom.z)>.015f||Mathf.Abs(light.position.x-bottom.x)>.05f)continue;
        if(light.name=="Warm lantern")light.position=socket;
        if(light.name=="Lantern glass"&&light.TryGetComponent<Renderer>(out var oldGlass))oldGlass.enabled=false;
       }
      }
     }
     foreach(int side in new[]{-1,1}){
      var basePoint=new Vector3(side*2.68f,0,166.65f);
      var pier=Plant("Promessa",basePoint);
      pier.gameObject.layer=0;
      var col=pier.gameObject.AddComponent<BoxCollider>();
      col.center=new Vector3(0,1.26f,0);col.size=new Vector3(.57f,2.59f,.57f);
      Lamp(basePoint+new Vector3(0,.958f,-.538f),.62f,true);
      for(int j=0;j<7;j++)
       Plant("Cordame",new Vector3(-67.25f+j*2.75f,0,-32+side*1.60f));
      Plant("Pescaria",new Vector3(-51.67f,.309f,-32+side*1.237f),90,.71f);
     }
     Plant("Cipó",new Vector3(190.3f,0,8));
     var dice=new System.Random(19771017);
     int slot=0;
     void Border(float x,float z,bool tall=false,float k=1){
      var p=new Vector3(x,.69f,z);
      if(!Physics.Raycast(p,Vector3.down,out var hit,1.14f,~0,QueryTriggerInteraction.Ignore)||
         hit.normal.y<.75f||hit.point.y>.35f)return;
      float size=k*(.84f+.36f*(float)dice.NextDouble());
      float yaw=360*(float)dice.NextDouble();
      if(Doorstep169.Any(accesses,hit.point,(tall?1.76f:1.31f)*size))return;
      if(tall)Plant("Várzea",hit.point,yaw,size);
      Plant(slot++%3==0?"Helicônia":"Samambaia",hit.point,yaw,size*.94f);
     }
     // Plant in the gaps between approaches. Keep the path to the pier and the doors open.
     for(int j=0;j<7;j++){
      float z=-56+18*j;
      Border(5.35f,z,j%2==1);Border(-5.67f,z-1,j%3==0);
      Border(-4.38f,z+1);Border(4.85f,z-2.19f);
     }
     Border(-3.85f,-74.53f,false,.87f);Border(4.04f,-74.39f,false,.69f);
     Border(-3.59f,-68.42f,false,.72f);Border(4.56f,-68.34f);
     Border(-7.07f,-74.15f,true);Border(7.67f,-73.74f,true);
     Border(-5.04f,69.43f,true);Border(-5.16f,74.44f);
     Border(5.3f,82,true);Border(-5.8f,92.42f,true);
     for(int i=0;i<34;i++){
      int side=i%2==0?-1:1;
      float x=25+i*4.77f;
      Border(x,side*(2.44f+(float)dice.NextDouble()*1.29f),i%6==2);
      Border(x+.71f,side*2.06f,false,.76f);
     }
     foreach(int side in new[]{1,-1}){
      Border(187,8+side*2.234f,true);
      Border(188.25f,8+side*1.826f);Border(185.1f,8+side*1.73f);
      Border(202,8+side*2.51f,true);
      Border(3.21f*side,166.32f);Border(2.41f*side,166.21f,false,.59f);
      Border(9.28f*side,174.55f,true,.94f);
      Border(8.11f*side,162.5f,true,.86f);
      Border(-44.82f,-32+side*3.9f,true);
      Border(-39.11f,-32+side*2.76f);
      Border(-47.21f,-32+side*9.4f,true);
     }
     for(int i=0;i<12;i++){
      int side=i%2==0?-1:1;
      float z=75.36f+i*1.71f;
      Border(side*(i<2?3.59f:2.7f+.62f*(float)dice.NextDouble()),z,i==6||i==9);
      Border(side*4.36f,z-.72f,false,.75f);
     }
     Stops(region,set,Lamp);
     // Small kerosene lamps on opposite sides of the northern street. The same
     // circuit as the square handles weather, nightfall, distance and outages.
     var northernLots=GameObject.Find("RC18 World Expansion");
     if(northernLots)foreach(int door in new[]{2,7}){
      var house=northernLots.transform.Find("Residencia norte "+door);
      if(!house)continue;
      var seat=house.TransformPoint(door==2?2.507f:-2.507f,1.772f,-4.681f);
      LightFixture(seat,.57f,true,true);
     }
     if(Press170.Library)Press170.Library.RestStops(region,accesses);
     foreach(int side in new[]{-1,1})for(int n=0;n<14;n++){
      float z0=56.78f+n*1.29f+side*.87f;
      Border(side*(8.4f+Mathf.Sin(z0*.66f)*2.31f),z0,n%4==0,1.06f);
      if(n%3==1)Border(side*12.62f,z0,true,1.3f);
     }
     for(int n=0;n<18;n++)Border(20+n*1.25f,8+(n%2==0?1:-1)*(3.66f+Mathf.Sin(n*.63f)),n%3==1);
    Debug.Log($"Colares estuário {region.childCount} peças, {palms.Count} touceiras, {slot} canteiros");
    }else Debug.LogError("Conjunto Estuario161 incompleto");
    foreach(string root in new[]{"RC1271 World details","RC1183 Household details"}){
     var lots=GameObject.Find(root);
     if(!lots)continue;
     foreach(Transform lot in lots.transform){
     bool across=lot.name.StartsWith("Yard ",StringComparison.Ordinal);
     if(!across&&!lot.name.StartsWith("Household detail ",StringComparison.Ordinal))continue;
     int pattern=Mathf.Abs(Mathf.RoundToInt(lot.position.z*2.7f+lot.position.x));
     int prior=lot.childCount;
     for(int j=0;j<prior;j++){
      Transform flat=lot.GetChild(j);
      if(flat.name!="Hanging laundry")continue;
      var original=across?flat.Find("Cotton cloth"):flat;
      if(!original||!original.TryGetComponent<MeshRenderer>(out var old))continue;
      var p=flat.localPosition;p.y=across?1.85f:1.8f;
      int slot=Mathf.RoundToInt((across?p.z/.7f:p.x*1.84f)+1.5f);
      var obj=Place(lot,"Roupa ao vento",set.clothes[(pattern+slot*3)%set.clothes.Length],p,set.paint);
      linen.Add(obj.transform);old.enabled=false;
      bindings.Add(across?Quaternion.Euler(0,90,0):Quaternion.identity);
      obj.transform.localRotation=bindings[^1];
      if(original.TryGetComponent<Collider>(out var block))block.enabled=false;
     }
     }
    }
    bool append=book&&book.documents.Length==8&&book.titles.Length==8&&book.notes.Length==8;
    var textiles=new Dictionary<string,Mesh>();
    foreach(var piece in Resources.LoadAll<Mesh>("Colares/Varandas16"))textiles[piece.name]=piece;
    if(textiles.TryGetValue("Posto",out var shade16))
     clinicShade=Place(null,"Lona do posto",shade16,new Vector3(-9,0,109),set.paint).transform;
    if(textiles.TryGetValue("Cais",out var roof16))
     jetty=Place(null,"Abrigo das linhas",roof16,new Vector3(-54.875f,.32f,-32),set.paint).transform;
    var extras=new Transform[3];
    boards=Joinery();
    var cabin=GameObject.Find("Abandoned cabin");
    if(cabin)clearing=cabin.transform.Find("Old table");
    windowFill=new GameObject("Luz refletida na soleira").AddComponent<Light>();
    windowFill.type=LightType.Point;windowFill.range=5.28f;windowFill.intensity=0;windowFill.enabled=false;
    windowFill.shadows=LightShadows.None;
    foreach(Transform home in street){
     Transform room=home.Find("RC06 Interior");
     if(!room||!home.name.StartsWith("Casa ")||!int.TryParse(home.name.Substring(5),out int id))continue;
     int kind=id==2||id==6||id==12?0:id==3||id%3==1?1:2;
     int side=home.Find("RC82 Period props/1970s bicycle")||id==2?-1:id%2==0?1:-1;
     Tailor169.Porch(home,id,side);
     bool vacant=ShutHouse(home);
     foreach(Transform pane in home){
      if(pane.name!="Window glass")continue;
      for(int sign=-1;sign<=1;sign+=2){
       var hinge=pane.localPosition-new Vector3(.575f*sign,0,.226f);
       var pivot=Place(home,"Veneziana de cedro",boards,hinge,set.paint);
       pivot.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
       pivot.transform.localScale=new Vector3(sign,1,1);
       float phase=Mathf.Repeat(id*.618f+sign*.043f+(hinge.x>0?.21f:0),1);
       pivot.transform.localRotation=Quaternion.Euler(0,sign*(144+12*phase),0);
       windows.Add(new Leaf{house=home,pivot=pivot.transform,phase=phase,sign=sign,angle=1,visible=true,abandoned=vacant});
      }
     }
     int style=id==1?2:id==3?0:id==9?1:-1;
     if(style>=0&&textiles.TryGetValue(style==0?"Varandas16":"Pano"+style,out var cloth)){
      Place(home,"Toldo de lona",cloth,Vector3.zero,set.paint);
      shades.Add(home);
     }
     if((kind==0||style>=0)&&!home.Find("RC82 Period props/1970s bicycle")&&textiles.TryGetValue("Cesto"+(style>=0?style:id==2?0:id==6?1:2),out var basket))
      Place(home,"Banco com cesto e ervas",basket,new Vector3(-side*2.35f,.788f,-4.16f),set.paint);
     Place(home,"Varanda em uso",set.tables[kind],new Vector3(1.97f*side,.788f,kind==0?-4.43f:-4.14f),set.paint);
     var chain=new Vector3(-1.21f*side,2.305f,-4.539f);
     // Reuse the porch light and its existing shadow budget. The old glass is a solid cube.
     var socket=home.Find("Warm lantern");
     if(socket&&socket.TryGetComponent<Light>(out var bulb)){
      socket.localPosition=chain+Vector3.down*.064f;
      bulb.color=new Color(1,.656f,.331f);
      bulb.intensity=3.25f;bulb.range=5.15f;
      var block=home.Find("Lantern glass");
      if(block&&block.TryGetComponent<Renderer>(out var obsolete))obsolete.enabled=false;
     }
     if(vacant&&socket&&socket.TryGetComponent<Light>(out var wick))wick.intensity=0;
     Place(home,"Lampião de querosene",set.frame,chain,set.paint);
     if(!vacant){
     var fire=Place(home,"Pavio",set.glass,chain,set.glow);
     fire.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
     fires.Add(fire);seeds.Add(WindowSeed(home.position));
     }
     if(append&&id>=1&&id<=3){
      var table=room.Find("Dining table");
      // The fishing family's table faces the door. Keep the note on
      // the aisle side instead of between the radio and the shutters.
      var offset=id==2?new Vector3(.519f,.82f,-.217f):new Vector3(-.519f,.82f,.25f);
      var card=Place(table?table:room,"Bilhete de casa",set.record,
       table?offset:new Vector3(1.131f,.82f,1.15f),set.paint);
      card.gameObject.layer=0;
      card.transform.localRotation=Quaternion.Euler(0,12f*id-21,0);
      var hit=card.gameObject.AddComponent<BoxCollider>();
      hit.size=new(.335f,.043f,.229f);
      extras[id-1]=card.transform;
     }
    }
    if(append&&Array.TrueForAll(extras,t=>t)){
     Array.Resize(ref book.documents,11);Array.Copy(extras,0,book.documents,8,3);
     Array.Resize(ref book.titles,11);Array.Copy(headlines,0,book.titles,8,3);
     Array.Resize(ref book.notes,11);Array.Copy(entries,0,book.notes,8,3);
    }
    if(Press170.Library)Press170.Library.Dress(UnityEngine.Object.FindAnyObjectByType<Investigation11>(),book,
     UnityEngine.Object.FindAnyObjectByType<AbandonedInvestigation1192>(),UnityEngine.Object.FindAnyObjectByType<ForestSecrets1174>());
   }
   public static float WindowSeed(Vector3 p)=>Mathf.Repeat(Mathf.Floor((p.z+74)/18)*.618f+(p.x<0?.39f:.08f),1);
   public static float Power(float day,float phase,Vector3 p){
    float on=Mathf.SmoothStep(0,1,Mathf.Clamp01((.79f-.21f*phase-day)*4.16f));
    return on*AnomalyDirector.Lamp(p)*StoryEvents1211.Flame(p)*(.966f+.034f*Mathf.Sin(Time.time*4.3f+phase*18));
   }
   public void Tick(float day,float wind,Camera eye){
    if(Time.time<next)return;
    next=Time.time+.065f;MoveLeaves(day,eye);
    for(int i=0;i<fires.Count;i++){
     var r=fires[i];if(!r)continue;
     float k=Power(day,seeds[i],r.transform.position);
     flame.SetColor(Tint,Color.Lerp(new Color(.33f,.26f,.18f),new Color(1.85f,.806f,.287f),k));
     r.SetPropertyBlock(flame);
    }
    float gust=(3+wind*14)*(1-.92f*AnomalyDirector.Hush);
    Clappers(gust,eye);
    if(net)net.localRotation=hung*Quaternion.Euler(gust*.32f*Mathf.Sin(Time.time*.97f),0,0);
    for(int i=0;i<palms.Count;i++){
     var t=palms[i];
     if(!t||eye&&(eye.transform.position-t.position).sqrMagnitude>69*69)continue;
     float wave=Time.time*.93f+.21f*t.position.x-.113f*t.position.z;
     float bend=gust*(.054f*Mathf.Sin(wave)+.025f*Mathf.Sin(wave*2.38f));
     t.localRotation=Quaternion.Euler(bend*.42f,0,bend)*leaning[i];
    }
    for(int i=0;i<linen.Count;i++){
     var t=linen[i];if(!t||eye&&(eye.transform.position-t.position).sqrMagnitude>38*38)continue;
     float a=Time.time*1.97f+t.position.z*.63f+i*.37f;
     t.localRotation=bindings[i]*Quaternion.Euler(gust*(.53f+.48f*Mathf.Sin(a)+.24f*Mathf.Sin(a*2.3f)),1.8f*Mathf.Sin(a*1.24f),0);
    }
   }
  }
 }
}
