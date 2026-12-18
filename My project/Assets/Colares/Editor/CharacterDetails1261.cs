using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class CharacterDetails1261 {
const string Folder="Assets/Colares/Generated/RC1261";
static Material Mat(string name,Color c){string p=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m)return m;var sh=Shader.Find("Universal Render Pipeline/Lit");if(!sh)sh=Shader.Find("Standard");m=new Material(sh);m.color=c;m.SetFloat("_Smoothness",.04f);AssetDatabase.CreateAsset(m,p);return m;}
static void Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 size,Material mat,Vector3 rotation){var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=size;o.transform.localEulerAngles=rotation;Object.DestroyImmediate(o.GetComponent<Collider>());o.GetComponent<MeshRenderer>().sharedMaterial=mat;}
[MenuItem("Colares/RC126.1 - Advanced Character Details")]
public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1261");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1261.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
var straw=Mat("Straw",new Color(.56f,.43f,.25f));var band=Mat("Hat band",new Color(.19f,.13f,.08f));var dark=Mat("Dark hair",new Color(.10f,.075f,.055f));var grey=Mat("Grey hair",new Color(.34f,.32f,.28f));var button=Mat("Buttons",new Color(.47f,.42f,.31f));int count=0;
foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){if(n.gameObject.scene!=scene)continue;var a=n.GetComponent<Colares.ResidentAnimation14>();if(!a||!a.head||!a.torso)continue;var key=n.residentName.ToLowerInvariant();MeshFilter face=null,shirt=null;foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){if(f.name.ToLowerInvariant()=="face")face=f;if(f.name.ToLowerInvariant()=="shirt")shirt=f;}
if(!face||!shirt)continue;
var prior=face.transform.Find("RC1261 Details");if(prior)Object.DestroyImmediate(prior.gameObject);var g=new GameObject("RC1261 Details").transform;g.SetParent(face.transform,false);
bool bento=key.Contains("bento"),antonio=key.Contains("anton"),celina=key.Contains("celina"),francisca=key.Contains("francisca");
if(bento||antonio){Part(g,"Straw brim",PrimitiveType.Cylinder,new Vector3(0,.37f,0),new Vector3(1.48f,.035f,1.35f),straw,Vector3.zero);Part(g,"Hat crown",PrimitiveType.Cylinder,new Vector3(0,.54f,0),new Vector3(.88f,.16f,.85f),straw,Vector3.zero);Part(g,"Hat band",PrimitiveType.Cylinder,new Vector3(0,.40f,0),new Vector3(.90f,.035f,.87f),band,Vector3.zero);}else{Part(g,"Hair cap",PrimitiveType.Sphere,new Vector3(0,.32f,-.10f),new Vector3(.94f,.43f,.86f),celina||francisca?grey:dark,Vector3.zero);if(celina||francisca)Part(g,"Hair bun",PrimitiveType.Sphere,new Vector3(0,.15f,-.46f),new Vector3(.44f,.43f,.38f),grey,Vector3.zero);}
if(bento||key.Contains("raimundo"))Part(g,"Moustache",PrimitiveType.Sphere,new Vector3(0,-.13f,.44f),new Vector3(.29f,.075f,.065f),bento?grey:dark,Vector3.zero);
var old=shirt.transform.Find("RC1261 Tailoring");if(old)Object.DestroyImmediate(old.gameObject);var t=new GameObject("RC1261 Tailoring").transform;t.SetParent(shirt.transform,false);for(int i=0;i<4;i++)Part(t,"Button "+i,PrimitiveType.Sphere,new Vector3(0,.22f-i*.14f,.43f),new Vector3(.035f,.035f,.035f),button,Vector3.zero);count++;}
EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC126.1 details: "+count+" | "+path);}
}
}