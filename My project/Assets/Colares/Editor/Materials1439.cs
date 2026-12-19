using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
namespace Colares.EditorTools {
public static class Materials1439 {
 const string Folder="Assets/Colares/Generated/RC1439";
 static Material Make(string name,Texture2D tex,Color color,float smooth){
 var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.name=name;m.mainTexture=tex;m.color=color;m.SetFloat("_Smoothness",smooth);m.SetFloat("_Metallic",0);m.SetFloat("_SpecularHighlights",1);m.SetFloat("_EnvironmentReflections",1);AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/"+name+".mat"));return m;}
 [MenuItem("Colares/RC143.9 - Environmental Graphics Remastered")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("RC18 World Expansion")||!Shader.Find("Universal Render Pipeline/Lit")){Debug.LogError("Open latest Colares scene.");return;}
 string[] names={"Wood_Aged","Roof_RustedMetal","Roof_ClayTiles","Concrete_Damp","Wet_Mud","Forest_Soil","Tree_Bark"};
 var textures=new Texture2D[names.Length];for(int i=0;i<names.Length;i++){textures[i]=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Colares/Art/Textures/"+names[i]+".png");if(!textures[i]){Debug.LogError("Missing texture: "+names[i]);return;}}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC1439");
 var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC1439.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var mats=new Material[7,3];float[] smooth={.27f,.46f,.23f,.34f,.55f,.19f,.17f};
 for(int i=0;i<7;i++)for(int j=0;j<3;j++){float v=.88f+j*.06f;mats[i,j]=Make(names[i]+"_"+j,textures[i],new Color(v,v,v),smooth[i]);}
 int changed=0;foreach(var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
 if(renderer.gameObject.scene!=scene)continue;var old=renderer.sharedMaterials;string n=renderer.name.ToLowerInvariant();if(n.Contains("water")||n.Contains("puddle")||n.Contains("evidence"))continue;bool modified=false;for(int slot=0;slot<old.Length;slot++){if(!old[slot])continue;var tex=old[slot].mainTexture;int type=-1;
 for(int i=0;i<textures.Length;i++)if(tex==textures[i]){type=i;break;}
 if(type<0)continue;
 var pos=renderer.transform.position;int variant=Mathf.Clamp(Mathf.FloorToInt(Mathf.PerlinNoise(pos.x*.17f,pos.z*.17f)*3),0,2);
 old[slot]=mats[type,variant];modified=true;}if(modified){renderer.sharedMaterials=old;changed++;}}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC143.9: "+changed+" renderers updated, 21 shared materials. "+path);
 }
}
}