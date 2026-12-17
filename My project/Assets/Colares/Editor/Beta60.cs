using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Text;
namespace Colares.EditorTools {
public static class Beta60 {
 const string Folder="Assets/Colares/Generated/RC60";
 static string Hierarchy(Transform t)=>t.parent?Hierarchy(t.parent)+"/"+t.name:t.name;
 [MenuItem("Colares/RC60.0 - Prepare Beta 2")]
 public static void Prepare(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village")){Debug.LogError("Open the latest Colares scene.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC60");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC60.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;EditorSceneManager.OpenScene(path);Audit();}
 [MenuItem("Colares/RC60.0 - Audit Release")]
 public static void Audit(){Check();}
 static int Check(){var scene=SceneManager.GetActiveScene();var report=new StringBuilder("COLARES RC60 release audit\n"+scene.path+"\nUnity: "+Application.unityVersion+"\n");int errors=0,objects=0,renderers=0,lights=0;
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){objects++;lights+=t.GetComponents<Light>().Length;int n=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);if(n>0){errors+=n;report.AppendLine("Missing script: "+Hierarchy(t)+" ("+n+")");}foreach(var rr in t.GetComponents<Renderer>()){renderers++;foreach(var m in rr.sharedMaterials)if(!m||!m.shader||!m.shader.isSupported){errors++;report.AppendLine("Invalid material: "+Hierarchy(t));}}}
 if(!Camera.main){errors++;report.AppendLine("Missing main camera");}
 var player=Object.FindFirstObjectByType<Colares.FoundationPlayer>();if(!player||!player.GetComponent<CharacterController>()){errors++;report.AppendLine("Missing player/controller");}
 var inv=Object.FindFirstObjectByType<Colares.Investigation11>();if(!inv||inv.evidence==null||inv.titles==null||inv.descriptions==null||inv.evidence.Length!=8||inv.titles.Length!=8||inv.descriptions.Length!=8){errors++;report.AppendLine("Invalid initial evidence arrays");}else foreach(var e in inv.evidence)if(!e){errors++;report.AppendLine("Null initial evidence");}
 var extra=Object.FindFirstObjectByType<Colares.StoryExpansion19>();if(!extra||extra.original!=inv||extra.clues==null||extra.titles==null||extra.notes==null||extra.clues.Length!=8||extra.titles.Length!=8||extra.notes.Length!=8){errors++;report.AppendLine("Invalid expansion references");}else foreach(var e in extra.clues)if(!e){errors++;report.AppendLine("Null expansion evidence");}
 if(!Object.FindFirstObjectByType<Colares.Menu16>()){errors++;report.AppendLine("Missing menu");}
 var retro=Object.FindFirstObjectByType<Colares.RetroDisplay36>();if(!retro||!retro.retroShader){errors++;report.AppendLine("Missing retro display/shader");}
 if(!Object.FindFirstObjectByType<Colares.VillageDialogue10>()){errors++;report.AppendLine("Missing dialogue component");}
 if(!Object.FindFirstObjectByType<Colares.Phenomena12>()){errors++;report.AppendLine("Missing phenomena");}
 if(!Object.FindFirstObjectByType<Colares.Cinematic15>()){errors++;report.AppendLine("Missing cinematics");}
 foreach(string rootName in new[]{"RC51 Environmental details","RC57 Northern trails"})if(!GameObject.Find(rootName))report.AppendLine("Optional scene upgrade missing: "+rootName);
 if(!GameObject.Find("RC18 World Expansion")){errors++;report.AppendLine("Missing northern district");}
 report.AppendLine("Manual QA required: new game, save/load, 16 evidence, dialogue, flashlight, photo album, PSX/VHS, cinematics, boundaries, F10 FPS.");
 for(int i=1;i<=3;i++)if(!Resources.Load<AudioClip>("Colares/Radio/boletim_0"+i))report.AppendLine("Optional radio audio missing: "+i);
 report.AppendLine("Objects: "+objects+" | Renderers: "+renderers+" | Lights: "+lights+" | Blocking issues: "+errors);Directory.CreateDirectory("QA");File.WriteAllText("QA/RC60-Audit.txt",report.ToString());Debug.Log(report.ToString());return errors;}
 [MenuItem("Colares/RC60.0 - Build Windows x64")]
 public static void Build(){if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;var scene=SceneManager.GetActiveScene();if(!scene.path.StartsWith(Folder+"/")){Debug.LogError("Prepare RC60 first.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()||Check()>0){Debug.LogError("Build blocked. Review QA/RC60-Audit.txt.");return;}if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64)){Debug.LogError("Windows build support unavailable.");return;}string dir=EditorUtility.SaveFolderPanel("RC60 Windows destination","","Colares-RC60");if(string.IsNullOrEmpty(dir))return;var previousName=PlayerSettings.productName;var previousVersion=PlayerSettings.bundleVersion;try{PlayerSettings.productName="COLARES 1977";PlayerSettings.bundleVersion="0.60.0-beta";var result=BuildPipeline.BuildPlayer(new[]{scene.path},Path.Combine(dir,"Colares1977.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);File.WriteAllText("QA/RC60-Build.txt",result.summary.result+" | Errors: "+result.summary.totalErrors+" | Warnings: "+result.summary.totalWarnings+" | Bytes: "+result.summary.totalSize);Debug.Log(result.summary.result);}finally{PlayerSettings.productName=previousName;PlayerSettings.bundleVersion=previousVersion;}}
}
}