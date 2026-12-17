using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class Lighting24 {
 [MenuItem("Colares/RC24.0 - Cinematic Lighting")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village")){Debug.LogWarning("Open latest Colares scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC24";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC24");
 string path=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC24.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.15f,.21f,.28f);RenderSettings.ambientEquatorColor=new Color(.09f,.13f,.15f);RenderSettings.ambientGroundColor=new Color(.045f,.055f,.045f);
 RenderSettings.fog=true;RenderSettings.fogColor=new Color(.085f,.12f,.15f);RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogStartDistance=28;RenderSettings.fogEndDistance=145;
 int count=0;foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){
 if(l.gameObject.scene!=scene)continue;
 if(l.type==LightType.Directional){l.shadows=LightShadows.Soft;l.shadowStrength=.8f;l.shadowBias=.08f;l.shadowNormalBias=.35f;}
 else if(l.type==LightType.Point&&(l.name.ToLowerInvariant().Contains("interior")||l.name.ToLowerInvariant().Contains("lamp"))){l.color=new Color(1,.73f,.44f);l.range=Mathf.Clamp(l.range,3,9);l.intensity=Mathf.Clamp(l.intensity,.65f,2.2f);l.shadows=LightShadows.None;count++;}
 }
 // Configure URP through serialized properties to avoid a hard package dependency.
 var pipeline=GraphicsSettings.currentRenderPipeline;
 if(pipeline&&pipeline.GetType().Name.Contains("UniversalRenderPipelineAsset")){
 var copy=Object.Instantiate(pipeline);copy.name="Colares RC24 URP";AssetDatabase.CreateAsset(copy,AssetDatabase.GenerateUniqueAssetPath(folder+"/ColaresURP.asset"));
 var so=new SerializedObject(copy);
 SetFloat(so,"m_ShadowDistance",65);SetFloat(so,"m_RenderScale",1);SetInt(so,"m_MainLightShadowmapResolution",2048);SetInt(so,"m_ShadowCascadeCount",2);so.ApplyModifiedPropertiesWithoutUndo();
 QualitySettings.renderPipeline=copy;
 }
 var volumeType=System.Type.GetType("UnityEngine.Rendering.Volume, Unity.RenderPipelines.Core.Runtime");
 var profileType=System.Type.GetType("UnityEngine.Rendering.VolumeProfile, Unity.RenderPipelines.Core.Runtime");
 if(volumeType!=null&&profileType!=null){
 var old=GameObject.Find("RC24 Cinematic Volume");if(old)Object.DestroyImmediate(old);
 var go=new GameObject("RC24 Cinematic Volume");var vol=go.AddComponent(volumeType);var profile=ScriptableObject.CreateInstance(profileType);AssetDatabase.CreateAsset(profile,AssetDatabase.GenerateUniqueAssetPath(folder+"/NightProfile.asset"));
 var add=profileType.GetMethod("Add",new[]{typeof(System.Type),typeof(bool)});
 if(add!=null){Add(add,profile,"Bloom",new[]{"intensity","threshold"},new[]{.16f,1.2f});Add(add,profile,"ColorAdjustments",new[]{"contrast","saturation","postExposure"},new[]{12f,-12f,0f});Add(add,profile,"Vignette",new[]{"intensity","smoothness"},new[]{.16f,.45f});}
 var vs=new SerializedObject(vol);var global=vs.FindProperty("m_IsGlobal");if(global!=null)global.boolValue=true;var shared=vs.FindProperty("sharedProfile");if(shared!=null)shared.objectReferenceValue=profile;vs.ApplyModifiedPropertiesWithoutUndo();
 foreach(var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))foreach(var component in cam.GetComponents<Component>()){if(!component||!component.GetType().Name.Contains("UniversalAdditionalCameraData"))continue;var cs=new SerializedObject(component);var pp=cs.FindProperty("m_RenderPostProcessing");if(pp!=null){pp.boolValue=true;cs.ApplyModifiedPropertiesWithoutUndo();}}
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC24 lighting prepared; interior lights: "+count+" | "+path);
 }
 static void SetFloat(SerializedObject s,string n,float v){var p=s.FindProperty(n);if(p!=null&&p.propertyType==SerializedPropertyType.Float)p.floatValue=v;}
 static void SetInt(SerializedObject s,string n,int v){var p=s.FindProperty(n);if(p!=null&&(p.propertyType==SerializedPropertyType.Integer||p.propertyType==SerializedPropertyType.Enum))p.intValue=v;}
 static void Add(System.Reflection.MethodInfo add,ScriptableObject profile,string name,string[] keys,float[] values){
 var t=System.Type.GetType("UnityEngine.Rendering.Universal."+name+", Unity.RenderPipelines.Universal.Runtime");if(t==null)return;
 var component=add.Invoke(profile,new object[]{t,true}) as ScriptableObject;if(!component)return;AssetDatabase.AddObjectToAsset(component,profile);
 var so=new SerializedObject(component);for(int i=0;i<keys.Length;i++){var p=so.FindProperty(keys[i]);if(p==null)continue;var value=p.FindPropertyRelative("m_Value");var state=p.FindPropertyRelative("m_OverrideState");if(value!=null&&value.propertyType==SerializedPropertyType.Float)value.floatValue=values[i];if(state!=null)state.boolValue=true;}so.ApplyModifiedPropertiesWithoutUndo();EditorUtility.SetDirty(component);
 }
}
}
