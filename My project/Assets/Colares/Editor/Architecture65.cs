using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Architecture65 {
 const string Folder="Assets/Colares/Generated/RC65";
 static Material Surface(string name,Color tint,bool roof){
 var path=Folder+"/"+name+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);if(old)return old;
 var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");
 var tex=new Texture2D(128,128,TextureFormat.RGB24,true);var p=new Color32[128*128];
 for(int y=0;y<128;y++)for(int x=0;x<128;x++){float grain=Mathf.PerlinNoise(x*.09f,y*.005f)*.25f+Mathf.PerlinNoise(x*.013f,y*.013f)*.25f;float seam=roof?(y%96<4?.45f:1):(x%128<3?.45f:1);p[y*128+x]=(Color32)(tint*(.65f+grain)*seam);}
 tex.filterMode=FilterMode.Point;tex.SetPixels32(p);tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+name+".asset");var m=new Material(shader);m.mainTexture=tex;if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.18f);AssetDatabase.CreateAsset(m,path);return m;
 }
 static void Part(Transform parent,string name,Vector3 pos,Vector3 scale,Material mat){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(o.GetComponent<Collider>());}
 [MenuItem("Colares/RC65.0 - Architecture Geometry Remaster")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC65");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC65.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var woods=new[]{Surface("Cedar",new Color(.53f,.36f,.23f),false),Surface("FadedBlue",new Color(.34f,.47f,.49f),false),Surface("FadedCream",new Color(.67f,.59f,.43f),false),Surface("FadedGreen",new Color(.39f,.46f,.31f),false)};
 var trim=Surface("DarkTimber",new Color(.27f,.18f,.11f),false);var roof=Surface("ClayRoof",new Color(.48f,.25f,.15f),true);
 int count=0,parts=0;
 foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(t.gameObject.scene!=scene||!(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte")||t.name=="Posto de investigacao"||t.name=="Comercio local"||t.name=="Capela secundaria"||t.name.StartsWith("Residencia isolada")||t.name=="Armazem abandonado"))continue;
 var material=woods[count%woods.Length];count++;
 foreach(var rr in t.GetComponentsInChildren<MeshRenderer>()){
 string n=rr.name.ToLowerInvariant();if(n.Contains("roof")||n.Contains("telhado")){if(!rr.GetComponent<BoxCollider>())continue;var panel=rr.transform;var oldRoof=panel.Find("RC65 Eaves");if(oldRoof)Object.DestroyImmediate(oldRoof.gameObject);var e=new GameObject("RC65 Eaves").transform;e.SetParent(panel,false);foreach(int side in new[]{-1,1}){Part(e,"Fascia",new Vector3(0,-.55f,side*.49f),new Vector3(1.04f,.65f,.035f),trim);parts++;}continue;}
 if(!(n.Contains("wall")||n.Contains("parede")||n.Contains("front")||n.Contains("back")||n.Contains("side"))||!rr.GetComponent<BoxCollider>())continue;
 var wall=rr.transform;var s=wall.localScale;bool x=Mathf.Abs(s.x)>Mathf.Abs(s.z);if(Mathf.Abs(s.y)<1.5f||Mathf.Max(Mathf.Abs(s.x),Mathf.Abs(s.z))<.8f)continue;
 var previous=wall.Find("RC32 Joinery");if(previous)previous.gameObject.SetActive(false);var old=wall.Find("RC65 Joinery");if(old)Object.DestroyImmediate(old.gameObject);
 var g=new GameObject("RC65 Joinery").transform;g.SetParent(wall,false);
 foreach(float face in new[]{-.56f,.56f}){foreach(float y in new[]{-.45f,.43f}){Part(g,"Timber rail",x?new Vector3(0,y,face):new Vector3(face,y,0),x?new Vector3(1,.035f,.045f):new Vector3(.045f,.035f,1),trim);parts++;}
 foreach(float edge in new[]{-.47f,.47f}){Part(g,"Corner board",x?new Vector3(edge,0,face):new Vector3(face,0,edge),x?new Vector3(.04f,1,.05f):new Vector3(.05f,1,.04f),trim);parts++;}int boards=Mathf.Clamp(Mathf.RoundToInt(Mathf.Max(Mathf.Abs(s.x),Mathf.Abs(s.z))/.55f),2,16);for(int j=1;j<boards;j++){float q=-.5f+j/(float)boards;Part(g,"Vertical timber seam",x?new Vector3(q,0,face):new Vector3(face,0,q),x?new Vector3(.008f,.85f,.025f):new Vector3(.025f,.85f,.008f),trim);parts++;}}
 }
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC65 buildings: "+count+" | joinery: "+parts+" | "+path);
 }
}
}