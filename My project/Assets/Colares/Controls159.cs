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
   (Lex.Key("Controls.0"),Key.W),(Lex.Key("Controls.1"),Key.A),(Lex.Key("Controls.2"),Key.S),(Lex.Key("Controls.3"),Key.D),
   (Lex.Key("Controls.4"),Key.LeftShift),(Lex.Key("Controls.5"),Key.E),(Lex.Key("Controls.6"),Key.F),
   (Lex.Key("Controls.7"),Key.I),(Lex.Key("Controls.8"),Key.Tab),(Lex.Key("Controls.9"),Key.M),(Lex.Key("Controls.10"),Key.P),
   (Lex.Key("Controls.11"),Key.T),(Lex.Key("Controls.12"),Key.F7),(Lex.Key("Controls.13"),Key.Space),(Lex.Key("Controls.14"),Key.F10),
   (Lex.Key("Controls.15"),Key.Escape),(Lex.Key("Controls.16"),Key.Enter),(Lex.Key("Controls.17"),Key.UpArrow),(Lex.Key("Controls.18"),Key.DownArrow),
   (Lex.Key("Controls.19"),Key.LeftArrow),(Lex.Key("Controls.20"),Key.RightArrow)
  };
  // F10 and -colaresBenchmark are opt-in outside the Editor.
  // Keep the enum order and saved action names stable across player and Editor.
#if UNITY_EDITOR || COLARES_DIAGNOSTICS
  public const int Editable=(int)Cmd.Close;
#else
  public const int Editable=(int)Cmd.Stats;
