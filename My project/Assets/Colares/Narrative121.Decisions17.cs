using UnityEngine;

namespace Colares {
public sealed partial class Narrative121 {
 // Each interview can clear one paraphrase. No testimony string is ever
 // interpolated into the public copy. Silence is the default for older slots.
 const string Terms="Colares.Terms17",ReaderKey="Colares.Review17",Article="Colares.Article17";
 const int Paper=1,Field=2,Quiet=3,FirstQuote=4;
 internal static string Word(string key)=>Lex.Key("Print17."+key);
 static int Decision(int terms,int id)=>id is >=0 and <6?(terms>>(id*2))&3:0;
 internal static int Agreement(int id)=>Decision(Campaign163.GetInt(Terms),id);
 internal static bool CanAgree(int id)=>id is >=0 and <6&&Campaign163.Active>=0&&!Menu16.FreeExploration&&!Filed&&
  Agreement(id)==0&&VillageDialogue10.InConfidence(id)&&
  (CampaignDirector174.Listened(id)||CampaignDirector174.Returned(id)||VillageDialogue10.Helped(id));
 internal static string Response(int id,int decision)=>Word((decision==1?"allow":"seal")+id);
 internal static void Agree(int id,int decision){
  if(!CanAgree(id)||decision is not (1 or 2))return;
  Campaign163.SetInt(Terms,Campaign163.GetInt(Terms)|(decision<<(id*2)));
  Campaign163.SetInt(ReaderKey,id+1);
 }
 internal static void Margin(int id,GUIStyle label,GUIStyle ink){
  int decision=Agreement(id);
  if(decision is not (1 or 2))return;
  GUILayout.Space(10);
  Lex.Line(Word(decision==1?"permit":"protect"),label);
  Lex.Line("“"+Response(id,decision)+"”",ink);
  if(decision==1)Lex.Line(Word("public"+id),ink);
 }
 // Only the last person consulted reads back the sheet. Preserve the
 // original reader and return line in slots filed before this revision.
 internal static int Reader17 {
  get {
   int who=Campaign163.GetInt(ReaderKey)-1;
   return Agreement(who) is 1 or 2?who:CampaignDirector174.LastReader;
  }
 }
 static int Published=>Campaign163.GetInt(Article);
 internal static bool NewCopy=>Published!=0;
 internal static string Return17 {
  get {
   if(!NewCopy)return CampaignDirector174.ReturnLine;
   int who=Reader17;
   if(Agreement(who)==2)return Word("kept");
   if(Agreement(who)==1)return Published==FirstQuote+who?Word("read"):Word("omitted");
   return who>=0?Word("listen"):CampaignDirector174.ReturnLine;
  }
 }
 internal static string LastLine=>!NewCopy?Lex.Key("Via.name"):
  Word(Published>=FirstQuote?"signed":Published==Quiet||Campaign163.GetInt(Terms)!=0?"promise":"alone");
 static int Passage(bool community){
  if(!community)return (Campaign163.GetInt("Colares.FieldRoute13")&8)!=0?Field:Paper;
  return SelectAccount(Campaign163.GetInt(Terms),Reader17);
 }
 static int SelectAccount(int terms,int reader){
  if(Decision(terms,reader)==1)return FirstQuote+reader;
  for(int i=0;i<6;i++)if(Decision(terms,i)==1)return FirstQuote+i;
  return Quiet;
 }
 static string Paragraph(int passage)=>passage switch{
  Paper=>Word("records"),Field=>Word("field"),
  >=FirstQuote and <10=>Word("public"+(passage-FirstQuote)),_=>Word("street")
 };
 internal static string Preview(bool community)=>Paragraph(Passage(community));
 internal static string Reading=>Word(Published>=FirstQuote?"chosen":Published==Quiet?"windows":Published==Field?"hands":"dates");
 internal static string AfterPress(int id){
  int decision=Agreement(id);
  if(NewCopy&&decision==2)return Word("kept");
  if(NewCopy&&decision==1)return Word(Published==FirstQuote+id?"read":"omitted");
  return null;
 }
 internal static string Reflection17(int index){
  if(index==0)return Word("motive");
  if(index==2&&(Campaign163.GetInt("Colares.Follow15")&2)!=0)return Word("tuning");
  if(index==4)return Word("dates");
  if(index==6&&Campaign163.GetInt(Terms)!=0)return Word("promiseNote");
  return Reflections[index];
 }
}
}
