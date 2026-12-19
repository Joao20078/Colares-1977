using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class AmazonWorld131 {
 const string Folder="Assets/Colares/Generated/RC131";
 static Material Mat(string name,Color color){var p=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m)return m;m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=color;m.SetFloat("_Smoothness",.04f);AssetDatabase.CreateAsset(m,p);return m;}
 static void Leaf(List<Vector3> v,List<int> t,Vector3 origin,float angle,float length,float width,float rise){
 var dir=new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));var side=Vector3.Cross(Vector3.up,dir)*width;int n=v.Count;
 v.Add(origin);v.Add(origin+dir*length*.45f+Vector3.up*rise*.75f+side);v.Add(origin+dir*length*.48f+Vector3.up*rise);v.Add(origin+dir*length*.45f+Vector3.up*rise*.75f-side);v.Add(origin+dir*length+Vector3.up*rise*.55f);
 int[] a={0,1,2,0,2,3,1,4,2,2,4,3};for(int i=0;i<a.Length;i+=3){t.Add(n+a[i]);t.Add(n+a[i+1]);t.Add(n+a[i+2]);t.Add(n+a[i+2]);t.Add(n+a[i+1]);t.Add(n+a[i]);}}
 [MenuItem("Colares/RC131.0 - Amazon World Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.FoundationPlayer>()||!Shader.Find("Universal Render Pipeline/Lit"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC131");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC131.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var old=GameObject.Find("RC131 Undergrowth");if(old)Object.DestroyImmediate(old);var root=new GameObject("RC131 Undergrowth");var rng=new System.Random(131);int count=0;
 var mats=new[]{Mat("Fern",new Color(.16f,.25f,.10f)),Mat("Broadleaf",new Color(.23f,.32f,.13f)),Mat("DryLeaf",new Color(.32f,.29f,.13f))};
 Physics.SyncTransforms();
 for(int zone=0;zone<2;zone++)for(int cell=0;cell<24;cell++){
 var v=new List<Vector3>();var t=new List<int>();float cx=zone==0?150+(cell%6)*15:-48+(cell%3)*3;float cz=zone==0?-35+(cell/6)*22:-65+(cell/3)*12;
 for(int j=0;j<14;j++){float x=cx+(float)(rng.NextDouble()-.5)*10,z=cz+(float)(rng.NextDouble()-.5)*10;
 if(zone==0&&(Mathf.Abs(x-194)<8||Mathf.Abs(z-8)<5||Vector2.Distance(new Vector2(x,z),new Vector2(238,35))<10))continue;
 if(zone==1&&(z>-39&&z<-8))continue;
 if(!Physics.Raycast(new Vector3(x,25,z),Vector3.down,out var hit,40,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||hit.normal.y<.85f||hit.point.y<-.1f||hit.point.y>2f)continue;
 string name=hit.collider.name.ToLowerInvariant();if(!(name.Contains("ground")||name.Contains("terrain")||name.Contains("solo")||name.Contains("forest")||name.Contains("mud")))continue;
 var pos=hit.point+Vector3.up*.025f;if(Physics.CheckSphere(pos+Vector3.up*.35f,.28f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
 float size=.35f+(float)rng.NextDouble()*.65f;for(int k=0;k<6;k++)Leaf(v,t,pos,k*Mathf.PI/3+(float)rng.NextDouble()*.4f,size,size*.15f,size*.65f);count++;}
 if(v.Count==0)continue;var mesh=new Mesh{name="Undergrowth "+zone+" "+cell};mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Patch.asset"));var go=new GameObject(mesh.name);go.transform.SetParent(root.transform,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var rr=go.AddComponent<MeshRenderer>();rr.sharedMaterial=mats[cell%3];rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC131 vegetation clusters: "+count+" | "+path);
 }
}
}