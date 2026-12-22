using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace Colares {
 // The game can start offline. Read the packaged Unity String Tables directly;
 // only the original and the selected table have to be resident.
 public static class Lex {
  const string Pref="Colares.Locale", Path="Colares/Languages/";
  public static readonly string[] Codes={"pt-BR","en","es","fr","de","it","ru","zh-Hans","ja","ko"};
  public static readonly string[] Names={"Português (Brasil)","English","Español","Français","Deutsch","Italiano","Русский","简体中文","日本語","한국어"};
  public static int Language {get;private set;}
  public static bool First=>!PlayerPrefs.HasKey(Pref);
  static StringTable original,current;
  static readonly Dictionary<string,string> source=new();
  static readonly Dictionary<string,string> rendered=new();
  static readonly Dictionary<int,Font> fonts=new();
  public static bool Asian=>Language>=7;
  public static Font Face(int lang){
   int face=lang>=7?lang:0;
   if(fonts.TryGetValue(face,out var font)&&font)return font;
   string[] names=face switch{
    7=>new[]{"Microsoft YaHei","SimSun","Noto Sans SC","Arial"},
    8=>new[]{"Yu Gothic","Meiryo","MS Gothic","Noto Sans JP","Arial"},
    9=>new[]{"Malgun Gothic","Gulim","Noto Sans KR","Arial"},
    _=>new[]{"Segoe UI","Arial","Tahoma"}
   };
   return fonts[face]=Font.CreateDynamicFontFromOSFont(names,28);
  }
  public static int Detect(SystemLanguage system)=>system switch{
   SystemLanguage.English=>1,SystemLanguage.Spanish=>2,SystemLanguage.French=>3,
   SystemLanguage.German=>4,SystemLanguage.Italian=>5,SystemLanguage.Russian=>6,
   SystemLanguage.Chinese or SystemLanguage.ChineseSimplified or SystemLanguage.ChineseTraditional=>7,
   SystemLanguage.Japanese=>8,SystemLanguage.Korean=>9,_=>0
  };
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
  public static void Load(){
   original=Resources.Load<StringTable>(Path+Codes[0]);
   if(!original){Debug.LogError("Colares: missing pt-BR StringTable");return;}
   source.Clear();
   foreach(var pair in original){
    var e=pair.Value;
    if(!source.ContainsKey(e.LocalizedValue)||e.Key.StartsWith("Scene.",StringComparison.Ordinal))source[e.LocalizedValue]=e.Key;
   }
   Select(Array.IndexOf(Codes,PlayerPrefs.GetString(Pref,Codes[Detect(Application.systemLanguage)])));
  }
  public static void Select(int index,bool save=false){
   if(index<0||index>=Codes.Length)index=0;
   current=index==0?original:Resources.Load<StringTable>(Path+Codes[index]);
   Language=current?index:0;
   rendered.Clear();
   if(save){PlayerPrefs.SetString(Pref,Codes[Language]);PlayerPrefs.Save();}
  }
  internal static void DeviceChanged()=>rendered.Clear();
  public static string T(string id){
   string text=current?current.GetEntry(id)?.LocalizedValue:null;
   if(string.IsNullOrWhiteSpace(text))text=original?original.GetEntry(id)?.LocalizedValue:null;
   return text!=null&&text.Contains("{back}")?text.Replace("{back}",Controls159.Label(Cmd.Close)):text??id;
  }
  // Deferred references keep static dialogue, notebook and cinematic arrays independent
  // of startup order. Resolve after composition, before measuring or drawing text.
  const char Mark='\u001f';
  public static string Key(string id)=>Mark+id+Mark;
  public static string Scene(string text)=>text!=null&&source.TryGetValue(text,out var id)?T(id):text;
  public static string Show(string text){
   if(string.IsNullOrEmpty(text))return text??"";
   int start=text.IndexOf(Mark);
   if(start<0)return Scene(text);
   if(rendered.TryGetValue(text,out var ready))return ready;
   var s=new StringBuilder(text.Length+32);
   int offset=0;
   while(start>=0){
    int end=text.IndexOf(Mark,start+1);if(end<0)break;
    s.Append(text,offset,start-offset);
    s.Append(T(text.Substring(start+1,end-start-1)));
    offset=end+1;start=text.IndexOf(Mark,offset);
   }
   s.Append(text,offset,text.Length-offset);
   if(rendered.Count>1536)rendered.Clear();
   return rendered[text]=s.ToString();
  }
  public static void Box(Rect r,string value)=>GUI.Box(r,Show(value),Style(GUI.skin.box));
  public static bool Click(Rect r,string value)=>GUI.Button(r,Show(value),Style(GUI.skin.button));
  public static void Document(string original,GUIStyle style){
   Line(original,style);
   if(Language==0||string.IsNullOrEmpty(original))return;
   var note=new GUIStyle(style){font=Face(0),fontStyle=FontStyle.Italic,fontSize=Math.Max(13,style.fontSize-2)};
   GUILayout.Space(6);
   string pt=original;
   if(original.Length>=3&&original[0]==Mark&&original[^1]==Mark)
    pt=Lex.original.GetEntry(original.Substring(1,original.Length-2))?.LocalizedValue??original;
   if(pt!=Show(original))GUILayout.Label(T("Menu.original")+"\n"+pt,Style(note));
  }
  public static GUIContent Content(string text)=>new GUIContent(Show(text));
  public static GUIStyle Style(GUIStyle style){
   if(!Asian)return style;
   var f=Face(Language);
   return style.font==f?style:new GUIStyle(style){font=f,wordWrap=true};
  }
  public static void Label(Rect r,string text,GUIStyle style=null){
   string value=Show(text);
   var use=Style(style??GUI.skin.label);
   if(Language!=0&&value.Length>0&&use.fontSize>12&&r.width>0&&use.CalcHeight(new GUIContent(value),r.width)>r.height+1){
    use=new GUIStyle(use){wordWrap=true};
    var c=new GUIContent(value);
    while(use.fontSize>12&&use.CalcHeight(c,r.width)>r.height+1)use.fontSize--;
   }
   GUI.Label(r,value,use);
  }
  public static void Line(string text,GUIStyle style,params GUILayoutOption[] options)=>GUILayout.Label(Show(text),Style(style),options);
  public static void Line(string text,params GUILayoutOption[] options)=>Line(text,GUI.skin.label,options);
  public static bool Button(string text,GUIStyle style,params GUILayoutOption[] options)=>GUILayout.Button(Show(text),Style(style),options);
  public static bool Button(string text,params GUILayoutOption[] options)=>Button(text,GUI.skin.button,options);
  public static int Tabs(int selected,string[] labels,GUIStyle style,params GUILayoutOption[] options){
   var words=Array.ConvertAll(labels,Show);
   var fit=new GUIStyle(Style(style)){wordWrap=false};
   float w=(Mathf.Min(Screen.width-32,1030)-78)/words.Length;
   foreach(string word in words){
    var c=new GUIContent(word);
    while(fit.fontSize>10&&fit.CalcSize(c).x>w)fit.fontSize--;
   }
   return GUILayout.Toolbar(selected,words,fit,options);
  }
 }
}
