using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class GraphicsOverhaul13 {
 const string Folder="Assets/Colares/Generated/RC13";
 static Texture2D Texture(string name,int mode,bool normal){
 int size=512;var t=new Texture2D(size,size,TextureFormat.RGBA32,true,normal);
 var pixels=new Color32[size*size];
 for(int y=0;y<size;y++)for(int x=0;x<size;x++){
 float u=x/(float)size,v=y/(float)size;
 float h=Height(u,v,mode);
 if(normal){float dx=Height(u+1f/size,v,mode)-h,dy=Height(u,v+1f/size,mode)-h;var n=new Vector3(-dx*5,-dy*5,1).normalized;pixels[y*size+x]=new Color(n.x*.5f+.5f,n.y*.5f+.5f,n.z*.5f+.5f,1);}
 else {Color a=mode==0?new Color(.23f,.13f,.07f):mode==1?new Color(.28f,.16f,.11f):mode==2?new Color(.22f,.21f,.17f):new Color(.32f,.28f,.19f);pixels[y*size+x]=a*Mathf.Lerp(.65f,1.55f,h); }
 }
 t.SetPixels32(pixels);t.Apply();string p=AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+name+".png");System.IO.File.WriteAllBytes(p,t.EncodeToPNG());Object.DestroyImmediate(t);AssetDatabase.ImportAsset(p,ImportAssetOptions.ForceSynchronousImport);
 var importer=(TextureImporter)AssetImporter.GetAtPath(p);importer.wrapMode=TextureWrapMode.Repeat;importer.anisoLevel=4;if(normal)importer.textureType=TextureImporterType.NormalMap;importer.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
 }
 static float Height(float u,float v,int mode){
 float n=Mathf.PerlinNoise(u*18,v*18)*.35f+Mathf.PerlinNoise(u*85,v*85)*.15f;
 if(mode==0)return Mathf.Clamp01(n+.35f*Mathf.PerlinNoise(u*95,v*3)+.15f*Mathf.Abs(Mathf.Sin(u*160)));
 if(mode==1){float seam=Mathf.Min(Mathf.Repeat(u*8,1),Mathf.Repeat(v*12,1));return n+(seam<.055f?0:.4f);}
 return Mathf.Clamp01(n+.25f*Mathf.PerlinNoise(u*5,v*5)+.2f);
 }
 static Material Surface(string name,int mode){
 var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
 if(shader==null)throw new System.InvalidOperationException("Lit shader unavailable");
 var m=new Material(shader);var albedo=Texture(name+"_Albedo",mode,false);var normal=Texture(name+"_Normal",mode,true);
 m.mainTexture=albedo;m.color=Color.white;if(m.HasProperty("_BumpMap")){m.SetTexture("_BumpMap",normal);m.EnableKeyword("_NORMALMAP");}
 if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",mode==1?.22f:.12f);if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",0);
 AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+name+".mat"));return m;
 }
 static void Trim(Transform parent,Vector3 pos,Vector3 scale,Material mat){
 var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name="RC13 architectural trim";o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(o.GetComponent<Collider>());
 }
 [MenuItem("Colares/RC13.0 - Massive Graphics Overhaul")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open latest Amazon World scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC13");
 string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC13.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var wood=Surface("WeatheredWood",0);var roof=Surface("RoofTiles",1);var soil=Surface("Earth",2);var road=Surface("Road",3);
 int changed=0;
 foreach(var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
 if(renderer.gameObject.scene!=scene)continue;
 string n=renderer.name.ToLowerInvariant();Material replacement=null;
 if(n.Contains("roof")||n.Contains("telhado"))replacement=roof;
 else if(n.Contains("road")||n.Contains("path")||n.Contains("estrada"))replacement=road;
 else if(n.Contains("terrain")||n.Contains("ground")||n.Contains("land mesh"))replacement=soil;
 else if(n.Contains("plank")||n.Contains("wood")||n.Contains("porch")||n.Contains("pier deck")||n.Contains("wall")&&renderer.transform.parent!=null&&renderer.transform.parent.name.StartsWith("Casa "))replacement=wood;
 if(replacement!=null){renderer.sharedMaterial=replacement;changed++;}
 }
 foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){
 if(l.gameObject.scene!=scene)continue;
 if(l.type==LightType.Point){l.color=Color.Lerp(l.color,new Color(1,.73f,.43f),.35f);l.shadows=LightShadows.None;}
 if(l.type==LightType.Directional){l.shadows=LightShadows.Soft;l.shadowBias=.045f;l.shadowNormalBias=.35f;}
 }
 RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.13f,.17f,.23f);RenderSettings.ambientEquatorColor=new Color(.08f,.10f,.12f);RenderSettings.ambientGroundColor=new Color(.045f,.04f,.035f);
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC13 graphics: "+changed+" renderers updated. "+copy);
 }
}
}
