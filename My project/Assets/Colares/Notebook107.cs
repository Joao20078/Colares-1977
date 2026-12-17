using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
namespace Colares {
public sealed class Notebook107:MonoBehaviour {
 Investigation11 investigation;StoryExpansion19 expansion;bool open;Vector2 scroll;int selected;int mask;
 readonly string[] headings={"A chegada","Relatos contraditórios","O silêncio do rádio","O rio","A capela","O arquivo","Além da vila","Conclusão provisória"};
 readonly string[] notes={"Cheguei para ouvir os moradores. Preciso separar observações de interpretações.","Alguns descrevem uma luz sobre o rio; outros mencionam as árvores. Podem estar falando de acontecimentos diferentes.","A interrupção do rádio merece atenção. Uma falha elétrica também é uma hipótese.","O brilho observado não basta para identificar sua origem. Registrar localização e condições do céu.","O silêncio relatado na capela pode ter explicações comuns. Comparar os horários dos depoimentos.","Os registros da investigação precisam ser confrontados com os testemunhos, sem preencher lacunas com suposições.","As observações distantes ampliam o mistério, mas não confirmam uma causa.","Meu relatório deve distinguir o que observei, o que ouvi e o que ainda não consigo explicar."};
 readonly string[] questions={"Quem estava presente?","Os relatos descrevem a mesma noite?","Outros aparelhos falharam?","O que consigo registrar em fotografia?","Os horários coincidem?","Quais informações têm confirmação independente?","Há uma explicação alternativa?","Quais dúvidas permanecem?"};
 public static bool IsOpen {get;private set;}
 void Start(){investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();}
 void Update(){var k=Keyboard.current;if(k==null)return;if(Time.timeScale<=0||VillageDialogue10.Speaking||OptionalArchive68.IsOpen){Close();return;}if(k.uKey.wasPressedThisFrame){if(open)Close();else{open=true;IsOpen=true;}}if(open&&k.escapeKey.wasPressedThisFrame)Close();int progress=(investigation?investigation.collected:0)+(expansion?expansion.progress:0);mask=0;for(int i=0;i<8;i++)if(progress>=i*2)mask|=1<<i;}
 void Close(){open=false;IsOpen=false;}
 void OnDisable(){Close();}
 void OnGUI(){if(!open)return;float w=Mathf.Min(780,Screen.width-40),h=Mathf.Min(510,Screen.height-40);var rect=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);GUI.Box(rect,"");GUILayout.BeginArea(new Rect(rect.x+18,rect.y+14,w-36,h-28));GUILayout.Label("CADERNO DE CAMPO | MIGUEL ALMEIDA");GUILayout.Label("Anotações ficcionais da campanha • U / Esc para fechar");scroll=GUILayout.BeginScrollView(scroll);for(int i=0;i<8;i++){if((mask&(1<<i))==0)continue;if(GUILayout.Button(headings[i]))selected=i;if(selected==i){GUILayout.Label(notes[i],new GUIStyle(GUI.skin.label){wordWrap=true});GUILayout.Label("Questão pendente: "+questions[i],new GUIStyle(GUI.skin.label){wordWrap=true});}}GUILayout.EndScrollView();GUILayout.EndArea();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Notebook107>())new GameObject("RC107 Field notebook").AddComponent<Notebook107>();}
}
}