using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Forest97 {
 const string Folder="Assets/Colares/Generated/RC97";
 static Mesh Plant(int seed,int leaves,bool palm){
 var rng=new System.Random(seed);var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();
 for(int j=0;j<leaves;j++){float a=j*2.399963f;var d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));var s=Vector3.Cross(Vector3.up,d);float len=.55f+(float)rng.NextDouble()*.65f;float width=palm?.16f:.23f;int k=v.Count;
 for(int i=0;i<=5;i++){float t=i/5f;var p=d*(len*t)+Vector3.up*(.12f+Mathf.Sin(t*Mathf.PI*.85f)*len*.65f);float w=width*Mathf.Sin(t*Mathf.PI);v.Add(p-s*w);v.Add(p+Vector3.up*.035f);v.Add(p+s*w);uv.Add(new Vector2(0,t));uv.Add(new Vector2(.5f,t));uv.Add(new Vector2(1,t));}
 for(int i=0;i<5;i++){int b=k+i*3;tri.AddRange(new[]{b,b+3,b+1,b+1,b+3,b+4,b+1,b+4,b+2,b+2,b+4,b+5});}}
 int total=v.Count;int[] front=tri.ToArray();v.AddRange(v.ToArray());uv.AddRange(uv.ToArray());for(int i=0;i<front.Length;i+=3)tri.AddRange(new[]{front[i]+total,front[i+2]+total,front[i+1]+total});
 var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Plant.asset"));return m;}
 static Material Leaf(int i){var shader=Shader.Find("Universal Render Pipeline/Lit");var m=new Material(shader);var t=new Texture2D(64,64,TextureFormat.RGBA32,true);t.filterMode=FilterMode.Point;for(int y=0;y<64;y++)for(int x=0;x<64;x++){float n=Mathf.PerlinNoise(x*.18f,y*.09f);float vein=Mathf.Abs(x-31.5f)<1.5f?.22f:0;float a=.65f+n*.35f+vein;t.SetPixel(x,y,new Color((.15f+i*.035f)*a,(.34f+i*.025f)*a,.12f*a,1));}t.Apply();AssetDatabase.CreateAsset(t,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Leaf.asset"));m.mainTexture=t;m.SetFloat("_Smoothness",.12f);m.enableInstancing=true;AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Leaf.mat"));return m;}
 static Renderer Part(Transform p,Mesh mesh,Material mat,string name){var g=new GameObject(name);g.transform.SetParent(p,false);g.AddComponent<MeshFilter>().sharedMesh=mesh;var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=mat;r.shadowCastingMode=ShadowCastingMode.Off;return r;}
 [MenuItem("Colares/RC97.0 - Remaster Amazon Forest")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("Village homes"))return;if(!Shader.Find("Universal Render Pipeline/Lit"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC97");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC97.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);var old=GameObject.Find("RC97 Tropical understory");if(old)Object.DestroyImmediate(old);var root=new GameObject("RC97 Tropical understory");var hi=new Mesh[3];var lo=new Mesh[3];var mats=new Material[3];for(int i=0;i<3;i++){hi[i]=Plant(1977+i,7+i*2,i==2);lo[i]=Plant(1977+i,3,i==2);mats[i]=Leaf(i);}
 var rng=new System.Random(1977);int count=0;Physics.SyncTransforms();
 for(int i=0;i<950;i++){float x=(float)rng.NextDouble()*106-53,z=(float)rng.NextDouble()*174-87;if(Mathf.Abs(x)<24||x<0&&Mathf.Abs(z+32)<6)continue;if(!Physics.Raycast(new Vector3(x,12,z),Vector3.down,out RaycastHit hit,25)||hit.normal.y<.8f)continue;string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("land"))continue;int type=rng.Next(3);var g=new GameObject("Tropical cluster");g.transform.SetParent(root.transform,false);g.transform.position=hit.point;g.transform.rotation=Quaternion.Euler(0,rng.Next(360),0);g.transform.localScale=Vector3.one*(.55f+(float)rng.NextDouble()*1.1f);var a=Part(g.transform,hi[type],mats[type],"Near foliage");var b=Part(g.transform,lo[type],mats[type],"Far foliage");var lod=g.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.065f,new[]{a}),new LOD(.018f,new[]{b})});lod.RecalculateBounds();count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC97 installed "+count+" tropical clusters: "+path);}
}
}