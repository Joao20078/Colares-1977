using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Visual95 {
 const string Source="Assets/Colares/Art/Textures/";
 const string Folder="Assets/Colares/Generated/RC95";
 static readonly string[] Names={"Wood_Aged","Roof_ClayTiles","Roof_RustedMetal","Forest_Soil","Wet_Mud","Tree_Bark","Concrete_Damp"};
 static readonly int[] Sizes={512,512,256,512,512,256,256};
 static readonly float[] Smooth={.12f,.2f,.32f,.15f,.55f,.08f,.24f};
 static Material Make(int i,Shader shader){
 string p=Source+Names[i]+".png";var imp=(TextureImporter)AssetImporter.GetAtPath(p);
 imp.textureType=TextureImporterType.Default;imp.sRGBTexture=true;imp.filterMode=FilterMode.Point;imp.wrapMode=TextureWrapMode.Repeat;imp.maxTextureSize=Sizes[i];imp.mipmapEnabled=true;imp.mipmapFilter=TextureImporterMipFilter.BoxFilter;imp.anisoLevel=1;imp.textureCompression=TextureImporterCompression.Uncompressed;imp.SaveAndReimport();
 var m=new Material(shader);m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(p);m.color=Color.white;m.SetFloat("_Smoothness",Smooth[i]);m.SetFloat("_Metallic",i==2?.4f:0);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+Names[i]+".mat"));return m;}
 static bool Under(Transform t,string prefix){while(t){if(t.name.StartsWith(prefix))return true;t=t.parent;}return false;}
 static int Classify(MeshRenderer r){string n=r.name.ToLowerInvariant();
 if(n=="river"||n.Contains("grass")||n.Contains("leaf")||n.Contains("glass")||n.Contains("lamp")||n.Contains("handle"))return -1;
 if(n=="trunk"||n.Contains("forest root")||n=="fallen log")return 5;
 if(n=="chapel body"||n=="tower"&&Under(r.transform,"Chapel"))return 6;
 if(n=="pier path")return 4;
 if(n=="land"||n=="main street"||n.Contains("terrain")||n.Contains("trail")||n=="northern land")return 3;
 if(n=="roof"||n=="roof ridge cap"){var t=r.transform;while(t&&!t.name.StartsWith("Casa "))t=t.parent;return t&&t.GetSiblingIndex()%3==0?2:1;}
 if(Under(r.transform,"Casa ")||Under(r.transform,"Fishing canoe")||Under(r.transform,"Pier")||Under(r.transform,"RC07 Waterfront")){
 if(n.Contains("board")||n.Contains("plank")||n.Contains("gunwale")||n.Contains("hull")||n.Contains("jamb")||n.Contains("fascia")||n.Contains("frame")||n.Contains("sill")||n.Contains("mullion")||n=="door"||n=="porch"||n=="step"||n=="stilt"||n=="raised floor"||n=="bench"||n=="paddle"||n=="table"||n=="table leg")return 0;}
 return -1;}
 static void Map(MeshRenderer r,int type,Material m){var f=r.GetComponent<MeshFilter>();if(!f||!f.sharedMesh)return;var src=f.sharedMesh;
 if(type==5||r.name=="Curved wooden hull"){var mesh=Object.Instantiate(src);var v=mesh.vertices;var uv=new Vector2[v.Length];for(int j=0;j<v.Length;j++){var p=v[j];uv[j]=type==5?new Vector2(Mathf.Atan2(p.z,p.x)/(2*Mathf.PI)+.5f,p.y/2):new Vector2(p.z/2,p.y+p.x);}mesh.uv=uv;AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Folder+"/MappedMesh.asset"));f.sharedMesh=mesh;}
 r.sharedMaterial=m;
 var block=new MaterialPropertyBlock();r.GetPropertyBlock(block);var s=r.transform.lossyScale;Vector2 tile=Vector2.one;
 if(type==3||type==4){if(r.name!="RC081 Natural terrain")tile=new Vector2(Mathf.Max(1,Mathf.Abs(s.x)/3),Mathf.Max(1,Mathf.Abs(s.z)/3));}
 else if(type==1||type==2)tile=new Vector2(2,3);
 else if(type==0&&r.name.EndsWith("board"))tile=new Vector2(.125f,1);
 block.SetVector("_BaseMap_ST",new Vector4(tile.x,tile.y,0,0));r.SetPropertyBlock(block);
 // Material property blocks are not serialized; persist non-default tiling in a shared material variant.
 if(tile!=Vector2.one){string key=type+"_"+tile.x.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+"_"+tile.y.ToString("F2",System.Globalization.CultureInfo.InvariantCulture);if(!variants.TryGetValue(key,out var variant)){variant=new Material(m);variant.mainTextureScale=tile;AssetDatabase.CreateAsset(variant,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Tile_"+key+".mat"));variants[key]=variant;}r.sharedMaterial=variant;r.SetPropertyBlock(null);}
 }
 static readonly Dictionary<string,Material> variants=new Dictionary<string,Material>();
 [MenuItem("Colares/RC95.0 - Apply Art Texture Library")]
 public static void Run(){AssetDatabase.Refresh();foreach(var n in Names)if(!AssetDatabase.LoadAssetAtPath<Texture2D>(Source+n+".png")){Debug.LogError("RC95 missing "+Source+n+".png");return;}
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("Village homes")){Debug.LogError("Open latest Colares village scene.");return;}
 var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader){Debug.LogError("URP Lit unavailable.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder("Assets/Colares/Generated"))AssetDatabase.CreateFolder("Assets/Colares","Generated");if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC95");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC95.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);variants.Clear();var mats=new Material[7];var counts=new int[7];for(int i=0;i<7;i++)mats[i]=Make(i,shader);
 foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){if(r.gameObject.scene!=scene)continue;int i=Classify(r);if(i<0)continue;Map(r,i,mats[i]);counts[i]++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();for(int i=0;i<7;i++)Debug.Log("RC95 "+Names[i]+": "+counts[i]+" renderers");Debug.Log("RC95 saved "+path);}
}
}