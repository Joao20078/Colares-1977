using UnityEngine;
namespace Colares {
public sealed partial class VillageDialogue10 {
 // A neighbor can follow up on an ordinary job. Each pair owns two bits:
 // unseen, invited, first arrangement or second arrangement.
 const string NeighborsKey="Colares.Vizinhos16";
 static readonly int[] starts={0,3,5}, ends={1,2,4};
 int neighborIndex=-1,offerPair=-1,resolvePair=-1,arrangement;
 bool suggesting;
 static int State(int pair)=>(Campaign163.GetInt(NeighborsKey)>>(pair*2))&3;
 static string Story(int pair,string part)=>Lex.Key("Life16."+part+pair);
 static void SetStory(int pair,int state){
  if(Campaign163.Active<0||pair<0)return;
  int shift=pair*2;
  Campaign163.SetInt(NeighborsKey,(Campaign163.GetInt(NeighborsKey)&~(3<<shift))|(state<<shift));
 }
 static int Link(int id)=>id switch{0 or 1=>0,2 or 3=>1,4 or 5=>2,_=>-1};
 internal static int NeighborsVisited(){
  int mask=0;
  for(int i=0;i<3;i++){
   int state=State(i);
   if(state>0)mask|=1<<starts[i];
   if(state>=2)mask|=1<<ends[i];
  }
  return mask;
 }
 internal static void PersonalNotes(int id,GUIStyle ink,GUIStyle label){
  int pair=Link(id);
  if(pair<0||State(pair)==0)return;
  int state=State(pair);
  GUILayout.Space(8);
  Lex.Line(Objectives1201.ResidentName(starts[pair]),label);
  Lex.Line("“"+Story(pair,"start")+"”",ink);
  GUILayout.Space(12);
  if(state==1){
   Lex.Line(Lex.Key("Trail.lead")+"   ·   "+Objectives1201.ResidentName(ends[pair]),label);
   Lex.Line(Story(pair,"ask"),ink);
  }
  else{
   Lex.Line("Miguel",label);
   Lex.Line(Story(pair,"ask")+"  "+Story(pair,state==2?"left":"right"),ink);
   GUILayout.Space(12);
   Lex.Line(Objectives1201.ResidentName(ends[pair]),label);
   Lex.Line("“"+Story(pair,state==2?"one":"two")+"”",ink);
   if((Campaign163.GetInt("Colares.Recado16")&(1<<starts[pair]))!=0){
    GUILayout.Space(12);
    Lex.Line(Objectives1201.ResidentName(starts[pair]),label);
    Lex.Line("“"+Story(pair,state==2?"later":"other")+"”",ink);
   }
   GUILayout.Space(16);
   Lex.Line(Story(pair,"note"),label);
  }
  GUILayout.Space(9);
 }
 internal static bool Helped(int id){
  int pair=Link(id);
  return pair>=0&&State(pair)>=2;
 }
 internal static bool AnyHelp=>Helped(0)||Helped(3)||Helped(5);

 // This uses the normal topic list, key bindings, text reveal and cancellation.
 int termsIndex=-1,pendingTerms;
 bool discussing;
 void Discuss(){
  normalVisits=visitedTopics;visitedTopics=0;
  discussing=choosing=true;choice=0;
  offer=Narrative121.Word(residentId==0?"offer":"offer"+residentId);
  topics=new[]{Narrative121.Word("ask"),Narrative121.Word("hold"),Lex.Key("VillageDialogue.105")};
 }
 void ChooseTerms(int index){
  discussing=false;visitedTopics=normalVisits;
  if(index==2){Questions();return;}
  pendingTerms=index+1;
  lines=new[]{Narrative121.Response(residentId,pendingTerms)};
  choosing=false;secondTopic=true;page=0;recordMargin=false;
 }
 static string Familiar(int id){
  int pair=Link(id);
  if(pair<0)return null;
  int state=State(pair);
  if(state>=2&&id==starts[pair])return Story(pair,state==2?"later":"other");
  return null;
 }
 void AddNeighborTopic(System.Collections.Generic.List<string> prompts){
  neighborIndex=-1;
  int pair=Link(residentId);
  if(pair<0||residentId!=ends[pair]||State(pair)!=1)return;
  neighborIndex=prompts.Count;
  prompts.Add(Story(pair,"ask"));
 }
 void SuggestPlan(){
  int pair=Link(residentId);
  normalVisits=visitedTopics;visitedTopics=0;
  suggesting=choosing=true;choice=0;
  offer=Story(pair,"offer");
  topics=new[]{Story(pair,"left"),Story(pair,"right"),Lex.Key("VillageDialogue.105")};
 }
 void PickPlan(int index){
  suggesting=false;visitedTopics=normalVisits;
  if(index==2){Questions();return;}
  resolvePair=Link(residentId);arrangement=index+2;
  lines=new[]{Story(resolvePair,index==0?"one":"two")};
  choosing=false;secondTopic=true;page=0;recordMargin=false;
 }
 void FinishPlan(){
  if(offerPair>=0&&State(offerPair)==0)SetStory(offerPair,1);
  if(resolvePair>=0&&State(resolvePair)==1)SetStory(resolvePair,arrangement);
  offerPair=resolvePair=-1;
 }
}
}
