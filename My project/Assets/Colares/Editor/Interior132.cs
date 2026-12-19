using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Interior132 {
 const string Folder="Assets/Colares/Generated/RC132";
 static Material Mat(string n,string tex,Color c){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+tex+".png");m.SetFloat("_Smoothness",.15f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+n+".mat"));return m;}
 static void Box(Transform root,string n,Vector3 p,Vector3 size,Material m,float angle=0){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(root,false);g.transform.localPosition=p;g.transform.localScale=size;g.transform.localRotation=Quaternion.Euler(0,angle,0);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 [MenuItem("Colares/RC132.0 - Interior and Architecture Remastered")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Shader.Find("Universal Render Pipeline/Lit"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC132");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC132.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var wood=Mat("Interior timber","Wood_Aged",new Color(.67f,.54f,.39f));var metal=Mat("Tin","Roof_RustedMetal",new Color(.62f,.64f,.59f));var paper=Mat("Paper","",new Color(.68f,.60f,.43f));
 int count=0;Physics.SyncTransforms();
 foreach(var h in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(h.gameObject.scene!=scene||!(h.name.StartsWith("Casa ")||h.name.StartsWith("Residencia norte ")))continue;
 if(h.Find("RC132 Interior"))continue;
 Vector3 local=new Vector3(-2.25f,0,1.85f);var p=h.TransformPoint(local);
 if(!Physics.Raycast(p+Vector3.up*2.2f,Vector3.down,out var hit,2.4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||!hit.transform.IsChildOf(h)||!hit.collider.name.ToLowerInvariant().Contains("floor"))continue;
 var pos=hit.point;var center=pos+Vector3.up*.62f;
 if(Physics.CheckBox(center,new Vector3(.48f,.55f,.28f),h.rotation,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
 var g=new GameObject("RC132 Interior").transform;g.SetParent(h,false);g.position=pos;g.rotation=h.rotation;
 Box(g,"Side table top",new Vector3(0,.72f,0),new Vector3(.86f,.08f,.44f),wood);
 foreach(float x in new[]{-.35f,.35f})foreach(float z in new[]{-.16f,.16f})Box(g,"Table leg",new Vector3(x,.34f,z),new Vector3(.07f,.68f,.07f),wood);
 Box(g,"Lower shelf",new Vector3(0,.22f,0),new Vector3(.74f,.05f,.35f),wood);
 if(count%2==0){Box(g,"Closed notebook",new Vector3(-.18f,.78f,0),new Vector3(.23f,.035f,.17f),paper,12);Box(g,"Tin container",new Vector3(.22f,.84f,.02f),new Vector3(.15f,.16f,.14f),metal);}
 else{Box(g,"Wooden storage box",new Vector3(0,.36f,0),new Vector3(.44f,.22f,.30f),wood);Box(g,"Folded paper",new Vector3(.12f,.78f,0),new Vector3(.25f,.025f,.16f),paper,-8);}
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC132 interior groups: "+count+" | "+path);}
}
}