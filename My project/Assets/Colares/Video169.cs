using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Colares {
 public sealed partial class Menu16 {
  // Keep fractional refresh rates intact, including 60000/1001. Never pair a
  // resolution with a rate advertised for a different display size.
  readonly struct Output {
   public readonly int w,h;
   public readonly FullScreenMode mode;
   public readonly RefreshRate hz;
   public Output(int width,int height,FullScreenMode window,RefreshRate rate){
    w=width;h=height;mode=window;hz=rate;
   }
   public bool Exclusive=>mode==FullScreenMode.ExclusiveFullScreen;
   public bool Same(Output other)=>w==other.w&&h==other.h&&mode==other.mode&&
    (!Exclusive||Math.Abs(hz.value-other.hz.value)<.001);
   public string Pixels=>w+" × "+h;
   public string ModeName=>M(Exclusive?"full":mode==FullScreenMode.Windowed?"framed":"borderless");
   public string Frequency=>Exclusive&&hz.numerator>0?hz.value.ToString("0.##")+" Hz":M("desktop");
  }
  static readonly FullScreenMode[] windows={FullScreenMode.ExclusiveFullScreen,FullScreenMode.FullScreenWindow,FullScreenMode.Windowed};
  static readonly int[] caps={-1,30,40,45,60,72,75,90,120,144,165,180,240};
  Resolution[] supported;
  readonly List<Vector2Int> sizes=new();
  Output proposed,rollback;
  int fps;
  bool sync,assist,preview;
  float strength,worldScale;
  double revertAt;
  const int DisplayTrial=169;

  static Output LiveOutput(){
   var current=Screen.currentResolution;
   return new Output(Screen.width,Screen.height,Screen.fullScreenMode,current.refreshRateRatio);
  }
  void EnumerateVideo(){
   supported=Screen.resolutions.Where(r=>r.width>0&&r.height>0)
    .OrderBy(r=>r.width).ThenBy(r=>r.height).ThenBy(r=>r.refreshRateRatio.value).ToArray();
   sizes.Clear();
   foreach(var r in supported){
    var s=new Vector2Int(r.width,r.height);
    if(sizes.Count==0||sizes[^1]!=s)sizes.Add(s);
   }
   if(sizes.Count==0)sizes.Add(new Vector2Int(Screen.currentResolution.width,Screen.currentResolution.height));
  }
  Output Match(int w,int h,FullScreenMode mode,double rate){
   if(Array.IndexOf(windows,mode)<0)mode=FullScreenMode.FullScreenWindow;
   if(!sizes.Contains(new Vector2Int(w,h))){
    w=Screen.currentResolution.width;h=Screen.currentResolution.height;
    if(!sizes.Contains(new Vector2Int(w,h))){w=sizes[^1].x;h=sizes[^1].y;}
   }
   var best=Screen.currentResolution.refreshRateRatio;
   double distance=double.MaxValue;
   foreach(var r in supported){
    if(r.width!=w||r.height!=h||r.refreshRateRatio.denominator==0)continue;
    double diff=Math.Abs(r.refreshRateRatio.value-rate);
    if(diff<distance){best=r.refreshRateRatio;distance=diff;}
   }
   return new Output(w,h,mode,best);
  }
  void ReadVideo(bool reset){
   EnumerateVideo();
   var desktop=Screen.currentResolution;
   var live=LiveOutput();
   var fallback=PlayerPrefs.GetInt("Colares.Fullscreen",Screen.fullScreen?1:0)==0?
    FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
   var mode=reset?FullScreenMode.FullScreenWindow:(FullScreenMode)PlayerPrefs.GetInt("Colares.Window",(int)fallback);
   int w=PlayerPrefs.GetInt("Colares.Width"),h=PlayerPrefs.GetInt("Colares.Height");
   // A legacy fullscreen flag has no selected pixel size. Reusing a small
   // startup window stretches the entire swap chain, even the overlay UI.
   if(reset||w<=0||h<=0){
    w=live.w;h=live.h;
    if(mode==FullScreenMode.FullScreenWindow){
     w=desktop.width;h=desktop.height;
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
     var monitor=Screen.mainWindowDisplayInfo;
     if(monitor.width>0&&monitor.height>0){w=monitor.width;h=monitor.height;}
#endif
    }
   }
   proposed=reset?Match(w,h,mode,desktop.refreshRateRatio.value):
    Match(w,h,mode,
     (double)PlayerPrefs.GetInt("Colares.HzN",(int)desktop.refreshRateRatio.numerator)/
      Math.Max(1,PlayerPrefs.GetInt("Colares.HzD",(int)desktop.refreshRateRatio.denominator)));
   fps=reset?-1:PlayerPrefs.GetInt("Colares.Fps",-1);
   if(Array.IndexOf(caps,fps)<0)fps=-1;
   sync=!reset&&PlayerPrefs.GetInt("Colares.Sync",0)!=0;
   strength=reset?1:Mathf.Clamp01(PlayerPrefs.GetFloat("Colares.PsxStrength",1));
   worldScale=reset?1:Mathf.Clamp(PlayerPrefs.GetFloat("Colares.WorldScale",1),.5f,1.5f);
   assist=reset||PhotoArchive45.Guides;
  }
  static void SetOutput(Output output){
   // Game view size belongs to the Editor, never switch the developer's monitor.
   if(Application.isEditor)return;
   if(output.Exclusive&&output.hz.numerator!=0&&output.hz.denominator!=0)
    Screen.SetResolution(output.w,output.h,output.mode,output.hz);
   else Screen.SetResolution(output.w,output.h,output.mode);
  }
  void FrameRate(){
   QualitySettings.vSyncCount=sync?1:0;
   Application.targetFrameRate=sync?-1:fps;
  }
  void StartVideo(){
   ReadVideo(false);FrameRate();
   if(PlayerPrefs.HasKey("Colares.Width")||PlayerPrefs.HasKey("Colares.Fullscreen")||
      proposed.mode==FullScreenMode.FullScreenWindow&&!proposed.Same(LiveOutput()))SetOutput(proposed);
  }
  void CycleOutput(int row,int delta){
   int Next(int index,int count)=>(index+delta+count)%count;
   var d=proposed;
   if(row==0){
    var size=sizes[Next(sizes.IndexOf(new Vector2Int(d.w,d.h)),sizes.Count)];
    proposed=Match(size.x,size.y,d.mode,d.hz.value);
   }
   if(row==1)proposed=new Output(d.w,d.h,windows[Next(Array.IndexOf(windows,d.mode),windows.Length)],d.hz);
   if(row==2&&d.Exclusive){
    var rates=supported.Where(r=>r.width==d.w&&r.height==d.h&&r.refreshRateRatio.denominator>0)
     .Select(r=>r.refreshRateRatio).ToArray();
    if(rates.Length>0)proposed=new Output(d.w,d.h,d.mode,rates[Next(Array.FindIndex(rates,r=>r.Equals(d.hz)),rates.Length)]);
   }
   if(row==3){fps=caps[Next(Array.IndexOf(caps,fps),caps.Length)];sync=false;}
   if(row==4)sync=!sync;
   if(row==5)quality=Next(quality,QualitySettings.names.Length);
   if(row==6)filter=Next(filter,3);
   if(row==10)snap=!snap;
  }
  Output original;
  bool TryDisplay(){
   if(proposed.Same(original))return false;
   rollback=LiveOutput();
   preview=true;revertAt=Time.realtimeSinceStartupAsDouble+15;
   Ask(DisplayTrial);SetOutput(proposed);
   return true;
  }
  void RevertDisplay(){
   if(!preview)return;
   preview=false;SetOutput(rollback);
   proposed=original;confirmation=0;selection=priorRow;drag=-1;
   targets.Clear();
  }
  void StoreVideo(){
   if(!original.Same(proposed)){
    PlayerPrefs.SetInt("Colares.Width",proposed.w);
    PlayerPrefs.SetInt("Colares.Height",proposed.h);
    PlayerPrefs.SetInt("Colares.Window",(int)proposed.mode);
    PlayerPrefs.SetInt("Colares.Fullscreen",proposed.mode==FullScreenMode.Windowed?0:1);
    PlayerPrefs.SetInt("Colares.HzN",(int)proposed.hz.numerator);
    PlayerPrefs.SetInt("Colares.HzD",(int)proposed.hz.denominator);
   }
   PlayerPrefs.SetInt("Colares.Fps",fps);
   PlayerPrefs.SetInt("Colares.Sync",sync?1:0);
   PlayerPrefs.SetFloat("Colares.WorldScale",worldScale);
   PlayerPrefs.SetFloat("Colares.PsxStrength",strength);
   PlayerPrefs.SetInt("Colares.PhotoHelp",assist?1:0);
   FrameRate();
  }
  void OutputDialog(){
   float x=(width-662)*.5f,y=height*.5f-124;
   Paint(new(x,y,662,248),coal);
   Paint(new(x,y,662*Mathf.Clamp01((float)(revertAt-Time.realtimeSinceStartupAsDouble)/15),4),gold);
   Type(new(x+24,y+16,614,62),M("keep"),26,cream,Middle,true);
   Type(new(x+24,y+81,614,34),proposed.Pixels+"   ·   "+proposed.ModeName+"   ·   "+proposed.Frequency,19,gold,Middle);
   Type(new(x+24,y+119,614,38),M("revert")+"  "+Mathf.Max(0,Mathf.CeilToInt((float)(revertAt-Time.realtimeSinceStartupAsDouble)))+" s",18,ash,Middle);
   Action(new(x+44,y+171,274,50),M("yes"),0);
   Action(new(x+344,y+171,274,50),M("cancel"),1);
  }
 }
}
