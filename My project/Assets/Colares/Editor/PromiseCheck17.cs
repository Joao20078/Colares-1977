using System.Collections;
using System.Linq;
using UnityEngine;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  const string Decisions17="Colares.Terms17", Copy17="Colares.Article17";
  static IEnumerator Promise17(VillageDialogue10 talk,int i){
   int before=Campaign163.GetInt(Decisions17);
   bool hold=Arg("-variety13")||i is 1 or 3 or 4;
   int index=Read<int>(talk,"termsIndex");
   Assert(index>=0&&Read<bool>(talk,"choosing"),"Acordo disponível "+i);
   for(int turn=0;turn<19&&Read<int>(talk,"choice")!=index;turn++){yield return K.DownArrow;yield return 3;}
   Assert(Read<int>(talk,"choice")==index,"Perguntar "+i);
   yield return K.E;yield return 4;
   Assert(Read<bool>(talk,"discussing"),"Discutir condições "+i);
   if(i==0){
    yield return K.UpArrow;yield return 4;yield return K.E;yield return 4;
    Assert(!Read<bool>(talk,"discussing")&&Campaign163.GetInt(Decisions17)==before,"Adiar sem registrar");
    Assert(Read<int>(talk,"choice")==index,"Retomar assunto");
    yield return K.E;yield return 5;
   }
   if(hold){yield return K.DownArrow;yield return 4;}
   Frame("acordo-"+i);yield return 4;
   yield return K.E;yield return 6;
   float until=Time.unscaledTime+1.26f;
   while(Time.unscaledTime<until)yield return 2;
   Assert(!Read<bool>(talk,"choosing")&&Campaign163.GetInt(Decisions17)==before,"Não registrar antes da leitura");
   Frame("resposta-"+i);yield return 3;
   yield return K.E;yield return 6;
   int expected=before|((hold?2:1)<<(2*i));
   Assert(Campaign163.GetInt(Decisions17)==expected&&Read<int>(talk,"termsIndex")==-1,"Acordo único "+i);
   Debug.Log($"RC17 entrevista={i} reserva={hold} estado={expected} leitor={Campaign163.GetInt("Colares.Review17")}");
  }
  static void CopyCheck17(bool field,string stage){
   int code=Campaign163.GetInt(Copy17),v=Campaign163.GetInt(Decisions17);
   bool old=Arg("-old17");
   Debug.Log($"RC17 {stage} acordo={v} texto={code} entrada={Campaign163.GetInt("Colares.Edition164")} confidências={Campaign163.GetInt("Colares.OffRecord12")}");
   if(old){Assert(v==0&&code==0,"Edição anterior intocada");return;}
   Assert(v==(field?2:1689)&&code==(field?2:9),"Restaurar acordos e edição");
   Assert(Campaign163.GetInt("Colares.Edition164")== (field?1:2),"Abertura");
   var flags=BindingFlags17();
   var story=typeof(Narrative121);
   var body=Lex.Show((string)story.GetMethod("Account",flags).Invoke(null,null));
   var line=Lex.Show((string)story.GetProperty("Return17",flags).GetValue(null));
   var last=Lex.Show((string)story.GetProperty("LastLine",flags).GetValue(null));
   Assert(body==Lex.Show(Lex.Key(field?"Print17.field":"Print17.public5")),"Parágrafo autorizado");
   Assert(line==Lex.Show(Lex.Key(field?"Print17.kept":"Print17.read")),"Resposta à prova");
   Assert(last==Lex.Show(Lex.Key(field?"Print17.promise":"Print17.signed")),"Desfecho");
   for(int id=0;id<6;id++)
    Assert(!body.Contains(Lex.Show(Lex.Key("Thread.trust"+id)))&&!body.Contains(Lex.Show(Lex.Key("Via.voice"+id))),"Não transcrever sigilo "+id);
   story.GetMethod("FileCopy",flags).Invoke(null,new object[]{field?1:0,field});
   Assert(Campaign163.GetInt(Copy17)==code&&Campaign163.GetInt("Colares.Edition164")== (field?1:2),"Não reeditar após envio");
   Debug.Log($"RC17 texto={body} retorno={line} carbono={last}");
  }
  // Pure selection check, independent of the slot or playthrough.
  static void AllPermissions17(){
   var pick=typeof(Narrative121).GetMethod("SelectAccount",BindingFlags17());
   for(int trits=0;trits<729;trits++){
    int packed=0,n=trits,allowed=0;
    for(int i=0;i<6;i++,n/=3){
     if(n%3==1)allowed|=1<<i;
     packed|=(n%3)<<(2*i);
    }
    for(int last=-1;last<6;last++){
     int id=(int)pick.Invoke(null,new object[]{packed,last})-4;
     bool valid=allowed==0?id==-1:id>=0&&id<6&&(allowed&(1<<id))!=0;
     Assert(valid&&(last<0||(allowed&(1<<last))==0||last==id),"Sigilo, prioridade e observação própria");
    }
   }
   Debug.Log("RC17 seleção isolada 729 combinações x 7 leitores = 5103 verificações");
  }
  static IEnumerator Reprint17(Cinematic15 scene){
   AllPermissions17();
   bool old=Arg("-old17");
   Assert(Campaign163.GetInt(Decisions17)==(old?0:1689)&&Campaign163.GetInt(Copy17)==0,"Retomar antes de fechar o jornal");
   for(int i=0;i<240&&!Read<bool>(scene,"editingCopy");i++)yield return 1;
   Assert(Read<bool>(scene,"editingCopy"),"Abrir revisão");
   yield return K.DownArrow;yield return 4;yield return K.RightArrow;yield return 5;
   Assert(Read<int>(scene,"lead")==1&&Read<bool>(scene,"community")&&Campaign163.GetInt(Copy17)==0,"Prévia de rádio");
   Frame("previa");yield return 5;
   if(Arg("-skip17"))yield break;
   yield return K.E;yield return 6;
   int code=old?3:9;
   Assert(Campaign163.GetInt(Copy17)==code,"Somente publicação autorizada");
   var flags=BindingFlags17();
   var lead=typeof(Narrative121).GetMethod("Lead",flags);
   var reaction=typeof(Narrative121).GetProperty("Return17",flags);
   Assert(Lex.Show((string)reaction.GetValue(null))==Lex.Show(Lex.Key(old?"Print17.listen":"Print17.read")),"Reação na leitura");
   for(int i=0;i<240&&Read<float>(scene,"elapsed")<10;i++)yield return 1;
   Assert(Read<float>(scene,"elapsed")>=10,"Exibir prova");
   Time.captureDeltaTime=.025f;
   for(int i=0;i<(old?1:Lex.Codes.Length);i++){
    Lex.Select(i);yield return 4;
    var text=Lex.Show((string)lead.Invoke(null,new object[]{1}));
    Assert(text==Lex.Show(Lex.Key("Print17.radio"))&&text!=Lex.Show(Lex.Key("Press.lead1")),"Preservar endereço");
    Frame("prova-"+Lex.Codes[i]);yield return 4;
   }
   Lex.Select(0);Time.captureDeltaTime=.085f;
   for(int i=0;i<240&&Read<float>(scene,"elapsed")<19;i++)yield return 1;
   Assert(Read<float>(scene,"elapsed")>=19,"Reação do leitor");
   Frame("leitor");yield return 4;
   Debug.Log($"RC17 prova revista texto={code} acordo={Campaign163.GetInt(Decisions17)} idiomas={(old?1:Lex.Codes.Length)}");
  }
  static System.Reflection.BindingFlags BindingFlags17()=>System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic;
 }
}
