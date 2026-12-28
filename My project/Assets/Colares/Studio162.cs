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
  Vector2Int lastOutput;
  Vector2 lastPointer;
  static readonly Color cream=new Color32(241,220,183,255),gold=new Color32(239,177,78,255),
   ash=new Color32(216,197,165,255),coal=new Color32(26,23,18,250),lit=Folio176.Wood,dim=new Color32(40,34,26,243);
  const TextAnchor Left=TextAnchor.MiddleLeft,Middle=TextAnchor.MiddleCenter,Right=TextAnchor.MiddleRight;
  static readonly string[] homeKeys={"new","continue","settings","credits","exit"};
  static readonly string[] pauseKeys={"resumeCase","load","save","settings","keys","main","exit","journal","chart"};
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
   for(int i=0;i<256;i++)shade.SetPixel(i,0,new Color(.049f,.037f,.024f,.99f-.985f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.105f,.52f,i/255f))));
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
   tr.sizeDelta=new Vector2(Mathf.Max(1,Mathf.Round(r.xMax*unit)-x),Mathf.Max(1,Mathf.Round(r.yMax*unit)-y));return g;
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
   int size=display?pt:Mathf.RoundToInt(pt*Mathf.Clamp(TextScale,1,1.4f));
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
    if(kind==8){
     selection=row;eraseFocus=true;
     if(click)AskErase(row);
     return;
    }
    eraseFocus=false;
    if(kind==7){if(click)Review(row);return;}
    if(kind==6){if(click)VideoLeaf(row);return;}
    if(kind==1){if(click)SwitchTab(row);return;}
    if(kind==4){if(click)OpenNotices();return;}
    if(kind==5){if(click)NoticeKey(row);return;}
    selection=row;
    if(kind==2){
     if(click)drag=row;
     if(drag==row)Adjust(row,0,Mathf.InverseLerp(box.x,box.xMax,pos.x));
    }else if(click)Submit(kind==3&&pos.x<box.center.x?-1:1);
    return;
   }
  }
  void Present(){
   screen.enabled=true;
   Shader.SetGlobalVector("_ColaresBeam",Vector4.zero);
   var surface=screen.worldCamera?screen.worldCamera.targetTexture:null;
   float pixels=surface?surface.width:Screen.width,lines=surface?surface.height:Screen.height;
   if(!surface&&(lastOutput.x!=Screen.width||lastOutput.y!=Screen.height)){
    lastOutput=new Vector2Int(Screen.width,Screen.height);
#if UNITY_EDITOR
    Debug.Log($"Colares / UI {lastOutput.x}x{lastOutput.y} {screen.renderMode}, cenário {backdropTexture?.width}x{backdropTexture?.height}");
#endif
   }
   unit=Mathf.Min(pixels/1280f,lines/720f)*Mathf.Clamp(scale,.80f,1.3f);
   unit=Mathf.Max(.01f,unit);screen.scaleFactor=1;
   width=pixels/unit;height=lines/unit;
   plane.sizeDelta=new Vector2(pixels,lines);
   targets.Clear();used=0;
   sheet.alpha=1;
   if(splash){
    Paint(new(0,0,width,height),Color.black);
    // Let the door emerge before the lettering. Both crops use the original
    // artwork at a common, stationary pixel boundary. No flash or camera zoom.
    float fade=Mathf.SmoothStep(0,1,(3-elapsed)/.68f);
    float opacity=Mathf.SmoothStep(0,1,elapsed/.82f)*fade;
    float h=Mathf.Min(height*.68f,width*.53f);
    if(mark){
     float w=h*mark.width/mark.height;
     var top=new Rect((width-w)*.5f,(height-h)*.5f,w,h*.608f);
     Paint(top,new Color(1,1,1,opacity),mark);
     ((RawImage)pool[used-1]).uvRect=new Rect(0,.392f,1,.608f);
     float signature=Reduced||AmbientSound130.ReduceFlashes?opacity:
      Mathf.SmoothStep(0,1,(elapsed-.36f)/.72f)*fade;
     Paint(new Rect(top.x,top.yMax,w,h-top.height),new Color(1,1,1,signature),mark);
     ((RawImage)pool[used-1]).uvRect=new Rect(0,0,1,.392f);
    }
    }else{
    if((InTitle||ShowingCredits||pending!=0)&&backdropTexture){
     if(nightPrint){
      var lamp=backdrop.WorldToViewportPoint(page==4||pending!=0?VillageSet159.ShopLamp:new Vector3(-57.4f,2.1f,-32));
      var road=backdrop.WorldToViewportPoint(new Vector3(-52,1.7f,-22));
      nightPrint.SetVector("_Pier",new Vector4(lamp.x,lamp.y,road.x,road.y));
      nightPrint.SetFloat("_Clock",Reduced||AmbientSound130.ReduceFlashes?0:menuClock);
     }
     Paint(new(0,0,width,height),Color.white,backdropTexture);
     float a=width/height*9/16;
     pool[used-1].GetComponent<RawImage>().uvRect=a>=1?new(0,.5f-.5f/a,1,1/a):new(.5f-a*.5f,0,a,1);
    }
    Paint(new(0,0,width,height),new(.013f,.027f,.037f,InTitle?(nightPrint?.055f:.67f):.62f));
    Paint(new(0,0,width*(page==3||page==5?1.73f:1),height),Color.white,shade);
    if(pending!=0)Travel();
    else if(ShowingCredits)Credits();
     else if(preview)OutputDialog();
    else if(confirmation!=0)Dialog();
    else if(page==1||page==2)Home();
    else if(page==6)Pick();
    else if(page==7)SlotsPanel();
    else Settings();
    if(!Reduced&&transition>.001f){
     float cut=Mathf.SmoothStep(0,1,transition);
     Paint(new(0,0,width,height),new(0,0,0,(AmbientSound130.ReduceFlashes?.14f:.31f)*cut));
    }
   }
   for(int i=used;i<pool.Count;i++)pool[i].enabled=false;
  }
  void Home(){
   bool home=page==1;
   float x=Mathf.Min(width*.048f,height*.11f),k=height/720f;
   var label=new Rect(x,height*.032f,425*k,39*k);
   Type(label,"S O M B R A    G A M E S",Mathf.RoundToInt(18*k),cream,Left,true,0);
   if(home&&Folio176.Head)
    Paint(new(x,height*.155f,393*k,199*k),Color.white,Folio176.Head);
   else Type(new(x,height*.103f,width*.62f,height*.125f),home?"COLARES — 1977":M("pause"),Mathf.RoundToInt(59*k),cream,Left,true);
   int index=Campaign163.Latest;
   bool saved=index>=0;
   var items=home?homeKeys:pauseKeys;
   float top=home?height*.506f:height*.257f,h=(home?51:48)*k;
   float RowY(int row)=>top+row*h+(row>1&&home&&saved?16*k:0);
   if(cursor<0||Reduced||transition>.92f)cursor=RowY(selection);
   cursor=Mathf.Lerp(cursor,RowY(selection),1-Mathf.Exp(-Time.unscaledDeltaTime*20));
   float keyHeight=h*.68f;
   float rail=x+3*k;
   Paint(new(rail,top+h*.16f,Mathf.Max(1/unit,k),RowY(items.Length-1)-top+keyHeight),
    new Color(gold.r,gold.g,gold.b,.19f));
   Paint(new(x,cursor+h*.16f,6*k,keyHeight),gold);
   if(!home&&Campaign163.Active>=0){
    var progress=Campaign163.Slot(Campaign163.Active);
    if(progress!=null){
     var chapter=progress.completed?S("end"):Narrative121.Chapters[progress.chapter-1];
     Type(new(x,height*.205f,width*.77f,31*k),Lex.Show(chapter)+"    ·    "+Lex.T(progress.location),
      Mathf.RoundToInt(k*17),gold);
    }
   }
   for(int i=0;i<items.Length;i++){
    var rect=new Rect(x,RowY(i),Mathf.Min(493*k,width*.54f),h);
    bool on=selection==i;
    var name=items[i]=="chart"?Lex.T("Controls.9"):M(items[i]);
    float inset=(on?26:21)*k;
    if(!Reduced)inset=(21+5*Mathf.SmoothStep(0,1,1-Mathf.Abs(cursor-rect.y)/h))*k;
    var text=new Rect(x+inset,rect.y,rect.width-inset,h);
    Type(text,name,Mathf.RoundToInt(k*(home?27:24)),i==1&&!saved?ash:on?new Color(1,.911f,.748f):cream,Left,true);
    ((Text)pool[used-1]).fontStyle=on?FontStyle.Bold:FontStyle.Normal;
    Hit(rect,i);
    if(home&&i==1&&saved){
     int n=Campaign163.Slot(index).evidence.Length;
     string title=n==16?S("end"):Lex.Show(Narrative121.Chapters[Campaign163.Slot(index).chapter-1]);
     Type(new(x+22*k,rect.yMax-5*k,470*k,22*k),title+"    ·    "+n+" / 16",Mathf.RoundToInt(16*k),ash);
    }
   }
   string status=toastUntil>Time.unscaledTime?S(toast):saveUntil>Time.unscaledTime?M("saved"):free?M("free"):"";
   if(status.Length>0)Type(new(x,height-54*k,535*k,33*k),status,16,ash);
  }
  void Action(Rect r,string name,int id){
   bool hot=selection==id;
   bool apply=page==3&&id==Rows&&confirmation==0;
   Paint(r,hot||apply?new Color(.33f,.194f,.064f,.94f):new Color(.104f,.087f,.068f,.92f));
   Edge(r,hot||apply?gold:ash,hot?2:1);
   Type(new(r.x+8,r.y,r.width-16,r.height),name,20,hot?gold:cream,Middle);Hit(r,id);
  }
  void Dialog(){
   float x=(width-665)*.5f,y=height*.5f-121;
   Paint(new(x,y,665,242),coal);Edge(new(x+7,y+7,651,228),Folio176.Amber);
   bool erase=confirmation==EraseSlot;
   if(erase){
    Type(new(x+25,y+14,615,42),S("erase")+"    /    "+(chosen+1).ToString("00"),25,gold,Middle,true);
    Type(new(x+30,y+57,605,80),S("eraseAsk"),21,cream,Middle);
   }else Type(new(x+28,y+23,609,101),confirmation==3?S("overwrite"):M(confirmation==1?"replace":"leave"),30,cream,Middle,true);
   Action(new(x+60,y+151,262,51),erase?S("erase"):M("yes"),0);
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
   if(page!=5)Paint(new(0,0,width*.70f,height),new Color(.056f,.043f,.029f,.51f));
   else Paint(new(x,y,w,h),coal);
   if(page!=5){w=Mathf.Min(width*.614f,840);x=width*.046f;h=height*.925f;y=height*.0375f;}
   else{x+=35;w-=70;}
   bool keys=page==5;
   Type(new(x,y+1,w*.93f,57),M(keys?"keys":"settings").ToUpperInvariant(),keys?33:41,cream,Left,true);
   if(keys)Type(new(x+w*.72f,y+18,w*.28f,42),"COLARES   /   1977",16,ash,Right);
   if(keys){
    float sh=(h-208)/8;
    for(int i=0;i<=Editable;i++){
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
    Action(new(x+w-207,y+h-68,207,43),M("back"),Editable+1);
    Type(new(x,y+h-66,w-225,39),Label(Cmd.Look)+"     /     "+Label(Cmd.Shutter)+"   "+Title(Cmd.Camera)+"      "+Label(Cmd.Close)+"   "+M("back"),15,ash);
    return;
   }
   float tw=w/6;
   Paint(new(x,y+65,w,1),ash);
   for(int i=0;i<6;i++){
    var r=new Rect(x+i*tw,y+68,tw,48);
    bool on=tab==i;
    if(on)Paint(new(r.x,r.yMax-4,r.width,4),gold);
    Type(new(r.x+5,r.y,r.width-10,r.height-3),M(tabs[i]).ToUpperInvariant(),18,on?gold:cream,Middle,true);
    ((Text)pool[used-1]).fontStyle=FontStyle.Normal;
    Hit(r,i,1);
   }
   if(tab==0&&selection>=0&&selection<16)videoStart=selection<8?0:8;
   int from=tab==0?videoStart:0;
   float rh=Mathf.Min((h-(tab==0?254:tab==3?265:222))/(tab==0?8:Rows),62),top=y+141;
   Rect Row(int i,string title){
    var r=new Rect(x,top+(i-from)*rh,w,rh);
    Paint(r,selection==i?new(.29f,.229f,.158f,.93f):new(.091f,.076f,.062f,.89f));
    Paint(new(x,r.yMax-1,w,1),new Color(.79f,.68f,.52f,.38f));
    Type(new(x+15,r.y,w*.465f,r.height),title,21,selection==i?gold:cream);
    Hit(r,i);return r;
   }
   bool Shown(int i)=>tab!=0||i>=from&&i<from+8;
   void Range(int i,string text,float current,float min=0,float max=1,bool decimalValue=false,string unitName=null){
    if(!Shown(i))return;
    var r=Row(i,text);
    var a=new Rect(x+w*.504f,r.y,w*.336f,r.height);
    float t=Mathf.InverseLerp(min,max,current);
    Paint(new(a.x,a.center.y-2,a.width,5),new(.386f,.333f,.25f));
    Paint(new(a.x,a.center.y-2,t*a.width,5),Folio176.Tea);
    Paint(new(a.x+t*a.width-5,a.center.y-9,11,18),cream);
    string label=unitName!=null?(decimalValue?current.ToString("F1"):Mathf.RoundToInt(current).ToString())+unitName:decimalValue?current.ToString("F2"):Mathf.RoundToInt(current*100)+"%";
    Type(new(x+w*.85f,r.y,w*.13f,r.height),label,20,cream,Right);
    Hit(a,i,2);
   }
   void Option(int i,string text,string value,bool toggle=false,bool on=false){
    if(!Shown(i))return;
    var r=Row(i,M(text));
    var a=new Rect(x+w*.529f,r.y,w*.462f,r.height);
    if(toggle)value=M(on?"on":"off");
    if(tab==0&&((i==2&&!proposed.Exclusive)||(i==5&&QualitySettings.names.Length==1))){
     Type(a,value,19,ash,Middle);return;
    }
    if(text=="keys"||text=="skip"||text=="restart"){
     Type(a,value,value=="›"?28:20,cream,Middle);
     Hit(a,i,3);return;
    }
    Type(new(a.x+26,a.y,a.width-52,a.height),value,20,cream,Middle);
    Type(new(a.x,a.y,24,a.height),"‹",28,ash,Middle,true,0);
    Type(new(a.xMax-24,a.y,24,a.height),"›",28,ash,Middle,true,0);
    Hit(a,i,3);
   }
   void Toggle(int i,string key,bool on)=>Option(i,key,null,true,on);
   switch(tab){
    case 0:
     Option(0,"pixels",proposed.Pixels);
     Option(1,"window",proposed.ModeName);
     Option(2,"refresh",proposed.Frequency);
     Option(3,"cap",sync?"VSync":fps==-1?M("unlimited"):fps+" FPS");
     Toggle(4,"vsync",sync);
     Option(5,"quality",QualitySettings.names[quality]);
     Option(6,"look",filter==0?"PSX Original 1977":M(filter==1?"clean":"native"));
     Range(7,M("strength"),strength);Range(8,M("render"),worldScale,.5f,1.5f);
     Range(9,M("grain"),grain);Toggle(10,"snap",snap);
     Range(11,M("fov"),draft.fov,50,95,false,"°");Range(12,M("bright"),draft.brightness,.6f,1.4f);
     Option(13,"shadows",draft.shadows==0?M("off"):new[]{"","I","II","III"}[draft.shadows]);
     Range(14,M("distance"),draft.distance,100,280,false," m");Range(15,M("warp"),draft.warp);
     var pageButton=new Rect(x+w-150,top+rh*8+1,150,32);
     Type(pageButton,from==0?"1 / 2     ›":"‹     2 / 2",17,cream,Right);Hit(pageButton,from==0?1:-1,6);break;
    case 1:for(int i=0;i<mix.Length;i++)Range(i,AmbientSound130.Channel(i),mix[i]);Toggle(7,"sound",soft);break;
    case 2:
     Range(0,M("sensitivity"),sensitivity,.03f,.4f,true);Range(1,M("motion"),motion);
     Option(2,"keys","›");
     Range(3,M("padSpeed"),padSpeed,45,270,true);
     Toggle(4,"invertPad",invertPad);Toggle(5,"invert",draft.invert);break;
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
     Toggle(2,"sound",soft);Toggle(3,"flash",flash);Toggle(4,"toggleRun",toggleRun);Toggle(5,"contrast",contrast);Toggle(6,"captions",draft.subtitles);Range(7,M("matte"),draft.subtitleBg);Toggle(8,"goals",draft.goals);Range(9,M("reading"),draft.readingSpeed,.5f,1.5f,true,"×");
     Range(10,M("captionScale"),draft.captionScale,.8f,1.6f);Toggle(11,"holdLine",draft.holdLine);
     Option(12,"surprise",M("surprise"+surprises));break;
    case 5:Languages(x,top,w,(h-230)/5,false);break;
   }
   float bottom=y+h-52;w=width-2*x;
   Action(new(x,bottom,w*.25f,46),M("reset"),Rows+2);
   Action(new(x+w*.637f,bottom,w*.17f,46),M("back"),Rows+1);
   Action(new(x+w*.83f,bottom,w*.17f,46),M("apply"),Rows);
  }
  void Pick(){
   float w=Mathf.Min(816,width*.82f),h=Mathf.Min(62,height*.092f),y=height*.5f-h*2.5f;
   Paint(new((width-w)/2-35,y-112,w+70,h*5+184),coal);
   Type(new((width-w)/2,y-92,w,71),M("choose"),36,cream,Middle,true);
   Languages((width-w)/2,y,w,h,true);
  }
 }
}
