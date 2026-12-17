using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Text;
namespace Colares.EditorTools {
public static class Beta105 {
 const string Folder="Assets/Colares/Generated/RC105";
 static string Hierarchy(Transform t)=>t.parent?Hierarchy(t.parent)+"/"+t.name:t.name;
 [MenuItem("Colares/RC105.0 - Prepare Beta Visual Remastered")]
 public static void Prepare(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village")){Debug.LogError("Open the latest Colares scene.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC105");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC105.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;EditorSceneManager.OpenScene(path);Audit();}
 [MenuItem("Colares/RC105.0 - Audit Release")]
 public static void Audit(){Check();}
 static int Check(){var scene=SceneManager.GetActiveScene();var report=new StringBuilder("COLARES RC105 release audit\n"+scene.path+"\nUnity: "+Application.unityVersion+"\n");int errors=0,objects=0,renderers=0,lights=0;
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){objects++;lights+=t.GetComponents<Light>().Length;int n=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);if(n>0){errors+=n;report.AppendLine("Missing script: "+Hierarchy(t)+" ("+n+")");}foreach(var rr in t.GetComponents<Renderer>()){renderers++;foreach(var m in rr.sharedMaterials)if(!m||!m.shader||!m.shader.isSupported){errors++;report.AppendLine("Invalid material: "+Hierarchy(t));}}}
 if(Camera.main&&!Camera.main.enabled){errors++;report.AppendLine("Main camera disabled in saved scene");}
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
 var archive=Object.FindFirstObjectByType<Colares.OptionalArchive68>();if(!archive||archive.documents==null||archive.titles==null||archive.notes==null||archive.documents.Length!=3||archive.titles.Length!=3||archive.notes.Length!=3){errors++;report.AppendLine("Invalid optional archive arrays");}else foreach(var d in archive.documents)if(!d){errors++;report.AppendLine("Missing optional document");}
 if(!Object.FindFirstObjectByType<Colares.AtmosphericWeather26>()){errors++;report.AppendLine("Missing dynamic weather");}
 if(!Object.FindFirstObjectByType<Colares.AmazonAudio09>()){errors++;report.AppendLine("Missing ambient audio");}
 if(!Object.FindFirstObjectByType<Colares.Interaction17>()){errors++;report.AppendLine("Missing interactions");}
 if(!GameObject.Find("RC57 Northern trails")){errors++;report.AppendLine("Missing northern trails");}
 foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true)){if(!t.gameObject.activeInHierarchy)continue;var mf=t.GetComponent<MeshFilter>();if(mf&&!mf.sharedMesh){errors++;report.AppendLine("Missing mesh: "+Hierarchy(t));}}
 var residents=Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None);if(residents.Length<6){errors++;report.AppendLine("Expected six residents; found "+residents.Length);}foreach(var resident in residents)if(string.IsNullOrWhiteSpace(resident.residentName)||string.IsNullOrWhiteSpace(resident.testimony)){errors++;report.AppendLine("Incomplete resident: "+Hierarchy(resident.transform));}
 var phenomena=Object.FindFirstObjectByType<Colares.Phenomena12>();if(phenomena&&(!phenomena.apparition||!phenomena.glow||phenomena.investigation!=inv)){errors++;report.AppendLine("Incomplete phenomenon references");}
 var cinematic=Object.FindFirstObjectByType<Colares.Cinematic15>();if(cinematic&&cinematic.investigation!=inv){errors++;report.AppendLine("Cinematic investigation reference mismatch");}
 foreach(string marker in new[]{"RC81 Porch","RC82 Period props","RC83 Period interiors","RC84 Forest floor"}){bool found=false;foreach(var root in scene.GetRootGameObjects()){foreach(var t in root.GetComponentsInChildren<Transform>(true))if(t.name==marker&&t.gameObject.activeInHierarchy){found=true;break;}if(found)break;}if(!found)report.AppendLine("Optional visual upgrade missing: "+marker);}
 foreach(string texture in new[]{"Wood_Aged","Roof_ClayTiles","Roof_RustedMetal","Forest_Soil","Wet_Mud","Tree_Bark","Concrete_Damp"}){var asset=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+texture+".png");if(!asset){errors++;report.AppendLine("Missing art texture: "+texture);}else report.AppendLine("Art texture: "+texture+" "+asset.width+"x"+asset.height);}
 foreach(string marker in new[]{"RC96 Structure","RC97 Tropical understory","RC98 Period details","RC100 Cinematic volume","RC101 Muddy roads"}){bool found=false;foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<Transform>(true))if(t.name==marker&&t.gameObject.activeInHierarchy)found=true;if(!found){errors++;report.AppendLine("Missing visual upgrade: "+marker);}}
 foreach(string folder in new[]{"RC95","RC96","RC97","RC98","RC99","RC100","RC101","RC102"})if(!AssetDatabase.IsValidFolder("Assets/Colares/Generated/"+folder)){errors++;report.AppendLine("Missing generated assets: "+folder);}
 var waterfront=GameObject.Find("RC07 Waterfront");if(waterfront)foreach(Transform boat in waterfront.transform){if(!boat.name.StartsWith("Fishing canoe"))continue;var hull=boat.Find("Curved wooden hull");var mf=hull?hull.GetComponent<MeshFilter>():null;if(!mf||!mf.sharedMesh||!AssetDatabase.GetAssetPath(mf.sharedMesh).StartsWith("Assets/Colares/Generated/RC99/")){errors++;report.AppendLine("Canoe not upgraded: "+boat.name);}}
 report.AppendLine("Visual QA: check flashlight beam, canoe water in Play and Scene, fog visibility of distant phenomena, porch clearance, hammock overlap, foliage LOD and muddy road flicker.");
 report.AppendLine("Manual QA required: new game, save/load, 16 main evidence + 3 optional documents, archive reset and persistence, dialogue, flashlight, photo album, PSX/VHS, cinematics, boundaries, F10 FPS, NPC obstacle detours, phenomenon attention, sprint and photo animations, ambient audio pause/resume, render target recovery, dossier selection.");
 for(int i=1;i<=3;i++)if(!Resources.Load<AudioClip>("Colares/Radio/boletim_0"+i))report.AppendLine("Optional radio audio missing: "+i);
 report.AppendLine("Objects: "+objects+" | Renderers: "+renderers+" | Lights: "+lights+" | Blocking issues: "+errors);Directory.CreateDirectory("QA");File.WriteAllText("QA/RC105-Audit.txt",report.ToString());Debug.Log(report.ToString());return errors;}
 [MenuItem("Colares/RC105.0 - Build Windows x64")]
 public static void Build(){if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)return;var scene=SceneManager.GetActiveScene();if(!scene.path.StartsWith(Folder+"/")){Debug.LogError("Prepare RC105 first.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()||Check()>0){Debug.LogError("Build blocked. Review QA/RC105-Audit.txt.");return;}if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64)){Debug.LogError("Windows build support unavailable.");return;}string dir=EditorUtility.SaveFolderPanel("RC105 Windows destination","","Colares-RC105");if(string.IsNullOrEmpty(dir))return;var previousName=PlayerSettings.productName;var previousVersion=PlayerSettings.bundleVersion;try{PlayerSettings.productName="COLARES 1977";PlayerSettings.bundleVersion="0.105.0-beta";var result=BuildPipeline.BuildPlayer(new[]{scene.path},Path.Combine(dir,"Colares1977.exe"),BuildTarget.StandaloneWindows64,BuildOptions.None);File.WriteAllText("QA/RC105-Build.txt",result.summary.result+" | Errors: "+result.summary.totalErrors+" | Warnings: "+result.summary.totalWarnings+" | Bytes: "+result.summary.totalSize);Debug.Log(result.summary.result);}finally{PlayerSettings.productName=previousName;PlayerSettings.bundleVersion=previousVersion;}}
}
}