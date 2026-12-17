using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Graphics124 {
 const string Folder="Assets/Colares/Generated/RC124";
 static Color Hex(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
 [MenuItem("Colares/RC124.0 - Graphics Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")){Debug.LogError("Open latest Colares scene");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC124");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC124.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=Hex("#64777B");RenderSettings.ambientEquatorColor=Hex("#40534D");RenderSettings.ambientGroundColor=Hex("#303B32");
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=Hex("#293F43");RenderSettings.fogStartDistance=22;RenderSettings.fogEndDistance=105;
 var weather=Object.FindFirstObjectByType<Colares.AtmosphericWeather26>();int lamps=0;
 foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){if(l.gameObject.scene!=scene)continue;
 if(l.type==LightType.Directional&&(l.name.ToLowerInvariant().Contains("moon")||(weather&&weather.moon==l))){l.color=Hex("#9ABDBD");l.intensity=.68f;l.shadows=LightShadows.Soft;l.shadowStrength=.72f;l.shadowBias=.08f;l.shadowNormalBias=.35f;}
 if(l.type==LightType.Point&&(l.name.ToLowerInvariant().Contains("lantern")||l.name.ToLowerInvariant().Contains("interior")||l.name.ToLowerInvariant().Contains("lamp"))){l.color=Hex("#FFD19A");l.intensity=Mathf.Clamp(l.intensity,1.5f,2.8f);l.range=Mathf.Clamp(l.range,6,9);lamps++;}}
 var last=GameObject.Find("RC1164 Cinematic volume");if(last)last.SetActive(false);var old=GameObject.Find("RC124 Cinematic volume");var previous=GameObject.Find("RC100 Cinematic volume");if(previous)previous.SetActive(false);if(old)Object.DestroyImmediate(old);
 var profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Cinematic.asset"));
 var tone=profile.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.Neutral);
 var color=profile.Add<ColorAdjustments>(true);color.contrast.Override(5);color.saturation.Override(-10);color.colorFilter.Override(Hex("#E6F0EC"));
 var bloom=profile.Add<Bloom>(true);bloom.threshold.Override(1.5f);bloom.intensity.Override(.12f);
 var vignette=profile.Add<Vignette>(true);vignette.intensity.Override(.14f);vignette.smoothness.Override(.6f);
 foreach(var c in profile.components)AssetDatabase.AddObjectToAsset(c,profile);
 var volume=new GameObject("RC124 Cinematic volume").AddComponent<Volume>();volume.isGlobal=true;volume.priority=124;volume.sharedProfile=profile;
 color.postExposure.Override(0f);var player=Object.FindFirstObjectByType<Colares.FoundationPlayer>();var cam=player?player.GetComponentInChildren<Camera>():null;if(cam){cam.backgroundColor=RenderSettings.fogColor;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC124 updated "+lamps+" lamps: "+path);
 }
}
}