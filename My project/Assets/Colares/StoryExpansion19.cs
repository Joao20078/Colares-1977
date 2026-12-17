using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class StoryExpansion19 : MonoBehaviour {
 public Investigation11 original;
 public Transform[] clues;
 public string[] titles,notes;
 public int progress;
 bool journal;
 float notice;
 int focus=-1;
 void Start(){progress=Mathf.Clamp(PlayerPrefs.GetInt("Colares.Expansion19",0),0,clues.Length);for(int i=0;i<clues.Length;i++)if(clues[i])clues[i].gameObject.SetActive(i>=progress);}
 void Update(){
 focus=-1;if(!original||original.collected<8||Time.timeScale==0)return;
 var k=Keyboard.current;if(k==null)return;
 if(k.nKey.wasPressedThisFrame)journal=!journal;
 var cam=Camera.main;
 if(cam&&progress<clues.Length&&clues[progress]){
 var d=clues[progress].position-cam.transform.position;
 if(d.magnitude<3&&Vector3.Dot(cam.transform.forward,d.normalized)>.6f)focus=progress;
 }
 if(!journal&&focus>=0&&k.gKey.wasPressedThisFrame){clues[focus].gameObject.SetActive(false);progress++;focus=-1;notice=Time.unscaledTime+4;PlayerPrefs.SetInt("Colares.Expansion19",progress);PlayerPrefs.Save();}
 }
 void OnGUI(){
 if(!original||original.collected<8||Time.timeScale==0)return;
 string chapter=progress<2?"05 - Arquivos esquecidos":progress<4?"06 - O silencio da capela":progress<6?"07 - Alem da vila":"08 - O relato final";
 GUILayout.BeginArea(new Rect(12,180,Mathf.Min(520,Screen.width-24),100),GUI.skin.box);
 GUILayout.Label(chapter);GUILayout.Label(progress<titles.Length?"Objetivo: "+titles[progress]:"Campanha concluida. O misterio permanece.");GUILayout.Label("Novas evidencias: "+progress+"/"+clues.Length+" | N: arquivo");GUILayout.EndArea();
 if(focus>=0&&!journal)GUI.Label(new Rect(Screen.width/2-130,Screen.height*.65f,300,30),"G - Registrar documento");
 if(Time.unscaledTime<notice)GUI.Label(new Rect(Screen.width/2-150,Screen.height*.25f,330,30),"Documento registrado no arquivo.");
 if(journal){float w=Mathf.Min(740,Screen.width-40);GUILayout.BeginArea(new Rect((Screen.width-w)/2,30,w,Screen.height-60),GUI.skin.box);GUILayout.Label("ARQUIVO COMPLEMENTAR | MIGUEL ALMEIDA");for(int i=0;i<progress;i++){GUILayout.Label(titles[i]);GUILayout.Label(notes[i]);GUILayout.Space(8);}GUILayout.Label("N - Fechar");GUILayout.EndArea();}
 }
}
}
