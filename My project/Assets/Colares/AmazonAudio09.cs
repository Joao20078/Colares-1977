using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class AmazonAudio09 : MonoBehaviour {
 public AudioClip forest,river,rain,step,thunder,signal;
 public float master=.65f;
 AudioSource ambience,water,weather,feet,eventSource;
 Transform player;
 CharacterController controller;
 float stride,nextEvent=28;
 Vector3 previous;
 System.Random rng=new System.Random(197709);
 AudioSource Source(string name,AudioClip clip,bool loop,float spatial,Vector3 pos){
  var o=new GameObject(name);o.transform.SetParent(transform,false);o.transform.position=pos;
  var s=o.AddComponent<AudioSource>();s.clip=clip;s.loop=loop;s.spatialBlend=spatial;s.playOnAwake=false;s.minDistance=4;s.maxDistance=65;s.rolloffMode=AudioRolloffMode.Linear;
  if(loop&&clip!=null)s.Play();return s;
 }
 void Start(){
  var cam=Camera.main;if(cam!=null){controller=cam.GetComponentInParent<CharacterController>();player=controller!=null?controller.transform:cam.transform;previous=player.position;}
  ambience=Source("Forest ambience",forest,true,0,Vector3.zero);
  water=Source("River ambience",river,true,1,new Vector3(-55,0,-32));water.minDistance=12;water.maxDistance=85;
  weather=Source("Rain ambience",rain,true,0,Vector3.zero);
  feet=Source("Footsteps",step,false,0,Vector3.zero);
  eventSource=Source("Distant events",null,false,1,Vector3.zero);eventSource.maxDistance=100;
 }
 void Update(){
  var k=Keyboard.current;if(k!=null){if(k.minusKey.wasPressedThisFrame)master=Mathf.Max(0,master-.1f);if(k.equalsKey.wasPressedThisFrame)master=Mathf.Min(1,master+.1f);}
  ambience.volume=master*.45f;water.volume=master*.55f;
  float wet=Mathf.InverseLerp(45,22,RenderSettings.fogStartDistance);weather.volume=master*wet*.5f;
  if(player==null)return;
  Vector3 delta=player.position-previous;previous=player.position;delta.y=0;
  if(controller!=null&&controller.isGrounded&&delta.magnitude<2){
   stride+=delta.magnitude;if(stride>.85f){stride=0;feet.pitch=.85f+(float)rng.NextDouble()*.3f;if(step!=null)feet.PlayOneShot(step,master*.45f);}
  }
  nextEvent-=Time.deltaTime;
  if(nextEvent<=0){nextEvent=35+(float)rng.NextDouble()*55;float a=(float)rng.NextDouble()*Mathf.PI*2;eventSource.transform.position=player.position+new Vector3(Mathf.Cos(a)*28,5,Mathf.Sin(a)*28);var clip=wet>.6f?thunder:signal;if(clip!=null)eventSource.PlayOneShot(clip,master*.65f);}
 }
}
}
