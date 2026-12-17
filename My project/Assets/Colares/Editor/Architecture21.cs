using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class Architecture21 {
 const string Folder="Assets/Colares/Generated/RC21";
 static Material Wood(string name,Color tint){
 string path=Folder+"/"+name+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);if(existing)return existing;
 var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");if(!shader)shader=Shader.Find("Unlit/Color");
 var tex=new Texture2D(512,512,TextureFormat.RGB24,true);var pixels=new Color32[512*512];
 for(int y=0;y<512;y++)for(int x=0;x<512;x++){float grain=Mathf.PerlinNoise(x*.13f,y*.008f)*.22f+Mathf.PerlinNoise(x*.035f,y*.003f)*.24f;float seam=x%64<2?.55f:1;pixels[y*512+x]=(Color32)(tint*(.72f+grain)*seam);}
 tex.SetPixels32(pixels);tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+name+"_grain.asset");var m=new Material(shader);m.mainTexture=tex;if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.17f);AssetDatabase.CreateAsset(m,path);return m;
 }
 static void Detail(Transform p,string name,Vector3 pos,Vector3 scale,Material mat){
 var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(o.GetComponent<Collider>());
 }
 [MenuItem("Colares/RC21.0 - Remodel Architecture")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")){Debug.LogWarning("Open RC18 or later scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC21");
 string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC21.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var timber=Wood("WeatheredTimber",new Color(.46f,.31f,.19f));var trim=Wood("DarkTrim",new Color(.26f,.17f,.10f));var roof=Wood("WeatheredRoof",new Color(.37f,.19f,.12f));
 int count=0;
 foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(t.gameObject.scene!=scene||!(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte")||t.name=="Posto de investigacao"||t.name=="Comercio local"||t.name=="Capela secundaria"))continue;
 var previous=t.Find("RC21 Details");if(previous)Object.DestroyImmediate(previous.gameObject);
 var group=new GameObject("RC21 Details").transform;group.SetParent(t,false);
 foreach(var rr in t.GetComponentsInChildren<MeshRenderer>()){
 if(rr.transform.IsChildOf(group))continue;string n=rr.name.ToLowerInvariant();
 if(n.Contains("roof")||n.Contains("telhado")){rr.sharedMaterial=roof;continue;}
 if(!(n.Contains("wall")||n.Contains("front")||n.Contains("back")||n.Contains("side")||n.Contains("parede")))continue;
 rr.sharedMaterial=timber;
 var wall=rr.transform;if(!wall.GetComponent<BoxCollider>())continue;
 var s=wall.localScale;bool alongX=Mathf.Abs(s.x)>Mathf.Abs(s.z);float width=alongX?Mathf.Abs(s.x):Mathf.Abs(s.z);if(width<.8f||Mathf.Abs(s.y)<1.5f)continue;
 // Attach normalized trim to primitive wall, preserving its collider and doorway.
 var detail=new GameObject("RC21 wall trim").transform;detail.SetParent(wall,false);
 foreach(float edge in new[]{-.46f,.46f}){
 if(alongX){Detail(detail,"Vertical timber",new Vector3(edge,0,.53f),new Vector3(.035f,1,.07f),trim);Detail(detail,"Vertical timber",new Vector3(edge,0,-.53f),new Vector3(.035f,1,.07f),trim);}
 else {Detail(detail,"Vertical timber",new Vector3(.53f,0,edge),new Vector3(.07f,1,.035f),trim);Detail(detail,"Vertical timber",new Vector3(-.53f,0,edge),new Vector3(.07f,1,.035f),trim);}
 }
 foreach(float y in new[]{-.43f,.43f}){if(alongX){Detail(detail,"Horizontal trim",new Vector3(0,y,.54f),new Vector3(1,.045f,.08f),trim);Detail(detail,"Horizontal trim",new Vector3(0,y,-.54f),new Vector3(1,.045f,.08f),trim);}else{Detail(detail,"Horizontal trim",new Vector3(.54f,y,0),new Vector3(.08f,.045f,1),trim);Detail(detail,"Horizontal trim",new Vector3(-.54f,y,0),new Vector3(.08f,.045f,1),trim);}}
 }
 count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC21 architecture processed: "+count+" | "+path);
 }
}
}
