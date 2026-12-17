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
 float seed; public float SignalStrength {get;private set;}
 bool running;
 Vector3 origin,baseScale;
 Color baseColor; Renderer signalRenderer; MaterialPropertyBlock signalBlock; Light spill;
 StoryExpansion19 expansion;
 readonly int[] thresholds={2,5,8,11,14};
 readonly float[] durations={22,26,30,24,32};
 readonly Vector3[] origins={new Vector3(-85,24,-32),new Vector3(35,19,30),new Vector3(-80,12,-32),new Vector3(105,13,22),new Vector3(-20,23,170)};
 readonly string[] thoughts={"Miguel: Aquilo não parece uma embarcação.","Miguel: Há uma luz entre as árvores.","Miguel: Preciso registrar o que estou vendo.","Miguel: O brilho voltou, longe das casas.","Miguel: Os relatos ainda não explicam tudo."};
 void Start(){expansion=FindFirstObjectByType<StoryExpansion19>();if(apparition){baseScale=apparition.localScale;apparition.gameObject.SetActive(false);}if(glow)baseColor=glow.color;if(apparition){signalRenderer=apparition.GetComponentInChildren<Renderer>(true);signalBlock=new MaterialPropertyBlock();var o=new GameObject("RC103 Green atmospheric spill");o.transform.SetParent(transform,false);spill=o.AddComponent<Light>();spill.type=LightType.Point;spill.color=new Color(.42f,1f,.58f);spill.range=22;spill.intensity=0;spill.shadows=LightShadows.None;}}
 void Capture(){intensities=new float[villageLights==null?0:villageLights.Length];for(int i=0;i<intensities.Length;i++)if(villageLights[i])intensities[i]=villageLights[i].intensity;speeds=new float[residents==null?0:residents.Length];for(int i=0;i<speeds.Length;i++)if(residents[i])speeds[i]=residents[i].speed;}
 void Update(){
 if(!investigation||!apparition||Time.timeScale<=0)return;
 if(!running){
 if(stage>=thresholds.Length)return;
 int progress=investigation.collected+(expansion?expansion.progress:0);
 if(progress<thresholds[stage])return;
 if(delay<0)delay=Random.Range(8f,18f);
 if(StoryEvents1211.Active||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||OptionalArchive68.IsOpen)return;var cam=InteractionFocus120.View();if(!cam)return;
 delay-=Time.deltaTime;if(delay>0)return;
 Capture();seed=Random.Range(0f,100f);running=true;elapsed=0;origin=origins[stage];apparition.position=origin;apparition.gameObject.SetActive(true);if(tone&&tone.clip)tone.Play();thoughtUntil=Time.time+5;
 }
 elapsed+=Time.deltaTime;float f=Mathf.Clamp01(elapsed/durations[stage]);float envelope=Mathf.Sin(f*Mathf.PI);
 float travel=stage==1||stage==3?8:18;
 float drift=Mathf.PerlinNoise(seed,elapsed*.24f)*2-1;float lift=Mathf.PerlinNoise(seed+17,elapsed*.38f)*2-1;float pulse=.78f+.22f*Mathf.PerlinNoise(seed+42,elapsed*.8f);SignalStrength=envelope*pulse;
 apparition.position=origin+new Vector3(Mathf.Sin(f*Mathf.PI)*travel+drift*3*envelope,Mathf.Sin(f*Mathf.PI*2)*2+lift*1.8f*envelope,f*(stage==4?-18:12));
 apparition.localScale=baseScale*(.45f+envelope*.8f)*Mathf.Lerp(.85f,1.15f,pulse);
 if(glow){glow.intensity=SignalStrength*9;glow.color=Color.Lerp(baseColor,new Color(.56f,1f,.66f),envelope);}if(spill){spill.transform.position=apparition.position;spill.intensity=SignalStrength*5;}if(signalRenderer){signalRenderer.GetPropertyBlock(signalBlock);signalBlock.SetColor("_BaseColor",new Color(.56f,1f,.66f));signalBlock.SetColor("_EmissionColor",new Color(.56f,1f,.66f)*(1+SignalStrength*4));signalRenderer.SetPropertyBlock(signalBlock);}
 for(int i=0;i<intensities.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i]*(1-SignalStrength*.55f);
 for(int i=0;i<speeds.Length;i++)if(residents[i])residents[i].speed=speeds[i]*(1-envelope);
 if(f>=1){Restore();stage++;running=false;delay=-1;}
 }
 void OnGUI(){if(!running||Time.timeScale<=0||Time.time>thoughtUntil||VillageDialogue10.Speaking)return;var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true,fontSize=Mathf.Clamp(Screen.height/42,14,24)};style.normal.textColor=new Color(.9f,.87f,.76f);GUI.Label(new Rect(20,Screen.height*.76f,Screen.width-40,60),thoughts[stage],style);}
 void Restore(){SignalStrength=0;if(spill)spill.intensity=0;if(signalRenderer)signalRenderer.SetPropertyBlock(null);if(apparition){apparition.localScale=baseScale;apparition.gameObject.SetActive(false);}if(glow){glow.intensity=0;glow.color=baseColor;}if(tone)tone.Stop();if(intensities!=null)for(int i=0;i<intensities.Length;i++)if(villageLights[i])villageLights[i].intensity=intensities[i];if(speeds!=null)for(int i=0;i<speeds.Length;i++)if(residents[i])residents[i].speed=speeds[i];}
 void OnDisable(){if(running){Restore();running=false;delay=-1;}}
}
}