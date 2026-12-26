using UnityEngine;
using Cue=Colares.AmbientSound130.Cue;

namespace Colares {
 public sealed partial class AnomalyDirector {
  const int Regional=46;
  const string Visits="Colares.Casas14";
  internal const string Tilted="Colares.Retrato14";
  float calmUntil,placeAfter,roomProbe;
  int house=-1;
  bool returning,entered,witnessed,turned;
  Interaction17 interiors;
  HouseDoor91[] doors;
  RadioBroadcast29[] receivers;
  readonly System.Collections.Generic.List<Transform> north=new();
  Transform portrait,opening;
  Quaternion frameAtRest;
  RadioBroadcast29 dial;

  void IndexPlaces(){
   interiors=FindAnyObjectByType<Interaction17>();
   doors=FindObjectsByType<HouseDoor91>();
   receivers=FindObjectsByType<RadioBroadcast29>();
   var district=GameObject.Find("RC18 World Expansion");
   if(district)foreach(Transform home in district.transform)
    if(home.name.StartsWith("Residencia norte ")&&home.Find("Floor"))north.Add(home);
  }
  void ResetPlaces(bool clear){
   if(clear){Campaign163.DeleteKey(Visits);Campaign163.DeleteKey(Tilted);}
   placeAfter=Time.time+Random.Range(21f,36f);
   calmUntil=Time.time+15;roomProbe=0;
   house=-1;entered=returning=false;portrait=null;
  }
  void TrackHouse(Vector3 pos){
   if(!interiors||!weather||Time.time<roomProbe||Campaign163.Active<0)return;
   roomProbe=Time.time+.55f;
   if(!weather.indoors){
    if(house>=0&&portrait&&(pos-portrait.position).sqrMagnitude<64)return;
    house=-1;returning=false;entered=true;portrait=null;
    return;
   }
   var photo=interiors.RoomPhoto(pos,out var number);
   if(!photo||house==number)return;
   int visits=Campaign163.GetInt(Visits);
   portrait=photo;house=number;
   returning=entered&&(visits&(1<<house))!=0;
   Campaign163.SetInt(Visits,visits|1<<house);
  }

