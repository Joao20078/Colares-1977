using UnityEngine;
using static Colares.Controls159;
using Grip=Colares.InteractionFeedback1203.Grip;

namespace Colares {
 public sealed partial class FoundationPlayer {
  // Save the switch and the carrying position, never the temporary state of a Unity Light.
  enum LampMode { Stored, Ready, Lit }
  LampMode lamp;
  Transform strap;
  float lastHandling,leatherSwing,leatherSpeed;
  bool autoLower;
  internal bool LampLit=>lamp==LampMode.Lit;
  internal bool LampEquipped=>lamp!=LampMode.Stored;
  const float HoldSeconds=.38f;
  float pressed=-1;
  bool sprinting;
  float staminaAlpha;
  Vector2 turn;
  float lampRoom=1,cameraRoom=1,handRoom=1;
  Transform thumb,shutterFinger;
  Interaction17 hands;
  Grip action;
  Vector3 contact;
  internal bool StaminaVisible=>staminaAlpha>.01f&&(sprinting||stamina<1)&&!Reading&&!PhotoArchive45.UsingCamera;
  bool Reading=>VillageDialogue10.Speaking||Inventory1202.IsOpen||FieldArchive134.IsOpen||Locations1213.IsOpen||
   Notebook107.IsOpen||OptionalArchive68.IsOpen||(investigation&&investigation.JournalOpen)||
   (expansion&&expansion.JournalOpen)||(photoArchive&&photoArchive.AlbumOpen);

  void RestoreKit(bool equipped,bool lit){
   lastHandling=Time.time;autoLower=false;leatherSwing=leatherSpeed=0;
   lamp=lit?LampMode.Lit:equipped?LampMode.Ready:LampMode.Stored;
   CancelLampInput();
   actionFrame=InteractionFeedback1203.LastActionFrame;
   reach=photoEquip=photoVelocity=equipVelocity=0;
   equip=LampEquipped?1:0;
   stamina=1;staminaAlpha=recoveryDelay=sprintBlend=strideBlend=landingDip=0;
   runLatched=exhausted=sprinting=Reaching=false;
   sway=turn=Vector2.zero;
   clearance=loopPhase=loopVelocity=gait=0;
   lampRoom=cameraRoom=handRoom=1;
   if(view)view.transform.localPosition=viewRest;
   if(lampSlider)lampSlider.localPosition=lit?Vector3.forward*.019f:Vector3.zero;
   if(heldVisual)heldVisual.gameObject.SetActive(false);
   if(cameraVisual)cameraVisual.gameObject.SetActive(false);
   if(reachVisual)reachVisual.gameObject.SetActive(false);
   if(torch){torch.enabled=lit;torch.intensity=1;}
   torchProbeTime=0;wallDistance=4;
   Shader.SetGlobalVector(Beam,Vector4.zero);
  }
  void CancelLampInput()=>pressed=-1;
  void LampInput(){
   if(!torch||paused||PhotoArchive45.UsingCamera||Tap(Cmd.Camera)||Cinematic15.ClosedFrame==Time.frameCount||
      VillageDialogue10.ClosedFrame==Time.frameCount||PhotoArchive45.ClosedFrame==Time.frameCount){
    CancelLampInput();return;
   }
   if(Tap(Cmd.Torch))pressed=Time.time;
   if(pressed<0)return;
   bool hold=Time.time-pressed>=HoldSeconds;
   if(!hold&&Held(Cmd.Torch))return;
   CancelLampInput();
   autoLower=false;lastHandling=Time.time;
   if(hold)lamp=LampEquipped?LampMode.Stored:LampMode.Ready;
   else lamp=LampLit?LampMode.Ready:LampMode.Lit;
   if(LampLit){Arrival159.Done(Lesson.Light);torchProbeTime=0;}
   AmbientSound130.Play(hold?AmbientSound130.Cue.Paper:AmbientSound130.Cue.Switch,AmbientSound130.Bus.Efeitos);
  }

