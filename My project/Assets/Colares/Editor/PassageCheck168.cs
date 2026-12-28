using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using Object=UnityEngine.Object;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static Colares.Controls159;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static IEnumerator Survey168(){
   var motor=visitor.GetComponent<CharacterController>();visitor.enabled=false;motor.enabled=false;
   var paints=Object.FindObjectsByType<MeshRenderer>();
   if(Arg("-prior168")){
   var at=inv.Item(1).position;
   foreach(var part in paints.Where(r=>r.enabled&&r.bounds.SqrDistance(at)<2.2f&&r.bounds.size.y>.28f)){
    var t=part.transform;
    Debug.Log($"RC168 barracão {t.parent?.name}/{part.name} malha={t.GetComponent<MeshFilter>()?.sharedMesh?.name} centro={part.bounds.center} tam={part.bounds.size}");
   }
   foreach(var chunk in paints.Where(p=>p.enabled&&p.gameObject.layer==0).GroupBy(p=>p.transform.root.name+"/"+p.name).OrderByDescending(c=>c.Count()).Take(17))
    Debug.Log($"RC168 densidade {chunk.Key} n={chunk.Count()} tamanho={chunk.First().bounds.size}");
   foreach(var disk in paints.Where(r=>r.name.ToLowerInvariant().Contains("moon")||r.name.ToLowerInvariant().Contains("lua ")))
    Debug.Log($"RC168 céu {disk.name} centro={disk.bounds.center}");
   }
   int index=0;
   foreach(Vector3 p in Visits168()){
    Physics.Raycast(p+Vector3.up*3,Vector3.down,out var hit,6,~0,QueryTriggerInteraction.Ignore);
    Debug.Log($"RC168 visita {index} ponto={p} piso={hit.collider?.name} y={hit.point.y:F2} vizinhos="+string.Join("/",paints.Where(part=>part.enabled&&part.bounds.SqrDistance(p+Vector3.up*.95f)<1.9f&&part.bounds.size.y>.25f&&part.bounds.size.x<7).Take(9).Select(part=>part.name)));
    var dir=index==4?Vector3.right:index==0?Vector3.forward:index==1?Vector3.back:index==5?Vector3.left:Vector3.back;
    Position(p+dir*3.36f,p+Vector3.up*1.04f);
    yield return 10;Frame("local-"+index);yield return 4;
    if(index<4){
     Assert(InteractionFocus120.Target() is FieldArchive134,"Campo "+index);
     yield return K.E;yield return 7;
     Assert((Campaign163.GetInt("colares.fieldarchive134")&(1<<index))!=0&&FieldArchive134.IsOpen,"Observação "+index);
     Frame("nota-"+index);yield return 4;yield return K.Escape;yield return 14;
     Debug.Log("RC168 observação registrada "+index);
    }
    index++;
   }
   motor.enabled=true;visitor.enabled=true;
  }
  static Vector3[] Visits168()=>new Vector3[]{
   new(-48,0,-25),new(150,0,18),new(3.7f,0,145),new(-3.7f,0,174.7f),
   new(-6.05f,.1f,-66.75f),new(188,.12f,10.3f),new(72,.04f,-3.6f),new(3.75f,0,37),
   new(-47,0,-13.6f),new(231,.05f,35)
  };

  // Exhaustive hint coverage on a detached component. No scene object, save or
  // journal is mutated, and this probe never stands in for a played campaign.
  static bool DirectorRun=>Arg("-director174")&&!Arg("-before174");
  static readonly int[] route174={0,7,6,1,4,2,5,9,15,8,11,10,3,12,14,13};
  // Exercise the actual checkpoint validator on detached records. Neither
  // the journal nor the progress of the open campaign participates in them.
  static void CheckFieldRoutes13(){
   var method=typeof(Campaign163).GetMethod("ValidChapter",
    System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
   var valid=(Func<Campaign163.Record,bool>)method.CreateDelegate(typeof(Func<Campaign163.Record,bool>));
   int[] anchors={0,6,4,5,8,10,3,14},other={7,1,2,9,15,11,12,13};
   int accepted=0,rejected=0;
   for(int count=1;count<=8;count++){
    for(int path=0;path<(1<<count);path++){
     var field=new Campaign163.Entry{key="Colares.Field173",value=path&127};
     var voice=new Campaign163.Entry{key="Colares.FieldWitness173",value=(path>>1)&1};
     var privateReply=new Campaign163.Entry{key="Colares.OffRecord12",value=path>>7};
     var docs=anchors.Take(count).Concat(other.Take(count).Where((_,i)=>(path&(1<<i))==0))
      .Select(i=>Campaign163.Evidence[i]).ToArray();
     var data=new Campaign163.Record{nextFilm=count+1,chapter=Math.Min(count+1,8),completed=count==8,
      evidence=docs,journal=new[]{field,voice,privateReply,
       new Campaign163.Entry{key="Colares.Replies179",value=path>>7},
       new Campaign163.Entry{key="Colares.FieldRoute13",value=path}}};
     Assert(valid(data),"Rota mista "+count+"/"+path);
     accepted++;
     if(path==0)continue; // The legacy count-only format has different rules.
     void Reject(){
      Assert(!valid(data),"Conclusão sem fonte "+count+"/"+path);
      rejected++;
     }
     int missing=0;while((path&(1<<missing))==0)missing++;
     for(int j=0;j<docs.Length;j++){
      string saved=docs[j];docs[j]=Campaign163.Evidence[other[missing]];
      Reject();docs[j]=saved;
     }
     for(int i=0;i<7;i++)if((path&(1<<i))!=0){
      field.value^=1<<i;Reject();field.value^=1<<i;
     }
     if(voice.value!=0){voice.value=0;Reject();voice.value=1;}
     if(privateReply.value!=0){privateReply.value=2;Reject();}
    }
   }
   Debug.Log($"RC13 validação isolada de rotas válidas={accepted} incompletas recusadas={rejected}");
  }
  static void CheckRoutes168(){
   var lab=new GameObject("RC168 / combinações");
   lab.SetActive(false);
   try{
    var probe=lab.AddComponent<Investigation11>();
    probe.evidence=new Transform[16];
    var seen=typeof(Investigation11).GetField("found",Hidden);
    var last=typeof(Investigation11).GetProperty("Latest");
    int trials=0;
    for(int bits=0;bits<=65535;bits++){
     seen.SetValue(probe,bits);
     last.SetValue(probe,-1);
     int hint=probe.Suggestion();
     if(DirectorRun){
      int expected=-1;
      foreach(int item in route174)if((bits&(1<<item))==0){expected=item;break;}
      if(probe.Destination()!=expected)throw new InvalidDataException("Destino físico "+bits);
     }
     if(bits==65535?hint!=-1:hint<0||hint>=16||probe.Has(hint))throw new InvalidDataException("Orientação "+bits);
     for(int n=0;n<16;n++){
      int doc=probe.PairMember(n/2,n%2);
      int mate=probe.PairMember(n/2,1-n%2);
      if(!probe.Has(doc)||probe.Has(mate))continue;
      last.SetValue(probe,doc);trials++;
      if(probe.Suggestion()!=mate)throw new InvalidDataException("Dupla "+bits+"/"+doc);
     }
    }
    if(DirectorRun)Debug.Log("RC174 destinos físicos validados em todas as 65536 máscaras");
    Debug.Log($"RC168 65536 máscaras de acervo, {trials} escolhas recentes com par aberto");
   }finally{Object.DestroyImmediate(lab);}
  }
  static IEnumerator Walk168(){
   void Turn(Vector3 to){
    var t=visitor.transform;
    t.LookAt(new Vector3(to.x,t.position.y,to.z));
    eye.transform.LookAt(to);
    typeof(FoundationPlayer).GetField("pitch",Hidden).SetValue(visitor,Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x));
   }
   var door=Object.FindObjectsByType<HouseDoor91>().Where(d=>d.transform.Find("Door")).OrderBy(d=>(d.transform.position-inv.Item(0).position).sqrMagnitude).First();
   var center=door.transform.Find("Door").GetComponent<BoxCollider>().bounds.center;
   yield return K.F7;yield return 4;yield return K.M;yield return 6;
   Assert(Locations1213.IsOpen,"Mapa do primeiro endereço");
   Frame("mapa");yield return 4;yield return K.Escape;yield return 5;yield return K.F7;
   Turn(new(0,1.61f,center.z));yield return 2;
   KeyPress(K.W);
   for(int i=0;i<160&&visitor.transform.position.z<center.z-.36f;i++)yield return 0;
   KeyPress();yield return 12;
   Debug.Log("RC168 a pé / curva "+visitor.transform.position);
   Turn(center);yield return 3;
   KeyPress(K.W);
   for(int i=0;i<164&&visitor.transform.position.x>center.x+1.88f;i++)yield return 0;
   KeyPress();yield return 10;
   Turn(center);yield return 4;
   Debug.Log($"RC168 a pé / escada {visitor.transform.position} alvo {InteractionFocus120.Target()?.name}");
   Frame("batente");yield return 4;
   Assert(InteractionFocus120.Target()==door,"Porta do primeiro quarto");
   yield return K.E;yield return 42;
   Debug.Log($"RC168 dobradiça {Read<float>(door,"amount")} bloqueio={Read<Collider>(door,"blocker")?.name}");
   Frame("entrada");yield return 4;
   Assert(Read<float>(door,"amount")>.78f,"Giro da folha");
   KeyPress(K.W);
   for(int i=0;i<72&&visitor.transform.position.x>center.x-1.16f;i++)yield return 0;
   KeyPress();yield return 11;
   Turn(inv.Item(0).position);yield return 8;
   Debug.Log($"RC168 a pé / interior {visitor.transform.position} alvo={InteractionFocus120.Target()?.name}");
   Frame("quarto");yield return 5;
   Assert(visitor.transform.position.x<center.x-.44f,"Soleira");
  }
  static IEnumerator Report168(Menu16 menu){
   Assert(ControlsSession,"Perfil isolado");
   monitorHorror=Arg("-watchDH");
   bool baseline=Arg("-prior168"),detour=Arg("-detour168");
   int[] order={7,0,1,6,2,4,9,5,8,15,10,11,12,3,13,14};
   int headline=detour||Arg("-noite")&&Arg("-alternativa21")?0:1;
   var folder=Path.GetFullPath("QA/SlotTests");
   Directory.CreateDirectory(folder);
   string marker=Path.Combine(folder,Arg("-horror173")?(Arg("-before173")?"before173.txt":detour?"detour173.txt":"story173.txt"):detour?"detour168.txt":"passage168.txt");
   if(Arg("-director174"))marker=Path.Combine(folder,Arg("-before174")?"prior174.txt":detour?"other174.txt":"normal174.txt");
   if(Arg("-living175"))marker=Path.Combine(folder,"story175.txt");
   if(Arg("-uiCampaign176"))marker=Path.Combine(folder,"story176.txt");
   if(Arg("-beta177"))marker=Path.Combine(folder,detour?"other177.txt":Arg("-final177")?"final177.txt":"story177.txt");
   if(Arg("-route178"))marker=Path.Combine(folder,"campaign178.txt");
   if(Arg("-mystery180"))marker=Path.Combine(folder,"mystery180.txt");
   if(Arg("-legacy174"))marker=Path.Combine(folder,"prior174.txt");
   if(Arg("-stability184"))marker=Path.Combine(folder,detour?"detour184.txt":"story184.txt");
   if(Arg("-release185"))marker=Path.Combine(folder,detour?"detour185.txt":"story185.txt");
   bool field13=Arg("-variety13"),realtime13=Arg("-tempo13");
   int[] anchors13={0,6,4,5,8,10,3,14};
   int expected13=field13?8:16,voices13=field13?1:63;
   if(field13)marker=Path.Combine(folder,"field13.txt");
   if(Arg("-regional14"))marker=Path.Combine(folder,Arg("-pulse14")?"pulse14.txt":"regional14.txt");
   if(Arg("-print17")&&!Arg("-old17")&&!Arg("-renew17")){
    marker=Path.Combine(folder,field13?"small17.txt":"full17.txt");
    headline=field13?0:1;
   }
   if(Arg("-finish18")&&!Arg("-legacy18"))marker=Path.Combine(folder,Arg("-atlas18")?"frames18.txt":"film18.txt");
   if(Arg("-rc2")&&!Arg("-legacy18"))marker=Path.Combine(folder,Arg("-atlas18")?"atlasRC2.txt":Arg("-regional14")?"regionsRC2.txt":field13?"fieldRC2.txt":"storyRC2.txt");
   if(Arg("-vila16"))marker=Path.Combine(folder,"vila16.txt");
   if(Arg("-flow21"))marker=Path.Combine(folder,Arg("-fala21")?"fala21.txt":Arg("-atlas18")?"idiomas21.txt":Arg("-anterior21")?"anterior21.txt":Arg("-alternativa21")?"outra21.txt":"rota21.txt");
   if(Arg("-closed"))marker=Path.Combine(folder,Arg("-baselineCB")?"antesCB.txt":Arg("-viewsCB")?"depoisCB.txt":Arg("-ghostCB")?"sinaisCB.txt":Arg("-alternativa21")?"desvioCB.txt":"historiaCB.txt");
   if(Arg("-dynamic"))marker=Path.Combine(folder,Arg("-pulse14")?"pulsoDH.txt":Arg("-regional14")?"sinaisDH.txt":Arg("-comfortDH")?"confortoDH.txt":Arg("-alternativa21")?"desvioDH.txt":"historiaDH.txt");
   if(Arg("-noite"))marker=Path.Combine(folder,Arg("-alternativa21")?"desvioNoite.txt":"historiaNoite.txt");
   if(Arg("-depoimentos"))marker=Path.Combine(folder,"relatosNoite.txt");
   if(Arg("-filme35"))marker=Path.Combine(folder,Arg("-negativo")?"estudo35.txt":Arg("-alternativa21")?"papel35.txt":"canoa35.txt");
   bool again=Arg("-reload168");
   string id=again?Guid.ParseExact(File.ReadAllText(marker),"N").ToString("N"):Guid.NewGuid().ToString("N");
   Campaign163.TestRoot=Path.Combine(folder,id);
   bool backup=Arg("-backup168");
   if(backup){
    // Copy only a real 15-document recovery file into a fresh, disposable QA slot.
    Assert(!again&&!Directory.Exists(Campaign163.Root),"Perfil de recuperação exclusivo");
    Directory.CreateDirectory(Campaign163.Root);
    string source=Guid.ParseExact(File.ReadAllText(marker),"N").ToString("N");
    string target=Campaign163.FileFor(0);
    string previous=Arg("-final177")?"penultimo177.json":Path.GetFileName(target)+".bak";
    File.Copy(Path.Combine(folder,source,previous),target+".bak");
    using(var corrupt=new FileStream(target,FileMode.CreateNew,FileAccess.Write))corrupt.WriteByte(123);
   }
   Campaign163.Scan();Lex.Select(0,true);
   PlayerPrefs.SetInt("Colares.FreeExploration",0);
   PlayerPrefs.SetFloat("Colares.CameraMotion",.35f);
   Reload();
   Time.captureDeltaTime=1f/30;
   if(Read<bool>(menu,"splash"))yield return K.Space;
   if(Read<int>(menu,"page")==6)yield return K.Enter;
   yield return 14;
   var sky=Object.FindAnyObjectByType<AtmosphericWeather26>();
   var motor=visitor.GetComponent<CharacterController>();
   var tune=Object.FindAnyObjectByType<DynamicMusic>();
   void Pose(Vector3 pos,Vector3 point){
    Position(pos,point);motor.enabled=true;Physics.SyncTransforms();
   }
   Debug.Log($"RC168 Editor {Application.unityVersion} {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} CPU {SystemInfo.processorType} RAM {SystemInfo.systemMemorySize}MB VSync {QualitySettings.vSyncCount} limite={Application.targetFrameRate}");
   if(backup){
    Assert(Campaign163.Recovered(0)&&Campaign163.Slot(0).evidence.Length==15,"Backup de 15 pistas");
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 28;
    eye=InteractionFocus120.View();
    bool changedRoute=DirectorRun&&!Arg("-legacy174")&&!detour;
    int lastDoc=changedRoute?13:14;
    Assert(eye&&visitor.enabled&&!film.Playing&&inv.Total==15&&inv.Latest==(changedRoute?14:13)&&inv.Suggestion()==lastDoc&&inv.Destination()==lastDoc,"Retomar a última dupla");
    if(DirectorRun)Assert(Campaign163.GetInt("Colares.Hull174")==(Arg("-legacy174")?0:detour?2:1),"Memória na recuperação");
    Assert((Campaign163.GetInt("Colares.Answers168")&0xaa)==0xaa&&!StoryEvents1211.Active,"Não duplicar sinal da cabana");
    Debug.Log($"RC168 backup 15/16 última={inv.Latest} próximo={inv.Suggestion()} respostas={Campaign163.GetInt("Colares.Answers168")}");
    Frame("recuperado");yield return 4;
    if(Arg("-renew17")){
     Assert(Campaign163.GetInt(Decisions17)==0&&Campaign163.GetInt("Colares.OffRecord12")==63,"Entrevistas anteriores");
     var visits=Favours179();while(visits.MoveNext())yield return visits.Current;
    }
    var lastSite=inv.Item(lastDoc).position;
    Pose(changedRoute?lastSite+new Vector3(0,-.68f,1.12f):new(19,.39f,144),lastSite);yield return 8;
    Assert(InteractionFocus120.Target()==inv&&inv.Aim(eye)==lastDoc,"Última pista");
    yield return K.E;
    yield return 35;yield return K.Enter;
    for(int i=0;i<220&&!film.Playing;i++)yield return 1;
    Assert(film.ActiveSequence==8&&inv.Total==16,"Retomar até a redação");
    Time.captureDeltaTime=.085f;
    yield return 21;
    Assert(!InteractionFocus120.View(),"Aviso de local durante o filme");
    Frame("epilogo");yield return 5;
    if(Arg("-print17")){
     var revision=Reprint17(film);
     while(revision.MoveNext())yield return revision.Current;
    }
    yield return K.Escape;yield return 28;
    for(int i=0;i<150&&Campaign163.Pending;i++)yield return 2;
    Assert(!film.Playing&&visitor.enabled&&Campaign163.Slot(0).completed&&Campaign163.Slot(0).nextFilm==9,"Sair do epílogo");
    if(Arg("-print17")){
     int code=Arg("-skip17")?1:Arg("-old17")?3:9;
     Campaign163.Scan();
     var journal=Campaign163.Slot(0).journal;
     Assert(journal.Any(e=>e.key==Copy17&&e.value==code),"Nova edição no disco");
     Assert(journal.Any(e=>e.key=="Colares.Edition164"&&e.value==2),"Abertura do rádio");
     // Scan closes the active slot. Load it back before testing the notebook.
     typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
     menu.SendMessage("Load");yield return 28;
     Assert(Campaign163.Active==0&&Campaign163.GetInt(Copy17)==code&&!film.Playing&&visitor.enabled&&motor.enabled,"Reabrir a edição");
     Debug.Log($"RC17 recuperação publicação={code} controle={visitor.enabled} próximo={Campaign163.Slot(0).nextFilm}");
     yield return K.Tab;yield return 17;
     var notebook=Object.FindAnyObjectByType<Notebook107>();
     Assert(Notebook107.IsOpen&&Read<int>(notebook,"tab")==0&&(int)typeof(Notebook107).GetProperty("entry",Hidden).GetValue(notebook)==8,"Edição após recuperar");
     Frame("jornal");yield return 6;yield return K.Escape;yield return 6;
    }
    Debug.Log("RC168 backup recuperado, E na última carta, Esc no epílogo, checkpoint final");
    yield break;
   }
   if(again&&Arg("-flow21")&&!Arg("-regional14")){
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 30;eye=InteractionFocus120.View();
    int expected=Arg("-anterior21")?16:9;
    Assert(!film.Playing&&visitor.enabled&&motor.enabled&&inv.Total==expected&&Campaign163.Slot(0).completed&&
     Read<int>(film,"next")==9&&(StoryEvents1211.Recorded&127)==127,"Restaurar final e campo");
    Assert(Campaign163.Photos().Any(f=>f.EndsWith("-river.png")),"Foto do cais após reabertura");
    if(Arg("-noite")){
     Assert(EditionValue<bool>("Corroborated")&&Lex.Show(EditionValue<string>("CrossingLine"))==Lex.T("Night.wake1")&&
       Lex.Show(EditionText("Account"))==Lex.T("Night.negative"),"Mesma edição depois de reiniciar");
     Debug.Log($"NOITE nova sessão edição={Campaign163.GetInt("Colares.NightEdition")} {Lex.Show(EditionValue<string>("CrossingLine"))}");
    }
    Debug.Log($"RC21 reabertura acervo={inv.Total} notas={StoryEvents1211.Recorded} fotos={Campaign163.Photos().Count()} fim={Campaign163.Slot(0).completed}");
    if(Arg("-vigiliaCB")){
     var bounce=GameObject.Find("Luz refletida na soleira")?.GetComponent<Light>();
     Debug.Log($"CB mesa ao retomar olho={eye.transform.position} luz={bounce?.enabled} intensidade={bounce?.intensity:F2} posição={bounce?.transform.position} sol={Shader.GetGlobalFloat("_ColaresDay")}");
    }
    Frame("retomada");yield return 5;
    yield return K.Tab;yield return 12;Assert(Notebook107.IsOpen,"Caderno opcional após os créditos");
    Frame("jornal");yield return 6;yield return K.Escape;yield return 6;
    if(Arg("-filme35")){
     var album=Object.FindAnyObjectByType<PhotoArchive45>();
     var roll=Campaign163.Photos().ToArray();
     Assert(roll.Count(f=>f.EndsWith("-river.png"))==1,"Um negativo do rio");
     // A filed edition opens on Relato. An unfinished case opens on Documentos.
     var book=Object.FindAnyObjectByType<Notebook107>();
     yield return K.Tab;yield return 5;
     Assert(Notebook107.IsOpen,"Reabrir caderno");
     int initial=Read<int>(book,"tab");
     for(int n=0;n<7&&Read<int>(book,"tab")!=6;n++)yield return K.LeftArrow;
     yield return 12;
     Debug.Log($"NEG caderno retomado aba={initial} destino={Read<int>(book,"tab")} álbum={album.AlbumOpen} PNG={Read<Texture2D>(album,"preview")!=null}");
     Assert(album.AlbumOpen&&Read<Texture2D>(album,"preview"),"Ler o rio após reiniciar");
     Frame("arquivo");yield return 6;yield return K.P;yield return 9;
     Assert(Read<bool>(album,"comparing"),"Rio e arquivo");
     Frame("arquivo-par");yield return 6;yield return K.Escape;yield return 8;
     Debug.Log("NEG reabertura do Editor, PNG do cais e cópia de arquivo legíveis");
    }
    yield break;
   }
   if(again&&Arg("-vila16")){
    var rejoin=Neighbors16(menu,true);while(rejoin.MoveNext())yield return rejoin.Current;
    yield break;
   }
   if(again&&Arg("-regional14")){
    var ret=Regional14(menu,true);while(ret.MoveNext())yield return ret.Current;
    yield break;
   }
   if(again){
    typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
    menu.SendMessage("Load");yield return 30;
    Assert(!film.Playing&&visitor.enabled&&inv.Total==expected13&&Campaign163.Slot(0).completed,"Restaurar epílogo");
    Debug.Log($"RC168 reabertura {inv.Total}/{expected13} edição={Campaign163.GetInt("Colares.Edition164")}");
    eye=InteractionFocus120.View();
    if(DirectorRun){
     int answer=Campaign163.GetInt("Colares.Hull174");
     int west=Campaign163.GetInt("Colares.West174");
     Debug.Log($"RC174 reabertura casco={answer} ramal={west} contraponto={Campaign163.GetInt("Colares.Bank174")}");
     Assert(answer==(detour?2:1)&&west==(detour?0:1)&&inv.Destination()==-1,"Lembranças e objetivo na reabertura");
    }
    Assert(eye&&inv.Latest==(DirectorRun&&!detour&&!field13?13:14)&&(field13||inv.Suggestion()==-1)&&Campaign163.GetInt("Colares.Answers168")==0xaa,"Memória dos quatro ecos");
    Debug.Log($"RC168 última ficha={inv.Latest} próximo={inv.Suggestion()} respostas={Campaign163.GetInt("Colares.Answers168")}");
    Assert(string.IsNullOrEmpty(Read<string>(Object.FindAnyObjectByType<Arrival159>(),"hint")),"Tutorial após créditos");
    if(Arg("-horror173")&&!detour&&!Arg("-before173")){
     if(Arg("-thread12")&&!detour){
      Assert(Campaign163.GetInt("Colares.OffRecord12")==voices13&&Campaign163.GetInt("Colares.Afterimage12")!=0,"Confidências e ampliação na reabertura");
      Debug.Log($"RC13 confidências={voices13} e ampliação preservadas");
     }
     Debug.Log($"RC173 reabertura descobertas={StoryEvents1211.Recorded} acontecimentos={Campaign163.GetInt("Colares.Encounters173")} fotos={Campaign163.Photos().Count()}");
     Assert(StoryEvents1211.Recorded==(field13?127:255)&&Campaign163.GetInt("Colares.Encounters173")==7&&Campaign163.Photos().Any(),"Fotos e notas na reabertura");
    }
    if(Arg("-print17"))CopyCheck17(field13,"reabertura");
    Frame("reabertura");yield return 4;
    yield return K.Tab;yield return 7;Assert(Notebook107.IsOpen,"Caderno final");
    Frame("acervo");yield return 5;yield return K.Escape;yield return 12;
    if(Arg("-desk15")){
     CheckRoll15();
     var notes15=Desk15(field13?1:7,true);while(notes15.MoveNext())yield return notes15.Current;
    }
    if(field13){
     Assert(Campaign163.GetInt("Colares.FieldRoute13")==255&&anchors13.All(item=>inv.Has(item)),"Só as oito fontes lidas");
     Debug.Log("RC13 reabertura de oito conclusões independentes");
     CheckFieldRoutes13();
    }else CheckRoutes168();
    Pose(new(-64,.62f,-32),new(-72,1.6f,-32));yield return 18;
    var before=visitor.transform.position;
    KeyPress(K.W);yield return 105;KeyPress();yield return 12;
    Debug.Log($"RC168 limite {before} até {visitor.transform.position} chão={motor.isGrounded}");
    Assert(visitor.transform.position.y>-.25f&&motor.isGrounded,"Ponta do cais");
    Frame("limite");yield return 4;
    var bank=visitor.transform.position;
    Pose(bank-Vector3.up*6,bank+Vector3.forward);yield return 18;
    Debug.Log($"RC168 recuperação da queda de {bank-Vector3.up*6} para {visitor.transform.position}");
    Assert(motor.isGrounded&&Vector3.Distance(visitor.transform.position,bank)<2,"Recuperação na margem");
    Assert(!film.Playing&&!StoryEvents1211.Active,"Não repetir após o fim");
    if(Arg("-horror173")){
     var visit=CheckVisit173();while(visit.MoveNext())yield return visit.Current;
    }
    if(Arg("-profile177")){
     // Revisit the two troublesome angles from the campaign using a copy
     // of the record. Never mutate the slot or write a new checkpoint.
     var copy=JsonUtility.FromJson<Campaign163.Record>(JsonUtility.ToJson(Campaign163.Slot(0)));
     var restore=typeof(FoundationPlayer).GetMethod("RestoreLocation",Hidden);
     var meshes=Object.FindObjectsByType<MeshRenderer>();
     foreach(var site in new[]{(7,new Vector3(-13.55f,.84f,-62.07f)),(1,new Vector3(-45.78f,.99f,-12.98f))}){
      var at=site.Item2;
      copy.position=at;
      var aim=Quaternion.LookRotation(inv.Item(site.Item1).position-(at+Vector3.up*1.65f)).eulerAngles;
      copy.yaw=aim.y;copy.pitch=Mathf.DeltaAngle(0,aim.x);
      Assert((bool)restore.Invoke(visitor,new object[]{copy}),"Reposicionar "+site.Item1);
      yield return 16;Frame("retomada-"+site.Item1);yield return 5;
      var ray=new Ray(eye.transform.position,eye.transform.forward);
      Debug.Log($"RC177 teste visual {site.Item1} pé={visitor.transform.position} olho={ray.origin} livre={motor.isGrounded}");
      foreach(var r in meshes.Where(m=>m&&m.enabled&&!m.forceRenderingOff&&m.bounds.size.magnitude<12&&
       m.bounds.IntersectRay(ray,out var d)&&d<1.4f).OrderBy(m=>m.bounds.SqrDistance(ray.origin)).Take(8))
       Debug.Log($"RC177 volume {site.Item1} {r.transform.parent?.name}/{r.name} centro={r.bounds.center} tam={r.bounds.size}");
      if(site.Item1==7){
       var shelf=GameObject.Find("Village homes/Casa 0/RC06 Interior/Louceiro155-0");
       Assert(shelf&&shelf.GetComponent<BoxCollider>(),"Colisão do louceiro");
       float gap=Vector3.Distance(ray.origin,shelf.GetComponent<BoxCollider>().ClosestPoint(ray.origin));
       Verify(gap>.15f&&Vector3.Distance(at,visitor.transform.position)<1.6f,"Retomar fora do louceiro");
       Debug.Log($"RC177 distância do olho ao louceiro {gap:F2} m");
      }
      var initial=visitor.transform.position;
      for(int d=0;d<4&&Vector3.Distance(visitor.transform.position,initial)<.28f;d++){
       KeyPress(new[]{K.S,K.D,K.A,K.W}[d]);yield return 12;KeyPress();yield return 7;
      }
      float distance=Vector3.Distance(visitor.transform.position,initial);
      Verify(distance>.28f&&distance<2.9f&&motor.isGrounded,"Sair da retomada "+site.Item1);
      Debug.Log($"RC177 saída {site.Item1} m={distance:F2}");
     }
     Assert((bool)restore.Invoke(visitor,new object[]{Campaign163.Slot(0)}),"Restaurar depois da sondagem");
     yield return 30;
    }
    if(DirectorRun&&Arg("-fullhd174")){
     // Run in the disposable editor profile after the save checks. As in
     // the chapel run, only the observer steers the motor during measurement.
     motor.enabled=false;visitor.enabled=false;
     try{
      var westPath=new Vector2[]{new(-2,102),new(-9,101),new(-17,103),new(-26,101),new(-36.6f,104),new(-37,107.6f)};
      var sample=FullHd171(motor,sky,westPath);
      try{while(sample.MoveNext())yield return sample.Current;}
      finally{(sample as IDisposable)?.Dispose();}
     }finally{motor.enabled=true;visitor.enabled=true;}
    }
    yield break;
   }
   if(!baseline&&!Arg("-first178")&&!Arg("-survey168")&&!Arg("-walk168"))File.WriteAllText(marker,id);
   Frame("menu");yield return 4;
   if(Arg("-comfortDH")){
    var options=HorrorMenu(menu);while(options.MoveNext())yield return options.Current;
    yield break;
   }
   yield return K.Enter;yield return K.Enter;
   for(int i=0;i<110&&!film.Playing;i++)yield return 1;
   Assert(film.Playing&&film.ActiveSequence==0,"Prólogo");
   string[] chapters={"01","02","03","04","05","06","07","08","epilogo"};
   for(int i=0;i<inv.Length;i++)Debug.Log($"RC168 documento {i} {inv.Item(i).position} {inv.Item(i).name}");
   var filter=Arg("-route178")?Object.FindAnyObjectByType<RetroDisplay36>():null;
   void CheckImage(Camera lens,string state){
    if(!filter)return;
    var rt=lens.targetTexture;
    var display=Read<Camera>(filter,"presenter");
    Assert(rt&&rt.IsCreated()&&rt==Read<RenderTexture>(filter,"target")&&display&&display.enabled&&
     rt.filterMode==FilterMode.Point&&filter.retro,"Filtro de "+state);
    Debug.Log($"RC178 {state} {rt.width}x{rt.height} câmera={lens.name} amostragem={rt.filterMode}");
   }
   IEnumerator Film(int index){
    Time.captureDeltaTime=realtime13?0:.112f;
    double wall=Time.realtimeSinceStartupAsDouble,sceneTime=Time.timeAsDouble;
    bool shot=false,late=false,desk=false,roll=false,main=false,finalCut=false;
    bool departure=false,returnShot=false,carbon=false,card=false,proof=false;
    bool story181=Arg("-story181");
    bool gapShot=false,answerShot=false;
    int sampled=-1;bool sampledCard=false;
    int seen=0;bool paused12=false;
    for(int a=0;a<24000&&film.Playing;a++){
     float t=Read<float>(film,"elapsed");
     if(Arg("-noite")){
      int take=Read<int>(film,"beat");
      float local=Read<float>(film,"localTime");
      if(take>=0&&take!=sampled&&local>(take==25?.81f:.45f)&&!Read<bool>(film,"prologue")){
       sampled=take;
       var caption=(string)typeof(Cinematic15).GetMethod("Caption",Hidden).Invoke(film,null);
       Debug.Log($"NOITE plano={take} leitura={Read<float>(film,"readingTime"):F2} legenda={Lex.Show(caption)}");
       if(take is 0 or 2 or 4 or 8 or 11 or 12 or 13 or 14 or 17 or 20 or 21 or 23 or 26)Frame("plano-real-"+take);
       if(take==25){
        Assert(Read<int>(film,"phase")==3&&Lex.Show(caption)==Lex.T((Arg("-depoimentos")?"Hull.end":"Night.wake")+Campaign163.GetInt("Colares.Hull174")),"Ouvir antes da legenda de retorno");
        Frame("terceiro");
       }
      }
      if(!sampledCard&&take==26&&local>.75f){sampledCard=true;Frame("ficcao");}
     }
     if(story181){
      int beatIndex=Read<int>(film,"beat");
      if(beatIndex>=0)seen|=1<<(beatIndex%3);
      if(index==8){
       if(!proof&&t>11){proof=true;Frame("prova");}
       if(!returnShot&&t>19){
        returnShot=true;Frame("leitura");
        bool privateReply=Arg("-quests179");
        Assert(Campaign163.GetInt("Colares.Copy181")==1&&Campaign163.GetInt("Colares.Private181")== (privateReply?voices13:0),"Vozes e segunda via");
        if(Arg("-print17"))CopyCheck17(field13,"leitura");
        Debug.Log($"RC181 leitura pessoa={Campaign163.GetInt("Colares.Reader181")} plano={Read<VillageResident10>(film,"witness")} manchete={Read<int>(film,"lead")}");
       }
       if(!carbon&&beatIndex==26&&Read<float>(film,"localTime")>.29f){carbon=true;Frame("carbono");}
       if(!card&&beatIndex==26&&Read<float>(film,"localTime")>.73f){card=true;Frame("cartela");}
      }
     }
     if(Arg("-rc2")&&index is 3 or 5 or 6&&Read<int>(film,"beat")==index*3+1){
      var p=Read<float>(film,"localTime");
      if(!gapShot&&p>.44f){
       gapShot=true;
       var gap=(float)typeof(Cinematic15).GetProperty("ListeningGap",Hidden).GetValue(film);
       Assert(gap>.83f,"Intervalo de escuta "+index);
       Debug.Log($"RC2 escuta capítulo {index+1} intensidade={gap} fase={p}");
       Frame($"silencio-{index+1}");
      }
      if(!answerShot&&p>.82f){
       answerShot=true;
       int answer=Read<int>(film,"phase");
       Assert(answer>=(index==6?2:1),"Resposta no plano "+index);
       Frame($"resposta-no-plano-{index+1}");
       Debug.Log($"RC2 resposta capítulo {index+1} sinais={answer} fase={p}");
      }
     }
     if(index==1&&!realtime13&&!paused12&&t>1.4f){
      paused12=true;yield return K.E;yield return 2;
      var before=Read<float>(film,"elapsed");
      Frame("pausa-legenda");yield return 6;
      Assert(Read<bool>(film,"readingPaused")&&Read<float>(film,"elapsed")==before,"Pausa do plano");
      if(Arg("-thread12")){
       for(int lang=0;lang<Lex.Codes.Length;lang++){
        Lex.Select(lang);yield return 2;Frame("legenda-"+Lex.Codes[lang]);yield return 3;
       }
       Lex.Select(0);yield return 2;
       Assert(Read<float>(film,"elapsed")==before,"Manter a pausa ao trocar idioma");
      }
      yield return K.RightArrow;yield return 2;
      Assert(!Read<bool>(film,"readingPaused")&&Read<int>(film,"beat")==4,"Avançar legenda");
      Debug.Log("RC12 pausa e avanço OK");
     }
     if(t>1.68f&&!shot){shot=true;Frame(chapters[index]);if(index==8)yield return 4;}
     if(!main&&t>6.9f){
      main=true;
      CheckImage(Read<Camera>(film,"cinematic"),"cena "+index);
      if(DirectorRun){
       var lod=Object.FindAnyObjectByType<Performance59>();
       var lens=Read<Camera>(film,"cinematic");
       Assert(lod&&lens&&Read<Camera>(lod,"observer")==lens,"Câmera de detalhes no filme "+index);
       Debug.Log($"RC174 cena {index} foco de detalhes={lens.transform.position} compasso={Read<int>(film,"beat")}");
      }
      if(Arg("-finish18"))Listen18("plano-"+index);
      Frame("plano-"+chapters[index]);
     }
     if(Arg("-horror173")&&!finalCut&&index>=2&&index<=7&&Read<int>(film,"beat")==index*3+2&&Read<float>(film,"localTime")>.49f){finalCut=true;Frame("corte-"+chapters[index]);}
     if(index==0&&t>13.94f&&!late){late=true;Frame("passagem");}
     if(index==8){
      if(Arg("-director174")&&!departure&&Read<int>(film,"beat")==25&&Read<float>(film,"localTime")>.74f){
       departure=true;Frame("casco");
       Debug.Log($"RC174 partida resposta={Campaign163.GetInt("Colares.Hull174")} fase={Read<int>(film,"phase")}");
      }
      if(!desk&&Read<bool>(film,"editingCopy")){
       yield return 2;Frame("manchete");yield return 4;if(headline==1)yield return K.DownArrow;
        if(Arg("-print17")){
         yield return 5;yield return K.RightArrow;yield return 5;
         Assert(Read<bool>(film,"community")&&Read<int>(film,"lead")==headline,"Controles editoriais independentes");
         Frame("moradores");yield return 4;
         if(field13){yield return K.LeftArrow;yield return 5;}
         else{
          for(int lang=0;lang<Lex.Codes.Length;lang++){
           Lex.Select(lang);yield return 4;
           Frame("redacao-"+Lex.Codes[lang]);yield return 3;
          }
          Lex.Select(0);yield return 5;
         }
         Assert(Campaign163.GetInt("Colares.Article17")==0,"Prévia sem publicação");
        }
       yield return K.E;
       desk=true;Assert(!Read<bool>(film,"editingCopy")&&Read<int>(film,"lead")==headline,"Manchete");
      }
      if(!roll&&tune&&tune.Current==DynamicMusic.Track.Credits&&Read<float>(menu,"creditTime")>8){
       roll=true;Frame("creditos");
      }
     }
     yield return 1;
    }
    Time.captureDeltaTime=1f/30;
    Debug.Log(FormattableString.Invariant($"RC13 filme={index} real={Time.realtimeSinceStartupAsDouble-wall:F3} jogo={Time.timeAsDouble-sceneTime:F3} natural={realtime13}"));
    Debug.Log($"RC168 filme {index} ativo={film.Playing} jogador={visitor.enabled} motor={motor.enabled} créditos={Read<float>(menu,"creditTime")}");
    Assert(shot&&!film.Playing&&visitor.enabled&&motor.enabled,"Filme "+index);
    if(index==8)Assert(desk&&roll&&(!DirectorRun||departure),"Encerramento");
    if(story181){
     Assert(seen==7&&!Object.FindObjectsByType<VillageResident10>().Any(r=>r&&Read<bool>(r,"Recounting")),"Fim dos planos "+index);
     if(index==8)Assert(proof&&returnShot&&carbon&&card,"Via completa");
     Debug.Log($"RC181 filme={index} três planos, controle e moradores liberados");
    }
    yield return 14;
   }
   if(Arg("-atlas18")){
    var atlas=Atlas18();while(atlas.MoveNext())yield return atlas.Current;
    yield break;
   }
   var intro=Film(0);while(intro.MoveNext())yield return intro.Current;
   eye=InteractionFocus120.View();torch=Read<Light>(visitor,"torch");
   Assert(!torch.enabled&&!Read<Transform>(visitor,"heldVisual").gameObject.activeSelf,"Chegada");
   Debug.Log($"RC168 entrega {visitor.transform.position} fov={eye.fieldOfView} mãos livres");
   if(Arg("-vigiliaCB")){
    Assert(Shader.GetGlobalFloat("_ColaresDay")==0&&Shader.GetGlobalVector("_ColaresNight").x==1,"Chegar à noite");
    Debug.Log("CB chegada noturna, mãos livres");
   }
   Frame("chegada");yield return 5;
   if(Arg("-baselineCB")||Arg("-viewsCB")){
    var view=DeltaViews();while(view.MoveNext())yield return view.Current;
    if(!Arg("-ghostCB"))yield break;
    Assert(ControlsSession&&Campaign163.Root.Contains("SlotTests"),"Perfil isolado de fotografia");
    Object.FindAnyObjectByType<AnomalyDirector>().ResetSession(true);
   }
   if(Arg("-vila16")){
    var neighbors=Neighbors16(menu,false);while(neighbors.MoveNext())yield return neighbors.Current;
    yield break;
   }
   if(Arg("-regional14")){
    var regional=Regional14(menu,false);while(regional.MoveNext())yield return regional.Current;
    yield break;
   }
   if(Arg("-mystery180")){
    var night=CheckMystery180(menu);while(night.MoveNext())yield return night.Current;
    yield break;
   }
   if(Arg("-first178")){
    var landing=Landing178();while(landing.MoveNext())yield return landing.Current;
    yield break;
   }
   if(Arg("-flow21")){
    var flow=Flow21(menu,Film);while(flow.MoveNext())yield return flow.Current;
    if(Arg("-acervoNoite")){
     // Exercise a real pre-revision QA file without ever opening its
     // directory for play or redirecting writes into the earlier session.
     Assert(ControlsSession&&Application.productName=="ControlsQA159","Campanha isolada");
     string previousSession=Guid.ParseExact(File.ReadAllText(Path.Combine(folder,"historiaDH.txt")).Trim(),"N").ToString("N");
     string fixture=Path.Combine(folder,previousSession,"campaign-1.json");
     var bytes=File.ReadAllBytes(fixture);
     Campaign163.Close();
     Campaign163.TestRoot=Path.Combine(folder,Guid.NewGuid().ToString("N"));
     Directory.CreateDirectory(Campaign163.Root);
     File.Copy(fixture,Campaign163.FileFor(0));
     Campaign163.Scan();
     Assert(Campaign163.Slot(0)!=null&&Campaign163.Slot(0).completed,"Arquivo anterior válido");
     typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
     menu.SendMessage("Load");yield return 30;
     Assert(!film.Playing&&Read<int>(film,"next")==9&&inv.Total==9&&visitor.enabled&&motor.enabled&&
       Campaign163.GetInt("Colares.NightEdition")==0&&Campaign163.Photos().Count()==1&&
       Lex.Show(EditionText("Account"))==Lex.T("Print17.field")&&
       Lex.Show(EditionValue<string>("CrossingLine"))==Lex.T("Hull.end1"),"Conservar ramo anterior");
     Assert(File.ReadAllBytes(fixture).SequenceEqual(bytes),"Original intocado");
     Debug.Log($"NOITE arquivo anterior versão={Campaign163.Slot(0).version} papéis={inv.Total} foto=1 filme=9 edição=0 texto={Lex.Show(EditionText("Account"))}");
    }
    yield break;
   }
   if(Arg("-walk168")){
    var hike=Walk168();while(hike.MoveNext())yield return hike.Current;
    if(!Arg("-survey168"))yield break;
   }
   if(Arg("-survey168")){
    var scout=Survey168();while(scout.MoveNext())yield return scout.Current;yield break;
   }
   IEnumerator Sample(string name){
    // Disable the simulation step used by the test. The deltas below are actual
    // wall-clock measurements of the Game View, including Editor overhead.
    Time.captureDeltaTime=0;yield return 16;
    const int n=96;
    var values=new double[n];
    var meter=System.Diagnostics.Stopwatch.StartNew();
    int frame=Time.frameCount;
    double last=0;
    var pcm=new float[1024];
    float peak=0;
    for(int i=0;i<n;i++){
     yield return 0;
     double now=meter.Elapsed.TotalMilliseconds;
     values[i]=now-last;last=now;
     if(i%8==0){
      AudioListener.GetOutputData(pcm,0);
      for(int j=0;j<pcm.Length;j++)peak=Mathf.Max(peak,Mathf.Abs(pcm[j]));
     }
    }
    int actual=Time.frameCount-frame;
    Array.Sort(values);
    Debug.Log(FormattableString.Invariant($"RC168 amostra {name} frames={actual} ms={last:F1} fps={1000*actual/last:F2} mediana={values[47]:F2} p95={values[91]:F2} pico={peak:F6} luz={torch.enabled} dia={sky.Daylight:F2} corte={eye.layerCullDistances[0]} pos={visitor.transform.position}"));
    Time.captureDeltaTime=1f/30;
   }
   IEnumerator Measure(string name){
    var clock=Sample(name);
    while(clock.MoveNext())yield return clock.Current;
   }
   if(Arg("-route178")){
    Assert(visitor.transform.position.z< -96&&motor.isGrounded,"Entrega na passarela");
    CheckImage(eye,"desembarque");
    Frame("trapiche");yield return 6;
    yield return K.M;yield return 10;
    Assert(Locations1213.IsOpen,"Mapa no desembarque");
    Frame("mapa-do-porto");yield return 5;
    yield return K.Escape;yield return 6;
    Assert(!Locations1213.IsOpen,"Sair do mapa");
    if(Arg("-finish18")&&Notebook107.IsOpen){
     Debug.Log("RC18 voltar ao jogo a partir do caderno");
     yield return K.Escape;yield return 7;
    }
    Assert(!Notebook107.IsOpen,"Caderno fechado ao retomar a caminhada");
    CheckImage(eye,"fechar o mapa");
   }
   var village=Measure("cais");while(village.MoveNext())yield return village.Current;
   KeyPress(K.W);yield return 25;KeyPress();yield return 4;
   InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(-164,0));yield return 7;
   Frame("esquina");yield return 4;
   var firstDoor=Object.FindObjectsByType<HouseDoor91>().Where(d=>d.transform.Find("Door")).OrderBy(d=>(d.transform.position-inv.Item(0).position).sqrMagnitude).First();
   Vector3 center=firstDoor.transform.Find("Door").GetComponent<BoxCollider>().bounds.center;
   Debug.Log($"RC168 porta do quarto {center} eixo={firstDoor.transform.forward} altura={inv.Item(0).position.y}");
   Pose(new Vector3(-3,.14f,center.z-2),center);yield return 14;
   if(Arg("-finish18")&&Notebook107.IsOpen){
    Debug.Log("RC18 caderno aberto durante o percurso");
    yield return K.Escape;yield return 7;
   }
   Assert(!Notebook107.IsOpen,"Voltar ao jogo antes da primeira evidência");
   Frame("fachada");yield return 4;
   if(detour&&Arg("-horror173")){
    var visit=CheckVisit173();while(visit.MoveNext())yield return visit.Current;
    if(DirectorRun){
     var reply=SecondBank174();while(reply.MoveNext())yield return reply.Current;
    }
   }
   if(DirectorRun){
    float proposed=0,previous=0;
    for(int j=1;j<16;j++){
     Vector2 XZ(int item){var pos=inv.Item(item).position;return new(pos.x,pos.z);}
     Vector2 Prior(int k)=>XZ(inv.PairMember(k/2,k%2));
     proposed+=Vector2.Distance(XZ(route174[j]),XZ(route174[j-1]));
     previous+=Vector2.Distance(Prior(j),Prior(j-1));
    }
    Debug.Log($"RC174 segmentos no plano XZ entre 16 itens anterior={previous:F1} proposto={proposed:F1}");
    Assert(proposed<previous,"Reduzir deslocamento entre documentos");
   }
    if(Arg("-thread12")){
     var ready=typeof(Cinematic15).GetProperty("ReviewReady",Hidden);
     inv.RestoreMask((1<<0)|(1<<13));
     Assert(!(bool)ready.GetValue(film)&&inv.Destination()==7,"Pista distante não substitui o bilhete");
     inv.RestoreMask(0);
     var timing=typeof(Cinematic15).GetMethod("SecondsFor",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
     float Hold(int n,float speed)=>(float)timing.Invoke(null,new object[]{new string('A',n),false,speed});
     Assert(Hold(90,1)>Hold(30,1)&&Hold(90,.5f)>Hold(90,1.5f),"Leitura adaptativa");
     Debug.Log("RC12 desvios e duração adaptativa OK");
    }
   int mask=0;
   for(int pair=0;pair<8;pair++){
    double since13=Time.realtimeSinceStartupAsDouble;
    if(field13){
     yield return 40;
     if(pair==0){
      // Wait for the large introductory card to yield to the compact objective.
      var hud=Object.FindAnyObjectByType<Narrative121>();
      for(int f=0;f<1200&&Read<float>(hud,"remaining")>0;f++)yield return 1;
      Assert(Read<float>(hud,"remaining")<=0,"Fim da apresentação do objetivo");
     }
     Frame("objetivo-"+(pair+1));yield return 4;
    }
    for(int side=0;side<(field13?1:2);side++){
     int item=field13?anchors13[pair]:detour?order[2*pair+side]:inv.Destination();
     if(DirectorRun){
      Assert(item>=0&&!inv.Has(item)&&(field13||detour||item==route174[pair*2+side]),"Rota "+pair+"/"+side);
      Debug.Log($"RC174 destino={inv.Destination()} coleta={item} orientação={Lex.Show(inv.NextStep())}");
     }
     // Keep a byte-for-byte copy of the real on-disk penultimate checkpoint.
     // The end credits and subsequent loads may legitimately rotate .bak again.
     if(Arg("-final177")&&pair==7&&side==1){
      for(int wait=0;wait<240&&Campaign163.Pending;wait++)yield return 2;
      var current=Campaign163.Slot(0);
      Assert(!Campaign163.Pending&&current!=null&&current.evidence.Length==15&&
       (Campaign163.GetInt("Colares.Answers168")&0xaa)==0xaa,"Ponto anterior à última folha");
      File.Copy(Campaign163.FileFor(0),Path.Combine(Campaign163.Root,"penultimo177.json"));
      Debug.Log("RC177 penúltimo checkpoint 15/16 preservado para recuperação");
     }
     var paper=inv.Item(item);int attempts=0;
     for(int angle=0;angle<48&&!inv.Has(item);angle++){
      var at=paper.position+Quaternion.Euler(0,30*angle,0)*Vector3.forward*(angle<12?1.12f:angle<24?1.64f:angle<36?.78f:2.14f);
      motor.enabled=false;
      if(!Physics.Raycast(at+Vector3.up*.2f,Vector3.down,out var hit,3.3f,~0,QueryTriggerInteraction.Ignore))continue;
      if(hit.point.y>paper.position.y-.035f||hit.normal.y<.75f)continue;
      // Just like the document sweep, never aim from inside furniture.
      if(Arg("-beta177")&&Physics.CheckCapsule(hit.point+Vector3.up*.32f,hit.point+Vector3.up*1.41f,
       .29f,~0,QueryTriggerInteraction.Ignore))continue;
      Pose(hit.point,paper.position);yield return 6;
      attempts++;
      if(InteractionFocus120.Target()!=inv||inv.Aim(eye)!=item){
       if(Arg("-beta177")){
        Vector3 to=paper.position-eye.transform.position;
        var obstruction=Physics.RaycastAll(eye.transform.position,to.normalized,to.magnitude,~0,QueryTriggerInteraction.Ignore)
         .Where(h=>!h.collider.GetComponentInParent<FoundationPlayer>()).OrderBy(h=>h.distance).FirstOrDefault();
        Debug.Log($"RC177 aproximação {item} em {eye.transform.position} foco={InteractionFocus120.Target()?.name} obstáculo={obstruction.transform?.name} distância={obstruction.distance:F2}/{to.magnitude:F2}");
       }
       continue;
      }
      if(item==0){
       var room=Measure("quarto");while(room.MoveNext())yield return room.Current;
      }
      if(side==0){Frame("pista-"+chapters[pair]);yield return 4;}
      if(inv.Aim(eye)==item){yield return K.E;yield return 3;}
     }
     motor.enabled=true;
     Debug.Log($"RC168 E={inv.Has(item)} id={item} tentativas={attempts} ponto={visitor.transform.position}");
     Assert(inv.Has(item),"Alcançar o documento "+item);
     mask|=1<<item;
     int other=-1;
     for(int i=0;i<16;i++)if(inv.PairMember(i/2,i%2)==item)other=inv.PairMember(i/2,1-i%2);
     Assert(other>=0&&(inv.Has(other)||inv.Suggestion()==other),"Retomar a dupla "+item);
     if(side==0){
      if(!baseline&&(pair%2)==1){
       Time.captureDeltaTime=.08f;
       for(int j=0;j<480&&(StoryEvents1211.Passage!=pair||StoryEvents1211.Exposure<.70f);j++)yield return 1;
       var story=Object.FindAnyObjectByType<StoryEvents1211>();
       var trace=Read<GameObject>(story,"glint");
       if(DirectorRun){
       var alert=typeof(VillageResident10).GetProperty("OnAlert",Hidden);
       int watching=Object.FindObjectsByType<VillageResident10>().Count(x=>(bool)alert.GetValue(x));
       Debug.Log($"RC174 reação {pair+1} alertas={watching}");
      }
      Debug.Log($"RC168 resposta {pair+1} fase={StoryEvents1211.Passage} luz={StoryEvents1211.Exposure:F2} visível={trace&&trace.activeSelf} memória={Campaign163.GetInt("Colares.Answers168")}");
       Assert(StoryEvents1211.Passage==pair&&trace&&trace.activeSelf&&trace.GetComponent<MeshRenderer>().sharedMaterial.shader.isSupported,"Resposta "+pair);
       Frame("resposta-"+chapters[pair]);yield return 4;
       for(int n=0;n<80&&StoryEvents1211.Passage>=0;n++)yield return 1;
       Assert(!trace.activeSelf&&StoryEvents1211.Passage<0,"Retorno ao ambiente");
       Time.captureDeltaTime=1f/30;
      }else{
       yield return 32;
       Assert(StoryEvents1211.Passage<0,"Papel comum sem sinal "+pair);
      }
      if(Arg("-horror173")&&!Arg("-before173")&&!detour){
       if(field13&&pair==2){
        yield return K.M;yield return 8;
        Assert(Locations1213.IsOpen,"Mapa da investigação do rádio");
        Frame("mapa-radio");yield return 4;yield return K.Escape;yield return 8;
       }
       if(!field13||pair!=7){
        double activity=Time.realtimeSinceStartupAsDouble;
        var experiment=Field173(pair);while(experiment.MoveNext())yield return experiment.Current;
        Debug.Log(FormattableString.Invariant($"RC13 campo={pair+1} real={Time.realtimeSinceStartupAsDouble-activity:F3}"));
       }
       if(field13&&pair==1){
        if(Arg("-desk15")){
         var first15=Desk15(1);while(first15.MoveNext())yield return first15.Current;
        }
        var favour=Favours179(false,0);while(favour.MoveNext())yield return favour.Current;
       }
      if(DirectorRun&&pair==4){
       var west=West174();while(west.MoveNext())yield return west.Current;
      }
      }
      if(pair==0){yield return K.Tab;yield return 7;Frame("caderno");yield return 4;yield return K.Escape;yield return 12;}
     }
    }
    if(field13&&pair==0)Pose(new(-11.79f,.84f,-66.53f),inv.Item(0).position);
    if(pair==0&&inv.Has(0)&&(field13||inv.Has(7))){
     yield return 90;
     Assert(!film.Playing&&Read<int>(film,"next")==1,"Permanecer no capítulo 1 dentro do quarto");
     Frame("quarto-antes-de-sair");yield return 5;
     for(int j=0;j<140&&Campaign163.Pending;j++)yield return 1;
     Assert(Campaign163.Slot(0)?.chapter==1,"Salvar sem antecipar o capítulo 2");
     if(Arg("-quests179")){
      Campaign163.Scan();
      typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
      menu.SendMessage("Load");yield return 90;
      Assert(!film.Playing&&Read<int>(film,"next")==1&&Campaign163.Slot(0)?.chapter==1&&
       !Campaign163.Recovered(0)&&inv.Has(0)&&inv.Has(7)==!field13&&visitor.enabled&&motor.enabled,"Reabrir dentro da casa");
      Debug.Log("RC179Q volta ao quarto no primeiro capítulo");
      Frame("retomada-quarto");yield return 4;
     }
     Pose(new Vector3(-3,.14f,center.z),new Vector3(0,1,center.z));motor.enabled=true;
    }
    yield return 38;
    Assert(!film.Playing&&Read<float>(film,"settle")==0,"Aguardar decisão "+pair);
    Frame("anotacao-"+(pair+1));yield return 4;
    bool seamless13=field13&&pair is 1 or 3 or 5;
    if(field13){
     Assert((bool)typeof(Cinematic15).GetProperty("ReviewReady",Hidden).GetValue(film),"Indícios válidos "+pair);
     Assert(!inv.Has(pair switch{0=>7,1=>1,2=>2,3=>9,4=>15,5=>11,6=>12,_=>13}),"Não inventar um documento");
    }
    if(field13&&pair==7){
     yield return K.Tab;yield return 8;
     var notes13=Object.FindAnyObjectByType<Notebook107>();
     notes13.SendMessage("Section",4);yield return 18;Frame("sinais13");yield return 4;
     yield return K.Escape;yield return 9;
    }
    if(pair==4&&Arg("-thread12")){
     yield return K.Tab;yield return 7;
     var diary=Object.FindAnyObjectByType<Notebook107>();
     diary.SendMessage("Section",2);yield return 16;Frame("ficha-1969");yield return 5;
     yield return K.Escape;yield return 8;
    }
    yield return K.Enter;
    if(seamless13){
     yield return 12;
     Assert(visitor.enabled&&motor.enabled&&eye.enabled&&!film.Playing&&Read<int>(film,"next")==pair+2,"Continuar a pé "+pair);
     Frame("andando-"+(pair+1));yield return 5;
     Debug.Log("RC13 controle contínuo "+(pair+1));
    }else{
    if(Arg("-story181")&&pair==1){
     for(int i=0;i<170&&Read<float>(film,"settle")<.85f&&!film.Playing;i++)yield return 1;
     Assert(!film.Playing&&Read<float>(film,"settle")>=.85f,"Pausa antes do corte");
     yield return K.Tab;yield return 8;
     Assert(Notebook107.IsOpen&&!film.Playing&&Read<float>(film,"settle")==0,"Suspender passagem");
     yield return K.Escape;yield return 10;
     Assert(!film.Playing,"Volta ao controle antes da passagem");
     Debug.Log("RC181 caderno interrompe a espera do capítulo 3");
     if(detour){
      for(int i=0;i<50&&Campaign163.Pending&&!film.Playing;i++)yield return 1;
      Assert(!film.Playing&&!Campaign163.Pending,"Salvar antes do corte");
      Campaign163.Scan();
      var hold=Campaign163.Slot(0);
      Assert(hold!=null&&hold.nextFilm==2&&hold.chapter==2&&hold.evidence.Length==4&&
        !Campaign163.Recovered(0)&&!hold.completed,"Disco aguarda capítulo 3");
      typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
      menu.SendMessage("Load");yield return 12;
      Assert(!film.Playing&&inv.Total==4&&visitor.enabled&&Read<int>(film,"next")==2,"Recuperar pausa de capítulo");
      Debug.Log("RC181 reabertura com quatro pistas antes do terceiro filme");
     }
    }
    if(Arg("-story181")&&pair==1){yield return 12;yield return K.Enter;}
    bool fade181=false;
    for(int n=0;n<500&&!film.Playing;n++){
     if(n>0&&n%45==0&&Read<float>(film,"settle")==0)yield return K.Enter;
     if(Arg("-story181")&&!fade181&&Read<float>(film,"settle")>1.5f){
      fade181=true;
      if(pair==2)Frame("espera");
     }
     yield return 2;
    }
    Assert(film.ActiveSequence==pair+1,"Cena esperada "+(pair+1)+" real="+film.ActiveSequence);
    var roll=Film(pair+1);while(roll.MoveNext())yield return roll.Current;
    }
    Debug.Log(FormattableString.Invariant($"RC13 trecho={pair+1} real={Time.realtimeSinceStartupAsDouble-since13:F3} campo={field13}"));
    for(int n=0;n<420&&Campaign163.Pending;n++)yield return 2;
    var slot=Campaign163.Slot(0);
    Debug.Log($"RC168 passagem {pair+1} acervo={inv.Total} salvo={slot?.evidence.Length} filme={slot?.nextFilm} pendente={Campaign163.Pending} ponto={visitor.transform.position}");
    Assert(!Campaign163.Pending&&slot!=null&&Campaign163.EvidenceMask(slot)==mask&&slot.nextFilm==pair+2&&slot.completed==(pair==7),"Checkpoint "+pair);
    if(Arg("-beta177")){
     // Go through the disk scan, not the already populated in-memory record.
     int destination=inv.Destination(),notes=StoryEvents1211.Recorded;
     int photographs=Campaign163.Photos().Count(),last=inv.Latest;
     int reply=Campaign163.GetInt("Colares.Hull174");
     int previousTerms=Campaign163.GetInt(Decisions17);
     Campaign163.Scan();
     typeof(Menu16).GetField("chosen",Hidden).SetValue(menu,0);
     menu.SendMessage("Load");yield return 21;
     CheckImage(eye,"retomada "+(pair+1));
     var restored=Campaign163.Slot(0);
     Assert(Campaign163.Active==0&&restored!=null&&!Campaign163.Recovered(0)&&
      restored.utc==slot.utc&&Campaign163.EvidenceMask(restored)==mask,"Reler arquivo "+pair);
     Assert(visitor.enabled&&motor.enabled&&!film.Playing&&Read<int>(film,"next")==pair+2&&
      inv.Total==slot.evidence.Length&&inv.Latest==last&&inv.Destination()==destination,"Retomar campanha "+pair);
     Assert(Campaign163.Photos().Count()==photographs&&StoryEvents1211.Recorded==notes&&
      Campaign163.GetInt("Colares.Hull174")==reply&&!StoryEvents1211.Active,"Repetição de evento "+pair);
     if(Arg("-print17")){
      Assert(Campaign163.GetInt(Decisions17)==previousTerms,"Recuperar a decisão de entrevista");
      Debug.Log($"RC17 disco capítulo={pair+1} acordo={previousTerms} evidências={inv.Total}");
      if(pair==7)CopyCheck17(field13,"checkpoint");
     }
     Debug.Log($"RC177 disco {pair+1} acervo={inv.Total} destino={destination} fotos={photographs} notas={notes} próximoFilme={pair+2}");
     Frame("restaurado-"+(pair+1));yield return 4;
    }
    if(pair==1){
     Pose(new(0,.11f,-75),new(0,1.52f,-66));yield return 12;Frame("escuro");yield return 4;
     var night=Measure("noite");while(night.MoveNext())yield return night.Current;
     yield return K.F;yield return 32;Assert(torch.enabled,"Luz da noite");Frame("feixe");yield return 4;
     var beam=Measure("lanterna");while(beam.MoveNext())yield return beam.Current;
    }
    if(Arg("-desk15")&&pair==6){
     CheckRoll15();
     var notes15=Desk15(3);while(notes15.MoveNext())yield return notes15.Current;
    }
    if(!field13&&pair==6&&Arg("-quests179")){
     var visits=Favours179();while(visits.MoveNext())yield return visits.Current;
    }
    if(field13)Assert(Campaign163.GetInt("Colares.FieldRoute13")==((2<<pair)-1),"Conclusões salvas "+pair);
    if(pair==7&&Arg("-quests179")){
     Assert(Campaign163.GetInt("Colares.Requests179")==voices13&&Campaign163.GetInt("Colares.Replies179")==voices13,"Restaurar pedidos");
     if(Arg("-story181"))Assert(Campaign163.GetInt("Colares.Private181")==voices13&&Campaign163.GetInt("Colares.Reader181")== (field13?1:6),"Preservar seis relatos no epílogo");
     Debug.Log($"RC13 pedidos preservados no epílogo={voices13}");
    }
    if(pair==5){
     Pose(new(190.5f,.6f,8),new(209,1.4f,8));yield return 18;Frame("ponte");yield return 4;
     var bridge=Measure("ponte");while(bridge.MoveNext())yield return bridge.Current;
    }
   }
   Assert(Campaign163.GetInt("Colares.Edition164")==headline+1&&inv.Total==expected13,"Matéria publicada");
   Debug.Log($"RC168 edição {headline+1} desvio={detour}");
   Frame("retorno");yield return 5;
   if(Arg("-horror173")&&!Arg("-before173")&&!detour)Assert(StoryEvents1211.Recorded==(field13?127:255),"Conclusões de campo");
   Debug.Log("RC168 campanha completa por E, 8 passagens e epílogo");
  }
 }
}
