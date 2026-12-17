using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

namespace Colares.EditorTools {
public static class AmazonTerrain081 {
 const string Folder="Assets/Colares/Generated/RC081";
 static float Height(float x,float z){
  float edge=Mathf.SmoothStep(0,1,Mathf.InverseLerp(24,49,Mathf.Abs(x)));
  float path=Mathf.SmoothStep(0,1,Mathf.InverseLerp(3,9,Mathf.Abs(z+32)));
  float shore=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-55,-47,x));
  return -.05f+edge*path*shore*(Mathf.PerlinNoise(x*.055f+20,z*.055f+20)*1.25f+Mathf.PerlinNoise(x*.19f+30,z*.19f+30)*.22f);
 }
 [MenuItem("Colares/RC08.1 - Remodel Terrain")]
 public static void Upgrade(){
  var scene=SceneManager.GetActiveScene();
  if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open a saved Amazon World scene.");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC081");
  string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC081.unity");
  if(!EditorSceneManager.SaveScene(scene,copy,true))return;
  scene=EditorSceneManager.OpenScene(copy);
  var land=GameObject.Find("Land");
  if(land==null){Debug.LogError("Original land not found.");return;}
  var original=land.GetComponent<Renderer>().sharedMaterial;
  const int nx=111,nz=181;
  var vertices=new Vector3[nx*nz];var uv=new Vector2[vertices.Length];var triangles=new int[(nx-1)*(nz-1)*6];
  for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){int i=z*nx+x;float wx=x-55,wz=z-90;vertices[i]=new Vector3(wx,Height(wx,wz),wz);uv[i]=new Vector2(wx/6,wz/6);}
  int k=0;
  for(int z=0;z<nz-1;z++)for(int x=0;x<nx-1;x++){int a=z*nx+x;triangles[k++]=a;triangles[k++]=a+nx;triangles[k++]=a+1;triangles[k++]=a+1;triangles[k++]=a+nx;triangles[k++]=a+nx+1;}
  var mesh=new Mesh();mesh.name="Amazon relief";mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();
  AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Relief.asset"));
  var terrain=new GameObject("RC081 Natural terrain");terrain.AddComponent<MeshFilter>().sharedMesh=mesh;terrain.AddComponent<MeshRenderer>().sharedMaterial=original;terrain.AddComponent<MeshCollider>().sharedMesh=mesh;terrain.isStatic=true;land.SetActive(false);
  var forest=GameObject.Find("RC05 Natural forest");
  if(forest!=null)foreach(Transform tree in forest.transform){
   if(!tree.name.StartsWith("Tree "))continue;
   var p=tree.position;p.y=Height(p.x,p.z);tree.position=p;
  }
  var plants=GameObject.Find("Forest ground plants");
  if(plants!=null){
   var filter=plants.GetComponent<MeshFilter>();
   if(filter!=null&&filter.sharedMesh!=null){
    var m=Object.Instantiate(filter.sharedMesh);var v=m.vertices;
    for(int i=0;i<v.Length;i++)v[i].y+=Height(v[i].x,v[i].z);
    m.vertices=v;m.RecalculateNormals();m.RecalculateBounds();
    AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/GroundPlants.asset"));filter.sharedMesh=m;
   }
  }
  var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
  if(shader!=null){
   var dirt=new Material(shader);dirt.color=Color.white;
   var tex=new Texture2D(512,512,TextureFormat.RGBA32,true);var colors=new Color[512*512];
   for(int y=0;y<512;y++)for(int x=0;x<512;x++){
    float u=x/512f,v=y/512f;
    float n=Mathf.PerlinNoise(u*12,v*12)*.45f+Mathf.PerlinNoise(u*85,v*85)*.3f+Mathf.PerlinNoise(u*180,v*180)*.25f;
    colors[y*512+x]=Color.Lerp(new Color(.25f,.17f,.10f),new Color(.62f,.46f,.30f),n);
   }
   tex.SetPixels(colors);tex.Apply();tex.wrapMode=TextureWrapMode.Repeat;
   AssetDatabase.CreateAsset(tex,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Dirt.asset"));dirt.mainTexture=tex;
   if(dirt.HasProperty("_Smoothness"))dirt.SetFloat("_Smoothness",.04f);
   if(dirt.HasProperty("_Glossiness"))dirt.SetFloat("_Glossiness",.04f);
   AssetDatabase.CreateAsset(dirt,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Dirt.mat"));
   foreach(string name in new[]{"Main street","Pier path"}){
    var road=GameObject.Find(name);if(road==null)continue;
    var mat=new Material(dirt);mat.mainTextureScale=new Vector2(Mathf.Max(1,road.transform.localScale.x/4),Mathf.Max(1,road.transform.localScale.z/4));
    AssetDatabase.CreateAsset(mat,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Road.mat"));road.GetComponent<Renderer>().sharedMaterial=mat;
   }
  }
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC08.1 terrain saved: "+copy);
 }
}
}
