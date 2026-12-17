using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class WorldOverhaul41 {
 const string Folder="Assets/Colares/Generated/RC41";
 static Material Mat(string n,Color tint){string path=Folder+"/"+n+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);if(old)return old;var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");var m=new Material(shader);var tex=new Texture2D(128,128,TextureFormat.RGB24,true);tex.filterMode=FilterMode.Point;for(int y=0;y<128;y++)for(int x=0;x<128;x++){float grain=Mathf.PerlinNoise(x*.19f,y*.035f);tex.SetPixel(x,y,tint*(.65f+grain*.45f)*(x%32==0?.65f:1));}tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+n+".asset");m.mainTexture=tex;if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.05f);AssetDatabase.CreateAsset(m,path);return m;}
 static Transform Group(Transform p,string n,Vector3 pos){var t=new GameObject(n).transform;t.SetParent(p,false);t.localPosition=pos;return t;}
 static GameObject Box(Transform p,string n,Vector3 pos,Vector3 size,Material m,bool solid=false){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=m;if(!solid)Object.DestroyImmediate(o.GetComponent<Collider>());return o;}
 static void Bench(Transform p,Vector3 pos,Material wood){var g=Group(p,"Wooden bench",pos);Box(g,"Seat",new Vector3(0,.46f,0),new Vector3(1.5f,.09f,.4f),wood,true);foreach(float x in new[]{-.6f,.6f})Box(g,"Support",new Vector3(x,.22f,0),new Vector3(.12f,.44f,.34f),wood);}
 [MenuItem("Colares/RC41.0 - Massive World Overhaul")]
 public static void Install(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")){Debug.LogWarning("Open RC18 or later scene.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC41");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC41.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var wood=Mat("Old timber",new Color(.37f,.24f,.13f));var dark=Mat("Dark wood",new Color(.19f,.13f,.08f));var cloth=Mat("Cotton",new Color(.56f,.52f,.39f));var metal=Mat("Weathered metal",new Color(.32f,.34f,.32f));var paper=Mat("Paper",new Color(.7f,.65f,.48f));int count=0;
 var expansion=GameObject.Find("RC18 World Expansion").transform;
 foreach(var t in expansion.GetComponentsInChildren<Transform>()){if(!(t.name.StartsWith("Residencia norte ")||t.name=="Posto de investigacao"||t.name=="Comercio local"||t.name=="Capela secundaria"))continue;var floor=t.Find("Floor");if(!floor)continue;float w=floor.localScale.x,d=floor.localScale.z;var prior=t.Find("RC41 Details");if(prior)Object.DestroyImmediate(prior.gameObject);var g=Group(t,"RC41 Details",Vector3.zero);count++;
 for(int i=0;i<Mathf.CeilToInt(w/.32f);i++){float x=-w/2+.16f+i*.32f;if(x>w/2-.08f)break;Box(g,"Floorboard",new Vector3(x,.245f,0),new Vector3(.30f,.025f,d-.2f),wood);}
 foreach(float side in new[]{-1f,1f}){float x=side*(w/2-.25f);Box(g,"Interior baseboard",new Vector3(x,.35f,0),new Vector3(.08f,.2f,d-.4f),dark);Box(g,"Porch post",new Vector3(side*(w/2-.4f),1.5f,-d/2-1),new Vector3(.16f,3,.16f),dark);}
 Box(g,"Porch deck",new Vector3(0,.10f,-d/2-.8f),new Vector3(w,.2f,1.6f),wood,true);Box(g,"Porch awning",new Vector3(0,3,-d/2-.8f),new Vector3(w+.3f,.13f,1.8f),dark);
 if(t.name.StartsWith("Residencia")){var bed=Group(g,"Bed",new Vector3(-w/2+.8f,0,d/2-1.25f));Box(bed,"Frame",new Vector3(0,.45f,0),new Vector3(1.1f,.25f,2),wood,true);Box(bed,"Mattress",new Vector3(0,.64f,0),new Vector3(1.05f,.16f,1.9f),cloth);Box(bed,"Pillow",new Vector3(0,.77f,.65f),new Vector3(.7f,.12f,.38f),paper);Box(bed,"Headboard",new Vector3(0,.8f,.98f),new Vector3(1.1f,1,.1f),dark);}
 else if(t.name=="Capela secundaria"){for(int i=0;i<3;i++)foreach(float s in new[]{-1f,1f})Bench(g,new Vector3(s*1.6f,0,-2+i*1.5f),wood);Box(g,"Altar",new Vector3(0,.75f,d/2-.8f),new Vector3(2,.9f,.65f),wood,true);}
 else {var shelf=Group(g,"Storage shelf",new Vector3(-w/2+.4f,0,d/2-1.2f));foreach(float y in new[]{.35f,.85f,1.35f}){Box(shelf,"Shelf",new Vector3(0,y,0),new Vector3(.55f,.08f,1.8f),wood,true);for(int i=0;i<4;i++)Box(shelf,"Storage item",new Vector3(0,y+.18f,-.65f+i*.4f),new Vector3(.28f,.28f,.25f),i%2==0?paper:metal);}foreach(float z in new[]{-.9f,.9f})Box(shelf,"Upright",new Vector3(0,.85f,z),new Vector3(.55f,1.7f,.08f),dark);}
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC41 upgraded buildings: "+count+" | "+path);
 }
}
}