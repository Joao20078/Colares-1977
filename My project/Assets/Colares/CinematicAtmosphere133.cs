using UnityEngine;
namespace Colares {
[DisallowMultipleComponent]
public sealed class CinematicAtmosphere133 : MonoBehaviour {
 public static bool Visible {get;private set;}
 Light glow; MeshRenderer orb; Material orbMaterial; Investigation11 investigation; StoryExpansion19 expansion; Transform player; Phenomena12 phenomena; float nextEvent,started; int stage; bool active; Vector3 anchor;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<CinematicAtmosphere133>())new GameObject("RC133 Cinematic Atmosphere").AddComponent<CinematicAtmosphere133>();}
 void Start(){
 var village=GameObject.Find("Village homes");
 if(village)foreach(Transform house in village.transform)if(house.Find("Window glass"))homes.Add(house);
 var p=FindFirstObjectByType<FoundationPlayer>();if(p)player=p.transform;phenomena=FindFirstObjectByType<Phenomena12>();var g=new GameObject("Distant atmospheric glow");g.transform.SetParent(transform);glow=g.AddComponent<Light>();glow.type=LightType.Point;glow.color=new Color(.48f,.68f,.75f);glow.range=19;glow.shadows=LightShadows.None;glow.intensity=0;investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();var shader=Resources.Load<Shader>("ColaresHalo");if(shader){var o=GameObject.CreatePrimitive(PrimitiveType.Quad);o.name="Distant fictional light";o.transform.SetParent(g.transform,false);o.transform.localScale=Vector3.one*.42f;o.GetComponent<Collider>().enabled=false;Destroy(o.GetComponent<Collider>());orb=o.GetComponent<MeshRenderer>();orbMaterial=new Material(shader);orbMaterial.SetColor("_BaseColor",new Color(.55f,.8f,.85f));orb.sharedMaterial=orbMaterial;orb.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;orb.enabled=false;}nextEvent=Time.time+55;}
 public static float Strength {get;private set;}
 public static Vector3 Position {get;private set;}
 Vector3 across;
 bool window;
 float nextWindow;
 // Project a point just off the mullion along the player's actual sightline.
 bool WindowView(Camera cam){
  if(!cam)return false;
  foreach(var home in homes){
   if(!home)continue;
   var eye=home.InverseTransformPoint(cam.transform.position);
   if(Mathf.Abs(eye.x)>3.32f||eye.z>2.9f||eye.z< -2.72f||eye.y<1.4f||eye.y>3.25f)continue;
   Vector3 pane=new Vector3(eye.x<0?-1.88f:1.88f,2.31f,-2.95f);
   Vector3 ray=pane-eye;
   if(Vector3.Dot(home.TransformDirection(ray.normalized),cam.transform.forward)<.88f)continue;
   var end=pane+ray*(4.2f/-ray.z);
   if(end.y<1.2f||end.y>3.4f||Mathf.Abs(end.x)>6)continue;
   anchor=home.TransformPoint(end);across=home.right*1.45f;
   return true;
  }
  return false;
 }
 readonly System.Collections.Generic.List<Transform> homes=new();
 internal void ResetForLoad(){
  EndReel();RiverPass(1);
  if(glow)Finish();
  window=false;nextEvent=Time.time+55;nextWindow=Time.time+6;
 }
 void Finish(){
  Strength=0;active=false;Visible=false;glow.intensity=0;if(orb)orb.enabled=false;
  nextEvent=Time.time+Random.Range(78,125);nextWindow=Time.time+(window?125:35);
 }
 void Animate(float t){
   float u=Mathf.Clamp01(t/(window?8:stage==0?10:15));
   float envelope=Mathf.Sin(u*Mathf.PI);
   Strength=Mathf.Max(0,envelope)*(window?1:.74f);
   Position=anchor+across*(Mathf.SmoothStep(-1,1,u))+Vector3.up*(window?.19f:1.05f)*Mathf.Sin(u*6.28f);
   glow.transform.position=Position;
   glow.intensity=Strength*(AmbientSound130.ReduceFlashes?.75f:window?4:3.2f);
   if(orb){orb.enabled=u>.01f&&u<.99f;orb.transform.localScale=Vector3.one*envelope*(window?.54f:1.18f);}
   if(u>=1){
    if(window&&phenomena&&!Menu16.FreeExploration)phenomena.RecordWindow();
    Finish();
   }
 }
 bool inReel;
 internal void ReelLight(Vector3 at,float amount,bool orbVisible,bool water){
  if(!glow||crossing)return;
  if(active)Finish();
  inReel=true;
  Visible=amount>.05f;
  Position=at;Strength=amount*.78f;
  float level=amount*(AmbientSound130.ReduceFlashes?.27f:1);
  glow.transform.position=at;glow.color=new(.47f,.82f,.94f);
  glow.range=water?16:8;glow.intensity=level*(water?5:3.5f);
  if(orb){
   orb.enabled=orbVisible&&level>.012f;
   orb.transform.localScale=Vector3.one*level*(water?.92f:.42f);
  }
  if(water){
   Shader.SetGlobalVector("_ColaresGlimmer",new(at.x,at.y,at.z,level));
   if(orbVisible){
    Shader.SetGlobalVector("_NightShaft",new Vector4(at.x,-.19f,at.z,level*.89f));
    Shader.SetGlobalVector("_NightSpread",new Vector4(3.6f,at.y+.19f,0,0));
    Shader.SetGlobalVector("_ColaresWake",new Vector4(at.x,at.z,Time.time*3.1f,level));
   }
  }
 }
 internal void Countercurrent(Vector3 at,float strength){
  if(!inReel)return;
  float amount=strength*(AmbientSound130.ReduceFlashes?.22f:.91f);
  Shader.SetGlobalVector("_NightShaft",new Vector4(at.x,at.y,at.z,amount));
  Shader.SetGlobalVector("_Batel",new Vector4(at.x,at.z,.16f+strength*2,amount));
 }
 internal void Afterglow(Vector3 at,float t){
  inReel=true;
  float opacity=Mathf.SmoothStep(0,1,t*4)*Mathf.SmoothStep(0,1,(1-t)*3);
  float level=opacity*(AmbientSound130.ReduceFlashes?.22f:.9f);
  Strength=level*.54f;Position=at;Visible=level>.02f;
  Shader.SetGlobalVector("_Batel",new Vector4(at.x,at.z,.16f+t*2,level));
 }
 internal void EndReel(){
  if(!inReel)return;
  inReel=false;Strength=0;Visible=false;
  Shader.SetGlobalVector("_NightShaft",Vector4.zero);
  Shader.SetGlobalVector("_NightSpread",Vector4.zero);
  Shader.SetGlobalVector("_ColaresWake",Vector4.zero);
  Shader.SetGlobalVector("_Batel",Vector4.zero);
  if(glow){glow.intensity=0;glow.range=19;}
  if(orb)orb.enabled=false;
  Shader.SetGlobalVector("_ColaresGlimmer",Vector4.zero);
 }
 bool crossing;
 public void RiverPass(float progress){
  if(progress<.28f||progress>=.76f){
   if(crossing){
    crossing=false;Finish();Shader.SetGlobalVector("_ColaresGlimmer",Vector4.zero);
   }
   return;
  }
  float u=(progress-.28f)/.48f;
  crossing=true;Visible=true;
  Strength=Mathf.SmoothStep(0,1,Mathf.Clamp01(4*Mathf.Min(u,1-u)));
  Position=new Vector3(-99+26*u,2.8f+2*Mathf.Sin(u*Mathf.PI),-27+7*u);
  glow.transform.position=Position;glow.color=new Color(.5f,.88f,1);
  glow.intensity=Strength*(AmbientSound130.ReduceFlashes?1:4);
  if(orb){
   orb.enabled=true;
   orb.transform.localScale=Vector3.one*Strength*(.84f+.2f*Mathf.Sin(u*6.28f));
  }
  Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(Position.x,Position.y,Position.z,Strength*(AmbientSound130.ReduceFlashes?.35f:1)));
 }
 void Update(){
  if(crossing||inReel)return;
  if(!player||!glow||Time.timeScale==0)return;
  if(!InteractionFocus120.View()||InteractionFocus120.Blocked(active)||AnomalyDirector.Active||(phenomena&&phenomena.SignalActive)||StoryEvents1211.Active||StoryEvents1211.InField||VillageDialogue10.Speaking){
   if(active)Finish();
   return;
  }
  if(active){
   Animate(Time.time-started);
   return;
  }
  if(Time.time<Phenomena12.RestUntil||Time.time<nextWindow)return;
  nextWindow=Time.time+.65f;
  int progress=(investigation?investigation.collected:0)+(expansion?expansion.progress:0);
  bool eligible=Menu16.FreeExploration||progress>=3&&progress<16&&(!investigation||!investigation.LeavingRoom);
  if(!eligible)return;
  window=(Menu16.FreeExploration||(Campaign163.GetInt(Phenomena12.SeenKey,0)&32)==0)&&WindowView(InteractionFocus120.View());
  if(!window){
   if(Time.time<nextEvent||Physics.Raycast(player.position+Vector3.up*.5f,Vector3.up,4,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return;
   stage=progress>=6?1:0;
   bool river=player.position.x< -15;
   anchor=river?new Vector3(-72,4,player.position.z+12):new Vector3(Mathf.Min(140,player.position.x+38),stage==0?3:5,player.position.z+21);
   across=river?Vector3.forward*8:Vector3.right*5;
   if(Vector3.Distance(player.position,anchor)>100){nextEvent=Time.time+20;return;}
  }
  glow.color=window?new Color(.41f,.76f,1):new Color(.48f,.88f,.68f);
  AmbientSound130.Play(AmbientSound130.Cue.Signal,AmbientSound130.Bus.Fenomenos,
    window?anchor:Vector3.Lerp(player.position,anchor,.4f),window?.32f:.48f,true);
  started=Time.time;active=true;Visible=true;Phenomena12.Rest(38);
 }
 void OnDestroy(){if(orbMaterial)Destroy(orbMaterial);}
 void OnDisable(){EndReel();RiverPass(1);Strength=0;if(glow)glow.intensity=0;if(orb)orb.enabled=false;active=false;Visible=false;}
}
}