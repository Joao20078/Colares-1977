using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Colares {
 public sealed partial class PhotoArchive45 {
  // The flash is part of the photographed world. No white full-screen overlay.
  Light bulb;
  bool submitted;
  double fired=-10;
  void Fire(){
   LastShutter=Time.time;
   AmbientSound130.Play(AmbientSound130.Cue.Obturador,AmbientSound130.Bus.Efeitos,
    view.transform.position,.64f,false,1+(Campaign163.ExposureCount%3-1)*.013f);
   if(AmbientSound130.ReduceFlashes)return;
   if(!bulb){
    bulb=new GameObject("Refletor de sapata").AddComponent<Light>();
    bulb.transform.SetParent(view.transform,false);
    bulb.transform.localPosition=new(-.09f,.055f,.055f);
    bulb.type=LightType.Spot;
    bulb.color=new Color(1,.91f,.75f);
    bulb.shadows=LightShadows.None;
    bulb.renderMode=LightRenderMode.ForcePixel;
    bulb.range=11.5f;bulb.spotAngle=87;bulb.innerSpotAngle=43;
   }
   fired=Time.unscaledTimeAsDouble;
   bulb.enabled=true;
  }
  void LateUpdate(){
   if(!bulb||!bulb.enabled)return;
   float age=(float)(Time.unscaledTimeAsDouble-fired);
   if(age>=.125f||!aiming||Time.timeScale<=0||AmbientSound130.ReduceFlashes||!view||!view.enabled){
    bulb.enabled=false;return;
   }
   float power=Mathf.Lerp(2.2f,26,Mathf.InverseLerp(.5f,4.7f,framing==Exposure.Ready?detailDepth:focusDepth));
   bulb.intensity=power*Mathf.Exp(-age*33);
  }
  void OnDestroy(){
   if(bulb)Destroy(bulb.gameObject);
   if(trace)Destroy(trace);
  }

  // At most one readback. Keep a cropped copy alive until the driver is done,
  // even when a resize or leaving the finder releases RetroDisplay's surface.
  // The driver and PNG worker lease this pair for one frame at a time.
  // Keep the two buffers for a series of shots, release them when the camera lowers.
  sealed class FilmBuffer {
   public readonly byte[] rgba,rgb;
   public FilmBuffer(int count){rgba=new byte[4*count];rgb=new byte[3*count];}
#if UNITY_EDITOR
   public long queue,read,encode,write;
#endif
  }
  FilmBuffer buffer;
  static Task<byte[]> ReadFilm(RenderTexture source,Rect crop,int width,int height,byte[] leased){
   var film=RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
   var previous=RenderTexture.active;
   bool deferred=false;
   try{
    // GetTemporary may return a lazy surface before its first bind on D3D11.
    if(!film||(!film.IsCreated()&&!film.Create()))throw new IOException("Film surface");
    Graphics.Blit(source,film,crop.size,crop.position);
    if(SystemInfo.supportsAsyncGPUReadback){
     var done=new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
     AsyncGPUReadback.Request(film,0,TextureFormat.RGBA32,request=>{
      try{
       if(request.hasError)throw new IOException("GPU readback");
       request.GetData<byte>().CopyTo(leased);
       done.TrySetResult(leased);
      }catch(Exception e){done.TrySetException(e);}
      finally{RenderTexture.ReleaseTemporary(film);}
     });
     deferred=true;
     return done.Task;
    }
    // Older graphics drivers still use the same bounded, off-screen crop.
    RenderTexture.active=film;
    var image=new Texture2D(width,height,TextureFormat.RGBA32,false);
    try{
     image.ReadPixels(new Rect(0,0,width,height),0,0,false);
     image.GetRawTextureData<byte>().CopyTo(leased);
     return Task.FromResult(leased);
    }finally{Destroy(image);}
   }finally{
    RenderTexture.active=previous;
    if(!deferred&&film)RenderTexture.ReleaseTemporary(film);
   }
  }

  // Create the primary with an atomic rename. Both copies are fully flushed.
  // A full disk on the second write must not cancel a successful exposure.
  static void Publish(string file,byte[] png,bool repair=false){
   string tmp=file+".part";
   using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
    try{stream.Write(png,0,png.Length);stream.Flush(true);}
    catch{stream.Close();File.Delete(tmp);throw;}
   }
   try{
    if(repair&&File.Exists(file))File.Replace(tmp,file,null);
    else File.Move(tmp,file);
   }finally{if(File.Exists(tmp))File.Delete(tmp);}
  }
  static async Task<bool> WriteFrame(Task<byte[]> readback,FilmBuffer lease,string file,int w,int h,Vector2 aim,bool river,int signal){
   var rgba=await readback.ConfigureAwait(false);
#if UNITY_EDITOR
   lease.read=System.Diagnostics.Stopwatch.GetTimestamp();
#endif
   if(rgba.Length!=w*h*4)throw new IOException("Incomplete readback");
   var rgb=lease.rgb;
   for(int i=0,p=0;i<rgba.Length;i+=4){
    rgb[p++]=rgba[i];rgb[p++]=rgba[i+1];rgb[p++]=rgba[i+2];
   }
   if(river)Afterimage(rgb,w,h,aim);
   else if(signal==48)ThirdContact(rgb,w,h,aim);
   var png=ImageConversion.EncodeArrayToPNG(rgb,UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8_UNorm,(uint)w,(uint)h);
   if(png==null||png.Length==0)throw new IOException("PNG");
#if UNITY_EDITOR
   lease.encode=System.Diagnostics.Stopwatch.GetTimestamp();
#endif
   Directory.CreateDirectory(Path.GetDirectoryName(file));
   Publish(file,png);
   try{Publish(file+".bak",png);return true;}
   catch(IOException){return false;}
   catch(UnauthorizedAccessException){return false;}
#if UNITY_EDITOR
   finally{lease.write=System.Diagnostics.Stopwatch.GetTimestamp();}
#endif
  }

  // Bound legacy PNGs before asking the native decoder to allocate. Verify chunks
  // including IDAT, so a torn primary cannot displace a valid backup.
  static readonly uint[] crcTable=CrcTable();
  static uint[] CrcTable(){
   var table=new uint[256];
   for(uint i=0;i<256;i++){
    uint c=i;
    for(int j=0;j<8;j++)c=(c&1)==0?c>>1:0xedb88320u^(c>>1);
    table[i]=c;
   }
   return table;
  }
  static bool Intact(byte[] png){
   uint Word(int p)=>(uint)(png[p]<<24|png[p+1]<<16|png[p+2]<<8|png[p+3]);
   if(png.Length<57||Word(0)!=0x89504e47||Word(4)!=0x0d0a1a0a||Word(8)!=13||Word(12)!=0x49484452)return false;
   uint w=Word(16),h=Word(20);
   if(w==0||h==0||w>8192||h>8192||w*h>16777216)return false;
   bool data=false;
   for(int i=8;i<=png.Length-12;){
    uint length=Word(i),tag=Word(i+4);
    if(length>png.Length-i-12)return false;
    int end=i+8+(int)length;
    uint crc=uint.MaxValue;
    for(int j=i+4;j<end;j++)crc=crcTable[(crc^png[j])&255]^(crc>>8);
    if(~crc!=Word(end))return false;
    if(tag==0x49444154)data=true;
    if(tag==0x49454e44)return data&&length==0;
    i=end+4;
   }
   return false;
  }
  static byte[] ReadVerified(string file){
   if(!File.Exists(file))return null;
   using var input=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read);
   if(input.Length<57||input.Length>48*1024*1024)return null;
   using var reader=new BinaryReader(input);
   byte[] png=reader.ReadBytes((int)input.Length);
   return Intact(png)?png:null;
  }
  static Texture2D Decode(string file){
   for(int i=0;i<2;i++){
    Texture2D image=null;
    try{
     byte[] png=ReadVerified(i==0?file:file+".bak");
     if(png==null)continue;
     image=new Texture2D(2,2,TextureFormat.RGBA32,false);
     if(image.LoadImage(png,true)){
      image.filterMode=FilterMode.Point;
      if(i==1){
       try{Publish(file,png,true);}
       catch(Exception e){Debug.LogWarning("Colares / cópia legível, reparo adiado. "+e.Message);}
      }
      return image;
     }
    }catch(Exception e){Debug.LogWarning(e.Message);}
    if(image)Destroy(image);
   }
   return null;
  }

  // A contact print is developed only under Miguel's loupe. The marker is tied
  // to a particular filename and campaign, not to the current locale or roll order.
  const int Seen=1<<24;
  static string DetailKey(string path)=>"Colares.Detail35."+Path.GetFileName(path);
  static void StoreDetail(string path,Vector2 point){
   int x=Mathf.RoundToInt(Mathf.Clamp01(point.x)*4095);
   int y=Mathf.RoundToInt(Mathf.Clamp01(1-point.y)*4095);
   Campaign163.SetInt(DetailKey(path),x|(y<<12));
  }
  int Detail(int i)=>i>=0&&i<files.Count?Campaign163.GetInt(DetailKey(files[i])):0;
  string developing;
  float began;
  Vector2 leftShift,rightShift;
  Texture2D trace;
  internal bool HasPrint=>album&&Prints>0&&(selected==files.Count||preview);
  internal void Examine(float zoom){
   leftShift=rightShift=Vector2.zero;
   if(!HasPrint||zoom<=1)return;
   void Inspect(int index){
    int detail=Detail(index);
    if(detail==0||(detail&Seen)!=0)return;
    developing=files[index];began=Time.unscaledTime;
    Campaign163.SetInt(DetailKey(developing),detail|Seen);
   }
   Inspect(selected);
   if(comparing)Inspect(partner);
  }

  // Four tiny contact masks, with a fixed grain pattern. No new scene camera,
  // photograph copy or readback is needed to examine either page of the book.
  static Texture2D Emulsion(){
   const int side=96;
   var pixels=new Color32[side*side*4];
   var noise=new System.Random(1977);
   float Oval(float x,float y,float rx,float ry)=>1-x*x/(rx*rx)-y*y/(ry*ry);
   for(int i=0;i<4;i++)for(int y=0;y<side;y++)for(int x=0;x<side;x++){
    float u=(x-48)/48f,v=(y-48)/48f;
    float grain=(float)noise.NextDouble();
    float light=0,mask=0;
    if(i==1){
     // A turned head and a narrow shoulder, broken up by the bamboo reeds.
     float profile=Mathf.Max(Oval(u-.025f,v-.499f,.138f,.189f),Oval(u,v-.296f,.082f,.123f));
     profile=Mathf.Max(profile,Oval(u+.037f,v+.34f,.33f,.62f));
     profile=Mathf.Max(profile,Oval(u-.11f,v-.01f,.212f,.233f));
     light=Mathf.Exp(-Mathf.Abs(profile)*3)*.56f;
     mask=profile>0?.75f:0;
     if((x+2)%15<3||v<-.67f)continue;
    }else if(i==2){
     // Salt print of the palm and five fingers on the empty pan.
     float finger=Oval(u,v+.18f,.303f,.34f);
     for(int j=0;j<4;j++){
      float axis=(j-1.5f)*.145f;
      finger=Mathf.Max(finger,Oval(u-axis*(1+v*.66f),v-.291f,.055f,.43f-.053f*Mathf.Abs(j-1)));
     }
     finger=Mathf.Max(finger,Oval(u-.37f-.55f*v,v+.03f,.082f,.272f));
     if(finger<0||Mathf.Abs(v+.17f+.24f*u)<.022f)continue;
     light=.23f+.41f*(1-finger);
    }else{
     // The same nick on the bow. At the salting rack only its reflection
     // survives. In the chapel print the hull lies across dry ground.
     if(i==0){v=-v-.08f;u+=Mathf.Sin(y*1.48f)*.067f;if(y%4==1)continue;}
     if(Mathf.Abs(u)>.91f)continue;
     float lip=-.07f+.28f*u*u+.035f*u;
     if(v<lip&&v>lip-.165f*(1-u*u))mask=.93f;
     if(Mathf.Abs(v-lip)<.022f&&(u<.57f||u>.66f))light=.89f;
     if(Mathf.Abs(u-.07f-.41f*v)<.023f&&v>-.46f&&v<.53f)light=.72f;
     if(v<-.3f&&v>-.48f&&Mathf.Abs(u-.07f-.41f*v)<.048f)light=.49f;
     if(Mathf.Abs(u)<.68f&&v<-.3f&&v>-.5f&&y%3==1)light+=grain*.19f;
    }
    if(light+mask<=0)continue;
    var c=Color.Lerp(new Color(.024f,.047f,.056f),new Color(.93f,.87f,.65f),Mathf.Clamp01(light*2.3f));
    c.a=Mathf.Clamp01((light+mask)*(.42f+.63f*grain));
    pixels[x+i*side+y*side*4]=c;
   }
   var atlas=new Texture2D(side*4,side,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
   atlas.SetPixels32(pixels);atlas.Apply(false,true);return atlas;
  }
  void Study(int index,Texture2D image,Rect r,float zoom,ref Vector2 shift){
   if(!image||r.width<24||r.height<24)return;
   int detail=Detail(index),plate=Plate(index);
   bool latent=(detail&Seen)!=0&&plate>=0&&plate<4;
   Vector2 spot=latent?new((detail&4095)/4095f,((detail>>12)&4095)/4095f):new(.5f,.5f);
   float size=plate==0||plate==3?.48f:.34f;
   float margin=size*.5f+.008f;
   spot.x=Mathf.Clamp(spot.x+(plate==1?-.115f:plate==0?.084f:0),margin*.667f,1-margin*.667f);
   spot.y=Mathf.Clamp(spot.y+(plate==3||plate==0?.19f:plate==1?-.06f:0),margin,1-margin);
   GUI.BeginGroup(r);
   var ev=Event.current;
   float z=Mathf.Max(1,zoom);
   if(z==1)shift=Vector2.zero;
   if(z>1&&ev.type==EventType.MouseDrag&&ev.button==0&&new Rect(Vector2.zero,r.size).Contains(ev.mousePosition)){
    shift+=ev.delta;ev.Use();
   }
   float width=Mathf.Min(r.width-18,(r.height-18)*image.width/image.height)*z;
   float height=width*image.height/image.width;
   float Offset(float pos,float len,float page,ref float drag){
    float limit=Mathf.Max(0,(len-page)*.5f);
    float center=Mathf.Clamp((.5f-pos)*len,-limit,limit);
    drag=Mathf.Clamp(drag,-limit-center,limit-center);
    return (page-len)*.5f+center+drag;
   }
   var bounds=new Rect(Offset(spot.x,width,r.width,ref shift.x)-9,Offset(spot.y,height,r.height,ref shift.y)-9,width+18,height+18);
   var card=DevelopCard(image,bounds);
   if(latent&&ev.type==EventType.Repaint){
    if(!trace)trace=Emulsion();
    float span=card.height*size;
    var position=card.position+Vector2.Scale(card.size,spot)-Vector2.one*(span*.5f);
    var color=GUI.color;
    float fade=Controls159.Reduced||files[index]!=developing?1:Mathf.SmoothStep(0,1,(Time.unscaledTime-began)/.82f);
    GUI.color=new Color(color.r,color.g,color.b,color.a*fade);
    GUI.DrawTextureWithTexCoords(new Rect(position,Vector2.one*span),trace,new Rect(.25f*plate,0,.25f,1));
    GUI.color=color;
   }
   if(z==1)Folio176.Pin(card);
   GUI.EndGroup();
  }
 }
}
