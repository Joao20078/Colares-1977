using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Characters102 {
 const string Folder="Assets/Colares/Generated/RC102";
 static Mesh Shape(string name,float[] widths,float[] depths){
 const int sides=10;var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
 for(int i=0;i<widths.Length;i++)for(int j=0;j<=sides;j++){float a=j*Mathf.PI*2/sides;v.Add(new Vector3(Mathf.Cos(a)*widths[i]*.5f,i/(float)(widths.Length-1)-.5f,Mathf.Sin(a)*depths[i]*.5f));uv.Add(new Vector2(j/(float)sides,i/(float)(widths.Length-1)));}
 for(int i=0;i<widths.Length-1;i++)for(int j=0;j<sides;j++){int a=i*(sides+1)+j,b=a+sides+1;t.AddRange(new[]{a,b,a+1,a+1,b,b+1});}
 foreach(int ring in new[]{0,widths.Length-1}){int c=v.Count;v.Add(new Vector3(0,ring==0?-.5f:.5f,0));uv.Add(new Vector2(.5f,.5f));for(int j=0;j<sides;j++){int a=ring*(sides+1)+j;if(ring==0)t.AddRange(new[]{c,a,a+1});else t.AddRange(new[]{c,a+1,a});}}
 var m=new Mesh();m.name=name;m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(t,0);m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+name+".asset"));return m;}
 [MenuItem("Colares/RC102.0 - Remaster Human Characters")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC102");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC102.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var shirt=Shape("Tailored shirt",new[]{.72f,.82f,.94f,1,.68f},new[]{.85f,.95f,1,.92f,.7f});var thigh=Shape("Trouser thigh",new[]{.72f,.82f,.96f,1},new[]{.75f,.86f,1,.95f});var shin=Shape("Trouser shin",new[]{.95f,.78f,.87f,1},new[]{.85f,.78f,.95f,1});var arm=Shape("Sleeve",new[]{.76f,.83f,1,.88f},new[]{.8f,.9f,1,.88f});var forearm=Shape("Forearm",new[]{.58f,.72f,1,.85f},new[]{.65f,.8f,1,.9f});
 int count=0;foreach(var resident in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){if(resident.gameObject.scene!=scene)continue;foreach(var f in resident.GetComponentsInChildren<MeshFilter>()){Mesh m=null;switch(f.name){case "Shirt":m=shirt;break;case "Thigh":m=thigh;break;case "Shin":m=shin;break;case "Sleeve":m=arm;break;case "Forearm":m=forearm;break;}if(m)f.sharedMesh=m;}count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC102 processed "+count+" residents: "+path);}
}
}