using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class InteractionSetup17 {
 static GameObject Box(Transform p,string n,Vector3 pos,Vector3 size,Material m){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=m;return o;}
 [MenuItem("Colares/RC17.0 - Install Advanced Interactions")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open latest Amazon World scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC17";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC17");
 string copy=AssetDatabase.GenerateUniqueAssetPath(folder+"/AmazonWorld_RC17.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC17 Interactions");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC17 Interactions");var sys=root.AddComponent<Colares.Interaction17>();sys.view=Camera.main;
 if(sys.view){var lamp=new GameObject("RC17 Flashlight");lamp.transform.SetParent(sys.view.transform,false);lamp.transform.localPosition=new Vector3(.15f,-.1f,.1f);var l=lamp.AddComponent<Light>();l.type=LightType.Spot;l.range=24;l.spotAngle=55;l.intensity=3;l.color=new Color(1,.91f,.72f);l.enabled=false;sys.flashlight=l;}
 var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");if(!shader)shader=Shader.Find("Unlit/Color");
 var wood=new Material(shader);wood.color=new Color(.28f,.16f,.08f);AssetDatabase.CreateAsset(wood,AssetDatabase.GenerateUniqueAssetPath(folder+"/InteractionWood.mat"));
 int count=0;
 foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(t.gameObject.scene!=scene||!t.name.StartsWith("Casa "))continue;
 var station=new GameObject("RC17 interactive cabinet");station.transform.SetParent(root.transform,false);station.transform.position=t.position+t.forward*2.5f+t.right*1.8f;
 Box(station.transform,"Cabinet base",new Vector3(0,.45f,0),new Vector3(.8f,.9f,.45f),wood);
 var hinge=new GameObject("Cabinet hinge");hinge.transform.SetParent(station.transform,false);hinge.transform.localPosition=new Vector3(-.39f,.43f,.25f);
 Box(hinge.transform,"Cabinet door",new Vector3(.39f,0,0),new Vector3(.78f,.65f,.045f),wood);
 var door=hinge.AddComponent<Colares.InteractiveProp17>();door.kind=Colares.InteractiveProp17.Kind.Door;door.label="Abrir / fechar armario";
 var drawer=Box(station.transform,"Drawer",new Vector3(0,.83f,.26f),new Vector3(.72f,.13f,.15f),wood);var d=drawer.AddComponent<Colares.InteractiveProp17>();d.kind=Colares.InteractiveProp17.Kind.Drawer;d.label="Abrir / fechar gaveta";
 var item=Box(station.transform,"Movable wooden box",new Vector3(0,1.04f,0),new Vector3(.23f,.2f,.23f),wood);var rb=item.AddComponent<Rigidbody>();rb.mass=.6f;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;var p=item.AddComponent<Colares.InteractiveProp17>();p.kind=Colares.InteractiveProp17.Kind.Pickup;p.label="Pegar caixa";
 var light=new GameObject("Cabinet lamp").AddComponent<Light>();light.transform.SetParent(station.transform,false);light.transform.localPosition=new Vector3(0,1.5f,0);light.type=LightType.Point;light.range=4;light.intensity=1;light.enabled=false;
 var sw=Box(station.transform,"Switch",new Vector3(.43f,.75f,.24f),new Vector3(.1f,.15f,.08f),wood).AddComponent<Colares.InteractiveProp17>();sw.kind=Colares.InteractiveProp17.Kind.Switch;sw.targetLight=light;sw.label="Interruptor";count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC17 stations: "+count+" | "+copy);
 }
}
}
