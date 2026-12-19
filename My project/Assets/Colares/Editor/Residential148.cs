using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Residential148 {
 const string Folder="Assets/Colares/Generated/RC148";
 static void Beam(Transform p,string name,Vector3 a,Vector3 b,float width,Material m){var d=b-a;if(d.magnitude<.05f)return;var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(p,false);g.transform.localPosition=(a+b)*.5f;g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,d.normalized);g.transform.localScale=new Vector3(width,d.magnitude,width);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 static bool Ground(Vector3 p,out Vector3 result){result=p;float best=float.PositiveInfinity;foreach(var hit in Physics.RaycastAll(p+Vector3.up*.1f,Vector3.down,4,~0,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))continue;if(hit.distance<best){best=hit.distance;result=hit.point;}}return best<float.PositiveInfinity;}
 [MenuItem("Colares/RC148.0 - Residential Village Remastered")]
 public static void Run(){var scene=SceneManager.GetActiveScene();var shader=Shader.Find("Universal Render Pipeline/Lit");if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!shader){Debug.LogError("Open latest Colares scene.");return;}var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Wood_Aged.png");if(!tex){Debug.LogError("Wood_Aged texture missing.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC148");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC148.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var m=new Material(shader);m.mainTexture=tex;m.color=new Color(.63f,.53f,.42f);m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Timber.mat"));
 var houses=new List<Transform>();foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte "))houses.Add(t);
 int count=0;var wallMaterials=new Dictionary<string,Material>();
 var palette=new[]{new Color(.65f,.53f,.39f),new Color(.43f,.51f,.42f),new Color(.62f,.48f,.36f),new Color(.53f,.54f,.49f)};
 var trims=new Material[4];for(int i=0;i<4;i++){trims[i]=new Material(m);trims[i].color=palette[i];AssetDatabase.CreateAsset(trims[i],AssetDatabase.GenerateUniqueAssetPath(Folder+"/Trim"+i+".mat"));}
 houses.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));
 foreach(var h in houses){if(h.gameObject.scene!=scene)continue;var floor=h.Find("Floor");if(!floor)continue;
 float w=floor.localScale.x,d=floor.localScale.z,top=floor.localPosition.y+floor.localScale.y*.5f;if(w<3||d<3||w>12||d>12)continue;
 var old=h.Find("RC148 Residential");if(old)Object.DestroyImmediate(old.gameObject);
 var root=new GameObject("RC148 Residential").transform;root.SetParent(h,false);
 var trim=trims[count%4];
 // Recolor existing wall surfaces only, retaining original texture and UVs.
 foreach(var rr in h.GetComponentsInChildren<MeshRenderer>()){
 string n=rr.name.ToLowerInvariant();if(!n.Contains("wall")||n.Contains("interior")||rr.sharedMaterials.Length!=1||!rr.sharedMaterial)continue;
 var original=rr.sharedMaterial;var key=original.name+"_"+(count%4);
 if(!wallMaterials.TryGetValue(key,out var variant)){variant=new Material(original);variant.color=Color.Lerp(original.color,palette[count%4],.48f);AssetDatabase.CreateAsset(variant,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Wall_"+count+".mat"));wallMaterials[key]=variant;}rr.sharedMaterial=variant;
 }
 // Grounded stepping stones at the existing front approach.
 for(int j=0;j<5;j++){var local=new Vector3(0,top+1,-d*.5f-1.6f-j*.65f);var world=h.TransformPoint(local);
 if(!Ground(world,out var hit))continue;
 if(Physics.CheckBox(hit+Vector3.up*.35f,new Vector3(.55f,.25f,.24f),h.rotation,~0,QueryTriggerInteraction.Ignore))continue;
 var step=GameObject.CreatePrimitive(PrimitiveType.Cube);step.name="Approach timber";step.transform.SetParent(root,false);step.transform.position=hit+Vector3.up*.035f;step.transform.rotation=h.rotation*Quaternion.Euler(0,(j%3-1)*5,0);step.transform.localScale=new Vector3(1.1f,.07f,.42f);step.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(step.GetComponent<Collider>());
 }
 // Short side yard fences, deliberately leaving the front entrance clear.
 float side=count%2==0?1:-1;float sx=side*(w*.5f+1.35f);
 for(int j=0;j<4;j++){float zz=-d*.5f+.4f+j*.85f;var world=h.TransformPoint(new Vector3(sx,top+1,zz));if(!Ground(world,out var hit))continue;
 if(Physics.CheckSphere(hit+Vector3.up*.5f,.3f,~0,QueryTriggerInteraction.Ignore))continue;
 var lp=root.InverseTransformPoint(hit);Beam(root,"Yard fence post",lp,lp+Vector3.up*.85f,.11f,trim);
 if(j>0){var prev=lp-new Vector3(0,0,.85f);if(Ground(root.TransformPoint(prev+Vector3.up),out var prevHit)){prev=root.InverseTransformPoint(prevHit);Beam(root,"Yard fence rail",prev+Vector3.up*.55f,lp+Vector3.up*.55f,.08f,trim);}}
 }
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC148 facade groups: "+count+" | "+path);}
}
}