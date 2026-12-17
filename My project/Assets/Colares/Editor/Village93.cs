using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Village93 {
 const string Folder="Assets/Colares/Generated/RC93";
 static Material Wood(string name,Color tint){string path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");m=new Material(shader);var tex=new Texture2D(128,128);tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Repeat;for(int y=0;y<128;y++)for(int x=0;x<128;x++){float grain=Mathf.PerlinNoise(x*.23f,y*.025f);float wear=Mathf.PerlinNoise(x*.045f,y*.06f);tex.SetPixel(x,y,tint*(.65f+grain*.45f+wear*.25f));}tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+name+".asset");m.mainTexture=tex;AssetDatabase.CreateAsset(m,path);return m;}
 static void Box(Transform p,string name,Vector3 pos,Vector3 size,Material m){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());}
 [MenuItem("Colares/RC93.0 - Remaster Village Houses")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(!GameObject.Find("Village homes")||string.IsNullOrEmpty(scene.path))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC93");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC93.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var woods=new[]{Wood("Brown timber",new Color(.49f,.35f,.23f)),Wood("Grey timber",new Color(.42f,.41f,.34f)),Wood("Faded ochre",new Color(.57f,.43f,.27f))};var trim=Wood("Dark joinery",new Color(.29f,.22f,.15f));var roof=Wood("Weathered ridge",new Color(.34f,.33f,.30f));int index=0;
 foreach(Transform h in GameObject.Find("Village homes").transform){if(!h.name.StartsWith("Casa ")||h.Find("RC93 Joinery"))continue;var wood=woods[index++%woods.Length];foreach(var rr in h.GetComponentsInChildren<MeshRenderer>(true)){string n=rr.name;if(n=="Side board"||n=="Rear board"||n=="Front board"||n=="Gable board"||n=="Window sill wall")rr.sharedMaterial=wood;}
 var g=new GameObject("RC93 Joinery").transform;g.SetParent(h,false);
 foreach(int side in new[]{-1,1}){float x=side*2.1f;foreach(int s in new[]{-1,1}){Box(g,"Window frame upright",new Vector3(x+s*.62f,2.25f,-3.08f),new Vector3(.11f,1.43f,.14f),trim);Box(g,"Window frame crosspiece",new Vector3(x,2.25f+s*.68f,-3.08f),new Vector3(1.34f,.12f,.14f),trim);}Box(g,"Window sill",new Vector3(x,1.52f,-3.15f),new Vector3(1.48f,.12f,.28f),wood);Box(g,"Window horizontal mullion",new Vector3(x,2.25f,-3.13f),new Vector3(1.15f,.07f,.09f),trim);}
 Box(g,"Roof ridge cap",new Vector3(0,4.82f,0),new Vector3(.28f,.16f,7.25f),roof);
 foreach(int side in new[]{-1,1})Box(g,"Eave fascia",new Vector3(side*3.77f,3.05f,0),new Vector3(.14f,.22f,7.2f),trim);
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC93 saved "+path);}
}
}