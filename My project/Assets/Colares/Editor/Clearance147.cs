using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Clearance147 {
 [MenuItem("Colares/RC147.0 - Building and Forest Clearance")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC05 Natural forest")){Debug.LogWarning("Open the village scene first.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC147";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC147");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC147.unity");
 if(!EditorSceneManager.SaveScene(scene,path,true))return;
 scene=EditorSceneManager.OpenScene(path);
 var buildings=new List<Bounds>();
 foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 string n=t.name.ToLowerInvariant();
 if(!(n.StartsWith("casa ")||n.StartsWith("residencia norte ")||n=="posto de investigacao"||n=="comercio local"||n=="capela secundaria"||n=="forest cabin"))continue;
 bool found=false;Bounds b=new Bounds();
 foreach(var r in t.GetComponentsInChildren<MeshRenderer>()){if(!r.enabled)continue;if(!found){b=r.bounds;found=true;}else b.Encapsulate(r.bounds);}
 if(found){b.Expand(new Vector3(3,0,3));buildings.Add(b);}
 }
 int removed=0;
 foreach(string name in new[]{"RC05 Natural forest","RC1436 Horizon","RC1458 Horizon","RC1458 Forest Infill","RC137 Forest Edge"}){
 var root=GameObject.Find(name);if(!root)continue;
 foreach(Transform tree in root.transform){
 string n=tree.name.ToLowerInvariant();
 if(!(n.StartsWith("tree ")||n.StartsWith("horizon tree ")||n.StartsWith("infill tree ")||n.StartsWith("forest cluster ")))continue;
 if(tree.GetComponentInChildren<Animator>()||tree.GetComponentInChildren<Rigidbody>())continue;
 if(!tree.gameObject.activeSelf)continue;var p=tree.position;
 foreach(var b in buildings){if(p.x>=b.min.x&&p.x<=b.max.x&&p.z>=b.min.z&&p.z<=b.max.z){tree.gameObject.SetActive(false);removed++;break;}}
 }}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 Debug.Log("RC147.0 building footprints: "+buildings.Count+" | trees disabled: "+removed+" | "+path);
 }
}
}