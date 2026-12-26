using UnityEngine;
using System;

namespace Colares {
 // Only meshes which differ from the previous release. Keep the entrances, archive
 // transforms and furniture collision that the investigation and saves already know.
 public sealed class District172:ScriptableObject {
  [Serializable] public class Group {
   public Mesh boards,detail;
   public Material[] finishes;
  }
  public Group[] lots;
  public Mesh leaves;
  public Material detailMaterial;
  public static readonly Vector3[] Sites={new(-37,0,112),new(36,0,145),new(-36,0,178)};
  static readonly string[] Names={"Abandoned residence","Forgotten chapel","Observation outpost"};
  static GameObject Mount(Transform parent,Mesh mesh,Material[] shared){
   var go=new GameObject(mesh.name);
   go.transform.SetParent(parent,false);
   go.AddComponent<MeshFilter>().sharedMesh=mesh;
   go.AddComponent<MeshRenderer>().sharedMaterials=shared;
   return go;
  }
  static void Lod(GameObject child,float cut){
   var group=child.AddComponent<LODGroup>();
   group.SetLODs(new[]{new LOD(cut,new Renderer[]{child.GetComponent<Renderer>()})});
   group.RecalculateBounds();
  }
  static System.Collections.Generic.Dictionary<string,Mesh> finishes;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  static void ResetLibrary()=>finishes=null;
  internal static Mesh Finish(string label){
   if(finishes==null){
    finishes=new();
    foreach(var model in Resources.LoadAll<Mesh>("Colares/Oficios183"))finishes[model.name]=model;
    foreach(var model in Resources.LoadAll<Mesh>("Colares/Ribeira185"))finishes[model.name]=model;
    foreach(var model in Resources.LoadAll<Mesh>("Colares/Pouso18"))finishes[model.name]=model;
   }
   finishes.TryGetValue(label,out var mesh);
   return mesh;
  }
  void Grove(Transform parent,string trunk){
   if(!parent)return;
   var variants=new[]{Finish("Sapopema • 0"),Finish("Sapopema • 1"),Finish("Sapopema • 2")};
   int i=0;
   foreach(Transform t in parent){
    if(t.name!=trunk||!t.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh||
       !t.TryGetComponent<MeshRenderer>(out var r)||r.isPartOfStaticBatch)continue;
    var size=f.sharedMesh.bounds.size;
    if(f.sharedMesh.vertexCount!=88||(size-new Vector3(1,2,1)).sqrMagnitude>.01f)continue;
    var model=variants[i++%3];
    if(!model)continue;
    f.sharedMesh=model;r.sharedMaterial=detailMaterial;
   }
  }
  void Woodlands(Material green){
   var forest=GameObject.Find("RC117 Deep Amazon");
   Grove(forest?forest.transform:null,"Deep forest trunk");
   Grove(GameObject.Find("RC1181 Village vegetation")?.transform,"Village tropical trunk");
   var cabin=forest?forest.transform.Find("Abandoned cabin"):null;
   var gable=Finish("Cabana da mata");
   if(cabin&&gable&&!cabin.Find(gable.name))Lod(Mount(cabin,gable,new[]{detailMaterial}),.042f);
   var reeds=Finish("Mururé");
   if(forest&&reeds&&!forest.transform.Find("Ilhas do igarapé")){
    var verge=new GameObject("Ilhas do igarapé").transform;
    verge.SetParent(forest.transform,false);
    var leaves=new[]{green};
    for(int i=0;i<32;i++){
     float z=-54.6f+i*3.94f+2.16f*Mathf.Sin(i*12.88f);
     if(Mathf.Abs(z-8)<3.62f)continue;
     int s=Mathf.Sin(i*2.31f)<0?-1:1;
     var group=Mount(verge,reeds,leaves);
     group.transform.position=new(194.5f+s*(2.45f+.33f*Mathf.Sin(i*7.1f)),-.396f,z);
     group.transform.localScale=Vector3.one*(.87f+.26f*Mathf.Sin(i*1.58f));
     group.transform.localRotation=Quaternion.Euler(0,23*Mathf.Sin(i*2.11f),0);
     Lod(group,.089f);
    }
   }
   var planks=GameObject.Find("Ribeira 156");
   var catchMesh=Finish("Ribeira185");
   var counter=planks?planks.transform.Find("Pescado156"):null;
   if(counter&&catchMesh&&!planks.transform.Find(catchMesh.name)){
    var display=Mount(planks.transform,catchMesh,new[]{detailMaterial});
    display.transform.localPosition=counter.localPosition;
    foreach(string legacy in new[]{"Pescado156","Escamas156","Nadadeiras156"}){
     var old=planks.transform.Find(legacy);
     if(old&&old.TryGetComponent<Renderer>(out var renderer))renderer.enabled=false;
    }
    Lod(display,.061f);
   }
   var supports=Finish("Longarinas");
   if(planks&&supports&&!planks.transform.Find(supports.name))
    Lod(Mount(planks.transform,supports,new[]{detailMaterial}),.069f);
  }
  public void Dress(Transform district,Material green){
   Woodlands(green);
   var abandoned=GameObject.Find("RC119 Abandoned locations");
   for(int id=0;id<11;id++){
    bool remote=id<3;
    var lot=remote?abandoned?.transform.Find(Names[id]):district.Find("Residencia norte "+(id-3));
    if(!lot||!lot.Find("Floor"))continue;
    var set=lots[remote?id:3+(id-3)%4];
    if(lot.Find("Pertences "+(remote?id:3+(id-3)%4)))continue;
    var craft=Finish(id==0?"Oficios183":remote?"Ofícios • "+id:"Floreira • "+(id%3));
    if(remote){
     var interior=lot.Find("RC1194 Interior");
     if(craft&&interior)foreach(Transform piece in interior){
      // Disable only superseded surfaces. Keep seats, the mattress and all archive anchors.
      if(piece.name is ("Pillow" or "Folded blanket" or "Pew backrest" or "Pew support"
        or "Wall cross upright" or "Wall cross arm")&&piece.TryGetComponent<MeshRenderer>(out var old))old.enabled=false;
     }
     foreach(Transform piece in lot){
      if(piece.name is "Front" or "Back" or "Side" or "Roof" or "Lintel" or "Corner timber"
       or "Old bed frame" or "Storage chest" or "Chapel bench" or "Entrance dirt path")
       if(piece.TryGetComponent<Renderer>(out var original))original.enabled=false;
     }
    }
    var facade=Mount(lot,set.boards,set.finishes);
    Lod(Mount(lot,set.detail,new[]{detailMaterial}),remote?.046f:.081f);
    if(craft)Lod(Mount(lot,craft,new[]{detailMaterial}),.048f);
    if(remote){
     var box=facade.AddComponent<BoxCollider>();
     box.center=new Vector3(0,3.132f,0);box.size=new Vector3(6.32f,.1f,7.74f);
     facade.name="Roof • "+facade.name;
    }else{
     var garden=Mount(lot,leaves,new[]{green});
     int row=(id-3)/2;
     garden.transform.localPosition=new Vector3((id%2==0?1:-1)*(3.76f+.135f*row),-.026f,-3.76f+.54f*(row%3));
     garden.transform.localRotation=Quaternion.Euler(0,row*34+id*9,0);
     garden.transform.localScale=Vector3.one*(.78f+.044f*(id%5));
     Lod(garden,.086f);
    }
   }
  }
 }
}
