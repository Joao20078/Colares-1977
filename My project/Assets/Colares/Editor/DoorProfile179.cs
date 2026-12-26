using System.Collections;
using System.Linq;
using System.Collections.Generic;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using Unity.Profiling;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static string ReadDoorKey184(HouseDoor91 door)=>(string)typeof(Menu16).GetMethod("WorldId",
   System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,new object[]{"door",door.transform});
  // Sample the real Use binding over the first door, including delayed checkpoints.
  static IEnumerator Profile179(HouseDoor91 door){
   string[] tags={"Use","Arc","Store","Capture","Develop"};
   var recorders=tags.Select(t=>ProfilerRecorder.StartNew(ProfilerCategory.Scripts,"Door179."+t,1)).ToArray();
   using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame",1);
   using var cpu=ProfilerRecorder.StartNew(ProfilerCategory.Internal,"Main Thread",1);
   var extras=new List<ProfilerRecorder>();
   bool measure=Arg("-stability184");
   try{
    if(measure){
     var handles=new List<ProfilerRecorderHandle>();
     ProfilerRecorderHandle.GetAvailable(handles);
     var labels=new List<string>();
     foreach(var handle in handles){
      var desc=ProfilerRecorderHandle.GetDescription(handle);
      if(desc.Name is not ("PlayerLoop" or "EditorLoop" or "Gfx.WaitForPresentOnGfxThread" or
       "Gfx.WaitForRenderThread" or "Shader.CreateGPUProgram" or "Shader.Parse" or "GC.Collect" or
       "BehaviourUpdate" or "Physics.Simulate" or "Camera.Render" or "RenderPipelineManager.DoRenderLoop_Internal"
       or "WaitForJobGroupID" or "ScriptRunBehaviourUpdate" or "GC.Incremental.Collect"))continue;
      var extra=ProfilerRecorder.StartNew(desc.Category,desc.Name,1);
      if(extra.Valid){extras.Add(extra);labels.Add(desc.Name);}
      else extra.Dispose();
     }
     Debug.Log("RC184 marcadores "+string.Join(" ",labels));
    }
    if(measure)Debug.Log($"RC184 janela {Screen.width}x{Screen.height}, câmera {eye.pixelWidth}x{eye.pixelHeight}, passo={Time.captureDeltaTime} GPU={SystemInfo.graphicsDeviceName} CPU={SystemInfo.processorType}");
    yield return 24;
    var feedback=Object.FindAnyObjectByType<InteractionFeedback1203>();
    var pool=feedback?feedback.GetComponentsInChildren<AudioSource>():null;
    if(measure&&!Arg("-base184"))Verify(pool?.Length==4,"Quatro fontes prontas antes da maçaneta");
    for(int i=0;i<5;i++){
     var panel=door.transform.Find("Door").GetComponent<BoxCollider>();
     eye.transform.LookAt(panel.bounds.center);
     var v=visitor.transform;
     var aim=panel.bounds.center;aim.y=v.position.y;v.LookAt(aim);
     eye.transform.LookAt(panel.bounds.center);
     typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x));
     yield return 10;
     Verify(InteractionFocus120.Target()==door,"Porta em foco "+i);
     // captureDeltaTime controls the physics step. Use a monotonic wall
     // clock for elapsed time and retain the historical columns for RC179.
     var samples=new long[80,9+extras.Count];
     var watch=System.Diagnostics.Stopwatch.StartNew();
     double last=0;
     int count=System.GC.CollectionCount(0);
     for(int k=0;k<80;k++){
      if(k==8)KeyPress(K.E);
      if(k==10)KeyPress();
      yield return 0;
      double elapsed=watch.Elapsed.TotalMilliseconds;
      samples[k,0]=measure?(long)((elapsed-last)*1000):(long)(Time.unscaledDeltaTime*1000000);
      last=elapsed;
      samples[k,1]=cpu.LastValue/1000;
      samples[k,2]=gc.LastValue;
      for(int a=0;a<tags.Length;a++)samples[k,3+a]=recorders[a].LastValue/1000;
      samples[k,8]=System.GC.CollectionCount(0)-count;
      for(int j=0;j<extras.Count;j++)samples[k,9+j]=extras[j].LastValue/1000;
     }
     if(measure&&!Arg("-base184")){
      var current=feedback.GetComponentsInChildren<AudioSource>();
      Verify(current.Length==pool.Length&&pool.All(v=>current.Contains(v)),"Reutilização de fontes "+i);
     }
     if(measure)Debug.Log($"RC184 ciclo {i} alocadoMiB={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} monoMiB={UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()/1048576}");
     var rows=new System.Text.StringBuilder();
     for(int k=0;k<80;k++){
      rows.Append("RC179F ").Append(i).Append(' ').Append(k);
      for(int a=0;a<9+extras.Count;a++)rows.Append(' ').Append(samples[k,a]);
      rows.AppendLine();
     }
     Debug.Log(rows.ToString());
     for(int j=0;j<90&&Campaign163.Pending;j++)yield return 1;
     Verify(!Campaign163.Pending&&System.IO.File.Exists(Campaign163.FileFor(0)),"Terminar checkpoint "+i);
     Verify(Mathf.Abs(Read<float>(door,"amount")-(1-i%2))<.12f,"Giro e batente "+i);
     if(measure){
      var snap=Campaign163.Slot(0);
      var entry=snap.objects.Single(x=>x.id==ReadDoorKey184(door));
      Verify((entry.state>=1001)==(i%2==0),"Intenção da porta no checkpoint "+i);
      Debug.Log($"RC184 instantâneo {i} folha={entry.state} objetos={snap.objects.Length} bytes={new System.IO.FileInfo(Campaign163.FileFor(0)).Length}");
     }
    }
   }finally{foreach(var r in extras)r.Dispose();foreach(var r in recorders)r.Dispose();}
  }
 }
}