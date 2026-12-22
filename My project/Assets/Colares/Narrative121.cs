using UnityEngine;
using static Colares.Controls159;
namespace Colares {
public sealed class Narrative121:MonoBehaviour {
 public static readonly string[] Chapters={"A chegada","Vozes da vila","O sinal","A luz sobre o rio","Arquivos esquecidos","O silêncio da capela","Além da vila","O relato final"};
 public static readonly string[] Reflections={
  "Ainda sinto o balanço da travessia. Deixei uma página em branco para o nome de quem topar conversar comigo.",
  "Anotei a mesma luz em duas páginas. Antes de juntá-las, preciso saber em que margem cada pessoa estava.",
  "Marquei a falha do rádio a lápis. Se alguém lembra a hora da transmissão, talvez eu consiga pôr os relatos em ordem.",
  "Da beira do rio, a luz da vila também parece andar. Vou desenhar a linha da margem ao lado do depoimento.",
  "Dobrei a página do rio para encontrá-la depressa. Quero comparar as horas que anotei com as datas dos papéis do norte.",
  "Levei a cópia do documento até a capela. Da porta consigo ver quais trechos do caminho ficavam à vista das testemunhas.",
  "A trilha continua depois da última casa. Vou marcar o ponto em que perco a vila de vista antes de seguir.",
  "De volta às primeiras páginas, reconheço a minha letra apressada. No relato final, cada afirmação vai levar o nome de sua fonte."
 };
 public static readonly string[] Questions={"Quem presenciou os acontecimentos e quem apenas ouviu falar?","Os depoimentos descrevem o mesmo lugar ou noites diferentes?","A falha do rádio coincide com algum registro independente?","O movimento das luzes acompanha a correnteza ou contradiz essa hipótese?","Quais datas dos documentos podem ser comparadas com os relatos?","O que foi observado diretamente nas proximidades da capela?","Há registros independentes para as ocorrências fora da vila?","Quais conclusões são sustentadas pelas evidências e quais continuam abertas?"};
 public static readonly string[] Tasks={
  "Converse com os moradores e reúna os primeiros relatos.",
  "Compare o que os moradores viram naquela noite.",
  "Descubra quando o rádio perdeu o sinal.",
  "Observe o rio e confira os relatos do trapiche.",
  "Compare as datas dos papéis guardados ao norte.",
  "Reconstitua o que se via da porta da capela.",
  "Siga a trilha além das casas e confira suas anotações.",
  "Reúna as fontes e escreva o relato final."
 };
 public static readonly string[] Notes={"A travessia terminou. Meu trabalho começa com as pessoas, não com as manchetes.","Uma versão repetida não se torna uma confirmação. Preciso anotar de onde veio cada relato.","O primeiro registro está no caderno. Ainda não sei se as lembranças coincidem.","As conversas revelam diferenças importantes. Vou manter essas diferenças no relatório.","O sinal merece atenção, mas uma coincidência não explica sua origem.","Preciso comparar o que ouvi com o que pude observar.","O rio parece tranquilo. Os relatos descrevem outra coisa.","Já tenho material suficiente para procurar os arquivos da região norte.","Os documentos oferecem datas, não respostas definitivas.","Há lacunas entre os registros. Não vou preenchê-las com suposições.","A capela é mais um ponto de referência para os depoimentos.","O silêncio deste lugar não prova nenhuma hipótese.","A investigação agora ultrapassa os limites da vila.","Cada novo registro precisa de contexto antes de entrar no relatório.","É hora de separar observações, testemunhos e interpretações.","O relatório está quase pronto. Algumas perguntas continuarão abertas.","Terminei o relatório. O que não pude confirmar permanecerá registrado como dúvida."};
 Investigation11 main;
 Cinematic15 cinematic;
 int chapter=-1,count=-1;
 bool complete,note,pinned;
 float remaining,lifetime;
 Texture2D wash;
 Font headline;
 static readonly Color Gold=new(.99f,.716f,.332f),Ivory=new(1,.947f,.795f);
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Install(){
  if(Object.FindAnyObjectByType<FoundationPlayer>()&&!Object.FindAnyObjectByType<Narrative121>())
   new GameObject("Caderno de Miguel").AddComponent<Narrative121>();
 }
 public static int Chapter(int a,int b)=>Mathf.Clamp((a+b)/2,0,7);
 void Start(){
  main=FindAnyObjectByType<Investigation11>();
  cinematic=FindAnyObjectByType<Cinematic15>();
  headline=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},40);
 }
 void OnDestroy(){
  if(wash)Destroy(wash);
  if(headline)Destroy(headline);
 }
 bool ClearView()=>main&&Time.timeScale>0&&!(cinematic&&cinematic.Playing)&&!StoryEvents1211.Active&&
  !VillageDialogue10.Speaking&&!PhotoArchive45.UsingCamera&&!InteractionFocus120.Blocked()&&InteractionFocus120.View();
 void LateUpdate(){
  // The same card is temporarily shown on arrival and pinned by the objective action.
  // Time spent in a dialogue, letter, pause or cinematic never eats the reading time.
  if(!ClearView())return;
  int total=main.Total,next=Chapter(total,0);
  bool end=main.Length>0&&total==main.Length;
  if(next!=chapter||end!=complete||total!=count){
   note=chapter==next&&count>=0&&total>count&&!end;
   lifetime=end?10:note?5:6.8f;
   remaining=Menu16.FreeExploration?0:lifetime;
   complete=end;chapter=next;count=total;
  }
  if(pinned!=Objectives1201.Pinned){
   pinned=Objectives1201.Pinned;
   remaining=0;
  }
  if(!pinned)remaining=Mathf.Max(0,remaining-Time.unscaledDeltaTime);
 }

 // A low-resolution ink wash with frayed edges. One texture for every size and chapter.
 Texture2D Wash(){
  if(wash)return wash;
  const int w=224,h=88;
  wash=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  var pixels=new Color32[w*h];
  var noise=new System.Random(1977);
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   float u=x/(float)w,v=Mathf.Min(y,h-1-y)/(float)h;
   float grain=(float)noise.NextDouble();
   float edge=Mathf.SmoothStep(0,1,Mathf.Clamp01((v+.017f*grain)/.114f));
   float tail=Mathf.SmoothStep(0,1,Mathf.Clamp01((1-u+.024f*grain)/.25f));
   pixels[y*w+x]=new Color32(255,255,255,(byte)((238-10*grain)*tail*edge));
  }
  wash.SetPixels32(pixels);wash.Apply(false,true);
  return wash;
 }
 static GUIStyle Type(int size,Color ink,Font face=null){
  var style=RetroPrompt143.Style(size,ink);
  if(face){style.font=face;style.fontStyle=FontStyle.Bold;}
  style.padding=new RectOffset(0,0,0,0);
  style.normal.textColor=style.hover.textColor=style.active.textColor=ink;
  style.alignment=TextAnchor.MiddleLeft;
  return style;
 }
 void OnGUI(){
  if(Event.current.type!=EventType.Repaint||chapter<0||(!pinned&&remaining<=0)||!ClearView())return;
  float fade=pinned?1:Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min((lifetime-remaining)/.34f,remaining/.56f)));
  float scale=Mathf.Clamp(Screen.height/825f,.9f,1.34f)*TextScale;
  float left=Mathf.Round(Screen.width*.035f);
  bool entry=note&&!pinned;
  string cap=complete?"EPÍLOGO":entry?"CADERNO DE CAMPO":"CAPÍTULO  "+(chapter+1).ToString("00");
  string title=complete?"O relato de Miguel":entry?"Registro "+count.ToString("00"):Chapters[chapter];
  string body=complete?"Entreguei a matéria. Há perguntas que deixei em aberto.":pinned?main.Lead():
   entry?(main.Latest>=0?main.Reflection():Notes[Mathf.Clamp(count,0,Notes.Length-1)]):Tasks[chapter];
  string key=Label(entry||complete?Cmd.Book:Cmd.Goal);
  string action=complete?"Ler o relato":entry?"Abrir caderno":pinned?"Ocultar destino":"Ver destino";
  if(complete&&pinned){key=Label(Cmd.Goal);action="Ocultar destino";}
  var small=Type(Mathf.Max(13,Mathf.RoundToInt(15*scale)),Gold);
  var display=Type(Mathf.RoundToInt((entry?26:34)*scale),Ivory,headline);
  var copy=Type(Mathf.RoundToInt(18*scale),new(.916f,.897f,.791f));
  float max=Mathf.Min(Screen.width-left*2,444*scale);
  float width=Mathf.Min(max,Mathf.Max(315*scale,Mathf.Max(display.CalcSize(new GUIContent(title)).x,copy.CalcSize(new GUIContent(body)).x)+6));
  float header=small.lineHeight+3,th=display.CalcHeight(new GUIContent(title),width)+5;
  float bh=copy.CalcHeight(new GUIContent(body),width)+4;
  float badge=header+5,kw=Mathf.Max(38*scale,small.CalcSize(new GUIContent(key)).x+16);
  float info=pinned&&!complete?header+5:0;
  float h=header+th+bh+info+badge+18*scale;
  float y=Mathf.Max(9,Mathf.Round(Screen.height*.835f-h+(Reduced?0:10*(1-fade))));
  var old=GUI.color;
  GUI.color=new Color(.029f,.066f,.062f,fade);
  GUI.DrawTexture(new Rect(0,y-h*.19f,(left+width)*1.305f,h*1.38f),Wash());
  GUI.color=Color.white;
  void Mark(float x,float top,float w,float height,Color color){
   color.a*=fade;
   RetroPrompt143.Ink(new Rect(Mathf.Round(x),Mathf.Round(top),Mathf.Ceil(w),Mathf.Ceil(height)),color);
  }
  void Text(float x,float top,float w,float height,string value,GUIStyle style){
   GUI.color=new Color(1,1,1,fade);
   GUI.Label(new Rect(Mathf.Round(x),Mathf.Round(top),w,height),value,style);
   GUI.color=Color.white;
  }
  // Chapter marks resemble the short graduation lines on Miguel's radio dial.
  Text(left,y,width,header,cap,small);
  float start=left+small.CalcSize(new GUIContent(cap)).x+15;
  for(int i=0;i<8;i++){
   bool reached=i<=chapter;
   float mark=i==chapter?header*.67f:header*.33f;
   Mark(start+i*7*scale,y+(header-mark)*.5f,2*scale,mark,reached?Gold:new Color(.76f,.78f,.67f,.45f));
  }
  y+=header+3*scale;
  Text(left,y,width,th,title,display);y+=th+3*scale;
  Text(left,y,width,bh,body,copy);y+=bh;
  if(info>0){
   Text(left,y,width,info,count+" de "+main.Length+" registros   /   "+Objectives1201.Interviews+" entrevistas",small);
   y+=info;
  }
  y+=10*scale;
  Mark(left,y,kw,badge,Gold);
  small.alignment=TextAnchor.MiddleCenter;
  small.normal.textColor=small.hover.textColor=new Color(.048f,.077f,.056f);
  Text(left,y,kw,badge,key,small);
  small.alignment=TextAnchor.MiddleLeft;small.normal.textColor=small.hover.textColor=Ivory;
  Text(left+kw+10,y,width-kw-10,badge,action,small);
  GUI.color=old;
 }
}
}
