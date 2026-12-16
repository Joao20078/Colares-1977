using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Colares.EditorTools {
    public static class AmazonNightSetup {
        [MenuItem("Colares/RC02 - Setup Nighttime Post-Processing")]
        public static void SetupNighttime() {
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
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            Debug.Log("Nighttime post-processing setup completed.");
        }
    }
}