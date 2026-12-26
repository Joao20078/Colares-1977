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
  static IEnumerator Story164(Menu16 menu){
   Assert(Application.productName=="ControlsQA159","Somente dados isolados");
   Time.captureDeltaTime=1f/30;
   Campaign163.TestRoot=Path.GetFullPath("QA/SlotTests/"+Guid.NewGuid().ToString("N"));
   Campaign163.Scan();
   Lex.Select(0,true);
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 31;
   Frame("menu");yield return 7;
   yield return K.Enter;yield return K.Enter;
   for(int i=0;i<70&&!film.Playing;i++)yield return 1;
   Assert(film.Playing&&film.ActiveSequence==0,"Chegada");
   yield return K.Escape;yield return 22;
   eye=InteractionFocus120.View();
   Assert(eye,"Câmera após a chegada");
   bool radio=!Arg("-houses164");
   Atlas162.Check();
   Assert(Read<Material>(menu,"nightPrint")&&Read<Material>(menu,"nightPrint").shader.isSupported,"Material do título");
   for(int i=1;i<=8;i++){
    if(i==5&&radio){
     // Approach the fisherman, then use the keyboard for the full exchange.
     visitor.enabled=false;
     var actor=Object.FindObjectsByType<VillageResident10>().First(r=>Objectives1201.ResidentIndex(r.residentName)==0);
     actor.speed=0;var place=actor.transform.position;
     Position(place+sides[0].normalized*1.54f,place+Vector3.up*1.36f);
     yield return 5;
     Assert(InteractionFocus120.Target()==actor,"Foco na rede");
     yield return K.E;yield return K.E;
     yield return K.E;yield return K.E;yield return K.E;yield return K.E;
     var dialogue=Object.FindAnyObjectByType<VillageDialogue10>();
     Assert(Read<bool>(dialogue,"choosing")&&Read<int>(dialogue,"choice")==Read<int>(dialogue,"proofIndex"),"Nova pergunta");
     Frame("pergunta");yield return 5;
     yield return K.E;
     Assert(Campaign163.GetInt("Colares.Proofs164")==0,"Não anotar antes de ouvir");
     Frame("bento");yield return 4;
     yield return K.E;yield return K.Escape;
     Assert(Campaign163.GetInt("Colares.Proofs164")==1&&!VillageDialogue10.Speaking,"Correção e saída");
     Position(new Vector3(0,.12f,-75),new Vector3(0,1.6f,-66));
     visitor.GetComponent<CharacterController>().enabled=true;visitor.enabled=true;
     yield return 21;
     if(Arg("-tide164"))Campaign163.SetInt("Colares.Mare160",63);
     Debug.Log("RC164 entrevista e correção OK");
    }
    int[] sequence={0,7,6,1,4,2,5,9,15,8,11,10,3,12,14,13};
    Assert(inv.Register(sequence[i*2-2])&&inv.Register(sequence[i*2-1]),"Pistas "+i);
    yield return 5;yield return K.Enter;
    for(int f=0;f<190&&!film.Playing;f++)yield return 1;
    Assert(film.Playing&&film.ActiveSequence==i,"Sequência "+i);
    if(i==8){
     Time.captureDeltaTime=1f/15;
     float duration=Read<float>(film,"duration");
     for(int f=0;f<120&&!Read<bool>(film,"editingCopy");f++)yield return 1;
     Assert(Read<bool>(film,"editingCopy")&&film.Playing,"Escolha na máquina");
     Frame("escolha");yield return 5;
     Assert(Campaign163.Slot(0).nextFilm==8,"Adiar checkpoint durante escolha");
     if(radio)yield return K.DownArrow;
     yield return radio?K.E:K.Enter;
     Assert(!Read<bool>(film,"editingCopy")&&Read<int>(film,"lead")== (radio?1:0),"Confirmar abertura");
     if(Arg("-tide164")){
      Time.captureDeltaTime=1f/30;
      Controls159.Accessibility(1.4f,true);
      for(int lang=0;lang<10;lang++){
       Lex.Select(lang);yield return 3;Frame("prova-"+Lex.Codes[lang]);yield return 3;
      }
      Controls159.Accessibility(1,false);Lex.Select(0);
      Time.captureDeltaTime=1f/15;
     }
     foreach(var shot in new[]{(radio?"radio":"casas",.29f),("rio",.42f),("resposta",.658f),("fim",.817f)}){
      for(int f=0;f<180&&film.Playing&&Read<float>(film,"elapsed")<shot.Item2*duration;f++)yield return 1;
      Assert(film.Playing,"Duração do epílogo");Frame(shot.Item1);yield return 3;
     }
     for(int f=0;f<1500&&film.Playing;f++)yield return 1;
    }else yield return K.Escape;
    yield return 17;
   }
   Assert(!film.Playing&&visitor.enabled&&Campaign163.Slot(0).nextFilm==9,"Controle e checkpoint final");
   int edition=radio?(Arg("-tide164")?6:4):1;
   Assert(Campaign163.GetInt("Colares.Edition164")==edition,"Matéria gravada");
   yield return K.Tab;yield return 10;
   var notebook=Object.FindAnyObjectByType<Notebook107>();
   Assert(Notebook107.IsOpen&&Read<int>(notebook,"selected")==8,"Abrir matéria");
   Frame(radio?"relato":"relato-casas");yield return 6;
   if(Arg("-tide164")){
    Controls159.Accessibility(1.4f,true);yield return 7;
    float excess=Read<float>(notebook,"copyOverflow");
    if(excess>0){
     yield return K.DownArrow;
     Assert(Read<int>(notebook,"selected")==8&&Read<Vector2>(notebook,"scroll").y>0,"Rolar sem fechar matéria");
     for(int n=0;n<10&&Read<Vector2>(notebook,"scroll").y+.5f<excess;n++)yield return K.DownArrow;
     Assert(Read<Vector2>(notebook,"scroll").y+.5f>=excess,"Alcançar rodapé");
     Frame("rolagem");yield return 4;
     yield return K.DownArrow;
     Assert(Read<int>(notebook,"selected")==-1,"Selecionar capítulo após leitura");
    }
    Debug.Log("RC164 rolagem a 140% excedente="+excess);
    Controls159.Accessibility(1,false);
   }
   yield return K.RightArrow;yield return K.RightArrow;
   Assert(Read<int>(notebook,"tab")==2,"Conservar documentos");
   yield return K.Escape;yield return 5;
   Campaign163.Scan();
   Assert(Campaign163.Slot(0).journal.Any(e=>e.key=="Colares.Edition164"&&e.value==edition),"Edição no JSON");
   menu.SendMessage("Pause");menu.SendMessage("Load");
   yield return 17;
   Assert(!film.Playing&&Campaign163.GetInt("Colares.Edition164")==edition,"Restauração editorial");
   Assert(visitor.enabled&&eye.enabled&&Time.timeScale>0,"Retomar controle");
   if(radio)Assert(Campaign163.GetInt("Colares.LastProof164")==1,"Preservar última correção");
   Debug.Log("RC164 percurso da redação OK edição="+edition);
   if(!radio){
    // Isolate all optional second readings from the no-interview ending.
    Campaign163.Open(2,true);
    inv.RestoreMask(0x0fff);
    visitor.enabled=false;
    var manager=Object.FindAnyObjectByType<VillageDialogue10>();
    var cast=Object.FindObjectsByType<VillageResident10>();
    var report=typeof(Narrative121).GetMethod("Account",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
    Assert(Campaign163.GetInt("Colares.Edition164")==0,"Edição separada por campanha");
    for(int id=0;id<8;id++){
     var person=cast.First(a=>Objectives1201.ResidentIndex(a.residentName)==id);
     var p=person.transform.position;
     Position(p+sides[id].normalized*1.45f,p+Vector3.up*1.4f);
     Objectives1201.Record(person.residentName);
     manager.SendMessage("Open",person);
     yield return 2;yield return K.E;
     Assert(Read<int>(manager,"proofIndex")>=3&&Read<int>(manager,"choice")==Read<int>(manager,"proofIndex"),"Retorno "+id);
     yield return K.E;
     Assert(Lex.Show(Read<string[]>(manager,"lines")[0])==Lex.T("Copy."+id),"Correção individual "+id);
     if(id==3||id==5){Frame("retorno-"+id);yield return 3;}
     yield return K.Enter;yield return K.Escape;
     Assert(Lex.Show((string)report.Invoke(null,null))==Lex.T("Press.fact"+id),"Revisão no texto "+id);
    }
    Assert(Campaign163.GetInt("Colares.Proofs164")==255,"Oito correções");
    Debug.Log("RC164 oito correções independentes e texto sem nomes OK");
   }
  }
  // Work on disposable copies only. Never remove a file from a round-trip fixture.
  static IEnumerator Erase185(Menu16 menu,string session,bool reopen){
   Assert(ControlsSession&&Arg("-release185"),"Teste de exclusão isolado");
   var root=Path.GetFullPath("QA/SlotTests");
   var prior=Path.Combine(root,Guid.ParseExact(File.ReadAllText(Path.Combine(root,"round185.txt")),"N").ToString("N"));
   Assert(session!=prior&&Path.GetDirectoryName(session)==root,"Diretório independente");
   Campaign163.TestRoot=session;
   string Target(int i)=>Campaign163.FileFor(i);
   if(!reopen){
    foreach(var name in Directory.GetFiles(prior,"campaign-*.json*"))
     File.Copy(name,Path.Combine(session,Path.GetFileName(name)));
    File.Copy(Target(0),Target(0)+".tmp");
    File.Copy(Target(0)+".preview",Target(0)+".preview.tmp");
   }
   PlayerPrefs.SetInt("Colares.Progress",2);
   Campaign163.Scan();
   var others=Directory.GetFiles(prior,"campaign-*.json*").Where(p=>!Path.GetFileName(p).StartsWith("campaign-1.")).ToArray();
   bool SameOthers()=>others.Length>=4&&others.All(p=>File.ReadAllBytes(p).SequenceEqual(File.ReadAllBytes(Path.Combine(session,Path.GetFileName(p)))));
   bool Empty()=>Campaign163.Slot(0)==null&&!Campaign163.Migrated&&File.Exists(Target(0)+".empty")&&
    Directory.GetFiles(session,"campaign-1.json*").Length==1;
   bool Asked()=>Read<int>(menu,"confirmation")==185&&Read<int>(menu,"selection")==1;
   if(reopen){
    Assert(Empty()&&SameOthers()&&Campaign163.Latest>0,"Persistência da exclusão");
    Debug.Log("RC185 exclusão persistiu em outro processo, sem retorno pelo legado ou backup");
    yield break;
   }
   Assert(Campaign163.Slot(0).completed&&SameOthers(),"Cópias dos slots");
   var original=File.ReadAllBytes(Target(0));
   yield return K.DownArrow;yield return K.Enter;yield return 10;
   typeof(Menu16).GetField("selection",Hidden).SetValue(menu,0);
   yield return 3;Frame("excluir");yield return 5;
   for(int lang=0;lang<10;lang++){
    Lex.Select(lang);Controls159.Accessibility(1.4f,false);yield return 3;
    InspectType(menu,"lista-"+Lex.Codes[lang]);
    var counts=Read<Canvas>(menu,"screen").GetComponentsInChildren<UnityEngine.UI.Text>()
     .Where(o=>o.enabled&&o.text.EndsWith("/16")).ToArray();
    Assert(counts.Length==3&&counts.All(o=>o.cachedTextGenerator.lineCount==1),"Contador na mesma linha "+Lex.Codes[lang]);
    if(lang==4){Frame("excluir-ampliado");yield return 5;}
   }
   Lex.Select(0);Controls159.Accessibility(1,false);yield return 4;
   var box=Read<System.Collections.Generic.List<(Rect,int,int)>>(menu,"targets").Single(x=>x.Item2==0&&x.Item3==8).Item1;
   var pos=box.center*Read<float>(menu,"unit");
   pos.y=Screen.height-pos.y;
   for(int tries=0;tries<3&&!Asked();tries++){
    mouse.MakeCurrent();
    InputSystem.QueueStateEvent(mouse,new MouseState{position=pos});yield return 2;
    InputSystem.QueueStateEvent(mouse,new MouseState{position=pos}.WithButton(MouseButton.Left));yield return 2;
    InputSystem.QueueStateEvent(mouse,new MouseState{position=pos});yield return 3;
   }
   Assert(Asked(),"Clique abre confirmação em cancelar");
   Frame("confirmar-exclusao");yield return 5;
   for(int i=0;i<10;i++){
    Lex.Select(i);Controls159.Accessibility(1.4f,false);yield return 3;
    Assert(!Lex.T("Save.erase").StartsWith("Save.")&&!Lex.T("Save.eraseAsk").StartsWith("Save."),"Exclusão localizada");
    InspectType(menu,"excluir-"+Lex.Codes[i]);
   }
   Lex.Select(0);Controls159.Accessibility(1,false);
   yield return K.Enter;yield return 3;
   Assert(!Asked()&&original.SequenceEqual(File.ReadAllBytes(Target(0))),"Cancelar");
   yield return K.Delete;yield return 3;Assert(Asked(),"Atalho Delete");
   yield return K.Escape;yield return 3;
   Assert(!Asked()&&SameOthers()&&original.SequenceEqual(File.ReadAllBytes(Target(0))),"Esc");
   yield return K.RightArrow;yield return K.Enter;yield return 3;Assert(Asked(),"Navegação lateral");
   yield return K.LeftArrow;yield return K.Enter;yield return 6;
   Assert(Empty()&&SameOthers()&&Campaign163.Latest>0,"Exclusão seletiva");
   Frame("excluido");yield return 4;
   yield return K.Delete;yield return 3;Assert(!Asked(),"Espaço vazio");
   Campaign163.Scan();
   Assert(Empty()&&SameOthers(),"Revarrer sem reimportação");
   Campaign163.Open(1,false);
   menu.SendMessage("AskErase",1);
   Assert(!Asked()&&Campaign163.Active==1&&SameOthers(),"Bloquear slot ativo");
   Campaign163.Close();
   Debug.Log("RC185 exclusão pelo menu, mouse, Cancelar, Esc, Delete, setas, confirmação, miniaturas, legado, slot ativo, vazio e dois vizinhos intactos");
  }
  static IEnumerator Slots163(Menu16 menu,bool reopen){
   Assert(Application.productName=="ControlsQA159","Somente dados isolados");
   Time.captureDeltaTime=1f/30;
   string root=Path.GetFullPath("QA/SlotTests");
   Directory.CreateDirectory(root);
   string recent=Path.Combine(root,Arg("-release185")?"round185.txt":Arg("-stability184")?"round184.txt":"round.txt");
   if(Arg("-delete185"))recent=Path.Combine(root,"erase185.txt");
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
   int[] order={7,0,1,6,2,4,9,5,8,15,10,11,12,3,14,13};
   Lex.Select(0,true);
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 12;
   if(Arg("-delete185")){
    var check=Erase185(menu,session,reopen);
    while(check.MoveNext())yield return check.Current;
    yield break;
   }
   if(!reopen){
    if(Arg("-release185")){
     string old=Path.Combine(session,"Beta"),now=Path.Combine(session,"Current");
     string Resolve()=>(string)typeof(Campaign163).GetMethod("ResolveProfile",System.Reflection.BindingFlags.NonPublic|
       System.Reflection.BindingFlags.Static).Invoke(null,new object[]{now,old});
     Assert(Resolve()==now,"Novo perfil 185");
     Directory.CreateDirectory(Path.Combine(old,"Campaigns"));
     File.WriteAllText(Path.Combine(old,"Campaigns","campaign-3.json.bak"),"{}");
     Assert(Resolve()==old,"Preservar backup legado isolado");
     Directory.CreateDirectory(Path.Combine(now,"Campaigns"));
     File.WriteAllText(Path.Combine(now,"Campaigns","campaign-1.json"),"{}");
     Assert(Resolve()==now,"Não misturar duas campanhas");
     Debug.Log("RC185 diretórios de teste, novo, legado com backup e prioridade do perfil atual OK");
    }
    if(Arg("-stability184")&&File.Exists(Path.Combine(root,"reference184.json"))){
     Campaign163.TestRoot=Path.Combine(session,"indented");
     Directory.CreateDirectory(Campaign163.Root);
     File.Copy(Path.Combine(root,"reference184.json"),file(0));
     Campaign163.Scan();
     var old=Campaign163.Slot(0);
     Assert(old!=null&&!Campaign163.Recovered(0)&&old.objects.Length>0,"Leitura direta de JSON anterior");
     Debug.Log($"RC184 JSON anterior objetos={old.objects.Length} capítulo={old.chapter}");
    }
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
    Assert(!Read<Light>(visitor,"torch").enabled,"Início sem lanterna");
    yield return K.F;yield return 5;
    Assert(Read<Light>(visitor,"torch").enabled,"Lanterna acesa");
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
    if(Arg("-stability184")){
     var display=Object.FindAnyObjectByType<RetroDisplay36>();
     display.SetFilter(2);yield return 5;
     var camera=InteractionFocus120.View();
     Assert(camera&&!camera.targetTexture,"Modo nativo sem textura intermediária");
     var previous=Campaign163.Slot(0);
     Campaign163.Request();
     for(int tick=0;tick<140&&Campaign163.Pending;tick++)yield return 1;
     var latest=Campaign163.Slot(0);
     Assert(latest!=previous&&!Campaign163.Pending,"Checkpoint em modo nativo");
     var filename=file(0)+".preview";
     bool matches=false;
     for(int tick=0;tick<100&&!matches;tick++){
      yield return 1;
      if(!File.Exists(filename))continue;
      using var reader=new BinaryReader(File.Open(filename,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete));
      if(reader.ReadString()!=latest.id+"|"+latest.utc)continue;
      var tex=new Texture2D(2,2);
      matches=tex.LoadImage(reader.ReadBytes(524288))&&tex.width==288&&tex.height==162&&
       tex.GetPixels32().Select(pixel=>pixel.g).Distinct().Count()>8;
      Object.Destroy(tex);
     }
     Assert(matches,"Miniatura nativa do checkpoint mais recente");
     Debug.Log("RC184 miniatura nativa 288x162 e carimbo do slot OK");
     display.SetFilter(0);yield return 4;
    }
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
      yield return 6;
      Assert(!film.Playing,"Nenhum corte por contagem "+i);
      yield return K.Enter;
      for(int f=0;f<220&&!film.Playing;f++)yield return 1;
      Assert(film.Playing&&film.ActiveSequence==i&&!Ready(),"Cena "+i);
      yield return K.Escape;
     }
     for(int f=0;f<80&&Campaign163.Pending;f++)yield return 1;
     var data=Campaign163.Slot(0);
     Assert(!Campaign163.Pending&&data.nextFilm==i+1&&data.chapter==Math.Min(8,i+1)&&
      Campaign163.EvidenceMask(data)==mask&&data.completed==(i==8),"Checkpoint "+i);
     Assert((Campaign163.GetInt("Colares.Edition164")!=0)==(i==8),"Edição somente após o final");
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
    Debug.Log($"RC11 menu slot={Campaign163.Active} film={film.Playing} recovered={Campaign163.Recovered(2)} pending={Campaign163.Pending}");
    for(int wait=0;wait<180&&Campaign163.Recovered(2)&&Campaign163.Pending;wait++)yield return 1;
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
     Assert((Campaign163.GetInt("Colares.Edition164")!=0)==(i==8),"Restaurar edição "+i);
     Assert(d.inventory.Length==3&&Math.Abs(d.seconds-Campaign163.Seconds)<3,"Equipamento e tempo");
     // The campaign follows the director. Suggestion tracks unfinished pairs
     // and can legitimately disagree with the active destination after a detour.
     int lead=inv.Destination();
     Assert(lead<0?d.completed&&d.objective=="article.delivered":
      !d.completed&&!inv.Has(lead)&&Campaign163.Evidence[lead]==d.objective,"Objetivo da próxima pista "+i);
     if(Arg("-stability184"))Debug.Log($"RC184 destino {i} salvo={d.objective} ativo={lead} par={inv.Suggestion()}");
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
    Campaign163.TestRoot=Path.Combine(session,"interrupt-"+Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(Campaign163.Root);
    File.Copy(proof(3),file(0));File.Copy(proof(4),file(0)+".tmp");
    Campaign163.Scan();
    Assert(Campaign163.Recovered(0)&&File.ReadAllText(file(0))==File.ReadAllText(proof(4))&&
     File.ReadAllText(file(0)+".bak")==File.ReadAllText(proof(3)),"Promover gravação interrompida");
    File.WriteAllText(file(0)+".tmp","{");
    Campaign163.Scan();
    Assert(Campaign163.Slot(0).nextFilm==5&&!Campaign163.Recovered(0),"Ignorar escrita parcial");
    File.Copy(proof(1),file(0)+".tmp",true);
    Campaign163.Scan();
    Assert(Campaign163.Slot(0).nextFilm==5,"Não regredir");
    File.WriteAllText(file(0),"{");
    Campaign163.Scan();
    Assert(Campaign163.Recovered(0)&&Campaign163.Slot(0).nextFilm==4,"Recuperar cópia");
    Debug.Log("RC11 recuperação após interrupção OK");
    Debug.Log("RC163 reabertura concluída, oito capítulos, final, terreno, colisão e integridade OK");
   }
  }
 }
}
