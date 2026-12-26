using System.Collections;
using System.Linq;
using UnityEngine;
using K=UnityEngine.InputSystem.Key;
using System.Reflection;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static void Listen18(string where){
   var active=Object.FindObjectsByType<AudioSource>();
   var mix=Maximum();
   var audible=active.Where(s=>s.isPlaying&&s.volume>.0001f).Select(s=>(s.name,level:Maximum(s))).Where(p=>p.level>.00001f).ToArray();
   Debug.Log(System.FormattableString.Invariant($"RC18 som {where} ouvinte={mix:F5} fontes={audible.Length} ")+string.Join(" ",audible.Select(s=>s.name+"="+s.level.ToString("F4",System.Globalization.CultureInfo.InvariantCulture))));
  }
  static IEnumerator Atlas18(){
   var display=typeof(Menu16).Assembly.GetType("Colares.View176");
   var active=display.GetProperty("Active");
   var original=active.GetValue(null);
   var draft=active.GetValue(null);
   var flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
   var type=typeof(UnityEditor.EditorWindow).Assembly.GetType("UnityEditor.GameView");
   var view=Resources.FindObjectsOfTypeAll(type).First();
   var size=type.GetProperty("selectedSizeIndex",flags);
   var all=type.Assembly.GetType("UnityEditor.GameViewSizes");
   var sizes=all.BaseType.GetProperty("instance",BindingFlags.Public|BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
   var group=all.GetProperty("currentGroup",flags).GetValue(sizes);
   int count=(int)group.GetType().GetMethod("GetTotalCount",flags).Invoke(group,null);
   var get=group.GetType().GetMethod("GetGameViewSize",flags);
   var old=size.GetValue(view);
   var scene=typeof(Cinematic15);
   try{
    display.GetField("captionScale").SetValue(draft,1.6f);
    display.GetField("readingSpeed").SetValue(draft,.5f);
    display.GetField("holdLine").SetValue(draft,true);
    active.SetValue(null,draft);
    Time.captureDeltaTime=.1f;
    for(int i=0;i<410&&!Read<bool>(film,"readingPaused");i++)yield return 1;
    Assert(Read<bool>(film,"readingPaused")&&Read<bool>(film,"prologue"),"Espera de leitura");
    float when=Read<float>(film,"prologueTime");
    var lens=Read<Camera>(film,"cinematic");
    var at=lens.transform.position;
    int seen=0;
    for(int i=0;i<count;i++){
     var item=get.Invoke(group,new object[]{i});
     int Dim(string n)=>(int)item.GetType().GetProperty(n,flags).GetValue(item);
     int w=Dim("width"),h=Dim("height");
     Debug.Log($"RC18 preset {i} {w}x{h}");
     if(!(w==16&&h==10)&&!((w==1280&&h==720)||(w==1920&&h==1080)||(w==2560&&h==1440)||
          (w==1024&&h==768)||(w==1366&&h==768)||(w==2560&&h==1080)||(w==1280&&h==800)||(w==1920&&h==1200)))continue;
     size.SetValue(view,i);yield return 14;
     if(w==16){w=Screen.width;h=Screen.height;Assert(Mathf.Abs((float)w/h-1.6f)<.02f,"Aspecto 16:10");}
     Assert(Screen.width==w&&Screen.height==h,"Dimensão real do Game View");
     for(int lang=0;lang<Lex.Codes.Length;lang++){
      Lex.Select(lang);yield return 4;
      Assert(Read<float>(film,"prologueTime")==when&&at==lens.transform.position,"Manter o plano");
      var line=(string)scene.GetMethod("Caption",flags).Invoke(film,null);
      Assert(!string.IsNullOrWhiteSpace(Lex.Show(line)),"Legenda localizada");
      Frame($"inicio-{w}x{h}-{Lex.Codes[lang]}");yield return 4;
      seen++;
     }
    }
    Lex.Select(0);size.SetValue(view,old);yield return 6;
    Assert(seen>=10,"Conjunto de legendas");
    yield return K.RightArrow;yield return 5;
    Assert(!Read<bool>(film,"prologue")&&!Read<bool>(film,"readingPaused"),"Avanço manual");
    yield return K.E;yield return 4;
    float start=Read<float>(film,"elapsed");
    yield return 12;
    Assert(Read<bool>(film,"readingPaused")&&Read<float>(film,"elapsed")==start,"Pausa explícita");
    yield return K.E;yield return 5;Assert(Read<float>(film,"elapsed")>start,"Retomar");
    for(int i=0;i<460&&!Read<bool>(film,"readingPaused");i++)yield return 1;
    Assert(Read<bool>(film,"readingPaused")&&Read<int>(film,"beat")==0,"Primeira fala com relógio próprio");
    Frame("pausa-chegada");yield return 5;
    Debug.Log($"RC18 legendas={seen} pausa automática, manual, avanço e retorno OK");
   }finally{
    active.SetValue(null,original);size.SetValue(view,old);Time.captureDeltaTime=1f/30;Lex.Select(0);
   }
   yield return K.Escape;yield return 14;
   Assert(!film.Playing&&visitor.enabled,"Controle após pular");
  }
 }
}
