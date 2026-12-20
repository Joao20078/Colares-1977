using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;

namespace Colares.EditorTools
{
 public static partial class Village151 {
  static BoxCollider Solid(Transform parent,string name,Vector3 center,Vector3 size){
   var obj=new GameObject(name).transform;
   obj.SetParent(parent,false);obj.localPosition=center;
   var box=obj.gameObject.AddComponent<BoxCollider>();box.size=size;
   return box;
  }
  static Material Leaves(int n,Color color){
   var m=new Material(Shader.Find("Colares/Folhagem151")){enableInstancing=true};
   m.SetColor("_BaseColor",color);
   return Asset(m,"Dossel156-"+n);
  }

  // Interlocking lobes of different inclinations break up the old flat fan silhouettes.
  static Mesh Crown(int kind,out Mesh limb){
   var branches=new Joinery();var foliage=new Joinery();
   var rng=new System.Random(156+kind);
   float N(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)rng.NextDouble());
   int count=kind==0?6:kind==1?9:kind==2?7:5;
   for(int j=0;j<count;j++){
    float angle=j*137.508f;
    var turn=Quaternion.Euler(0,angle,0);
    float radial=j==0?0:N(1,2.23f);
    Vector3 center=turn*new Vector3(radial,j==0?1.34f:N(-.82f,.83f),0);
    if(kind==2)center.y+=1.31f-.4f*j;
    Vector3 basePoint=new Vector3(0,-1.45f,0);
    var fork=center*.68f+Vector3.down*.71f;
    branches.Rod(basePoint,fork,.122f,.078f,5);
    branches.Rod(fork,center,.091f,.035f,5);
    float width=N(1.12f,2.24f),height=N(.63f,1.31f)*(kind==2?1.7f:kind==0?.69f:1);
    Vector3 Point(int n,int band){
     float a=n*Mathf.PI/4;
     float w=width*(band==0?.45f:band==1?1:band==2?.77f:.36f);
     w*=1+.145f*Mathf.Sin(a*3+kind+j);
     return center+turn*new Vector3(w*Mathf.Cos(a),height*((band-1)*.58f-.24f+.16f*Mathf.Sin(a*2+j)),w*.83f*Mathf.Sin(a));
    }
    for(int i=0;i<8;i++){
     for(int k=0;k<3;k++)foliage.Panel(Point(i,k),Point(i+1,k),Point(i+1,k+1),Point(i,k+1));
     var summit=center+Vector3.up*height*1.15f;
     foliage.Panel(Point(i,3),Point(i+1,3),summit,Point(i,3));
     foliage.Panel(Point(i+1,0),Point(i,0),center-Vector3.up*height,Point(i+1,0));
     var leaf=Point(i,1);
     var tip=Vector3.LerpUnclamped(center,leaf,1.29f)-Vector3.up*N(.34f,1.02f);
     foliage.Panel(Point(i,2),leaf,tip,Vector3.Lerp(leaf,Point(i+1,1),.56f));
    }
   }
   limb=branches.Model("Galhos156-"+kind);
   return foliage.Model("Copa156-"+kind);
  }

  static void Riparian(Transform root){
   var mat=new[]{Leaves(0,new(.196f,.334f,.104f)),Leaves(1,new(.111f,.273f,.159f)),
    Leaves(2,new(.246f,.353f,.136f)),Leaves(3,new(.154f,.24f,.119f))};
   var leaves=new Mesh[4];var arms=new Mesh[4];
   for(int j=0;j<4;j++)leaves[j]=Crown(j,out arms[j]);
   var models=Object.FindObjectsByType<MeshRenderer>().Where(r=>r.enabled).ToArray();
   int trees=0;
   void ReplaceTree(Transform old,Vector3 pos,float scale){
    if(pos.y<3.6f||Mathf.Abs(pos.x)<19&&pos.z<57&&pos.y<5)return;
    int key=Mathf.RoundToInt(Mathf.Abs(pos.z*48.3f+pos.x*23.1f));
    int index=key%4;
    var rot=Quaternion.Euler(0,key%360,0);
    var size=new Vector3(scale,scale*(.73f+.21f*(key%3)),scale);
    Hide(old);
    var crown=Piece(root,"Copa de várzea",leaves[index],mat[(key/7)%4],pos,size);
    crown.localRotation=rot;
    var fork=Piece(root,"Bifurcação",arms[index],timber,pos,size);
    fork.localRotation=rot;
    fork.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    trees++;
   }
   foreach(var r in models){
    if(!r.enabled)continue;
    if(r.name=="Village tropical crown"||r.name=="Deep forest canopy"||r.name=="Canopy")
     ReplaceTree(r.transform,r.transform.position,Mathf.Clamp(r.bounds.size.x*.145f,.72f,1.43f));
   }
   foreach(var t in Object.FindObjectsByType<Transform>().Where(t=>t.name=="RC22 Canopy").ToArray())
    ReplaceTree(t,t.position,.93f+.26f*Mathf.Sin(t.position.z));
   // Mangrove stilt roots at the transition from earth to water.
   var roots=new Joinery();
   var rng=new System.Random(1797);
   float Rand(float min,float max)=>Mathf.Lerp(min,max,(float)rng.NextDouble());
   int groups=0;
   for(int i=0;i<55;i++){
    float z=-83+i*2.98f+Rand(-1,1);
    if(Mathf.Abs(z+32)<6||z> -27&&z< -11||Mathf.PerlinNoise(6,z*.067f)<.411f)continue;
    var p=new Vector3(Rand(-54.4f,-52.4f),-.21f,z);
    float high=Rand(2.6f,4.62f);
    var crown=p+new Vector3(.52f,high,-.22f);
    roots.Rod(p+Vector3.up*.85f,crown,.152f,.071f,7);
    for(int j=0;j<7;j++){
     var v=Quaternion.Euler(0,51*j,0)*new Vector3(Rand(.7f,1.4f),0,0);
     var node=p+v*.7f+Vector3.up*Rand(.53f,.99f);
     roots.Rod(p+Vector3.up*Rand(.9f,1.72f),node,.105f,.06f);
     roots.Rod(node,p+v-Vector3.up*.55f,.071f,.046f);
    }
    Piece(root,"Mangue",leaves[i%4],mat[i%4],crown,Vector3.one*Rand(.35f,.71f));
    groups++;
   }
   if(roots.Count>0)roots.Mount(root,"Raizes156",rosewood);
   Debug.Log($"RC156 copas={trees} mangue={groups}");

   var leavesSmall=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Ramal155-1.asset");
   var bush=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Ramal155-2.asset");
   var grasses=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Ramal155-3.asset");
   int plants=0;
   for(int j=0;j<85;j++){
    float x=Rand(24,132),z=(j%2==0?1:-1)*Rand(5,25);
    if(j<25){x=Rand(-47,-19);z=-32+(j%2==0?1:-1)*Rand(3.8f,11);}
    for(int k=0;k<6;k++){
     var q=new Vector3(x+Rand(-2,2),3,z+Rand(-2,2));
     if(Mathf.Abs(q.z)<2.3f||Mathf.Abs(q.z+32)<2.77f||!Physics.Raycast(q,Vector3.down,out var hit,3.28f,~0,QueryTriggerInteraction.Ignore)||hit.point.y>.12f)continue;
     var plant=Piece(root,"Capoeira",k<2?bush:k<4?leavesSmall:grasses,mat[(j+k)%4],hit.point-Vector3.up*.029f,Vector3.one*Rand(.53f,1.48f));
     plant.localRotation=Quaternion.Euler(0,Rand(0,360),0);
     plant.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
     plants++;
    }
   }
   Debug.Log($"RC156 transição da mata={plants}");
  }

