using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Forest1458 {
 [MenuItem("Colares/RC145.8 - Dense Amazon Forest")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();var forest=GameObject.Find("RC05 Natural forest");if(!forest||string.IsNullOrEmpty(scene.path)){Debug.LogWarning("Abra a cena principal com RC05 Natural forest.");return;}
 var templates=new List<Transform>();foreach(Transform t in forest.transform)if(t.name.StartsWith("Tree ")&&t.GetComponentInChildren<MeshRenderer>())templates.Add(t);
 if(templates.Count==0)return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1458";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1458");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1458.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 forest=GameObject.Find("RC05 Natural forest");templates.Clear();foreach(Transform t in forest.transform)if(t.name.StartsWith("Tree ")&&t.GetComponentInChildren<MeshRenderer>())templates.Add(t);
 foreach(var obj in scene.GetRootGameObjects())if(obj.name=="RC1458 Forest Infill"||obj.name=="RC1458 Horizon")Object.DestroyImmediate(obj);
 var root=new GameObject("RC1458 Horizon");var rng=new System.Random(1458);
 var ground=GameObject.Find("RC081 Natural terrain");var renderer=ground?ground.GetComponent<Renderer>():null;
 var mat=renderer?renderer.sharedMaterial:null;if(!mat){Debug.LogWarning("Material do terreno nao encontrado.");Object.DestroyImmediate(root);return;}
 int count=0;Physics.SyncTransforms();
 var occupied=new List<Vector2>();foreach(var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){string n=tr.name.ToLowerInvariant();if(n.StartsWith("tree ")||n.StartsWith("horizon tree ")||n.StartsWith("infill tree ")||n.Contains("forest trunk")||n.StartsWith("forest cluster "))occupied.Add(new Vector2(tr.position.x,tr.position.z));}
 foreach(var area in new[]{new Rect(258,-100,83,195),new Rect(-15,-185,265,78),new Rect(150,-68,37,62),new Rect(202,-68,47,62)}){
 for(float x=area.xMin+3;x<area.xMax-3;x+=7)for(float z=area.yMin+3;z<area.yMax-3;z+=7){
 if(count>=180)break;
 float px=x+(float)rng.NextDouble()*3,pz=z+(float)rng.NextDouble()*3;
 if(Mathf.Abs(pz-8)<8&&px<255||Vector2.Distance(new Vector2(px,pz),new Vector2(238,35))<15)continue;
 if(!Physics.Raycast(new Vector3(px,25,pz),Vector3.down,out var hit,40,~0,QueryTriggerInteraction.Ignore)||hit.normal.y<.8f)continue;
 string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("ground")&&!n.Contains("terrain"))continue;
 var pos=hit.point;var p2=new Vector2(px,pz);bool close=false;foreach(var q in occupied)if((q-p2).sqrMagnitude<16){close=true;break;}if(close||Physics.CheckSphere(pos+Vector3.up*1.5f,1.2f,~0,QueryTriggerInteraction.Ignore))continue;occupied.Add(p2);
 var source=templates[rng.Next(templates.Count)];var tree=new GameObject("Infill tree "+count++);tree.transform.SetParent(root.transform);tree.transform.position=pos;tree.transform.rotation=Quaternion.Euler(0,rng.Next(360),0);tree.transform.localScale=Vector3.one*(.65f+(float)rng.NextDouble()*.85f);
 foreach(var mf in source.GetComponentsInChildren<MeshFilter>()){var mr=mf.GetComponent<MeshRenderer>();if(!mr||!mf.sharedMesh)continue;var part=new GameObject(mf.name);part.transform.SetParent(tree.transform,false);part.transform.localPosition=source.InverseTransformPoint(mf.transform.position);part.transform.localRotation=Quaternion.Inverse(source.rotation)*mf.transform.rotation;part.transform.localScale=mf.transform.localScale;part.AddComponent<MeshFilter>().sharedMesh=mf.sharedMesh;var rr=part.AddComponent<MeshRenderer>();rr.sharedMaterials=mr.sharedMaterials;rr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;part.isStatic=true;}
 tree.isStatic=true;
 }
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC145.8 infill trees: "+count+" | "+path);
 }
}
}