using UnityEngine;
namespace Colares {
[DisallowMultipleComponent]
public sealed class AmbientSound130 : MonoBehaviour {
 AudioSource river,forest,wind,rainLayer,tension,canopy; float drift; AtmosphericWeather26 weather; AudioLowPassFilter[] filters; Phenomena12 phenomena; Transform listener; float nextCheck; bool indoor; AudioClip[] clips;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<AmbientSound130>())new GameObject("RC130 Ambient Sound").AddComponent<AmbientSound130>();}
 void Start(){
 phenomena=FindFirstObjectByType<Phenomena12>();weather=FindFirstObjectByType<AtmosphericWeather26>();clips=new[]{Make(0),Make(1),Make(2),Make(3),Make(4),Make(5)};
 river=Layer("River",clips[0],new Vector3(-65,1,-32),true,100);
 forest=Layer("Forest",clips[1],new Vector3(145,2,20),true,150);
 wind=Layer("Wind",clips[2],Vector3.zero,false,1);
 rainLayer=Layer("Rain texture",clips[3],Vector3.zero,false,1);tension=Layer("Atmospheric tone",clips[4],Vector3.zero,false,1);canopy=Layer("Canopy calls",clips[5],new Vector3(12,3,20),true,65);filters=GetComponentsInChildren<AudioLowPassFilter>();
 }
 AudioSource Layer(string name,AudioClip clip,Vector3 pos,bool spatial,float range){
 var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.position=pos;var a=g.AddComponent<AudioSource>();a.clip=clip;a.loop=true;a.playOnAwake=false;a.spatialBlend=spatial?1:0;a.rolloffMode=AudioRolloffMode.Linear;a.minDistance=8;a.maxDistance=Mathf.Max(9,range);a.dopplerLevel=0;a.volume=0;g.AddComponent<AudioLowPassFilter>();a.Play();return a;
 }
 AudioClip Make(int kind){
 const int rate=22050,seconds=12;int count=rate*seconds;var data=new float[count];var random=new System.Random(130+kind);float slow=0,fast=0;
 for(int i=0;i<count;i++){float t=i/(float)rate;float n=(float)(random.NextDouble()*2-1);slow+=.018f*(n-slow);fast+=.13f*(n-fast);float wave=.65f+.25f*Mathf.Sin(2*Mathf.PI*t/3)+.1f*Mathf.Sin(2*Mathf.PI*t/2);
 if(kind==0)data[i]=(fast*.65f+slow*.35f)*wave*.65f;
 else if(kind==1){float pulse=Mathf.Pow(Mathf.Max(0,Mathf.Sin(2*Mathf.PI*t*3)),6);float chirp=Mathf.Sin(2*Mathf.PI*(2900*t+12*Mathf.Sin(2*Mathf.PI*t*3)));data[i]=chirp*pulse*(.035f+.035f*Mathf.Sin(2*Mathf.PI*t/4))+fast*.035f;}
 else if(kind==2)data[i]=slow*wave*.85f;else if(kind==3)data[i]=(n-fast)*.11f+fast*.17f;else if(kind==5){float gate=Mathf.Pow(Mathf.Max(0,Mathf.Sin(2*Mathf.PI*t/4)),12);float call=Mathf.Sin(2*Mathf.PI*850*t+7*Mathf.Sin(2*Mathf.PI*2*t));data[i]=call*gate*.065f;}else data[i]=(Mathf.Sin(2*Mathf.PI*55*t)*.55f+Mathf.Sin(2*Mathf.PI*82.5f*t)*.22f)*(.6f+.4f*Mathf.Sin(2*Mathf.PI*t/6))*.12f;
 float edge=Mathf.Min(1,Mathf.Min(i,count-1-i)/441f);data[i]*=edge;}
 var clip=AudioClip.Create("RC130_"+kind,count,1,rate,false);clip.SetData(data,0);return clip;
 }
 void Update(){
 if(!river||!forest||!wind)return;
 if(!listener||!listener.gameObject.activeInHierarchy){var cam=Camera.main;if(cam)listener=cam.transform;else return;}
 if(Time.unscaledTime>=nextCheck){nextCheck=Time.unscaledTime+.5f;indoor=Physics.Raycast(listener.position,Vector3.up,4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);}
 bool signal=(phenomena&&phenomena.SignalActive)||StoryEvents1211.Active;
 float dt=Time.unscaledDeltaTime;drift+=Time.deltaTime*.12f;float gust=.65f+.35f*Mathf.PerlinNoise(drift,7.1f);float k=1-Mathf.Exp(-dt*1.8f);float quiet=signal ? .08f : 1f;float inside=indoor ? .35f : 1f;float pause=Time.timeScale<=0 ? .25f : 1f;quiet*=pause;
 river.volume=Mathf.Lerp(river.volume,.25f*inside*quiet,k);forest.volume=Mathf.Lerp(forest.volume,.19f*inside*quiet,k);wind.volume=Mathf.Lerp(wind.volume,.12f*inside*quiet*gust,k);
 float rain=weather?Mathf.Clamp01(weather.intensity):0;rainLayer.volume=Mathf.Lerp(rainLayer.volume,rain*.12f*(indoor ? .45f : 1f)*quiet,k);tension.volume=Mathf.Lerp(tension.volume,signal ? .16f*pause : 0,k);if(canopy){canopy.volume=Mathf.Lerp(canopy.volume,.22f*inside*quiet,k);canopy.pitch=Mathf.Lerp(canopy.pitch,.92f+.12f*Mathf.PerlinNoise(drift,3.2f),k);}foreach(var f in filters)if(f)f.cutoffFrequency=Mathf.Lerp(f.cutoffFrequency,indoor?900:18000,k);
 }
 void OnDestroy(){if(clips!=null)foreach(var c in clips)if(c)Destroy(c);}
}
}