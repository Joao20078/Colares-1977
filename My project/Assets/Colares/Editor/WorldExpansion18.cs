using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class WorldExpansion18 {
 const string Folder="Assets/Colares/Generated/RC18";
 static Material Mat(string n,Color c){var p=Folder+"/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m)return m;var s=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");if(!s)s=Shader.Find("Unlit/Color");m=new Material(s);m.color=c;AssetDatabase.CreateAsset(m,p);return m;}
 static GameObject Box(Transform p,string n,Vector3 pos,Vector3 size,Material m,bool collision=true){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=m;if(!collision)Object.DestroyImmediate(o.GetComponent<Collider>());return o;}
 static Transform Group(Transform p,string n,Vector3 pos){var o=new GameObject(n);o.transform.SetParent(p,false);o.transform.localPosition=pos;return o.transform;}
 static void Building(Transform root,string n,Vector3 pos,float w,float d,Material wood,Material roof){
 var p=Group(root,n,pos);Box(p,"Floor",new Vector3(0,.12f,0),new Vector3(w,.24f,d),wood);
 Box(p,"Back",new Vector3(0,1.6f,d/2),new Vector3(w,3,.18f),wood);
 foreach(int s in new[]{-1,1}){Box(p,"Side",new Vector3(s*w/2,1.6f,0),new Vector3(.18f,3,d),wood);Box(p,"Front",new Vector3(s*(w+1.4f)/4,1.6f,-d/2),new Vector3((w-1.4f)/2,3,.18f),wood);var panel=Box(p,"Roof",new Vector3(s*w/4,3.45f,0),new Vector3(w*.59f,.18f,d+.7f),roof);panel.transform.localRotation=Quaternion.Euler(0,0,-s*18);}
 Box(p,"Door lintel",new Vector3(0,2.8f,-d/2),new Vector3(1.4f,.6f,.18f),wood);
 Box(p,"Entrance step",new Vector3(0,.08f,-d/2-.35f),new Vector3(1.5f,.16f,.7f),wood);
 Box(p,"Table",new Vector3(1,.85f,1),new Vector3(1.2f,.15f,.65f),wood);
 foreach(int s in new[]{-1,1})Box(p,"Table support",new Vector3(1+s*.45f,.45f,1),new Vector3(.12f,.8f,.5f),wood);
 var lamp=Group(p,"Interior lamp",new Vector3(0,2.7f,0)).gameObject.AddComponent<Light>();lamp.type=LightType.Point;lamp.range=8;lamp.intensity=1.2f;lamp.color=new Color(1,.73f,.43f);
 }
 [MenuItem("Colares/RC18.0 - Expand World")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open latest Amazon World scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC18");
 string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC18.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC18 World Expansion");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC18 World Expansion").transform;
 var soil=Mat("Soil",new Color(.16f,.13f,.08f));var trail=Mat("Trail",new Color(.27f,.20f,.12f));var wood=Mat("Wood",new Color(.28f,.17f,.09f));var roof=Mat("Roof",new Color(.27f,.11f,.07f));var leaf=Mat("Canopy",new Color(.075f,.19f,.09f));
 Box(root,"Northern district terrain",new Vector3(0,-.55f,145),new Vector3(110,1,110),soil);
 Box(root,"Eastern forest terrain",new Vector3(100,-.55f,0),new Vector3(90,1,180),soil);
 Box(root,"North trail",new Vector3(0,.015f,145),new Vector3(4,.08f,110),trail);
 Box(root,"East trail",new Vector3(100,.015f,0),new Vector3(90,.08f,3),trail);
 Building(root,"Posto de investigacao",new Vector3(-12,0,115),8,7,wood,roof);
 Building(root,"Comercio local",new Vector3(12,0,115),8,6,wood,roof);
 Building(root,"Capela secundaria",new Vector3(0,0,183),7,10,wood,roof);
 for(int i=0;i<8;i++)Building(root,"Residencia norte "+i,new Vector3(i%2==0?-18:18,0,132+(i/2)*12),6,6,wood,roof);
 var rng=new System.Random(197718);
 for(int i=0;i<180;i++){float x=60+(float)rng.NextDouble()*80,z=-84+(float)rng.NextDouble()*168;if(Mathf.Abs(z)<4)continue;float h=4+(float)rng.NextDouble()*5;var tree=Group(root,"Forest tree",new Vector3(x,0,z));Box(tree,"Trunk",new Vector3(0,h/2,0),new Vector3(.35f,h,.35f),wood);var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);crown.name="Canopy";crown.transform.SetParent(tree,false);crown.transform.localPosition=new Vector3(0,h,0);crown.transform.localScale=new Vector3(4,3,4);crown.GetComponent<Renderer>().sharedMaterial=leaf;Object.DestroyImmediate(crown.GetComponent<Collider>());}
 Box(root,"North boundary",new Vector3(0,2,200),new Vector3(110,5,.5f),soil).GetComponent<Renderer>().enabled=false;
 Box(root,"East boundary",new Vector3(145,2,0),new Vector3(.5f,5,180),soil).GetComponent<Renderer>().enabled=false;
 foreach(int s in new[]{-1,1})Box(root,"Forest boundary",new Vector3(100,2,s*90),new Vector3(90,5,.5f),soil).GetComponent<Renderer>().enabled=false;
 foreach(int s in new[]{-1,1})Box(root,"North side boundary",new Vector3(s*55,2,145),new Vector3(.5f,5,110),soil).GetComponent<Renderer>().enabled=false;
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC18 expansion saved: "+copy);
 }
}
}
