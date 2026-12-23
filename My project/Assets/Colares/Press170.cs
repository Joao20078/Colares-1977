using UnityEngine;

namespace Colares {
 // The scene and Campaign163 still own the transforms and IDs. These are only print and joinery assets.
 public sealed class Press170:ScriptableObject {
  public Material paint;
  public Material[] prints;
  public Mesh[] wood,sheets;
  public Texture2D page;
  static Press170 pack;
  public static Press170 Library {
   get{if(!pack)pack=Resources.Load<Press170>("Colares/Acervo170");return pack;}
  }
  // Main sequence, optional archive, north district, forest. Keep the original photograph,
  // contact proof, tuning dial and carbon in place. They are parts of larger objects.
  static readonly int[] editions={0,8,3,1,6,-1,2,7,4,0,7,8,6,3,1,4, 5,1,8,0,5,-1,-1,-1,1,1,1, 7,4,5, 7,8,0};
  public Texture2D Print(int index){
   if(index<0||index>=editions.Length||editions[index]<0)return null;
   return prints[editions[index]].GetTexture("_BaseMap") as Texture2D;
  }
  Transform Mount(Transform parent,Mesh shape,Vector3 local,Material paper=null){
   var node=new GameObject(shape.name,typeof(MeshFilter),typeof(MeshRenderer));
   node.layer=parent.gameObject.layer;
   node.transform.SetParent(parent,false);
   node.transform.localPosition=local;
   node.GetComponent<MeshFilter>().sharedMesh=shape;
   var renderer=node.GetComponent<MeshRenderer>();
   renderer.sharedMaterial=paper?paper:paint;
   if(paper)renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   return node.transform;
  }
  public void Dress(Investigation11 story,OptionalArchive68 archive,AbandonedInvestigation1192 north,ForestSecrets1174 forest){
   void Paper(Transform item,int id){
    if(!item||id>=editions.Length||item.Find("Impresso"))return;
    // RC119.4's altar linen and RC145.4's crossed cords are visible but have no collider.
    if(id==28)item.position=new Vector3(36,1.124f,147.6f);
    if(id==6){
     item.position=new Vector3(-50,.6585f,-32.65f);
     item.rotation=Quaternion.Euler(0,179,0);
    }
    if(id==31)item.position=new Vector3(194.15f,.181f,7.57f);
    if(id==30)item.position=new Vector3(item.position.x,.921f,item.position.z);
    int kind=editions[id];
    if(kind<0)return;
    if(item.TryGetComponent<MeshRenderer>(out var old))old.enabled=false;
    var scale=item.lossyScale;
    float gap=id==28?.011f:id>=27&&id<=29?.020f:id>=24&&id<=26?.015f:id==19||id==31?.013f:id==20?.012f:.011f;
    var face=Mount(item,sheets[kind],Vector3.down*(gap/scale.y),prints[kind]);
    face.name="Impresso";face.localScale=new(1/scale.x,1/scale.y,1/scale.z);
    if(item.TryGetComponent<BoxCollider>(out var box)){
     var bounds=sheets[kind].bounds;
     box.center=new(0,(bounds.center.y-gap)/scale.y,0);
     box.size=new(bounds.size.x/scale.x,Mathf.Max(.014f,bounds.size.y)/scale.y,bounds.size.z/scale.z);
    }
   }
   // A decorative blank cover at the outpost occupied the same coordinates as the evidence.
   var cover=GameObject.Find("RC119 Abandoned locations/Observation outpost/Observation notebook");
   if(cover&&north&&north.documents.Length>=3&&north.documents[2]&&
      (cover.transform.position-north.documents[2].position).sqrMagnitude<.001f&&cover.TryGetComponent<MeshRenderer>(out var empty))
    empty.enabled=false;
   if(story)for(int i=0;i<story.Length&&i<16;i++)Paper(story.Item(i),i);
   if(archive)for(int i=0;i<archive.documents.Length&&i<11;i++)Paper(archive.documents[i],16+i);
   if(north)for(int i=0;i<north.documents.Length&&i<3;i++)Paper(north.documents[i],27+i);
   if(forest)for(int i=0;i<forest.clues.Length&&i<3;i++)Paper(forest.clues[i],30+i);
  }

