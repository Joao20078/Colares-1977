using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using static Colares.Controls159;

namespace Colares {
 public sealed partial class Menu16 {
  Canvas screen;
  CanvasGroup sheet;
  RectTransform plane;
  Font serif;
  Texture2D shade,mark;
  readonly List<Graphic> pool=new();
  readonly List<(Rect box,int row,int kind)> targets=new();
  int used,drag=-1;
  float width,height,unit,cursor=-1;
  Vector2 lastPointer;
  static readonly Color cream=new(.99f,.934f,.791f),gold=new(1,.69f,.319f),ash=new(.736f,.773f,.71f),
   coal=new(.025f,.048f,.047f,.98f),lit=new(.158f,.211f,.178f),dim=new(.057f,.086f,.083f);
  const TextAnchor Left=TextAnchor.MiddleLeft,Middle=TextAnchor.MiddleCenter,Right=TextAnchor.MiddleRight;
  static readonly string[] homeKeys={"new","continue","settings","credits","exit"};
  static readonly string[] pauseKeys={"resume","load","save","settings","keys","main","exit"};
  static readonly string[] tabs={"video","audio","control","game","access","language"};
  static string M(string key)=>Lex.T("Menu."+key);
  void InitScreen(){
   var stock=Resources.Load<Shader>("Colares/Noite164");
   if(stock&&stock.isSupported)nightPrint=new Material(stock);
   var root=new GameObject("Sombra Games",typeof(RectTransform),typeof(Canvas));
   screen=root.GetComponent<Canvas>();screen.renderMode=RenderMode.ScreenSpaceOverlay;screen.sortingOrder=300;screen.pixelPerfect=true;
   var group=new GameObject("Colares 1977",typeof(RectTransform),typeof(CanvasGroup));
   sheet=group.GetComponent<CanvasGroup>();plane=(RectTransform)group.transform;
   plane.SetParent(root.transform,false);plane.anchorMin=plane.anchorMax=plane.pivot=Vector2.up;
   serif=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},84);
   mark=Resources.Load<Texture2D>("Colares/SombraGames");
   shade=new Texture2D(256,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
   for(int i=0;i<256;i++)shade.SetPixel(i,0,new Color(.007f,.027f,.028f,.97f-.95f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.11f,.81f,i/255f))));
   shade.Apply(false,true);
  }
  // Retain the Canvas and recycle its graphics. Hit testing uses the same logical
  // rectangles and Input System actions, without introducing another EventSystem.
  T Part<T>(Rect r,Color color) where T:Graphic {
   if(used==pool.Count||pool[used] is not T){
    int i=used+1;while(i<pool.Count&&pool[i] is not T)i++;
    T next;
    if(i<pool.Count){next=(T)pool[i];pool.RemoveAt(i);}
    else{
     var go=new GameObject(typeof(T).Name,typeof(RectTransform),typeof(CanvasRenderer),typeof(T));
     next=go.GetComponent<T>();next.raycastTarget=false;
     var t=next.rectTransform;t.SetParent(plane,false);t.anchorMin=t.anchorMax=t.pivot=Vector2.up;
    }
    next.rectTransform.SetSiblingIndex(used);pool.Insert(used,next);
   }
   var g=(T)pool[used++];
   if(!g.enabled)g.enabled=true;
   g.color=color;var tr=g.rectTransform;
   // Rasterize dynamic fonts at the physical size. Snap both edges so a
   // fractional user scale cannot interpolate a label between two pixels.
   float x=Mathf.Round(r.x*unit),y=Mathf.Round(r.y*unit);
   tr.anchoredPosition=new Vector2(x,-y);
   tr.sizeDelta=new Vector2(Mathf.Round(r.xMax*unit)-x,Mathf.Round(r.yMax*unit)-y);return g;
  }
  void Paint(Rect r,Color color,Texture texture=null){
   var img=Part<RawImage>(r,color);
   // RawImages are pooled across pages, including studio artwork and settings.
   img.material=texture&&texture==backdropTexture?nightPrint:null;
   img.texture=texture?texture:Texture2D.whiteTexture;
   img.uvRect=new Rect(0,0,1,1);
  }
  void Type(Rect r,string words,int pt,Color tone,TextAnchor align=Left,bool display=false,int lang=-1){
   var txt=Part<Text>(r,tone);
   lang=lang<0?Lex.Language:lang;
   txt.font=display&&lang<7?serif:Lex.Face(lang);
   txt.supportRichText=false;txt.alignment=align;
   txt.fontStyle=display?FontStyle.Bold:FontStyle.Normal;
   txt.horizontalOverflow=HorizontalWrapMode.Wrap;txt.verticalOverflow=VerticalWrapMode.Truncate;
   txt.resizeTextForBestFit=true;
   int size=display?pt:Mathf.RoundToInt(pt*Mathf.Clamp(TextScale,1,1.32f));
   size=Mathf.Max(1,Mathf.RoundToInt(size*unit));
   txt.fontSize=size;txt.resizeTextMinSize=Mathf.Min(Mathf.Max(1,Mathf.RoundToInt(13*unit)),size);txt.resizeTextMaxSize=size;
   txt.text=Lex.Show(words);
  }
  void Logo(float y,float height,float opacity=1){
   if(!mark)return;
   float w=height*mark.width/mark.height;
   Paint(new Rect((width-w)/2,y,w,height),new(1,1,1,opacity),mark);
  }
  void Hit(Rect r,int row,int kind=0)=>targets.Add((r,row,kind));
  void Pointer(){
   if(Pad){drag=-1;return;}
   var mouse=Mouse.current;if(mouse==null||unit<=0)return;
   var pos=mouse.position.ReadValue();
   bool click=Tap(Cmd.Shutter);
   if(!Held(Cmd.Shutter))drag=-1;
   if(!click&&pos==lastPointer&&drag<0)return;
   lastPointer=pos;pos=new Vector2(pos.x,Screen.height-pos.y)/unit;
   for(int i=targets.Count-1;i>=0;i--){
    var (box,row,kind)=targets[i];
    if(drag>=0?kind!=2||row!=drag:!box.Contains(pos))continue;
    if(kind==1){if(click)SwitchTab(row);return;}
    if(kind==4){if(click)OpenNotices();return;}
    if(kind==5){if(click)NoticeKey(row);return;}
    selection=row;
    if(kind==2){
     if(click)drag=row;
     if(drag==row)Adjust(row,0,Mathf.InverseLerp(box.x,box.xMax,pos.x));
    }else if(click)Submit(kind==3&&pos.x<box.xMax-140?-1:1);
    return;
   }
  }
  void Present(){
   screen.enabled=true;
   Shader.SetGlobalVector("_ColaresBeam",Vector4.zero);
   var surface=screen.worldCamera?screen.worldCamera.targetTexture:null;
   float pixels=surface?surface.width:Screen.width,lines=surface?surface.height:Screen.height;
   unit=Mathf.Min(pixels/1280f,lines/720f)*Mathf.Clamp(scale,.80f,1.3f);
   unit=Mathf.Max(.01f,unit);screen.scaleFactor=1;
   width=pixels/unit;height=lines/unit;
   plane.sizeDelta=new Vector2(pixels,lines);
   targets.Clear();used=0;
   sheet.alpha=1;
   if(splash){
    Paint(new(0,0,width,height),Color.black);
    float opacity=Mathf.SmoothStep(0,1,elapsed/.69f)*Mathf.SmoothStep(0,1,(3-elapsed)/.63f);
    float h=height*(Reduced?.60f:.585f+.023f*elapsed/3);
    Logo((height-h)*.5f,h,opacity);
    }else{
    if((InTitle||ShowingCredits||pending!=0)&&backdropTexture){
     if(nightPrint){
      var lamp=backdrop.WorldToViewportPoint(VillageSet159.ShopLamp);
      var road=backdrop.WorldToViewportPoint(new Vector3(0,1.7f,34));
      nightPrint.SetVector("_Pier",new Vector4(lamp.x,lamp.y,road.x,road.y));
      nightPrint.SetFloat("_Clock",Reduced||AmbientSound130.ReduceFlashes?0:menuClock);
     }
     Paint(new(0,0,width,height),Color.white,backdropTexture);
     float a=width/height*9/16;
     pool[used-1].GetComponent<RawImage>().uvRect=a>=1?new(0,.5f-.5f/a,1,1/a):new(.5f-a*.5f,0,a,1);
    }
    Paint(new(0,0,width,height),new(.013f,.027f,.037f,InTitle?(nightPrint?.055f:.67f):.62f));
    Paint(new(0,0,width,height),Color.white,shade);
    if(pending!=0)Travel();
    else if(ShowingCredits)Credits();
     else if(preview)OutputDialog();
    else if(confirmation!=0)Dialog();
    else if(page==1||page==2)Home();
    else if(page==6)Pick();
    else if(page==7)SlotsPanel();
    else Settings();
    if(!Reduced&&transition>.001f)Paint(new(0,0,width,height),new(0,0,0,.44f*transition));
   }
   for(int i=used;i<pool.Count;i++)pool[i].enabled=false;
  }
  void Home(){
   bool home=page==1;
   float x=width*.074f,y=height*.087f;
   Type(new(x,y,550,32),"PARÁ    /    "+M("date").ToUpperInvariant(),16,gold);
   Type(new(x-5,y+24,580,109),home?"COLARES":M("pause"),home?91:72,cream,Left,true,home?0:-1);
   float top=height*(home?.349f:.298f),h=Mathf.Min(home?57:50,height*(home?.092f:.081f));
   int index=Campaign163.Latest;
   bool saved=index>=0;
   var items=home?homeKeys:pauseKeys;
   float RowY(int row)=>top+row*h+(row>1?24:0);
   if(cursor<0||Reduced||transition>.92f)cursor=RowY(selection);
   cursor=Mathf.Lerp(cursor,RowY(selection),1-Mathf.Exp(-Time.unscaledDeltaTime*21));
   Paint(new(x-18,cursor+h*.5f-3,7,7),gold);
   for(int i=0;i<items.Length;i++){
    var rect=new Rect(x,RowY(i),433,h);
    bool on=selection==i;
    Type(new(x+(on?9:0),rect.y,427,h),M(items[i]),on?29:24,i==1&&!saved?ash:on?gold:cream,Left,on);
    Hit(rect,i);
    if(i==1){
     int n=saved?Campaign163.Slot(index).evidence.Length:0;
     string title=n==16?S("end"):Lex.Show(Narrative121.Chapters[Mathf.Clamp(n/2,0,7)]);
     Type(new(x+2,rect.yMax-5,520,26),saved?title+"     /     "+n+" / 16":M("nosave"),15,ash);
    }
   }
   Type(new(x,height-67,470,31),toastUntil>Time.unscaledTime?S(toast):saveUntil>Time.unscaledTime?M("saved"):free?M("free"):M("journal"),16,ash);
   Type(new(width-338,height-67,265,31),"S O M B R A    G A M E S",15,cream,Right);
  }
  void Action(Rect r,string name,int id){
   bool hot=selection==id;
   Paint(r,hot?gold:lit);Type(r,name,17,hot?coal:cream,Middle);Hit(r,id);
  }
  void Dialog(){
   float x=(width-665)*.5f,y=height*.5f-121;
   Paint(new(x,y,665,242),coal);
   Type(new(x+28,y+23,609,101),confirmation==3?S("overwrite"):M(confirmation==1?"replace":"leave"),30,cream,Middle,true);
   Action(new(x+60,y+151,262,51),M("yes"),0);
   Action(new(x+342,y+151,262,51),M("cancel"),1);
  }
  void Languages(float x,float y,float w,float h,bool first){
   for(int i=0;i<10;i++){
    Rect r=new(x+(i/5)*(w*.5f+5),y+i%5*h,w*.5f-10,h-6);
    Paint(r,selection==i?lit:dim);
    if(i==Lex.Language)Paint(new(r.x,r.y,4,r.height),gold);
    Type(r,Lex.Names[i],21,selection==i?gold:cream,Middle,false,i);Hit(r,i);
   }
   if(first)Type(new(x,y+5*h+6,w,38),Label(Cmd.Confirm)+"   "+M("yes"),18,ash,Middle);
  }
  void Settings(){
   float w=Mathf.Min(width*.886f,1190),h=Mathf.Min(height*.91f,668);
   float x=(width-w)/2,y=(height-h)/2;
   Paint(new(x,y,w,h),coal);x+=35;w-=70;
   bool keys=page==5;
   Type(new(x,y+11,w*.7f,56),M(keys?"keys":"settings"),32,cream,Left,true);
   Type(new(x+w*.72f,y+18,w*.28f,42),"COLARES   /   1977",16,ash,Right);
   if(keys){
    float sh=(h-208)/8;
    for(int i=0;i<16;i++){
     var r=new Rect(x+i/8*(w/2+5),y+76+(i%8)*sh,w/2-9,sh-4);
     Paint(r,selection==i?lit:dim);Hit(r,i);
     if(i<Editable){
      Type(new(r.x+12,r.y,r.width*.69f,r.height),Title((Cmd)i),17,cream);
      Type(new(r.x+r.width*.71f,r.y,r.width*.26f,r.height),Listening==i?"...":Label((Cmd)i),17,gold,Right);
     }else if(Pad){
      Type(new(r.x+12,r.y,r.width*.69f,r.height),M("pause"),17,cream);
      Type(new(r.x+r.width*.71f,r.y,r.width*.26f,r.height),PadMenu,17,gold,Right);
     }else Type(r,M("reset"),17,gold,Middle);
    }
    Type(new(x,y+h-127,w,45),Listening>=0?M("listen")+"   "+Feedback:Pad?M("padHelp"):string.IsNullOrEmpty(Feedback)?M("restoreOne"):Feedback,17,gold);
    Action(new(x+w-207,y+h-68,207,43),M("back"),16);
    Type(new(x,y+h-66,w-225,39),Label(Cmd.Look)+"     /     "+Label(Cmd.Shutter)+"   "+Title(Cmd.Camera)+"      "+Label(Cmd.Close)+"   "+M("back"),15,ash);
    return;
   }
   float tw=w/6;
   for(int i=0;i<6;i++){
    var r=new Rect(x+i*tw,y+72,tw-4,43);
    bool on=tab==i;
    Paint(r,on&&selection<0?gold:on?lit:dim);
    Type(r,M(tabs[i]),17,on&&selection<0?coal:on?gold:cream,Middle);Hit(r,i,1);
   }
   float rh=Mathf.Min((h-(tab==3?269:227))/Rows,64),top=y+136;
   Rect Row(int i,string title){
    var r=new Rect(x,top+i*rh,w,rh-3);
    if(selection==i)Paint(r,lit);
    Type(new(x+15,r.y,w*.49f,r.height),title,19,selection==i?gold:cream);
    Hit(r,i);return r;
   }
   void Range(int i,string text,float current,float min=0,float max=1,bool decimalValue=false){
    var r=Row(i,text);
    var a=new Rect(x+w*.547f,r.y,w*.319f,r.height);
    float t=Mathf.InverseLerp(min,max,current);
    Paint(new(a.x,a.center.y-2,a.width,4),new(.23f,.285f,.248f));
    Paint(new(a.x,a.center.y-2,t*a.width,4),gold);
    Paint(new(a.x+t*a.width-4,a.center.y-9,8,18),cream);
    Type(new(x+w*.868f,r.y,w*.115f,r.height),decimalValue?current.ToString("F2"):Mathf.RoundToInt(current*100)+"%",18,cream,Right);
    Hit(a,i,2);
   }
   void Option(int i,string text,string value,bool toggle=false,bool on=false){
    var r=Row(i,M(text));
    if(toggle){
     Type(new(r.xMax-196,r.y,136,r.height),M(on?"on":"off"),18,on?gold:ash,Right);
     Paint(new(r.xMax-41,r.center.y-10,20,20),on?gold:ash);
     Paint(new(r.xMax-38,r.center.y-7,14,14),coal);
     if(on)Paint(new(r.xMax-35,r.center.y-4,8,8),gold);
    }else{
     Type(new(r.xMax-w*.44f,r.y,w*.418f,r.height),value,19,gold,Right);
     Hit(new(r.xMax-w*.44f,r.y,w*.44f,r.height),i,3);
    }
   }
   void Toggle(int i,string key,bool on)=>Option(i,key,null,true,on);
   switch(tab){
    case 0:
     string Arrows(string value)=>"‹     "+value+"     ›";
     Option(0,"pixels",Arrows(proposed.Pixels));
     Option(1,"window",Arrows(proposed.ModeName));
     Option(2,"refresh",proposed.Exclusive?Arrows(proposed.Frequency):proposed.Frequency);
     Option(3,"cap",Arrows(sync?"VSync":fps==-1?M("unlimited"):fps+" FPS"));
     Toggle(4,"vsync",sync);
     Option(5,"quality",Arrows(QualitySettings.names[quality]));
     Option(6,"look",Arrows(filter==0?"PSX Original 1977":M(filter==1?"clean":"native")));
     Range(7,M("strength"),strength);Range(8,M("render"),worldScale,.5f,1.5f);
     Range(9,M("grain"),grain);Toggle(10,"snap",snap);break;
    case 1:for(int i=0;i<mix.Length;i++)Range(i,AmbientSound130.Channel(i),mix[i]);break;
    case 2:
     Range(0,M("sensitivity"),sensitivity,.03f,.4f,true);Range(1,M("motion"),motion);
     Option(2,"keys","›");
     Range(3,M("padSpeed"),padSpeed,45,270,true);
     Toggle(4,"invertPad",invertPad);break;
    case 3:
     Toggle(0,"free",free);Range(1,M("scale"),scale,.80f,1.30f);
     Toggle(2,"hints",hints);Option(3,"skip",lesson==1?M("on"):"›");
     Option(4,"restart",lesson==2?M("on"):"›");
     Toggle(5,"photoHelp",assist);
     if(selection<=0||selection==5)
      Type(new(x+15,top+rh*6,w-30,y+h-84-top-6*rh),selection==5?Lex.T("Photo.task")+"   ·   "+Label(Cmd.Camera):M("freehint"),16,ash);
     break;
    case 4:
     Range(0,M("size"),size,1,1.4f);Toggle(1,"reduce",reduced);
     Toggle(2,"sound",soft);Toggle(3,"flash",flash);Toggle(4,"toggleRun",toggleRun);Toggle(5,"contrast",contrast);break;
    case 5:Languages(x,top,w,(h-230)/5,false);break;
   }
   float bottom=y+h-67;
   Action(new(x,bottom,w*.285f,43),M("reset"),Rows+2);
   Action(new(x+w*.538f,bottom,w*.213f,43),M("cancel"),Rows+1);
   Action(new(x+w*.765f,bottom,w*.235f,43),M("apply"),Rows);
  }
  void Pick(){
   float w=Mathf.Min(816,width*.82f),h=Mathf.Min(62,height*.092f),y=height*.5f-h*2.5f;
   Paint(new((width-w)/2-35,y-112,w+70,h*5+184),coal);
   Type(new((width-w)/2,y-92,w,71),M("choose"),36,cream,Middle,true);
   Languages((width-w)/2,y,w,h,true);
  }
 }
}
