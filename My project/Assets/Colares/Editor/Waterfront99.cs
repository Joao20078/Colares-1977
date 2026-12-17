using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Waterfront99 {
 const string Folder="Assets/Colares/Generated/RC99";
 static Mesh Hull(){
 const int N=32,M=12;var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
 for(int layer=0;layer<2;layer++)for(int i=0;i<=N;i++)for(int j=0;j<=M;j++){
 float f=i/(float)N,a=j*Mathf.PI/M;float w=.68f*Mathf.Pow(Mathf.Max(.025f,Mathf.Sin(f*Mathf.PI)),.65f);
 float x=Mathf.Cos(a)*w*(layer==0?1:.92f);float y=-Mathf.Sin(a)*(layer==0?.42f:.365f)+Mathf.Pow(Mathf.Abs(f-.5f)*2,3)*.24f;
 v.Add(new Vector3(x,y,(f-.5f)*5.4f));uv.Add(new Vector2(f*3,j/(float)M));}
 int stride=M+1,half=(N+1)*stride;
 for(int i=0;i<N;i++)for(int j=0;j<M;j++){int a=i*stride+j,b=a+stride;tris.AddRange(new[]{a,b,a+1,a+1,b,b+1,a+half,a+1+half,b+half,a+1+half,b+1+half,b+half});}
 for(int i=0;i<N;i++){int a=i*stride,b=a+stride;tris.AddRange(new[]{a,a+half,b,b,a+half,b+half,a+M,b+M,a+M+half,b+M,b+M+half,a+M+half});}
 for(int i=0;i<=N;i+=N)for(int j=0;j<M;j++){int a=i*stride+j;if(i==0)tris.AddRange(new[]{a,a+1,a+half,a+1,a+1+half,a+half});else tris.AddRange(new[]{a,a+half,a+1,a+1,a+half,a+1+half});}
 var mesh=new Mesh();mesh.name="RC99 double shell canoe";mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Folder+"/CanoeHull.asset"));return mesh;}
 [MenuItem("Colares/RC99.0 - Rebuild Amazon Canoes")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC07 Waterfront")){Debug.LogError("Open latest waterfront scene");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC99");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC99.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var mesh=Hull();int count=0;foreach(Transform boat in GameObject.Find("RC07 Waterfront").transform){if(!boat.name.StartsWith("Fishing canoe"))continue;var hull=boat.Find("Curved wooden hull");if(!hull)continue;var filter=hull.GetComponent<MeshFilter>();if(!filter)continue;filter.sharedMesh=mesh;var details=boat.Find("RC91 Boat details");if(details)foreach(Transform t in details)if(t.name=="Gunwale segment")t.gameObject.SetActive(false);count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC99 replaced "+count+" canoe hulls: "+path);}
}
}