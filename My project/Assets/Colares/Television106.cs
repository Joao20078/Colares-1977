using UnityEngine;
using static Colares.Controls159;
using System.Collections.Generic;
namespace Colares {
public sealed class Television106:MonoBehaviour {
 sealed class Set {public Transform root;public Renderer screen;public Material original,display;public AudioSource audio;public bool on;}
 readonly List<Set> sets=new List<Set>();Texture2D noise;AudioClip hiss;float next;Set target;
 readonly Color32[] pixels=new Color32[64*48];
 readonly System.Random snow=new System.Random(153);
 internal void SaveSets(List<Campaign163.Item> items){
  foreach(var s in sets)if(s.on)items.Add(new Campaign163.Item{id=Menu16.WorldId("tv",s.root),state=1});
 }
 internal void RestoreSets(Dictionary<string,Campaign163.Item> saved){
  foreach(var s in sets)if(s.on!=saved.ContainsKey(Menu16.WorldId("tv",s.root)))Toggle(s);
 }
 public int Count=>sets.Count;
 public void Switch(int index){Toggle(sets[index]);}
 static void Toggle(Set s){
  Campaign163.Request();s.on=!s.on;s.screen.sharedMaterial=s.on?s.display:s.original;
  if(s.on)s.audio.Play();else s.audio.Stop();
 }
 void Sweep(float strength){
  float roll=Mathf.Repeat(Time.time*16,54)-3;
  float contrast=AmbientSound130.ReduceFlashes?.24f:1;
  for(int y=0;y<48;y++){
   float gain=(y%2==0?.76f:1)*(1-.74f*strength);
   float band=Mathf.Clamp01(1-Mathf.Abs(y-roll)/4)*strength*contrast;
   for(int x=0;x<64;x++){
    float edge=Mathf.Clamp01(1-.00031f*(x-32)*(x-32));
    float v=(85+snow.Next(-60,61)*contrast)*gain*edge;
    pixels[y*64+x]=new Color32((byte)(v+band*65),(byte)(v+band*145),(byte)(v+band*138),255);
   }
  }
  noise.SetPixels32(pixels);noise.Apply(false);
 }
 void Start(){noise=new Texture2D(64,48,TextureFormat.RGBA32,false);noise.filterMode=FilterMode.Point;var samples=new float[22050];var rng=new System.Random(1977);for(int i=0;i<samples.Length;i++)samples[i]=(float)(rng.NextDouble()*2-1)*.15f;hiss=AudioClip.Create("CRT static",samples.Length,1,22050,false);hiss.SetData(samples,0);
 foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None)){if(t.name!="Vintage CRT television")continue;var s=t.Find("Rounded screen");if(!s)continue;var r=s.GetComponent<Renderer>();if(!r||!r.sharedMaterial)continue;var shader=Shader.Find("Universal Render Pipeline/Unlit");if(!shader)continue;var m=new Material(shader);m.mainTexture=noise;m.color=new Color(.65f,.72f,.65f);var a=t.gameObject.AddComponent<AudioSource>();AmbientSound130.Route(a,AmbientSound130.Bus.Ambiente);a.clip=hiss;a.loop=true;a.spatialBlend=1;a.minDistance=.5f;a.maxDistance=6;a.rolloffMode=AudioRolloffMode.Linear;a.dopplerLevel=0;a.volume=.12f;a.playOnAwake=false;sets.Add(new Set{root=t,screen=r,original=r.sharedMaterial,display=m,audio=a});}}
 internal bool Aim(Camera cam){target=null;float best=2.8f;foreach(var s in sets){if(!s.root)continue;var d=s.screen.bounds.center-cam.transform.position;float dist=d.magnitude;if(dist>=best||Vector3.Dot(cam.transform.forward,d.normalized)<.94f)continue;if(Physics.Raycast(cam.transform.position,d.normalized,out RaycastHit hit,dist-.12f,~0,QueryTriggerInteraction.Ignore)&&!hit.transform.IsChildOf(s.root))continue;best=dist;target=s;}
return target!=null;}
 void Update(){bool blocked=Time.timeScale<=0||VillageDialogue10.Speaking||OptionalArchive68.IsOpen;foreach(var s in sets)if(s.audio){if(blocked&&s.audio.isPlaying)s.audio.Pause();else if(!blocked&&s.on&&!s.audio.isPlaying)s.audio.UnPause();}if(blocked)return;
 if(InteractionFocus120.Target()==this&&target!=null&&Tap(Cmd.Use)){Toggle(target);Arrival159.Done(Lesson.Use);}
 if(Time.time>=next){
  next=Time.time+.1f;bool any=false;
  float strength=Phenomena12.Disturbance;
  foreach(var s in sets)if(s.on){
   any=true;s.audio.pitch=1-.55f*strength;s.audio.volume=.12f+.25f*strength;
  }
  if(any)Sweep(strength);
 }
 }
 void OnGUI(){if(InteractionFocus120.Target()==this&&target!=null)RetroPrompt143.Draw(Label(Cmd.Use),target.on?Lex.Key("Television.4"):Lex.Key("Television.5"));}
 void OnDestroy(){foreach(var s in sets){if(s.screen)s.screen.sharedMaterial=s.original;if(s.audio)Destroy(s.audio);if(s.display)Destroy(s.display);}if(noise)Destroy(noise);if(hiss)Destroy(hiss);}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Television106>())new GameObject("RC106 Television interaction").AddComponent<Television106>();}
}
}