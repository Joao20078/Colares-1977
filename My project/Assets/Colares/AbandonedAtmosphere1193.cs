using UnityEngine;
namespace Colares {
public class AbandonedAtmosphere1193:MonoBehaviour {
 public Transform[] sites;
 public Light[] lamps;
 AudioSource source; AudioClip[] clips; float next=12, pulse; int previous=-1, active=-1; float[] baseline;
 void Start(){source=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(source,AmbientSound130.Bus.Fenomenos);source.spatialBlend=1;source.minDistance=2;source.maxDistance=24;source.volume=.28f;source.playOnAwake=false;clips=new[]{Make(0),Make(1),Make(2)};baseline=new float[lamps.Length];for(int i=0;i<lamps.Length;i++)if(lamps[i])baseline[i]=lamps[i].intensity;}
 AudioClip Make(int kind){const int rate=22050;int n=rate*3;var samples=new float[n];var rng=new System.Random(1193+kind);float low=0,phase=0;for(int i=0;i<n;i++){float t=i/(float)rate;low=Mathf.Lerp(low,(float)rng.NextDouble()*2-1,.075f);float envelope=Mathf.Clamp01(t*12)*Mathf.Clamp01((3-t)*5);float value=0;if(kind==0){phase+=6.283185f*(75+35*Mathf.Sin(t*2.1f))/rate;value=(Mathf.Sin(phase)*.18f+low*.45f)*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*4)),2);}else if(kind==1){float a=t-.25f,b=t-1.1f,c=t-1.8f;float e=(a>=0?Mathf.Exp(-a*18):0)+(b>=0?Mathf.Exp(-b*18):0)+(c>=0?Mathf.Exp(-c*18):0);value=e*(Mathf.Sin(t*6.283185f*92)*.35f+low*.6f);}else value=low*.7f*Mathf.Sin(t*Mathf.PI/3);samples[i]=value*envelope;}var clip=AudioClip.Create("Abandoned ambience "+kind,n,1,rate,false);clip.SetData(samples,0);return clip;}
 void Update(){if(!source)return;if(Time.timeScale==0){source.Pause();return;}source.UnPause();if(pulse>0){pulse=Mathf.Max(0,pulse-Time.deltaTime);if(active>=0&&active<lamps.Length&&lamps[active])lamps[active].intensity=baseline[active]*(pulse>0?Mathf.Lerp(.35f,1,Mathf.PerlinNoise(Time.time*13,active)):1);}
 var cam=Camera.main;if(!cam)return;int nearest=-1;float best=18;for(int i=0;i<sites.Length;i++){if(!sites[i])continue;float d=Vector3.Distance(cam.transform.position,sites[i].position);if(d<best){best=d;nearest=i;}}if(nearest<0)return;next-=Time.deltaTime;if(next>0||pulse>0||source.isPlaying)return;next=Random.Range(25f,55f);int kind=(previous+Random.Range(1,3)+3)%3;previous=kind;source.transform.position=sites[nearest].TransformPoint(new Vector3(Random.Range(-2f,2f),1.5f,Random.Range(1f,3f)));source.PlayOneShot(clips[kind]);active=nearest;if(active<lamps.Length&&lamps[active])pulse=2.5f;}
 void OnDisable(){if(source)source.Stop();if(baseline!=null)for(int i=0;i<lamps.Length;i++)if(lamps[i])lamps[i].intensity=baseline[i];}
 void OnDestroy(){if(clips!=null)foreach(var c in clips)if(c)Destroy(c);}
}
}