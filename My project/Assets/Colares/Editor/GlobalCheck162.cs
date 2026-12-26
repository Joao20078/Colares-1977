using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem.LowLevel;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using K=UnityEngine.InputSystem.Key;
namespace Colares.EditorTools {
 public static partial class DayCheck159 {
  static readonly string[] category={"video","audio","controls","game","access","language"};
  static void PanelSize(Menu16 menu,int w,int h,string name){
   var surface=Read<Canvas>(menu,"screen");
   var c=new GameObject("Canvas QA").AddComponent<Camera>();c.enabled=false;c.orthographic=true;
   c.cullingMask=1<<surface.gameObject.layer;c.clearFlags=CameraClearFlags.SolidColor;
   c.transform.position=new Vector3(0,5000,0);c.farClipPlane=110;
   var rt=RenderTexture.GetTemporary(w,h,24);
   var prior=RenderTexture.active;
   var pixels=new Texture2D(w,h,TextureFormat.RGB24,false);
   try{
    c.targetTexture=rt;surface.renderMode=RenderMode.ScreenSpaceCamera;surface.worldCamera=c;surface.planeDistance=1;
    menu.SendMessage("Present");Canvas.ForceUpdateCanvases();c.Render();
    RenderTexture.active=rt;pixels.ReadPixels(new Rect(0,0,w,h),0,0);pixels.Apply();
    string path=Arg("-correct169")?"QA/Screenshots/Corretiva169/Modos/":"QA/Screenshots/Global/After/";
    Directory.CreateDirectory(path);
    if(Arg("-ui176"))path=InterfaceFolder;
    if(Arg("-beta177"))path=BetaFolder;
    if(Arg("-stability184"))path="QA/Screenshots/Stability184/Opcoes/";
    if(Arg("-release185"))path="QA/Screenshots/Release185/Menus/";
    Directory.CreateDirectory(path);
    File.WriteAllBytes(path+name+w+"x"+h+".png",pixels.EncodeToPNG());
    InspectType(menu,name+w);
   }finally{
    surface.worldCamera=null;surface.renderMode=RenderMode.ScreenSpaceOverlay;
    RenderTexture.active=prior;c.targetTexture=null;RenderTexture.ReleaseTemporary(rt);
    Object.Destroy(pixels);Object.Destroy(c.gameObject);menu.SendMessage("Present");
   }
  }
  static void InspectType(Menu16 menu,string label){
   var t=Read<Canvas>(menu,"screen").GetComponentsInChildren<Text>().Where(g=>g.enabled&&g.text.Length>0).ToArray();
   Assert(t.Length>0,"Canvas "+label);
   foreach(var g in t){
    if(g.text.Contains('\u001f'))throw new InvalidDataException("Unresolved "+label);
    if(g.cachedTextGenerator.characterCountVisible<g.text.TrimEnd().Length-1)
     Debug.LogWarning("RC162 verificar largura "+label+" "+g.text);
   }
  }
  static IEnumerator International(Menu16 menu){
   Time.captureDeltaTime=1f/24;
   PlayerPrefs.DeleteKey("Colares.Locale");Lex.Load();
   typeof(Menu16).GetField("elapsed",Hidden).SetValue(menu,0f);
   typeof(Menu16).GetField("splash",Hidden).SetValue(menu,true);
   yield return 26;Frame("studio");yield return 6;
   for(int i=0;i<140&&Read<bool>(menu,"splash");i++)yield return 0;
   yield return 12;
   Assert(Read<int>(menu,"page")==6,"Primeiro idioma");
   Frame("first");yield return 5;
   yield return K.Enter;
   Assert(!Lex.First,"Salvar idioma");
   Lex.Select(0,true);
   Atlas162.Check();
   Debug.Log("RC162 first OK");
   for(int i=0;i<10;i++){
    Lex.Select(i);yield return 12;
    InspectType(menu,Lex.Codes[i]);Frame("menu-"+Lex.Codes[i]);yield return 4;
   }
   Lex.Select(0,true);
   yield return K.DownArrow;yield return K.DownArrow;yield return K.Enter;yield return 16;
   Assert(Read<int>(menu,"page")==3,"Configurações");
   float initial=Read<float>(menu,"grain");
   menu.SendMessage("VideoLeaf",1);yield return 4;
   var slider=Read<List<(Rect,int,int)>>(menu,"targets").Single(t=>t.Item2==9&&t.Item3==2).Item1;
   var pos=new Vector2(slider.x+.72f*slider.width,slider.center.y)*Read<float>(menu,"unit");
   pos.y=Screen.height-pos.y;
   InputSystem.QueueStateEvent(mouse,new MouseState{position=pos}.WithButton(MouseButton.Left));yield return 3;
   InputSystem.QueueStateEvent(mouse,new MouseState{position=pos});yield return 3;
   Assert(Mathf.Abs(Read<float>(menu,"grain")-.72f)<.025f,"Controle de grão com mouse");
   yield return K.Escape;yield return 3;
   Assert(Mathf.Abs(Read<float>(menu,"grain")-initial)<.001f,"Cancelar grão");
   yield return K.Enter;yield return K.UpArrow;yield return K.Enter;
   Assert(Mathf.Abs(Read<float>(menu,"grain")-.15f)<.001f,"Restaurar padrões");
   yield return K.Escape;yield return K.Enter;yield return 12;
   Debug.Log("RC162 mouse, cancelar e padrões OK");
   for(int i=0;i<6;i++){
    Assert(Read<int>(menu,"tab")==i,"Aba "+i);
    InspectType(menu,category[i]);Frame(category[i]);yield return 4;
    Controls159.Accessibility(1.4f,false);
    for(int j=0;j<10;j++){
     Lex.Select(j);yield return 2;
     InspectType(menu,category[i]+"/"+Lex.Codes[j]);
    }
    Controls159.Accessibility(1,false);Lex.Select(0);
    if(i<5)yield return K.RightArrow;
   }
   yield return K.DownArrow;yield return K.DownArrow;yield return K.Enter;yield return 5;
   Verify(Lex.Language==1,"Prévia do idioma");
   yield return K.Escape;yield return 6;
   Verify(Lex.Language==0&&Read<int>(menu,"page")==1,"Cancelar idioma");
   yield return K.Enter;yield return 16;
   foreach(var res in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(2560,1440),new Vector2Int(3440,1440)}){
    PanelSize(menu,res.x,res.y,"panel");
   }
   yield return K.Escape;yield return K.DownArrow;yield return K.Enter;yield return 14;
   Frame("credits");yield return 5;yield return K.Escape;
   yield return K.DownArrow;yield return K.Enter;yield return 7;
   Frame("confirm");yield return 5;yield return K.Escape;
   yield return K.DownArrow;yield return K.Enter;
   yield return K.Enter;
   if(Read<int>(menu,"confirmation")!=0){yield return K.LeftArrow;yield return K.Enter;}
   Frame("loading");yield return 4;
   for(int i=0;i<130&&!film.Playing;i++)yield return 0;
   Assert(film.Playing,"Nova partida");
   yield return K.Space;yield return 42;yield return K.Escape;yield return 23;
   Assert(!film.Playing&&visitor.enabled,"Controle de Miguel");
   Debug.Log("RC162 chegada "+visitor.transform.position+" olho "+InteractionFocus120.View().transform.position);
   Frame("arrival");yield return 5;
   Debug.Log($"RC163 arrival active={Campaign163.Active} pending={Campaign163.Pending} grounded={visitor.GetComponent<CharacterController>().isGrounded} data={Campaign163.Slot(Campaign163.Active)?.chapter}");
   yield return K.Escape;yield return 15;Frame("pause");yield return 4;
   for(int i=0;i<3;i++)yield return K.DownArrow;
   yield return K.Enter;yield return K.LeftArrow;
   yield return K.DownArrow;yield return K.DownArrow;yield return K.Enter;
   yield return K.UpArrow;yield return K.UpArrow;yield return K.UpArrow;yield return K.LeftArrow;
   yield return K.LeftArrow;yield return K.Enter;yield return 12;
   Lex.Load();
   Assert(Lex.Language==1&&Read<int>(menu,"page")==2,"Idioma aplicado em pausa");
   Frame("pause-en");yield return 5;
   yield return K.Escape;yield return 9;
   Frame("arrival-en");yield return 4;yield return K.Tab;yield return 9;
   Assert(Notebook107.IsOpen,"Caderno em jogo");
   for(int i=0;i<10;i++){
    Lex.Select(i);yield return 5;Frame("book-"+Lex.Codes[i]);yield return 4;
   }
   yield return K.Escape;
   inv.RestoreMask(1);Lex.Select(1);
   for(int j=0;j<inv.Length;j++){
    var pt=inv.Text(j);
    Assert(!string.IsNullOrWhiteSpace(pt)&&Lex.Show(pt)!=pt,"Tradução da pista "+j);
   }
   yield return K.Tab;yield return 6;yield return K.E;yield return 8;
   Assert(Notebook107.IsOpen&&Read<int>(Object.FindAnyObjectByType<Notebook107>(),"selected")==0,"Documento 1");
   Frame("document-en");yield return 5;
   Lex.Select(8);yield return 7;Frame("document-ja");yield return 4;
   yield return K.Escape;
   Lex.Select(0,true);
   Debug.Log("RC162 idioma na partida, caderno, troca e retorno OK");
  }
 }
}
