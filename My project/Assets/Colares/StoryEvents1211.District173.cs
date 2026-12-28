
using UnityEngine;
using Cue=Colares.AmbientSound130.Cue;
namespace Colares {
public sealed partial class StoryEvents1211 {
 // Flock, shutters, crossing. One opportunity per district per campaign, no
 // spawning inside a house. Never compete with a staged event or a reading.
 Mesh wings;
 Material feathers;
 MeshRenderer flock;
 readonly Vector3[] birds=new Vector3[9*7];
 Vector3 forward,side;
 // Reuse the unlit flock material. A closed, uneven contour seen edge-on
 // can read as three lengths of wet cloth or a coat hanging in an opening.
 Mesh outlineMesh;
 MeshRenderer outline;
 Light aperture;
 Transform shutter;
 // The district sequence and the optional director never run together.
 internal static void Veil(Vector3 at,float time,float size){
  if(!field||InField)return;
  if(size>0)field.Shade(at,time,size);
  else if(field.outline)field.outline.enabled=false;
 }
 // Project the same mesh along the floorboards, not a second standing figure.
 internal static void SillShadow(Vector3 at,Vector3 intoRoom,float sweep,float length){
  Veil(at,0,length>0?1:0);
  if(!field||InField||!field.outline||length<=0)return;
  var t=field.outline.transform;
  t.rotation=Quaternion.LookRotation(Vector3.up,Quaternion.AngleAxis(sweep,Vector3.up)*intoRoom);
  t.localScale=new Vector3(1.26f,length,.026f);
 }
 void Shade(Vector3 at,float time,float size){
  if(!outline){
   if(!PrepareFlock())return;
   var o=new GameObject("Pano no vão");
   o.transform.SetParent(transform,false);
   outline=o.AddComponent<MeshRenderer>();
   outline.sharedMaterial=feathers;
   outline.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   outline.receiveShadows=false;
   var v=new System.Collections.Generic.List<Vector3>();
   var tri=new System.Collections.Generic.List<int>();
   void Band(float y,float x,float width,float depth){
    int first=v.Count;
    for(int n=0;n<8;n++){
     float a=n*Mathf.PI*.25f;
     v.Add(new Vector3(x+width*Mathf.Sin(a),y+(y==0?.092f*(n%3):0),depth*Mathf.Cos(a)));
     if(first==0)continue;
     int j=first+n,k=first+(n+1)%8;
     tri.Add(j-8);tri.Add(k-8);tri.Add(j);tri.Add(k);tri.Add(j);tri.Add(k-8);
    }
   }
   Band(0,0,.27f,.15f);Band(.46f,.018f,.16f,.112f);Band(.9f,-.03f,.208f,.108f);
   Band(1.24f,-.02f,.237f,.126f);Band(1.36f,-.036f,.078f,.08f);
   Band(1.5f,-.067f,.112f,.116f);Band(1.618f,-.087f,.095f,.101f);Band(1.668f,-.091f,0,0);
   outlineMesh=new Mesh{name="Contorno dobrado"};
   outlineMesh.SetVertices(v);outlineMesh.SetTriangles(tri,0);outlineMesh.RecalculateBounds();
   o.AddComponent<MeshFilter>().sharedMesh=outlineMesh;
  }
  outline.enabled=true;
  // Present the broad fold across a lit doorway instead of the thin edge.
  var camera=InteractionFocus120.View();
  var angle=21*Mathf.Sin(time*1.61f);
  if(camera){
   var toEye=camera.transform.position-at;
   angle+=Mathf.Atan2(toEye.x,toEye.z)*Mathf.Rad2Deg;
  }
  var fleeing=AnomalyDirector.Current==54;
  outline.transform.SetPositionAndRotation(at,Quaternion.Euler(fleeing?12:0,angle,2.8f*Mathf.Sin(time*2)+(fleeing?8:0)));
  outline.transform.localScale=Vector3.one*size;
 }
 void FindShutter(Vector3 p){
  shutter=null;
  var street=GameObject.Find("RC18 World Expansion");
  if(!street)return;
  float best=26*26;
  foreach(Transform home in street.transform){
   if(!home.name.StartsWith("Residencia norte ")||!home.Find("Floor"))continue;
   Vector3 face=home.TransformPoint(new Vector3(1.66f,1.55f,-3.98f));
   float distance=(face-p).sqrMagnitude;
   if(distance<25||distance>=best||Vector3.Dot(p-face,home.forward)>0)continue;
   bool occupied=false;
   foreach(var person in VillageResident10.ActiveResidents)
    if(person&&(person.transform.position-home.position).sqrMagnitude<28){occupied=true;break;}
   if(occupied)continue;
   best=distance;shutter=home;
  }
  if(shutter&&!aperture){
   var fixture=new GameObject("Luz sem morador");
   fixture.transform.SetParent(transform,false);
   aperture=fixture.AddComponent<Light>();aperture.enabled=false;
   aperture.shadows=LightShadows.None;aperture.range=3.8f;aperture.color=new Color(1,.58f,.24f);
  }
 }
 void ConsiderBeat(int count,Vector3 p){
  checkAt=Time.time+1.1f;
  if(sky&&sky.indoors||count>=16)return;
  bool dark=sky&&(sky.Night||sky.Evening);
  int which=!dark&&count>=1&&Mathf.Abs(p.x)<6&&p.z>19&&p.z<85?0:
   dark&&count>=6&&Mathf.Abs(p.x)<10&&p.z>96&&p.z<168?1:
   count>=10&&p.x>72&&p.x<222&&Mathf.Abs(p.z)<14?2:-1;
  if(which<0||!AnomalyDirector.DistrictAllowed(which,lens))return;
  int seen=Campaign163.GetInt(Encounters);
  if((seen&(1<<which))!=0)return;
  forward=Vector3.ProjectOnPlane(lens.transform.forward,Vector3.up).normalized;
  if(forward.sqrMagnitude<.8f)return;
  if(which!=1&&!PrepareFlock())return;
  if(which==1)FindShutter(p);
  side=Vector3.Cross(Vector3.up,forward);
  AnomalyDirector.DistrictBegan(which);
  encounter=which;startAt=p;clock=0;
  signalAt=p+forward*13-side*5+Vector3.up*2;
  // Save the district only after its distinctive beat, never on entry.
  Chime(which==0?Cue.Bark:which==1?Cue.Switch:Cue.Copa,signalAt,.49f,.83f);
 }
 void AmbientBeat(Vector3 p){
  float prev=clock;clock+=Time.deltaTime*(encounter==2&&AnomalyDirector.Surprises==1?.72f:1);
  float t=clock;
  float reveal=encounter==0?2.04f:encounter==1?3.19f:2.65f;
  if(prev<reveal&&t>=reveal&&GroundDistance(startAt,p)<=25)
   Campaign163.SetInt(Encounters,Campaign163.GetInt(Encounters)|1<<encounter);
  float length=encounter==0?6.2f:encounter==1?7.2f:5.6f;
  if(t>length||GroundDistance(startAt,p)>25){
   StopField();Phenomena12.Rest(23);restAt=Time.time+Random.Range(46,79);return;
  }
  quiet=Mathf.SmoothStep(0,.94f,t/1.38f)*Mathf.SmoothStep(0,1,(length-t)/1.67f);
  if(encounter==1){
   staticLevel=.82f*quiet;
   if(shutter&&aperture){
    float glow=Mathf.SmoothStep(0,1,(t-.62f)*1.33f)*Mathf.SmoothStep(0,1,(5.6f-t)*.97f);
    aperture.transform.position=shutter.TransformPoint(new Vector3(1.66f,1.81f,-3.86f));
    aperture.enabled=glow>.01f;
    aperture.intensity=glow*(AmbientSound130.ReduceFlashes?1.2f:3.75f);
    if(t>1.65f&&t<4.76f)
     Shade(shutter.TransformPoint(new Vector3(1.86f-.64f*Mathf.SmoothStep(0,1,(t-1.65f)/3.11f),.32f,-4.06f)),t,1.04f);
    else if(outline)outline.enabled=false;
   }
   if(prev<1.46f&&t>=1.46f)Chime(Cue.Veneziana,startAt+side*8+forward*5,.51f,1.13f);
   if(prev<3.18f&&t>=3.18f)Chime(Cue.Shutters,startAt-side*9,.43f,.86f);
   if(prev<5.46f&&t>=5.46f)Chime(Cue.Wick,startAt+side*5,.36f,.89f);
   return;
  }
  bool day=encounter==0;
  if(prev<1.14f&&t>=1.14f)Chime(day?Cue.Leaves:Cue.AnsweringSteps,signalAt,.57f,.81f);
  if(day&&prev<2.02f&&t>=2.02f)Chime(Cue.CanopyReply,startAt+forward*12+side*3+Vector3.up*6,.45f,1.18f);
  if(t<1.04f)return;
  float u=Mathf.Clamp01((t-1.04f)/(length-1.04f));
  signalAt=startAt+forward*(day?14+u*6:17-u*4)+side*Mathf.Lerp(-10,16,u)
   +Vector3.up*(day?3.2f+u*11:1.64f+Mathf.Sin(u*3)*1.25f);
  if(!day&&lights){
   // Backlight lags the silhouette and sinks into the leaves on the far side.
   painting=true;
   float halo=Mathf.SmoothStep(0,1,(u-.17f)*6)*Mathf.SmoothStep(0,1,(.83f-u)*4);
   lights.ReelLight(signalAt+forward*1.92f-side*.43f+Vector3.up*.17f,halo*.94f,true,false);
  }
  if(day)Flight(signalAt,u,t,true);
  else if(u<.83f){
   var feet=signalAt;
   feet.y=startAt.y;
   if(Physics.Raycast(feet+Vector3.up*1.5f,Vector3.down,out var soil,3,~0,QueryTriggerInteraction.Ignore))feet.y=soil.point.y;
   Shade(feet,t,1.18f);
  }else if(outline)outline.enabled=false;
 }
 bool PrepareFlock(){
  if(flock)return true;
  var shader=Shader.Find("Universal Render Pipeline/Unlit");
  if(!shader||!shader.isSupported)return false;
  var root=new GameObject("Revoada");
  root.transform.SetParent(transform,false);
  var filter=root.AddComponent<MeshFilter>();
  flock=root.AddComponent<MeshRenderer>();flock.enabled=false;
  flock.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  feathers=new Material(shader);
  feathers.SetColor("_BaseColor",new Color(.067f,.074f,.065f));
  feathers.SetFloat("_Cull",0);
  flock.sharedMaterial=feathers;
  wings=new Mesh{name="Asas sobre a rua"};wings.MarkDynamic();
  wings.vertices=birds;
  var faces=new int[birds.Length/7*15];
  int[] bird={0,1,2,0,2,3,0,4,1,0,5,4,0,6,1};
  for(int i=0;i<faces.Length;i++)faces[i]=7*(i/15)+bird[i%15];
  wings.triangles=faces;filter.sharedMesh=wings;
  return true;
 }
 void Flight(Vector3 at,float u,float t,bool day){
  flock.transform.position=at;
  float visibility=Mathf.SmoothStep(0,1,Mathf.Min(u,1-u)*7);
  for(int j=0;j<9;j++){
   float beat=t*(day?13+.36f*j:4.1f)+1.72f*j;
   float size=(day?.73f+.07f*(j%4):j==0?2.36f:0)*visibility;
   Vector3 p=(day?side*(-j*.52f)+forward*(2.4f*Mathf.Sin(27*j))+Vector3.up*(Mathf.Sin(j*4)*1.08f-j*.17f):Vector3.zero);
   int k=j*7;
   var flap=Vector3.up*(size*Mathf.Sin(beat));
   var bank=(day?.68f+.34f*Mathf.Sin(j*1.33f+t):.42f);
   var across=(forward*Mathf.Cos(bank)+side*Mathf.Sin(bank))*size;
   var path=(side*Mathf.Cos(bank)-forward*Mathf.Sin(bank))*size;
   birds[k]=p+path*.18f;
   birds[k+1]=p-path*.24f;
   birds[k+2]=p+across*.37f+flap*.13f;
   birds[k+3]=p+across*.69f+flap*.42f-path*.17f;
   birds[k+4]=p-across*.37f+flap*.13f;
   birds[k+5]=p-across*.69f+flap*.42f-path*.17f;
   birds[k+6]=p+Vector3.up*size*.087f;
  }
  wings.vertices=birds;wings.RecalculateBounds();flock.enabled=true;
 }
}
}
