using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class WorldDetail1242 {
 const string Folder="Assets/Colares/Generated/RC1242";
 static Material Mat(string n,string tex,Color c){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+tex+".png");m.SetFloat("_Smoothness",.15f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+n+".mat"));return m;}
 static void Box(Transform root,string n,Vector3 p,Vector3 size,Material m,float angle=0){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(root,false);g.transform.localPosition=p;g.transform.localScale=size;g.transform.localRotation=Quaternion.Euler(0,angle,0);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 static bool Ground(Vector3 p,out Vector3 result){result=p;foreach(var hit in Physics.RaycastAll(p+Vector3.up*4,Vector3.down,9,~0,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))continue;result=hit.point;return true;}return false;}
 static bool Free(Vector3 p,Vector3 half){foreach(var c in Physics.OverlapBox(p,half,Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){string n=c.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))return false;}return true;}
 [MenuItem("Colares/RC124.2 - World Detail Revolution")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!Shader.Find("Universal Render Pipeline/Lit")){Debug.LogError("Open latest Colares scene.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1242");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1242.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var old=GameObject.Find("RC1242 World details");if(old)Object.DestroyImmediate(old);var root=new GameObject("RC1242 World details").transform;
 var wood=Mat("Weathered timber","Wood_Aged",new Color(.65f,.58f,.48f));var metal=Mat("Weathered metal","Roof_RustedMetal",new Color(.62f,.59f,.52f));var soil=Mat("Garden soil","Forest_Soil",new Color(.6f,.55f,.45f));
 var houses=new List<Transform>();foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte ")||t.name=="Abandoned residence"||t.name=="Observation outpost")houses.Add(t);
 houses.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));int sites=0;foreach(var h in houses){Vector3 candidate=h.TransformPoint(new Vector3(0,0,5.6f));if(!Ground(candidate,out var p)||Mathf.Abs(p.x)<6||!Free(p+Vector3.up*.6f,new Vector3(1.4f,.55f,1.4f)))continue;
 var group=new GameObject("Rear yard "+h.name).transform;group.SetParent(root,false);group.position=p;group.rotation=h.rotation;
 if(sites%3==0){for(int i=0;i<5;i++)Box(group,"Firewood",new Vector3((i-2)*.19f,.12f,0),new Vector3(.15f,.2f,.85f),wood,i*3);for(int i=0;i<4;i++)Box(group,"Upper firewood",new Vector3((i-1.5f)*.19f,.31f,0),new Vector3(.15f,.18f,.75f),wood,90);}
 else if(sites%3==1){Box(group,"Work bench",new Vector3(0,.78f,0),new Vector3(1.5f,.12f,.55f),wood);foreach(float x in new[]{-.6f,.6f})foreach(float z in new[]{-.18f,.18f})Box(group,"Bench leg",new Vector3(x,.38f,z),new Vector3(.12f,.76f,.12f),wood);Box(group,"Metal basin",new Vector3(.3f,.88f,0),new Vector3(.4f,.12f,.35f),metal);}
 else{Box(group,"Garden bed",new Vector3(0,.08f,0),new Vector3(1.6f,.16f,1),soil);foreach(float z in new[]{-.53f,.53f})Box(group,"Garden border",new Vector3(0,.16f,z),new Vector3(1.7f,.25f,.1f),wood);foreach(float x in new[]{-.83f,.83f})Box(group,"Garden border",new Vector3(x,.16f,0),new Vector3(.1f,.25f,1),wood);}
 sites++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC124.2: "+sites+" safe rear yard detail groups. "+path);}
}
}