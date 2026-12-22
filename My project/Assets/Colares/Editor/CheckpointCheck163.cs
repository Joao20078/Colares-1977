using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using K=UnityEngine.InputSystem.Key;
using Object=UnityEngine.Object;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static IEnumerator Slots163(Menu16 menu,bool reopen){
   Assert(Application.productName=="ControlsQA159","Somente dados isolados");
   Time.captureDeltaTime=1f/30;
   string root=Path.GetFullPath("QA/SlotTests");
   Directory.CreateDirectory(root);
   string recent=Path.Combine(root,"round.txt");
   var round=reopen?Guid.ParseExact(File.ReadAllText(recent),"N"):Guid.NewGuid();
   if(!reopen)File.WriteAllText(recent,round.ToString("N"));
   string session=Path.Combine(root,round.ToString("N"));
   Directory.CreateDirectory(session);
   Debug.Log($"RC163 processo {System.Diagnostics.Process.GetCurrentProcess().Id}, rodada {round:N}, reabertura={reopen}");
   string file(int i)=>Campaign163.FileFor(i);
   string proof(int i)=>Path.Combine(session,"chapter-"+i+".json");
   void Set(string key,int value)=>typeof(Menu16).GetField(key,Hidden).SetValue(menu,value);
   void Open(int id){
    Set("chosen",id);menu.SendMessage("Load");
    Assert(Campaign163.Active==id,"Carregar slot "+id);
   }
   bool Ready()=>(bool)typeof(Menu16).GetMethod("Safe",Hidden).Invoke(menu,null);
   int Bits()=>Enumerable.Range(0,16).Aggregate(0,(bits,i)=>bits|(inv.Has(i)?1<<i:0));
   int mask=0;
   int[] order={7,0,6,1,9,2,4,5,15,8,10,3,12,11,14,13};
   Lex.Select(0,true);
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 12;
   if(!reopen){
    Campaign163.TestRoot=Path.Combine(session,"legacy");
    PlayerPrefs.SetInt("Colares.Progress",2);
    PlayerPrefs.SetInt("Colares.Expansion19",1);
    PlayerPrefs.SetInt("Colares.Documents150",0x8081);
    PlayerPrefs.SetInt("Colares.Interviews1201",5);
    PlayerPrefs.SetInt("Colares.Archive68",9);
    Campaign163.Scan();
    Assert(Campaign163.Migrated&&Campaign163.EvidenceMask(Campaign163.Slot(0))==0x8081,"Máscara de legado");
    yield return K.DownArrow;yield return K.Enter;yield return 10;
    Frame("legacy");yield return 5;
    Open(0);yield return 38;
    Assert(Bits()==0x8081&&!film.Playing&&File.Exists(file(0))&&PlayerPrefs.GetInt("Colares.Documents150")==0x8081,"Migrar sem reabrir a introdução");
    Assert(Campaign163.GetInt("Colares.Archive68")==9&&Campaign163.GetInt("Colares.Interviews1201")==5,"Arquivo e entrevistas");
    PlayerPrefs.DeleteKey("Colares.Documents150");
    Campaign163.TestRoot=Path.Combine(session,"older");
    Campaign163.Scan();
    Assert(Campaign163.EvidenceMask(Campaign163.Slot(0))==259,"Migrar contadores");
    foreach(string key in new[]{"Progress","Expansion19","Interviews1201","Archive68"})PlayerPrefs.DeleteKey("Colares."+key);
    Debug.Log("RC163 legado OK máscaras e contadores");
    yield return K.Escape;yield return 5;
    menu.SendMessage("Pause");Set("page",1);Set("selection",0);
    Campaign163.TestRoot=session;Campaign163.Scan();
    yield return K.Enter;yield return 12;
    Assert(Read<int>(menu,"page")==7,"Escolha de partida");
    Frame("new");yield return 5;
    yield return K.Enter;
    Assert(!Ready()&&Read<int>(menu,"pending")!=0,"Bloqueio no carregamento");
    for(int i=0;i<140&&!film.Playing;i++)yield return 1;
    Assert(film.Playing&&!Ready()&&!File.Exists(file(0)),"Bloqueio na abertura");
    yield return K.Escape;yield return 21;
    Assert(!Campaign163.Pending&&File.Exists(file(0))&&Campaign163.Slot(0).nextFilm==1,"Checkpoint da chegada");
    Assert(Read<float>(menu,"toastUntil")>Time.unscaledTime,"Indicador automático");
    Frame("auto");yield return 5;
    KeyPress(K.W);yield return 15;KeyPress();yield return 38;
    yield return K.F;yield return 5;
    var torch=Read<Light>(visitor,"torch");Assert(!torch.enabled,"Lanterna apagada");
    Campaign163.SetInt("Colares.Dialogue1212.Seu Bento",1);Objectives1201.Record("Seu Bento");
    Campaign163.SetInt("Colares.Archive68",513);Campaign163.SetInt("Colares.StoryEvents1211",3);
    Campaign163.SetInt("Colares.Luzes151",3);Campaign163.SetInt("Colares.Ilha156",9);
    yield return 21;
    Assert(Campaign163.Slot(0).journal.Any(e=>e.key=="Colares.Interviews1201"&&e.value==1),"Entrevista");
    yield return K.P;yield return 6;
    InputSystem.QueueStateEvent(mouse,new MouseState().WithButton(MouseButton.Left));yield return 3;
    InputSystem.QueueStateEvent(mouse,new MouseState());yield return 12;
    yield return K.Escape;yield return 20;
    Assert(Campaign163.Slot(0).photos.Length==1&&Campaign163.Photos().Any(),"Foto persistente");
    var drawer=Object.FindObjectsByType<InteractiveProp17>().First(v=>v.kind==InteractiveProp17.Kind.Drawer);
    drawer.Toggle();
    var radio=Object.FindAnyObjectByType<RadioBroadcast29>();
    if(!radio.Powered)radio.Toggle();
    radio.Next();yield return 25;
    yield return K.Escape;yield return 9;
    yield return K.DownArrow;yield return K.DownArrow;yield return K.Enter;yield return 10;
    Assert(Read<int>(menu,"page")==7,"Salvar no menu de pausa");
    Frame("manual");yield return 5;
    yield return K.Enter;yield return 12;
    Assert(Read<int>(menu,"confirmation")==3,"Confirmação");
    Frame("replace");yield return 4;
    yield return K.LeftArrow;yield return K.Enter;yield return 10;
    Assert(Read<int>(menu,"page")==2&&Read<float>(menu,"saveUntil")>Time.unscaledTime,"Gravação manual");
    yield return K.Escape;yield return 8;
    for(int i=0;i<=8;i++){
     if(i>0){
      for(int j=i*2-2;j<i*2;j++){Assert(inv.Register(order[j]),"Pista "+j);mask|=1<<order[j];}
      for(int f=0;f<90&&!film.Playing;f++)yield return 1;
      Assert(film.Playing&&film.ActiveSequence==i&&!Ready(),"Cena "+i);
      yield return K.Escape;
     }
     for(int f=0;f<80&&Campaign163.Pending;f++)yield return 1;
     var data=Campaign163.Slot(0);
     Assert(!Campaign163.Pending&&data.nextFilm==i+1&&data.chapter==Math.Min(8,i+1)&&
      Campaign163.EvidenceMask(data)==mask&&data.completed==(i==8),"Checkpoint "+i);
     File.Copy(file(0),proof(i));
     Assert(data.objects.Select(o=>o.id).Distinct().Count()==data.objects.Length,"IDs de objetos em duplicidade");
     Assert(data.inventory.Length==3&&data.objects.Any(o=>o.id.StartsWith("radio.")&&o.state>0),"Rádio e equipamento");
     Debug.Log($"RC163 gravação {i+1} máscara={mask:X4} cursor={data.nextFilm} objetos={data.objects.Length}");
    }
    Assert(Directory.GetFiles(session,"*.tmp").Length==0,"Temporários");
    for(int i=1;i<3;i++){
     Set("chosen",i);menu.SendMessage("NewGame");yield return 12;
     Assert(film.Playing&&inv.Total==0&&!Campaign163.Photos().Any()&&Campaign163.GetInt("Colares.Interviews1201")==0,"Isolamento "+i);
     yield return K.Escape;yield return 24;
     Assert(inv.Register(i),"Outra pista");yield return 27;
     Assert(Campaign163.Slot(i).evidence.Length==1&&Campaign163.Slot(i).photos.Length==0,"Outro slot "+i);
    }
    Assert(Campaign163.Slot(0).completed&&Campaign163.Slot(1).evidence[0]!=Campaign163.Slot(2).evidence[0],"Três slots");
    yield return K.Escape;yield return K.DownArrow;yield return K.Enter;yield return 12;
    Frame("slots");yield return 5;
    for(int i=0;i<10;i++){Lex.Select(i);yield return 4;InspectType(menu,"save-"+i);Frame("slot-"+Lex.Codes[i]);yield return 4;}
    Lex.Select(0,true);
    File.WriteAllText(file(2),"{partial");
    Debug.Log("RC163 encerramento com três slots independentes, principal 3 truncado");
   }else{
    Campaign163.TestRoot=session;Campaign163.Scan();
    Assert(Campaign163.Recovered(2)&&Campaign163.Slot(0).completed&&Campaign163.Slot(1).evidence.Length==1,"Recuperar cópia após reabrir");
    yield return K.DownArrow;yield return K.Enter;yield return 14;
    Frame("recovery");yield return 5;
    Set("selection",2);yield return K.Enter;yield return 58;
    Assert(Campaign163.Active==2&&!film.Playing&&!Campaign163.Recovered(2),"Recuperação no menu");
    Frame("restored");yield return 5;
    for(int i=0;i<=8;i++){
     if(i>0)for(int j=i*2-2;j<i*2;j++)mask|=1<<order[j];
     Campaign163.TestRoot=Path.Combine(session,"read-"+i);
     Directory.CreateDirectory(Campaign163.Root);
     File.Copy(proof(i),file(0),true);Campaign163.Scan();
     Assert(Campaign163.Slot(0)!=null,"Leitura "+i);
     var d=Campaign163.Slot(0);
     Open(0);yield return 14;
     Assert(!film.Playing&&Read<int>(film,"next")==i+1&&Bits()==mask,"Sem cena repetida "+i);
     Assert((visitor.transform.position-d.position).magnitude<.4f&&!Read<Light>(visitor,"torch").enabled,"Posição e lanterna "+i);
     Assert(Campaign163.GetInt("Colares.Archive68")==513&&Campaign163.Photos().Count()==1&&
       Campaign163.GetInt("Colares.Interviews1201")==1&&Campaign163.GetInt("Colares.Luzes151")==3&&
       Campaign163.GetInt("Colares.StoryEvents1211")==3,"Dados "+i);
     Assert(Object.FindObjectsByType<InteractiveProp17>().Any(v=>v.kind==InteractiveProp17.Kind.Drawer&&v.IsOpen),"Gaveta "+i);
     Assert(Object.FindObjectsByType<RadioBroadcast29>().Any(r=>r.Powered),"Rádio ligado");
     Assert(Campaign163.GetInt("Colares.Dialogue1212.Seu Bento")==1&&Campaign163.GetInt("Colares.Ilha156")==9,"Relato e anomalias");
     Assert(d.inventory.Length==3&&Math.Abs(d.seconds-Campaign163.Seconds)<3,"Equipamento e tempo");
     Assert(inv.Suggestion()<0?d.completed:Campaign163.Evidence[inv.Suggestion()]==d.objective,"Objetivo da próxima pista");
     Debug.Log($"RC163 leitura {i+1} máscara={Bits():X4} posição={visitor.transform.position} cena seguinte={i+1}");
     if(i==0||i==4||i==7||i==8){yield return K.Tab;yield return 9;Frame("chapter-"+(i+1));yield return 5;yield return K.Escape;yield return 4;}
    }
    var test=Campaign163.Slot(0);
    test.position=new Vector3(0,-80,-60);Open(0);yield return 8;
    Assert(visitor.transform.position.y>=0&&visitor.GetComponent<CharacterController>().isGrounded,"Recuperar subterrâneo");
    var obstacle=GameObject.Find("Venda da chegada");
    test.position=obstacle.transform.position+Vector3.up*.12f;Open(0);yield return 8;
    Assert(Vector3.Distance(test.position,visitor.transform.position)>1.35f,"Recuperar dentro de colisão");
    var content=File.ReadAllText(file(0));
    File.Copy(file(0),file(0)+".bak",true);
    string edited=content.Replace("arrival.letter","arrival.edited");
    Assert(content!=edited,"Adulteração");
    File.WriteAllText(file(0),edited);
    File.WriteAllText(file(1),"{}");File.WriteAllText(file(1)+".bak","{}");
    File.WriteAllText(file(2),"{\"version\":999}");
    Campaign163.Scan();
    Assert(Campaign163.Recovered(0)&&Campaign163.Slot(0).completed,"Substituição de conteúdo");
    Assert(Campaign163.Damaged(1)&&Campaign163.Slot(1)==null&&Campaign163.Protected(2),"Bloquear dados ilegíveis e versões futuras");
    Debug.Log("RC163 reabertura concluída, oito capítulos, final, terreno, colisão e integridade OK");
   }
  }
 }
}