  static void Plankway(Transform root,Material straw,Material cloth){
   var deck=new Joinery();var frame=new Joinery();var line=new Joinery();var canvas=new Joinery();
   var dark=new Joinery();var fish=new Joinery();
   // Weathered planks cross the bank to the sorting shed. Start inland, beside the path.
   var path=GameObject.Find("Pier path").transform;
   var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
   for(int j=0;j<=100;j++){
    float x=j*.5f-50;
    int k=v.Count;
    foreach(var sign in new[]{-1,1}){
     var p=new Vector3(x,path.position.y+.051f,-32+.51f*Mathf.Sin(x*.33f)+sign*(1.3f+.65f*Mathf.PerlinNoise(9,x*.41f)));
     v.Add(path.InverseTransformPoint(p));uv.Add(new(x*.49f,p.z*.49f));
    }
    if(k>0)tris.AddRange(new[]{k-2,k-1,k,k-1,k+1,k});
   }
   Replace(path,Save("Caminho156",v,uv,tris),earth);
   for(int j=0;j<49;j++){
    float x=-44.61f-.254f*j;
    float y=.246f-.18f*Mathf.Clamp01(1-j/11f);
    deck.Box(new(x,y,-26),new(.245f,.088f,1.94f+.068f*Mathf.Cos(j)));
    if(j%6==0)foreach(float z in new[]{-26.87f,-25.13f}){
     frame.Rod(new(x,-1.24f,z),new(x,y+.81f,z),.099f,.078f,7);
     if(j<42){
      for(int n=0;n<5;n++){
       Vector3 Knot(int a)=>new(x-a*.305f,y+.76f-.18f*Mathf.Sin(a*.628f),z);
       line.Rod(Knot(n),Knot(n+1),.024f);
      }
     }
    }
   }
   Solid(root,"Estiva de madeira",new(-51.95f,.201f,-26),new(10.12f,.18f,1.83f));
   Solid(root,"Rampa da margem",new(-45.785f,.103f,-26),new(2.79f,.18f,1.82f)).transform.localRotation=Quaternion.Euler(0,0,-3.76f);
   foreach(int side in new[]{-1,1}){
    float z=-26+side*.89f;
    frame.Box(new(-50.76f,.135f,z),new(12.29f,.128f,.118f));
    Solid(root,"Corrimão",new(-49.68f,.62f,z),new(10.52f,.72f,.116f));
   }
   // Approach from the village, along a narrow raised spur.
   for(int j=0;j<18;j++)deck.Box(new(-43.5f,.036f,-30.5f+j*.267f),new(2.04f,.066f,.249f));
   Solid(root,"Passagem de madeira",new(-43.5f,.021f,-28.3f),new(2.04f,.092f,4.79f));
   for(int i=0;i<30;i++)deck.Box(new(-57.5f,.246f,-24.93f+i*.272f),new(6.35f,.095f,.264f));
   Solid(root,"Piso da peixaria",new(-57.5f,.197f,-21),new(6.35f,.19f,8.16f));
   foreach(float x in new[]{-60.12f,-54.88f})foreach(float z in new[]{-24.38f,-21,-17.62f}){
    frame.Rod(new(x,-2,z),new(x,3.213f,z),.158f,.126f,8);
    frame.Timber(new(x,2.37f,z),new(Mathf.Lerp(x,-57.5f,.49f),3.81f,z),.128f,.16f);
    Solid(root,"Esteio",new(x,1.71f,z),new(.26f,2.81f,.26f));
   }
   foreach(int sign in new[]{1,-1}){
    float x=-57.5f+sign*3.55f;
    for(int j=0;j<36;j++){
     float z=-25.41f+j*.245f;
     canvas.Panel(new(-57.5f,4.51f,z),new(-57.5f,4.51f,z+.25f),new(x,2.81f,z+.25f),new(x,2.81f,z),sign<0);
     canvas.Rod(new(-57.5f,4.52f,z),new(x,2.77f,z),.034f);
    }
    frame.Box(new(-57.5f+sign*2.62f,3.186f,-21),new(.183f,.21f,8.72f));
    foreach(float z in new[]{-24.4f,-21,-17.6f})frame.Timber(new(-57.5f,4.46f,z),new(x,2.76f,z),.19f,.18f);
    for(int j=0;j<4;j++)deck.Box(new(-57.5f+sign*2.72f,.46f+.183f*j,-21),new(.135f,.159f,6.8f));
    Solid(root,"Guarda-corpo",new(-57.5f+sign*2.72f,.72f,-21),new(.14f,.9f,6.84f));
   }
   frame.Box(new(-57.5f,4.47f,-21),new(.21f,.23f,9.08f));
   Solid(root,"Cobertura da peixaria",new(-57.5f,3.35f,-21),new(5.64f,.172f,8.08f));
   // Display counter with split boards, a hanging balance and silver fish.
   for(int i=0;i<4;i++)deck.Box(new(-57.5f,1.116f,-20.71f+.26f*i),new(4.22f,.12f,.25f));
   foreach(float x in new[]{-59.32f,-55.68f})foreach(float z in new[]{-20.64f,-19.91f})
    frame.Box(new(x,.69f,z),new(.15f,.82f,.148f));
   Solid(root,"Balcão de peixes",new(-57.5f,.729f,-20.32f),new(4.21f,.89f,1.026f));
   for(int j=0;j<10;j++){
    Vector3 a=new(-59.09f+.289f*j,1.246f,-20.58f);
    var b=a+new Vector3(.128f,0,.36f+.18f*Mathf.Cos(j));
    fish.Rod(a,b,.084f,.019f,6);
    fish.Panel(b,b+new Vector3(-.051f,0,.17f),b+new Vector3(.147f,0,.113f),b);
   }
   for(int j=0;j<12;j++)line.Rod(new(-55.9f,1.18f+j*.025f,-20.32f),new(-55.9f,1.2f+j*.025f,-20.32f),.21f,.217f,10);
   dark.Rod(new(-57.5f,3.18f,-21),new(-57.5f,2.53f,-21),.024f);
   dark.Box(new(-57.5f,2.54f,-21),new(1.27f,.071f,.064f));
   foreach(int sign in new[]{-1,1}){
    float x=-57.5f+.55f*sign;
    foreach(float dx in new[]{-.19f,.19f})line.Rod(new(x,2.57f,-21),new(x+dx,1.854f,-21),.011f);
    fish.Rod(new(x,1.78f,-21),new(x,1.867f,-21),.042f,.224f,10);
   }
   var lamp=new GameObject("Lampião da peixaria").AddComponent<Light>();
   lamp.transform.SetParent(root,false);lamp.transform.position=new(-57.5f,2.45f,-23.4f);
   lamp.range=6;lamp.color=new(1,.57f,.23f);lamp.intensity=1.65f;
   dark.Rod(new(-57.5f,4.48f,-23.4f),new(-57.5f,2.98f,-23.4f),.028f);
   dark.Rod(new(-57.5f,3,-23.4f),new(-57.5f,2.86f,-23.4f),.035f,.205f);
   line.Rod(new(-57.5f,2.866f,-23.4f),new(-57.5f,2.59f,-23.4f),.103f,.124f);
   deck.Mount(root,"Estiva156",timber);frame.Mount(root,"Esteios156",rosewood);
   dark.Mount(root,"Ferragem156",green);canvas.Mount(root,"Peixaria156",straw);
   line.Mount(root,"Cordame156",cloth);fish.Mount(root,"Pescado156",tin);
  }
  public static void Coast156(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Ribeira 156"))throw new InvalidOperationException("Ribeira já aplicada");
   earth=Finish156("Barro155");timber=Finish156("Cedro155");rosewood=Finish156("Ipe155");
   green=Finish156("Verde155");tin=Finish156("Zinco155");
   var root=new GameObject("Ribeira 156").transform;
   Riparian(root);
   var straw=Grain("Jupati156",new(.655f,.472f,.243f),new(.244f,.171f,.093f),0);
   var cord=Grain("Sisal156",new(.83f,.68f,.47f),new(.345f,.212f,.063f),3);
   Plankway(root,straw,cord);
   Physics.SyncTransforms();
   foreach(float x in new[]{-45f,-47f,-50f,-54f,-56f}){
    if(!Physics.Raycast(new(x,1.5f,-26),Vector3.down,out var h,1.63f,~0,QueryTriggerInteraction.Ignore))
     throw new InvalidDataException("Falta apoio na estiva "+x);
    Debug.Log($"RC156 apoio {x} {h.collider.name} {h.point.y:F2}");
   }
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  static Material Finish156(string label)=>AssetDatabase.LoadAssetAtPath<Material>(Folder+label+".asset");
  static void LiftLanding(Transform root){
   // The bank climbs by 47 cm before descending towards the channel.
   string[] pieces={"Estiva156","Esteios156","Ferragem156","Peixaria156","Cordame156","Pescado156",
    "Estiva de madeira","Rampa da margem","Corrimão","Piso da peixaria","Esteio","Guarda-corpo",
    "Balcão de peixes","Cobertura da peixaria","Lampião da peixaria"};
   foreach(Transform t in root)if(pieces.Contains(t.name))t.localPosition+=Vector3.up*.453f;
   var floor=root.Find("Estiva156").GetComponent<MeshFilter>().sharedMesh;
   // The final 18 spur boards are the only boards at this X; slope up from the dirt road.
   var verts=floor.vertices;
   for(int i=0;i<verts.Length;i++)if(verts[i].x> -44.54f&&verts[i].z< -26.20f&&verts[i].y<.073f){
    float k=Mathf.Clamp01((verts[i].z+30.63f)/4.6f);
    verts[i].y+=Mathf.Lerp(-.442f,.058f,k);
   }
   floor.vertices=verts;floor.RecalculateNormals();floor.RecalculateBounds();EditorUtility.SetDirty(floor);
   var ramp=root.Find("Passagem de madeira");ramp.localPosition=new(-43.5f,.284f,-28.3f);
   ramp.localRotation=Quaternion.Euler(-6.15f,0,0);
   // Tie the deck corner to the sorting floor without a gap next to the rail.
   var corner=new Joinery();
   for(int j=0;j<6;j++)corner.Box(new(-56.77f-j*.25f,.698f,-26),new(.241f,.083f,2.01f));
   corner.Mount(root,"Patamar156",timber);
   Solid(root,"Patamar de madeira",new(-57.5f,.629f,-26),new(1.84f,.219f,2.12f));
  }
  static void Hammock(Joinery cord,Joinery fabric,Vector3 left,Vector3 right,float slack){
   Vector3 P(float u,float side){
    float low=Mathf.Sin(Mathf.PI*u);
    return Vector3.Lerp(left,right,u)+Vector3.down*(low*slack)+new Vector3(0,side*side*.118f,side*.433f)*low;
   }
   for(int i=3;i<21;i++){
    float a=i/24f,b=(i+1)/24f;
    for(int j=-3;j<3;j++)fabric.Panel(P(a,j/3f),P(b,j/3f),P(b,(j+1)/3f),P(a,(j+1)/3f));
    foreach(int sign in new[]{-1,1}){
     cord.Rod(P(a,sign),P(b,sign),.014f);
     var loop=P((a+b)*.5f,sign)+Vector3.down*.132f;
     cord.Rod(P(a,sign),loop,.007f);cord.Rod(loop,P(b,sign),.007f);
    }
   }
   for(int i=-4;i<=4;i++){
    cord.Rod(left,P(.125f,i*.25f),.008f);
    cord.Rod(right,P(.875f,i*.25f),.008f);
   }
  }
  static void HouseLife(Transform house,int id,Material cloth,Material rope){
   var room=house.Find("RC06 Interior");
   var frame=new Joinery();var trim=new Joinery();var shade=new Joinery();
   int side=id%2==0?1:-1;
   int profile=id%4;
   // Side lean-to with a ventilated screen and a raised work bench.
   if(profile!=3){
    float outer=profile==2?5.69f:5.33f;
    for(int i=0;i<24;i++){
     float z=-2.98f+.24f*i;
     shade.Panel(new(3.31f*side,3.28f,z),new(outer*side,2.73f,z),new(outer*side,2.73f,z+.25f),new(3.31f*side,3.28f,z+.25f),side<0);
     frame.Rod(new(3.31f*side,3.31f,z),new(outer*side,2.74f,z),.027f);
     trim.Box(new(side*(3.41f+outer)*.5f,.59f,z+.121f),new(outer-3.41f,.1f,.226f));
    }
    Solid(house,"Deck do alpendre",new(side*(3.41f+outer)*.5f,.315f,-.087f),new(outer-3.41f,.632f,5.72f));
    for(int j=0;j<3;j++){
     float z=-2.802f+j*2.67f;
     frame.Box(new(side*(outer-.17f),1.31f,z),new(.153f,2.82f,.162f));
     frame.Timber(new(side*(outer-.17f),2.15f,z),new(side*(outer-.95f),2.97f,z),.108f,.1f);
     frame.Box(new(side*(outer-.63f),.472f,z),new(1.56f,.146f,.141f));
     Solid(house,"Pilar do alpendre",new(side*(outer-.17f),1.72f,z),new(.155f,2.2f,.158f));
    }
    for(int j=0;j<12;j++){
     float z=.31f+j*.191f;
     trim.Box(new(side*(outer-.18f),1.64f,z),new(.068f,2.07f,.08f));
     if(j%2==0)frame.Box(new(side*(outer-.18f),.372f,z),new(.088f,.72f,.084f));
    }
    frame.Box(new(side*(outer-.18f),2.633f,-.11f),new(.146f,.16f,5.9f));
    Solid(house,"Treliça",new(side*(outer-.18f),1.636f,1.36f),new(.101f,2,2.34f));
    // Three steps on the back edge, outside the front fence.
    for(int j=0;j<3;j++){
     var p=new Vector3(side*(outer-.9f),.48f-j*.16f,2.915f+j*.288f);
     trim.Box(p,new(1.32f,.089f,.294f));Solid(house,"Degrau de madeira",p,new(1.32f,.087f,.293f));
     foreach(int s in new[]{1,-1})frame.Box(p+new Vector3(s*.51f,-p.y*.5f,0),new(.091f,p.y,.101f));
    }
    if(profile==0){
     for(int j=0;j<8;j++){
      var a=new Vector3(side*(outer-.18f),1.76f-j*.101f,-2.78f);
      var b=a+Vector3.forward*2.68f;
      shade.Rod(a,b,.019f);
     }
     for(int j=0;j<12;j++){
      float z=-2.75f+.221f*j;
      shade.Rod(new((outer-.18f)*side,1.758f,z),new((outer-.18f)*side,1.048f,z),.013f);
     }
    }
   }
   // Porch friezes and hanging pots. Leave the swing of the door and sightlines clear.
   for(int s=-1;s<=1;s+=2){
    float x=s*2.76f;
    if(id%3!=1){
     for(int j=0;j<3;j++){
      var d=Quaternion.Euler(0,j*120,0)*Vector3.forward*.162f;
      frame.Rod(new(x,3.192f,-4.28f),new Vector3(x,2.235f,-4.28f)+d,.009f);
     }
     trim.Rod(new(x,2.097f,-4.28f),new(x,2.245f,-4.28f),.092f,.171f,9);
     var fern=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Ramal155-1.asset");
     Piece(house,"Samambaia suspensa",fern,Finish156("Mata155-1"),new(x,2.223f,-4.28f),Vector3.one*.48f);
    }
    for(int j=0;j<(profile==3?12:5);j++){
     float a=s*(2.984f-.135f*j);
     float h=profile==3?.41f:.78f-.134f*j;
     trim.Box(new(a,3.01f-h*.5f,-4.867f),new(.069f,h,.058f));
    }
    frame.Timber(new(s*.89f,.09f,-5.91f),new(s*.89f,.665f,-4.91f),.114f,.09f);
   }
   frame.Mount(house,"Madeiramento156-"+id,rosewood);
   trim.Mount(house,"Alpendre156-"+id,id%2==0?timber:cream);
   if(shade.Count>0)shade.Mount(house,"Beiral156-"+id,profile==1?tin:tile);

   var linen=new Joinery();var cord=new Joinery();var wood=new Joinery();var pottery=new Joinery();
   // A different lived-in corner for every household, behind the headboard.
   if(!room.Find("RC98 Period details/Cotton hammock")&&id%3!=1){
    Hammock(cord,linen,new(-3.27f,1.96f,2.427f),new(-.53f,2.045f,2.427f),.935f);
    wood.Box(new(-.53f,1.265f,2.45f),new(.076f,2.53f,.082f));
    wood.Box(new(-3.27f,1.265f,2.45f),new(.076f,2.53f,.082f));
   }
   float wall=2.778f;
   wood.Box(new(-1.016f,1.776f,wall-.12f),new(.994f,.079f,.301f));
   for(int i=0;i<2;i++)wood.Timber(new(-1.368f+i*.748f,1.514f,wall),new(-1.368f+i*.748f,1.738f,wall-.218f),.054f,.044f);
   for(int j=0;j<3;j++){
    var p=new Vector3(-1.32f+.27f*j,1.819f,wall-.113f);
    float high=.14f+.035f*((id+j)%5);
    pottery.Rod(p,p+Vector3.up*high,.067f,.094f,10);
    pottery.Rod(p+Vector3.up*high,p+Vector3.up*(high+.05f),.094f,.04f,10);
    wood.Rod(p+Vector3.up*(high+.049f),p+Vector3.up*(high+.084f),.054f);
   }
   // Wall-mounted gear: paddles, woven sieves, drying rack, or a framed river study.
   if(profile==0){
    for(int j=0;j<2;j++){
     var p=new Vector3(-3.14f+j*.282f,1.053f,wall-.04f);
     wood.Rod(p,p+Vector3.up*1.45f,.019f);
     pottery.Rod(p,p+Vector3.up*.37f,.106f,.047f,6);
     wood.Box(p+Vector3.up*1.51f,new(.154f,.047f,.042f));
    }
   }else if(profile==1){
    for(int i=0;i<3;i++){
     var p=new Vector3(-2.967f+i*.53f,1.52f+.26f*(i%2),wall-.092f);
     linen.Rod(p,p+Vector3.forward*.064f,.25f,.268f,16);
     for(int j=-4;j<=4;j++){
      float h=.223f*Mathf.Sqrt(1-j*j*.04f);
      var q=p+Vector3.right*(j*.044f);
      cord.Rod(q+Vector3.up*h,q-Vector3.up*h,.007f);
     }
    }
   }else if(profile==2){
    wood.Box(new(-2.457f,1.714f,wall-.132f),new(1.531f,.07f,.088f));
    for(int j=0;j<4;j++)linen.Box(new(-3+j*.367f,1.383f,wall-.13f),new(.31f,.67f,.061f),j*3-4);
   }else{
    wood.Box(new(-2.431f,1.81f,wall-.109f),new(1.56f,.889f,.059f));
    linen.Box(new(-2.431f,1.81f,wall-.154f),new(1.44f,.763f,.036f));
    for(int i=0;i<15;i++){
     Vector3 Edge(int k)=>new(-3.09f+k*.091f,1.79f+.183f*Mathf.Sin(.63f*k),wall-.188f);
     cord.Rod(Edge(i),Edge(i+1),.026f);
    }
   }
   // A lidded, turned kettle with a curved bail.
   for(int i=0;i<8;i++){
    Vector3 Bail(int k)=>new(.49f+.144f*Mathf.Cos(Mathf.PI*k/8),1.072f+.154f*Mathf.Sin(Mathf.PI*k/8),2.283f);
    wood.Rod(Bail(i),Bail(i+1),.012f);
   }
   pottery.Rod(new(.49f,.896f,2.283f),new(.49f,1.067f,2.283f),.13f,.139f,10);
   pottery.Rod(new(.49f,1.066f,2.283f),new(.49f,1.095f,2.283f),.148f,.065f,10);
   pottery.Rod(new(.38f,.961f,2.283f),new(.238f,1.077f,2.283f),.047f,.029f,7);
   if(cord.Count>0)cord.Mount(room,"Tecido156-"+id,rope);
   wood.Mount(room,"Estante156-"+id,rosewood);
   pottery.Mount(room,"Louca156-"+id,id%3==2?bluePaint:tile);
   if(linen.Count>0)linen.Mount(room,"Enxoval156-"+id,cloth);
  }
  static void Neighbours(Transform root){
   var cast=Object.FindObjectsByType<VillageResident10>();
   if(cast.Length!=6)throw new InvalidDataException("Elenco inicial inesperado");
   int[] lots={2,3,1,12,9,13,5,7};
   string[] jobs={"Pescador","Moradora antiga","Radiotécnico","Zeladora da capela","Guia da mata","Representante dos moradores","Comerciante","Auxiliar de agrimensura"};
   string[] addresses={"Lado do rio, depois da casa de Miguel","Em frente à casa de Bento","Primeira casa da rua, à direita","À esquerda de quem segue para a capela","Perto do caminho da mata","Última varanda antes da venda","Na curva da rua do trapiche","Na casa vizinha à de Joana"};
   var village=GameObject.Find("Village homes").transform;
   void Link(VillageResident10 actor,int id){
    actor.residence=village.Find("Casa "+lots[id]);
    if(!actor.residence)throw new InvalidDataException(actor.name+" sem endereço");
    actor.trade=jobs[id];actor.address=addresses[id];
   }
   foreach(var actor in cast)Link(actor,Objectives1201.ResidentIndex(actor.residentName));
   for(int i=6;i<=7;i++){
    bool seller=i==6;
    var source=cast.First(a=>Objectives1201.ResidentIndex(a.residentName)==(seller?1:2));
    var actor=Object.Instantiate(source,root);var t=actor.transform;
    actor.name=actor.residentName=seller?"Joana Sales":"Nilo Pires";
    Link(actor,i);
    actor.testimony=seller?"Antes de ouvir o tinido guardei a balança. Então não eram os pratos batendo um no outro.":
     "Anotei a direção aqui na beira da estrada. Não sei dizer a altura. Sem saber a distância, como é que eu ia calcular?";
    var pos=seller?new Vector3(4.36f,3,-33.43f):new Vector3(12.24f,3,1.47f);
    if(!Physics.Raycast(pos,Vector3.down,out var hit,3.6f,~0,QueryTriggerInteraction.Ignore))throw new InvalidDataException(actor.name);
    t.position=hit.point;t.rotation=Quaternion.Euler(0,-91,0);
    actor.destination=seller?new Vector3(4.32f,0,-29.86f):new Vector3(19.86f,0,1.15f);
    t.localScale*=seller?.971f:1.045f;
    var spine=t.Find("Spine");var head=spine.Find("Head joint");
    var tunic=seller?bluePaint:ochre;
    Coat(spine.Find("Shirt"),tunic);
    foreach(Transform part in head){
     if(part.name=="Óculos de leitura"||part.name=="Barba aparada")Hide(part);
     if(part.name=="Hair"||part.name=="Têmpora"||part.name=="Madeixa"||part.name=="Cabelo preso"||part.name=="Franja")Coat(part,rosewood);
    }
    var cut=head.Find("Face");cut.localScale=Vector3.Scale(cut.localScale,seller?new(.94f,.96f,.991f):new(.968f,1.028f,1));
    var cloth=Finish156(seller?"Indigo154":"Palha154");
    foreach(Transform g in spine.Find("Traje"))if(g.name=="Avental"||g.name=="Peitilho"||g.name=="Alça")Coat(g,cloth);
    var brim=Loft("Faixa156-"+i,14,new(-.026f,.126f,.138f,.003f),new(0,.131f,.137f,-.002f),
     new(.038f,.121f,.123f,-.018f),new(.065f,.065f,.089f,-.02f));
    Piece(head,seller?"Lenço de trabalho":"Boné de lona",brim,cloth,new(0,.099f,0),Vector3.one);
    var kit=new Joinery();
    if(seller){
     kit.Rod(new(-.095f,.09f,-.099f),new(-.139f,.074f,-.138f),.034f,.043f);
     kit.Timber(new(-.112f,.088f,-.122f),new(-.137f,-.065f,-.13f),.038f,.021f);
    }else{
     kit.Panel(new(-.111f,.086f,.068f),new(.111f,.086f,.068f),new(.082f,.059f,.196f),new(-.082f,.059f,.196f));
     var satchel=new Joinery();
     satchel.Timber(new(.136f,.474f,.088f),new(-.144f,-.04f,.153f),.056f,.031f);
     satchel.Box(new(-.132f,-.024f,.142f),new(.175f,.146f,.061f));
     satchel.Rod(new(-.132f,-.03f,.161f),new(-.132f,-.03f,.24f),.055f,.042f,10);
     satchel.Mount(spine,"Fotometro156",rosewood);
    }
    kit.Mount(head,"Oficio156-"+i,cloth);
   }
  }
  static void Canoes156(Transform boat,int n){
   var lash=new Joinery();var timberwork=new Joinery();
   for(int j=0;j<3;j++)for(int k=0;k<20;k++){
    Vector3 Loop(int i){
     float a=Mathf.PI*i/10;
     return new(.186f+(.108f+j*.018f)*Mathf.Sin(a),-.058f+.006f*j,-1.17f+.186f*Mathf.Cos(a));
    }
    lash.Rod(Loop(k),Loop(k+1),.011f);
   }
   foreach(int s in new[]{1,-1}){
    for(int j=0;j<4;j++){
     float a=.821f+j*.043f;
     float w=.62f*Mathf.Pow(Mathf.Cos(a*1.57f),.65f);
     timberwork.Box(new(0,.24f*a*a*a-.037f,2.7f*s*a),new(w*1.85f,.041f,.102f));
    }
    lash.Rod(new(0,.193f,2.49f*s),new(0,.278f,2.49f*s),.036f,.044f);
   }
   timberwork.Mount(boat,"Proas156-"+n,timber);
   lash.Mount(boat,"Amarra156-"+n,Finish156("Sisal156"));
  }

  public static void Homes156(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Moradores 156"))throw new InvalidOperationException("Moradores já aplicados");
   timber=Finish156("Cedro155");rosewood=Finish156("Ipe155");tin=Finish156("Zinco155");
   tile=Finish156("Telha155");ochre=Finish156("Acafrao155");bluePaint=Finish156("Anil155");cream=Finish156("Cal155");
   var root=GameObject.Find("Ribeira 156").transform;
   LiftLanding(root);
   int rooms=0,boats=0;
   foreach(Transform house in GameObject.Find("Village homes").transform){
    if(!house.Find("RC06 Interior"))continue;
    int number=int.Parse(house.name.Substring(5));
    HouseLife(house,number,Finish156(new[]{"Urucum154","Indigo154","Palha154"}[number%3]),Finish156("Sisal156"));
    rooms++;
   }
   foreach(Transform boat in GameObject.Find("RC07 Waterfront").transform)
    if(boat.name.StartsWith("Fishing canoe "))Canoes156(boat,boats++);
   Neighbours(new GameObject("Moradores 156").transform);
   Physics.SyncTransforms();
   int walked=0;
   foreach(float x in new[]{-45f,-47f,-50f,-52f,-54f,-56f,-57.45f}){
    if(Physics.Raycast(new(x,1.5f,-26),Vector3.down,out var h,1.6f,~0,QueryTriggerInteraction.Ignore)){
     Debug.Log($"RC156 passagem {x} {h.collider.name} {h.point.y:F2}");
     if(h.point.y>.5f)walked++;
    }
   }
   if(walked<7||rooms!=13||boats!=3)throw new InvalidDataException("Passagens ou interiores");
   Debug.Log($"RC156 salas={rooms}, barcos={boats}, moradores={Object.FindObjectsByType<VillageResident10>().Length}");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }

  static void Outfits(){
   var straw=Finish156("Sisal156");
   foreach(var actor in Object.FindObjectsByType<VillageResident10>()){
    var t=actor.transform;int i=Objectives1201.ResidentIndex(actor.residentName);
    var spine=t.Find("Spine");var head=spine.Find("Head joint");
    var yarn=Finish156(i==2||i==6?"Indigo154":i==5||i==1?"Urucum154":"Palha154");
    var body=spine.Find("Shirt");
    Material cotton=Mat(body);
    if(i==1||i==4||i==3){
     var color=i==1?new Color(.41f,.57f,.42f):i==3?new Color(.762f,.517f,.445f):new Color(.56f,.536f,.329f);
     cotton=Grain("Linho156-"+i,color,color*.51f,3);
     Coat(body,cotton);
    }
    foreach(Transform part in t.GetComponentsInChildren<Transform>()){
     if(part.name=="Sleeve")Coat(part,cotton);
     if(part.name=="Bainha")Coat(part,yarn);
    }
    var accessories=new Joinery();
    if(i==0||i==4){
     for(int j=0;j<7;j++){
      float a=.31f+j*.023f;
      accessories.Rod(new(-.125f,a,.121f),new(-.157f,a+.009f,.142f),.014f,.013f);
     }
     var brim=head.Find("Face/RC1261 Details/Straw brim");
     var binding=new Joinery();
     Vector3 Strap(float a)=>new(.48f*Mathf.Sin(a),-.009f,.48f*Mathf.Cos(a));
     for(int k=0;k<24;k++)binding.Rod(Staple(k),Staple(k+1),.015f);
     Vector3 Staple(int k)=>Strap(Mathf.PI*k/12);
     binding.Mount(brim,"Debrum156-"+i,rosewood);
    }else if(i==2||i==7){
     for(int j=0;j<12;j++){
      float y=.22f+j*.0091f;
      accessories.Box(new(.106f,y,.131f),new(.089f,.009f,.018f));
     }
     accessories.Rod(new(.121f,.302f,.137f),new(.119f,.387f,.132f),.008f);
    }else{
     for(int j=0;j<16;j++){
      float x=(j-7.5f)*.012f;
      float y=.456f+.045f*x*x/.01f;
      accessories.Rod(new(x,y,.128f),new(x+.006f,y-.009f,.134f),.009f,.007f);
     }
     var knot=new Joinery();
     foreach(int side in new[]{1,-1}){
      var p=new Vector3(side*.098f,.091f,.058f);
      knot.Rod(p,p+new Vector3(side*.022f,-.066f,.007f),.012f,.009f);
      knot.Rod(p,p+new Vector3(-side*.031f,.028f,.019f),.019f);
     }
     knot.Mount(head,"Fitas156-"+i,yarn);
    }
    accessories.Mount(spine,"Aviamento156-"+i,straw);
   }
  }

  static void SupplyStand(Transform root){
   var poles=new Joinery();var cloth=new Joinery();var objects=new Joinery();
   var counter=new Joinery();
   foreach(float z in new[]{-33.54f,-30.46f})foreach(float x in new[]{5.32f,7.32f}){
    poles.Rod(new(x,-.17f,z),new(x,x<6?2.51f:2.96f,z),.072f,.053f);
    Solid(root,"Esteio da venda",new(x,1.22f,z),new(.135f,2.51f,.135f));
    poles.Timber(new(x,1.96f,z),new(x,2.5f,z+(z< -32?.59f:-.59f)),.079f,.086f);
   }
   for(int j=0;j<18;j++){
    float z=-33.98f+j*.22f;
    var material=j%3==0?cloth:objects;
    material.Panel(new(4.71f,2.39f,z),new(7.71f,3.064f,z),new(7.71f,3.064f,z+.221f),new(4.71f,2.39f,z+.221f));
    material.Panel(new(4.71f,2.39f,z),new(4.71f,2.39f,z+.22f),new(4.71f,2.2f,z+.171f),new(4.71f,2.2f,z+.046f));
   }
   foreach(float x in new[]{5.32f,7.32f})poles.Box(new(x,x<6?2.48f:2.925f,-32),new(.103f,.113f,3.79f));
   for(int j=0;j<4;j++)counter.Box(new(5.558f+.211f*j,.876f,-32),new(.203f,.086f,2.49f));
   Solid(root,"Balcão de encomendas",new(5.868f,.399f,-32),new(.82f,1.037f,2.45f));
   foreach(float x in new[]{5.59f,6.15f})foreach(float z in new[]{-33.07f,-30.93f})
    poles.Box(new(x,.357f,z),new(.131f,1.024f,.13f));
   for(int j=0;j<7;j++){
    float z=-33.023f+.186f*j;
    counter.Rod(new(6.063f,.91f,z),new(6.063f,1.17f,z),.079f,.082f,9);
    objects.Rod(new(6.063f,1.17f,z),new(6.063f,1.22f,z),.084f,.064f,9);
   }
   for(int j=0;j<3;j++){
    cloth.Box(new(5.82f,.982f+j*.119f,-31.15f),new(.468f,.113f,.416f));
    poles.Box(new(5.82f,.982f+j*.119f,-31.15f),new(.483f,.117f,.045f));
   }
   poles.Mount(root,"Banca156",rosewood);cloth.Mount(root,"Encomendas156",Finish156("Urucum154"));
   objects.Mount(root,"Lona156",cream);counter.Mount(root,"Saleiro156",timber);
  }

  static void Records(Transform root){
   var archive=Object.FindAnyObjectByType<OptionalArchive68>();
   if(archive.documents.Length!=3)throw new InvalidDataException("Arquivo opcional inesperado");
   void Attach(string title,string body,Vector3 position,float angle){
    var note=Object.Instantiate(archive.documents[0],root);
    note.name=title;note.position=position;note.rotation=Quaternion.Euler(0,angle,0);
    note.localScale=new(.286f,.018f,.362f);
    archive.documents=archive.documents.Append(note).ToArray();
    archive.notes=archive.notes.Append(body).ToArray();
    archive.titles=archive.titles.Append(title).ToArray();
   }
   Attach("Papel de embrulho de Joana",
    "Duas sacas de sal. Uma rede por remendar. Escrevi a hora na dobra, mas a tinta correu. Antes de fechar a venda mandei guardar a balança no barracão da beira. — J.",
    new(5.722f,.93f,-32.074f),82);
   Attach("Caderneta da balança",
    "Anotação a lápis, sem data. «Ficou um prato de fora. Com a corrente frouxa ele bate no esteio quando venta.» Miguel circulou a palavra vento. Quem anotou isso ouviu o mesmo som que Joana?",
    new(-58.61f,1.641f,-20.034f),-12);
   EditorUtility.SetDirty(archive);
  }
  public static void Outpost156(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Encomendas 156"))throw new InvalidOperationException("Encomendas já instaladas");
   timber=Finish156("Cedro155");rosewood=Finish156("Ipe155");cream=Finish156("Cal155");
   var root=new GameObject("Encomendas 156").transform;
   var crowns=Enumerable.Range(0,4).Select(i=>AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Copa156-"+i+".asset")).ToArray();
   int count=0,cleared=0;
   foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
    if(!r.enabled)continue;
    var p=r.bounds.center;
    if(r.name=="Leaves"&&r.transform.parent&&r.transform.parent.name.StartsWith("Tree ")){
     var key=Mathf.RoundToInt(Mathf.Abs(p.z*23+p.x*10));
     r.enabled=false;
     float size=Mathf.Clamp(r.bounds.size.x*.135f,.71f,1.38f);
     var top=Piece(root,"Coroa de mata",crowns[key%4],Finish156("Dossel156-"+((key/8)%4)),p,Vector3.one*size);
     top.localRotation=Quaternion.Euler(0,key%360,0);
     count++;
    }
    if(r.name=="Folhagem de margem"||r.name=="Capoeira"){
     if(p.y<2.6f&&((p.x> -58.6f&&p.x< -42.35f&&Mathf.Abs(p.z+26)<1.67f)||(Mathf.Abs(p.z+32)<2.28f&&Mathf.Abs(p.x-6.3f)<2))){
      r.enabled=false;cleared++;
     }
    }
   }
   var actor=Object.FindObjectsByType<VillageResident10>().First(a=>a.residentName=="Nilo Pires");
   actor.transform.position=new(18.68f,.04f,-.6f);actor.destination=new(26.14f,.05f,-.4f);
   Outfits();SupplyStand(root);Records(root);
   Debug.Log($"RC156 copas adicionais={count} touceiras afastadas={cleared}");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  static void RiverCatch(Joinery silver,Joinery markings,Joinery ochre){
   // Side-on bodies with a dorsal contour, split tails, gills, dark pupils and fins.
   for(int i=0;i<8;i++){
    float a=.85f+.15f*Mathf.Sin(2.34f*i+.7f);
    var fish=new Vector3(-58.24f+.257f*i,1.176f+.054f*a,-20.65f+.034f*Mathf.Sin(6*i));
    var tilt=Quaternion.Euler(0,6+5*Mathf.Cos(i),0);
    Vector3 P(float x,float y,float z)=>fish+tilt*(new Vector3(x,y,z)*a);
    var spine=new[]{new Vector3(0,.018f,.008f),new Vector3(.082f,.076f,.043f),
     new Vector3(.21f,.107f,.054f),new Vector3(.34f,.081f,.042f),new Vector3(.48f,.028f,.018f)};
    Vector3 Vertex(int k,int j){
     float t=j*Mathf.PI*.25f;
     return P(spine[k].y*Mathf.Cos(t),spine[k].z*Mathf.Sin(t),spine[k].x);
    }
    for(int j=0;j<8;j++){
     for(int k=0;k<4;k++){
      var finish=j==0||j==7?markings:silver;
      finish.Panel(Vertex(k,j),Vertex(k,j+1),Vertex(k+1,j+1),Vertex(k+1,j));
     }
     silver.Panel(P(0,0,0),Vertex(0,j+1),Vertex(0,j),P(0,0,0));
     markings.Panel(P(0,0,.48f),Vertex(4,j),Vertex(4,j+1),P(0,0,.48f));
    }
    foreach(int sign in new[]{-1,1}){
     ochre.Panel(P(-.024f*sign,.005f,.47f),P(.022f*sign,.005f,.46f),P(.117f*sign,0,.65f),P(0,.006f,.575f),sign>0);
    }
    ochre.Panel(P(.023f,.053f,.15f),P(-.046f,.054f,.21f),P(-.061f,.047f,.327f),P(.039f,.054f,.187f));
    markings.Rod(P(.023f,.03f,.084f),P(.023f,.046f,.084f),.017f,.013f,6);
    markings.Rod(P(-.071f,.023f,.116f),P(0,.053f,.143f),.006f);
    markings.Rod(P(0,.053f,.143f),P(.066f,.027f,.117f),.006f);
   }
   for(int side=-1;side<=1;side+=2){
    float x=-57.5f+side*.55f;
    silver.Rod(new(x,1.78f,-21),new(x,1.867f,-21),.042f,.224f,10);
   }
  }
  static void DetailLayers(){
   int layer=LayerMask.NameToLayer("Detalhes da vila");
   if(layer<8)throw new InvalidDataException("Camada de detalhes não configurada");
   int small=0;
   foreach(var r in Object.FindObjectsByType<MeshRenderer>()){
    if(!r.enabled||r.GetComponent<Collider>()||r.bounds.size.sqrMagnitude>145)continue;
    switch(r.name){
     case "Capoeira":case "Folhagem de margem":case "Raised roof seam":case "Exposed root":
     case "RC75 Roots":case "RC22 Root":case "Vertical timber seam":case "Shutter slat":
      r.gameObject.layer=layer;small++;break;
    }
   }
   Debug.Log($"RC156 detalhes sem colisão com corte por distância={small}");
  }
  public static void Market156(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var store=GameObject.Find("Ribeira 156").transform;
   var rack=store.Find("Pescado156");
   if(!rack||store.Find("Nadadeiras156"))throw new InvalidDataException("Conferir pescado instalado");
   var silver=new Joinery();var markings=new Joinery();var fins=new Joinery();
   RiverCatch(silver,markings,fins);
   rack.GetComponent<MeshFilter>().sharedMesh=silver.Model("Pescado156");
   markings.Mount(store,"Escamas156",Finish156("Verde155")).localPosition=rack.localPosition;
   fins.Mount(store,"Nadadeiras156",Finish156("Urucum154")).localPosition=rack.localPosition;
   GameObject.Find("Caderneta da balança").transform.position=new(-58.94f,1.639f,-20.52f);
   DetailLayers();
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  public static void Survey156(){
   Reconstruction150.Audit();
   var visible=Object.FindObjectsByType<MeshRenderer>().Where(r=>r.enabled);
   var trees=visible.Where(r=>r.name=="Crown"||r.name.Contains("anopy")||r.name.Contains("crown")||r.name=="Trunk"||r.name=="Palm trunk"||r.name.Contains("folha")||r.name.Contains("opa")||r.name.Contains("Dock")||r.name=="Pier support");
   foreach(var g in trees.GroupBy(r=>r.name)){
    var r=g.First();
    Debug.Log($"RC156 {g.Key} n={g.Count()} mesh={r.GetComponent<MeshFilter>()?.sharedMesh?.name} size={r.bounds.size:F1} p={r.bounds.center:F1} parent={r.transform.parent?.name} mats={r.sharedMaterials.Length}");
   }
   var house=GameObject.Find("Casa 0");
   foreach(Transform t in house.transform.Find("RC06 Interior"))
    Debug.Log($"RC156 Casa {t.name} {t.localPosition:F2}");
   foreach(var group in visible.Where(r=>r.bounds.Contains(new Vector3(-28,.02f,-32))||r.name.Contains("Hammock")||r.name.Contains("hammock")).GroupBy(r=>r.name))
    Debug.Log($"RC156 margem {group.Key} {group.First().bounds.size}");
  }
 }
}
