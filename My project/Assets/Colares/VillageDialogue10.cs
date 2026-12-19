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
 if(k!=null&&(k.eKey.wasPressedThisFrame||k.fKey.wasPressedThisFrame)){if(reveal<lines[page].Length)reveal=lines[page].Length;else if(page==0&&!secondTopic){choosing=true;}else if(AdvancePage()){if(!secondTopic){page=0;choosing=true;choice=1;}else {page=0;choosing=true;choice=3;}}else reveal=0;}return;
 }
 nearest=null;if(!InteractionFocus120.Blocked()){nearest=InteractionFocus120.Target() as VillageResident10;if(!nearest){float best=.35f;foreach(var n in FindObjectsByType<VillageResident10>(FindObjectsSortMode.None)){var delta=n.transform.position+Vector3.up*1.45f-cam.transform.position;float d=delta.magnitude;if(d>4f||d<.01f)continue;float dot=Vector3.Dot(cam.transform.forward,delta/d);if(dot<best)continue;bool blocked=false;foreach(var hit in Physics.RaycastAll(cam.transform.position,delta/d,d,~0,QueryTriggerInteraction.Ignore)){if(hit.distance>=d-.25f||hit.transform.IsChildOf(n.transform)||hit.transform==n.transform||hit.transform.IsChildOf(cam.transform.root))continue;blocked=true;break;}if(!blocked){best=dot;nearest=n;}}}}
 if(!nearest&&!InteractionFocus120.Blocked()){float closest=2.3f;foreach(var n in FindObjectsByType<VillageResident10>(FindObjectsSortMode.None)){var delta=n.transform.position+Vector3.up*1.35f-cam.transform.position;float d=delta.magnitude;if(d>=closest||d<.01f||Vector3.Dot(cam.transform.forward,delta/d)<.15f)continue;bool blocked=false;foreach(var hit in Physics.RaycastAll(cam.transform.position,delta/d,d,~0,QueryTriggerInteraction.Ignore)){if(hit.transform.IsChildOf(cam.transform.root)||hit.transform.IsChildOf(n.transform)||hit.distance>=d-.25f)continue;blocked=true;break;}if(!blocked){closest=d;nearest=n;}}}
 if(nearest&&k!=null&&(k.fKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame))Open(nearest);
 }
 bool AdvancePage(){if(!secondTopic&&page==1&&Speaking){Objectives1201.Record(Speaking.residentName);PlayerPrefs.SetInt("Colares.Dialogue1212."+Speaking.residentName,1);PlayerPrefs.Save();}return ++page>=lines.Length;}
 void OnGUI(){int oldDepth=GUI.depth;GUI.depth=-9500;try{DrawDialogue();}finally{GUI.depth=oldDepth;}}
 void InkRect(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void DrawDialogue(){
 if(Time.timeScale<=0)return;
 if(Speaking&&(lines==null||lines.Length==0)){Close();return;}if(Speaking)page=Mathf.Clamp(page,0,lines.Length-1);
 if(!Speaking){if(nearest&&!InteractionFocus120.Blocked())RetroPrompt143.Draw("E","Conversar com "+nearest.residentName);return;}
 int size=Mathf.Clamp(Screen.height/25,18,36);float x=Screen.width*.14f,w=Screen.width*.72f;
 var style=RetroPrompt143.Style(size,new Color(.98f,.96f,.89f));var opt=RetroPrompt143.Style(Mathf.Max(15,size-6),new Color(.92f,.85f,.65f));
 string body=choosing?lines[Mathf.Clamp(page,0,lines.Length-1)]:lines[page].Substring(0,Mathf.Min(lines[page].Length,(int)reveal));
 float lineHeight=size*1.32f;var rows=new System.Collections.Generic.List<string>();string row="";
 foreach(string word in body.Split(' ')){string next=row.Length==0?word:row+" "+word;if(row.Length>0&&style.CalcSize(new GUIContent(next)).x>w){rows.Add(row);row=word;}else row=next;}if(row.Length>0)rows.Add(row);
 float optionHeight=(size+6)*4;float y=Mathf.Max(Screen.height*.18f,Screen.height*.88f-rows.Count*lineHeight-(choosing?optionHeight:0));
 foreach(string line in rows){float width=Mathf.Min(w,style.CalcSize(new GUIContent(line)).x+10);InkRect(new Rect(x,y,width,lineHeight),new Color(.025f,.025f,.025f,.82f));GUI.Label(new Rect(x+3,y,w,lineHeight),line,style);y+=lineHeight;}
 if(choosing){string[] options={question,followup,"Pode esclarecer mais um detalhe?","Até logo."};y+=8;for(int i=0;i<4;i++){if(i==choice)InkRect(new Rect(x,y+size*.35f,8,8),Color.white);GUI.Label(new Rect(x+20,y,w-20,size+6),options[i],opt);y+=size+6;}}
 else RetroPrompt143.Draw("E","Continuar");
 }
}
}