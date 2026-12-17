using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Materials94 {
 const string Folder="Assets/Colares/Generated/RC94";
 static Material Make(string name,Color tint,int kind){
 var path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;
 var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");m=new Material(shader);
 var tex=new Texture2D(256,256,TextureFormat.RGBA32,true);tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Repeat;
 for(int y=0;y<256;y++)for(int x=0;x<256;x++){float u=x/256f,v=y/256f;float coarse=Mathf.PerlinNoise(u*9,v*9),fine=Mathf.PerlinNoise(u*83,v*83);float a=.65f+.35f*coarse+.18f*fine;
 if(kind==0){float rib=Mathf.Abs(Mathf.Sin(u*16*Mathf.PI));a*=.65f+.35f*rib;if(y%64<3)a*=.65f;}
 if(kind==1){a*=.8f+.2f*Mathf.PerlinNoise(u*150,v*150);}
 if(kind==2){a*=.75f+.35f*Mathf.PerlinNoise(u*65,v*4);if(x%64<2)a*=.55f;}
 tex.SetPixel(x,y,new Color(tint.r*a,tint.g*a,tint.b*a,1));}
 tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+name+".asset");m.mainTexture=tex;if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",kind==2?.23f:.08f);AssetDatabase.CreateAsset(m,path);return m;}
 [MenuItem("Colares/RC94.0 - Remaster PSX Materials")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(!GameObject.Find("RC03 Amazon village")||string.IsNullOrEmpty(scene.path))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC94");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC94.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var roof=Make("Weathered roofing",new Color(.43f,.39f,.33f),0);var soil=Make("Amazon soil",new Color(.39f,.36f,.23f),1);var wood=Make("Canoe planks",new Color(.54f,.36f,.21f),2);var road=Make("Dirt road",new Color(.48f,.36f,.24f),1);int count=0;
 foreach(var rr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){if(rr.gameObject.scene!=scene)continue;string n=rr.name.ToLowerInvariant();Material mat=null;if(n=="roof"||n=="roof ridge cap")mat=roof;else if(n=="land"||n=="main street"||n=="pier path"||n.Contains("terrain"))mat=n.Contains("street")||n.Contains("path")?road:soil;else if(n=="floor plank"||n=="gunwale segment"||n=="paddle blade")mat=wood;if(!mat)continue;rr.sharedMaterial=mat;count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC94 updated "+count+" renderers: "+path);}
}
}