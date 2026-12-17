using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Village116 {
 const string Folder="Assets/Colares/Generated/RC116";
 static Material Mat(string name,Texture2D tex,Color tint){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.mainTexture=tex;m.color=tint;m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+name+".mat"));return m;}
 static GameObject Box(Transform p,string n,Vector3 pos,Vector3 size,Material mat){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(o.GetComponent<Collider>());return o;}
 [MenuItem("Colares/RC116.0 - Reconstruct Northern Village")]
 public static void Run(){var scene=SceneManager.GetActiveScene();var wood=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Wood_Aged.png");var rust=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Roof_RustedMetal.png");var clay=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Roof_ClayTiles.png");if(!wood||!rust||!clay||!Shader.Find("Universal Render Pipeline/Lit")||!GameObject.Find("RC18 World Expansion")||string.IsNullOrEmpty(scene.path)){Debug.LogError("RC116 requires RC18 and art textures");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC116");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC116.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var timber=Mat("Timber",wood,new Color(.85f,.78f,.68f));var trim=Mat("Trim",wood,new Color(.48f,.38f,.28f));var metal=Mat("Rust",rust,Color.white);var tile=Mat("Clay",clay,Color.white);int count=0;var root=GameObject.Find("RC18 World Expansion").transform;
 foreach(Transform house in root){if(!house.name.StartsWith("Residencia norte ")&&house.name!="Posto de investigacao"&&house.name!="Comercio local")continue;var floor=house.Find("Floor");if(!floor)continue;float w=floor.localScale.x,d=floor.localScale.z;var old=house.Find("RC116 Facade");if(old)Object.DestroyImmediate(old.gameObject);var g=new GameObject("RC116 Facade").transform;g.SetParent(house,false);var roof=count%2==0?metal:tile;count++;
 foreach(Transform part in house){var rr=part.GetComponent<Renderer>();if(!rr)continue;if(part.name=="Roof")rr.sharedMaterial=roof;else if(part.name=="Front"||part.name=="Side"||part.name=="Back"||part.name=="Floor"||part.name=="Door lintel")rr.sharedMaterial=timber;}
 var prior=house.Find("RC41 Details/Porch awning");if(prior)prior.gameObject.SetActive(false);
 var canopy=Box(g,"Sloped porch roof",new Vector3(0,2.85f,-d/2-.85f),new Vector3(w+.45f,.14f,1.95f),roof);canopy.transform.localRotation=Quaternion.Euler(-12,0,0);
 foreach(float s in new[]{-1f,1f}){Box(g,"Corner trim",new Vector3(s*(w/2-.05f),1.6f,-d/2-.12f),new Vector3(.16f,3,.14f),trim);Box(g,"Door jamb",new Vector3(s*.76f,1.38f,-d/2-.12f),new Vector3(.12f,2.3f,.15f),trim);float x=s*(w/4+.35f);Box(g,"Closed wooden shutter",new Vector3(x,1.8f,-d/2-.13f),new Vector3(.85f,.95f,.09f),trim);for(int j=0;j<5;j++)Box(g,"Shutter board",new Vector3(x-.32f+j*.16f,1.8f,-d/2-.19f),new Vector3(.14f,.88f,.04f),timber);}
 Box(g,"Door header",new Vector3(0,2.53f,-d/2-.12f),new Vector3(1.65f,.16f,.15f),trim);Box(g,"Porch fascia",new Vector3(0,2.64f,-d/2-1.8f),new Vector3(w+.45f,.18f,.12f),trim);
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC116 upgraded "+count+" buildings: "+path);}
}
}