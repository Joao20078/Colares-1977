using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class RiverSetup25 {
 [MenuItem("Colares/RC25.0 - Remaster River")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("River")||!GameObject.Find("RC07 Waterfront")){Debug.LogWarning("Open RC07 or later waterfront scene.");return;}
 var shader=Shader.Find("Colares/River25");if(!shader||!shader.isSupported){Debug.LogError("RC25 water shader unavailable; check URP.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC25";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC25");
 string path=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC25.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var river=GameObject.Find("River");var rr=river.GetComponent<Renderer>();if(rr){var m=new Material(shader);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(folder+"/River25.mat"));rr.sharedMaterial=m;}
 var motion=river.GetComponent<Colares.AmazonRiverMotion>();if(motion)motion.enabled=false;
 var root=GameObject.Find("RC07 Waterfront");int count=0;foreach(Transform child in root.transform){if(!child.name.StartsWith("Fishing canoe "))continue;if(!child.GetComponent<Colares.CanoeMotion25>())child.gameObject.AddComponent<Colares.CanoeMotion25>();count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC25 water installed; animated canoes: "+count+" | "+path);
 }
}
}