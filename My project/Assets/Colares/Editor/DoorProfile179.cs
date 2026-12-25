using System.Collections;
using System.Linq;
using UnityEngine;
using Unity.Profiling;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  // Sample the real Use binding over the first door, including delayed checkpoints.
  static IEnumerator Profile179(HouseDoor91 door){
   string[] tags={"Use","Arc","Store","Capture","Develop"};
   var recorders=tags.Select(t=>ProfilerRecorder.StartNew(ProfilerCategory.Scripts,"Door179."+t,1)).ToArray();
   using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",1);
   using var cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1);
   try{
    yield return 24;
    for(int i=0;i<5;i++){
     var panel=door.transform.Find("Door").GetComponent<BoxCollider>();
     eye.transform.LookAt(panel.bounds.center);
     var v=visitor.transform;
     var aim=panel.bounds.center;aim.y=v.position.y;v.LookAt(aim);
     eye.transform.LookAt(panel.bounds.center);
     typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x));
     yield return 10;
     Verify(InteractionFocus120.Target()==door,"Porta em foco "+i);
     var samples=new long[80,9];
     int count=System.GC.CollectionCount(0);
     for(int k=0;k<80;k++){
      if(k==8)KeyPress(K.E);
      if(k==10)KeyPress();
      yield return 0;
      samples[k,0]=(long)(Time.unscaledDeltaTime*1000000);
      samples[k,1]=cpu.LastValue/1000;
      samples[k,2]=gc.LastValue;
      for(int a=0;a<tags.Length;a++)samples[k,3+a]=recorders[a].LastValue/1000;
      samples[k,8]=System.GC.CollectionCount(0)-count;
     }
     var rows=new System.Text.StringBuilder();
     for(int k=0;k<80;k++){
      rows.Append("RC179F ").Append(i).Append(' ').Append(k);
      for(int a=0;a<9;a++)rows.Append(' ').Append(samples[k,a]);
      rows.AppendLine();
     }
     Debug.Log(rows.ToString());
     for(int j=0;j<90&&Campaign163.Pending;j++)yield return 1;
     Verify(!Campaign163.Pending&&System.IO.File.Exists(Campaign163.FileFor(0)),"Terminar checkpoint "+i);
     Verify(Mathf.Abs(Read<float>(door,"amount")-(1-i%2))<.12f,"Giro e batente "+i);
    }
   }finally{foreach(var r in recorders)r.Dispose();}
  }
 }
}