  // Story time is the chapter cursor. Finding a later document early never
  // moves the pier into the morning or the chapel into Miguel's first visit.
  static bool InChapter(int n,int c)=>n switch{
   46=>c==6,47=>c>=5,48=>c>=4,49=>c==2,50=>c>=5,51=>c>=3,52=>c==3,_=>false
  };
  Vector3 Window(Transform home)=>home.TransformPoint(1.66f,1.71f,-4.16f);
  Transform FacingWindow(Vector3 p){
   Transform choice=null;
   float best=23*23;
   foreach(var h in north){
    if(!h)continue;
    var window=Window(h);
    var delta=p-window;
    if(delta.sqrMagnitude<24||delta.sqrMagnitude>best||Vector3.Dot(delta.normalized,h.forward)>-.60f)continue;
    if(!InSight(window))continue;
    bool busy=false;
    foreach(var person in VillageResident10.ActiveResidents)
     if(person&&(person.transform.position-h.position).sqrMagnitude<27){busy=true;break;}
    if(!busy){choice=h;best=delta.sqrMagnitude;}
   }
   return choice;
  }
  RadioBroadcast29 NearestDial(Vector3 p){
   RadioBroadcast29 found=null;float best=5*5;
   foreach(var r in receivers){
    if(!r||!r.isActiveAndEnabled||!r.Powered)continue;
    float d=(r.transform.position-p).sqrMagnitude;
    if(d<best){best=d;found=r;}
   }
   return found;
  }
  // The cotton ends of the mosquito net are rendered without colliders.
  // Share the clear span between the two rods with HouseholdBake175.
  bool SeePrint(Vector3 p){
   if(!portrait||(portrait.position-p).sqrMagnitude>30)return false;
   var inside=portrait.parent.parent.InverseTransformPoint(p);
   if(inside.z<.54f||inside.z>2.1f||inside.x< -2.72f)return false;
   return InSight(portrait.TransformPoint(.15f,0,0));
  }
  bool RegionalSite(int n,float dark){
   if(!eye||!weather||dark<(n==49?.38f:.78f))return false;
   if(!Menu16.FreeExploration&&!InChapter(n,evidence.StoryChapter))return false;
   if((n>=51)!=weather.indoors)return false;
   var p=eye.transform.position;var look=eye.transform.forward;
   return n switch{
    46=>Mathf.Abs(p.x)<7&&p.z>148&&p.z<169&&look.z>.62f&&InSight(new(0,1.65f,176)),
    47=>(p.z>191&&p.z<222&&Mathf.Abs(p.x)<6&&look.z>.72f)||
        (p.x>27&&p.x<156&&Mathf.Abs(p.z)<5&&Mathf.Abs(look.x)>.73f),
    48=>p.x< -53&&look.x<-.59f&&Mathf.Abs(p.z+32)<23,
    49=>p.x< -46&&p.x> -68&&Mathf.Abs(p.z+32)<2.45f&&
        ((look.x<-.7f&&p.x> -63)||(look.x>.7f&&p.x< -48)),
    50=>p.z>103&&p.z<174&&FacingWindow(p),
    51=>returning&&SeePrint(p),
    52=>NearestDial(p),
    _=>false
   };
  }
  int Address(Area area,int progress,float dark){
   for(int n=Catalog.Length-1;n>=Regional;n--){
    var e=Catalog[n];
    if(e.place==area&&progress>=e.threshold&&!Known(n)&&Time.time-last[n]>=180&&RegionalSite(n,dark))return n;
   }
   return -1;
  }
  bool StayHere(Camera cam){
   if(cam!=eye||!cam)return false;
   float range=id switch{51 or 52=>5,49=>11,50=>14,_=>26};
   if((cam.transform.position-from).sqrMagnitude>range*range)return false;
   return id switch{
    50=>opening,51=>portrait,52=>dial&&dial.Powered,_=>true
   };
  }
  void PreparePlace(){
   handedness=Random.value<.5f?-1:1;
   witnessed=turned=false;
   undertone=0;
   var duration=Catalog[id].seconds;
   timing=new Vector3(Random.Range(.09f,.16f),Random.Range(.39f,.46f),Random.Range(.69f,.78f))*duration;
   center=from;
   switch(id){
    case 46:center=new(0,.33f,176.6f);break;
    case 47:
     center=from+forward*14;
     if(Physics.Raycast(center+Vector3.up*.7f,Vector3.down,out var soil,4,~0,QueryTriggerInteraction.Ignore))
      center.y=soil.point.y;
     else center.y=from.y-1.55f;
     break;
    case 48:center=from+forward*22;center.x=Mathf.Min(-74,center.x);center.y=-.17f;break;
    case 49:center=new(Mathf.Clamp(from.x+Mathf.Sign(forward.x)*6.6f,-66.4f,-45),.46f,-32);break;
    case 50:opening=FacingWindow(from);if(opening)center=Window(opening);break;
    case 51:if(portrait){frameAtRest=portrait.localRotation;center=portrait.TransformPoint(.15f,0,0);}break;
    case 52:dial=NearestDial(from);if(dial)center=dial.transform.position;break;
   }
  }
  void ReleasePlace(){
   if(id==51&&portrait&&!turned)portrait.localRotation=frameAtRest;
   if(id is 46 or 47 or 50)StoryEvents1211.Veil(default,0,0);
   opening=null;dial=null;witnessed=false;undertone=0;
  }
  void ScorePlace(float old){
   for(int i=0;i<3;i++){
    if(old>=timing[i]||elapsed<timing[i])continue;
    var p=focus;
    var cue=Catalog[id].sound;
    switch(id){
     case 46:
      p=i==1?from-forward*3:center+Vector3.up*3;
      if(i==2)cue=Cue.Wick;
      break;
     case 47:
      if(i==1)continue; // no answering step until the walker is already gone
      if(i==2){
       // A step falls just beyond the opposite shoulder. Stay behind a moving listener.
       p=eye.transform.position-eye.transform.forward*2.9f-eye.transform.right*(handedness*1.4f);
       cue=Cue.AnsweringSteps;
      }
      break;
     case 48:
      // Oar and wake cross in opposite directions, then the river falls quiet.
      if(i==2)continue;
      p=center+right*handedness*(i==0?4:-4);
      cue=i==1?Cue.Paddle:Cue.Undertow;break;
     case 49:p.y-=.5f;cue=i==1?Cue.Drip:Cue.Costado;break;
     case 50:cue=i==1?Cue.Pot:i==2?Cue.Shutters:Cue.Veneziana;break;
     case 51:
      if(i==0){p=from-forward*1.9f;cue=Cue.Pot;}
      if(i==1)cue=Cue.Wood;
      if(i==2&&witnessed){
       foreach(var d in doors){
        if(!d)continue;
        var v=d.transform.position-from;
        if(v.sqrMagnitude<5||v.sqrMagnitude>40||!d.Drift())continue;
        p=d.transform.position;break;
       }
      }
      break;
     case 52:cue=i==1?Cue.Wire:i==2?Cue.Switch:Cue.Tuning;break;
    }
    AmbientSound130.Play(cue,AmbientSound130.Bus.Fenomenos,p,i==1?.31f:.24f,true,.84f+Random.value*.15f);
   }
  }

