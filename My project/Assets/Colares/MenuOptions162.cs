using UnityEngine;
using UnityEngine.InputSystem;
using static Colares.Controls159;

namespace Colares {
 public sealed partial class Menu16 {
  readonly float[] mix=new float[7];
  bool toggleRun,contrast,soft,flash,hints,reduced,editing,splash=true;
  int quality,lesson,priorLanguage,editedBack,surprises;
  float size,elapsed,padSpeed;
  bool invertPad;
  int Rows=>tab switch{0=>16,1=>8,2=>6,3=>6,4=>13,_=>10};
  void Go(int target,int row=0){
   eraseFocus=false;recap=-1;page=target;selection=row;transition=1;confirmation=0;drag=-1;
  }
  void ReadOptions(bool reset){
   draft=reset?View176.Standard:View176.Active;videoStart=0;
   padSpeed=reset?150:PadSpeed;invertPad=!reset&&Inverted;
   sensitivity=reset?.12f:PlayerPrefs.GetFloat("Colares.Sensitivity",.12f);
   motion=reset?.35f:PlayerPrefs.GetFloat("Colares.CameraMotion",.35f);
   snap=reset||PlayerPrefs.GetInt("Colares.Snap",1)>0;
   grain=reset?.15f:PlayerPrefs.GetFloat("Colares.Grain",.15f);
   scale=reset?1:PlayerPrefs.GetFloat("Colares.Scale",1);
   filter=reset?0:Mathf.Clamp(PlayerPrefs.GetInt("Colares.Filter",0),0,2);
   ReadVideo(reset);
   quality=reset?QualitySettings.names.Length-1:QualitySettings.GetQualityLevel();
   for(int i=0;i<mix.Length;i++)mix[i]=AmbientSound130.Gain(i,reset);
   size=reset?1:TextScale;free=!reset&&FreeExploration;
   toggleRun=!reset&&ToggleRun;contrast=!reset&&Contrast;
   surprises=reset?2:AnomalyDirector.Surprises;
   soft=!reset&&AmbientSound130.Gentle;flash=!reset&&AmbientSound130.ReduceFlashes;
   hints=reset||Arrival159.Hints;reduced=!reset&&Reduced;lesson=0;
  }
  void OpenOptions(bool keys){
   returnPage=page;editedBack=selection;priorLanguage=Lex.Language;
   ReadOptions(false);original=proposed;Controls159.Stage();editing=true;tab=keys?2:0;
   Go(keys?5:3,keys?0:-1);
  }
  void Discard(){
   RevertDisplay();Controls159.Commit(false);Lex.Select(priorLanguage);ReadOptions(false);
   editing=false;Go(returnPage,editedBack);
  }
  void Accept(){
   draft.Apply(gameplay);
   GamepadOptions(padSpeed,invertPad);Controls159.Commit(true);
   Accessibility(size,reduced);Comfort(toggleRun,contrast);
   AnomalyDirector.SetSurprises(surprises);
   AmbientSound130.Configure(mix,soft,flash);
   if(lesson==1)Arrival159.Skip();if(lesson==2)Arrival159.Restart();
   Arrival159.EnableHints(hints);
   QualitySettings.SetQualityLevel(quality,true);
   Lex.Select(Lex.Language,true);Apply();
   editing=false;Go(returnPage,editedBack);
  }
  void SwitchTab(int to){
   videoStart=0;tab=(to+6)%6;selection=-1;drag=-1;
  }
  void Adjust(int row,int delta,float at=-1){
   float Slide(float value,float min=0,float max=1,float step=.05f)=>
    Mathf.Clamp(at>=0?Mathf.Lerp(min,max,at):value+delta*step,min,max);
   switch(tab){
    case 0:
     if(row==7)strength=Slide(strength);
     else if(row==8)worldScale=Slide(worldScale,.5f,1.5f);
     else if(row==9)grain=Slide(grain);
     else if(row>=11)More(row,delta,at);
     else CycleOutput(row,delta);
     break;
    case 1:
     if(row==7)soft=!soft;
     else mix[row]=Slide(mix[row]);
     break;
    case 2:
     if(row==0)sensitivity=Slide(sensitivity,.03f,.4f,.01f);
     if(row==1)motion=Slide(motion);
     if(row==2)Go(5);
     if(row==3)padSpeed=Slide(padSpeed,45,270,15);
     if(row==4)invertPad=!invertPad;
     if(row==5)draft.invert=!draft.invert;
     break;
    case 3:
     if(row==0)free=!free;
     if(row==1)scale=Slide(scale,.8f,1.3f);
     if(row==2)hints=!hints;
     if(row==5)assist=!assist;
     if(row==3||row==4){lesson=row-2;hints=row==4;}
     break;
    case 4:
     if(row==0)size=Slide(size,1,1.4f,.1f);
     if(row==1)reduced=!reduced;
     if(row==2)soft=!soft;
     if(row==3)flash=!flash;
     if(row==4)toggleRun=!toggleRun;
     if(row==5)contrast=!contrast;
     if(row==6)draft.subtitles=!draft.subtitles;
     if(row==7)draft.subtitleBg=Slide(draft.subtitleBg);
     if(row==8)draft.goals=!draft.goals;
     if(row==9)draft.readingSpeed=Slide(draft.readingSpeed,.5f,1.5f,.1f);
     if(row==10)draft.captionScale=Slide(draft.captionScale,.8f,1.6f,.1f);
     if(row==11)draft.holdLine=!draft.holdLine;
     if(row==12)surprises=(surprises+delta+3)%3;
     break;
    case 5:Lex.Select(row);break;
   }
  }
  void Submit(int delta=1){
   AmbientSound130.Play(AmbientSound130.Cue.Confirm,AmbientSound130.Bus.Interface);
   if(confirmation!=0){
    int action=confirmation;confirmation=0;
    bool accept=selection==0;selection=priorRow;
    if(action==DisplayTrial){
     if(accept&&Time.realtimeSinceStartupAsDouble<revertAt){preview=false;Accept();}
     else RevertDisplay();
     return;
    }
    if(!accept)return;
    if(action==EraseSlot)ConfirmErase();
    else if(action==1)Begin(1);
    else if(action==3)ManualSave();
    else if(action==2){if(page==2&&Safe()&&!WriteSlot(Campaign163.Active,false))return;Application.Quit();}
    return;
   }
   switch(page){
    case 1:
     switch(selection){
      case 0:ChooseSlot(1);break;
      case 1:ChooseSlot(2);break;
      case 2:OpenOptions(false);break;
      case 3:creditTime=0;noticePage=-1;MusicCue++;returnPage=1;Go(4);break;
      case 4:Ask(2);break;
     }
     break;
    case 2:
     switch(selection){
      case 0:Resume();break;
      case 1:ChooseSlot(2);break;
      case 2:ChooseSlot(3);break;
      case 3:OpenOptions(false);break;
      case 4:OpenOptions(true);break;
      case 5:if(WriteSlot(Campaign163.Active,false)){Campaign163.Close();Go(1);}break;
      case 6:Ask(2);break;
      case 7:case 8:OpenDesk(selection==8);break;
     }
     break;
    case 3:
     if(selection<0)selection=0;
     else if(selection<Rows)Adjust(selection,delta);
     else if(selection==Rows){if(!TryDisplay())Accept();}
     else if(selection==Rows+1)Discard();
     else{ReadOptions(true);Controls159.Reset();Lex.Select(Lex.Detect(Application.systemLanguage));}
     break;
    case 4:Go(1,3);break;
    case 5:
     if(selection<Editable){if(!Pad)Controls159.Begin((Cmd)selection);}
     else if(selection==Editable){if(!Pad)Controls159.Reset();}
     else Go(3,2);
     break;
    case 6:Lex.Select(selection,true);Go(1);break;
    case 7:PickSlot();break;
   }
  }
  int priorRow;
  void Ask(int which){confirmation=which;priorRow=selection;selection=1;drag=-1;}
  void EndSplash(){
   splash=false;elapsed=0;
   if(Lex.First)Go(6,Lex.Language);else Go(1);
  }
  void Navigate(){
   if(preview&&(Time.realtimeSinceStartupAsDouble>=revertAt||Tap(Cmd.Close))){RevertDisplay();return;}
   if(splash){
    elapsed+=Mathf.Min(.09f,Time.unscaledDeltaTime);
    if(elapsed>=3||Tap(Cmd.Close)||Tap(Cmd.Skip)||Tap(Cmd.Confirm)||Tap(Cmd.Shutter))EndSplash();
    return;
   }
   if(pending!=0){
    // LateUpdate publishes the completed checkpoint. Keep rendering the
    // transition instead of blocking Update on a slow flush to disk.
    if(Campaign163.Writing)return;
    if(Time.unscaledTime>=startAt){int action=pending;pending=0;if(action==1)NewGame();else Load();}
    return;
   }
   if(page==4){
    if(ReadingNotices){
     if(Tap(Cmd.Close)||Tap(Cmd.Book))NoticeKey(0);
     else if(Tap(Cmd.Next)||Tap(Cmd.Down))NoticeKey(1);
     else if(Tap(Cmd.Previous)||Tap(Cmd.Up))NoticeKey(-1);
     else if(Tap(Cmd.Shutter))Pointer();
    }else if(Tap(Cmd.Book))OpenNotices();
    else if(AdvanceRoll())Go(1,3);
    else if(Tap(Cmd.Shutter)){if(Card==4)Go(1,3);else Pointer();}
    return;
   }
   if(page==7&&confirmation==0&&Reached>0){
    if(Tap(Cmd.Book)){Review(recap<0?Reached-1:-1);Consume();return;}
    if(recap>=0){
     if(Tap(Cmd.Close)||Tap(Cmd.Confirm)){Review(-1);Consume();}
     else if(Tap(Cmd.Down)||Tap(Cmd.Next))Review((recap+1)%Reached);
     else if(Tap(Cmd.Up)||Tap(Cmd.Previous))Review((recap+Reached-1)%Reached);
     else Pointer();
     return;
    }
   }
   Dip();
   if(Listening>=0){Listen();return;}
   if(!Pad&&page==5&&selection>=0&&selection<Editable&&Keyboard.current?.deleteKey.wasPressedThisFrame==true){
    Controls159.RestoreOne(selection);return;
   }
   if(Tap(Cmd.Close)){
    if(confirmation!=0){confirmation=0;selection=priorRow;}
    else if(page==2)Resume();
    else if(page==3)Discard();
    else if(page==5)Go(3,2);
    else if(page==6){selection=Lex.Language;Submit();}
    else if(page==7)Go(returnPage,editedBack);
    return;
   }
   int v=Tap(Cmd.Down)?1:Tap(Cmd.Up)?-1:0;
   int h=Tap(Cmd.Next)?1:Tap(Cmd.Previous)?-1:0;
   if(confirmation!=0){if(v!=0||h!=0)selection=1-selection;}
   else if(page==3){
    if(Tap(Cmd.Book))SwitchTab(tab+1);
    else if(v!=0)selection=(selection+v+Rows+5)%(Rows+4)-1;
    else if(h!=0){
     if(selection<0)SwitchTab(tab+h);
     else if(selection>=Rows)selection=Rows+(selection-Rows+3+h)%3;
     else if(tab==5)selection=(selection+5)%10;
     else Adjust(selection,h);
    }
   }else if(page==5){
    const int count=Editable+2; // commands, restore, back
    if(v!=0)selection=(selection+v+count)%count;
    if(h!=0&&selection<=Editable){
     int other=selection<8?selection+8:selection-8;
     selection=Mathf.Min(other,Editable);
    }
   }else if(page==6){
    if(v!=0)selection=(selection+v+10)%10;
    if(h!=0)selection=(selection+5)%10;
   }else{
    if(page==7){
     if(!Pad&&Keyboard.current?.deleteKey.wasPressedThisFrame==true){
      AskErase(selection);Consume();return;
     }
     if(v!=0||h<0||!CanEraseSlot(selection))eraseFocus=false;
     else if(h>0)eraseFocus=true;
    }
    int count=page==1?5:page==2?9:page==7?4:1;
    selection=(selection+count+v)%count;
   }
   if(Tap(Cmd.Confirm)){Submit();Consume();return;}
   if(v==0&&h==0)Pointer();
  }
 }
}
