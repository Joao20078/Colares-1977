using UnityEngine;
namespace Colares {
public sealed class CanoeMotion25:MonoBehaviour {
 Vector3 origin;Quaternion rotation;float phase;
 void Awake(){origin=transform.localPosition;rotation=transform.localRotation;phase=origin.x*.7f;}
 void Update(){float t=Time.time;transform.localPosition=origin+Vector3.up*(Mathf.Sin(t*1.2f+phase)*.035f);transform.localRotation=rotation*Quaternion.Euler(Mathf.Sin(t*.8f+phase)*1.2f,0,Mathf.Sin(t*1.1f+phase)*1.5f);}
}
}