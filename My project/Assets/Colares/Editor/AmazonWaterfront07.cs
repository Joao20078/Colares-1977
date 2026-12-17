using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace Colares.EditorTools {
public static class AmazonWaterfront07 {
 const string Folder="Assets/Colares/Generated/RC07";
 static Material timber,dark,rope,paint,water;
 static Material Mat(string n,Color c){
  string p=Folder+"/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m!=null)return m;
  var s=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
  if(s==null)s=Shader.Find("Unlit/Color");m=new Material(s);m.color=c;AssetDatabase.CreateAsset(m,p);return m;
 }
 static Transform Group(Transform p,string n,Vector3 pos){var o=new GameObject(n);o.transform.SetParent(p,false);o.transform.localPosition=pos;return o.transform;}
 static GameObject Part(Transform p,string n,Vector3 pos,Vector3 scale,Material m,PrimitiveType type=PrimitiveType.Cube,bool solid=true){
  var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;
  if(!solid)Object.DestroyImmediate(o.GetComponent<Collider>());return o;
 }
 static Mesh Hull(){
  string path=Folder+"/CanoeHull.asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old!=null)return old;
  var v=new List<Vector3>();var t=new List<int>();const int sections=24, sides=12;
  for(int i=0;i<=sections;i++){
   float f=i/(float)sections,z=(f-.5f)*5.4f,w=.68f*Mathf.Pow(Mathf.Max(.025f,Mathf.Sin(f*Mathf.PI)),.65f);
   for(int j=0;j<=sides;j++){float a=j/(float)sides*Mathf.PI;v.Add(new Vector3(Mathf.Cos(a)*w,-Mathf.Sin(a)*.42f+Mathf.Pow(Mathf.Abs(f-.5f)*2,3)*.24f,z));}
  }
  for(int i=0;i<sections;i++)for(int j=0;j<sides;j++){int a=i*(sides+1)+j,b=a+sides+1;t.AddRange(new[]{a,b,a+1,a+1,b,b+1,a+1,b,a,b+1,b,a+1});}
  var m=new Mesh();m.SetVertices(v);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,path);return m;
 }
 static void Boat(Transform root,Vector3 pos,float yaw,int index){
  var b=Group(root,"Fishing canoe "+index,pos);b.localRotation=Quaternion.Euler(0,yaw,0);
  var h=Group(b,"Curved wooden hull",Vector3.zero).gameObject;h.AddComponent<MeshFilter>().sharedMesh=Hull();h.AddComponent<MeshRenderer>().sharedMaterial=index%2==0?timber:paint;
  for(int i=-1;i<=1;i++)Part(b,"Bench",new Vector3(0,-.08f,i*1.15f),new Vector3(1.05f,.08f,.28f),dark);
  var o=Part(b,"Paddle",new Vector3(.25f,.05f,0),new Vector3(.045f,.045f,2.1f),timber,PrimitiveType.Cube,false);o.transform.localRotation=Quaternion.Euler(0,18,0);
  Part(b,"Paddle blade",new Vector3(.55f,.05f,.94f),new Vector3(.19f,.045f,.48f),timber,PrimitiveType.Cube,false);
 }
 [MenuItem("Colares/RC07.0 - Rebuild Amazon Waterfront")]
 public static void Upgrade(){
  var scene=SceneManager.GetActiveScene();if(!scene.IsValid()||string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open a saved RC03-RC06 world.");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC07");
  string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC07.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
  timber=Mat("Pier timber",new Color(.42f,.29f,.17f));dark=Mat("Wet timber",new Color(.22f,.15f,.09f));rope=Mat("Fiber rope",new Color(.58f,.45f,.26f));paint=Mat("Faded boat paint",new Color(.21f,.39f,.34f));water=Mat("River surface",new Color(.13f,.25f,.28f));
  if(water.HasProperty("_Smoothness"))water.SetFloat("_Smoothness",.72f);if(water.HasProperty("_Glossiness"))water.SetFloat("_Glossiness",.72f);
  var river=GameObject.Find("River");if(river!=null){var rr=river.GetComponent<Renderer>();if(rr!=null){var prev=rr.sharedMaterial;if(prev!=null&&prev.mainTexture!=null)water.mainTexture=prev.mainTexture;rr.sharedMaterial=water;if(river.GetComponent<Colares.AmazonRiverMotion>()==null)river.AddComponent<Colares.AmazonRiverMotion>();}}
  var old=GameObject.Find("Pier");if(old!=null)old.SetActive(false);
  var root=new GameObject("RC07 Waterfront").transform;
  for(int i=0;i<40;i++){float x=-48-i*.55f;Part(root,"Deck plank",new Vector3(x,.22f,-32),new Vector3(.55f,.18f,3.5f),i%4==0?dark:timber);
   if(i%5==0)foreach(int s in new[]{-1,1}){Part(root,"Pier support",new Vector3(x,-.35f,-32+s*1.45f),new Vector3(.22f,2,.22f),dark);Part(root,"Railing post",new Vector3(x,.8f,-32+s*1.6f),new Vector3(.15f,1.1f,.15f),timber);}
  }
  foreach(int s in new[]{-1,1})Part(root,"Railing",new Vector3(-58.7f,1.15f,-32+s*1.6f),new Vector3(21.5f,.13f,.13f),timber);
  for(int i=0;i<3;i++)Boat(root,new Vector3(-59-i*4,-.12f,-36-i*.4f),90+i*8,i);
  for(int i=0;i<4;i++){float x=-50-i*5;var l=new GameObject("Pier lantern").AddComponent<Light>();l.transform.SetParent(root,false);l.transform.localPosition=new Vector3(x,1.65f,-33.5f);l.type=LightType.Point;l.color=new Color(1,.7f,.38f);l.range=8;l.intensity=2;Part(root,"Lantern",l.transform.localPosition,new Vector3(.15f,.25f,.15f),rope,PrimitiveType.Cube,false);}
  for(int i=0;i<18;i++){float z=-75+i*8;Part(root,"Shore reed",new Vector3(-53,.3f,z),new Vector3(.12f,.7f,.12f),paint,PrimitiveType.Cylinder,false);}
  foreach(var c in Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))if(c.gameObject.scene==scene&&c.name=="Map boundary"&&c.transform.position.x< -50){
   var p=c.transform.position;p.x=-70;c.transform.position=p;
  }
  EditorUtility.SetDirty(water);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC07 Waterfront generated: "+copy);
 }
}
}
