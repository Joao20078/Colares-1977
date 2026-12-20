using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
namespace Colares.EditorTools {
public static class Interior98 {
 const string Folder="Assets/Colares/Generated/RC98";
 static Material Mat(string n,Color c,float smooth=0.1f){var p=Folder+"/"+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m)return m;m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=c;m.SetFloat("_Smoothness",smooth);AssetDatabase.CreateAsset(m,p);return m;}
 static Transform Group(Transform p,string n,Vector3 pos){var t=new GameObject(n).transform;t.SetParent(p,false);t.localPosition=pos;return t;}
 static GameObject Part(Transform p,string n,Vector3 pos,Vector3 size,Material m,PrimitiveType type=PrimitiveType.Cube){var o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(p,false);o.transform.localPosition=pos;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(o.GetComponent<Collider>());return o;}
 static void Rope(Transform p,Vector3 a,Vector3 b,Material m){var o=Part(p,"Suspension rope",(a+b)*.5f,new Vector3(.018f,Vector3.Distance(a,b)*.5f,.018f),m,PrimitiveType.Cylinder);o.transform.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);}
 // The upholstery and CRT both face local -Z. Resolve in room space even on rotated lots.
 internal static void Align(Transform interior){
  var chair=interior.Find("Wooden chair");
  var table=interior.Find("Dining table");
  if(chair&&table){
   var back=Vector3.ProjectOnPlane(chair.position-table.position,interior.up);
   if(back.sqrMagnitude>.01f)chair.rotation=Quaternion.LookRotation(back,interior.up);
  }
  var seat=interior.Find("RC83 Period interiors/Upholstered bench");
  var tv=interior.Find("RC98 Period details/Vintage CRT television");
  var stove=interior.Find("RC1185 Period furnishings/Period enamel stove");
  var old=interior.Find("RC83 Period interiors/Period stove");
  var dresser=interior.Find("RC83 Period interiors/Wooden dresser");
  if(dresser)dresser.localRotation=Quaternion.Euler(0,-90,0);
  if(old)old.gameObject.SetActive(!stove);
  if(stove){
   stove.localPosition=new Vector3(.65f,0,2.45f);
   stove.localRotation=Quaternion.Euler(0,-90,0);
   var box=stove.GetComponent<BoxCollider>();if(!box)box=stove.gameObject.AddComponent<BoxCollider>();
   box.size=new Vector3(.69f,.9f,.59f);box.center=Vector3.up*.45f;
  }
  if(seat){
   seat.localPosition=new Vector3(1.66f,0,-1.54f);
   seat.localRotation=Quaternion.Euler(0,90,0);
  }
  if(tv){
   tv.localPosition=new Vector3(-2.72f,0,-.48f);
   Vector3 toward=Vector3.ProjectOnPlane((seat?seat.position:interior.TransformPoint(new Vector3(1.66f,0,-1.54f)))-tv.position,interior.up);
   tv.rotation=Quaternion.LookRotation(-toward,interior.up);
   if(seat)seat.rotation=Quaternion.LookRotation(toward,interior.up);
   var box=tv.GetComponent<BoxCollider>();if(!box)box=tv.gameObject.AddComponent<BoxCollider>();
   box.size=new Vector3(.82f,1.26f,.48f);box.center=Vector3.up*.63f;
  }
  var net=interior.Find("RC98 Period details/Cotton hammock");
  if(net)net.localPosition=new Vector3(-1.18f,0,0);
  var bag=interior.Find("Mala de viagem");
  if(bag){
   var delta=new Vector3(2.99f,.215f,-1.57f)-bag.localPosition;
   foreach(Transform part in interior)if(part==bag||part.name=="Correia")part.localPosition+=delta;
  }
 }
 static Mesh Hammock(){var m=new Mesh();const int n=24,w=8;var v=new Vector3[(n+1)*(w+1)*2];var uv=new Vector2[v.Length];int half=v.Length/2;for(int i=0;i<=n;i++)for(int j=0;j<=w;j++){float t=i/(float)n,s=j/(float)w;float width=Mathf.Sin(t*Mathf.PI)*.48f;int k=i*(w+1)+j;v[k]=new Vector3((s*2-1)*width,1.55f-.78f*Mathf.Sin(t*Mathf.PI)+.18f*Mathf.Pow(s*2-1,2)*Mathf.Sin(t*Mathf.PI),(t-.5f)*3.8f);uv[k]=new Vector2(s,t);v[k+half]=v[k];uv[k+half]=uv[k];}var tri=new int[n*w*12];int q=0;for(int i=0;i<n;i++)for(int j=0;j<w;j++){int a=i*(w+1)+j,b=a+w+1;foreach(int k in new[]{a,b,a+1,a+1,b,b+1,a+half,a+1+half,b+half,a+1+half,b+1+half,b+half})tri[q++]=k;}m.vertices=v;m.uv=uv;m.triangles=tri;m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,AssetDatabase.GenerateUniqueAssetPath(Folder+"/Hammock.asset"));return m;}
 [MenuItem("Colares/RC98.0 - Remaster Period Interiors")]
 public static void Run(){var scene=SceneManager.GetActiveScene();if(string.IsNullOrEmpty(scene.path)||!GameObject.Find("Village homes")||!Shader.Find("Universal Render Pipeline/Lit"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Colares/Generated","RC98");var path=AssetDatabase.GenerateUniqueAssetPath(Folder+"/Colares_RC98.unity");if(!EditorSceneManager.SaveScene(scene,path,true))return;scene=EditorSceneManager.OpenScene(path);
 var dark=Mat("CRT Bakelite",new Color(.13f,.105f,.08f));var glass=Mat("CRT glass",new Color(.12f,.16f,.15f),.65f);var metal=Mat("Aged metal",new Color(.34f,.29f,.19f),.3f);var cloth=Mat("Hammock cotton",new Color(.58f,.51f,.32f));var rope=Mat("Natural rope",new Color(.45f,.37f,.24f));var mesh=Hammock();int count=0;
 foreach(Transform h in GameObject.Find("Village homes").transform){var interior=h.Find("RC06 Interior");if(!interior||interior.Find("RC98 Period details"))continue;var g=Group(interior,"RC98 Period details",Vector3.zero);var floor=h.Find("Raised floor");var wood=floor?floor.GetComponent<Renderer>().sharedMaterial:dark;
 if(count%2==0){var tv=Group(g,"Vintage CRT television",new Vector3(-2.45f,0,-.65f));tv.localRotation=Quaternion.Euler(0,-90,0);Part(tv,"TV stand top",new Vector3(0,.72f,0),new Vector3(.85f,.08f,.48f),wood);foreach(float x in new[]{-.34f,.34f})foreach(float z in new[]{-.18f,.18f})Part(tv,"Stand leg",new Vector3(x,.35f,z),new Vector3(.07f,.7f,.07f),wood);Part(tv,"CRT cabinet",new Vector3(0,1.02f,0),new Vector3(.64f,.5f,.43f),dark);Part(tv,"Rounded screen",new Vector3(-.07f,1.03f,-.225f),new Vector3(.43f,.35f,.075f),glass,PrimitiveType.Sphere);foreach(float y in new[]{.96f,1.1f})Part(tv,"Tuning knob",new Vector3(.24f,y,-.23f),new Vector3(.055f,.025f,.055f),metal,PrimitiveType.Sphere);Rope(tv,new Vector3(0,1.27f,0),new Vector3(-.24f,1.65f,0),metal);Rope(tv,new Vector3(0,1.27f,0),new Vector3(.24f,1.65f,0),metal);}
 else {var net=Group(g,"Cotton hammock",new Vector3(-2.65f,0,0));net.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;net.gameObject.AddComponent<MeshRenderer>().sharedMaterial=cloth;foreach(int side in new[]{-1,1})Rope(net,new Vector3(0,1.55f,side*1.9f),new Vector3(0,2.1f,side*2.85f),rope);}
 foreach(var l in interior.GetComponentsInChildren<Light>()){if(l.type!=LightType.Point)continue;l.color=new Color(1,.69f,.36f);l.range=Mathf.Max(l.range,6);l.intensity=Mathf.Clamp(l.intensity,1.5f,2.6f);}
 Align(interior);count++;}
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Debug.Log("RC98 upgraded "+count+" interiors: "+path);}
}
}