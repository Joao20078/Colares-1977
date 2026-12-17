using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Village81 {
 const string Folder="Assets/Colares/Generated/RC81";
 static Material Timber(string name,Color tint){string path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;var shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");var tex=new Texture2D(128,128,TextureFormat.RGB24,true);tex.filterMode=FilterMode.Point;for(int y=0;y<128;y++)for(int x=0;x<128;x++){float grain=.7f+.3f*Mathf.PerlinNoise(x*.24f,y*.025f);tex.SetPixel(x,y,tint*grain);}tex.Apply();AssetDatabase.CreateAsset(tex,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+name+".asset"));m=new Material(shader){mainTexture=tex};if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.08f);AssetDatabase.CreateAsset(m,path);return m;}
 static void Part(Transform parent,string name,Vector3 pos,Vector3 size,Material mat,bool solid=false){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=mat;if(!solid)Object.DestroyImmediate(o.GetComponent<Collider>());o.isStatic=true;}
 static void Beam(Transform p,string n,Vector3 a,Vector3 b,float width,Material m){var o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=(a+b)*.5f;o.transform.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);o.transform.localScale=new Vector3(width,Vector3.Distance(a,b),width);o.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());o.isStatic=true;}
 [MenuItem("Colares/RC81.0 - Reconstruct Village Porches")]
 public static void Install(){if(EditorApplication.isPlayingOrWillChangePlaymode)return;var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("Village homes")){Debug.LogError("Open the latest village scene.");return;}if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC81");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC81.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var wood=Timber("Weathered porch",new Color(.47f,.32f,.19f));var dark=Timber("Structural timber",new Color(.29f,.20f,.13f));var paints=new[]{Timber("Faded teal",new Color(.32f,.47f,.43f)),Timber("Faded cream",new Color(.69f,.62f,.46f)),Timber("Faded ochre",new Color(.56f,.37f,.22f))};int count=0;
 var homes=GameObject.Find("Village homes").transform;foreach(Transform h in homes){if(!h.name.StartsWith("Casa ")||!h.Find("Porch"))continue;var old=h.Find("RC81 Porch");if(old)Object.DestroyImmediate(old.gameObject);var g=new GameObject("RC81 Porch").transform;g.SetParent(h,false);var paint=paints[count%3];
 for(int side=-1;side<=1;side+=2){for(int i=0;i<5;i++){float x=side*(1.35f+i*.45f);Part(g,"Porch baluster",new Vector3(x,1.12f,-4.86f),new Vector3(.075f,.72f,.075f),paint);}Part(g,"Porch handrail",new Vector3(side*2.25f,1.51f,-4.86f),new Vector3(2.05f,.10f,.13f),dark);Part(g,"Porch lower rail",new Vector3(side*2.25f,.88f,-4.86f),new Vector3(2.05f,.075f,.09f),wood);Beam(g,"Diagonal porch brace",new Vector3(side*3.1f,2.48f,-4.65f),new Vector3(side*2.48f,3.08f,-4.65f),.11f,dark);Beam(g,"Stair handrail",new Vector3(side*1.02f,.88f,-5.9f),new Vector3(side*1.02f,1.48f,-4.95f),.10f,dark);Part(g,"Stair post",new Vector3(side*1.02f,.53f,-5.8f),new Vector3(.12f,.95f,.12f),wood);}
 for(int i=0;i<17;i++)Part(g,"Porch deck surface",new Vector3(-3.3f+i*.4125f,.762f,-4),new Vector3(.397f,.024f,1.93f),wood);
 Part(g,"Front fascia",new Vector3(0,3.19f,-5.06f),new Vector3(7.05f,.18f,.09f),paint);
 count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC81 porch reconstruction: "+count+" houses | "+path);}
}
}