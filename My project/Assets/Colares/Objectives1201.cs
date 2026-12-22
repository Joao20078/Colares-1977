using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public sealed class Objectives1201:MonoBehaviour {
 const string Key="Colares.Interviews1201";
 static readonly string[] Names={"Seu Bento","Dona Celina","Raimundo","Luzia","Antonio","Francisca","Joana Sales","Nilo Pires"};
 // The newspaper follow-ups are optional. Neither interview bits nor clue IDs change.
 const string FollowUpKey="Colares.Margens157";
 internal readonly struct Margin {
  public readonly int document,encounter;
  public readonly string greeting,prompt,answer;
  public Margin(int item,int signal,string hello,string question,string reply){
   document=item;encounter=signal;greeting=hello;prompt=question;answer=reply;
  }
  public bool Available(Investigation11 book,int events)=>
   (book&&book.Has(document))||(events&(1<<encounter))!=0;
 }
 // Indexed by ResidentIndex, including the shopkeeper and the visiting surveyor.
 internal static readonly Margin[] Margins={
  new(6,26,"Deixe a rede aí, seu Miguel. A maré já virou.",
   "Quem estava de costas pra vila?",
   "Eu. O rapaz via o casario por cima do meu ombro. Quando disse ‘lá’, a gente apontou pra lados diferentes."),
  new(11,21,"O café ainda está no fogo. Quer levar um pouco na garrafa?",
   "Dá pra ouvir canoa daqui?",
   "Encoste a orelha no esteio. Meu menino reconhecia o remo do pai antes mesmo de a canoa dobrar a ponta."),
  new(2,20,"A pilha nova durou menos que a velha. Já viu isso?",
   "O que fez o rádio voltar?",
   "Encostei a unha na chapa. Veio metade de um bolero. Tirei a mão e a música ficou. Pode ser mau contato."),
  new(10,25,"Fale baixo. Tem gente rezando lá dentro.",
   "O sino se ouve na venda?",
   "Da venda, sim. Do banco da frente eu só escutei a corda raspar. O sino mesmo, naquela hora, ficou quieto."),
  new(12,24,"Olhe onde pisa, a primeira tábua está lisa.",
   "Como se volta da clareira no escuro?",
   "Pelo barulho do igarapé. Naquela noite escutei água dos dois lados da ponte. Sentei e esperei clarear."),
  new(14,15,"O senhor guardou o que eu lhe pedi?",
   "E se alguém reconhecer a história?",
   "Não basta tirar o nome. Se escrever de que janela a pessoa olhou, qualquer um aqui sabe de quem se trata."),
  new(9,27,"Vou fechar o caixa. Se o senhor me der um instante...",
   "A venda e o posto ficaram sem luz?",
   "Daqui eu via o balcão do posto todo claro. Agora, se era luz de dentro ou o vidro refletindo, aí já não sei."),
  new(5,17,"Ande dois passos comigo. Repare na linha do telhado.",
   "Uma fotografia basta pra medir a distância?",
   "Falta outra tomada, de outro lugar. Sem as duas eu não separo um ponto perto da lente de uma luz sobre a mata.")
 };
 internal static bool Annotated(int id)=>(PlayerPrefs.GetInt(FollowUpKey,0)&(1<<id))!=0;
 internal static void Annotate(int id){
  if(id<0||id>=Margins.Length||Annotated(id))return;
  PlayerPrefs.SetInt(FollowUpKey,PlayerPrefs.GetInt(FollowUpKey,0)|(1<<id));
  PlayerPrefs.Save();
  if(instance)instance.Notify("Nova anotação • "+Names[id]);
 }
 static Objectives1201 instance;
 int mask;float noticeUntil;string notice;bool visible;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){if(Object.FindFirstObjectByType<FoundationPlayer>()&&!Object.FindFirstObjectByType<Objectives1201>())new GameObject("RC1201 Objectives").AddComponent<Objectives1201>();}
 void Awake(){instance=this;mask=PlayerPrefs.GetInt(Key,0);}
 void OnDestroy(){if(instance==this)instance=null;}
 public static void ResetLog(){
  foreach(var actor in VillageResident10.ActiveResidents)if(actor)actor.SharedWork=false;
  PlayerPrefs.DeleteKey(Key);PlayerPrefs.DeleteKey(FollowUpKey);if(instance){instance.mask=0;instance.visible=false;instance.noticeUntil=0;}}
 public static int ResidentIndex(string name)=>System.Array.IndexOf(Names,name=="Antônio"?"Antonio":name);
 public static void Record(string name){int i=ResidentIndex(name);if(i<0)return;int old=PlayerPrefs.GetInt(Key,0),next=old|(1<<i);if(next==old)return;PlayerPrefs.SetInt(Key,next);PlayerPrefs.Save();if(instance){instance.mask=next;instance.Notify("Depoimento registrado: "+name);}}
 internal static void DismissNotice(){if(instance)instance.noticeUntil=0;}
 void Notify(string s){notice=s;noticeUntil=Time.unscaledTime+4;}
 int Count(){int n=0;for(int i=0;i<Names.Length;i++)if((mask&(1<<i))!=0)n++;return n;}
 internal static bool Pinned=>instance&&instance.visible;
 internal static int Interviews=>instance?instance.Count():0;
 void Update(){
  if(!VillageDialogue10.Speaking&&!StoryEvents1211.Active&&Tap(Cmd.Goal)&&
     !InteractionFocus120.Blocked()&&InteractionFocus120.View())visible=!visible;
 }
 void OnGUI(){
  if(Time.unscaledTime>=noticeUntil||InteractionFocus120.Blocked()||VillageDialogue10.Speaking||!InteractionFocus120.View())return;
  var style=RetroPrompt143.Style(TextPt(15),new Color(.97f,.89f,.71f));
  style.alignment=TextAnchor.MiddleCenter;
  float w=Mathf.Min(TextPt(374),Screen.width-24);
  float h=style.CalcHeight(new GUIContent(notice),w-20)+12;
  var r=new Rect(Screen.width-w-14,Screen.height*.052f,w,h);
  RetroPrompt143.Ink(r,new(.022f,.054f,.047f,.94f));
  GUI.Label(new Rect(r.x+10,r.y,w-20,h),notice,style);
 }
}
}
