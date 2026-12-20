using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class Cinematic15 : MonoBehaviour {
 public Investigation11 investigation;
 public Camera gameplay;
 public Vector3 villageCenter;
 Camera cinematic;
 StoryExpansion19 expansion;
 AudioListener cinematicListener;
 AudioListener listener;
 Behaviour[] suspended;
 bool[] states;
 bool playing,originalCamera,originalListener;
 int next,sequence;
 float elapsed; Vector3 smoothLook; Vector3 smoothPosition; bool shotInitialized;
 public Transform Ears=>cinematic?cinematic.transform:gameplay.transform;
 bool initialized;
 CanoeMotion25 boat;
 Phenomena12 signals;
 CinematicAtmosphere133 atmosphere;
 FoundationPlayer reporter;
 bool canBoard;
 float nextTrip;
 public bool AtPier(Vector3 eye)=>eye.x< -62.4f&&eye.x> -70.1f&&Mathf.Abs(eye.z+32)<2.05f&&eye.y>.45f&&eye.y<3.5f;
 void Crossing(float u){
  boat.Sail(u,cinematic,reporter?reporter.cameraMotion:0);
  if(atmosphere)atmosphere.RiverPass(u);
 }
 void DrawCrossing(){
  float u=elapsed/duration;
  var style=RetroPrompt143.Style(Mathf.Clamp(Screen.height/38,15,24),new Color(.95f,.9f,.78f));
  style.alignment=TextAnchor.MiddleCenter;
  string caption=u<.23f?"Daqui, as casas já se confundem com a margem.":u<.38f?"O som da mata sumiu.":u<.65f?"":u<.82f?"Foi a luz que virou, ou foi a canoa?":"Vou anotar a posição das árvores antes que eu esqueça.";
  if(caption.Length>0){
   RetroPrompt143.Ink(new Rect(0,Screen.height*.8f,Screen.width,Screen.height*.1f),new Color(.02f,.03f,.02f,.8f));
   GUI.Label(new Rect(8,Screen.height*.8f,Screen.width-16,Screen.height*.1f),caption,style);
  }
  GUI.Label(new Rect(15,12,180,28),"[Esc] Voltar ao cais",style);
  float fade=1-Mathf.Clamp01(Mathf.Min(u,1-u)*24);
  RetroPrompt143.Ink(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,fade));
 }
 public bool Playing=>playing;
 public int ActiveSequence=>playing?sequence:-1;
 public static int ClosedFrame {get;private set;}=-1;
 float duration=14; bool prologue; float prologueTime; readonly string[] opening={"Sou Miguel Almeida, jornalista. Esta é uma história de ficção.","Colares, Pará, 1977. Em Belém, ouvi histórias de luzes que passavam sobre a ilha.","As histórias eram diferentes. Algumas pessoas falavam de clarões sobre o rio. Outras diziam ter visto algo entre as árvores.","Na primeira folha do caderno, anotei duas perguntas. De onde viram a luz? O que ouviram antes?","Na primeira casa à esquerda, deixaram um bilhete para mim. É por ali que vou começar."};
 readonly string[] chapterNames={"A CHEGADA","VOZES DA VILA","O SINAL","A LUZ SOBRE O RIO","ARQUIVOS ESQUECIDOS","O SILÊNCIO DA CAPELA","ALÉM DA VILA","O RELATO FINAL","EPÍLOGO"};
 readonly int[] thresholds={0,2,4,6,8,10,12,14,16};
 readonly string[] captions={"COLARES, PARÁ | 1977\nProcure o bilhete na cômoda do quarto. [N] Caderno   [F7] Destino","Os depoimentos apontam para algo sobre o rio.","Um ruído curto interrompe a transmissão.","Do trapiche, a margem oposta desaparece na névoa.","Os arquivos revelam relatos contraditórios.","A capela guarda novas perguntas.","Miguel segue os registros da floresta.","Miguel reúne as últimas evidências para preparar seu relatório.","O relatório foi concluído. A origem dos fenômenos permanece em aberto."};
 void Start(){
 if(!gameplay){var player=FindFirstObjectByType<FoundationPlayer>();if(player)gameplay=player.GetComponentInChildren<Camera>();}
 if(!gameplay){enabled=false;return;}
 reporter=gameplay.GetComponentInParent<FoundationPlayer>();
 var craft=GameObject.Find("RC07 Waterfront/Fishing canoe 2");
 if(craft)boat=craft.GetComponent<CanoeMotion25>();
 signals=FindAnyObjectByType<Phenomena12>();atmosphere=FindAnyObjectByType<CinematicAtmosphere133>();
 var o=new GameObject("Cinematic camera");o.transform.SetParent(transform,false);cinematic=o.AddComponent<Camera>();cinematic.CopyFrom(gameplay);cinematic.targetTexture=null;cinematic.enabled=false;
 listener=gameplay.GetComponent<AudioListener>(); expansion=FindFirstObjectByType<StoryExpansion19>(); cinematicListener=o.AddComponent<AudioListener>();cinematicListener.enabled=false;

 }
 public void ResetStory(){Finish();next=0;initialized=false;}
 void Update(){
 if(!cinematic)return;
 if(Time.timeScale<=0)return;
 canBoard=false;
 if(!playing&&boat&&Time.time>=nextTrip&&AtPier(gameplay.transform.position)&&!InteractionFocus120.Blocked()
    &&!VillageDialogue10.Speaking&&!StoryEvents1211.Active&&!CinematicAtmosphere133.Visible&&(!signals||!signals.SignalActive)){
  canBoard=true;
  if(Keyboard.current!=null&&Keyboard.current.bKey.wasPressedThisFrame){Begin(9);return;}
 }
 if(!playing){
  if(Menu16.FreeExploration||(!CinematicAtmosphere133.Visible&&(!signals||!signals.SignalActive)&&
     !InteractionFocus120.Blocked()&&!StoryEvents1211.Active&&!VillageDialogue10.Speaking&&
     !OptionalArchive68.IsOpen&&!Notebook107.IsOpen&&(!expansion||!expansion.JournalOpen)))AdvanceChapter();
  return;
 }
 if(prologue){prologueTime+=Time.deltaTime;var keyboard=Keyboard.current;if(keyboard!=null&&keyboard.escapeKey.wasPressedThisFrame){Finish();return;}if(prologueTime>=16f||prologueTime>.5f&&keyboard!=null&&keyboard.anyKey.wasPressedThisFrame){prologue=false;elapsed=0;}return;}
 var skip=Keyboard.current;if(skip!=null&&skip.escapeKey.wasPressedThisFrame){Finish();return;}
 elapsed+=Time.deltaTime;
 if(sequence==9){
  if(!boat||elapsed>=duration){
   if(boat&&signals&&!Menu16.FreeExploration)signals.RecordObservation(64);
   Finish();return;
  }
  Crossing(elapsed/duration);return;
 }
 if(sequence==0){ArrivalShot();var input=Keyboard.current;if(elapsed>=duration||input!=null&&input.spaceKey.wasPressedThisFrame)Finish();return;}
 float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/duration));
 Vector3 center=villageCenter+new Vector3(0,0,sequence*9-15);
 Vector3 from=center+new Vector3(-16,8,-18),to=center+new Vector3(-9,4,-8);
 if(sequence==1||sequence==3){from=center+new Vector3(-25,6,-12);to=center+new Vector3(-38,4,0);}
 if(sequence==2){from=center+new Vector3(12,7,-14);to=center+new Vector3(19,4,-5);}
 if(sequence>=4){center=sequence==4?new Vector3(0,0,115):sequence==5?new Vector3(0,0,183):sequence==6?new Vector3(100,0,0):new Vector3(-12,0,115);from=center+new Vector3(-8,5,-12);to=center+new Vector3(-4,3,-6);}
 if(sequence==0){center=new Vector3(0,0,-55);from=new Vector3(-12,7,-78);to=new Vector3(-4,2.8f,-62);}
 if(sequence>=7){center=new Vector3(-45,0,-32);from=new Vector3(-25,5,-38);to=new Vector3(-38,8,-42);}
 if(sequence==0&&elapsed>duration*.5f){center=new Vector3(-48,0,-32);from=new Vector3(-36,4,-40);to=new Vector3(-45,3,-36);t=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-duration*.5f)/(duration*.5f)));}else if(sequence==0)t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/(duration*.5f)));if(sequence==8){from=new Vector3(-38,4,-42);to=new Vector3(-24,10,-49);}
 Vector3 mid=(from+to)*.5f+new Vector3(1.8f,.7f,-1.2f);
 Vector3 desired=Vector3.Lerp(Vector3.Lerp(from,mid,t),Vector3.Lerp(mid,to,t),t);
 Vector3 look=center+new Vector3(sequence==1||sequence==3?-45:0,2.4f+Mathf.Sin(t*Mathf.PI)*.6f,5);
 if(!shotInitialized){smoothLook=look;smoothPosition=desired;shotInitialized=true;}else smoothLook=Vector3.Lerp(smoothLook,look,1-Mathf.Exp(-Time.deltaTime*4));
 var sight=desired-smoothLook;float distance=sight.magnitude;if(distance>.1f&&Physics.SphereCast(smoothLook,.18f,sight/distance,out RaycastHit obstruction,distance,~0,QueryTriggerInteraction.Ignore))desired=smoothLook+sight.normalized*Mathf.Max(.2f,obstruction.distance-.25f);smoothPosition=Vector3.Lerp(smoothPosition,desired,1-Mathf.Exp(-Time.deltaTime*6));if(Physics.Linecast(smoothLook,smoothPosition,out RaycastHit safeHit,~0,QueryTriggerInteraction.Ignore))smoothPosition=safeHit.point+(smoothLook-safeHit.point).normalized*.25f;cinematic.transform.position=smoothPosition;cinematic.fieldOfView=Mathf.Lerp(sequence==0?64:58,sequence==7?54:46,t);
 if((smoothLook-smoothPosition).sqrMagnitude>.01f)cinematic.transform.rotation=Quaternion.LookRotation(smoothLook-smoothPosition,Vector3.up);
 var k=Keyboard.current;if(elapsed>=duration||k!=null&&k.spaceKey.wasPressedThisFrame)Finish();
 }
 void ArrivalShot(){
 float half=duration*.5f;
 float motion=reporter?reporter.cameraMotion:0;
 if(elapsed<half){
 float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/half));
 Vector3 pos=Vector3.Lerp(new Vector3(-86,2.1f,-42),new Vector3(-70,2.1f,-36),t);
 pos.y+=Mathf.Sin(elapsed*1.8f)*.065f*motion;
 cinematic.transform.position=pos;
 cinematic.transform.rotation=Quaternion.LookRotation(new Vector3(-58,1.65f,-32)-pos)*Quaternion.Euler(Mathf.Sin(elapsed*1.3f)*.5f*motion,0,Mathf.Sin(elapsed*1.1f)*.8f*motion);
 }else{
 float t=Mathf.SmoothStep(0,1,Mathf.Clamp01((elapsed-half)/half));
 Vector3 end=gameplay.transform.position;
 Vector3 start=new Vector3(-46,2.1f,-32);
 Vector3 pos=Vector3.Lerp(start,end,t);
 if(Physics.Linecast(start,pos,out RaycastHit hit,~0,QueryTriggerInteraction.Ignore))pos=hit.point-(pos-start).normalized*.3f;
 cinematic.transform.position=pos;
 Vector3 dir=end-start;dir.y=0;
 Quaternion facing=dir.sqrMagnitude>.01f?Quaternion.LookRotation(dir):gameplay.transform.rotation;
 cinematic.transform.rotation=Quaternion.Slerp(facing,gameplay.transform.rotation,t);
 }
 cinematic.fieldOfView=gameplay.fieldOfView;
 }
 void AdvanceChapter(){
  if(playing)return;
  int total=investigation?investigation.Total:0;
  if(Menu16.FreeExploration){
   while(next<thresholds.Length&&total>=thresholds[next])next++;
   initialized=true;
   return;
  }
  if(!initialized){
   initialized=true;
   while(next+1<thresholds.Length&&total>=thresholds[next+1])next++;
  }
  if(next<thresholds.Length&&total>=thresholds[next])Begin(next++);
 }
 void Begin(int index){
 sequence=index;elapsed=0;prologue=index==0;prologueTime=0;shotInitialized=false;playing=true;duration=14;
 duration=index==9?28:index==0?12:index==8?24:index==7?18:14;
 if(index==9){boat.CastOff();canBoard=false;Phenomena12.Rest(duration+10);}
 originalCamera=gameplay.enabled;originalListener=listener&&listener.enabled;
 var player=gameplay.GetComponentInParent<CharacterController>();
 var root=player?player.gameObject:gameplay.gameObject;
 var list=new System.Collections.Generic.List<Behaviour>();
 foreach(var m in root.GetComponentsInChildren<MonoBehaviour>())if(m!=this&&(m is FoundationPlayer||m is PhotoArchive45))list.Add(m);
 suspended=list.ToArray();states=new bool[suspended.Length];
 for(int i=0;i<suspended.Length;i++){states[i]=suspended[i].enabled;suspended[i].enabled=false;}
 cinematic.transform.SetPositionAndRotation(gameplay.transform.position,gameplay.transform.rotation);
 gameplay.enabled=false;cinematic.enabled=true;if(listener)listener.enabled=false;if(cinematicListener)cinematicListener.enabled=true;
 }
 void Finish(){
 if(!playing)return;ClosedFrame=Time.frameCount;playing=false;prologue=false;
 if(sequence==9){
  if(boat)boat.Dock();
  if(atmosphere)atmosphere.RiverPass(1);
  nextTrip=Time.time+6;Phenomena12.Rest(20);
 }
 if(cinematic)cinematic.enabled=false;if(cinematicListener)cinematicListener.enabled=false;if(gameplay)gameplay.enabled=originalCamera;if(listener)listener.enabled=originalListener;
 if(suspended!=null)for(int i=0;i<suspended.Length;i++)if(suspended[i])suspended[i].enabled=states[i];
 }
 void OnDisable(){Finish();}
 void OnGUI(){
 if(Time.timeScale<=0)return;
 if(!playing){if(canBoard&&!VillageDialogue10.Speaking)RetroPrompt143.Draw("B","Sair de canoa e voltar ao trapiche");return;}
 if(sequence==9){DrawCrossing();return;}
 if(prologue){DrawPrologue();return;}
 float h=Screen.height*.12f*Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/.6f));var old=GUI.color;GUI.color=Color.black;
 GUI.DrawTexture(new Rect(0,0,Screen.width,h),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(0,Screen.height-h,Screen.width,h),Texture2D.whiteTexture);GUI.color=old;
 var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=Mathf.Clamp(Screen.height/35,14,28),wordWrap=true};style.normal.textColor=Color.white;
 var chapterStyle=new GUIStyle(style){fontStyle=FontStyle.Bold,fontSize=Mathf.Clamp(Screen.height/28,16,34)};
 GUI.Label(new Rect(20,0,Screen.width-40,h),sequence==8?"EPÍLOGO":"CAPÍTULO "+(sequence+1).ToString("00")+" | "+chapterNames[sequence],chapterStyle);
 string line=captions[sequence];if(elapsed>duration*.55f&&sequence>0&&sequence<7){string[] second={"","Miguel: Os horários dos relatos precisam ser comparados.","Miguel: Uma luz não explica sua própria origem.","Miguel: O rio parece diferente esta noite.","Miguel: Há lacunas nestes registros.","Miguel: Preciso voltar aos depoimentos.","Miguel: Ainda há perguntas sem resposta.",""};line=investigation&&investigation.Latest>=0?investigation.Reflection():second[sequence];}if(sequence==0){line=elapsed<duration*.2f?"A viagem pelo rio parecia interminável.":elapsed<duration*.4f?"Finalmente, avistei as primeiras casas de Colares.":elapsed<duration*.6f?"O barulho do motor cobria até o canto das aves.":elapsed<duration*.8f?"Precisava encontrar alguém disposto a conversar.":"Primeira casa à esquerda. O bilhete está na cômoda. [N] Caderno   [F7] Destino";}if(sequence==7&&elapsed>10)line="Miguel: Se alguém pediu sigilo, o nome fica fora da matéria.";GUI.Label(new Rect(20,Screen.height-h,Screen.width-40,h*.72f),line,style);
 GUI.DrawTexture(new Rect(0,Screen.height-3,Screen.width*Mathf.Clamp01(elapsed/duration),3),Texture2D.whiteTexture);GUI.Label(new Rect(Screen.width-190,Screen.height-25,180,25),"ESPAÇO / ESC - Pular");
 if(sequence==0&&elapsed>2&&elapsed<5){var logo=RetroPrompt143.Style(Mathf.Clamp(Screen.height/12,28,72),new Color(.94f,.88f,.73f));logo.alignment=TextAnchor.MiddleCenter;GUI.Label(new Rect(0,Screen.height*.35f,Screen.width,Screen.height*.2f),"COLARES — 1977",logo);}if(sequence==8&&elapsed>10){GUI.color=new Color(0,0,0,.92f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;GUI.Label(new Rect(20,Screen.height*.24f,Screen.width-40,70),"COLARES — 1977",chapterStyle);GUI.Label(new Rect(20,Screen.height*.40f,Screen.width-40,Screen.height*.35f),"Fim da investigação\n\nUma narrativa ficcional inspirada nos relatos de Colares, Pará.\nPersonagens e documentos do jogo são ficcionais.\n\nObrigado por jogar.",style);}float fade=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Max(1-elapsed/1.5f,(elapsed-(duration-1.5f))/1.5f)));if(sequence==0){float cut=1-Mathf.Clamp01(Mathf.Abs(elapsed-duration*.5f)/.65f);fade=Mathf.Max(fade,cut);}if(fade>0){GUI.color=new Color(0,0,0,fade);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;}
 }
 void DrawPrologue(){
 int depth=GUI.depth;GUI.depth=-9000;var old=GUI.color;GUI.color=new Color(.025f,.025f,.021f);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);GUI.color=old;
 int size=Mathf.Clamp(Screen.height/30,14,30);var style=RetroPrompt143.Style(size,new Color(.88f,.82f,.67f));style.alignment=TextAnchor.MiddleCenter;
 float w=Screen.width*.86f,x=(Screen.width-w)/2,y=Screen.height*.08f,step=Screen.height*.145f;
 for(int i=0;i<opening.Length;i++){float alpha=Mathf.Clamp01((prologueTime-i*1.38f)/.35f);if(alpha<=0)continue;GUI.color=new Color(1,1,1,alpha);GUI.Label(new Rect(x,y+i*step,w,step),opening[i],style);}
 GUI.color=old;if(prologueTime>=.3f){var hint=RetroPrompt143.Style(Mathf.Max(14,size-5),Color.white);hint.alignment=TextAnchor.MiddleCenter;GUI.Label(new Rect(0,Screen.height*.89f,Screen.width,Screen.height*.07f),"[Pressione qualquer tecla]",hint);}GUI.depth=depth;
 }

}
}
