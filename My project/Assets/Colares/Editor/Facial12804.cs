using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Facial12804 {
 const string Folder="Assets/Colares/Generated/RC12804";
 static Material Face(string key,Color skin,int id){
 string path=Folder+"/"+key+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
 var tex=new Texture2D(128,128,TextureFormat.RGB24,false);tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Clamp;
 for(int y=0;y<128;y++)for(int x=0;x<128;x++){
 float u=x/127f,v=y/127f,d=Mathf.Abs(u-.5f);Color c=skin*(.88f+.19f*Mathf.PerlinNoise(x*.17f,y*.17f));
 float eyeX=(d-.092f)/.045f,eyeY=(v-.585f)/.023f;float eye=eyeX*eyeX+eyeY*eyeY;
 if(eye<1.25f)c=Color.Lerp(c,skin*.48f,.75f);
 if(eye<.8f)c=new Color(.64f,.59f,.49f);
 if(eye<.8f&&Mathf.Abs(d-.092f)<.013f)c=new Color(.12f,.085f,.055f);
 if(eye<.8f&&Mathf.Abs(d-.092f)<.006f)c=new Color(.045f,.035f,.025f);
 if(d>.05f&&d<.14f&&Mathf.Abs(v-(.635f+.012f*Mathf.Sin((d-.05f)*35)))<.009f)c=skin*.36f;
 if(d<.035f&&v>.45f&&v<.56f)c*=1.10f;
 if(d>.033f&&d<.055f&&v>.45f&&v<.49f)c*=.78f;
 if(d<.075f&&Mathf.Abs(v-(.345f+.012f*d/.075f))<.009f)c=Color.Lerp(c,new Color(.25f,.12f,.09f),.65f);
 if((id==0||id==2)&&d<.09f&&v>.365f&&v<.41f)c=Color.Lerp(c,id==0?new Color(.33f,.31f,.28f):new Color(.16f,.12f,.09f),.7f);
 if((id==0||id==1||id==5)&&d<.17f&&v>.69f&&v<.77f&&y%4==0)c*=.87f;
 tex.SetPixel(x,y,c);}
 tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+key+".asset");m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.mainTexture=tex;m.SetFloat("_Smoothness",.03f);AssetDatabase.CreateAsset(m,path);return m;
 }
 [MenuItem("Colares/RC128.0.4 - Facial Remastered")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Shader.Find("Universal Render Pipeline/Lit"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC12804");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC12804.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var colors=new[]{new Color(.65f,.46f,.32f),new Color(.68f,.49f,.36f),new Color(.53f,.35f,.23f),new Color(.72f,.51f,.37f),new Color(.59f,.40f,.27f),new Color(.65f,.46f,.33f)};int count=0;
 foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){if(n.gameObject.scene!=scene)continue;string k=(n.residentName??n.name).ToLowerInvariant();int id=k.Contains("bento")?0:k.Contains("celina")?1:k.Contains("raimundo")?2:k.Contains("luzia")?3:k.Contains("francisca")?5:4;
 foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){var rr=f.GetComponent<MeshRenderer>();if(!rr)continue;if(f.name.ToLowerInvariant()=="face"){rr.sharedMaterial=Face("Face_"+id,colors[id],id);count++;}else if(f.name=="Moustache"&&f.transform.parent&&f.transform.parent.name=="RC1261 Details")rr.enabled=false;}}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC128.0.4 faces: "+count+" | "+path);}
}
}