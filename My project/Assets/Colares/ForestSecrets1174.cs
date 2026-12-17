using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public class ForestSecrets1174:MonoBehaviour {
 public Transform[] clues; public Light distantLight;
 readonly string[] titles={"Caderno da cabana","Registro do igarape","Carta sem destinatario"};
 readonly string[] notes={"12 de outubro de 1977. Uma claridade apareceu acima das copas. O ruido dos insetos cessou por alguns instantes.","O pescador anotou reflexos incomuns na agua. Nao conseguiu identificar a origem.","Se voltar a ver aquela luz, anotarei o lugar e procurarei outras testemunhas."};
 int mask,selected=-1;float encounter;bool triggered;
 void Start(){mask=PlayerPrefs.GetInt("Colares.Forest1174",0);for(int i=0;i<clues.Length;i++)if(clues[i])clues[i].gameObject.SetActive((mask&(1<<i))==0);if(distantLight)distantLight.enabled=false;}
 int Nearby(){var cam=InteractionFocus120.View();if(!cam)return -1;for(int i=0;i<clues.Length&&i<titles.Length;i++)if(clues[i]&&(mask&(1<<i))==0&&Vector3.Distance(cam.transform.position,clues[i].position)<2.5f)return i;return -1;}
 void Update(){if(Locations1213.IsOpen||Inventory1202.IsOpen||VillageDialogue10.Speaking||Time.timeScale==0)return;var k=Keyboard.current;if(k==null)return;var cam=InteractionFocus120.View();if(!cam)return;if(selected>=0){if(k.kKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame)selected=-1;return;}if(k.kKey.wasPressedThisFrame&&!OptionalArchive68.IsOpen&&!Notebook107.IsOpen&&VillageDialogue10.Speaking==null){int i=Nearby();if(i>=0){mask|=1<<i;PlayerPrefs.SetInt("Colares.Forest1174",mask);PlayerPrefs.Save();clues[i].gameObject.SetActive(false);selected=i;}}
 if(!triggered&&Vector3.Distance(cam.transform.position,new Vector3(238,1,35))<12){triggered=true;encounter=12;}if(distantLight){encounter=Mathf.Max(0,encounter-Time.deltaTime);distantLight.enabled=encounter>0;distantLight.intensity=2.5f*Mathf.Sin(Mathf.PI*encounter/12)*(.8f+.2f*Mathf.Sin(Time.time*2));}}
 void OnGUI(){if(Locations1213.IsOpen||Inventory1202.IsOpen||Time.timeScale==0)return;if(selected>=0){float w=Mathf.Min(620,Screen.width-40);GUILayout.BeginArea(new Rect((Screen.width-w)/2,Screen.height*.58f,w,150),GUI.skin.box);GUILayout.Label(titles[selected],GUI.skin.box);GUILayout.Label(notes[selected]);GUILayout.Label("Documento ficcional | K para fechar");GUILayout.EndArea();}else if(Nearby()>=0&&!OptionalArchive68.IsOpen&&!Notebook107.IsOpen)GUI.Label(new Rect(Screen.width/2-130,Screen.height*.78f,260,30),"K - Examinar documento");}
}
}