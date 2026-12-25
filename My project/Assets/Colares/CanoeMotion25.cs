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
  // A boat copied after Start may already have its own instance of the mooring source.
  foreach(var source in GetComponents<AudioSource>())
   if(source.clip&&source.clip.name=="Amarra de canoa"){creak=source;break;}
  if(!creak)creak=gameObject.AddComponent<AudioSource>();
  AmbientSound130.Route(creak,AmbientSound130.Bus.Ambiente);creak.clip=rubbing;creak.spatialBlend=1;creak.loop=true;creak.dopplerLevel=0;
  creak.minDistance=2;creak.maxDistance=15;creak.rolloffMode=AudioRolloffMode.Linear;
  creak.volume=.29f;creak.pitch=1+Mathf.Sin(phase)*.11f;
  creak.time=Mathf.Repeat(phase,5);creak.Play();
 }
 void OnDestroy(){if(rubbing)Destroy(rubbing);}
 void Awake(){origin=transform.localPosition;rotation=transform.localRotation;phase=origin.x*.7f;}
 internal void Moor(Transform post){
  origin=transform.localPosition;rotation=transform.localRotation;phase=origin.x*.7f;
  bollard=post;
  // A cloned hull initially references the original pier. Give it its own line.
  if(!pierHalf||!bowHalf){pierHalf=bowHalf=null;return;}
  pierHalf=Instantiate(pierHalf,post,true);bowHalf=Instantiate(bowHalf,post,true);
  Float(origin,rotation,0);
 }
 bool underway;
 [SerializeField] Transform bollard,pierHalf,bowHalf;
 float stroke;
 public bool Underway=>underway;
 public void CastOff(){
  SetLine(false);
  underway=true;stroke=0;
 }
 public void Dock(){
  underway=false;
  SetLine(true);
  Float(origin,rotation,0);
 }
 void SetLine(bool on){
  if(pierHalf)pierHalf.gameObject.SetActive(on);
  if(bowHalf)bowHalf.gameObject.SetActive(on);
 }
 static void Stretch(Transform rope,Vector3 a,Vector3 b){
  var d=b-a;
  rope.SetPositionAndRotation((a+b)*.5f,Quaternion.FromToRotation(Vector3.up,d));
  rope.localScale=new Vector3(.035f,d.magnitude*.5f,.035f);
 }
 // Matching River25.vert. A long hull spans several short waves.
 static float Surface(Vector3 p,float t)=>
  .035f*Mathf.Sin(p.x*1.3f+t*1.1f)+.025f*Mathf.Sin(p.z*2.1f-t*.8f)
  +.014f*Mathf.Sin(p.x*.58f-p.z*.93f+t*.74f);
 void Float(Vector3 point,Quaternion heading,float speed){
  float t=Time.time;
  if(!underway){
   // The bow stays tethered. It is the stern that drifts with the current.
   var fixedBow=heading*Vector3.forward*2.49f;
   float swing=2.34f*Mathf.Sin(t*.44f+phase)+.71f*Mathf.Sin(t*.72f+phase);
   heading*=Quaternion.Euler(0,swing,0);
   point+=fixedBow-heading*Vector3.forward*2.49f;
  }
  var keel=heading*Vector3.forward*1.67f;
  var beam=heading*Vector3.right*.53f;
  float front=Surface(point+keel,t),back=Surface(point-keel,t);
  float rise=.55f*Surface(point,t)+.225f*(front+back);
  float roll=29*(Surface(point+beam,t)-Surface(point-beam,t));
  float trim=13*(back-front);
  transform.localPosition=point+Vector3.up*(.065f+rise);
  transform.localRotation=heading*Quaternion.Euler(trim+.35f*Mathf.Sin(t*.8f+phase),0,
   roll+speed*.77f*Mathf.Sin(t*1.683f+phase));
  if(underway||!bollard||!pierHalf||!bowHalf)return;
  var anchor=bollard.position+Vector3.up*.22f;
  var bow=transform.TransformPoint(0,.248f,2.49f);
  var slack=(anchor+bow)*.5f-Vector3.up*(.15f+.32f*rise);
  Stretch(pierHalf,anchor,slack);
  Stretch(bowHalf,slack,bow);
 }
 public void Sail(float u,Camera view,float motion){
  // Closed loop in the deep channel west of the moorings. The player capsule stays ashore.
  float a=u*2*Mathf.PI,s=Mathf.Sin(a),c=Mathf.Cos(a);
  var point=origin+new Vector3(-11*(1-c),0,-5*s-6*(1-c));
  var tangent=new Vector3(-11*s,0,-5*c-6*s);
  var facing=Quaternion.LookRotation(tangent);
  Float(point,facing,Mathf.Clamp01(tangent.magnitude*.115f));
  var eye=transform.position+Vector3.up*(.94f+motion*.022f*Mathf.Sin(Time.time*2))-facing*Vector3.forward*.75f;
  var look=Vector3.Lerp(facing*Vector3.forward,new Vector3(.24f,0,1),Mathf.SmoothStep(0,1,Mathf.Clamp01((u-.27f)*5))*Mathf.SmoothStep(0,1,Mathf.Clamp01((.8f-u)*6)));
  view.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(look.normalized-Vector3.up*.095f));
  view.fieldOfView=View176.Active.fov;
  if(u>=stroke){
   bool right=Mathf.RoundToInt(stroke*15)%2==0;
   AmbientSound130.Play(right?AmbientSound130.Cue.Splash:AmbientSound130.Cue.Wake,AmbientSound130.Bus.Ambiente,point+facing*Vector3.right*(right?1:-1),.35f,true);
   stroke+=1f/15;
  }
 }
 void Update(){
  if(creak)creak.mute=underway||Time.timeScale==0||StoryEvents1211.Active;
  if(!underway)Float(origin,rotation,0);
 }
}
}
