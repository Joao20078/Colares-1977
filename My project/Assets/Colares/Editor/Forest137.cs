using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Forest137 {
 const string Folder="Assets/Colares/Generated/RC137";
 static Material Mat(string name,Color color,string texture){var path=Folder+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m)return m;m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=color;if(texture!="")m.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+texture+".png");m.SetFloat("_Smoothness",.03f);AssetDatabase.CreateAsset(m,path);return m;}
 static void Part(Transform root,string name,PrimitiveType type,Vector3 pos,Vector3 size,Quaternion rot,Material mat){var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(root,false);g.transform.localPosition=pos;g.transform.localScale=size;g.transform.localRotation=rot;g.GetComponent<MeshRenderer>().sharedMaterial=mat;Object.DestroyImmediate(g.GetComponent<Collider>());g.isStatic=true;}
 static void Branch(Transform root,Vector3 a,Vector3 b,float radius,Material mat){var d=b-a;Part(root,"Timber",PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(radius*2,d.magnitude*.5f,radius*2),Quaternion.FromToRotation(Vector3.up,d),mat);}
 [MenuItem("Colares/RC137.0 - Amazon Forest Overhaul")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!Shader.Find("Universal Render Pipeline/Lit"))return;
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC137");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC137.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var old=GameObject.Find("RC137 Forest Edge");if(old)Object.DestroyImmediate(old);var root=new GameObject("RC137 Forest Edge").transform;
 var bark=Mat("Bark",new Color(.48f,.39f,.29f),"Tree_Bark");var leaf=Mat("Canopy",new Color(.17f,.25f,.12f),"");var leaf2=Mat("Canopy dark",new Color(.12f,.19f,.09f),"");
 var rng=new System.Random(137);int count=0;Physics.SyncTransforms();
 for(int i=0;i<110;i++){
 float x=151+(float)rng.NextDouble()*98,z=-42+(float)rng.NextDouble()*98;
 if(Mathf.Abs(x-194)<10||Mathf.Abs(z-8)<8||Vector2.Distance(new Vector2(x,z),new Vector2(238,35))<13)continue;
 if(!Physics.Raycast(new Vector3(x,25,z),Vector3.down,out var hit,40,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||hit.normal.y<.85f||hit.point.y<-.1f||hit.point.y>2f)continue;
 string n=hit.collider.name.ToLowerInvariant();if(!(n.Contains("ground")||n.Contains("terrain")||n.Contains("forest")||n.Contains("solo")))continue;
 if(Physics.CheckSphere(hit.point+Vector3.up*1.4f,1.3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
 bool close=false;foreach(Transform other in root)if((other.position-hit.point).sqrMagnitude<25){close=true;break;}if(close)continue;
 var g=new GameObject("Forest cluster "+count).transform;g.SetParent(root,false);g.position=hit.point;
 float h=5+(float)rng.NextDouble()*5,r=.19f+(float)rng.NextDouble()*.18f;
 if(count%5==0){Branch(g,new Vector3(-1.5f,.28f,0),new Vector3(1.5f,.38f,.5f),.25f,bark);}
 else{Branch(g,Vector3.zero,new Vector3(.2f,h,0),r,bark);for(int j=0;j<4;j++){float a=j*Mathf.PI*.5f;Branch(g,new Vector3(0,.65f,0),new Vector3(Mathf.Sin(a)*1.1f,.07f,Mathf.Cos(a)*1.1f),r*.43f,bark);}
 for(int j=0;j<3;j++){float a=j*2.094f;var end=new Vector3(Mathf.Sin(a)*1.6f,h-.5f,Mathf.Cos(a)*1.6f);Branch(g,new Vector3(0,h*.65f,0),end,r*.48f,bark);Part(g,"Canopy",PrimitiveType.Sphere,end+Vector3.up*.5f,new Vector3(3.3f,2.2f,3.3f),Quaternion.identity,j%2==0?leaf:leaf2);}}
 count++;if(count>=38)break;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC137 forest clusters: "+count+" | "+path);
 }
}
}