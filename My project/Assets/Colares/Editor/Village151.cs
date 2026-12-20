using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;
namespace Colares.EditorTools
{
 public static partial class Village151
 {
  const string Folder="Assets/Colares/Art/Comunidade/";
  static T Asset<T>(T obj,string name) where T:Object
  {
   string path=Folder+name+".asset";
   var old=AssetDatabase.LoadAssetAtPath<T>(path);
   if(old){EditorUtility.CopySerialized(obj,old);Object.DestroyImmediate(obj);return old;}
   AssetDatabase.CreateAsset(obj,path);
   return obj;
  }
  // Elliptic cross-sections from hem to neck, with individual facets along the profile.
  static Mesh Loft(string label,int n,params Vector4[] rings)
  {
   var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
   for(int j=0;j<rings.Length;j++)
   {
    Vector4 r=rings[j];
    for(int i=0;i<=n;i++)
    {
     float a=i*Mathf.PI*2/n;
     int k=v.Count;
     v.Add(new Vector3(r.y*Mathf.Sin(a),r.x,r.w+r.z*Mathf.Cos(a)));
     uv.Add(new Vector2((float)i/n,j/(rings.Length-1f)));
     if(j>0&&i>0)tri.AddRange(new[]{k-n-2,k-n-1,k,k-n-2,k,k-1});
    }
   }
   int end=(n+1)*(rings.Length-1);
   for(int i=1;i<n-1;i++)tri.AddRange(new[]{0,i+1,i,end,end+i,end+i+1});
   return Save(label,v,uv,tri);
  }
  static Mesh Save(string name,List<Vector3> v,List<Vector2> uv,List<int> tri)
  {
   var mesh=new Mesh{name=name};
   mesh.SetVertices(v);mesh.SetTriangles(tri,0);mesh.SetUVs(0,uv);
   mesh.RecalculateNormals();mesh.RecalculateBounds();
   return Asset(mesh,name);
  }
  static Transform Piece(Transform parent,string label,Mesh mesh,Material mat,Vector3 p,Vector3 scale)
  {
   var g=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
   g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=scale;
   g.GetComponent<MeshFilter>().sharedMesh=mesh;
   g.GetComponent<MeshRenderer>().sharedMaterial=mat;
   return g.transform;
  }
  static Material Mat(Transform part)=>part.GetComponent<Renderer>().sharedMaterial;
  static void Replace(Transform part,Mesh model,Material material=null)
  {
   part.GetComponent<MeshFilter>().sharedMesh=model;
   if(material)part.GetComponent<Renderer>().sharedMaterial=material;
  }
  static void Features(VillageResident10 actor)
  {
   int id=Objectives1201.ResidentIndex(actor.residentName);
   var head=actor.transform.Find("Spine/Head joint");
   var face=head.Find("Face");
   foreach(var r in head.GetComponentsInChildren<MeshRenderer>(true)){
    if(r.name=="Hair cap")continue;
    r.enabled=true;
   }
   var skin=Mat(face);
   var model=face.GetComponent<MeshFilter>().sharedMesh;
   model.uv=model.vertices.Select(v=>new Vector2(.5f+v.x*.83f,.48f+v.y*.92f)).ToArray();
   EditorUtility.SetDirty(model);
   var tex=new Texture2D(64,64,TextureFormat.RGB24,false){filterMode=FilterMode.Point};
   var rng=new System.Random(151+id);
   for(int x=0;x<64;x++)
   for(int y=0;y<64;y++){
    float u=Mathf.Abs((x-31.5f)/53),h=(y-30.5f)/59;
    float shade=.93f+.09f*(float)rng.NextDouble();
    if(Mathf.Abs(h-.075f)<.056f&&Mathf.Abs(u-.2f)<.12f)shade*=.79f;
    if((id==0||id==4||id==2)&&h<-.24f+.34f*u&&rng.NextDouble()<.44)shade*=.69f;
    if((id==0||id==5||id==1)&&(y==43||y==45)&&u<.29f)shade*=.78f;
    float blush=Mathf.Clamp01(1-6*Mathf.Abs(u-.29f)-7*Mathf.Abs(h+.09f));
    tex.SetPixel(x,y,new Color(shade,shade-.14f*blush,shade-.09f*blush));
   }
   tex.Apply();
   var complexion=new Material(skin){name="Pele "+id,mainTexture=Asset(tex,"Pele"+id)};
   complexion.SetFloat("_Smoothness",.06f);
   face.GetComponent<Renderer>().sharedMaterial=Asset(complexion,"Retrato"+id);
   foreach(Transform part in head){
    float side=Mathf.Sign(part.localPosition.x);
    if(part.name=="Eye"||part.name=="Iris"){
     bool iris=part.name=="Iris";
     part.localPosition=new Vector3(.044f*side,.022f,iris?.112f:.103f);
     part.localScale=iris?new Vector3(.018f,.017f,.011f):new Vector3(.041f,.018f,.018f);
     part.localRotation=Quaternion.Euler(0,side*21,0);
    }
    if(part.name=="Ear")part.GetComponent<Renderer>().sharedMaterial=skin;
    if(part.name=="Mouth")part.localPosition=new Vector3(0,-.073f,.106f);
   }
   foreach(Transform part in head.Find("RC23 Face")){
    float side=Mathf.Sign(part.localPosition.x);
    if(part.name=="Eyebrow"){
     part.localPosition=new Vector3(.046f*side,.043f,.102f);
     part.localRotation=Quaternion.Euler(0,side*22,side*(id%2==0?9:-8));
     part.localScale=new Vector3(.055f,id%2==0?.014f:.009f,.012f);
    }else if(part.name=="Upper eyelid"){
     part.localPosition=new Vector3(.044f*side,.031f,.108f);
     part.localRotation=Quaternion.Euler(0,side*19,0);
     part.GetComponent<Renderer>().sharedMaterial=skin;
    }
   }
   var details=face.Find("RC1261 Details");
   if(details&&details.Find("Moustache")){
    var m=details.Find("Moustache");
    m.localPosition=new Vector3(0,-.167f,.465f);m.localScale=new Vector3(.38f,.066f,.065f);
   }
  }
  public static void Refine()
  {
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var cast=Object.FindObjectsByType<VillageResident10>();
   foreach(var actor in cast)Features(actor);
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Portrait(cast,"depois");
   Reconstruction150.Audit();
  }
  static void Dress(VillageResident10 person)
  {
   int id=Objectives1201.ResidentIndex(person.residentName);
   bool skirt=id==1||id==3||id==5;
   var spine=person.transform.Find("Spine");
   var joint=spine.Find("Head joint");
   var face=joint.Find("Face");
   var skin=Mat(spine.Find("Neck"));
   float jaw=new[]{.39f,.33f,.43f,.29f,.375f,.32f}[id];
   float cheek=new[]{.50f,.53f,.49f,.46f,.48f,.52f}[id];
   Replace(face,Loft("Rosto"+id,12,new(-.46f,.17f,.21f,.115f),new(-.33f,jaw,.365f,.073f),
    new(-.15f,cheek*.94f,.44f,.016f),new(.005f,cheek,.486f,0),new(.14f,.47f,.46f,-.008f),
    new(.32f,.46f,.47f,-.03f),new(.46f,.33f,.37f,-.036f),new(.51f,.13f,.18f,-.05f)),skin);
   var details=face.Find("RC1261 Details");
   if(details){
    foreach(Transform t in details)if(t.name=="Hair cap")t.gameObject.SetActive(false);
    if(id==0){
     details.Find("Straw brim").localScale=new Vector3(1.68f,.017f,1.57f);
     details.Find("Hat crown").localScale=new Vector3(1.01f,.136f,.98f);
     details.Find("Hat band").localScale=new Vector3(1.02f,.04f,.99f);
    }
   }
   var hair=joint.Find("Hair");
   var hairMat=details&&details.Find("Hair cap")?Mat(details.Find("Hair cap")):Mat(hair);
   hair.localPosition=Vector3.zero;hair.localScale=face.localScale;
   var cut=Loft("Cabelo"+id,12,new(-.04f,.52f,.51f,-.035f),new(.28f,.54f,.54f,-.028f),
    new(.43f,.46f,.482f,-.03f),new(id==0?.48f:.565f,.27f,.307f,-.048f),new(id==0?.50f:.59f,.08f,.12f,-.04f));
   var v=cut.vertices;
   for(int i=0;i<=12;i++){
    float front=Mathf.Clamp01((v[i].z+.075f)*3.6f);
    v[i].y=Mathf.Lerp(id==3?-.64f:skirt?-.33f:-.095f,(id==2?.175f:.253f)+v[i].x*(id%2==0?.13f:-.12f),front);
   }
   cut.vertices=v;cut.RecalculateNormals();cut.RecalculateBounds();EditorUtility.SetDirty(cut);
   Replace(hair,cut,hairMat);
   var nose=joint.Find("Nose");
   Replace(nose,Loft("Nariz"+id,6,new(-.45f,.39f,.24f,.03f),new(-.22f,.55f,.46f,.08f),
      new(.03f,.38f,.39f,.05f),new(.68f,.19f,.19f,-.14f)),skin);
   nose.localScale=new Vector3(.042f,.084f,id==0||id==4?.067f:.048f);
   foreach(Transform t in joint)
   {
    if(t.name=="Eye")t.localScale=new Vector3(.038f,.018f,.022f);
    if(t.name=="Iris")t.localScale=new Vector3(.017f,.017f,.009f);
    if(t.name=="Mouth"){t.localPosition=new Vector3(0,-.077f,.103f);t.localScale=new Vector3(.066f,.009f,.013f);}
   }
   var shirt=spine.Find("Shirt");
   float waist=skirt?.386f:id==0?.51f:.448f;
   Replace(shirt,Loft("Camisa"+id,12,new(-.515f,.46f,.48f,0),new(-.414f,.49f,.511f,0),
    new(-.32f,waist,.48f,0),new(-.225f,waist+.017f,.495f,0),new(-.167f,waist,.48f,0),
    new(.173f,.488f,.515f,0),new(.34f,.53f,.48f,0),new(.43f,.45f,.42f,0),new(.508f,.19f,.29f,0)));
   if(skirt){
    var hem=Loft("Saia"+id,14,new(-.47f,.294f,.234f,0),new(-.443f,.296f,.235f,0),
     new(-.414f,.279f,.225f,0),new(-.16f,.22f,.163f,0),new(.018f,.19f,.14f,0));
    Piece(spine,"Saia de algodão",hem,Mat(spine.Find("Waist")),Vector3.zero,Vector3.one);
   }
   foreach(Transform shoulder in spine)
   {
    if(shoulder.name!="Shoulder")continue;
    Replace(shoulder.Find("Sleeve"),Loft("Manga"+id,9,new(-.55f,.423f,.44f,0),new(-.46f,.436f,.45f,0),
      new(-.36f,.4f,.415f,0),new(.17f,.51f,.51f,0),new(.40f,.42f,.428f,0),new(.51f,.18f,.2f,0)),Mat(shirt));
    Replace(shoulder.Find("Elbow/Forearm"),Loft("Antebraco"+id,8,new(-.54f,.31f,.34f,0),
      new(-.30f,.358f,.365f,0),new(.16f,.51f,.49f,0),new(.47f,.41f,.41f,0),new(.62f,.24f,.23f,0)),skin);
   }
  }
  static Material Material(string name)=>AssetDatabase.LoadAssetAtPath<Material>(Folder+name+".mat");
  static void Gardens(Transform root)
  {
   var vertices=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
   for(int leaf=0;leaf<11;leaf++)
   {
    var rot=Quaternion.Euler(0,leaf*137.5f,0);
    for(int i=0;i<=8;i++)
    {
     float t=i/8f;
     float length=leaf<3?.72f:1.42f+.35f*Mathf.Sin(leaf*2);
     Vector3 center=rot*new Vector3(0,1.48f+t*(leaf<3?2.1f:1.2f)-t*t*(leaf<3?.6f:1.48f),length*t);
     for(int j=-1;j<=1;j++)
     {
      int k=vertices.Count;
      float width=(.008f+.235f*Mathf.Sin(Mathf.PI*t))*(i==6&&leaf%2==0&&j==1?.34f:1);
      vertices.Add(center+rot*new Vector3(width*j,-Mathf.Abs(j)*width*.52f,0));
      uv.Add(new Vector2(.5f+j*.5f,t));
      if(i>0&&j>-1)tri.AddRange(new[]{k-4,k-1,k,k-4,k,k-3,k,k-1,k-4,k-3,k,k-4});
     }
    }
   }
   var banana=Save("FolhasBananeira",vertices,uv,tri);
   var trunk=Loft("Pseudocaule",7,new(-.15f,.17f,.17f,0),new(.6f,.115f,.12f,0),new(1.56f,.09f,.09f,0));
   var leafMat=Material("Folha");
   var fiber=Mat(GameObject.Find("Casa 0/RC06 Interior/Dining table/Top").transform);
   var rng=new System.Random(151);
   int plants=0;
   foreach(int sign in new[]{-1,1})
   for(int i=0;i<85;i++){
    float x=sign*(18+(float)rng.NextDouble()*21);
    float z=-76+(float)rng.NextDouble()*262;
    if(Mathf.Abs(z+32)<4||Mathf.Abs(z)<4||Mathf.Abs(z-110)<4)continue;
    if(!Physics.Raycast(new Vector3(x,4,z),Vector3.down,out var hit,6)||hit.normal.y<.83f)continue;
    if(hit.collider.name!="Land"&&!hit.collider.name.ToLowerInvariant().Contains("terrain"))continue;
    if(Physics.CheckBox(hit.point+Vector3.up*1.65f,new Vector3(1.65f,1.49f,1.65f)))continue;
    float scale=.64f+(float)rng.NextDouble()*.62f;
    var tree=Piece(root,"Bananeira",trunk,fiber,hit.point,Vector3.one*scale);
    tree.localRotation=Quaternion.Euler(0,i*81,0);
    Piece(tree,"Folhas",banana,leafMat,Vector3.zero,Vector3.one);
    plants++;
   }
   Debug.Log("RC151 bananeiras "+plants);
  }
  static void Interiors()
  {
   var cup=Loft("Caneca",10,new(0,.036f,.036f,0),new(.095f,.047f,.047f,0),new(.10f,.051f,.051f,0),
    new(.102f,.042f,.042f,0),new(.015f,.032f,.032f,0));
   var jug=Loft("Moringa",12,new(0,.087f,.087f,0),new(.04f,.116f,.116f,0),new(.18f,.152f,.152f,0),
    new(.25f,.128f,.128f,0),new(.30f,.047f,.047f,0),new(.363f,.045f,.045f,0),
    new(.371f,.061f,.061f,0),new(.385f,.052f,.052f,0),new(.38f,.035f,.035f,0),new(.31f,.03f,.03f,0));
   var dish=Loft("Tigela",12,new(0,.058f,.058f,0),new(.026f,.109f,.109f,0),new(.083f,.143f,.143f,0),
    new(.083f,.131f,.131f,0),new(.026f,.067f,.067f,0));
   var clay=Material("Barro");var enamel=Material("Algodão");var blue=Material("Anil");
   int placed=0;
   var documents=Object.FindAnyObjectByType<Investigation11>();
   for(int i=0;i<13;i++){
    var top=GameObject.Find("Casa "+i+"/RC06 Interior/Dining table/Top");
    if(!top)continue;
    var surface=top.GetComponent<Renderer>().bounds;
    var home=top.transform.parent.parent;
    var nearby=home.GetComponentsInChildren<Renderer>();
    for(int j=0;j<4;j++){
     var pos=surface.center+new Vector3((j%2==0?-1:1)*Mathf.Max(0,surface.extents.x-.21f),surface.extents.y,(j<2?-1:1)*Mathf.Max(0,surface.extents.z-.2f));
     if(Enumerable.Range(0,16).Any(k=>Vector3.Distance(documents.Item(k).position,pos)<.49f))continue;
     var probe=new Bounds(pos+Vector3.up*.19f,new Vector3(.32f,.36f,.32f));
     if(nearby.Any(t=>t.enabled&&t.bounds.Intersects(probe)))continue;
     int style=(i+j)%4;
     Piece(home,style==0?"Moringa":style==1?"Tigela":"Copo",style==0?jug:style==1?dish:cup,
       style==0?clay:style==1?blue:enamel,home.InverseTransformPoint(pos),Vector3.one);
     placed++;
    }
   }
   Debug.Log("RC151 louça e moringas "+placed);
  }
  internal static void Portrait(VillageResident10[] residents,string label)
  {
   var cam=new GameObject("Inspeção").AddComponent<Camera>();
   var lamp=new GameObject("Luz de prova").AddComponent<Light>();
   lamp.type=LightType.Point;lamp.range=6;lamp.intensity=2.25f;
   cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.12f,.18f,.18f);
   cam.fieldOfView=34;
   var target=RenderTexture.GetTemporary(360,382,24);
   var sheet=new Texture2D(1080,764,TextureFormat.RGB24,false);
   var old=RenderTexture.active;
   bool fog=RenderSettings.fog;
   try{
    RenderSettings.fog=false;cam.targetTexture=target;
    foreach(var actor in residents){
     int id=Objectives1201.ResidentIndex(actor.residentName);
     if(id<0||id>=6)continue;
     var p=actor.transform;var origin=p.position;var q=p.rotation;
     try{
      p.position=Vector3.up*400;p.rotation=Quaternion.Euler(0,15,0);
      var look=p.Find("Spine/Head joint").position-Vector3.up*.164f;
      cam.transform.position=look+new Vector3(0,.03f,1.38f);cam.transform.LookAt(look);
      lamp.transform.position=look+new Vector3(.71f,.69f,1.25f);
      cam.Render();cam.Render();RenderTexture.active=target;
      sheet.ReadPixels(new Rect(0,0,360,382),id%3*360,(1-id/3)*382);sheet.Apply();
     }finally{p.SetPositionAndRotation(origin,q);}
    }
    File.WriteAllBytes((label.StartsWith("island-")?label.Substring(7)+"moradores":label.StartsWith("155-")?"QA/RC155-moradores-"+label.Substring(4):"QA/RC151-"+label)+".png",sheet.EncodeToPNG());
   }finally{
    RenderSettings.fog=fog;cam.targetTexture=null;RenderTexture.active=old;
    RenderTexture.ReleaseTemporary(target);Object.DestroyImmediate(sheet);
    Object.DestroyImmediate(cam.gameObject);Object.DestroyImmediate(lamp.gameObject);
   }
  }
  public static void Foliage()
  {
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var shader=Shader.Find("Colares/Folhagem151");
   if(!shader||!shader.isSupported)throw new InvalidDataException("Folhagem");
   var material=Asset(new Material(shader){name="Bananeira",enableInstancing=true},"Bananeira");
   var leaves=GameObject.Find("Vida ribeirinha 151").GetComponentsInChildren<MeshRenderer>()
     .Where(r=>r.name=="Folhas").ToArray();
   if(leaves.Length==0)throw new InvalidDataException("Bananeiras");
   foreach(var r in leaves)r.sharedMaterial=material;
   // The windowed sky already draws the moon at the reflection vector.
   var old=GameObject.Find("Moon disc");
   if(old)old.GetComponent<Renderer>().enabled=false;
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  // Cross sections with softly squared corners for carved wood and sewn cloth.
  static Mesh Tailor(string name,params Vector4[] rings)
  {
   var m=Loft(name,16,rings);
   var v=m.vertices;
   for(int i=0;i<v.Length;i++){
    Vector4 r=rings[i/17];
    float angle=i%17*Mathf.PI/8;
    float Round(float f)=>Mathf.Sign(f)*Mathf.Pow(Mathf.Abs(f),.38f);
    v[i].x=r.y*Round(Mathf.Sin(angle));
    v[i].z=r.w+r.z*Round(Mathf.Cos(angle));
   }
   m.vertices=v;m.RecalculateNormals();m.RecalculateBounds();EditorUtility.SetDirty(m);
   return m;
  }
  static void Wardrobe(VillageResident10 actor,Mesh collar,Mesh cuff,Mesh pocket,Mesh curl,Mesh pleats)
  {
   int id=Objectives1201.ResidentIndex(actor.residentName);
   var spine=actor.transform.Find("Spine");
   var joint=spine.Find("Head joint");
   var hair=joint.Find("Hair");
   var face=joint.Find("Face");
   var clothing=spine.Find("RC23 Clothing");
   bool apron=id==1||id==5;
   if(joint.Find("Têmpora"))return;
   var original=face.GetComponent<MeshFilter>().sharedMesh;
   var profile=Object.Instantiate(original);
   profile.name="Perfil"+id;
   var vertices=profile.vertices;
   for(int i=0;i<vertices.Length;i++){
    var v=vertices[i];
    float chin=Mathf.InverseLerp(-.16f,-.46f,v.y);
    float brow=Mathf.Clamp01(1-Mathf.Abs(v.y-.14f)*9);
    v.y+=chin*(apron?.075f:.032f);
    v.x*=1+chin*(id==2?.36f:.22f);
    v.z+=chin*.047f+brow*Mathf.Max(0,v.z)*(id%2==0?.051f:.025f);
    vertices[i]=v;
   }
   profile.vertices=vertices;profile.RecalculateBounds();profile.RecalculateNormals();
   Replace(face,Asset(profile,profile.name));
   var cloth=Mat(spine.Find("Shirt"));
   foreach(int sign in new[]{-1,1}){
    var lapel=clothing.Find(sign<0?"Collar L":"Collar R");
    Replace(lapel,collar);
    lapel.localPosition=new Vector3(sign*.059f,.452f,.111f);
    lapel.localRotation=Quaternion.Euler(-17,sign*14,-sign*19);
    lapel.localScale=new Vector3(.094f,.117f,.023f);
    var lockPart=Piece(joint,"Têmpora",curl,Mat(hair),new Vector3(sign*.099f,.042f,.041f),
     new Vector3(.037f,apron?.115f:id==3?.17f:.081f,.054f));
    lockPart.localRotation=Quaternion.Euler(14,sign*13,sign*12);
    if(apron)Piece(joint,"Brinco",curl,Material("Barro"),new Vector3(sign*.116f,-.04f,.021f),new Vector3(.015f,.03f,.018f));
   }
   if(apron||id==3){
    int count=id==3?5:1;
    for(int i=0;i<count;i++)
     Piece(joint,"Cabelo preso",curl,Mat(hair),new Vector3(.014f*Mathf.Sin(i*2),.011f-i*.047f,-.121f),
      count==1?new Vector3(.138f,.147f,.113f):new Vector3(.081f-i*.008f,.085f,.073f));
   }
   if(id==2||id==5||id==3){
    for(int i=-2;i<=2;i++){
     var wave=Piece(joint,"Franja",curl,Mat(hair),new Vector3(i*.034f,.088f+.006f*i,.094f-i*i*.006f),new Vector3(.052f,.062f,.044f));
     wave.localRotation=Quaternion.Euler(-15,17*i,id==5?32:-34);
    }
   }
   var pouch=clothing.Find("Pocket");
   if(pouch){Replace(pouch,pocket,cloth);pouch.localRotation=Quaternion.Euler(0,16,0);}
   var bib=spine.Find("Traje/Peitilho");
   if(bib){Replace(bib,pleats);Replace(spine.Find("Traje/Avental"),pleats);}
   foreach(Transform shoulder in spine){
    if(shoulder.name!="Shoulder")continue;
    shoulder.localPosition=new Vector3(Mathf.Sign(shoulder.localPosition.x)*.216f,.436f,0);
    Piece(shoulder,"Bainha",cuff,Mat(clothing.Find("Collar L")),new Vector3(0,-.246f,0),new Vector3(.148f,.033f,.162f));
    var hand=shoulder.Find("Elbow/Hand");
    if(hand)Replace(hand,pocket);
   }
  }
  static void RoomView(Transform room,string label){
   var cam=new GameObject("Enquadramento").AddComponent<Camera>();
   var lamp=new GameObject("Luz de prova").AddComponent<Light>();
   var rt=RenderTexture.GetTemporary(1000,550,24);
   var frame=new Texture2D(1000,550,TextureFormat.RGB24,false);
   var old=RenderTexture.active;
   try{
    lamp.type=LightType.Point;lamp.range=6;lamp.intensity=3;
    lamp.transform.position=room.TransformPoint(0,1.94f,-.87f);
    cam.nearClipPlane=.04f;cam.fieldOfView=60;cam.targetTexture=rt;
    cam.transform.position=room.TransformPoint(-.42f,1.78f,2.36f);
    cam.transform.LookAt(room.TransformPoint(0,.87f,-1.03f));
    cam.Render();cam.Render();RenderTexture.active=rt;
    frame.ReadPixels(new Rect(0,0,1000,550),0,0);frame.Apply();
    File.WriteAllBytes("QA/RC153-sala-"+label+".png",frame.EncodeToPNG());
   }finally{
    cam.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
    Object.DestroyImmediate(cam.gameObject);Object.DestroyImmediate(lamp.gameObject);Object.DestroyImmediate(frame);
   }
  }
  public static void Atmosphere(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var cast=Object.FindObjectsByType<VillageResident10>();
   var room=GameObject.Find("Casa 0/RC06 Interior").transform;
   if(!room.Find("RC83 Period interiors/Upholstered bench/Encosto")){
    Portrait(cast,"153-antes");RoomView(room,"antes");
   }
   var cushion=Tailor("Almofada",new(-.5f,.46f,.44f,0),new(-.32f,.5f,.5f,0),new(.25f,.5f,.5f,0),new(.47f,.45f,.43f,0),new(.52f,.24f,.24f,0));
   var rim=Tailor("Vivo",new(-.5f,.49f,.49f,0),new(0,.5f,.5f,0),new(.5f,.49f,.49f,0));
   var screen=Tailor("Cinescopio",new(-.5f,.4f,.39f,0),new(-.15f,.5f,.5f,0),new(.1f,.49f,.49f,0),new(.42f,.42f,.4f,0),new(.54f,.24f,.22f,0));
   var collar=Tailor("Gola",new(-.5f,.035f,.24f,0),new(.15f,.5f,.5f,0),new(.5f,.39f,.38f,-.27f));
   var cuff=Loft("Punho",10,new(-.5f,.48f,.48f,0),new(0,.51f,.51f,0),new(.5f,.5f,.5f,0));
   var pocket=Tailor("Bolso",new(-.49f,.22f,.34f,0),new(-.28f,.49f,.49f,0),new(.33f,.47f,.46f,0),new(.36f,.51f,.56f,0),new(.5f,.5f,.52f,0));
   var curl=Loft("Mecha",9,new(-.5f,.11f,.17f,.18f),new(-.21f,.46f,.43f,.06f),new(.12f,.51f,.52f,0),new(.4f,.34f,.31f,-.09f),new(.5f,.1f,.11f,-.11f));
   var pleats=Tailor("Avental",new(-.49f,.54f,.51f,.2f),new(-.44f,.545f,.53f,.2f),new(.25f,.46f,.47f,0),new(.5f,.39f,.48f,0));
   foreach(var actor in cast)Wardrobe(actor,collar,cuff,pocket,curl,pleats);
   var glass=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Vidro",color=new Color(.26f,.48f,.48f,.145f),renderQueue=3000};
   glass.SetFloat("_Surface",1);glass.SetFloat("_ZWrite",0);glass.SetFloat("_Cull",0);
   glass.SetFloat("_SrcBlend",5);glass.SetFloat("_DstBlend",10);glass.SetFloat("_Smoothness",.47f);
   glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");glass.SetOverrideTag("RenderType","Transparent");
   glass=Asset(glass,"Vidro");
   var news=Enumerable.Range(1,3).Select(i=>Resources.Load<AudioClip>("Colares/Radio/boletim_0"+i)).ToArray();
   var hiss=Resources.Load<AudioClip>("Colares/Radio/estatica");
   if(!hiss||news.Any(c=>!c))throw new InvalidDataException("Áudio de rádio");
   if(!Object.FindAnyObjectByType<RadioInteraction29>())new GameObject("Radio interaction").AddComponent<RadioInteraction29>();
   int houses=0,tvs=0,panes=0;
   foreach(Transform house in GameObject.Find("Village homes").transform){
    var interior=house.Find("RC06 Interior");if(!interior)continue;
    houses++;
    Interior98.Align(interior);
    foreach(Transform pane in house)if(pane.name=="Window glass"){
     panes++;
     var renderer=pane.GetComponent<Renderer>();renderer.sharedMaterial=glass;
     renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    var receiver=interior.Find("Period radio");
    var radio=receiver.GetComponent<RadioBroadcast29>();if(!radio)radio=receiver.gameObject.AddComponent<RadioBroadcast29>();
    radio.broadcasts=news;radio.staticNoise=hiss;
    var seat=interior.Find("RC83 Period interiors/Upholstered bench");
    var pad=seat.Find("Cushion");var fabric=Mat(pad);var wood=Mat(seat.Find("Back"));
    Replace(pad,cushion);pad.localScale=new Vector3(1.09f,.115f,.404f);
    if(!seat.Find("Encosto")){
     Piece(seat,"Encosto",cushion,fabric,new Vector3(0,.782f,.107f),new Vector3(1.065f,.109f,.4f)).localRotation=Quaternion.Euler(-81,0,0);
     Piece(seat,"Debrum",rim,Material("Algodão"),new Vector3(0,.539f,0),new Vector3(1.101f,.012f,.415f));
     foreach(int side in new[]{-1,1}){
      Piece(seat,"Apoio",rim,wood,new Vector3(.55f*side,.701f,-.012f),new Vector3(.085f,.055f,.456f));
      Piece(seat,"Montante",cuff,wood,new Vector3(.55f*side,.577f,-.153f),new Vector3(.053f,.216f,.054f));
     }
    }
    var tv=interior.Find("RC98 Period details/Vintage CRT television");
    if(!tv)continue;
    tvs++;
    Vector3 dir=(seat.position-tv.position).normalized;
    if(Vector3.Dot(-tv.forward,dir)<.999f||Vector3.Dot(seat.forward,dir)<.999f)throw new InvalidDataException(house.name);
    var tube=tv.Find("Rounded screen");
    Replace(tube,screen);tube.localScale=new Vector3(.433f,.094f,.345f);tube.localRotation=Quaternion.Euler(-90,0,0);
    if(!tv.Find("Moldura")){
     Piece(tv,"Moldura",rim,wood,new Vector3(-.07f,1.03f,-.219f),new Vector3(.49f,.045f,.401f)).localRotation=tube.localRotation;
     for(int i=0;i<5;i++)Piece(tv,"Grelha",rim,wood,new Vector3(.235f,.833f+i*.018f,-.218f),new Vector3(.099f,.009f,.014f));
    }
   }
   Debug.Log($"RC153 casas={houses} janelas={panes} rádios={Object.FindObjectsByType<RadioBroadcast29>().Length} televisões={tvs} elenco={cast.Length}");
   if(houses!=13||tvs!=7||panes!=26||cast.Length!=6)throw new InvalidDataException("Contagem da vila");
   Portrait(cast,"153-depois");RoomView(room,"depois");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  // Build continuous low-poly rods and hoops in one draw per wood or fibre group.
  static Mesh Weave(string label,Action<Action<Vector3,Vector3,float>> draw){
   var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
   void Reed(Vector3 a,Vector3 b,float radius){
    var tangent=(b-a).normalized;
    var right=Vector3.Cross(tangent,Mathf.Abs(tangent.y)>.9f?Vector3.right:Vector3.up).normalized;
    var up=Vector3.Cross(tangent,right);
    for(int j=0;j<=5;j++){
     float angle=j*Mathf.PI*.4f;
     var rim=radius*(Mathf.Cos(angle)*right+Mathf.Sin(angle)*up);
     int k=v.Count;v.Add(a+rim);v.Add(b+rim);
     uv.Add(new Vector2(j*.2f,0));uv.Add(new Vector2(j*.2f,(b-a).magnitude*3));
     if(j>0)tris.AddRange(new[]{k-2,k,k-1,k,k+1,k-1});
    }
   }
   draw(Reed);
   return Save(label,v,uv,tris);
  }
  static Mesh EstuaryLeaves(){
   var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
   for(int leaf=0;leaf<23;leaf++){
    var turn=Quaternion.Euler(0,leaf*137.5f,0);
    for(int j=0;j<=6;j++){
     float t=j/6f,spread=.28f+leaf%7*.106f;
     float height=(1.52f-.032f*leaf)*t-spread*t*t*.83f;
     var p=turn*new Vector3(Mathf.Sin(t*4+leaf)*.05f,height,spread*t);
     for(int side=-1;side<=1;side++){
      float width=(.004f+.092f*Mathf.Sin(t*Mathf.PI))*(leaf%3==0?1.6f:.78f);
      int k=v.Count;
      v.Add(p+turn*new Vector3(side*width,-Mathf.Abs(side)*width*.62f,0));
      uv.Add(new Vector2(.5f+.5f*side,t));
      if(j>0&&side>-1)tris.AddRange(new[]{k-4,k-1,k,k-4,k,k-3,k,k-1,k-4,k-3,k,k-4});
     }
    }
   }
   return Save("Aruma154",v,uv,tris);
  }
  static void Survey154(string label){
   var view=new GameObject("Inspeção do rio").AddComponent<Camera>();
   var light=new GameObject("Inspeção da malha").AddComponent<Light>();
   var old=RenderTexture.active;var target=RenderTexture.GetTemporary(1000,580,24);
   var frame=new Texture2D(1000,580,TextureFormat.RGB24,false);
   bool fog=RenderSettings.fog;
   try{
    view.targetTexture=target;view.nearClipPlane=.03f;view.fieldOfView=54;
    light.type=LightType.Point;light.range=9;light.intensity=6;
    RenderSettings.fog=false;
    void Shot(string name,Transform root,Vector3 eye,Vector3 aim){
     view.transform.position=root.TransformPoint(eye);
     view.transform.LookAt(root.TransformPoint(aim));
     light.transform.position=root.TransformPoint(Vector3.Lerp(eye,aim,.45f)+Vector3.up*.86f);
     view.Render();view.Render();RenderTexture.active=target;
     frame.ReadPixels(new Rect(0,0,1000,580),0,0);frame.Apply();
     File.WriteAllBytes("QA/RC154-"+name+"-"+label+".png",frame.EncodeToPNG());
    }
    var group=GameObject.Find("RC07 Waterfront").transform;
    var boats=group.Cast<Transform>().Where(t=>t.name.StartsWith("Fishing canoe ")).ToArray();
    var cuts=new Matrix4x4[8];
    for(int i=0;i<boats.Length;i++)cuts[i]=boats[i].worldToLocalMatrix;
    Shader.SetGlobalMatrixArray("_WorldToCanoe",cuts);Shader.SetGlobalFloat("_CanoeCutCount",boats.Length);
    Shot("canoa",group.Find("Fishing canoe 2"),new Vector3(-2.74f,2.32f,-.84f),new Vector3(0,.02f,0));
    Shot("casa",GameObject.Find("Casa 1/RC06 Interior").transform,new Vector3(.12f,1.72f,-2.47f),new Vector3(-.07f,.75f,1.79f));
   }finally{
    RenderSettings.fog=fog;view.targetTexture=null;RenderTexture.active=old;RenderTexture.ReleaseTemporary(target);
    Object.DestroyImmediate(frame);Object.DestroyImmediate(view.gameObject);Object.DestroyImmediate(light.gameObject);
   }
  }
  public static void LivingWorld(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(GameObject.Find("Arumãs da margem"))throw new InvalidOperationException("Cena já atualizada");
   Survey154("antes");
   var wood=Mat(GameObject.Find("Casa 0/RC06 Interior/Dining table/Top").transform);
   var cotton=Material("Algodão");var clay=Material("Barro");var blue=Material("Anil");
   var seating=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Almofada.asset");
   var box=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Vivo.asset");
   var woodwork=Weave("Cavername154",rod=>{
    for(int side=-1;side<=1;side+=2){
     Vector3 Rail(float t)=>new Vector3(side*.662f*Mathf.Pow(Mathf.Max(.025f,Mathf.Cos(t*1.570796f)),.65f),.015f+.24f*Mathf.Pow(Mathf.Abs(t),3),2.7f*t);
     for(int j=-16;j<16;j++)rod(Rail(j/16f),Rail((j+1)/16f),.041f);
    }
    for(int j=-4;j<=4;j++){
     float t=j*.19f;
     float width=.612f*Mathf.Pow(Mathf.Cos(t*1.570796f),.65f);
     Vector3 Rib(float a)=>new Vector3(width*Mathf.Cos(a),.24f*Mathf.Pow(Mathf.Abs(t),3)-.35f*Mathf.Sin(a),t*2.7f);
     for(int n=0;n<10;n++)rod(Rib(n*Mathf.PI/10),Rib((n+1)*Mathf.PI/10),.025f);
    }
   });
   var basket=Weave("Matapi154",rod=>{
    Vector3 Ring(int j,int k){
     float a=k*Mathf.PI/10;
     float r=j==0?.085f:j==6?.118f:.162f;
     return new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),j*.08f-.24f);
    }
    for(int k=0;k<20;k++){
     for(int j=0;j<6;j++)rod(Ring(j,k),Ring(j+1,k),.009f);
     foreach(int j in new[]{0,1,3,5,6})rod(Ring(j,k),Ring(j,k+1),.012f);
     rod(Ring(6,k),new Vector3(0,0,.075f)+(Ring(6,k)-Vector3.forward*.24f)*.24f,.006f);
    }
   });
   var basin=Loft("Balde154",14,new(0,.088f,.088f,0),new(.215f,.124f,.124f,0),new(.219f,.13f,.13f,0),new(.232f,.13f,.13f,0),new(.232f,.112f,.112f,0),new(.022f,.08f,.08f,0));
   var blade=Tailor("Pa154",new(-.54f,.095f,.22f,0),new(-.23f,.22f,.39f,0),new(.15f,.47f,.51f,0),new(.44f,.5f,.44f,0),new(.5f,.42f,.32f,0));
   int fleet=0;
   foreach(Transform boat in GameObject.Find("RC07 Waterfront").transform){
    if(!boat.name.StartsWith("Fishing canoe "))continue;
    Piece(boat,"Cavernas e bordas",woodwork,wood,Vector3.zero,Vector3.one);
    Piece(boat,"Matapi de tala",basket,clay,new Vector3(-.02f,-.032f,1.64f),Vector3.one);
    var bucket=boat.Find("Canoe equipment "+boat.name.Substring("Fishing canoe ".Length)+"/Metal bucket");
    if(!bucket)bucket=boat.GetComponentsInChildren<Transform>().First(t=>t.name=="Metal bucket");
    Replace(bucket,basin);bucket.localScale=Vector3.one;bucket.localPosition=new Vector3(.22f,-.223f,.44f);
    var paddle=boat.Find("Pá do remo");
    Replace(paddle,blade);paddle.localScale=new Vector3(.202f,.64f,.053f);
    paddle.localRotation=Quaternion.Euler(0,16,0)*Quaternion.Euler(90,0,0);
    foreach(Transform bench in boat)if(bench.name=="Bench")Replace(bench,box);
    fleet++;
   }
   var patch=new GameObject("Arumãs da margem").transform;
   var leaves=EstuaryLeaves();
   var green=Material("Folha");
   int plants=0;
   for(int j=0;j<98;j++){
    float z=-79+j*1.65f;
    if(Mathf.Abs(z+32)<5)continue;
    float x=-52.4f+Mathf.Sin(j*2.14f)*1.6f;
    if(!Physics.Raycast(new Vector3(x,3,z),Vector3.down,out var ground,3.5f,~0,QueryTriggerInteraction.Ignore)||ground.point.y>.21f)continue;
    var tuft=Piece(patch,"Arumã",leaves,green,ground.point-Vector3.up*.06f,Vector3.one*(.61f+.57f*Mathf.PerlinNoise(j*.42f,7)));
    tuft.localRotation=Quaternion.Euler(0,j*143f,0);plants++;
   }
   var pot=Loft("Panela154",12,new(0,.102f,.102f,0),new(.034f,.135f,.135f,0),new(.136f,.137f,.137f,0),new(.145f,.148f,.148f,0),new(.168f,.126f,.126f,0),new(.19f,.041f,.041f,0),new(.226f,.028f,.028f,0));
   var rack=Weave("Ripado154",rod=>{
    for(int i=-3;i<=3;i++)rod(new Vector3(.059f*i,-.2f,0),new Vector3(.059f*i,.194f,0),.016f);
    for(int i=-1;i<=1;i+=2)rod(new Vector3(-.213f,.184f*i,0),new Vector3(.213f,.184f*i,0),.031f);
   });
     var edge=Weave("Franja154",rod=>{
      for(int side=-1;side<=1;side+=2)
      for(int p=1;p<24;p++){
       float t=p/24f,w=Mathf.Sin(t*Mathf.PI);
       var a=new Vector3(side*.48f*w,1.55f-.6f*w,(t-.5f)*3.8f);
       rod(a,a+new Vector3(.017f*side,-.126f*w,.03f),.009f);
      }
     });
   int rooms=0;
   foreach(Transform house in GameObject.Find("Village homes").transform){
    var home=house.Find("RC06 Interior");
    if(!home)continue;
    int i=rooms;
    Interior98.Align(home);
    var chair=home.Find("Wooden chair");
    var back=chair.Find("Backrest");Replace(back,rack);back.localScale=Vector3.one;
    Replace(chair.Find("Seat"),seating);
    var bed=home.Find("Single bed");
    Replace(bed.Find("Pillow"),seating,cotton);Replace(bed.Find("Mattress"),seating);
    var textile=i%3==0?blue:i%3==1?clay:Mat(home.Find("RC83 Period interiors/Upholstered bench/Cushion"));
    Piece(bed,"Colcha dobrada",seating,textile,new Vector3(0,.546f,-.62f),new Vector3(1.014f,.066f,.54f));
    var bench=home.Find("RC83 Period interiors/Upholstered bench");
    Piece(bench,"Almofada de retalhos",seating,textile,new Vector3(i%2==0?.34f:-.34f,.73f,-.047f),new Vector3(.32f,.112f,.303f)).localRotation=Quaternion.Euler(-71,0,i%2==0?9:-8);
    var stove=home.Find("RC1185 Period furnishings/Period enamel stove");
    Replace(stove.Find("Enamel cabinet"),box);
    Piece(stove,"Panela tampada",pot,i%2==0?blue:clay,new Vector3(i%2==0?.17f:-.17f,.895f,i%3==0?.14f:-.14f),Vector3.one);
    var tv=home.Find("RC98 Period details/Vintage CRT television");
    if(tv){
     Replace(tv.Find("CRT cabinet"),box);
     foreach(Transform knob in tv)if(knob.name=="Tuning knob"){
      Replace(knob,box);knob.localScale=new Vector3(.062f,.043f,.062f);knob.localRotation=Quaternion.Euler(90,0,0);
     }
    }
    var net=home.Find("RC98 Period details/Cotton hammock");
    if(net){
     Piece(net,"Franja de algodão",edge,cotton,Vector3.zero,Vector3.one);
    }
    rooms++;
   }
   Debug.Log($"RC154 frota={fleet} casas={rooms} vegetação={plants}");
   if(fleet!=3||rooms!=13||plants<12)throw new InvalidDataException("Margens");
   AssetDatabase.SaveAssets();Survey154("depois");
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Reconstruction150.Audit();
  }
  static Material Fabric154(string name,Color baseTone,Color stripe){
   var tex=new Texture2D(64,64,TextureFormat.RGB24,false){name=name,filterMode=FilterMode.Point};
   var rng=new System.Random(154);
   for(int y=0;y<64;y++)for(int x=0;x<64;x++){
    int line=x%16;
    float band=line==0||line==5?.92f:line<5?.45f:.04f;
    float cross=y%16==1||y%16==2?.48f:0;
    var color=Color.Lerp(baseTone,stripe,Mathf.Max(band,cross));
    tex.SetPixel(x,y,color*(.85f+(float)rng.NextDouble()*.13f+((x+y)%2)*.065f));
   }
   tex.Apply();
   var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,mainTexture=Asset(tex,name+"Fios")};
   mat.SetFloat("_Smoothness",.08f);
   return Asset(mat,name);
  }
  public static void Finish154(){
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   if(!GameObject.Find("Arumãs da margem")||GameObject.Find("Talha da varanda"))throw new InvalidDataException("Estado da vila");
   var cast=Object.FindObjectsByType<VillageResident10>();
   Portrait(cast,"154-antes");
   var wood=Mat(GameObject.Find("Casa 0/RC06 Interior/Dining table/Top").transform);
   var red=Fabric154("Urucum154",new Color(.49f,.17f,.09f),new Color(.91f,.74f,.42f));
   var indigo=Fabric154("Indigo154",new Color(.13f,.29f,.34f),new Color(.72f,.77f,.62f));
   var straw=Fabric154("Palha154",new Color(.53f,.357f,.18f),new Color(.76f,.57f,.32f));
   var baseMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"Almofada.asset");
   var cap=Tailor("RodaProa154",new(-.21f,.015f,.035f,0),new(-.122f,.044f,.06f,0),
    new(.17f,.076f,.08f,-.012f),new(.26f,.084f,.086f,-.018f),new(.28f,.066f,.069f,-.016f));
   var stopper=Loft("Rolha154",8,new(-.48f,.38f,.38f,0),new(0,.51f,.51f,0),new(.5f,.37f,.37f,0));
   foreach(Transform boat in GameObject.Find("RC07 Waterfront").transform){
    if(!boat.name.StartsWith("Fishing canoe "))continue;
    foreach(int sign in new[]{1,-1})
     Piece(boat,"Roda de proa",cap,wood,new Vector3(0,0,2.686f*sign),Vector3.one).localRotation=Quaternion.Euler(0,sign==1?0:180,0);
    var gear=boat.Find("Canoe equipment "+boat.name.Substring("Fishing canoe ".Length));
    foreach(Transform t in gear)if(t.name=="Mooring rope")t.localPosition+=new Vector3(.09f,-.16f,-3.2f);
    var net=boat.Find("RC1454 Canoe fittings/Folded fishing net");
    Replace(net,baseMesh,straw);
    net.localPosition=new Vector3(.065f,.18f,-.71f);
    net.localScale=new Vector3(.41f,.073f,.37f);
    for(int i=0;i<4;i++)
     Piece(boat,"Boia de cortiça",stopper,wood,new Vector3(-.088f+i*.094f,.22f,-.61f),new Vector3(.058f,.085f,.058f)).localRotation=Quaternion.Euler(70,0,5);
   }
   var trim=Weave("Beiral154",rod=>{
    for(int i=0;i<14;i++){
     float x=-3.15f+i*.45f;
     var a=new Vector3(x,3.14f,-5.06f);
     var b=a+new Vector3(.225f,-.17f,0);
     rod(a,b,.024f);rod(b,a+Vector3.right*.45f,.024f);
     rod(b,a+new Vector3(.225f,0,0),.018f);
    }
    rod(new Vector3(-3.15f,2.97f,-5.06f),new Vector3(3.15f,2.97f,-5.06f),.032f);
   });
   int rooms=0;
   foreach(Transform house in GameObject.Find("Village homes").transform){
    var home=house.Find("RC06 Interior");if(!home)continue;
    var cloth=rooms%3==0?red:rooms%3==1?indigo:straw;
    var net=home.Find("RC98 Period details/Cotton hammock");
    if(net)net.GetComponent<Renderer>().sharedMaterial=cloth;
    home.Find("RC83 Period interiors/Upholstered bench/Almofada de retalhos").GetComponent<Renderer>().sharedMaterial=cloth;
    home.Find("Single bed/Colcha dobrada").GetComponent<Renderer>().sharedMaterial=cloth;
    if(rooms%3!=2)Piece(house,"Talha da varanda",trim,wood,Vector3.zero,Vector3.one);
    var seat=home.Find("RC83 Period interiors/Upholstered bench");
    var tv=home.Find("RC98 Period details/Vintage CRT television");
    if(tv&&(Vector3.Dot(seat.forward,(seat.position-tv.position).normalized)<.995f||
       Vector3.Dot(tv.forward,seat.forward)>-.995f))throw new InvalidDataException("TV "+house.name);
    if(home.Find("RC83 Period interiors/Period stove").gameObject.activeSelf)throw new InvalidDataException("Fogão duplicado");
    rooms++;
   }
   var brim=Loft("Aba154",20,new(-.02f,.48f,.48f,0),new(0,.51f,.51f,0),new(.06f,.29f,.29f,0));
   var brimV=brim.vertices;
   for(int i=0;i<brimV.Length;i++)brimV[i].y+=Mathf.Abs(brimV[i].x)*.19f-brimV[i].z*.058f;
   brim.vertices=brimV;brim.RecalculateNormals();brim.RecalculateBounds();EditorUtility.SetDirty(brim);
   var crown=Loft("Chapeu154",14,new(-.48f,.49f,.49f,0),new(-.23f,.50f,.51f,0),new(.28f,.412f,.435f,0),new(.5f,.35f,.36f,0),new(.39f,.247f,.29f,0));
   var frames=Weave("Armacao154",rod=>{
    foreach(int sign in new[]{-1,1}){
     Vector3 Lens(float a)=>new Vector3(sign*.046f+.036f*Mathf.Cos(a),.021f+.027f*Mathf.Sin(a),.127f-.011f*sign*Mathf.Cos(a));
     for(int i=0;i<12;i++)rod(Lens(i*Mathf.PI/6),Lens((i+1)*Mathf.PI/6),.0032f);
     rod(new Vector3(.082f*sign,.021f,.116f),new Vector3(.117f*sign,.023f,0),.003f);
    }
    rod(new Vector3(-.011f,.021f,.138f),new Vector3(.011f,.021f,.138f),.0034f);
   });
   var shawl=Loft("Lenco154",14,new(-.53f,.41f,.4f,0),new(-.28f,.49f,.45f,0),new(.23f,.51f,.52f,0),new(.51f,.39f,.39f,0));
   foreach(var resident in cast){
    int id=Objectives1201.ResidentIndex(resident.residentName);
    var spine=resident.transform.Find("Spine");var head=spine.Find("Head joint");
    var clothes=spine.Find("Traje");
    if(id==0||id==4){
     var d=head.Find("Face/RC1261 Details");
     var rim=d.Find("Straw brim");var top=d.Find("Hat crown");
     Replace(rim,brim,straw);rim.localScale=new Vector3(id==0?1.82f:1.49f,.69f,1.57f);
     Replace(top,crown,straw);top.localPosition=Vector3.up*.603f;top.localScale=new Vector3(1.015f,.31f,1.02f);
     var band=d.Find("Hat band");band.localPosition=Vector3.up*.527f;band.localScale=new Vector3(1.022f,.029f,1.056f);
     band.GetComponent<Renderer>().sharedMaterial=id==0?red:indigo;
    }
    if(id==5||id==2)Piece(head,"Óculos de leitura",frames,wood,Vector3.zero,Vector3.one);
    if(id==1||id==5){
     var cloth=id==1?red:indigo;
     foreach(Transform item in clothes)if(item.name=="Peitilho"||item.name=="Avental"||item.name=="Alça")item.GetComponent<Renderer>().sharedMaterial=cloth;
    }
    if(id==0||id==2){
     var scarf=clothes.Find("Lenço");
     if(scarf)Replace(scarf,shawl,id==0?red:indigo);
    }
    if(id==3||id==4){
     var bag=clothes.Find("Bolsa");if(bag)Replace(bag,baseMesh);
     var flap=clothes.Find("Aba");if(flap)Replace(flap,baseMesh,id==3?indigo:straw);
    }
    if(id==3)Piece(head,"Faixa de cabelo",shawl,red,new Vector3(0,.102f,-.01f),new Vector3(.266f,.039f,.261f)).localRotation=Quaternion.Euler(15,0,0);
   }
   AssetDatabase.SaveAssets();
   Portrait(cast,"154-depois");Survey154("depois");
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Debug.Log($"RC154 acabamento em {rooms} casas e {cast.Length} moradores");
   Reconstruction150.Audit();
  }
  public static void Stations()
  {
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var cast=Object.FindObjectsByType<VillageResident10>();
   var wood=Mat(GameObject.Find("Casa 0/RC06 Interior/Dining table/Top").transform);
   foreach(var actor in cast){
    int id=Objectives1201.ResidentIndex(actor.residentName);
    var head=actor.transform.Find("Spine/Head joint");
    var nose=head.Find("Nose");
    nose.localScale=new Vector3(.037f,new[]{.063f,.047f,.056f,.041f,.059f,.051f}[id],id==0||id==4?.047f:.036f);
    var hair=head.Find("Hair");
    if(id==1||id==3||id==5)hair.localScale=new Vector3(id==3?.255f:.245f,.312f,.242f);
    if(id==0){
     var elbow=actor.GetComponent<ResidentAnimation14>().rightElbow;
     if(!elbow.Find("Vara de pesca")){
      var cane=Loft("Vara",6,new(-2.5f,.005f,.005f,.13f),new(-1.63f,.009f,.009f,.035f),new(-.2f,.018f,.018f,0),new(.18f,.019f,.019f,0));
      var rod=Piece(elbow,"Vara de pesca",cane,wood,new Vector3(0,-.26f,0),Vector3.one);
      rod.gameObject.SetActive(false);
     }
     Vector3 Pier(float x){
      var floor=Physics.RaycastAll(new Vector3(x,3,-32),Vector3.down,4).First(h=>h.collider.name=="Deck plank");
      return floor.point+Vector3.up*.012f;
     }
     actor.transform.position=Pier(-59);actor.destination=Pier(-64);
     actor.transform.rotation=Quaternion.identity;
    }
    if(id==5&&!GameObject.Find("Banco do posto")){
     actor.transform.rotation=Quaternion.Euler(0,180,0);
     var seat=Loft("Banco",10,new(.391f,.252f,.252f,0),new(.46f,.252f,.252f,0));
     var leg=Loft("Pe",6,new(-.04f,.026f,.026f,0),new(.4f,.031f,.031f,0));
     var stool=Piece(GameObject.Find("Vida ribeirinha 151").transform,"Banco do posto",seat,wood,actor.transform.position,Vector3.one);
     for(int i=0;i<4;i++)Piece(stool,"Pé",leg,wood,Quaternion.Euler(0,45+90*i,0)*Vector3.right*.164f,Vector3.one);
    }
   }
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Portrait(cast,"depois");
   Reconstruction150.Audit();
  }
  public static void Apply()
  {
   var scene=EditorSceneManager.OpenScene(Immersion149.Destination);
   var cast=Object.FindObjectsByType<VillageResident10>();
   if(cast.Length!=6||GameObject.Find("Vida ribeirinha 151"))throw new InvalidDataException("Verifique a versão da cena");
   Portrait(cast,"antes");
   foreach(var actor in cast){Dress(actor);Features(actor);}
   var root=new GameObject("Vida ribeirinha 151").transform;
   Gardens(root);Interiors();
   var audio=Object.FindAnyObjectByType<AmazonAudio09>();
   audio.woodStep=Resources.Load<AudioClip>("Assoalho151");
   audio.soilStep=Resources.Load<AudioClip>("Terra151");
   audio.interiorStep=Resources.Load<AudioClip>("Interior151");
   if(!audio.woodStep||!audio.soilStep||!audio.interiorStep)throw new InvalidDataException("Passos");
   AssetDatabase.SaveAssets();
   if(!EditorSceneManager.SaveScene(scene))throw new IOException(scene.path);
   Portrait(cast,"depois");
   Reconstruction150.Audit();
  }
 }
}
