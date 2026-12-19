using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class ForestLOD1461 {
 [MenuItem("Colares/RC146.1 - Advanced LOD System")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC05 Natural forest")){Debug.LogWarning("Open the village scene first.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1461";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1461");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1461.unity");
 if(!EditorSceneManager.SaveScene(scene,path,true))return;
 scene=EditorSceneManager.OpenScene(path);
 int count=0;
 foreach(string name in new[]{"RC1458 Horizon","RC1458 Forest Infill","RC1436 Horizon"}){
 var root=GameObject.Find(name);if(!root)continue;
 foreach(Transform tree in root.transform){
 if(!tree.name.StartsWith("Infill tree ")&&!tree.name.StartsWith("Horizon tree "))continue;
 if(tree.GetComponent<LODGroup>()||tree.GetComponentInChildren<Collider>()||tree.GetComponentInChildren<Animator>()||tree.GetComponentInChildren<Rigidbody>())continue;
 var renderers=tree.GetComponentsInChildren<MeshRenderer>();
 if(renderers.Length==0)continue;
 var lod=tree.gameObject.AddComponent<LODGroup>();
 lod.fadeMode=LODFadeMode.None;
 lod.SetLODs(new[]{new LOD(.012f,renderers)});
 lod.RecalculateBounds();count++;
 }
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 Debug.Log("RC146.1 distant tree culling groups: "+count+" | "+path);
 }
}
}