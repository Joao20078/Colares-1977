using UnityEngine;
namespace Colares {
public sealed class Phenomena12 : MonoBehaviour {
 public Investigation11 investigation;
 public Transform apparition;
 public Light glow;
 public AudioSource tone;
 public Light[] villageLights;
 public VillageResident10[] residents;
 public bool SignalActive=>running;
 float[] intensities,speeds;
 int stage;
 float elapsed,delay=-1,thoughtUntil;
 bool running;
 Vector3 origin,baseScale;
 Color baseColor;
 StoryExpansion19 expansion;
 readonly int[] thresholds={2,5,8,11,14};
 readonly float[] durations={22,26,30,24,32};
 readonly Vector3[] origins={new Vector3(-85,24,-32),new Vector3(35,19,30),new Vector3(-80,12,-32),new Vector3(105,13,22),new Vector3(-20,23,170)};
 readonly string[] thoughts={"Miguel: Aquilo não parece uma embarcação.","Miguel: Há uma luz entre as árvores.","Miguel: Preciso registrar o que estou vendo.","Miguel: O brilho voltou, longe das casas.","Miguel: Os relatos ainda não explicam tudo."};
 void Start(){expansion=FindFirstObjectByType<StoryExpansion19>();if(apparition){baseScale=apparition.localScale;apparition.gameObject.SetActive(false);}if(glow)baseColor=glow.color;}
 void Capture(){intensities=new float[villageLights==null?0:villageLights.Length];for(int i=0;i<intensities.Length;i++)if(villageLights[i])intensities[i]=villageLights[i].intensity;speeds=new float[residents==null?0:residents.Length];for(int i=0;i<speeds.Length;i++)if(residents[i])speeds[i]=residents[i].speed;}
 void Update(){
 if(!investigation||!apparition||Time.timeScale<=0)return;
 if(!running){
 if(stage>=thresholds.Length)return;
 int progress=investigation.collected+(expansion?expansion.progress:0);
 if(progress<thresholds[stage])return;
 if(delay<0)delay=Random.Range(8f,18f);
 if(VillageDialogue10.Speaking)return;
 delay-=Time.deltaTime;if(delay>0)return;
 Capture();running=true;elapsed=0;origin=origins[stage];apparition.position=origin;apparition.gameObject.SetActive(true);if(tone&&tone.clip)tone.Play();thoughtUntil=Time.time+5;
 }
 elapsed+=Time.deltaTime;float f=Mathf.Clamp01(elapsed/durations[stage]);float envelope=Mathf.Sin(f*Mathf.PI);
 float travel=stage==1||stage==3?8:18;
 apparition.position=origin+new Vector3(Mathf.Sin(f*Mathf.PI)*travel,Mathf.Sin(f*Mathf.PI*2)*2,f*(stage==4?-18:12));
 apparition.localScale=baseScale*(.45f+envelope*.8f);
 if(glow){glow.intensity=envelope*6;glow.color=Color.Lerp(baseColor,new Color(.6f,.85f,1),envelope);}
 for(int i=0;i<intensities.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i]*(1-envelope*.55f);
 for(int i=0;i<speeds.Length;i++)if(residents[i])residents[i].speed=speeds[i]*(1-envelope);
 if(f>=1){Restore();stage++;running=false;delay=-1;}
 }
 void OnGUI(){if(!running||Time.timeScale<=0||Time.time>thoughtUntil||VillageDialogue10.Speaking)return;var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true,fontSize=Mathf.Clamp(Screen.height/42,14,24)};style.normal.textColor=new Color(.9f,.87f,.76f);GUI.Label(new Rect(20,Screen.height*.76f,Screen.width-40,60),thoughts[stage],style);}
 void Restore(){if(apparition){apparition.localScale=baseScale;apparition.gameObject.SetActive(false);}if(glow){glow.intensity=0;glow.color=baseColor;}if(tone)tone.Stop();if(intensities!=null)for(int i=0;i<intensities.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i];if(speeds!=null)for(int i=0;i<speeds.Length;i++)if(residents[i])residents[i].speed=speeds[i];}
 void OnDisable(){if(running){Restore();running=false;delay=-1;}}
}
}