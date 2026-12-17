using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;

namespace Colares.EditorTools {
public static class AmazonWorld03 {
 const string Folder="Assets/Colares/Generated/RC03";
 static Material wood, trim, roof, earth, leaf, leaf2, water, glass, plaster;
 static Material Mat(string name, Color color){
  var path=Folder+"/"+name+".mat";
  var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(m!=null)return m;
  var shader=GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
  if(shader==null)shader=Shader.Find("Unlit/Color");
  m=new Material(shader);m.color=color;AssetDatabase.CreateAsset(m,path);return m;
 }
 static GameObject Part(Transform parent,string name,Vector3 p,Vector3 s,Material m,PrimitiveType type=PrimitiveType.Cube,bool collision=true){
  var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=p;o.transform.localScale=s;o.GetComponent<Renderer>().sharedMaterial=m;
  if(!collision)Object.DestroyImmediate(o.GetComponent<Collider>());o.isStatic=true;return o;
 }
 static Transform Group(Transform parent,string name,Vector3 p){
  var o=new GameObject(name);o.transform.SetParent(parent,false);o.transform.localPosition=p;return o.transform;
 }
 static void Lamp(Transform parent,Vector3 p,float intensity,float range){
  var o=new GameObject("Warm lantern");o.transform.SetParent(parent,false);o.transform.localPosition=p;
  var l=o.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(1,.68f,.35f);l.intensity=intensity;l.range=range;l.shadows=LightShadows.None;
  Part(parent,"Lantern glass",p,new Vector3(.16f,.28f,.16f),glass,PrimitiveType.Cube,false);
 }
 static void House(Transform root,Vector3 p,float yaw,int index){
  var h=Group(root,"Casa "+index,p);h.localRotation=Quaternion.Euler(0,yaw,0);
  Part(h,"Raised floor",new Vector3(0,.65f,0),new Vector3(7,.22f,6),wood);
  for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)Part(h,"Stilt",new Vector3(x*3,.3f,z*2.6f),new Vector3(.24f,.9f,.24f),trim);
  for(int i=0;i<15;i++){
   float z=-2.8f+i*.4f;
   for(int side=-1;side<=1;side+=2)Part(h,"Side board",new Vector3(side*3.4f,2.05f,z),new Vector3(.14f,2.6f,.39f),wood);
  }
  for(int i=0;i<17;i++){
   float x=-3.2f+i*.4f;
   Part(h,"Rear board",new Vector3(x,2.05f,2.95f),new Vector3(.39f,2.6f,.14f),wood);
   if(Mathf.Abs(x)>.8f && !(Mathf.Abs(x)>1.5f && Mathf.Abs(x)<2.7f))Part(h,"Front board",new Vector3(x,2.05f,-2.95f),new Vector3(.39f,2.6f,.14f),wood);
  }
  Part(h,"Front lintel",new Vector3(0,3.15f,-2.95f),new Vector3(6.8f,.4f,.15f),wood);
  foreach(int side in new[]{-1,1}){
   Part(h,"Window sill wall",new Vector3(side*2.1f,1.15f,-2.95f),new Vector3(1.3f,.8f,.15f),wood);
   Part(h,"Window glass",new Vector3(side*2.1f,2.25f,-2.95f),new Vector3(1.15f,1.25f,.12f),glass);
   Part(h,"Window crossbar",new Vector3(side*2.1f,2.25f,-3.04f),new Vector3(.08f,1.3f,.1f),trim);
   var slope=Part(h,"Roof",new Vector3(side*1.85f,3.95f,0),new Vector3(4.25f,.16f,7.2f),roof);slope.transform.localRotation=Quaternion.Euler(0,0,-side*25);
  }
  Part(h,"Porch",new Vector3(0,.65f,-4),new Vector3(7,.2f,2),wood);
  for(int i=0;i<4;i++)Part(h,"Step",new Vector3(0,.12f+i*.15f,-5.65f+i*.35f),new Vector3(1.8f,.24f,.45f),wood);
  Part(h,"Table",new Vector3(1.8f,1.5f,1.4f),new Vector3(1.5f,.12f,.9f),trim);
  for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)Part(h,"Table leg",new Vector3(1.8f+x*.6f,1.12f,1.4f+z*.35f),new Vector3(.1f,.7f,.1f),trim);
  Lamp(h,new Vector3(0,2.7f,-3.3f),2.1f,8);
 }
 static void Tree(Transform root,Vector3 p,float h){
  var t=Group(root,"Forest tree",p);
  Part(t,"Trunk",Vector3.up*h*.5f,new Vector3(.45f,h*.5f,.45f),trim,PrimitiveType.Cylinder);
  for(int i=0;i<4;i++){
   float a=i*1.57f;
   var offset=new Vector3(Mathf.Cos(a)*h*.18f,h*(.8f+i*.04f),Mathf.Sin(a)*h*.18f);
   Part(t,"Crown",offset,new Vector3(h*.65f,h*.38f,h*.65f),i%2==0?leaf:leaf2,PrimitiveType.Sphere,false);
  }
 }
 [MenuItem("Colares/RC03.0 - Generate Amazon World")]
 public static void Generate(){
  if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  if(!AssetDatabase.IsValidFolder("Assets/Colares/Generated"))AssetDatabase.CreateFolder("Assets/Colares","Generated");
  if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC03");
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  wood=Mat("Weathered timber",new Color(.42f,.29f,.17f));trim=Mat("Dark timber",new Color(.23f,.16f,.09f));roof=Mat("Clay roofing",new Color(.35f,.19f,.13f));earth=Mat("Forest earth",new Color(.24f,.28f,.15f));leaf=Mat("Deep foliage",new Color(.09f,.25f,.12f));leaf2=Mat("Light foliage",new Color(.18f,.35f,.13f));water=Mat("River",new Color(.09f,.23f,.25f));glass=Mat("Amber glass",new Color(.9f,.56f,.22f));plaster=Mat("Lime plaster",new Color(.72f,.65f,.49f));
  var root=new GameObject("RC03 Amazon village").transform;
  Part(root,"Land",new Vector3(0,-.55f,0),new Vector3(110,1,180),earth);
  Part(root,"River",new Vector3(-95,-.45f,0),new Vector3(80,.5f,180),water);
  var road=Mat("Dirt road",new Color(.48f,.35f,.23f));
  Part(root,"Main street",new Vector3(0,.015f,0),new Vector3(7,.1f,150),road);
  Part(root,"Pier path",new Vector3(-25,.02f,-32),new Vector3(50,.1f,4),road);
  var homes=Group(root,"Village homes",Vector3.zero);
  for(int i=0;i<14;i++){int side=i%2==0?-1:1;float z=-65+(i/2)*18; if(side<0 && Mathf.Abs(z+32)<9)continue;House(homes,new Vector3(side*13,0,z),side*90,i);}
  var church=Group(root,"Chapel",new Vector3(0,0,72));
  Part(church,"Chapel body",new Vector3(0,2.5f,0),new Vector3(8,5,10),plaster);
  Part(church,"Door",new Vector3(0,1.5f,-5.05f),new Vector3(1.7f,3,.15f),trim);
  for(int side=-1;side<=1;side+=2){var r=Part(church,"Roof",new Vector3(side*2.1f,5.6f,0),new Vector3(4.8f,.2f,11),roof);r.transform.localRotation=Quaternion.Euler(0,0,-side*25);}
  Part(church,"Tower",new Vector3(0,6,-3.5f),new Vector3(2,4,2),plaster);
  Part(church,"Cross vertical",new Vector3(0,8.8f,-3.5f),new Vector3(.15f,1.5f,.15f),trim);
  Part(church,"Cross horizontal",new Vector3(0,9,-3.5f),new Vector3(.9f,.15f,.15f),trim);
  Lamp(church,new Vector3(0,3.6f,-5.5f),3,12);
  var forest=Group(root,"Forest",Vector3.zero);var rng=new System.Random(1977);
  for(int i=0;i<220;i++){float x=(float)rng.NextDouble()*106-53,z=(float)rng.NextDouble()*174-87;if(Mathf.Abs(x)<24 || (x<0 && Mathf.Abs(z+32)<5))continue;Tree(forest,new Vector3(x,0,z),5+(float)rng.NextDouble()*7);}
  var pier=Group(root,"Pier",Vector3.zero);
  for(int i=0;i<35;i++){float x=-48-i*.55f;Part(pier,"Deck plank",new Vector3(x,.18f,-32),new Vector3(.54f,.2f,3.5f),wood);if(i%5==0)foreach(int s in new[]{-1,1})Part(pier,"Post",new Vector3(x,.2f,-32+s*1.55f),new Vector3(.18f,1.7f,.18f),trim);}
  Lamp(pier,new Vector3(-51,2,-33.5f),3,12);
  for(int i=0;i<7;i++){float z=-60+i*20;Part(root,"Street pole",new Vector3(4,2,z),new Vector3(.18f,4,.18f),trim);Lamp(root,new Vector3(4,3.8f,z),2.5f,12);}
  var moon=new GameObject("Moonlight").AddComponent<Light>();moon.type=LightType.Directional;moon.color=new Color(.65f,.77f,1);moon.intensity=.85f;moon.shadows=LightShadows.Soft;moon.transform.rotation=Quaternion.Euler(40,-35,0);
  RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.38f,.42f,.48f);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.13f,.19f,.23f);RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.008f;
  var player=new GameObject("Miguel Almeida");player.transform.position=new Vector3(0,.2f,-75);
  var cc=player.AddComponent<CharacterController>();cc.height=1.8f;cc.radius=.32f;cc.center=Vector3.up*.9f;
  var cam=new GameObject("Player camera");cam.transform.SetParent(player.transform,false);cam.transform.localPosition=Vector3.up*1.65f;cam.tag="MainCamera";var camera=cam.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.07f,.12f,.17f);camera.farClipPlane=180;cam.AddComponent<AudioListener>();player.AddComponent<Colares.FoundationPlayer>();
  foreach(int side in new[]{-1,1}){var b=Part(root,"Map boundary",new Vector3(side*54,2,0),new Vector3(.5f,5,180),earth);b.GetComponent<Renderer>().enabled=false;var e=Part(root,"Map boundary",new Vector3(0,2,side*89),new Vector3(110,5,.5f),earth);e.GetComponent<Renderer>().enabled=false;}
  string path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/AmazonWorld.unity");EditorSceneManager.SaveScene(scene,path);AssetDatabase.SaveAssets();Debug.Log("RC03 world generated: "+path);
 }
}
}
