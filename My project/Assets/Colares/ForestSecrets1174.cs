using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public class ForestSecrets1174:MonoBehaviour {
 public Transform[] clues; public Light distantLight;
 readonly string[] titles={"Caderno da cabana","Registro do igarapé","Carta sem destinatário"};
 readonly string[] notes={"12 de outubro de 1977. Uma claridade apareceu acima das copas. O ruído dos insetos cessou por alguns instantes.","O pescador anotou reflexos incomuns na água. Não conseguiu identificar a origem.","Se voltar a ver aquela luz, anotarei o lugar e procurarei outras testemunhas."};
 int mask;float encounter;bool triggered;
 void Start()=>Restore();
 internal void Restore(){encounter=0;triggered=false;mask=PlayerPrefs.GetInt("Colares.Forest1174",0);for(int i=0;i<clues.Length;i++)if(clues[i])clues[i].gameObject.SetActive((mask&(1<<i))==0);if(distantLight)distantLight.enabled=false;}
 internal int Nearby(){
  var cam=InteractionFocus120.View();if(!cam)return -1;
  for(int i=0;i<clues.Length&&i<titles.Length;i++){
   var paper=clues[i];
   if(!paper||!paper.gameObject.activeInHierarchy||(mask&(1<<i))!=0)continue;
   var delta=paper.position-cam.transform.position;
   if(delta.sqrMagnitude>6.25f||Vector3.Dot(cam.transform.forward,delta.normalized)<.8f)continue;
   if(!Physics.Linecast(cam.transform.position,paper.position,out var hit,~0,QueryTriggerInteraction.Ignore)||hit.transform.IsChildOf(paper))return i;
  }
  return -1;
 }
 void Update(){
  if(Time.timeScale<=0)return;
  var cam=InteractionFocus120.View();if(!cam)return;
  if(Tap(Cmd.Use)&&InteractionFocus120.Target()==this){
   int i=Nearby();if(i<0)return;
   mask|=1<<i;PlayerPrefs.SetInt("Colares.Forest1174",mask);PlayerPrefs.Save();
   clues[i].gameObject.SetActive(false);
   Notebook107.ReadField(titles[i]);
  }
 if(!triggered&&Vector3.Distance(cam.transform.position,new Vector3(238,1,35))<12){triggered=true;encounter=12;}if(distantLight){encounter=Mathf.Max(0,encounter-Time.deltaTime);distantLight.enabled=encounter>0;distantLight.intensity=2.5f*Mathf.Sin(Mathf.PI*encounter/12)*(.8f+.2f*Mathf.Sin(Time.time*2));}}
 void OnGUI(){
  if(InteractionFocus120.Target()==this&&!Notebook107.IsOpen)RetroPrompt143.Draw(Label(Cmd.Use),"Examinar documento");
 }
 internal void DrawNotes(GUIStyle title,GUIStyle ink){
  for(int i=0;i<titles.Length;i++)if((mask&(1<<i))!=0)Notebook107.FieldEntry(titles[i],notes[i],title,ink);
 }
}
}