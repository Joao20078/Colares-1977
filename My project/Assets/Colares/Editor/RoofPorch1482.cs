using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class RoofPorch1482 {
 static GameObject Box(Transform p,string n,Vector3 pos,Vector3 size,Material m,bool collision=false){
 var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<MeshRenderer>().sharedMaterial=m;if(!collision)Object.DestroyImmediate(o.GetComponent<Collider>());return o;}
 [MenuItem("Colares/RC148.2 - Roof and Porch Remastered")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 const string folder="Assets/Colares/Generated/RC1482";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1482");
 var path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Colares_RC1482.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 int count=0;foreach(var h in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
 if(!h||!h.name.StartsWith("Residencia norte "))continue;
 var floor=h.Find("Floor");if(!floor||!floor.GetComponent<MeshRenderer>())continue;
 var roofs=new List<Transform>();foreach(Transform c in h)if(c.name=="Roof"&&c.GetComponent<MeshRenderer>())roofs.Add(c);
 if(roofs.Count!=2)continue;
 var wood=floor.GetComponent<MeshRenderer>().sharedMaterial;var roofing=roofs[0].GetComponent<MeshRenderer>().sharedMaterial;if(!wood||!roofing)continue;
 float w=floor.localScale.x,d=floor.localScale.z,top=floor.localPosition.y+floor.localScale.y*.5f;if(w<4||w>9||d<4||d>9)continue;
 var old=h.Find("RC1482 Porch");if(old)Object.DestroyImmediate(old.gameObject);
 var root=new GameObject("RC1482 Porch").transform;root.SetParent(h,false);
 // Align existing gable panels with an overlapping ridge and adequate overhang.
 foreach(var panel in roofs){float side=Mathf.Sign(panel.localPosition.x);float angle=18f;float span=w*.5f+.48f;panel.localPosition=new Vector3(side*span*.5f,3.65f-Mathf.Tan(angle*Mathf.Deg2Rad)*span*.5f,0);panel.localRotation=Quaternion.Euler(0,0,-side*angle);panel.localScale=new Vector3(span/Mathf.Cos(angle*Mathf.Deg2Rad)+.12f,.18f,d+.95f);}
 Box(root,"Ridge cap",new Vector3(0,3.73f,0),new Vector3(.28f,.13f,d+1),roofing);
 // Narrow entry canopy, with posts outside the doorway.
 float depth=1.65f;float z=-d*.5f-depth*.5f;
 Box(root,"Covered porch floor",new Vector3(0,top-.08f,z),new Vector3(w-.45f,.16f,depth),wood,true);
 var canopy=Box(root,"Porch roof",new Vector3(0,2.95f,z),new Vector3(w-.1f,.14f,depth+.55f),roofing);canopy.transform.localRotation=Quaternion.Euler(-8,0,0);
 foreach(float side in new[]{-1f,1f}){Box(root,"Porch post",new Vector3(side*(w*.5f-.5f),(top+2.78f)*.5f,-d*.5f-depth+.18f),new Vector3(.15f,2.78f-top,.15f),wood);Box(root,"Porch fascia",new Vector3(side*(w*.5f-.12f),2.88f,z),new Vector3(.13f,.17f,depth+.4f),wood);}
 Box(root,"Front fascia",new Vector3(0,2.78f,-d*.5f-depth-.16f),new Vector3(w-.1f,.17f,.13f),wood);
 Box(root,"Entry step",new Vector3(0,top*.5f,-d*.5f-depth-.23f),new Vector3(1.65f,top,.48f),wood,true);
 count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("RC148.2 houses upgraded: "+count+" | "+path);
 }
}
}