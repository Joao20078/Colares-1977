using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Locations1213:MonoBehaviour {
 public static bool IsOpen {get;private set;}
 public static int ClosedFrame {get;private set;}=-1;
 static readonly string[] Names={"Residência abandonada","Capela esquecida","Posto de observação","Cabana na floresta"};
 static readonly string[] Tasks={"Procure o diário e compare os relatos dos moradores.","Localize o registro e examine as diferenças entre testemunhos.","Consulte o caderno e compare os horários anotados.","Examine o caderno da cabana e os registros próximos ao igarapé."};
 static readonly string[] Findings={"O diário registra comentários sobre claridades, sem identificar sua origem.","As testemunhas divergem sobre cor e movimento.","Os registros foram produzidos em noites diferentes.","Os registros da floresta descrevem claridades e reflexos, sem confirmar uma causa."};
 static readonly Vector3[] Centers={new Vector3(-37,0,112),new Vector3(36,0,145),new Vector3(-36,0,178),new Vector3(238,0,35)};
 FoundationPlayer player;AbandonedInvestigation1192 abandoned;ForestSecrets1174 forest;int current=-1,seen,previous;float until;string notice;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){IsOpen=false;ClosedFrame=-1;if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Locations1213>())new GameObject("RC1213 Location investigation").AddComponent<Locations1213>();}
 void Start(){player=FindFirstObjectByType<FoundationPlayer>();abandoned=FindFirstObjectByType<AbandonedInvestigation1192>();forest=FindFirstObjectByType<ForestSecrets1174>();seen=PlayerPrefs.GetInt("Colares.Locations1213",0);previous=Completed();}
 bool Available(int i)=>i<3?abandoned&&abandoned.documents!=null&&i<abandoned.documents.Length&&abandoned.documents[i]:forest&&forest.clues!=null&&forest.clues.Length>0&&forest.clues[0];
 int Completed()=> (PlayerPrefs.GetInt("Colares.Abandoned1192",0)&7)|((PlayerPrefs.GetInt("Colares.Forest1174",0)&1)<<3);
 void Close(){IsOpen=false;ClosedFrame=Time.frameCount;}
 void OnDisable(){if(IsOpen)Close();}
 void Update(){if(!player)return;var k=Keyboard.current;if(IsOpen){if(Time.timeScale<=0||k!=null&&(k.mKey.wasPressedThisFrame||k.escapeKey.wasPressedThisFrame))Close();return;}if(InteractionFocus120.Blocked()||VillageDialogue10.Speaking||!InteractionFocus120.View())return;if(k!=null&&k.mKey.wasPressedThisFrame){IsOpen=true;return;}int complete=Completed();for(int i=0;i<4;i++){if(!Available(i))continue;if((complete&(1<<i))!=0&&(previous&(1<<i))==0){notice=Names[i]+": "+Findings[i];until=Time.unscaledTime+7;}if(Vector3.Distance(player.transform.position,Centers[i])<12&&(seen&(1<<i))==0){seen|=1<<i;PlayerPrefs.SetInt("Colares.Locations1213",seen);PlayerPrefs.Save();notice=Names[i]+": "+Tasks[i];until=Time.unscaledTime+7;}}previous=complete;}
 void OnGUI(){if(Time.timeScale<=0)return;if(IsOpen){float w=Mathf.Min(760,Screen.width-24);GUILayout.BeginArea(new Rect((Screen.width-w)/2,20,w,Screen.height-40),GUI.skin.box);GUILayout.Label("ROTEIRO COMPLEMENTAR | MIGUEL ALMEIDA");int done=Completed();for(int i=0;i<4;i++){if(!Available(i))continue;GUILayout.Space(8);GUILayout.Label(Names[i]+" | "+((done&(1<<i))!=0?"Registrado":(seen&(1<<i))!=0?"Visitado":"A explorar"));GUILayout.Label((done&(1<<i))!=0?Findings[i]:Tasks[i],new GUIStyle(GUI.skin.label){wordWrap=true});}GUILayout.Label("M / ESC: fechar | Registros ficcionais");GUILayout.EndArea();}else if(Time.unscaledTime<until&&!InteractionFocus120.Blocked()&&!VillageDialogue10.Speaking){var style=new GUIStyle(GUI.skin.label){wordWrap=true,alignment=TextAnchor.MiddleCenter};GUI.Label(new Rect(20,Screen.height*.58f,Screen.width-40,70),notice,style);}}
}
}