using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public class AbandonedInvestigation1192:MonoBehaviour {
 public Transform[] documents;
 public Light[] glows;
 readonly string[] titles={"Diario da residencia","Registro da capela","Caderno de observacao"};
 readonly string[] notes={"Outubro de 1977. Os moradores comentam sobre claridades no horizonte. A origem permanece desconhecida.","Durante a noite, testemunhas relataram uma luz distante. Os relatos divergem quanto a cor e ao movimento.","As observacoes foram anotadas em noites diferentes. Precisamos comparar os horarios e ouvir outras testemunhas."};
 int mask,selected; bool journal; float pulse; int active=-1;
 const string Key="Colares.Abandoned1192";
 void Start(){mask=PlayerPrefs.GetInt(Key,0);for(int i=0;i<documents.Length;i++)if(documents[i])documents[i].gameObject.SetActive((mask&(1<<i))==0);foreach(var l in glows)if(l)l.enabled=false;}
 int Nearby(){var cam=InteractionFocus120.View();if(!cam)return -1;for(int i=0;i<documents.Length&&i<3;i++){var d=documents[i];if(!d||!d.gameObject.activeInHierarchy)continue;var delta=d.position-cam.transform.position;if(delta.magnitude<2.5f&&Vector3.Dot(cam.transform.forward,delta.normalized)>.65f){if(!Physics.Linecast(cam.transform.position,d.position,out RaycastHit hit)||hit.transform==d)return i;}}return -1;}
 void Update(){if(Locations1213.IsOpen||Inventory1202.IsOpen||VillageDialogue10.Speaking||Time.timeScale==0)return;var k=Keyboard.current;if(k==null)return;if(pulse>0){pulse=Mathf.Max(0,pulse-Time.deltaTime);if(active>=0&&active<glows.Length&&glows[active]){glows[active].enabled=pulse>0;glows[active].intensity=2*Mathf.Sin(Mathf.PI*pulse/8);}}if(k.iKey.wasPressedThisFrame){journal=!journal;return;}if(journal){if(k.escapeKey.wasPressedThisFrame)journal=false;if(k.leftArrowKey.wasPressedThisFrame)selected=(selected+2)%3;if(k.rightArrowKey.wasPressedThisFrame)selected=(selected+1)%3;return;}if(k.bKey.wasPressedThisFrame){int i=Nearby();if(i<0)return;mask|=1<<i;PlayerPrefs.SetInt(Key,mask);PlayerPrefs.Save();documents[i].gameObject.SetActive(false);selected=i;journal=true;if(active>=0&&active<glows.Length&&glows[active])glows[active].enabled=false;active=i;pulse=8;}}
 void OnGUI(){if(Locations1213.IsOpen||Inventory1202.IsOpen||Time.timeScale==0)return;if(journal){float w=Mathf.Min(620,Screen.width-40);GUILayout.BeginArea(new Rect((Screen.width-w)/2,Screen.height*.55f,w,180),GUI.skin.box);GUILayout.Label("ARQUIVO DOS LOCAIS ABANDONADOS",GUI.skin.box);int count=0;for(int i=0;i<3;i++)if((mask&(1<<i))!=0)count++;GUILayout.Label("Descobertas: "+count+"/3");GUILayout.Label(titles[selected]);GUILayout.Label((mask&(1<<selected))!=0?notes[selected]:"Documento ainda nao encontrado.");GUILayout.Label("Setas: paginas | I ou ESC: fechar | Relatos ficcionais");GUILayout.EndArea();}else if(Nearby()>=0)GUI.Label(new Rect(Screen.width/2-100,Screen.height*.8f,240,30),"B - Registrar documento");}
}
}