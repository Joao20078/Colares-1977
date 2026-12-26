using UnityEngine;

namespace Colares {
 // Only the render meshes are shared. RC17 still owns the rigidbody, lights,
 // colliders, interaction priority and save keys for the original furniture.
 public sealed class Domestic159:ScriptableObject {
  public Material paint,fire;
  public Mesh carcass,drawer,box,switchPlate,wick,stove,lid,stand,frame;
  public Mesh[] cupboards,linens,occupations,contents,prints;
  public Mesh[] hems,worktops,wheels,screens;
  static readonly string[] action={Lex.Key("Domestic.0"),Lex.Key("Domestic.1"),Lex.Key("Domestic.2"),Lex.Key("Domestic.3")};
  static readonly AmbientSound130.Cue[] sounds={AmbientSound130.Cue.Carretilha,AmbientSound130.Cue.Costura,
   AmbientSound130.Cue.Moinho,AmbientSound130.Cue.Ralador};
  static readonly string[] trades={"pesca","costura","café","farinha"};
  // House numbers are scene IDs. Four is the gap in the residential street.
  static readonly int[] homes={2,1,0,2,0,3,0,1,3,1,2,3,0,3};

  GameObject Place(Transform parent,string label,Mesh mesh,Vector3 p=default){
   var part=new GameObject(label);
   int detail=LayerMask.NameToLayer("Detalhes da vila");
   if(detail>=0)part.layer=detail;
   var t=part.transform;
   t.SetParent(parent,false);t.localPosition=p;
   part.AddComponent<MeshFilter>().sharedMesh=mesh;
   part.AddComponent<MeshRenderer>().sharedMaterial=paint;
   return part;
  }
  // These meshes are authored in metres. Children of scaled RC17 primitives
  // need the reciprocal scale even while the drawer or box moves.
  void Replace(Transform anchor,string label,Mesh mesh){
   var part=Place(anchor,label,mesh).transform;
   var s=anchor.localScale;
   part.localScale=new(1/s.x,1/s.y,1/s.z);
   if(anchor.TryGetComponent<Renderer>(out var old))old.enabled=false;
  }
  // All measurements are relative to the floor. The CRT, sofa and chair
  // present their front along local -Z. Preserve their original parent paths.
  void Arrange(Transform room,Transform root,int id,int kind,Investigation11 papers,int dye){
   var table=room.Find("Dining table");
   var chair=room.Find("Wooden chair");
   var seat=room.Find("RC83 Period interiors/Upholstered bench");
   var tv=room.Find("RC98 Period details/Vintage CRT television");
   if(!table||!chair||!seat||hems==null||hems.Length!=4)return;
   (Vector3 dining,float yaw,Vector3 sofa)=kind switch{
    0=>(new Vector3(1.94f,0,-2.134f),180f,new Vector3(2.28f,0,.92f)),
    1=>(new Vector3(2.035f,0,.603f),90f,new Vector3(1.47f,0,-1.622f)),
    2=>(new Vector3(1.50f,0,.536f),23f,new Vector3(1.767f,0,-2.154f)),
    _=>(new Vector3(1.521f,0,.203f),-12f,new Vector3(1.96f,0,-2.15f))
   };
   // The doorway is at (0,-3). Never put a chair in the clear door swing.
   dining.x+=.036f*((id%3)-1);
   var origin=table.localPosition;
   var turn=Quaternion.Euler(0,yaw,0);
   void Move(Transform item){
    var p=room.InverseTransformPoint(item.position);
    var q=Quaternion.Inverse(room.rotation)*item.rotation;
    item.SetPositionAndRotation(room.TransformPoint(dining+turn*(p-origin)),room.rotation*turn*q);
   }
   // The table dressing spans several generations. The item transforms in
   // Investigation11 live outside the house, including those hidden by a save.
   if(papers){
    for(int i=0;i<papers.Length;i++){
     var item=papers.Item(i);
     if(!item||item.IsChildOf(table))continue;
     var delta=room.InverseTransformPoint(item.position)-origin;
     if(Mathf.Abs(delta.x)<.77f&&Mathf.Abs(delta.z)<.46f&&Mathf.Abs(delta.y-.82f)<.11f)Move(item);
    }
   }
   if(id==2){
    var bowl=room.Find("Tigela");
    if(bowl)bowl.localPosition=origin+new Vector3(-.519f,bowl.localPosition.y,.25f);
   }
   foreach(Transform item in room){
    switch(item.name){
     case "Dining table":case "Period radio":case "Wooden chair":case "Paper notebook":
     case "Moringa":case "Tigela":case "Copo":
      Move(item);break;
     case "RC54 Details":
      foreach(Transform trim in item)if(trim.name=="Table runner"||trim.name=="Enamel bowl"||
       trim.name.StartsWith("Radio ",System.StringComparison.Ordinal))Move(trim);
      break;
    }
   }
   var back=chair.Find("Backrest");
   if(back&&back.TryGetComponent<BoxCollider>(out var hit)){
    // Local dimensions of Village151's Ripado154. Never copy the bounds
    // of a static batch (potentially the entire street) into a collider.
    var backBounds=new Bounds(new Vector3(0,0,.003f),new Vector3(.426f,.427f,.056f));
    if(back.TryGetComponent<MeshRenderer>(out var renderer)&&!renderer.isPartOfStaticBatch&&
       back.TryGetComponent<MeshFilter>(out var shape)&&shape.sharedMesh)
     backBounds=shape.sharedMesh.bounds;
    hit.size=backBounds.size;hit.center=backBounds.center;
   }
   var cloth=Place(table,"Barrado",hems[dye]);
   cloth.transform.localPosition=-origin;
   seat.localPosition=sofa;
   var facing=Vector3.ProjectOnPlane(seat.position-(tv?tv.position:room.TransformPoint(-1.4f,0,.54f)),room.up);
   seat.rotation=Quaternion.LookRotation(facing,room.up);
   if(tv)tv.rotation=Quaternion.LookRotation(-facing,room.up);

   // One shared mesh per setting. The folded cloth sits directly on the top.
   // Keep a clear rectangle around existing papers, including collected ones.
   var dresser=room.Find("RC83 Period interiors/Wooden dresser");
   var top=dresser?dresser.Find("Top"):null;
   if(top&&top.TryGetComponent<MeshRenderer>(out var surface)&&surface.enabled){
    var teaSet=District172.Finish(id%2==0?"Pouso18":"Barro18");
    bool Clear(float side){
     if(!papers)return true;
     for(int i=0;i<papers.Length;i++){
      var note=papers.Item(i);
      if(!note)continue;
      var point=dresser.InverseTransformPoint(note.position);
      if(Mathf.Abs(point.y-.985f)<.24f&&Mathf.Abs(point.z)<.46f&&Mathf.Abs(point.x-side)<.364f)return false;
     }
     return true;
    }
    float x=id%3==2?.287f:-.287f;
    if(!Clear(x))x=-x;
    if(teaSet&&Clear(x)){
     var offset=top.localPosition+new Vector3(x,top.localScale.y*.5f,.008f);
     Place(dresser,"Café da casa",teaSet,offset);
    }
   }
   // The partition stands between the bed and the passage to the stove.
   var rail=Place(root,"Divisória",screens[kind],new(-1.738f,0,1.633f));
   // The second hammock across the rear wall needs room for the fringe.
   if(tv){
    rail.transform.localScale=new(1,1,.76f);
    rail.transform.localPosition=new(-1.738f,0,1.416f);
   }
   var edge=rail.AddComponent<BoxCollider>();
   edge.center=new(0,1.14f,0);edge.size=new(.083f,2.28f,1.248f);

   // Different corner per trade. Keep the entire sill and the radio accessible.
   var station=Place(root,"Bancada de "+trades[kind],worktops[kind],
    new(2.998f,0,kind==0?-.591f:id==0?-.46f:kind==1?-1.51f:-.873f));
   station.transform.localRotation=Quaternion.Euler(0,90,0);
   var bounds=station.AddComponent<BoxCollider>();
   bounds.size=new(1.265f,.824f,.542f);bounds.center=new(0,.414f,0);
   var wheel=Place(station.transform,"Manivela",wheels[kind],new(.185f,1.08f,-.164f));
   wheel.SetActive(false);
   var lever=wheel.AddComponent<InteractiveProp17>();
   lever.label=action[kind];lever.kind=InteractiveProp17.Kind.Crank;lever.crankSound=sounds[kind];
   wheel.AddComponent<SphereCollider>().radius=.184f;
   wheel.SetActive(true);
  }
  internal void Fit(Transform room,Transform station,Investigation11 papers){
   if(!room.parent.name.StartsWith("Casa ")||!int.TryParse(room.parent.name.Substring(5),out int id)||
      id<0||id>=homes.Length||room.Find("Enxoval da casa"))return;
   // The high shelf is separate from the interactive cabinet. At eye level
   // the player could stand inside the doors and save a blocked view.
   var shelf=room.Find("Louceiro155-"+id);
   if(shelf&&!shelf.GetComponent<Collider>()){
    // Local envelope of World155, including the two turned handles.
    var bounds=new Bounds(new(3.078f,1.568f,1.016f),new(.47f,.92f,1.52f));
    if(shelf.TryGetComponent<MeshRenderer>(out var model)&&!model.isPartOfStaticBatch&&
       shelf.TryGetComponent<MeshFilter>(out var filter)&&filter.sharedMesh)
     bounds=filter.sharedMesh.bounds;
    var guard=shelf.gameObject.AddComponent<BoxCollider>();
    guard.center=bounds.center;
    guard.size=bounds.size;
   }
   int kind=homes[id];
   var baseUnit=station.Find("Cabinet base");
   var leaf=station.Find("Cabinet hinge/Cabinet door");
   var pull=station.Find("Drawer");
   var parcel=station.Find("Movable wooden box");
   var toggle=station.Find("Switch");
   if(!leaf||!pull||!baseUnit||!parcel||!toggle)return;
   Replace(baseUnit,"Guarda-louça",carcass);
   var cup=District172.Finish("Ágata • "+id%3);
   var topBoard=baseUnit.Find("Guarda-louça");
   if(cup&&topBoard){
    float side=id%2==0?1:-1;
    var china=Place(topBoard,"Café na louça",cup,new(.171f*side,.457f,.051f));
    china.transform.localRotation=Quaternion.Euler(0,side<0?158:21,0);
   }
   Replace(leaf,"Porta almofadada",cupboards[kind]);
   Replace(pull,"Gaveta de talheres",drawer);
   Replace(parcel,"Caixote de feira",box);
   Replace(toggle,"Chave de louça",switchPlate);
   var lever=toggle.GetComponent<InteractiveProp17>();
   if(lever)lever.BindCabinet();
   if(lever&&lever.targetLight){
    lever.targetLight.color=kind%2==0?new Color(1,.734f,.466f):new Color(1,.674f,.368f);
    // Keep the bulb clear of the wood. Fade the warm pool before it spills past the partitions.
    lever.targetLight.transform.localPosition=new(0,1.29f,.19f);
    lever.targetLight.range=Mathf.Min(lever.targetLight.range,4.35f);
    var flame=Place(station,"Luz de leitura",wick,new(0,1.35f,.08f));
    flame.GetComponent<Renderer>().sharedMaterial=fire;
    lever.Indicator=flame;flame.SetActive(lever.IsOpen);
   }

   var root=Place(room,"Enxoval da casa",linens[(kind+id)%linens.Length]).transform;
   var pegRail=District172.Finish("Palha • "+kind);
   if(pegRail)Place(root,pegRail.name,pegRail);
   Place(root,"Copa",stove);
   Place(root,"Lavatório e prateleira",frame);
   Place(root,"Gravura do rio",prints[(id/2+kind)%prints.Length],new(-3.12f,1.58f,1.12f));
   Place(root,"Trabalho de "+trades[kind],occupations[kind]);
   var bench=Place(root,"Arca de "+trades[kind],stand,new(1.53f,0,2.59f));
   var solid=bench.AddComponent<BoxCollider>();
   solid.size=new(.84f,.86f,.48f);solid.center=new(0,.435f,0);
   Place(bench.transform,"Guardados",contents[kind]);
   var top=Place(bench.transform,"Tampa",lid,new(0,.884f,.22f));
   top.SetActive(false);
   var hit=top.AddComponent<BoxCollider>();
   hit.size=new(.88f,.06f,.5f);hit.center=new(0,.012f,-.224f);
   var prop=top.AddComponent<InteractiveProp17>();
   prop.houseId=room.parent.name;
   prop.kind=InteractiveProp17.Kind.Lid;prop.label=Lex.Key("Domestic.41")+Lex.Key("Domestic."+(4+kind));
   top.SetActive(true);
   Arrange(room,root,id,kind,papers,(kind+id)%linens.Length);
   if(Press170.Library)Press170.Library.Furnish(room,kind);
  }
 }
}
