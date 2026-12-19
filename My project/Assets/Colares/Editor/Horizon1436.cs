using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Horizon1436 {
 [MenuItem("Colares/RC143.6 - Amazon Horizon Expansion")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var forest=GameObject.Find("RC05 Natural forest");if(!forest||string.IsNullOrEmpty(scene.path)){Debug.LogWarning("Abra a cena principal com RC05 Natural forest.");return;}
 var templates=new List<Transform>();foreach(Transform t in forest.transform)if(t.name.StartsWith("Tree ")&&t.GetComponentInChildren<MeshRenderer>())templates.Add(t);
 if(templates.Count==0)return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1436";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1436");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1436.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 forest=GameObject.Find("RC05 Natural forest");templates.Clear();foreach(Transform t in forest.transform)if(t.name.StartsWith("Tree ")&&t.GetComponentInChildren<MeshRenderer>())templates.Add(t);
 var old=GameObject.Find("RC1436 Horizon");if(old)Object.DestroyImmediate(old);
 var root=new GameObject("RC1436 Horizon");var rng=new System.Random(1436);
 var ground=GameObject.Find("RC081 Natural terrain");var renderer=ground?ground.GetComponent<Renderer>():null;
 var mat=renderer?renderer.sharedMaterial:null;if(!mat){Debug.LogWarning("Material do terreno nao encontrado.");Object.DestroyImmediate(root);return;}
 // Extend only land-facing east and south edges, leaving the western river untouched.
 int count=0;
 foreach(var area in new[]{new Rect(255,-110,90,210),new Rect(-20,-190,275,90)}){
 var land=GameObject.CreatePrimitive(PrimitiveType.Cube);land.name="Horizon ground";land.transform.SetParent(root.transform);land.transform.position=new Vector3(area.center.x,-.65f,area.center.y);land.transform.localScale=new Vector3(area.width,1,area.height);land.GetComponent<Renderer>().sharedMaterial=mat;land.isStatic=true;
 for(float x=area.xMin+4;x<area.xMax-3;x+=9)for(float z=area.yMin+4;z<area.yMax-3;z+=9){
 var pos=new Vector3(x+(float)rng.NextDouble()*4,-.15f,z+(float)rng.NextDouble()*4);
 var source=templates[rng.Next(templates.Count)];var tree=new GameObject("Horizon tree "+count++);tree.transform.SetParent(root.transform);tree.transform.position=pos;tree.transform.rotation=Quaternion.Euler(0,rng.Next(360),0);tree.transform.localScale=Vector3.one*(.85f+(float)rng.NextDouble()*.65f);
 foreach(var mf in source.GetComponentsInChildren<MeshFilter>()){var mr=mf.GetComponent<MeshRenderer>();if(!mr||!mf.sharedMesh)continue;var part=new GameObject(mf.name);part.transform.SetParent(tree.transform,false);part.transform.localPosition=source.InverseTransformPoint(mf.transform.position);part.transform.localRotation=Quaternion.Inverse(source.rotation)*mf.transform.rotation;part.transform.localScale=mf.transform.localScale;part.AddComponent<MeshFilter>().sharedMesh=mf.sharedMesh;var rr=part.AddComponent<MeshRenderer>();rr.sharedMaterials=mr.sharedMaterials;rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;part.isStatic=true;}
 tree.isStatic=true;
 }
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC143.6 horizon trees: "+count+" | "+path);
 }
}
}