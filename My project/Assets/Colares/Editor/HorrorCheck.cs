using System.Collections;
using System.Reflection;
using UnityEngine;
using K=UnityEngine.InputSystem.Key;

namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static bool monitorHorror;
  static int sampleFrame=-1,scenes,talks,notes,papers,views,afterTalk,intersections;
  static float talkingUntil;
  static void WatchHorror(){
   if(sampleFrame==Time.frameCount)return;
   sampleFrame=Time.frameCount;
   bool movie=film&&film.Playing,talk=VillageDialogue10.Speaking;
   bool reading=FieldArchive134.IsOpen||OptionalArchive68.IsOpen||Notebook107.IsOpen;
   bool aiming=PhotoArchive45.UsingCamera;
   if(movie)scenes++;
   if(talk){talks++;talkingUntil=Time.time+10;}
   if(reading)notes++;
   bool pickup=Investigation11.LastCollectionFrame>=Time.frameCount-1;
   if(pickup)papers++;
   if(aiming)views++;
   bool cooldown=!talk&&Time.time<talkingUntil;
   if(cooldown)afterTalk++;
   // A light already being photographed may finish. A new automatic encounter
   // is forbidden in the viewfinder during the required story photograph.
   if(AnomalyDirector.Active&&(talk||movie||reading||pickup||cooldown||aiming))intersections++;
  }
  static void ReportHorror(){
   Debug.Log($"DH amostras filme={scenes} fala={talks} leitura={notes} coleta={papers} câmera={views} pós-fala={afterTalk} conflitos={intersections}");
   Assert(scenes>0&&talks>0&&notes>0&&papers>0&&views>0&&afterTalk>0&&intersections==0,"Prioridade das interações na história");
  }
  // Exercise actual drafts, keyboard input, discard, apply and reload in the QA profile.
  static IEnumerator HorrorMenu(Menu16 menu){
   Assert(ControlsSession&&Application.productName=="ControlsQA159","Preferências isoladas");
   const BindingFlags stat=BindingFlags.Static|BindingFlags.NonPublic;
   var type=typeof(Menu16);
   var surprise=Director.GetProperty("Surprises",stat);
   int Stored()=>(int)surprise.GetValue(null);
   void Open(){
    menu.SendMessage("OpenOptions",false);
    menu.SendMessage("SwitchTab",4);
    type.GetField("selection",Hidden).SetValue(menu,12);
   }
   void Adjust(int row,int delta)=>type.GetMethod("Adjust",Hidden).Invoke(menu,new object[]{row,delta,-1f});
   int language=Lex.Language,prior=Stored();
   bool flashes=AmbientSound130.ReduceFlashes;
   Open();yield return 8;
   type.GetMethod("ReadOptions",Hidden).Invoke(menu,new object[]{true});
   Assert(Read<int>(menu,"surprises")==2,"Padrão original");
   yield return K.LeftArrow;yield return 7;
   Assert(Read<int>(menu,"surprises")==1&&Stored()==prior,"Prévia de redução");
   Frame("reduzida");yield return 4;
   yield return K.Escape;yield return 8;
   Assert(Read<int>(menu,"page")==1&&Stored()==prior,"Cancelar sem gravar");
   Open();yield return 6;
   for(int k=0;k<3&&Read<int>(menu,"surprises")!=0;k++)Adjust(12,-1);
   if(!Read<bool>(menu,"flash"))Adjust(3,1);
   for(int j=0;j<Lex.Codes.Length;j++){
    Lex.Select(j);yield return 5;
    Frame("acesso-"+Lex.Codes[j]);yield return 4;
   }
   Lex.Select(language);
   menu.SendMessage("Accept");yield return 8;
   Assert(Stored()==0&&PlayerPrefs.GetInt("Colares.Surpresas")==0&&AmbientSound130.ReduceFlashes,"Aplicar ambas as proteções");
   Director.GetMethod("ReadIntensity",stat).Invoke(null,null);
   Assert(Stored()==0,"Releitura da intensidade");
   var quiet=Director.GetMethod("QuietOnly",stat);
   int denied=0;
   for(int n=0;n<AnomalyDirector.Catalog.Length;n++)
    if((bool)quiet.Invoke(null,new object[]{n}))denied++;
   Assert(denied==12&&!(bool)quiet.Invoke(null,new object[]{48}),"Preservar foto e recusar surpresas");
   Open();yield return 6;yield return K.RightArrow;yield return 7;
   menu.SendMessage("Accept");yield return 6;
   float speed=(float)Director.GetMethod("Rate",stat).Invoke(null,new object[]{58});
   Assert(Stored()==1&&speed<1&&AmbientSound130.ReduceFlashes,"Redução independente dos clarões");
   Open();yield return 5;
   for(int k=0;k<3&&Read<int>(menu,"surprises")!=prior;k++)Adjust(12,1);
   if(Read<bool>(menu,"flash")!=flashes)Adjust(3,1);
   yield return 4;Frame("restaurada");yield return 4;
   menu.SendMessage("Accept");yield return 6;
   Assert(Stored()==prior&&AmbientSound130.ReduceFlashes==flashes,"Devolver configuração ao perfil");
   Debug.Log($"DH conforto línguas={Lex.Codes.Length} excluídos={denied} ritmo={speed:F2} padrão, cancelar, aplicar e reler OK");
   var control=Object.FindAnyObjectByType<AnomalyDirector>();
   var set=Director.GetMethod("SetPressure",Hidden);
   int expected=0;
   foreach(float t in new[]{.06f,.22f,.48f,.71f,.93f}){
    set.Invoke(control,new object[]{t});
    Debug.Log($"DH faixa entrada={t:F2} nível={AnomalyDirector.Intensity}");
    Assert((int)AnomalyDirector.Intensity==expected++,"Faixa de tensão");
    bool Allows(int n)=>(bool)Director.GetMethod("CanOffer",Hidden).Invoke(control,new object[]{n});
    if(expected==1)Assert(!Allows(49),"Calmaria");
    if(expected==2)Assert(Allows(49)&&Allows(52)&&!Allows(58),"Trapiche e rádio cedo, corredor depois");
    if(expected==3)Assert(!Allows(57),"Preservar a mata até a ameaça");
    if(expected==4&&prior!=0)Assert(Allows(57),"Abrir a mata");
   }
  }
 }
}
