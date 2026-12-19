using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class ResidentialLayout1481 {
 [MenuItem("Colares/RC148.1 - Residential Layout Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var district=GameObject.Find("RC18 World Expansion");if(!district||string.IsNullOrEmpty(scene.path)){Debug.LogWarning("Abra a cena atual de Colares.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1481";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1481");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1481.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 district=GameObject.Find("RC18 World Expansion");int changed=0,skipped=0;
 foreach(Transform h in district.transform){
 if(!h.name.StartsWith("Residencia norte ")||!h.Find("Floor")||!h.Find("Door lintel"))continue;
 float side=Mathf.Sign(h.position.x);if(Mathf.Abs(h.position.x)<10){skipped++;continue;}
 Quaternion desired=Quaternion.Euler(0,side*90,0);
 if(Quaternion.Angle(h.rotation,desired)<1)continue;
 // Keep all attached geometry, lights, doors and interior objects together.
 h.rotation=desired;changed++;
 }
 Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 Debug.Log("RC148.1 northern residences rotated: "+changed+" | skipped: "+skipped+" | "+path);
 }
}
}