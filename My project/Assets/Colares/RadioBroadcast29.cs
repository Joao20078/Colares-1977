using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class RadioBroadcast29 : MonoBehaviour {
 void OnEnable()=>Menu16.InvalidateSaveObjects();
 void OnDisable()=>Menu16.InvalidateSaveObjects();
 void OnDestroy()=>Menu16.InvalidateSaveObjects();
 public AudioClip[] broadcasts;
 public AudioClip staticNoise;
 AudioSource voice,noise;
 int station;
 bool powered; float interference; AudioLowPassFilter filter;
 void Awake(){
 voice=gameObject.AddComponent<AudioSource>();noise=gameObject.AddComponent<AudioSource>();
 foreach(var s in new[]{voice,noise}){s.playOnAwake=false;s.spatialBlend=1;s.dopplerLevel=0;s.minDistance=.8f;s.maxDistance=9;s.rolloffMode=AudioRolloffMode.Linear;}
 AmbientSound130.Route(voice,AmbientSound130.Bus.Ambiente);voice.loop=true;voice.volume=.65f;AmbientSound130.Route(noise,AmbientSound130.Bus.Fenomenos);noise.volume=.12f;noise.loop=true;noise.clip=staticNoise;
 filter=gameObject.AddComponent<AudioLowPassFilter>();filter.cutoffFrequency=3200;
 }
 internal int SavedStation=>powered?station+1:-station-1;
 internal void RestoreStation(int code){
  voice.Stop();noise.Stop();interference=0;
  station=Mathf.Clamp(Mathf.Abs(code)-1,0,Mathf.Max(0,(broadcasts?.Length??0)-1));
  powered=code>0;if(powered)Tune();
 }
 public void Toggle(){Campaign163.Request();powered=!powered;if(powered)Tune();else{voice.Stop();noise.Stop();}}
 public void Next(){if(!powered)return;Campaign163.Request();station++;Tune();interference=Mathf.Max(interference,.52f);}
 void Tune(){voice.Stop();if(broadcasts!=null&&broadcasts.Length>0){station%=broadcasts.Length;voice.clip=broadcasts[station];if(voice.clip)voice.Play();}if(noise.clip&&!noise.isPlaying)noise.Play();}
 void Update(){if(Time.timeScale<=0){voice.Pause();noise.Pause();return;}if(powered){voice.UnPause();noise.UnPause();float target=Mathf.Max(Phenomena12.Disturbance,StoryEvents1211.Active?.45f:0);interference=Mathf.MoveTowards(interference,target,Time.deltaTime*1.5f);voice.volume=.65f*(1-interference*.85f);noise.volume=Mathf.Lerp(.12f,.48f,interference);if(filter)filter.cutoffFrequency=Mathf.Lerp(3200,900,interference);}}
 public bool Powered=>powered;
 }
}