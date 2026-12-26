using System;
using System.Collections.Generic;
using UnityEngine;

namespace Colares {
 public sealed partial class VillageSet159 {
  // Separate from the western pier used by Bento and the playable crossing.
  internal static readonly Vector3 FerryStep=new(0,.39f,-96.61f);
  internal const string SouthBank="Barranco do desembarque";
  internal static bool AtLanding(Vector3 p)=>Mathf.Abs(p.x)<4.6f&&p.z< -81&&p.z> -99;

  static void SouthLanding(Transform region,VillageSet159 set,Material wet,
     Func<string,Vector3,float,float,Transform> plant,Action<Vector3,float,bool> lamp){
   var pieces=new Dictionary<string,Mesh>();
   foreach(var m in Resources.LoadAll<Mesh>("Colares/Desembarque178"))pieces.Add(m.name,m);
   if(pieces.Count!=7||!pieces.ContainsKey("Desembarque178")){
    Debug.LogError("Colares / falta o conjunto do desembarque sul");return;
   }
   var quay=new GameObject("Desembarque sul").transform;
   quay.SetParent(region,false);
   GameObject Model(string shape,Material paint=null){
    var o=new GameObject(shape);
    o.transform.SetParent(quay,false);
    o.AddComponent<MeshFilter>().sharedMesh=pieces[shape];
    o.AddComponent<MeshRenderer>().sharedMaterial=paint?paint:set.paint;
    return o;
   }
   var deck=Model("Desembarque178");deck.name="Pier sul";
   void Solid(float x,float y,float z,float w,float h,float d){
    var c=deck.AddComponent<BoxCollider>();c.center=new(x,y,z);c.size=new(w,h,d);
   }
   Solid(0,.18f,-91.25f,2.94f,.302f,13.5f);
   Solid(0,.495f,-97.93f,2.98f,.49f,.16f);
   foreach(float x in new[]{-1.42f,1.42f})Solid(x,.58f,-91.25f,.19f,.78f,13.5f);
   Solid(-1.05f,.865f,-92,.59f,1.07f,.92f);
   Solid(-1.04f,.61f,-91,.65f,.56f,1);
   Solid(2.53f,.33f,-80.84f,1.28f,.59f,1.47f);
   Solid(-3.35f,.88f,-83.26f,.22f,2,.21f);
   Solid(-2.64f,.88f,-68.22f,.22f,2,.21f);
   var ramp=new GameObject("Pier sul • rampa");
   ramp.transform.SetParent(quay,false);
   ramp.transform.SetPositionAndRotation(new(0,.123f,-82.55f),Quaternion.Euler(4.25f,0,0));
   ramp.AddComponent<BoxCollider>().size=new(3.02f,.124f,3.94f);
   var bank=Model("Barranco");bank.name=SouthBank;
   var surface=bank.AddComponent<MeshCollider>();surface.sharedMesh=pieces["Barranco"];
   Model("Malhadeira");Model("Raízes");Model("Pegadas");Model("Tábuas pintadas");
   if(wet){
    var mud=Model("Marcas de chuva",wet);
    var block=new MaterialPropertyBlock();block.SetFloat("_Radial",0);
    mud.GetComponent<Renderer>().SetPropertyBlock(block);
   }
   lamp(new(-.81f,2.34f,-88.64f),.83f,true);
   void Detail(string name,Vector3 origin,float scale){
    var mesh=District172.Finish(name);
    if(!mesh)return;
    var prop=new GameObject(name);
    prop.transform.SetParent(quay,false);
    prop.transform.localPosition=origin;
    prop.transform.localScale=Vector3.one*scale;
    prop.AddComponent<MeshFilter>().sharedMesh=mesh;
    prop.AddComponent<MeshRenderer>().sharedMaterial=set.paint;
    int layer=LayerMask.NameToLayer("Detalhes da vila");
    if(layer>=0)prop.layer=layer;
   }
   Detail("Matapis da chegada",Vector3.zero,1);
   foreach(var spot in new[]{new Vector3(-2.46f,2,-80.75f),new Vector3(-3.18f,2,-80.39f)}){
    if(!surface.Raycast(new Ray(spot,Vector3.down),out var hit,3))continue;
    Detail("Matapi",hit.point-Vector3.up*.026f,spot.x> -3?1.24f:.92f);
    plant("Samambaia",hit.point+new Vector3(-.25f,-.065f,-.49f),spot.x*37,.76f);
   }
   // Retain the outer fences, open only the stretch reached by the new soil.
   foreach(var c in Physics.OverlapBox(new(0,1,-89),new(.2f,1,.2f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){
    if(c.name!="Map boundary"||!(c is BoxCollider)||c.bounds.size.x<109||Mathf.Abs(c.bounds.center.z+89)>.1f)continue;
    var size=c.bounds.size;
    foreach(int side in new[]{-1,1}){
     var guard=new GameObject("Limite lateral da margem sul");
     guard.transform.SetParent(quay,false);
     float w=size.x*.5f-25;
     guard.transform.position=c.bounds.center+Vector3.right*(side*(25+w*.5f));
     guard.AddComponent<BoxCollider>().size=new(w,size.y,size.z);
    }
    c.enabled=false;
   }
   // Vary the density by clump. The trail, view of the sale and the angle of
   // the bow lines stay open. The far bank is scenery and needs no colliders.
   var rng=new System.Random(11077);
   float R(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
   for(int i=-11;i<=11;i++){
    float x=i*3.64f+R(-1,1),z=-101.5f+R(-1.8f,.1f);
    plant(i%3==0?"Várzea":"Mangue",new(x,-.17f,z),R(-180,180),R(.74f,1.53f));
    plant("Taboa",new(x+.88f,-.15f,z+1.28f),R(-175,175),R(1.22f,1.93f));
    if(i%3==1)plant("Samambaia",new(x-.6f,.02f,z+.83f),R(0,300),1.55f);
   }
   foreach(int side in new[]{-1,1}){
    for(int i=0;i<18;i++){
     float x=side*(5.1f+i*1.58f+R(-.49f,.63f)),z=R(-90.1f,-84.4f);
     if(i%4==1)z=R(-82.9f,-79);
     var ray=new Ray(new(x,2,z),Vector3.down);
     if(!surface.Raycast(ray,out var hit,3))continue;
     var p=hit.point-Vector3.up*.09f;
     if(i%3==0||i==1){
      var tree=plant(i%2==0?"Mangue":"Várzea",p,R(0,360),R(.81f,1.24f));
      tree.gameObject.layer=0;
      var trunk=tree.gameObject.AddComponent<CapsuleCollider>();
      trunk.center=new(0,1,0);trunk.radius=.35f;trunk.height=2.5f;
     }
     plant(i%3==2?"Samambaia":"Taboa",p,R(0,360),R(.89f,1.62f));
     if(i<6)plant("Helicônia",p+Vector3.right*.46f,R(0,360),R(.69f,1.06f));
    }
    if(surface.Raycast(new Ray(new(side*3.64f,2,-84.88f),Vector3.down),out var bed,3))
     plant("Pescaria",bed.point,side*62,.78f);
    plant("Samambaia",new(side*2.92f,-.008f,-79.56f),side*163,1.01f);
   }
   var waterfront=GameObject.Find("RC07 Waterfront");
   if(!waterfront)return;
   var cuts=UnityEngine.Object.FindAnyObjectByType<CanoeWater92>();
   foreach(int side in new[]{-1,1}){
    Transform source=waterfront.transform.Find("Fishing canoe "+(side<0?0:1));
    if(!source)continue;
    var craft=UnityEngine.Object.Instantiate(source,new(side*2.76f,-.12f,-95.28f),
     Quaternion.Euler(0,-side*6,0),waterfront.transform);
    craft.name=side<0?"Fishing canoe Sul poente":"Fishing canoe Sul nascente";
    var post=new GameObject("Cabeço").transform;
    post.SetParent(quay,false);post.position=new(side*1.42f,.73f,-92.59f);
    craft.GetComponent<CanoeMotion25>().Moor(post);
    if(cuts)cuts.Register(craft);
   }
  }
 }
}
