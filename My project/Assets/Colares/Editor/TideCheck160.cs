using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using K=UnityEngine.InputSystem.Key;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  // Exercise masks on the real archive including an existing sighting, in the QA profile only.
  static void CheckTideStates(){
   Assert(Application.productName=="ControlsQA159","Preferências de teste");
   const string key="Colares.Mare160";
   var book=OptionalArchive68.Current;
   var mask=typeof(OptionalArchive68).GetField("mask",Hidden);
   int oldMask=(int)mask.GetValue(book);
   bool hadLocal=PlayerPrefs.HasKey(key),hadSightings=PlayerPrefs.HasKey(AnomalyDirector.Key);
   int oldLocal=PlayerPrefs.GetInt(key),oldSightings=PlayerPrefs.GetInt(AnomalyDirector.Key);
   int ready=0,total=inv.Total;
   try{
    for(int i=0;i<32;i++){
     bool wind=(i&1)!=0,said=(i&6)!=0,note=(i&8)!=0,seen=(i&16)!=0;
     if((i&7)==0)PlayerPrefs.DeleteKey(key);
     else PlayerPrefs.SetInt(key,i&7);
     mask.SetValue(book,note?1<<9:0);
     PlayerPrefs.SetInt(AnomalyDirector.Key,(seen?1<<28:0)|(1<<31)|1);
     Assert(TideCase160.Started==(i>0)&&TideCase160.AwaitingTide==(!seen&&i>0),"Fontes independentes "+i);
     Assert(TideCase160.CanCompare==(said&&note&&wind&&seen),"Condição das fontes "+i);
     if(TideCase160.CanCompare){
      ready++;
      PlayerPrefs.SetInt(key,(i&7)|32);
      Assert(!TideCase160.CanCompare&&TideCase160.ComparedNotes,"Síntese persistida");
     }
    }
    Assert(ready==3&&inv.Total==total,"Independência da campanha");
    Debug.Log("RC159 maré 32 combinações, 3 sínteses possíveis, histórico e bit 31 preservados");
   }finally{
    mask.SetValue(book,oldMask);
    if(hadLocal)PlayerPrefs.SetInt(key,oldLocal);else PlayerPrefs.DeleteKey(key);
    if(hadSightings)PlayerPrefs.SetInt(AnomalyDirector.Key,oldSightings);else PlayerPrefs.DeleteKey(AnomalyDirector.Key);
   }
  }

  // -controls -tide. ControlsCheck requires the isolated QA product before entering this route.
  static IEnumerator TideWalk(){
   Application.runInBackground=true;
   yield return 16;
   Setup();NightSetup();
   mouse=InputSystem.AddDevice<Mouse>();mouse.MakeCurrent();
   Controls159.Reset();Arrival159.Restart();Controls159.Accessibility(1.2f,false);
   PlayerPrefs.SetInt("Colares.Binding.Use",(int)K.Q);Controls159.Reload();
   PlayerPrefs.DeleteKey("Colares.Mare160");
   PlayerPrefs.DeleteKey("Colares.Archive68");
   var book=OptionalArchive68.Current;book.ResetArchive();
   anomalies.ResetSession(true);
   visitor.enabled=false;Time.timeScale=1;
   inv.RestoreMask(3);
   typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,.52f);
   var room=Room(2);
   var reel=room.GetComponentsInChildren<InteractiveProp17>().First(p=>p.kind==InteractiveProp17.Kind.Crank);
   Assert(ClearSpot(room,reel.transform),"Acesso ao enrolador");
   yield return 10;
   Assert(!TideCase160.Started&&InteractionFocus120.Target()==reel,"Ponto de partida");
   Frame("01-carretilha");yield return 4;
   yield return K.E;
   Verify(!TideCase160.Started,"E desativado ao vincular Q");
   yield return K.Q;
   Verify(reel.Turning&&TideCase160.Recorded,"Manivela real, Q e caderno");
   Assert(ClearSpot(room,book.documents[9],book),"Acesso ao papel de embrulho");
   yield return 5;yield return K.Q;
   Verify(book.Has(9)&&OptionalArchive68.IsOpen,"Encomenda lida na mesa");
   yield return K.Escape;
   var dialogue=Object.FindAnyObjectByType<VillageDialogue10>();
   for(int i=0;i<3;i++){
    int witness=i==2?1:0;
    var actor=actors[witness];float pace=actor.speed;
    actor.speed=0;var p=actor.transform.position;
    Position(p+sides[witness].normalized*1.54f,p+Vector3.up*1.36f);
    yield return 7;
    Assert(InteractionFocus120.Target()==actor,"Foco "+actor.name+" alvo="+InteractionFocus120.Target());
    yield return K.Q;yield return K.Q;
    int target=Read<int>(dialogue,"tideIndex");
    Assert(target>=3&&Read<bool>(dialogue,"choosing"),"Pergunta da maré");
    for(int tries=0;tries<8&&Read<int>(dialogue,"choice")!=target;tries++)yield return K.DownArrow;
    if(i==0){Frame("02-perguntas");yield return 5;}
    yield return K.Q;
    if(i==0){
     yield return K.Escape;
     Verify((PlayerPrefs.GetInt("Colares.Mare160")&2)==0,"Esc na resposta não registra testemunho");
    }else{
     Frame(i==1?"03-bento":"04-celina");yield return 5;
     yield return K.Q;yield return K.Escape;
     Verify((PlayerPrefs.GetInt("Colares.Mare160")&(2<<witness))!=0,"Depoimento "+actor.residentName);
    }
    Verify(!VillageDialogue10.Speaking&&Time.timeScale>0,"Retorno à exploração");
    actor.speed=pace;
   }
   Assert(!TideCase160.CanCompare&&TideCase160.AwaitingTide,"O depoimento não substitui a observação");
   Position(new(1,.2f,-60),new(-1,1,-60));
   Time.timeScale=4;
   int watched=0;
   for(int i=0;i<422&&watched!=3;i++){
    for(int j=0;j<2;j++)if(actors[j].RoutineState==(j==0?"Escutando a correnteza":"De ouvido na janela"))watched|=1<<j;
    yield return 1;
   }
   Verify(watched==3,"Pausas de Bento e Celina na rotina, máscara "+watched);
   inv.RestoreMask(15);
   typeof(AtmosphericWeather26).GetProperty("Daylight").SetValue(weather,0f);
   visitor.enabled=true;PointNight(3);yield return 12;
   Time.timeScale=1;
   var choose=Director.GetMethod("Choose",Hidden);
   Director.GetField("eye",Hidden).SetValue(anomalies,eye);
   int Pick(int n,float dark)=>(int)choose.Invoke(anomalies,new object[]{AnomalyDirector.Area.Bank,n,dark,.12f});
   for(int n=0;n<32;n++)Assert(Pick(3,1)<28&&Pick(4,0)<28,"Evento antecipado");
   Assert(Pick(4,1)==28,"Prioridade de maré no cais");
   var reply=Object.FindObjectsByType<AudioSource>().Single(s=>s.name=="Resposta da margem");
   Director.GetMethod("Begin",Hidden).Invoke(anomalies,new object[]{28,eye});
   float peak=0,glow=0;
   for(int i=0;i<470&&AnomalyDirector.Active;i++){
    if(reply.isPlaying&&reply.clip&&reply.clip.name=="Batel"&&reply.timeSamples>0&&reply.spatialBlend>.95f&&reply.outputAudioMixerGroup.name=="Fenomenos")
     peak=Mathf.Max(peak,Maximum(reply));
    glow=Mathf.Max(glow,Shader.GetGlobalVector("_Batel").w);
    yield return 0;
   }
   Verify(peak>.00001f&&glow>.5f&&Shader.GetGlobalVector("_Batel")==Vector4.zero,$"Batel 3D pico={peak:F6} reflexo={glow:F3} e limpeza");
   Assert(TideCase160.CanCompare,"Facho testemunhado");
   Verify(Pick(4,1)!=28,"Sem repetição imediata");
   yield return K.Tab;yield return K.RightArrow;yield return K.RightArrow;
   Frame("05-fontes");yield return 6;yield return K.Q;
   Verify(Notebook107.IsOpen&&TideCase160.ComparedNotes&&!TideCase160.CanCompare,"Cruzar fontes com Q");
   Frame("06-caderno");yield return 8;yield return K.Escape;
   Verify(!Notebook107.IsOpen&&Time.timeScale>0&&inv.Total==4,"Esc e campanha intacta");
   var menu=Object.FindAnyObjectByType<Menu16>();
   menu.SendMessage("NewGame");
   yield return 3;
   Verify(!TideCase160.Started&&!TideCase160.ComparedNotes&&!book.Has(9)&&inv.Total==0,"Nova partida limpa a investigação opcional");
   Controls159.Reset();Controls159.Accessibility(1,false);
   yield return 6;
  }
 }
}
