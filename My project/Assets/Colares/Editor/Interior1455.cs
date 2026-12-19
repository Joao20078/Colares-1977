using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Interior1455 {
 const string Folder="Assets/Colares/Generated/RC1455";
 static Material Mat(string n,string tex,Color c){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+tex+".png");m.SetFloat("_Smoothness",.15f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+n+".mat"));return m;}
 static void Box(Transform root,string n,Vector3 p,Vector3 size,Material m,float angle=0){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(root,false);g.transform.localPosition=p;g.transform.localScale=size;g.transform.localRotation=Quaternion.Euler(0,angle,0);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 [MenuItem("Colares/RC145.5 - Interior Revolution")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Shader.Find("Universal Render Pipeline/Lit"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1455");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1455.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var wood=Mat("Interior timber","Wood_Aged",new Color(.67f,.54f,.39f));var metal=Mat("Tin","Roof_RustedMetal",new Color(.62f,.64f,.59f));var paper=Mat("Paper","",new Color(.68f,.60f,.43f));
 int count=0;Physics.SyncTransforms();
 foreach(var h in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(h.gameObject.scene!=scene||!(h.name.StartsWith("Casa ")||h.name.StartsWith("Residencia norte ")))continue;
 if(h.Find("RC1455 Interior"))continue;
 Vector3 local=new Vector3(2.25f,0,1.85f);var p=h.TransformPoint(local);
 if(!Physics.Raycast(p+Vector3.up*2.2f,Vector3.down,out var hit,2.4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||!hit.transform.IsChildOf(h)||!hit.collider.name.ToLowerInvariant().Contains("floor"))continue;
 var pos=hit.point;var center=pos+Vector3.up*.79f;
 if(Physics.CheckBox(center,new Vector3(.52f,.72f,.32f),h.rotation,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
 var g=new GameObject("RC1455 Interior").transform;g.SetParent(h,false);g.position=pos;g.rotation=h.rotation;
 if(count%2==0){
 Box(g,"Cabinet back",new Vector3(0,.68f,.23f),new Vector3(.94f,1.24f,.06f),wood);
 foreach(float side in new[]{-1f,1f})Box(g,"Cabinet side",new Vector3(side*.45f,.68f,0),new Vector3(.065f,1.24f,.46f),wood);
 foreach(float y in new[]{.12f,.52f,.92f,1.30f})Box(g,"Cabinet shelf",new Vector3(0,y,0),new Vector3(.94f,.055f,.46f),wood);
 for(int j=0;j<3;j++)Box(g,"Tin pantry container",new Vector3(-.27f+j*.25f,.65f,0),new Vector3(.13f,.20f,.13f),metal);
 Box(g,"Folded cloth",new Vector3(.15f,1.00f,0),new Vector3(.32f,.08f,.25f),paper);
 }else{
 Box(g,"Chest body",new Vector3(0,.29f,0),new Vector3(.94f,.58f,.48f),wood);
 Box(g,"Chest lid",new Vector3(0,.61f,0),new Vector3(1.0f,.075f,.53f),wood);
 foreach(float side in new[]{-1f,1f})Box(g,"Chest metal strap",new Vector3(side*.30f,.655f,0),new Vector3(.045f,.015f,.51f),metal);
 Box(g,"Chest latch",new Vector3(0,.53f,-.25f),new Vector3(.075f,.13f,.035f),metal);
 Box(g,"Folded newspaper prop",new Vector3(.22f,.67f,0),new Vector3(.29f,.025f,.20f),paper,12);
 }
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC1455 interior groups: "+count+" | "+path);}
}
}