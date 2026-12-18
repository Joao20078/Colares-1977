using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class CharacterRepair12801 {
 const string Folder="Assets/Colares/Generated/RC12801";
 static Material Skin(string key,Color tint,bool old){
 var path=Folder+"/"+key+".mat";var existing=AssetDatabase.LoadAssetAtPath<Material>(path);if(existing)return existing;
 var tex=new Texture2D(128,128,TextureFormat.RGB24,false);tex.filterMode=FilterMode.Point;
 for(int y=0;y<128;y++)for(int x=0;x<128;x++){float u=x/127f,v=y/127f;float d=Mathf.Abs(u-.5f);Color col=tint*(.85f+.23f*Mathf.PerlinNoise(x*.3f,y*.3f));if(d<.22f){
 if(v>.59f&&v<.63f&&d>.045f&&d<.15f)col=Color.Lerp(col,new Color(.15f,.09f,.06f),.8f);
 if(v>.55f&&v<.59f&&d>.055f&&d<.14f)col=d>.085f&&d<.11f?new Color(.08f,.06f,.04f):new Color(.65f,.59f,.48f);
 if(v>.43f&&v<.55f&&d<.045f)col*=1.12f;if(v>.43f&&v<.49f&&d>.045f&&d<.065f)col*=.78f;if(v>.38f&&v<.48f&&d>.13f&&d<.21f)col=Color.Lerp(col,tint*.82f,.45f);
 if(v>.32f&&v<.35f&&d<.085f)col*=.48f;
 if(old&&v>.68f&&v<.77f&&y%4==0)col*=.83f;if(old&&v>.48f&&v<.55f&&d>.10f&&d<.17f&&y%5==0)col*=.85f;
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
 [MenuItem("Colares/RC128.0.1 - Character Geometry Repair")]
 public static void Install(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>())return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC12801");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC12801.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var head=Shape("PSXHead",12,new[]{-.5f,-.43f,-.27f,-.08f,.13f,.32f,.45f,.5f},new[]{.01f,.24f,.36f,.46f,.48f,.43f,.28f,.01f},new[]{.01f,.29f,.39f,.48f,.46f,.42f,.26f,.01f});
 var torso=Shape("PSXTorso",8,new[]{-.5f,-.3f,.15f,.39f,.5f},new[]{.35f,.38f,.46f,.49f,.24f},new[]{.31f,.38f,.48f,.39f,.22f});
 var limb=Shape("PSXLimb",8,new[]{-.5f,-.35f,.25f,.5f},new[]{.28f,.37f,.49f,.32f},new[]{.3f,.4f,.49f,.32f});
 int count=0;
 var palette=new[]{new Color(.48f,.36f,.24f),new Color(.35f,.42f,.32f),new Color(.25f,.36f,.43f),new Color(.55f,.37f,.31f),new Color(.46f,.45f,.30f),new Color(.39f,.29f,.39f)};
 foreach(var n in Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.None)){
 var anim=n.GetComponent<Colares.ResidentAnimation14>();if(!anim||!anim.head||!anim.torso)continue;
 string key=(n.residentName??n.name).ToLowerInvariant().Replace(" ","_");bool aged=key.Contains("bento")||key.Contains("francisca")||key.Contains("celina");
 int identity=key.Contains("bento")?0:key.Contains("celina")?1:key.Contains("raimundo")?2:key.Contains("luzia")?3:key.Contains("francisca")?5:4;
 float stature=new[]{.96f,.94f,1.04f,.98f,1.02f,.95f}[identity];n.transform.localScale=new Vector3(1,stature,1);
 foreach(var f in n.GetComponentsInChildren<MeshFilter>(true)){string name=f.name.ToLowerInvariant();var rr=f.GetComponent<MeshRenderer>();if(!rr)continue;
 if(name=="face"){f.sharedMesh=head;Color tint=new[]{new Color(.65f,.46f,.32f),new Color(.68f,.49f,.36f),new Color(.53f,.35f,.23f),new Color(.72f,.51f,.37f),new Color(.59f,.40f,.27f),new Color(.65f,.46f,.33f)}[identity];rr.sharedMaterial=Skin(key,tint,aged);}
 else if(name=="shirt"||name=="waist"){f.sharedMesh=torso;if(name=="shirt"){var pathMat=Folder+"/Cotton_"+identity+".mat";var cloth=AssetDatabase.LoadAssetAtPath<Material>(pathMat);if(!cloth){var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");cloth=new Material(shader);var tex=new Texture2D(64,64,TextureFormat.RGB24,false);tex.filterMode=FilterMode.Point;for(int y=0;y<64;y++)for(int x=0;x<64;x++){float shade=.82f+.18f*Mathf.PerlinNoise(x*.35f,y*.35f);if(identity%2==0&&(x%16<2||y%16<2))shade*=.72f;tex.SetPixel(x,y,palette[identity]*shade);}tex.Apply();AssetDatabase.CreateAsset(tex,Folder+"/Cotton_"+identity+".asset");cloth.mainTexture=tex;cloth.SetFloat("_Smoothness",.04f);AssetDatabase.CreateAsset(cloth,pathMat);}rr.sharedMaterial=cloth;}}
 else if(name=="thigh"||name=="shin"||name=="sleeve"||name=="forearm"||name=="hand")f.sharedMesh=limb;
 else if(name=="shoe"){f.sharedMesh=limb;f.transform.localScale=new Vector3(.15f,.12f,.27f);}
 else if(name=="eye"||name=="iris"||name=="mouth"||name=="eyelid"||name=="eyebrow")rr.enabled=false;
 }
 count++;
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC128.0.1 repaired residents: "+count+" | "+path);
 }
}
}