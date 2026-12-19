using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Porches1451 {
 const string Folder="Assets/Colares/Generated/RC1451";
 static Material Mat(string n,string tex,Color c){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+tex+".png");m.SetFloat("_Smoothness",.15f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+n+".mat"));return m;}
 static void Box(Transform root,string n,Vector3 p,Vector3 size,Material m,float angle=0){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(root,false);g.transform.localPosition=p;g.transform.localScale=size;g.transform.localRotation=Quaternion.Euler(0,angle,0);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 [MenuItem("Colares/RC145.1 - Porches and Outdoor Furniture")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Shader.Find("Universal Render Pipeline/Lit"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1451");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1451.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var wood=Mat("Interior timber","Wood_Aged",new Color(.67f,.54f,.39f));var metal=Mat("Tin","Roof_RustedMetal",new Color(.62f,.64f,.59f));var paper=Mat("Paper","",new Color(.68f,.60f,.43f));
 int count=0;Physics.SyncTransforms();
 foreach(var h in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(h.gameObject.scene!=scene||!(h.name.StartsWith("Casa ")||h.name.StartsWith("Residencia norte ")))continue;
 if(h.Find("RC1451 Porch"))continue;
 var floor=h.Find("Floor");if(!floor)continue;float w=floor.localScale.x,d=floor.localScale.z;if(w<3||d<3||w>12||d>12)continue;Vector3 local=new Vector3((count%2==0?-1:1)*(w*.5f-.85f),0,-d*.5f-.65f);var p=h.TransformPoint(local);
 if(!Physics.Raycast(p+Vector3.up*1.8f,Vector3.down,out var hit,2.0f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||!hit.transform.IsChildOf(h)||!(hit.collider.name.ToLowerInvariant().Contains("porch")||hit.collider.name.ToLowerInvariant().Contains("deck")||hit.collider.name.ToLowerInvariant().Contains("varanda")))continue;
 var pos=hit.point;var center=pos+Vector3.up*.53f;
 if(Physics.CheckBox(center,new Vector3(.52f,.48f,.28f),h.rotation,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
 var g=new GameObject("RC1451 Porch").transform;g.SetParent(h,false);g.position=pos;g.rotation=h.rotation;
 if(count%3!=2){
 for(int j=0;j<3;j++)Box(g,"Bench seat slat",new Vector3(0,.46f,(j-1)*.12f),new Vector3(.94f,.055f,.11f),wood);
 foreach(float xx in new[]{-.38f,.38f})foreach(float zz in new[]{-.13f,.13f})Box(g,"Bench leg",new Vector3(xx,.22f,zz),new Vector3(.075f,.44f,.075f),wood);
 Box(g,"Bench brace",new Vector3(0,.19f,0),new Vector3(.82f,.065f,.07f),wood);
 }else{
 Box(g,"Storage crate",new Vector3(0,.19f,0),new Vector3(.56f,.38f,.38f),wood);
 foreach(float xx in new[]{-.23f,.23f})Box(g,"Crate rim",new Vector3(xx,.40f,0),new Vector3(.055f,.045f,.40f),wood);
 Box(g,"Tin container",new Vector3(.05f,.49f,0),new Vector3(.15f,.16f,.14f),metal);
 }
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC1451 interior groups: "+count+" | "+path);}
}
}