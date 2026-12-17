using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class MenuSetup16 {
 [MenuItem("Colares/RC16.0 - Install Professional Menus")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.Investigation11>()){Debug.LogWarning("Open RC11 or later campaign scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC16";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC16");
 string copy=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC16.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC16 Menus");if(old)Object.DestroyImmediate(old);
 var menu=new GameObject("RC16 Menus").AddComponent<Colares.Menu16>();menu.investigation=Object.FindFirstObjectByType<Colares.Investigation11>();menu.gameplay=Camera.main;
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC16 menus installed: "+copy);
 }
}
}
