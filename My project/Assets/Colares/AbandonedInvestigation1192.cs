using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public class AbandonedInvestigation1192:MonoBehaviour {
 public Transform[] documents;
 public Light[] glows;
 readonly string[] titles={"Diário da residência","Registro da capela","Caderno de observação"};
 readonly string[] notes={"Outubro de 1977. Os moradores comentam sobre claridades no horizonte. A origem permanece desconhecida.","Durante a noite, testemunhas relataram uma luz distante. Os relatos divergem quanto à cor e ao movimento.","As observações foram anotadas em noites diferentes. Precisamos comparar os horários e ouvir outras testemunhas."};
 int mask; float pulse; int active=-1;
 const string Key="Colares.Abandoned1192";
 void Start()=>Restore();
 internal void Restore(){pulse=0;active=-1;mask=PlayerPrefs.GetInt(Key,0);for(int i=0;i<documents.Length;i++)if(documents[i])documents[i].gameObject.SetActive((mask&(1<<i))==0);foreach(var l in glows)if(l)l.enabled=false;}
 internal int Nearby(){var cam=InteractionFocus120.View();if(!cam)return -1;for(int i=0;i<documents.Length&&i<3;i++){var d=documents[i];if(!d||!d.gameObject.activeInHierarchy)continue;var delta=d.position-cam.transform.position;if(delta.magnitude<2.5f&&Vector3.Dot(cam.transform.forward,delta.normalized)>.65f){if(!Physics.Linecast(cam.transform.position,d.position,out RaycastHit hit)||hit.transform==d)return i;}}return -1;}
 void Update(){
  if(Time.timeScale<=0)return;
  var cam=InteractionFocus120.View();if(!cam)return;
  if(pulse>0){pulse=Mathf.Max(0,pulse-Time.deltaTime);if(active>=0&&active<glows.Length&&glows[active]){glows[active].enabled=pulse>0;glows[active].intensity=2*Mathf.Sin(Mathf.PI*pulse/8);}}
  if(Tap(Cmd.Use)&&InteractionFocus120.Target()==this){
   int i=Nearby();if(i<0)return;
   mask|=1<<i;PlayerPrefs.SetInt(Key,mask);PlayerPrefs.Save();
   documents[i].gameObject.SetActive(false);
   Notebook107.ReadField(titles[i]);
if(active>=0&&active<glows.Length&&glows[active])glows[active].enabled=false;active=i;pulse=8;}}
 void OnGUI(){
  if(InteractionFocus120.Target()==this&&!Notebook107.IsOpen)RetroPrompt143.Draw(Label(Cmd.Use),"Examinar documento");
 }
 internal void DrawNotes(GUIStyle title,GUIStyle ink){
  for(int i=0;i<titles.Length;i++)if((mask&(1<<i))!=0)Notebook107.FieldEntry(titles[i],notes[i],title,ink);
 }
}
}