using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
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
 public static int ClosedFrame {get;private set;}=-1;
 void Close(){if(Speaking)ClosedFrame=Time.frameCount;Speaking=null;lines=null;choosing=false;}
 void OnDisable(){Close();if(overlay)overlay.gameObject.SetActive(false);}
 string question="O que você viu?",followup,followupAnswer;
 bool secondTopic; string contextAnswer; bool returningVisit; int visitedTopics;
 void Open(VillageResident10 n){
 page=0;reveal=1;choosing=false;choice=0;secondTopic=false;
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
 if(returningVisit)intro="Você voltou, Miguel. O que mais precisa esclarecer?";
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
 if(AnomalyDirector.Active&&AnomalyDirector.Witness)intro=n.residentName=="Nilo Pires"?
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
 if(choosing){if(k!=null){if(k.upArrowKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame)choice=(choice+(k.upArrowKey.wasPressedThisFrame?3:1))%4;if(k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame){if(choice==3){Close();return;}choosing=false;visitedTopics|=1<<choice;if(choice==1||choice==2){secondTopic=true;lines=new[]{choice==1?followupAnswer:contextAnswer};page=0;}else{secondTopic=false;lines=mainLines;page=1;}reveal=0;}}return;}
 reveal+=Time.deltaTime*38;
 if(k!=null&&(k.eKey.wasPressedThisFrame||k.fKey.wasPressedThisFrame)){if(page==0&&!secondTopic){choosing=true;}else if(AdvancePage()){if(!secondTopic){page=0;choosing=true;choice=1;}else {page=0;choosing=true;choice=3;}}else reveal=0;}return;
 }
 nearest=InteractionFocus120.Target() as VillageResident10;

 if(nearest&&k!=null&&(k.fKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame))Open(nearest);
 }
 bool AdvancePage(){if(!secondTopic&&page==1&&Speaking){Objectives1201.Record(Speaking.residentName);PlayerPrefs.SetInt("Colares.Dialogue1212."+Speaking.residentName,1);PlayerPrefs.Save();}return ++page>=lines.Length;}
 public static bool VisibleConversation=>Speaking!=null; Canvas overlay; Text speech,answers,hint; Image backdrop; Font uiFont;
 Text MakeText(string name,Vector2 min,Vector2 max,int size,Color color){
 var g=new GameObject(name,typeof(RectTransform),typeof(Text));g.transform.SetParent(overlay.transform,false);
 var rt=(RectTransform)g.transform;rt.anchorMin=min;rt.anchorMax=max;rt.offsetMin=Vector2.zero;rt.offsetMax=Vector2.zero;
 var t=g.GetComponent<Text>();t.font=uiFont;t.fontSize=size;t.fontStyle=FontStyle.Bold;t.color=color;t.alignment=TextAnchor.UpperLeft;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Overflow;t.raycastTarget=false;
 var outline=g.AddComponent<Outline>();outline.effectColor=new Color(0,0,0,.95f);outline.effectDistance=new Vector2(2,-2);return t;
 }
 void OnGUI(){
 if(!Speaking||Time.timeScale<=0||lines==null||lines.Length==0)return;
 int depth=GUI.depth;GUI.depth=-32000;var old=GUI.color;
 int size=Mathf.Clamp(Screen.height/40,15,23);var st=RetroPrompt143.Style(size,new Color(.96f,.92f,.81f));st.wordWrap=true;st.alignment=TextAnchor.MiddleLeft;
 float w=Mathf.Min(820,Screen.width*.84f),x=(Screen.width-w)/2,y=Screen.height*(choosing?.41f:.59f);
 string body=Speaking.residentName+"  •  "+lines[Mathf.Clamp(page,0,lines.Length-1)];float h=Mathf.Max(size+12,st.CalcHeight(new GUIContent(body),w-20)+12);
 GUI.color=new Color(0,0,0,.86f);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=old;GUI.Label(new Rect(x+10,y,w-20,h),body,st);y+=h+6;
 if(choosing){string[] opts={question,followup,"Pode esclarecer mais um detalhe?","Até logo."};for(int j=0;j<4;j++){float rh=Mathf.Max(size+9,st.CalcHeight(new GUIContent("■ "+opts[j]),w-20)+6);GUI.color=j==choice?new Color(.24f,.19f,.10f,.95f):new Color(.02f,.04f,.035f,.88f);GUI.DrawTexture(new Rect(x,y,w,rh),Texture2D.whiteTexture);GUI.color=old;st.normal.textColor=j==choice?new Color(1,.85f,.35f):new Color(.96f,.92f,.81f);GUI.Label(new Rect(x+10,y,w-20,rh),(j==choice?"■ ":"  ")+opts[j],st);y+=rh+2;}}
 RetroPrompt143.Draw("E",choosing?"Confirmar | Esc: sair":"Continuar | Esc: sair");GUI.color=old;GUI.depth=depth;
 }
 void EnsureOverlay(){
 if(overlay)return;
 var g=new GameObject("RC1437 Dialogue Overlay",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));g.transform.SetParent(transform,false);
 overlay=g.GetComponent<Canvas>();overlay.renderMode=RenderMode.ScreenSpaceOverlay;overlay.sortingOrder=32000;
 var scaler=g.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
 uiFont=Font.CreateDynamicFontFromOSFont(new[]{"Consolas","Courier New","Arial"},28);if(!uiFont)uiFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
 speech=MakeText("Speech",new Vector2(.14f,.29f),new Vector2(.88f,.52f),30,new Color(.98f,.96f,.89f));
 answers=MakeText("Answers",new Vector2(.14f,.07f),new Vector2(.9f,.29f),23,new Color(.94f,.85f,.66f));
 hint=MakeText("Hint",new Vector2(.035f,.015f),new Vector2(.95f,.07f),20,Color.white);
 }
 void LateUpdate(){
 try{
 EnsureOverlay();bool show=Time.timeScale>0&&!Speaking&&nearest&&!InteractionFocus120.Blocked();overlay.gameObject.SetActive(show);if(!show)return;
 speech.text="";answers.text="";hint.text="";
 if(!Speaking){hint.text="[ E ]  Conversar com "+nearest.residentName;return;}
 if(lines==null||lines.Length==0){Close();return;}page=Mathf.Clamp(page,0,lines.Length-1);
 string line=lines[page]??"";speech.text=line;
 if(choosing){string[] options={question,followup,"Pode esclarecer mais um detalhe?","Até logo."};for(int j=0;j<4;j++)answers.text+=(j==choice?"■ ":"   ")+options[j]+"\n";hint.text="[ ↑ ↓ ] Escolher    [ E ] Confirmar    [ Esc ] Sair";}
 else hint.text="[ E ] Continuar    [ Esc ] Sair";
 }catch(System.Exception ex){Debug.LogException(ex);Close();if(overlay)overlay.gameObject.SetActive(false);}
 }
}
}