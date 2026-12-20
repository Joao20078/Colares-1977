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
 public static class Village151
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
  static void Portrait(VillageResident10[] residents,string label)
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
    File.WriteAllBytes("QA/RC151-"+label+".png",sheet.EncodeToPNG());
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
