using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Village145 {
 const string Folder="Assets/Colares/Generated/RC145";
 static void Beam(Transform p,string name,Vector3 a,Vector3 b,float width,Material m){var d=b-a;if(d.magnitude<.05f)return;var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(p,false);g.transform.localPosition=(a+b)*.5f;g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,d.normalized);g.transform.localScale=new Vector3(width,d.magnitude,width);g.GetComponent<MeshRenderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());}
 static bool Ground(Vector3 p,out Vector3 result){result=p;float best=float.PositiveInfinity;foreach(var hit in Physics.RaycastAll(p+Vector3.up*.1f,Vector3.down,4,~0,QueryTriggerInteraction.Ignore)){string n=hit.collider.name.ToLowerInvariant();if(!n.Contains("terrain")&&!n.Contains("ground")&&!n.Contains("land"))continue;if(hit.distance<best){best=hit.distance;result=hit.point;}}return best<float.PositiveInfinity;}
 [MenuItem("Colares/RC145.0 - Amazon Village Overhaul")]
 public static void Run(){var scene=SceneManager.GetActiveScene();var shader=Shader.Find("Universal Render Pipeline/Lit");if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!shader){Debug.LogError("Open latest Colares scene.");return;}var tex=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/Wood_Aged.png");if(!tex){Debug.LogError("Wood_Aged texture missing.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC145");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC145.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var m=new Material(shader);m.mainTexture=tex;m.color=new Color(.63f,.53f,.42f);m.SetFloat("_Smoothness",.12f);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Timber.mat"));
 var houses=new List<Transform>();foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(t.name.StartsWith("Casa ")||t.name.StartsWith("Residencia norte "))houses.Add(t);
 int count=0,supports=0;
 var palette=new[]{new Color(.65f,.53f,.39f),new Color(.43f,.51f,.42f),new Color(.62f,.48f,.36f),new Color(.53f,.54f,.49f)};
 var trims=new Material[4];for(int i=0;i<4;i++){trims[i]=new Material(m);trims[i].color=palette[i];AssetDatabase.CreateAsset(trims[i],AssetDatabase.GenerateUniqueAssetPath(Folder+"/Trim"+i+".mat"));}
 houses.Sort((a,b)=>string.CompareOrdinal(a.name,b.name));
 foreach(var h in houses){if(h.gameObject.scene!=scene)continue;var floor=h.Find("Floor");if(!floor)continue;
 float w=floor.localScale.x,d=floor.localScale.z,top=floor.localPosition.y+floor.localScale.y*.5f;if(w<3||d<3||w>12||d>12)continue;
 var old=h.Find("RC145 Joinery");var previous=h.Find("RC136 Joinery");if(previous)Object.DestroyImmediate(previous.gameObject);if(old)Object.DestroyImmediate(old.gameObject);var root=new GameObject("RC145 Joinery").transform;root.SetParent(h,false);
 var trim=trims[count%4];float z=-d*.5f-.07f;
 Beam(root,"Front upper fascia",new Vector3(-w*.5f,top+2.25f,z),new Vector3(w*.5f,top+2.25f,z),.15f,trim);
 foreach(float side in new[]{-1f,1f}){float x=side*(w*.5f-.13f);Beam(root,"Front corner trim",new Vector3(x,top+.08f,z),new Vector3(x,top+2.25f,z),.13f,trim);
 Beam(root,"Side upper fascia",new Vector3(side*(w*.5f+.055f),top+2.25f,-d*.5f),new Vector3(side*(w*.5f+.055f),top+2.25f,d*.5f),.13f,trim);
 }
 Beam(root,"Rear upper fascia",new Vector3(-w*.5f,top+2.25f,d*.5f+.055f),new Vector3(w*.5f,top+2.25f,d*.5f+.055f),.13f,trim);
  // Decorative side-wall battens, kept outside the existing walls.
 foreach(float side in new[]{-1f,1f}){
 float sx=side*(w*.5f+.065f);
 for(float zz=-d*.5f+.35f;zz<d*.5f-.2f;zz+=.65f){
 if(Mathf.Abs(zz)<1.35f)continue;
 Beam(root,"Side lower batten",new Vector3(sx,top+.08f,zz),new Vector3(sx,top+.65f,zz),.055f,trim);
 }
 Beam(root,"Side base rail",new Vector3(sx,top+.08f,-d*.5f),new Vector3(sx,top+.08f,d*.5f),.09f,trim);
 }
 // Eave brackets stay above head height and away from the doorway.
 foreach(float side in new[]{-1f,1f}){
 float xx=side*(w*.5f-.35f);
 Beam(root,"Eave diagonal brace",new Vector3(xx,top+1.9f,z),new Vector3(xx,top+2.45f,z-.48f),.10f,m);
 Beam(root,"Eave projecting timber",new Vector3(xx,top+2.45f,z+.12f),new Vector3(xx,top+2.45f,z-.55f),.11f,m);
 }
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC145 facade groups: "+count+" | "+path);}
}
}