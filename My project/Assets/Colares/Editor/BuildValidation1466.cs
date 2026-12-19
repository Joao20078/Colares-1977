using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
namespace Colares.EditorTools {
public static class BuildValidation1466 {
 [MenuItem("Colares/RC146.6 - Build Validation")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||!scene.isLoaded){Debug.LogError("Open a saved game scene.");return;}
 if(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode){Debug.LogWarning("Exit Play Mode and wait for compilation.");return;}
 int missing=0,players=0;
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){
 missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
 if(t.gameObject.activeInHierarchy&&t.GetComponent<Colares.FoundationPlayer>())players++;
 }
 if(missing>0||players!=1){Debug.LogError("Build blocked: missing scripts="+missing+" | active players="+players);return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!EditorUtility.DisplayDialog("RC146.6","Build the current scene for Windows x64? This is a QA build, not a final release.","Build","Cancel"))return;
 var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../Builds/RC1466"));Directory.CreateDirectory(folder);
 var options=new BuildPlayerOptions{scenes=new[]{scene.path},locationPathName=Path.Combine(folder,"Colares1977.exe"),target=BuildTarget.StandaloneWindows64,options=BuildOptions.None};
 var report=BuildPipeline.BuildPlayer(options);
 string result="Result: "+report.summary.result+" | Errors: "+report.summary.totalErrors+" | Warnings: "+report.summary.totalWarnings+" | Bytes: "+report.summary.totalSize;
 File.WriteAllText(Path.Combine(folder,"BuildReport.txt"),result);
 Debug.Log(result);
 }
}
}