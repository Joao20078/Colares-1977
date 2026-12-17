using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class AmazonSky082 {
 const string Folder="Assets/Colares/Generated/RC082";
 static Material Mat(string name,Color color){
  var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+name+".mat");
  var shader=Shader.Find("Unlit/Color")??Shader.Find("Universal Render Pipeline/Unlit");
  if(shader==null)throw new System.InvalidOperationException("Unlit shader missing");
  var m=new Material(shader);m.color=color;AssetDatabase.CreateAsset(m,path);return m;
 }
 [MenuItem("Colares/RC08.2 - Generate Sky and Weather")]
 public static void Upgrade(){
  var scene=SceneManager.GetActiveScene();
  if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open the latest Amazon World scene.");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC082");
  string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC082.unity");
  if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
  var root=new GameObject("RC082 Sky and Weather");
  var weather=root.AddComponent<Colares.AmazonWeather082>();
  var starMat=Mat("Stars",new Color(.65f,.75f,.9f));
  var moonMat=Mat("Moon",new Color(.85f,.88f,.78f));
  var rng=new System.Random(1977082);
  var v=new System.Collections.Generic.List<Vector3>();var indices=new System.Collections.Generic.List<int>();
  for(int i=0;i<420;i++){
   float a=(float)rng.NextDouble()*Mathf.PI*2,h=.12f+(float)rng.NextDouble()*.87f;
   var dir=new Vector3(Mathf.Cos(a)*Mathf.Sqrt(1-h*h),h,Mathf.Sin(a)*Mathf.Sqrt(1-h*h));
   var p=dir*125;var side=Vector3.Cross(dir,Vector3.up).normalized;var up=Vector3.Cross(side,dir);
   float size=.035f+(float)rng.NextDouble()*.09f;int n=v.Count;
   v.Add(p-side*size-up*size);v.Add(p+side*size-up*size);v.Add(p+side*size+up*size);v.Add(p-side*size+up*size);
   indices.AddRange(new[]{n,n+1,n+2,n,n+2,n+3,n+2,n+1,n,n+3,n+2,n});
  }
  var mesh=new Mesh();mesh.SetVertices(v);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();
  AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Stars.asset"));
  var stars=new GameObject("Star field");stars.transform.SetParent(root.transform,false);stars.AddComponent<MeshFilter>().sharedMesh=mesh;var sr=stars.AddComponent<MeshRenderer>();sr.sharedMaterial=starMat;sr.shadowCastingMode=ShadowCastingMode.Off;
  var moon=GameObject.CreatePrimitive(PrimitiveType.Sphere);moon.name="Moon disc";moon.transform.SetParent(root.transform,false);moon.transform.position=new Vector3(-45,82,75);moon.transform.localScale=Vector3.one*5;Object.DestroyImmediate(moon.GetComponent<Collider>());var mr=moon.GetComponent<Renderer>();mr.sharedMaterial=moonMat;mr.shadowCastingMode=ShadowCastingMode.Off;
  foreach(var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(l.gameObject.scene==scene&&l.type==LightType.Directional){weather.moon=l;break;}
  var rain=new GameObject("Local rainfall");rain.transform.SetParent(root.transform,false);var ps=rain.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  var main=ps.main;main.loop=true;main.playOnAwake=true;main.startLifetime=1.5f;main.startSpeed=0;main.startSize=.035f;main.maxParticles=1500;main.simulationSpace=ParticleSystemSimulationSpace.World;main.startColor=new Color(.5f,.65f,.8f,.5f);
  var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(18,.1f,18);
  var vel=ps.velocityOverLifetime;vel.enabled=true;vel.space=ParticleSystemSimulationSpace.World;vel.x=new ParticleSystem.MinMaxCurve(.6f);vel.y=new ParticleSystem.MinMaxCurve(-12f);vel.z=new ParticleSystem.MinMaxCurve(.3f);
  var em=ps.emission;em.rateOverTime=150;
  var pr=ps.GetComponent<ParticleSystemRenderer>();pr.renderMode=ParticleSystemRenderMode.Stretch;pr.lengthScale=4;pr.velocityScale=.1f;
  pr.sharedMaterial=Mat("Rain",new Color(.35f,.45f,.55f));weather.rain=ps;
  foreach(var cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))if(cam.gameObject.scene==scene){cam.farClipPlane=260;cam.backgroundColor=new Color(.035f,.065f,.105f);}
  RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=new Color(.055f,.085f,.12f);RenderSettings.fogStartDistance=45;RenderSettings.fogEndDistance=175;
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC08.2 saved: "+copy);
 }
}
}
