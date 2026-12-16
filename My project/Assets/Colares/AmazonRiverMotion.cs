using UnityEngine;
namespace Colares {
[RequireComponent(typeof(Renderer))]
public sealed class AmazonRiverMotion : MonoBehaviour {
 Material water;
 void Start(){water=GetComponent<Renderer>().material;}
 void Update(){
  if(water==null)return;
  float time=Time.time;
  water.SetTextureOffset("_BaseMap",new Vector2(time*.004f,time*.011f));
  water.SetTextureOffset("_BumpMap",new Vector2(-time*.009f,time*.017f));
 }
 void OnDestroy(){if(water!=null)Destroy(water);}
}
}
