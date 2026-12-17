using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class RetroCharacters33 {
 const string Folder="Assets/Colares/Generated/RC33";
 static Material Skin(string key,Color tint,bool old){
 var path=Folder+"/"+key+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);if(existing)return existing;
 var tex=new Texture2D(128,128,TextureFormat.RGB24,false);tex.filterMode=FilterMode.Point;
 for(int y=0;y<128;y++)for(int x=0;x<128;x++){float u=x/127f,v=y/127f;float d=Mathf.Abs(u-.5f);Color col=tint*(.85f+.23f*Mathf.PerlinNoise(x*.3f,y*.3f));if(d<.22f){
 if(v>.59f&&v<.63f&&d>.045f&&d<.15f)col=Color.Lerp(col,new Color(.15f,.09f,.06f),.8f);
 if(v>.55f&&v<.59f&&d>.055f&&d<.14f)col=d>.085f&&d<.11f?new Color(.08f,.06f,.04f):new Color(.65f,.59f,.48f);
 if(v>.43f&&v<.55f&&d<.045f)col*=1.12f;
 if(v>.32f&&v<.35f&&d<.085f)col*=.48f;
 if(old&&v>.68f&&v<.77f&&y%4==0)col*=.83f;
 }tex.SetPixel(x,y,col);}
 tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+key+".asset");var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");var m=new Material(shader);m.mainTexture=tex;m.SetFloat("_Smoothness",.05f);AssetDatabase.CreateAsset(m,path);return m;
 }
 static Mesh Shape(string key,int sides,float[] ys,float[] widths,float[] depths){
 var path=Folder+"/"+key+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old)return old;
 var v=new System.Collections.Generic.List<Vector3>();var uv=new System.Collections.Generic.List<Vector2>();var tris=new System.Collections.Generic.List<int>();
 for(int j=0;j<ys.Length;j++)for(int i=0;i<=sides;i++){float u=i/(float)sides;float a=(u-.5f)*Mathf.PI*2;v.Add(new Vector3(Mathf.Sin(a)*widths[j],ys[j],Mathf.Cos(a)*depths[j]));uv.Add(new Vector2(u,j/(float)(ys.Length-1)));}
 for(int j=0;j<ys.Length-1;j++)for(int i=0;i<sides;i++){int a=j*(sides+1)+i,b=a+sides+1;tris.AddRange(new[]{a,b,a+1,b,b+1,a+1});}
 var mesh=new Mesh();mesh.name=key;mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
 }
 [MenuItem("Colares/RC33.0 - PSX Character Overhaul")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC33");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC33.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var head=Shape("PSXHead",12,new[]{-.5f,-.39f,-.12f,.16f,.39f,.5f},new[]{.01f,.32f,.48f,.49f,.38f,.01f},new[]{.01f,.33f,.46f,.48f,.37f,.01f});
 var torso=Shape("PSXTorso",8,new[]{-.5f,-.3f,.15f,.39f,.5f},new[]{.35f,.38f,.46f,.49f,.24f},new[]{.31f,.38f,.48f,.39f,.22f});
 var limb=Shape("PSXLimb",8,new[]{-.5f,-.35f,.25f,.5f},new[]{.28f,.37f,.49f,.32f},new[]{.3f,.4f,.49f,.32f});
 int count=0;
 foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){
 var anim=n.GetComponent<Colares.ResidentAnimation14>();if(!anim||!anim.head||!anim.torso)continue;
 string key=n.residentName.ToLowerInvariant().Replace(" ","_");bool aged=key.Contains("bento")||key.Contains("francisca")||key.Contains("celina");
 foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){string name=f.name.ToLowerInvariant();var rr=f.GetComponent<MeshRenderer>();if(!rr)continue;
 if(name=="face"){f.sharedMesh=head;Color tint=rr.sharedMaterial?rr.sharedMaterial.color:new Color(.6f,.4f,.28f);rr.sharedMaterial=Skin(key,tint,aged);}
 else if(name=="shirt"||name=="waist")f.sharedMesh=torso;
 else if(name=="thigh"||name=="shin"||name=="sleeve"||name=="forearm"||name=="hand")f.sharedMesh=limb;
 else if(name=="eye"||name=="iris"||name=="mouth"||name=="eyelid"||name=="eyebrow")rr.enabled=false;
 }
 count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC33 retro residents: "+count+" | "+path);
 }
}
}