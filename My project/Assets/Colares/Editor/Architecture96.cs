using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Architecture96 {
 const string Folder="Assets/Colares/Generated/RC96";
 static Transform Group(Transform p,string n){var g=new GameObject(n).transform;g.SetParent(p,false);return g;}
 static void Beam(Transform p,string n,Vector3 a,Vector3 b,float w,Material m){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=(a+b)*.5f;o.transform.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);o.transform.localScale=new Vector3(w,Vector3.Distance(a,b),w);o.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());}
 static void Surface(Transform p,string n,Vector3[] v,int[] tris,Vector2[] uv,Material m,bool solid){var mesh=new Mesh();mesh.name=n;mesh.vertices=v;mesh.triangles=tris;mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+n+".asset"));var g=Group(p,n).gameObject;g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=m;if(solid)g.AddComponent<MeshCollider>().sharedMesh=mesh;}
 static Material Get(Transform h,string n){var t=h.Find(n);return t?t.GetComponent<Renderer>().sharedMaterial:null;}
 [MenuItem("Colares/RC96.0 - Rebuild Riverside Architecture")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("Village homes")){Debug.LogError("Open latest village scene");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC96");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC96.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);int count=0;
 foreach(Transform h in GameObject.Find("Village homes").transform){if(!h.name.StartsWith("Casa ")||h.Find("RC96 Structure"))continue;var wood=Get(h,"Raised floor");var roof=Get(h,"Roof");if(!wood||!roof)continue;var g=Group(h,"RC96 Structure");
 // New porch canopy, sloped away from the wall, with independent underside.
 var v=new[]{new Vector3(-3.65f,3.27f,-2.88f),new Vector3(3.65f,3.27f,-2.88f),new Vector3(3.65f,2.76f,-5.12f),new Vector3(-3.65f,2.76f,-5.12f),new Vector3(-3.65f,3.27f,-2.88f),new Vector3(3.65f,3.27f,-2.88f),new Vector3(3.65f,2.76f,-5.12f),new Vector3(-3.65f,2.76f,-5.12f)};
 Surface(g,"Porch canopy",v,new[]{0,1,2,0,2,3,4,6,5,4,7,6},new[]{Vector2.zero,new Vector2(2,0),new Vector2(2,1),Vector2.up,Vector2.zero,new Vector2(2,0),new Vector2(2,1),Vector2.up},roof,true);
 foreach(float x in new[]{-3.3f,3.3f}){Beam(g,"Canopy post",new Vector3(x,.76f,-4.85f),new Vector3(x,2.81f,-4.85f),.15f,wood);Beam(g,"Canopy brace",new Vector3(x,2.18f,-4.85f),new Vector3(x,2.94f,-3.85f),.10f,wood);Beam(g,"Porch foundation",new Vector3(x,-.12f,-4.85f),new Vector3(x,.65f,-4.85f),.21f,wood);}
 for(int i=0;i<7;i++){float x=-3.3f+i*1.1f;Beam(g,"Canopy rafter",new Vector3(x,3.19f,-2.9f),new Vector3(x,2.68f,-5.1f),.10f,wood);}
 Beam(g,"Canopy fascia",new Vector3(-3.65f,2.72f,-5.12f),new Vector3(3.65f,2.72f,-5.12f),.14f,wood);
 foreach(float z in new[]{-2.6f,2.6f}){Beam(g,"Foundation cross brace",new Vector3(-3,.05f,z),new Vector3(3,.55f,z),.12f,wood);Beam(g,"Foundation cross brace",new Vector3(3,.05f,z),new Vector3(-3,.55f,z),.12f,wood);}
 // Replace stair-stepped gable infill with continuous triangular surfaces.
 var repairs=h.Find("RC91 House repairs");if(repairs)foreach(Transform t in repairs)if(t.name=="Gable board")t.gameObject.SetActive(false);
 foreach(int side in new[]{-1,1}){float z=side*2.95f;var gv=new[]{new Vector3(-3.4f,3.3f,z),new Vector3(3.4f,3.3f,z),new Vector3(0,4.79f,z),new Vector3(-3.4f,3.3f,z),new Vector3(3.4f,3.3f,z),new Vector3(0,4.79f,z)};Surface(g,"Closed gable",gv,new[]{0,1,2,3,5,4},new[]{Vector2.zero,new Vector2(2,0),new Vector2(1,.5f),Vector2.zero,new Vector2(2,0),new Vector2(1,.5f)},wood,true);}
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC96 upgraded "+count+" houses: "+path);}
}
}