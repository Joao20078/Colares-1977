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
 int residentId;
 Investigation11 book;
 bool extraQuestion,recordMargin;
 string[] topics;
 static readonly string[] morning={
  "Quando a maré vira, puxo o matapi. Quer ajudar? Segure pelo aro, que a tala machuca.",
  "Estendi tudo cedo. Se chover de novo vou secar essa roupa na cozinha.",
  "A pilha aqui vem de barco. Marquei numa caderneta a última vez que troquei as duas.",
  "Vim abrir a capela. Antes de varrer, espero as andorinhas saírem da janela.",
  "Dou a volta pelo lado seco. A pegada de ontem ainda está cheia d’água.",
  "Estou somando o que cada família pediu. Se faltar sal, a gente divide o que veio.",
  "Separei a farinha de dona Celina. Daqui a pouco ela passa com a lata vazia.",
  "Volto pelo mesmo caminho e meço outra vez. Se der diferente, faço o risco a lápis."
 };
 static readonly string[] dusk={
  "É hora de limpar a rede. Se eu deixar pra amanhã, o nó endurece.",
  "Já tirei o café. Vou recolher o pano antes do sereno.",
  "É agora que a estação de Belém começa a pegar. Espere o assobio baixar.",
  "Vou fechar as folhas da janela. Deixo a porta encostada até o último sair.",
  "Está vendo aquela copa mais alta? Quando ela perde a cor, é hora de voltar.",
  "Vou guardar a lista. Quem não pôde vir de dia bate lá em casa depois da janta.",
  "Se escutar a corrente, sou eu fechando a venda. Ainda falta contar os pacotes.",
  "Essa sombra já atravessou a minha marca. Amanhã recomeço daqui."
 };
 static readonly string[] night={
  "Fico no seco. Lá no meio a gente perde a conta de quantas luzes tem na margem.",
  "Apago a luz da frente. Se alguém precisar, é só bater na madeira.",
  "De noite o chiado muda quando viro a antena. Sem o relógio da estação não anoto a hora.",
  "Guardei a chave. A lamparina que o senhor vê daqui é a da casa de trás.",
  "Não atravesso a mata a essa hora. Escuto um galho e a cabeça já inventa o resto.",
  "Caderno fechado. Hoje ainda quero escutar quem não quis falar na frente dos outros.",
  "Fechei cedo. Deixei a conta dos fregueses debaixo da lata de bolachas.",
  "À noite marco só a direção. Não dá pra medir distância de um ponto aceso."
 };
 static readonly string[] shaken={
  "Segurei a linha e esperei. Foi o silêncio que me fez olhar primeiro.",
  "Senti o pano parar na minha mão. Escute... nem uma folha.",
  "Não gire o botão. Quero ver se o ruído volta na mesma sintonia.",
  "Deixe a porta aberta mais um pouco. Quero ouvir se o sino mexe de novo.",
  "Olhe a ponta da árvore. Se ela andar também, é a vista da gente.",
  "Um de cada vez, seu Miguel. Se todo mundo falar junto, amanhã vira uma história só.",
  "Nem terminei de embrulhar a encomenda. O senhor ouviu alguma coisa lá fora?",
  "Vou marcar daqui mesmo. Se eu sair do lugar, perco a direção."
 };
 static string DayAnswer(VillageResident10 actor,int id){
  if(id<0||id>=morning.Length)return "Ainda tenho serviço por aqui.";
  if(actor.Unease>.22f)return shaken[id];
  var archive=OptionalArchive68.Current;
  if(archive&&id==2&&archive.Has(8))return "A conta é minha. Risquei a hora porque o relógio parou. As pilhas eram novas, isso eu garanto.";
  if(archive&&id==0&&archive.Has(9))return "Fui buscar a corda depois da cheia. Quem riscou o papel não fui eu.";
  if(archive&&id==1&&archive.Has(10))return "Anotei a estação pro Raimundo. A terceira xícara voltou cheia. Ninguém ficou pro café.";
  return (actor.AfterDark?night:actor.AtDusk?dusk:morning)[id];
 }
 void Questions(){
  var notes=Objectives1201.Margins;
  extraQuestion=residentId>=0&&residentId<notes.Length&&
   (PlayerPrefs.GetInt("Colares.Interviews1201",0)&(1<<residentId))!=0&&
   (Objectives1201.Annotated(residentId)||notes[residentId].Available(book,PlayerPrefs.GetInt(AnomalyDirector.Key,0)));
  topics=extraQuestion
   ?new[]{question,followup,"Pode me contar mais um detalhe?",notes[residentId].prompt,"Como está o movimento por aqui?","Até logo."}
   :new[]{question,followup,"Pode me contar mais um detalhe?","Como está o movimento por aqui?","Até logo."};
  if(extraQuestion&&Objectives1201.Annotated(residentId))visitedTopics|=1<<3;
  choosing=true;
  choice=extraQuestion&&(visitedTopics&8)==0?3:(visitedTopics&1)==0?0:(visitedTopics&2)==0?1:(visitedTopics&4)==0?2:topics.Length-1;
 }
 void SelectTopic(int index){
  if(index==topics.Length-1){Close();return;}
  visitedTopics|=1<<index;choosing=false;
  secondTopic=index!=0;recordMargin=extraQuestion&&index==3;
  if(index==topics.Length-2){
   lines=new[]{DayAnswer(Speaking,residentId)};page=0;return;
  }
  lines=secondTopic?new[]{recordMargin?Objectives1201.Margins[residentId].answer:index==1?followupAnswer:contextAnswer}:mainLines;
  page=secondTopic?0:1;
 }
 bool choosing;
 int choice;
 public static int ClosedFrame {get;private set;}=-1;
 void Close(){if(Speaking)ClosedFrame=Time.frameCount;Speaking=null;lines=null;choosing=false;}
 void OnDisable(){Close();}
 string question="O que você viu?",followup,followupAnswer;
 bool secondTopic; string contextAnswer; bool returningVisit; int visitedTopics;
 void Open(VillageResident10 n){
 page=0;choosing=false;choice=0;secondTopic=false;recordMargin=false;
 residentId=Objectives1201.ResidentIndex(n.residentName);
 followup="O que ainda não sabemos?";followupAnswer="Não tenho certeza. Registre apenas o que foi observado.";
 var inv=FindFirstObjectByType<Investigation11>();var extra=FindFirstObjectByType<StoryExpansion19>();int progress=(inv?inv.collected:0)+(extra?extra.progress:0);string key="Colares.Dialogue1212."+n.residentName;returningVisit=PlayerPrefs.GetInt(key,0)>0;visitedTopics=0;
 string intro="Boa noite. O que deseja saber?",detail="É tudo o que consigo lembrar.",later="Continue anotando os relatos.";
 question="O que você viu?";
 switch(n.residentName){
 case "Joana Sales":
  intro="Se é pelo sal, só chega quinta. O senhor é o moço do jornal?";
  question="A venda estava aberta?";
  detail="Eu estava baixando a porta. Conheço o barulho da corrente do cais. Aquilo era mais fino.";
  followup="Quem estava com a senhora?";
  followupAnswer="Ninguém. Ouvi depois que Bento ainda estava na beira. Mas ele me falou de luz, não de barulho.";
  later="Tem a hora da última entrega anotada a lápis no embrulho. Só não sei se meu relógio estava certo.";break;
 case "Nilo Pires":
  intro="Segure aqui a ponta do barbante. Quero marcar a direção sem depender da memória.";
  question="O que está medindo?";
  detail="Do caminho dava pra ver um ponto entre duas copas. Dei três passos e sumiu. Pode ter sido só o ângulo.";
  followup="E a bússola?";
  followupAnswer="O fecho da minha pasta tem ferro. Quando tirei a pasta de perto, a agulha sossegou.";
  later="Se a gente começar pela resposta, seu Miguel, até sombra vira prova.";break;
 case "Seu Bento":intro="Veio no barco de Belém? Me ajude a dobrar essa rede enquanto a gente conversa.";question="Como era a luz?";followup="Havia outras embarcações?";followupAnswer="Vi uma canoa antes de escurecer, mas não sei se havia alguém no rio quando o brilho apareceu.";detail="Não ouvi motor nenhum. A luz parecia parar sobre a água.";later="Celina também anda preocupada. Procure por ela.";break;
 case "Dona Celina":intro="Aceita um café, seu Miguel? O pessoal já se recolheu.";question="O que mudou nas noites?";followup="Você viu a luz pessoalmente?";followupAnswer="Da minha janela vi um clarão. O restante ouvi dos vizinhos.";detail="As pessoas fecham as janelas mais cedo. Ninguém sabe o que pensar.";later="Não confunda o que ouviu com o que conseguiu observar.";break;
 case "Raimundo":intro="Chegue mais perto. Escute o que acontece quando eu giro o botão.";question="Quando perdeu o sinal?";followup="Pode ter sido a tempestade?";followupAnswer="Pode. O aparelho já falhava em noites de chuva. Não consegui verificar a causa.";detail="A estática começou de repente. Depois a transmissão voltou.";later="Compare os horários dos relatos com os seus registros.";break;
 case "Luzia":intro="Vou levar a chave da capela de volta. O senhor vai por ali?";question="O que aconteceu na capela?";followup="Alguém mais estava lá?";followupAnswer="Havia gente na rua, mas não sei quem percebeu o mesmo silêncio.";detail="Não sei se foi a luz ou apenas a tempestade. Não quero inventar uma resposta.";later="Talvez os documentos antigos ajudem.";break;
 case "Antonio":case "Antônio":intro="Se for seguir a trilha, passe a ponte antes de escurecer.";question="O que havia entre as árvores?";followup="Era a mesma luz que Bento viu?";followupAnswer="Não posso afirmar. Eu estava longe do cais e as árvores escondiam parte do brilho.";detail="Foi um brilho distante. Não consegui distinguir sua forma.";later="O que vi não prova que era a mesma luz do rio.";break;
 case "Francisca":intro="Vai levar isso tudo pro jornal? Tem gente aqui com medo de dar o nome.";question="Em quais relatos posso confiar?";followup="Como devo organizar o relatório?";followupAnswer="Separe testemunhos diretos, rumores e suas próprias observações. Deixe as dúvidas registradas.";detail="Bento fala do rio, Antônio da floresta. Não trate os dois relatos como se fossem iguais.";later="Escreva também aquilo que ainda não sabe.";break;
 }
 if(progress>=8){
  int id=Objectives1201.ResidentIndex(n.residentName);
  string[] after={"Apaguei a lamparina pra enxergar melhor. Mesmo assim, vi o reflexo na água.",
   "A janela estava fechada. Pode ter sido o vidro que fez a luz parecer duas.",
   "Deixei o rádio desligado. Agora escuto até a chuva na casa do vizinho.",
   "Levei o livro de volta à capela. Olhe a data e a letra de quem escreveu.",
   "Lá da ponte eu só via as copas. Quem viu o rio foi o Bento.",
   "Se for publicar, escreva que fui eu quem ouviu. Ver, eu não vi."};
  if(id>=0&&id<after.Length)later=after[id];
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
 if(progress<2&&n.residentName=="Dona Celina")intro="Tire a poeira da viagem, seu Miguel. O café acabou de coar.";
 if(progress>3&&Objectives1201.ResidentIndex(n.residentName)==4)intro="Depois que escurece, até quem conhece o caminho erra a volta.";
 book=inv;
 if(returningVisit&&residentId>=0&&residentId<Objectives1201.Margins.Length)
  intro=Objectives1201.Margins[residentId].greeting;
 if(n.residentName=="Dona Celina"){
  bool window=(PlayerPrefs.GetInt(Phenomena12.SeenKey,0)&32)!=0;
  detail=window?"Passou pela sua janela também? Pois eu só ouvi o chiado do rádio. Quando olhei, já tinha passado.":"Fique junto da janela da frente um instante. Antes da luz, até a cigarra se cala.";
 }else if(n.residentName=="Seu Bento"&&(PlayerPrefs.GetInt(Phenomena12.SeenKey,0)&1)!=0)
  detail="O senhor viu o risco na água? Eu vi também. Mas daqui da beira, até lamparina de canoa engana.";
 int witnessed=PlayerPrefs.GetInt(Phenomena12.SeenKey,0);
 if(n.residentName=="Seu Bento")
  contextAnswer=(witnessed&64)!=0?"Quando a canoa vira, a lamparina da beira também parece correr. O senhor reparou se as árvores mudaram de lugar?":"Lá na ponta do trapiche tem uma canoa amarrada. Dê uma volta e olhe a vila de lá. A distância engana.";
 if(n.residentName=="Raimundo"&&(witnessed&32)!=0)
  contextAnswer="O chiado veio primeiro. Depois vi o vidro claro, mas pode ter sido reflexo da minha lamparina.";
 if(n.residentName=="Luzia"&&(witnessed&10)!=0)
  contextAnswer="A luz sumia atrás dos troncos. Na clareira eu esperava ver mais, mas ali não vi nada.";
 if(n.Unease>.42f)intro=shaken[Mathf.Clamp(residentId,0,shaken.Length-1)];
 else if(AnomalyDirector.Active&&AnomalyDirector.Witness)intro=n.residentName=="Nilo Pires"?
  "Fique onde está. Daí o senhor vê se ele passa por trás ou pela frente dos galhos?":
  "Espere um pouco... O senhor também viu aquilo mudar de lugar?";
 mainLines=progress>=4?new[]{intro,n.testimony??"",detail,later}:new[]{intro,n.testimony??"",detail};lines=mainLines;Speaking=n;
 }

 void Update(){
 if(Speaking&&Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame){Close();return;}
 if(Time.timeScale<=0)return;
 var cam=InteractionFocus120.View();if(!cam||!cam.isActiveAndEnabled){Close();return;}
 var k=Keyboard.current;
 if(Speaking){
 if(lines==null||lines.Length==0){Close();return;}page=Mathf.Clamp(page,0,lines.Length-1);
 if(Vector3.Distance(cam.transform.position,Speaking.transform.position)>4.5f||k!=null&&k.escapeKey.wasPressedThisFrame){Close();return;}
 if(choosing){
  if(k==null)return;
  if(k.upArrowKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame)
   choice=(choice+(k.upArrowKey.wasPressedThisFrame?topics.Length-1:1))%topics.Length;
  if(k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame||k.fKey.wasPressedThisFrame)SelectTopic(choice);
  return;
 }
 if(k!=null&&(k.eKey.wasPressedThisFrame||k.fKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame)){
  if(page==0&&!secondTopic||AdvancePage()){page=0;Questions();}
 }
 return;
 }
 nearest=InteractionFocus120.Target() as VillageResident10;

 if(nearest&&k!=null&&(k.fKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame))Open(nearest);
 }
 bool AdvancePage(){
  if(!secondTopic&&page==1&&Speaking){
   Objectives1201.Record(Speaking.residentName);
   PlayerPrefs.SetInt("Colares.Dialogue1212."+Speaking.residentName,1);PlayerPrefs.Save();
  }
  if(recordMargin&&Speaking){Objectives1201.Annotate(residentId);recordMargin=false;}
  return ++page>=lines.Length;
 }
 public static bool VisibleConversation=>Speaking!=null;
 void OnGUI(){
  if(Time.timeScale<=0)return;
  if(!Speaking){
   if(nearest&&!InteractionFocus120.Blocked())RetroPrompt143.Draw("E","Conversar com "+nearest.residentName);
   return;
  }
  if(lines==null||lines.Length==0)return;
  int depth=GUI.depth;GUI.depth=-32000;
  int size=Mathf.Clamp(Screen.height/41,13,23);
  Color paper=new(.96f,.92f,.81f),amber=new(1,.77f,.37f),faded=new(.67f,.68f,.6f);
  float width=Mathf.Min(780,Screen.width*.87f),x=(Screen.width-width)*.5f;
  var st=RetroPrompt143.Style(size,paper);st.wordWrap=true;st.alignment=TextAnchor.MiddleLeft;
  var small=RetroPrompt143.Style(Mathf.RoundToInt(size*.8f),amber);small.alignment=TextAnchor.MiddleLeft;
  string text=mainLines[0];
  if(!choosing)text=lines[Mathf.Clamp(page,0,lines.Length-1)];
  float Measure(string body)=>Mathf.Max(size+9,st.CalcHeight(new GUIContent(body),width-48)+8);
  float h=Measure(text),rows=0;
  if(choosing)foreach(var topic in topics)rows+=Measure(topic)+2;
  float header=size+12,foot=size+10;
  float height=header+h+rows+foot+8;
  float y=Mathf.Max(4,Screen.height*.93f-height);
  RetroPrompt143.Ink(new Rect(x,y,width,height),new(.025f,.045f,.043f,.94f));
  RetroPrompt143.Ink(new Rect(x,y,3,height),new(.71f,.47f,.24f));
  GUI.Label(new Rect(x+16,y,width-32,header),Speaking.residentName.ToUpperInvariant(),small);
  y+=header;
  GUI.Label(new Rect(x+16,y,width-32,h),text,st);
  y+=h+4;
  if(choosing)for(int j=0;j<topics.Length;j++){
   bool current=j==choice,read=(visitedTopics&(1<<j))!=0;
   float rh=Measure(topics[j]);
   if(current)RetroPrompt143.Ink(new Rect(x+9,y,width-18,rh),new(.29f,.205f,.107f,.97f));
   st.normal.textColor=current?amber:read?faded:paper;
   GUI.Label(new Rect(x+17,y,21,rh),current?">":read?"·":"",st);
   GUI.Label(new Rect(x+37,y,width-48,rh),topics[j],st);
   y+=rh+2;
  }
  GUI.Label(new Rect(x+16,y,width-32,foot),choosing?"↑ ↓   Escolher     E   Perguntar     Esc   Sair":"E   Continuar     Esc   Sair",small);
  GUI.depth=depth;
 }
}
}