  AmazonAudio09 footAudio;
  float stepPace;
  void Stride(Vector3 walked,float dt){
   // Use actual travel so pushing against a wall does not bob the view or tire Miguel.
   float distance=walked.magnitude;
   float speed=distance/Mathf.Max(dt,.0001f);
   bool grounded=controller.isGrounded;
   sprinting=sprinting&&grounded&&speed>walkSpeed*.55f;
   if(sprinting){
    stamina=Mathf.Max(0,stamina-dt/12f);recoveryDelay=1.2f;
    if(stamina<=0)exhausted=true;
   }else{
    recoveryDelay=Mathf.Max(0,recoveryDelay-dt);
    if(recoveryDelay<=0)stamina=Mathf.Min(1,stamina+dt/9f);
    if(stamina>=.35f)exhausted=false;
   }
   float alpha=sprinting?1:Mathf.Clamp01((1-stamina)*35);
   staminaAlpha=Mathf.MoveTowards(staminaAlpha,alpha,dt*7);
   float target=grounded?Mathf.Clamp01(speed/Mathf.Max(.1f,walkSpeed)):0;
   strideBlend=Mathf.MoveTowards(strideBlend,target,dt*5);
   sprintBlend=Mathf.MoveTowards(sprintBlend,sprinting&&!Reduced?1:0,dt*4);
   // A sole takes weight at each low point of the same cycle as the camera
   // and equipment. Accessibility can suppress the sway without muting footsteps.
   if(grounded&&distance>.0001f&&distance<1.98f){
    stepPace=Mathf.MoveTowards(stepPace,Mathf.InverseLerp(walkSpeed,runSpeed,speed),dt*5);
    float nextPhase=gait+distance*Mathf.Lerp(2.92f,2.48f,stepPace);
    int beat=Mathf.FloorToInt(nextPhase/Mathf.PI+.25f);
    if(beat!=Mathf.FloorToInt(gait/Mathf.PI+.25f)&&speed>.12f){
     if(!footAudio)footAudio=FindAnyObjectByType<AmazonAudio09>();
     if(footAudio&&footAudio.isActiveAndEnabled)
      footAudio.Contact(transform,stepPace,beat%2==0?1:-1);
    }
    gait=Mathf.Repeat(nextPhase,Mathf.PI*2);
   }else stepPace=0;
   breathPhase=Mathf.Repeat(breathPhase+dt*Mathf.Lerp(1.38f,2.1f,sprintBlend),Mathf.PI*2);
   if(!Reduced&&grounded&&!previousGrounded)landingDip=Mathf.Clamp(-vertical*.004f,0,.032f);
   previousGrounded=grounded;
   landingDip=Mathf.MoveTowards(landingDip,0,dt*.18f);
   if(!view)return;
   if(Reduced||cameraMotion<=0){view.transform.localPosition=viewRest;return;}
   var offset=new Vector3(Mathf.Sin(gait)*.010f*strideBlend,
    Mathf.Sin(gait*2)*.013f*strideBlend+Mathf.Sin(breathPhase)*.002f-landingDip,0);
   float steadiness=PhotoArchive45.UsingCamera?.12f:1+.27f*sprintBlend;
   view.transform.localPosition=Vector3.Lerp(view.transform.localPosition,viewRest+offset*cameraMotion*steadiness,1-Mathf.Exp(-dt*14));
  }

  // Sweep each occupied side, even when the switch is off. Contract around the optical
  // centre on contact. This retains the projected shape without a second camera or ZTest Always.
  void Fit(Transform rig,Vector3 offset,float radius,ref float amount,float dt,float depth=1){
   Vector3 tip=rig.localPosition+rig.localRotation*offset;
   float length=tip.magnitude;
   float factor=1;
   if(length>.02f){
    // Thin decorative parts on crates and shelves have no collider. Keep the pickup
    // gesture inside the near side of Miguel's capsule without changing its projection.
    factor=Mathf.Min(1,depth/length);
    int count=Physics.SphereCastNonAlloc(view.transform.position,radius,view.transform.TransformDirection(tip/length),
     torchHits,length+.06f,~0,QueryTriggerInteraction.Ignore);
    for(int i=0;i<count;i++){
     var hit=torchHits[i];
     if(hit.transform.IsChildOf(transform))continue;
     factor=Mathf.Min(factor,Mathf.Clamp01((hit.distance-.025f)/length));
    }
   }
   amount=factor<amount?factor:Mathf.MoveTowards(amount,factor,dt*2.6f);
   if(amount<.17f){rig.gameObject.SetActive(false);return;}
   rig.localPosition*=amount;rig.localScale=Vector3.one*amount;
  }

