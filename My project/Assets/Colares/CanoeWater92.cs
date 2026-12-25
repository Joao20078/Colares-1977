using UnityEngine;
namespace Colares {
public sealed class CanoeWater92:MonoBehaviour {
 readonly Matrix4x4[] cuts=new Matrix4x4[8]; readonly Transform[] boats=new Transform[8]; int count;
 readonly CanoeMotion25[] motions=new CanoeMotion25[8];
 readonly Vector4[] bounds=new Vector4[8];
 static readonly int WorldToCanoe=Shader.PropertyToID("_WorldToCanoe"),CutCount=Shader.PropertyToID("_CanoeCutCount"),Flow=Shader.PropertyToID("_CanoeFlow");
 void Start(){
  var root=GameObject.Find("RC07 Waterfront");
  if(root)foreach(Transform t in root.transform)if(t.name.StartsWith("Fishing canoe"))Register(t);
 }
 internal void Register(Transform t){
  var hull=t.Find("Curved wooden hull");
  if(!hull)hull=t;
  for(int i=0;i<count;i++)if(boats[i]==hull)return;
  if(count>=boats.Length)return;
  motions[count]=t.GetComponent<CanoeMotion25>();
  boats[count++]=hull;
 }
 void LateUpdate(){
  int n=0;
  for(int i=0;i<count;i++){
   var b=boats[i];
   if(!b||!b.gameObject.activeInHierarchy)continue;
   cuts[n]=b.worldToLocalMatrix;
   var p=b.position;
   bool sailing=motions[i]&&motions[i].Underway;
   bounds[n++]=new Vector4(p.x,p.z,sailing?1:0,sailing?9:3.5f);
  }
  Shader.SetGlobalMatrixArray(WorldToCanoe,cuts);
  Shader.SetGlobalVectorArray(Flow,bounds);
  Shader.SetGlobalFloat(CutCount,n);
 }
 void OnDisable(){
  Shader.SetGlobalFloat(CutCount,0);
  System.Array.Clear(bounds,0,bounds.Length);
  Shader.SetGlobalVectorArray(Flow,bounds);
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(GameObject.Find("RC07 Waterfront")&&!FindFirstObjectByType<CanoeWater92>())new GameObject("RC92 Canoe water exclusion").AddComponent<CanoeWater92>();}
}
}
