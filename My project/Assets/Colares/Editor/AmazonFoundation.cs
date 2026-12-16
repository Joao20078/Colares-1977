using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Colares.EditorTools {
    public static class AmazonFoundation {
        [MenuItem("Colares/RC01 - Generate Amazon Foundation")]
        public static void Generate(){
            // Create a restore point
            EditorUndo.RecordObject(Selection.activeGameObject, "Setup Nighttime Post-Processing");

            // Create global volume
            var volumeObj = new GameObject("NightVolume");
            var volume = volumeObj.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 100;

            // Create volume profile
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, "Assets/Colares/Generated/NightVolumeProfile.asset");
            volume.sharedProfile = profile;

            // Add post-processing effects
            var bloom = profile.Add<Bloom>();
            bloom.threshold.overrideState = true;
            bloom.threshold.value = 0.8f;
            bloom.intensity.overrideState = true;
            bloom.intensity.value = 1.5f;
            bloom.scatter.overrideState = true;
            bloom.scatter.value = 0.8f;
            bloom.highQualityFiltering.overrideState = true;

            var colorAdjustments = profile.Add<ColorAdjustments>();
            colorAdjustments.postExposure.overrideState = true;
            colorAdjustments.postExposure.value = -0.3f;
            colorAdjustments.saturation.overrideState = true;
            colorAdjustments.saturation.value = -15f;
            colorAdjustments.contrast.overrideState = true;
            colorAdjustments.contrast.value = 10f;

            var tonemapping = profile.Add<Tonemapping>();
            tonemapping.mode.overrideState = true;
            tonemapping.mode.value = TonemappingMode.ACES;

            // Add fog volume
            var fogObj = new GameObject("NightFog");
            var fogVolume = fogObj.AddComponent<Volume>();
            fogVolume.isGlobal = true;
            fogVolume.priority = 50;

            var fogProfile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(fogProfile, "Assets/Colares/Generated/NightFogProfile.asset");
            fogVolume.sharedProfile = fogProfile;

            var fog = fogProfile.Add<ExponentialHeightFog>();
            fog.density.overrideState = true;
            fog.density.value = 0.02f;
            fog.height.overrideState = true;
            fog.height.value = 100f;

            // Save all assets
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Nighttime post-processing setup completed.");
        }

        [MenuItem("Colares/RC01 - Generate Amazon Foundation & Night Mode")]
        public static void GenerateWithNightMode(){
            Generate();

            // Additional night mode: tint the ambient for night
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.08f, .06f, .10f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.10f, .12f, .15f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.035f;

            // Moonlight source
            var moonObj = new GameObject("Moonlight");
            var moonLight = moonObj.AddComponent<Light>();
            moonLight.type = LightType.Directional;
            moonLight.color = new Color(.6f, .7f, 1f);
            moonLight.intensity = .55f;
            moonLight.transform.rotation = Quaternion.Euler(35, -35, 0);

            // Signal lamp near the pier
            var lampObj = new GameObject("SignalLamp");
            var lamp = lampObj.AddComponent<Light>();
            lamp.type = LightType.Point;
            lamp.color = new Color(1f, .7f, .3f);
            lamp.intensity = 3f;
            lamp.transform.position = new Vector3(-48, 12, -32);

            // Signal light effect (glow) - using URP-compatible material
            var signalObj = new GameObject("SignalGlow");
            var sr = signalObj.AddComponent<Renderer>();
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            m.color = new Color(.43f, 1f, .96f);
            m.EnableKeyword("_EMISSION");
            sr.material = m;
            sr.transform.localScale = Vector3.one * .7f;
            sr.transform.position = new Vector3(-43, 12, -32);

            // Tie signal to the player timer (same logic as runtime)
            var t = Time.time;
            sr.transform.position = new Vector3(-43 + Mathf.Sin(t * .25f) * 8, 12 + Mathf.Sin(t * .6f) * 2, 18);

            AssetDatabase.SaveAssets();
            Debug.Log("Amazon Foundation with Night Mode generated. Press Play to explore.");
        }
    }
}