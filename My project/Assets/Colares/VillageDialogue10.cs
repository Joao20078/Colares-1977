using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class VillageDialogue10 : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Ensure(){if(FindFirstObjectByType<VillageResident10>()&&!FindFirstObjectByType<VillageDialogue10>())new GameObject("RC125 Dialogue manager").AddComponent<VillageDialogue10>();}
 public static VillageResident10 Speaking {get;private set;}
 VillageResident10 nearest;
 string[] lines, mainLines;
 int page;
 float reveal;
 bool choosing;
 int choice;
 void Close(){Speaking=null;lines=null;choosing=false;}
 void OnDisable(){Close();}
 string question="O que você viu?",followup,followupAnswer;
 bool secondTopic; string contextAnswer; bool returningVisit; int visitedTopics;
 void Open(VillageResident10 n){
 Speaking=n;page=0;reveal=0;choosing=false;choice=0;secondTopic=false;
 followup="O que ainda não sabemos?";followupAnswer="Não tenho certeza. Registre apenas o que foi observado.";
 var inv=FindFirstObjectByType<Investigation11>();var extra=FindFirstObjectByType<StoryExpansion19>();int progress=(inv?inv.collected:0)+(extra?extra.progress:0);string key="Colares.Dialogue1212."+n.residentName;returningVisit=PlayerPrefs.GetInt(key,0)>0;visitedTopics=0;
 string intro="Boa noite. O que deseja saber?",detail="É tudo o que consigo lembrar.",later="Continue anotando os relatos.";
 question="O que você viu?";
 switch(n.residentName){
 case "Seu Bento":intro="Veio de Belém, rapaz? O rio anda estranho.";question="Como era a luz?";followup="Havia outras embarcações?";followupAnswer="Vi uma canoa antes de escurecer, mas não sei se havia alguém no rio quando o brilho apareceu.";detail="Não ouvi motor nenhum. A luz parecia parar sobre a água.";later="Celina também anda preocupada. Procure por ela.";break;
 case "Dona Celina":intro="Entre as casas, todos comentam a mesma coisa.";question="O que mudou nas noites?";followup="Você viu a luz pessoalmente?";followupAnswer="Da minha janela vi um clarão. O restante ouvi dos vizinhos.";detail="As pessoas fecham as janelas mais cedo. Ninguém sabe o que pensar.";later="Não confunda o que ouviu com o que conseguiu observar.";break;
 case "Raimundo":intro="Estou tentando entender o defeito do meu rádio.";question="Quando perdeu o sinal?";followup="Pode ter sido a tempestade?";followupAnswer="Pode. O aparelho já falhava em noites de chuva. Não consegui verificar a causa.";detail="A estática começou de repente. Depois a transmissão voltou.";later="Compare os horários dos relatos com os seus registros.";break;
 case "Luzia":intro="Você está fazendo perguntas sobre a capela?";question="O que aconteceu na capela?";followup="Alguém mais estava lá?";followupAnswer="Havia gente na rua, mas não sei quem percebeu o mesmo silêncio.";detail="Não sei se foi a luz ou apenas a tempestade. Não quero inventar uma resposta.";later="Talvez os documentos antigos ajudem.";break;
 case "Antonio":case "Antônio":intro="Não costumo sair pela floresta depois de escurecer.";question="O que havia entre as árvores?";followup="Era a mesma luz que Bento viu?";followupAnswer="Não posso afirmar. Eu estava longe do cais e as árvores escondiam parte do brilho.";detail="Foi um brilho distante. Não consegui distinguir sua forma.";later="O que vi não prova que era a mesma luz do rio.";break;
 case "Francisca":intro="Um jornalista precisa ouvir antes de concluir.";question="Em quais relatos posso confiar?";followup="Como devo organizar o relatório?";followupAnswer="Separe testemunhos diretos, rumores e suas próprias observações. Deixe as dúvidas registradas.";detail="Bento fala do rio, Antônio da floresta. Não trate os dois relatos como se fossem iguais.";later="Escreva também aquilo que ainda não sabe.";break;
 }
 contextAnswer=later;
 switch(n.residentName){
 case "Seu Bento":contextAnswer=progress>=8?"Os papéis do distrito norte podem ter horários diferentes dos meus. Eu não tinha relógio comigo naquela noite.":"Eu estava recolhendo a rede. Não consegui medir quanto tempo durou o brilho.";break;
 case "Dona Celina":contextAnswer=progress>=8?"Alguns vizinhos mudaram a história depois de conversar entre si. Pergunte o que cada um viu antes disso.":"Minha janela dá para a rua, não para o rio. Não posso confirmar o relato de Bento.";break;
 case "Raimundo":contextAnswer=progress>=8?"Se os registros mencionam interferência, compare com os dias de chuva. Meu aparelho não era novo.":"A transmissão voltou sem que eu mexesse no seletor.";break;
 case "Luzia":contextAnswer=progress>=8?"Os documentos da capela não explicam tudo. Talvez ajudem a estabelecer a data.":"Eu me lembro da chuva no telhado. O restante é difícil precisar.";break;
 case "Antonio":case "Antônio":contextAnswer=progress>=8?"Na trilha mais distante, a copa das árvores esconde quase todo o céu. Não pude acompanhar a direção do brilho.":"Eu estava voltando para casa. Não fui atrás do clarão.";break;
 case "Francisca":contextAnswer=progress>=8?"Seu relatório pode reconhecer que há relatos incompatíveis. Não precisa escolher uma explicação sem provas.":"Anote também as condições de visibilidade de cada testemunha.";break;
 }
 if(returningVisit)intro="Você voltou, Miguel. O que mais precisa esclarecer?";
 mainLines=progress>=4?new[]{intro,n.testimony??"",detail,later}:new[]{intro,n.testimony??"",detail};lines=mainLines;
 }

 void Update(){
 if(Time.timeScale<=0)return;
 var cam=InteractionFocus120.View();if(!cam||!cam.isActiveAndEnabled){Close();return;}
 var k=Keyboard.current;
 if(Speaking){
 if(Vector3.Distance(cam.transform.position,Speaking.transform.position)>4.5f||k!=null&&k.escapeKey.wasPressedThisFrame){Close();return;}
 if(choosing){if(k!=null){if(k.upArrowKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame)choice=(choice+(k.upArrowKey.wasPressedThisFrame?3:1))%4;if(k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame){if(choice==3){Close();return;}choosing=false;visitedTopics|=1<<choice;if(choice==1||choice==2){secondTopic=true;lines=new[]{choice==1?followupAnswer:contextAnswer};page=0;}else{secondTopic=false;lines=mainLines;page=1;}reveal=0;}}return;}
 reveal+=Time.deltaTime*38;
 if(k!=null&&(k.eKey.wasPressedThisFrame||k.fKey.wasPressedThisFrame)){if(reveal<lines[page].Length)reveal=lines[page].Length;else if(page==0&&!secondTopic){choosing=true;}else if(AdvancePage()){if(!secondTopic){page=0;choosing=true;choice=1;}else {choosing=true;choice=3;}}else reveal=0;}return;
 }
 nearest=null;if(!InteractionFocus120.Blocked()){nearest=InteractionFocus120.Target() as VillageResident10;if(!nearest){float best=.65f;foreach(var n in FindObjectsByType<VillageResident10>(FindObjectsSortMode.None)){var delta=n.transform.position+Vector3.up*1.45f-cam.transform.position;float d=delta.magnitude;if(d>3.5f||d<.01f)continue;float dot=Vector3.Dot(cam.transform.forward,delta/d);if(dot<best)continue;bool blocked=false;foreach(var hit in Physics.RaycastAll(cam.transform.position,delta/d,d,~0,QueryTriggerInteraction.Ignore)){if(hit.transform.IsChildOf(n.transform)||hit.transform==n.transform||hit.transform.IsChildOf(cam.transform.root))continue;blocked=true;break;}if(!blocked){best=dot;nearest=n;}}}}
 if(nearest&&k!=null&&(k.fKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame))Open(nearest);
 }
 bool AdvancePage(){if(!secondTopic&&page==1&&Speaking){Objectives1201.Record(Speaking.residentName);PlayerPrefs.SetInt("Colares.Dialogue1212."+Speaking.residentName,1);PlayerPrefs.Save();}return ++page>=lines.Length;}
 void OnGUI(){int oldDepth=GUI.depth;GUI.depth=-500;try{DrawDialogue();}finally{GUI.depth=oldDepth;}}
 void InkRect(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void DrawDialogue(){
 if(Time.timeScale<=0)return;
 if(!Speaking){if(nearest){var r=new Rect(Screen.width/2-180,Screen.height*.65f,360,36);InkRect(r,new Color(.03f,.05f,.04f,.92f));InkRect(new Rect(r.x,r.y,2,r.height),new Color(.83f,.78f,.61f));var prompt=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=16};prompt.normal.textColor=new Color(.94f,.91f,.81f);GUI.Label(r,"[ E / F ]  "+nearest.residentName,prompt);}return;}
 float w=Mathf.Min(Screen.width-24,850),h=Mathf.Min(choosing?300:220,Screen.height*.48f);var rect=new Rect((Screen.width-w)/2,Screen.height-h-18,w,h);
 var old=GUI.color;GUI.color=new Color(.025f,.035f,.03f,.98f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=new Color(.65f,.57f,.38f);GUI.DrawTexture(new Rect(rect.x,rect.y,w,2),Texture2D.whiteTexture);GUI.color=old;
 var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/38,15,24),wordWrap=true};style.normal.textColor=new Color(.94f,.91f,.81f);
 var name=new GUIStyle(style){fontStyle=FontStyle.Bold};name.normal.textColor=new Color(.85f,.72f,.43f);
 GUI.Label(new Rect(rect.x+16,rect.y+8,w-32,32),Speaking.residentName.ToUpperInvariant(),name);
 string body=choosing?(choice==0?"> ":"  ")+question+"\n"+(choice==1?"> ":"  ")+followup+"\n"+(choice==2?"> ":"  ")+"Pode esclarecer mais um detalhe?"+ "\n"+(choice==3?"> ":"  ")+"Até logo.":lines[page].Substring(0,Mathf.Min(lines[page].Length,(int)reveal));
 if(choosing){string[] options={question,followup,"Pode esclarecer mais um detalhe?","Até logo."};float step=(h-78)/4;for(int i=0;i<4;i++){var row=new Rect(rect.x+16,rect.y+42+i*step,w-32,step);if(i==choice){InkRect(row,new Color(.35f,.36f,.25f,.48f));InkRect(new Rect(row.x,row.y,2,row.height),new Color(.85f,.72f,.43f));}GUI.Label(row,(i==choice?"  >  ":"     ")+options[i],style);}}else GUI.Label(new Rect(rect.x+16,rect.y+42,w-32,h-70),body,style);
 GUI.Label(new Rect(rect.x+16,rect.y+h-26,w-32,24),choosing?"Setas - Escolher | E - Confirmar":"E - Continuar | ESC - Sair",style);
 }
}
}
