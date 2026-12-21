using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Colares {
 public enum Cmd { Forward, Left, Back, Right, Run, Use, Torch, Bag, Book, Map, Camera, Tune, Goal, Skip, Stats,
                   Close, Confirm, Up, Down, Previous, Next, Shutter, Look }

 // One enabled map for the village and the menus. Bindings are stored by action name,
 // independent of generated Input System GUIDs and the campaign save.
 public static class Controls159 {
  static readonly (string title,Key key)[] defaults={
   ("Avançar",Key.W),("Esquerda",Key.A),("Recuar",Key.S),("Direita",Key.D),
   ("Correr para a frente",Key.LeftShift),("Interagir / conversar",Key.E),("Lanterna",Key.F),
   ("Inventário",Key.I),("Caderno e fotos",Key.Tab),("Mapa de locais",Key.M),("Câmera",Key.P),
   ("Sintonizar rádio",Key.T),("Objetivo",Key.F7),("Avançar cena",Key.Space),("Desempenho",Key.F10),
   ("Voltar / pausa",Key.Escape),("Confirmar",Key.Enter),("Acima",Key.UpArrow),("Abaixo",Key.DownArrow),
   ("Anterior",Key.LeftArrow),("Seguinte",Key.RightArrow)
  };
  public const int Editable=(int)Cmd.Close;
  const string Prefix="Colares.Binding.";
  static InputActionMap map;
  static InputAction[] actions;
  static Key[] keys;
  static string[] labels;
  static int muted=-1;
  public static int Listening {get;private set;}=-1;
  public static string Feedback {get;private set;}="";
  public static int TextPt(int size)=>Mathf.RoundToInt(size*TextScale);
  public static float TextScale {get;private set;}=1;
  public static bool Reduced {get;private set;}
  public static void Accessibility(float size,bool reduced){
   TextScale=Mathf.Clamp(size,1,1.4f);Reduced=reduced;
   PlayerPrefs.SetFloat("Colares.TextSize",TextScale);
   PlayerPrefs.SetInt("Colares.Reduced",reduced?1:0);
  }
  static string PathFor(Key key)=>"<Keyboard>/"+(Keyboard.current?[key]?.name??key.ToString());
  public static string Title(Cmd cmd)=>defaults[(int)cmd].title;
  static string Format(Key k)=>k switch {
   Key.LeftShift=>"Shift esq.", Key.RightShift=>"Shift dir.",Key.Space=>"Espaço", Key.Escape=>"Esc",
   Key.LeftCtrl=>"Ctrl esq.",Key.RightCtrl=>"Ctrl dir.",Key.UpArrow=>"↑",Key.DownArrow=>"↓",Key.LeftArrow=>"←",Key.RightArrow=>"→",
   _=>Keyboard.current?[k]?.displayName?.ToUpperInvariant()??k.ToString()
  };
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  public static void Reload(){
   map?.Dispose();
   muted=-1;Cancel();
   TextScale=Mathf.Clamp(PlayerPrefs.GetFloat("Colares.TextSize",1),1,1.4f);
   Reduced=PlayerPrefs.GetInt("Colares.Reduced",0)==1;
   map=new InputActionMap("Colares");
   actions=new InputAction[(int)Cmd.Look+1];
   keys=new Key[defaults.Length];
   labels=new string[actions.Length];
   bool valid=true;
   for(int i=0;i<keys.Length;i++){
    Cmd id=(Cmd)i;
    actions[i]=map.AddAction(id.ToString(),InputActionType.Button,PathFor(defaults[i].key));
    Key key=keys[i]=i<Editable?(Key)PlayerPrefs.GetInt(Prefix+id,(int)defaults[i].key):defaults[i].key;
    if((i<Editable&&!Allowed(key))||Array.IndexOf(keys,key,0,i)>=0)valid=false;
   }
   actions[(int)Cmd.Shutter]=map.AddAction("Shutter",InputActionType.Button,"<Mouse>/leftButton");
   actions[(int)Cmd.Look]=map.AddAction("Look",InputActionType.Value,"<Mouse>/delta");
   labels[(int)Cmd.Shutter]="Clique esquerdo";labels[(int)Cmd.Look]="Mouse";
   for(int i=0;i<keys.Length;i++){
    if(!valid)keys[i]=defaults[i].key;
    if(keys[i]!=defaults[i].key)actions[i].ApplyBindingOverride(0,PathFor(keys[i]));
    labels[i]=Format(keys[i]);
   }
   map.Enable();
  }
  static bool Allowed(Key key){
   if(key==Key.None||!Enum.IsDefined(typeof(Key),key)||key==Key.LeftMeta||key==Key.RightMeta||
      key==Key.LeftAlt||key==Key.RightAlt||key==Key.PrintScreen)return false;
   // Exclude synthetic and missing controls without assuming a particular keyboard layout.
   var kb=Keyboard.current;
   if(kb==null)return true;
   foreach(var button in kb.allKeys)if(button.keyCode==key)return true;
   return false;
  }
  public static string Label(Cmd id)=>labels[(int)id];
  public static Key Binding(Cmd id)=>keys[(int)id];
  static bool Live=>Listening<0&&muted!=Time.frameCount;
  public static bool Tap(Cmd id)=>Live&&actions[(int)id].WasPressedThisFrame();
  public static bool Held(Cmd id)=>Live&&actions[(int)id].IsPressed();
  public static Vector2 Look=>Live?actions[(int)Cmd.Look].ReadValue<Vector2>():Vector2.zero;
  public static bool Available(Cmd cmd,Key key){
   int owner=Array.IndexOf(keys,key);
   return (int)cmd<Editable&&Allowed(key)&&(owner<0||owner==(int)cmd);
  }
  public static void Begin(Cmd cmd){
   if((int)cmd>=Editable)return;
   Listening=(int)cmd;Feedback="";muted=Time.frameCount;
  }
  public static void Cancel(){Listening=-1;Feedback="";}
  public static void Reset(){
   for(int i=0;i<Editable;i++)PlayerPrefs.DeleteKey(Prefix+(Cmd)i);
   PlayerPrefs.Save();Reload();muted=Time.frameCount;Feedback="Controles padrão restaurados.";
  }
  // Raw events are used only to choose a new binding. No gameplay action sees that press.
  public static void Listen(){
   if(Listening<0||muted==Time.frameCount)return;
   muted=Time.frameCount;
   var kb=Keyboard.current;if(kb==null)return;
   if(kb.escapeKey.wasPressedThisFrame){Cancel();return;}
   foreach(var button in kb.allKeys){
    if(!button.wasPressedThisFrame)continue;
    Key k=button.keyCode;
    if(!Allowed(k)){Feedback="Tecla reservada pelo sistema.";return;}
    int owner=Array.IndexOf(keys,k);
    if(!Available((Cmd)Listening,k)){Feedback=Format(k)+" já está em uso • "+defaults[owner].title;return;}
    int i=Listening;
    actions[i].ApplyBindingOverride(0,PathFor(k));
    keys[i]=k;labels[i]=Format(k);
    PlayerPrefs.SetInt(Prefix+(Cmd)i,(int)k);
    PlayerPrefs.Save();
    Cancel();Feedback=defaults[i].title+"   /   "+labels[i];
    return;
   }
  }
 }
}
