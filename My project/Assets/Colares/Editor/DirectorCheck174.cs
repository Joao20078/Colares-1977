using System.Collections;
using UnityEngine;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  // Real input for the optional interview. Check the return to the normal
  // question list as well as the separately persisted choice.
  static IEnumerator Reply174(int choice){
   var talk=Object.FindAnyObjectByType<VillageDialogue10>();
   yield return 52;
   yield return K.E;yield return 7;
   Assert(Read<bool>(talk,"askingHull"),"Pergunta do barqueiro");
   if(choice==2){yield return K.DownArrow;yield return 4;}
   Frame("pergunta");yield return 5;yield return K.E;
   if(Arg("-living175")){
    var voice=System.Array.Find(Object.FindObjectsByType<AudioSource>(),x=>x.name=="Respiração");
    float peak=0;float[] data=new float[512];string heard="";
    for(int f=0;f<24;f++){
     if(voice&&voice.isPlaying&&voice.clip&&(voice.clip.name=="Assent"||voice.clip.name=="Hesitation")){
      heard=voice.clip.name;voice.GetOutputData(data,0);
      foreach(float sample in data)peak=Mathf.Max(peak,Mathf.Abs(sample));
     }
     yield return 1;
    }
    Debug.Log($"RC175 resposta de Bento {heard} pico={peak:F6}");
   }else yield return 24;
   int picked=Campaign163.GetInt("Colares.Hull174");
   Debug.Log($"RC174 resposta Bento={picked} jogador={visitor.enabled} hora={Time.time:F2}");
   Assert(picked==choice&&!Read<bool>(talk,"choosing"),"Opção de resposta");
   Frame("lembranca");yield return 52;yield return K.E;yield return 6;
   Assert(Read<bool>(talk,"choosing")&&!Read<bool>(talk,"askingHull"),"Voltar aos assuntos");
  }
  static IEnumerator SecondBank174(){
   var actor=System.Array.Find(Object.FindObjectsByType<VillageResident10>(),x=>x.residentName=="Dona Celina");
   var talk=Object.FindAnyObjectByType<VillageDialogue10>();
   var motor=visitor.GetComponent<CharacterController>();
   Assert(actor,"Encontrar Dona Celina");
   for(int turn=0;turn<24;turn++){
    var at=actor.transform.position;
    var side=Quaternion.Euler(0,30*turn,0)*actor.transform.forward;
    Position(at+side*(turn<12?1.83f:1.31f)+Vector3.up*.08f,at+Vector3.up*1.34f);
    motor.enabled=true;Physics.SyncTransforms();yield return 5;
    if(InteractionFocus120.Target()==actor)break;
   }
   Assert(InteractionFocus120.Target()==actor,"Foco em Dona Celina");
   yield return K.E;yield return 7;
   Assert(VillageDialogue10.Speaking==actor,"Conversa com Celina");yield return 52;
   yield return K.E;yield return 7;
   int bank=Read<int>(talk,"bankIndex");
   Assert(bank>=3,"Assunto adicional");
   for(int i=0;i<14&&Read<int>(talk,"choice")!=bank;i++){yield return K.DownArrow;yield return 3;}
   Assert(Read<int>(talk,"choice")==bank,"Selecionar contraponto");
   Frame("assuntos");yield return 5;yield return K.E;yield return 24;
   Debug.Log($"RC174 testemunha {actor.residentName} assunto={bank} registrado={Campaign163.GetInt("Colares.Bank174")}");
   Assert(Campaign163.GetInt("Colares.Bank174")==1,"Contraponto no diário");
   Frame("celina");yield return 5;yield return K.Escape;yield return 9;
   Assert(!VillageDialogue10.Speaking&&motor.enabled&&visitor.enabled,"Retomar movimento após o contraponto");
  }
  static IEnumerator West174(){
   var story=Object.FindAnyObjectByType<StoryEvents1211>();
   var motor=visitor.GetComponent<CharacterController>();
   Position(new(-14.8f,.12f,102.55f),new(-26,1.48f,101.12f));
   motor.enabled=true;Physics.SyncTransforms();yield return 12;
   for(int i=0;i<170&&Read<string>(story,"prompt")==null;i++)yield return 2;
   Debug.Log($"RC174 oeste posição={visitor.transform.position} convite={Read<string>(story,"prompt")}");
   Frame("oeste");yield return 5;yield return K.T;yield return 4;
   Assert(Read<int>(story,"task")==8,"Escutar na bifurcação oeste");
   var before=visitor.transform.position;
   KeyPress(K.W);yield return 23;KeyPress();yield return 5;
   float delta=Vector3.Distance(before,visitor.transform.position);
   Assert(delta>.45f&&Read<float>(story,"stepAge")<.54f,"Movimento quebra o silêncio");
   yield return 53;Frame("mata");yield return 7;
   Debug.Log($"RC174 escuta avançou={delta:F2}m luz={Read<float>(story,"focus"):F2} silêncio={Read<float>(story,"quiet"):F2} chão={motor.isGrounded}");
   Assert(Read<float>(story,"focus")>.75f&&motor.isGrounded,"Estar no caminho e observar o sinal");
   yield return 63;Frame("passo-extra");yield return 6;
   Assert(Campaign163.GetInt("Colares.West174")==1&&Read<int>(story,"task")==-1,"Anotação do ramal");
  }
 }
}
