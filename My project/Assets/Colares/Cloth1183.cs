using UnityEngine;
namespace Colares {
public class Cloth1183:MonoBehaviour {
 Quaternion rest; float phase;
 void Awake(){rest=transform.localRotation;phase=transform.position.x*.71f+transform.position.z*.31f;}
 void Update(){float t=Time.time;transform.localRotation=rest*Quaternion.Euler(Mathf.Sin(t*1.7f+phase)*7,0,Mathf.Sin(t*2.3f+phase)*4);}
}
}