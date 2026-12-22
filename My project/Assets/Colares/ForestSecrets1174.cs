using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public class ForestSecrets1174:MonoBehaviour {
 public Transform[] clues; public Light distantLight;
 readonly string[] titles={Lex.Key("ForestSecrets.0"),Lex.Key("ForestSecrets.1"),Lex.Key("ForestSecrets.2")};
 readonly string[] notes={Lex.Key("ForestSecrets.3"),Lex.Key("ForestSecrets.4"),Lex.Key("ForestSecrets.5")};
 int mask;float encounter;bool triggered;
 void Start()=>Restore();
 internal void Restore(){encounter=0;triggered=false;mask=Campaign163.GetInt("Colares.Forest1174",0);for(int i=0;i<clues.Length;i++)if(clues[i])clues[i].gameObject.SetActive((mask&(1<<i))==0);if(distantLight)distantLight.enabled=false;}
 internal int Nearby(){
  float best=float.PositiveInfinity;
  return Nearby(ref best);
 }
 internal int Nearby(ref float best)=>InteractionFocus120.Paper(InteractionFocus120.View(),clues,Mathf.Min(clues.Length,titles.Length),null,null,ref best);
 void Update(){
  if(Time.timeScale<=0)return;
  var cam=InteractionFocus120.View();if(!cam)return;
  if(Tap(Cmd.Use)&&InteractionFocus120.Target()==this){
   int i=Nearby();if(i<0)return;
   mask|=1<<i;Campaign163.SetInt("Colares.Forest1174",mask);PlayerPrefs.Save();
   clues[i].gameObject.SetActive(false);
   Notebook107.ReadField(titles[i]);
  }
 if(!triggered&&Vector3.Distance(cam.transform.position,new Vector3(238,1,35))<12){triggered=true;encounter=12;}if(distantLight){encounter=Mathf.Max(0,encounter-Time.deltaTime);distantLight.enabled=encounter>0;distantLight.intensity=2.5f*Mathf.Sin(Mathf.PI*encounter/12)*(.8f+.2f*Mathf.Sin(Time.time*2));}}
 void OnGUI(){
  if(InteractionFocus120.Target()==this&&!Notebook107.IsOpen)RetroPrompt143.Draw(Label(Cmd.Use),Lex.Key("AbandonedInvestigation.6"));
 }
 internal void DrawNotes(GUIStyle title,GUIStyle ink){
  for(int i=0;i<titles.Length;i++)if((mask&(1<<i))!=0)Notebook107.FieldEntry(titles[i],notes[i],title,ink);
 }
}
}