using UnityEngine;
namespace Colares {
[DisallowMultipleComponent]
public sealed class CinematicAtmosphere133 : MonoBehaviour {
 public static bool Visible {get;private set;}
 Light glow; MeshRenderer orb; Material orbMaterial; Investigation11 investigation; StoryExpansion19 expansion; Transform player; Phenomena12 phenomena; float nextEvent,started; int stage; bool active; Vector3 anchor;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<CinematicAtmosphere133>())new GameObject("RC133 Cinematic Atmosphere").AddComponent<CinematicAtmosphere133>();}
 void Start(){var p=FindFirstObjectByType<FoundationPlayer>();if(p)player=p.transform;phenomena=FindFirstObjectByType<Phenomena12>();var g=new GameObject("Distant atmospheric glow");g.transform.SetParent(transform);glow=g.AddComponent<Light>();glow.type=LightType.Point;glow.color=new Color(.48f,.68f,.75f);glow.range=19;glow.shadows=LightShadows.None;glow.intensity=0;investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();var shader=Shader.Find("Universal Render Pipeline/Unlit");if(shader){var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);o.name="Distant fictional light";o.transform.SetParent(g.transform,false);o.transform.localScale=Vector3.one*.42f;Destroy(o.GetComponent<Collider>());orb=o.GetComponent<MeshRenderer>();orbMaterial=new Material(shader);orbMaterial.SetColor("_BaseColor",new Color(.55f,.8f,.85f));orb.sharedMaterial=orbMaterial;orb.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;orb.enabled=false;}nextEvent=Time.time+55;}
 void Update(){
 if(!player||!glow||Time.timeScale==0)return;
 bool blocked=InteractionFocus120.Blocked()||(phenomena&&phenomena.SignalActive)||StoryEvents1211.Active||VillageDialogue10.Speaking!=null;
 if(blocked){if(active){active=false;Visible=false;glow.intensity=0;if(orb)orb.enabled=false;nextEvent=Time.time+45;}return;}
 if(active){float t=Time.time-started;float duration=stage==0?9:14;float u=Mathf.Clamp01(t/duration);glow.transform.position=anchor+new Vector3(Mathf.Sin(u*Mathf.PI)*4,Mathf.Sin(u*Mathf.PI)*2,0);glow.intensity=Mathf.Sin(u*Mathf.PI)*(stage==0?1.8f:3.2f)*(.85f+.15f*Mathf.Sin(t*2.1f));if(orb){orb.enabled=u>.08f&&u<.92f;orb.transform.localScale=Vector3.one*(.18f+.36f*Mathf.Sin(u*Mathf.PI));}if(u>=1){active=false;Visible=false;glow.intensity=0;if(orb)orb.enabled=false;nextEvent=Time.time+Random.Range(65,110);}return;}
 if(Time.time<nextEvent||Time.time<Phenomena12.RestUntil)return;
 int progress=(investigation?investigation.collected:0)+(expansion?expansion.progress:0);
 if(progress<2||Physics.Raycast(player.position+Vector3.up*.5f,Vector3.up,4,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){nextEvent=Time.time+20;return;}
 stage=progress>=6?1:0;anchor=player.position.x<-15?new Vector3(-72,5,player.position.z+12):new Vector3(Mathf.Min(140,player.position.x+46),8,player.position.z+28);
 if(Vector3.Distance(player.position,anchor)>100){nextEvent=Time.time+20;return;}
 started=Time.time;active=true;Visible=true;Phenomena12.Rest(34);
 }
 void OnDestroy(){if(orbMaterial)Destroy(orbMaterial);}
 void OnDisable(){if(glow)glow.intensity=0;if(orb)orb.enabled=false;active=false;Visible=false;}
}
}