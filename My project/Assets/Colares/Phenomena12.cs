using UnityEngine;
namespace Colares {
public sealed class Phenomena12 : MonoBehaviour {
 public Investigation11 investigation;
 public Transform apparition;
 public Light glow;
 public AudioSource tone;
 public Light[] villageLights;
 public VillageResident10[] residents;
 float[] intensities,speeds;
 int stage;
 float elapsed;
 bool running;
 Vector3 origin;
 void Start(){
 intensities=new float[villageLights.Length];for(int i=0;i<intensities.Length;i++)if(villageLights[i])intensities[i]=villageLights[i].intensity;
 speeds=new float[residents.Length];for(int i=0;i<speeds.Length;i++)if(residents[i])speeds[i]=residents[i].speed;
 apparition.gameObject.SetActive(false);
 }
 void Update(){
 if(!investigation||!apparition)return;
 if(!running&&stage<3&&investigation.collected>=2+stage*3){
 running=true;elapsed=0;origin=stage==0?new Vector3(-85,24,-32):stage==1?new Vector3(35,19,30):new Vector3(-80,12,-32);
 apparition.position=origin;apparition.gameObject.SetActive(true);if(tone&&tone.clip)tone.Play();
 }
 if(!running)return;
 elapsed+=Time.deltaTime;
 float f=Mathf.Clamp01(elapsed/18);
 apparition.position=origin+new Vector3(Mathf.Sin(f*Mathf.PI)*14,Mathf.Sin(f*Mathf.PI*2)*2,f*12);
 float envelope=Mathf.Sin(f*Mathf.PI);
 if(glow)glow.intensity=envelope*6;
 for(int i=0;i<villageLights.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i]*(1-envelope*.65f);
 for(int i=0;i<residents.Length;i++)if(residents[i])residents[i].speed=0;
 if(f>=1){Restore();stage++;running=false;}
 }
 void Restore(){
 if(apparition)apparition.gameObject.SetActive(false);
 if(tone)tone.Stop();
 if(intensities!=null)for(int i=0;i<intensities.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i];
 if(speeds!=null)for(int i=0;i<speeds.Length;i++)if(residents[i])residents[i].speed=speeds[i];
 }
 void OnDisable(){if(running)Restore();}
}
}
