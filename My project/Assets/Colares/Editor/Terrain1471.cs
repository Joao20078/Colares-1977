using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Terrain1471 {
 static bool Ground(float x,float z,out float y){y=float.NegativeInfinity;foreach(var h in Physics.RaycastAll(new Vector3(x,12,z),Vector3.down,24,~0,QueryTriggerInteraction.Ignore)){string n=h.collider.name.ToLowerInvariant();if(h.normal.y>.7f&&(n.Contains("terrain")||n.Contains("ground")||n.Contains("seam")||n=="southeast corner"||n=="land"))y=Mathf.Max(y,h.point.y);}return !float.IsNegativeInfinity(y);}
 [MenuItem("Colares/RC147.1 - Natural Terrain Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var ground=GameObject.Find("RC081 Natural terrain");if(!ground||!ground.GetComponent<Renderer>()||string.IsNullOrEmpty(scene.path))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1471";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1471");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1471.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var old=GameObject.Find("RC1471 Terrain ramps");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC1471 Terrain ramps");var mat=GameObject.Find("RC081 Natural terrain").GetComponent<Renderer>().sharedMaterial;
 var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();Physics.SyncTransforms();
 foreach(string name in new[]{"Eastern seam","Southern seam","Southeast corner"}){
 var seam=GameObject.Find(name);if(!seam||!seam.GetComponent<BoxCollider>())continue;var b=seam.GetComponent<BoxCollider>().bounds;
 for(int edge=0;edge<4;edge++){bool alongX=edge<2;float length=alongX?b.size.x:b.size.z;int segments=Mathf.CeilToInt(length/2);Vector2 normal=edge==0?Vector2.down:edge==1?Vector2.up:edge==2?Vector2.left:Vector2.right;
 for(int i=0;i<segments;i++){float a=i/(float)segments,c=(i+1)/(float)segments;Vector2 p=alongX?new Vector2(Mathf.Lerp(b.min.x,b.max.x,a),edge==0?b.min.z:b.max.z):new Vector2(edge==2?b.min.x:b.max.x,Mathf.Lerp(b.min.z,b.max.z,a));Vector2 q=alongX?new Vector2(Mathf.Lerp(b.min.x,b.max.x,c),p.y):new Vector2(p.x,Mathf.Lerp(b.min.z,b.max.z,c));
 var pa=p-normal*.15f;var qa=q-normal*.15f;var pb=p+normal*1.8f;var qb=q+normal*1.8f;
 if(!Ground(pa.x,pa.y,out float y1)||!Ground(qa.x,qa.y,out float y2)||!Ground(pb.x,pb.y,out float y3)||!Ground(qb.x,qb.y,out float y4))continue;
 if(Mathf.Max(Mathf.Abs(y1-y3),Mathf.Abs(y2-y4))<.08f||Mathf.Max(Mathf.Abs(y1-y3),Mathf.Abs(y2-y4))>.9f)continue;
 if(Physics.CheckBox(new Vector3((p.x+q.x)*.5f,Mathf.Max(y1,y2,y3,y4)+.8f,(p.y+q.y)*.5f),new Vector3(.5f,.35f,.5f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore))continue;
 int k=v.Count;v.AddRange(new[]{new Vector3(pa.x,y1+.025f,pa.y),new Vector3(qa.x,y2+.025f,qa.y),new Vector3(pb.x,y3+.025f,pb.y),new Vector3(qb.x,y4+.025f,qb.y)});for(int j=k;j<k+4;j++)uv.Add(new Vector2(v[j].x/4,v[j].z/4));if(Vector3.Cross(v[k+1]-v[k],v[k+2]-v[k]).y>0)t.AddRange(new[]{k,k+1,k+2,k+1,k+3,k+2});else t.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3});
 }}}
 if(v.Count>0){var mesh=new Mesh{name="Walkable terrain transitions",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(folder+"/Ramps.asset"));root.AddComponent<MeshFilter>().sharedMesh=mesh;root.AddComponent<MeshRenderer>().sharedMaterial=mat;root.AddComponent<MeshCollider>().sharedMesh=mesh;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC147.1 ramp segments: "+v.Count/4+" | "+path);
 }
}
}