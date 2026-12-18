using UnityEngine;
namespace Colares {
public sealed class InteractionFeedback1203:MonoBehaviour {
 public static int LastActionFrame {get;private set;}=-100; static InteractionFeedback1203 instance; AudioClip[] clips;float until;string message;
 static InteractionFeedback1203 Get(){if(!instance)instance=new GameObject("RC1203 Interaction feedback").AddComponent<InteractionFeedback1203>();return instance;}
 void Awake(){instance=this;clips=new AudioClip[4];for(int k=0;k<4;k++){int rate=22050;float duration=k==0?.65f:k==1?.32f:k==2?.12f:.38f;var samples=new float[Mathf.RoundToInt(rate*duration)];var rng=new System.Random(1977+k);float filtered=0;for(int i=0;i<samples.Length;i++){float t=i/(float)rate,u=t/duration;float noise=(float)rng.NextDouble()*2-1;filtered=Mathf.Lerp(filtered,noise,.12f);float env=Mathf.Sin(Mathf.PI*u);samples[i]=k==0?(Mathf.Sin(2*Mathf.PI*(115*t+40*t*t)+Mathf.Sin(t*39)*2)*.15f+filtered*.35f)*env:k==1?filtered*.6f*env:k==2?(noise*.15f+Mathf.Sin(t*800)*.1f)*Mathf.Exp(-t*45):noise*.16f*env*(.5f+.5f*Mathf.Sin(t*90));}clips[k]=AudioClip.Create("Field interaction "+k,samples.Length,1,rate,false);clips[k].SetData(samples,0);}}
 public static void Play(Vector3 position,int kind){LastActionFrame=Time.frameCount;var s=Get();var o=new GameObject("Interaction sound");o.transform.position=position;var a=o.AddComponent<AudioSource>();a.clip=s.clips[Mathf.Clamp(kind,0,3)];a.spatialBlend=1;a.minDistance=1;a.maxDistance=12;a.rolloffMode=AudioRolloffMode.Linear;a.volume=.45f;a.Play();Destroy(o,a.clip.length+.2f);}
 public static void Evidence(Vector3 position){Play(position,3);var s=Get();s.message="DOCUMENTO GUARDADO NA BOLSA";s.until=Time.unscaledTime+2.2f;}
 void InkRect(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void OnGUI(){if(Time.unscaledTime>=until||Time.timeScale<=0||Inventory1202.IsOpen)return;var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=15};style.normal.textColor=new Color(.92f,.84f,.65f);float w=Mathf.Min(380,Screen.width-20);var r=new Rect((Screen.width-w)/2,Screen.height*.79f,w,34);InkRect(r,new Color(.025f,.045f,.035f,.92f));InkRect(new Rect(r.x,r.y,2,r.height),new Color(.8f,.72f,.5f));GUI.Label(r,message,style);}
 void OnDestroy(){if(instance==this)instance=null;if(clips!=null)foreach(var c in clips)if(c)Destroy(c);}
}
}