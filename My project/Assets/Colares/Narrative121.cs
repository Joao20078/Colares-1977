using UnityEngine;
namespace Colares {
public sealed class Narrative121:MonoBehaviour {
 public static readonly string[] Chapters={"A chegada","Vozes da vila","O sinal","A luz sobre o rio","Arquivos esquecidos","O silêncio da capela","Além da vila","O relato final"};
 public static readonly string[] Reflections={"Vim de Belém para ouvir os moradores. Antes de escrever, preciso entender o que os trouxe até aqui.","Cada pessoa lembra de uma noite diferente. Vou separar o que viram daquilo que ouviram.","O rádio falhou. Isso pode ter várias causas; preciso comparar os horários.","O rio guarda relatos que ainda não consigo conciliar.","Os arquivos do distrito norte podem esclarecer a sequência dos acontecimentos.","Na capela, o silêncio também faz parte dos testemunhos. Não devo confundir impressão com evidência.","As trilhas e os relatos da floresta oferecem novas perguntas. Vou registrar o que encontrar.","Meu relatório precisa reconhecer as lacunas. Não posso transformar uma hipótese em certeza."};
 Investigation11 main;StoryExpansion19 extra;Cinematic15 cinematic;int last=-1;float until;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Narrative121>())new GameObject("RC121 Narrative").AddComponent<Narrative121>();}
 public static int Chapter(int a,int b)=>a<8?Mathf.Clamp(a/2,0,3):Mathf.Clamp(4+b/2,4,7);
 void Start(){main=FindFirstObjectByType<Investigation11>();extra=FindFirstObjectByType<StoryExpansion19>();cinematic=FindFirstObjectByType<Cinematic15>();}
 void Update(){if(!main||Time.timeScale<=0)return;int c=Chapter(main.collected,extra?extra.progress:0);if(c!=last){last=c;until=Time.unscaledTime+9;}if((cinematic&&cinematic.Playing)||InteractionFocus120.Blocked()||VillageDialogue10.Speaking)until+=Time.unscaledDeltaTime;}
 void OnGUI(){if(last<0||Time.unscaledTime>=until||Time.timeScale<=0||(cinematic&&cinematic.Playing)||InteractionFocus120.Blocked()||VillageDialogue10.Speaking)return;float w=Mathf.Min(620,Screen.width-32);var style=new GUIStyle(GUI.skin.label){wordWrap=true,alignment=TextAnchor.MiddleCenter,fontSize=16};style.normal.textColor=new Color(.94f,.88f,.73f);GUI.Box(new Rect((Screen.width-w)/2,Screen.height*.77f,w,86),GUIContent.none);GUI.Label(new Rect((Screen.width-w)/2+10,Screen.height*.77f+5,w-20,76),"CAPÍTULO "+(last+1).ToString("00")+" • "+Chapters[last]+"\nMiguel: "+Reflections[last],style);}
}
}