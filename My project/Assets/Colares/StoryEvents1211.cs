using UnityEngine;
namespace Colares {
public sealed class StoryEvents1211:MonoBehaviour {
 public static bool Active {get;private set;}
 // The last disturbance approaches in depth. It never turns off Miguel's flashlight.
 static Vector3 origin;
 static float age;
 internal static float Stillness {get;private set;}
 internal static bool Vigil {get;private set;}
 internal static Vector3 Attention=>origin+Vector3.up*2.1f+Vector3.forward*(19-5*age);
 internal static float Flame(Vector3 p){
  if(!Vigil)return 1;
  float radius=Vector3.Distance(origin,p);
  float t=age-2.47f*(1-Mathf.Clamp01(radius/35));
  float dip=Mathf.SmoothStep(0,1,t/.67f)*Mathf.SmoothStep(0,1,(3.44f-t)/1.36f);
  return 1-(AmbientSound130.ReduceFlashes?.23f:.946f)*dip*(1-Mathf.InverseLerp(34,47,radius));
 }
 void Pulse(float before){
  age=elapsed;
  Stillness=Mathf.SmoothStep(0,1,age/1.73f)*Mathf.SmoothStep(0,1,(5.98f-age)/1.08f);
  Shader.SetGlobalVector("_ColaresVigil",new Vector4(origin.x,origin.z,age,AmbientSound130.ReduceFlashes?.23f:.946f));
  if(before<1.34f&&age>=1.34f)AmbientSound130.Play(AmbientSound130.Cue.Wick,AmbientSound130.Bus.Fenomenos,origin+Vector3.right*5,.42f,true);
  if(before<3.48f&&age>=3.48f)AmbientSound130.Play(AmbientSound130.Cue.Wood,AmbientSound130.Bus.Fenomenos,origin-player.transform.forward*2.3f,.38f,true,.72f);
 }
 const string Key="Colares.StoryEvents1211";
 readonly int[] thresholds={3,7,9,13};
 readonly string[] lines={"Miguel: A iluminação oscilou. Preciso anotar o horário.","Miguel: Uma interferência breve. Será que os moradores também ouviram?","Miguel: O silêncio voltou. Vou continuar examinando os registros.","Miguel: Outra oscilação. Ainda não tenho uma explicação."};
 Investigation11 main;StoryExpansion19 extra;Phenomena12 phenomena;Cinematic15 cinematic;FoundationPlayer player;
 Light lamp;float baseline,elapsed,wait=5;int stage=-1,mask;AudioSource source;AudioClip clip;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){Active=false;if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<StoryEvents1211>())new GameObject("RC1211 Story events").AddComponent<StoryEvents1211>();}
 void Start(){main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();phenomena=FindFirstObjectByType<Phenomena12>();cinematic=FindFirstObjectByType<Cinematic15>();player=FindFirstObjectByType<FoundationPlayer>();mask=PlayerPrefs.GetInt(Key,0);source=gameObject.AddComponent<AudioSource>();AmbientSound130.Route(source,AmbientSound130.Bus.Fenomenos);source.playOnAwake=false;source.volume=.12f;source.spatialBlend=0;var samples=new float[22050*2];var rng=new System.Random(1977);for(int i=0;i<samples.Length;i++){float t=i/22050f;samples[i]=((float)rng.NextDouble()*2-1)*Mathf.Sin(t*Mathf.PI/2)*(.2f+.15f*Mathf.Sin(t*37));}clip=AudioClip.Create("Brief interference",samples.Length,1,22050,false);clip.SetData(samples,0);}
 bool Busy()=>Time.timeScale<=0||!InteractionFocus120.View()||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||(cinematic&&cinematic.Playing)||(phenomena&&phenomena.SignalActive);
 void Update(){if(!main||!player)return;if(main.Length>0&&main.Total>=main.Length){if(Active)Finish(false);return;}if(Busy()){if(Active)Finish(false);return;}if(Active){float old=elapsed;elapsed+=Time.deltaTime;if(Vigil)Pulse(old);if(lamp)lamp.intensity=baseline*Mathf.Lerp(AmbientSound130.ReduceFlashes?.86f:.35f,1,Mathf.PerlinNoise(elapsed*7,stage));if(elapsed>=6)Finish(true);return;}if(Time.time<Phenomena12.RestUntil||CinematicAtmosphere133.Visible)return;int progress=main.collected+(extra?extra.progress:0);int candidate=-1;for(int i=0;i<thresholds.Length;i++)if(progress>=thresholds[i]&&(mask&(1<<i))==0){candidate=i;break;}if(candidate<0)return;wait-=Time.deltaTime;if(wait>0)return;Begin(candidate);
 }
 void Begin(int candidate){
 stage=candidate;elapsed=0;Active=true;
 if(stage==3){
  origin=player.transform.position;
  Vigil=true;Pulse(0);
 }
 if(stage==0){float best=15;foreach(var l in FindObjectsByType<Light>(FindObjectsSortMode.None)){if(l.type!=LightType.Point||!l.enabled||l.intensity<=0||l.transform.IsChildOf(player.transform))continue;float d=Vector3.Distance(l.transform.position,player.transform.position);if(d<best){best=d;lamp=l;}}if(lamp)baseline=lamp.intensity;}if(stage==1)source.PlayOneShot(clip);
 if(stage==2)AmbientSound130.Play(AmbientSound130.Cue.Splash,AmbientSound130.Bus.Ambiente,player.transform.position+Vector3.left*7,.37f,true);
 if(stage==3)AmbientSound130.Play(AmbientSound130.Cue.Grass,AmbientSound130.Bus.Natureza,player.transform.position+player.transform.right*5,.34f,true);
 }
 public void ResetStory(){Finish(false);mask=0;wait=5;}
 void Finish(bool complete){
  if(Vigil){Vigil=false;Stillness=0;Shader.SetGlobalVector("_ColaresVigil",Vector4.zero);}
  if(lamp)lamp.intensity=baseline;lamp=null;if(source){source.Stop();source.volume=.12f;}if(complete&&stage>=0){Phenomena12.Rest(18);mask|=1<<stage;PlayerPrefs.SetInt(Key,mask);PlayerPrefs.Save();}Active=false;stage=-1;wait=12;}
 void OnDisable(){Finish(false);}
 void OnDestroy(){if(clip)Destroy(clip);}
 string Observation(){
  int heard=PlayerPrefs.GetInt("Colares.Interviews1201",0);
  if(stage==0&&main.Has(1))return "Miguel: O pescador marcou a hora em que o motor parou. E agora a luz da vila falha.";
  if(stage==1&&main.Has(2))return (heard&4)!=0?"Miguel: O mesmo chiado que Raimundo descreveu. Preciso conferir a hora na venda.":"Miguel: O chiado voltou. Vou perguntar a Raimundo se ele reconhece esse som.";
  if(stage==2&&main.Has(6))return "Miguel: No trapiche, cada um apontou para um lado. Agora só ouço a água.";
  if(stage==3)return "Até os bichos calaram. A última pancada veio de trás de mim.";
  return lines[stage];
 }
 void OnGUI(){
  if(!Active||stage<0||Busy()||Vigil&&elapsed<3.57f)return;
  var style=RetroPrompt143.Style(Controls159.TextPt(Mathf.Clamp(Screen.height/42,15,22)),new Color(.97f,.9f,.75f));
  style.alignment=TextAnchor.MiddleCenter;
  string line=Observation();
  float w=Mathf.Min(Screen.width*.88f,style.CalcSize(new GUIContent(line)).x+36);
  float h=style.CalcHeight(new GUIContent(line),w-26)+15;
  var rect=new Rect((Screen.width-w)/2,Screen.height*.826f-h,w,h);
  RetroPrompt143.Ink(rect,new(.027f,.055f,.047f,.9f));
  GUI.Label(new Rect(rect.x+13,rect.y,w-26,h),line,style);
 }
}
}
