using UnityEngine;
using Cue=Colares.AmbientSound130.Cue;

namespace Colares {
 public sealed partial class AnomalyDirector {
  public const string SecondPage="Colares.Sinais165";
  public static bool Recorded(int eventId,int first,int second){
   if(eventId<0||eventId>=Catalog.Length)return false;
   return eventId<32?(first&(1<<eventId))!=0:(second&(1<<(eventId-32)))!=0;
  }
  int extra;
  bool Known(int n)=>Recorded(n,seen,extra);
  // Separate entrances for each sound. Silence between the knocks is part of the sequence.
  static readonly Vector3[] score={
   new(3.2f,9,14),new(1.9f,4.2f,11),new(4,7.1f,12),new(3,11,13),
   new(2.2f,4.4f,13.2f),new(1.6f,7,9),new(4.7f,6.2f,11),new(2.1f,8.7f,11)
  };
  static readonly Cue[,] responses={
   {Cue.Splash,Cue.Undertow,Cue.Drip},{Cue.Paddle,Cue.Paddle,Cue.Costado},
   {Cue.Leaves,Cue.Wire,Cue.Palha},{Cue.Frog,Cue.Assobio,Cue.Resposta},
   {Cue.Wick,Cue.Wick,Cue.Static},{Cue.Bell,Cue.Wood,Cue.Wick},
   {Cue.Drip,Cue.Wake,Cue.Creak},{Cue.Switch,Cue.Static,Cue.Tuning}
  };
  Vector3 watcher;
  float still;
  void EchoBank(int n){
   Vector3 side=(n%2==0?right:-right);
   var point=id switch{
    32=>Vector3.Lerp(from,center,.45f)+Vector3.up*(n==3?-.8f:n*1.7f),
    33=>from+forward*(11-3*n)+side*2,
    34=>from+forward*5+side*(5-n),
    35=>from+side*3+forward*(n>1?-4:7),
    36=>from+right*(6-4*n)+Vector3.up*3,
    37=>from+forward*(9-4*n),
    38=>from+Vector3.up*(n-1.5f)+side,
    _=>from+side*1.5f+forward*(2-n)
   };
   AmbientSound130.Play(n==0?Catalog[id].sound:responses[id-32,n-1],
    AmbientSound130.Bus.Fenomenos,point,(n==0?.48f:.33f),true,.96f+.04f*n);
  }

