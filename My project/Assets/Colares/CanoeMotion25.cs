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
 bool underway;
 Transform[] lines;
 float stroke;
 public bool Underway=>underway;
 public void CastOff(){
  if(lines==null){
   var group=GameObject.Find("RC1272 Waterfront details");
   var ropes=new System.Collections.Generic.List<Transform>();
   if(group)foreach(Transform t in group.transform)
    if(t.name=="Mooring rope"&&t.position.x< -63&&t.gameObject.activeSelf)ropes.Add(t);
   lines=ropes.ToArray();
  }
  foreach(var line in lines)if(line)line.gameObject.SetActive(false);
  underway=true;stroke=0;
 }
 public void Dock(){
  underway=false;
  if(lines!=null)foreach(var line in lines)if(line)line.gameObject.SetActive(true);
  Float(origin,rotation,0);
 }
 void Float(Vector3 point,Quaternion heading,float speed){
  float t=Time.time;
  float wave=.029f*Mathf.Sin(point.x*1.3f+t*1.1f)+.021f*Mathf.Sin(point.z*2.1f-t*.8f)
   +.012f*Mathf.Sin(point.x*.58f-point.z*.93f+t*.74f);
  float roll=Mathf.Cos(point.x*1.3f+t*1.1f)*1.05f;
  float trim=Mathf.Cos(point.z*2.1f-t*.8f)*1.14f;
  transform.localPosition=point+Vector3.up*(.065f+wave);
  transform.localRotation=heading*Quaternion.Euler(trim+Mathf.Sin(t*.8f+phase)*(.49f+speed*.42f),0,roll+Mathf.Sin(t*1.1f+phase)*(.76f+speed*.63f));
 }
 public void Sail(float u,Camera view,float motion){
  // Closed loop in the deep channel west of the moorings. The player capsule stays ashore.
  float a=u*2*Mathf.PI,s=Mathf.Sin(a),c=Mathf.Cos(a);
  var point=origin+new Vector3(-11*(1-c),0,-5*s-6*(1-c));
  var tangent=new Vector3(-11*s,0,-5*c-6*s);
  var facing=Quaternion.LookRotation(tangent);
  Float(point,facing,1);
  var eye=transform.position+Vector3.up*(.94f+motion*.022f*Mathf.Sin(Time.time*2))-facing*Vector3.forward*.75f;
  var look=Vector3.Lerp(facing*Vector3.forward,new Vector3(.24f,0,1),Mathf.SmoothStep(0,1,Mathf.Clamp01((u-.27f)*5))*Mathf.SmoothStep(0,1,Mathf.Clamp01((.8f-u)*6)));
  view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(look.normalized-Vector3.up*.095f));
  view.fieldOfView=67;
  if(u>=stroke){
   bool right=Mathf.RoundToInt(stroke*15)%2==0;
   AmbientSound130.Play(right?AmbientSound130.Cue.Splash:AmbientSound130.Cue.Wake,AmbientSound130.Bus.Ambiente,point+facing*Vector3.right*(right?1:-1),.35f,true);
   stroke+=1f/15;
  }
 }
 void Update(){
  if(creak)creak.mute=Time.timeScale==0||StoryEvents1211.Active;
  if(!underway)Float(origin,rotation,0);
 }
}
}