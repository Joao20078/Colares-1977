using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Waterfront1454 {
const string Folder="Assets/Colares/Generated/RC1454";
static Material Mat(string name,Color color,string tex=null){var path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;var sh=Shader.Find("Universal Render Pipeline/Lit");m=new Material(sh);m.color=color;if(tex!=null)m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+tex+".png");m.SetFloat("_Smoothness",.12f);m.enableInstancing=true;AssetDatabase.CreateAsset(m,path);return m;}
static Transform Group(Transform p,string name,Vector3 pos){var g=new GameObject(name).transform;g.SetParent(p,false);g.localPosition=pos;return g;}
static void Part(Transform p,string name,Vector3 pos,Vector3 size,Material mat,PrimitiveType type=PrimitiveType.Cube,float yaw=0){var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=size;g.transform.localRotation=Quaternion.Euler(0,yaw,0);g.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(g.GetComponent<Collider>());}
static void Cord(Transform p,Vector3 a,Vector3 b,Material mat){var d=b-a;var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder);g.name="Mooring rope";g.transform.SetParent(p,false);g.transform.localPosition=(a+b)*.5f;g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,d);g.transform.localScale=new Vector3(.035f,d.magnitude*.5f,.035f);g.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(g.GetComponent<Collider>());}
[MenuItem("Colares/RC145.4 - Waterfront Revolution")]
public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC07 Waterfront")||!Shader.Find("Universal Render Pipeline/Lit")){Debug.LogWarning("Open latest Colares waterfront scene.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1454");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1454.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
var old=GameObject.Find("RC1454 Waterfront details");if(old)Object.DestroyImmediate(old);var root=Group(null,"RC1454 Waterfront details",Vector3.zero);var wood=Mat("Wet timber",new Color(.54f,.45f,.34f),"Wood_Aged");var rope=Mat("Hemp",new Color(.52f,.42f,.27f));var metal=Mat("Rust",new Color(.49f,.40f,.32f),"Roof_RustedMetal");var green=Mat("River leaves",new Color(.22f,.33f,.17f));var pier=GameObject.Find("RC07 Waterfront").transform;int boats=0;
foreach(Transform boat in pier){if(!boat.name.StartsWith("Fishing canoe "))continue;
 var prior=boat.Find("RC1454 Canoe fittings");if(prior)Object.DestroyImmediate(prior.gameObject);var g=Group(boat,"RC1454 Canoe fittings",Vector3.zero); 
 Part(g,"Spare paddle shaft",new Vector3(-.27f,.18f,.15f),new Vector3(.045f,.045f,1.25f),wood);
 Part(g,"Paddle blade",new Vector3(-.27f,.18f,.91f),new Vector3(.19f,.035f,.32f),wood);
 Part(g,"Folded fishing net",new Vector3(.18f,.15f,-1.05f),new Vector3(.32f,.12f,.36f),rope);
 boats++;}
 Physics.SyncTransforms();int stations=0;
 for(int i=0;i<5;i++){float x=-50-i*4;float z=-32.65f;
 if(!Physics.Raycast(new Vector3(x,3,z),Vector3.down,out var hit,4,~0,QueryTriggerInteraction.Ignore)||!hit.transform.IsChildOf(pier)||hit.normal.y<.85f)continue;
 if(Physics.CheckBox(hit.point+Vector3.up*.45f,new Vector3(.38f,.38f,.28f),Quaternion.identity,~0,QueryTriggerInteraction.Ignore))continue;
 var g=Group(root,"Dock equipment "+i,hit.point);
 Part(g,"Fish crate base",new Vector3(0,.05f,0),new Vector3(.66f,.10f,.44f),wood);
 foreach(float side in new[]{-1f,1f}){Part(g,"Crate long side",new Vector3(0,.19f,side*.20f),new Vector3(.66f,.24f,.045f),wood);Part(g,"Crate short side",new Vector3(side*.31f,.19f,0),new Vector3(.045f,.24f,.40f),wood);}
 for(int j=0;j<5;j++)Cord(g,new Vector3(-.24f,.32f,-.15f+j*.07f),new Vector3(.24f,.32f,.12f-j*.04f),rope);
 stations++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC145.4 canoes: "+boats+" dock stations: "+stations+" | "+path);}
}
}