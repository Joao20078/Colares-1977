using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
[DisallowMultipleComponent]
public sealed class FieldArchive134 : MonoBehaviour {
 static readonly string[] titles={"Margem do rio","Trilha da mata","Vila do norte","Capela secundaria"};
 static readonly string[] notes={"O reflexo da luz parece mudar com a corrente. Preciso comparar este ponto com os relatos dos moradores.","A vegetacao abafa os sons da vila. As observacoes feitas aqui devem registrar a direcao e as condicoes do tempo.","Os relatos da vila do norte divergem em pequenos detalhes. Vale comparar os depoimentos antes de tirar conclusoes.","O silencio deste lugar contrasta com a movimentacao da vila. Registro apenas o que pude observar."};
 static readonly Vector3[] sites={new Vector3(-48,0,-25),new Vector3(150,0,18),new Vector3(0,0,145),new Vector3(0,0,177)};
 Transform player; int mask,near=-1;float notice;bool opened;Vector2 scroll; public static bool IsOpen{get;private set;} public static int ClosedFrame{get;private set;}=-1; void Close(){if(opened)ClosedFrame=Time.frameCount;opened=false;IsOpen=false;} void OnDisable(){Close();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<FieldArchive134>())new GameObject("RC134 Field Archive").AddComponent<FieldArchive134>();}
 void Start(){var p=FindFirstObjectByType<FoundationPlayer>();if(p)player=p.transform;mask=PlayerPrefs.GetInt("colares.fieldarchive134",0);}
 void Update(){
 var k=Keyboard.current;if(!player||k==null)return;
 if(Time.timeScale==0||VillageDialogue10.Speaking!=null){Close();near=-1;return;}
 mask=PlayerPrefs.GetInt("colares.fieldarchive134",0);
 if(k.f6Key.wasPressedThisFrame){if(opened)Close();else if(!InteractionFocus120.Blocked()){opened=true;IsOpen=true;}}
 if(opened&&k.escapeKey.wasPressedThisFrame)Close();if(!opened&&InteractionFocus120.Blocked()){near=-1;return;}
 near=-1;float best=5;
 for(int i=0;i<sites.Length;i++){if((mask&(1<<i))!=0)continue;var d=player.position-sites[i];d.y=0;if(d.magnitude<best){best=d.magnitude;near=i;}}
 if(!opened&&near>=0&&k.f5Key.wasPressedThisFrame){mask|=1<<near;PlayerPrefs.SetInt("colares.fieldarchive134",mask);PlayerPrefs.Save();notice=Time.unscaledTime+3;near=-1;}
 }
 void OnGUI(){
 if(Time.timeScale==0||VillageDialogue10.Speaking!=null)return;
 var old=GUI.color;int depth=GUI.depth;GUI.depth=-150;
 if(opened){float w=Mathf.Min(650,Screen.width-32),h=Mathf.Min(430,Screen.height-32);var r=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);GUI.color=new Color(.08f,.10f,.07f,.97f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;GUILayout.BeginArea(new Rect(r.x+20,r.y+16,w-40,h-32));GUILayout.Label("ARQUIVO DE CAMPO | F6 fechar");GUILayout.Label("Observacoes opcionais - narrativa ficticia");scroll=GUILayout.BeginScrollView(scroll);for(int i=0;i<titles.Length;i++){GUILayout.Label((mask&(1<<i))!=0?titles[i]+": "+notes[i]:"Observacao ainda nao registrada");GUILayout.Space(12);}GUILayout.EndScrollView();GUILayout.EndArea();}
 else if(near>=0||Time.unscaledTime<notice){var r=new Rect(16,Screen.height-100,Mathf.Min(430,Screen.width-32),42);GUI.color=new Color(.08f,.10f,.07f,.92f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;GUI.Label(new Rect(r.x+10,r.y+8,r.width-20,30),near>=0?"F5 - Registrar observacao: "+titles[near]:"Observacao registrada | F6 arquivo");}
 GUI.color=old;GUI.depth=depth;
 }
}
}