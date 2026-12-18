using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class BodyClothing12803 {
 const string Folder="Assets/Colares/Generated/RC12803";
 static Mesh Shape(string key,int sides,float[] ys,float[] widths,float[] depths){
 var path=Folder+"/"+key+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old)return old;
 var v=new System.Collections.Generic.List<Vector3>();var uv=new System.Collections.Generic.List<Vector2>();var tris=new System.Collections.Generic.List<int>();
 for(int j=0;j<ys.Length;j++)for(int i=0;i<=sides;i++){float u=i/(float)sides;float a=(u-.5f)*Mathf.PI*2;v.Add(new Vector3(Mathf.Sin(a)*widths[j],ys[j],Mathf.Cos(a)*depths[j]));uv.Add(new Vector2(u,j/(float)(ys.Length-1)));}
 for(int j=0;j<ys.Length-1;j++)for(int i=0;i<sides;i++){int a=j*(sides+1)+i,b=a+sides+1;tris.AddRange(new[]{a,a+1,b,b,a+1,b+1});}
 var mesh=new Mesh();mesh.name=key;mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
 }
 [MenuItem("Colares/RC128.0.3 - Body and Clothing Remastered")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC12803");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC12803.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var torso=Shape("Shirt",12,new[]{-.52f,-.38f,.1f,.35f,.51f},new[]{.39f,.42f,.46f,.48f,.32f},new[]{.35f,.40f,.44f,.40f,.28f});
 var limb=Shape("ContinuousLimb",10,new[]{-.57f,-.42f,0f,.42f,.57f},new[]{.31f,.40f,.46f,.43f,.32f},new[]{.32f,.41f,.46f,.43f,.33f});
 var hand=Shape("Hand",10,new[]{-.5f,-.39f,.05f,.38f,.5f},new[]{.12f,.34f,.43f,.34f,.23f},new[]{.12f,.27f,.33f,.28f,.22f});
 var shoe=Shape("Shoe",12,new[]{-.5f,-.40f,.05f,.36f,.5f},new[]{.38f,.49f,.48f,.34f,.23f},new[]{.43f,.49f,.47f,.34f,.22f});
 int count=0;
 foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){
 if(n.gameObject.scene!=scene)continue;
 foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){switch(f.name.ToLowerInvariant()){
 case "shirt":case "waist":f.sharedMesh=torso;break;
 case "thigh":case "shin":case "sleeve":case "forearm":f.sharedMesh=limb;break;
 case "hand":f.sharedMesh=hand;break;
 case "shoe":f.sharedMesh=shoe;break;
 }}
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC128.0.3 body meshes: "+count+" | "+path);
 }
}
}