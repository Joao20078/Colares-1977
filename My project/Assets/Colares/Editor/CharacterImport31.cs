using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class CharacterImport31 {
 [MenuItem("Colares/RC31.0 - Import Resident Models")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC31";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC31");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC31.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 int count=0;
 foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){
 string key=n.residentName.ToLowerInvariant().Replace(" ","_").Replace("ô","o");
 var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Colares/Characters/RC31/"+key+".fbx");if(!model){Debug.LogWarning("Missing model: "+key);continue;}
 var instance=PrefabUtility.InstantiatePrefab(model,scene) as GameObject;if(!instance)continue;
 instance.transform.SetParent(n.transform,false);instance.transform.localPosition=Vector3.zero;instance.transform.localRotation=Quaternion.identity;instance.transform.localScale=Vector3.one;
 var animator=instance.GetComponentInChildren<Animator>();if(!animator||!animator.avatar||!animator.avatar.isValid||!animator.avatar.isHuman){Object.DestroyImmediate(instance);Debug.LogWarning("Invalid humanoid avatar: "+key);continue;}
 animator.applyRootMotion=false;
 foreach(var rr in n.GetComponentsInChildren<Renderer>(true))if(!rr.transform.IsChildOf(instance.transform))rr.enabled=false;
 var old=n.GetComponent<Colares.ResidentAnimation14>();if(old)old.enabled=false;
 n.leftLeg=n.rightLeg=n.leftArm=n.rightArm=null;
 var driver=n.gameObject.AddComponent<Colares.ResidentAnimator31>();driver.animator=animator;count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC31 imported: "+count+" | "+path);
 }
}
}