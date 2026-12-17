using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Text;
namespace Colares.EditorTools {
public static class Stability441 {
 static string PathOf(Transform t){return t.parent?PathOf(t.parent)+"/"+t.name:t.name;}
 [MenuItem("Colares/RC44.2 - Audit Missing Scripts")]
 public static void Audit(){var scene=SceneManager.GetActiveScene();var sb=new StringBuilder();sb.AppendLine("Scene: "+scene.path);int count=0;foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){int n=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);if(n==0)continue;count+=n;sb.AppendLine(PathOf(t)+" | missing: "+n);Debug.LogWarning("Missing scripts: "+PathOf(t),t.gameObject);}sb.AppendLine("Total missing: "+count);System.IO.Directory.CreateDirectory("QA");System.IO.File.WriteAllText("QA/RC44.2-MissingScripts.txt",sb.ToString());Debug.Log(sb.ToString());}
 [MenuItem("Colares/RC44.2 - Repair Known Components")]
 public static void Repair(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;const string folder="Assets/Colares/Generated/RC442";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC442");var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC442.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);int repaired=0;foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){if(t.name=="RC10 Living Village"&&!t.GetComponent<Colares.VillageDialogue10>()){t.gameObject.AddComponent<Colares.VillageDialogue10>();repaired++;}if(t.name=="RC17 Interactions"&&!t.GetComponent<Colares.Interaction17>()){var sys=t.gameObject.AddComponent<Colares.Interaction17>();sys.view=Camera.main;if(sys.view){var lamp=sys.view.transform.Find("RC17 Flashlight");if(lamp)sys.flashlight=lamp.GetComponent<Light>();}repaired++;}}EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("Known components added: "+repaired+". Unknown missing scripts preserved.");Audit();}
}
}