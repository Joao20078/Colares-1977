using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public sealed class CharacterImport1291 : EditorWindow {
 Colares.VillageResident10 resident; GameObject prefab; RuntimeAnimatorController controller; float scale=1; float yaw=0;
 [MenuItem("Colares/RC129.1 - Character Import Manager")]
 static void Open(){GetWindow<CharacterImport1291>("Character Import");}
 void OnGUI(){
 EditorGUILayout.HelpBox("Select a resident in the active scene, a humanoid prefab and an Animator Controller with a Float Speed parameter.",MessageType.Info);
 resident=(Colares.VillageResident10)EditorGUILayout.ObjectField("Resident",resident,typeof(Colares.VillageResident10),true);
 prefab=(GameObject)EditorGUILayout.ObjectField("Humanoid prefab",prefab,typeof(GameObject),false);
 controller=(RuntimeAnimatorController)EditorGUILayout.ObjectField("Controller",controller,typeof(RuntimeAnimatorController),false);
 scale=EditorGUILayout.Slider("Scale",scale,.1f,3f);yaw=EditorGUILayout.Slider("Yaw",yaw,-180,180);
 using(new EditorGUI.DisabledScope(!resident||!prefab||!controller||EditorApplication.isPlayingOrWillChangePlaymode)){if(GUILayout.Button("Install into scene copy"))Install();}
 }
 void Install(){
 var scene=SceneManager.GetActiveScene();if(resident.gameObject.scene!=scene||string.IsNullOrEmpty(scene.path))return;
 var source=prefab.GetComponentInChildren<Animator>(true);if(!source||!source.avatar||!source.avatar.isValid||!source.avatar.isHuman){EditorUtility.DisplayDialog("Colares","Prefab requires a valid humanoid Avatar.","OK");return;}
 if(resident.GetComponent<Colares.HumanoidResident129>()){EditorUtility.DisplayDialog("Colares","Resident already has a humanoid bridge.","OK");return;}
 var probe=new GameObject("Controller validation");var test=probe.AddComponent<Animator>();test.runtimeAnimatorController=controller;bool valid=false;foreach(var p in test.parameters)if(p.name=="Speed"&&p.type==AnimatorControllerParameterType.Float)valid=true;DestroyImmediate(probe);
 if(!valid){EditorUtility.DisplayDialog("Colares","Controller requires Float Speed.","OK");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string root="Assets/Colares/Generated";if(!AssetDatabase.IsValidFolder(root))AssetDatabase.CreateFolder("Assets/Colares","Generated");if(!AssetDatabase.IsValidFolder(root+"/RC1291"))AssetDatabase.CreateFolder(root,"RC1291");
 string path=AssetDatabase.GenerateUniqueAssetPath(root+"/RC1291/Colares_RC1291.unity");
 var id=GlobalObjectId.GetGlobalObjectIdSlow(resident);if(!EditorSceneManager.SaveScene(scene,path,true))return;
 var originalName=resident.residentName;scene=EditorSceneManager.OpenScene(path);resident=null;foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None))if(n.gameObject.scene==scene&&n.residentName==originalName){if(resident){Debug.LogError("Duplicate resident name.");return;}resident=n;}if(!resident)return;
 var old=resident.GetComponentsInChildren<Renderer>(true);var visual=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);if(!visual)return;visual.transform.SetParent(resident.transform,false);visual.transform.localPosition=Vector3.zero;visual.transform.localRotation=Quaternion.Euler(0,yaw,0);visual.transform.localScale=Vector3.one*scale;
 var anim=visual.GetComponentInChildren<Animator>(true);anim.runtimeAnimatorController=controller;anim.applyRootMotion=false;
 var bridge=resident.gameObject.AddComponent<Colares.HumanoidResident129>();bridge.animator=anim;bridge.importedVisual=visual;bridge.legacyRenderers=old;visual.SetActive(false);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC129.1 installed: "+path+"; enter Play Mode to validate.");
 }
}
}