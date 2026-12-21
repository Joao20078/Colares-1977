using UnityEngine;

namespace Colares {
 // Only the render meshes are shared. RC17 still owns the rigidbody, lights,
 // colliders, interaction priority and save keys for the original furniture.
 public sealed class Domestic159:ScriptableObject {
  public Material paint,fire;
  public Mesh carcass,drawer,box,switchPlate,wick,stove,lid,stand,frame;
  public Mesh[] cupboards,linens,occupations,contents,prints;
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
  internal void Fit(Transform room,Transform station){
   if(!room.parent.name.StartsWith("Casa ")||!int.TryParse(room.parent.name.Substring(5),out int id)||
      id<0||id>=homes.Length||room.Find("Enxoval da casa"))return;
   int kind=homes[id];
   var baseUnit=station.Find("Cabinet base");
   var leaf=station.Find("Cabinet hinge/Cabinet door");
   var pull=station.Find("Drawer");
   var parcel=station.Find("Movable wooden box");
   var toggle=station.Find("Switch");
   if(!leaf||!pull||!baseUnit||!parcel||!toggle)return;
   Replace(baseUnit,"Guarda-louça",carcass);
   Replace(leaf,"Porta almofadada",cupboards[kind]);
   Replace(pull,"Gaveta de talheres",drawer);
   Replace(parcel,"Caixote de feira",box);
   Replace(toggle,"Chave de louça",switchPlate);
   var lever=toggle.GetComponent<InteractiveProp17>();
   if(lever)lever.BindCabinet();
   if(lever&&lever.targetLight){
    lever.targetLight.color=new Color(1,.69f,.39f);
    lever.targetLight.transform.localPosition=new(0,1.33f,.26f);
    var flame=Place(station,"Luz de leitura",wick,new(0,1.35f,.08f));
    flame.GetComponent<Renderer>().sharedMaterial=fire;
    lever.Indicator=flame;flame.SetActive(lever.IsOpen);
   }

   var root=Place(room,"Enxoval da casa",linens[(kind+id)%linens.Length]).transform;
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
   prop.kind=InteractiveProp17.Kind.Lid;prop.label=bench.name.ToLowerInvariant();
   top.SetActive(true);
  }
 }
}
