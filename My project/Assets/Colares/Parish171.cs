using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;

namespace Colares {
 // Assets are shared across the three lots. Runtime roots, physics and draw lists belong to the scene.
 public sealed partial class Parish171:ScriptableObject {
  [Serializable] public struct Solid {
   public string name;
   public Vector3 center,size;
  }
  [Serializable] public sealed class House {
   public Mesh walls,door,wares;
   public Material[] finishes;
   public float floor,depth;
   public Solid[] solids;
  }
  public House[] lots;
  public Mesh[] trees,distant,plants;
  public Material canopy,leaf,soil,joinery;
  public static readonly Vector3[] Centers={new(22,0,220),new(-26,0,244),new(24,0,265)};
  public static float Influence(Vector3 p)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(185,207,p.z))*
   (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(53,75,Mathf.Abs(p.x))));

  static Transform Node(Transform parent,string label,Vector3 local){
   var t=new GameObject(label).transform;
   t.SetParent(parent,false);t.localPosition=local;return t;
  }
  static MeshRenderer Shape(Transform at,Mesh mesh,Material mat){
   at.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
   var r=at.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
   return r;
  }
  static void Box(Transform at,Vector3 center,Vector3 size){
   var solid=at.gameObject.AddComponent<BoxCollider>();
   solid.center=center;solid.size=size;
  }
  static void LightAt(Transform home,Vector3 local,float power,Material glow,Mesh wick){
   var t=Node(home,"Lampião do ramal",local);
   var lit=t.gameObject.AddComponent<Light>();
   lit.type=LightType.Point;lit.range=power>1?5.65f:4.65f;
   lit.color=new Color(1,.597f,.265f);lit.intensity=power;
   lit.shadows=LightShadows.None;
   if(glow&&wick){
    var lens=Node(t,"Vidro âmbar",Vector3.zero);
    lens.localScale=Vector3.one*.84f;
    Shape(lens,wick,glow).shadowCastingMode=ShadowCastingMode.Off;
   }
  }

  void Replace(Transform site,int index,VillageSet159 stock){
   var house=lots[index];
   // RC68 papers are owned by the archive, in world space. Retain the old bench anchor,
   // including its path, while matching its collision to the new open frame.
   foreach(Transform part in site){
    if(part.name=="Work bench"){
     part.GetComponent<MeshRenderer>().enabled=false;
     var box=part.GetComponent<BoxCollider>();
     box.enabled=false;
    }else part.gameObject.SetActive(false);
   }
   var home=Node(site,"Morada",Vector3.zero);
   Shape(home,house.walls,house.finishes[0]).sharedMaterials=house.finishes;
   var keepsakes=Keepsakes175.Stock;
   if(keepsakes){
    float eave=index==0?1.61f:index==1?2.06f:1.94f;
    keepsakes.Mount(home,keepsakes.porches[index],new Vector3(0,house.floor,-house.depth-eave+.112f));
   }
   var pieces=Node(home,"Pertences",Vector3.zero);
   var detail=Shape(pieces,house.wares,joinery);
   var lod=pieces.gameObject.AddComponent<LODGroup>();
   lod.SetLODs(new[]{new LOD(.184f,new Renderer[]{detail})});lod.RecalculateBounds();
   foreach(var wall in house.solids)Box(Node(home,wall.name,wall.center),Vector3.zero,wall.size);
   var hinge=Node(home,"Dobradiças",new(-.655f,house.floor,-house.depth-.078f));
   var door=Node(hinge,"Door",Vector3.zero);
   Shape(door,house.door,joinery);
   Box(door,new(.655f,1.073f,0),new(1.31f,2.11f,.074f));
   hinge.gameObject.AddComponent<HouseDoor91>();
   LightAt(home,new(.22f,house.floor+2.24f,-.26f),index==1?.85f:1.53f,stock.glow,stock.glass);
   LightAt(home,index==1?new(-1.74f,house.floor+2.41f,-house.depth-.981f):
    new(1.12f,house.floor+2.13f,-house.depth-.61f),index==1?.49f:.89f,stock.glow,stock.glass);
  }
  internal Grove Install(VillageSet159 stock){
   var root=GameObject.Find("RC57 Northern trails")?.transform;
   if(!root||!stock||root.Find("Ramal do norte"))return null;
   var sites=new[]{root.Find("Residencia isolada A"),root.Find("Armazem abandonado"),root.Find("Residencia isolada B")};
   if(Array.Exists(sites,s=>!s||!s.Find("Work bench"))||lots.Length!=3){
    Debug.LogError("Ramal incompleto. Casas originais preservadas.");return null;
   }
   var district=GameObject.Find("RC18 World Expansion");
   var street=GameObject.Find("RC03 Amazon village");
   var original=GameObject.Find("RC081 Natural terrain")?.GetComponent<MeshCollider>();
   if(!district||!street||!original||!district.transform.Find("Northern district terrain")||
      !GameObject.Find("RC117 Deep Amazon/RC1172 Natural terrain/Western sculpted terrain"))return null;
   var area=Node(root,"Ramal do norte",Vector3.zero);
   var grove=new Grove(this,area,original,district.transform,street.transform);
   var extra=Resources.Load<District172>("Colares/Distrito172");
   if(extra)extra.Dress(district.transform,leaf);
   for(int i=0;i<sites.Length;i++)Replace(sites[i],i,stock);
   foreach(Transform item in root){
    switch(item.name){
     case "Forest tree":case "Main trail":case "Warehouse trail":case "Northern extension terrain":
      item.gameObject.SetActive(false);break;
    }
   }
   // RC156 added free-standing crowns at the tips of RC57 trees.
   var river=GameObject.Find("Ribeira 156");
   if(river)foreach(Transform part in river.transform)
    if(part.position.z>200&&Mathf.Abs(part.position.x)<55&&
       (part.name=="Copa de várzea"||part.name=="Bifurcação"))part.gameObject.SetActive(false);
   var old=GameObject.Find("RC1163 Northern understory");
   if(old)foreach(Transform cluster in old.transform)
    if(cluster.position.z>=199&&cluster.name=="Tropical cluster")cluster.gameObject.SetActive(false);
   return grove;
  }
  // Routes measured on the original 110 x 80 m extension. All terrain and planting
  // decisions use the same centre lines as the swept-capsule checks in the Editor.
  public static readonly Vector2[][] Paths={
   new Vector2[]{new(-5.7f,183),new(-5.6f,189.7f),new(-2,194.1f),new(.2f,200),new(-.8f,206.1f),
    new(0,211.3f),new(2.06f,219),new(-1.05f,228),new(.56f,236.7f),new(-1.4f,244),new(.6f,251.5f),
    new(-.8f,261.6f),new(.21f,269),new(-1,275)},
   new Vector2[]{new(0,211.3f),new(7.4f,209.1f),new(14,211.6f),new(19.4f,211.5f),new(22,212.5f),new(22,217)},
   new Vector2[]{new(.56f,236.7f),new(-7,238),new(-15.3f,235.7f),new(-21,234.66f),new(-26,235.2f),new(-26,239.5f)},
   new Vector2[]{new(.6f,251.5f),new(7,254.7f),new(13,253.6f),new(19,256.64f),new(24,257.4f),new(24,262)}
  };
  public static float Trail(float x,float z){
   float d=z<200?DistrictDistance(x,z):1e6f;
   return z<180?d:Mathf.Min(d,DistanceTo(Paths,x,z));
  }
  static float DistanceTo(Vector2[][] routes,float x,float z){
   float min=1e6f;
   var at=new Vector2(x,z);
   foreach(var route in routes){
    for(int i=1;i<route.Length;i++){
     Vector2 delta=route[i]-route[i-1],rel=at-route[i-1];
     var t=Mathf.Clamp01(Vector2.Dot(rel,delta)/delta.sqrMagnitude);
     min=Mathf.Min(min,(rel-t*delta).sqrMagnitude);
    }
   }
   return Mathf.Sqrt(min);
  }
  static float Yard(float x,float z){
   float best=60;
   for(int i=0;i<Centers.Length;i++){
    var c=Centers[i];
    float dx=Mathf.Abs(x-c.x)-(i==1?6.1f:4.75f);
    float dz=Mathf.Abs(z-c.z+1.14f)-(i==1?6.9f:5.3f);
    best=Mathf.Min(best,Mathf.Max(dx,dz));
   }
   return best;
  }
  static float Noise(float x,float z,float f)=>Mathf.PerlinNoise(78+x*f,52+z*f);
  static float Blend(float min,float max,float value)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(min,max,value));
  static float Height(float x,float z,float road,float yard){
   float verge=Blend(.45f,4.6f,road);
   float rise=Noise(x,z,.059f)*.73f+Noise(x,z,.192f)*.16f-.165f;
   float rim=Blend(47,56,Mathf.Abs(x))+Blend(269,281,z);
   float roll=(.23f+rise)*verge+.034f*Mathf.Sin(z*.63f+x*.48f)+.024f*Noise(x,z,.6f);
   float result=.008f+Blend(0,4, yard)*(roll+.36f*rim*verge);
   float baseY=z<200?DistrictLevel(x,z,road):.014f;
   baseY=Mathf.Lerp(baseY,.014f,Blend(192,200,z));
   return Mathf.Lerp(baseY,result,Blend(200,207,z))-
    .95f*Blend(55,63,Mathf.Abs(x))-1.23f*Blend(280,287,z);
  }
  static Mesh Contour(MeshCollider original){
   // One indexed height field. The painted path and wet hollows share the walkable surface.
   const int nx=253,nz=395;
   var rim=Seam(original,false,nx);
   var points=new Vector3[nx*nz];var colors=new Color32[points.Length];
   var tris=new int[(nx-1)*(nz-1)*6];int slot=0;
   for(int j=0;j<nz;j++)for(int i=0;i<nx;i++){
    int n=i+j*nx;
    float x=(i-126)*.5f,z=90+j*.5f;
    float road=Trail(x,z),yard=Yard(x,z);
    float width=1.08f+.71f*Noise(x,z,.22f);
    if(z<175&&Mathf.Abs(x)<2.9f)width+=.529f;
    if(z>=166&&z<194)width+=.233f;
    float path=Blend(width+.49f,width-.35f,road);
    float wet=Blend(.581f,.715f,Noise(x,z,.39f))*
      Blend(.075f,.35f,road)*path*Blend(.5f,2.15f,yard);
    float h=Height(x,z,road,yard)-wet*.023f;
    if(z<97)h=Mathf.Lerp(rim[i],h,Blend(90,97,z));
    points[n]=new(x,h,z);
    var moss=Color.Lerp(new Color(.182f,.182f,.085f),new Color(.357f,.423f,.181f),Noise(x,z,.311f));
    float cleared=Mathf.Max(1-Blend(-.1f,1.97f,yard),path*.92f);
    if(z<171&&Mathf.Abs(x)<23)cleared=Mathf.Max(cleared,.59f-.37f*Noise(x,z,.143f));
    var soil=Color.Lerp(moss,new Color(.462f,.339f,.219f),cleared);
    soil=Color.Lerp(soil,new Color(.277f,.192f,.13f),Blend(.42f,.01f,Mathf.Abs(road-.73f))*.67f);
    soil*=.78f+.32f*Noise(x,z,.95f)+.095f*path;
    soil.a=1-wet;colors[n]=soil;
    if(i*j==0)continue;
    tris[slot++]=n-nx-1;tris[slot++]=n-1;tris[slot++]=n;
    tris[slot++]=n-nx-1;tris[slot++]=n;tris[slot++]=n-nx;
   }
   var ground=new Mesh{name="Terra firme e baixios",indexFormat=IndexFormat.UInt32};
   ground.vertices=points;ground.colors32=colors;ground.triangles=tris;
   ground.RecalculateNormals();ground.RecalculateBounds();
   return ground;
  }

  internal sealed class Grove {
   readonly Mesh floor;
   readonly Transform area;
   readonly Block[] woodland,understory,edgePlants;
   readonly List<Stem> stems=new(360);
   readonly Plane[] planes=new Plane[6];
   readonly System.Random rng=new(19771210);
   const int capacity=500;
   struct Stem {
    public Matrix4x4 matrix;
    public Vector3 point;
    public float radius;
   }
   sealed class Block {
    public readonly Mesh near,far;
    public readonly Material finish;
    public readonly List<Stem> rows=new();
    readonly Matrix4x4[] shown=new Matrix4x4[capacity],silhouettes;
    int high,low;
    public Block(Mesh close,Mesh reduced,Material surface){
     near=close;far=reduced;finish=surface;
     if(reduced)silhouettes=new Matrix4x4[capacity];
    }
    public void Cull(Plane[] frustum,Vector3 eye,float limit){
     high=low=0;
     bool tree=far;
     foreach(var row in rows){
      var diff=row.point-eye;
      float d=diff.sqrMagnitude;
      if(d>limit*limit)continue;
      float r=row.radius;
      if(!GeometryUtility.TestPlanesAABB(frustum,new Bounds(row.point+Vector3.up*r*.73f,new Vector3(2*r,2.5f*r,2*r))))continue;
      if(tree&&d>33*33)silhouettes[low++]=row.matrix;
      else shown[high++]=row.matrix;
     }
    }
    public void Draw(Camera camera){
     if(high+low==0)return;
     var settings=new RenderParams(finish){camera=camera,shadowCastingMode=far?ShadowCastingMode.On:ShadowCastingMode.Off,
      receiveShadows=true,lightProbeUsage=LightProbeUsage.Off};
     if(high>0)Graphics.RenderMeshInstanced(settings,near,0,shown,high);
     if(low>0){
      settings.shadowCastingMode=ShadowCastingMode.Off;
      Graphics.RenderMeshInstanced(settings,far,0,silhouettes,low);
     }
    }
   }
   float Dice()=> (float)rng.NextDouble();
   static Block[] Batches(Mesh[] full,Mesh[] reduced,Material mat){
    var output=new Block[full.Length];
    for(int i=0;i<full.Length;i++)output[i]=new Block(full[i],reduced==null?null:reduced[i],mat);
    return output;
   }
   void Place(Block batch,Vector3 p,Vector3 size,float radius){
    if(batch.rows.Count>=capacity)return;
    batch.rows.Add(new Stem{point=p,radius=radius,matrix=Matrix4x4.TRS(p,Quaternion.Euler(0,Dice()*360,0),size)});
   }
   // Open short views across the bends. Preserve the dark forest on either side.
   static bool Clearing(float x,float z){
    foreach(var c in Centers){
     float ahead=c.z-z;
     if(ahead>3&&ahead<14.7f&&Mathf.Abs(c.x-x)<(ahead<9?3.88f:2.64f))return true;
    }
    for(int i=1;i<Paths.Length;i++){
     Vector2 fork=Paths[i][0];
     if(Mathf.Abs(x-fork.x)<6.35f&&z>fork.y-6.97f&&z<fork.y+2.66f)return true;
    }
    return false;
   }
   static bool OpenPlot(float x,float z){
    if(Mathf.Abs(x)<24.2f||Trail(x,z)<3.7f)return true;
    foreach(var c in District172.Sites)
     if(Mathf.Abs(c.x-x)<6.34f&&Mathf.Abs(c.z-z-1.75f)<8.66f)return true;
    return false;
   }
   void Edges(Transform district,MeshCollider east){
    // Use the same batched canopy models on the low-detail trees along the east track.
    // Retain their original root, its trunk collision and the untouched forest beyond.
    var river=GameObject.Find("Ribeira 156");
    var occupied=new HashSet<Vector2Int>();
    foreach(Transform old in district){
     if(old.name!="Forest tree"||!old.gameObject.activeSelf)continue;
     var p=old.position;
     if(Mathf.Abs(p.z)>43||!east.Raycast(new Ray(p+Vector3.up*3,Vector3.down),out var hit,6))continue;
     var trunk=old.Find("Trunk");
     if(!trunk)continue;
     var box=trunk.GetComponent<BoxCollider>();
     if(!box)continue;
     float size=.782f+.231f*Dice();
     int type=Dice()>.27f?1:3;
     old.position=hit.point;
     foreach(var part in old.GetComponentsInChildren<MeshRenderer>())part.enabled=false;
     float r=(type==1?.27f:.181f)*size;
     box.size=new Vector3(2*r/trunk.lossyScale.x,box.size.y,2*r/trunk.lossyScale.z);
     occupied.Add(new(Mathf.RoundToInt(p.x),Mathf.RoundToInt(p.z)));
     Place(woodland[type],hit.point-Vector3.up*.05f,new(size,.77f+.32f*Dice(),size),9.84f);
    }
    if(river)foreach(Transform top in river.transform){
     if(top.name!="Copa de várzea"&&top.name!="Bifurcação")continue;
     if(occupied.Contains(new(Mathf.RoundToInt(top.position.x),Mathf.RoundToInt(top.position.z))))top.gameObject.SetActive(false);
    }
    for(int k=0;k<313;k++){
     float sign=k%2==0?-1:1;
     float x=sign*(24.9f+Dice()*27.2f),z=98+Dice()*91;
     if(OpenPlot(x,z))continue;
     if(k%2==0||Noise(x,z,.111f)>.433f)Tree(x,z,false);
     float y=Height(x,z,Trail(x,z),Yard(x,z));
     Place(edgePlants[k%3],new(x,y-.046f,z),Vector3.one*(.635f+.648f*Dice()),2.55f);
    }
    for(int k=0;k<246;k++){
     float x=57+Dice()*86,z=(k%2==0?-1:1)*(2.7f+Dice()*23);
     if(east.Raycast(new Ray(new Vector3(x,2,z),Vector3.down),out var hit,5))
      Place(edgePlants[k%4],hit.point-Vector3.up*.03f,Vector3.one*(.7f+.531f*Dice()),2.72f);
    }
    foreach(var route in DistrictRoutes)for(int j=1;j<route.Length;j++){
     var a=route[j-1];var segment=route[j]-a;
     for(int i=0;i<segment.magnitude*1.39f;i++){
      var p=a+segment*Dice()+Vector2.Perpendicular(segment.normalized)*(i%2==0?1:-1)*(.45f+Dice()*.87f);
      if(p.y<98||p.y>190||Mathf.Abs(p.x)<4&&p.y>175)continue;
      float y=Height(p.x,p.y,Trail(p.x,p.y),Yard(p.x,p.y));
      Place(edgePlants[4],new(p.x,y-.003f,p.y),Vector3.one*(.33f+.426f*Dice()),1.15f);
     }
    }
    Debug.Log($"RC172 bosque lateral {occupied.Count} árvores do leste com copa nova, {stems.Count} troncos sólidos no norte");
   }
   void Tree(float x,float z,bool rim){
    float road=Trail(x,z),yard=Yard(x,z);
    if(road<3.43f||yard<1.86f||z<200&&Mathf.Abs(x)<9.25f||Clearing(x,z))return;
    float biome=Noise(x,z,.106f);
    var p=new Vector3(x,Height(x,z,road,yard)-.055f,z);
    int type=Dice()<.215f?3:Dice()<.19f?2:biome>.47f?1:0;
    float breadth=.71f+.52f*Dice(),r=type==3?.174f:type==2?.485f:.287f;
    float height=.733f+Dice()*.69f;
    float gap=type==3?1.79f:2.79f+(.62f-biome)*2.37f;
    if(!rim){
     foreach(var other in stems)if((p-other.point).sqrMagnitude<gap*gap)return;
     stems.Add(new Stem{point=p,radius=r*breadth});
     var trunk=Node(area,"Tronco",p).gameObject.AddComponent<CapsuleCollider>();
     trunk.radius=r*breadth+.04f;trunk.height=3.26f;trunk.center=new(0,1.48f,0);
    }
    Place(woodland[type],p,new(breadth,height,breadth),9.4f*height);
   }
   void Clump(int type,float x,float z,float size){
    float road=Trail(x,z),yard=Yard(x,z);
    if(road<(type==4?.14f:type==2?2.35f:1.71f)||yard<.61f||z<199&&Mathf.Abs(x)<7.6f)return;
    if(Clearing(x,z)){
     if(type==2)type=1;
     size*=type==0?.37f:.73f;
    }
    float y=Height(x,z,road,yard);
    Place(understory[type],new(x,y-.024f,z),Vector3.one*size,type==2?3.84f:1.94f);
   }
   readonly List<Mesh> owned=new();
   public Grove(Parish171 kit,Transform root,MeshCollider original,Transform district,Transform street){
    area=root;floor=Contour(original);owned.Add(floor);
    var east=EastBank(original);owned.Add(east);
    edgePlants=Batches(kit.plants,null,kit.leaf);
    var terrain=Node(area,"Trilha de terra",Vector3.zero);
    Shape(terrain,floor,kit.soil).shadowCastingMode=ShadowCastingMode.Off;
    var ground=terrain.gameObject.AddComponent<MeshCollider>();
    ground.sharedMesh=floor;
    JoinRoads(district,street,area,owned,east,kit.soil,ground);
    woodland=Batches(kit.trees,kit.distant,kit.canopy);
    understory=Batches(kit.plants,null,kit.leaf);
    for(int i=0;i<810&&stems.Count<300;i++)Tree(Dice()*105-52.5f,193.2f+Dice()*81.6f,false);
    // Belt beyond the safe bounds breaks up the view across the rectangular land mesh.
    for(int i=0;i<227;i++){
     float u=54+Dice()*6.5f;
     if(i%3==0)Tree((Dice()-.5f)*119,278+Dice()*6.7f,true);
     else Tree(i%2==0?-u:u,194+Dice()*89,true);
    }
    // Clusters on the bank hide the old rectangular edge at eye level.
    for(int i=0;i<112;i++){
     float x=(Dice()-.5f)*108;
     Clump(i%4==0?2:0,x,276.65f+Dice()*2.8f,.95f+Dice()*.56f);
    }
    for(int i=0;i<790;i++){
     float x=(Dice()-.5f)*107,z=193+Dice()*84;
     int kind=i%7==1?2:Dice()>.41f?0:1;
     Clump(kind,x,z,.66f+Dice()*.82f);
     Clump(3,x+Dice()*3-1.4f,z+Dice()*2-1,.73f+Dice()*.76f);
    }
    foreach(var route in Paths)for(int j=1;j<route.Length;j++){
     var segment=route[j]-route[j-1];var across=Vector2.Perpendicular(segment.normalized);
     for(int k=0;k<segment.magnitude*2.3f;k++){
      float sign=k%2==0?-1:1;
      var p=route[j-1]+segment*Dice();
      var edge=p+across*sign*(2.16f+1.44f*Dice());
      if(p.y<190)continue;
      Clump(k%3==0?0:3,edge.x,edge.y,.63f+Dice()*.58f);
      var patch=p+across*sign*(.52f+1.24f*Dice());
      Place(understory[4],new(patch.x,Height(patch.x,patch.y,Trail(patch.x,patch.y),Yard(patch.x,patch.y)),patch.y),
       Vector3.one*(.54f+.54f*Dice()),1.32f);
     }
    }
    Edges(district,area.Find("Picada de terra").GetComponent<MeshCollider>());
    // Uneven islands of young palms, bracken and low leaves away from the clearings.
    // Use existing instanced batches. Do not change the seed of trunks or colliders.
    for(int i=0;i<164;i++){
     float x=Dice()*95-47.5f,z=198+Dice()*74;
     if(Trail(x,z)<3.9f||Yard(x,z)<2.9f||Clearing(x,z))continue;
     float radius=1.32f+Dice()*1.37f;
     Clump(2,x,z,.84f+.43f*Dice());
     for(int j=0;j<6;j++){
      float t=j*2.4f+Dice()*.5f,r=radius*(.34f+Dice()*.66f);
      Clump(j%3==0?3:j%2,x+r*Mathf.Cos(t),z+r*Mathf.Sin(t),1.44f-r*.20f);
     }
    }
    int count=0,low=0;
    foreach(var batch in woodland)count+=batch.rows.Count;
    foreach(var batch in understory)low+=batch.rows.Count;
    foreach(var batch in edgePlants)low+=batch.rows.Count;
    Debug.Log($"RC171 copas={count} troncos sólidos={stems.Count} sub-bosque={low}");
   }
   float nextCheck;
   Vector3 last,heading;
   public void Draw(Camera cam){
    if(!cam||!cam.enabled)return;
    var eye=cam.transform.position;
    if(eye.z< -114||eye.x>249||eye.x< -157)return;
    if(Time.time>=nextCheck||(eye-last).sqrMagnitude>2||Vector3.Dot(heading,cam.transform.forward)<.996f){
     nextCheck=Time.time+.095f;last=eye;heading=cam.transform.forward;
     GeometryUtility.CalculateFrustumPlanes(cam,planes);
     float limit=QualitySettings.GetQualityLevel()==0?78:103;
     foreach(var batch in woodland)batch.Cull(planes,eye,limit);
     foreach(var batch in understory)batch.Cull(planes,eye,limit*.368f);
     foreach(var batch in edgePlants)batch.Cull(planes,eye,limit*.368f);
    }
    foreach(var batch in woodland)batch.Draw(cam);
    foreach(var batch in understory)batch.Draw(cam);
    foreach(var batch in edgePlants)batch.Draw(cam);
   }
   public void Dispose(){foreach(var mesh in owned)if(mesh)Destroy(mesh);owned.Clear();}
  }
 }
}
