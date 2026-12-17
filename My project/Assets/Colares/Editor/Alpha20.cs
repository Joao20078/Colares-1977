using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;
using System.Text;
namespace Colares.EditorTools {
public static class Alpha20 {
 const string Folder="Assets/Colares/Generated/RC20";
 [MenuItem("Colares/RC20.0 - Prepare Alpha")]
 public static void Prepare(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC19 Story Expansion")){Debug.LogWarning("Open RC19 scene first.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC20");
 string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_Alpha.unity");
 if(!EditorSceneManager.SaveScene(scene,path,true))return;
 scene=EditorSceneManager.OpenScene(path);
 int optimized=0;
 foreach(var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
 if(renderer.gameObject.scene!=scene||renderer.GetComponentInParent<Rigidbody>()||renderer.GetComponentInParent<MonoBehaviour>())continue;
 if(renderer.name=="Canopy"||renderer.name=="Trunk"){renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;optimized++;}
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
 PlayerSettings.productName="COLARES 1977";PlayerSettings.bundleVersion="0.20.0-alpha";
 AssetDatabase.SaveAssets();Debug.Log("RC20 prepared; vegetation renderers adjusted: "+optimized);Audit();
 }
 [MenuItem("Colares/RC20.0 - Audit Active Scene")]
 public static void Audit(){
 var scene=SceneManager.GetActiveScene();var report=new StringBuilder();
 report.AppendLine("COLARES 1977 | RC20 audit");report.AppendLine(scene.path);
 int objects=0,missing=0,renderers=0,colliders=0,lights=0;
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){
 objects++;int n=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);missing+=n;
 if(n>0)report.AppendLine("Missing script: "+t.name+" ("+n+")");
 renderers+=t.GetComponents<Renderer>().Length;colliders+=t.GetComponents<Collider>().Length;lights+=t.GetComponents<Light>().Length;
 foreach(var rr in t.GetComponents<Renderer>())if(rr.sharedMaterials.Any(m=>m==null||m.shader==null||m.shader.name=="Hidden/InternalErrorShader"))report.AppendLine("Material issue: "+t.name);
 }
 report.AppendLine($"Objects: {objects}; renderers: {renderers}; colliders: {colliders}; lights: {lights}; missing scripts: {missing}");
 foreach(string name in new[]{"RC03 Amazon village","RC18 World Expansion","RC19 Story Expansion"})if(!GameObject.Find(name))report.AppendLine("Missing root: "+name);
 if(!Camera.main)report.AppendLine("No main camera");
 if(!Object.FindFirstObjectByType<CharacterController>())report.AppendLine("No CharacterController");
 Directory.CreateDirectory("QA");File.WriteAllText("QA/RC20-Audit.txt",report.ToString());Debug.Log(report.ToString());
 }
 [MenuItem("Colares/RC20.0 - Build Windows Alpha")]
 public static void Build(){
 var scene=SceneManager.GetActiveScene();if(!scene.path.StartsWith(Folder+"/")){Debug.LogError("Prepare and open RC20 first.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0){Debug.LogError("Build blocked: missing script on "+t.name);return;}
 string dir=EditorUtility.SaveFolderPanel("Choose Windows build directory","","Colares-Alpha");if(string.IsNullOrEmpty(dir))return;
 var result=BuildPipeline.BuildPlayer(new[]{scene.path},Path.Combine(dir,"Colares1977.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);
 Directory.CreateDirectory("QA");File.WriteAllText("QA/RC20-Build.txt",result.summary.result+" | Errors: "+result.summary.totalErrors+" | Warnings: "+result.summary.totalWarnings);
 Debug.Log("RC20 build: "+result.summary.result);
 }
}
}
