using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Street1483 {
 static bool Ground(Vector3 p,out float y){
 y=float.NegativeInfinity;foreach(var hit in Physics.RaycastAll(p+Vector3.up*5,Vector3.down,12,~0,QueryTriggerInteraction.Ignore)){
 string n=hit.collider.name.ToLowerInvariant();if(hit.normal.y>.7f&&(n.Contains("terrain")||n.Contains("ground")||n.Contains("trail")||n=="land"))y=Mathf.Max(y,hit.point.y);}
 return !float.IsNegativeInfinity(y);}
 [MenuItem("Colares/RC148.3 - Village Street Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var district=GameObject.Find("RC18 World Expansion");if(!district||string.IsNullOrEmpty(scene.path))return;
 var trail=district.transform.Find("North trail");if(!trail||!trail.GetComponent<Renderer>())return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1483";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1483");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1483.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 district=GameObject.Find("RC18 World Expansion");trail=district.transform.Find("North trail");
 var old=GameObject.Find("RC1483 Residential paths");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC1483 Residential paths");var material=new Material(trail.GetComponent<Renderer>().sharedMaterial);var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Wet_Mud.png");if(tex)material.mainTexture=tex;material.SetFloat("_Smoothness",.15f);AssetDatabase.CreateAsset(material,AssetDatabase.GenerateUniqueAssetPath(folder+"/Path.mat"));
 var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();int paths=0;Physics.SyncTransforms();
 foreach(Transform h in district.transform){
 if(!h.name.StartsWith("Residencia norte ")||!h.Find("Floor"))continue;
 var forward=-h.forward;if(Vector3.Dot(forward,new Vector3(-Mathf.Sign(h.position.x),0,0))<.8f)continue;
 var start=h.TransformPoint(new Vector3(0,0,-h.Find("Floor").localScale.z*.5f-2.2f));var end=new Vector3(Mathf.Sign(h.position.x)*1.85f,0,start.z);
 int steps=Mathf.CeilToInt(Vector3.Distance(start,end)/.65f);if(steps<1)continue;
 int previous=-1;for(int i=0;i<=steps;i++){float t=i/(float)steps;var center=Vector3.Lerp(start,end,t);center.z+=Mathf.Sin(t*Mathf.PI)*.45f;float width=.65f+.18f*Mathf.PerlinNoise(i*.4f,h.position.z);var a=center+Vector3.forward*width;var b=center-Vector3.forward*width;
 if(!Ground(a,out float ya)||!Ground(b,out float yb)){previous=-1;continue;}a.y=ya+.025f;b.y=yb+.025f;int k=vertices.Count;vertices.Add(a);vertices.Add(b);uv.Add(new Vector2(a.x,a.z)*.5f);uv.Add(new Vector2(b.x,b.z)*.5f);
 if(previous>=0){if(Vector3.Cross(vertices[previous+1]-vertices[previous],a-vertices[previous]).y>0)triangles.AddRange(new[]{previous,previous+1,k,previous+1,k+1,k});else triangles.AddRange(new[]{previous,k,previous+1,previous+1,k,k+1});}previous=k;}
 paths++;}
 if(triangles.Count>0){var mesh=new Mesh{name="Residential dirt paths"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(folder+"/Paths.asset"));root.AddComponent<MeshFilter>().sharedMesh=mesh;root.AddComponent<MeshRenderer>().sharedMaterial=material;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC148.3 residential approaches processed: "+paths+" | "+path);
 }
}
}