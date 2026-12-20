using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
namespace Colares {
public sealed class Notebook107:MonoBehaviour {
 Investigation11 investigation;StoryExpansion19 expansion;bool open;Vector2 scroll;int selected;int mask; int tab; readonly string[] categories={"Contexto","Testemunho","Interferência","Observação","Testemunho","Documento","Observação","Síntese"}; readonly string[] alternatives={"Verificar o contexto local.","Relatos de noites diferentes.","Falha elétrica ou recepção instável.","Reflexos ou iluminação distante.","Coincidência de horários.","Registros incompletos.","Fontes luminosas não identificadas.","Informação insuficiente para concluir."};



 public static bool IsOpen {get;private set;} public static int ClosedFrame {get;private set;}=-1; CursorLockMode previousLock; bool previousVisible; Cinematic15 cinematic;
 void Start(){cinematic=FindFirstObjectByType<Cinematic15>();investigation=FindFirstObjectByType<Investigation11>();expansion=FindFirstObjectByType<StoryExpansion19>();}
 void Update(){var k=Keyboard.current;if(k==null)return;if(Time.timeScale<=0||VillageDialogue10.Speaking||OptionalArchive68.IsOpen||(cinematic&&cinematic.Playing)||Inventory1202.IsOpen||Locations1213.IsOpen||FieldArchive134.IsOpen){Close();return;}if(k.uKey.wasPressedThisFrame||k.tabKey.wasPressedThisFrame||k.nKey.wasPressedThisFrame){if(open)Close();else{if(InteractionFocus120.Blocked())return;tab=k.uKey.wasPressedThisFrame?0:2;selected=-1;scroll=Vector2.zero;previousLock=Cursor.lockState;previousVisible=Cursor.visible;open=true;IsOpen=true;AmbientSound130.Play(AmbientSound130.Cue.Paper,AmbientSound130.Bus.Interface);Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}if(open&&k.escapeKey.wasPressedThisFrame)Close();int progress=(investigation?investigation.collected:0)+(expansion?expansion.progress:0);mask=0;for(int i=0;i<8;i++)if(progress>=i*2)mask|=1<<i;}
 void Close(){if(!open)return;open=false;IsOpen=false;ClosedFrame=Time.frameCount;if(Time.timeScale>0){Cursor.lockState=previousLock;Cursor.visible=previousVisible;}}
 void OnDisable(){Close();}
 void OnGUI(){
  if(!open||!investigation)return;
  float w=Mathf.Min(760,Screen.width-32),h=Mathf.Min(510,Screen.height-32);
  var rect=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);
  var old=GUI.color;
  GUI.color=new Color(.035f,.055f,.045f,.98f);
  GUI.DrawTexture(rect,Texture2D.whiteTexture);
  GUI.color=old;
  var ink=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};
  ink.normal.textColor=new Color(.94f,.87f,.72f);
  GUILayout.BeginArea(new Rect(rect.x+22,rect.y+16,w-44,h-32));
  GUILayout.Label($"CADERNO DE MIGUEL    /    {investigation.Total} de {investigation.Length} registros",ink);
  GUILayout.Label("Narrativa ficcional   •   Colares, 1977");
  int section=GUILayout.Toolbar(tab,new[]{"Registros","Hipóteses","Documentos","Depoimentos","Ocorrências"});
  if(section!=tab){tab=section;selected=-1;scroll=Vector2.zero;}
  scroll=GUILayout.BeginScrollView(scroll);
  if(tab==4){
   GUILayout.Label("Anotações de Miguel  •  Ficção",ink);
   int seen=PlayerPrefs.GetInt(Phenomena12.SeenKey,0);
   if(seen==0)GUILayout.Label("Ainda não presenciei os fenômenos descritos pelos moradores.",ink);
   for(int i=0;i<Phenomena12.Notes.Length;i++)
    if((seen&(1<<i))!=0)GUILayout.Label(Phenomena12.Notes[i],ink);
   if((seen&32)!=0)GUILayout.Label("Um clarão cruzou a janela. Do lado de dentro, não distingui a distância. Comparar com o que Celina ouviu.",ink);
   else if((PlayerPrefs.GetInt("Colares.Interviews1201",0)&2)!=0)
    GUILayout.Label("Celina pediu que eu ouvisse a mata de dentro da casa. Observar a janela da frente.",ink);
   GUILayout.Space(14);
   if((seen&64)!=0)GUILayout.Label("Da canoa, ouvi a água bater na madeira enquanto a mata se calava. A luz mudou de lugar quando virei. Não sei quanto foi movimento meu.",ink);
   else if(investigation.Has(1)||(PlayerPrefs.GetInt("Colares.Interviews1201",0)&1)!=0)
    GUILayout.Label("Bento indicou uma canoa na ponta do trapiche. Posso sair e voltar antes de fechar a matéria. [B]",ink);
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
   GUILayout.Label("Próxima visita • "+investigation.Lead(),ink);
   if(investigation.Total==0)GUILayout.Label("Vou deixar a mala na primeira casa à esquerda e perguntar pelo pescador.",ink);
   for(int id=0;id<investigation.Length;id++){
    if(!investigation.Has(id))continue;
    if(GUILayout.Button(investigation.Title(id),GUILayout.Height(34)))selected=selected==id?-1:id;
    if(selected!=id)continue;
    GUILayout.Label(investigation.Place(id),ink);
    if(id==5&&investigation.horizonPrint)GUILayout.Label(investigation.horizonPrint,GUILayout.Width(288),GUILayout.Height(180));
    GUILayout.Label("Local da coleta  •  "+investigation.Place(id),ink);
    GUILayout.Label(investigation.Text(id),ink);
    GUILayout.Space(12);
   }
  }else if(tab==3){
   int interviews=PlayerPrefs.GetInt("Colares.Interviews1201",0);
   if(interviews==0)GUILayout.Label("Ainda preciso ouvir os moradores.",ink);
   foreach(var person in VillageResident10.ActiveResidents){
    int id=Objectives1201.ResidentIndex(person.residentName);
    if(id<0||(interviews&(1<<id))==0)continue;
    GUILayout.Label(person.residentName,ink);
    GUILayout.Label(person.testimony,ink);
    if(id==0&&(PlayerPrefs.GetInt(Phenomena12.SeenKey,0)&1)!=0)
     GUILayout.Label("À margem do relato • Voltar ao trapiche e conferir a direção do clarão.",ink);
    if(id==1&&(PlayerPrefs.GetInt(Phenomena12.SeenKey,0)&32)!=0)
     GUILayout.Label("À margem do relato • O que ouviu Celina no instante em que a janela clareou?",ink);
    GUILayout.Space(10);
   }
  }else for(int i=0;i<8;i++){
   if((mask&(1<<i))==0)continue;
   if(GUILayout.Button(categories[i]+"  /  "+Narrative121.Chapters[i],GUILayout.Height(32)))selected=i;
   if(selected!=i)continue;
   GUILayout.Label(tab==1?alternatives[i]:Narrative121.Reflections[i],ink);
   GUILayout.Label(Narrative121.Questions[i],ink);
  }
  GUILayout.EndScrollView();
  GUILayout.Label("Tab / Esc   Fechar      O   Álbum fotográfico      F7   Objetivo");
  GUILayout.EndArea();
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void Install(){if(FindFirstObjectByType<FoundationPlayer>()&&!FindFirstObjectByType<Notebook107>())new GameObject("RC107 Field notebook").AddComponent<Notebook107>();}
}
}