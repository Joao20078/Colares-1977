using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Optimize146 {
 [MenuItem("Colares/RC146.0 - Performance and Stability Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC081 Natural terrain"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC146";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC146");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC146.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var names=new HashSet<string>{"RC1458 Forest Infill","RC1458 Horizon","RC1472 Architecture","RC1436 Horizon","RC1453 Undergrowth","RC145 Joinery","RC1451 Porch","RC1455 Interior","RC1454 Waterfront details"};
 int count=0,materials=0;var mats=new HashSet<Material>();
 foreach(var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(tr.gameObject.scene!=scene||!names.Contains(tr.name))continue;
 foreach(var mf in tr.GetComponentsInChildren<MeshFilter>(true)){
 var mr=mf.GetComponent<MeshRenderer>();if(!mr||!mf.sharedMesh||!mf.gameObject.activeInHierarchy||mf.GetComponentInParent<Animator>()||mf.GetComponentInParent<Rigidbody>()||mf.GetComponentInParent<Colares.VillageResident10>()||mf.GetComponentInParent<Colares.InteractiveProp17>()||mf.GetComponentInParent<Colares.CanoeMotion25>())continue;
 var flags=GameObjectUtility.GetStaticEditorFlags(mf.gameObject);GameObjectUtility.SetStaticEditorFlags(mf.gameObject,flags|StaticEditorFlags.BatchingStatic);count++;
 foreach(var mat in mr.sharedMaterials)if(mat)mats.Add(mat);
 }}
 materials=mats.Count;
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC146.0 static batching candidates: "+count+" | shared materials: "+materials+" | "+path);
 }
}
}