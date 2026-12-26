using UnityEngine;
namespace Colares {
public sealed class InteractionFeedback1203:MonoBehaviour {
 internal enum Grip { Latch, Drawer, Switch, Document, Lift }
 internal static Grip LastGrip {get;private set;}
 internal static Vector3 LastPoint {get;private set;}
 internal static void Reach(Vector3 position,Grip grip){
  LastActionFrame=Time.frameCount;LastPoint=position;LastGrip=grip;
 }
 public static int LastActionFrame {get;private set;}=-100; static InteractionFeedback1203 instance; AudioClip[] clips;
 static InteractionFeedback1203 Get(){if(!instance)instance=new GameObject("RC1203 Interaction feedback").AddComponent<InteractionFeedback1203>();return instance;}
 // Warm the four generated clips while the village loads, before the first interaction.
 internal static void Prepare()=>Get();
 readonly AudioSource[] voices=new AudioSource[4];
 int nextVoice;
 void Awake(){
  for(int i=0;i<voices.Length;i++){
   var child=new GameObject("Interaction sound");
   child.transform.SetParent(transform,false);
   var a=voices[i]=child.AddComponent<AudioSource>();
   a.playOnAwake=false;a.spatialBlend=1;a.minDistance=1;a.maxDistance=12;
   a.rolloffMode=AudioRolloffMode.Linear;a.volume=.45f;a.dopplerLevel=0;
   AmbientSound130.Route(a,AmbientSound130.Bus.Efeitos);
  }
  instance=this;clips=new AudioClip[4];for(int k=0;k<4;k++){int rate=22050;float duration=k==0?.65f:k==1?.32f:k==2?.12f:.38f;var samples=new float[Mathf.RoundToInt(rate*duration)];var rng=new System.Random(1977+k);float filtered=0;for(int i=0;i<samples.Length;i++){float t=i/(float)rate,u=t/duration;float noise=(float)rng.NextDouble()*2-1;filtered=Mathf.Lerp(filtered,noise,.12f);float env=Mathf.Sin(Mathf.PI*u);samples[i]=k==0?(Mathf.Sin(2*Mathf.PI*(115*t+40*t*t)+Mathf.Sin(t*39)*2)*.15f+filtered*.35f)*env:k==1?filtered*.6f*env:k==2?(noise*.15f+Mathf.Sin(t*800)*.15f+filtered*.38f)*Mathf.Exp(-t*45):noise*.16f*env*(.5f+.5f*Mathf.Sin(t*90));}clips[k]=AudioClip.Create("Field interaction "+k,samples.Length,1,rate,false);clips[k].SetData(samples,0);}}
 public static void Play(Vector3 position,int kind){
  int index=Mathf.Clamp(kind,0,3);
  Reach(position,(Grip)index);
  var owner=Get();
  int channel=owner.nextVoice;
  for(int i=0;i<owner.voices.Length;i++){
   int candidate=(owner.nextVoice+i)%owner.voices.Length;
   if(!owner.voices[candidate].isPlaying){channel=candidate;break;}
  }
  owner.nextVoice=(channel+1)%owner.voices.Length;
  var source=owner.voices[channel];
  if(source.isPlaying)source.Stop();
  source.transform.position=position;
  source.clip=owner.clips[index];source.pitch=kind==0||kind==2?Random.Range(.89f,1.08f):1;
  source.Play();
 }
 public static void Evidence(Vector3 position)=>Play(position,3);
 void OnDestroy(){if(instance==this)instance=null;if(clips!=null)foreach(var c in clips)if(c)Destroy(c);}
}
}