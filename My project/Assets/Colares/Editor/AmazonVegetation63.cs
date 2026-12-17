using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class AmazonVegetation63 {
 const string Folder="Assets/Colares/Generated/RC63";
 static Material LeafMaterial(string key,Color tint){
 string path=Folder+"/"+key+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);if(old)return old;
 var tex=new Texture2D(64,64,TextureFormat.RGBA32,true);tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Clamp;
 for(int y=0;y<64;y++)for(int x=0;x<64;x++){float u=(x-31.5f)/31.5f,v=y/63f;float edge=Mathf.Sin(v*Mathf.PI)*(.8f+.12f*Mathf.Sin(y*2));if(key=="Palm")edge*=.45f+.55f*Mathf.Abs(Mathf.Sin(v*35));float grain=Mathf.PerlinNoise(x*.25f,y*.25f);Color col=tint*(.65f+.5f*grain);if(Mathf.Abs(u)<.045f)col*=1.4f;else if(Mathf.Abs(Mathf.Sin(v*25-Mathf.Abs(u)*3))<.09f)col*=1.15f;col.a=Mathf.Abs(u)<edge?1:0;tex.SetPixel(x,y,col);}
 tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+key+".asset");var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");var m=new Material(shader);m.mainTexture=tex;m.SetFloat("_Cutoff",.5f);if(m.HasProperty("_AlphaClip"))m.SetFloat("_AlphaClip",1);if(m.HasProperty("_Cull"))m.SetFloat("_Cull",0);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",0);m.EnableKeyword("_ALPHATEST_ON");m.SetOverrideTag("RenderType","TransparentCutout");m.renderQueue=2450;AssetDatabase.CreateAsset(m,path);return m;
 }
 static Mesh Cards(string key,Bounds bounds,bool palm,int count){
 string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+key+".asset");
 var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();var rng=new System.Random(1977+count);
 for(int i=0;i<count;i++){float a=(float)rng.NextDouble()*Mathf.PI*2,r=Mathf.Sqrt((float)rng.NextDouble());Vector3 dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));Vector3 center=bounds.center+Vector3.Scale(dir*r,bounds.extents*(.55f+.3f*Mathf.Sin(a*3)))+Vector3.up*((float)rng.NextDouble()-.5f)*bounds.size.y*.75f;
 Vector3 axis=palm?dir*.9f+Vector3.up*.25f:new Vector3(dir.x,.45f,dir.z);axis.Normalize();Vector3 side=Vector3.Cross(axis,Vector3.up).normalized;float length=Mathf.Max(.08f,Mathf.Min(bounds.size.x,bounds.size.z)*(palm?.32f:.19f));float wide=length*(palm?.22f:.48f);
 Vector3[] pts={center-axis*length-side*wide,center-axis*length+side*wide,center+axis*length+side*wide,center+axis*length-side*wide};
 for(int face=0;face<2;face++){int n=v.Count;v.AddRange(pts);uv.AddRange(new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)});if(face==0)tris.AddRange(new[]{n,n+1,n+2,n,n+2,n+3});else tris.AddRange(new[]{n,n+2,n+1,n,n+3,n+2});}}
 var mesh=new Mesh{name=key};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
 }
 [MenuItem("Colares/RC63.0 - Amazon Vegetation Overhaul")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC63");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC63.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var green=LeafMaterial("Forest",new Color(.15f,.29f,.09f));var palmMat=LeafMaterial("Palm",new Color(.25f,.38f,.12f));var cache=new Dictionary<(Mesh,bool,int),Mesh>();int count=0;
 foreach(var f in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){
 if(f.gameObject.scene!=scene||!f.sharedMesh)continue;string n=f.name.ToLowerInvariant();if(n!="leaves"&&n!="detailed leaves"&&n!="distant leaves"&&n!="understory"&&n!="canopy")continue;var rr=f.GetComponent<MeshRenderer>();if(!rr)continue;
 var original=f.sharedMesh;bool palm=original.name=="Crown_5"||original.name=="Crown_6"||original.name=="Crown_7";for(var parent=f.transform;parent!=null;parent=parent.parent)if(parent.name.ToLowerInvariant().Contains("palm"))palm=true;int cards=n=="distant leaves"?24:n=="understory"?24:palm?72:112;var key=(original,palm,cards);if(!cache.TryGetValue(key,out var mesh)){mesh=Cards("Cards_"+cache.Count,original.bounds,palm,cards);cache.Add(key,mesh);}
 f.sharedMesh=mesh;rr.sharedMaterial=palm?palmMat:green;rr.shadowCastingMode=ShadowCastingMode.Off;count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC63 vegetation renderers: "+count+" | "+path);
 }
}
}