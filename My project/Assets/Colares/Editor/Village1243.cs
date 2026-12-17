using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Village1243 {
 const string Folder="Assets/Colares/Generated/RC1243";
 static void Beam(Transform p,string name,Vector3 a,Vector3 b,float width,Material m){var d=b-a;if(d.magnitude<.05f)return;var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(p,false);g.transform.localPosition=(a+b)*.5f;g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,d.normalized);g.transform.localScale=new Vector3(width,d.magnitude,width);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 static bool Ground(Vector3 p,out Vector3 result){result=p;float best=float.PositiveInfinity;foreach(var hit in Physics.RaycastAll(p+Vector3.up*.1f,Vector3.down,4,~0,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))continue;if(hit.distance<best){best=hit.distance;result=hit.point;}}return best<float.PositiveInfinity;}
 [MenuItem("Colares/RC124.3 - Village Remastered")]
 public static void Run(){var scene=SceneManager.GetActiveScene();var shader=Shader.Find("Universal Render Pipeline/Lit");if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!shader){Debug.LogError("Open latest Colares scene.");return;}var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Wood_Aged.png");if(!tex){Debug.LogError("Wood_Aged texture missing.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1243");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1243.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var m=new Material(shader);m.mainTexture=tex;m.color=new Color(.63f,.53f,.42f);m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Timber.mat"));
 var houses=new List<Transform>();foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte "))houses.Add(t);
 int count=0,supports=0;foreach(var h in houses){var floor=h.Find("Floor");if(!floor)continue;var old=h.Find("RC1243 Joinery");if(old)Object.DestroyImmediate(old.gameObject);var root=new GameObject("RC1243 Joinery").transform;root.SetParent(h,false);
 float w=floor.localScale.x,d=floor.localScale.z,top=floor.localPosition.y+floor.localScale.y*.5f,bottom=floor.localPosition.y-floor.localScale.y*.5f;if(w<3||d<3)continue;
 foreach(float x in new[]{-w*.5f+.18f,w*.5f-.18f})foreach(float z in new[]{-d*.5f+.18f,0,d*.5f-.18f}){var upper=new Vector3(x,bottom,z);if(Ground(h.TransformPoint(upper),out var ground)){var lower=h.InverseTransformPoint(ground);if(upper.y-lower.y>.12f){Beam(root,"Foundation timber",lower,upper,.23f,m);supports++;}}}
 foreach(float side in new[]{-1f,1f}){float x=side*(w*.5f+.035f);Beam(root,"Side sill",new Vector3(x,top+.08f,-d*.5f),new Vector3(x,top+.08f,d*.5f),.13f,m);foreach(float z in new[]{-d*.5f+.12f,d*.5f-.12f})Beam(root,"Corner trim",new Vector3(x,top+.1f,z),new Vector3(x,top+2.35f,z),.12f,m);}
 Beam(root,"Rear sill",new Vector3(-w*.5f,top+.08f,d*.5f+.035f),new Vector3(w*.5f,top+.08f,d*.5f+.035f),.13f,m);count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC124.3: "+count+" houses, "+supports+" foundation supports. "+path);}
}
}