using UnityEngine;
using UnityEngine.InputSystem;
namespace Colares {
public sealed class VillageResident10 : MonoBehaviour {
 public string residentName;
 public AudioClip testimonyVoice;
 [TextArea] public string testimony;
 public Vector3 destination;
 public Transform leftLeg,rightLeg,leftArm,rightArm;
 public float speed=.8f;
 Vector3 origin, routineTarget; bool hasRoutineTarget; int visits; float idleLook; static readonly float[] DetourAngles={35f,-35f,70f,-70f,100f,-100f}; public string RoutineState {get;private set;}="Descansando";
 bool returning;
 float phase,wait,groundOffset;
 AtmosphericWeather26 weather;
 float routineSpeed=1;
 Phenomena12 phenomena; float avoidanceTime; Vector3 avoidance; bool wasSignal;
 bool Clear(Vector3 dir,float distance){foreach(var hit in Physics.SphereCastAll(transform.position+Vector3.up*.65f,.18f,dir,distance,~0,QueryTriggerInteraction.Ignore))if(hit.transform!=transform&&!hit.transform.IsChildOf(transform))return false;return true;}
 bool Grounded(Vector3 pos,out RaycastHit ground){return Physics.Raycast(pos+Vector3.up*.65f,Vector3.down,out ground,1.4f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f;}
 void ChooseRoutine(){hasRoutineTarget=false;var axis=destination-origin;axis.y=0;if(axis.sqrMagnitude<1)return;for(int i=0;i<6;i++){var candidate=origin+axis*Random.Range(.35f,1.05f)+Vector3.Cross(Vector3.up,axis.normalized)*Random.Range(-1.1f,1.1f);if(Grounded(candidate,out var hit)){routineTarget=hit.point+Vector3.up*groundOffset;hasRoutineTarget=true;return;}}}
 void Start(){origin=transform.position;phenomena=FindFirstObjectByType<Phenomena12>();weather=FindFirstObjectByType<AtmosphericWeather26>();wait=Random.Range(1f,8f);routineSpeed=Random.Range(.75f,1.15f);if(Physics.Raycast(origin+Vector3.up*2,Vector3.down,out RaycastHit hit,4f,~0,QueryTriggerInteraction.Ignore))groundOffset=Mathf.Clamp(origin.y-hit.point.y,0,.2f);}
 void Update(){
  if(Time.timeScale<=0)return;
  var cam=Camera.main;
  bool near=VillageDialogue10.Speaking==this||cam!=null&&Vector3.Distance(cam.transform.position,transform.position)<3;
  bool signal=phenomena&&phenomena.SignalActive;
  if(signal&&!wasSignal){wait=Mathf.Max(wait,Random.Range(2f,5f));avoidanceTime=0;}wasSignal=signal;
  if(signal&&!near){RoutineState="Observando a luz";if(phenomena.apparition){var look=phenomena.apparition.position-transform.position;look.y=0;if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),Time.deltaTime*2);}Pose(0);return;}
  if(near||wait>0||speed<=.05f){RoutineState=near?"Conversando":"Descansando";if(!near&&wait>0){idleLook+=Time.deltaTime;transform.Rotate(0,Mathf.Sin(idleLook*.7f)*Time.deltaTime*5,0);}if(near&&cam){var facing=cam.transform.position-transform.position;facing.y=0;if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),Time.deltaTime*4);}wait=Mathf.Max(0,wait-Time.deltaTime);Pose(0);return;}
  bool rain=weather&&weather.intensity>.7f;
  RoutineState=rain?"Retornando ao ponto inicial":returning?"Voltando":"Caminhando";if(!returning&&!rain&&!hasRoutineTarget)ChooseRoutine();Vector3 target=returning||rain?origin:hasRoutineTarget?routineTarget:destination;
  Vector3 delta=target-transform.position;delta.y=0;
  if(delta.magnitude<.15f){if(rain){returning=false;hasRoutineTarget=false;}else{visits++;returning=!returning;hasRoutineTarget=false;}wait=rain?Random.Range(8f,18f):visits%3==0?Random.Range(12f,25f):Random.Range(3f,9f);Pose(0);return;}
  float pace=speed*routineSpeed*(rain?1.2f:1f);
  Vector3 dir=delta.normalized;avoidanceTime=Mathf.Max(0,avoidanceTime-Time.deltaTime);
  if(avoidanceTime>0&&Clear(avoidance,.65f))dir=avoidance;
  else if(!Clear(dir,.65f)){bool found=false;foreach(float angle in DetourAngles){var alternative=Quaternion.Euler(0,angle,0)*dir;if(Clear(alternative,.8f)&&Grounded(transform.position+alternative*.5f,out _)){avoidance=dir=alternative;avoidanceTime=1.2f;found=true;break;}}if(!found){returning=!returning;wait=Random.Range(2f,5f);Pose(0);return;}}
  transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*5);
  Vector3 step=dir*Mathf.Min(delta.magnitude,pace*Time.deltaTime);
  Vector3 next=transform.position+step;
  if(Physics.Raycast(next+Vector3.up*.65f,Vector3.down,out RaycastHit ground,1.4f,~0,QueryTriggerInteraction.Ignore)&&ground.normal.y>.65f){next.y=ground.point.y+groundOffset;transform.position=next;}else{wait=2;returning=!returning;Pose(0);return;}
  phase+=Time.deltaTime*6*pace;Pose(Mathf.Sin(phase)*22);
 }
 void Pose(float a){
  if(leftLeg)leftLeg.localRotation=Quaternion.Euler(a,0,0);
  if(rightLeg)rightLeg.localRotation=Quaternion.Euler(-a,0,0);
  if(leftArm)leftArm.localRotation=Quaternion.Euler(-a*.6f,0,0);
  if(rightArm)rightArm.localRotation=Quaternion.Euler(a*.6f,0,0);
 }
}
public sealed class VillageDialogue10 : MonoBehaviour {
 public static VillageResident10 Speaking {get;private set;}
 VillageResident10 nearest;
 string[] lines;
 int page;
 float reveal;
 bool choosing;
 int choice;
 void Close(){Speaking=null;lines=null;choosing=false;}
 void OnDisable(){Close();}
 string question="O que você viu?",followup,followupAnswer;
 bool secondTopic;
 void Open(VillageResident10 n){
 Speaking=n;page=0;reveal=0;choosing=false;choice=0;secondTopic=false;
 followup="O que ainda não sabemos?";followupAnswer="Não tenho certeza. Registre apenas o que foi observado.";
 var inv=FindFirstObjectByType<Investigation11>();int progress=inv?inv.collected:0;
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
 lines=progress>=4?new[]{intro,n.testimony??"",detail,later}:new[]{intro,n.testimony??"",detail};
 }

