using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
namespace Colares.EditorTools {
public static class VillageSetup10 {
 const string Folder="Assets/Colares/Generated/RC10";
 static Material Mat(string n,Color c){
 var p=Folder+"/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m!=null)return m;
 var s=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");if(s==null)s=Shader.Find("Unlit/Color");
 m=new Material(s);m.color=c;AssetDatabase.CreateAsset(m,p);return m;
 }
 static Transform Part(Transform parent,string name,Vector3 p,Vector3 scale,Material m,PrimitiveType type){
 var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=p;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());return o.transform;
 }
 static Transform Joint(Transform p,string n,Vector3 pos){var o=new GameObject(n);o.transform.SetParent(p,false);o.transform.localPosition=pos;return o.transform;}
 static void Resident(Transform root,string name,string line,Vector3 pos,Vector3 dest,int i){
 var t=Joint(root,name,pos);var n=t.gameObject.AddComponent<Colares.VillageResident10>();n.residentName=name;n.testimony=line;n.destination=dest;
 var skin=Mat("Skin"+i,Color.Lerp(new Color(.36f,.21f,.13f),new Color(.72f,.49f,.32f),i/5f));
 var shirt=Mat("Shirt"+i,Color.HSVToRGB(.08f+i*.13f,.35f,.48f));var pants=Mat("Trousers",new Color(.18f,.19f,.16f));var hair=Mat("Hair",new Color(.07f,.05f,.035f));
 Part(t,"Torso",new Vector3(0,1.19f,0),new Vector3(.43f,.48f,.26f),shirt,PrimitiveType.Capsule);
 Part(t,"Head",new Vector3(0,1.65f,0),new Vector3(.24f,.29f,.24f),skin,PrimitiveType.Sphere);
 Part(t,"Hair",new Vector3(0,1.75f,-.025f),new Vector3(.25f,.13f,.24f),hair,PrimitiveType.Sphere);
 for(int s=-1;s<=1;s+=2){
 var leg=Joint(t,"Hip",new Vector3(s*.11f,.91f,0));Part(leg,"Leg",new Vector3(0,-.39f,0),new Vector3(.16f,.38f,.17f),pants,PrimitiveType.Capsule);Part(leg,"Shoe",new Vector3(0,-.85f,.06f),new Vector3(.17f,.12f,.27f),hair,PrimitiveType.Cube);
 var arm=Joint(t,"Shoulder",new Vector3(s*.25f,1.42f,0));Part(arm,"Sleeve",new Vector3(0,-.13f,0),new Vector3(.14f,.15f,.15f),shirt,PrimitiveType.Capsule);Part(arm,"Forearm",new Vector3(0,-.36f,0),new Vector3(.11f,.19f,.12f),skin,PrimitiveType.Capsule);
 if(s<0){n.leftLeg=leg;n.leftArm=arm;}else{n.rightLeg=leg;n.rightArm=arm;}
 }
 }
 [MenuItem("Colares/RC10.0 - Populate Living Village")]
 public static void Upgrade(){
 var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||GameObject.Find("RC03 Amazon village")==null){Debug.LogWarning("Open a saved Amazon World scene.");return;}
 if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC10");
 string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC10.unity");if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
 var old=GameObject.Find("RC10 Living Village");if(old!=null)Object.DestroyImmediate(old);
 var root=new GameObject("RC10 Living Village");root.AddComponent<Colares.VillageDialogue10>();
 string[] names={"Seu Bento","Dona Celina","Raimundo","Luzia","Antonio","Francisca"};
 string[] lines={"Ontem vi uma luz sobre o rio. Nao parecia barco.","As noites mudaram. Pergunte ao pescador perto do cais.","Meu radio perdeu o sinal quando aquela luz apareceu.","A capela ficou silenciosa de repente. Foi estranho.","Vi um brilho entre as arvores, mas nao sei explicar.","Anote o que ouvir. Cada morador conta uma historia diferente."};
 for(int i=0;i<6;i++){float x=i%2==0?-2:2,z=-58+i*21;Resident(root.transform,names[i],lines[i],new Vector3(x,.08f,z),new Vector3(x,.08f,z+7),i);}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC10: six residents installed: "+copy);
 }
}
}
