using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static Colares.Controls159;

namespace Colares {
 public sealed partial class Menu16 {
  // One reel for both entry points. Keep the epilogue locked until the final fade.
  const float CardSeconds=6.8f;
  float creditTime,travelDuration;
  readonly List<string> noticePages=new();
  int noticePage=-1;
  internal bool ReadingNotices=>page==4&&noticePage>=0;
  internal int MusicCue {get;private set;}
  internal float CreditPosition=>creditTime;
  internal bool EndingRoll {get;private set;}
  internal bool ShowingCredits=>page==4||EndingRoll;
  int Card=>Mathf.Min(4,(int)(creditTime/CardSeconds));
  internal void OpenRoll(){
   creditTime=0;MusicCue++;EndingRoll=true;
  }
  internal void EndRoll(){
   if(!EndingRoll)return;
   EndingRoll=false;
   if(screen)screen.enabled=false;
  }
  internal bool AdvanceRoll(){
   if(Tap(Cmd.Close)||Tap(Cmd.Skip)){Consume();return true;}
   if(Tap(Cmd.Previous)){creditTime=Mathf.Max(0,Card-1)*CardSeconds;MusicCue++;}
   else if(Tap(Cmd.Next)||Tap(Cmd.Confirm)){creditTime=(Card+1)*CardSeconds;MusicCue++;}
   else creditTime+=Time.unscaledDeltaTime;
   return creditTime>=5*CardSeconds;
  }
  void ReelCamera(){
   var (at,look)=(pending!=0?2:Card) switch{
    0=>(new Vector3(-1.52f,1.69f,-78.65f),new Vector3(-6.5f,2.14f,-63)),
    1=>(new Vector3(2.45f,1.67f,-58.6f),new Vector3(8,1.89f,-48)),
    2=>(new Vector3(-64,2.06f,-32),new Vector3(-91,6,-16)),
    _=>(new Vector3(0,1.65f,158),new Vector3(.3f,3.8f,183))
   };
   float t=Reduced?0:pending!=0?Mathf.Clamp01(1-(startAt-Time.unscaledTime)/travelDuration):
    Mathf.SmoothStep(0,1,creditTime/CardSeconds-Card);
   Vector3 forward=(look-at).normalized;
   backdrop.transform.position=at+t*(forward*.74f+Vector3.Cross(Vector3.up,forward)*.38f);
   backdrop.transform.LookAt(look);
  }
  void Travel(){
   float u=Mathf.Clamp01(1-(startAt-Time.unscaledTime)/travelDuration);
   var slot=pending==1?null:Campaign163.Slot(chosen);
   float rise=Reduced?0:14*(1-Mathf.SmoothStep(0,1,u*3));
   float x=.066f*width,y=Mathf.Min(height*.545f,height-219)+rise,w=Mathf.Min(width*.67f,678);
   Paint(new(0,0,width,height),new(.029f,.022f,.015f,.53f));
   Paint(new(x-8,y-19,w+24,205),Color.white,Folio176.Page);
   string place=slot==null?"COLARES   /   PARÁ":Lex.T(slot.location);
   Type(new(x+25,y,w-55,37),place.ToUpperInvariant(),18,Folio176.Wood);
   Paint(new(x+26,y+40,w-59,2),Folio176.Wood);
   Type(new(x+21,y+43,w-48,64),M(pending==1?"cross":"opening"),34,Folio176.Coal,Left,true);
   string chapter=slot==null?Narrative121.Chapters[0]:slot.completed?S("end"):Narrative121.Chapters[slot.chapter-1];
   Type(new(x+24,y+108,w-85,42),chapter,21,Folio176.Coal);
   Paint(new(x+26,y+158,68,3),Folio176.Wood);
   Type(new(x+w-242,y+142,208,32),"COLARES — 1977",15,Folio176.Wood,Right,true,0);
   Paint(new(x+w-51,y-27,37,75),Color.white,Folio176.Clip);
   // This is a timed cut, independent of the time required for a pending save.
   Paint(new(0,0,width,height),new(0,0,0,Mathf.SmoothStep(0,1,(u-.6f)*2.5f)));
  }
  // The player also has the complete, unpaginated copy in StreamingAssets.
  void OpenNotices(){
   if(noticePages.Count==0){
    string[] lines;
    try{lines=File.ReadAllLines(Path.Combine(Application.streamingAssetsPath,"ThirdPartyNotices.txt"));}
    catch(System.Exception ex) when(ex is IOException||ex is System.UnauthorizedAccessException){
     Debug.LogWarning("ThirdPartyNotices.txt "+ex.Message);return;
    }
    var pageLines=new List<string>(13);
    void Flush(){
     if(pageLines.Count!=0)noticePages.Add(string.Join("\n",pageLines));
     pageLines.Clear();
    }
    void Append(string line){
     if(pageLines.Count==13)Flush();
     if(line.Length>0||pageLines.Count>0)pageLines.Add(line);
    }
    foreach(string source in lines){
     if(source.StartsWith("————")){Flush();continue;}
     string line=source;
     while(line.Length>86){
      int cut=line.LastIndexOf(' ',86);
      if(cut<20)cut=86;
      Append(line.Substring(0,cut));line=line.Substring(cut).TrimStart();
     }
     Append(line);
    }
    Flush();
   }
   if(noticePages.Count>0)noticePage=0;
  }
  void NoticeKey(int step){
   if(step==0)noticePage=-1;
   else noticePage=Mathf.Clamp(noticePage+step,0,noticePages.Count-1);
  }
  void NoticeSheet(){
   float w=Mathf.Min(1100,width*.88f),x=(width-w)/2;
   Paint(new(0,0,width,height),coal);
   Type(new(x,height*.049f,w*.8f,52),M("notices"),27,cream,Left,true);
   Type(new(x+w*.8f,height*.049f,w*.2f,52),$"{noticePage+1}  /  {noticePages.Count}",19,gold,Right);
   Paint(new(x,height*.158f,w,1),gold);
   Type(new(x,height*.19f,w,height*.634f),noticePages[noticePage],20,cream,TextAnchor.UpperLeft,false,1);
   float y=height*.861f;
   void Link(float left,float size,int step,string text){
    var box=new Rect(left,y,size,44);
    Paint(box,dim);Type(box,text,18,gold,Middle);Hit(box,step,5);
   }
   Link(x,98,-1,Label(Cmd.Previous));Link(x+106,98,1,Label(Cmd.Next));
   Link(x+w-256,256,0,Label(Cmd.Close)+"    "+M("back"));
  }
  void Credits(){
   if(ReadingNotices){NoticeSheet();return;}
   float t=creditTime-Card*CardSeconds;
   float fade=Mathf.SmoothStep(0,1,t/.58f)*Mathf.SmoothStep(0,1,(CardSeconds-t)/.64f);
   float ease=Mathf.SmoothStep(0,1,t/1.18f);
   float x=width*.083f+(Reduced?0:12*(1-ease)),w=Mathf.Min(width*.775f,908),y=height*.5f;
   Paint(new(0,0,width,height),new(.007f,.019f,.018f,.29f));
   Paint(new(0,0,width,height*.085f),Color.black);
   Paint(new(0,height*.915f,width,height*.085f),Color.black);
   void Heading(string title){
    Type(new(x-3,y-179,w,78),title,49,cream,Left,true);
    Paint(new(x,y-85,Reduced?124:36+88*ease,2),gold);
   }
   void Entry(float dy,string role,string person){
    Type(new(x,y+dy,w,36),M(role),19,gold);
    Type(new(x,y+dy+32,w,60),person,35,cream,Left,true,0);
   }
   switch(Card){
    case 0:
     Heading("SOMBRA GAMES");
     Entry(-57,"direction","João Gabriel Rosa Lima");
     Entry(56,"development","Sombra Games");
     break;
    case 1:
     Heading("COLARES — 1977");
     Entry(-57,"art","Sombra Games");
     Entry(56,"writing","Sombra Games");
     break;
    case 2:
     Heading(M("soundtrack"));
     Entry(-57,"creditTheme","Depois da última página");
     Entry(56,"score","Sombra Games");
     break;
    case 3:
     Heading(M("tools"));
     Type(new(x,y-66,w,47),"Unity 6  /  URP     ·     Blender     ·     Python     ·     FFmpeg",24,cream);
     Type(new(x,y-19,w,49),"OpenAI Codex     ·     ElevenLabs     ·     Argos Translate",24,cream);
     Type(new(x,y+63,w,42),M("notices"),19,gold);
     Type(new(x,y+104,w,48),"OPUS-MT    ·    Jörg Tiedemann  /  Santhosh Thottingal",21,cream);
     break;
    case 4:
     Paint(new(0,0,width,height),Color.black);
     Logo(.051f*height,.353f*height);
     Type(new(0,.423f*height,width,.103f*height),"COLARES — 1977",42,cream,Middle,true,0);
     Type(new(.08f*width,.534f*height,.84f*width,.062f*height),M("production"),22,gold,Middle);
     Type(new(.135f*width,.61f*height,.73f*width,.142f*height),M("fiction"),20,cream,Middle);
     Type(new(0,.786f*height,width,.065f*height),"© 2026 Sombra Games.",18,ash,Middle);
     break;
   }
   Paint(new(0,0,width,height),new(0,0,0,1-fade));
   if(page==4&&Card!=4){
    var back=new Rect(width-x-250,height*.92f,250,height*.07f);
    Type(back,Label(Cmd.Close)+"    "+M("back"),16,ash,Right);Hit(back,0);
    var link=new Rect(x,back.y,width-2*x-270,back.height);
    Type(link,Label(Cmd.Book)+"    "+M("notices"),16,ash);Hit(link,0,4);
   }
  }
 }
}
