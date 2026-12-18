using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class EnvironmentalStory1271 {
 const string Folder="Assets/Colares/Generated/RC1271";
 static Material Mat(string n,string tex,Color c){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+tex+".png");m.SetFloat("_Smoothness",.15f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+n+".mat"));return m;}
 static void Box(Transform root,string n,Vector3 p,Vector3 size,Material m,float angle=0){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(root,false);g.transform.localPosition=p;g.transform.localScale=size;g.transform.localRotation=Quaternion.Euler(0,angle,0);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 static bool Ground(Vector3 p,out Vector3 result){result=p;foreach(var hit in Physics.RaycastAll(p+Vector3.up*4,Vector3.down,9,~0,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))continue;result=hit.point;return true;}return false;}
 static bool Free(Vector3 p,Vector3 half){foreach(var c in Physics.OverlapBox(p,half,Quaternion.identity,~0,QueryTriggerInteraction.Ignore)){string n=c.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))return false;}return true;}
 [MenuItem("Colares/RC127.1 - Environmental Storytelling")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!Shader.Find("Universal Render Pipeline/Lit")){Debug.LogError("Open latest Colares scene.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1271");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1271.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var old=GameObject.Find("RC1271 World details");if(old)Object.DestroyImmediate(old);var root=new GameObject("RC1271 World details").transform;
 var wood=Mat("Weathered timber","Wood_Aged",new Color(.65f,.58f,.48f));var metal=Mat("Weathered metal","Roof_RustedMetal",new Color(.62f,.59f,.52f));var soil=Mat("Garden soil","Forest_Soil",new Color(.6f,.55f,.45f));
 var cloth=Mat("Faded cotton","Wood_Aged",new Color(.64f,.61f,.48f));var blue=Mat("Blue cotton","Wood_Aged",new Color(.32f,.43f,.48f));var rope=Mat("Hemp rope","Wood_Aged",new Color(.43f,.35f,.22f));
 var houses=new List<Transform>();foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte ")||t.name=="Abandoned residence"||t.name=="Observation outpost")houses.Add(t);
 houses.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));int sites=0;foreach(var h in houses){Vector3 candidate=h.TransformPoint(new Vector3(4.9f,0,1.6f));if(!Ground(candidate,out var p)||Mathf.Abs(p.x)<6||!Free(p+Vector3.up*1.2f,new Vector3(1.4f,1.15f,1.2f)))continue;
 var group=new GameObject("Household detail "+h.name).transform;group.SetParent(root,false);group.position=p;group.rotation=h.rotation;
 if(sites%3==0){foreach(float x in new[]{-1.15f,1.15f})Box(group,"Clothesline post",new Vector3(x,.95f,0),new Vector3(.09f,1.9f,.09f),wood);Box(group,"Clothesline",new Vector3(0,1.8f,0),new Vector3(2.3f,.025f,.025f),rope);for(int i=0;i<4;i++){float x=-.82f+i*.54f;Box(group,"Hanging laundry",new Vector3(x,1.48f,0),new Vector3(.43f,.63f,.025f),i%2==0?cloth:blue);foreach(float dx in new[]{-.13f,.13f})Box(group,"Wooden peg",new Vector3(x+dx,1.79f,.015f),new Vector3(.035f,.09f,.04f),wood);}}
 else if(sites%3==1){for(int i=0;i<2;i++){float x=(i-.5f)*.8f;Box(group,"Chair seat",new Vector3(x,.46f,0),new Vector3(.43f,.07f,.44f),wood);foreach(float dx in new[]{-.17f,.17f})foreach(float z in new[]{-.17f,.17f})Box(group,"Chair leg",new Vector3(x+dx,.23f,z),new Vector3(.055f,.46f,.055f),wood);foreach(float dx in new[]{-.17f,.17f})Box(group,"Back upright",new Vector3(x+dx,.73f,.18f),new Vector3(.055f,.54f,.055f),wood);for(int j=0;j<3;j++)Box(group,"Back slat",new Vector3(x,.63f+j*.13f,.18f),new Vector3(.4f,.075f,.045f),wood);}}
 else{Box(group,"Net drying frame top",new Vector3(0,1.65f,0),new Vector3(1.8f,.09f,.09f),wood);foreach(float x in new[]{-.85f,.85f})Box(group,"Net frame post",new Vector3(x,.85f,0),new Vector3(.09f,1.7f,.09f),wood);for(int i=0;i<15;i++)Box(group,"Net vertical cord",new Vector3(-.7f+i*.1f,1.05f,0),new Vector3(.012f,1.1f,.012f),rope);for(int i=0;i<12;i++)Box(group,"Net horizontal cord",new Vector3(0,.5f+i*.1f,0),new Vector3(1.4f,.012f,.012f),rope);for(int i=0;i<3;i++)Box(group,"Fishing supply crate",new Vector3((i-1)*.48f,.18f,.65f),new Vector3(.42f,.36f,.42f),wood);}
 sites++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC127.1: "+sites+" safe household detail groups. "+path);}
}
}