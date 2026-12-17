using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class CinematicSetup15 {
 [MenuItem("Colares/RC15.0 - Install Cinematic Cutscenes")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.Investigation11>()){Debug.LogWarning("Open RC11 or later campaign scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC15";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC15");
 string copy=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC15.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC15 Cinematics");if(old)Object.DestroyImmediate(old);
 var system=new GameObject("RC15 Cinematics").AddComponent<Colares.Cinematic15>();
 system.investigation=Object.FindFirstObjectByType<Colares.Investigation11>();system.gameplay=Camera.main;
 system.villageCenter=Vector3.zero;
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC15 cinematics installed: "+copy);
 }
}
}