  void PresentKit(float dt){
   bool photo=photoArchive&&photoArchive.Aiming;
   bool occupied=Reading||diary;
   // Rest a switched-off torch below frame. The saved ready/off state
   // remains intact and F still brings it straight back with the light on.
   if(!occupied&&!photo&&lamp==LampMode.Ready&&Time.time-lastHandling>9)autoLower=true;
   bool lowered=occupied||photo||autoLower||hands&&hands.Carrying;
   bool lightOn=LampLit&&!lowered&&view.isActiveAndEnabled;
   if(torch&&torch.enabled!=lightOn){
    torch.enabled=lightOn;
    if(lightOn){
     // Performance59 budgets the other lights every half second. Avoid a
     // shadowless frame on switching on, including the first frame of a load.
     torch.shadows=View176.Active.shadows switch{0=>LightShadows.None,1=>LightShadows.Hard,_=>LightShadows.Soft};
     torch.intensity=.7f;torchProbeTime=0;
    }
   }
   if(occupied){CancelLampInput();runLatched=sprinting=false;turn=Vector2.zero;}
   float calm=Reduced?0:cameraMotion;
   float motion=strideBlend*calm;
   sway=Vector2.Lerp(sway,Vector2.ClampMagnitude(turn*.007f,.023f)*calm,1-Mathf.Exp(-dt*11));
   float bob=Mathf.Cos(gait*2)*.009f*motion*(1+sprintBlend*.36f);
   float breath=Mathf.Sin(breathPhase)*.004f*calm;
   // Leave room for both camera hands before raising the other implement.
   equip=Mathf.SmoothDamp(equip,LampEquipped&&!lowered&&photoEquip<.28f?1:0,ref equipVelocity,.115f,10,dt);
   photoEquip=Mathf.SmoothDamp(photoEquip,photo&&!occupied&&equip<.28f?1:0,ref photoVelocity,.12f,10,dt);
   float gesture=ReachPose(dt,photo||occupied);
   if(heldVisual){
    bool visible=equip>.015f;
    heldVisual.gameObject.SetActive(visible);
    if(visible){
     float low=1-Mathf.SmoothStep(0,1,equip);
     clearance=Mathf.MoveTowards(clearance,1-lampRoom,dt*6);
     float swing=low*(1-low)*4;
     heldVisual.localPosition=new Vector3(.196f+.046f*swing+.011f*Mathf.Sin(gait)*motion-sway.x-.036f*clearance,
      -.129f+breath+bob-sway.y-landingDip*calm-sprintBlend*.036f-gesture*.058f-low*.43f-clearance*.036f,.418f-.055f*low);
     heldVisual.localRotation=Quaternion.Euler(-7+sway.y*62+low*36+sprintBlend*9-clearance*15,
      -13+sway.x*70-16*clearance+13*swing,-11+Mathf.Sin(gait)*4*motion-16*low-8*clearance);
     Fit(heldVisual,Vector3.forward*.177f,.089f,ref lampRoom,dt);
     if(lampSlider)lampSlider.localPosition=Vector3.MoveTowards(lampSlider.localPosition,
      LampLit?Vector3.forward*.019f:Vector3.zero,dt*.18f);
     if(thumb&&lampSlider)thumb.localRotation=Quaternion.Euler(-lampSlider.localPosition.z*540,0,-4);
     loopPhase=Mathf.SmoothDamp(loopPhase,(Mathf.Sin(gait)*22*motion-sway.x*500+swing*12*calm),ref loopVelocity,.15f);
     if(lampLoop)lampLoop.localRotation=Quaternion.Euler(-12,7,-16+loopPhase);
    }
   }
   if(cameraVisual){
    bool visible=photoEquip>.015f;
    cameraVisual.gameObject.SetActive(visible);
    if(visible){
     float shot=Time.time-photoArchive.LastShutter;
     float low=1-Mathf.SmoothStep(0,1,photoEquip);
     shutterKick=Reduced?0:.011f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(shot/.19f));
     float wind=Mathf.SmoothStep(0,1,(shot-.12f)/.19f)-Mathf.SmoothStep(0,1,(shot-.36f)/.22f);
     if(strap){
      float inertia=calm*(motion*Mathf.Sin(gait-.57f)*8+wind*7-sway.x*330-low*10);
      leatherSwing=Mathf.SmoothDamp(leatherSwing,inertia,ref leatherSpeed,.125f,110,dt);
      strap.localRotation=Quaternion.Euler(0,0,leatherSwing*.31f);
     }
     float loaded=Campaign163.ExposureCount;
     if(!Reduced&&loaded>0&&!photoArchive.Capturing)loaded-=1-Mathf.SmoothStep(0,1,(shot-.12f)/.22f);
     if(counterNeedle)counterNeedle.localRotation=Quaternion.Euler(0,0,-10*loaded);
     if(rewindCrank)rewindCrank.localRotation=Quaternion.Euler(0,112*loaded-28,0);
     if(advanceLever)advanceLever.localRotation=Quaternion.Euler(0,-71*wind,0);
     if(shutterFinger){
      float squeeze=Mathf.SmoothStep(0,1,shot/.054f)-Mathf.SmoothStep(0,1,(shot-.108f)/.135f);
      shutterFinger.localRotation=Quaternion.Euler(8*squeeze,-5*wind,7*squeeze-4*wind);
      shutterFinger.localPosition=new(.133f,.03f-.0025f*squeeze+.002f*wind,.012f-.004f*wind);
     }
     float cradle=calm*Mathf.Sin(Mathf.PI*low);
     float frameClearance=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.78f,1,photoEquip));
     cameraVisual.localPosition=new Vector3(.008f-.035f*low-sway.x*.25f+.044f*cradle,
      -.158f-.093f*frameClearance-.39f*low-sway.y*.3f+bob*.14f-.012f*wind*calm,.462f-.04f*low-shutterKick-.054f*cradle-.014f*wind*calm);
     cameraVisual.localRotation=Quaternion.Euler(8-shutterKick*116+18*low+6*cradle,-2+sway.x*23+8*cradle+3*wind*calm,-1-15*low-4*wind*calm);
     Fit(cameraVisual,new Vector3(-.015f,.012f,.05f),.186f,ref cameraRoom,dt);
    }
   }
  }

  float ReachPose(float dt,bool hidden){
   int frame=InteractionFeedback1203.LastActionFrame;
   if(frame!=actionFrame&&frame>=Time.frameCount-1){
    actionFrame=frame;reach=1;
    action=InteractionFeedback1203.LastGrip;
    contact=view.transform.InverseTransformPoint(InteractionFeedback1203.LastPoint);
   }
   bool paper=action==Grip.Document,latch=action==Grip.Latch,lift=action==Grip.Lift;
   reach=hidden?0:Mathf.MoveTowards(reach,0,dt/(paper?.76f:lift?.68f:latch?.62f:.49f));
   float t=1-reach;
   float open=Mathf.SmoothStep(0,1,t/.36f);
   float close=Mathf.SmoothStep(0,1,(t-.53f)/.47f);
   float gesture=open*(1-close);
   Reaching=reachVisual&&gesture>.018f;
   if(!reachVisual)return 0;
   reachVisual.gameObject.SetActive(Reaching);
   if(!Reaching)return 0;
   float grip=Mathf.SmoothStep(0,1,(t-.26f)/.24f)*(1-Mathf.SmoothStep(0,1,(t-.78f)/.22f));
   float side=Mathf.Clamp(contact.x/Mathf.Max(.3f,contact.z),-.28f,.28f);
   float twist=latch?grip*29:paper?-18*grip:lift?24:0;
   reachVisual.localPosition=new Vector3(-.21f+(.109f+side*.19f)*gesture,
    -.36f+gesture*(.253f-(paper?.03f:0))+grip*(lift?.06f:paper?.025f:0),.265f+.139f*gesture-grip*(latch?.003f:.037f));
   reachVisual.localRotation=Quaternion.Euler(-16-gesture*(paper?4:11)+grip*9,20-gesture*7+side*20,-8+twist);
   if(fingers)fingers.localRotation=Quaternion.Euler(14*(1-gesture)+grip*(paper?21:latch?49:37),0,0);
   Fit(reachVisual,new Vector3(0,0,.147f),.087f,ref handRoom,dt,lift?.16f:1);
   return gesture;
  }
 }
}
