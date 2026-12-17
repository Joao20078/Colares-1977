using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Linq;
namespace Colares.EditorTools {
public static class PhenomenaSetup12 {
 [MenuItem("Colares/RC12.0 - Install Extraterrestrial Phenomena")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();
 if(string.IsNullOrEmpty(scene.path)||Object.FindFirstObjectByType<Colares.Investigation11>()==null){Debug.LogWarning("Open RC11 campaign scene first.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC12";
 if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC12");
 string copy=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC12.unity");
 if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC12 Phenomena");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC12 Phenomena");var sys=root.AddComponent<Colares.Phenomena12>();
 sys.investigation=Object.FindFirstObjectByType<Colares.Investigation11>();
 sys.villageLights=Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l=>l.gameObject.scene==scene&&l.type==LightType.Point).ToArray();
 sys.residents=Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None);
 var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);obj.name="Unidentified luminous object";obj.transform.SetParent(root.transform,false);obj.transform.localScale=new Vector3(2.5f,.65f,2.5f);Object.DestroyImmediate(obj.GetComponent<Collider>());
 var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Unlit"):Shader.Find("Unlit/Color");
 if(shader==null)shader=Shader.Find("Standard");
 var mat=new Material(shader);mat.color=new Color(.55f,.85f,1);AssetDatabase.CreateAsset(mat,AssetDatabase.GenerateUniqueAssetPath(folder+"/Luminous.mat"));obj.GetComponent<Renderer>().sharedMaterial=mat;
 var light=new GameObject("Atmospheric glow").AddComponent<Light>();light.transform.SetParent(obj.transform,false);light.type=LightType.Point;light.range=35;light.color=new Color(.35f,.75f,1);light.intensity=0;
 sys.apparition=obj.transform;sys.glow=light;
 var source=root.AddComponent<AudioSource>();source.playOnAwake=false;source.loop=true;source.volume=.18f;source.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Colares/Generated/RC09/UnknownSignal.wav");sys.tone=source;
 obj.SetActive(false);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC12 installed: "+copy);
 }
}
}
