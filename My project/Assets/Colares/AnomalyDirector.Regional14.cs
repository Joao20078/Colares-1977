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
   var street=GameObject.Find("Village homes");
   if(street)foreach(Transform cabin in street.transform){
    if(!VillageSet159.Houses.ShutHouse(cabin))continue;
    var leaf=cabin.GetComponentInChildren<HouseDoor91>();
    if(leaf)vacant.Add((cabin,leaf));
   }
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
   46=>c==6,47=>c>=5,48=>c>=4,49=>c==2,50=>c>=5,51=>c>=3,52=>c==3,53=>c>=4,54=>c>=3,55=>c>=3,
   56=>c>=5,57=>c>=5,58=>c>=4,59=>c>=5,60=>c>=6,_=>false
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
  internal static float Draught(Vector3 at){
   if(Current==55&&(instance.center-at).sqrMagnitude<1.6f){
    float t=instance.elapsed/Catalog[55].seconds;
    return .69f*Phase(t,.233f,.443f)*(1-Phase(t,.519f,.58f));
   }
   if(Current!=53||(instance.center-at).sqrMagnitude>16)return 0;
   float u=instance.elapsed/Catalog[53].seconds;
   return Phase(u,.23f,.37f)*(1-Phase(u,.46f,.51f));
  }
  readonly System.Collections.Generic.List<(Transform room,HouseDoor91 leaf)> vacant=new();
  static Vector3 Crack(Transform room)=>room.TransformPoint(2.10f,2.25f,-3.36f);
  Transform ClosedFront(Vector3 p){
   foreach(var (room,leaf) in vacant){
    if(!room||!leaf||!leaf.isActiveAndEnabled||leaf.SavedState!=0)continue;
    var local=room.InverseTransformPoint(p);
    if(local.z> -7.7f||local.z< -19||Mathf.Abs(local.x)>7||!InSight(Crack(room)))continue;
    bool occupied=false;
    foreach(var who in VillageResident10.ActiveResidents)
     if(who&&(who.transform.position-room.position).sqrMagnitude<30){occupied=true;break;}
    if(!occupied)return room;
   }
   return null;
  }
  HouseDoor91 threshold;
  HouseDoor91 EmptyPassage(Vector3 p,bool needsClosed=false){
   foreach(var door in doors){
    if(!door||!door.isActiveAndEnabled||needsClosed&&door.SavedState!=0)continue;
    var sill=door.Threshold;
    float depth=Vector3.Dot(p-sill,door.IntoRoom);
    if(depth<2.16f||depth>6f||(p-sill).sqrMagnitude>43)continue;
    bool busy=false;
    foreach(var resident in VillageResident10.ActiveResidents)
     if(resident&&(resident.transform.position-sill).sqrMagnitude<10){busy=true;break;}
    if(!busy&&InSight(sill+door.IntoRoom*.77f+Vector3.up*1.36f))return door;
   }
   return null;
  }
  // Keep the face clear of the fishermen on the deck. Choose water outside
  // either railing, checking both physics and the resident's projected body.
  bool PierGap(out Vector3 water){
   for(int i=0;i<4;i++){
    float offset=(i<2?2.5f:3.7f)*(i%2==0?1:-1);
    water=new Vector3(-67.2f,-.07f,-32+offset);
    var head=water+Vector3.up*1.55f;
    if(!InSight(head))continue;
    Vector3 mark=eye.WorldToViewportPoint(head);
    bool hidden=false;
    foreach(var person in VillageResident10.ActiveResidents){
     if(!person)continue;
     var other=eye.WorldToViewportPoint(person.transform.position+Vector3.up*1.3f);
     if(other.z<=0||other.z>mark.z)continue;
     if(Mathf.Abs(mark.x-other.x)*other.z<.36f){hidden=true;break;}
    }
    if(!hidden)return true;
   }
   water=default;return false;
  }
  bool RegionalSite(int n,float dark){
   if(!eye||!weather||dark<(n==49?.38f:.78f))return false;
   if(!Menu16.FreeExploration&&!InChapter(n,evidence.StoryChapter))return false;
   if((n is 51 or 52 or 53 or 58)!=weather.indoors)return false;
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
    53=>EmptyPassage(p),55=>ClosedFront(p),
    56=>Mathf.Abs(p.x)<5.5f&&p.z>151&&p.z<167&&look.z>.77f&&InSight(new(0,1.64f,175)),
    57=>p.x>30&&p.x<136&&Mathf.Abs(p.z)<2.1f&&Mathf.Abs(look.x)>.86f&&
        InSight(p+Vector3.right*(Mathf.Sign(look.x)*9)),
    58=>EmptyPassage(p,true),
    59=>p.x< -51&&p.x> -61.7f&&Mathf.Abs(p.z+32)<1.42f&&look.x<-.82f&&PierGap(out _),
    60=>clearingLight&&(p-new Vector3(238,1,35)).sqrMagnitude<14*14&&InSight(clearingLight.transform.position),
    54=>(p.x>25&&p.x<155&&Mathf.Abs(p.z)<3.1f&&Mathf.Abs(look.x)>.79f)||
        (p.z>192&&p.z<212&&Mathf.Abs(p.x)<4.5f&&look.z>.81f),
    _=>false
   };
  }
  int Address(Area area,int progress,float dark){
   int candidate=-1,matches=0;
   for(int n=Regional;n<Catalog.Length;n++){
    var e=Catalog[n];
    if(e.place!=area||progress<e.threshold||!CanOffer(n)||!RegionalSite(n,dark))continue;
    if(Random.Range(0,++matches)==0)candidate=n;
   }
   return candidate;
  }
  bool StayHere(Camera cam){
   if(cam!=eye||!cam)return false;
   float range=id switch{51 or 52 or 53 or 58=>5,49 or 60=>11,50=>14,59=>9,_=>26};
   if((cam.transform.position-from).sqrMagnitude>range*range)return false;
   return id switch{
    58=>threshold&&threshold.isActiveAndEnabled&&(doorMoved||threshold.SavedState==0),
    59=>cam.transform.position.x> -64&&Mathf.Abs(cam.transform.position.z+32)<2.25f,
    60=>clearingLight,
    50=>opening,55=>opening&&threshold&&threshold.SavedState==0,51=>portrait,52=>dial&&dial.Powered,53=>threshold&&threshold.isActiveAndEnabled,_=>true
   };
  }
  bool doorMoved;
  Vector3 shadowFoot;
  void PreparePlace(){
   doorMoved=false;
   handedness=Random.value<.5f?-1:1;
   witnessed=turned=false;
   undertone=0;
   var duration=Catalog[id].seconds;
   timing=new Vector3(Random.Range(.09f,.16f),Random.Range(.39f,.46f),Random.Range(.69f,.78f))*duration;
   center=from;
   switch(id){
    case 56:
     center=new Vector3(0,.33f,175.8f);timing=new(2.7f,7.27f,11.38f);break;
    case 57:
     center=new Vector3(from.x+9.4f*Mathf.Sign(forward.x),from.y-1.59f,0);
     if(Physics.Raycast(center+Vector3.up*1.6f,Vector3.down,out var floor,4,~0,QueryTriggerInteraction.Ignore))
      center.y=floor.point.y;
     timing=new(1.42f,6.14f,8.88f);break;
    case 58:
     threshold=EmptyPassage(from,true);
     if(threshold){
      center=threshold.Threshold+threshold.IntoRoom*.87f;
      shadowFoot=center-threshold.IntoRoom*.46f;
      if(Physics.Raycast(shadowFoot+Vector3.up*.68f,Vector3.down,out var boards,1.62f,~0,QueryTriggerInteraction.Ignore))
       shadowFoot.y=boards.point.y+.019f;
     }
     timing=new(1.12f,3.41f,6.92f);break;
    case 59:
     if(!PierGap(out center)){EndEncounter(true);return;}
     timing=new(1.3f,5.34f,8.4f);break;
    case 60:
     if(clearingLight)center=clearingLight.transform.position;
     timing=new(1.82f,6.8f,11.9f);break;
    case 46:center=new(0,.33f,176.6f);break;
    case 55:
     opening=ClosedFront(from);
     if(opening){
      center=Crack(opening);
      foreach(var entry in vacant)if(entry.room==opening)threshold=entry.leaf;
     }
     timing.x=duration*.134f;timing.y=duration*.51f;
     break;
    case 53:
     threshold=EmptyPassage(from);
     if(threshold)center=threshold.Threshold+threshold.IntoRoom*.76f;
     timing.y=duration*.407f;
     break;
    case 54:
    case 47:
     center=from+forward*(id==47?14:12);
     if(id==54)timing.y=duration*.444f;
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
   threshold=null;
   if(id==60&&clearingLight){clearingLight.intensity=0;clearingLight.enabled=false;}
   if(id is 46 or 47 or 48 or 50 or 53 or 54 or 55 or 56 or 57 or 58 or 59)StoryEvents1211.Veil(default,0,0);
   opening=null;dial=null;witnessed=false;undertone=0;
  }
  void ScorePlace(float old){
   for(int i=0;i<3;i++){
    if(old>=timing[i]||elapsed<timing[i])continue;
    var p=focus;
    var cue=Catalog[id].sound;
    switch(id){
     case 56:
      p=i==2?from-forward*2.6f:center+Vector3.right*handedness*(i==0?-3:3);
      cue=i==0?Cue.Wick:i==1?Cue.Bell:Cue.AnsweringSteps;break;
     case 57:
      p=i==2?eye.transform.position-forward*4:center+right*handedness*(i==0?-3:2);
      cue=i==0?Cue.Palha:i==1?Cue.Leaves:Cue.Grass;break;
     case 58:
      if(!threshold)continue;
      p=threshold.Threshold+Vector3.up*1.05f;
      cue=i==0?Cue.Knuckle:i==1?Cue.Creak:Cue.Shutters;
      if(i==1){
       // Check the whole arc at the actual instant of movement. Respect a
       // resident, a carried object or a player crossing the door.
       if(!InSight(center+Vector3.up*1.25f)||(eye.transform.position-p).sqrMagnitude<5||
         !threshold.Drift()){EndEncounter(true);return;}
       doorMoved=witnessed=observed=true;SaveSighting();
      }
      break;
     case 59:
      p=i==2?from-forward*2+Vector3.down:Vector3.Lerp(from,center,i==0?.32f:.86f)-Vector3.up*.43f;
      cue=i==0?Cue.Drip:i==1?Cue.Costado:Cue.Splash;break;
     case 60:
      p=i==1?from-forward*4:center+right*(i==0?-3:3);
      cue=i==1?Cue.Wire:Cue.Copa;break;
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
     case 55:
      if(i==0){p=threshold.Threshold+Vector3.up*1.28f;cue=Cue.Knuckle;}
      else if(i==1){p=center;cue=Cue.Shutters;}
      else{p=center-opening.right*4.2f;cue=Cue.Wood;}
      break;
     case 53:
      p=center+Vector3.up*1.16f;
      if(i==0)p-=threshold.IntoRoom*1.35f;
      cue=i==0?Cue.Knuckle:i==1?Cue.Wick:Cue.Creak;
      break;
     case 54:
      if(i==1)continue;
      p=i==0?center+right*handedness*4:eye.transform.position-right*handedness*3-forward*2;
      cue=i==0?Cue.Leaves:Cue.AnsweringSteps;
      break;
    }
    AmbientSound130.Play(cue,AmbientSound130.Bus.Fenomenos,p,i==1?.31f:.24f,true,.84f+Random.value*.15f);
   }
  }

  void DrawPlace(float u,Color cold,Color amber){
   float release=1-Phase(u,.74f,.97f);
   float tide=Phase(u,.08f,.36f)*release;
   float soften=Accent*(AmbientSound130.ReduceFlashes?.34f:1);
   hush=Phase(u,.06f,.19f)*release*.85f;
   undertone=tide*.36f;noise=0;
   var side=right*handedness;var up=Vector3.up;
   Vector3 point=center;
   float power=0;
   Color light=cold;
   switch(id){
    case 56:{ // Two pools of amber go out in succession. A shadow comes down the aisle.
     float approaching=Phase(u,.24f,.68f);
     var feet=Vector3.Lerp(center,from+forward*4.6f,approaching);feet.y=.33f;
     bool show=u>.295f&&u<.651f&&(feet-eye.transform.position).sqrMagnitude>12;
     StoryEvents1211.Veil(feet,elapsed*.29f,show?1.08f:0);
     point=feet+up*1.58f+forward*1.7f;
     float pool=Phase(u,.17f,.36f)*(1-Phase(u,.61f,.8f));
     light=Color.Lerp(amber,cold,Phase(u,.54f,.8f));
     Flare(0,point,2.83f,pool*.57f,light);
     float left=1-Phase(u,.15f,.245f),other=1-Phase(u,.36f,.46f);
     Flare(1,center+up*1.5f+side*2.1f,.39f,left*tide,amber);
     Flare(2,center+up*1.5f-side*2.1f,.39f,other*tide,amber);
     power=pool*4.5f;hush=Phase(u,.08f,.17f)*release;
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(feet.x,0,feet.z,pool*soften));
     if(show&&u>.45f&&InSight(feet+up*1.35f))witnessed=true;
     break;
    }
    case 57:{ // The watcher skips the intervening stretch of trail.
     bool near=u>.46f;
     float dissolve=Phase(u,.31f,.39f);
     var feet=center+side*(near?-.87f:1.57f)-forward*(near?3.3f:0);
     bool show=(u>.156f&&u<.334f||near&&u<.562f)&&(eye.transform.position-feet).sqrMagnitude>11;
     StoryEvents1211.Veil(feet,elapsed*.19f,show?1.09f:0);
     float edge=near?Phase(u,.441f,.492f)*(1-Phase(u,.56f,.72f)):(1-dissolve)*tide;
     point=feet+up*1.33f+forward*1.28f;
     Flare(0,point,3.1f,edge*.57f,cold);
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(feet.x,0,feet.z,edge*soften));
     power=4.72f*edge;hush=Phase(u,.11f,.25f)*release;
     if(show&&near&&InSight(feet+up*1.35f))witnessed=true;
     break;
    }
    case 58:{ // The door opens for nobody. Its shadow crosses the room late.
     if(!threshold)break;
     var inward=threshold.IntoRoom;
     float cross=Phase(u,.476f,.652f);
     float spread=Phase(u,.411f,.497f)*(1-Phase(u,.608f,.692f));
     float length=Mathf.Min(1.72f,Vector3.Dot(eye.transform.position-shadowFoot,inward)*.48f);
     StoryEvents1211.SillShadow(shadowFoot,inward,(.5f-cross)*handedness*67,doorMoved?spread*length:0);
     point=center+up*1.49f+inward*.3f;
     float wash=Phase(u,.315f,.45f)*(1-Phase(u,.621f,.84f));
     light=Color.Lerp(amber,cold,Phase(u,.57f,.69f));
     Flare(0,center-inward*1.2f+up*.54f,.95f,wash*.34f,light);
     power=wash*4.25f;hush=Phase(u,.15f,.39f)*release;
     break;
    }
    case 59:{ // The wake reaches the dock before a dripping outline rises from below.
     float rise=Phase(u,.342f,.435f)*(1-Phase(u,.527f,.638f));
     float wave=Phase(u,.12f,.47f);
     var feet=center-up*(1.79f*(1-rise));
     bool show=rise>.02f;
     StoryEvents1211.Veil(feet,elapsed*.67f,show?1.08f:0);
     point=center-Vector3.right*1.74f+up*1.35f;
     var ring=new Vector3(-73+4.1f*wave,-.17f,center.z);
     Shader.SetGlobalVector(Wake,new Vector4(ring.x,ring.z,6*wave+1,tide*soften));
     light=new Color(.43f,.82f,.74f);
     Flare(0,point,3.51f,tide*.64f,light);
     Column(ring,3.6f,1.24f,1.1f,tide*.45f*Accent);
     power=tide*4.93f;hush=Phase(u,.064f,.26f)*release;
     if(rise>.83f&&InSight(feet+up*1.55f))witnessed=true;
     break;
    }
    case 60:{ // The lost cabin beacon and its reflection never shine together.
     float drift=Phase(u,.32f,.59f);
     float first=Phase(u,.08f,.25f)*(1-Phase(u,.36f,.45f));
     if(clearingLight){
      clearingLight.enabled=first>.01f;
      clearingLight.intensity=first*2.5f*soften;
     }
     point=center-up*1.6f+side*(drift*3.8f);
     float echo=Phase(u,.463f,.6f)*release;
     Flare(0,center,.83f,first*.75f,cold);
     Flare(1,point,1.65f,echo*.83f,amber);
     light=amber;power=echo*4;hush=Phase(u,.21f,.43f)*release;
     if(echo>.52f&&InSight(point))witnessed=true;
     break;
    }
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
     // The reflection has a passenger only through the camera. Render the
     // outline in-world so the same image survives development and reload.
     bool film=PhotoArchive45.UsingCamera&&u>.41f&&u<.83f;
     StoryEvents1211.Veil(at-forward*.72f+side*.58f,elapsed*.13f,film?1.26f:0);
     if(film)Flare(0,at+up*1.35f+forward*.8f+side*.58f,2.6f,tide*.54f,cold);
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
     // Hold by the jamb until the scrape, then vanish behind the other leaf.
     float pass=.18f*Phase(u,.19f,.39f)+.82f*Phase(u,.463f,.568f);
     var head=center+opening.right*(.46f-.92f*pass);
     bool show=u>.23f&&u<.59f;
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
    case 55:{
     if(!opening||!threshold)break;
     // Someone is waiting on the room side. The reply comes from the other window.
     float glow=Phase(u,.216f,.394f)*(1-Phase(u,.49f,.554f));
     float cross=Phase(u,.396f,.531f);
     var face=center+opening.right*(.25f-.47f*cross);
     bool show=u>.38f&&u<.522f;
     StoryEvents1211.Veil(face-up*1.37f,elapsed*.16f,show?.94f:0);
     point=center-opening.forward*.61f;
     power=glow*2.18f;
     light=Color.Lerp(amber,cold,cross);
     Flare(0,center+opening.forward*.135f,.54f,glow*.73f,amber);
     hush=Phase(u,.11f,.24f)*(1-Phase(u,.65f,.97f));
     if(show&&u>.432f&&InSight(face))witnessed=true;
     break;
    }
    case 53:{
     if(!threshold)break;
     float cross=Phase(u,.414f,.524f);
     var axis=Vector3.Cross(up,threshold.IntoRoom)*handedness;
     var feet=center+axis*(.92f-1.84f*cross);
     bool show=u>.413f&&u<.528f&&(eye.transform.position-feet).sqrMagnitude>3.5f;
     StoryEvents1211.Veil(feet,elapsed,show?1.06f:0);
     point=center+up*1.31f-threshold.IntoRoom*.44f;
     float after=Phase(u,.34f,.41f)*(1-Phase(u,.49f,.61f));
     hush=Phase(u,.157f,.276f)*(1-Phase(u,.59f,.89f));
     light=Color.Lerp(amber,cold,after);
     power=tide*(.19f+after*1.68f);
     Flare(0,point,.88f,after*.47f,cold);
     if(show&&cross>.09f&&InSight(feet+up*1.28f))witnessed=true;
     break;
    }
    case 54:{
     // The first rustle comes from the far side. Nothing follows the second.
     float run=Phase(u,.401f,.51f);
     var feet=center+side*(3.24f-6.48f*run)+forward*(run*1.86f);
     bool show=u>.402f&&u<.51f&&(eye.transform.position-feet).sqrMagnitude>16;
     StoryEvents1211.Veil(feet,elapsed*2,show?1.08f:0);
     float behind=Phase(u,.27f,.42f)*(1-Phase(u,.49f,.72f));
     point=center+up*1.27f+forward*2.8f;
     hush=Phase(u,.17f,.21f)*(1-Phase(u,.68f,.95f));
     Flare(0,point,4.27f,behind*.47f,cold);
     Shader.SetGlobalVector("_ColaresShadow",new Vector4(feet.x,0,feet.z,behind*.7f*soften));
     power=5.6f*behind;
     if(show&&run>.11f&&run<.93f&&InSight(feet+up*1.38f))witnessed=true;
     break;
    }
   }
   // A checkpoint during the release tail already contains this encounter.
   if(witnessed&&!Known(id)){observed=true;SaveSighting();}
   focus=point;
   spill.transform.position=point;spill.color=light;spill.range=id is 51 or 52 or 53 or 58?3.5f:8;
   spill.intensity=power*soften;spill.enabled=spill.intensity>.01f;
  }
 }
}
