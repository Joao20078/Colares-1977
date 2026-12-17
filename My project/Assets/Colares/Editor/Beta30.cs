using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Text;
namespace Colares.EditorTools {
public static class Beta30 {
 const string Folder="Assets/Colares/Generated/RC30";
 [MenuItem("Colares/RC30.0 - Prepare Beta")]
 public static void Prepare(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC30");
 string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_Beta.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;EditorSceneManager.OpenScene(path);
 EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};PlayerSettings.productName="COLARES 1977";PlayerSettings.bundleVersion="0.30.0-beta";AssetDatabase.SaveAssets();Audit();
 }
 [MenuItem("Colares/RC30.0 - Audit Beta")]
 public static void Audit(){Check();}
 static int Check(){
 var scene=SceneManager.GetActiveScene();var report=new StringBuilder("COLARES RC30 audit\n"+scene.path+"\n");int errors=0,objects=0;
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){objects++;int n=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);if(n>0){errors+=n;report.AppendLine("Missing script: "+t.name);}foreach(var rr in t.GetComponents<Renderer>())foreach(var m in rr.sharedMaterials)if(!m||!m.shader||!m.shader.isSupported){errors++;report.AppendLine("Material/shader: "+t.name);}}
 if(!Camera.main){errors++;report.AppendLine("Missing main camera");}if(!Object.FindFirstObjectByType<CharacterController>()){errors++;report.AppendLine("Missing player controller");}
 var inv=Object.FindFirstObjectByType<Colares.Investigation11>();if(!inv||inv.evidence==null||inv.titles==null||inv.descriptions==null||inv.evidence.Length!=inv.titles.Length||inv.evidence.Length!=inv.descriptions.Length){errors++;report.AppendLine("Invalid investigation arrays");}
 var extra=Object.FindFirstObjectByType<Colares.StoryExpansion19>();if(!extra||extra.clues==null||extra.titles==null||extra.notes==null||extra.clues.Length!=extra.titles.Length||extra.clues.Length!=extra.notes.Length){errors++;report.AppendLine("Invalid expansion arrays");}
 foreach(string key in new[]{"seu_bento","dona_celina","raimundo","luzia","antonio","francisca"})if(!Resources.Load<AudioClip>("Colares/Voices/"+key))report.AppendLine("Optional voice missing: "+key);
 for(int i=1;i<=3;i++)if(!Resources.Load<AudioClip>("Colares/Radio/boletim_0"+i))report.AppendLine("Optional radio missing: "+i);
 report.AppendLine("Objects: "+objects+" | Blocking issues: "+errors);Directory.CreateDirectory("QA");File.WriteAllText("QA/RC30-Audit.txt",report.ToString());Debug.Log(report.ToString());return errors;
 }
 [MenuItem("Colares/RC30.0 - Build Windows Beta")]
 public static void Build(){var scene=SceneManager.GetActiveScene();if(!scene.path.StartsWith(Folder+"/")){Debug.LogError("Prepare Beta first.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()||Check()>0)return;string dir=EditorUtility.SaveFolderPanel("Windows Beta destination","","Colares-Beta");if(string.IsNullOrEmpty(dir))return;var result=BuildPipeline.BuildPlayer(new[]{scene.path},Path.Combine(dir,"Colares1977.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);File.WriteAllText("QA/RC30-Build.txt",result.summary.result+" | Errors: "+result.summary.totalErrors+" | Warnings: "+result.summary.totalWarnings);Debug.Log(result.summary.result);}
}
}