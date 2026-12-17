using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class RetroSetup36 {
 [MenuItem("Colares/RC36.0 - Install PSX Rendering")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Camera.main)return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC36";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC36");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC36.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var display=Object.FindFirstObjectByType<Colares.RetroDisplay36>();if(!display)display=new GameObject("RC36 PSX Display").AddComponent<Colares.RetroDisplay36>();
 display.retroShader=AssetDatabase.LoadAssetAtPath<Shader>("Assets/Colares/Retro36.shader");display.verticalResolution=240;
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC36 installed. F8 toggles retro display. "+path);
 }
}
}