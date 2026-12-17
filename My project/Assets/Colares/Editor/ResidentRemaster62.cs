using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class ResidentRemaster62 {
 const string Folder="Assets/Colares/Generated/RC62";
 static Material Skin(string key,Color tint,bool old){
 int seed=0;foreach(char ch in key)seed=(seed*31+ch)&32767;float variation=(seed%9-4)*.004f;
 var path=Folder+"/"+key+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);if(existing)return existing;
 var tex=new Texture2D(128,128,TextureFormat.RGB24,false);tex.filterMode=FilterMode.Point;
 for(int y=0;y<128;y++)for(int x=0;x<128;x++){float u=x/127f,v=y/127f;float d=Mathf.Abs(u-.5f);v+=variation;Color col=tint*(.85f+.23f*Mathf.PerlinNoise(x*.3f,y*.3f));if(d<.22f){
 if(v>.59f&&v<.63f&&d>.045f&&d<.15f)col=Color.Lerp(col,new Color(.15f,.09f,.06f),.8f);
 if(v>.55f&&v<.59f&&d>.055f&&d<.14f)col=d>.085f&&d<.11f?new Color(.08f,.06f,.04f):new Color(.65f,.59f,.48f);
 if(v>.43f&&v<.55f&&d<.045f)col*=1.12f;
 if(v>.32f&&v<.35f&&d<.085f)col*=.48f;
 if(key.Contains("bento")&&v>.35f&&v<.43f&&d<.12f)col*=.57f;
 if(v>.39f&&v<.53f&&d>.14f&&d<.21f)col*=.88f;
 if(old&&v>.68f&&v<.77f&&y%4==0)col*=.83f;
 }tex.SetPixel(x,y,col);}
 tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/"+key+".asset");var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");var m=new Material(shader);m.mainTexture=tex;m.SetFloat("_Smoothness",.05f);AssetDatabase.CreateAsset(m,path);return m;
 }
 static Mesh Shape(string key,int sides,float[] ys,float[] widths,float[] depths){
 var path=Folder+"/"+key+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old)return old;
 var v=new System.Collections.Generic.List<Vector3>();var uv=new System.Collections.Generic.List<Vector2>();var tris=new System.Collections.Generic.List<int>();
 for(int j=0;j<ys.Length;j++)for(int i=0;i<=sides;i++){float u=i/(float)sides;float a=(u-.5f)*Mathf.PI*2;v.Add(new Vector3(Mathf.Sin(a)*widths[j],ys[j],Mathf.Cos(a)*depths[j]));uv.Add(new Vector2(u,j/(float)(ys.Length-1)));}
 for(int j=0;j<ys.Length-1;j++)for(int i=0;i<sides;i++){int a=j*(sides+1)+i,b=a+sides+1;tris.AddRange(new[]{a,a+1,b,b,a+1,b+1});}
 var mesh=new Mesh();mesh.name=key;mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);return mesh;
 }
 [MenuItem("Colares/RC62.0 - Advanced Character Models")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC62");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC62.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 
 var torso=Shape("PSXTorso",8,new[]{-.5f,-.3f,.15f,.39f,.5f},new[]{.35f,.38f,.46f,.49f,.24f},new[]{.31f,.38f,.48f,.39f,.22f});
 var limb=Shape("PSXLimb",8,new[]{-.5f,-.35f,.25f,.5f},new[]{.28f,.37f,.49f,.32f},new[]{.3f,.4f,.49f,.32f});
 int count=0;
 var palette=new[]{new Color(.48f,.36f,.24f),new Color(.35f,.42f,.32f),new Color(.25f,.36f,.43f),new Color(.55f,.37f,.31f),new Color(.46f,.45f,.30f),new Color(.39f,.29f,.39f)};
 foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){
 var anim=n.GetComponent<Colares.ResidentAnimation14>();if(!anim||!anim.head||!anim.torso)continue;
 string key=n.residentName.ToLowerInvariant().Replace(" ","_");bool aged=key.Contains("bento")||key.Contains("francisca")||key.Contains("celina");
 int id=key.Contains("bento")?0:key.Contains("celina")?1:key.Contains("raimundo")?2:key.Contains("luzia")?3:key.Contains("antonio")?4:5;
 float jaw=new[]{.34f,.29f,.39f,.28f,.36f,.31f}[id];float cheek=new[]{.46f,.48f,.49f,.44f,.47f,.48f}[id];
 var head=Shape("Head_"+id,16,new[]{-.5f,-.44f,-.32f,-.12f,.08f,.23f,.39f,.5f},new[]{.01f,jaw*.75f,jaw,cheek,.49f,.46f,.36f,.01f},new[]{.01f,.25f,.36f,.48f,.51f,.45f,.34f,.01f});
 float stature=1f+((id%3)-1)*.045f; n.transform.localScale=new Vector3(1,stature,1);
 foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){string name=f.name.ToLowerInvariant();var rr=f.GetComponent<MeshRenderer>();if(!rr)continue;
 if(name=="face"){f.sharedMesh=head;Color tint=rr.sharedMaterial?new Color(.65f,.47f,.34f):new Color(.6f,.4f,.28f);rr.sharedMaterial=Skin(key,tint,aged);}
 else if(name=="shirt"||name=="waist"){f.sharedMesh=torso;if(name=="shirt"){var pathMat=Folder+"/Cotton_"+id+".mat";var cloth=AssetDatabase.LoadAssetAtPath<Material>(pathMat);if(!cloth){var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");cloth=new Material(shader);var tex=new Texture2D(64,64,TextureFormat.RGB24,false);tex.filterMode=FilterMode.Point;for(int y=0;y<64;y++)for(int x=0;x<64;x++){float shade=.82f+.18f*Mathf.PerlinNoise(x*.35f,y*.35f);if(id%2==0&&(x%16<2||y%16<2))shade*=.72f;tex.SetPixel(x,y,palette[id]*shade);}tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/Cotton_"+id+".asset");cloth.mainTexture=tex;cloth.SetFloat("_Smoothness",.04f);AssetDatabase.CreateAsset(cloth,pathMat);}rr.sharedMaterial=cloth;}}
 else if(name=="thigh"||name=="shin"||name=="sleeve"||name=="forearm"||name=="hand")f.sharedMesh=limb;
 else if(name=="shoe"){f.sharedMesh=limb;f.transform.localScale=new Vector3(.15f,.12f,.27f);}
 else if(name=="eye"||name=="iris"||name=="mouth"||name=="eyelid"||name=="eyebrow")rr.enabled=false;
 }
 count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC62 retro residents: "+count+" | "+path);
 }
}
}