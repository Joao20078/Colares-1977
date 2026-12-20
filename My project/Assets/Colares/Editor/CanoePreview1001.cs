using UnityEditor;
using UnityEngine;
namespace Colares.EditorTools {
[InitializeOnLoad]
public static class CanoePreview1001 {
 static readonly Matrix4x4[] cuts=new Matrix4x4[8];
 static double next;
 static CanoePreview1001(){EditorApplication.update+=Tick;}
 static void Tick(){
 if(EditorApplication.isPlayingOrWillChangePlaymode)return;
 if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.2;
 int n=0;var root=GameObject.Find("RC07 Waterfront");
 if(root)foreach(Transform b in root.transform){if(n>=8)break;if(!b.name.StartsWith("Fishing canoe")||!b.gameObject.activeInHierarchy)continue;cuts[n++]=b.worldToLocalMatrix;}
 Shader.SetGlobalMatrixArray("_WorldToCanoe",cuts);Shader.SetGlobalFloat("_CanoeCutCount",n);SceneView.RepaintAll();
 }
}
}