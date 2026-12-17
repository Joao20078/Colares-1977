using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Colares.EditorTools {
 public static class AmazonNightSetup {
  [MenuItem("Colares/RC02 - Setup Nighttime Lighting")]
  public static void SetupNighttime() {
   var scene=SceneManager.GetActiveScene();
   if(!scene.IsValid() || !scene.isLoaded)return;
   RenderSettings.ambientMode=AmbientMode.Flat;
   RenderSettings.ambientLight=new Color(.24f,.28f,.35f);
   RenderSettings.fog=true;
   RenderSettings.fogColor=new Color(.12f,.16f,.19f);
   RenderSettings.fogMode=FogMode.ExponentialSquared;
   RenderSettings.fogDensity=.012f;
   EditorSceneManager.MarkSceneDirty(scene);
   Debug.Log("RC02.1: Night lighting applied. Review and save the scene manually.");
  }
  [MenuItem("Colares/RC02.1 - Diagnose Rendering")]
  public static void Diagnose() {
   Debug.Log("Active pipeline: "+(GraphicsSettings.currentRenderPipeline==null?"Built-in":GraphicsSettings.currentRenderPipeline.name));
   Debug.Log("URP Lit shader: "+(Shader.Find("Universal Render Pipeline/Lit")!=null?"available":"missing"));
   Debug.Log("Default pipeline: "+(GraphicsSettings.defaultRenderPipeline==null?"not assigned":GraphicsSettings.defaultRenderPipeline.name));
  }
 }
}
