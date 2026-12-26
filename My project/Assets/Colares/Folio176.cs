using UnityEngine;
using static Colares.Controls159;
namespace Colares {
 // A single family of paper, typography and colours for the canvas and the field overlays.
 internal static class Folio176 {
  internal static readonly Color Coal=new Color32(28,26,22,255),Tea=new Color32(216,195,157,255),
   Wood=new Color32(89,64,44,255),Amber=new Color32(195,146,69,255),Olive=new Color32(66,75,54,255);
  static Texture2D cover,leaf,clip,chart,head;
  static Font typewriter,hand;
  static Texture2D Stock(string name)=>Resources.Load<Texture2D>("Colares/Folio176/"+name);
  internal static Texture2D Cover=>cover?cover:cover=Stock("Couro");
  internal static Texture2D Page=>leaf?leaf:leaf=Stock("Papel");
  internal static Texture2D Clip=>clip?clip:clip=Stock("Clipe");
  internal static Texture2D Map=>chart?chart:chart=Stock("Cartografia");
  internal static Texture2D Head=>head?head:head=Stock("Letreiro");
  internal static Font Script=>Lex.Asian||Lex.Language==6?Lex.Face(Lex.Language):
    hand?hand:hand=Font.CreateDynamicFontFromOSFont(new[]{"Segoe Print","Segoe Script","Georgia"},23);
  internal static Font Type=>Lex.Asian?Lex.Face(Lex.Language):typewriter?typewriter:
    typewriter=Font.CreateDynamicFontFromOSFont(new[]{"Courier New","Consolas"},23);
  internal static void Paper(Rect r,bool reverse=false){
   if(Page)GUI.DrawTextureWithTexCoords(r,Page,reverse?new Rect(1,0,-1,1):new Rect(0,0,1,1));
   else RetroPrompt143.Ink(r,Tea);
  }
  internal static void Pin(Rect r){
   if(Clip)GUI.DrawTexture(new Rect(r.xMax-46,r.y-12,33,68),Clip,ScaleMode.ScaleToFit);
  }
 }

 // Options are copied into a draft while a settings page is open.
 internal struct View176 {
  public float fov,brightness,warp,distance,subtitleBg,readingSpeed,captionScale;
  public int shadows;
  public bool invert,subtitles,goals,holdLine;
  public static View176 Active {get;private set;}
  const string Key="Colares.Print176";
  public static View176 Standard=>new(){fov=67,brightness=1,warp=.15f,distance=180,shadows=2,subtitles=true,subtitleBg=1,readingSpeed=1,captionScale=1,goals=true};
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  static void Load(){
   var settings=Standard;
   var text=PlayerPrefs.GetString(Key,"");
   if(!string.IsNullOrEmpty(text)){
    try{
     var v=JsonUtility.FromJson<View176>(text);
     if(v.fov>=50&&v.fov<=95&&v.distance>=100&&v.distance<=280&&v.brightness>=.6f&&v.brightness<=1.4f)
     {
      if(!(v.readingSpeed>=.5f&&v.readingSpeed<=1.5f))v.readingSpeed=1;
      if(!(v.captionScale>=.8f&&v.captionScale<=1.6f))v.captionScale=1;
      settings=v;
     }
    }catch(System.ArgumentException){Debug.LogWarning("Preferências de exibição inválidas.");}
   }
   Active=settings;
  }
  public void Apply(Camera player){
   Active=this;PlayerPrefs.SetString(Key,JsonUtility.ToJson(this));
   if(player){player.fieldOfView=fov;player.farClipPlane=distance;}
  }
 }
 public sealed partial class Menu16 {
  View176 draft;
  int videoStart;
  void More(int row,int step,float at){
   float Slide(float v,float a,float b,float by)=>Mathf.Clamp(at>=0?Mathf.Lerp(a,b,at):v+by*step,a,b);
   switch(row){
    case 11:draft.fov=Mathf.Round(Slide(draft.fov,50,95,1));break;
    case 12:draft.brightness=Slide(draft.brightness,.6f,1.4f,.05f);break;
    case 13:draft.shadows=(draft.shadows+4+step)%4;break;
    case 14:draft.distance=Mathf.Round(Slide(draft.distance,100,280,10));break;
    case 15:draft.warp=Slide(draft.warp,0,1,.05f);break;
   }
  }
  void Edge(Rect r,Color tint,float thick=1){
   thick=Mathf.Max(1f/unit,thick);
   Paint(new(r.x,r.y,r.width,thick),tint);Paint(new(r.x,r.yMax-thick,r.width,thick),tint);
   Paint(new(r.x,r.y,thick,r.height),tint);Paint(new(r.xMax-thick,r.y,thick,r.height),tint);
  }
  void VideoLeaf(int direction){
   videoStart=direction<0?0:8;selection=videoStart;drag=-1;
  }
  void Dip(){
   if(tab!=0||page!=3||confirmation!=0||Pad||UnityEngine.InputSystem.Mouse.current==null)return;
   float wheel=UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y;
   if(wheel!=0)VideoLeaf(wheel>0?-1:1);
  }
 }
}
