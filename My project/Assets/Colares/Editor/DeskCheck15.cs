using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static void CheckRoll15(){
   var frames=Campaign163.Photos().ToArray();
   Assert(frames.Length==2,"Negativos");
   foreach(string path in frames){
    int code=Campaign163.GetInt("Colares.Frame15."+Path.GetFileName(path));
    var tex=new Texture2D(2,2);
    Assert((code>>8)==4&&(code&255)==1&&tex.LoadImage(File.ReadAllBytes(path)),"Ficha da fotografia "+code);
    Debug.Log($"RC15 negativo cap={code>>8} local={code&255} rio={path.EndsWith("-river.png")} pixels={tex.width}x{tex.height}");
    Object.Destroy(tex);
   }
  }
  static IEnumerator Desk15(int count,bool loaded=false){
   var diary=Object.FindAnyObjectByType<Notebook107>();
   yield return K.Tab;yield return 7;
   Assert(Notebook107.IsOpen,"Abrir hipóteses");
   yield return loaded?K.RightArrow:K.LeftArrow;yield return 12;
   Assert(Read<int>(diary,"tab")==1,"Aba de hipóteses");
   if(loaded){
    Assert(Campaign163.GetInt("Colares.Cross15")==7&&Campaign163.GetInt("Colares.Follow15")==count,"Retomar apuração");
    Debug.Log("RC15 reabertura comparações=7 respostas="+count);
   }
   int[] ids={1,2,5};
   for(int n=0;n<(loaded?3:count);n++){
    if(n>0){yield return K.DownArrow;yield return 7;}
    int ms=Campaign163.GetInt("Colares.Tape15."+ids[n]);
    Assert(ms>0&&Read<int>(diary,"cursor")==n,"Fita "+n+" ms="+ms);
    if(!loaded){
     yield return K.T;yield return 2;
     var clip=new[]{"Paddle","Tuning","Wire"}[n];
     bool playing=Object.FindObjectsByType<AudioSource>().Any(s=>s.clip&&s.clip.name==clip&&s.isPlaying&&s.ignoreListenerPause);
     Debug.Log($"RC15 fita={n} intervalo={ms}ms fonte={clip} tocando={playing}");
     Assert(Read<int>(diary,"track")==n,"Iniciar fita");
     Frame("gravador-"+n);yield return 4;
     yield return K.E;yield return 11;
     Assert((Campaign163.GetInt("Colares.Cross15")&(1<<n))!=0,"Cruzar fontes "+n);
     if(n==0){
      yield return K.M;yield return 9;Frame("mapa-pauta");yield return 4;
      yield return K.Escape;yield return 7;
     }
    }
    Frame((loaded?"conclusao-":"apurar-")+n);yield return 5;
    if(loaded&&Arg("-lang15")){
     if(n==0)Assert(Read<Texture2D>(diary,"pinned"),"Negativo ao lado do relato");
     for(int lang=0;lang<Lex.Codes.Length;lang++){
      Lex.Select(lang);yield return 4;
      foreach(string key in new[]{"title","note","q","a","end"}){
       string id="Desk15."+key+n;
       Assert(Lex.T(id)!=id,"Tradução "+id);
      }
      float excess=Read<float>(diary,"copyOverflow");
      Debug.Log($"RC15 idioma={Lex.Codes[lang]} caso={n} rolagem={excess}");
      if(n==1){Frame("relogio-"+Lex.Codes[lang]);yield return 4;}
     }
     Lex.Select(0);yield return 3;
     if(n==1){
      yield return K.T;yield return 2;
      bool first=false,second=false;
      var voices=Object.FindObjectsByType<AudioSource>();
      float end=Time.unscaledTime+2.4f;
      while(Time.unscaledTime<end){
       foreach(var voice in voices){
        if(!voice||!voice.isPlaying||!voice.clip||!voice.ignoreListenerPause)continue;
        first|=voice.clip.name=="Tuning";
        second|=voice.clip.name=="Wire";
       }
       if(first&&second)break;
       yield return 1;
      }
      Debug.Log($"RC15 reprodução sintonia={first} resposta={second}");
      Assert(first&&second,"Duas pistas da fita do rádio");
     }
    }
   }
   if(loaded&&Arg("-lang15")){
    yield return K.UpArrow;yield return 6;yield return K.UpArrow;yield return 6;
    yield return K.P;yield return 10;
    Assert(Read<int>(diary,"tab")==6,"Abrir fotografia na pauta");
    var album=Object.FindAnyObjectByType<PhotoArchive45>();
    Assert(Read<Texture2D>(album,"preview"),"Decodificar foto");
    Frame("negativo-do-cais");yield return 5;
   }
   yield return K.Escape;yield return 7;
   Assert(!Notebook107.IsOpen,"Voltar da apuração");
  }
  static IEnumerator Ask15(VillageDialogue10 talk,int i){
   int n=i==0?0:i-1;
   int index=Read<int>(talk,"deskIndex");
   Assert(index>=0,"Disponibilidade da pergunta "+i);
   for(int j=0;j<18&&Read<int>(talk,"choice")!=index;j++){yield return K.DownArrow;yield return 2;}
   Assert(Read<int>(talk,"choice")==index,"Selecionar pergunta");
   Frame("pergunta-"+n);yield return 5;yield return K.E;yield return 6;
   Assert(Read<int>(talk,"pendingDesk")==n&&(Campaign163.GetInt("Colares.Follow15")&(1<<n))==0,"Não antecipar resposta");
   float until=Time.unscaledTime+1.45f;
   while(Time.unscaledTime<until)yield return 2;
   Frame("depoimento-"+n);yield return 4;
   for(int j=0;j<3&&!Read<bool>(talk,"choosing");j++){yield return K.E;yield return 5;}
   Assert(Read<int>(talk,"deskIndex")==-1&&(Campaign163.GetInt("Colares.Follow15")&(1<<n))!=0,"Anotar resposta uma vez");
   Debug.Log($"RC15 depoimento={i} máscara={Campaign163.GetInt("Colares.Follow15")}");
  }
 }
}
