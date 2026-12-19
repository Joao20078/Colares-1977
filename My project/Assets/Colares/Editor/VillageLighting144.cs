using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class VillageLighting144 {
 const string Folder="Assets/Colares/Generated/RC144";
 [MenuItem("Colares/RC144.0 - Village Lighting Revolution")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")){Debug.LogWarning("Abra a cena principal.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC144");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC144.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var houses=new List<Transform>();foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.gameObject.scene==scene&&(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte ")))houses.Add(t);
 houses.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));int count=0;
 foreach(var h in houses){var floor=h.Find("Floor");if(!floor)continue;float d=floor.localScale.z,top=floor.localPosition.y+floor.localScale.y*.5f;if(d<3||d>12)continue;
 var old=h.Find("RC144 Lighting");if(old)Object.DestroyImmediate(old.gameObject);
 var root=new GameObject("RC144 Lighting").transform;root.SetParent(h,false);
 if(count%3!=2){Lamp(root,"Porch warm light",new Vector3(0,top+1.95f,-d*.5f-.35f),new Color(1,.72f,.43f),2.4f,7f);}
 if(count%4==0)Lamp(root,"Interior warm light",new Vector3(0,top+1.95f,0),new Color(1,.78f,.51f),1.5f,4f);
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC144 houses processed: "+count+" | "+path);
 }
 static void Lamp(Transform parent,string name,Vector3 position,Color color,float intensity,float range){var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=position;var l=g.AddComponent<Light>();l.type=LightType.Point;l.color=color;l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;l.renderMode=LightRenderMode.ForcePixel;}
}
}