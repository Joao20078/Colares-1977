using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class RetroArchitecture35 {
 const string Folder="Assets/Colares/Generated/RC35";
 static Material Surface(Material source,string kind){
 string key=kind+"_"+AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(source))+"_"+source.name.GetHashCode().ToString("X");
 string path=Folder+"/"+key+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);if(old)return old;
 var m=new Material(source);var tex=new Texture2D(128,128,TextureFormat.RGB24,true);tex.filterMode=FilterMode.Point;tex.wrapMode=TextureWrapMode.Repeat;
 var original=source.mainTexture;RenderTexture rt=null;Texture2D sample=null;
 if(original){var previous=RenderTexture.active;try{rt=RenderTexture.GetTemporary(128,128,0,RenderTextureFormat.ARGB32);Graphics.Blit(original,rt);RenderTexture.active=rt;sample=new Texture2D(128,128,TextureFormat.RGB24,false);sample.ReadPixels(new Rect(0,0,128,128),0,0);sample.Apply();}finally{RenderTexture.active=previous;if(rt)RenderTexture.ReleaseTemporary(rt);}}
 Color tint=source.HasProperty("_BaseColor")?source.GetColor("_BaseColor"):source.HasProperty("_Color")?source.color:Color.white;
 for(int y=0;y<128;y++)for(int x=0;x<128;x++){Color col=(sample?sample.GetPixel(x,y):Color.white)*tint;float noise=Mathf.PerlinNoise(x*.17f,y*.17f);float stain=Mathf.PerlinNoise(x*.04f,y*.04f);float seam=kind=="wood"&&x%24==0?.65f:kind=="roof"&&y%16==0?.62f:1;col*=seam*(.75f+noise*.2f+stain*.15f);col.r=Mathf.Round(col.r*31)/31;col.g=Mathf.Round(col.g*31)/31;col.b=Mathf.Round(col.b*31)/31;tex.SetPixel(x,y,col);}
 if(sample)Object.DestroyImmediate(sample);tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+key+".asset");m.mainTexture=tex;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",Color.white);if(m.HasProperty("_Color"))m.SetColor("_Color",Color.white);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.08f);AssetDatabase.CreateAsset(m,path);return m;
 }
 static string Kind(string name){name=name.ToLowerInvariant();if(name.Contains("roof")||name.Contains("telhado"))return "roof";if(name.Contains("wall")||name.Contains("parede")||name.Contains("floor")||name.Contains("door")||name.Contains("table")||name.Contains("chair")||name.Contains("wood")||name.Contains("plank")||name.Contains("trim")||name.Contains("cabinet"))return "wood";return "prop";}
 [MenuItem("Colares/RC35.0 - Retro Architecture Overhaul")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC03 Amazon village"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC35");
 string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC35.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var cache=new Dictionary<string,Material>();var visited=new HashSet<Renderer>();int buildings=0;
 foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(t.gameObject.scene!=scene||!(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte")||t.name=="Posto de investigacao"||t.name=="Comercio local"||t.name=="Capela secundaria"))continue;buildings++;
 foreach(var rr in t.GetComponentsInChildren<MeshRenderer>(true)){if(!visited.Add(rr)||rr.GetComponentInParent<Colares.VillageResident10>())continue;var mats=rr.sharedMaterials;string kind=Kind(rr.name);for(int i=0;i<mats.Length;i++){var m=mats[i];if(!m||!m.shader||m.renderQueue>=3000)continue;string key=m.GetInstanceID()+kind;if(!cache.TryGetValue(key,out var retro)){retro=Surface(m,kind);cache.Add(key,retro);}mats[i]=retro;}rr.sharedMaterials=mats;}
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC35 buildings: "+buildings+" | renderers: "+visited.Count+" | materials: "+cache.Count+" | "+path);
 }
}
}