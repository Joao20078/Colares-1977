using UnityEngine;
using static Colares.Controls159;

namespace Colares {
 // Side investigation. Never changes the eight chapter objectives or the director's 32-bit archive.
 public static class TideCase160 {
  const string Key="Colares.Mare160";
  const int Reel=1, Bento=2, Celina=4, Paper=8, River=16, Compared=32;
  static int Notes=>PlayerPrefs.GetInt(Key,0);
  static bool Has(int mask,int bit)=>(mask&bit)!=0;
  static int Evidence {
   get {
    int result=Notes;
    if(OptionalArchive68.Current&&OptionalArchive68.Current.Has(9))result|=Paper;
    if((PlayerPrefs.GetInt(AnomalyDirector.Key,0)&(1<<28))!=0)result|=River;
    return result;
   }
  }
  public static bool Started=>Evidence!=0;
  public static bool Recorded=>Has(Notes,Reel);
  public static bool AwaitingTide=>Has(Evidence,Reel|Paper|Bento|Celina)&&!Has(Evidence,River);
  static bool Ready(int m)=>Has(m,Reel)&&Has(m,Paper)&&Has(m,Bento|Celina)&&Has(m,River);
  public static bool CanCompare=>Ready(Evidence)&&!Has(Notes,Compared);
  public static bool ComparedNotes=>Has(Notes,Compared);
  static void Write(int bit){
   int m=Notes;
   if(Has(m,bit))return;
   PlayerPrefs.SetInt(Key,m|bit);PlayerPrefs.Save();
  }
  internal static void Clear()=>PlayerPrefs.DeleteKey(Key);
  internal static void Wind(){Write(Reel);Arrival159.Done(Lesson.Record);}
  internal static void Compare(){
   if(!CanCompare)return;
   Write(Compared);
   AmbientSound130.Play(AmbientSound130.Cue.Paper,AmbientSound130.Bus.Interface);
  }
  internal static string Question(int id)=>id switch {
   0=>Recorded?Lex.Key("TideCase.0"):Lex.Key("TideCase.1"),
   1 when Started=>Lex.Key("TideCase.2"),
   _=>null
  };
  internal static bool Heard(int id)=>Has(Notes,id==0?Bento:Celina);
  internal static void Interview(int id){Write(id==0?Bento:Celina);Arrival159.Done(Lesson.Record);}
  internal static string Reply(int id){
   if(id==0){
    if(ComparedNotes)return Lex.Key("TideCase.3");
    if(Has(Evidence,River))return Lex.Key("TideCase.4");
    return Lex.Key("TideCase.5");
   }
   if(Has(Notes,Bento))return Lex.Key("TideCase.6");
   return Lex.Key("TideCase.7");
  }

  // Only show sources already discovered. The last line is Miguel's next question.
  internal static void Draw(GUIStyle heading,GUIStyle ink,GUIStyle small){
   int m=Evidence;
   if(m==0)return;
   Lex.Line(Lex.Key("TideCase.8"),heading);
   Lex.Line(Lex.Key("TideCase.9")+(Has(m,Compared)?Lex.Key("TideCase.10"):Lex.Key("TideCase.11")),small);
   void Entry(int bit,string source,string line){
    if(Has(m,bit))Lex.Line(source+"   ·   "+line,ink);
   }
   Entry(Paper,Lex.Key("TideCase.12"),Lex.Key("TideCase.13"));
   Entry(Reel,Lex.Key("TideCase.14"),Lex.Key("TideCase.15"));
   Entry(Bento,"Seu Bento",Lex.Key("TideCase.17"));
   Entry(Celina,"Dona Celina",Lex.Key("TideCase.19"));
   Entry(River,Lex.Key("TideCase.20"),Lex.Key("TideCase.21"));
   GUILayout.Space(6);
   if(Has(m,Compared)){
    Lex.Line(Lex.Key("TideCase.22"),small);
   }else if(Ready(m)){
    var button=new GUIStyle(GUI.skin.button){fontSize=TextPt(15),wordWrap=true};
    var prior=GUI.backgroundColor;
    GUI.backgroundColor=new Color(.41f,.24f,.117f);
    if(Lex.Button(Label(Cmd.Use)+Lex.Key("TideCase.23"),button,GUILayout.MinHeight(TextPt(29))))Compare();
    GUI.backgroundColor=prior;
   }else{
    string line=!Has(m,Bento|Celina)?Lex.Key("TideCase.24"):
     !Has(m,Paper)?Lex.Key("TideCase.25"):
     !Has(m,Reel)?Lex.Key("TideCase.26"):
     Lex.Key("TideCase.27");
    Lex.Line(Lex.Key("TideCase.28")+line,small);
   }
   GUILayout.Space(14);
  }
 }
}
