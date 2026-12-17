using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class WeatherSetup26 {
 [MenuItem("Colares/RC26.0 - Install Atmospheric Weather")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.AmazonWeather082>()){Debug.LogWarning("Open a scene with RC08.2 weather.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC26";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC26");
 string path=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC26.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var old=Object.FindFirstObjectByType<Colares.AmazonWeather082>();old.enabled=false;
 var root=new GameObject("RC26 Atmospheric Weather");var w=root.AddComponent<Colares.AtmosphericWeather26>();w.rain=old.rain;w.moon=old.moon;
 var flash=new GameObject("Storm lightning");flash.transform.SetParent(root.transform,false);flash.transform.rotation=Quaternion.Euler(45,130,0);var l=flash.AddComponent<Light>();l.type=LightType.Directional;l.color=new Color(.67f,.78f,1);l.intensity=0;l.shadows=LightShadows.None;w.lightning=l;
 if(w.rain){var main=w.rain.main;main.maxParticles=3500;main.simulationSpace=ParticleSystemSimulationSpace.World;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC26 weather installed: "+path);
 }
}
}