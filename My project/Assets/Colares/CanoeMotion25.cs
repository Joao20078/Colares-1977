using UnityEngine;
namespace Colares {
public sealed class CanoeMotion25:MonoBehaviour {
 Vector3 origin;Quaternion rotation;float phase;
 AudioSource creak;
 AudioClip rubbing;
 void Start(){
  if(!name.StartsWith("Fishing canoe "))return;
  const int rate=22050;
  var samples=new float[rate*5];
  for(int i=0;i<samples.Length;i++){
   float t=i/(float)rate;
   float lift=Mathf.Sin(t*Mathf.PI*2/5);
   float env=Mathf.Pow(Mathf.Max(0,lift),9);
   float grain=Mathf.PerlinNoise(phase+14,t*55)-.5f;
   float lap=Mathf.Max(0,-lift)*(.5f+.5f*Mathf.Sin(t*6.28f))*(Mathf.PerlinNoise(9+phase,t*761)-.5f);
   samples[i]=env*(.16f*Mathf.Sin(t*565+Mathf.Sin(t*7)*3)+.11f*grain)+.24f*lap;
  }
  rubbing=AudioClip.Create("Amarra de canoa",samples.Length,1,rate,false);
  rubbing.SetData(samples,0);
  creak=gameObject.AddComponent<AudioSource>();
  AmbientSound130.Route(creak,AmbientSound130.Bus.Ambiente);creak.clip=rubbing;creak.spatialBlend=1;creak.loop=true;creak.dopplerLevel=0;
  creak.minDistance=2;creak.maxDistance=15;creak.rolloffMode=AudioRolloffMode.Linear;
  creak.volume=.29f;creak.pitch=1+Mathf.Sin(phase)*.11f;
  creak.time=Mathf.Repeat(phase,5);creak.Play();
 }
 void OnDestroy(){if(rubbing)Destroy(rubbing);}
 void Awake(){origin=transform.localPosition;rotation=transform.localRotation;phase=origin.x*.7f;}
 void Update(){
  if(creak)creak.mute=Time.timeScale==0||StoryEvents1211.Active;
  float t=Time.time;transform.localPosition=origin+Vector3.up*(Mathf.Sin(t*1.2f+phase)*.035f);transform.localRotation=rotation*Quaternion.Euler(Mathf.Sin(t*.8f+phase)*1.2f,0,Mathf.Sin(t*1.1f+phase)*1.5f);}
}
}