using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Island1456 {
 [MenuItem("Colares/RC145.6 - Amazon Island and Water Overhaul")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var river=GameObject.Find("River");var ground=GameObject.Find("RC081 Natural terrain");
 if(!river||!ground||string.IsNullOrEmpty(scene.path)){Debug.LogWarning("Abra a cena principal com o rio e terreno.");return;}
 var rr=river.GetComponent<Renderer>();if(!rr||!rr.sharedMaterial)return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1456";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1456");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1456.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 river=GameObject.Find("River");rr=river.GetComponent<Renderer>();var mat=rr.sharedMaterial;float y=rr.bounds.max.y-.035f;
 var old=GameObject.Find("RC1456 Island Water");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC1456 Island Water");
 // Water lies below the existing river surface and land; it does not replace the original river.
 var water=GameObject.CreatePrimitive(PrimitiveType.Plane);water.name="Continuous horizon water";water.transform.SetParent(root.transform,false);water.transform.position=new Vector3(100,y,35);water.transform.localScale=new Vector3(160,1,160);var wr=water.GetComponent<MeshRenderer>();wr.sharedMaterial=mat;wr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;Object.DestroyImmediate(water.GetComponent<Collider>());
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC145.6 water horizon installed at "+y+" | "+path);
 }
}
}