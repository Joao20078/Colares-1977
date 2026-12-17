using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

namespace Colares.EditorTools {
public static class AmazonInteriors06 {
 const string Folder="Assets/Colares/Generated/RC06";
 static Material wood, dark, cloth, metal, paper, ceramic, amber;
 static Material Mat(string n,Color c){
  string p=Folder+"/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m!=null)return m;
  var s=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
  if(s==null)s=Shader.Find("Unlit/Color");m=new Material(s);m.color=c;AssetDatabase.CreateAsset(m,p);return m;
 }
 static GameObject Part(Transform p,string n,Vector3 pos,Vector3 scale,Material m,PrimitiveType type=PrimitiveType.Cube,bool solid=true){
  var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=m;
  if(!solid)Object.DestroyImmediate(o.GetComponent<Collider>());o.isStatic=true;return o;
 }
 static Transform Group(Transform p,string n,Vector3 pos){var o=new GameObject(n);o.transform.SetParent(p,false);o.transform.localPosition=pos;return o.transform;}
 static void Table(Transform p,Vector3 pos){
  var t=Group(p,"Dining table",pos);
  Part(t,"Top",new Vector3(0,.76f,0),new Vector3(1.5f,.09f,.85f),wood);
  foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})Part(t,"Leg",new Vector3(x*.62f,.36f,z*.32f),new Vector3(.09f,.72f,.09f),dark);
  Part(t,"Ceramic plate",new Vector3(-.35f,.82f,0),new Vector3(.24f,.025f,.24f),ceramic,PrimitiveType.Cylinder,false);
  Part(t,"Cup",new Vector3(.3f,.86f,.1f),new Vector3(.09f,.06f,.09f),ceramic,PrimitiveType.Cylinder,false);
 }
 static void Chair(Transform p,Vector3 pos,float yaw){
  var t=Group(p,"Wooden chair",pos);t.localRotation=Quaternion.Euler(0,yaw,0);
  Part(t,"Seat",new Vector3(0,.43f,0),new Vector3(.44f,.08f,.44f),wood);
  foreach(int x in new[]{-1,1})foreach(int z in new[]{-1,1})Part(t,"Leg",new Vector3(x*.17f,.21f,z*.17f),new Vector3(.06f,.42f,.06f),dark);
  Part(t,"Backrest",new Vector3(0,.72f,.19f),new Vector3(.44f,.43f,.07f),wood);
 }
 static void Bed(Transform p,Vector3 pos){
  var t=Group(p,"Single bed",pos);
  Part(t,"Frame",new Vector3(0,.28f,0),new Vector3(1.05f,.18f,2.05f),dark);
  Part(t,"Mattress",new Vector3(0,.43f,0),new Vector3(1,.19f,1.98f),ceramic);
  Part(t,"Blanket",new Vector3(0,.54f,-.3f),new Vector3(1,.04f,1.3f),cloth);
  Part(t,"Pillow",new Vector3(0,.57f,.68f),new Vector3(.72f,.13f,.36f),paper,PrimitiveType.Cube,false);
  Part(t,"Headboard",new Vector3(0,.54f,1),new Vector3(1.1f,.85f,.1f),wood);
 }
 static void Cabinet(Transform p,Vector3 pos){
  var t=Group(p,"Kitchen shelf",pos);
  for(int i=0;i<3;i++)Part(t,"Shelf",new Vector3(0,.25f+i*.48f,0),new Vector3(1.2f,.07f,.4f),wood);
  foreach(int s in new[]{-1,1})Part(t,"Side",new Vector3(s*.57f,.72f,0),new Vector3(.07f,1.44f,.4f),dark);
  for(int i=0;i<4;i++)Part(t,"Tin",new Vector3(-.42f+i*.26f,.41f,0),new Vector3(.15f,.12f,.15f),metal,PrimitiveType.Cylinder,false);
 }
 static void Radio(Transform p,Vector3 pos){
  var t=Group(p,"Period radio",pos);
  Part(t,"Radio cabinet",Vector3.zero,new Vector3(.42f,.24f,.18f),dark);
  Part(t,"Speaker grille",new Vector3(-.09f,0,-.095f),new Vector3(.19f,.16f,.02f),metal);
  Part(t,"Tuning scale",new Vector3(.12f,.04f,-.1f),new Vector3(.14f,.06f,.02f),amber);
  for(int i=0;i<2;i++){var k=Part(t,"Dial",new Vector3(.07f+i*.1f,-.06f,-.11f),new Vector3(.045f,.025f,.045f),ceramic,PrimitiveType.Cylinder,false);k.transform.localRotation=Quaternion.Euler(90,0,0);}
 }
 static void Furnish(Transform h,int index){
  var old=h.Find("RC06 Interior");if(old!=null)Object.DestroyImmediate(old.gameObject);
  var t=Group(h,"RC06 Interior",new Vector3(0,.77f,0));
  var previous=h.Find("Table");if(previous!=null)previous.gameObject.SetActive(false);
  foreach(Transform child in h)if(child.name=="Table leg")child.gameObject.SetActive(false);
  Table(t,new Vector3(1.65f,0,.9f));Chair(t,new Vector3(1.65f,0,-.02f),180);
  Bed(t,new Vector3(-2.35f,0,1.3f));Cabinet(t,new Vector3(2.65f,0,2.35f));
  Radio(t,new Vector3(1.65f,.94f,.9f));
  Part(t,"Woven floor mat",new Vector3(0,.012f,-.8f),new Vector3(1.25f,.025f,1.8f),cloth,PrimitiveType.Cube,false);
  for(int i=0;i<3;i++)Part(t,"Paper notebook",new Vector3(1.25f,.84f,.65f+i*.035f),new Vector3(.18f,.025f,.24f),paper,PrimitiveType.Cube,false);
  foreach(int s in new[]{-1,1}){
   Part(h,"Window frame top",new Vector3(s*2.1f,2.94f,-3.04f),new Vector3(1.4f,.09f,.12f),dark);
   Part(h,"Window frame bottom",new Vector3(s*2.1f,1.56f,-3.04f),new Vector3(1.4f,.09f,.12f),dark);
   Part(h,"Porch column",new Vector3(s*3.1f,1.9f,-4.7f),new Vector3(.14f,2.5f,.14f),dark);
  }
  Part(h,"Porch canopy",new Vector3(0,3.2f,-4.05f),new Vector3(7.1f,.13f,2.1f),wood);
  var lamp=new GameObject("Interior lamp");lamp.transform.SetParent(t,false);lamp.transform.localPosition=new Vector3(0,2.1f,.4f);
  var l=lamp.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(1,.74f,.45f);l.range=6;l.intensity=1.6f;l.shadows=LightShadows.None;
  Part(t,"Lamp shade",lamp.transform.localPosition,new Vector3(.28f,.17f,.28f),amber,PrimitiveType.Cylinder,false);
 }
 [MenuItem("Colares/RC06.0 - Remodel Architecture and Interiors")]
 public static void Upgrade(){
  var scene=SceneManager.GetActiveScene();var village=GameObject.Find("Village homes");
  if(!scene.IsValid()||string.IsNullOrEmpty(scene.path)||village==null){Debug.LogWarning("Open a saved RC03-RC05 Amazon World scene.");return;}
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC06");
  string copy=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld_RC06.unity");
  if(!EditorSceneManager.SaveScene(scene,copy,true))return;scene=EditorSceneManager.OpenScene(copy);
  wood=Mat("Furniture timber",new Color(.43f,.28f,.15f));dark=Mat("Furniture dark",new Color(.22f,.14f,.08f));cloth=Mat("Woven fabric",new Color(.32f,.43f,.34f));metal=Mat("Old metal",new Color(.34f,.36f,.33f));paper=Mat("Aged paper",new Color(.82f,.73f,.54f));ceramic=Mat("Cream ceramic",new Color(.73f,.72f,.62f));amber=Mat("Amber shade",new Color(.9f,.57f,.25f));
  village=GameObject.Find("Village homes");var houses=new List<Transform>();foreach(Transform h in village.transform)if(h.name.StartsWith("Casa "))houses.Add(h);
  for(int i=0;i<houses.Count;i++)Furnish(houses[i],i);
  EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC06: furnished "+houses.Count+" houses. "+copy);
 }
}
}