  // One dynamic mesh in world coordinates. Depth testing hides the threads behind foliage.
  const int Sections=36,Stride=2*(Sections+1);
  readonly Vector3[] path=new Vector3[3*Stride];
  readonly Color32[] shades=new Color32[3*Stride];
  Mesh traces;
  Material ink;
  MeshRenderer tracing;
  void Thread(int channel,Vector3 pivot,Vector3 a,Vector3 b,float width,float start,float turn,float alpha,Color tint){
   if(!traces){
    var go=new GameObject("Fio de maré");
    go.transform.SetParent(transform,false);
    traces=new Mesh{name="Arcos da correnteza"};traces.MarkDynamic();
    var indices=new int[Sections*3*6];
    var uv=new Vector2[path.Length];int count=0;
    for(int i=0;i<path.Length;i+=2){
     uv[i]=new Vector2((i%Stride)/(2f*Sections),0);uv[i+1]=uv[i]+Vector2.up;
     if(i%Stride==Stride-2)continue;
     indices[count++]=i;indices[count++]=i+1;indices[count++]=i+2;
     indices[count++]=i+1;indices[count++]=i+3;indices[count++]=i+2;
    }
    traces.vertices=path;traces.uv=uv;traces.triangles=indices;
    go.AddComponent<MeshFilter>().sharedMesh=traces;
    tracing=go.AddComponent<MeshRenderer>();
    tracing.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    tracing.receiveShadows=false;
    tracing.sharedMaterial=ink=new Material(Resources.Load<Shader>("Afterimage165"));
   }
   var local=tracing.transform.worldToLocalMatrix;
   for(int k=0;k<=Sections;k++){
    float t=k/(float)Sections,angle=start+t*turn;
    Vector3 offset=a*Mathf.Cos(angle)+b*Mathf.Sin(angle);
    Vector3 tangent=b*Mathf.Cos(angle)-a*Mathf.Sin(angle);
    Vector3 edge=Vector3.Cross(pivot+offset-eye.transform.position,tangent).normalized*width;
    int j=channel*Stride+2*k;
    path[j]=local.MultiplyPoint3x4(pivot+offset-edge);
    path[j+1]=local.MultiplyPoint3x4(pivot+offset+edge);
    tint.a=Mathf.Clamp01(alpha)*Mathf.Min(1,Mathf.Min(8*t,8-8*t))*(AmbientSound130.ReduceFlashes?.33f:1);
    shades[j]=shades[j+1]=tint;
   }
   if(channel<2)return;
   traces.vertices=path;traces.colors32=shades;traces.RecalculateBounds();tracing.enabled=true;
  }
  static float Phase(float u,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,u));
  void DrawEncounter(float u,float amp,float rise,Color cold,Color amber,Color mint){
   var up=Vector3.up;
   float calm=AmbientSound130.ReduceFlashes?.32f:1;
   float peak=amp*calm;
   var lightColor=cold;
   float intensity=6;
   switch(id){
    case 32:{ // Rings lift off first. Their reflection stays behind.
     float lift=Phase(u,.29f,.79f);
     for(int i=0;i<3;i++){
      float k=Phase(u,.21f+.09f*i,.73f+.07f*i);
      float size=(2.5f+1.11f*i)*(1-.73f*k);
      var at=center+up*(.27f+k*(7-i)) +right*(k*(i-1)*3.4f);
      Thread(i,at,right*size,Vector3.Lerp(forward,up,.76f*k)*size,.34f,i+u*3,5.6f,amp,i==1?amber:cold);
      Flare(i,at+right*size,.83f,amp*(1-.21f*i),i==1?amber:cold);
     }
     Column(center,3.4f,2+lift*7,0,amp*.73f);
     Shader.SetGlobalVector(Wake,new Vector4(center.x,center.z,u*32,peak));
     break;
    }
    case 33:{ // The water outruns a rower. The third stroke arrives from behind.
     var at=center+right*(10-20*rise)+up*.41f;
     float turn=Phase(u,.46f,.8f);
     for(int i=0;i<3;i++){
      Vector3 p=at+right*(i-1)*2.3f+forward*Mathf.Sin(i+u*7)*1.4f;
      float dim=amp*(1-Phase(u,.5f+i*.12f,.63f+i*.12f));
      Flare(i,p,.85f,dim,amber);
      Thread(i,p+Vector3.down*.21f,forward*1.65f,right*(2+turn*2),.27f,-1f,2.2f,dim,cold);
     }
     Shader.SetGlobalVector(Wake,new Vector4(at.x,at.z,34-28*u,peak));
     Shader.SetGlobalVector("_Batel",new Vector4(at.x,at.z-6,elapsed,peak));
     lightColor=amber;intensity*=1-turn;
     break;
    }
    case 34:{ // Two vertical banks of light close like the seam of a net.
     float split=1-Phase(u,.26f,.68f);
     var seam=center+up*.79f;
     float side=.24f+2.8f*split;
     for(int i=0;i<2;i++){
      float s=i==0?-1:1;
      var end=seam+right*s*side;
      Thread(i,seam,up*3.2f,right*side*s,.2f,.14f,2.82f,amp,mint);
      Flare(i,end+up*(s*Mathf.Cos(u*8)*1.6f),.56f,amp,mint);
     }
     Thread(2,seam,up*2.9f,right*.23f,.15f,0,5.9f,(1-split)*amp,amber);
     Column(center-up*1.35f,2,5.6f,-.2f,(1-split)*amp);
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(center.x,0,center.z,amp));
     noise=amp*(1-split);lightColor=mint;break;
    }
    case 35:{ // The call stops when Miguel walks. Wait and the lights circle the last step.
     bool moved=(eye.transform.position-watcher).sqrMagnitude>.04f;
     if(moved)watcher=eye.transform.position;
     still=Mathf.MoveTowards(still,moved?0:1,Time.deltaTime*(moved?14:.68f));
     hush=amp*still;
     float axis=Mathf.Sin(5*u)*2;
     var track=center+right*axis+Vector3.down*.75f;
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(track.x,0,track.z,amp));
     for(int i=0;i<3;i++){
      float phase=i*2.094f+u*5;
      Flare(i,track+(right*Mathf.Cos(phase)+forward*Mathf.Sin(phase))*(3-still)+up*(i*.38f),.38f,amp*still,amber);
     }
     intensity*=still;lightColor=amber;break;
    }
    case 36:{
     float fold=Phase(u,.32f,.75f);
     for(int i=0;i<3;i++){
      float size=3.4f+i;
      var top=center+up*(4.15f-.53f*i);
      float angle=1.56f+1.2f*Mathf.Sin(i*2.06f+u*4);
      Thread(i,top,right*size,-up*(1+fold*2.3f),.22f,.15f,2.86f,amp,i==0?cold:amber);
      Flare(i,top+right*(Mathf.Cos(angle)*size)-up*((1+fold*2.3f)*Mathf.Sin(angle)),.7f,amp,i==0?cold:amber);
     }
     noise=amp*fold;intensity=13;break;
    }
    case 37:{
     float slide=Phase(u,.16f,.76f);
     var crossing=from+forward*(14-15*slide)+up*(1.23f+Mathf.Sin(3.14f*u));
     Column(crossing-up*4,5,4.8f,0,amp*.61f);
     for(int i=0;i<3;i++){
      var p=crossing+right*(i-1)*3;
      Flare(i,p,.53f,amp*(.5f+.5f*Mathf.Cos(u*11-i*2)),amber);
     }
     focus=crossing;lightColor=amber;noise=amp*.5f;break;
    }
    case 38:{ // Waterline climbing the wall, with no water on the floor.
     var level=from+forward*1.34f+up*Mathf.Lerp(-1.23f,1,Phase(u,.15f,.8f));
     for(int i=0;i<3;i++){
      float lean=Mathf.Sin(u*7+i)*.06f;
      Thread(i,level+up*(i*.084f),right*1.8f,forward*.48f+up*lean,.06f,0,3.14f,amp*.77f,mint);
     }
     Flare(0,level+forward*.47f,.15f,amp,cold);
     lightColor=mint;intensity=1.4f;break;
    }
    case 39:{
     float beam=Phase(u,.18f,.78f);
     focus=from+forward*.22f+up*.35f;
     spill.transform.rotation=Quaternion.LookRotation(forward+right*(1.1f-2.2f*beam)-up*.57f)*
      Quaternion.AngleAxis(170*beam,Vector3.forward);
     lightColor=Color.Lerp(amber,cold,beam);intensity=16;
     noise=amp;visibleNow=amp>.44f;
     if(u>.47f&&Vector3.Dot(forward,eye.transform.forward)>.56f)observed=true;
     break;
    }
   }
   if(id<=33)Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(focus.x,focus.y,focus.z,peak));
   spill.transform.position=focus;spill.color=lightColor;
   spill.intensity=peak*intensity;spill.enabled=spill.intensity>.01f;
  }
 }
}
