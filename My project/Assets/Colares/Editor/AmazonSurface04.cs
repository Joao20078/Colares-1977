using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;

namespace Colares.EditorTools {
public static class AmazonSurface04 {
 const string Folder="Assets/Colares/Generated/RC04";
 static float Noise(float x,float y){return Mathf.PerlinNoise(x,y);}
 static Texture2D Texture(string name,Color color,int mode){
  const int n=512;
  var t=new Texture2D(n,n,TextureFormat.RGBA32,true);
  var pixels=new Color[n*n];
  for(int y=0;y<n;y++)for(int x=0;x<n;x++){
   float u=x/(float)n,v=y/(float)n;
   float fine=Noise(u*93,v*93), coarse=Noise(u*9,v*9);
   float value=.65f+.45f*coarse+.2f*fine;
   if(mode==0)value=.65f+.4f*Noise(u*85,v*4)+.18f*fine-.22f*Mathf.Pow(Mathf.Abs(Mathf.Sin(u*95+Noise(u*5,v*3)*4)),18);
   if(mode==1)value=.65f+.4f*Noise(u*24,v*24)+.2f*fine-.18f*Mathf.Pow(Mathf.Abs(Mathf.Sin(v*50)),20);
   if(mode==2)value=.55f+.4f*coarse+.3f*fine;
   if(mode==3)value=.65f+.4f*Noise(u*12,v*60)+.18f*fine;
   pixels[y*n+x]=new Color(Mathf.Clamp01(color.r*value),Mathf.Clamp01(color.g*value),Mathf.Clamp01(color.b*value),1);
  }
  t.SetPixels(pixels);t.Apply();t.wrapMode=TextureWrapMode.Repeat;
  string path=Folder+"/"+name+".png";
  System.IO.File.WriteAllBytes(path,t.EncodeToPNG());Object.DestroyImmediate(t);
  AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
  return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
 }
 static Material Surface(string name,Color color,int mode,float smooth){
  string path=Folder+"/"+name+".mat";
  var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
  if(shader==null)shader=Shader.Find("Unlit/Texture");
  if(shader==null)throw new System.InvalidOperationException("No compatible shader found.");
  if(m==null){m=new Material(shader);AssetDatabase.CreateAsset(m,path);}else m.shader=shader;
  var tex=Texture(name,color,mode);m.mainTexture=tex;m.color=Color.white;
  if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",smooth);
  if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",smooth);
  EditorUtility.SetDirty(m);return m;
 }
 [MenuItem("Colares/RC04.0 - Upgrade Amazon Surfaces")]
 public static void Upgrade(){
  var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
  if(!scene.IsValid()||!scene.isLoaded||scene.path.Length==0){Debug.LogWarning("Open and save an Amazon scene first.");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!AssetDatabase.IsValidFolder("Assets/Colares/Generated"))AssetDatabase.CreateFolder("Assets/Colares","Generated");
  if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC04");
  string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC04.unity");
  if(!EditorSceneManager.SaveScene(scene,copy,true)){Debug.LogError("Could not save scene copy.");return;}
  scene=EditorSceneManager.OpenScene(copy);
  var timber=Surface("Timber",new Color(.48f,.32f,.19f),0,.12f);
  var dark=Surface("DarkTimber",new Color(.27f,.18f,.11f),0,.12f);
  var clay=Surface("Clay",new Color(.46f,.25f,.15f),1,.18f);
  var soil=Surface("Soil",new Color(.32f,.34f,.19f),2,.08f);
  var road=Surface("Road",new Color(.55f,.40f,.26f),2,.1f);
  var foliage=Surface("Foliage",new Color(.19f,.36f,.15f),2,.16f);
  var river=Surface("River",new Color(.14f,.28f,.30f),3,.65f);
  var wall=Surface("Plaster",new Color(.76f,.69f,.54f),2,.08f);
  int count=0;
  foreach(var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
   if(renderer.gameObject.scene!=scene || !renderer.enabled)continue;
   string n=renderer.name.ToLowerInvariant();Material m=null;
   if(n.Contains("roof"))m=clay;
   else if(n.Contains("river"))m=river;
   else if(n.Contains("road")||n.Contains("street")&&!n.Contains("pole")||n.Contains("path"))m=road;
   else if(n=="land")m=soil;
   else if(n.Contains("crown")||n.Contains("canopy"))m=foliage;
   else if(n.Contains("chapel body")||n=="chapel"||n=="tower"||n=="bell tower")m=wall;
   else if(n.Contains("trunk")||n.Contains("post")||n.Contains("stilt")||n.Contains("pole")||n.Contains("door"))m=dark;
   else if(n.Contains("board")||n.Contains("plank")||n.Contains("floor")||n.Contains("porch")||n.Contains("step")||n.Contains("table")||n.Contains("wall"))m=timber;
   if(m!=null){renderer.sharedMaterial=m;count++;}
  }
  RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.42f,.45f,.49f);
  RenderSettings.fogDensity=.006f;
  foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(l.gameObject.scene==scene&&l.type==LightType.Directional){l.intensity=1.05f;l.shadows=LightShadows.Soft;}
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  Debug.Log("RC04: "+count+" renderers upgraded. Scene: "+copy);
 }
}
}
