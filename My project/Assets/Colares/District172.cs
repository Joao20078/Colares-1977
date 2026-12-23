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
  public void Dress(Transform district,Material green){
   var abandoned=GameObject.Find("RC119 Abandoned locations");
   for(int id=0;id<11;id++){
    bool remote=id<3;
    var lot=remote?abandoned?.transform.Find(Names[id]):district.Find("Residencia norte "+(id-3));
    if(!lot||!lot.Find("Floor"))continue;
    var set=lots[remote?id:3+(id-3)%4];
    if(remote){
     foreach(Transform piece in lot){
      if(piece.name is "Front" or "Back" or "Side" or "Roof" or "Lintel" or "Corner timber"
       or "Old bed frame" or "Storage chest" or "Chapel bench" or "Entrance dirt path")
       if(piece.TryGetComponent<Renderer>(out var original))original.enabled=false;
     }
    }
    var facade=Mount(lot,set.boards,set.finishes);
    Lod(Mount(lot,set.detail,new[]{detailMaterial}),.117f);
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
