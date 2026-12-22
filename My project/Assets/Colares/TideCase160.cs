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
   0=>Recorded?"Falta um dente na carretilha?":"Como o senhor chama alguém da margem?",
   1 when Started=>"Daqui dá pra ouvir o pessoal do rio?",
   _=>null
  };
  internal static bool Heard(int id)=>Has(Notes,id==0?Bento:Celina);
  internal static void Interview(int id){Write(id==0?Bento:Celina);Arrival159.Done(Lesson.Record);}
  internal static string Reply(int id){
   if(id==0){
    if(ComparedNotes)return "O senhor anotou a hora? Eu queria era saber de que lado da canoa o senhor escutou.";
    if(Has(Evidence,River))return "Dou dois toques com o remo. Quando vi o clarão no fundo da canoa, ouvi o terceiro lá fora. Minha mão nem tava no remo.";
    return "Dou dois toques com o remo. A carretilha lá de casa faz igual. Ontem a resposta veio do meio do rio. Uma só. E eu tava com a canoa em terra.";
   }
   if(Has(Notes,Bento))return "Ouvi os dois de Bento, lá no rio. Mas o terceiro veio debaixo do meu assoalho. A xícara andou no pires.";
   return "Ouço os dois toques do remo de Bento. Ontem veio mais um, bem depois. Fui olhar o papel da encomenda. Tinham mudado a hora.";
  }

  // Only show sources already discovered. The last line is Miguel's next question.
  internal static void Draw(GUIStyle heading,GUIStyle ink,GUIStyle small){
   int m=Evidence;
   if(m==0)return;
   GUILayout.Label("O terceiro toque",heading);
   GUILayout.Label("MARGEM DO RIO    /    "+(Has(m,Compared)?"REGISTROS CRUZADOS":"EM ABERTO"),small);
   void Entry(int bit,string source,string line){
    if(Has(m,bit))GUILayout.Label(source+"   ·   "+line,ink);
   }
   Entry(Paper,"Papel de embrulho","Trocaram “antes” por “depois”. A corda era para Bento.");
   Entry(Reel,"Carretilha","Dois estalos, uma falha no giro. O terceiro som demora mais.");
   Entry(Bento,"Seu Bento","Dois golpes de remo chamam da margem. Ele ouviu outro, do lado do rio.");
   Entry(Celina,"Dona Celina","Ela ouviu um terceiro toque dentro de casa, depois dos dois de Bento.");
   Entry(River,"Visto da margem","A claridade desceu sobre o rio. Não consegui distinguir um casco.");
   GUILayout.Space(6);
   if(Has(m,Compared)){
    GUILayout.Label("A lápis   /   Se era eco do remo, por que a pausa foi tão longa? A hora da entrega foi corrigida. Não tenho como provar que a luz e o som vieram juntos.",small);
   }else if(Ready(m)){
    var button=new GUIStyle(GUI.skin.button){fontSize=TextPt(15),wordWrap=true};
    var prior=GUI.backgroundColor;
    GUI.backgroundColor=new Color(.41f,.24f,.117f);
    if(GUILayout.Button(Label(Cmd.Use)+"    Cruzar os registros",button,GUILayout.MinHeight(TextPt(29))))Compare();
    GUI.backgroundColor=prior;
   }else{
    string line=!Has(m,Bento|Celina)?"Quem conhece o sinal dos canoeiros? Bento ou Celina talvez saibam.":
     !Has(m,Paper)?"Na casa do lado do rio ficou um embrulho. Quero conferir a hora.":
     !Has(m,Reel)?"Quero girar a carretilha de uma das bancadas de pesca e ouvir o intervalo.":
     "Seguir com a reportagem. Quando a noite fechar, olhar para o largo da ponta do trapiche.";
    GUILayout.Label("Na margem da folha   /   "+line,small);
   }
   GUILayout.Space(14);
  }
 }
}
