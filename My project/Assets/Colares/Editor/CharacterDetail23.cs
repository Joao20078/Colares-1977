using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class CharacterDetail23 {
 const string Folder="Assets/Colares/Generated/RC23";
 static Material Cloth(string name,Color tint){
 var path=Folder+"/"+name+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);if(old)return old;
 var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");
 var m=new Material(shader);var tex=new Texture2D(256,256,TextureFormat.RGB24,true);var pixels=new Color[256*256];
 for(int y=0;y<256;y++)for(int x=0;x<256;x++){float weave=((x%4==0||y%4==0)?.86f:1f)*(.85f+.15f*Mathf.PerlinNoise(x*.08f,y*.08f));pixels[y*256+x]=tint*weave;}
 tex.SetPixels(pixels);tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+name+".asset");m.mainTexture=tex;if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.08f);AssetDatabase.CreateAsset(m,path);return m;
 }
 static void Detail(Transform p,string n,Vector3 pos,Vector3 size,Material m,PrimitiveType type=PrimitiveType.Sphere){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());}
 [MenuItem("Colares/RC23.0 - Refine Resident Characters")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.ResidentAnimation14>()){Debug.LogWarning("Open RC14 or later scene with remodeled residents.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC23");
 string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC23.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var dark=Cloth("DarkDetail",new Color(.09f,.065f,.045f));var button=Cloth("Buttons",new Color(.55f,.46f,.32f));int i=0;
 foreach(var a in Object.FindObjectsByType<Colares.ResidentAnimation14>(FindObjectsSortMode.InstanceID)){
 if(a.gameObject.scene!=scene||!a.head||!a.torso)continue;
 var old=a.head.Find("RC23 Face");if(old)Object.DestroyImmediate(old.gameObject);old=a.torso.Find("RC23 Clothing");if(old)Object.DestroyImmediate(old.gameObject);
 var face=new GameObject("RC23 Face").transform;face.SetParent(a.head,false);
 foreach(int s in new[]{-1,1}){Detail(face,"Eyebrow",new Vector3(s*.048f,.054f,.109f),new Vector3(.048f,.012f,.018f),dark);Detail(face,"Upper eyelid",new Vector3(s*.048f,.036f,.119f),new Vector3(.042f,.008f,.009f),dark);}
 var clothes=new GameObject("RC23 Clothing").transform;clothes.SetParent(a.torso,false);
 var cloth=Cloth("Cotton"+i,Color.HSVToRGB(.08f+i*.13f,.28f,.48f));var shirt=a.torso.Find("Shirt");if(shirt&&shirt.GetComponent<Renderer>())shirt.GetComponent<Renderer>().sharedMaterial=cloth;
 for(int j=0;j<4;j++)Detail(clothes,"Shirt button",new Vector3(0,.12f+j*.09f,.128f),new Vector3(.025f,.025f,.012f),button);
 Detail(clothes,"Pocket",new Vector3(.10f,.30f,.12f),new Vector3(.095f,.10f,.025f),cloth,PrimitiveType.Cube);
 Detail(clothes,"Collar L",new Vector3(-.055f,.48f,.08f),new Vector3(.09f,.055f,.10f),cloth,PrimitiveType.Cube);
 Detail(clothes,"Collar R",new Vector3(.055f,.48f,.08f),new Vector3(.09f,.055f,.10f),cloth,PrimitiveType.Cube);
 i++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC23 refined residents: "+i+" | "+path);
 }
}
}
