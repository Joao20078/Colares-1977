using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Colares.EditorTools {
public static class AmazonAtmosphere08 {
 [MenuItem("Colares/RC08.0 - Correct Lighting and Atmosphere")]
 public static void Upgrade(){
  var scene=SceneManager.GetActiveScene();
  if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open a saved Amazon World scene.");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  const string folder="Assets/Colares/Generated/RC08";
  if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC08");
  string copy=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC08.unity");
  if(!EditorSceneManager.SaveScene(scene,copy,true))return;
  scene=EditorSceneManager.OpenScene(copy);
  RenderSettings.ambientMode=AmbientMode.Trilight;
  RenderSettings.ambientSkyColor=new Color(.24f,.30f,.39f);
  RenderSettings.ambientEquatorColor=new Color(.16f,.20f,.23f);
  RenderSettings.ambientGroundColor=new Color(.10f,.12f,.09f);
  RenderSettings.reflectionIntensity=.15f;
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
  RenderSettings.fogStartDistance=35;RenderSettings.fogEndDistance=170;
  RenderSettings.fogColor=new Color(.065f,.10f,.14f);
  foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){
   if(l.gameObject.scene!=scene)continue;
   if(l.type==LightType.Directional){l.intensity=.65f;l.color=new Color(.62f,.74f,1);l.shadows=LightShadows.Soft;l.shadowStrength=.8f;}
   else if(l.type==LightType.Point){l.intensity=Mathf.Clamp(l.intensity,.5f,1.8f);l.range=Mathf.Min(l.range,10);}
  }
  var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
  if(shader!=null){
   string path=folder+"/CorrectedFoliage.mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
   if(mat==null){mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);}
   mat.color=new Color(.10f,.23f,.075f);
   if(mat.HasProperty("_Smoothness"))mat.SetFloat("_Smoothness",0);
   if(mat.HasProperty("_Glossiness"))mat.SetFloat("_Glossiness",0);
   foreach(var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
    if(renderer.gameObject.scene!=scene)continue;
    string n=renderer.name.ToLowerInvariant();
    if(n=="leaves"||n=="crown"||n=="forest ground plants"||n=="canopy"){renderer.sharedMaterial=mat;renderer.shadowCastingMode=ShadowCastingMode.TwoSided;}
   }
   EditorUtility.SetDirty(mat);
  }
  foreach(var camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)){
   if(camera.gameObject.scene!=scene)continue;
   camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=RenderSettings.fogColor;
  }
  QualitySettings.shadowDistance=65;
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  Debug.Log("RC08 atmosphere saved: "+copy);
 }
}
}
