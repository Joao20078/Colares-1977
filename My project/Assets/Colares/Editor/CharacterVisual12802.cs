using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class CharacterVisual12802 {
const string Folder="Assets/Colares/Generated/RC12802";
static Material Mat(string name,Color c){string p=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m)return m;var sh=Shader.Find("Universal Render Pipeline/Lit");if(!sh)sh=Shader.Find("Standard");m=new Material(sh);m.color=c;m.SetFloat("_Smoothness",.04f);AssetDatabase.CreateAsset(m,p);return m;}
static void Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 size,Material mat,Vector3 rotation){var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=size;o.transform.localEulerAngles=rotation;Object.DestroyImmediate(o.GetComponent<Collider>());o.GetComponent<MeshRenderer>().sharedMaterial=mat;}
[MenuItem("Colares/RC128.0.2 - Character Visual Overhaul")]
public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC12802");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC12802.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
var straw=Mat("Straw",new Color(.56f,.43f,.25f));var band=Mat("Hat band",new Color(.19f,.13f,.08f));var dark=Mat("Dark hair",new Color(.10f,.075f,.055f));var grey=Mat("Grey hair",new Color(.34f,.32f,.28f));var button=Mat("Buttons",new Color(.47f,.42f,.31f));int count=0;
foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){if(n.gameObject.scene!=scene)continue;var a=n.GetComponent<Colares.ResidentAnimation14>();if(!a||!a.head||!a.torso)continue;var key=(n.residentName??n.name).ToLowerInvariant();MeshFilter face=null,shirt=null;foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){if(f.name.ToLowerInvariant()=="face")face=f;if(f.name.ToLowerInvariant()=="shirt")shirt=f;}
if(!face||!shirt)continue;
foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){var name=f.name.ToLowerInvariant();if(name=="hair"||name=="hat"||name=="hat brim"||name=="hat crown"||name=="nose"||name=="ear"||name=="left ear"||name=="right ear"){var rr=f.GetComponent<MeshRenderer>();if(rr)rr.enabled=false;}}
var prior=face.transform.Find("RC1261 Details");if(prior)Object.DestroyImmediate(prior.gameObject);var g=new GameObject("RC1261 Details").transform;g.SetParent(face.transform,false);
bool bento=key.Contains("bento"),antonio=(key.Contains("anton")||key.Contains("antôn")),celina=key.Contains("celina"),francisca=key.Contains("francisca");
if(bento||antonio){Part(g,"Straw brim",PrimitiveType.Cylinder,new Vector3(0,.44f,0),new Vector3(1.28f,.018f,1.18f),straw,Vector3.zero);Part(g,"Hat crown",PrimitiveType.Cylinder,new Vector3(0,.55f,0),new Vector3(.78f,.105f,.76f),straw,Vector3.zero);Part(g,"Hat band",PrimitiveType.Cylinder,new Vector3(0,.475f,0),new Vector3(.80f,.025f,.78f),band,Vector3.zero);}else{Part(g,"Hair cap",PrimitiveType.Sphere,new Vector3(0,.36f,-.12f),new Vector3(.86f,.30f,.77f),celina||francisca?grey:dark,Vector3.zero);if(celina||francisca)Part(g,"Hair bun",PrimitiveType.Sphere,new Vector3(0,.15f,-.46f),new Vector3(.44f,.43f,.38f),grey,Vector3.zero);}
if(bento||key.Contains("raimundo"))Part(g,"Moustache",PrimitiveType.Sphere,new Vector3(0,-.13f,.44f),new Vector3(.23f,.04f,.035f),bento?grey:dark,Vector3.zero);
var old=shirt.transform.Find("RC1261 Tailoring");if(old)Object.DestroyImmediate(old.gameObject);var t=new GameObject("RC1261 Tailoring").transform;t.SetParent(shirt.transform,false);for(int i=0;i<4;i++)Part(t,"Button "+i,PrimitiveType.Sphere,new Vector3(0,.22f-i*.14f,.43f),new Vector3(.025f,.025f,.025f),button,Vector3.zero);count++;}
EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC128.0.2 details: "+count+" | "+path);}
}
}