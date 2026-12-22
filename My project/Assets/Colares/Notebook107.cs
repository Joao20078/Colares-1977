using UnityEngine;
using static Colares.Controls159;
using System.Collections.Generic;
namespace Colares {
public sealed class Notebook107:MonoBehaviour {
 Investigation11 investigation;bool open;Vector2 scroll;int selected;int mask; int tab; readonly string[] categories={"Contexto","Testemunho","Interferência","Observação","Testemunho","Documento","Observação","Síntese"}; readonly string[] alternatives={"Verificar o contexto local.","Relatos de noites diferentes.","Falha elétrica ou recepção instável.","Reflexos ou iluminação distante.","Coincidência de horários.","Registros incompletos.","Fontes luminosas não identificadas.","Informação insuficiente para concluir."};



 public static bool IsOpen {get;private set;} public static int ClosedFrame {get;private set;}=-1; CursorLockMode previousLock; bool previousVisible; Cinematic15 cinematic;
 const int Field=5,Photos=6;
 static Notebook107 instance;
 static readonly string[] tabsText={"Relato","Hipóteses","Documentos","Entrevistas","Sinais","Campo","Fotos"};
 FieldArchive134 field;ForestSecrets1174 forest;AbandonedInvestigation1192 abandoned;PhotoArchive45 photos;
 string latestField;
 readonly List<int> rows=new();
 int cursor;
 void IndexRows(){
  rows.Clear();cursor=0;
  if(tab==2){
   for(int i=0;i<investigation.Length;i++)if(investigation.Has(i))rows.Add(i);
   var archive=OptionalArchive68.Current;
   if(archive)for(int i=0;i<archive.documents.Length;i++)if(archive.Has(i))rows.Add(investigation.Length+i);
  }
  if(tab<2)for(int i=0;i<8;i++)if((mask&(1<<i))!=0)rows.Add(i);
 }
 void Choose(int id){
  cursor=rows.IndexOf(id);
  selected=selected==id?-1:id;
  scroll.y=Mathf.Max(0,cursor*38-40);
 }
 void Row(int id,string text){
  bool current=cursor>=0&&cursor<rows.Count&&rows[cursor]==id;
  var style=new GUIStyle(GUI.skin.button){fontSize=TextPt(15),alignment=TextAnchor.MiddleLeft,padding=new RectOffset(14,6,3,3)};
  var tint=GUI.backgroundColor;
  GUI.backgroundColor=current?new Color(.53f,.28f,.105f):new Color(.38f,.35f,.26f);
  if(GUILayout.Button((current?"›   ":"    ")+text,style,GUILayout.Height(36)))Choose(id);
  GUI.backgroundColor=tint;
 }
 public static bool FieldPage=>instance&&instance.tab==Field;
 void Start(){
  instance=this;
  cinematic=FindAnyObjectByType<Cinematic15>();investigation=FindAnyObjectByType<Investigation11>();
  photos=FindAnyObjectByType<PhotoArchive45>();
  field=FindAnyObjectByType<FieldArchive134>();forest=FindAnyObjectByType<ForestSecrets1174>();
  abandoned=FindAnyObjectByType<AbandonedInvestigation1192>();
  if(investigation&&!GetComponent<Arrival159>())gameObject.AddComponent<Arrival159>();
 }
 void Update(){
  if(!investigation||Time.timeScale<=0||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||(cinematic&&cinematic.Playing)||Inventory1202.IsOpen||Locations1213.IsOpen){Close();return;}
  if(!open){
   if(Tap(Cmd.Book)&&!InteractionFocus120.Blocked()&&InteractionFocus120.View())Open(2);
   return;
  }
  if(Tap(Cmd.Book)||Tap(Cmd.Close)){Close();return;}
  int dir=Tap(Cmd.Next)?1:Tap(Cmd.Previous)?-1:0;
  if(dir!=0)Section((tab+dir+tabsText.Length)%tabsText.Length);
  int step=Tap(Cmd.Down)?1:Tap(Cmd.Up)?-1:0;
  if(tab==4&&TideCase160.CanCompare&&(Tap(Cmd.Use)||Tap(Cmd.Confirm))){
   TideCase160.Compare();scroll.y=0;return;
  }
  if(tab==Photos&&photos&&step!=0)photos.Flip(step);
  else if(rows.Count>0){
   if(step!=0){
    cursor=(cursor+step+rows.Count)%rows.Count;
    selected=-1;scroll.y=Mathf.Max(0,cursor*38-110);
   }
   if(Tap(Cmd.Confirm)||Tap(Cmd.Use))Choose(rows[cursor]);
  }
  else if(step!=0)scroll.y=Mathf.Max(0,scroll.y+step*80);
 }
 void Section(int index){
  if(photos&&(tab==Photos||index==Photos))photos.Album(index==Photos);
  tab=index;selected=-1;scroll=Vector2.zero;IndexRows();
 }
 void Open(int section){
  if(!open){previousLock=Cursor.lockState;previousVisible=Cursor.visible;}
  open=IsOpen=true;
  mask=0;for(int i=0;i<8;i++)if(investigation.Total>=i*2)mask|=1<<i;
  Section(section);
  AmbientSound130.Play(AmbientSound130.Cue.Paper,AmbientSound130.Bus.Interface);
  Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
 }
 internal static void ReadField(string title){
  Arrival159.Done(Lesson.Record);
  if(!instance)return;
  instance.latestField=title;
  instance.Open(Field);
 }
 internal static bool Latest(string title)=>instance&&instance.latestField==title;
 internal static void FieldEntry(string name,string body,GUIStyle title,GUIStyle ink){
  GUILayout.Label(name+(instance.latestField==name?"  •  Última anotação":""),title);
  GUILayout.Label(body,ink);GUILayout.Space(12);
 }
 void Close(){
  if(!open)return;
  if(photos&&tab==Photos)photos.Album(false);
  open=IsOpen=false;ClosedFrame=Time.frameCount;
  if(Time.timeScale>0){Cursor.lockState=previousLock;Cursor.visible=previousVisible;}
 }
 void OnDisable(){Close();}
 void OnGUI(){
  if(!open||!investigation)return;
  float w=Mathf.Min(1030,Screen.width-32),h=Mathf.Min(572,Screen.height-32);
  var rect=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);
  var old=GUI.color;int depth=GUI.depth;GUI.depth=-8000;
  void Sheet(Rect r,Color color){GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);}
  Sheet(new Rect(0,0,Screen.width,Screen.height),new Color(.015f,.024f,.023f,.55f));
  Sheet(new Rect(rect.x-10,rect.y-7,w+18,h+17),new Color(.21f,.115f,.077f));
  Sheet(new Rect(rect.x-4,rect.y-2,w+7,h+6),new Color(.55f,.41f,.233f));
  GUI.color=new Color(.856f,.78f,.591f,1);
  GUI.DrawTexture(rect,Texture2D.whiteTexture);
  Sheet(new Rect(rect.x+33,rect.y,1,h),new Color(.57f,.24f,.15f,.68f));
  for(int y=22;y<h;y+=34)Sheet(new Rect(rect.x+8,rect.y+y,12,5),new Color(.22f,.16f,.108f));
  for(int y=119;y<h-34;y+=25)Sheet(new Rect(rect.x+35,rect.y+y,w-46,1),new Color(.29f,.3f,.225f,.15f));
  GUI.color=old;
  var ink=new GUIStyle(GUI.skin.label){fontSize=TextPt(16),wordWrap=true};
  ink.normal.textColor=ink.hover.textColor=ink.active.textColor=new Color(.12f,.119f,.084f);
  var heading=new GUIStyle(ink){fontSize=TextPt(21),fontStyle=FontStyle.Bold};
  var small=new GUIStyle(ink){fontSize=TextPt(14)};
  small.normal.textColor=small.hover.textColor=small.active.textColor=new Color(.39f,.15f,.074f);
  GUILayout.BeginArea(new Rect(rect.x+46,rect.y+14,w-63,h-26));
  GUILayout.Label($"CADERNO DE MIGUEL    /    {investigation.Total} de {investigation.Length} registros",heading);
  GUILayout.Label("COLARES   /   OUTUBRO DE 1977     •     NARRATIVA FICCIONAL",small);
  GUILayout.Space(5);
  var tabs=new GUIStyle(GUI.skin.button){fontSize=Mathf.Min(TextPt(15),Mathf.Max(10,(int)(w/51))),fontStyle=FontStyle.Bold};
  tabs.normal.textColor=tabs.active.textColor=Color.white;
  tabs.onNormal.textColor=tabs.onHover.textColor=new Color(1,.84f,.43f);
  var tint=GUI.backgroundColor;
  GUI.backgroundColor=new Color(.48f,.38f,.27f);
  int section=tab;
  if(w>=800)section=GUILayout.Toolbar(tab,tabsText,tabs,GUILayout.Height(33));
  else{
   int row=GUILayout.Toolbar(tab<4?tab:-1,new[]{"Relato","Hipóteses","Documentos","Entrevistas"},tabs,GUILayout.Height(26));
   int other=GUILayout.Toolbar(tab>=4?tab-4:-1,new[]{"Sinais","Campo","Fotos"},tabs,GUILayout.Height(26));
   if(row>=0&&row!=tab)section=row;else if(other>=0)section=other+4;
  }
  GUI.backgroundColor=tint;
  if(section!=tab)Section(section);
  GUILayout.Space(9);
  scroll=GUILayout.BeginScrollView(scroll);
  if(tab==Photos){
   if(photos)photos.DrawAlbum(ink,h-245-(TextPt(16)-16)*6);
  }else if(tab==Field){
   GUILayout.Label("Caderneta de viagem  /  Observações e papéis avulsos",heading);
   if((PlayerPrefs.GetInt("colares.fieldarchive134",0)|PlayerPrefs.GetInt("Colares.Forest1174",0)|PlayerPrefs.GetInt("Colares.Abandoned1192",0))==0)
    GUILayout.Label("Ainda não anotei nada nas trilhas, na margem ou nas casas abandonadas.",ink);
   if(field)field.DrawNotes(heading,ink);
   if(forest)forest.DrawNotes(heading,ink);
   if(abandoned)abandoned.DrawNotes(heading,ink);
   if((PlayerPrefs.GetInt("colares.fieldarchive134",0)&1)!=0&&Objectives1201.Annotated(0))
    GUILayout.Label("Bento e eu descrevemos a luz de lugares diferentes. Voltar ao barranco quando a maré virar.",ink);
   if((PlayerPrefs.GetInt("Colares.Forest1174",0)&1)!=0&&investigation.Has(1))
    GUILayout.Label("O papel da cabana fala do silêncio. No cais, quem estava acordado quando os insetos pararam?",ink);
  }else if(tab==4){
   TideCase160.Draw(heading,ink,small);
   GUILayout.Label("Anotações de Miguel  •  Ficção",ink);
   int seen=PlayerPrefs.GetInt(Phenomena12.SeenKey,0);
   int entries=PlayerPrefs.GetInt(AnomalyDirector.Key,0);
   if(field)field.Leads(entries,small);
   for(int i=0;i<AnomalyDirector.Catalog.Length;i++)
    if((entries&(1<<i))!=0)GUILayout.Label("— "+AnomalyDirector.Catalog[i].note,ink);
   if(entries==0&&seen==0)GUILayout.Label("Ainda não presenciei os fenômenos descritos pelos moradores.",ink);
   for(int i=0;i<Phenomena12.Notes.Length;i++)
    if((seen&(1<<i))!=0)GUILayout.Label(Phenomena12.Notes[i],ink);
   if((seen&32)!=0)GUILayout.Label("Um clarão cruzou a janela. Do lado de dentro, não distingui a distância. Comparar com o que Celina ouviu.",ink);
   else if((PlayerPrefs.GetInt("Colares.Interviews1201",0)&2)!=0)
    GUILayout.Label("Celina pediu que eu ouvisse a mata de dentro da casa. Observar a janela da frente.",ink);
   GUILayout.Space(14);
   if((seen&64)!=0)GUILayout.Label("Da canoa, ouvi a água bater na madeira enquanto a mata se calava. A luz mudou de lugar quando virei. Não sei quanto foi movimento meu.",ink);
   else if(investigation.Has(1)||(PlayerPrefs.GetInt("Colares.Interviews1201",0)&1)!=0)
    GUILayout.Label("Bento indicou uma canoa na ponta do trapiche. Posso sair e voltar antes de fechar a matéria. ["+Label(Cmd.Use)+"]",ink);
   GUILayout.Label("Próxima visita sugerida • "+investigation.Lead(),ink);
   GUILayout.Space(14);
   GUILayout.Label("Cruzamentos no caderno de Miguel",ink);
   for(int pair=0;pair<Investigation11.CrossChecks.Length;pair++){
    int a=investigation.PairMember(pair,0),b=investigation.PairMember(pair,1);
    if(!investigation.Has(a)&&!investigation.Has(b))continue;
    if(investigation.Has(a)&&investigation.Has(b)){
     GUILayout.Label(investigation.Title(a)+"  /  "+investigation.Title(b),ink);
     GUILayout.Label(Investigation11.CrossChecks[pair],ink);
    }else GUILayout.Label("Conferir outra fonte • "+investigation.Place(investigation.Has(a)?b:a),ink);
    GUILayout.Space(10);
   }
  }else if(tab==2){
   if(TideCase160.Started)
    GUILayout.Label("O terceiro toque     /     Ver na aba Sinais   "+Label(Cmd.Next)+" "+Label(Cmd.Next),small);
   GUILayout.Label("Próxima visita • "+investigation.Lead(),ink);
   if(investigation.Total==0)GUILayout.Label("Vou deixar a mala na primeira casa à esquerda e perguntar pelo pescador.",ink);
   for(int id=0;id<investigation.Length;id++){
    if(!investigation.Has(id))continue;
    Row(id,investigation.Title(id));
    if(selected!=id)continue;
    if(id==5&&investigation.horizonPrint)GUILayout.Label(investigation.horizonPrint,GUILayout.Width(288),GUILayout.Height(180));
    GUILayout.Label("Local da coleta  •  "+investigation.Place(id),ink);
    GUILayout.Label(investigation.Text(id),ink);
    GUILayout.Space(12);
   }
   var archive=OptionalArchive68.Current;
   if(archive)for(int i=0;i<archive.documents.Length;i++){
    if(!archive.Has(i))continue;
    int entry=investigation.Length+i;
    Row(entry,archive.titles[i]);
    if(selected==entry)GUILayout.Label(archive.notes[i],ink);
   }
  }else if(tab==3){
   int interviews=PlayerPrefs.GetInt("Colares.Interviews1201",0);
   if(interviews==0)GUILayout.Label("Ainda preciso ouvir os moradores.",ink);
   foreach(var person in VillageResident10.ActiveResidents){
    int id=Objectives1201.ResidentIndex(person.residentName);
    if(id<0||(interviews&(1<<id))==0)continue;
    GUILayout.Label(person.residentName+"   /   "+person.trade,heading);
    GUILayout.Label(person.address,small);
    GUILayout.Label(person.testimony,ink);
    if(id<Objectives1201.Margins.Length){
     var edge=Objectives1201.Margins[id];
     if(Objectives1201.Annotated(id)){
      GUILayout.Label("Segunda pergunta • "+edge.prompt,small);
      GUILayout.Label("“"+edge.answer+"”",ink);
     }else if(edge.Available(investigation,PlayerPrefs.GetInt(AnomalyDirector.Key,0))){
      GUILayout.Label("Voltar a perguntar • "+edge.prompt,small);
     }
    }
    if(id==0&&(PlayerPrefs.GetInt(Phenomena12.SeenKey,0)&1)!=0)
     GUILayout.Label("À margem do relato • Voltar ao trapiche e conferir a direção do clarão.",ink);
    if(id==1&&(PlayerPrefs.GetInt(Phenomena12.SeenKey,0)&32)!=0)
     GUILayout.Label("À margem do relato • O que ouviu Celina no instante em que a janela clareou?",ink);
    GUILayout.Space(10);
   }
  }else for(int i=0;i<8;i++){
   if((mask&(1<<i))==0)continue;
   Row(i,categories[i]+"  /  "+Narrative121.Chapters[i]);
   if(selected!=i)continue;
   GUILayout.Label(tab==1?alternatives[i]:Narrative121.Reflections[i],ink);
   GUILayout.Label(Narrative121.Questions[i],ink);
  }
  GUILayout.EndScrollView();
  GUILayout.Label(Label(Cmd.Book)+" / "+Label(Cmd.Close)+"   Fechar     "+Label(Cmd.Previous)+" "+Label(Cmd.Next)+"   Abas     "+Label(Cmd.Up)+" "+Label(Cmd.Down)+"   "+(tab==Photos?"Fotografias":rows.Count>0?"Selecionar     "+Label(Cmd.Use)+"   Ler":"Rolar"),small);
  GUILayout.EndArea();GUI.depth=depth;
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install(){if(FindAnyObjectByType<FoundationPlayer>()&&!FindAnyObjectByType<Notebook107>())new GameObject("RC107 Field notebook").AddComponent<Notebook107>();}
}
}
