using UnityEngine;
namespace Colares {
public sealed class CanoeWater92:MonoBehaviour {
 readonly Vector4[] cuts=new Vector4[8]; readonly Transform[] boats=new Transform[8]; int count;
 void Start(){var root=GameObject.Find("RC07 Waterfront");if(root)foreach(Transform t in root.transform)if(t.name.StartsWith("Fishing canoe")&&count<8)boats[count++]=t;}
 void LateUpdate(){int n=0;for(int i=0;i<count;i++){var b=boats[i];if(!b||!b.gameObject.activeInHierarchy)continue;var p=b.position;cuts[n++]=new Vector4(p.x,p.z,b.eulerAngles.y*Mathf.Deg2Rad,0);}Shader.SetGlobalVectorArray("_CanoeCuts",cuts);Shader.SetGlobalFloat("_CanoeCutCount",n);}
 void OnDisable(){Shader.SetGlobalFloat("_CanoeCutCount",0);}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(GameObject.Find("RC07 Waterfront")&&!FindFirstObjectByType<CanoeWater92>())new GameObject("RC92 Canoe water exclusion").AddComponent<CanoeWater92>();}
}
}