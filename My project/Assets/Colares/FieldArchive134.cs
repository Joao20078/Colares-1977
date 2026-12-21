using UnityEngine;
using static Colares.Controls159;
namespace Colares {
[DisallowMultipleComponent]
public sealed class FieldArchive134 : MonoBehaviour {
 static readonly string[] titles={"Margem do rio","Trilha da mata","Vila do norte","Capela secundária",
  "Sulco na água","Som da picada","Fio da rua","Frestas da janela"};
 static readonly string[] notes={"O reflexo da luz parece mudar com a corrente. Preciso comparar este ponto com os relatos dos moradores.","A vegetação abafa os sons da vila. As observações feitas aqui devem registrar a direção e as condições do tempo.","Os relatos da vila do norte divergem em pequenos detalhes. Vale comparar os depoimentos antes de tirar conclusões.","O silêncio deste lugar contrasta com a movimentação da vila. Registro apenas o que pude observar.",
  "Do trapiche, acompanhei um pedaço de casca. A água leva a casca, mas o reflexo caminha comigo. Preciso separar as duas coisas antes de descrever a faixa de luz.",
  "Parei na entrada da picada e arrastei a sola uma vez. A mata devolveu o ruído mais curto. Não consegui repetir o segundo passo.",
  "Da rua, a beirada de um telhado corta a linha dos lampiões. Dois passos para o lado e uma das chamas some. Isso não explica o fio acima das casas.",
  "A distância entre as ripas coincide com a das faixas na parede. Encontrei o que deu forma ao clarão. De onde veio, ainda não sei."};
 static readonly string[] leads={
  "Conferir a corrente na ponta do trapiche.","Ouvir o eco na entrada da trilha, a leste da vila.",
  "Comparar os lampiões do começo da rua.","Voltar à janela da primeira casa e medir as frestas."
 };
 static readonly int[] witnesses={0,3,2,1};
 readonly Vector3[] sites={new Vector3(-48,0,-25),new Vector3(150,0,18),new Vector3(0,0,145),new Vector3(0,0,177),
  new(-65,0,-32),new(31,0,0),new(2.45f,0,-58.6f),Vector3.zero};
 Transform player,home;
 int mask;
 public static bool IsOpen=>Notebook107.IsOpen&&Notebook107.FieldPage;
 public static int ClosedFrame=>Notebook107.ClosedFrame;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<FieldArchive134>())new GameObject("RC134 Field Archive").AddComponent<FieldArchive134>();}
 void Start(){
  var p=FindAnyObjectByType<FoundationPlayer>();if(p)player=p.transform;
  home=GameObject.Find("Village homes/Casa 1")?.transform;
  if(home)sites[7]=home.TransformPoint(.05f,.79f,-1.65f);
  Restore();
 }
 static bool Seen(int index,int signs)=>(signs&(1<<(AnomalyDirector.NightStart+index)))!=0;
 internal void Leads(int signs,GUIStyle style){
  for(int i=0;i<leads.Length;i++){
   if(!Seen(i,signs)||i==3&&!home)continue;
   bool done=(mask&(1<<(4+i)))!=0;
   GUILayout.Label(done?"Anotação em Campo • "+titles[4+i]:leads[i],style);
  }
 }
 internal void Restore()=>mask=PlayerPrefs.GetInt("colares.fieldarchive134",0);
 internal int Nearby(){
  if(!player)return -1;
  int near=-1;float best=5;
  int signs=PlayerPrefs.GetInt(AnomalyDirector.Key,0);
  for(int i=0;i<sites.Length;i++){
   if((mask&(1<<i))!=0)continue;
   if(i>=4&&(AnomalyDirector.Active||!Seen(i-4,signs)))continue;
   if(i==7&&(!home||Vector3.Distance(player.position,sites[i])>1.35f))continue;
   var d=player.position-sites[i];
   if(Mathf.Abs(d.y)>4)continue;
   d.y=0;if(d.magnitude<Mathf.Min(best,i>=4?2.9f:5)){best=d.magnitude;near=i;}
  }
  return near;
 }
 void Update(){
  if(!Tap(Cmd.Use)||InteractionFocus120.Target()!=this)return;
  int i=Nearby();if(i<0)return;
  mask|=1<<i;PlayerPrefs.SetInt("colares.fieldarchive134",mask);PlayerPrefs.Save();
  Notebook107.ReadField(titles[i]);
 }
 internal void DrawNotes(GUIStyle title,GUIStyle ink){
  int interviews=PlayerPrefs.GetInt("Colares.Interviews1201",0);
  for(int pass=0;pass<2;pass++)for(int i=0;i<sites.Length;i++){
   if((mask&(1<<i))==0||Notebook107.Latest(titles[i])!=(pass==0))continue;
   Notebook107.FieldEntry(titles[i],notes[i],title,ink);
   if(i<4)continue;
   int person=witnesses[i-4];
   if((interviews&(1<<person))==0)continue;
   foreach(var actor in VillageResident10.ActiveResidents)
    if(Objectives1201.ResidentIndex(actor.residentName)==person)
     GUILayout.Label(actor.residentName+"  /  “"+actor.testimony+"”",ink);
  }
 }
 void OnGUI(){
  if(InteractionFocus120.Target()!=this||Notebook107.IsOpen)return;
  int i=Nearby();if(i>=0)RetroPrompt143.Draw(Label(Cmd.Use),"Registrar observação • "+titles[i]);
 }
}
}