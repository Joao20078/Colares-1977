using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
namespace Colares {
public sealed class Television106:MonoBehaviour {
 sealed class Set {public Transform root;public Renderer screen;public Material original,display;public AudioSource audio;public bool on;}
 readonly List<Set> sets=new List<Set>();Camera cam;Texture2D noise;AudioClip hiss;float next;Set target;
 void Start(){noise=new Texture2D(64,48,TextureFormat.RGBA32,false);noise.filterMode=FilterMode.Point;var samples=new float[22050];var rng=new System.Random(1977);for(int i=0;i<samples.Length;i++)samples[i]=(float)(rng.NextDouble()*2-1)*.15f;hiss=AudioClip.Create("CRT static",samples.Length,1,22050,false);hiss.SetData(samples,0);
 foreach(var t in FindObjectsByType<Transform>(FindObjectsSortMode.None)){if(t.name!="Vintage CRT television")continue;var s=t.Find("Rounded screen");if(!s)continue;var r=s.GetComponent<Renderer>();if(!r||!r.sharedMaterial)continue;var shader=Shader.Find("Universal Render Pipeline/Unlit");if(!shader)continue;var m=new Material(shader);m.mainTexture=noise;m.color=new Color(.65f,.72f,.65f);var a=t.gameObject.AddComponent<AudioSource>();AmbientSound130.Route(a,AmbientSound130.Bus.Ambiente);a.clip=hiss;a.loop=true;a.spatialBlend=1;a.minDistance=.5f;a.maxDistance=6;a.volume=.12f;a.playOnAwake=false;sets.Add(new Set{root=t,screen=r,original=r.sharedMaterial,display=m,audio=a});}}
 void Update(){target=null;bool blocked=Time.timeScale<=0||VillageDialogue10.Speaking||OptionalArchive68.IsOpen;foreach(var s in sets)if(s.audio){if(blocked&&s.audio.isPlaying)s.audio.Pause();else if(!blocked&&s.on&&!s.audio.isPlaying)s.audio.UnPause();}if(blocked)return;cam=Camera.main;if(!cam)return;
 float best=2.8f;foreach(var s in sets){if(!s.root)continue;var d=s.screen.bounds.center-cam.transform.position;float dist=d.magnitude;if(dist>=best||Vector3.Dot(cam.transform.forward,d.normalized)<.94f)continue;if(Physics.Raycast(cam.transform.position,d.normalized,out RaycastHit hit,dist-.12f,~0,QueryTriggerInteraction.Ignore)&&!hit.transform.IsChildOf(s.root))continue;best=dist;target=s;}
 var k=Keyboard.current;if(target!=null&&k!=null&&k.yKey.wasPressedThisFrame){target.on=!target.on;target.screen.sharedMaterial=target.on?target.display:target.original;if(target.on)target.audio.Play();else target.audio.Stop();}
 if(Time.time>=next){next=Time.time+.1f;bool any=false;foreach(var s in sets)any|=s.on;if(any){var pixels=new Color32[64*48];for(int i=0;i<pixels.Length;i++){byte b=(byte)Random.Range(25,175);pixels[i]=new Color32(b,b,b,255);}noise.SetPixels32(pixels);noise.Apply(false);}}}
 void OnGUI(){if(target==null||Time.timeScale<=0)return;GUI.Label(new Rect(Screen.width*.5f-110,Screen.height*.58f,240,30),target.on?"Y: Desligar televisão":"Y: Ligar televisão");}
 void OnDestroy(){foreach(var s in sets){if(s.screen)s.screen.sharedMaterial=s.original;if(s.audio)Destroy(s.audio);if(s.display)Destroy(s.display);}if(noise)Destroy(noise);if(hiss)Destroy(hiss);}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Television106>())new GameObject("RC106 Television interaction").AddComponent<Television106>();}
}
}