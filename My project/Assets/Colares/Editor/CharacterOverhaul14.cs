using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class CharacterOverhaul14 {
 const string Folder="Assets/Colares/Generated/RC14";
 static Material Mat(string n,Color c){var p=Folder+"/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m)return m;var s=GraphicsSettings.currentRenderPipeline?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");if(!s)s=Shader.Find("Unlit/Color");m=new Material(s);m.color=c;AssetDatabase.CreateAsset(m,p);return m;}
 static Transform Joint(Transform p,string n,Vector3 pos){var o=new GameObject(n);o.transform.SetParent(p,false);o.transform.localPosition=pos;return o.transform;}
 static void Part(Transform p,string n,Vector3 pos,Vector3 scale,Material m,PrimitiveType type=PrimitiveType.Sphere){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());}
 [MenuItem("Colares/RC14.0 - Character and Animation Overhaul")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!Object.FindFirstObjectByType<Colares.VillageResident10>()){Debug.LogWarning("Open RC10 or later village scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC14");
 string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC14.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var residents=Object.FindObjectsByType<Colares.VillageResident10>(FindObjectsSortMode.InstanceID);
 var dark=Mat("Hair",new Color(.055f,.04f,.025f));var eyes=Mat("Eyes",new Color(.12f,.085f,.05f));var white=Mat("EyeWhite",new Color(.7f,.67f,.58f));var shoes=Mat("Leather",new Color(.14f,.09f,.055f));
 for(int i=0;i<residents.Length;i++){
 var n=residents[i];if(n.gameObject.scene!=scene)continue;var t=n.transform;
 for(int j=t.childCount-1;j>=0;j--)Object.DestroyImmediate(t.GetChild(j).gameObject);
 var a=n.GetComponent<Colares.ResidentAnimation14>();if(!a)a=n.gameObject.AddComponent<Colares.ResidentAnimation14>();a.resident=n;
 var skin=Mat("Skin"+i,Color.Lerp(new Color(.32f,.17f,.09f),new Color(.68f,.45f,.29f),(i%6)/5f));
 var shirt=Mat("Cotton"+i,Color.HSVToRGB(.07f+i*.12f,.35f,.55f));var pants=Mat("Cloth"+i,Color.HSVToRGB(.12f+i*.09f,.22f,.28f));
 a.torso=Joint(t,"Spine",new Vector3(0,.96f,0));
 Part(a.torso,"Shirt",new Vector3(0,.25f,0),new Vector3(.43f,.53f,.25f),shirt);
 Part(a.torso,"Waist",new Vector3(0,.02f,0),new Vector3(.34f,.21f,.23f),pants);
 Part(a.torso,"Neck",new Vector3(0,.54f,0),new Vector3(.12f,.18f,.12f),skin);
 a.head=Joint(a.torso,"Head joint",new Vector3(0,.66f,0));
 Part(a.head,"Face",Vector3.zero,new Vector3(.23f,.30f,.23f),skin);
 Part(a.head,"Hair",new Vector3(0,.085f,-.035f),new Vector3(.24f,.16f,.22f),dark);
 Part(a.head,"Nose",new Vector3(0,-.015f,.115f),new Vector3(.045f,.065f,.055f),skin);
 Part(a.head,"Mouth",new Vector3(0,-.078f,.104f),new Vector3(.07f,.012f,.018f),shoes);
 for(int s=-1;s<=1;s+=2){
 Part(a.head,"Ear",new Vector3(s*.115f,0,0),new Vector3(.045f,.075f,.045f),skin);
 Part(a.head,"Eye",new Vector3(s*.048f,.025f,.105f),new Vector3(.045f,.025f,.025f),white);
 Part(a.head,"Iris",new Vector3(s*.048f,.025f,.118f),new Vector3(.018f,.019f,.012f),eyes);
 var hip=Joint(t,"Hip",new Vector3(s*.095f,.88f,0));Part(hip,"Thigh",new Vector3(0,-.20f,0),new Vector3(.17f,.43f,.18f),pants);
 var knee=Joint(hip,"Knee",new Vector3(0,-.43f,0));Part(knee,"Shin",new Vector3(0,-.19f,0),new Vector3(.13f,.39f,.14f),pants);Part(knee,"Shoe",new Vector3(0,-.38f,.065f),new Vector3(.15f,.12f,.25f),shoes);
 var arm=Joint(a.torso,"Shoulder",new Vector3(s*.24f,.43f,0));Part(arm,"Sleeve",new Vector3(0,-.12f,0),new Vector3(.16f,.29f,.17f),shirt);
 var elbow=Joint(arm,"Elbow",new Vector3(0,-.29f,0));Part(elbow,"Forearm",new Vector3(0,-.12f,0),new Vector3(.105f,.25f,.11f),skin);Part(elbow,"Hand",new Vector3(0,-.26f,0),new Vector3(.095f,.13f,.07f),skin);
 if(s<0){n.leftLeg=hip;n.leftArm=arm;a.leftKnee=knee;a.leftElbow=elbow;}else{n.rightLeg=hip;n.rightArm=arm;a.rightKnee=knee;a.rightElbow=elbow;}
 }
 }
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC14 character overhaul saved: "+copy);
 }
}
}
