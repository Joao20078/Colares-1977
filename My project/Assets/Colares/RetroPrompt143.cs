using UnityEngine;
namespace Colares {
public static class RetroPrompt143 {
 static Font font;
 public static GUIStyle Style(int size,Color color){if(!font)font=Font.CreateDynamicFontFromOSFont(new[]{"Consolas","Courier New","Arial"},size);var s=new GUIStyle(Lex.Style(GUI.skin.label)){font=Lex.Asian?Lex.Face(Lex.Language):font,fontSize=size,fontStyle=FontStyle.Bold,wordWrap=true};s.normal.textColor=color;return s;}
 public static void Ink(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 public static void Draw(string key,string action){int size=Controls159.TextPt(Mathf.Clamp(Screen.height/35,14,24));float x=Screen.width*.035f,y=Screen.height*.90f;var s=Style(size,Color.white);var k=new GUIStyle(s){alignment=TextAnchor.MiddleCenter};float b=Mathf.Max(size+10,k.CalcSize(Lex.Content(key)).x+14),h=size+10;if(Controls159.Contrast){
  float w=Mathf.Min(Screen.width-x-b-24,s.CalcSize(Lex.Content(action)).x+20);
  float box=Mathf.Max(h,s.CalcHeight(Lex.Content(action),w)+14);
  y=Mathf.Min(y,Screen.height-box-13);
  Ink(new Rect(x-6,y-4,b+w+26,box+8),Color.black);
  Ink(new Rect(x,y,b,box),new Color(1,.83f,.48f));k.normal.textColor=Color.black;
  Lex.Label(new Rect(x,y,b,box),key,k);
  s.alignment=TextAnchor.MiddleLeft;Lex.Label(new Rect(x+b+12,y,w,box),action,s);return;
 }
 float line=Mathf.Min(Screen.width-x-b-37,s.CalcSize(Lex.Content(action)).x+15);
 float rows=Mathf.Max(h,s.CalcHeight(Lex.Content(action),line)+6);
 y=Mathf.Min(y,Screen.height-rows-15);
 Ink(new Rect(x-6,y-4,b+line+25,rows+8),new Color(.086f,.069f,.044f,.92f));
 Ink(new Rect(x,y,b,rows),Folio176.Tea);k.normal.textColor=Folio176.Coal;
 s.normal.textColor=new(.985f,.92f,.81f);s.alignment=TextAnchor.MiddleLeft;
 Lex.Label(new Rect(x,y,b,rows),key,k);Lex.Label(new Rect(x+b+10,y,line,rows),action,s);}
}
}