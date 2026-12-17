using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Atmosphere1193 {
 [MenuItem("Colares/RC119.3 - Environmental Horror")]
 public static void Run(){var scene=SceneManager.GetActiveScene();var sites=GameObject.Find("RC119 Abandoned locations");if(!sites||sites.transform.childCount==0||string.IsNullOrEmpty(scene.path)){Debug.LogError("Install RC119 first.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;const string folder="Assets/Colares/Generated/RC1193";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1193");var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1193.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);sites=GameObject.Find("RC119 Abandoned locations");var old=GameObject.Find("RC1193 Environmental horror");if(old)Object.DestroyImmediate(old);var root=new GameObject("RC1193 Environmental horror");var system=root.AddComponent<Colares.AbandonedAtmosphere1193>();var locations=new List<Transform>();var lamps=new List<Light>();foreach(Transform site in sites.transform){locations.Add(site);var g=new GameObject("Dim ambient lamp");g.transform.SetParent(root.transform,false);g.transform.position=site.TransformPoint(new Vector3(0,2.5f,1.8f));var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(.85f,.64f,.39f);l.range=5;l.intensity=.65f;l.shadows=LightShadows.None;lamps.Add(l);}system.sites=locations.ToArray();system.lamps=lamps.ToArray();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC119.3 installed: "+path);}
}
}