#endif
  const string Prefix="Colares.Binding.";
  static InputActionMap map;
  static InputAction[] actions;
  static InputAction walkStick,viewStick;
  static Gamepad pad;
  static bool sony;
  public static bool Pad=>pad!=null&&pad.added;
  public static string PadMenu=>sony?"Options":"Menu";
  public static float PadSpeed {get;private set;}
  public static bool Inverted {get;private set;}
  static readonly string[] padPaths={
   null,null,null,null,"leftStickPress","buttonSouth","buttonWest","buttonNorth","select","leftShoulder",
   "rightShoulder","dpad/right","dpad/up","leftTrigger","rightStickPress","buttonEast","buttonSouth",
   "dpad/up","dpad/down","dpad/left","dpad/right","rightTrigger"
  };
  static readonly string[] xbox={"LS ↑","LS ←","LS ↓","LS →","LS","A","X","Y","View","LB","RB","→","↑","LT","RS","B","A","↑","↓","←","→","RT","RS"};
  static readonly string[] playstation={"L ↑","L ←","L ↓","L →","L3","×","□","△","Share","L1","R1","→","↑","L2","R3","○","×","↑","↓","←","→","R2","R"};
  static void Device(InputAction.CallbackContext ctx){
   var next=ctx.control.device as Gamepad;
   if(next==pad)return;
   if((ctx.action==viewStick||ctx.action==walkStick||ctx.action==actions[(int)Cmd.Look])&&
      ctx.ReadValue<Vector2>().sqrMagnitude<(next==null?.25f:.04f))return;
   pad=next;
   sony=Pad&&(pad is UnityEngine.InputSystem.DualShock.DualShockGamepad||
    pad.layout.StartsWith("DualSense")||pad.layout.StartsWith("DualShock"));
   Lex.DeviceChanged();
  }
  static void OnDevice(InputDevice device,InputDeviceChange state){
   if(device==pad&&(state==InputDeviceChange.Disconnected||state==InputDeviceChange.Removed||state==InputDeviceChange.Disabled)){
    pad=null;Lex.DeviceChanged();
   }
  }
  internal static void GamepadOptions(float speed,bool invert){
   PadSpeed=Mathf.Clamp(speed,45,270);Inverted=invert;
   PlayerPrefs.SetFloat("Colares.PadSpeed",PadSpeed);PlayerPrefs.SetInt("Colares.InvertPad",invert?1:0);
  }
  internal static void Consume()=>muted=Time.frameCount;
  static Key[] keys;
  static string[] labels;
  static int muted=-1;
  public static int Listening {get;private set;}=-1;
  public static string Feedback {get;private set;}="";
  public static int TextPt(int size)=>Mathf.RoundToInt(size*TextScale);
  public static float TextScale {get;private set;}=1;
  public static bool ToggleRun {get;private set;}
  public static bool Contrast {get;private set;}
  internal static void Comfort(bool toggleRun,bool contrast){
   ToggleRun=toggleRun;Contrast=contrast;
   PlayerPrefs.SetInt("Colares.ToggleRun",toggleRun?1:0);
   PlayerPrefs.SetInt("Colares.Contrast",contrast?1:0);
  }
  internal static void RestoreOne(int i){
   if(!staging||i<0||i>=Editable)return;
   Key key=defaults[i].key;
   if(!Available((Cmd)i,key)){
    int owner=Array.IndexOf(keys,key);
    Feedback=owner>=0?Format(key)+Lex.T("Controls.34")+defaults[owner].title:Lex.T("Controls.33");
    return;
   }
   actions[i].ApplyBindingOverride(0,PathFor(key));
   keys[i]=key;labels[i]=Format(key);Feedback=defaults[i].title+"   /   "+labels[i];
   muted=Time.frameCount;
  }
  public static bool Reduced {get;private set;}
  public static void Accessibility(float size,bool reduced){
   TextScale=Mathf.Clamp(size,1,1.4f);Reduced=reduced;
   PlayerPrefs.SetFloat("Colares.TextSize",TextScale);
   PlayerPrefs.SetInt("Colares.Reduced",reduced?1:0);
  }
  static string PathFor(Key key)=>"<Keyboard>/"+(Keyboard.current?[key]?.name??key.ToString());
  public static string Title(Cmd cmd)=>defaults[(int)cmd].title;
  static string Format(Key k)=>k switch {
   Key.LeftShift=>Lex.Key("Controls.21"), Key.RightShift=>Lex.Key("Controls.22"),Key.Space=>Lex.Key("Controls.23"), Key.Escape=>"Esc",
   Key.LeftCtrl=>Lex.Key("Controls.25"),Key.RightCtrl=>Lex.Key("Controls.26"),Key.UpArrow=>"↑",Key.DownArrow=>"↓",Key.LeftArrow=>"←",Key.RightArrow=>"→",
   _=>Keyboard.current?[k]?.displayName?.ToUpperInvariant()??k.ToString()
  };
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  public static void Reload(){
   map?.Dispose();
   muted=-1;Cancel();
   TextScale=Mathf.Clamp(PlayerPrefs.GetFloat("Colares.TextSize",1),1,1.4f);
   ToggleRun=PlayerPrefs.GetInt("Colares.ToggleRun")==1;
   Contrast=PlayerPrefs.GetInt("Colares.Contrast")==1;
   Reduced=PlayerPrefs.GetInt("Colares.Reduced",0)==1;
   map=new InputActionMap("Colares");
   actions=new InputAction[(int)Cmd.Look+1];
   keys=new Key[defaults.Length];
   labels=new string[actions.Length];
   bool valid=true;
   for(int i=0;i<keys.Length;i++){
    Cmd id=(Cmd)i;
    if(id==Cmd.Stats&&i>=Editable){
     actions[i]=map.AddAction(id.ToString(),InputActionType.Button);
     continue;
    }
    actions[i]=map.AddAction(id.ToString(),InputActionType.Button,PathFor(defaults[i].key));
    Key key=keys[i]=i<Editable?(Key)PlayerPrefs.GetInt(Prefix+id,(int)defaults[i].key):defaults[i].key;
    if((i<Editable&&!Allowed(key))||Array.IndexOf(keys,key,0,i)>=0)valid=false;
   }
   actions[(int)Cmd.Shutter]=map.AddAction("Shutter",InputActionType.Button,"<Mouse>/leftButton");
   actions[(int)Cmd.Look]=map.AddAction("Look",InputActionType.Value,"<Mouse>/delta");
   labels[(int)Cmd.Shutter]=Lex.Key("Controls.30");labels[(int)Cmd.Look]=Lex.Key("Controls.31");
   for(int i=0;i<keys.Length;i++){
    if((Cmd)i==Cmd.Stats&&i>=Editable)continue;
    if(!valid)keys[i]=defaults[i].key;
    if(keys[i]!=defaults[i].key)actions[i].ApplyBindingOverride(0,PathFor(keys[i]));
    labels[i]=Format(keys[i]);
   }
   PadSpeed=Mathf.Clamp(PlayerPrefs.GetFloat("Colares.PadSpeed",150),45,270);
   Inverted=PlayerPrefs.GetInt("Colares.InvertPad")==1;
   walkStick=map.AddAction("WalkStick",InputActionType.Value,"<Gamepad>/leftStick");
   viewStick=map.AddAction("ViewStick",InputActionType.Value,"<Gamepad>/rightStick");
   for(int i=0;i<padPaths.Length;i++)if(padPaths[i]!=null&&((Cmd)i!=Cmd.Stats||i<Editable))actions[i].AddBinding("<Gamepad>/"+padPaths[i]);
   actions[(int)Cmd.Close].AddBinding("<Gamepad>/start");
   for(int i=0;i<4;i++)actions[(int)Cmd.Up+i].AddBinding("<Gamepad>/leftStick/"+padPaths[(int)Cmd.Up+i].Substring(5));
   foreach(var action in map.actions)action.performed+=Device;
   InputSystem.onDeviceChange-=OnDevice;InputSystem.onDeviceChange+=OnDevice;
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
  public static string Label(Cmd id)=>Pad?(sony?playstation:xbox)[(int)id]:labels[(int)id];
  public static Vector2 Movement=>!Live?Vector2.zero:Vector2.ClampMagnitude(walkStick.ReadValue<Vector2>()+
   new Vector2((Held(Cmd.Right)?1:0)-(Held(Cmd.Left)?1:0),(Held(Cmd.Forward)?1:0)-(Held(Cmd.Back)?1:0)),1);
  public static Vector2 Aim(float sensitivity){
   if(!Live)return Vector2.zero;
   Vector2 stick=viewStick.ReadValue<Vector2>();
   stick*=stick.magnitude*PadSpeed*Mathf.Min(.075f,Time.deltaTime);
   if(Inverted)stick.y=-stick.y;
   var mouseDelta=Look*sensitivity;
   if(View176.Active.invert)mouseDelta.y=-mouseDelta.y;
   return mouseDelta+stick;
  }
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
  static bool staging;
  internal static void Stage(){staging=true;}
  internal static void Commit(bool save){
   if(!staging)return;
   staging=false;
   if(save)for(int i=0;i<Editable;i++)PlayerPrefs.SetInt(Prefix+(Cmd)i,(int)keys[i]);
   Reload();muted=Time.frameCount;
  }
  public static void Reset(){
   if(staging){
    for(int i=0;i<Editable;i++){
     keys[i]=defaults[i].key;
     labels[i]=Format(keys[i]);
     actions[i].RemoveBindingOverride(0);
    }
    muted=Time.frameCount;Feedback=Lex.T("Controls.32");return;
   }
   for(int i=0;i<Editable;i++)PlayerPrefs.DeleteKey(Prefix+(Cmd)i);
   PlayerPrefs.Save();Reload();muted=Time.frameCount;Feedback=Lex.T("Controls.32");
  }
  // Raw events are used only to choose a new binding. No gameplay action sees that press.
  public static void Listen(){
   if(Listening<0||muted==Time.frameCount)return;
   muted=Time.frameCount;
   if(actions[(int)Cmd.Close].WasPressedThisFrame()){Cancel();return;}
   var kb=Keyboard.current;if(kb==null)return;
   if(kb.escapeKey.wasPressedThisFrame){Cancel();return;}
   foreach(var button in kb.allKeys){
    if(!button.wasPressedThisFrame)continue;
    Key k=button.keyCode;
    if(!Allowed(k)){Feedback=Lex.T("Controls.33");return;}
    int owner=Array.IndexOf(keys,k);
    if(!Available((Cmd)Listening,k)){Feedback=Format(k)+Lex.T("Controls.34")+defaults[owner].title;return;}
    int i=Listening;
    actions[i].ApplyBindingOverride(0,PathFor(k));
    keys[i]=k;labels[i]=Format(k);
    if(!staging){PlayerPrefs.SetInt(Prefix+(Cmd)i,(int)k);PlayerPrefs.Save();}
    Cancel();Feedback=defaults[i].title+"   /   "+labels[i];
    return;
   }
  }
 }
}
