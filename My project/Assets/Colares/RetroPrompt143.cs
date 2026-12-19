using UnityEngine;
namespace Colares {
public static class RetroPrompt143 {
 static Font font;
 public static GUIStyle Style(int size,Color color){if(!font)font=Font.CreateDynamicFontFromOSFont(new[]{"Consolas","Courier New","Arial"},size);var s=new GUIStyle(GUI.skin.label){font=font,fontSize=size,fontStyle=FontStyle.Bold,wordWrap=true};s.normal.textColor=color;return s;}
 public static void Ink(Rect r,Color c){var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 public static void Draw(string key,string action){int size=Mathf.Clamp(Screen.height/35,14,24);float x=Screen.width*.035f,y=Screen.height*.90f;var s=Style(size,Color.white);var k=new GUIStyle(s){alignment=TextAnchor.MiddleCenter};float b=size+10;Ink(new Rect(x,y,b,b),new Color(.45f,.45f,.43f,.92f));Ink(new Rect(x+2,y+2,b-4,b-4),new Color(.19f,.19f,.18f,.95f));GUI.Label(new Rect(x,y,b,b),key,k);GUI.Label(new Rect(x+b+9,y,Screen.width*.65f,b),action,s);}
}
}