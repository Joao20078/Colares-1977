using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Shore1457 {
 const string Folder="Assets/Colares/Generated/RC1457";
 static bool Land(Collider c){string n=c.name.ToLowerInvariant();return n.Contains("terrain")||n.Contains("ground")||n.Contains("seam")||n.Contains("southeast corner")||n=="land";}
 static bool Sample(float x,float z,out float y){y=0;float best=float.NegativeInfinity;foreach(var h in Physics.RaycastAll(new Vector3(x,30,z),Vector3.down,60,~0,QueryTriggerInteraction.Ignore))if(Land(h.collider)&&h.normal.y>.5f&&h.point.y>best)best=h.point.y;if(float.IsNegativeInfinity(best))return false;y=best;return true;}
 [MenuItem("Colares/RC145.7 - Complete Island Remastered")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var river=GameObject.Find("River");var land=GameObject.Find("RC081 Natural terrain");
 if(!river||!land||string.IsNullOrEmpty(scene.path))return;
 var rr=river.GetComponent<Renderer>();var lr=land.GetComponent<Renderer>();if(!rr||!lr||!lr.sharedMaterial)return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1457");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1457.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 river=GameObject.Find("River");land=GameObject.Find("RC081 Natural terrain");float water=river.GetComponent<Renderer>().bounds.max.y;
 var old=GameObject.Find("RC1457 Shoreline");if(old)Object.DestroyImmediate(old);
 Physics.SyncTransforms();
 var root=new GameObject("RC1457 Shoreline");var mat=new Material(land.GetComponent<Renderer>().sharedMaterial);mat.color=new Color(.65f,.55f,.42f);var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Wet_Mud.png");if(tex)mat.mainTexture=tex;AssetDatabase.CreateAsset(mat,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Shore.mat"));
 const int step=4;var cells=new Dictionary<Vector2Int,float>();
 for(int x=-56;x<=356;x+=step)for(int z=-200;z<=300;z+=step)if(Sample(x,z,out float y))cells[new Vector2Int(x,z)]=y;
 var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
 foreach(var kv in cells){var p=kv.Key;foreach(var d in new[]{Vector2Int.right,Vector2Int.left,Vector2Int.up,Vector2Int.down}){
 if(cells.ContainsKey(p+d*step))continue;
 // Keep original western waterfront and interior creek unobstructed.
 if(p.x<-40||p.x>=183&&p.x<=206&&p.y>=-80&&p.y<=80)continue;
 var side=new Vector2Int(-d.y,d.x);var a=new Vector2(p.x,p.y)+new Vector2(side.x,side.y)*2;var b=new Vector2(p.x,p.y)-new Vector2(side.x,side.y)*2;
 if(!Sample(a.x,a.y,out float ya)||!Sample(b.x,b.y,out float yb))continue;
 float width=3+Mathf.PerlinNoise(p.x*.08f,p.y*.08f)*4;
 var dir=new Vector2(d.x,d.y);var c=a+dir*width;var e=b+dir*width;
 if(Sample(c.x,c.y,out _)||Sample(e.x,e.y,out _))continue;
 int k=v.Count;v.AddRange(new[]{new Vector3(a.x,ya-.015f,a.y),new Vector3(b.x,yb-.015f,b.y),new Vector3(c.x,water-.35f,c.y),new Vector3(e.x,water-.35f,e.y)});
 for(int j=k;j<k+4;j++)uv.Add(new Vector2(v[j].x/4,v[j].z/4));
 t.AddRange(new[]{k,k+1,k+2,k+1,k+3,k+2});
 }}
 if(v.Count>0){var mesh=new Mesh{name="Shore slopes",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Shore.asset"));root.AddComponent<MeshFilter>().sharedMesh=mesh;root.AddComponent<MeshRenderer>().sharedMaterial=mat;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC145.7 shore segments: "+v.Count/4+" | "+path);
 }
}
}