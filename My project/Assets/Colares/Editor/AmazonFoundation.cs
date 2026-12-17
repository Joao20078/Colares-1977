using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Colares.EditorTools {
public static class AmazonFoundation {
static Material Mat(string name, Color c) {
 var m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")); m.color=c;
 string p="Assets/Colares/Generated/"+name+".mat";
 var old=AssetDatabase.LoadAssetAtPath<Material>(p);
 if(old!=null){Object.DestroyImmediate(m);return old;}
 AssetDatabase.CreateAsset(m,p); return m;
}
static GameObject Shape(string n, PrimitiveType t, Vector3 p, Vector3 s, Material m, Transform parent=null) {
 var o=GameObject.CreatePrimitive(t);o.name=n;o.transform.position=p;o.transform.localScale=s;
 if(parent!=null)o.transform.SetParent(parent,true);o.GetComponent<Renderer>().sharedMaterial=m;return o;
}
[MenuItem("Colares/RC01 - Generate Amazon Foundation")]
public static void Generate(){
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder("Assets/Colares/Generated"))AssetDatabase.CreateFolder("Assets/Colares","Generated");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 var soil=Mat("Soil",new Color(.24f,.19f,.12f));var wood=Mat("Wood",new Color(.32f,.22f,.13f));
 var roof=Mat("Roof",new Color(.29f,.13f,.08f));var leaf=Mat("Leaves",new Color(.12f,.27f,.09f));
 var water=Mat("River",new Color(.12f,.23f,.22f));var sand=Mat("Path",new Color(.48f,.36f,.22f));
 var wall=Mat("Church",new Color(.75f,.69f,.52f));
 Shape("Land",PrimitiveType.Cube,new Vector3(0,-.6f,0),new Vector3(110,1,160),soil);
 Shape("River",PrimitiveType.Cube,new Vector3(-80,-.45f,0),new Vector3(50,.5f,160),water);
 Shape("Village road",PrimitiveType.Cube,new Vector3(0,-.06f,0),new Vector3(6,.12f,125),sand);
 Random.InitState(1977);
 for(int i=0;i<12;i++){
 float x=(i%2==0?-1:1)*Random.Range(12f,23f), z=-48+i*8;
 var house=new GameObject("Riverside house "+i);
 Shape("Floor",PrimitiveType.Cube,new Vector3(x,.35f,z),new Vector3(7,.3f,6),wood,house.transform);
 for(int side=-1;side<=1;side+=2){
 Shape("Side wall",PrimitiveType.Cube,new Vector3(x+side*3.4f,1.8f,z),new Vector3(.2f,2.8f,6),wood,house.transform);
 var r=Shape("Roof slope",PrimitiveType.Cube,new Vector3(x+side*1.9f,3.8f,z),new Vector3(4.3f,.18f,6.8f),roof,house.transform);
 r.transform.rotation=Quaternion.Euler(0,0,-side*25);
 }
 Shape("Back wall",PrimitiveType.Cube,new Vector3(x,1.8f,z+2.9f),new Vector3(7,2.8f,.2f),wood,house.transform);
 for(int side=-1;side<=1;side+=2)Shape("Front wall",PrimitiveType.Cube,new Vector3(x+side*2.1f,1.8f,z-2.9f),new Vector3(2.8f,2.8f,.2f),wood,house.transform);
 }
 Shape("Chapel",PrimitiveType.Cube,new Vector3(0,2,55),new Vector3(8,4,10),wall);
 Shape("Bell tower",PrimitiveType.Cube,new Vector3(0,5,51),new Vector3(2,6,2),wall);
 for(int i=0;i<220;i++){
 float x=Random.Range(-50f,50f),z=Random.Range(-76f,76f);
 if(Mathf.Abs(x)<30 && Mathf.Abs(z)<65)continue;
 float h=Random.Range(4f,9f);
 Shape("Tree trunk",PrimitiveType.Cylinder,new Vector3(x,h/2,z),new Vector3(.5f,h/2,.5f),wood);
 var crown=Shape("Canopy",PrimitiveType.Sphere,new Vector3(x,h,z),new Vector3(4,3,4),leaf);
 Object.DestroyImmediate(crown.GetComponent<Collider>());
 }
 for(int i=0;i<18;i++)Shape("Pier plank",PrimitiveType.Cube,new Vector3(-48-i*.7f,.1f,-32),new Vector3(.68f,.2f,3),wood);
 var sun=new GameObject("Moonlight").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(.65f,.75f,1);sun.intensity=.65f;sun.transform.rotation=Quaternion.Euler(35,-35,0);
 RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.24f,.28f,.35f);
 RenderSettings.fog=true;RenderSettings.fogColor=new Color(.12f,.16f,.19f);RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.012f;
 var player=new GameObject("Miguel Almeida");player.transform.position=new Vector3(0,.15f,-58);
 var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.center=Vector3.up*.9f;cc.radius=.32f;
 var cam=new GameObject("Player camera");cam.transform.SetParent(player.transform,false);cam.transform.localPosition=Vector3.up*1.65f;cam.tag="MainCamera";cam.AddComponent<Camera>();cam.AddComponent<AudioListener>();
 player.AddComponent<Colares.FoundationPlayer>();
 string path=AssetDatabase.GenerateUniqueAssetPath("Assets/Colares/Generated/AmazonFoundation.unity");
 EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();
 Debug.Log("RC01: Amazon Foundation generated. Press Play to explore.");
}
}
}
