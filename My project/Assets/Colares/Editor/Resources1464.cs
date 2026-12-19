using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Resources1464 {
 [MenuItem("Colares/RC146.4 - Memory and Resource Optimization")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC05 Natural forest")){Debug.LogWarning("Open the village scene first.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1464";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1464");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1464.unity");
 if(!EditorSceneManager.SaveScene(scene,path,true))return;
 scene=EditorSceneManager.OpenScene(path);
 var canonical=new Dictionary<string,Material>();
 int replaced=0,slots=0;
 foreach(string name in new[]{"RC1458 Horizon","RC1458 Forest Infill","RC1436 Horizon"}){
 var root=GameObject.Find(name);if(!root)continue;
 foreach(var mr in root.GetComponentsInChildren<MeshRenderer>(true)){
 if(mr.GetComponentInParent<Animator>()||mr.GetComponentInParent<Rigidbody>()||mr.HasPropertyBlock())continue;
 var mats=mr.sharedMaterials;bool changed=false;
 for(int i=0;i<mats.Length;i++){
 var m=mats[i];if(!m||!AssetDatabase.Contains(m))continue;
 // Exact serialized equality only; retain names and all shader properties.
 string key=EditorJsonUtility.ToJson(m);slots++;
 if(canonical.TryGetValue(key,out var existing)){if(existing!=m){mats[i]=existing;changed=true;replaced++;}}
 else canonical.Add(key,m);
 }
 if(changed)mr.sharedMaterials=mats;
 }}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 Debug.Log("RC146.4 inspected material slots: "+slots+" | reused references: "+replaced+" | unique serialized materials: "+canonical.Count+" | "+path);
 }
}
}