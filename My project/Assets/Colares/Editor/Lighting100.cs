using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Lighting100 {
 const string Folder="Assets/Colares/Generated/RC100";
 static Color Hex(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
 [MenuItem("Colares/RC100.0 - Cinematic Lighting Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("Village homes")){Debug.LogError("Open latest Colares scene");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC100");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC100.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=Hex("#465D60");RenderSettings.ambientEquatorColor=Hex("#293B38");RenderSettings.ambientGroundColor=Hex("#202A25");
 RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=Hex("#192825");RenderSettings.fogStartDistance=9;RenderSettings.fogEndDistance=58;
 var weather=Object.FindFirstObjectByType<Colares.AtmosphericWeather26>();int lamps=0;
 foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){if(l.gameObject.scene!=scene)continue;
 if(l.type==LightType.Directional&&(l.name.ToLowerInvariant().Contains("moon")||(weather&&weather.moon==l))){l.color=Hex("#9ABDBD");l.intensity=.38f;l.shadows=LightShadows.Soft;}
 if(l.type==LightType.Point&&(l.name.ToLowerInvariant().Contains("lantern")||l.name.ToLowerInvariant().Contains("interior")||l.name.ToLowerInvariant().Contains("lamp"))){l.color=Hex("#E8A84C");l.intensity=Mathf.Clamp(l.intensity,1.8f,3.2f);l.range=Mathf.Clamp(l.range,7,11);lamps++;}}
 var old=GameObject.Find("RC100 Cinematic volume");if(old)Object.DestroyImmediate(old);
 var profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Cinematic.asset"));
 var tone=profile.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.Neutral);
 var color=profile.Add<ColorAdjustments>(true);color.contrast.Override(12);color.saturation.Override(-15);color.colorFilter.Override(Hex("#E6F0EC"));
 var bloom=profile.Add<Bloom>(true);bloom.threshold.Override(1.1f);bloom.intensity.Override(.28f);
 var vignette=profile.Add<Vignette>(true);vignette.intensity.Override(.22f);vignette.smoothness.Override(.6f);
 foreach(var c in profile.components)AssetDatabase.AddObjectToAsset(c,profile);
 var volume=new GameObject("RC100 Cinematic volume").AddComponent<Volume>();volume.isGlobal=true;volume.priority=100;volume.sharedProfile=profile;
 var cam=Camera.main;if(cam){cam.backgroundColor=RenderSettings.fogColor;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC100 updated "+lamps+" lamps: "+path);
 }
}
}