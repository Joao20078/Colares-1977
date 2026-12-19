using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Text;
using System.IO;
namespace Colares.EditorTools {
public static class Diagnostics1465 {
 [MenuItem("Colares/RC146.5 - Advanced Diagnostics")]
 public static void Run(){
 var scene=SceneManager.GetActiveScene();
 var report=new StringBuilder();
 report.AppendLine("COLARES 1977 | RC146.5 DIAGNOSTICS");
 report.AppendLine("Scene: "+scene.path);
 int objects=0,missing=0,invalid=0,renderers=0,lights=0,cameras=0,colliders=0,groundWarnings=0;
 long triangles=0;
 var materials=new HashSet<Material>();var meshes=new HashSet<Mesh>();
 foreach(var root in scene.GetRootGameObjects())foreach(var tr in root.GetComponentsInChildren<Transform>(true)){
 var g=tr.gameObject;objects++;
 int count=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g);missing+=count;
 if(count>0)report.AppendLine("MISSING SCRIPT: "+PathOf(tr)+" ("+count+")");
 colliders+=g.GetComponents<Collider>().Length;
 foreach(var l in g.GetComponents<Light>())if(l.isActiveAndEnabled)lights++;
 foreach(var c in g.GetComponents<Camera>())if(c.isActiveAndEnabled)cameras++;
 foreach(var r in g.GetComponents<Renderer>()){
 if(!r.enabled||!g.activeInHierarchy)continue;renderers++;
 foreach(var m in r.sharedMaterials){if(!m||!m.shader||!m.shader.isSupported){invalid++;report.AppendLine("MATERIAL WARNING: "+PathOf(tr));}if(m)materials.Add(m);}
 Mesh mesh=null;var mf=g.GetComponent<MeshFilter>();if(mf)mesh=mf.sharedMesh;var sk=r as SkinnedMeshRenderer;if(sk)mesh=sk.sharedMesh;
 if(mesh){meshes.Add(mesh);for(int i=0;i<mesh.subMeshCount;i++)if(mesh.GetTopology(i)==MeshTopology.Triangles)triangles+=(long)mesh.GetIndexCount(i)/3;}
 }
 string n=g.name.ToLowerInvariant();
 if(g.activeInHierarchy&&g.GetComponent<MeshRenderer>()&&(n.Contains("sculpted terrain")||n=="rc081 natural terrain"||n=="land")&&!g.GetComponent<Collider>()){groundWarnings++;report.AppendLine("CHECK GROUND COLLIDER: "+PathOf(tr));}
 }
 report.AppendLine("Objects: "+objects+" | Active renderers: "+renderers+" | Colliders: "+colliders);
 report.AppendLine("Missing scripts: "+missing+" | Invalid material slots: "+invalid+" | Ground warnings: "+groundWarnings);
 report.AppendLine("Active lights: "+lights+" | Active cameras: "+cameras);
 report.AppendLine("Unique meshes: "+meshes.Count+" | Unique materials: "+materials.Count+" | Active mesh triangles (not per-frame): "+triangles);
 if(cameras==0)report.AppendLine("WARNING: no active camera in editor scene; runtime may create one.");
 var folder=Path.Combine(Application.dataPath,"..","QA");Directory.CreateDirectory(folder);
 var path=Path.Combine(folder,"RC1465-Diagnostics.txt");File.WriteAllText(path,report.ToString());
 Debug.Log(report.ToString()+"\nReport: "+path);
 EditorUtility.DisplayDialog("RC146.5 Diagnostics","Missing scripts: "+missing+"\nMaterial warnings: "+invalid+"\nGround warnings: "+groundWarnings+"\nReport: QA/RC1465-Diagnostics.txt","OK");
 }
 static string PathOf(Transform t){string p=t.name;while(t.parent){t=t.parent;p=t.name+"/"+p;}return p;}
}
}