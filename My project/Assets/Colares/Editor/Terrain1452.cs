using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Terrain1452 {
 [MenuItem("Colares/RC145.2 - Terrain and Roads Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var horizon=GameObject.Find("RC1436 Horizon");var ground=GameObject.Find("RC081 Natural terrain");
 if(!horizon||!ground||string.IsNullOrEmpty(scene.path)){Debug.LogWarning("Execute RC143.6 primeiro na cena principal.");return;}
 var renderer=ground.GetComponent<Renderer>();if(!renderer||!renderer.sharedMaterial)return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1452";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1452");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1452.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 ground=GameObject.Find("RC081 Natural terrain");var mat=ground.GetComponent<Renderer>().sharedMaterial;
 var old=GameObject.Find("RC1452 Terrain Connections");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC1452 Terrain Connections");
 Strip(root.transform,"Eastern seam",new Rect(251,-90,6,150),mat);
 Strip(root.transform,"Southern seam",new Rect(-20,-102,277,14),mat);
 Strip(root.transform,"Southeast corner",new Rect(253,-190,92,82),mat);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC145.2: terrain connection strips installed. "+path);
 }
 static void Strip(Transform root,string name,Rect area,Material mat){
 var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(root,false);g.transform.position=new Vector3(area.center.x,-.68f,area.center.y);g.transform.localScale=new Vector3(area.width,1,area.height);g.GetComponent<Renderer>().sharedMaterial=mat;g.isStatic=true;
 }
}
}