 void Update(){
 if(Time.timeScale<=0)return;
 var cam=Camera.main;if(!cam||!cam.isActiveAndEnabled){Close();return;}
 var k=Keyboard.current;
 if(Speaking){
 if(Vector3.Distance(cam.transform.position,Speaking.transform.position)>4.5f||k!=null&&k.escapeKey.wasPressedThisFrame){Close();return;}
 if(choosing){if(k!=null){if(k.upArrowKey.wasPressedThisFrame||k.downArrowKey.wasPressedThisFrame)choice=(choice+(k.upArrowKey.wasPressedThisFrame?2:1))%3;if(k.eKey.wasPressedThisFrame||k.enterKey.wasPressedThisFrame){if(choice==2){Close();return;}choosing=false;if(choice==1){secondTopic=true;lines=new[]{followupAnswer};page=0;}else{page=1;}reveal=0;}}return;}
 reveal+=Time.deltaTime*38;
 if(k!=null&&(k.eKey.wasPressedThisFrame||k.fKey.wasPressedThisFrame)){if(reveal<lines[page].Length)reveal=lines[page].Length;else if(page==0&&!secondTopic){choosing=true;}else if(++page>=lines.Length){if(!secondTopic){page=0;choosing=true;choice=1;}else Close();}else reveal=0;}return;
 }
 nearest=null;float best=3;
 foreach(var n in FindObjectsByType<VillageResident10>(FindObjectsSortMode.None)){Vector3 delta=n.transform.position+Vector3.up*1.4f-cam.transform.position;float d=delta.magnitude;if(d<best&&Vector3.Dot(cam.transform.forward,delta.normalized)>.55f){best=d;nearest=n;}}
 if(nearest&&k!=null&&k.fKey.wasPressedThisFrame)Open(nearest);
 }
 void OnGUI(){
 if(Time.timeScale<=0)return;
 if(!Speaking){if(nearest)GUI.Label(new Rect(Screen.width/2-130,Screen.height*.65f,300,30),"F - Conversar com "+nearest.residentName);return;}
 float w=Mathf.Min(Screen.width-24,780),h=Mathf.Min(230,Screen.height*.45f);var rect=new Rect((Screen.width-w)/2,Screen.height-h-18,w,h);
 var old=GUI.color;GUI.color=new Color(.045f,.05f,.04f,.96f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=new Color(.65f,.57f,.38f);GUI.DrawTexture(new Rect(rect.x,rect.y,w,2),Texture2D.whiteTexture);GUI.color=old;
 var style=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/40,14,24),wordWrap=true};style.normal.textColor=new Color(.94f,.91f,.81f);
 var name=new GUIStyle(style){fontStyle=FontStyle.Bold};name.normal.textColor=new Color(.85f,.72f,.43f);
 GUI.Label(new Rect(rect.x+16,rect.y+8,w-32,32),Speaking.residentName.ToUpperInvariant(),name);
 string body=choosing?(choice==0?"> ":"  ")+question+"\n"+(choice==1?"> ":"  ")+followup+"\n"+(choice==2?"> ":"  ")+"Até logo.":lines[page].Substring(0,Mathf.Min(lines[page].Length,(int)reveal));
 GUI.Label(new Rect(rect.x+16,rect.y+42,w-32,h-70),body,style);
 GUI.Label(new Rect(rect.x+16,rect.y+h-26,w-32,24),choosing?"Setas - Escolher | E - Confirmar":"E - Continuar | ESC - Sair");
 }
}
}