  public void Furnish(Transform room,int kind){
   var details=new System.Collections.Generic.List<Renderer>(7);
   void Fit(string name,int part){
    var anchor=room.Find(name);
    if(anchor)details.Add(Mount(anchor,wood[kind*8+part],Vector3.zero).GetComponent<MeshRenderer>());
   }
   Fit("Period radio",0);Fit("Wooden chair",1);Fit("Single bed",2);Fit("Kitchen shelf",3);
   var shelf=room.Find("Kitchen shelf");
   if(shelf)foreach(Transform t in shelf)if(t.name=="Tin"){
    var p=t.localPosition;t.localPosition=new(p.x,.405f,p.z);
   }
   var chair=room.Find("Wooden chair");
   if(chair){
    var back=chair.Find("Backrest");
    if(back&&back.TryGetComponent<MeshRenderer>(out var original))original.enabled=false;
   }
   Fit("RC98 Period details/Cotton hammock",4);
   var light=room.Find("Interior lamp");
   if(light){
    Mount(room,wood[kind*8+5],light.localPosition);
    if(light.TryGetComponent<Light>(out var source)){
     source.color=Color.Lerp(new Color(1,.638f,.318f),new Color(1,.792f,.501f),kind/3f);
     source.shadowStrength=.56f;source.shadowBias=.038f;
     source.range=Mathf.Clamp(source.range,4.4f,5.4f);
    }
   }
   var table=room.Find("Dining table");
   if(table){
    // Three blank pages used to intersect each other, the plate and the table edge.
    int sheet=0;
    foreach(Transform prop in room)if(prop.name=="Paper notebook"){
     prop.localScale=new(.164f,.004f,.193f);
     prop.position=table.TransformPoint(-.568f+sheet*.006f,.807f+.004f*sheet,-.247f);
     prop.rotation=table.rotation*Quaternion.Euler(0,-6+sheet*4,0);
     sheet++;
    }
    var bowl=room.Find("RC54 Details/Enamel bowl");
    if(bowl)bowl.position=table.TransformPoint(-.235f,.845f,.24f);
    Fit("Dining table",6);
   }
   // Only the new small-scale joinery is culled. Keep gameplay colliders,
   // lights, all letters and interactive geometry independently visible.
   var group=new GameObject("Detalhes de perto").AddComponent<LODGroup>();
   group.transform.SetParent(room,false);
   group.SetLODs(new[]{new LOD(.155f,details.ToArray())});
   group.localReferencePoint=Vector3.up;group.size=6.8f;
  }
  public void RestStops(Transform region,Transform[] homes){
   void Add(int k,float x,float z,float yaw){
    var turn=Quaternion.Euler(0,yaw,0);
    for(int i=0;i<6;i++){
     var start=new Vector3(x,1.34f,z+(i%2==0?i:-i)*.62f);
     if(!Physics.Raycast(start,Vector3.down,out var hit,1.94f,~0,QueryTriggerInteraction.Ignore)||
      hit.normal.y<.92f||hit.point.y>.36f||Doorstep169.Any(homes,hit.point,1.13f))continue;
     if(Physics.CheckBox(hit.point+Vector3.up*1.14f,new Vector3(.93f,.95f,.72f),turn,~0,QueryTriggerInteraction.Ignore))continue;
     var frame=Mount(region,wood[k*8+7],region.InverseTransformPoint(hit.point));
     frame.rotation=turn;
     var post=frame.gameObject.AddComponent<BoxCollider>();
     post.center=Vector3.up*1.035f;post.size=new(.176f,2.07f,.176f);
     if(k!=0){
      var bench=frame.gameObject.AddComponent<BoxCollider>();
      bench.center=new(0,.456f,-.274f);bench.size=new(1.62f,.91f,.54f);
     }
     break;
    }
   }
   Add(0,-3.56f,-36.28f,8);Add(1,4.65f,66.8f,49);
   Add(2,-3.94f,131.5f,-36);Add(3,8.96f,101.43f,141);
  }
 }
}
