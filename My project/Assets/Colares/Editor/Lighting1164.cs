using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Lighting1164 {
 const string Folder="Assets/Colares/Generated/RC1164";
 static Color Hex(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
 [MenuItem("Colares/RC116.4 - Cinematic Atmosphere Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")){Debug.LogError("Open latest Colares scene");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1164");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1164.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=Hex("#53696D");RenderSettings.ambientEquatorColor=Hex("#344744");RenderSettings.ambientGroundColor=Hex("#29352D");
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=Hex("#253B3C");RenderSettings.fogStartDistance=16;RenderSettings.fogEndDistance=85;
 var weather=Object.FindFirstObjectByType<Colares.AtmosphericWeather26>();int lamps=0;
 foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){if(l.gameObject.scene!=scene)continue;
 if(l.type==LightType.Directional&&(l.name.ToLowerInvariant().Contains("moon")||(weather&&weather.moon==l))){l.color=Hex("#9ABDBD");l.intensity=.55f;l.shadows=LightShadows.Soft;}
 if(l.type==LightType.Point&&(l.name.ToLowerInvariant().Contains("lantern")||l.name.ToLowerInvariant().Contains("interior")||l.name.ToLowerInvariant().Contains("lamp"))){l.color=Hex("#FFD19A");l.intensity=Mathf.Clamp(l.intensity,1.5f,2.8f);l.range=Mathf.Clamp(l.range,6,9);lamps++;}}
 var old=GameObject.Find("RC1164 Cinematic volume");var previous=GameObject.Find("RC100 Cinematic volume");if(previous)previous.SetActive(false);if(old)Object.DestroyImmediate(old);
 var profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Cinematic.asset"));
 var tone=profile.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.Neutral);
 var color=profile.Add<ColorAdjustments>(true);color.contrast.Override(7);color.saturation.Override(-10);color.colorFilter.Override(Hex("#E6F0EC"));
 var bloom=profile.Add<Bloom>(true);bloom.threshold.Override(1.1f);bloom.intensity.Override(.22f);
 var vignette=profile.Add<Vignette>(true);vignette.intensity.Override(.14f);vignette.smoothness.Override(.6f);
 foreach(var c in profile.components)AssetDatabase.AddObjectToAsset(c,profile);
 var volume=new GameObject("RC1164 Cinematic volume").AddComponent<Volume>();volume.isGlobal=true;volume.priority=116;volume.sharedProfile=profile;
 color.postExposure.Override(.15f);var cam=Camera.main;if(cam){cam.backgroundColor=RenderSettings.fogColor;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC1164 updated "+lamps+" lamps: "+path);
 }
}
}