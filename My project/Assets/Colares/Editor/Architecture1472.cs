using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Architecture1472 {
 const string Folder="Assets/Colares/Generated/RC1472";
 static void Beam(Transform p,string name,Vector3 a,Vector3 b,float width,Material m){var d=b-a;if(d.magnitude<.05f)return;var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(p,false);g.transform.localPosition=(a+b)*.5f;g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,d.normalized);g.transform.localScale=new Vector3(width,d.magnitude,width);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 static bool Ground(Vector3 p,out Vector3 result){result=p;float best=float.PositiveInfinity;foreach(var hit in Physics.RaycastAll(p+Vector3.up*.1f,Vector3.down,4,~0,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))continue;if(hit.distance<best){best=hit.distance;result=hit.point;}}return best<float.PositiveInfinity;}
 [MenuItem("Colares/RC147.2 - Architecture Remastered")]
 public static void Run(){var scene=SceneManager.GetActiveScene();var shader=Shader.Find("Universal Render Pipeline/Lit");if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!shader){Debug.LogError("Open latest Colares scene.");return;}var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Wood_Aged.png");if(!tex){Debug.LogError("Wood_Aged texture missing.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1472");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1472.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var m=new Material(shader);m.mainTexture=tex;m.color=new Color(.63f,.53f,.42f);m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Timber.mat"));
 var houses=new List<Transform>();foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte "))houses.Add(t);
 int count=0,supports=0;
 var palette=new[]{new Color(.65f,.53f,.39f),new Color(.43f,.51f,.42f),new Color(.62f,.48f,.36f),new Color(.53f,.54f,.49f)};
 var trims=new Material[4];for(int i=0;i<4;i++){trims[i]=new Material(m);trims[i].color=palette[i];AssetDatabase.CreateAsset(trims[i],AssetDatabase.GenerateUniqueAssetPath(Folder+"/Trim"+i+".mat"));}
 houses.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));
 foreach(var h in houses){if(h.gameObject.scene!=scene)continue;var floor=h.Find("Floor");if(!floor)continue;
 float w=floor.localScale.x,d=floor.localScale.z,top=floor.localPosition.y+floor.localScale.y*.5f;if(w<3||d<3||w>12||d>12)continue;
 var old=h.Find("RC1472 Architecture");if(old)Object.DestroyImmediate(old.gameObject);var root=new GameObject("RC1472 Architecture").transform;root.SetParent(h,false);
 var trim=trims[count%4];float z=-d*.5f-.11f;
 // Add only exterior corner details; keep door and window openings untouched.
 foreach(float side in new[]{-1f,1f}){
 float xx=side*(w*.5f-.24f);
 Beam(root,"Front plinth cap",new Vector3(xx-side*.28f,top+.12f,z),new Vector3(xx+side*.15f,top+.12f,z),.12f,trim);
 for(int j=0;j<3;j++){float yy=top+.32f+j*.22f;Beam(root,"Corner joint plate",new Vector3(xx-side*.14f,yy,z),new Vector3(xx+side*.14f,yy,z),.075f,m);}
 float sx=side*(w*.5f+.11f);
 for(float zz=-d*.5f+.3f;zz<d*.5f-.2f;zz+=.75f){
 Beam(root,"Exposed rafter end",new Vector3(sx-side*.08f,top+2.30f,zz),new Vector3(sx+side*.25f,top+2.30f,zz),.09f,m);
 }
 }
 // Short rear corner braces, outside the wall envelope.
 foreach(float side in new[]{-1f,1f}){float xx=side*(w*.5f-.18f);Beam(root,"Rear corner brace",new Vector3(xx,top+.15f,d*.5f+.10f),new Vector3(xx-side*.42f,top+.65f,d*.5f+.10f),.085f,trim);}
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC1472 facade groups: "+count+" | "+path);}
}
}