  void DrawPlace(float u,Color cold,Color amber){
   float release=1-Phase(u,.74f,.97f);
   float tide=Phase(u,.08f,.36f)*release;
   float soften=AmbientSound130.ReduceFlashes?.34f:1;
   hush=Phase(u,.06f,.19f)*release*.85f;
   undertone=tide*.36f;noise=0;
   var side=right*handedness;var up=Vector3.up;
   Vector3 point=center;
   float power=0;
   Color light=cold;
   switch(id){
    case 46:{ // The bell sounds behind the listener. Something is taking its place in the porch.
     float pass=Phase(u,.24f,.67f);
     var feet=center+Vector3.right*handedness*(1.82f-3.64f*pass);
     bool show=u>.22f&&u<.69f;
     StoryEvents1211.Veil(feet,elapsed,show?1.13f:0);
     var knot=feet+up*1.47f;
     Flare(0,knot+Vector3.right*(pass-.5f)*3.2f,.72f,tide*.67f,amber);
     point=knot+Vector3.forward*.66f;
     power=tide*4.5f;light=amber;
     if(show&&elapsed>timing.y&&InSight(knot))witnessed=true;
     // As the figure clears the porch, leave its shadow sliding the other way.
     float late=Phase(u,.53f,.83f);
     float echo=late*(1-Phase(u,.84f,.98f));
     var shade=center+Vector3.right*handedness*(2.1f*late-1.05f);
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(shade.x,0,shade.z,echo*soften*.8f));
     break;
    }
    case 47:{ // An unmoving outline, then the backlight walks through it.
     var head=center+up*1.48f;
     float pass=Phase(u,.25f,.72f);
     float gap=Vector3.Distance(eye.transform.position,head);
     bool show=u>.22f&&u<.64f&&gap>6;
     StoryEvents1211.Veil(center,elapsed*.21f,show?1.08f:0);
     point=head+forward*1.8f+side*(3.18f-6.36f*pass);
     Flare(0,point,2.2f,tide*.87f,cold);
     Flare(1,head+forward*.88f-up*.37f,3.2f,tide*.47f,cold);
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(center.x,0,center.z,soften*tide));
     power=7*tide;hush=Phase(u,.12f,.18f)*release;
     if(show&&elapsed>timing.y&&InSight(head))witnessed=true;
     break;
    }
    case 48:{ // Two glints in the sky, three courses of light in the river.
     hush=Phase(u,.29f,.62f)*(1-Phase(u,.88f,1));
     float travel=Phase(u,.19f,.78f);
     var at=center+side*(4-8*travel);
     float split=Phase(u,.27f,.59f);
     for(int k=-1;k<=1;k++){
      var pos=at+side*(k*split*3.3f)+up*.29f;
      Thread(k+1,pos,side*(2-.52f*Mathf.Abs(k)),forward*.66f,.12f,.12f+u*2,4.1f,tide*.85f,cold);
      if(k!=0)Flare(k<0?0:1,pos+up*(3.12f+k*.37f),.96f,tide*(1-Phase(u,.47f,.69f)),amber);
     }
     point=at+up*.49f;
     Flare(2,point,.78f,tide,cold);
     Shader.SetGlobalVector(Wake,new Vector4(at.x,at.z,21-15*u,tide*soften));
     Shader.SetGlobalVector("_ColaresGlimmer",new Vector4(at.x,point.y,at.z,tide*soften));
     power=tide*5;if(u>.5f&&u<.84f&&InSight(point))witnessed=true;
     break;
    }
    case 49:{ // Moisture blooms on parallel boards without a visible foot.
     float travel=Phase(u,.19f,.76f);
     for(int k=0;k<3;k++){
      float step=Phase(u,.14f+k*.095f,.31f+k*.095f);
      var track=center+Vector3.right*Mathf.Sign(forward.x)*(k-1)*1.06f+Vector3.forward*(k==1?-.23f:.23f);
      Flare(k,track+up*.12f,.39f,step*release*.69f,cold);
      Thread(k,track,Vector3.right*.49f,Vector3.forward*.18f,.036f,0,5.74f,step*release*.84f,cold);
     }
     point=center+up*.52f+forward*(travel*3-1.5f);power=tide*3.4f;
     if(travel>.38f&&u<.84f&&InSight(center+up*.15f))witnessed=true;
     break;
    }
    case 50:{
     if(!opening)break;
     float pass=Phase(u,.20f,.68f);
     var head=center+opening.right*(.46f-.92f*pass);
     bool show=u>.23f&&u<.67f;
     StoryEvents1211.Veil(head-up*1.42f,elapsed*.54f,show?1.02f:0);
     point=head+opening.forward*.37f;
     Flare(0,center+opening.right*.48f,.36f,tide*(1-pass),amber);
     Flare(1,center-opening.right*.47f,.39f,tide*pass,cold);
     light=Color.Lerp(amber,cold,pass);power=tide*4.25f;
     if(show&&elapsed>timing.y&&InSight(head))witnessed=true;
     break;
    }
    case 51:{
     if(!portrait)break;
     float lean=Phase(u,.27f,.56f);
     if(!turned){
      portrait.localRotation=Quaternion.Slerp(frameAtRest,Quaternion.Euler(-26,0,0),lean);
      if(u>=.56f&&u<.86f&&SeePrint(eye.transform.position)){
       witnessed=turned=true;
       Campaign163.SetInt(Tilted,house+1);
      }
     }
     point=center+portrait.right*.38f;light=amber;power=tide*1.37f;
     Flare(0,point,.13f,tide*.52f,cold);break;
    }
    case 52:{
     float dialSweep=Phase(u,.23f,.73f);
     noise=tide*(.27f+.27f*Mathf.Sin(dialSweep*Mathf.PI))*soften;
     point=center+up*.19f+side*(.22f-.44f*dialSweep)-forward*.17f;
     Flare(0,point,.19f,tide*.82f,amber);power=tide*.88f;light=amber;
     if(u>.47f&&u<.82f&&dial&&dial.Powered&&InSight(point))witnessed=true;
     break;
    }
   }
   if(witnessed)observed=true;
   focus=point;
   spill.transform.position=point;spill.color=light;spill.range=id>=51?3.5f:8;
   spill.intensity=power*soften;spill.enabled=spill.intensity>.01f;
  }
 }
}
